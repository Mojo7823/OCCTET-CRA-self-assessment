using exp.Services.SurveyResults.Score;

public class AverageScoreMethod : IScoreMethod
{
    public double Compute(List<double> values, List<double>? weights = null)
    {
        if (values.Count == 0) return 0;
        if (weights == null) return values.Average();

        double sum = 0;
        double wSum = 0;
        for (int i = 0; i < values.Count; i++)
        {
            sum += values[i] * weights[i];
            wSum += weights[i];
        }
        return sum / wSum;
    }
}