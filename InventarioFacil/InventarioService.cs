
namespace InventarioFacil;

public class InventarioService
{
    private readonly List<Producto> _productos = new();
    private readonly IProductoRepository _repository;

    public InventarioService(IProductoRepository repository)
    {
        _repository = repository;
    }

    public bool RegistrarProducto(Producto producto)
{
    ArgumentNullException.ThrowIfNull(producto);

    if (string.IsNullOrWhiteSpace(producto.Nombre))
    {
        return false;
    }

    _productos.Add(producto);
    _repository.Guardar(producto);

    return true;
}
}
