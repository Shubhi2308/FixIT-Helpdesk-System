import { Link } from 'react-router-dom';
import { useQuery } from '@tanstack/react-query';
import MainLayout from '../layouts/MainLayout';
import TicketCard from '../components/TicketCard';
import KpiCard from '../components/KpiCard';
import { ticketService } from '../services/ticketService';
import { reportService } from '../services/reportService';
import { useAuth } from '../contexts/AuthContext';

const ROLE_LABELS: Record<string, { label: string; color: string }> = {
  Employee: { label: 'Employee', color: 'bg-blue-100 text-blue-800' },
  Agent: { label: 'IT Agent', color: 'bg-green-100 text-green-800' },
  Supervisor: { label: 'Supervisor', color: 'bg-purple-100 text-purple-800' },
};

export default function DashboardPage() {
  const { user, hasRole } = useAuth();
  const isAgentOrSupervisor = hasRole('Agent', 'Supervisor');
  const primaryRole = user?.roles[0] ?? 'Employee';
  const roleInfo = ROLE_LABELS[primaryRole] ?? ROLE_LABELS.Employee;

  const { data: recentTickets } = useQuery({
    queryKey: ['tickets', 'recent'],
    queryFn: () => ticketService.getTickets({ pageNumber: 1, pageSize: 4, sortBy: 'createdAt', sortDirection: 'desc' }),
  });

  const { data: breachedTickets = [] } = useQuery({
    queryKey: ['tickets', 'breached'],
    queryFn: ticketService.getBreachedTickets,
    enabled: isAgentOrSupervisor,
    refetchInterval: 60_000,
  });

  const { data: kpis } = useQuery({
    queryKey: ['reports', 'kpis', 30],
    queryFn: () => reportService.getDashboardKpis({ days: 30 }),
    enabled: isAgentOrSupervisor,
  });

  return (
    <MainLayout>
      <div className="max-w-7xl mx-auto">
        <div className="mb-8">
          <h1 className="text-2xl font-bold text-gray-900">
            Welcome, {user?.fullName?.split(' ')[0]}
          </h1>
          <p className="text-gray-500 mt-1">Your helpdesk dashboard</p>
        </div>

        {/* conditional rendering */}
        {isAgentOrSupervisor && kpis ? (
          <div className="grid grid-cols-2 md:grid-cols-4 gap-4 mb-8">
            <KpiCard label="Total Tickets" value={kpis.totalTickets} color="blue" />
            <KpiCard label="Open" value={kpis.openTickets} color="gray" />
            <KpiCard
              label="SLA Breach %"
              value={`${kpis.slaBreachPercentage}%`}
              color={kpis.slaBreachPercentage > 10 ? 'red' : 'green'}
            />
            <KpiCard label="Avg Resolution" value={`${kpis.averageResolutionHours}h`} color="orange" />
          </div>
        ) : (
          <div className="grid grid-cols-1 md:grid-cols-3 gap-6 mb-8">
            <div className="bg-white rounded-xl border border-gray-200 p-6 shadow-sm">
              <p className="text-sm font-medium text-gray-500 mb-1">Role</p>
              <span className={`inline-flex items-center rounded-full px-3 py-1 text-sm font-medium ${roleInfo.color}`}>
                {roleInfo.label}
              </span>
            </div>
            <div className="bg-white rounded-xl border border-gray-200 p-6 shadow-sm">
              <p className="text-sm font-medium text-gray-500 mb-1">Department</p>
              <p className="text-lg font-semibold text-gray-900">{user?.department}</p>
            </div>
            <div className="bg-white rounded-xl border border-gray-200 p-6 shadow-sm">
              <p className="text-sm font-medium text-gray-500 mb-1">My Tickets</p>
              <p className="text-lg font-semibold text-gray-900">{recentTickets?.totalCount ?? '—'}</p>
            </div>
          </div>
        )}

        {isAgentOrSupervisor && (
          <div className="mb-8">
            <div className="flex items-center justify-between mb-4">
              <div className="flex items-center gap-2">
                <h2 className="text-lg font-semibold text-gray-900">SLA Breaches</h2>
                {breachedTickets.length > 0 && (
                  <span className="inline-flex items-center rounded-full bg-red-100 px-2.5 py-0.5 text-xs font-medium text-red-800">
                    {breachedTickets.length} escalated
                  </span>
                )}
              </div>
              <div className="flex gap-3">
                <Link to="/reports" className="text-sm font-medium text-primary-600 hover:text-primary-700">
                  View reports →
                </Link>
                <Link to="/tickets?escalated=true" className="text-sm font-medium text-gray-500 hover:text-gray-700">
                  All breached →
                </Link>
              </div>
            </div>

            {breachedTickets.length === 0 ? (
              <div className="bg-green-50 border border-green-200 rounded-xl p-6 text-center">
                <div className="text-2xl mb-2">✓</div>
                <p className="text-green-800 font-medium">No active SLA breaches</p>
              </div>
            ) : (
              <div className="grid grid-cols-1 lg:grid-cols-2 gap-4">
                {breachedTickets.slice(0, 4).map((ticket) => (
                  <TicketCard key={ticket.ticketId} ticket={ticket} />
                ))}
              </div>
            )}
          </div>
        )}

        <div className="flex items-center justify-between mb-4">
          <h2 className="text-lg font-semibold text-gray-900">Recent Tickets</h2>
          <Link to="/tickets" className="text-sm font-medium text-primary-600 hover:text-primary-700">
            View all →
          </Link>
        </div>

        <div className="grid grid-cols-1 lg:grid-cols-2 gap-4">
          {recentTickets?.items.length === 0 ? (
            <div className="col-span-full bg-white rounded-xl border border-gray-200 p-10 text-center">
              <div className="text-4xl mb-3">🎫</div>
              <p className="text-gray-500 mb-4">No tickets yet.</p>
              <Link
                to="/tickets/new"
                className="inline-flex rounded-lg bg-primary-600 px-4 py-2 text-sm font-semibold text-white hover:bg-primary-700"
              >
                Create Ticket
              </Link>
            </div>
          ) : (
            recentTickets?.items.map((ticket) => (
              <TicketCard key={ticket.ticketId} ticket={ticket} />
            ))
          )}
        </div>
      </div>
    </MainLayout>
  );
}
