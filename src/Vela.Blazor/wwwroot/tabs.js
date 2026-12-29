// The listener belongs to the list node. No global listener or .NET reference survives its removal.
export function attach(list) {
    if (!list?.isConnected) return;
    const navigate = event => {
        if (event.altKey || event.metaKey || event.ctrlKey) return;
        const key = event.key;
        if (!['ArrowLeft', 'ArrowRight', 'Home', 'End'].includes(key)) return;
        const tabs = [...list.querySelectorAll(':scope > [role=tab]:enabled')];
        const index = tabs.indexOf(event.target);
        if (index < 0) return;
        event.preventDefault();
        const right = getComputedStyle(list).direction === 'rtl' ? -1 : 1;
        const step = key === 'ArrowRight' ? right : -right;
        const target = key === 'Home' ? tabs[0] : key === 'End' ? tabs.at(-1)
            : tabs[(index + step + tabs.length) % tabs.length];
        target.focus();
        target.click();
    };
    list.addEventListener('keydown', navigate);
    return {dispose: () => list.removeEventListener('keydown', navigate)};
}
