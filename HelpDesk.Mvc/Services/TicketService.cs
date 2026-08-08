using HelpDesk.Mvc.Models;
using System.Text;
using System.Text.Json;

namespace HelpDesk.Mvc.Services
{
    public class TicketService : ITicketService
    {
        private readonly HttpClient _httpClient;
        private readonly JsonSerializerOptions _jsonOptions;

        public TicketService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
        }

        public async Task<List<Ticket>> GetAllTicketsAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("api/Ticket/All");
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<List<Ticket>>(content, _jsonOptions) ?? new List<Ticket>();
                }
            }
            catch (Exception)
            {
                // Fallback gracefully on network / connectivity failure
            }
            return new List<Ticket>();
        }

        public async Task<Ticket?> GetTicketByIdAsync(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"api/Ticket/{id}");
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<Ticket>(content, _jsonOptions);
                }
            }
            catch (Exception)
            {
                // Fallback gracefully
            }
            return null;
        }

        public async Task<Ticket?> CreateTicketAsync(Ticket ticket)
        {
            try
            {
                var json = JsonSerializer.Serialize(ticket, _jsonOptions);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync("api/Ticket", content);
                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<Ticket>(responseContent, _jsonOptions);
                }
            }
            catch (Exception)
            {
                // Fallback gracefully
            }
            return null;
        }

        public async Task<bool> UpdateTicketAsync(Ticket ticket)
        {
            try
            {
                var json = JsonSerializer.Serialize(ticket, _jsonOptions);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _httpClient.PutAsync($"api/Ticket/{ticket.Id}", content);
                return response.IsSuccessStatusCode;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> DeleteTicketAsync(int id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"api/Ticket/{id}");
                return response.IsSuccessStatusCode;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<List<Ticket>> GetTicketsByStatusAsync(string status)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(status) || status.Equals("All", StringComparison.OrdinalIgnoreCase))
                {
                    return await GetAllTicketsAsync();
                }

                var response = await _httpClient.GetAsync($"api/Ticket/Status/{Uri.EscapeDataString(status)}");
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<List<Ticket>>(content, _jsonOptions) ?? new List<Ticket>();
                }
            }
            catch (Exception)
            {
                // Fallback gracefully
            }
            return new List<Ticket>();
        }
    }
}
