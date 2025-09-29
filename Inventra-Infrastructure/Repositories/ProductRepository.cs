using Inventra_Core.Entities;
using Inventra_Core.Interfaces;
using Inventra_Infrastructure.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventra_Infrastructure.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly ApplicationDbContext _dbContext;

        public ProductRepository(ApplicationDbContext dbContext)
        {
            this._dbContext = dbContext;
        }
        public async Task AddProductAsync(Product product) ///////////////////////
        {
            _dbContext.Products.AddAsync(product);
        }

        public async Task DeleteProductAsync(int productId) ///////////////////////
        {
            var product = _dbContext.Products.FirstOrDefault(p=>p.Id==productId);
            if (product != null)
            {
                _dbContext.Products.Remove(product);
            }
            
        }

        public async Task<IEnumerable<Product>> GetAllProductsAsync() ///////////////////////
        {
            return await _dbContext.Products.ToListAsync();
        }

        public async Task<Product> GetProductAsync(int productId) ///////////////////////
        {
            return await _dbContext.Products.FindAsync(productId);
        }

        public async Task<bool> ProductExistsAsync(int productId) ///////////////////////
        {
            return await _dbContext.Products.FindAsync(productId) == null ? false: true;
        }

        public async Task SaveChangesAsync() ///////////////////////
        {
            
            await _dbContext.SaveChangesAsync();
        }

        public async Task UpdateProductAsync( Product product) ///////////////////////
        {
            _dbContext.Products.Update(product);
        }
    }
}
