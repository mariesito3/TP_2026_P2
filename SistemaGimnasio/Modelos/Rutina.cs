namespace SistemaGimnasio.Modelos;

    public class Rutina
{
    public string Nombre { get; set; }
    public string Duracion { get; set; }
    private List<Ejercicio> ejercicios;

    public Rutina(string nombre, string duracion)
    {
        Nombre = nombre;
        Duracion = duracion;
        ejercicios = new List<Ejercicio>();
    }
    public void AgregarEjercicio(Ejercicio ejercicio)
    {
        ejercicios.Add(ejercicio);
    }

    public List<Ejercicio> ObtenerEjercicios()
    {
        return ejercicios;
    }
}
