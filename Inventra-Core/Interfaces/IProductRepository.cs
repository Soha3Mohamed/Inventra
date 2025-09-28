using Inventra_Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventra_Core.Interfaces
{
    public interface IProductRepository
    {
        Task<bool> ProductExistsAsync(int productId);
        Task<Product> GetProductAsync(int productId);

        Task<IEnumerable<Product>> GetAllProductsAsync();

        Task<Product> AddProductAsync(Product product);
        Task DeleteProductAsync(int productId);
        Task<Product> UpdateProductAsync(int productId, Product product);
        Task<bool> SaveChangesAsync();
        
    }
}
