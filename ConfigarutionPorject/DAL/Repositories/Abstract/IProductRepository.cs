using ConfigarutionPorject.Entities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace ConfigarutionPorject.DAL.Repositories.Abstract
{
    public interface IProductRepository
    {
        Task<List<Product>> GetProductAsync(Expression<Func<Product, bool>> filter = null, params string[] incudes);

        Task<List<Product>> GetAllPaginatedAsync(int page, int size, Expression<Func<Product, bool>> filter = null, params string[] incudes);

        Task<Product> Get(Expression<Func<Product, bool>> filter, params string[] incudes);

        Task AddProductAsync(Product product);

        void UpdateProduct(Product product);

        void DeleteProduct(Guid id);
        Task SaveChangesAsync();
    }
}
