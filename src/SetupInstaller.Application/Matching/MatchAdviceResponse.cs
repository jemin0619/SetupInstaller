using System.Text.Json;
using System.Text.Json.Serialization;

namespace SetupInstaller.Application.Matching;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed class MatchAdviceResponse
{
    [JsonPropertyName("results")]
    [JsonRequired]
    public List<MatchAdviceItem?>? Results { get; init; }
}

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed class MatchAdviceItem
{
    [JsonPropertyName("row_id")]
    [JsonRequired]
    public string? RowId { get; init; }

    [JsonPropertyName("decision")]
    [JsonRequired]
    public string? Decision { get; init; }

    [JsonPropertyName("candidate_id")]
    [JsonRequired]
    public string? CandidateId { get; init; }

    [JsonPropertyName("reason")]
    [JsonRequired]
    public string? Reason { get; init; }

    [JsonPropertyName("knowledge_ids")]
    [JsonRequired]
    public List<string?>? KnowledgeIds { get; init; }

    [JsonPropertyName("precedent_ids")]
    [JsonRequired]
    public List<string?>? PrecedentIds { get; init; }
}

public static class MatchAdviceJson
{
    public const string SchemaName = "match_advice";

    public const string Schema = """
        {
          "type": "object",
          "properties": {
            "results": {
              "type": "array",
              "items": {
                "type": "object",
                "properties": {
                  "row_id": { "type": "string" },
                  "decision": { "type": "string", "enum": ["suggested", "needs_review"] },
                  "candidate_id": { "type": ["string", "null"] },
                  "reason": { "type": "string" },
                  "knowledge_ids": { "type": "array", "items": { "type": "string" } },
                  "precedent_ids": { "type": "array", "items": { "type": "string" } }
                },
                "required": ["row_id", "decision", "candidate_id", "reason", "knowledge_ids", "precedent_ids"],
                "additionalProperties": false
              }
            }
          },
          "required": ["results"],
          "additionalProperties": false
        }
        """;

    public static MatchAdviceResponse Deserialize(string json)
    {
        try
        {
            return JsonSerializer.Deserialize<MatchAdviceResponse>(json)
                ?? throw new JsonException("The response is null.");
        }
        catch (JsonException ex)
        {
            throw new MatchingProviderException("Invalid matching response JSON.", ex);
        }
    }
}
