import { useMutation } from "@tanstack/react-query";
import toast from "react-hot-toast";

import halyClient from "../halyClient";
import { showToastOnProblem } from "../queryClient";

type MarkTodoParams = {
    uri: string;
    addToBacklogBeforeMarking?: boolean;
};

function useBacklogMutations() {
    const addToBacklog = useMutation({
        mutationFn: (uriParam: string | string[]) => {
            if (Array.isArray(uriParam)) {
                return halyClient.meTodos.saveMyTodos({ saveMyTodosRequest: { uris: uriParam } });
            } else {
                return halyClient.meTodos.saveMyTodos({ saveMyTodosRequest: { uris: [uriParam] } });
            }
        },
        onSuccess: () => {
            toast("Added to Your Backlog.");
        },
        onError: showToastOnProblem,
    });

    const removeFromBacklog = useMutation({
        mutationFn: (uriParam: string | string[]) => {
            if (Array.isArray(uriParam)) {
                return halyClient.meTodos.deleteMyTodos({ deleteMyTodosRequest: { uris: uriParam } });
            } else {
                return halyClient.meTodos.deleteMyTodos({ deleteMyTodosRequest: { uris: [uriParam] } });
            }
        },
        onSuccess: () => {
            toast("Removed from Your Backlog.");
        },
        onError: showToastOnProblem,
    });

    const markTodo = useMutation({
        mutationFn: async (params: MarkTodoParams) => {
            if (params.addToBacklogBeforeMarking) {
                await halyClient.meTodos.saveMyTodos({ saveMyTodosRequest: { uris: [params.uri] } });
            }

            await halyClient.meTodos.markAsCompleted({
                markAsCompletedRequest: { uris: [params.uri] },
            });
        },
        onSuccess: () => {
            toast("Marked as completed.");
        },
        onError: showToastOnProblem,
    });

    const unmarkTodo = useMutation({
        mutationFn: (uri: string) => {
            return halyClient.meTodos.unmarkAsCompleted({
                markAsCompletedRequest: { uris: [uri] },
            });
        },
        onSuccess: () => {
            toast("Unmarked as completed.");
        },
        onError: showToastOnProblem,
    });

    return {
        addToBacklog,
        removeFromBacklog,
        markTodo,
        unmarkTodo,
    };
}

export default useBacklogMutations;
