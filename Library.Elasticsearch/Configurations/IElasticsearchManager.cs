using System.Linq.Expressions;
using Nest;

namespace Library.Elasticsearch.Configurations;

public interface IElasticsearchManager
{
    IElasticsearchManager Map<TDoc>(IElasticClient client, IEnumerable<int?> tenantIds) where TDoc : class;

    Task BuildAsync();
    
    IElasticClient CreateClient();

    IElasticsearchManager Map<TDoc>(string indexName, Expression<Func<TDoc, object>> property) where TDoc : class;

    IElasticsearchManager Map<TDoc>(string indexName, string property) where TDoc : class;
        
    IElasticsearchManager MapDocuments();
}