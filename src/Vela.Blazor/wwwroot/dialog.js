export function sync(dialog, open) {
    if (!dialog?.isConnected) return;
    if (open && !dialog.open) {
        // ESC and the close button share Blazor's controlled state and busy guard.
        dialog.oncancel = event => {
            event.preventDefault();
            dialog.querySelector('[data-part="close"]').click();
        };
        dialog.showModal();
    } else if (!open && dialog.open) {
        dialog.close();
    }
}
