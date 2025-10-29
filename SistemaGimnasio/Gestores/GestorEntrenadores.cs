using SistemaGimnasio.Modelos;
namespace SistemaGimnasio.Modelos
{
    public class GestorEntrenadores
    {
        private List<Entrenador> entrenadores;

        public GestorEntrenadores()
        {
            entrenadores = new List<Entrenador>();
        }
        public void RegistrarEntrenador(string nombre, string especialidad)
        {
            entrenadores.Add(new GestorEntrenadores(nombre,especialidad));
        }
        public Usuario BuscarEntrenador(string nombre)
        {
            return entrenadores.Find(u => u.Nombre == nombre);
        }
