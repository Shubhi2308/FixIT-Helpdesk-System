import { NavLink, useNavigate } from 'react-router-dom';
import { useAuth } from '../contexts/AuthContext';
import NotificationBell from '../components/NotificationBell';

const baseNavItems = [
  { to: '/dashboard', label: 'Dashboard', icon: '📊' },
  { to: '/tickets', label: 'Tickets', icon: '🎫' },
  { to: '/tickets/new', label: 'New Ticket', icon: '➕' },
];

const agentNavItems = [
  { to: '/reports', label: 'Reports', icon: '📈' },
];

export default function MainLayout({ children }: { children: React.ReactNode }) {
  const { user, logout, hasRole } = useAuth();
  const navigate = useNavigate();

  const handleLogout = async () => {
    await logout();
    navigate('/login', { replace: true });
  };

  const navItems = hasRole('Agent', 'Supervisor')
    ? [...baseNavItems, ...agentNavItems]
    : baseNavItems;

  return (
    <div className="min-h-screen bg-gray-50 flex">
      <aside className="hidden md:flex md:w-64 md:flex-col bg-white border-r border-gray-200">
        <div className="flex items-center gap-2 px-6 h-16 border-b border-gray-200">
          <span className="text-xl">🛠️</span>
          <span className="text-lg font-bold text-gray-900">FixIt</span>
        </div>
        <nav className="flex-1 px-3 py-4 space-y-1">
          {navItems.map((item) => (
            <NavLink
              key={item.to}
              to={item.to}
              end={item.to === '/tickets' ? false : undefined}
              className={({ isActive }) =>
                `flex items-center gap-3 rounded-lg px-3 py-2.5 text-sm font-medium transition-colors ${
                  isActive
                    ? 'bg-primary-50 text-primary-700'
                    : 'text-gray-600 hover:bg-gray-50 hover:text-gray-900'
                }`
              }
            >
              <span>{item.icon}</span>
              {item.label}
            </NavLink>
          ))}
        </nav>
        <div className="p-4 border-t border-gray-200">
          <NavLink
            to="/profile"
            className={({ isActive }) =>
              `block rounded-lg px-3 py-2 text-sm font-medium transition-colors mb-2 ${
                isActive
                  ? 'bg-primary-50 text-primary-700'
                  : 'text-gray-600 hover:bg-gray-50 hover:text-gray-900'
              }`
            }
          >
            👤 Profile
          </NavLink>
          <p className="text-sm font-medium text-gray-900 truncate">{user?.fullName}</p>
          <p className="text-xs text-gray-500 truncate">{user?.roles.join(', ')}</p>
        </div>
      </aside>

      <div className="flex-1 flex flex-col min-w-0">
        <header className="bg-white border-b border-gray-200 h-16 flex items-center justify-between px-4 sm:px-6 lg:px-8">
          <div className="md:hidden flex items-center gap-2">
            <span className="text-xl">🛠️</span>
            <span className="font-bold text-gray-900">FixIt</span>
          </div>
          <div className="flex items-center gap-3 ml-auto">
            <NotificationBell />
            {hasRole('Agent', 'Supervisor') && (
              <NavLink
                to="/tickets"
                className="md:hidden text-sm font-medium text-primary-600"
              >
                Tickets
              </NavLink>
            )}
            <span className="text-sm text-gray-600 hidden sm:block">{user?.fullName}</span>
            <NavLink
              to="/profile"
              className="text-sm font-medium text-gray-600 hover:text-gray-900 transition-colors hidden sm:block"
            >
              Profile
            </NavLink>
            <button
              onClick={handleLogout}
              className="text-sm font-medium text-gray-600 hover:text-gray-900 transition-colors"
            >
              Sign out
            </button>
          </div>
        </header>

        <main className="flex-1 p-4 sm:p-6 lg:p-8 overflow-auto">{children}</main>
      </div>
    </div>
  );
}
