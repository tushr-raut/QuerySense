using System.Text.Json;
using QuerySenseApp.Application.Evals;

namespace QuerySenseApp.Infrastructure.Evals
{
    /// <summary>Reads the eval cases from Evals/eval-cases.json (copied next to the app on build).</summary>
    public class JsonEvalCaseSource : IEvalCaseSource
    {
        private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
        private readonly string _path = Path.Combine(AppContext.BaseDirectory, "Evals", "eval-cases.json");

        public IReadOnlyList<EvalCase> Load()
        {
            if (!File.Exists(_path))
            {
                throw new FileNotFoundException($"Eval cases file not found: {_path}");
            }

            return JsonSerializer.Deserialize<List<EvalCase>>(File.ReadAllText(_path), Json) ?? new List<EvalCase>();
        }
    }
}
