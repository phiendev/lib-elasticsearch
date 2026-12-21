using Nest;

namespace Library.Elasticsearch.Expressions;

public class OrExpression : Expression
{
    public OrExpression(params IExpression[] expressions) : base(expressions)
    {
    }

    public override QueryContainer GetQuery(string prefix = null) => new BoolQuery
    {
        Should = Expressions.Select(e => e.GetQuery(prefix))
    };
}