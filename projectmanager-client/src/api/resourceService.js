import api from './axios';

export const getResources = () => api.get('/resources');
export const getResource = (id) => api.get(`/resources/${id}`);
export const createResource = (resource) => api.post('/resources', resource);
export const updateResource = (resource) => api.put(`/resources/${resource.id}`, resource);
export const deleteResource = (id) => api.delete(`/resources/${id}`);
export const checkAvailability = (id, start, end) =>
  api.get(`/resources/${id}/availability`, { params: { start, end } });