import axios from 'axios';

const api = axios.create({
    baseURL: 'https://localhost:7067/api'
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
    toggleTask(id, isCompleted) {
        return api.patch(`/tasks/${id}`, isCompleted);
    },
    deleteTask(id) {
        return api.delete(`/tasks/${id}`);
    }
};
