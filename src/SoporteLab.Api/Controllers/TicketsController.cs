using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SoporteLab.Api.Data;
using SoporteLab.Api.Models;

namespace SoporteLab.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TicketsController : ControllerBase
{
    private readonly SoporteLabDbContext _context;

    private static readonly string[] Prioridades = ["Baja", "Media", "Alta", "Crítica"];
    private static readonly string[] Estados = ["Abierto", "En proceso", "Resuelto", "Cerrado"];

    public TicketsController(SoporteLabDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Ticket>>> ObtenerTodos()
    {
        return Ok(await _context.Tickets.ToListAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Ticket>> ObtenerPorId(int id)
    {
        var ticket = await _context.Tickets.FindAsync(id);

        if (ticket == null)
            return NotFound(new { mensaje = $"Ticket con Id {id} no encontrado." });

        return Ok(ticket);
    }

    [HttpPost]
    public async Task<ActionResult<Ticket>> Crear(Ticket ticket)
    {
        var error = ValidarTicket(ticket);
        if (error != null)
            return BadRequest(new { mensaje = error });

        ticket.Id = 0;
        ticket.FechaRegistro = DateTime.Now;

        _context.Tickets.Add(ticket);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(ObtenerPorId), new { id = ticket.Id }, ticket);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(int id, Ticket ticket)
    {
        var existente = await _context.Tickets.FindAsync(id);

        if (existente == null)
            return NotFound(new { mensaje = $"Ticket con Id {id} no encontrado." });

        var error = ValidarTicket(ticket);
        if (error != null)
            return BadRequest(new { mensaje = error });

        existente.Titulo = ticket.Titulo;
        existente.Descripcion = ticket.Descripcion;
        existente.Categoria = ticket.Categoria;
        existente.Prioridad = ticket.Prioridad;
        existente.Estado = ticket.Estado;
        existente.Solicitante = ticket.Solicitante;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        var ticket = await _context.Tickets.FindAsync(id);

        if (ticket == null)
            return NotFound(new { mensaje = $"Ticket con Id {id} no encontrado." });

        _context.Tickets.Remove(ticket);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private static string? ValidarTicket(Ticket ticket)
    {
        if (string.IsNullOrWhiteSpace(ticket.Titulo))
            return "El título es obligatorio.";

        if (string.IsNullOrWhiteSpace(ticket.Solicitante))
            return "El solicitante es obligatorio.";

        if (!Prioridades.Contains(ticket.Prioridad))
            return "La prioridad debe ser: Baja, Media, Alta o Crítica.";

        if (!Estados.Contains(ticket.Estado))
            return "El estado debe ser: Abierto, En proceso, Resuelto o Cerrado.";

        return null;
    }
}