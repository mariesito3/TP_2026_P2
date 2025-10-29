using SistemaGimnasio.Modelos;
namespace SistemaGimnasioTest
{

public class RutinaTest
{
	[Fact]
	public void AgregarEjercicio_DebeAgregaraLista()
	{
        //Arrange
        Rutina rutina = new Rutina("Basica",60);
        Ejercicio ejercicio = new Ejercicio("Sentadilla", 15, 3, 60);
        Ejercicio ejercicio2 = new Ejercicio("Lagartijas", 10, 5, 30);

        //Act
        rutina.AgregarEjercicio(ejercicio);
        rutina.AgregarEjercicio(ejercicio2);
        //Assert
        Assert.NotEmpty(rutina.ObtenerEjercicios());

        }
}
}
