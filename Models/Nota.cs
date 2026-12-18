namespace NotasEscolares.Models;

public class Nota
{
    public int Id { get; set; }
    public int EstudianteId { get; set; }
    public int MateriaId { get; set; }
    public string Periodo { get; set; }
    public decimal Valor { get; set; }
    public DateTime Fecha { get; set; }
    public string Observacion { get; set; }

    public Estudiante Estudiante { get; set; }
    public Materia Materia { get; set; }
}
