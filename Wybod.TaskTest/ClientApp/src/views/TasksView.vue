<template>
    <div class="p-4 max-w-2xl mx-auto">
        <div class="flex justify-between items-center mb-4">
            <h1 class="text-xl font-bold">Tasks</h1>
            <button @click="showCreateModal = true"
                    class="bg-green-500 text-white px-3 py-1 rounded hover:bg-green-600">
                + Create Task
            </button>
        </div>

        <!-- Filters -->
        <div class="flex gap-2 mb-4">
            <button v-for="f in filters"
                    :key="f.value"
                    @click="setFilter(f.value)"
                    :class="['px-3 py-1 rounded', filter === f.value ? 'bg-blue-500 text-white' : 'bg-gray-200']">
                {{ f.label }}
            </button>
        </div>

        <!-- Loading / Error -->
        <div v-if="loading" class="text-center py-8 text-gray-600">Loading tasks...</div>
        <div v-else-if="error" class="text-center py-8 text-red-600">{{ error }}</div>

        <!-- Task list -->
        <div v-else>
            <div v-if="tasks.length === 0" class="text-center py-8 text-gray-500">No tasks found</div>

            <div v-else class="space-y-4">
                <div v-for="task in tasks"
                     :key="task.id"
                     class="p-4 border rounded flex justify-between items-center">
                    <div>
                        <div class="flex items-center gap-2">
                            <input type="checkbox" :checked="task.isCompleted" @change="toggleTaskStatus(task)" />
                            <span :class="task.isCompleted ? 'line-through text-gray-500' : ''">{{ task.title }}</span>
                        </div>
                        <div class="text-sm text-gray-600">{{ task.description }}</div>
                        <div class="text-xs text-gray-400 mt-1">
                            Created: {{ formatDate(task.createdAt) }}
                            <span v-if="task.completedAt"> | Completed: {{ formatDate(task.completedAt) }}</span>
                        </div>
                    </div>

                    <button @click="deleteTask(task.id)" class="text-red-500 text-sm">Delete</button>
                </div>
            </div>
        </div>
    </div>
</template>

<script setup lang="ts">
    import { ref, onMounted } from 'vue';
    import api from '@/services/api';

    interface TaskItem {
        id: string;
        title: string;
        description: string;
        isCompleted: boolean;
        createdAt: string;
        completedAt?: string;
    }

    const tasks = ref<TaskItem[]>([]);
    const loading = ref(true);
    const error = ref<string | null>(null);
    const filter = ref<string>('all');

    const filters = [
        { label: 'All', value: 'all' },
        { label: 'Completed', value: 'completed' },
        { label: 'Pending', value: 'pending' }
    ];

    const fetchTasks = async () => {
        loading.value = true;
        try {
            const response = await api.getTasks(filter.value === 'all' ? undefined : filter.value);
            tasks.value = response.data;
        } catch (err) {
            error.value = 'Failed to load tasks';
            console.error(err);
        } finally {
            loading.value = false;
        }
    };

    const setFilter = (f: string) => {
        filter.value = f;
        fetchTasks();
    };

    const toggleTaskStatus = async (task: TaskItem) => {
        try {
            await api.toggleTask(task.id, !task.isCompleted);
            task.isCompleted = !task.isCompleted;
            task.completedAt = task.isCompleted ? new Date().toISOString() : undefined;
        } catch (err) {
            error.value = 'Failed to update task';
            console.error(err);
        }
    };

    const deleteTask = async (id: string) => {
        try {
            await api.deleteTask(id); // wait for backend
            tasks.value = tasks.value.filter(t => t.id !== id); // update UI
        } catch (err) {
            error.value = 'Failed to delete task';
            console.error(err);
        }
    };


    const formatDate = (dateString: string) => new Date(dateString).toLocaleString();

    onMounted(() => {
        fetchTasks();
    });
</script>
