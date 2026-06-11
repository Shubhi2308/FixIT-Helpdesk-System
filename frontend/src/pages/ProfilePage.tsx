import { useQuery } from '@tanstack/react-query';
import MainLayout from '../layouts/MainLayout';
import { useAuth } from '../contexts/AuthContext';
import { authService } from '../services/authService';

const roleDescriptions: Record<string, string> = {
  Employee: 'Create tickets, track progress, and add comments on your requests.',
  Agent: 'Manage the ticket queue, assign tickets, update status, and add internal notes.',
  Supervisor: 'Monitor SLA breaches, view analytics, and oversee agent performance.',
};

export default function ProfilePage() {
  const { user: cachedUser } = useAuth();

  const { data: user, isLoading } = useQuery({
    queryKey: ['profile'],
    queryFn: authService.getCurrentUser,
    initialData: cachedUser ?? undefined,
  });

  if (isLoading || !user) {
    return (
      <MainLayout>
        <div className="flex justify-center py-20">
          <div className="h-10 w-10 animate-spin rounded-full border-4 border-primary-200 border-t-primary-600" />
        </div>
      </MainLayout>
    );
  }

  return (
    <MainLayout>
      <div className="max-w-2xl mx-auto">
        <h1 className="text-2xl font-bold text-gray-900 mb-6">My Profile</h1>

        <div className="bg-white rounded-xl border border-gray-200 shadow-sm overflow-hidden">
          <div className="p-6 border-b border-gray-100 flex items-center gap-4">
            <div className="h-16 w-16 rounded-full bg-primary-100 flex items-center justify-center text-2xl font-bold text-primary-700">
              {user.fullName.charAt(0).toUpperCase()}
            </div>
            <div>
              <h2 className="text-xl font-semibold text-gray-900">{user.fullName}</h2>
              <p className="text-sm text-gray-500">{user.email}</p>
            </div>
          </div>

          <dl className="divide-y divide-gray-100">
            <div className="px-6 py-4 grid grid-cols-3 gap-4">
              <dt className="text-sm font-medium text-gray-500">Department</dt>
              <dd className="text-sm text-gray-900 col-span-2">{user.department}</dd>
            </div>
            <div className="px-6 py-4">
              <dt className="text-sm font-medium text-gray-500 mb-2">Roles</dt>
              <dd className="flex flex-wrap gap-2">
                {user.roles.map((role) => (
                  <span
                    key={role}
                    className="inline-flex items-center rounded-full bg-primary-50 px-3 py-1 text-xs font-medium text-primary-700"
                  >
                    {role}
                  </span>
                ))}
              </dd>
            </div>
          </dl>
        </div>

        <div className="mt-6 space-y-3">
          {user.roles.map((role) => (
            <div key={role} className="bg-gray-50 rounded-lg border border-gray-200 px-4 py-3">
              <p className="text-sm font-medium text-gray-900">{role}</p>
              <p className="text-sm text-gray-600 mt-0.5">{roleDescriptions[role]}</p>
            </div>
          ))}
        </div>
      </div>
    </MainLayout>
  );
}
