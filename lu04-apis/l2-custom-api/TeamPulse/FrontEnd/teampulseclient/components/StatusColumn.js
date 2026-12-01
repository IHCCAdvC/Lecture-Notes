'use client'

import { useState, useEffect } from 'react'
import { TicketCard } from './TicketCard'

export const StatusColumn = (props) => {
    
    useEffect(() => {
        console.log(props)
    }, [])
    
    
    return (
        <div className="bg-black rounded-lg p-4 min-w-[300px]">
            <h2 className="text-xl font-semibold mb-4">{props.status}</h2>
            <div className="space-y-3">
                {props.tickets.map((ticket) => (
                    <TicketCard
                        key={ticket.id}
                        ticket={ticket}
                        onStatusChange={props.onStatusChange}
                    />
                ))}
            </div>
        </div>
    )
}