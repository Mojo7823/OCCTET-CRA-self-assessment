using exp.Infrastructure.Entities;
using exp.Models.ViewModels;

namespace exp.Services.Surveys
{
    public interface ISurveyService
    {
        int GetLastVersionId(int surveyId);
        SurveyVersion SurveyVersionExist(int surveyVersionId);
        Survey GetSurveyDetails(int surveyId);
        IQueryable<Survey> GetPublishedSurveys();
        SurveyVersionsDetailsViewModel GetSurvey(int surveyId);
        List<AttachmentsDetailsViewModel> GetSurveyAttachments(int surveyId);
        List<SurveyPublicDetailsViewModel> GetPublicDetailsSurveys();
        List<BaseViewModel> GetPublishedSurveyVersions();
    }
}
