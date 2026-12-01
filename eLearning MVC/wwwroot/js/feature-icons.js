document.addEventListener("DOMContentLoaded", () => {
    const select = document.querySelector("[data-feature-icon]");
    const preview = document.querySelector("[data-feature-icon-preview]");
    if (!select || !preview) return;

    function updatePreview() {
        preview.className = select.value + " fa-3x text-primary";
    }
    select.addEventListener("change", updatePreview);
    updatePreview();
});
