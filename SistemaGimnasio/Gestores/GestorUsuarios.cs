using SistemaGimnasio.Modelos;
namespace SistemaGimnasio.Modelos
{
    public class GestorUsuarios
    {
        private List<Usuario> usuarios;

        public GestorUsuarios()
        {
            usuarios = new List<Usuario>();
        }
        public void RegistrarUsuario(string nombre, int edad, string objetivo)
        {
            usuarios.Add(new GestorUsuarios (nombre,edad, objetivo));
        }
        public Usuario BuscarUsuario(string nombre)
        {
            return usuarios.Find(u => u.Nombre == nombre);
        } 
        
    }
}



