import { useQuery } from "@tanstack/react-query";
import { useSetAtom } from "jotai";
import { useEffect, useState } from "react";

import { pageContextAtom } from "../common/atoms/pageAtoms";
import { styled } from "../common/theme";
import useDocumentTitle from "../common/useDocumentTitle";
import halyClient from "../halyClient";
import MiniPageHeader from "../ui/MiniPageHeader";
import RadioGroup, { Option } from "../ui/RadioGroup";

const title = "Backlog";

type BacklogFilter = "all" | "album" | "playlist" | "track";

function Backlog() {
    const setPageContext = useSetAtom(pageContextAtom);
    const [filter, setFilter] = useState<BacklogFilter>("all");
    const options: Option[] = [
        {
            name: "All",
            isDefault: true,
            onSelected: () => setFilter("all"),
        },
        {
            name: "Albums",
            isDefault: true,
            onSelected: () => setFilter("album"),
        },
        {
            name: "Playlists",
            isDefault: true,
            onSelected: () => setFilter("playlist"),
        },
        {
            name: "Tracks",
            isDefault: true,
            onSelected: () => setFilter("track"),
        },
    ];

    const todos = useQuery({
        queryKey: ["me", "todos", { filter }],
        queryFn: () =>
            halyClient.meTodos.getMyTodos({
                onlyActive: true,
                uriFilter: filter === "all" ? undefined : `:${filter}:`,
            }),
    });

    useEffect(() => {
        setPageContext({
            type: "basic",
            data: {
                id: "backlog",
                name: title,
            },
        });

        return () => setPageContext(null);
    }, [setPageContext]);
    useDocumentTitle(title);

    return (
        <Wrapper>
            <MiniPageHeader title={title} />

            <Paragraph>Your collection of albums, playlists, and songs to explore later.</Paragraph>

            <RadioGroup options={options} />

            <h2>Todos</h2>
            {todos.data?.all.map((todo) => <p key={todo.id}>{todo.name}</p>)}

            {/*<h2>Playlists</h2>*/}
        </Wrapper>
    );
}

const Wrapper = styled("div", {});

const Paragraph = styled("p", {
    color: "$white400",
    fontSize: "$300",
    fontWeight: 500,
    userSelect: "none",
});

export default Backlog;
