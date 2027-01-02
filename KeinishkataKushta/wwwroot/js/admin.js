document.addEventListener('submit', event => {
    const confirmation = event.target.dataset?.adminConfirm;
    if (confirmation && !window.confirm(confirmation)) {
        event.preventDefault();
    }
});

// Keep navigation visible until Bootstrap is available; without JS the links stay usable.
const adminMenuToggle = document.querySelector('[data-admin-menu-toggle]');
const adminNavigation = document.getElementById('admin-navigation');
if (adminMenuToggle && adminNavigation && window.bootstrap?.Collapse) {
    adminNavigation.classList.add('collapse');
    adminMenuToggle.hidden = false;
    const wide = window.matchMedia('(min-width: 1200px)');
    // A browser can blur a focused link as CSS hides it before the media-query
    // callback runs. Remember focus within the header, but do not steal focus
    // after a deliberate interaction elsewhere in the page.
    let lastHeaderFocus = null;
    document.addEventListener('focusin', event => {
        if (event.target !== document.body) {
            lastHeaderFocus = event.target === adminMenuToggle || adminNavigation.contains(event.target) ? event.target : null;
        }
    });
    document.addEventListener('pointerdown', event => {
        if (!adminMenuToggle.contains(event.target) && !adminNavigation.contains(event.target)) lastHeaderFocus = null;
    });
    wide.addEventListener('change', event => {
        const focused = document.activeElement === document.body ? lastHeaderFocus : document.activeElement;
        if (!event.matches && !adminNavigation.classList.contains('show') &&
            adminNavigation.contains(focused)) {
            adminMenuToggle.focus();
        }
        if (event.matches && focused === adminMenuToggle) {
            adminNavigation.querySelector('.nav-link')?.focus();
        }
    });
    adminNavigation.addEventListener('hide.bs.collapse', () => {
        if (!wide.matches && adminNavigation.contains(document.activeElement)) {
            adminMenuToggle.focus();
        }
    });
}
