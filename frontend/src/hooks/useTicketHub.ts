import { useEffect } from 'react';
import { useQueryClient } from '@tanstack/react-query';
import {
  getHubConnection,
  joinTicketGroup,
  leaveTicketGroup,
  onHubEvent,
  startHubConnection,
} from '../services/signalRService';
import { HubEvents } from '../types/hub';
import { useToast } from '../contexts/ToastContext';
import type { Comment, Ticket } from '../types';

interface UseTicketHubOptions {
  ticketId: number;
  onComment?: (comment: Comment) => void;
  enabled?: boolean;
}

export function useTicketHub({ ticketId, onComment, enabled = true }: UseTicketHubOptions) {
  const queryClient = useQueryClient();
  const { showToast } = useToast();

  useEffect(() => {
    if (!enabled || isNaN(ticketId)) return;

    let unsubComment: (() => void) | undefined;
    let unsubStatus: (() => void) | undefined;
    let unsubAssignment: (() => void) | undefined;
    let unsubSla: (() => void) | undefined;

    const setup = async () => {
      try {
        await startHubConnection();
        await joinTicketGroup(ticketId);

        unsubComment = onHubEvent<Comment>(HubEvents.ReceiveComment, (comment) => {
          onComment?.(comment);
          queryClient.invalidateQueries({ queryKey: ['comments', ticketId] });
        });

        unsubStatus = onHubEvent<Ticket>(HubEvents.ReceiveStatusUpdate, (ticket) => {
          queryClient.setQueryData(['ticket', ticketId], (old: Ticket & { auditHistory?: unknown[] } | undefined) =>
            old ? { ...old, ...ticket } : old
          );
          queryClient.invalidateQueries({ queryKey: ['ticket', ticketId] });
          queryClient.invalidateQueries({ queryKey: ['tickets'] });
          showToast(`Ticket status updated to ${ticket.status}`, 'info');
        });

        unsubAssignment = onHubEvent<Ticket>(HubEvents.ReceiveAssignment, (ticket) => {
          queryClient.setQueryData(['ticket', ticketId], (old: Ticket & { auditHistory?: unknown[] } | undefined) =>
            old ? { ...old, ...ticket } : old
          );
          queryClient.invalidateQueries({ queryKey: ['ticket', ticketId] });
          showToast(`Ticket assigned to ${ticket.assignedToName ?? 'agent'}`, 'info');
        });

        unsubSla = onHubEvent<Ticket>(HubEvents.ReceiveSlaEscalation, (ticket) => {
          queryClient.setQueryData(['ticket', ticketId], (old: Ticket & { auditHistory?: unknown[] } | undefined) =>
            old ? { ...old, ...ticket, escalated: true } : old
          );
          queryClient.invalidateQueries({ queryKey: ['ticket', ticketId] });
          queryClient.invalidateQueries({ queryKey: ['tickets'] });
          queryClient.invalidateQueries({ queryKey: ['tickets', 'breached'] });
          showToast(`SLA breached on ticket ${ticket.ticketNumber}`, 'warning');
        });

        const conn = getHubConnection();
        conn.onreconnected(async () => {
          await joinTicketGroup(ticketId);
        });
      } catch {
        // Hub connection failed 
      }
    };

    setup();

    return () => {
      unsubComment?.();
      unsubStatus?.();
      unsubAssignment?.();
      unsubSla?.();
      leaveTicketGroup(ticketId);
    };
  }, [ticketId, enabled, queryClient, showToast, onComment]);
}
