//TODO make this port be not hard coded. 
const API_URL = 'http://localhost:5251' 

export const fetchTickets = async () => {
    const response = await fetch(`${API_URL}/api/tickets`)
    return await response.json();
}

export const updateTicketStatus = async (ticketId, status) => {
    await fetch(`${API_URL}/api/tickets/status`, {
        method: 'PUT',
        headers: {
            'Content-Type': 'application/json',
        },
        body: JSON.stringify({ id: ticketId, status: status })
    })
}