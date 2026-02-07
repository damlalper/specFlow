import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { projectsApi } from '../api/projects';
import { specsApi } from '../api/specs';

export default function NewProjectPage() {
  const [name, setName] = useState('');
  const [description, setDescription] = useState('');
  const [idea, setIdea] = useState('');
  const [loading, setLoading] = useState(false);
  const [step, setStep] = useState<'create' | 'generate'>('create');
  const [projectId, setProjectId] = useState<string | null>(null);
  const [error, setError] = useState('');
  const navigate = useNavigate();

  const handleCreateProject = async (e: React.FormEvent) => {
    e.preventDefault();
    setError('');
    setLoading(true);
    try {
      const { data } = await projectsApi.create({ name, description });
      setProjectId(data.id);
      setStep('generate');
    } catch {
      setError('Failed to create project');
    } finally {
      setLoading(false);
    }
  };

  const handleGenerateSpec = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!projectId) return;
    setError('');
    setLoading(true);
    try {
      await specsApi.generate({ idea, projectId });
      navigate(`/projects/${projectId}`);
    } catch {
      setError('Spec generation failed. You can try again or view the project.');
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="max-w-2xl mx-auto p-6">
      <h1 className="text-2xl font-bold text-slate-800 mb-6">
        {step === 'create' ? 'Create New Project' : 'Generate Spec with AI'}
      </h1>

      {error && (
        <div className="bg-red-50 text-red-600 p-3 rounded text-sm mb-4">{error}</div>
      )}

      {step === 'create' ? (
        <form onSubmit={handleCreateProject} className="bg-white p-6 rounded-lg shadow space-y-4">
          <div>
            <label className="block text-sm font-medium text-slate-700 mb-1">
              Project Name
            </label>
            <input
              type="text"
              value={name}
              onChange={(e) => setName(e.target.value)}
              required
              className="w-full px-3 py-2 border border-slate-300 rounded-md focus:outline-none focus:ring-2 focus:ring-indigo-500"
              placeholder="My Awesome Project"
            />
          </div>
          <div>
            <label className="block text-sm font-medium text-slate-700 mb-1">
              Description
            </label>
            <textarea
              value={description}
              onChange={(e) => setDescription(e.target.value)}
              rows={3}
              className="w-full px-3 py-2 border border-slate-300 rounded-md focus:outline-none focus:ring-2 focus:ring-indigo-500"
              placeholder="Brief project description..."
            />
          </div>
          <button
            type="submit"
            disabled={loading}
            className="bg-indigo-600 text-white px-6 py-2 rounded-md hover:bg-indigo-700 transition-colors disabled:opacity-50"
          >
            {loading ? 'Creating...' : 'Create Project'}
          </button>
        </form>
      ) : (
        <form onSubmit={handleGenerateSpec} className="bg-white p-6 rounded-lg shadow space-y-4">
          <p className="text-sm text-slate-500">
            Project <strong>{name}</strong> created. Now describe your idea for AI-powered spec generation.
          </p>
          <div>
            <label className="block text-sm font-medium text-slate-700 mb-1">
              Your Idea
            </label>
            <textarea
              value={idea}
              onChange={(e) => setIdea(e.target.value)}
              required
              rows={6}
              className="w-full px-3 py-2 border border-slate-300 rounded-md focus:outline-none focus:ring-2 focus:ring-indigo-500"
              placeholder="Describe your product idea in detail. The AI agents (Product Manager, Tech Lead, QA, Risk, Refiner) will collaboratively generate a full specification..."
            />
          </div>
          <div className="flex gap-3">
            <button
              type="submit"
              disabled={loading}
              className="bg-indigo-600 text-white px-6 py-2 rounded-md hover:bg-indigo-700 transition-colors disabled:opacity-50"
            >
              {loading ? 'Generating Spec...' : 'Generate Spec'}
            </button>
            <button
              type="button"
              onClick={() => navigate(`/projects/${projectId}`)}
              className="bg-slate-200 text-slate-700 px-6 py-2 rounded-md hover:bg-slate-300 transition-colors"
            >
              Skip for now
            </button>
          </div>
        </form>
      )}
    </div>
  );
}
