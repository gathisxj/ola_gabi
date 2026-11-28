window.scrollChatToEnd = function (element) {
    element.scrollTop = element.scrollHeight;
};


(() => {
    const key = "ola-gabi-theme";
    const root = document.documentElement;
    let theme;
    try {
        theme = localStorage.getItem(key);
    } catch {
        // The theme can still be changed for this page if storage is blocked.
    }

    root.dataset.theme = theme === "dark" || theme === "light"
        ? theme
        : window.matchMedia("(prefers-color-scheme: dark)").matches ? "dark" : "light";

    const sync = button => button.setAttribute("aria-pressed", String(root.dataset.theme === "dark"));

    window.gabiTheme = {
        sync,
        toggle(button) {
            root.dataset.theme = root.dataset.theme === "dark" ? "light" : "dark";
            sync(button);
            try {
                localStorage.setItem(key, root.dataset.theme);
            } catch {
                // The current page keeps the selected theme.
            }
        }
    };
})();

window.warmUpChatApi = function (healthUrl) {
    // Only wake the service. The browser does not need to read the response.
    void fetch(healthUrl, { mode: "no-cors", cache: "no-store" }).catch(() => {});
};

window.getChatLanguage = function () {
    let language = "pt-BR";
    try {
        const saved = localStorage.getItem("ola-gabi-language");
        if (["pt-BR", "en", "es"].includes(saved)) language = saved;
    } catch {
        // Use the default when browser storage is unavailable.
    }
    document.documentElement.lang = language;
    return language;
};

window.setChatLanguage = function (language) {
    document.documentElement.lang = language;
    try {
        localStorage.setItem("ola-gabi-language", language);
    } catch {
        // The current page still uses the selected language.
    }
};
