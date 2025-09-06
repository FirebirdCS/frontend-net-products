using BlazorApp.Models;

namespace BlazorApp.Services
{
    public interface IProductoService
    {
        Task<List<Producto>> GetProductosAsync();
        Task<Producto?> GetProductoAsync(string id);
        Task<Producto> CreateProductoAsync(Producto producto);
        Task<bool> UpdateProductoAsync(string id, Producto producto);
        Task<bool> DeleteProductoAsync(string id);
    }
}
