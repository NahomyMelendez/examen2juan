namespace SoporteLab.Api.Models;

public class Ticket
{
    public int Id { get; set; }
    public string Titulo { get; set; } = "";
    public string Descripcion { get; set; } = "";
    public string Categoria { get; set; } = "";
    public string Prioridad { get; set; } = "Media";
    public string Estado { get; set; } = "Abierto";
    public string Solicitante { get; set; } = "";
    public DateTime FechaRegistro { get; set; } = DateTime.Now;
}