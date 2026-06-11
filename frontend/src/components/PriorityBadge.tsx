import type { TicketPriority } from '../types';

const priorityStyles: Record<TicketPriority, string> = {
  Low: 'bg-gray-100 text-gray-700 ring-gray-200',
  Medium: 'bg-blue-100 text-blue-800 ring-blue-200',
  High: 'bg-orange-100 text-orange-800 ring-orange-200',
  Critical: 'bg-red-100 text-red-800 ring-red-200',
};

const priorityLabels: Record<TicketPriority, string> = {
  Low: 'Low',
  Medium: 'Medium',
  High: 'High',
  Critical: 'Critical',
};

interface PriorityBadgeProps {
  priority: TicketPriority;
  size?: 'sm' | 'md';
}

export default function PriorityBadge({ priority, size = 'sm' }: PriorityBadgeProps) {
  const sizeClass = size === 'sm' ? 'px-2 py-0.5 text-xs' : 'px-3 py-1 text-sm';

  return (
    <span
      className={`inline-flex items-center rounded-full font-medium ring-1 ring-inset ${priorityStyles[priority]} ${sizeClass}`}
    >
      {priorityLabels[priority]}
    </span>
  );
}
