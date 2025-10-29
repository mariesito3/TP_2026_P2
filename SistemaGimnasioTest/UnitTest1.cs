using SistemaGimnasio.Modelos;
namespace SistemaGimnasioTest;

public class UnitTest1
{
    [Fact]
    public void AsignarRutina_DebeAsignarCorrectamente()
    {
        //Arrange
        Usuario usuario = new Usuario("Juan", 15, "Fuerza");
        Rutina rutina = new Rutina("Rutina 1", 90);
        //Act
        usuario.AsignarRutina(rutina);
        //Assert
        Assert.Equal("Rutina 1", usuario.RutinaAsignada.Nombre);

    }
}