namespace exp.Services.SurveyResults
{
    public class SurveyResultResolver
    {
        private readonly IEnumerable<ISurveyTypeResult> _strategies;

        public SurveyResultResolver(IEnumerable<ISurveyTypeResult> strategies)
        {
            _strategies = strategies;
        }

        public ISurveyTypeResult Resolve(string type)
        {
            return _strategies.First(s =>
                s.Type.Equals(type, StringComparison.OrdinalIgnoreCase));
        }
    }
}
