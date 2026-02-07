import { Outlet } from 'react-router-dom';
import Sidebar from './Sidebar';

export default function ProjectLayout() {
  return (
    <div className="flex">
      <Sidebar />
      <div className="flex-1 p-6">
        <Outlet />
      </div>
    </div>
  );
}
