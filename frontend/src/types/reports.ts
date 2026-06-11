export interface DashboardKpi {
  totalTickets: number;
  openTickets: number;
  inProgressTickets: number;
  pendingTickets: number;
  resolvedTickets: number;
  closedTickets: number;
  escalatedTickets: number;
  ticketsCreatedToday: number;
  ticketsResolvedToday: number;
  slaBreachPercentage: number;
  averageResolutionHours: number;
}

export interface DailyTicketStat {
  date: string;
  created: number;
  resolved: number;
}

export interface CategoryStat {
  categoryName: string;
  count: number;
}

export interface StatusStat {
  status: string;
  count: number;
}

export interface PriorityStat {
  priority: string;
  count: number;
}

export interface AvgResolutionStat {
  priority: string;
  categoryName: string;
  totalResolved: number;
  avgResolutionHours: number;
}

export interface TicketStatistics {
  ticketsPerDay: DailyTicketStat[];
  ticketsByCategory: CategoryStat[];
  ticketsByStatus: StatusStat[];
  ticketsByPriority: PriorityStat[];
  avgResolutionTime: AvgResolutionStat[];
}

export interface AgentPerformance {
  agentId: string;
  agentName: string;
  department: string;
  totalAssigned: number;
  totalResolved: number;
  totalEscalated: number;
  avgResolutionHours?: number;
  resolutionRate: number;
}

export interface ReportFilter {
  fromDate?: string;
  toDate?: string;
  days?: number;
}
