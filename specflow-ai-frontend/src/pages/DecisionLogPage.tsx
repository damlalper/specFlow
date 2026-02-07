import { useEffect, useState } from 'react';
import { useParams } from 'react-router-dom';
import { specsApi, type DecisionLogDto } from '../api/specs';

export default function DecisionLogPage() {
  const { id } = useParams<{ id: string }>();
  const [logs, setLogs] = useState<DecisionLogDto[]>([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    if (!id) return;
    specsApi
      .getDecisionLogs(id)
      .then(({ data }) => setLogs(data.items || []))
      .catch(() => {})
      .finally(() => setLoading(false));
  }, [id]);

  if (loading) return <div className="text-slate-500">Loading decision logs...</div>;

  return (
    <div className="space-y-6">
      <h1 className="text-2xl font-bold text-slate-800">Decision Log</h1>

      {logs.length === 0 ? (
        <div className="bg-white rounded-lg shadow p-8 text-center">
          <p className="text-slate-400">No decisions logged yet</p>
        </div>
      ) : (
        <div className="bg-white rounded-lg shadow overflow-hidden">
          <table className="w-full text-sm">
            <thead className="bg-slate-50 text-slate-600">
              <tr>
                <th className="text-left px-4 py-3 font-medium">Agent</th>
                <th className="text-left px-4 py-3 font-medium">Decision</th>
                <th className="text-left px-4 py-3 font-medium">Reasoning</th>
                <th className="text-left px-4 py-3 font-medium">Date</th>
              </tr>
            </thead>
            <tbody className="divide-y divide-slate-100">
              {logs.map((log) => (
                <tr key={log.id} className="hover:bg-slate-50">
                  <td className="px-4 py-3">
                    <span className="inline-block bg-indigo-100 text-indigo-700 px-2 py-0.5 rounded text-xs font-medium">
                      {log.agentType}
                    </span>
                  </td>
                  <td className="px-4 py-3 text-slate-700">{log.decision}</td>
                  <td className="px-4 py-3 text-slate-500 max-w-xs truncate">
                    {log.reasoning}
                  </td>
                  <td className="px-4 py-3 text-slate-400 text-xs whitespace-nowrap">
                    {new Date(log.createdAt).toLocaleString()}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </div>
  );
}
