import { useEffect, useState } from 'react';
import { useParams } from 'react-router-dom';
import { specsApi, type AgentOutputDto } from '../api/specs';

const agentColors: Record<string, string> = {
  ProductManager: 'border-blue-400 bg-blue-50',
  TechLead: 'border-emerald-400 bg-emerald-50',
  QA: 'border-amber-400 bg-amber-50',
  Risk: 'border-red-400 bg-red-50',
  Refiner: 'border-purple-400 bg-purple-50',
};

const agentLabels: Record<string, string> = {
  ProductManager: 'Product Manager',
  TechLead: 'Tech Lead',
  QA: 'QA Engineer',
  Risk: 'Risk Analyst',
  Refiner: 'Refiner',
};

export default function AgentOutputsPage() {
  const { id } = useParams<{ id: string }>();
  const [outputs, setOutputs] = useState<AgentOutputDto[]>([]);
  const [loading, setLoading] = useState(true);
  const [expandedAgent, setExpandedAgent] = useState<string | null>(null);

  useEffect(() => {
    if (!id) return;
    specsApi
      .getAgentOutputs(id)
      .then(({ data }) => setOutputs(data.items || []))
      .catch(() => {})
      .finally(() => setLoading(false));
  }, [id]);

  if (loading) return <div className="text-slate-500">Loading agent outputs...</div>;

  return (
    <div className="space-y-6">
      <h1 className="text-2xl font-bold text-slate-800">Agent Pipeline Timeline</h1>

      {outputs.length === 0 ? (
        <div className="bg-white rounded-lg shadow p-8 text-center">
          <p className="text-slate-400">No agent outputs yet. Generate a spec first.</p>
        </div>
      ) : (
        <div className="relative">
          <div className="absolute left-6 top-0 bottom-0 w-0.5 bg-slate-200" />
          <div className="space-y-4">
            {outputs.map((output, index) => (
              <div key={output.id} className="relative pl-14">
                <div className="absolute left-4 top-4 w-4 h-4 rounded-full bg-indigo-500 border-2 border-white shadow" />
                <div
                  className={`border-l-4 rounded-lg shadow p-4 ${agentColors[output.agentType] || 'border-slate-300 bg-white'}`}
                >
                  <div className="flex items-center justify-between mb-2">
                    <div className="flex items-center gap-2">
                      <span className="text-xs bg-slate-200 text-slate-600 px-2 py-0.5 rounded-full">
                        Step {index + 1}
                      </span>
                      <h3 className="font-semibold text-slate-700">
                        {agentLabels[output.agentType] || output.agentType}
                      </h3>
                    </div>
                    <span className="text-xs text-slate-400">
                      {new Date(output.createdAt).toLocaleTimeString()}
                    </span>
                  </div>
                  <button
                    onClick={() =>
                      setExpandedAgent(expandedAgent === output.id ? null : output.id)
                    }
                    className="text-xs text-indigo-600 hover:underline mb-2"
                  >
                    {expandedAgent === output.id ? 'Collapse' : 'Show output'}
                  </button>
                  {expandedAgent === output.id && (
                    <pre className="text-sm text-slate-600 whitespace-pre-wrap font-sans bg-white/60 p-3 rounded mt-2 max-h-96 overflow-auto">
                      {output.output}
                    </pre>
                  )}
                </div>
              </div>
            ))}
          </div>
        </div>
      )}
    </div>
  );
}
