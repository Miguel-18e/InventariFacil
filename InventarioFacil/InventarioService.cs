
namespace InventarioFacil;

public class InventarioService
{
    private readonly List<Producto> _productos = new();

    public bool RegistrarProducto(Producto producto)
    {
        ArgumentNullException.ThrowIfNull(producto);

        _productos.Add(producto);

        return true;
    }
}
