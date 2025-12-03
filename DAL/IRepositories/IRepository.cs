using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace DAL.IRepositories
{
    public interface IRepository<T> where T : class
    {
        IEnumerable<T> GetAll(string? properties = null);
        T GetById(Expression<Func<T, bool>> id, string? properties = null);
        void Add(T entity);
        void Update(T entity);
        void Delete(T entity);
    }
}
