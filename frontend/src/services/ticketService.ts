import { apiClient } from './apiClient';
import type { ApiResponse, AuditLog, Category, PagedResult, Ticket, TicketDetail, User } from '../types';

export interface TicketFilterParams {
  status?: string;
  priority?: string;
  categoryId?: number;
  assignedToUserId?: string;
  search?: string;
  escalated?: boolean;
  sortBy?: string;
  sortDirection?: string;
  pageNumber?: number;
  pageSize?: number;
}

export interface CreateTicketPayload {
  title: string;
  description: string;
  priority: string;
  categoryId: number;
}

export const ticketService = {
  async getTickets(params: TicketFilterParams = {}): Promise<PagedResult<Ticket>> {
    const { data } = await apiClient.get<ApiResponse<PagedResult<Ticket>>>('/ticket', { params });
    return data.data;
  },

  async getTicketById(id: number): Promise<TicketDetail> {
    const { data } = await apiClient.get<ApiResponse<TicketDetail>>(`/ticket/${id}`);
    return data.data;
  },

  async createTicket(payload: CreateTicketPayload): Promise<Ticket> {
    const { data } = await apiClient.post<ApiResponse<Ticket>>('/ticket', payload);
    return data.data;
  },

  async updateStatus(id: number, status: string): Promise<Ticket> {
    const { data } = await apiClient.put<ApiResponse<Ticket>>(`/ticket/${id}/status`, { status });
    return data.data;
  },

  async assignTicket(id: number, assignedToUserId: string): Promise<Ticket> {
    const { data } = await apiClient.put<ApiResponse<Ticket>>(`/ticket/${id}/assign`, { assignedToUserId });
    return data.data;
  },

  async closeTicket(id: number): Promise<Ticket> {
    const { data } = await apiClient.put<ApiResponse<Ticket>>(`/ticket/${id}/close`);
    return data.data;
  },

  async getBreachedTickets(): Promise<Ticket[]> {
    const { data } = await apiClient.get<ApiResponse<Ticket[]>>('/ticket/breached');
    return data.data;
  },

  async getAuditHistory(id: number): Promise<AuditLog[]> {
    const { data } = await apiClient.get<ApiResponse<AuditLog[]>>(`/ticket/${id}/audit-history`);
    return data.data;
  },
};

export const categoryService = {
  async getCategories(): Promise<Category[]> {
    const { data } = await apiClient.get<ApiResponse<Category[]>>('/category');
    return data.data;
  },

  async getAgents(): Promise<User[]> {
    const { data } = await apiClient.get<ApiResponse<User[]>>('/category/agents');
    return data.data;
  },
};
