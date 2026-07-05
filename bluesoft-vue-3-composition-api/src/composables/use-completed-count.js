import { computed } from "vue";

// Task 6: returns the number of completed (checked) todo items as a computed.
// Accepts a ref/computed of the todos collection so it stays easy to unit test.
export function useCompletedCount(todos) {
    const completedCount = computed(
        () => todos.value.filter((todo) => todo.checked).length
    );

    return completedCount;
}