using Newtonsoft.Json;

namespace Library.Elasticsearch.Requests;

public class ElasticPropertyMappingRequest
{
    [JsonProperty("tenant")]
    public int? TenantId { get; set; }
    [JsonProperty("code")]
    public string IndexName { get; set; } = null!;
    [JsonProperty("properties")]
    public IEnumerable<ElasticPropertyMapping>? PropertyMappings { get; set; }
}