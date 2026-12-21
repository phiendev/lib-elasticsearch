using Library.Elasticsearch.Filters;

namespace Library.Elasticsearch.Requests;

public class FilterDocumentRequest
{
    public int CurrentPage { get; set; }
    public int PageSize { get; set; }
    public Payload Payload { get; set; }
}