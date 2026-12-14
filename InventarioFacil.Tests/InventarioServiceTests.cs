
using InventarioFacil;
using Moq;
using Xunit;

namespace InventarioFacil.Tests;

public class InventarioServiceTests
{
    [Fact]
    public void RegistrarProducto_DatosValidos_DebeRegistrarProducto()
    {
        // Arrange
        var repository = new RepositorioFalso();
        var servicio = new InventarioService(repository);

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

    [Fact]
    public void RegistrarProducto_ConMock_DebeGuardarProducto()
    {
        // Arrange
        var mockRepository = new Mock<IProductoRepository>();

        mockRepository
            .Setup(r => r.Guardar(It.IsAny<Producto>()))
            .Verifiable();

        var servicio = new InventarioService(mockRepository.Object);

        var producto = new Producto
        {
            Id = 2,
            Nombre = "Mouse",
            Precio = 30,
            Stock = 5
        };

        // Act
        servicio.RegistrarProducto(producto);

        // Assert
        mockRepository.Verify(
            r => r.Guardar(It.IsAny<Producto>()),
            Times.Once
        );
    }

    [Fact]
    public void RegistrarProducto_ConMock_DebeGuardarElProductoCorrecto()
    {
        // Arrange
        var mockRepository = new Mock<IProductoRepository>();

        var producto = new Producto
        {
            Id = 3,
            Nombre = "Monitor",
            Precio = 500,
            Stock = 4
        };

        mockRepository
            .Setup(r => r.Guardar(producto))
            .Verifiable();

        var servicio = new InventarioService(mockRepository.Object);

        // Act
        servicio.RegistrarProducto(producto);

        // Assert
        mockRepository.Verify(
            r => r.Guardar(producto),
            Times.Once
        );
    }

    private class RepositorioFalso : IProductoRepository
    {
        public void Guardar(Producto producto)
        {
        }
    }
    [Fact]
public void RegistrarProducto_SinNombre_DebeRechazarProducto()
{
    // Arrange
    var repository = new RepositorioFalso();
    var servicio = new InventarioService(repository);

    var producto = new Producto
    {
        Id = 4,
        Nombre = "",
        Precio = 50,
        Stock = 10
    };

    // Act
    var resultado = servicio.RegistrarProducto(producto);

    // Assert
    Assert.False(resultado);
}
}
