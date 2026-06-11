import { apiClient } from './apiClient';
import type { ApiResponse, Attachment } from '../types';

export const attachmentService = {
  async getByTicket(ticketId: number): Promise<Attachment[]> {
    const { data } = await apiClient.get<ApiResponse<Attachment[]>>(`/attachment/ticket/${ticketId}`);
    return data.data;
  },

  async upload(ticketId: number, file: File): Promise<Attachment> {
    const formData = new FormData();
    formData.append('file', file);

    const { data } = await apiClient.post<ApiResponse<Attachment>>(
      `/attachment/ticket/${ticketId}`,
      formData,
      {
        headers: { 'Content-Type': 'multipart/form-data' },
      }
    );
    return data.data;
  },

  async delete(attachmentId: number): Promise<void> {
    await apiClient.delete(`/attachment/${attachmentId}`);
  },

  async download(attachmentId: number, fileName: string): Promise<void> {
    const { data } = await apiClient.get<Blob>(`/attachment/${attachmentId}/download`, {
      responseType: 'blob',
    });

    const url = window.URL.createObjectURL(data);
    const link = document.createElement('a');
    link.href = url;
    link.download = fileName;
    document.body.appendChild(link);
    link.click();
    link.remove();
    window.URL.revokeObjectURL(url);
  },
};
