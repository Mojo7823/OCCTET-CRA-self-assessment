using exp.Services.SurveyResults.Score;

public static class ScoreMethodFactory
{
    public static IScoreMethod GetMethod(string method)
    {
        return method.ToLower() switch
        {
            "average" => new AverageScoreMethod(),
            _ => throw new NotImplementedException($"Method '{method}' not implemented")
        };
    }
}