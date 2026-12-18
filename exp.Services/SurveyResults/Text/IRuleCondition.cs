namespace exp.Services.SurveyResults.Text
{
    public interface IRuleCondition
    {
        bool Evaluate(Dictionary<string, int> answers);
    }
}
