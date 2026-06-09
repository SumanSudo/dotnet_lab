using Microsoft.EntityFrameworkCore;
using SmaterShop.Data;
using SmaterShop.Models;

namespace SmaterShop.Services
{
    public class ProductService
    {
        public readonly AppDbContext _db;
        
        public ProductService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<Product>> GetAllProductsAsync()
        {
            return await _db.Products.ToListAsync();
        }

        public async Task<Product?> GetProductByIdAsync(int id)
        { 
            return await _db.Products.FindAsync(id); 
        }

        public async Task AddProductAsync(Product product)
        {
            _db.Products.Add(product);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateProductAsync(Product product)
        {
            _db.Products.Update(product);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteProductAsync(int id)
        {
            var product = await _db.Products.FindAsync(id);

            if (product != null)
            {
                _db.Products.Remove(product);
                await _db.SaveChangesAsync();
            }
        }
    }
}
