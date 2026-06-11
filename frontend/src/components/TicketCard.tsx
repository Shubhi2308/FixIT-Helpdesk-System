import { Link } from 'react-router-dom';
import type { Ticket } from '../types';
import PriorityBadge from './PriorityBadge';
import StatusBadge from './StatusBadge';
import SLATimer from './SLATimer';

interface TicketCardProps {
  ticket: Ticket;
}

export default function TicketCard({ ticket }: TicketCardProps) {
  return (
    <Link
      to={`/tickets/${ticket.ticketId}`}
      className="block rounded-xl border border-gray-200 bg-white p-5 shadow-sm hover:border-primary-300 hover:shadow-md transition-all"
    >
      <div className="flex items-start justify-between gap-4 mb-3">
        <div className="min-w-0">
          <p className="text-xs font-mono text-gray-400 mb-1">{ticket.ticketNumber}</p>
          <h3 className="font-semibold text-gray-900 truncate">{ticket.title}</h3>
        </div>
        <div className="flex flex-col items-end gap-1.5 shrink-0">
          <StatusBadge status={ticket.status} />
          <PriorityBadge priority={ticket.priority} />
        </div>
      </div>

      <p className="text-sm text-gray-500 line-clamp-2 mb-4">{ticket.description}</p>

      <div className="flex flex-wrap items-center gap-x-4 gap-y-2 text-xs text-gray-500 mb-3">
        <span>{ticket.categoryName}</span>
        {ticket.assignedToName && <span>Assigned: {ticket.assignedToName}</span>}
        {ticket.escalated && (
          <span className="text-red-600 font-medium">Escalated</span>
        )}
      </div>

      {!['Resolved', 'Closed'].includes(ticket.status) && (
        <SLATimer
          dueDate={ticket.dueDate}
          createdAt={ticket.createdAt}
          escalated={ticket.escalated}
          status={ticket.status}
          compact
        />
      )}
    </Link>
  );
}
