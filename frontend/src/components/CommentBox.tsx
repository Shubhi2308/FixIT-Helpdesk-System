import { useState, type FormEvent } from 'react';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import axios from 'axios';
import { commentService } from '../services/commentService';
import { useAuth } from '../contexts/AuthContext';
import type { Comment } from '../types';

interface CommentBoxProps {
  ticketId: number;
  liveComments?: Comment[];
}

export default function CommentBox({ ticketId, liveComments = [] }: CommentBoxProps) {
  const { hasRole, user } = useAuth();
  const isAgent = hasRole('Agent', 'Supervisor');
  const queryClient = useQueryClient();

  const [message, setMessage] = useState('');
  const [isInternal, setIsInternal] = useState(false);
  const [error, setError] = useState('');

  const { data: fetchedComments = [], isLoading } = useQuery({
    queryKey: ['comments', ticketId],
    queryFn: () => commentService.getComments(ticketId),
  });

  const mutation = useMutation({
    mutationFn: commentService.addComment,
    onSuccess: () => {
      setMessage('');
      setIsInternal(false);
      setError('');
      queryClient.invalidateQueries({ queryKey: ['comments', ticketId] });
    },
    onError: (err) => {
      setError(axios.isAxiosError(err) ? err.response?.data?.message ?? 'Failed to post comment.' : 'Error');
    },
  });

  const handleSubmit = (e: FormEvent) => {
    e.preventDefault();
    if (!message.trim()) return;
    mutation.mutate({ ticketId, message: message.trim(), isInternal: isAgent && isInternal });
  };

  const mergedComments = mergeComments(fetchedComments, liveComments, isAgent);

  return (
    <div className="bg-white rounded-xl border border-gray-200 shadow-sm">
      <div className="p-6 border-b border-gray-100">
        <h2 className="text-lg font-semibold text-gray-900">Comments</h2>
        <p className="text-sm text-gray-500 mt-0.5">{mergedComments.length} message(s)</p>
      </div>

      <div className="max-h-96 overflow-y-auto p-6 space-y-4">
        {isLoading && (
          <div className="flex justify-center py-8">
            <div className="h-6 w-6 animate-spin rounded-full border-2 border-primary-200 border-t-primary-600" />
          </div>
        )}

        {!isLoading && mergedComments.length === 0 && (
          <p className="text-sm text-gray-500 text-center py-8">No comments yet. Start the conversation.</p>
        )}

        {mergedComments.map((comment) => {
          const isOwn = comment.userId === user?.id;
          return (
            <div
              key={comment.commentId}
              className={`flex ${isOwn ? 'justify-end' : 'justify-start'}`}
            >
              <div
                className={`max-w-[80%] rounded-xl px-4 py-3 ${
                  isOwn
                    ? 'bg-primary-600 text-white'
                    : comment.isInternal
                    ? 'bg-amber-50 border border-amber-200 text-gray-900'
                    : 'bg-gray-100 text-gray-900'
                }`}
              >
                <div className="flex items-center gap-2 mb-1">
                  <span className={`text-xs font-medium ${isOwn ? 'text-primary-100' : 'text-gray-500'}`}>
                    {comment.userName}
                  </span>
                  {comment.isInternal && (
                    <span className="text-xs bg-amber-200 text-amber-800 rounded px-1.5 py-0.5">Internal</span>
                  )}
                </div>
                <p className="text-sm whitespace-pre-wrap">{comment.message}</p>
                <p className={`text-xs mt-1 ${isOwn ? 'text-primary-200' : 'text-gray-400'}`}>
                  {new Date(comment.createdAt).toLocaleString()}
                </p>
              </div>
            </div>
          );
        })}
      </div>

      <form onSubmit={handleSubmit} className="p-6 border-t border-gray-100 space-y-3">
        {error && (
          <div className="rounded-lg bg-red-50 border border-red-200 px-3 py-2 text-sm text-red-700">
            {error}
          </div>
        )}
        <textarea
          value={message}
          onChange={(e) => setMessage(e.target.value)}
          rows={3}
          placeholder="Write a comment..."
          className="w-full rounded-lg border border-gray-300 px-4 py-2.5 text-sm focus:border-primary-500 focus:outline-none focus:ring-2 focus:ring-primary-500/20 resize-none"
        />
        <div className="flex items-center justify-between">
          {isAgent && (
            <label className="flex items-center gap-2 text-sm text-gray-600 cursor-pointer">
              <input
                type="checkbox"
                checked={isInternal}
                onChange={(e) => setIsInternal(e.target.checked)}
                className="rounded border-gray-300 text-primary-600 focus:ring-primary-500"
              />
              Internal note (agents only)
            </label>
          )}
          <button
            type="submit"
            disabled={!message.trim() || mutation.isPending}
            className="ml-auto rounded-lg bg-primary-600 px-4 py-2 text-sm font-semibold text-white hover:bg-primary-700 disabled:opacity-50 transition-colors"
          >
            {mutation.isPending ? 'Posting...' : 'Post Comment'}
          </button>
        </div>
      </form>
    </div>
  );
}

function mergeComments(
  fetched: Comment[],
  live: Comment[],
  isAgent: boolean
): Comment[] {
  const map = new Map<number, Comment>();

  for (const c of fetched) {
    if (!c.isInternal || isAgent) {
      map.set(c.commentId, c);
    }
  }

  for (const c of live) {
    if (!c.isInternal || isAgent) {
      map.set(c.commentId, c);
    }
  }

  return Array.from(map.values()).sort(
    (a, b) => new Date(a.createdAt).getTime() - new Date(b.createdAt).getTime()
  );
}
