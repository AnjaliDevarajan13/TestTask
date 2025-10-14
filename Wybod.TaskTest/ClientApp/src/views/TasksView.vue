<template>
  <div>
    <div v-if="loading" class="text-center py-8 text-lg text-gray-600">
      Loading tasks...
    </div>

    <div v-else-if="error" class="text-center py-8 text-lg text-red-600">
      {{ error }}
    </div>

    <div v-else>
        <div class="flex gap-2 mb-4">
            <button :class="{ active: filter === 'all' }" @click="applyFilter('all')">All</button>
            <button :class="{ active: filter === 'completed' }" @click="applyFilter('completed')">Completed</button>
            <button :class="{ active: filter === 'pending' }" @click="applyFilter('pending')">Pending</button>
        </div>

        <div v-if="tasks.length === 0" class="text-center py-8 text-lg text-gray-500">
            No tasks yet
        </div>

        <div v-else class="space-y-4">
            <Card v-for="task in tasks" :key="task.id">
                <CardHeader>
                    <div class="flex justify-between items-center">
                        <CardTitle>{{ task.title }}</CardTitle>
                        <span :class="[
                  'px-3 py-1 rounded-full text-xs font-bold',
                  task.isCompleted ? 'bg-green-500 text-white' : 'bg-amber-500 text-white'
                ]">
                            {{ task.isCompleted ? 'Completed' : 'Pending' }}
                        </span>
                    </div>
                    <CardDescription>{{ task.description }}</CardDescription>
                </CardHeader>
                <CardContent>
                    <div class="flex gap-5 text-xs text-gray-500">
                        <small>Created: {{ formatDate(task.createdAt) }}</small>
                        <small v-if="task.completedAt">Completed: {{ formatDate(task.completedAt) }}</small>
                    </div>
                    <button @click="deleteTask(task.id)" class="text-red-500 text-xs">Delete</button>
                    <input type="checkbox" :checked="task.isCompleted" @change="toggleTask(task.id, !task.isCompleted)" />

                </CardContent>
            </Card>
        </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import Card from '@/components/ui/Card.vue'
import CardHeader from '@/components/ui/CardHeader.vue'
import CardTitle from '@/components/ui/CardTitle.vue'
import CardDescription from '@/components/ui/CardDescription.vue'
import CardContent from '@/components/ui/CardContent.vue'

interface TaskItem {
  id: string
  title: string
  description: string
  isCompleted: boolean
  createdAt: string
  completedAt?: string
}

const tasks = ref<TaskItem[]>([])
const loading = ref(true)
const error = ref<string | null>(null)

//Added DeleteTask Function
const deleteTask = async (id: string) => {
    try {
        await api.deleteTask(id)
        tasks.value = tasks.value.filter(t => t.id !== id)
    } catch (err) {
        alert('Failed to delete task')
    }
}

//Toggle task completion
const toggleTask = async (id: string, isCompleted: boolean) => {
    try {
        await api.toggleTask(id, { isCompleted })
        const task = tasks.value.find(t => t.id === id)
        if (task) task.isCompleted = isCompleted
    } catch (err) {
        alert('Failed to update task')
    }
}

//Filter buttons
const filter = ref('all')
const applyFilter = (f: string) => {
    filter.value = f
    fetchTasks(f)
}

//Added API Service for connection
import api from '@/services/api'

    const fetchTasks = async (filter?: string) => {
        loading.value = true
        try {
            const response = await api.getTasks(filter)
            tasks.value = response.data
        } catch (err) {
            error.value = (err as Error).message
        } finally {
            loading.value = false
        }
    }
}

const formatDate = (dateString: string): string => {
  return new Date(dateString).toLocaleString()
}

onMounted(() => {
  fetchTasks()
})
</script>
