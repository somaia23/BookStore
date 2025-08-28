using Microsoft.AspNetCore.Authorization; // قد لا تكون هذه الـusing ضرورية هنا
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using System.Collections.Generic; // تأكد من وجودها
using System.Linq;
using LibiraryProject.Models; // تأكد من وجودها

namespace LibiraryProject
{
    public class GenericRepo<T> : IGenericRepo<T> where T : class
    {
        private readonly LibraryContext _context; // استخدام LibraryContext الخاص بك
        private readonly DbSet<T> _dbSet;

        public GenericRepo(LibraryContext context)
        {
            this._context = context;
            this._dbSet = context.Set<T>();
        }

        public int Add(T item)
        {
            _dbSet.Add(item);
            return _context.SaveChanges();
        }

        public int Delete(T item)
        {
            _dbSet.Remove(item);
            return _context.SaveChanges();
        }

        public int Edit(T item)
        {
            _dbSet.Update(item);
            return _context.SaveChanges();
        }

        public T GetById(int id)
        {
            return _dbSet.Find(id);
        }
        public void Save()
        {
            _context.SaveChanges();
        }

        // هذا هو التطبيق الصحيح للميثود GetAll() الذي يجب استخدامه
        public IEnumerable<T> GetAll()
        {
            return _dbSet.ToList();
        }

        public void Update(T entity)
        {
            _context.Set<T>().Update(entity);
        }

       

        public IEnumerable<T> Find(Expression<Func<T, bool>> predicate)
        {
          
            return _dbSet.Where(predicate).ToList();
        }

        public T FindFirst(Expression<Func<T, bool>> predicate)
        {
           
            return _dbSet.FirstOrDefault(predicate);
        }

        // Extra methods for Entity Framework
        public IEnumerable<T> GetAllWithIncludes(params Expression<Func<T, object>>[] includes)
        {
            IQueryable<T> query = _dbSet;
            foreach (var include in includes)
            {
                query = query.Include(include);
            }
            return query.ToList();
        }

        public T GetByIdWithIncludes(int id, params Expression<Func<T, object>>[] includes)
        {
            IQueryable<T> query = _dbSet;
            foreach (var include in includes)
            {
                query = query.Include(include);
            }
            return query.FirstOrDefault(entity => EF.Property<int>(entity, "Id") == id);
        }
        public IEnumerable<Book> GetAllBooksWithDetails()
        {
            if (_context.Books == null)
            {
                return new List<Book>();
            }
            return _context.Books
                .Include(b => b.Author)
                .Include(b => b.BookCategories)
                    .ThenInclude(bc => bc.Category)
                .ToList();
        }


        public IEnumerable<T> FindWithIncludes(Expression<Func<T, bool>> predicate, params Expression<Func<T, object>>[] includes)
        {
            IQueryable<T> query = _dbSet;
            foreach (var include in includes)
            {
                query = query.Include(include);
            }
            return query.Where(predicate).ToList();
        }
    }
}
