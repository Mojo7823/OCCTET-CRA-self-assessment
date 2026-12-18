using exp.Services.SurveyResults.Text;

public class AllCondition : IRuleCondition
{
    private readonly Dictionary<string, int> _conditions;

    public AllCondition(Dictionary<string, int> conditions)
    {
        _conditions = conditions;
    }

    public bool Evaluate(Dictionary<string, int> answers)
    {
        foreach (var c in _conditions)
        {
            if (!answers.TryGetValue(c.Key, out var answer) || answer != c.Value)
                return false;
        }

        return true;
    }
}
public class AnyCondition : IRuleCondition
{
    private readonly Dictionary<string, int> _conditions;

    public AnyCondition(Dictionary<string, int> conditions)
    {
        _conditions = conditions;
    }

    public bool Evaluate(Dictionary<string, int> answers)
    {
        foreach (var c in _conditions)
        {
            if (answers.TryGetValue(c.Key, out var answer) && answer == c.Value)
                return true;
        }

        return false;
    }
}
public class NotCondition : IRuleCondition
{
    private readonly Dictionary<string, int> _conditions;

    public NotCondition(Dictionary<string, int> conditions)
    {
        _conditions = conditions;
    }

    public bool Evaluate(Dictionary<string, int> answers)
    {
        foreach (var c in _conditions)
        {
            if (answers.TryGetValue(c.Key, out var answer) && answer == c.Value)
                return false;
        }

        return true;
    }
}