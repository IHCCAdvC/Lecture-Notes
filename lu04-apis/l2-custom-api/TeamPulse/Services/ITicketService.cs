using TeamPulse.Models;

namespace TeamPulse.Services;

public interface ITicketService
{
    Task<IEnumerable<Ticket>> GetAllTicketsAsync();
    Task<Ticket> GetTicketAsync(string id);
    Task<Ticket> CreateTicketAsync(Ticket ticket);
    Task<Ticket> UpdateTicketAsync(string id, Ticket ticket);
    Task UpdateStatusAsync(string id, Status status);
    Task DeleteTicketAsync(string id);
}