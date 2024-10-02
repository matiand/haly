import { useEffect } from "react";
import { toast,Toaster as ToasterInner, ToasterProps, useToasterStore } from "react-hot-toast";

import { classNames, theme } from "../common/theme";

const TOAST_LIMIT = 1;
const DURATION = 2000;

const containerStyle = {
    bottom: theme.sizes.toasterBottom,
};

const options: ToasterProps["toastOptions"] = {
    duration: DURATION,
    className: classNames.toaster,
    style: {
        animation: "none",
        background: theme.colors.white800,
        boxShadow: `0px 4px 12px 0px ${theme.shadows.toast}`,
        color: theme.colors.black800,
        cursor: "default",
        fontWeight: 500,
        lineHeight: 1.5,
        margin: 0,
        maxWidth: "450px",
        padding: `${theme.space["500"]}`,
        textAlign: "center",
        userSelect: "none",

        // Old colors
        // background: theme.colors.info400,
        // color: theme.colors.white800,
    },
};

function Toaster() {
    const { toasts } = useToasterStore();

    // Show only TOAST_LIMIT amount of toasts.
    useEffect(() => {
        console.log("toasts", toasts);
        toasts
            .filter((t) => t.visible)
            .filter((_, idx) => idx >= TOAST_LIMIT)
            .forEach((t) => toast.remove(t.id));
    }, [toasts]);

    return <ToasterInner containerStyle={containerStyle} position="bottom-center" toastOptions={options} />;
}

export default Toaster;
