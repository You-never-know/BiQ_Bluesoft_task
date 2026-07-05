<template>
    <div class="todo-results">
        <span class="todo-results-label">Completed tasks:</span>
        <span
            class="todo-results-count"
            :class="completedCount > 0 ? 'count-done' : 'count-none'"
        >
            {{ completedCount }} / {{ todos.length }}
        </span>
    </div>
</template>

<script>
import { defineComponent } from "vue";
import { useTodos } from "../composables/use-todos";
import { useCompletedCount } from "../composables/use-completed-count";

export default defineComponent({
    name: "TodoResults",

    setup() {
        const { todos } = useTodos();
        const completedCount = useCompletedCount(todos);

        return {
            todos,
            completedCount,
        };
    },
});
</script>

<style scoped>
.todo-results {
    text-align: center;
    padding: 15px 0;
    margin: 10px 0;
    border-bottom: 1px solid rgba(1, 1, 1, 0.1);
}

.todo-results-label {
    font-weight: 500;
    margin-right: 5px;
}

.todo-results-count {
    font-weight: bold;
}

.count-done {
    color: green;
}

.count-none {
    color: red;
}
</style>