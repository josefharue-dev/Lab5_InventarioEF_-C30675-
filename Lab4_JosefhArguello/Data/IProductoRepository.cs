using Lab4_JosefhArguello.Models;

namespace Lab4_JosefhArguello.Data
{
    public interface IProductoRepository
    {
        List<Producto> ObtenerTodos();
        Producto ObtenerPorId(int id);
        void Agregar(Producto p);
        void Actualizar(Producto p);
        void Eliminar(int id);
    }
}
