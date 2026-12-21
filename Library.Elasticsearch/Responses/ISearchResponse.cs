using Newtonsoft.Json;
using Library.Elasticsearch.Documents;

namespace Library.Elasticsearch.Responses;

public interface ISearchResponse<out TDoc> : IElasticResponse where TDoc : IElasticNestedEntity
{
    [JsonIgnore]
    string ScrollId { get; }
    long Total { get; }

    IEnumerable<TDoc> Documents { get; }
}