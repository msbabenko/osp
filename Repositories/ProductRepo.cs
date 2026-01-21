using Microsoft.EntityFrameworkCore;
using Osp.Data;
using Osp.Models;

namespace Osp.Repositories
{
    public class ProductRepo : IProductRepo
    {
        private readonly AppDbContext _context;
        public ProductRepo(AppDbContext context)
        {
            _context = context;
        }
        public async Task<Product> AddProductAsync(Product product)
        {
            await _context.Products.AddAsync(product);
            await _context.SaveChangesAsync();
            return product;
        }
        public async Task<bool> ProductExistsAsync(Guid Id)
        {
            return await _context.Products
                .AsNoTracking()
                .AnyAsync(p => p.Id == Id);
        }
        public async Task<bool> ProductCodeExistsAsync(string productCode)
        {
            if (string.IsNullOrWhiteSpace(productCode))
                throw new ArgumentException("ProductCode cannot be null or empty", nameof(productCode));

            return await _context.Products
                .AsNoTracking()
                .AnyAsync(p => p.ProductCode == productCode);
        }
        public IQueryable<Product> GetAllProductsAsync()
        {
            return _context.Products
                .AsNoTracking();
        }

        public async Task<Product?> GetProductByIdAsync(Guid id)
        {
            return await _context.Products
                                 .Include(p => p.Seller)
                                 .FirstOrDefaultAsync(p => p.Id == id);
        }
        public async Task DeleteProductAsync(Product product)
        {
            var productToDelete = await _context.Products
                .FirstOrDefaultAsync(p => p.Id == product.Id && p.SellerId == product.SellerId);

            if (productToDelete == null)
                return;

            _context.Products.Remove(productToDelete);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateProductAsync(Product product)
        {
            product.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }

        public IQueryable<Product> GetProductsBySellerIdAsync(Guid sellerId)
        {
            return _context.Products
                .Where(p => p.SellerId == sellerId);
        }

        public IQueryable<Product> GetActiveProductsAsync()
        {
            return _context.Products
                .Where(p => p.IsActive);
        }

    }
}
