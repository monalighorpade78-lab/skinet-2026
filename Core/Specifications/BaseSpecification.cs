
using System;
using System.Linq.Expressions;
using Core.Interfaces;
using Core.Entities;

namespace Core.Specifications;

public class BaseSpecification<T> : ISpecification<T> where T : BaseEntity
{
    public BaseSpecification(Expression<Func<T, bool>> criteria)
    {
        Criteria = criteria;
    }

    public Expression<Func<T, bool>> Criteria { get; }

    public Expression<Func<T, Object>>? OrderBy { get; private set; }

    public Expression<Func<T, Object>>? OrderByDescending { get; private set;}

    public bool IsDistinct {get; private set;}

    public int Take {get; private set;}

    public int Skip  {get; private set;}

    public bool IsPagingEnabled {get; private set;}

    public IQueryable<T> ApplyCriteria(IQueryable<T> query)
    {
        if (Criteria != null)
        {
            query = query.Where(Criteria);
        }
        return query;
    }

    protected void AddOrderBy(Expression<Func<T, Object>> orderByExpression)
    {
        OrderBy = orderByExpression;
    }

    protected void AddOrderByDescending(Expression<Func<T, Object>> orderByDescExpression)
    {
        OrderByDescending = orderByDescExpression;
    }

    protected void ApplyDistinct()
    {
        IsDistinct = true;
    }

    protected void ApplyPaging(int skip, int take)
    {
        Skip = skip;
        Take = take;
        IsPagingEnabled = true;
    }
}

public class BaseSpecification<T, TResult>(Expression<Func<T, bool>> criteria) : BaseSpecification<T>(criteria), ISpecification<T, TResult> where T : BaseEntity
{ 
    protected BaseSpecification() : this(null!) {}
    public Expression<Func<T, TResult>>? Select {get; private set;}

    protected void AddSelect(Expression<Func<T, TResult>> selectExpression)
    {
        Select = selectExpression;
    }
}









/*using System.Linq.Expressions;
using Core.Interfaces;

namespace Core.Specifications;


public class BaseSpecification<T>(Expression<Func<T, bool>>? criteria) : ISpecification<T>
{
    protected BaseSpecification(): this(null) {}
    public Expression<Func<T, bool>>? Criteria => criteria;

}*/
