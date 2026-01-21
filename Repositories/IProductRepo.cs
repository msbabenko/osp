using Osp.Models;

namespace Osp.Repositories
{
    public interface IProductRepo
    {
        Task<Product> AddProductAsync(Product product);
        Task<bool> ProductCodeExistsAsync(string productCode);
        Task<Product?> GetProductByIdAsync(Guid id);
        Task<bool> ProductExistsAsync(Guid Id);
        Task UpdateProductAsync(Product product);
        Task DeleteProductAsync(Product product);
        IQueryable<Product> GetAllProductsAsync();
        IQueryable<Product> GetProductsBySellerIdAsync(Guid sellerId);
        IQueryable<Product> GetActiveProductsAsync();
        // TODO
        // Task<IEnumerable<Product>> GetProductsBySellerIdAsync(Guid sellerId);
        // Task<IEnumerable<Product>> GetProductsByCategoryAsync(string category);
    }
}
