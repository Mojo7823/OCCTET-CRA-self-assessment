namespace exp.Services.SurveyResults.Score
{
    public interface IScoreMethod
    {
        double Compute(List<double> values, List<double>? weights = null);
    }
}
