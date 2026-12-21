using Library.Elasticsearch.Enums;

namespace Library.Elasticsearch.Filters;

public interface IPayload
{
    public FilterType Type { get; set; }

    IPayload GetPayloadData();
}