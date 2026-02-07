import { useEffect, useState } from 'react';
import { useParams } from 'react-router-dom';
import { projectsApi, type ProjectDto } from '../api/projects';
import { specsApi, type EpicDto, type StoryDto, type PrdDto } from '../api/specs';

export default function ProjectDetailPage() {
  const { id } = useParams<{ id: string }>();
  const [project, setProject] = useState<ProjectDto | null>(null);
  const [prd, setPrd] = useState<PrdDto | null>(null);
  const [epics, setEpics] = useState<EpicDto[]>([]);
  const [expandedEpic, setExpandedEpic] = useState<string | null>(null);
  const [stories, setStories] = useState<Record<string, StoryDto[]>>({});
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    if (!id) return;
    Promise.all([
      projectsApi.get(id),
      specsApi.getPrds(id),
      specsApi.getEpics(id),
    ])
      .then(([projectRes, prdsRes, epicsRes]) => {
        setProject(projectRes.data);
        setPrd(prdsRes.data?.[0] || null);
        setEpics(epicsRes.data?.items || []);
      })
      .catch(() => {})
      .finally(() => setLoading(false));
  }, [id]);

  const toggleEpic = async (epicId: string) => {
    if (expandedEpic === epicId) {
      setExpandedEpic(null);
      return;
    }
    setExpandedEpic(epicId);
    if (!stories[epicId]) {
      try {
        const { data } = await specsApi.getStories(epicId);
        setStories((prev) => ({ ...prev, [epicId]: data.items || [] }));
      } catch {
        /* empty */
      }
    }
  };

  if (loading) {
    return <div className="text-slate-500 p-4">Loading project...</div>;
  }

  if (!project) {
    return <div className="text-red-500 p-4">Project not found</div>;
  }

  return (
    <div className="space-y-6">
      <div>
        <h1 className="text-2xl font-bold text-slate-800">{project.name}</h1>
        <p className="text-slate-500 mt-1">{project.description}</p>
        <span className="inline-block mt-2 text-xs bg-indigo-100 text-indigo-700 px-2 py-0.5 rounded-full">
          {project.status}
        </span>
      </div>

      {prd && (
        <div className="bg-white rounded-lg shadow p-5">
          <h2 className="text-lg font-semibold text-slate-800 mb-3">PRD</h2>
          <pre className="text-sm text-slate-600 whitespace-pre-wrap font-sans">
            {prd.content}
          </pre>
        </div>
      )}

      <div className="bg-white rounded-lg shadow p-5">
        <h2 className="text-lg font-semibold text-slate-800 mb-3">
          Epics ({epics.length})
        </h2>
        {epics.length === 0 ? (
          <p className="text-slate-400 text-sm">No epics generated yet</p>
        ) : (
          <div className="space-y-2">
            {epics.map((epic) => (
              <div key={epic.id} className="border border-slate-200 rounded">
                <button
                  onClick={() => toggleEpic(epic.id)}
                  className="w-full text-left px-4 py-3 hover:bg-slate-50 flex items-center justify-between"
                >
                  <span className="font-medium text-slate-700">{epic.title}</span>
                  <span className="text-slate-400 text-sm">
                    {expandedEpic === epic.id ? '▲' : '▼'}
                  </span>
                </button>
                {expandedEpic === epic.id && (
                  <div className="px-4 pb-3 border-t border-slate-100">
                    <p className="text-sm text-slate-500 mt-2 mb-3">{epic.description}</p>
                    <h4 className="text-sm font-medium text-slate-600 mb-2">Stories</h4>
                    {(stories[epic.id] || []).length === 0 ? (
                      <p className="text-xs text-slate-400">No stories</p>
                    ) : (
                      <ul className="space-y-1">
                        {stories[epic.id].map((story) => (
                          <li
                            key={story.id}
                            className="text-sm text-slate-600 bg-slate-50 px-3 py-2 rounded"
                          >
                            <span className="font-medium">{story.title}</span>
                            {story.storyPoints > 0 && (
                              <span className="ml-2 text-xs bg-indigo-50 text-indigo-600 px-1.5 py-0.5 rounded">
                                {story.storyPoints} pts
                              </span>
                            )}
                          </li>
                        ))}
                      </ul>
                    )}
                  </div>
                )}
              </div>
            ))}
          </div>
        )}
      </div>
    </div>
  );
}
