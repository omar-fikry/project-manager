import api from './axios';

export const getTasks = () => api.get('/tasks');
export const getTask = (id) => api.get(`/tasks/${id}`);
export const createTask = (task) => api.post('/tasks', task);
export const updateTaskStatus = (id, status) => api.put(`/tasks/${id}/status`, JSON.stringify(status), {
  headers: { 'Content-Type': 'application/json' }
});
export const assignMemberToTask = (taskId, assignment) => api.post(`/tasks/${taskId}/assignments`, assignment);
export const deleteTask = (id) => api.delete(`/tasks/${id}`);