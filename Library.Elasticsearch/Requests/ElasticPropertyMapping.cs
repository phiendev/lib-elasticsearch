using Newtonsoft.Json;

namespace Library.Elasticsearch.Requests;

public class ElasticPropertyMapping
{
    [JsonProperty("code")]
    public string Property { get; set; }
    [JsonProperty("dataType")]
    public string Type { get; set; }
    [JsonProperty("mapping")]
    public object Mapping { get; set; }
}