using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Linq.Expressions;

namespace DAL.Repositories.Interfaces
{
    public interface IGenericRepository<T> where T : class
    {
        T? GetById(int id);
        void Add(T entity);
        void Update(T entity);
        void DeleteById(int id);
    }
}
