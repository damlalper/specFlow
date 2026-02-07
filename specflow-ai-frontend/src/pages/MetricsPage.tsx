import { useEffect, useState } from 'react';
import { useParams } from 'react-router-dom';
import {
  RadarChart,
  PolarGrid,
  PolarAngleAxis,
  PolarRadiusAxis,
  Radar,
  BarChart,
  Bar,
  XAxis,
  YAxis,
  CartesianGrid,
  Tooltip,
  ResponsiveContainer,
} from 'recharts';
import { metricsApi, type MetricsDto } from '../api/metrics';

export default function MetricsPage() {
  const { id } = useParams<{ id: string }>();
  const [metrics, setMetrics] = useState<MetricsDto | null>(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    if (!id) return;
    metricsApi
      .get(id)
      .then(({ data }) => setMetrics(data))
      .catch(() => {})
      .finally(() => setLoading(false));
  }, [id]);

  if (loading) return <div className="text-slate-500">Loading metrics...</div>;
  if (!metrics) return <div className="text-slate-400">No metrics available yet</div>;

  const radarData = [
    { metric: 'Spec Completeness', value: metrics.specCompleteness * 100 },
    { metric: 'Story Clarity', value: metrics.storyClarity * 100 },
    { metric: 'Test Coverage', value: metrics.testCoverage * 100 },
  ];

  const barData = [
    { name: 'Spec Completeness', value: Math.round(metrics.specCompleteness * 100) },
    { name: 'Story Clarity', value: Math.round(metrics.storyClarity * 100) },
    { name: 'Test Coverage', value: Math.round(metrics.testCoverage * 100) },
  ];

  return (
    <div className="space-y-6">
      <h1 className="text-2xl font-bold text-slate-800">Quality Metrics</h1>
      <p className="text-sm text-slate-400">
        Last calculated: {new Date(metrics.calculatedAt).toLocaleString()}
      </p>

      <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
        {barData.map((item) => (
          <div key={item.name} className="bg-white rounded-lg shadow p-5 text-center">
            <p className="text-sm text-slate-500 mb-1">{item.name}</p>
            <p className="text-3xl font-bold text-indigo-600">{item.value}%</p>
          </div>
        ))}
      </div>

      <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
        <div className="bg-white rounded-lg shadow p-5">
          <h2 className="text-lg font-semibold text-slate-800 mb-4">Radar Overview</h2>
          <ResponsiveContainer width="100%" height={300}>
            <RadarChart data={radarData}>
              <PolarGrid />
              <PolarAngleAxis dataKey="metric" tick={{ fontSize: 12 }} />
              <PolarRadiusAxis domain={[0, 100]} />
              <Radar
                name="Quality"
                dataKey="value"
                stroke="#6366f1"
                fill="#6366f1"
                fillOpacity={0.3}
              />
            </RadarChart>
          </ResponsiveContainer>
        </div>

        <div className="bg-white rounded-lg shadow p-5">
          <h2 className="text-lg font-semibold text-slate-800 mb-4">Bar Breakdown</h2>
          <ResponsiveContainer width="100%" height={300}>
            <BarChart data={barData}>
              <CartesianGrid strokeDasharray="3 3" />
              <XAxis dataKey="name" tick={{ fontSize: 11 }} />
              <YAxis domain={[0, 100]} />
              <Tooltip />
              <Bar dataKey="value" fill="#6366f1" radius={[4, 4, 0, 0]} />
            </BarChart>
          </ResponsiveContainer>
        </div>
      </div>
    </div>
  );
}
