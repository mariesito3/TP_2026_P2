using SistemaGimnasio.Modelos;
namespace SistemaGimnasioTest
{
    public class EntrenadorTest
    {
        [fact]
        public void AsignarUsuario_DebeAgregarUsuarioLista()
        {
            //Arrange
            Usuario usuario = new Usuario("Ana", 20, "Resistencia");
            Entrenador entrenador = new Entrenador("Luis", "Resistencia");

            //Act
            entrenador.AsignarUsuario(usuario);
            //Assert
            Assert.Contains(usuario, entrenador.ObtenerUsuariosAsignados());
        }
    }

}


