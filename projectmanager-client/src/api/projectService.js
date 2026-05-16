import api from './axios';

export const getProjects = () => api.get('/projects');
export const getProject = (id) => api.get(`/projects/${id}`);
export const createProject = (project) => api.post('/projects', project);
export const updateProject = (project) => api.put(`/projects/${project.id}`, project);
export const deleteProject = (id) => api.delete(`/projects/${id}`);