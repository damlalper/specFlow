import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { projectsApi, type ProjectDto } from '../api/projects';

export default function DashboardPage() {
  const [projects, setProjects] = useState<ProjectDto[]>([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    projectsApi
      .list(1, 50)
      .then(({ data }) => setProjects(data.items))
      .catch(() => {})
      .finally(() => setLoading(false));
  }, []);

  const statusColor: Record<string, string> = {
    Draft: 'bg-slate-200 text-slate-700',
    Active: 'bg-green-100 text-green-700',
    Completed: 'bg-blue-100 text-blue-700',
    Archived: 'bg-amber-100 text-amber-700',
  };

  if (loading) {
    return (
      <div className="flex items-center justify-center h-64">
        <div className="text-slate-500">Loading projects...</div>
      </div>
    );
  }

  return (
    <div className="max-w-7xl mx-auto p-6">
      <div className="flex items-center justify-between mb-6">
        <h1 className="text-2xl font-bold text-slate-800">Dashboard</h1>
        <Link
          to="/projects/new"
          className="bg-indigo-600 text-white px-4 py-2 rounded-md hover:bg-indigo-700 transition-colors"
        >
          + New Project
        </Link>
      </div>

      {projects.length === 0 ? (
        <div className="text-center py-16 bg-white rounded-lg shadow">
          <p className="text-slate-500 text-lg">No projects yet</p>
          <Link
            to="/projects/new"
            className="mt-4 inline-block text-indigo-600 hover:underline"
          >
            Create your first project
          </Link>
        </div>
      ) : (
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
          {projects.map((project) => (
            <Link
              key={project.id}
              to={`/projects/${project.id}`}
              className="bg-white rounded-lg shadow hover:shadow-md transition-shadow p-5 block"
            >
              <div className="flex items-start justify-between mb-2">
                <h3 className="font-semibold text-slate-800 text-lg">{project.name}</h3>
                <span
                  className={`text-xs px-2 py-0.5 rounded-full ${statusColor[project.status] || 'bg-slate-200'}`}
                >
                  {project.status}
                </span>
              </div>
              <p className="text-slate-500 text-sm line-clamp-2 mb-3">
                {project.description || 'No description'}
              </p>
              <p className="text-xs text-slate-400">
                Created {new Date(project.createdAt).toLocaleDateString()}
              </p>
            </Link>
          ))}
        </div>
      )}
    </div>
  );
}
