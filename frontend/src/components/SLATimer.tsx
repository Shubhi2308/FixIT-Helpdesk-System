import { useEffect, useState } from 'react';
import type { TicketStatus } from '../types';

type SlaState = 'healthy' | 'warning' | 'breached';

interface SLATimerProps {
  dueDate: string;
  createdAt: string;
  escalated?: boolean;
  status: TicketStatus;
  compact?: boolean;
}

function formatDuration(totalSeconds: number): string {
  const abs = Math.abs(totalSeconds);
  const hours = Math.floor(abs / 3600);
  const minutes = Math.floor((abs % 3600) / 60);
  const seconds = abs % 60;

  if (hours > 0) {
    return `${hours}h ${minutes}m ${seconds}s`;
  }
  if (minutes > 0) {
    return `${minutes}m ${seconds}s`;
  }
  return `${seconds}s`;
}

function getSlaState(remainingMs: number, totalMs: number, escalated: boolean): SlaState {
  if (escalated || remainingMs <= 0) return 'breached';
  if (remainingMs <= totalMs * 0.25) return 'warning';
  return 'healthy';
}

const stateStyles: Record<SlaState, { bg: string; text: string; label: string }> = {
  healthy: {
    bg: 'bg-green-50 border-green-200',
    text: 'text-green-700',
    label: 'SLA Healthy',
  },
  warning: {
    bg: 'bg-orange-50 border-orange-200',
    text: 'text-orange-700',
    label: 'SLA At Risk',
  },
  breached: {
    bg: 'bg-red-50 border-red-200',
    text: 'text-red-700',
    label: 'SLA Breached',
  },
};

export default function SLATimer({ dueDate, createdAt, escalated = false, status, compact = false }: SLATimerProps) {
  const isTerminal = status === 'Resolved' || status === 'Closed';
  const [now, setNow] = useState(Date.now());

  useEffect(() => {
    if (isTerminal) return;
    const interval = setInterval(() => setNow(Date.now()), 1000);
    return () => clearInterval(interval);
  }, [isTerminal]);

  if (isTerminal) {
    return (
      <div className={`inline-flex items-center gap-2 rounded-lg border px-3 py-1.5 text-xs font-medium bg-gray-50 border-gray-200 text-gray-500 ${compact ? '' : ''}`}>
        SLA {status === 'Closed' ? 'closed' : 'met'}
      </div>
    );
  }

  const dueMs = new Date(dueDate).getTime();
  const createdMs = new Date(createdAt).getTime();
  const totalMs = Math.max(dueMs - createdMs, 1);
  const remainingMs = dueMs - now;
  const remainingSec = Math.floor(remainingMs / 1000);

  const state = getSlaState(remainingMs, totalMs, escalated);
  const styles = stateStyles[state];

  return (
    <div className={`rounded-lg border ${styles.bg} ${compact ? 'px-3 py-2' : 'px-4 py-3'}`}>
      <div className="flex items-center justify-between gap-3">
        <div>
          <p className={`text-xs font-medium uppercase tracking-wide ${styles.text} opacity-80`}>
            {styles.label}
          </p>
          <p className={`font-mono font-bold ${compact ? 'text-lg' : 'text-2xl'} ${styles.text}`}>
            {remainingMs <= 0 ? '-' : ''}{formatDuration(remainingSec)}
          </p>
        </div>
        {!compact && (
          <div className={`h-10 w-10 rounded-full flex items-center justify-center text-lg ${styles.bg} ${styles.text}`}>
            {state === 'healthy' ? '✓' : state === 'warning' ? '!' : '⚠'}
          </div>
        )}
      </div>
      {!compact && (
        <p className={`text-xs mt-1 ${styles.text} opacity-70`}>
          {remainingMs <= 0
            ? `Overdue by ${formatDuration(Math.abs(remainingSec))}`
            : `Due ${new Date(dueDate).toLocaleString()}`}
        </p>
      )}
    </div>
  );
}

export { getSlaState };
