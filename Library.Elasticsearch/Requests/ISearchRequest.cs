using Library.Elasticsearch.Expressions;

namespace Library.Elasticsearch.Requests;

public interface ISearchRequest : IElasticRequest
{
    IExpression Expression { get; }
}

public interface ISearchRequest<T> : ISearchRequest
{
}