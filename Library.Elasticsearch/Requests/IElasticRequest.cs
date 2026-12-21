namespace Library.Elasticsearch.Requests;

public interface IElasticRequest
{
    public int? TenantId { get; set; }
}