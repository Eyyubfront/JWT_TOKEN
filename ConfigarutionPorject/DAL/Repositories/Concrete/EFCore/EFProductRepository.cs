using ConfigarutionPorject.DAL.EFCORE;
using ConfigarutionPorject.DAL.Repositories.Abstract;
using ConfigarutionPorject.Entities;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace ConfigarutionPorject.DAL.Repositories.Concrete.EFCore
{
    public class EFProductRepository : IProductRepository
    {
        private readonly AppBackendContext _context;
        public async Task AddProductAsync(Product product)
        {
        await   _context.AddAsync(product);
        }

        public void DeleteProduct(Guid id)
        {
         var product = _context.Products.Find(id);
          
                _context.Products.Remove(product);
    
        }

        public Task<Product> Get(Expression<Func<Product, bool>> filter, params string[] incudes)
        {

        IQueryable<Product> query = GetQuery(incudes);


            return query.Where(filter).FirstOrDefaultAsync();

        }

        public Task<List<Product>> GetAllPaginatedAsync(int page, int size, Expression<Func<Product, bool>> filter = null, params string[] incudes)
        {
            IQueryable<Product> query = GetQuery(incudes);
            return filter == null ? query.Skip((page - 1) * size).Take(size).ToListAsync() : query.Where(filter).Skip((page - 1) * size).Take(size).ToListAsync();

        }


        public Task<List<Product>> GetProductAsync(Expression<Func<Product, bool>> filter = null, params string[] incudes)
        {
            IQueryable<Product> query = GetQuery(incudes);
            return filter == null ? query.ToListAsync() : query.Where(filter).ToListAsync();
        }

        public async Task SaveChangesAsync()
        {
         await   _context.SaveChangesAsync();
        }

        public void UpdateProduct(Product product)
        {
          _context.Products.Update(product);
        }

        private IQueryable<Product> GetQuery( string[] includes)
        {
            IQueryable<Product> query = _context.Products;
            foreach (var include in includes)
            {
                query = query.Include(include);
            }
            return query;
        }
    }
}
