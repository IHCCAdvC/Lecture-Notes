import { TicketBoard } from '@/components/TicketBoard'

export default function Home() {
    
  //   TODO move ticket board here
    
  return (
      <div className="p-4">
        <h1 className="text-3xl font-bold mb-6">Ticket Board</h1>
        <TicketBoard />
      </div>
  )
}