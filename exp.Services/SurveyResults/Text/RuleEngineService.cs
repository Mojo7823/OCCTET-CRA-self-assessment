using exp.Models.Helpers;
using exp.Models.ViewModels;
using exp.Services.SurveyResults;
using System.Text.Json;


public class RuleEngineService : ISurveyTypeResult
{
    public string Type => "rule_check";
    private readonly IRuleEvaluator _evaluator;

    public RuleEngineService(IRuleEvaluator evaluator)
    {
        _evaluator = evaluator;
    }

    public SurveyExecutionResult Execute(string jsonRules, List<QuestionsResponseViewModel> responses)
    {
        var ruleSet = JsonSerializer.Deserialize<RuleSetViewModel>(jsonRules);
        if (ruleSet == null)
        {
            throw new NotFoundException("Not found json");
        }
        var answers = responses
            .Where(r => int.TryParse(r.Value, out _))
            .ToDictionary(
                r => r.QuestionId,
                r => int.Parse(r.Value)
            );

        var result = _evaluator.Evaluate(ruleSet, answers);
        return new SurveyExecutionResult
        {
            TextResults = result
        };
    }
}