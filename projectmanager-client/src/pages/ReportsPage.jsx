import { useState } from 'react';
import { getTaskReport, getResourceReport } from '../api/reportService';

function ReportsPage() {
  const [projectId, setProjectId] = useState('');
  const [report, setReport] = useState('');

  const handleTaskReport = async () => {
    try {
      const response = await getTaskReport(projectId);
      setReport(response.data.report);
    } catch (error) {
      alert('Error generating report');
    }
  };

  const handleResourceReport = async () => {
    try {
      const response = await getResourceReport();
      setReport(response.data.report);
    } catch (error) {
      alert('Error generating report');
    }
  };

  return (
    <div>
      <h2>Reports</h2>
      <div style={{ marginBottom: '20px', display: 'flex', gap: '10px', alignItems: 'center' }}>
        <input
          type="number"
          placeholder="Project ID"
          value={projectId}
          onChange={(e) => setProjectId(e.target.value)}
          style={{ padding: '8px' }}
        />
        <button onClick={handleTaskReport} style={{ padding: '8px 16px', cursor: 'pointer' }}>
          Generate Task Report
        </button>
        <button onClick={handleResourceReport} style={{ padding: '8px 16px', cursor: 'pointer' }}>
          Generate Resource Report
        </button>
      </div>

      {report && (
        <pre style={{
          backgroundColor: '#f5f5f5',
          padding: '20px',
          borderRadius: '8px',
          border: '1px solid #ddd',
          whiteSpace: 'pre-wrap',
          fontFamily: 'monospace'
        }}>
          {report}
        </pre>
      )}
    </div>
  );
}

export default ReportsPage;