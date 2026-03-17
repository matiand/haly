import { MenuItem } from "@szhsin/react-menu";
import { useQuery } from "@tanstack/react-query";

import useBacklogMutations from "../../backlog/useBacklogMutations";
import halyClient from "../../halyClient";

type BacklogMenuItemsProps = {
    uris: string[];
};

function BacklogMenuItems({ uris }: BacklogMenuItemsProps) {
    const query = useQuery({
        queryKey: ["me", "todos", { uri: uris[0] }],
        queryFn: () => halyClient.meTodos.getMyTodos({ uriFilter: uris[0] }),
        enabled: uris.length === 1,
    });
    const { addToBacklog, removeFromBacklog, markTodo, unmarkTodo } = useBacklogMutations();

    // If this is a selection of multiple uris, only allow the "Add to your backlog" option.
    if (uris.length > 1) {
        return <MenuItem onClick={() => addToBacklog.mutate(uris)}>Add to Your Backlog</MenuItem>;
    }

    const todo = query.data?.all[0];

    if (!todo) {
        const uri = uris[0];
        // Disable the menu items if the query is still loading.
        const disabled = query.isLoading;

        return (
            <>
                <MenuItem disabled={disabled} onClick={() => addToBacklog.mutate(uri)}>
                    Add to Your Backlog
                </MenuItem>
                <MenuItem
                    disabled={disabled}
                    onClick={() =>
                        markTodo.mutate({
                            uri,
                            addToBacklogBeforeMarking: true,
                        })
                    }
                >
                    Mark as completed
                </MenuItem>
            </>
        );
    }

    if (todo.completedAt) {
        return <MenuItem onClick={() => unmarkTodo.mutate(todo.uri)}>Unmark as completed</MenuItem>;
    }

    return (
        <>
            <MenuItem onClick={() => removeFromBacklog.mutate(todo.uri)}>Remove from Your Backlog</MenuItem>
            <MenuItem onClick={() => markTodo.mutate({ uri: todo.uri })}>Mark as completed</MenuItem>
        </>
    );
}

export default BacklogMenuItems;
