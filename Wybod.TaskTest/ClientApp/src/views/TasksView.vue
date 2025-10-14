<template>
  <p class="text-sm text-gray-500 mb-2">
    Double-click a task to update it, or drag it to change its status (Done / Pending).
  </p>
  <div class="p-4">
    <div class="flex items-center justify-between mb-4">
      <input v-model="searchText" type="text" placeholder="Filter tasks..." class="border p-2 rounded w-95 mr-4" />

      <button class="px-4 py-2 bg-blue-500 text-white rounded" @click="showModal = true">
        New Task
      </button>
    </div>


    <teleport to="body">
      <div v-if="loading" class="fixed inset-0 bg-gray-300 bg-opacity-50 flex items-center justify-center z-50">
        <div class="flex flex-col items-center">
          <div class="w-12 h-12 border-4 border-blue-500 border-t-transparent rounded-full animate-spin"></div>
          <span class="mt-2 text-gray-700 font-medium text-lg">Refreshing...</span>
        </div>
      </div>
    </teleport>


    <teleport to="body">
      <div v-if="showModal" class="fixed inset-0 bg-black bg-opacity-50 flex items-center justify-center z-50">
        <div class="bg-white p-6 rounded w-96">
          <h2 class="text-lg font-bold mb-4">Create New Task</h2>
          <form @submit.prevent="createTask">
            <!-- Title -->
            <div class="mb-3">
              <label class="block mb-1">Title</label>
              <input v-model="newTask.Title" type="text" class="w-full border p-2 rounded" required />
            </div>

            <!-- Description -->
            <div class="mb-3">
              <label class="block mb-1">Description</label>
              <textarea v-model="newTask.Description" class="w-full border p-2 rounded" required></textarea>
            </div>

            <!-- Priority -->
            <div class="mb-3">
              <label class="block mb-1 font-medium">Priority</label>
              <select v-model="newTask.Priority"
                class="w-full border p-2 rounded bg-white focus:ring-2 focus:ring-blue-400" required>
                <option disabled value="">Select Priority</option>
                <option value="low">Low</option>
                <option value="medium">Medium</option>
                <option value="high">High</option>
              </select>
            </div>


            <!-- Buttons -->
            <div class="flex justify-end gap-2">
              <button type="button" @click="showModal = false" class="px-4 py-2 border rounded">Cancel</button>
              <button type="submit" class="px-4 py-2 bg-blue-500 text-white rounded">Create</button>
            </div>
          </form>
        </div>
      </div>
    </teleport>

    <!-- Update Modal -->
    <teleport to="body">
      <div v-if="showUpdateModal" class="fixed inset-0 bg-black bg-opacity-50 flex items-center justify-center z-50">
        <div class="bg-white p-6 rounded w-96">
          <h2 class="text-lg font-bold mb-4">Update Task</h2>
          <form @submit.prevent="updateTask">
            <div class="mb-3">
              <label class="block mb-1">Title</label>
              <input v-model="selectedTask!.Title" type="text" class="w-full border p-2 rounded" required />
            </div>
            <div class="mb-3">
              <label class="block mb-1">Description</label>
              <textarea v-model="selectedTask!.Description" class="w-full border p-2 rounded" required></textarea>
            </div>

            <div class="mb-3">
              <label class="block mb-1">Priority</label>
              <select v-model="selectedTask!.Priority" class="w-full border p-2 rounded" required>
                <option value="low">Low</option>
                <option value="medium">Medium</option>
                <option value="high">High</option>
              </select>
            </div>

            <div class="flex justify-end gap-2">
              <button type="button" @click="showUpdateModal = false" class="px-4 py-2 border rounded">Cancel</button>
              <button type="submit" class="px-4 py-2 bg-green-600 text-white rounded">Update</button>
            </div>
          </form>
        </div>
      </div>
    </teleport>


    <div class="grid grid-cols-2 gap-4">

      <div>
        <h2 class="text-lg font-bold mb-2 text-amber-600">
          Pending <span class="text-base font-normal text-amber-600">({{ pending.length }})</span>
        </h2>
        <draggable v-model="pending" group="tasks" item-key="Id" class="min-h-[200px] bg-gray-50 rounded overflow-auto"
          :data-status="false" @end="onDragEnd" style="min-height: 100vh;">
          <template #item="{ element }">
            <div @dblclick="openUpdateModal(element)">
              <TaskCard v-if="matchesFilter(element)" :task="element" @delete="deleteTask" />
            </div>
          </template>
        </draggable>
      </div>

      <div>
        <h2 class="text-lg font-bold mb-2 text-green-600">
          Done <span class="text-base font-normal text-green-600">({{ done.length }})</span>
        </h2>
        <draggable v-model="done" group="tasks" item-key="Id" class="min-h-[200px] bg-gray-50 rounded overflow-auto"
          :data-status="true" @end="onDragEnd" style="min-height: 100vh;">
          <template #item="{ element }">
            <div @dblclick="openUpdateModal(element)">
              <TaskCard v-if="matchesFilter(element)" :task="element" @delete="deleteTask" />
            </div>
          </template>
        </draggable>
      </div>

    </div>
  </div>
</template>


<script setup lang="ts">
import { ref, onMounted, watch } from 'vue'
import draggable from 'vuedraggable'
import TaskCard from '@/components/ui/TaskCard.vue'

interface TaskItem {
  Id: string
  Title: string
  Description: string
  IsCompleted: boolean
  Priority?: number
}

const allTasks = ref<TaskItem[]>([])
const pending = ref<TaskItem[]>([])
const done = ref<TaskItem[]>([])
const showModal = ref(false)
const searchText = ref('')
interface NewTask {
  Title: string
  Description: string
  Priority: string
}
const newTask = ref<NewTask>({ Title: '', Description: '', Priority: "low" })
const showUpdateModal = ref(false)
const selectedTask = ref<TaskItem | null>(null)
const loading = ref(false)


const fetchTasks = async () => {
  loading.value = true
  try {
    const res = await fetch('/api/tasks')
    const data = await res.json()
    allTasks.value = data
    console.log("llTasks.value", allTasks.value)
    updateLists()
    await new Promise(resolve => setTimeout(resolve, 300)) // 300ms
  } finally {
    loading.value = false
  }
}


const updateLists = () => {
  pending.value = allTasks.value.filter(t => t.IsCompleted === false)
  done.value = allTasks.value.filter(t => t.IsCompleted === true)

}


const createTask = async () => {
  try {
    const response = await fetch('/api/tasks', { method: 'POST', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify(newTask.value), })
    if (!response.ok) throw new Error('Failed to create task')
    const created = await response.json()

    allTasks.value.push(created)

    newTask.value = { Title: '', Description: '', Priority: "low" }

    showModal.value = false
    await fetchTasks()  // refreshes everything

  }
  catch (err) {
    console.error(err)
    alert((err as Error).message)
  }
}


const matchesFilter = (task: TaskItem) => {
  const txt = searchText.value.toLowerCase()
  return task.Title.toLowerCase().includes(txt) || task.Description.toLowerCase().includes(txt)
}

const onDragEnd = async (evt: any) => {
  const movedTask = evt.item.__draggable_context?.element as TaskItem
  const toStatus = evt.to.dataset.status === "true"

  // Only update if moved between lists 
  if (movedTask.IsCompleted !== toStatus) {
    movedTask.IsCompleted = toStatus
    try {
      const res = await fetch(`/api/tasks/${movedTask.Id}`, {
        method: 'PUT',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(movedTask),
      })
      if (!res.ok) {
        console.error('Failed to update task:', await res.text())
      } else {
        await fetchTasks()
      }
    }
    catch (err) {
      console.error('Error updating task:', err)
    }
  }
}




const openUpdateModal = (task: TaskItem) => {
  selectedTask.value = { ...task }
  showUpdateModal.value = true
}


const updateTask = async () => {
  if (!selectedTask.value) return
  try {
    const res = await fetch(`/api/tasks/${selectedTask.value.Id}`, {
      method: 'PUT',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(selectedTask.value),
    })
    if (!res.ok) throw new Error('Failed to update task')


    const index = allTasks.value.findIndex(t => t.Id === selectedTask.value!.Id)
    if (index !== -1) allTasks.value[index] = { ...selectedTask.value }
    showUpdateModal.value = false
    await fetchTasks()

  } catch (err) {
    console.error(err)
    alert((err as Error).message)
  }
}


const deleteTask = async (id: string) => {
  if (!confirm('Are you sure you want to delete this task?')) return

  try {
    const res = await fetch(`/api/tasks/${id}`, { method: 'DELETE' })
    if (!res.ok) throw new Error('Failed to delete task')

    allTasks.value = allTasks.value.filter(t => t.Id !== id)
    await fetchTasks()
  } catch (err) {
    console.error(err)
    alert((err as Error).message)
  }
}


watch(searchText, updateLists)
onMounted(fetchTasks) 
</script>
