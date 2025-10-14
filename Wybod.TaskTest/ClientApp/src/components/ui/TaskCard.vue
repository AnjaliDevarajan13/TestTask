<template>
  <div class="p-3 bg-white shadow rounded mb-2 cursor-move flex justify-between items-start">
    <div class="flex-1">
      <div class="flex items-center justify-between">
        <h3 class="font-semibold">{{ task.Title ,task.Priority}}</h3>
        <span class="px-2 py-0.5 rounded text-xs font-semibold" :class="priorityColor(task.Priority)">
          {{ task.Priority }}
        </span>
      </div>

      <p class="text-sm text-gray-500">{{ task.Description }}</p>

      <p v-if="task.CreatedAt" class="text-xs text-gray-400 mt-1">
        Created: {{ formatDate(task.CreatedAt) }}
      </p>

      <p v-if="task.CompletedAt" class="text-xs text-green-500 mt-1">
        Completed: {{ formatDate(task.CompletedAt) }}
      </p>
    </div>

    <button @click.stop="emit('delete', task.Id)"
      class="ml-2 flex items-center justify-center w-8 h-8 rounded-full bg-red-100 hover:bg-red-200 text-red-600 hover:text-red-700 text-lg font-bold transition"
      title="Delete Task">
      ✕
    </button>
  </div>
</template>

<script setup lang="ts">
const emit = defineEmits(['delete'])

defineProps<{
  task: {
    Id: string
    Title: string
    Description: string
    Priority: string //  Low,  Medium, High
    CreatedAt?: string | Date
    CompletedAt?: string | Date
  }
}>()

const formatDate = (date: string | Date) => {
  const d = new Date(date)
  return d.toLocaleString()
}

 

const priorityColor = (priority: string) => {
  switch (priority) {
    case 'low': return 'bg-green-100 text-green-800'
    case 'medium': return 'bg-yellow-100 text-yellow-800'
    case 'high': return 'bg-red-100 text-red-800'
    default: return 'bg-gray-100 text-gray-800'
  }
}
</script>