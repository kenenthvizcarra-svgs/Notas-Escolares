namespace NotasEscolares.Models;

public class Estudiante
{
    public int Id { get; set; }
    public string Cedula { get; set; }
    public string Nombres { get; set; }
    public string Apellidos { get; set; }
    public string Email { get; set; }
    public DateTime FechaNacimiento { get; set; }
    public bool Activo { get; set; } = true;

    public List<Nota> Notas { get; set; } = new();
}
