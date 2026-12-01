using Microsoft.Extensions.Options;
using MongoDB.Driver;
using TeamPulse.Models;

namespace TeamPulse.Services;

public class TicketService : ITicketService
{
    private readonly IMongoCollection<Ticket> _ticketsCollection;

    public TicketService(IOptions<TeamPulseDataBaseSettings> settings)
    {
        var mongoClient = new MongoClient(
            settings.Value.ConnectionString);

        var mongoDatabase = mongoClient.GetDatabase(
            settings.Value.DatabaseName);

        _ticketsCollection = mongoDatabase.GetCollection<Ticket>(
            settings.Value.CollectionName);
    }
    
    //TODO remove the name async
    
    public async Task<IEnumerable<Ticket>> GetAllTicketsAsync()
    {
        return await _ticketsCollection.Find(ticket => true).ToListAsync();
    }

    public async Task<Ticket> GetTicketAsync(string id)
    {
        return await _ticketsCollection.Find<Ticket>(t => t.Id == id).FirstOrDefaultAsync();
    }

    public async Task<Ticket> CreateTicketAsync(Ticket ticket)
    {
        await _ticketsCollection.InsertOneAsync(ticket);
        return ticket;
    }

    public async Task<Ticket> UpdateTicketAsync(string id, Ticket ticket)
    {
        if (id != ticket.Id)
            throw new ArgumentException("Ids don't match");

        var result = await _ticketsCollection.ReplaceOneAsync(t => t.Id == id, ticket);
        if (result.ModifiedCount == 0)
        {
            throw new KeyNotFoundException("Ticket not found");
        }
        return ticket;
    }

    public async Task UpdateStatusAsync(string id, Status status)
    {
        var foundTicket = await _ticketsCollection.Find(x => x.Id == id).FirstOrDefaultAsync();
    
        if (foundTicket != null)
        {
            foundTicket.Status = status;
            var result = await _ticketsCollection.ReplaceOneAsync(t => t.Id == id, foundTicket);
        }
        else
        {
            throw new KeyNotFoundException("Ticket not found");
        }
    }

    public async Task DeleteTicketAsync(string id)
    {
        var result = await _ticketsCollection.DeleteOneAsync(t => t.Id == id);
        if (result.DeletedCount == 0)
            throw new KeyNotFoundException("Ticket not found");
    }
}