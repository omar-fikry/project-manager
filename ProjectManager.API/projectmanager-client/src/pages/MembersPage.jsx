import { useState, useEffect } from 'react';
import { getMembers, createMember, deleteMember } from '../api/memberService';

function MembersPage() {
  const [members, setMembers] = useState([]);
  const [name, setName] = useState('');
  const [role, setRole] = useState('');

  useEffect(() => { loadMembers(); }, []);

  const loadMembers = async () => {
    const response = await getMembers();
    setMembers(response.data);
  };

  const handleAdd = async (e) => {
    e.preventDefault();
    await createMember({ name, role });
    setName('');
    setRole('');
    loadMembers();
  };

  return (
    <div>
      <h2>Team Members</h2>
      <form onSubmit={handleAdd} style={{ marginBottom: '20px', display: 'flex', gap: '10px' }}>
        <input placeholder="Name" value={name} onChange={(e) => setName(e.target.value)} required style={{ padding: '8px' }} />
        <input placeholder="Role" value={role} onChange={(e) => setRole(e.target.value)} required style={{ padding: '8px' }} />
        <button type="submit" style={{ padding: '8px 16px', cursor: 'pointer' }}>Add Member</button>
      </form>

      <table border="1" cellPadding="10" style={{ width: '100%', borderCollapse: 'collapse' }}>
        <thead>
          <tr style={{ backgroundColor: '#f0f0f0' }}>
            <th>ID</th>
            <th>Name</th>
            <th>Role</th>
            <th>Actions</th>
          </tr>
        </thead>
        <tbody>
          {members.map(member => (
            <tr key={member.id}>
              <td>{member.id}</td>
              <td>{member.name}</td>
              <td>{member.role}</td>
              <td>
                <button onClick={() => { deleteMember(member.id); loadMembers(); }} style={{ padding: '5px 10px', cursor: 'pointer' }}>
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

export default MembersPage;