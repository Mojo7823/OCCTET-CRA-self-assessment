using exp.Models.ViewModels;

public interface IRuleEvaluator
{
    List<ResultViewModel> Evaluate(RuleSetViewModel ruleSet, Dictionary<int, int> answers);
}

public class RuleEvaluator : IRuleEvaluator
{
    public List<ResultViewModel> Evaluate(RuleSetViewModel ruleSet, Dictionary<int, int> answers)
    {
        if (ruleSet.Rules == null || !ruleSet.Rules.Any())
            return ruleSet.DefaultResults;

        foreach (var rule in ruleSet.Rules)
        {
            if (IsRuleMatch(rule, answers))
                return rule.Results;
        }

        return ruleSet.DefaultResults;
    }

    private bool IsRuleMatch(RuleViewModel rule, Dictionary<int, int> answers)
    {
        if (rule.Conditions == null || !rule.Conditions.Any())
            return false;

        return rule.Operator?.ToUpper() switch
        {
            "AND" => rule.Conditions.All(c => MatchCondition(c, answers)),
            "OR" => rule.Conditions.Any(c => MatchCondition(c, answers)),
            _ => false
        };
    }

    private bool MatchCondition(RuleConditionViewModel condition, Dictionary<int, int> answers)
    {
        return answers.TryGetValue(condition.QuestionId, out var answerId)
               && answerId == condition.AnswerId;
    }
}