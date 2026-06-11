interface KpiCardProps {
  label: string;
  value: string | number;
  subtext?: string;
  color?: 'blue' | 'green' | 'orange' | 'red' | 'purple' | 'gray';
}

const colorMap = {
  blue: 'bg-blue-50 border-blue-100 text-blue-700',
  green: 'bg-green-50 border-green-100 text-green-700',
  orange: 'bg-orange-50 border-orange-100 text-orange-700',
  red: 'bg-red-50 border-red-100 text-red-700',
  purple: 'bg-purple-50 border-purple-100 text-purple-700',
  gray: 'bg-gray-50 border-gray-100 text-gray-700',
};

const valueColorMap = {
  blue: 'text-blue-900',
  green: 'text-green-900',
  orange: 'text-orange-900',
  red: 'text-red-900',
  purple: 'text-purple-900',
  gray: 'text-gray-900',
};

export default function KpiCard({ label, value, subtext, color = 'blue' }: KpiCardProps) {
  return (
    <div className={`rounded-xl border p-5 shadow-sm ${colorMap[color]}`}>
      <p className="text-sm font-medium opacity-80">{label}</p>
      <p className={`text-3xl font-bold mt-1 ${valueColorMap[color]}`}>{value}</p>
      {subtext && <p className="text-xs mt-1 opacity-70">{subtext}</p>}
    </div>
  );
}
