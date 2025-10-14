<template>
    <div class="task-item">
        <input type="checkbox" :checked="task.completed" @change="$emit('toggle', task)" />
        <router-link :to="`/tasks/${task.id}`">{{ task.title }}</router-link>
        <span>{{ task.description }}</span>
        <button @click="$emit('delete', task.id)">Delete</button>
    </div>
</template>

<script>
export default {
  props: ['task']
};
</script>

<style>
    .task-item {
        display: flex;
        gap: 10px;
        align-items: center;
    }
</style>
