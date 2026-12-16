/*
 * GBG Employee Task Management System — Global Shell & UI Helpers
 */
(function (window, document) {
    'use strict';

    const THEME_KEY = 'theme';

    function updateThemeToggleUI(isDark) {
        const icon = document.getElementById('darkModeIcon');
        const label = document.getElementById('darkModeLabel');
        const toggleBtn = document.getElementById('darkModeToggle');

        if (icon) {
            icon.className = isDark ? 'bi bi-sun' : 'bi bi-moon';
        }
        if (label) {
            label.textContent = isDark ? 'Light Mode' : 'Dark Mode';
        }
        if (toggleBtn) {
            toggleBtn.setAttribute('aria-pressed', isDark ? 'true' : 'false');
        }
    }

    function applyTheme(theme) {
        const isDark = theme === 'dark';
        document.documentElement.classList.add('theme-switching');
        document.documentElement.classList.toggle('dark-mode', isDark);
        document.documentElement.setAttribute('data-bs-theme', isDark ? 'dark' : 'light');
        document.body.classList.toggle('dark-mode', isDark);
        updateThemeToggleUI(isDark);
        // Force synchronous reflow so all elements paint the new theme atomically without transition desync
        void document.documentElement.offsetHeight;
        document.documentElement.classList.remove('theme-switching');
    }

    function initThemeToggle() {
        let savedTheme = 'light';
        try {
            savedTheme = localStorage.getItem(THEME_KEY) === 'dark' ? 'dark' : 'light';
        } catch (e) {
            savedTheme = 'light';
        }

        applyTheme(savedTheme);

        const toggleBtn = document.getElementById('darkModeToggle');
        if (toggleBtn) {
            toggleBtn.addEventListener('click', function () {
                const nextTheme = document.body.classList.contains('dark-mode') ? 'light' : 'dark';
                applyTheme(nextTheme);
                try {
                    localStorage.setItem(THEME_KEY, nextTheme);
                } catch (e) { }
            });
        }
    }

    function initSidebarDrawer() {
        const shell = document.getElementById('appShell');
        const toggleBtn = document.getElementById('sidebarToggleBtn');
        const closeBtn = document.getElementById('sidebarCloseBtn');
        const backdrop = document.getElementById('sidebarBackdrop');

        if (!shell) return;

        function setDrawerState(open) {
            shell.classList.toggle('sidebar-open', open);
            if (toggleBtn) {
                toggleBtn.setAttribute('aria-expanded', open ? 'true' : 'false');
            }
        }

        if (toggleBtn) {
            toggleBtn.addEventListener('click', function () {
                setDrawerState(!shell.classList.contains('sidebar-open'));
            });
        }

        if (closeBtn) {
            closeBtn.addEventListener('click', function () {
                setDrawerState(false);
            });
        }

        if (backdrop) {
            backdrop.addEventListener('click', function () {
                setDrawerState(false);
            });
        }

        document.addEventListener('keydown', function (e) {
            if (e.key === 'Escape' && shell.classList.contains('sidebar-open')) {
                setDrawerState(false);
            }
        });

        const sidebarLinks = shell.querySelectorAll('.sidebar-link');
        sidebarLinks.forEach(function (link) {
            link.addEventListener('click', function () {
                if (window.innerWidth < 992) {
                    setDrawerState(false);
                }
            });
        });
    }

    function showConfirm(options) {
        const opts = Object.assign({
            title: 'Confirm Action',
            message: 'Are you sure you want to proceed?',
            confirmText: 'Confirm',
            onConfirm: null
        }, options || {});

        const modalEl = document.getElementById('gbgConfirmModal');
        if (!modalEl || typeof bootstrap === 'undefined') {
            if (window.confirm(opts.message) && typeof opts.onConfirm === 'function') {
                opts.onConfirm();
            }
            return;
        }

        const titleEl = document.getElementById('gbgConfirmModalTitle');
        const messageEl = document.getElementById('gbgConfirmModalMessage');
        const okBtn = document.getElementById('gbgConfirmOkBtn');

        if (titleEl) titleEl.textContent = opts.title;
        if (messageEl) messageEl.textContent = opts.message;
        if (okBtn) okBtn.textContent = opts.confirmText;

        const modalInstance = bootstrap.Modal.getOrCreateInstance(modalEl);

        if (okBtn) {
            const freshBtn = okBtn.cloneNode(true);
            okBtn.parentNode.replaceChild(freshBtn, okBtn);
            freshBtn.addEventListener('click', function () {
                modalInstance.hide();
                if (typeof opts.onConfirm === 'function') {
                    opts.onConfirm();
                }
            });
        }

        modalInstance.show();
    }

    function initDeclarativeConfirm() {
        document.addEventListener('click', function (e) {
            const trigger = e.target.closest('[data-confirm]');
            if (!trigger) return;

            e.preventDefault();
            const message = trigger.getAttribute('data-confirm') || 'Are you sure you want to proceed?';
            const title = trigger.getAttribute('data-confirm-title') || 'Confirm Action';
            const confirmText = trigger.getAttribute('data-confirm-btn') || 'Confirm';

            showConfirm({
                title: title,
                message: message,
                confirmText: confirmText,
                onConfirm: function () {
                    const form = trigger.closest('form');
                    if (form) {
                        form.submit();
                    } else if (trigger.tagName === 'A' && trigger.href) {
                        window.location.href = trigger.href;
                    }
                }
            });
        });
    }

    function notify(message, type) {
        const container = document.getElementById('gbgToastContainer');
        if (!container || typeof bootstrap === 'undefined') return;

        const variant = type || 'info';
        const iconMap = {
            success: 'bi-check-circle-fill text-success',
            danger: 'bi-exclamation-triangle-fill text-danger',
            warning: 'bi-exclamation-circle-fill text-warning',
            info: 'bi-info-circle-fill text-danger'
        };

        const toastEl = document.createElement('div');
        toastEl.className = 'toast gbg-toast align-items-center';
        toastEl.setAttribute('role', 'alert');
        toastEl.setAttribute('aria-live', 'assertive');
        toastEl.setAttribute('aria-atomic', 'true');

        const bodyWrap = document.createElement('div');
        bodyWrap.className = 'd-flex align-items-center';

        const body = document.createElement('div');
        body.className = 'toast-body d-flex align-items-center gap-2';

        const icon = document.createElement('i');
        icon.className = 'bi ' + (iconMap[variant] || iconMap.info);

        const textSpan = document.createElement('span');
        textSpan.textContent = message;

        const closeBtn = document.createElement('button');
        closeBtn.type = 'button';
        closeBtn.className = 'btn-close me-2 m-auto';
        closeBtn.setAttribute('data-bs-dismiss', 'toast');
        closeBtn.setAttribute('aria-label', 'Close');

        body.appendChild(icon);
        body.appendChild(textSpan);
        bodyWrap.appendChild(body);
        bodyWrap.appendChild(closeBtn);
        toastEl.appendChild(bodyWrap);

        container.appendChild(toastEl);
        const toast = new bootstrap.Toast(toastEl, { delay: 4000 });
        toastEl.addEventListener('hidden.bs.toast', function () {
            toastEl.remove();
        });
        toast.show();
    }

    function initSidebarCollapse() {
        const SIDEBAR_KEY = 'sidebarCollapsed';
        const btn = document.getElementById('sidebarCollapseBtn');

        function applyCollapse(collapsed) {
            document.documentElement.classList.toggle('sidebar-collapsed', collapsed);
            if (btn) {
                btn.setAttribute('aria-expanded', collapsed ? 'false' : 'true');
                btn.setAttribute('title', collapsed ? 'Expand sidebar' : 'Collapse sidebar');
            }
        }

        let initial = false;
        try {
            initial = localStorage.getItem(SIDEBAR_KEY) === 'true';
        } catch (e) { }
        applyCollapse(initial);

        if (btn) {
            btn.addEventListener('click', function () {
                const next = !document.documentElement.classList.contains('sidebar-collapsed');
                applyCollapse(next);
                try {
                    localStorage.setItem(SIDEBAR_KEY, next ? 'true' : 'false');
                } catch (e) { }
            });
        }
    }

    window.GBG = {
        confirm: showConfirm,
        notify: notify,
        applyTheme: applyTheme
    };

    document.addEventListener('DOMContentLoaded', function () {
        initThemeToggle();
        initSidebarDrawer();
        initSidebarCollapse();
        initDeclarativeConfirm();
    });
})(window, document);
