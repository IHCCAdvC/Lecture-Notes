'use client'

import { useState, useEffect } from 'react'
import { StatusColumn } from './StatusColumn'
import { fetchTickets, updateTicketStatus } from '@/services/api'

const STATUS_COLUMNS = ['BackLog', 'ToDo', 'InProgress', 'Review', 'Completed']

export const TicketBoard = () => {
    const [tickets, setTickets] = useState([])
    const [loading, setLoading] = useState(true)
    const [error, setError] = useState(null)

    const loadTickets = async () => {
        try {
            console.log('Fetching tickets...')
            const data = await fetchTickets()
            console.log('Received data:', data)
            setTickets(data)
            setError(null)
        } catch (error) {
            console.error('Error fetching tickets:', error)
            setError(error instanceof Error ? error.message : 'Failed to load tickets')
            setTickets([])
        } finally {
            setLoading(false)
        }
    }

    useEffect(() => {
        loadTickets()
    }, [])

    const handleStatusChange = async (ticketId, newStatus) => {
        try {
            await updateTicketStatus(ticketId, newStatus)
            const updatedTickets = tickets.map(ticket =>
                ticket.Id === ticketId ? { ...ticket, status: newStatus } : ticket
            )
            setTickets(updatedTickets)
        } catch (error) {
            setError(error instanceof Error ? error.message : 'Failed to update ticket status')
        }
    }

    if (loading) return <div>Loading tickets...</div>
    if (error) return <div>Error: {error}</div>

    return (
        <div className="flex gap-6 overflow-x-auto pb-6">
            {STATUS_COLUMNS.map((status) => (
                <StatusColumn
                    key={status}
                    status={status}
                    tickets={tickets.filter((ticket) => ticket.Status === status)}
                    onStatusChange={handleStatusChange}
                />
            ))} 
        </div>
    )
}