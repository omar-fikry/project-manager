import api from './axios';

export const getTaskReport = (projectId) => api.get(`/reports/task/${projectId}`);
export const getResourceReport = () => api.get('/reports/resources');