using Nest;

namespace Library.Elasticsearch.Expressions;

public interface IExpression
{
    QueryContainer GetQuery(string prefix = null);
}