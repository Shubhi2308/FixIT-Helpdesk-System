import { apiClient } from './apiClient';
import type { ApiResponse, Comment } from '../types';

export interface CreateCommentPayload {
  ticketId: number;
  message: string;
  isInternal?: boolean;
}

export const commentService = {
  async getComments(ticketId: number): Promise<Comment[]> {
    const { data } = await apiClient.get<ApiResponse<Comment[]>>(`/comment/ticket/${ticketId}`);
    return data.data;
  },

  async addComment(payload: CreateCommentPayload): Promise<Comment> {
    const { data } = await apiClient.post<ApiResponse<Comment>>('/comment', payload);
    return data.data;
  },
};
