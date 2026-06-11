import { apiClient } from './apiClient';
import type { ApiResponse } from '../types';
import type {
  AgentPerformance,
  DashboardKpi,
  ReportFilter,
  TicketStatistics,
} from '../types/reports';

export const reportService = {
  async getDashboardKpis(filter: ReportFilter = {}): Promise<DashboardKpi> {
    const { data } = await apiClient.get<ApiResponse<DashboardKpi>>('/report/dashboard-kpis', { params: filter });
    return data.data;
  },

  async getTicketStatistics(filter: ReportFilter = {}): Promise<TicketStatistics> {
    const { data } = await apiClient.get<ApiResponse<TicketStatistics>>('/report/ticket-statistics', { params: filter });
    return data.data;
  },

  async getAgentPerformance(filter: ReportFilter = {}): Promise<AgentPerformance[]> {
    const { data } = await apiClient.get<ApiResponse<AgentPerformance[]>>('/report/agent-performance', { params: filter });
    return data.data;
  },
};
