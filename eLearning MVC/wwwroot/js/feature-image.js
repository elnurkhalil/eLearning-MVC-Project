document.addEventListener("DOMContentLoaded", () => {
    const input = document.querySelector("[data-feature-image]");
    const preview = document.querySelector("[data-feature-preview]");
    if (!input || !preview) return;
    const original = preview.src;
    let url;
    input.addEventListener("change", () => {
        if (url) URL.revokeObjectURL(url);
        const file = input.files[0];
        url = file && file.size <= 5 * 1024 * 1024 && /\.(png|jpe?g|webp|gif)$/i.test(file.name) ? URL.createObjectURL(file) : null;
        preview.src = url || original;
    });
    window.addEventListener("pagehide", () => {
        if (url) URL.revokeObjectURL(url);
    });
});
