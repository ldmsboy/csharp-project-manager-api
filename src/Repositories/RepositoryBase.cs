using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Gestor_de_Proyectos.Entities;
using Microsoft.EntityFrameworkCore;

namespace Gestor_de_Proyectos.Contracts
{
    public abstract  class RepositoryBase<T> :IRepositoryBase<T> where T:class
    {
        protected RepositoryContext dbContext;

        public RepositoryBase(RepositoryContext repository)
        {
            dbContext = repository;
        }

        public IQueryable<T> FindAll(bool trackChanges) =>
            !trackChanges ? dbContext.Set<T>().AsNoTracking() : dbContext.Set<T>();


        public IQueryable<T> FindByCondition(Expression<Func<T, bool>> expression, bool trackChanges) =>
            !trackChanges ? dbContext.Set<T>().Where(expression).AsNoTracking() : dbContext.Set<T>().Where(expression);

        public void Create(T entity) => dbContext.Set<T>().Add(entity);

        public void Update(T entity) => dbContext.Set<T>().Update(entity);

        public void Delete(T entity) => dbContext.Set<T>().Remove(entity);
    }
}
