using exp.Models.ViewModels;

namespace exp.Services.OrganisationSurveys
{
    public interface IOrganisationSurveyService
    {
        Task<int> StartSurvey(int surveyId, int organisationId);
        Task<int> StartPublicSurvey(int surveyVersionId);
        PagingViewModel<GroupedSurveyDetailsViewModel> GetOrganizationSurveys(PagingFilterViewModel filter, int organisationId);
        PagingViewModel<GroupedSurveyAdmDetailsViewModel> GetOrganizationSurveysForAdm(FilterPagingSurveyAdmViewModel filter);
        //Task<List<SurveySectionStatusViewModel>> GetSection(int organisationSurveyId, int? organisationId);
        Task<SurveyResponseDetailsViewModel> GetOrganizationSurvey(int organizationSurveyId, int? organisationId = null, bool forAdm = false);
        Task<CollectionSurveyDetailsViewModel> GetCollectDataOrganizationSurvey(int organisationId);
        Task<List<SurveySectionStatusViewModel>> GetSectionProgress(int organisationSurveyId, int? organisationId);
        Task<MaturityReportsViewModel> GetScoreSurveyReports(int organisationSurveyId, int? organisationId);
        Task<MaturityReportsViewModel> GetScoreSurveyReports(int organisationSurveyId);
        SurveyDetailsViewModel? GetHistorySurveyAdm(int organisationId, int surveyId);
        SurveyDetailsViewModel? GetHistorySurvey(int surveyId, int organizationId);
        Task AddAnswersQuestion(AnswersQuestionViewModels answers, int? organisationId);
        Task AddOrganizationAtSurvey(int organizationId, int organizationSurveyId);
        Task SubmitSurvey(int organisationSurveyId, int? organisationId);
    }
}
