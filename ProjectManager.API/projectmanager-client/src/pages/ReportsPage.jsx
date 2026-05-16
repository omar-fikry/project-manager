const ReportsPage = () => {
  const [projectId, setProjectId] = useState(1);
  const [report, setReport] = useState('');

  const fetchReport = async () => {
    const res = await api.get(`/reports/task/${projectId}`);
    setReport(res.data);
  };

  return (
    <div>
      <input type="number" value={projectId} onChange={e => setProjectId(e.target.value)} />
      <button onClick={fetchReport}>Generate Task Report</button>
      <pre>{report}</pre>
    </div>
  );
};