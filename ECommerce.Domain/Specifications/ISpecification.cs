
using System.Linq.Expressions;

namespace ECommerce.Domain.Specifications
{
    public interface ISpecification<T> 
    {
        //Where expressions to filter the data based on certain conditions(product => product.price >10)
        IReadOnlyList<Expression<Func<T, bool>>> WhereExpressions { get; }

        //Include expressions to include related entities in the query(product => product.Category)
        IReadOnlyList<Expression<Func<T, object>>> Includes { get; }

        //Then include expressions to include related entities in the query(product => product.Category.SubCategory)
        IReadOnlyList<IncludeExpressionInfo> IncludesExpressions { get; }

        //Order by expressions to sort the data based on certain properties(product => product.price)
        IReadOnlyList<OrderExpressionInfo<T>> OrderExpressions { get; }

        int? Skip { get; }

        int? Take { get; }

        bool IsPagingEnabled { get; }
        bool IsTrackingEnabled { get; }

    }


    public interface ISpecification<T, TResult> : ISpecification<T> 
    {
        Expression<Func<T, TResult>>? Selector { get; }
        Expression<Func<T,IEnumerable<TResult>>>? SelectorMany { get; }
    }
}
