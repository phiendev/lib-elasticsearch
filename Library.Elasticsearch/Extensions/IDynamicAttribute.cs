namespace Library.Elasticsearch.Extensions;

public interface IDynamicAttribute
{
    (string, object) GetProperty();
}