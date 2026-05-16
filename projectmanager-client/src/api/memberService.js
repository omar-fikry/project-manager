import api from './axios';

export const getMembers = () => api.get('/members');
export const getMember = (id) => api.get(`/members/${id}`);
export const createMember = (member) => api.post('/members', member);
export const updateMember = (member) => api.put(`/members/${member.id}`, member);
export const deleteMember = (id) => api.delete(`/members/${id}`);
export const getMemberTasks = (id) => api.get(`/members/${id}/tasks`);