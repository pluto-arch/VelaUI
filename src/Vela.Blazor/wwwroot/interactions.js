// Local keyboard, pointer and scroll behavior. Each attachment owns its event listeners.
export function attach(root, kind) {
    if (!root?.isConnected) return null;
    const lifetime = new AbortController();
    const on = (target, name, handler) => target.addEventListener(name, handler, {signal:lifetime.signal});
    const dispose = () => lifetime.abort();
    if (kind === 'prompt') {
        on(root.querySelector(':scope > textarea'), 'keydown', event => {
            // Keep composition and normal typing local. Blazor handles only the two shortcuts.
            if (event.isComposing || event.keyCode === 229 || event.shiftKey || event.ctrlKey ||
                event.altKey || event.metaKey || !['Enter','Escape'].includes(event.key)) {
                event.stopPropagation();
                return;
            }
            if (event.key === 'Enter' || root.dataset.busy === 'True') event.preventDefault();
        });
    }
    if (kind === 'resize') split(root, on);
    if (kind === 'transcript') follow(root, on, lifetime.signal);
    if (kind === 'menubar') toolbar(root, on);
    if (kind === 'calendar' || kind === 'command' || kind === 'tree') {
        on(root, 'keydown', event => {
            if (event.isComposing) {
                // Do not run a command when Enter commits IME composition.
                event.stopPropagation();
                return;
            }
            if (kind === 'tree' && !event.ctrlKey && !event.altKey && !event.metaKey &&
                ['Home','End','ArrowUp','ArrowDown','ArrowRight','ArrowLeft',' '].includes(event.key))
                event.preventDefault();
            if (kind === 'calendar' && event.target.closest('[data-part=days]') && event.key.startsWith('Arrow'))
                event.preventDefault();
            if (kind === 'command' && event.target === root.firstElementChild && ['ArrowDown','ArrowUp','Enter'].includes(event.key))
                event.preventDefault();
        });
        return {focus: () => root.querySelector('[tabindex="0"]')?.focus(), dispose};
    }
    return {dispose};
}

function toolbar(root, on) {
    on(root, 'keydown', event => {
        if (!['ArrowLeft','ArrowRight','Home','End'].includes(event.key)) return;
        const buttons = [...root.querySelectorAll(':scope > .v-dropdown > button:enabled')];
        const i = buttons.indexOf(event.target);
        if (i < 0) return;
        event.preventDefault();
        const dir = getComputedStyle(root).direction === 'rtl' ? -1 : 1;
        const step = event.key === 'ArrowRight' ? dir : -dir;
        buttons[event.key === 'Home' ? 0 : event.key === 'End' ? buttons.length - 1 :
            (i + step + buttons.length) % buttons.length].focus();
    });
}

function split(root, on) {
    const handle = root.children[1], input = root.lastElementChild;
    const vertical = () => root.dataset.vertical === 'True';
    const rtl = () => !vertical() && getComputedStyle(root).direction === 'rtl';
    function position(percent) {
        const value = Math.min(90, Math.max(10, Math.round(percent)));
        root.style.setProperty('--v-split', value + '%');
        handle.setAttribute('aria-valuenow', value);
    }
    function commit() {
        input.value = handle.getAttribute('aria-valuenow');
        input.dispatchEvent(new Event('change', {bubbles:true}));
    }
    on(handle, 'pointerdown', e => {
        if (e.button !== 0 || !e.isPrimary) return;
        handle.focus();
        handle.setPointerCapture(e.pointerId);
    });
    on(handle, 'pointermove', e => {
        if (!handle.hasPointerCapture(e.pointerId)) return;
        const rect = root.getBoundingClientRect();
        const ratio = vertical() ? (e.clientY - rect.top) / rect.height : (e.clientX - rect.left) / rect.width;
        position((rtl() ? 1 - ratio : ratio) * 100);
    });
    on(handle, 'lostpointercapture', commit);
    on(handle, 'keydown', e => {
        const arrows = vertical() ? ['ArrowUp','ArrowDown'] : ['ArrowLeft','ArrowRight'];
        if (![...arrows,'Home','End'].includes(e.key)) return;
        e.preventDefault();
        const delta = (e.key === arrows[0] ? -1 : 1) * (rtl() ? -1 : 1);
        position(e.key === 'Home' ? 10 : e.key === 'End' ? 90 : Number(input.value) + delta);
        commit();
    });
}

function follow(root, on, signal) {
    const viewport = root.firstElementChild, jump = root.lastElementChild;
    let pinned = true;
    function latest() {
        pinned = true;
        jump.hidden = true;
        viewport.scrollTop = viewport.scrollHeight;
    }
    on(viewport, 'scroll', () => {
        pinned = viewport.scrollHeight - viewport.clientHeight - viewport.scrollTop < 16;
        jump.hidden = pinned;
    });
    on(jump, 'click', () => {
        latest();
        viewport.focus({preventScroll:true});
    });
    const observer = new ResizeObserver(() => {
        if (pinned || viewport.scrollHeight <= viewport.clientHeight) latest();
    });
    observer.observe(viewport);
    observer.observe(viewport.firstElementChild);
    signal.addEventListener('abort', () => observer.disconnect());
    latest();
}
