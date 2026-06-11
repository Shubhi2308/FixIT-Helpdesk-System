import { useState } from 'react';
import { Link } from 'react-router-dom';
import { useQuery } from '@tanstack/react-query';
import MainLayout from '../layouts/MainLayout';
import TicketCard from '../components/TicketCard';
import { ticketService, type TicketFilterParams } from '../services/ticketService';
import { categoryService } from '../services/ticketService';
import { useAuth } from '../contexts/AuthContext';
import type { TicketPriority, TicketStatus } from '../types';

const STATUSES: TicketStatus[] = ['Open', 'InProgress', 'Pending', 'Resolved', 'Closed'];
const PRIORITIES: TicketPriority[] = ['Low', 'Medium', 'High', 'Critical'];

export default function TicketListPage() {
  const { hasRole } = useAuth();
  const [filters, setFilters] = useState<TicketFilterParams>({
    pageNumber: 1,
    pageSize: 10,
    sortBy: 'createdAt',
    sortDirection: 'desc',
  });

  const { data: categories } = useQuery({
    queryKey: ['categories'],
    queryFn: categoryService.getCategories,
  });

  const { data, isLoading, isError } = useQuery({
    queryKey: ['tickets', filters],
    queryFn: () => ticketService.getTickets(filters),
  });

  const updateFilter = (key: keyof TicketFilterParams, value: string | number | boolean | undefined) => {
    setFilters((prev) => ({
      ...prev,
      [key]: value === '' || value === undefined ? undefined : value,
      pageNumber: 1,
    }));
  };

  return (
    <MainLayout>
      <div className="max-w-7xl mx-auto">
        <div className="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-4 mb-6">
          <div>
            <h1 className="text-2xl font-bold text-gray-900">Tickets</h1>
            <p className="text-gray-500 mt-1">
              {hasRole('Agent', 'Supervisor') ? 'Manage the ticket queue' : 'Track your submitted tickets'}
            </p>
          </div>
          <Link
            to="/tickets/new"
            className="inline-flex items-center justify-center rounded-lg bg-primary-600 px-4 py-2.5 text-sm font-semibold text-white hover:bg-primary-700 transition-colors"
          >
            + New Ticket
          </Link>
        </div>

        <div className="bg-white rounded-xl border border-gray-200 p-4 mb-6 shadow-sm">
          <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-6 gap-3">
            <input
              type="search"
              placeholder="Search tickets..."
              value={filters.search ?? ''}
              onChange={(e) => updateFilter('search', e.target.value)}
              className="rounded-lg border border-gray-300 px-3 py-2 text-sm focus:border-primary-500 focus:outline-none focus:ring-2 focus:ring-primary-500/20 lg:col-span-2"
            />
            <select
              value={filters.status ?? ''}
              onChange={(e) => updateFilter('status', e.target.value)}
              className="rounded-lg border border-gray-300 px-3 py-2 text-sm bg-white focus:border-primary-500 focus:outline-none"
            >
              <option value="">All Statuses</option>
              {STATUSES.map((s) => (
                <option key={s} value={s}>{s === 'InProgress' ? 'In Progress' : s}</option>
              ))}
            </select>
            <select
              value={filters.priority ?? ''}
              onChange={(e) => updateFilter('priority', e.target.value)}
              className="rounded-lg border border-gray-300 px-3 py-2 text-sm bg-white focus:border-primary-500 focus:outline-none"
            >
              <option value="">All Priorities</option>
              {PRIORITIES.map((p) => (
                <option key={p} value={p}>{p}</option>
              ))}
            </select>
            <select
              value={filters.categoryId ?? ''}
              onChange={(e) => updateFilter('categoryId', e.target.value ? Number(e.target.value) : undefined)}
              className="rounded-lg border border-gray-300 px-3 py-2 text-sm bg-white focus:border-primary-500 focus:outline-none"
            >
              <option value="">All Categories</option>
              {categories?.map((c) => (
                <option key={c.categoryId} value={c.categoryId}>{c.categoryName}</option>
              ))}
            </select>
            {hasRole('Agent', 'Supervisor') && (
              <select
                value={filters.escalated === undefined ? '' : filters.escalated ? 'true' : 'false'}
                onChange={(e) =>
                  updateFilter(
                    'escalated',
                    e.target.value === '' ? undefined : e.target.value === 'true'
                  )
                }
                className="rounded-lg border border-gray-300 px-3 py-2 text-sm bg-white focus:border-primary-500 focus:outline-none"
              >
                <option value="">All Tickets</option>
                <option value="true">Escalated Only</option>
                <option value="false">Not Escalated</option>
              </select>
            )}
          </div>
        </div>

        {isLoading && (
          <div className="flex justify-center py-20">
            <div className="h-10 w-10 animate-spin rounded-full border-4 border-primary-200 border-t-primary-600" />
          </div>
        )}

        {isError && (
          <div className="rounded-lg bg-red-50 border border-red-200 p-4 text-red-700 text-sm">
            Failed to load tickets. Please try again.
          </div>
        )}

        {data && (
          <>
            <div className="grid grid-cols-1 lg:grid-cols-2 gap-4 mb-6">
              {data.items.length === 0 ? (
                <div className="col-span-full text-center py-16 bg-white rounded-xl border border-gray-200">
                  <div className="text-4xl mb-3">📭</div>
                  <p className="text-gray-500">No tickets found.</p>
                  <Link to="/tickets/new" className="text-primary-600 text-sm font-medium mt-2 inline-block">
                    Create your first ticket
                  </Link>
                </div>
              ) : (
                data.items.map((ticket) => (
                  <TicketCard key={ticket.ticketId} ticket={ticket} />
                ))
              )}
            </div>

            {data.totalPages > 1 && (
              <div className="flex items-center justify-between bg-white rounded-xl border border-gray-200 px-4 py-3">
                <p className="text-sm text-gray-500">
                  Page {data.pageNumber} of {data.totalPages} ({data.totalCount} tickets)
                </p>
                <div className="flex gap-2">
                  <button
                    disabled={!data.hasPreviousPage}
                    onClick={() => setFilters((p) => ({ ...p, pageNumber: (p.pageNumber ?? 1) - 1 }))}
                    className="rounded-lg border border-gray-300 px-3 py-1.5 text-sm disabled:opacity-40 hover:bg-gray-50"
                  >
                    Previous
                  </button>
                  <button
                    disabled={!data.hasNextPage}
                    onClick={() => setFilters((p) => ({ ...p, pageNumber: (p.pageNumber ?? 1) + 1 }))}
                    className="rounded-lg border border-gray-300 px-3 py-1.5 text-sm disabled:opacity-40 hover:bg-gray-50"
                  >
                    Next
                  </button>
                </div>
              </div>
            )}
          </>
        )}
      </div>
    </MainLayout>
  );
}
