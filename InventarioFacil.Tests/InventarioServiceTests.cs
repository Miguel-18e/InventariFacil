
using InventarioFacil;
using Xunit;

namespace InventarioFacil.Tests;

public class InventarioServiceTests
{
    [Fact]
    public void RegistrarProducto_DatosValidos_DebeRegistrarProducto()
    {
        // Arrange
        var servicio = new InventarioService();

        var producto = new Producto
        {
            Id = 1,
            Nombre = "Teclado",
            Precio = 50,
            Stock = 10
        };

        // Act
        var resultado = servicio.RegistrarProducto(producto);

        // Assert
        Assert.True(resultado);
    }
}
