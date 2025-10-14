<template>
    <div v-if="task">
        <h2>{{ task.title }}</h2>
        <p>{{ task.description }}</p>
        <p>Created: {{ task.createdAt }}</p>
        <p>Status: {{ task.completed ? 'Completed' : 'Pending' }}</p>

        <button @click="toggleTask">Toggle Completed</button>
        <button @click="deleteTask">Delete Task</button>
    </div>
</template>

<script>
import api from '../services/api';
import { useRouter, useRoute } from 'vue-router';

export default {
  setup() {
    const router = useRouter();
    const route = useRoute();
    const task = Vue.ref(null);

    const fetchTask = () => {
      api.getTask(route.params.id).then(res => task.value = res.data);
    };

    const toggleTask = () => {
      api.toggleTask(task.value.id, { completed: !task.value.completed })
        .then(fetchTask);
    };

    const deleteTask = () => {
      api.deleteTask(task.value.id).then(() => router.push('/'));
    };

    fetchTask();

    return { task, toggleTask, deleteTask };
  }
};
</script>
