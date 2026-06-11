import { apiClient } from './apiClient';
import type { ApiResponse, Notification } from '../types';

export const notificationService = {
  async getNotifications(): Promise<Notification[]> {
    const { data } = await apiClient.get<ApiResponse<Notification[]>>('/notification');
    return data.data;
  },

  async getUnreadCount(): Promise<number> {
    const { data } = await apiClient.get<ApiResponse<{ count: number }>>('/notification/unread-count');
    return data.data.count;
  },

  async markAsRead(id: number): Promise<void> {
    await apiClient.put(`/notification/${id}/read`);
  },

  async markAllAsRead(): Promise<void> {
    await apiClient.put('/notification/read-all');
  },
};
