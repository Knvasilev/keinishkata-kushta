document.addEventListener('submit', event => {
    const confirmation = event.target.dataset?.adminConfirm;
    if (confirmation && !window.confirm(confirmation)) {
        event.preventDefault();
    }
});
