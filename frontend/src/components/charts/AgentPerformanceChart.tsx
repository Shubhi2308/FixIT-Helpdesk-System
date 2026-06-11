import {
  BarChart,
  Bar,
  XAxis,
  YAxis,
  CartesianGrid,
  Tooltip,
  Legend,
  ResponsiveContainer,
} from 'recharts';
import type { AgentPerformance } from '../../types/reports';

interface AgentPerformanceChartProps {
  data: AgentPerformance[];
}

export default function AgentPerformanceChart({ data }: AgentPerformanceChartProps) {
  if (data.length === 0) {
    return <p className="text-sm text-gray-500 text-center py-16">No agent performance data available.</p>;
  }

  const chartData = data.slice(0, 10).map((a) => ({
    name: a.agentName.split(' ')[0],
    assigned: a.totalAssigned,
    resolved: a.totalResolved,
    escalated: a.totalEscalated,
  }));

  return (
    <ResponsiveContainer width="100%" height={300}>
      <BarChart data={chartData} margin={{ top: 5, right: 20, left: 0, bottom: 5 }}>
        <CartesianGrid strokeDasharray="3 3" stroke="#f0f0f0" />
        <XAxis dataKey="name" tick={{ fontSize: 12 }} />
        <YAxis tick={{ fontSize: 12 }} allowDecimals={false} />
        <Tooltip />
        <Legend />
        <Bar dataKey="assigned" name="Assigned" fill="#3b82f6" radius={[4, 4, 0, 0]} />
        <Bar dataKey="resolved" name="Resolved" fill="#22c55e" radius={[4, 4, 0, 0]} />
        <Bar dataKey="escalated" name="Escalated" fill="#ef4444" radius={[4, 4, 0, 0]} />
      </BarChart>
    </ResponsiveContainer>
  );
}
