using ECommerce.Domain.Specifications;
using System.Linq.Expressions;

namespace ECommerce.UseCases.Specifications.Orders
{
    public sealed class OrderSpecificationBuilder<T> : SpecificationBuilder<T>, IOrderSpecificationBuilder<T>
    {

        internal OrderSpecificationBuilder(Specification<T> specification) : base(specification)
        {
        }
        public IOrderSpecificationBuilder<T> ThenBy(Expression<Func<T, object?>> orderByExpression)
        {
            _specification.AddOrder(new OrderExpressionInfo<T>(orderByExpression, OrderType.ThenBy));
            return this;
        }
        public IOrderSpecificationBuilder<T> ThenByDescending(Expression<Func<T, object?>> orderByDescendingExpression)
        {
            _specification.AddOrder(new OrderExpressionInfo<T>(orderByDescendingExpression, OrderType.ThenByDescending));
            return this;
        }


    }
}
