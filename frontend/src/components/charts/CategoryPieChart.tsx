import {
  PieChart,
  Pie,
  Cell,
  Tooltip,
  Legend,
  ResponsiveContainer,
} from 'recharts';
import type { CategoryStat } from '../../types/reports';

const COLORS = ['#3b82f6', '#8b5cf6', '#06b6d4', '#f59e0b', '#ef4444', '#22c55e', '#ec4899', '#64748b'];

interface CategoryPieChartProps {
  data: CategoryStat[];
}

export default function CategoryPieChart({ data }: CategoryPieChartProps) {
  if (data.length === 0) {
    return <p className="text-sm text-gray-500 text-center py-16">No category data available.</p>;
  }

  return (
    <ResponsiveContainer width="100%" height={300}>
      <PieChart>
        <Pie
          data={data}
          dataKey="count"
          nameKey="categoryName"
          cx="50%"
          cy="50%"
          outerRadius={100}
          label={(props) => {
            const name = (props as { categoryName?: string; name?: string }).categoryName
              ?? (props as { name?: string }).name ?? '';
            return `${name} ${(((props.percent ?? 0) * 100)).toFixed(0)}%`;
          }}
          labelLine={false}
        >
          {data.map((_, index) => (
            <Cell key={index} fill={COLORS[index % COLORS.length]} />
          ))}
        </Pie>
        <Tooltip />
        <Legend />
      </PieChart>
    </ResponsiveContainer>
  );
}
