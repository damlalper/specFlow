import { NavLink, useParams } from 'react-router-dom';

export default function Sidebar() {
  const { id } = useParams();

  if (!id) return null;

  const links = [
    { to: `/projects/${id}`, label: 'Overview' },
    { to: `/projects/${id}/metrics`, label: 'Metrics' },
    { to: `/projects/${id}/qa`, label: 'QA Reports' },
    { to: `/projects/${id}/agents`, label: 'Agent Outputs' },
    { to: `/projects/${id}/decisions`, label: 'Decision Log' },
  ];

  return (
    <aside className="w-56 bg-slate-50 border-r border-slate-200 min-h-[calc(100vh-4rem)]">
      <nav className="p-4 space-y-1">
        {links.map((link) => (
          <NavLink
            key={link.to}
            to={link.to}
            end
            className={({ isActive }) =>
              `block px-3 py-2 rounded text-sm font-medium transition-colors ${
                isActive
                  ? 'bg-indigo-100 text-indigo-700'
                  : 'text-slate-600 hover:bg-slate-100 hover:text-slate-900'
              }`
            }
          >
            {link.label}
          </NavLink>
        ))}
      </nav>
    </aside>
  );
}
