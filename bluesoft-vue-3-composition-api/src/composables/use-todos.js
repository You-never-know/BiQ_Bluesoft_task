import { ref } from "vue";

const TODOS_API_URL = "https://jsonplaceholder.typicode.com/todos?_limit=10";

// Module-level singleton state, shared by every component that calls useTodos().
const todos = ref([]);

const getNextId = () =>
    todos.value.length > 0
        ? Math.max(...todos.value.map((todo) => todo.id)) + 1
        : 0;

const addTodo = (label) => {
    const trimmed = (label || "").trim();
    if (!trimmed) {
        return;
    }

    todos.value = [
        ...todos.value,
        {
            id: getNextId(),
            label: trimmed,
            checked: false,
        },
    ];
};

const deleteTodo = (id) => {
    todos.value = todos.value.filter((todo) => todo.id !== id);
};

const toggleCheck = (id) => {
    todos.value = todos.value.map((todo) =>
        todo.id === id ? { ...todo, checked: !todo.checked } : todo
    );
};

// Task 8: load the initial list from the API and transform it to the
// { id, label, checked } shape used across the app.
const fetchTodos = async () => {
    try {
        const response = await fetch(TODOS_API_URL);
        if (!response.ok) {
            throw new Error(`Request failed with status ${response.status}`);
        }

        const data = await response.json();
        todos.value = data.map((item) => ({
            id: item.id,
            label: item.title,
            checked: item.completed,
        }));
    } catch (error) {
        // eslint-disable-next-line no-console
        console.error("Failed to fetch todos:", error);
    }
};

export function useTodos() {
    return {
        todos,
        addTodo,
        deleteTodo,
        toggleCheck,
        fetchTodos,
    };
}