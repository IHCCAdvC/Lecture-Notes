"use client";
import {useState} from 'react'

export const TicketCard = ({ ticket, onStatusChange }) => {
    const [isDragging, setIsDragging] = useState(false)
    
    //TODO fix drag feature
    const handleDragStart = (e) => {
        setIsDragging(true)
        e.dataTransfer.setData('ticketId', ticket.Id)
    }

    return (
        <div
            draggable
            onDragStart={handleDragStart}
            className={`bg-white rounded-lg shadow-sm p-4 cursor-grab transition-all ${
                isDragging ? 'opacity-50 scale-[0.98]' : ''
            }`}
        >
            <h3 className="text-black font-medium mb-2">{ticket.Title}</h3>
            <p className="text-black font-medium mb-2">{ticket.Description}</p>
            <div className="flex items-center gap-2 text-black font-medium">
                <span className="font-medium">{ticket.Points}</span>
                <span>points</span>
            </div>
        </div>
    )
}