using Library.Elasticsearch.Expressions;

namespace Library.Elasticsearch.Filters;

public interface IFilter : IExpression
{
    string Field { get; }

    object[] Value { get; }
}