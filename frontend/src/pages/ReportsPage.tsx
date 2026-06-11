import { useState } from 'react';
import { useQuery } from '@tanstack/react-query';
import MainLayout from '../layouts/MainLayout';
import KpiCard from '../components/KpiCard';
import TicketsPerDayChart from '../components/charts/TicketsPerDayChart';
import CategoryPieChart from '../components/charts/CategoryPieChart';
import StatusBarChart from '../components/charts/StatusBarChart';
import AgentPerformanceChart from '../components/charts/AgentPerformanceChart';
import AvgResolutionChart from '../components/charts/AvgResolutionChart';
import { reportService } from '../services/reportService';
import { useAuth } from '../contexts/AuthContext';

const DAY_OPTIONS = [7, 14, 30, 60, 90];

export default function ReportsPage() {
  const { hasRole } = useAuth();
  const isSupervisor = hasRole('Supervisor');
  const [days, setDays] = useState(30);

  const filter = { days };

  const { data: kpis, isLoading: loadingKpis } = useQuery({
    queryKey: ['reports', 'kpis', days],
    queryFn: () => reportService.getDashboardKpis(filter),
  });

  const { data: stats, isLoading: loadingStats } = useQuery({
    queryKey: ['reports', 'statistics', days],
    queryFn: () => reportService.getTicketStatistics(filter),
  });

  const { data: agentPerformance, isLoading: loadingAgents } = useQuery({
    queryKey: ['reports', 'agents', days],
    queryFn: () => reportService.getAgentPerformance(filter),
    enabled: isSupervisor,
  });

  const isLoading = loadingKpis || loadingStats;

  return (
    <MainLayout>
      <div className="max-w-7xl mx-auto">
        <div className="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-4 mb-6">
          <div>
            <h1 className="text-2xl font-bold text-gray-900">Reports & Analytics</h1>
            <p className="text-gray-500 mt-1">Helpdesk performance metrics and trends</p>
          </div>
          <select
            value={days}
            onChange={(e) => setDays(Number(e.target.value))}
            className="rounded-lg border border-gray-300 px-4 py-2 text-sm bg-white focus:border-primary-500 focus:outline-none"
          >
            {DAY_OPTIONS.map((d) => (
              <option key={d} value={d}>Last {d} days</option>
            ))}
          </select>
        </div>

        {isLoading ? (
          <div className="flex justify-center py-20">
            <div className="h-10 w-10 animate-spin rounded-full border-4 border-primary-200 border-t-primary-600" />
          </div>
        ) : (
          <>
            <div className="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-6 gap-4 mb-8">
              <KpiCard label="Total Tickets" value={kpis?.totalTickets ?? 0} color="blue" />
              <KpiCard label="Open" value={kpis?.openTickets ?? 0} color="gray" />
              <KpiCard label="In Progress" value={kpis?.inProgressTickets ?? 0} color="purple" />
              <KpiCard label="Escalated" value={kpis?.escalatedTickets ?? 0} color="red" />
              <KpiCard
                label="SLA Breach %"
                value={`${kpis?.slaBreachPercentage ?? 0}%`}
                color={ (kpis?.slaBreachPercentage ?? 0) > 10 ? 'red' : 'green'}
              />
              <KpiCard
                label="Avg Resolution"
                value={`${kpis?.averageResolutionHours ?? 0}h`}
                color="orange"
              />
            </div>

            <div className="grid grid-cols-1 lg:grid-cols-2 gap-6 mb-6">
              <div className="bg-white rounded-xl border border-gray-200 p-6 shadow-sm">
                <h2 className="text-lg font-semibold text-gray-900 mb-4">Tickets Per Day</h2>
                <TicketsPerDayChart data={stats?.ticketsPerDay ?? []} />
              </div>

              <div className="bg-white rounded-xl border border-gray-200 p-6 shadow-sm">
                <h2 className="text-lg font-semibold text-gray-900 mb-4">Tickets by Category</h2>
                <CategoryPieChart data={stats?.ticketsByCategory ?? []} />
              </div>
            </div>

            <div className="grid grid-cols-1 lg:grid-cols-2 gap-6 mb-6">
              <div className="bg-white rounded-xl border border-gray-200 p-6 shadow-sm">
                <h2 className="text-lg font-semibold text-gray-900 mb-4">Open vs Closed (All Statuses)</h2>
                <StatusBarChart data={stats?.ticketsByStatus ?? []} />
              </div>

              <div className="bg-white rounded-xl border border-gray-200 p-6 shadow-sm">
                <h2 className="text-lg font-semibold text-gray-900 mb-4">Average Resolution Time</h2>
                <AvgResolutionChart data={stats?.avgResolutionTime ?? []} />
              </div>
            </div>

            {isSupervisor && (
              <div className="bg-white rounded-xl border border-gray-200 p-6 shadow-sm mb-6">
                <h2 className="text-lg font-semibold text-gray-900 mb-4">Agent Performance</h2>
                {loadingAgents ? (
                  <div className="flex justify-center py-12">
                    <div className="h-8 w-8 animate-spin rounded-full border-4 border-primary-200 border-t-primary-600" />
                  </div>
                ) : (
                  <>
                    <AgentPerformanceChart data={agentPerformance ?? []} />
                    {(agentPerformance?.length ?? 0) > 0 && (
                      <div className="mt-6 overflow-x-auto">
                        <table className="w-full text-sm">
                          <thead>
                            <tr className="border-b border-gray-200 text-left text-gray-500">
                              <th className="pb-3 pr-4 font-medium">Agent</th>
                              <th className="pb-3 pr-4 font-medium">Department</th>
                              <th className="pb-3 pr-4 font-medium">Assigned</th>
                              <th className="pb-3 pr-4 font-medium">Resolved</th>
                              <th className="pb-3 pr-4 font-medium">Escalated</th>
                              <th className="pb-3 pr-4 font-medium">Avg Hours</th>
                              <th className="pb-3 font-medium">Resolution Rate</th>
                            </tr>
                          </thead>
                          <tbody>
                            {agentPerformance?.map((agent) => (
                              <tr key={agent.agentId} className="border-b border-gray-50">
                                <td className="py-3 pr-4 font-medium text-gray-900">{agent.agentName}</td>
                                <td className="py-3 pr-4 text-gray-600">{agent.department}</td>
                                <td className="py-3 pr-4">{agent.totalAssigned}</td>
                                <td className="py-3 pr-4 text-green-700">{agent.totalResolved}</td>
                                <td className="py-3 pr-4 text-red-600">{agent.totalEscalated}</td>
                                <td className="py-3 pr-4">{agent.avgResolutionHours ?? '—'}</td>
                                <td className="py-3">{agent.resolutionRate}%</td>
                              </tr>
                            ))}
                          </tbody>
                        </table>
                      </div>
                    )}
                  </>
                )}
              </div>
            )}

            <div className="grid grid-cols-2 md:grid-cols-4 gap-4">
              <KpiCard label="Created Today" value={kpis?.ticketsCreatedToday ?? 0} color="blue" subtext="New tickets" />
              <KpiCard label="Resolved Today" value={kpis?.ticketsResolvedToday ?? 0} color="green" subtext="Closed today" />
              <KpiCard label="Resolved Total" value={kpis?.resolvedTickets ?? 0} color="green" />
              <KpiCard label="Closed Total" value={kpis?.closedTickets ?? 0} color="gray" />
            </div>
          </>
        )}
      </div>
    </MainLayout>
  );
}
