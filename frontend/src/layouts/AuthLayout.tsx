import { Link } from 'react-router-dom';

interface AuthLayoutProps {
  title: string;
  subtitle: string;
  children: React.ReactNode;
  footer?: React.ReactNode;
}

export default function AuthLayout({ title, subtitle, children, footer }: AuthLayoutProps) {
  return (
    <div className="flex min-h-screen">
      <div className="hidden lg:flex lg:w-1/2 bg-gradient-to-br from-primary-600 via-primary-700 to-primary-900 p-12 flex-col justify-between text-white">
        <div>
          <div className="flex items-center gap-3 mb-12">
            <span className="text-3xl">🛠️</span>
            <span className="text-2xl font-bold tracking-tight">FixIt</span>
          </div>
          <h1 className="text-4xl font-bold leading-tight mb-4">
            Enterprise IT Helpdesk
          </h1>
          <p className="text-primary-100 text-lg max-w-md">
            Create tickets, track SLA compliance, and resolve issues in real time — all in one platform.
          </p>
        </div>
        <div className="space-y-4">
          {['Real-time ticket updates', 'SLA monitoring & escalation', 'Role-based dashboards'].map(
            (feature) => (
              <div key={feature} className="flex items-center gap-3 text-primary-100">
                <div className="h-2 w-2 rounded-full bg-primary-300" />
                <span>{feature}</span>
              </div>
            )
          )}
        </div>
      </div>

      <div className="flex w-full lg:w-1/2 items-center justify-center p-8 bg-gray-50">
        <div className="w-full max-w-md">
          <div className="lg:hidden flex items-center gap-2 mb-8 justify-center">
            <span className="text-2xl">🛠️</span>
            <span className="text-xl font-bold text-gray-900">FixIt</span>
          </div>
          <div className="mb-8">
            <h2 className="text-2xl font-bold text-gray-900">{title}</h2>
            <p className="text-gray-500 mt-1">{subtitle}</p>
          </div>
          {children}
          {footer && <div className="mt-6 text-center text-sm text-gray-500">{footer}</div>}
        </div>
      </div>
    </div>
  );
}

export function AuthLink({ to, children }: { to: string; children: React.ReactNode }) {
  return (
    <Link to={to} className="font-medium text-primary-600 hover:text-primary-700">
      {children}
    </Link>
  );
}
