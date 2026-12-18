using System.Linq.Expressions;

namespace ECommerce.UseCases.Specifications.Orders
{
    public interface IOrderSpecificationBuilder<T> : ISpecificationBuilder<T>
    {
        IOrderSpecificationBuilder<T> ThenBy(Expression<Func<T, object?>> orderByExpression);
        IOrderSpecificationBuilder<T> ThenByDescending(Expression<Func<T, object?>> orderByDescendingExpression);
    }

    public interface IOrderSpecificationBuilder<T, TResult> : ISpecificationBuilder<T, TResult>
    {
        IOrderSpecificationBuilder<T, TResult> ThenBy(Expression<Func<T, object?>> orderByExpression);
        IOrderSpecificationBuilder<T, TResult> ThenByDescending(Expression<Func<T, object?>> orderByDescendingExpression);
    }








}
