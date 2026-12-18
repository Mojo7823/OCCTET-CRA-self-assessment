using exp.Infrastructure.Entities;
using exp.Infrastructure.Repositories.AnswearOptions;
using exp.Infrastructure.Repositories.Questions;
using exp.Infrastructure.Repositories.Sections;
using exp.Infrastructure.Repositories.VwOrganisationResults;
using exp.Models.ViewModels;
using exp.Services.SurveyResults;
using Microsoft.EntityFrameworkCore;
using static exp.Models.Helpers.Enums;

namespace exp.Services.Reports
{
    public class ReportService : IReportService
    {
        private readonly IVwOrganisationResultRepository _vwOrganisationResultRepository;
        private readonly IVwSectionReports _vwSectionReports;
        private readonly IOrganisationReportsRepository _organisationReportsRepository;
        private readonly SurveyResultResolver _resolver;
        private readonly IAnswearOptionRepository _answearOptionRepository;
        private readonly ISectionSurveyRepository _sectionSurveyRepository;
        private readonly IQuestionRepository _questionRepository;

        public ReportService(IOrganisationReportsRepository organisationReportsRepository,
            IVwSectionReports vwSectionReports,
            IVwOrganisationResultRepository vwOrganisationResultRepository,
            SurveyResultResolver resolver,
            IAnswearOptionRepository answearOptionRepository,
            ISectionSurveyRepository sectionSurveyRepository,
            IQuestionRepository questionRepository)
        {
            _vwOrganisationResultRepository = vwOrganisationResultRepository;
            _vwSectionReports = vwSectionReports;
            _organisationReportsRepository = organisationReportsRepository;
            _resolver = resolver;
            _answearOptionRepository = answearOptionRepository;
            _sectionSurveyRepository = sectionSurveyRepository;
            _questionRepository = questionRepository;
        }

        public OrganisationsOnCountriesViewModel GetOrganisationsOnCountries(ReportFilterViewModel filter)
        {
            var countries = _organisationReportsRepository.GetAllQuerable();
            if (!countries.Any())
            {
                return new OrganisationsOnCountriesViewModel();
            }
            countries = FilterReports(countries, filter);

            var filtered = countries.GroupBy(x => x.CountryName)
                .OrderByDescending(x => x.Select(y => y.Id).Distinct().Count())
                .Select(x => new BaseReportViewModel
                {
                    Name = x.Key,
                    Count = x.Select(y => y.Id).Distinct().Count()
                })
                .ToList();
            var result = new OrganisationsOnCountriesViewModel
            {
                TotalCompanies = filtered.Sum(x => x.Count),
                Countries = filtered
            };
            return result;
        }
    
        public List<BaseReportViewModel> GetOrganizationsRegistersOnTime(ReportFilterViewModel filter)
        {
            var list = _organisationReportsRepository.GetAllQuerable();

            if (!list.Any())
            {
                return new List<BaseReportViewModel>();
            }

            list = FilterReports(list, filter);
            string groupFormat = "dd/MM/yyyy";

            if (filter.StartDate.HasValue && filter.EndDate.HasValue)
            {
                var daysDiff = (filter.EndDate.Value - filter.StartDate.Value).TotalDays;

                if (daysDiff >= 365)
                {
                    groupFormat = "yyyy";
                }
                else if (daysDiff >= 30)
                {
                    groupFormat = "MM/yyyy";
                }
            }
            var organisationOnTim2e = list
             .AsEnumerable()
             .Where(x => x.CreatedAt.HasValue);
            var organisationOnTime = list
                .AsEnumerable()
                .Where(x => x.CreatedAt.HasValue)
                .GroupBy(x => x.CreatedAt.Value.Date.ToString(groupFormat))
                .Select(x => new BaseReportViewModel
                {
                    Name = x.Key,
                    Count = x.Select(y => y.Id).Distinct().Count()
                })
                .ToList().OrderBy(x => x.Name).ToList();

            return organisationOnTime;
        }
        public List<BaseReportViewModel> GetOrganizationsBySize(ReportFilterViewModel filter)
        {
            var organisations = _organisationReportsRepository.GetAllQuerable();

            if (!organisations.Any())
            {
                return new List<BaseReportViewModel>();
            }

            organisations = FilterReports(organisations, filter);

            var organisationoOnTime = CompanySizeLabels.Labels.Select(x => new BaseReportViewModel
            {
                Name = x,
                Count = organisations.Where(y => y.CompanySize == x).Select(y => y.Id).Distinct().Count()
            }).ToList();

            return organisationoOnTime;
        }
        public List<BaseReportViewModel> GetTopRegisteredSectors(ReportFilterViewModel filter)
        {
            var sectors = _organisationReportsRepository.GetAllQuerable();

            if (!sectors.Any())
            {
                return new List<BaseReportViewModel>();
            }

            sectors = FilterReports(sectors, filter);

            var topSectors = sectors.GroupBy(x => x.ActivitySectorName).OrderBy(x => x.Select(y => y.Id).Distinct().Count()).Take(filter.Take ?? 10)
                .Select(x => new BaseReportViewModel
                {
                    Name = x.Key,
                    Count = x.Select(y => y.Id).Distinct().Count()
                })
                .ToList();

            return topSectors;
        }
        public MaturityReportsViewModel GetMaturityCategories(ReportFilterViewModel filter)
        {
            var query = _vwSectionReports
                .GetAllQuerable()
                .Where(x => x.SurveyContentTag == ContentTagsEnum.MaturitySurvey && x.Result != null && x.SurveyVersionId == filter.VersionId);

            query = FilterReports(query, filter);

            var list = query.ToList();

            if (!list.Any())
                return new MaturityReportsViewModel();

            var strategy = _resolver.Resolve(SurveyTypes.Score);

            var jsonResult = list.First().JsonResult;

            var grouped = list
                .Where(x => x.OrganisationSurveyId != null)
                .GroupBy(x => x.OrganisationSurveyId);

            var allSurveysResponse = new List<ResultReportsViewModel>();
            var sections = _sectionSurveyRepository.GetDetails().ToDictionary(s => s.Id, s => s.Text);

            foreach (var group in grouped)
            {
                var answerOptionIds = group
                    .Select(x => int.TryParse(x.Response, out var val) ? val : 0)
                    .Where(x => x != 0)
                    .Distinct()
                    .ToList();

                var answerOptions = _answearOptionRepository
                    .GetAllQuerable()
                    .Where(x => answerOptionIds.Contains(x.Id))
                    .ToDictionary(x => x.Id, x => x.Value);

                var responseList = group
                    .Where(x => int.TryParse(x.Response, out _))
                    .Select(x => new QuestionsResponseViewModel
                    {
                        QuestionId = (int)x.QuestionId,
                        Value = answerOptions.ContainsKey(Convert.ToInt32(x.Response)) 
                        ? answerOptions[Convert.ToInt32(x.Response)].ToString() : "0"
                    })
                    .ToList();

                var scoreResults = strategy.Execute(jsonResult, responseList);

                if (scoreResults.HasScores)
                {
                    allSurveysResponse.AddRange(scoreResults.ScoreResults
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
                            .ToList()
                    );
                }
            }

            var reports = new MaturityReportsViewModel();

            reports.OrganisationResult = allSurveysResponse.Where(x => x.Category.ToLower() != "final")
                .GroupBy(x => x.Category)
                .Select(g => new ResultReportsViewModel
                {
                    Category = g.Key,
                    DefaultResult = "4",
                    Result = g.Average(x => Convert.ToDouble(x.Result)).ToString("F2")
                })
                .ToList();

            reports.TotalScore = allSurveysResponse.Where(x => x.Category.ToLower() == "final").Average(x => Convert.ToDouble(x.Result)).ToString("F2");

            return reports;
        }
        public List<BaseReportViewModel> GetAwarenessofTheCRA(ReportFilterViewModel filter)
        {
            var result = _vwSectionReports.GetAllQuerable().Where(x => x.QuestionContentTag == ContentTagsEnum.CraFamiliarity && x.Result != null);

            if (!result.Any())
            {
                return new List<BaseReportViewModel>();
            }

            result = FilterReports(result, filter);

            var answers = _answearOptionRepository.GetAnswersDetails().Where(x => x.Question.ContentTag == ContentTagsEnum.CraFamiliarity);
            var resultDetails = new List<BaseReportViewModel> {new BaseReportViewModel
            {
                Count = result.Count(x => Convert.ToInt32(x.Response) == answers.FirstOrDefault(y => y.ContentTag == "not _familiar_at_all").Id),
                Name = "Not familiar at all"
            }, new BaseReportViewModel
            {
                Count = result.Count(x => Convert.ToInt32(x.Response) == answers.FirstOrDefault(y => y.ContentTag == "somewhat_familiar").Id),
                Name = "Somewhat familiar"
            },new BaseReportViewModel
             {
                Count = result.Count(x => Convert.ToInt32(x.Response) == answers.FirstOrDefault(y => y.ContentTag == "very_familiar").Id),
                Name = "Very familiar"
            }};


            return resultDetails;
        }
        public List<BaseReportViewModel> GetOrganisationCRARegulationApply(ReportFilterViewModel filter)
        {
            var result = _vwOrganisationResultRepository.GetAllQuerable().Where(x => x.SurveyContentTag == ContentTagsEnum.AwarenessSurvey && x.Result != null);

            if (!result.Any())
            {
                return new List<BaseReportViewModel>();
            }

            result = FilterReports(result, filter);

            var resultDetails = new List<BaseReportViewModel> {new BaseReportViewModel
            {
                Count = result.Where(x => x.Result == "Your SME is in the scope of CRA regulation").Count(),
                Name = "Yes"
            }, new BaseReportViewModel
            {
                Count = result.Where(x => x.Result == "Your SME is not in the scope of CRA regulation").Count(),
                Name = "No"
            }};

            return resultDetails;
        }
        public List<BaseReportViewModel> GetAwarenessSurveyReport(ReportFilterViewModel filter)
        {
            var result = _vwOrganisationResultRepository.GetAllQuerable().Where(x => x.SurveyContentTag == ContentTagsEnum.AwarenessSurvey && x.Result != null);

            if (!result.Any())
            {
                return new List<BaseReportViewModel>();
            }

            result = FilterReports(result, filter);

            var resultDetails = new List<BaseReportViewModel> {new BaseReportViewModel
            {
                Count = result.Where(x => x.OrganisationId == null).Count(),
                Name = "Without account"
            }, new BaseReportViewModel
            {
                Count = result.Where(x => x.OrganisationId != null).Count(),
                Name = "With account"
            } };

            return resultDetails;
        }
        public async Task<List<CollectionQuestionReportViewModel>> GetCollectionSurveyReport(ReportFilterViewModel filter)
        {
            var reportsQuery = _vwSectionReports.GetAllQuerable().Where(x =>
            x.SurveyContentTag == ContentTagsEnum.CollectionSurvey &&
            x.Result != null);

            reportsQuery = FilterReports(reportsQuery, filter);

            var reports = await reportsQuery
                .Select(x => new
                {
                    x.QuestionId,
                    x.Response
                })
                .ToListAsync();

            if (!reports.Any())
            {
                return new List<CollectionQuestionReportViewModel>();
            }

            var parsedReports = reports
                .Select(x => new
                {
                    x.QuestionId,
                    ResponseId = int.TryParse(x.Response, out var responseId)
                        ? responseId
                        : (int?)null
                })
                .Where(x => x.ResponseId.HasValue)
                .ToList();

            var questionIds = parsedReports.Where(x => x.QuestionId.HasValue)
                .Select(x => x.QuestionId!.Value)
                .Distinct()
                .ToList();

            var questions = await _questionRepository
                .GetDetails()
                .Where(x => questionIds.Contains(x.Id))
                .Select(x => new
                {
                    x.Id,
                    x.Text
                })
                .ToListAsync();

            var answers = await _answearOptionRepository
                .GetAnswersDetails()
                .Where(x => questionIds.Contains(x.QuestionId))
                .Select(x => new
                {
                    x.Id,
                    x.QuestionId,
                    x.Text
                })
                .ToListAsync();

            var questionsDictionary = questions.ToDictionary(x => x.Id, x => x.Text);

            var answerCounts = parsedReports
                .GroupBy(x => new
                {
                    x.QuestionId,
                    AnswerId = x.ResponseId!.Value
                })
                .ToDictionary(
                    x => (x.Key.QuestionId, x.Key.AnswerId),
                    x => x.Count());

            var surveyResponses = questionIds
                .Select(questionId => new CollectionQuestionReportViewModel
                {
                    QuestionName = questionsDictionary.TryGetValue(questionId, out var questionName)
                        ? questionName
                        : string.Empty,

                    Answers = answers
                        .Where(answer => answer.QuestionId == questionId)
                        .Select(answer => new BaseReportViewModel
                        {
                            Name = answer.Text,
                            Count = answerCounts.TryGetValue((questionId, answer.Id), out var count)
                                ? count
                                : 0
                        })
                        .ToList()
                })
                .ToList();

            return surveyResponses;
        }
        public IQueryable<VwOrganisationResult> FilterReports(IQueryable<VwOrganisationResult> list, ReportFilterViewModel filter)
        {
            if (filter.CountryId != null)
            {
                list = list.Where(x => x.CountryId == filter.CountryId);
            }
            if (filter.StartDate != null && filter.EndDate != null)
            {
                list = list.Where(x => x.CreatedAt >= filter.StartDate && x.CreatedAt <= filter.EndDate);
            }
            if (filter.ActivityDomainId != null)
            {
                list = list.Where(x => x.ActivitySectorId == filter.ActivityDomainId);
            }
            if (filter.CompanySize != null)
            {
                list = list.Where(x => x.CompanySize == filter.CompanySize);
            }

            return list;
        }
        public IQueryable<VwOrgannisationsReport> FilterReports(IQueryable<VwOrgannisationsReport> list, ReportFilterViewModel filter)
        {

            if (filter.CountryId != null)
            {
                list = list.Where(x => x.CountryId == filter.CountryId);
            }
            if (filter.StartDate != null && filter.EndDate != null)
            {
                list = list.Where(x => x.CreatedAt >= filter.StartDate && x.CreatedAt <= filter.EndDate);
            }
            if (filter.ActivityDomainId != null)
            {
                list = list.Where(x => x.ActivitySectorId == filter.ActivityDomainId);
            }
            if (filter.CompanySize != null)
            {
                list = list.Where(x => x.CompanySize == filter.CompanySize);
            }

            return list;

        }
        public IQueryable<VwSectionReport> FilterReports(IQueryable<VwSectionReport> list, ReportFilterViewModel filter)
        {

            if (filter.CountryId != null)
            {
                list = list.Where(x => x.CountryId == filter.CountryId);
            }
            if (filter.StartDate != null && filter.EndDate != null)
            {
                list = list.Where(x => x.CreatedAt >= filter.StartDate && x.CreatedAt <= filter.EndDate);
            }
            if (filter.ActivityDomainId != null)
            {
                list = list.Where(x => x.ActivitySectorId == filter.ActivityDomainId);
            }
            if (filter.CompanySize != null)
            {
                list = list.Where(x => x.CompanySize == filter.CompanySize);
            }

            return list;

        }
    }
}
