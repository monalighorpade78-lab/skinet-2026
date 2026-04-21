using System;
using System.Runtime.CompilerServices;
using Core.Entities;
//using Core.Specifications;


namespace Core.Interfaces;

public interface IGenericRepository<T> where T : BaseEntity
{
    Task<T?> GetByIdAsync(int id);
    Task<IReadOnlyList<T>> ListAllAsync();

    Task<T?> GetEntityWithSpec(ISpecification<T> spec);

    Task<IReadOnlyList<T>> ListAsync(ISpecification<T> spec);

    Task<TResult?> GetEntityWithSpec<TResult>(ISpecification<T, TResult> spec);

    Task<IReadOnlyList<TResult>> ListAsync<TResult>(ISpecification<T, TResult> spec);
    


    void Add(T Entity);

    void Update(T Entity);

    void Remove(T Entity);

    Task<bool> SaveAllAsync();

    bool Exists(int id);
    
    Task<int> CountAsync(ISpecification<T> spec);
}

