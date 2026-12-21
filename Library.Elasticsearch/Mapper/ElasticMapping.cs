using System.Reflection;
using Nest;

namespace Library.Elasticsearch.Mapper;

public static class ElasticMapping
{
    private static readonly object SearchProperty = new
    {
        type = "text",
        analyzer = "edge_500_gram_analyzer",
        search_analyzer = "accents"
    };

    public static object Get(MemberInfo type, string property)
    {
        var entityType = type.GetCustomAttribute<ElasticsearchTypeAttribute>()?.RelationName;
        switch (entityType)
        {
            case "order":
                switch (property)
                {
                    
                }
                break;
        }
        return null;
    }
}