import { useState, useEffect } from 'react';
import { getResources, createResource, deleteResource } from '../api/resourceService';

function ResourcesPage() {
  const [resources, setResources] = useState([]);
  const [name, setName] = useState('');

  useEffect(() => { loadResources(); }, []);

  const loadResources = async () => {
    const response = await getResources();
    setResources(response.data);
  };

  const handleAdd = async (e) => {
    e.preventDefault();
    await createResource({ name });
    setName('');
    loadResources();
  };

  return (
    <div>
      <h2>Resources</h2>
      <form onSubmit={handleAdd} style={{ marginBottom: '20px', display: 'flex', gap: '10px' }}>
        <input placeholder="Resource Name" value={name} onChange={(e) => setName(e.target.value)} required style={{ padding: '8px' }} />
        <button type="submit" style={{ padding: '8px 16px', cursor: 'pointer' }}>Add Resource</button>
      </form>

      <table border="1" cellPadding="10" style={{ width: '100%', borderCollapse: 'collapse' }}>
        <thead>
          <tr style={{ backgroundColor: '#f0f0f0' }}>
            <th>ID</th>
            <th>Name</th>
            <th>Bookings</th>
            <th>Actions</th>
          </tr>
        </thead>
        <tbody>
          {resources.map(resource => (
            <tr key={resource.id}>
              <td>{resource.id}</td>
              <td>{resource.name}</td>
              <td>{resource.bookings?.length || 0}</td>
              <td>
                <button onClick={() => { deleteResource(resource.id); loadResources(); }} style={{ padding: '5px 10px', cursor: 'pointer' }}>
                  Delete
                </button>
              </td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}

export default ResourcesPage;