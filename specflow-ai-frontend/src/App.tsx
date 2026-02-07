import { BrowserRouter, Routes, Route, Navigate } from 'react-router-dom';
import { AuthProvider } from './context/AuthContext';
import ProtectedRoute from './components/ProtectedRoute';
import Layout from './components/Layout';
import ProjectLayout from './components/ProjectLayout';
import LoginPage from './pages/LoginPage';
import RegisterPage from './pages/RegisterPage';
import DashboardPage from './pages/DashboardPage';
import NewProjectPage from './pages/NewProjectPage';
import ProjectDetailPage from './pages/ProjectDetailPage';
import MetricsPage from './pages/MetricsPage';
import QaReportsPage from './pages/QaReportsPage';
import AgentOutputsPage from './pages/AgentOutputsPage';
import DecisionLogPage from './pages/DecisionLogPage';

function App() {
  return (
    <AuthProvider>
      <BrowserRouter>
        <Routes>
          <Route path="/login" element={<LoginPage />} />
          <Route path="/register" element={<RegisterPage />} />

          <Route
            element={
              <ProtectedRoute>
                <Layout />
              </ProtectedRoute>
            }
          >
            <Route path="/dashboard" element={<DashboardPage />} />
            <Route path="/projects/new" element={<NewProjectPage />} />

            <Route path="/projects/:id" element={<ProjectLayout />}>
              <Route index element={<ProjectDetailPage />} />
              <Route path="metrics" element={<MetricsPage />} />
              <Route path="qa" element={<QaReportsPage />} />
              <Route path="agents" element={<AgentOutputsPage />} />
              <Route path="decisions" element={<DecisionLogPage />} />
            </Route>
          </Route>

          <Route path="*" element={<Navigate to="/dashboard" replace />} />
        </Routes>
      </BrowserRouter>
    </AuthProvider>
  );
}

export default App;
