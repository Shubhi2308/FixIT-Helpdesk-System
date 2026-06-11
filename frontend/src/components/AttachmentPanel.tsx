import { useRef, useState, type ChangeEvent } from 'react';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import axios from 'axios';
import { attachmentService } from '../services/attachmentService';
import type { Attachment } from '../types';

const ALLOWED_EXTENSIONS = ['.jpg', '.jpeg', '.png', '.pdf', '.txt', '.zip'];
const MAX_SIZE_MB = 10;

function formatFileSize(bytes: number): string {
  if (bytes < 1024) return `${bytes} B`;
  if (bytes < 1024 * 1024) return `${(bytes / 1024).toFixed(1)} KB`;
  return `${(bytes / (1024 * 1024)).toFixed(1)} MB`;
}

interface AttachmentPanelProps {
  ticketId: number;
  canUpload: boolean;
}

export default function AttachmentPanel({ ticketId, canUpload }: AttachmentPanelProps) {
  const queryClient = useQueryClient();
  const fileInputRef = useRef<HTMLInputElement>(null);
  const [error, setError] = useState('');
  const [downloadingId, setDownloadingId] = useState<number | null>(null);
  const [deletingId, setDeletingId] = useState<number | null>(null);

  const { data: attachments = [], isLoading } = useQuery({
    queryKey: ['attachments', ticketId],
    queryFn: () => attachmentService.getByTicket(ticketId),
  });

  const uploadMutation = useMutation({
    mutationFn: (file: File) => attachmentService.upload(ticketId, file),
    onSuccess: () => {
      setError('');
      queryClient.invalidateQueries({ queryKey: ['attachments', ticketId] });
      if (fileInputRef.current) fileInputRef.current.value = '';
    },
    onError: (err) => {
      setError(
        axios.isAxiosError(err)
          ? err.response?.data?.message ?? 'Failed to upload file.'
          : 'Failed to upload file.'
      );
    },
  });

  const handleFileChange = (e: ChangeEvent<HTMLInputElement>) => {
    const file = e.target.files?.[0];
    if (!file) return;

    setError('');
    const ext = file.name.slice(file.name.lastIndexOf('.')).toLowerCase();
    if (!ALLOWED_EXTENSIONS.includes(ext)) {
      setError(`File type not allowed. Allowed: ${ALLOWED_EXTENSIONS.join(', ')}`);
      e.target.value = '';
      return;
    }
    if (file.size > MAX_SIZE_MB * 1024 * 1024) {
      setError(`File exceeds ${MAX_SIZE_MB} MB limit.`);
      e.target.value = '';
      return;
    }

    uploadMutation.mutate(file);
  };

  const deleteMutation = useMutation({
    mutationFn: (attachmentId: number) => attachmentService.delete(attachmentId),
    onSuccess: () => {
      setError('');
      queryClient.invalidateQueries({ queryKey: ['attachments', ticketId] });
    },
    onError: (err) => {
      setError(
        axios.isAxiosError(err)
          ? err.response?.data?.message ?? 'Failed to delete file.'
          : 'Failed to delete file.'
      );
    },
  });

  const handleDownload = async (attachment: Attachment) => {
    setDownloadingId(attachment.attachmentId);
    try {
      await attachmentService.download(attachment.attachmentId, attachment.fileName);
    } catch {
      setError('Failed to download file.');
    } finally {
      setDownloadingId(null);
    }
  };

  const handleDelete = (attachment: Attachment) => {
    if (!window.confirm(`Delete "${attachment.fileName}"? This cannot be undone.`)) {
      return;
    }
    setDeletingId(attachment.attachmentId);
    deleteMutation.mutate(attachment.attachmentId, {
      onSettled: () => setDeletingId(null),
    });
  };

  return (
    <div className="bg-white rounded-xl border border-gray-200 p-6 shadow-sm mb-6">
      <div className="flex flex-wrap items-center justify-between gap-3 mb-4">
        <h2 className="text-lg font-semibold text-gray-900">Attachments</h2>
        {canUpload && (
          <div>
            <input
              ref={fileInputRef}
              type="file"
              accept={ALLOWED_EXTENSIONS.join(',')}
              onChange={handleFileChange}
              className="hidden"
              id={`attachment-upload-${ticketId}`}
            />
            <label
              htmlFor={`attachment-upload-${ticketId}`}
              className={`inline-flex cursor-pointer items-center gap-2 rounded-lg border border-primary-600 px-4 py-2 text-sm font-medium text-primary-600 hover:bg-primary-50 transition-colors ${
                uploadMutation.isPending ? 'opacity-50 pointer-events-none' : ''
              }`}
            >
              {uploadMutation.isPending ? 'Uploading…' : 'Upload file'}
            </label>
          </div>
        )}
      </div>

      <p className="text-xs text-gray-500 mb-4">
        Allowed: {ALLOWED_EXTENSIONS.join(', ')} — max {MAX_SIZE_MB} MB
      </p>

      {error && (
        <div className="rounded-lg bg-red-50 border border-red-200 px-4 py-3 text-sm text-red-700 mb-4">
          {error}
        </div>
      )}

      {isLoading ? (
        <div className="flex justify-center py-6">
          <div className="h-6 w-6 animate-spin rounded-full border-2 border-primary-200 border-t-primary-600" />
        </div>
      ) : attachments.length === 0 ? (
        <p className="text-sm text-gray-500 py-4 text-center">No attachments yet.</p>
      ) : (
        <ul className="divide-y divide-gray-100">
          {attachments.map((attachment) => (
            <li
              key={attachment.attachmentId}
              className="flex flex-wrap items-center justify-between gap-3 py-3 first:pt-0 last:pb-0"
            >
              <div className="min-w-0 flex-1">
                <p className="text-sm font-medium text-gray-900 truncate">{attachment.fileName}</p>
                <p className="text-xs text-gray-500">
                  {formatFileSize(attachment.fileSizeBytes)} · {attachment.uploadedByName} ·{' '}
                  {new Date(attachment.uploadedAt).toLocaleString()}
                </p>
              </div>
              <div className="flex items-center gap-3">
                <button
                  type="button"
                  onClick={() => handleDownload(attachment)}
                  disabled={downloadingId === attachment.attachmentId}
                  className="text-sm font-medium text-primary-600 hover:text-primary-700 disabled:opacity-50"
                >
                  {downloadingId === attachment.attachmentId ? 'Downloading…' : 'Download'}
                </button>
                {canUpload && (
                  <button
                    type="button"
                    onClick={() => handleDelete(attachment)}
                    disabled={deletingId === attachment.attachmentId || deleteMutation.isPending}
                    className="text-sm font-medium text-red-600 hover:text-red-700 disabled:opacity-50"
                  >
                    {deletingId === attachment.attachmentId ? 'Deleting…' : 'Delete'}
                  </button>
                )}
              </div>
            </li>
          ))}
        </ul>
      )}
    </div>
  );
}
