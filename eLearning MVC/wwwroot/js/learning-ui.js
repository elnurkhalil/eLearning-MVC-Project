document.addEventListener("DOMContentLoaded", function() {
    document.querySelectorAll("[data-nav-group]").forEach(function(group) {
        var toggle = group.querySelector("[data-nav-group-toggle]");
        var menu = group.querySelector("[data-nav-menu]");
        if (!toggle || !menu) return;
        function setExpanded(expanded) {
            menu.hidden = !expanded;
            toggle.setAttribute("aria-expanded", String(expanded));
            group.classList.toggle("is-open", expanded);
        }
        toggle.addEventListener("click", function() {
            setExpanded(menu.hidden);
        });
        group.addEventListener("mouseenter", function() {
            if (window.matchMedia("(hover: hover) and (pointer: fine)").matches) {
                setExpanded(true);
            }
        });
        group.addEventListener("mouseleave", function() {
            var focusIsInside = group.contains(document.activeElement);
            if (!group.classList.contains("has-current") && !focusIsInside) {
                setExpanded(false);
            }
        });
        group.addEventListener("keydown", function(event) {
            if (event.key === "Escape" && !menu.hidden) {
                event.preventDefault();
                setExpanded(false);
                toggle.focus();
            }
        });
    });
    document.querySelectorAll("[data-custom-select]").forEach(function(root) {
        var select = root.querySelector("select");
        var trigger = root.querySelector(".admin-select-trigger");
        var valueLabel = root.querySelector("[data-select-value]");
        var menu = root.querySelector(".admin-select-menu");
        if (!select || !trigger || !valueLabel || !menu) return;
        var options = [];
        Array.from(select.options).forEach(function(nativeOption, index) {
            var option = document.createElement("div");
            option.className = "admin-select-option";
            option.id = menu.id + "-option-" + index;
            option.setAttribute("role", "option");
            option.setAttribute("aria-selected", "false");
            option.setAttribute("tabindex", "-1");
            option.textContent = nativeOption.textContent.trim();
            if (nativeOption.disabled) option.setAttribute("aria-disabled", "true");
            option.dataset.value = nativeOption.value;
            menu.appendChild(option);
            options.push(option);
        });
        var activeIndex = Math.max(0, Array.from(select.options).findIndex(function(option) {
            return option.value === select.value;
        }));
        function syncValue() {
            var selected = select.options[select.selectedIndex];
            valueLabel.textContent = selected ? selected.textContent.trim() : "";
            options.forEach(function(option, index) {
                var isSelected = select.options[index].value === select.value;
                option.setAttribute("aria-selected", String(isSelected));
                option.classList.toggle("selected", isSelected);
            });
            root.setAttribute("aria-invalid", String(select.classList.contains("input-validation-error")));
        }
        function focusOption(index) {
            if (!options.length) return;
            activeIndex = Math.max(0, Math.min(index, options.length - 1));
            options[activeIndex].focus();
            options[activeIndex].scrollIntoView({
                block: "nearest"
            });
        }
        function closeMenu(returnFocus) {
            menu.hidden = true;
            root.classList.remove("is-open");
            trigger.setAttribute("aria-expanded", "false");
            if (returnFocus) trigger.focus();
        }
        function openMenu(index) {
            menu.hidden = false;
            root.classList.add("is-open");
            trigger.setAttribute("aria-expanded", "true");
            var selectedIndex = Array.from(select.options).findIndex(function(option) {
                return option.value === select.value;
            });
            focusOption(index == null ? Math.max(0, selectedIndex) : index);
        }
        function chooseOption(index) {
            var nativeOption = select.options[index];
            if (!nativeOption || nativeOption.disabled) return;
            select.value = nativeOption.value;
            select.dispatchEvent(new Event("change", {
                bubbles: true
            }));
            syncValue();
            closeMenu(true);
        }
        trigger.addEventListener("click", function() {
            if (menu.hidden) openMenu(); else closeMenu(false);
        });
        trigger.addEventListener("keydown", function(event) {
            if (event.key === "ArrowDown" || event.key === "ArrowUp" || event.key === "Enter" || event.key === " ") {
                event.preventDefault();
                openMenu(event.key === "ArrowUp" ? select.selectedIndex - 1 : select.selectedIndex);
            }
        });
        menu.addEventListener("click", function(event) {
            var option = event.target.closest('[role="option"]');
            if (option) chooseOption(options.indexOf(option));
        });
        menu.addEventListener("keydown", function(event) {
            if (event.key === "ArrowDown") {
                event.preventDefault();
                focusOption(activeIndex + 1);
            } else if (event.key === "ArrowUp") {
                event.preventDefault();
                focusOption(activeIndex - 1);
            } else if (event.key === "Home") {
                event.preventDefault();
                focusOption(0);
            } else if (event.key === "End") {
                event.preventDefault();
                focusOption(options.length - 1);
            } else if (event.key === "Enter" || event.key === " ") {
                event.preventDefault();
                chooseOption(activeIndex);
            } else if (event.key === "Escape" || event.key === "Tab") {
                closeMenu(true);
            }
        });
        select.addEventListener("change", syncValue);
        var label = document.querySelector('label[for="' + select.id + '"]');
        if (label) label.addEventListener("click", function(event) {
            event.preventDefault();
            trigger.focus();
            trigger.click();
        });
        document.addEventListener("click", function(event) {
            if (!root.contains(event.target) && !menu.hidden) closeMenu(false);
        });
        syncValue();
    });
    document.querySelectorAll("[data-password-toggle]").forEach(function(button) {
        button.addEventListener("click", function() {
            var input = document.getElementById(button.dataset.passwordToggle);
            if (!input) return;
            var visible = input.type === "password";
            input.type = visible ? "text" : "password";
            button.setAttribute("aria-pressed", String(visible));
            button.setAttribute("aria-label", visible ? "Hide password" : "Show password");
        });
    });
    var errors = document.querySelector(".validation-summary-errors");
    if (errors) {
        errors.focus({
            preventScroll: true
        });
        errors.scrollIntoView({
            block: "center"
        });
    }
    var toggle = document.querySelector("[data-toggle-sidebar]");
    var backdrop = document.querySelector("[data-close-sidebar]");
    var sidebar = document.querySelector(".studio-sidebar");
    function setSidebar(open) {
        document.body.classList.toggle("sidebar-open", open);
        if (toggle) toggle.setAttribute("aria-expanded", String(open));
        if (backdrop) backdrop.hidden = !open;
        if (open && sidebar) sidebar.querySelector("a").focus();
        if (!open && toggle) toggle.focus();
    }
    if (toggle) toggle.addEventListener("click", function() {
        setSidebar(!document.body.classList.contains("sidebar-open"));
    });
    if (backdrop) backdrop.addEventListener("click", function() {
        setSidebar(false);
    });
    document.addEventListener("keydown", function(event) {
        if (!document.body.classList.contains("sidebar-open")) return;
        if (event.key === "Escape") {
            setSidebar(false);
            return;
        }
        if (event.key === "Tab" && sidebar) {
            var nodes = sidebar.querySelectorAll("a[href],button:not([disabled])");
            var first = nodes[0], last = nodes[nodes.length - 1];
            if (event.shiftKey && document.activeElement === first) {
                event.preventDefault();
                last.focus();
            } else if (!event.shiftKey && document.activeElement === last) {
                event.preventDefault();
                first.focus();
            }
        }
    });
    window.addEventListener("resize", function() {
        if (window.innerWidth > 700 && document.body.classList.contains("sidebar-open")) {
            document.body.classList.remove("sidebar-open");
            if (toggle) toggle.setAttribute("aria-expanded", "false");
            if (backdrop) backdrop.hidden = true;
        }
    });
    var deleteDialog = document.querySelector("[data-confirm-dialog]");
    if (deleteDialog) {
        var deleteDialogMessage = deleteDialog.querySelector("[data-confirm-dialog-message]");
        var cancelDeleteButton = deleteDialog.querySelector("[data-confirm-cancel]");
        var acceptDeleteButton = deleteDialog.querySelector("[data-confirm-accept]");
        var dialogPanel = deleteDialog.querySelector(".confirm-dialog");
        var activeDeleteForm = null;
        var lastDeleteTrigger = null;
        function closeDeleteDialog() {
            deleteDialog.hidden = true;
            activeDeleteForm = null;
            if (lastDeleteTrigger) lastDeleteTrigger.focus();
        }
        document.querySelectorAll("form[data-confirm-delete]").forEach(function(form) {
            form.addEventListener("submit", function(event) {
                if (form.dataset.confirmed === "true") {
                    delete form.dataset.confirmed;
                    return;
                }
                event.preventDefault();
                activeDeleteForm = form;
                lastDeleteTrigger = form.querySelector('button[type="submit"]');
                if (deleteDialogMessage) {
                    deleteDialogMessage.textContent = form.dataset.confirmMessage || "Are you sure you want to delete this item?";
                }
                deleteDialog.hidden = false;
                window.requestAnimationFrame(function() {
                    if (cancelDeleteButton) cancelDeleteButton.focus(); else if (dialogPanel) dialogPanel.focus();
                });
            });
        });
        if (cancelDeleteButton) cancelDeleteButton.addEventListener("click", closeDeleteDialog);
        if (acceptDeleteButton) acceptDeleteButton.addEventListener("click", function() {
            if (!activeDeleteForm) return;
            var form = activeDeleteForm;
            form.dataset.confirmed = "true";
            closeDeleteDialog();
            form.requestSubmit();
        });
        deleteDialog.addEventListener("click", function(event) {
            if (event.target === deleteDialog) closeDeleteDialog();
        });
        document.addEventListener("keydown", function(event) {
            if (deleteDialog.hidden) return;
            if (event.key === "Escape") {
                event.preventDefault();
                closeDeleteDialog();
            } else if (event.key === "Tab" && dialogPanel) {
                var focusable = dialogPanel.querySelectorAll("button:not([disabled])");
                if (!focusable.length) return;
                var first = focusable[0];
                var last = focusable[focusable.length - 1];
                if (event.shiftKey && document.activeElement === first) {
                    event.preventDefault();
                    last.focus();
                } else if (!event.shiftKey && document.activeElement === last) {
                    event.preventDefault();
                    first.focus();
                }
            }
        });
    }
});
