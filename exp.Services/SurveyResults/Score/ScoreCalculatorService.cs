using exp.Models.ViewModels;
using exp.Services.SurveyResults;
using Microsoft.AspNetCore.Cors.Infrastructure;
using System.Text.Json;



public class ScoreCalculator : ISurveyTypeResult
{
    public string Type => "score";

    private readonly Dictionary<string, ScoreResultViewModel> _cache = new();

    public SurveyExecutionResult Execute(string jsonRules, List<QuestionsResponseViewModel> responses)
    {
        var rules = JsonSerializer.Deserialize<ScoreRuleViewModel>(jsonRules);

        _cache.Clear();

        foreach (var item in rules.Scores)
        {
            CalculateItem(item.Key, rules, responses);
        }

        return new SurveyExecutionResult
        {
            ScoreResults = _cache.Values.ToList()
        };
    }

    private ScoreResultViewModel CalculateItem(string itemId, ScoreRuleViewModel rules, List<QuestionsResponseViewModel> responses)
    {
        if (_cache.TryGetValue(itemId, out var cached))
            return cached;

        if (!rules.Scores.TryGetValue(itemId, out var item))
            throw new Exception($"Item '{itemId}' does not exist in the rules.");

        var method = ScoreMethodFactory.GetMethod(item.Method);

        var values = new List<double>();
        var weights = new List<double>();

        foreach (var input in item.Inputs)
        {
            if (input.Type == "question")
            {
                int qId = int.Parse(input.Id);
                var response = responses.Where(r => int.TryParse(r.Value, out _)).FirstOrDefault(r => r.QuestionId == qId);
                if (response != null)
                {
                    values.Add(int.Parse(response.Value));
                    weights.Add(input.Weight ?? 1);
                }
            }
            else if (input.Type == "item")
            {
                var child = CalculateItem(input.Id, rules, responses);
                values.Add(child.Score);
                weights.Add(input.Weight ?? 1);
            }
        }

        double score = method.Compute(values, weights);

        var result = new ScoreResultViewModel
        {
            Id = itemId,
            Name = item.Name,
            Score = Math.Round(score, rules.Round)
        };

        _cache[itemId] = result;
        return result;
    }
}