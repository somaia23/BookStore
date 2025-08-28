using LibiraryProject.Models;
using System.Linq.Expressions;

namespace LibiraryProject
{
    public interface IGenericRepo <T> where T : class

    {
        // Basic CRUD Operations
        int Add(T item);
        int Delete(T item);
        int Edit(T item);
        T GetById(int id);
        void Save();
        void Update(T item);
        IEnumerable<T> GetAll();
        IEnumerable<Book> GetAllBooksWithDetails();
        // Search Operations
        IEnumerable<T> Find(Expression<Func<T, bool>> predicate);
        T FindFirst(Expression<Func<T, bool>> predicate);

    }
}
