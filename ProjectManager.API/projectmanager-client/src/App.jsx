import { BrowserRouter, Routes, Route, Link } from 'react-router-dom';
import ProjectsPage from './pages/ProjectsPage';
import TasksPage from './pages/TasksPage';
import MembersPage from './pages/MembersPage';
import ResourcesPage from './pages/ResourcesPage';
import ReportsPage from './pages/ReportsPage';

function App() {
  return (
    <BrowserRouter>
      <div style={{ padding: '20px', fontFamily: 'Arial, sans-serif' }}>
        <h1>📊 Project Management System</h1>
        <nav style={{
          display: 'flex',
          gap: '15px',
          marginBottom: '30px',
          padding: '15px',
          backgroundColor: '#f0f0f0',
          borderRadius: '8px'
        }}>
          <Link to="/" style={linkStyle}>📁 Projects</Link>
          <Link to="/tasks" style={linkStyle}>✅ Tasks</Link>
          <Link to="/members" style={linkStyle}>👥 Members</Link>
          <Link to="/resources" style={linkStyle}>🔧 Resources</Link>
          <Link to="/reports" style={linkStyle}>📈 Reports</Link>
        </nav>
        <Routes>
          <Route path="/" element={<ProjectsPage />} />
          <Route path="/tasks" element={<TasksPage />} />
          <Route path="/members" element={<MembersPage />} />
          <Route path="/resources" element={<ResourcesPage />} />
          <Route path="/reports" element={<ReportsPage />} />
        </Routes>
      </div>
    </BrowserRouter>
  );
}

const linkStyle = {
  textDecoration: 'none',
  color: '#333',
  fontWeight: 'bold',
  padding: '8px 16px',
  borderRadius: '4px',
  backgroundColor: '#fff',
  border: '1px solid #ddd'
};

export default App;