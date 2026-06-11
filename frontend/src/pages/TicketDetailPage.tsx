import { useState, useCallback } from 'react';
import { Link, useParams } from 'react-router-dom';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import axios from 'axios';
import MainLayout from '../layouts/MainLayout';
import StatusBadge, { statusLabels } from '../components/StatusBadge';
import PriorityBadge from '../components/PriorityBadge';
import TicketTimeline from '../components/TicketTimeline';
import CommentBox from '../components/CommentBox';
import AttachmentPanel from '../components/AttachmentPanel';
import SLATimer from '../components/SLATimer';
import { ticketService, categoryService } from '../services/ticketService';
import { useAuth } from '../contexts/AuthContext';
import { useTicketHub } from '../hooks/useTicketHub';
import type { Comment, TicketStatus } from '../types';

const STATUS_TRANSITIONS: Record<TicketStatus, TicketStatus[]> = {
  Open: ['InProgress'],
  InProgress: ['Pending', 'Resolved'],
  Pending: ['InProgress', 'Resolved'],
  Resolved: ['Closed', 'InProgress'],
  Closed: [],
};

export default function TicketDetailPage() {
  const { id } = useParams<{ id: string }>();
  const ticketId = Number(id);
  const { hasRole, user } = useAuth();
  const queryClient = useQueryClient();
  const isAgent = hasRole('Agent', 'Supervisor');
  const isSupervisor = hasRole('Supervisor');

  const [actionError, setActionError] = useState('');
  const [selectedStatus, setSelectedStatus] = useState('');
  const [selectedAgent, setSelectedAgent] = useState('');
  const [liveComments, setLiveComments] = useState<Comment[]>([]);

  const handleLiveComment = useCallback((comment: Comment) => {
    setLiveComments((prev) => {
      if (prev.some((c) => c.commentId === comment.commentId)) return prev;
      return [...prev, comment];
    });
  }, []);

  useTicketHub({ ticketId, onComment: handleLiveComment, enabled: !isNaN(ticketId) });

  const { data: ticket, isLoading, isError } = useQuery({
    queryKey: ['ticket', ticketId],
    queryFn: () => ticketService.getTicketById(ticketId),
    enabled: !isNaN(ticketId),
  });

  const { data: agents } = useQuery({
    queryKey: ['agents'],
    queryFn: categoryService.getAgents,
    enabled: isAgent,
  });

  const invalidate = () => {
    queryClient.invalidateQueries({ queryKey: ['ticket', ticketId] });
    queryClient.invalidateQueries({ queryKey: ['tickets'] });
  };

  const statusMutation = useMutation({
    mutationFn: (status: string) => ticketService.updateStatus(ticketId, status),
    onSuccess: () => { setSelectedStatus(''); setActionError(''); invalidate(); },
    onError: (err) => {
      setActionError(axios.isAxiosError(err) ? err.response?.data?.message ?? 'Failed to update status.' : 'Error');
    },
  });

  const assignMutation = useMutation({
    mutationFn: (assignedToUserId: string) => ticketService.assignTicket(ticketId, assignedToUserId),
    onSuccess: () => { setSelectedAgent(''); setActionError(''); invalidate(); },
    onError: (err) => {
      setActionError(axios.isAxiosError(err) ? err.response?.data?.message ?? 'Failed to assign ticket.' : 'Error');
    },
  });

  const closeMutation = useMutation({
    mutationFn: () => ticketService.closeTicket(ticketId),
    onSuccess: () => { setActionError(''); invalidate(); },
    onError: (err) => {
      setActionError(axios.isAxiosError(err) ? err.response?.data?.message ?? 'Failed to close ticket.' : 'Error');
    },
  });

  if (isLoading) {
    return (
      <MainLayout>
        <div className="flex justify-center py-20">
          <div className="h-10 w-10 animate-spin rounded-full border-4 border-primary-200 border-t-primary-600" />
        </div>
      </MainLayout>
    );
  }

  if (isError || !ticket) {
    return (
      <MainLayout>
        <div className="text-center py-20">
          <p className="text-gray-500 mb-4">Ticket not found or access denied.</p>
          <Link to="/tickets" className="text-primary-600 font-medium">Back to tickets</Link>
        </div>
      </MainLayout>
    );
  }

  const allowedTransitions = STATUS_TRANSITIONS[ticket.status] ?? [];
  const isOverdue = !['Resolved', 'Closed'].includes(ticket.status) && new Date(ticket.dueDate) < new Date();

  return (
    <MainLayout>
      <div className="max-w-5xl mx-auto">
        <Link to="/tickets" className="text-sm text-primary-600 hover:text-primary-700 font-medium mb-4 inline-block">
          ← Back to tickets
        </Link>

        <div className="bg-white rounded-xl border border-gray-200 shadow-sm overflow-hidden mb-6">
          <div className="p-6 border-b border-gray-100">
            <div className="flex flex-wrap items-start justify-between gap-4 mb-4">
              <div>
                <p className="text-xs font-mono text-gray-400 mb-1">{ticket.ticketNumber}</p>
                <h1 className="text-2xl font-bold text-gray-900">{ticket.title}</h1>
              </div>
              <div className="flex gap-2">
                <StatusBadge status={ticket.status} size="md" />
                <PriorityBadge priority={ticket.priority} size="md" />
              </div>
            </div>

            <p className="text-gray-600 whitespace-pre-wrap">{ticket.description}</p>
          </div>

          <div className="grid grid-cols-2 sm:grid-cols-4 gap-4 p-6 bg-gray-50 text-sm">
            <div>
              <p className="text-gray-500 mb-0.5">Category</p>
              <p className="font-medium text-gray-900">{ticket.categoryName}</p>
            </div>
            <div>
              <p className="text-gray-500 mb-0.5">Created by</p>
              <p className="font-medium text-gray-900">{ticket.createdByName}</p>
            </div>
            <div>
              <p className="text-gray-500 mb-0.5">Assigned to</p>
              <p className="font-medium text-gray-900">{ticket.assignedToName ?? 'Unassigned'}</p>
            </div>
            <div>
              <p className="text-gray-500 mb-0.5">Due date</p>
              <p className={`font-medium ${isOverdue ? 'text-red-600' : 'text-gray-900'}`}>
                {new Date(ticket.dueDate).toLocaleString()}
                {isOverdue && ' (Overdue)'}
              </p>
            </div>
          </div>

          <div className="p-6 border-t border-gray-100">
            <SLATimer
              dueDate={ticket.dueDate}
              createdAt={ticket.createdAt}
              escalated={ticket.escalated}
              status={ticket.status}
            />
          </div>
        </div>

        {isAgent && ticket.status !== 'Closed' && (
          <div className="bg-white rounded-xl border border-gray-200 p-6 shadow-sm mb-6">
            <h2 className="text-lg font-semibold text-gray-900 mb-4">Agent Actions</h2>

            {actionError && (
              <div className="rounded-lg bg-red-50 border border-red-200 px-4 py-3 text-sm text-red-700 mb-4">
                {actionError}
              </div>
            )}

            <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-4">
              {allowedTransitions.filter((s) => s !== 'Closed').length > 0 && (
                <div>
                  <label className="block text-sm font-medium text-gray-700 mb-1">Update Status</label>
                  <div className="flex gap-2">
                    <select
                      value={selectedStatus}
                      onChange={(e) => setSelectedStatus(e.target.value)}
                      className="flex-1 rounded-lg border border-gray-300 px-3 py-2 text-sm bg-white"
                    >
                      <option value="">Select status</option>
                      {allowedTransitions.filter((s) => s !== 'Closed').map((s) => (
                        <option key={s} value={s}>{statusLabels[s]}</option>
                      ))}
                    </select>
                    <button
                      disabled={!selectedStatus || statusMutation.isPending}
                      onClick={() => selectedStatus && statusMutation.mutate(selectedStatus)}
                      className="rounded-lg bg-primary-600 px-4 py-2 text-sm font-medium text-white hover:bg-primary-700 disabled:opacity-50"
                    >
                      Update
                    </button>
                  </div>
                </div>
              )}

              <div>
                <label className="block text-sm font-medium text-gray-700 mb-1">Assign To</label>
                <div className="flex gap-2">
                  <select
                    value={selectedAgent}
                    onChange={(e) => setSelectedAgent(e.target.value)}
                    className="flex-1 rounded-lg border border-gray-300 px-3 py-2 text-sm bg-white"
                  >
                    <option value="">Select agent</option>
                    {agents?.map((a) => (
                      <option key={a.id} value={a.id}>{a.fullName}</option>
                    ))}
                  </select>
                  <button
                    disabled={!selectedAgent || assignMutation.isPending}
                    onClick={() => selectedAgent && assignMutation.mutate(selectedAgent)}
                    className="rounded-lg bg-primary-600 px-4 py-2 text-sm font-medium text-white hover:bg-primary-700 disabled:opacity-50"
                  >
                    Assign
                  </button>
                </div>
              </div>

              {ticket.status === 'Resolved' && (
                <div className="flex items-end">
                  <button
                    disabled={closeMutation.isPending}
                    onClick={() => closeMutation.mutate()}
                    className="w-full rounded-lg bg-gray-800 px-4 py-2 text-sm font-medium text-white hover:bg-gray-900 disabled:opacity-50"
                  >
                    Close Ticket
                  </button>
                </div>
              )}

              {isAgent && !isSupervisor && user && !ticket.assignedToUserId && (
                <div className="flex items-end">
                  <button
                    disabled={assignMutation.isPending}
                    onClick={() => assignMutation.mutate(user.id)}
                    className="w-full rounded-lg border border-primary-600 px-4 py-2 text-sm font-medium text-primary-600 hover:bg-primary-50 disabled:opacity-50"
                  >
                    Assign to Me
                  </button>
                </div>
              )}
            </div>
          </div>
        )}

        <AttachmentPanel
          ticketId={ticketId}
          canUpload={ticket.status !== 'Closed'}
        />

        <div className="bg-white rounded-xl border border-gray-200 p-6 shadow-sm mb-6">
          <h2 className="text-lg font-semibold text-gray-900 mb-6">Audit History</h2>
          <TicketTimeline auditLogs={ticket.auditHistory ?? []} />
        </div>

        <CommentBox ticketId={ticketId} liveComments={liveComments} />
      </div>
    </MainLayout>
  );
}
