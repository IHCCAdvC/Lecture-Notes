using Microsoft.AspNetCore.Mvc;
using TeamPulse.Models;
using TeamPulse.Services;

namespace TeamPulse.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TicketsController(TicketService ticketService) : ControllerBase
{
    [HttpGet]
    public async Task<IEnumerable<Ticket>> GetAllTickets()
    {
        return await ticketService.GetAllTicketsAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Ticket>> GetTicket(string id)
    {
        return await ticketService.GetTicketAsync(id);
    }

    [HttpPost]
    public async Task<ActionResult> Post(Ticket newTicket)
    {
        Console.Write("HI");
        await ticketService.CreateTicketAsync(newTicket);
        return CreatedAtAction(nameof(GetTicket), new { id = newTicket.Id }, newTicket);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> UpdateTicket(string id, Ticket ticket)
    {
        try
        {
            await ticketService.UpdateTicketAsync(id, ticket);
            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }
    
    [HttpPut("status")]
    public async Task<ActionResult> UpdateStatus(UpdateStatusDto request)
    {
        try
        {
            if (request.Id != null) await ticketService.UpdateStatusAsync(request.Id, request.Status);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteTicket(string id)
    {
        try
        {
            await ticketService.DeleteTicketAsync(id);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
}