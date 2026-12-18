using exp.Infrastructure.Entities;
using exp.Infrastructure.Repositories.AnswearOptions;
using exp.Infrastructure.Repositories.OrganisationSurveys;
using exp.Infrastructure.Repositories.Questions;
using exp.Infrastructure.Repositories.Sections;
using exp.Infrastructure.Repositories.SurveyResponses;
using exp.Models.Helpers;
using exp.Models.ViewModels;
using exp.Services.Languages;
using exp.Services.Organisations;
using exp.Services.SurveyResults;
using exp.Services.Surveys;
using Microsoft.EntityFrameworkCore;
using System.Data;
using static exp.Models.Helpers.Enums;

namespace exp.Services.OrganisationSurveys
{
    public class OrganisationSurveyService : IOrganisationSurveyService
    {
        private readonly IOrganizationSurveyRepository _organizationSurveyRepository;
        private readonly ISurveyService _surveyService;
        private readonly IOrganisationService _organization;
        private readonly IQuestionRepository _questionRepository;
        private readonly ISurveyResponseRepository _surveyResponseRepository;
        private readonly ISectionSurveyRepository _sectionSurveyRepository;
        private readonly SurveyResultResolver _resolver;
        private readonly IAnswearOptionRepository _answearOptionRepository;
        string lang;

        public OrganisationSurveyService(IOrganizationSurveyRepository organizationSurveyRepository,
            ISurveyService surveyService,
            IOrganisationService organization,
            IQuestionRepository questionRepository,
            ISurveyResponseRepository surveyResponseRepository,
            ISectionSurveyRepository sectionSurveyRepository,
            SurveyResultResolver resolver,
            IAnswearOptionRepository answearOptionRepository,
            ILanguageService languageService
            )
        {
            _organizationSurveyRepository = organizationSurveyRepository;
            _surveyService = surveyService;
            _organization = organization;
            _questionRepository = questionRepository;
            _surveyResponseRepository = surveyResponseRepository;
            _sectionSurveyRepository = sectionSurveyRepository;
            _resolver = resolver;
            _answearOptionRepository = answearOptionRepository;
            lang = languageService.GetCurrentIsoCode();
        }

        #region Create
        public async Task AddOrganizationAtSurvey(int organizationId, int organizationSurveyId)
        {
            var survey = await _organizationSurveyRepository.Get(organizationSurveyId);

            if (survey == null)
            {
                return;
            }
            if (survey.OrganisationId == null)
            {
                survey.OrganisationId = organizationId;
                await _organizationSurveyRepository.Update(survey);
            }
            var sameSurveys = _organizationSurveyRepository.GetDetails().Where(x => x.SurveyVersionId == survey.SurveyVersionId && x.OrganisationId == organizationId && x.Result == null);

            if (sameSurveys.Count() > 1)
            {
                var oldSurveytoDelete = sameSurveys.OrderBy(x => x.UpdatedAt).FirstOrDefault();
                var oldResponses = _surveyResponseRepository.GetAllQuerable().Where(x => x.OrganisationSurveyId == oldSurveytoDelete.Id).ToList();
                foreach (var response in oldResponses)
                {
                    await _surveyResponseRepository.DeleteAsync(response);
                }
                await _organizationSurveyRepository.Delete(oldSurveytoDelete.Id);
            }

        }
        public async Task<int> StartPublicSurvey(int surveyVersionId)
        {
            var survey = _surveyService.SurveyVersionExist(surveyVersionId);
            if (survey.Survey.IsPublic != true)
            {
                throw new ForbiddenException();
            }

            var organizationSurvey = new OrganisationSurvey
            {
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                OrganisationId = null,
                SurveyVersionId = surveyVersionId
            };

            var createdOrganizationSurvey = await _organizationSurveyRepository.Add(organizationSurvey);

            return createdOrganizationSurvey.Id;
        }
        public async Task<int> StartSurvey(int surveyVersionId, int organizationId)
        {
            var surveyVersion = _surveyService.SurveyVersionExist(surveyVersionId);

            var organizationSurveyInprogress = _organizationSurveyRepository.GetAllQuerable().Where(x => x.OrganisationId == organizationId && x.SurveyVersionId == surveyVersion.Id && x.Result == null);
            if (organizationSurveyInprogress.Any())
            {
                return organizationSurveyInprogress.FirstOrDefault().Id;
            }
            var organizationSurvey = new OrganisationSurvey
            {
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                OrganisationId = organizationId,
                SurveyVersionId = surveyVersionId
            };

            var createdOrganizationSurvey = await _organizationSurveyRepository.Add(organizationSurvey);

            return createdOrganizationSurvey.Id;
        }
        private void CheckOrganizationSurvey(int organizationSurveyId, int organizationId)
        {
            var organizationSurvey = _organizationSurveyRepository.GetAllQuerable().Where(x => x.OrganisationId == organizationId && x.Id == organizationSurveyId);

            if (!organizationSurvey.Any())
            {
                throw new ForbiddenException();
            }
        }
        private async Task CheckPublicSurvey(int organizationSurveyId)
        {
            var organizationSurvey = await _organizationSurveyRepository.GetDetails().AsNoTracking().FirstOrDefaultAsync(x => x.Id == organizationSurveyId);

            if (organizationSurvey != null && organizationSurvey.SurveyVersion.Survey.IsPublic != true)
            {
                throw new ForbiddenException();
            }
        }
        private Question CheckQuestionSurvey(int questionId, int organizationSurveyId)
        {
            var surveyVersionId = _organizationSurveyRepository.GetAllQuerable().FirstOrDefault(x => x.Id == organizationSurveyId)?.SurveyVersionId;
            var question = _questionRepository.GetDetails().FirstOrDefault(x => x.Id == questionId && x.Section.SurveyVersionId == surveyVersionId);

            if (question == null)
            {
                throw new ForbiddenException();
            }

            return question;
        }
        public async Task AddAnswersQuestion(AnswersQuestionViewModels answers, int? organisationId)
        {
            if (organisationId != null)
            {
                CheckOrganizationSurvey(answers.OrganizationSurveyId, (int)organisationId);
            }
            if (organisationId == null)
            {
                await CheckPublicSurvey(answers.OrganizationSurveyId);
            }
            var survey = await _organizationSurveyRepository.GetAll().FirstOrDefaultAsync(x => x.Id == answers.OrganizationSurveyId && x.SurveyVersion.IsPublished == true);

            if (survey == null)
            {
                throw new NotFoundException();
            }
            if (survey.OrganisationId != null)
            {
                CheckOrganizationSurvey(answers.OrganizationSurveyId, (int)survey.OrganisationId);
            }
            if (survey.Result != null)
            {
                throw new ForbiddenException();
            }

            var question = CheckQuestionSurvey(answers.QuestionId, answers.OrganizationSurveyId);

            if (question.AnswearType.Type == QuestionTypes.MultipleChoice)
                await SaveOptionAnswer(answers, question);
            else
                await SaveSingleAnswer(answers, question);
        }
        private async Task SaveSingleAnswer(AnswersQuestionViewModels answers, Question question)
        {
            var existingAnswer = await _surveyResponseRepository.GetAllQuerable()
                .FirstOrDefaultAsync(x => x.QuestionId == answers.QuestionId && x.OrganisationSurveyId == answers.OrganizationSurveyId);

            if (String.IsNullOrEmpty(answers.Answer))
            {
                if (existingAnswer != null)
                {
                    await _surveyResponseRepository.DeleteAsync(existingAnswer);
                    await RemoveChildQuestionResponse(question, answers.OrganizationSurveyId);
                }

                return;
            }

            if (existingAnswer != null)
            {
                existingAnswer.Response = answers.Answer;
                if (answers.Mentions != null)
                    existingAnswer.Mentions = answers.Mentions;

                await _surveyResponseRepository.Update(existingAnswer);
                await RemoveChildQuestionResponse(question, answers.OrganizationSurveyId);
            }
            else
            {
                await _surveyResponseRepository.Add(new SurveyResponse
                {
                    OrganisationSurveyId = answers.OrganizationSurveyId,
                    QuestionId = answers.QuestionId,
                    Response = answers.Answer,
                    Mentions = answers.Mentions
                });
            }
        }
        private async Task SaveOptionAnswer(AnswersQuestionViewModels answers, Question question)
        {
            var existingAnswer = await _surveyResponseRepository.GetAllQuerable()
                .FirstOrDefaultAsync(x => x.QuestionId == answers.QuestionId
                                       && x.OrganisationSurveyId == answers.OrganizationSurveyId
                                       && x.Response == answers.Answer);

            if (String.IsNullOrEmpty(answers.Answer))
            {
                if (existingAnswer != null)
                {
                    await _surveyResponseRepository.DeleteAsync(existingAnswer);
                    await RemoveChildQuestionResponse(question, answers.OrganizationSurveyId);
                }

                return;
            }

            if (existingAnswer != null)
            {
                existingAnswer.Response = answers.Answer;
                if (answers.Mentions != null)
                    existingAnswer.Mentions = answers.Mentions;

                await _surveyResponseRepository.Update(existingAnswer);
                await RemoveChildQuestionResponse(question, answers.OrganizationSurveyId);
            }
            else
            {
                await _surveyResponseRepository.Add(new SurveyResponse
                {
                    OrganisationSurveyId = answers.OrganizationSurveyId,
                    QuestionId = answers.QuestionId,
                    Response = answers.Answer,
                    Mentions = answers.Mentions
                });
            }
        }
        public async Task RemoveChildQuestionResponse(Question question, int organizationSurveyId)
        {
            var dependentQuestionIds = question.AnswearOptions
                   .SelectMany(ap => ap.AnswearOptionFollowupQuestions)
                   .Select(x => x.QuestionId)
                   .Distinct()
                   .ToList();

            foreach (var id in dependentQuestionIds)
            {
                var dependentResponse = _surveyResponseRepository.GetAllQuerable()
                    .FirstOrDefault(x => x.QuestionId == id && x.OrganisationSurveyId == organizationSurveyId);
                if (dependentResponse != null)
                {
                    await _surveyResponseRepository.Delete(dependentResponse.Id);
                }
                var child = await _questionRepository.GetDetails().FirstOrDefaultAsync(x => x.Id == id);
                if (child != null)
                {
                    await RemoveChildQuestionResponse(child, organizationSurveyId);
                }

            }
        }
        public async Task SubmitSurvey(int organisationSurveyId, int? organisationId)
        {
            if (organisationId.HasValue)
                CheckOrganizationSurvey(organisationSurveyId, organisationId.Value);
            else
                await CheckPublicSurvey(organisationSurveyId);

            var survey = _organizationSurveyRepository
                .GetAll()
                .FirstOrDefault(x => x.Id == organisationSurveyId && x.SurveyVersion.IsPublished);

            if (survey == null)
                throw new NotFoundException("Not found survey!");

            var responses = _surveyResponseRepository
                .GetAllQuerable()
                .Where(x =>
                    x.OrganisationSurveyId == organisationSurveyId &&
                    (x.Response != "Other" || (x.Response == "Other" && x.Mentions != null)))
                .ToList();

            var questions = _questionRepository
                .GetAll()
                .Where(x => x.Section.SurveyVersionId == survey.SurveyVersionId)
                .ToList();

            var answeredQuestionIds = responses.Select(r => r.QuestionId).ToHashSet();

            var requiredQuestions = questions
                .Where(q => !q.AnswearOptionFollowupQuestions.Any())
                .Select(q => q.Id)
                .ToList();

            if (!requiredQuestions.All(qId => answeredQuestionIds.Contains(qId)))
            {
                throw new Exception("Must answer all required questions");
            }

            var surveyType = survey.SurveyVersion.Survey.SurveyType.Name;
            var responseList = GetResponsesByType(surveyType, responses);
            if (survey.SurveyVersion.JsonResult != null)
            {
                var strategy = _resolver.Resolve(surveyType);
                var result = strategy.Execute(
                    survey.SurveyVersion.JsonResult,
                    responseList);

                if (result.HasText)
                {
                    survey.Result = result.TextResults.FirstOrDefault(x => x.Language == lang).Value;
                }
                else if (result.HasScores)
                {
                    var final = result.ScoreResults!
                        .FirstOrDefault(x => x.Name.ToLower() == "final");

                    survey.Result = final?.Score.ToString();
                }

                await _organizationSurveyRepository.Update(survey);
            }
            else
            {
                survey.Result = "Thank you";
                survey.UpdatedAt = DateTime.Now;

                await _organizationSurveyRepository.Update(survey);
            }
        }
        private List<QuestionsResponseViewModel> GetResponsesByType(string surveyType, List<SurveyResponse> responses)
        {
            List<QuestionsResponseViewModel> responseList = new();
            if (surveyType == SurveyTypes.RuleCheck)
            {
                responseList = responses
                    .Select(x => new QuestionsResponseViewModel
                    {
                        QuestionId = x.QuestionId,
                        Value = x.Response
                    })
                    .ToList();
            }
            else if (surveyType == SurveyTypes.Score)
            {
                var answerOptions = _answearOptionRepository
                                    .GetAllQuerable()
                                    .Where(x => x.Value != null)
                                    .ToDictionary(a => a.Id, a => (int)a.Value!);

                responseList = responses.Select(x =>
                    {
                        var key = Convert.ToInt32(x.Response);

                        answerOptions.TryGetValue(key, out var value);

                        return new QuestionsResponseViewModel
                        {
                            QuestionId = x.QuestionId,
                            Value = value.ToString()
                        };
                    })
                    .ToList();
            }
            else
            {
                throw new Exception("Unsupported survey type");
            }

            return responseList;
        }
        #endregion

        #region Read
        public async Task<List<SurveySectionStatusViewModel>> GetSectionProgress(int organisationSurveyId, int? organisationId)
        {
            if (organisationId != null)
            {
                CheckOrganizationSurvey(organisationSurveyId, (int)organisationId);
            }
            if (organisationId == null)
            {
                await CheckPublicSurvey(organisationSurveyId);
            }
            var responses = await _surveyResponseRepository.GetAll()
             .Where(r => r.OrganisationSurveyId == organisationSurveyId)
             .ToListAsync();
            var survey = await _organizationSurveyRepository.Get(organisationSurveyId);

            if(survey == null)
            {
                return new List<SurveySectionStatusViewModel>();
            }

            var sectionProgress = _sectionSurveyRepository.GetAll().ToList()
                .Where(s => s.SurveyVersionId == survey.SurveyVersionId && s.SurveyVersion.IsPublished && s.ParentSectionId == null)
                .Select(s => new
                {
                    s.Id,
                    s.Text,
                    s.InverseParentSection,
                    Questions = s.Questions.Where(x => !x.AnswearOptionFollowupQuestions.Any() || x.AnswearOptionFollowupQuestions.Any(y => responses.FirstOrDefault(z => z.QuestionId == y.AnswearOption.QuestionId) != null && y.AnswearOptionId == Convert.ToInt32(responses.FirstOrDefault(z => z.QuestionId == y.AnswearOption.QuestionId).Response))).ToList()
                })
                .ToList();

            var result = sectionProgress.Where(x => x.Questions.Count > 0 || x.InverseParentSection.Count() > 0).Select(s =>
            {
                var total = s.Questions.Count + s.InverseParentSection.Sum(y => y.Questions.Count());
                var answered = s.Questions.Count(qid => responses.Any(r => r.Question == qid)) + s.InverseParentSection.Sum(y => y.Questions.Count(qid => responses.Any(r => r.QuestionId == qid.Id))); ;

                string status = answered == 0 ? "not_started"
                             : answered < total ? "progress"
                             : "finished";

                return new SurveySectionStatusViewModel
                {
                    Id = s.Id,
                    Name = s.Text,
                    Status = status
                };
            }).ToList();

            return result;

        }
        public PagingViewModel<GroupedSurveyDetailsViewModel> GetOrganizationSurveys(PagingFilterViewModel filter, int organizationId)
        {
            var organizationSurvey = _organizationSurveyRepository.GetAll().Where(x => x.OrganisationId == organizationId);
            var surveys = _surveyService.GetPublishedSurveys().ToList();

            if (!surveys.Any())
            {
                return new PagingViewModel<GroupedSurveyDetailsViewModel>();
            }
            PagingViewModel<GroupedSurveyDetailsViewModel> pagingViewModel = new PagingViewModel<GroupedSurveyDetailsViewModel>();
            pagingViewModel.Count = surveys.Count();
            pagingViewModel.NumberOfPages = pagingViewModel.Count / filter.PageSize;

            if (pagingViewModel.Count % filter.PageSize > 0)
            {
                pagingViewModel.NumberOfPages += 1;
            }

            pagingViewModel.Items = surveys
              .Skip(filter.PageSize * (filter.PageNumber - 1))
              .Take(filter.PageSize)
              .Select(survey =>
              {
                  var orgSurvey = organizationSurvey.Where(y => y.SurveyVersion.SurveyId == survey.Id);

                  return new GroupedSurveyDetailsViewModel
                  {
                      Id = survey.Id,
                      Description = survey.Description,
                      OrderIndex = survey.OrderIndex,
                      Name = survey.Name,
                      SurveyVersionId = survey.SurveyVersions.Where(x => x.IsPublished == true).OrderByDescending(x => x.Version).FirstOrDefault()!.Id,
                      NumberOfFinishedSurveys = orgSurvey.Count(x => x.Result != null),
                      ProgressedSurveyId = orgSurvey.Any() ? orgSurvey.OrderBy(x => x.CreatedAt).FirstOrDefault(x => x.Result == null && x.SurveyVersion.EndDate == null)?.Id : null,
                      NewVersion = orgSurvey.Any() && Convert.ToDouble(orgSurvey.Max(x => x.SurveyVersion.Version)) < Convert.ToDouble(survey.SurveyVersions.Where(x => x.IsPublished == true).Max(x => x.Version)),
                      Image = survey.Image,
                      ContentTag = survey.ContentTag
                  };
              }).OrderBy(x => x.Id)
              .ToList();

            return pagingViewModel;
        }
        public async Task<MaturityReportsViewModel> GetScoreSurveyReports(int organisationSurveyId, int? organisationId = null)
        {
            if (organisationId.HasValue)
                CheckOrganizationSurvey(organisationSurveyId, organisationId.Value);
            else
                await CheckPublicSurvey(organisationSurveyId);

            return await GenerateScoreSurveyReport(organisationSurveyId);
        }
        public async Task<MaturityReportsViewModel> GetScoreSurveyReports(int organisationSurveyId)
        {
            return await GenerateScoreSurveyReport(organisationSurveyId);
        }
        private async Task<MaturityReportsViewModel> GenerateScoreSurveyReport(int organisationSurveyId)
        {
            var report = new MaturityReportsViewModel();

            var organizationSurvey = _organizationSurveyRepository
                .GetAll()
                .FirstOrDefault(x => x.Id == organisationSurveyId);

            if (organizationSurvey == null)
                throw new NotFoundException("Not found!");

            if (organizationSurvey.SurveyVersion.Survey.SurveyType.Name != SurveyTypes.Score)
                return report;

            var survey = _surveyService.GetSurveyDetails(organizationSurvey.SurveyVersion.SurveyId);

            if (survey == null)
                return report;

            var results = _surveyResponseRepository
                .GetDetails()
                .Where(x => x.OrganisationSurveyId == organisationSurveyId)
                .ToList();

            if (!results.Any())
                return report;

            var strategy = _resolver.Resolve(survey.SurveyType.Name);

            var answerOptionIds = results
                .Select(x => Convert.ToInt32(x.Response))
                .Distinct()
                .ToList();

            var answerOptions = _answearOptionRepository
                .GetAllQuerable()
                .Where(x => answerOptionIds.Contains(x.Id))
                .ToDictionary(x => x.Id, x => x.Value);

            var responseList = results.Select(x => new QuestionsResponseViewModel
            {
                QuestionId = x.QuestionId,
                Value = answerOptions[Convert.ToInt32(x.Response)].ToString()
            }).ToList();

            var result = strategy.Execute(
                organizationSurvey.SurveyVersion.JsonResult,
                responseList
            );
            var sections = _sectionSurveyRepository.GetDetails().ToDictionary(s => s.Id, s => s.Text);

            if (result.HasScores)
            {
                report.OrganisationResult = result.ScoreResults
                    .Where(x => x.Name.ToLower() != "final")
                    .Select(x =>
                    {
                        int id;
                        var hasValidId = int.TryParse(x.Id, out id);

                        return new ResultReportsViewModel
                        {
                            Category = hasValidId && sections.ContainsKey(id)
                                ? sections[id]!
                                : x.Name,
                            DefaultResult = "4",
                            Result = x.Score.ToString()
                        };
                    })
                    .ToList();
                report.TotalScore = result.ScoreResults.FirstOrDefault(x => x.Name.ToLower() != "final")?.Score.ToString();
            }
            return report;
        }
        public PagingViewModel<GroupedSurveyAdmDetailsViewModel> GetOrganizationSurveysForAdm(FilterPagingSurveyAdmViewModel filter)
        {

            var organizationSurvey = _organizationSurveyRepository.GetAll().Where(x => x.OrganisationId == filter.OrganisationId);
            var surveys = _surveyService.GetPublishedSurveys().ToList();
            if (!surveys.Any())
            {
                return new PagingViewModel<GroupedSurveyAdmDetailsViewModel>();
            }
            PagingViewModel<GroupedSurveyAdmDetailsViewModel> pagingViewModel = new PagingViewModel<GroupedSurveyAdmDetailsViewModel>();
            pagingViewModel.Count = surveys.Count();
            pagingViewModel.NumberOfPages = pagingViewModel.Count / filter.PageSize;

            if (pagingViewModel.Count % filter.PageSize > 0)
            {
                pagingViewModel.NumberOfPages += 1;
            }

            pagingViewModel.Items = surveys
              .Skip(filter.PageSize * (filter.PageNumber - 1))
              .Take(filter.PageSize)
              .Select(survey =>
              {
                  var orgSurvey = organizationSurvey.Where(y => y.SurveyVersion.SurveyId == survey.Id);

                  return new GroupedSurveyAdmDetailsViewModel
                  {
                      Id = survey.Id,
                      Description = survey.Description,
                      Name = survey.Name,
                      NumberOfFinishedSurveys = orgSurvey.Count(x => x.Result != null),
                  };
              }).OrderBy(x => x.Id)
              .ToList();

            return pagingViewModel;
        }
        public SurveyDetailsViewModel? GetHistorySurvey(int surveyId, int organizationId)
        {
            var organizationSurvey = _organizationSurveyRepository.GetDetails().Where(x => x.OrganisationId == organizationId && x.SurveyVersion.SurveyId == surveyId).AsEnumerable();
            if (!organizationSurvey.Any())
            {
                return null;
            }
            var survey = _surveyService.GetSurvey(organizationSurvey.FirstOrDefault()!.SurveyVersion.SurveyId);

            var surveyDetails = new SurveyDetailsViewModel
            {
                Id = survey.Id,
                SurveyVersionId = survey.LastVersions.Id,
                Description = survey.Description,
                SurveyType = survey.SurveyType,
                Name = survey.Name,
                Surveys = organizationSurvey.Select(x => new HistorySurveyDetailsViewModel
                {
                    StartDate = x.CreatedAt,
                    UpdateDate = x.UpdatedAt,
                    Status = x.Result == null ? "progress" : "finished",
                    Result = x.Result,
                    OrganisationSurveyId = x.Id,
                    Version = "V" + x.SurveyVersion.Version,
                    SurveyVersionId = x.SurveyVersion.Id,
                }).ToList(),
                NewVersion = organizationSurvey.Any() && Convert.ToDouble(organizationSurvey.Max(x => x.SurveyVersion.Version)) < Convert.ToDouble(survey.LastVersions.Version),
            };

            return surveyDetails;

        }
        public SurveyDetailsViewModel? GetHistorySurveyAdm(int organisationId, int surveyId)
        {
            var organizationSurvey = _organizationSurveyRepository.GetAll().Where(x => x.OrganisationId == organisationId && x.SurveyVersion.SurveyId == surveyId && x.Result != null);

            if (!organizationSurvey.Any())
            {
                return null;
            }
            var survey = _surveyService.GetSurvey(organizationSurvey.FirstOrDefault()!.SurveyVersion.SurveyId);

            var surveyDetails = new SurveyDetailsViewModel
            {
                Id = survey.Id,
                Description = survey.Description,
                Name = survey.Name,
                SurveyType = survey.SurveyType,
                Surveys = organizationSurvey.Select(x => new HistorySurveyDetailsViewModel
                {
                    StartDate = x.CreatedAt,
                    UpdateDate = x.UpdatedAt,
                    Status = "Finished",
                    Result = x.Result,
                    OrganisationSurveyId = x.Id,
                    Version = "V" + x.SurveyVersion.Version,
                }).ToList()
            };

            return surveyDetails;

        }
        public async Task<CollectionSurveyDetailsViewModel> GetCollectDataOrganizationSurvey(int organisationId)
        {
            var survey = await _surveyService
                .GetPublishedSurveys()
                .Include(x => x.SurveyVersions)
                .FirstOrDefaultAsync(x => x.ContentTag == ContentTagsEnum.CollectionSurvey);

            if (survey == null)
            {
                return new CollectionSurveyDetailsViewModel();
            }

            var publishedSurveyVersion = survey.SurveyVersions
                .Where(x => x.IsPublished)
                .OrderByDescending(x => x.Version)
                .FirstOrDefault();

            if (publishedSurveyVersion == null)
            {
                return new CollectionSurveyDetailsViewModel();
            }

            var organisationSurveyId = await _organizationSurveyRepository
                .GetAll().OrderByDescending(x => x.CreatedAt)
                .Where(x =>
                    x.OrganisationId == organisationId &&
                    x.SurveyVersionId == publishedSurveyVersion.Id && x.Result != null)
                .Select(x => (int?)x.Id)
                .FirstOrDefaultAsync();

            return new CollectionSurveyDetailsViewModel
            {
                VersionId = publishedSurveyVersion.Id,
                OrganisationSurveyId = organisationSurveyId
            };
        }
        public async Task<SurveyResponseDetailsViewModel> GetOrganizationSurvey(int organizationSurveyId, int? organisationId = null, bool forAdm = false)
        {
            if (organisationId != null)
            {
                CheckOrganizationSurvey(organizationSurveyId, organisationId.Value);
            }
            else if (!forAdm)
            {
                await CheckPublicSurvey(organizationSurveyId);
            }

            var organizationSurvey = _organizationSurveyRepository
                .GetAll()
                .FirstOrDefault(x => x.Id == organizationSurveyId);

            if (organizationSurvey == null)
            {
                return new SurveyResponseDetailsViewModel();
            }

            var survey = _surveyService.GetSurveyDetails(organizationSurvey.SurveyVersion.SurveyId);

            if (survey == null)
            {
                return new SurveyResponseDetailsViewModel();
            }

            var responsesByQuestionId = organizationSurvey.SurveyResponses
                 .GroupBy(r => r.QuestionId)
                 .ToDictionary(g => g.Key, g => g.ToList());

            bool isSubmitted = organizationSurvey.Result != null;

            var sections = survey.SurveyVersions
                .FirstOrDefault(x => x.Id == organizationSurvey.SurveyVersionId)
                .Sections
                .Where(x => x.ParentSectionId == null)
                .Select(section => new SectionDetailsViewModel
                {
                    Id = section.Id,
                    Title = section.Text,
                    Description = section.Description,
                    Questions = section.Questions
                        .Where(x => IsVisible(x, responsesByQuestionId))
                        .OrderBy(q => q.OrderIndex)
                        .Select(q => MapQuestion(q, responsesByQuestionId, isSubmitted))
                        .ToList(),

                    SubSections = section.InverseParentSection
                        .Where(sub => sub.Questions.Any(x => IsVisible(x, responsesByQuestionId)))
                        .Select(sub => new SectionDetailsViewModel
                        {
                            Id = sub.Id,
                            Title = sub.Text,
                            Description = sub.Description,
                            ParentId = sub.ParentSectionId,
                            Questions = sub.Questions
                                .Where(x => IsVisible(x, responsesByQuestionId))
                                .Select(q => MapQuestion(q, responsesByQuestionId, isSubmitted))
                                .ToList(),
                        })
                        .ToList(),
                })
                .Where(s => s.Questions.Count > 0 || s.SubSections?.Count > 0)
                .ToList();

            return new SurveyResponseDetailsViewModel
            {
                Id = survey.Id,
                Title = survey.Name + " V" + organizationSurvey.SurveyVersion.Version,
                Type = survey.SurveyType.Name,
                ContentTag = survey.ContentTag,
                Description = survey.Description,
                OrganizationSurveyId = organizationSurveyId,
                Status = isSubmitted ? "finished" : "progress",
                Submited = isSubmitted,
                Sections = sections,
                Result = isSubmitted ? organizationSurvey.Result : null
            };
        }
        private bool IsVisible(Question question, Dictionary<int, List<SurveyResponse>> responsesByQuestionId)
        {
            if (!question.AnswearOptionFollowupQuestions.Any())
                return true;

            var followup = question.AnswearOptionFollowupQuestions.First()!;

            if (!responsesByQuestionId.TryGetValue(followup.AnswearOption.QuestionId, out var parentResponses))
                return false;

            return parentResponses.Any(r => followup.AnswearOptionId == Convert.ToInt32(r.Response));
        }
        private QuestionAnswersViewModel MapQuestion(Question q, Dictionary<int, List<SurveyResponse>> responses, bool isSubmitted)
        {
            responses.TryGetValue(q.Id, out var questionResponses);
            questionResponses ??= new List<SurveyResponse>();

            if (q.AnswearType.Type == Enums.QuestionTypes.MultipleChoice)
            {
                return new QuestionAnswersViewModel
                {
                    Id = q.Id,
                    Title = q.Text,
                    Description = q.Description,
                    Type = q.AnswearType.Type,
                    Answer = null,
                    Answers = q.AnswearOptions.Select(a =>
                    {
                        var optionResponse = questionResponses.FirstOrDefault(r => Convert.ToInt32(r.Response) == a.Id);
                        return new AnswerViewModel
                        {
                            Id = a.Id,
                            Answer = a.Text,
                            Comment = a.Explanations,
                            Check = optionResponse != null,
                            Prompt = isSubmitted && optionResponse != null ? a.Recommendation : null,
                            Mentions = optionResponse?.Mentions
                        };
                    }).ToList(),
                    Attachments = q.QuestionAnnexes.Select(x => new BaseViewModel { Id = x.AnnexId, Name = x.Annex.Name }).ToList()
                };
            }

            var response = questionResponses.FirstOrDefault();

            bool isTextType = q.AnswearType.Type == Enums.QuestionTypes.Text;

            return new QuestionAnswersViewModel
            {
                Id = q.Id,
                Title = q.Text,
                Description = q.Description,
                Type = q.AnswearType.Type,
                Answer = isTextType ? response?.Response : null,
                Answers = isTextType ? new List<AnswerViewModel>() :
                    q.AnswearOptions.Select(a => new AnswerViewModel
                    {
                        Id = a.Id,
                        Answer = a.Text,
                        Comment = a.Explanations,
                        Check = response != null ? Convert.ToInt32(response.Response) == a.Id : false,
                        Prompt = isSubmitted && response != null && Convert.ToInt32(response.Response) == a.Id ? a.Recommendation : null,
                        Mentions = response?.Mentions
                    }).ToList(),
                Attachments = q.QuestionAnnexes.Select(x => new BaseViewModel { Id = x.AnnexId, Name = x.Annex.Name }).ToList()
            };
        }
        #endregion
    }
}
