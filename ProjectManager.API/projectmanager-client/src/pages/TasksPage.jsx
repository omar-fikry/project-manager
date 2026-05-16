import { useState, useEffect } from 'react';
import { getTasks, createTask, deleteTask, updateTaskStatus, assignMemberToTask } from '../api/taskService';

function TasksPage() {
  const [tasks, setTasks] = useState([]);
  const [title, setTitle] = useState('');
  const [estimatedHours, setEstimatedHours] = useState('');
  const [deadline, setDeadline] = useState('');
  const [projectId, setProjectId] = useState('');
  const [showAssign, setShowAssign] = useState(null);
  const [memberId, setMemberId] = useState('');
  const [resourceId, setResourceId] = useState('');
  const [startDate, setStartDate] = useState('');
  const [endDate, setEndDate] = useState('');

  useEffect(() => {
    loadTasks();
  }, []);

  const loadTasks = async () => {
    const response = await getTasks();
    setTasks(response.data);
  };

  const handleAdd = async (e) => {
    e.preventDefault();
    try {
      await createTask({
        title,
        estimatedHours: parseInt(estimatedHours),
        deadline,
        projectId: parseInt(projectId)
      });
      setTitle('');
      setEstimatedHours('');
      setDeadline('');
      setProjectId('');
      loadTasks();
    } catch (error) {
      alert(error.response?.data || error.message);
    }
  };

  const handleStatusUpdate = async (id, status) => {
    try {
      await updateTaskStatus(id, status);
      loadTasks();
    } catch (error) {
      alert(error.response?.data || error.message);
    }
  };

  const handleAssign = async (taskId) => {
    try {
      await assignMemberToTask(taskId, {
        memberId: parseInt(memberId),
        resourceId: parseInt(resourceId),
        start: startDate,
        end: endDate
      });
      setShowAssign(null);
      setMemberId('');
      setResourceId('');
      setStartDate('');
      setEndDate('');
      loadTasks();
    } catch (error) {
      alert(error.response?.data || error.message);
    }
  };

  return (
    <div>
      <h2>Tasks</h2>
      <form onSubmit={handleAdd} style={{ marginBottom: '20px', display: 'flex', gap: '10px', flexWrap: 'wrap' }}>
        <input placeholder="Title" value={title} onChange={(e) => setTitle(e.target.value)} required style={{ padding: '8px' }} />
        <input type="number" placeholder="Hours" value={estimatedHours} onChange={(e) => setEstimatedHours(e.target.value)} required style={{ padding: '8px', width: '80px' }} />
        <input type="date" value={deadline} onChange={(e) => setDeadline(e.target.value)} required style={{ padding: '8px' }} />
        <input type="number" placeholder="Project ID" value={projectId} onChange={(e) => setProjectId(e.target.value)} required style={{ padding: '8px', width: '100px' }} />
        <button type="submit" style={{ padding: '8px 16px', cursor: 'pointer' }}>Add Task</button>
      </form>

      <table border="1" cellPadding="10" style={{ width: '100%', borderCollapse: 'collapse' }}>
        <thead>
          <tr style={{ backgroundColor: '#f0f0f0' }}>
            <th>ID</th>
            <th>Title</th>
            <th>Status</th>
            <th>Hours</th>
            <th>Deadline</th>
            <th>Assignments</th>
            <th>Actions</th>
          </tr>
        </thead>
        <tbody>
          {tasks.map(task => (
            <tr key={task.id}>
              <td>{task.id}</td>
              <td>{task.title}</td>
              <td>
                <select value={task.status} onChange={(e) => handleStatusUpdate(task.id, e.target.value)}>
                  <option value="Open">Open</option>
                  <option value="In Progress">In Progress</option>
                  <option value="Completed">Completed</option>
                </select>
              </td>
              <td>{task.estimatedHours}h</td>
              <td>{new Date(task.deadline).toLocaleDateString()}</td>
              <td>{task.assignments?.length || 0} members</td>
              <td>
                <button onClick={() => setShowAssign(task.id)} style={{ padding: '5px 10px', cursor: 'pointer', marginRight: '5px' }}>
                  Assign
                </button>
                <button onClick={() => { deleteTask(task.id); loadTasks(); }} style={{ padding: '5px 10px', cursor: 'pointer' }}>
                  Delete
                </button>
                {showAssign === task.id && (
                  <div style={{ marginTop: '10px', padding: '10px', backgroundColor: '#f9f9f9' }}>
                    <input type="number" placeholder="Member ID" value={memberId} onChange={(e) => setMemberId(e.target.value)} style={{ padding: '5px', marginRight: '5px' }} />
                    <input type="number" placeholder="Resource ID" value={resourceId} onChange={(e) => setResourceId(e.target.value)} style={{ padding: '5px', marginRight: '5px' }} />
                    <input type="date" value={startDate} onChange={(e) => setStartDate(e.target.value)} style={{ padding: '5px', marginRight: '5px' }} />
                    <input type="date" value={endDate} onChange={(e) => setEndDate(e.target.value)} style={{ padding: '5px', marginRight: '5px' }} />
                    <button onClick={() => handleAssign(task.id)} style={{ padding: '5px 10px', cursor: 'pointer', marginRight: '5px' }}>Save</button>
                    <button onClick={() => setShowAssign(null)} style={{ padding: '5px 10px', cursor: 'pointer' }}>Cancel</button>
                  </div>
                )}
              </td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}

export default TasksPage;