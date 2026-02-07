import { Link, useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';

export default function Navbar() {
  const { user, logout, isAuthenticated } = useAuth();
  const navigate = useNavigate();

  const handleLogout = () => {
    logout();
    navigate('/login');
  };

  return (
    <nav className="bg-slate-900 text-white shadow-lg">
      <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
        <div className="flex items-center justify-between h-16">
          <Link to="/dashboard" className="flex items-center space-x-2">
            <span className="text-xl font-bold text-indigo-400">SpecFlow AI</span>
          </Link>

          {isAuthenticated && (
            <div className="flex items-center space-x-4">
              <Link to="/dashboard" className="hover:text-indigo-300 transition-colors">
                Dashboard
              </Link>
              <Link to="/projects/new" className="hover:text-indigo-300 transition-colors">
                New Project
              </Link>
              <span className="text-slate-400 text-sm">{user?.email}</span>
              <button
                onClick={handleLogout}
                className="bg-slate-700 hover:bg-slate-600 px-3 py-1.5 rounded text-sm transition-colors"
              >
                Logout
              </button>
            </div>
          )}
        </div>
      </div>
    </nav>
  );
}
