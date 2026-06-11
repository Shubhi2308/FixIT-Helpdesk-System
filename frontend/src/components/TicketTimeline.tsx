import type { AuditLog } from '../types';
import StatusBadge from './StatusBadge';
import type { TicketStatus } from '../types';

interface TicketTimelineProps {
  auditLogs: AuditLog[];
}

const actionIcons: Record<string, string> = {
  Created: '🎫',
  StatusChanged: '🔄',
  Assigned: '👤',
  Closed: '✅',
  SlaEscalated: '🚨',
};

export default function TicketTimeline({ auditLogs }: TicketTimelineProps) {
  if (auditLogs.length === 0) {
    return <p className="text-sm text-gray-500">No audit history available.</p>;
  }

  return (
    <div className="flow-root">
      <ul className="-mb-8">
        {auditLogs.map((log, index) => (
          <li key={log.logId}>
            <div className="relative pb-8">
              {index !== auditLogs.length - 1 && (
                <span
                  className="absolute left-4 top-4 -ml-px h-full w-0.5 bg-gray-200"
                  aria-hidden="true"
                />
              )}
              <div className="relative flex gap-4">
                <span className="flex h-8 w-8 items-center justify-center rounded-full bg-primary-100 text-sm ring-8 ring-white">
                  {actionIcons[log.action ?? ''] ?? '📋'}
                </span>
                <div className="flex-1 min-w-0">
                  <div className="flex flex-wrap items-center gap-2 mb-1">
                    <p className="text-sm font-medium text-gray-900">
                      {log.action ?? 'Update'}
                    </p>
                    {log.newStatus && (
                      <StatusBadge status={log.newStatus as TicketStatus} />
                    )}
                  </div>
                  {log.details && (
                    <p className="text-sm text-gray-600 mb-1">{log.details}</p>
                  )}
                  <p className="text-xs text-gray-400">
                    {log.changedByName} · {new Date(log.changedAt).toLocaleString()}
                  </p>
                </div>
              </div>
            </div>
          </li>
        ))}
      </ul>
    </div>
  );
}
