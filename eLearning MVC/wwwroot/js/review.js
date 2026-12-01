document.addEventListener("DOMContentLoaded", () => {
    document.querySelectorAll("[data-review-form]").forEach(form => {
        const stars = form.querySelector("[data-review-stars]");
        const caption = form.querySelector("[data-rating-caption]");
        const captions = [ "Choose your stars", "Not quite there", "Could be better", "A good learning experience", "Really enjoyed it", "An excellent course" ];
        const selected = () => Number(form.querySelector("[name=stars]:checked")?.value || 0);
        function paint(value) {
            stars.querySelectorAll("[data-star]").forEach(label => label.classList.toggle("is-filled", Number(label.dataset.star) <= value));
        }
        stars.addEventListener("change", () => {
            paint(selected());
            form.querySelector("[data-review-error]").hidden = true;
            caption.textContent = captions[selected()];
        });
        stars.querySelectorAll("[data-star]").forEach(label => label.addEventListener("pointerenter", () => paint(Number(label.dataset.star))));
        stars.addEventListener("pointerleave", () => paint(selected()));
        const message = form.querySelector("[name=message]");
        message.addEventListener("input", () => {
            form.querySelector("[data-review-error]").hidden = true;
            form.querySelector("[data-review-counter]").textContent = message.value.length + " / 1000";
        });
        form.addEventListener("submit", async event => {
            event.preventDefault();
            const error = form.querySelector("[data-review-error]");
            const submit = form.querySelector("[type=submit]");
            if (submit.disabled) return;
            error.hidden = true;
            error.textContent = "";
            const original = submit.innerHTML;
            submit.disabled = true;
            submit.textContent = "Sending your review…";
            try {
                const response = await fetch(form.action, {
                    method: "POST",
                    body: new FormData(form),
                    headers: {
                        Accept: "application/json"
                    }
                });
                if (response.redirected) {
                    location.assign(response.url);
                    return;
                }
                const json = response.headers.get("content-type")?.includes("application/json");
                const result = json ? await response.json() : null;
                if (!response.ok || !result?.success) {
                    error.textContent = result?.errors?.join(" ") || (response.status === 400 ? "Your session expired. Reload the page and try again." : "We could not submit your review. Please try again.");
                    error.hidden = false;
                    return;
                }
                const dialog = form.closest("dialog");
                dialog.querySelector("[data-review-content]").hidden = true;
                const success = dialog.querySelector("[data-review-success]");
                dialog.querySelector("[data-review-success-message]").textContent = result.message;
                success.hidden = false;
                success.focus();
                form.reset();
                paint(0);
                caption.textContent = captions[0];
                form.querySelector("[data-review-counter]").textContent = "0 / 1000";
            } catch {
                error.textContent = "Unable to reach the server. Please try again.";
                error.hidden = false;
            } finally {
                submit.disabled = false;
                submit.innerHTML = original;
            }
        });
    });
    document.querySelectorAll(".review-dialog").forEach(dialog => {
        dialog.querySelectorAll("[data-review-close]").forEach(button => button.addEventListener("click", () => dialog.close()));
        dialog.addEventListener("close", () => {
            dialog.querySelector("[data-review-content]").hidden = false;
            dialog.querySelector("[data-review-success]").hidden = true;
        });
        dialog.addEventListener("click", event => {
            const rect = dialog.getBoundingClientRect();
            if (event.target === dialog && (event.clientX < rect.left || event.clientX > rect.right || event.clientY < rect.top || event.clientY > rect.bottom)) dialog.close();
        });
    });
});
