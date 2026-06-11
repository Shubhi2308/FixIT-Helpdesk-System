import type { TicketStatus } from '../types';

const statusStyles: Record<TicketStatus, string> = {
  Open: 'bg-sky-100 text-sky-800 ring-sky-200',
  InProgress: 'bg-indigo-100 text-indigo-800 ring-indigo-200',
  Pending: 'bg-amber-100 text-amber-800 ring-amber-200',
  Resolved: 'bg-green-100 text-green-800 ring-green-200',
  Closed: 'bg-gray-100 text-gray-600 ring-gray-200',
};

const statusLabels: Record<TicketStatus, string> = {
  Open: 'Open',
  InProgress: 'In Progress',
  Pending: 'Pending',
  Resolved: 'Resolved',
  Closed: 'Closed',
};

interface StatusBadgeProps {
  status: TicketStatus;
  size?: 'sm' | 'md';
}

export default function StatusBadge({ status, size = 'sm' }: StatusBadgeProps) {
  const sizeClass = size === 'sm' ? 'px-2 py-0.5 text-xs' : 'px-3 py-1 text-sm';

  return (
    <span
      className={`inline-flex items-center rounded-full font-medium ring-1 ring-inset ${statusStyles[status]} ${sizeClass}`}
    >
      {statusLabels[status]}
    </span>
  );
}

export { statusLabels };
