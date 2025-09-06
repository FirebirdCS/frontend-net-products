using System.Net.Http.Json;
using BlazorApp.Models;

namespace BlazorApp.Services
{
    public class ProductoService : IProductoService
    {
        private readonly HttpClient _httpClient;

        public ProductoService(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("BackendAPI");
        }

        public async Task<List<Producto>> GetProductosAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("v1/ProductoManagement/Producto");
                if (response.IsSuccessStatusCode)
                {
                    var productos = await response.Content.ReadFromJsonAsync<List<Producto>>();
                    return productos ?? new List<Producto>();
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"Error getting productos: {response.StatusCode} - {errorContent}");
                }
                return new List<Producto>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting productos: {ex.Message}");
                return new List<Producto>();
            }
        }

        public async Task<Producto?> GetProductoAsync(string id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"v1/ProductoManagement/Producto/{id}");
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<Producto>();
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"Error getting producto {id}: {response.StatusCode} - {errorContent}");
                }
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting producto {id}: {ex.Message}");
                return null;
            }
        }

        public async Task<Producto> CreateProductoAsync(Producto producto)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("v1/ProductoManagement/Producto", producto);
                if (response.IsSuccessStatusCode)
                {
                    var createdProducto = await response.Content.ReadFromJsonAsync<Producto>();
                    return createdProducto ?? producto;
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"Error creating producto: {response.StatusCode} - {errorContent}");
                }
                return producto;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating producto: {ex.Message}");
                return producto;
            }
        }

        public async Task<bool> UpdateProductoAsync(string id, Producto producto)
        {
            try
            {
                Console.WriteLine($"Attempting to update producto {id} with data: {System.Text.Json.JsonSerializer.Serialize(producto)}");

                var response = await _httpClient.PutAsJsonAsync($"v1/ProductoManagement/Producto/{id}", producto);

                Console.WriteLine($"Update response status: {response.StatusCode}");

                if (response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"Producto {id} updated successfully");
                    return true;
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"Error updating producto {id}: {response.StatusCode} - {errorContent}");

                    // Log the request details for debugging
                    Console.WriteLine($"Request URL: {response.RequestMessage?.RequestUri}");
                    Console.WriteLine($"Request method: {response.RequestMessage?.Method}");
                }
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception updating producto {id}: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                return false;
            }
        }

        public async Task<bool> DeleteProductoAsync(string id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"v1/ProductoManagement/Producto/{id}");
                if (response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"Producto {id} deleted successfully");
                    return true;
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"Error deleting producto {id}: {response.StatusCode} - {errorContent}");
                }
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting producto {id}: {ex.Message}");
                return false;
            }
        }
    }
}
