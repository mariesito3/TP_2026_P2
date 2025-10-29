using SistemaGimnasio.Modelos;
using SistemaGimnasio.Servicios;
namespace SistemaGimnasio.Test
{
    public class AsiganadorRutinaTest
    {
        [Fact]
        public void AsignadorRutinaUsuario_DebeAsignarCorrectamente()
        {
            //Arrange
            Usuario usuario = new Usuario("Juan", 15, "Fuerza");
            Rutina rutina = new Rutina("Rutina 1", 90);
            AsignadorRutinas asignador = new AsignadorRutinas();

            //Act
            asignador.AsignarRutinaAUsuario(usuario, rutina);

            //Assert
            Assert.Equal(rutina, usuario.RutinaAsignada);
        }
        [Fact]

        public void AsignadorUsuarioEntrenador_DebeIncluirRutina()
        {
            //Arrange
            Usuario usuario = new Usuario("Juan", 15, "Fuerza");
            Entrenador entrenador = new Entrenador("Luis", "Resistencia");
            AsignadorRutinas asignador = new AsignadorRutinas();
            //Act
            asignador.AsignarUsuarioAEntrenador(entrenador, usuario);
            //Assert
            Assert.Contains(usuario, entrenador.UsuariosAsignados);
        }
    }



}

