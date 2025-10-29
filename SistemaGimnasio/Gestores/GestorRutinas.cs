using SistemaGimnasio.Modelos;
namespace SistemaGimnasio.Modelos
{
    public class GestorRutinas
    {
        private List<Rutina> rutinas;

        public GestorRutinas()
        {
            rutinas = new List<Rutina>();
        }
        public void CrearRutinas(string nombre, int duracion)
        {
            rutinas.Add(new GestorRutinas(nombre, duracion));
        }
        public Usuario BuscarRutinas(string nombre)
        {
            return usuarios.Find(u => u.Nombre == nombre);
        }
