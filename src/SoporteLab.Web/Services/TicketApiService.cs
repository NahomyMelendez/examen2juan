using System.Net.Http.Json;

namespace SoporteLab.Web.Services;

public class TicketApiService
{
    private readonly HttpClient _httpClient;
    private const string BaseUrl = "api/tickets";

    public TicketApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<TicketDto>> ObtenerTodosAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<TicketDto>>(BaseUrl)
               ?? new List<TicketDto>();
    }

    public async Task<bool> CrearAsync(TicketDto ticket)
    {
        var response = await _httpClient.PostAsJsonAsync(BaseUrl, ticket);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> ActualizarAsync(int id, TicketDto ticket)
    {
        var response = await _httpClient.PutAsJsonAsync($"{BaseUrl}/{id}", ticket);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> EliminarAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"{BaseUrl}/{id}");
        return response.IsSuccessStatusCode;
    }
}

public class TicketDto
{
    public int Id { get; set; }
    public string Titulo { get; set; } = "";
    public string Descripcion { get; set; } = "";
    public string Categoria { get; set; } = "Otro";
    public string Prioridad { get; set; } = "Media";
    public string Estado { get; set; } = "Abierto";
    public string Solicitante { get; set; } = "";
    public DateTime FechaRegistro { get; set; }
}