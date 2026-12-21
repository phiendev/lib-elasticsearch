using Abp.Modules;
using Abp.Reflection.Extensions;
using Castle.MicroKernel.Registration;
using Microsoft.Extensions.Configuration;
using Library.Elasticsearch.Configurations;

namespace Library.Elasticsearch;

public class LibraryElasticsearch : AbpModule
{
    public override void PreInitialize()
    {
        var configuration = IocManager.Resolve<IConfiguration>();
        var elasticsearchConfiguration = new ElasticsearchConfiguration();
        configuration.GetSection("Elasticsearch").Bind(elasticsearchConfiguration);

        IocManager.IocContainer
            .Register(Component
                .For<IElasticsearchConfiguration>()
                .Instance(elasticsearchConfiguration)
            );
        IocManager.Register<IElasticsearchManager, ElasticsearchManager>();
    }

    public override void Initialize()
    {
        IocManager.RegisterAssemblyByConvention(typeof(LibraryElasticsearch).GetAssembly());
    }
}
