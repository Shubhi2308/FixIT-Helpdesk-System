import {
  BarChart,
  Bar,
  XAxis,
  YAxis,
  CartesianGrid,
  Tooltip,
  ResponsiveContainer,
} from 'recharts';
import type { AvgResolutionStat } from '../../types/reports';

interface AvgResolutionChartProps {
  data: AvgResolutionStat[];
}

export default function AvgResolutionChart({ data }: AvgResolutionChartProps) {
  if (data.length === 0) {
    return <p className="text-sm text-gray-500 text-center py-16">No resolution time data available.</p>;
  }

  const chartData = data.slice(0, 8).map((d) => ({
    label: `${d.priority} / ${d.categoryName}`,
    hours: d.avgResolutionHours,
  }));

  return (
    <ResponsiveContainer width="100%" height={300}>
      <BarChart data={chartData} layout="vertical" margin={{ top: 5, right: 20, left: 80, bottom: 5 }}>
        <CartesianGrid strokeDasharray="3 3" stroke="#f0f0f0" />
        <XAxis type="number" tick={{ fontSize: 12 }} unit="h" />
        <YAxis type="category" dataKey="label" tick={{ fontSize: 11 }} width={80} />
        <Tooltip formatter={(value) => [`${value} hrs`, 'Avg Resolution']} />
        <Bar dataKey="hours" name="Avg Resolution (hrs)" fill="#f59e0b" radius={[0, 4, 4, 0]} />
      </BarChart>
    </ResponsiveContainer>
  );
}
