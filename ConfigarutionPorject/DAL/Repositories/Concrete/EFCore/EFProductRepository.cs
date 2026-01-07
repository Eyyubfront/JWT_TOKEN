using ConfigarutionPorject.Core.DAL.Repositories.Concrete.EFCore;
using ConfigarutionPorject.DAL.EFCORE;
using ConfigarutionPorject.DAL.Repositories.Abstract;
using ConfigarutionPorject.Entities;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace ConfigarutionPorject.DAL.Repositories.Concrete.EFCore
{
    public class EFProductRepository :EFBaseRepositories<Product,AppBackendContext>, IProductRepository
    {
       
        public EFProductRepository(AppBackendContext context) : base(context)
        {
        }
    }
}
