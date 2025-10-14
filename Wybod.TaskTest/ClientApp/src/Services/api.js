import axios from 'axios';

const api = axios.create({
    baseURL: '/api'
});

export default {
    getTasks(filter) {
        return api.get('/tasks', { params: { filter } });
    },
    getTask(id) {
        return api.get(`/tasks/${id}`);
    },
    createTask(payload) {
        return api.post('/tasks', payload);
    },
    toggleTask(id, payload) {
        return api.patch(`/tasks/${id}`, payload);
    },
    deleteTask(id) {
        return api.delete(`/tasks/${id}`);
    }
};
