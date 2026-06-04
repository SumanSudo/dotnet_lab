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

        public async Task AddProductAsync(Product product)
        {
            _db.Products.Add(product);
            await _db.SaveChangesAsync();
        }
    }
}
