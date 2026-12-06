using Microsoft.Extensions.Logging;

namespace SetupInstaller.Application.Matching;

public sealed class MatchRowsUseCase
{
    private readonly IMatchingContextProvider _contextProvider;
    private readonly IMatchingAdvisor _advisor;
    private readonly ILogger<MatchRowsUseCase> _logger;
    private readonly int _maxRowsPerRequest;

    public MatchRowsUseCase(
        IMatchingContextProvider contextProvider,
        IMatchingAdvisor advisor,
        ILogger<MatchRowsUseCase> logger,
        int maxRowsPerRequest)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxRowsPerRequest);
        _contextProvider = contextProvider;
        _advisor = advisor;
        _logger = logger;
        _maxRowsPerRequest = maxRowsPerRequest;
    }

    public async Task<IReadOnlyList<MatchRowResult>> ExecuteAsync(
        MatchingSpec spec,
        IReadOnlyList<MatchRow> rows,
        CancellationToken cancellationToken = default)
    {
        if (rows.Any(r => string.IsNullOrWhiteSpace(r.Id) || string.IsNullOrWhiteSpace(r.GroupKey)) ||
            rows.Select(r => r.Id).Distinct(StringComparer.Ordinal).Count() != rows.Count)
            throw new ArgumentException("Row IDs must be unique and row IDs and group keys must be nonempty.", nameof(rows));

        var results = new Dictionary<string, MatchRowResult>(StringComparer.Ordinal);
        foreach (var group in rows.GroupBy(r => r.GroupKey, StringComparer.Ordinal))
        {
            cancellationToken.ThrowIfCancellationRequested();
            var exact = group.Where(r => r.ExactMatch is not null).ToArray();
            foreach (var row in exact)
                results.Add(row.Id, new(row.Id, MatchStatus.ExactMatch, row.ExactMatch,
                    "Existing exact match.", [], []));

            foreach (var batch in group.Where(r => r.ExactMatch is null).Chunk(_maxRowsPerRequest))
            {
                cancellationToken.ThrowIfCancellationRequested();
                var context = await _contextProvider.GetAsync(
                    new MatchingContextQuery(spec, group.Key, batch, exact), cancellationToken);
                var candidatesByRow = ValidateContext(batch, context);

                var requestRows = new List<MatchRow>();
                foreach (var row in batch)
                {
                    if (candidatesByRow[row.Id].Count == 0)
                        results.Add(row.Id, new(row.Id, MatchStatus.NeedsReview, null,
                            "No candidates found.", [], []));
                    else
                        requestRows.Add(row);
                }

                if (requestRows.Count == 0)
                    continue;

                var requestedIds = requestRows.Select(r => r.Id).ToHashSet(StringComparer.Ordinal);
                var requestContext = context with
                {
                    Rows = context.Rows.Where(r => requestedIds.Contains(r.RowId)).ToArray()
                };
                try
                {
                    var response = await _advisor.AdviseAsync(
                        new MatchAdviceRequest(spec, group.Key, requestRows, exact, requestContext),
                        cancellationToken);
                    var batchResults = ValidateResponse(requestRows, candidatesByRow, requestContext, response);
                    foreach (var result in batchResults)
                        results.Add(result.RowId, result);
                }
                catch (MatchingProviderException)
                {
                    _logger.LogWarning("Matching advisor failed for a batch of {Count} rows.", requestRows.Count);
                    foreach (var row in requestRows)
                        results.Add(row.Id, new(row.Id, MatchStatus.ProviderError, null,
                            "Matching advisor failed; manual review is required.", [], []));
                }
            }
        }

        return rows.Select(r => results[r.Id]).ToArray();
    }

    private static Dictionary<string, IReadOnlyList<MatchCandidate>> ValidateContext(
        IReadOnlyList<MatchRow> rows, MatchingContext context)
    {
        var rowIds = rows.Select(r => r.Id).ToHashSet(StringComparer.Ordinal);
        if (context is null || context.Rows is null || context.Knowledge is null || context.Precedents is null ||
            context.Rows.Any(r => r is null || string.IsNullOrWhiteSpace(r.RowId) ||
                r.Candidates is null || !rowIds.Contains(r.RowId)) ||
            context.Rows.Count != rows.Count ||
            context.Rows.Select(r => r.RowId).Distinct(StringComparer.Ordinal).Count() != rows.Count ||
            context.Rows.Any(r => r.Candidates.Any(c => c is null || string.IsNullOrWhiteSpace(c.Id)) ||
                r.Candidates.Select(c => c.Id).Distinct(StringComparer.Ordinal).Count() != r.Candidates.Count) ||
            context.Knowledge.Any(k => k is null || string.IsNullOrWhiteSpace(k.Id)) ||
            context.Knowledge.Select(k => k.Id).Distinct(StringComparer.Ordinal).Count() != context.Knowledge.Count ||
            context.Precedents.Any(p => p is null || string.IsNullOrWhiteSpace(p.Id)) ||
            context.Precedents.Select(p => p.Id).Distinct(StringComparer.Ordinal).Count() != context.Precedents.Count)
            throw new InvalidOperationException("The matching context provider returned invalid or incomplete data.");

        return context.Rows.ToDictionary(r => r.RowId, r => r.Candidates, StringComparer.Ordinal);
    }

    private static IReadOnlyList<MatchRowResult> ValidateResponse(
        IReadOnlyList<MatchRow> rows,
        Dictionary<string, IReadOnlyList<MatchCandidate>> candidatesByRow,
        MatchingContext context,
        MatchAdviceResponse response)
    {
        var rowIds = rows.Select(r => r.Id).ToHashSet(StringComparer.Ordinal);
        var knowledgeIds = context.Knowledge.Select(k => k.Id).ToHashSet(StringComparer.Ordinal);
        var precedentIds = context.Precedents.Select(p => p.Id).ToHashSet(StringComparer.Ordinal);
        var seen = new HashSet<string>(StringComparer.Ordinal);
        var results = new List<MatchRowResult>();

        if (response?.Results is null || response.Results.Count != rows.Count)
            throw new MatchingProviderException("The matching response has missing or extra results.");

        foreach (var item in response.Results)
        {
            if (item is null || string.IsNullOrWhiteSpace(item.RowId) ||
                !rowIds.Contains(item.RowId) || !seen.Add(item.RowId) ||
                string.IsNullOrWhiteSpace(item.Reason) ||
                item.KnowledgeIds is null || item.PrecedentIds is null ||
                item.KnowledgeIds.Any(id => id is null || !knowledgeIds.Contains(id)) ||
                item.PrecedentIds.Any(id => id is null || !precedentIds.Contains(id)))
                throw new MatchingProviderException("The matching response contains invalid row or source references.");

            MatchCandidate? candidate = null;
            MatchStatus status;
            if (item.Decision == "suggested" && !string.IsNullOrWhiteSpace(item.CandidateId))
            {
                candidate = candidatesByRow[item.RowId].SingleOrDefault(c => c.Id == item.CandidateId)
                    ?? throw new MatchingProviderException("The matching response references an unknown candidate.");
                status = MatchStatus.Suggested;
            }
            else if (item.Decision == "needs_review" && item.CandidateId is null)
                status = MatchStatus.NeedsReview;
            else
                throw new MatchingProviderException("The matching response contains an invalid decision.");

            results.Add(new(item.RowId, status, candidate, item.Reason,
                item.KnowledgeIds.Select(id => id!).ToArray(),
                item.PrecedentIds.Select(id => id!).ToArray()));
        }

        return results;
    }
}
