import { useEffect, useState } from 'react';
import { useParams } from 'react-router-dom';
import { metricsApi, type QaReportDto } from '../api/metrics';

export default function QaReportsPage() {
  const { id } = useParams<{ id: string }>();
  const [reports, setReports] = useState<QaReportDto[]>([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    if (!id) return;
    metricsApi
      .getQaReports(id)
      .then(({ data }) => setReports(data.items || []))
      .catch(() => {})
      .finally(() => setLoading(false));
  }, [id]);

  if (loading) return <div className="text-slate-500">Loading QA reports...</div>;

  return (
    <div className="space-y-6">
      <h1 className="text-2xl font-bold text-slate-800">QA Reports</h1>

      {reports.length === 0 ? (
        <div className="bg-white rounded-lg shadow p-8 text-center">
          <p className="text-slate-400">No QA reports generated yet</p>
        </div>
      ) : (
        reports.map((report) => (
          <div key={report.id} className="bg-white rounded-lg shadow p-5">
            <div className="flex items-center justify-between mb-3">
              <h3 className="font-semibold text-slate-700">QA Report</h3>
              <span className="text-xs text-slate-400">
                {new Date(report.generatedAt).toLocaleString()}
              </span>
            </div>
            <pre className="text-sm text-slate-600 whitespace-pre-wrap font-sans bg-slate-50 p-4 rounded">
              {report.content}
            </pre>
          </div>
        ))
      )}
    </div>
  );
}
