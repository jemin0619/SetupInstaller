namespace SetupInstaller.Application.Matching;

// Spec keys and group boundaries are defined by the host application.
public sealed record MatchingSpec(IReadOnlyDictionary<string, string> Values);

public sealed record MatchCandidate(
    string Id,
    string Code,
    int Position,
    string Type,
    string UpdateTo,
    string Description);

public sealed record MatchRow(
    string Id,
    string GroupKey,
    string Code,
    int Position,
    string Type,
    MatchCandidate? ExactMatch);

public sealed record DomainKnowledge(string Id, string Description);

public sealed record MatchPrecedent(
    string Id,
    string SpecDescription,
    string Code,
    int Position,
    string Type,
    string SelectedDescription,
    string Reason);

public sealed record RowCandidates(string RowId, IReadOnlyList<MatchCandidate> Candidates);

public sealed record MatchingContext(
    IReadOnlyList<RowCandidates> Rows,
    IReadOnlyList<DomainKnowledge> Knowledge,
    IReadOnlyList<MatchPrecedent> Precedents);

public sealed record MatchingContextQuery(
    MatchingSpec Spec,
    string GroupKey,
    IReadOnlyList<MatchRow> UnmatchedRows,
    IReadOnlyList<MatchRow> RelatedExactMatches);

public sealed record MatchAdviceRequest(
    MatchingSpec Spec,
    string GroupKey,
    IReadOnlyList<MatchRow> Rows,
    IReadOnlyList<MatchRow> RelatedExactMatches,
    MatchingContext Context);

public interface IMatchingContextProvider
{
    Task<MatchingContext> GetAsync(
        MatchingContextQuery query,
        CancellationToken cancellationToken);
}

public interface IMatchingAdvisor
{
    Task<MatchAdviceResponse> AdviseAsync(
        MatchAdviceRequest request,
        CancellationToken cancellationToken);
}

public enum MatchStatus
{
    ExactMatch,
    Suggested,
    NeedsReview,
    ProviderError
}

public sealed record MatchRowResult(
    string RowId,
    MatchStatus Status,
    MatchCandidate? Candidate,
    string Reason,
    IReadOnlyList<string> KnowledgeIds,
    IReadOnlyList<string> PrecedentIds);

// Infrastructure translates expected transport, refusal, and parsing failures to this exception.
public sealed class MatchingProviderException : Exception
{
    public MatchingProviderException(string message, Exception? innerException = null)
        : base(message, innerException) { }
}
