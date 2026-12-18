using exp.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace exp.Services.SurveyResults
{
    public interface ISurveyTypeResult
    {
        string Type { get; }
        SurveyExecutionResult Execute(string jsonRules, List<QuestionsResponseViewModel> responses);
    }
}
