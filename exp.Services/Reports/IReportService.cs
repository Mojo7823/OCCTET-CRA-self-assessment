using exp.Models.ViewModels;

namespace exp.Services.Reports
{
    public interface IReportService
    {
        OrganisationsOnCountriesViewModel GetOrganisationsOnCountries(ReportFilterViewModel filter);
        List<BaseReportViewModel> GetOrganizationsRegistersOnTime(ReportFilterViewModel filter);
        List<BaseReportViewModel> GetOrganizationsBySize(ReportFilterViewModel filter);
        List<BaseReportViewModel> GetTopRegisteredSectors(ReportFilterViewModel filter);
        MaturityReportsViewModel GetMaturityCategories(ReportFilterViewModel filter);
        List<BaseReportViewModel> GetAwarenessofTheCRA(ReportFilterViewModel filter);
        List<BaseReportViewModel> GetOrganisationCRARegulationApply(ReportFilterViewModel filter);
        List<BaseReportViewModel> GetAwarenessSurveyReport(ReportFilterViewModel filter);
        Task<List<CollectionQuestionReportViewModel>> GetCollectionSurveyReport(ReportFilterViewModel filter);
    }
}
