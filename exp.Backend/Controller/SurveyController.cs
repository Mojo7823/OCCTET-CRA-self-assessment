using exp.backend.Auth;
using exp.Infrastructure.Entities;
using exp.Models.ViewModels;
using exp.Services.OrganisationSurveys;
using exp.Services.Surveys;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace exp.Backend.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class SurveyController : ControllerBase
    {
        private readonly IOrganisationSurveyService _organisationSurveyService;
        private readonly ISurveyService _surveyService;

        public SurveyController(IOrganisationSurveyService organisationSurveyService, ISurveyService surveyService)
        {
            _organisationSurveyService = organisationSurveyService;
            _surveyService = surveyService;
        }
        [Authorize(Roles = "Guest")]
        [HttpPost("startSurvey/{surveyId}")]
        public async Task<IActionResult> StartSurvey(int surveyId)
        {
            var organisationId = Convert.ToInt32(User.GetOrganisationID());
            var result = await _organisationSurveyService.StartSurvey(surveyId, organisationId);

            return Ok(result);
        }
        [AllowAnonymous]
        [HttpPost("startPublicSurvey/{surveyVersionId}")]
        public async Task<IActionResult> StartPublicSurvey(int surveyVersionId)
        {
            var result = await _organisationSurveyService.StartPublicSurvey(surveyVersionId);

            return Ok(result);
        }
        [Authorize(Roles = "Guest")]
        [HttpPost("addAnswersQuestion")]
        public async Task<IActionResult> AddAnswersQuestion(AnswersQuestionViewModels answers)
        {
            var organisationId = Convert.ToInt32(User.GetOrganisationID());
            await _organisationSurveyService.AddAnswersQuestion(answers, organisationId);

            return Ok();
        }
        [AllowAnonymous]
        [HttpPost("addPublicAnswersQuestion")]
        public async Task<IActionResult> AddPublicAnswersQuestion(AnswersQuestionViewModels answers)
        {
            await _organisationSurveyService.AddAnswersQuestion(answers, null);

            return Ok();
        }
        [Authorize(Roles = "Guest")]
        [HttpPost("submitSurvey")]
        public async Task<IActionResult> SubmitSurvey(int organisationSurveyId)
        {
            var organisationId = Convert.ToInt32(User.GetOrganisationID());
            await _organisationSurveyService.SubmitSurvey(organisationSurveyId, organisationId);

            return Ok();
        }
        [AllowAnonymous]
        [HttpPost("submitPublicSurvey")]
        public async Task<IActionResult> SubmitPublicSurvey(int organisationSurveyId)
        {
            await _organisationSurveyService.SubmitSurvey(organisationSurveyId, null);

            return Ok();
        }
        [Authorize(Roles = "Guest")]
        [HttpPost("getOrganizationSurveys")]
        public IActionResult GetOrganizationSurveys(PagingFilterViewModel filter)
        {
            var organisationId = Convert.ToInt32(User.GetOrganisationID());
            var result = _organisationSurveyService.GetOrganizationSurveys(filter, organisationId);

            return Ok(result);
        }
        [Authorize(Roles = "Guest")]
        [HttpGet("getSectionProgress")]
        public async Task<IActionResult> GetSectionProgress(int organizationSurveyId)
        {
            var organisationId = Convert.ToInt32(User.GetOrganisationID());
            var result = await _organisationSurveyService.GetSectionProgress(organizationSurveyId, organisationId);

            return Ok(result);
        }
        [AllowAnonymous]
        [HttpGet("getPublicSectionProgress")]
        public async Task<IActionResult> GetPublicSectionProgress(int organizationSurveyId)
        {
            var result = await _organisationSurveyService.GetSectionProgress(organizationSurveyId, null);

            return Ok(result);
        }
        [Authorize(Roles = "Guest")]
        [HttpGet("getOrganizationSurvey")]
        public async Task<IActionResult?> GetOrganizationSurvey(int organizationSurveyId)
        {
            var organisationId = Convert.ToInt32(User.GetOrganisationID());
            var result = await _organisationSurveyService.GetOrganizationSurvey(organizationSurveyId, organisationId);

            return Ok(result);
        }
        [Authorize(Roles = "Guest")]
        [HttpGet("getCollectDataOrganizationSurvey")]
        public async Task<IActionResult?> GetCollectDataOrganizationSurvey(int organizationSurveyId)
        {
            var organisationId = Convert.ToInt32(User.GetOrganisationID());
            var result = await _organisationSurveyService.GetCollectDataOrganizationSurvey(organisationId);

            return Ok(result);
        }
        [AllowAnonymous]
        [HttpGet("getOrganizationPublicSurvey")]
        public async Task<IActionResult> GetOrganizationPublicSurvey(int organizationSurveyId)
        {
            var result = await _organisationSurveyService.GetOrganizationSurvey(organizationSurveyId, null, false);

            return Ok(result);
        }
        [Authorize(Roles = "Guest")]
        [HttpGet("getScoreSurveyReports")]
        public async Task<IActionResult> GetScoreSurveyReports(int organisationSurveyId)
        {
            var organisationId = Convert.ToInt32(User.GetOrganisationID());
            var result = await _organisationSurveyService.GetScoreSurveyReports(organisationSurveyId, organisationId);

            return Ok(result);
        }
        [HttpGet("getScorePublicSurveyReports")]
        public async Task<IActionResult> GetScorePublicSurveyReports(int organisationSurveyId)
        {
            var result = await _organisationSurveyService.GetScoreSurveyReports(organisationSurveyId, null);

            return Ok(result);
        }
        [Authorize(Roles = "Guest")]
        [HttpGet("getHistorySurvey")]
        public IActionResult GetHistorySurvey(int surveyId)
        {
            var organisationId = Convert.ToInt32(User.GetOrganisationID());
            var result = _organisationSurveyService.GetHistorySurvey(surveyId, organisationId);

            return Ok(result);
        }
        [AllowAnonymous]
        [HttpGet("getSurveyAttachments")]
        public IActionResult GetSurveyAttachments(int surveyId)
        {
            var result = _surveyService.GetSurveyAttachments(surveyId);

            return Ok(result);
        }
        [AllowAnonymous]
        [HttpGet("getPublicDetailsSurveys")]
        public IActionResult GetPublicDetailsSurveys()
        {
            var result = _surveyService.GetPublicDetailsSurveys();

            return Ok(result);
        }
        [AllowAnonymous]
        [HttpGet("getLastVersionId")]
        public IActionResult GetAwarenessLastVersionId(int surveyId)
        {
            var result = _surveyService.GetLastVersionId(surveyId);

            return Ok(result);
        }
        [Authorize(Roles = ("Admin,Raports Viewer"))]
        [HttpGet("getPublishedSurveyVersions")]
        public IActionResult GetPublishedSurveyVersions()
        {
            var result = _surveyService.GetPublishedSurveyVersions();

            return Ok(result);
        }
    }
}
