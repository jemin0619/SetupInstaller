using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using SetupInstaller.Application.Matching;

namespace SetupInstaller.Tests.Application;

public class MatchRowsUseCaseTests
{
    private static readonly MatchingSpec Spec = new(new Dictionary<string, string> { ["doors"] = "2" });
    private static readonly MatchCandidate Candidate = new("c1", "Door1", 1, "T1", "right", "Right door");
    private static MatchRow Row(string id, string group = "doors", MatchCandidate? exact = null) =>
        new(id, group, "Door2", 1, "T1", exact);

    private static MatchingContext Context(MatchingContextQuery query) => new(
        query.UnmatchedRows.Select(r => new RowCandidates(r.Id, [Candidate])).ToArray(),
        [new DomainKnowledge("rule-1", "Door rule")],
        [new MatchPrecedent("case-1", "2 doors", "Door2", 1, "T1", "Right door", "Door rule")]);

    private static MatchAdviceResponse Response(MatchAdviceRequest request) => new()
    {
        Results = request.Rows.Select(r => (MatchAdviceItem?)new MatchAdviceItem
        {
            RowId = r.Id, Decision = "suggested", CandidateId = "c1", Reason = "Prior case",
            KnowledgeIds = ["rule-1"], PrecedentIds = ["case-1"]
        }).ToList()
    };

    [Fact]
    public async Task ExecuteAsync_GroupsAndChunksUnmatchedRows_PreservesExactMatchesAndOrder()
    {
        var provider = new Mock<IMatchingContextProvider>();
        var advisor = new Mock<IMatchingAdvisor>();
        var requests = new List<MatchAdviceRequest>();
        provider.Setup(p => p.GetAsync(It.IsAny<MatchingContextQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((MatchingContextQuery q, CancellationToken _) => Context(q));
        advisor.Setup(a => a.AdviseAsync(It.IsAny<MatchAdviceRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((MatchAdviceRequest r, CancellationToken _) =>
            {
                requests.Add(r);
                return Response(r);
            });
        var useCase = new MatchRowsUseCase(provider.Object, advisor.Object, NullLogger<MatchRowsUseCase>.Instance, 2);
        var rows = new[] { Row("exact", exact: Candidate), Row("1"), Row("2"), Row("3"), Row("4", "other") };

        var result = await useCase.ExecuteAsync(Spec, rows);

        result.Select(r => r.RowId).Should().Equal("exact", "1", "2", "3", "4");
        result[0].Status.Should().Be(MatchStatus.ExactMatch);
        result.Skip(1).Should().OnlyContain(r => r.Status == MatchStatus.Suggested && r.Candidate == Candidate);
        requests.Select(r => r.Rows.Count).Should().Equal(2, 1, 1);
        requests[0].RelatedExactMatches.Select(r => r.Id).Should().Equal("exact");
        requests[2].RelatedExactMatches.Should().BeEmpty();
        result[1].KnowledgeIds.Should().Equal("rule-1");
    }

    [Fact]
    public async Task ExecuteAsync_NoCandidates_DoesNotCallAdvisor()
    {
        var provider = new Mock<IMatchingContextProvider>();
        provider.Setup(p => p.GetAsync(It.IsAny<MatchingContextQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((MatchingContextQuery q, CancellationToken _) =>
                new MatchingContext(q.UnmatchedRows.Select(r => new RowCandidates(r.Id, [])).ToArray(), [], []));
        var advisor = new Mock<IMatchingAdvisor>(MockBehavior.Strict);
        var useCase = new MatchRowsUseCase(provider.Object, advisor.Object, NullLogger<MatchRowsUseCase>.Instance, 10);

        var result = await useCase.ExecuteAsync(Spec, [Row("1")]);

        result.Single().Status.Should().Be(MatchStatus.NeedsReview);
        advisor.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task ExecuteAsync_500Rows_UsesBatchesRatherThanOneCallPerRow()
    {
        var provider = new Mock<IMatchingContextProvider>();
        provider.Setup(p => p.GetAsync(It.IsAny<MatchingContextQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((MatchingContextQuery q, CancellationToken _) => Context(q));
        var advisor = new Mock<IMatchingAdvisor>();
        advisor.Setup(a => a.AdviseAsync(It.IsAny<MatchAdviceRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((MatchAdviceRequest r, CancellationToken _) => Response(r));
        var useCase = new MatchRowsUseCase(provider.Object, advisor.Object, NullLogger<MatchRowsUseCase>.Instance, 50);

        var result = await useCase.ExecuteAsync(Spec, Enumerable.Range(0, 500).Select(i => Row(i.ToString())).ToArray());

        result.Should().HaveCount(500);
        result.Should().OnlyContain(r => r.Status == MatchStatus.Suggested);
        advisor.Verify(a => a.AdviseAsync(It.IsAny<MatchAdviceRequest>(), It.IsAny<CancellationToken>()), Times.Exactly(10));
    }

    [Fact]
    public async Task ExecuteAsync_AdvisorError_IsReportedForBatchAndNextBatchContinues()
    {
        var provider = new Mock<IMatchingContextProvider>();
        provider.Setup(p => p.GetAsync(It.IsAny<MatchingContextQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((MatchingContextQuery q, CancellationToken _) => Context(q));
        var advisor = new Mock<IMatchingAdvisor>();
        advisor.Setup(a => a.AdviseAsync(It.IsAny<MatchAdviceRequest>(), It.IsAny<CancellationToken>()))
            .Returns((MatchAdviceRequest r, CancellationToken _) => r.Rows[0].Id == "1"
                ? Task.FromException<MatchAdviceResponse>(new MatchingProviderException("Unavailable"))
                : Task.FromResult(Response(r)));
        var useCase = new MatchRowsUseCase(provider.Object, advisor.Object, NullLogger<MatchRowsUseCase>.Instance, 1);

        var result = await useCase.ExecuteAsync(Spec, [Row("1"), Row("2")]);

        result.Select(r => r.Status).Should().Equal(MatchStatus.ProviderError, MatchStatus.Suggested);
    }

    [Theory]
    [InlineData("unknown_candidate")]
    [InlineData("duplicate_row")]
    [InlineData("unknown_source")]
    [InlineData("invalid_decision")]
    [InlineData("missing_row")]
    public async Task ExecuteAsync_InvalidResponse_FailsOnlyAffectedBatch(string problem)
    {
        var provider = new Mock<IMatchingContextProvider>();
        provider.Setup(p => p.GetAsync(It.IsAny<MatchingContextQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((MatchingContextQuery q, CancellationToken _) => Context(q));
        var advisor = new Mock<IMatchingAdvisor>();
        advisor.Setup(a => a.AdviseAsync(It.IsAny<MatchAdviceRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((MatchAdviceRequest r, CancellationToken _) =>
            {
                var response = Response(r);
                if (r.Rows[0].Id != "1") return response;
                var first = response.Results![0]!;
                response.Results[0] = new MatchAdviceItem
                {
                    RowId = first.RowId,
                    Decision = problem == "invalid_decision" ? "invented" : first.Decision,
                    CandidateId = problem == "unknown_candidate" ? "unknown" : first.CandidateId,
                    Reason = first.Reason,
                    KnowledgeIds = problem == "unknown_source" ? ["missing"] : first.KnowledgeIds,
                    PrecedentIds = first.PrecedentIds
                };
                if (problem == "duplicate_row") response.Results[1] = response.Results[0];
                if (problem == "missing_row") response.Results.RemoveAt(1);
                return response;
            });
        var useCase = new MatchRowsUseCase(provider.Object, advisor.Object, NullLogger<MatchRowsUseCase>.Instance, 2);

        var result = await useCase.ExecuteAsync(Spec, [Row("1"), Row("2"), Row("3")]);

        result.Select(r => r.Status).Should().Equal(MatchStatus.ProviderError, MatchStatus.ProviderError, MatchStatus.Suggested);
        result.Take(2).Should().OnlyContain(r => r.Candidate == null);
    }

    [Fact]
    public async Task ExecuteAsync_ReviewResponse_ReturnsNoCandidate()
    {
        var provider = new Mock<IMatchingContextProvider>();
        provider.Setup(p => p.GetAsync(It.IsAny<MatchingContextQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((MatchingContextQuery q, CancellationToken _) => Context(q));
        var advisor = new Mock<IMatchingAdvisor>();
        advisor.Setup(a => a.AdviseAsync(It.IsAny<MatchAdviceRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new MatchAdviceResponse { Results = [new MatchAdviceItem
            {
                RowId = "1", Decision = "needs_review", CandidateId = null, Reason = "Ambiguous",
                KnowledgeIds = [], PrecedentIds = []
            }] });
        var useCase = new MatchRowsUseCase(provider.Object, advisor.Object, NullLogger<MatchRowsUseCase>.Instance, 10);

        var result = await useCase.ExecuteAsync(Spec, [Row("1")]);

        result.Single().Status.Should().Be(MatchStatus.NeedsReview);
        result.Single().Candidate.Should().BeNull();
    }

    [Fact]
    public async Task ExecuteAsync_IncompleteContext_ThrowsInsteadOfTreatingItAsNoCandidates()
    {
        var provider = new Mock<IMatchingContextProvider>();
        provider.Setup(p => p.GetAsync(It.IsAny<MatchingContextQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new MatchingContext([], [], []));
        var useCase = new MatchRowsUseCase(provider.Object, Mock.Of<IMatchingAdvisor>(), NullLogger<MatchRowsUseCase>.Instance, 10);

        var act = () => useCase.ExecuteAsync(Spec, [Row("1")]);
        await act.Should().ThrowAsync<InvalidOperationException>();
    }

    [Fact]
    public async Task ExecuteAsync_AdvisorFailure_DoesNotHideCancellation()
    {
        var provider = new Mock<IMatchingContextProvider>();
        provider.Setup(p => p.GetAsync(It.IsAny<MatchingContextQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((MatchingContextQuery q, CancellationToken _) => Context(q));
        var advisor = new Mock<IMatchingAdvisor>();
        advisor.Setup(a => a.AdviseAsync(It.IsAny<MatchAdviceRequest>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new OperationCanceledException());
        var useCase = new MatchRowsUseCase(provider.Object, advisor.Object, NullLogger<MatchRowsUseCase>.Instance, 10);

        var act = () => useCase.ExecuteAsync(Spec, [Row("1")]);
        await act.Should().ThrowAsync<OperationCanceledException>();
    }

    [Fact]
    public void Deserialize_RequiresFieldsAndRejectsUnknownFields()
    {
        var valid = """{"results":[{"row_id":"1","decision":"needs_review","candidate_id":null,"reason":"ambiguous","knowledge_ids":[],"precedent_ids":[]}]}""";
        MatchAdviceJson.Deserialize(valid).Results.Should().ContainSingle();
        Action missing = () => MatchAdviceJson.Deserialize("""{"results":[{"row_id":"1"}]}""");
        Action extra = () => MatchAdviceJson.Deserialize("""{"results":[],"extra":1}""");
        missing.Should().Throw<MatchingProviderException>();
        extra.Should().Throw<MatchingProviderException>();
    }
}
