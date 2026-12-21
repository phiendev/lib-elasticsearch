using Microsoft.Extensions.Configuration;
using Library.Elasticsearch.Configurations;
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.Modularity;

namespace Library.Elasticsearch;

public class LibraryElasticsearch : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        var configuration = context.Services.GetConfiguration();
        var elasticsearchConfiguration = new ElasticsearchConfiguration();
        configuration.GetSection("Elasticsearch").Bind(elasticsearchConfiguration);
        
        context.Services.AddSingleton<IElasticsearchConfiguration>(elasticsearchConfiguration);
        
        context.Services.AddTransient<IElasticsearchManager, ElasticsearchManager>();
    }
}
