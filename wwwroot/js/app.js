/* PharMarket App JS */
(function () {
    'use strict';

    // Inject column labels so data tables render as mobile card lists
    (function labelTables() {
        document.querySelectorAll('table.data-table').forEach(function (table) {
            var head = table.querySelector('thead');
            if (!head) return;
            var headers = Array.prototype.map.call(head.querySelectorAll('th'), function (th) {
                return (th.textContent || '').trim();
            });
            if (!headers.length) return;
            var labeled = false;
            table.querySelectorAll('tbody tr').forEach(function (row) {
                var cells = row.children;
                if (cells.length === 1) return;
                Array.prototype.forEach.call(cells, function (cell, i) {
                    if (cell.tagName !== 'TD' || cell.hasAttribute('colspan')) return;
                    if (headers[i]) {
                        cell.setAttribute('data-label', headers[i]);
                        labeled = true;
                    }
                });
            });
            if (labeled) table.classList.add('stacked-table');
        });
    })();

    // Auto-dismiss alerts after 5s
    document.querySelectorAll('.alert').forEach(function (a) {
        setTimeout(function () { a.style.opacity = '0'; setTimeout(function () { a.remove(); }, 300); }, 5000);
    });

    // Close sidebar on overlay click (mobile)
    document.addEventListener('click', function (e) {
        var sidebar = document.getElementById('sidebar');
        if (sidebar && sidebar.classList.contains('open') && !sidebar.contains(e.target) && !e.target.closest('.sidebar-toggle')) {
            sidebar.classList.remove('open');
        }
    });

    var overlay = document.getElementById('uiOverlay');
    var modal = document.getElementById('confirmModal');
    var okButton = document.getElementById('confirmOk');
    var cancelButton = document.getElementById('confirmCancel');
    var resolver = null;

    function ask(message, options) {
        options = options || {};
        return new Promise(function (resolve) {
            resolver = resolve;
            document.getElementById('confirmTitle').textContent = options.title || 'Are you sure?';
            document.getElementById('confirmMessage').textContent = message || '';
            var safe = options.danger === false;
            var icon = document.getElementById('confirmIcon');
            icon.className = 'ui-modal-icon' + (safe ? ' info' : '');
            icon.innerHTML = '<i class="fas ' + (safe ? 'fa-circle-question' : 'fa-triangle-exclamation') + '"></i>';
            okButton.className = 'btn ' + (safe ? 'btn-accent' : 'btn-danger');
            okButton.innerHTML = '<i class="fas ' + (safe ? 'fa-check' : 'fa-trash') + '"></i> ' + (options.confirmText || (safe ? 'Continue' : 'Confirm'));
            overlay.classList.add('show');
            modal.classList.add('show');
            okButton.focus();
        });
    }

    function answer(result) {
        overlay.classList.remove('show');
        modal.classList.remove('show');
        if (resolver) {
            var resolve = resolver;
            resolver = null;
            resolve(result);
        }
    }

    okButton.addEventListener('click', function () { answer(true); });
    cancelButton.addEventListener('click', function () { answer(false); });
    overlay.addEventListener('click', function () { answer(false); });
    document.addEventListener('keydown', function (e) {
        if (e.key === 'Escape' && modal.classList.contains('show')) answer(false);
    });

    function toast(message, type) {
        var stack = document.getElementById('toastStack');
        if (!stack) return;
        var el = document.createElement('div');
        el.className = 'ui-toast ' + (type || 'info');
        var icon = document.createElement('i');
        icon.className = 'fas ' + (type === 'success' ? 'fa-circle-check' : type === 'warning' ? 'fa-triangle-exclamation' : 'fa-circle-info');
        var text = document.createElement('span');
        text.textContent = message;
        el.appendChild(icon);
        el.appendChild(text);
        stack.appendChild(el);
        setTimeout(function () {
            el.classList.add('leaving');
            setTimeout(function () { el.remove(); }, 250);
        }, 3500);
    }

    window.PharMarket = { confirm: ask, toast: toast };

    // Confirm delete actions
    document.querySelectorAll('form[data-confirm]').forEach(function (form) {
        form.addEventListener('submit', function (e) {
            if (form.dataset.confirmed === 'true') return;
            e.preventDefault();
            ask(form.dataset.confirm || 'Are you sure?', { title: 'Please confirm', confirmText: 'Yes, continue' }).then(function (ok) {
                if (!ok) return;
                form.dataset.confirmed = 'true';
                if (form.requestSubmit) form.requestSubmit(); else form.submit();
                delete form.dataset.confirmed;
            });
        });
    });

    // Loading on ALL form submissions
    document.querySelectorAll('form').forEach(function (form) {
        form.addEventListener('submit', function (e) {
            var btn = form.querySelector('button[type="submit"]');
            var loadingText = btn && btn.dataset.loading ? btn.dataset.loading : 'Loading...';
            if (btn) btn.disabled = true;
            if (typeof showLoading === 'function') showLoading(loadingText);
        });
    });

    // Loading on ALL buttons and clickable elements with data-loading
    document.addEventListener('click', function (e) {
        var el = e.target.closest('[data-loading]');
        if (el) {
            var text = el.dataset.loading || 'Loading...';
            if (typeof showLoading === 'function') showLoading(text);
        }
    });

    // Keyboard shortcut: ESC closes modals/loading
    document.addEventListener('keydown', function (e) {
        if (e.key === 'Escape') {
            if (typeof hideLoading === 'function') hideLoading();
        }
    });
})();
