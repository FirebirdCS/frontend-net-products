namespace BlazorApp.Models
{
    public class Producto
    {
        public string ProductoId { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public string CategoriaId { get; set; } = string.Empty;
        public virtual Categoria? Categoria { get; set; }
    }

    public class Categoria
    {
        public string CategoriaId { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
    }
}
