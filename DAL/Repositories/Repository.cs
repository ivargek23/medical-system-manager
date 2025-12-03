using DAL.IRepositories;
using DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        private readonly DoctorPlatformContext _context;
        internal DbSet<T> dbSet;
        public Repository(DoctorPlatformContext context) {
            _context = context;
            dbSet = _context.Set<T>();
        }

        public void Add(T entity)
        {
            dbSet.Add(entity);
        }

        public void Delete(T entity)
        {
            dbSet.Remove(entity);
        }

        public IEnumerable<T> GetAll(string? properties = null)
        {
            IQueryable<T> query = dbSet;
            if (properties != null)
            {
                query = properties.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Aggregate(query, (current, include) => current.Include(include));
            }
            return query.ToList();
        }

        public T GetById(Expression<Func<T, bool>> id, string? properties = null)
        {
            IQueryable<T> query = dbSet;
            if (properties != null)
            {
                query = properties.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Aggregate(query, (current, include) => current.Include(include));
            }
            query = query.Where(id);
            return query?.FirstOrDefault();
        }

        public void Update(T entity)
        {
            dbSet.Update(entity);
        }
    }
}
