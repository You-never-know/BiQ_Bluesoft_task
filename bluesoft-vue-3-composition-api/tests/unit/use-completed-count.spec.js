import { ref } from "vue";
import { useCompletedCount } from "@/composables/use-completed-count";

describe("useCompletedCount", () => {
    it("returns 0 when no todos are checked", () => {
        const todos = ref([
            { id: 0, label: "First", checked: false },
            { id: 1, label: "Second", checked: false },
        ]);

        const completedCount = useCompletedCount(todos);

        expect(completedCount.value).toBe(0);
    });

    it("counts checked todos and updates reactively when one is toggled", () => {
        const todos = ref([
            { id: 0, label: "First", checked: true },
            { id: 1, label: "Second", checked: false },
            { id: 2, label: "Third", checked: true },
        ]);

        const completedCount = useCompletedCount(todos);

        expect(completedCount.value).toBe(2);

        todos.value[1].checked = true;
        expect(completedCount.value).toBe(3);
    });
});