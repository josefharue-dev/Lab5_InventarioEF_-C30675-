using Lab4_JosefhArguello.Models;

namespace Lab4_JosefhArguello.Data
{
    public class ProductoRepository : IProductoRepository
    {
        private readonly AppDbContext _context;

        public ProductoRepository(AppDbContext context)
        {
            _context = context;
        }

        public List<Producto> ObtenerTodos()
        {
            return _context.Productos.ToList();
        }

        public Producto ObtenerPorId(int id)
        {
            return _context.Productos.FirstOrDefault(p => p.Id == id);
        }

        public void Agregar(Producto p)
        {
            _context.Productos.Add(p);
            _context.SaveChanges();
        }

        public void Actualizar(Producto p)
        {
            var existente = _context.Productos.Find(p.Id);

            if (existente != null)
            {
                existente.Nombre = p.Nombre;
                existente.Precio = p.Precio;
                existente.Categoria = p.Categoria;
                existente.Activo = p.Activo;

                _context.SaveChanges();
            }
        }

        public void Eliminar(int id)
        {
            var producto = _context.Productos.Find(id);

            if (producto != null)
            {
                _context.Productos.Remove(producto);
                _context.SaveChanges();
            }
        }
    }
}
