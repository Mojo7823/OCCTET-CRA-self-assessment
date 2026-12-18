using exp.Infrastructure.Entities;
using exp.Infrastructure.Repositories.Attachments;
using exp.Infrastructure.Repositories.Surveys;
using exp.Models.ViewModels;
using static exp.Models.Helpers.Enums;

namespace exp.Services.Surveys
{
    public class SurveyService : ISurveyService
    {
        private readonly ISurveyRepository _surveyRepository;
        private readonly ISurveyVersionRepository _surveyVersionRepository;
        private readonly IQuestionAttachments _questionAttachments;

        public SurveyService(ISurveyRepository surveyRepository,
            IQuestionAttachments questionAttachments,
            ISurveyVersionRepository surveyVersionRepository)
        {
            _surveyRepository = surveyRepository;
            _questionAttachments = questionAttachments;
            _surveyVersionRepository = surveyVersionRepository;
        }


        #region Read
        public int GetLastVersionId(int surveyId)
        {
            var lastVersion = _surveyVersionRepository.GetAllQuerable().Where(x => x.IsPublished == true && x.SurveyId == surveyId).OrderByDescending(x => x.Version).FirstOrDefault();
            if (lastVersion == null)
            {
                return 0;
            }
            return lastVersion.Id;
        }
        public IQueryable<Survey> GetPublishedSurveys()
        {
            return _surveyRepository.GetSurveyVersions().Where(x => x.SurveyVersions.Any(y => y.IsPublished == true));
        }
        public List<BaseViewModel> GetPublishedSurveyVersions()
        {
            var survey = _surveyRepository.GetSurveyVersions().FirstOrDefault(x => x.ContentTag == ContentTagsEnum.MaturitySurvey);

            if (survey == null)
                return new List<BaseViewModel>();

            return survey.SurveyVersions.Where(y => y.IsPublished == true)
                                    .Select(x => new BaseViewModel
                                    {
                                        Id = x.Id,
                                        Name = x.Version.ToString()
                                    }).ToList();
        }
        public Survey GetSurveyDetails(int surveyId)
        {
            var survey = _surveyRepository.GetAll().Where(x => x.Id == surveyId && x.SurveyVersions.Any(x => x.IsPublished == true)).FirstOrDefault();

            if (survey == null)
            {
                return new Survey();
            }
            return survey;
        }
        public SurveyVersionsDetailsViewModel GetSurvey(int surveyId)
        {
            var survey = _surveyRepository.GetSurveyVersions().FirstOrDefault(x => x.Id == surveyId);

            if (survey == null || !survey.SurveyVersions.Any(x => x.IsPublished == true))
            {
                return new SurveyVersionsDetailsViewModel();
            }

            var lastPublishedVersion = survey.SurveyVersions
              .Where(v => v.IsPublished)
              .OrderByDescending(v => v.Version)
              .Select(v => new VersionViewModel
              {
                  Id = v.Id,
                  Version = v.Version.ToString()
              })
              .First();

            var surveyDetails = new SurveyVersionsDetailsViewModel
            {
                Id = survey.Id,
                Description = survey.Description,
                Name = survey.Name,
                LastVersions = lastPublishedVersion,
                SurveyType = survey.SurveyType.Name
            };


            return surveyDetails;
        }
        public List<SurveyPublicDetailsViewModel> GetPublicDetailsSurveys()
        {
            var surveys = _surveyRepository.GetSurveyVersions().Where(x => x.SurveyVersions.Any(y => y.IsPublished == true));

            if (!surveys.Any())
            {
                return new List<SurveyPublicDetailsViewModel>();
            }

            var surveysDetails = surveys.Select(x => new SurveyPublicDetailsViewModel
            {
                Description = x.Description,
                Id = x.Id,
                IsPublic = x.IsPublic,
                Name = x.Name,
                ContentTag = x.ContentTag
            }).ToList();

            return surveysDetails;
        }
        public SurveyVersion SurveyVersionExist(int surveyVersionId)
        {
            var survey = _surveyVersionRepository.GetAll().FirstOrDefault(x => x.Id == surveyVersionId);

            if (survey == null || survey.IsPublished != true)
            {
                throw new Exception("Survey not found");
            }

            return survey;
        }
        public List<AttachmentsDetailsViewModel> GetSurveyAttachments(int surveyId)
        {
            var attachments = _questionAttachments.GetAttachments().Where(x => x.Question.Section.SurveyVersion.SurveyId == surveyId).Select(x => x.Annex).Distinct().ToList();

            if (!attachments.Any())
            {
                return new List<AttachmentsDetailsViewModel> { };
            }

            var attachmentsDetails = attachments.Select(x => new AttachmentsDetailsViewModel
            {
                Id = x.Id,
                Content = x.Description,
                Name = x.Name
            }).ToList();

            return attachmentsDetails;
        }

        #endregion
    }
}
