/** Where the pages of this language begin. */
export const home = import.meta.env.BASE_URL.replace(/\/?$/, "/") + (document.documentElement.lang === "uk" ? "uk/" : "");
