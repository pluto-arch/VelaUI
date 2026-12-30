// Native popovers stay in the top layer even inside an overflow container.
export function attach(root, kind) {
    if (!root?.isConnected) return null;
    const panel = root.querySelector(':scope > [popover]');
    const trigger = root.firstElementChild;
    const lifetime = new AbortController();
    const on = (target, type, fn, options = {}) =>
        target.addEventListener(type, fn, { ...options, signal: lifetime.signal });
    let point;
    const navigation = kind === 'navigation';
    const hint = navigation && panel.dataset.hint === 'True';
    const picker = kind === 'picker';
    const limit = picker ? 480 : 320;
    if (kind === 'context') {
        kind = 'menu';
        function show(event, atPointer) {
            if (trigger.disabled) return;
            event.preventDefault();
            point = atPointer ? {left:event.clientX, top:event.clientY, bottom:event.clientY, right:event.clientX} : null;
            trigger.focus({preventScroll:true});
            if (!visible()) panel.showPopover();
            place();
        }
        on(trigger, 'contextmenu', event => show(event, !!(event.clientX || event.clientY)));
        on(trigger, 'keydown', event => {
            if (event.key === 'ContextMenu' || (event.key === 'F10' && event.shiftKey)) show(event, false);
        });
        on(trigger, 'click', () => { point = null; });
    }
    const visible = () => panel.matches(':popover-open');
    function close(restore = true) {
        if (visible()) panel.hidePopover();
        if (restore && trigger.isConnected && kind !== 'tooltip') trigger.focus({preventScroll: true});
    }
    function place() {
        if (!visible()) return;
        const a = point ?? trigger.getBoundingClientRect();
        if (!trigger.getClientRects().length || a.bottom < 0 || a.top > innerHeight ||
            a.right < 0 || a.left > innerWidth) {
            close(false);
            return;
        }
        const gap = 7, margin = 10;
        if (navigation && root.dataset.side === 'True') {
            panel.style.maxHeight = Math.max(0, innerHeight - margin * 2) + 'px';
            const w = panel.offsetWidth;
            const right = innerWidth - a.right;
            const rtl = getComputedStyle(root).direction === 'rtl';
            const left = rtl ? a.left >= w + gap + margin || a.left > right :
                right < w + gap + margin && a.left > right;
            const x = left ? a.left - w - gap : a.right + gap;
            const y = hint ? a.top + (a.height - panel.offsetHeight) / 2 : a.top;
            panel.style.left = Math.max(margin, Math.min(x, innerWidth - w - margin)) + 'px';
            panel.style.top = Math.max(margin, Math.min(y, innerHeight - panel.offsetHeight - margin)) + 'px';
            return;
        }
        const above = a.top - margin - gap;
        const below = window.innerHeight - a.bottom - margin - gap;
        if (kind === 'combo' || kind === 'tree-select') panel.style.width = a.width + 'px';
        const desired = Math.min(panel.scrollHeight + 2, limit);
        const up = panel.dataset.placement === 'Top'
            ? above >= desired || above > below : below < desired && above > below;
        panel.style.maxHeight = Math.max(0, Math.min(up ? above : below, limit)) + 'px';
        const width = panel.offsetWidth;
        const left = kind === 'tooltip' ? a.left + (a.width - width) / 2 :
            getComputedStyle(root).direction === 'rtl' ? a.right - width : a.left;
        panel.style.left = Math.max(margin, Math.min(left, innerWidth - width - margin)) + 'px';
        panel.style.top = (up ? a.top - gap - panel.offsetHeight : a.bottom + gap) + 'px';
    }

    let tracking;
    function stopTracking() {
        tracking?.abort();
        tracking = null;
    }
    function track() {
        stopTracking();
        if (!hint && kind !== 'tooltip') trigger.setAttribute('aria-expanded', String(visible()));
        if (!visible()) return;
        tracking = new AbortController();
        const { signal } = tracking;
        const observer = new ResizeObserver(place);
        observer.observe(trigger);
        observer.observe(panel);
        signal.addEventListener('abort', () => observer.disconnect());
        window.addEventListener('resize', place, {signal});
        document.addEventListener('scroll', place, {signal, capture:true, passive:true});
        place();
    }
    on(panel, 'toggle', track);
    lifetime.signal.addEventListener('abort', stopTracking);
    let focusPicker;
    if (navigation) {
        let timer, hovered = false;
        const cancel = () => clearTimeout(timer);
        function show() {
            cancel();
            if (!root.isConnected) return;
            if (!visible()) panel.showPopover();
            place();
        }
        function dismiss() { cancel(); close(false); }
        on(root, 'pointerenter', e => {
            if (e.pointerType !== 'mouse') return;
            cancel();
            if (!visible()) timer = setTimeout(() => {
                hovered = true;
                show();
            }, 90);
        });
        on(root, 'pointerleave', () => {
            cancel();
            // Allow crossing the gap between the rail and its top-layer panel.
            timer = setTimeout(() => { if (!panel.matches(':focus-within')) dismiss(); }, 200);
        });
        on(panel, 'pointerenter', cancel);
        on(panel, 'toggle', () => { if (!visible()) hovered = false; });
        on(root, 'focusout', e => {
            if (e.relatedTarget && !root.contains(e.relatedTarget)) dismiss();
        });
        on(root, 'click', e => {
            if (e.target.closest('a,button[aria-current],button:not([aria-expanded])')) dismiss();
        });
        if (hint) on(trigger, 'focus', show);
        else {
            const entries = () => [...panel.querySelectorAll('a[href],button:enabled')];
            on(trigger, 'click', e => {
                // Position synchronously, before the async native toggle event and first paint.
                e.preventDefault();
                if (visible() && e.detail && !hovered) dismiss();
                else {
                    show();
                    if (!e.detail) entries()[0]?.focus();
                }
                hovered = false;
            });
            on(root, 'keydown', e => {
                if (e.key === 'Escape' && visible()) {
                    e.preventDefault();
                    close();
                    return;
                }
                if (!['ArrowDown','ArrowUp','Home','End'].includes(e.key)) return;
                e.preventDefault();
                show();
                const all = entries(), index = all.indexOf(e.target);
                const next = e.key === 'Home' ? 0 : e.key === 'End' ? -1 :
                    e.key === 'ArrowDown' ? (index + 1) % all.length : index <= 0 ? -1 : index - 1;
                all.at(next)?.focus();
            });
        }
        lifetime.signal.addEventListener('abort', cancel);
    } else if (kind === 'tree-select') {
        focusPicker = () => {
            // The native toggle and Blazor's first tree render may arrive in either order.
            if (!visible() || !panel.firstElementChild) return;
            place();
            // Don't return to search if a delayed toggle arrives after keyboard navigation.
            if (panel !== document.activeElement && panel.contains(document.activeElement)) return;
            const item = panel.querySelector('[role=treeitem][tabindex="0"]');
            const search = panel.querySelector('input[type=search]');
            (search ?? item ?? panel).focus({preventScroll:true});
            item?.scrollIntoView({block:'nearest', inline:'nearest'});
        };
        on(panel, 'toggle', focusPicker);
        on(trigger, 'keydown', event => {
            if (event.key !== 'ArrowDown' || trigger.disabled || event.isComposing) return;
            event.preventDefault();
            if (visible()) focusPicker();
            else trigger.click();
        });
        on(root, 'keydown', event => {
            if (event.isComposing || !visible()) return;
            // Blazor can return focus to the trigger before Enter's native click would reopen it.
            if (event.key === 'Enter' && event.target.matches('[role=treeitem]') &&
                !event.ctrlKey && !event.altKey && !event.metaKey) {
                event.preventDefault();
                return;
            }
            if (event.target.matches('input[type=search]') &&
                ['ArrowDown', 'ArrowUp', 'Enter'].includes(event.key)) {
                event.preventDefault();
                const items = panel.querySelectorAll('[role=treeitem]:not([aria-disabled=true])');
                const match = panel.querySelector('[data-match=true]:not([aria-disabled=true])');
                const first = panel.querySelector('[role=treeitem][aria-selected]:not([aria-disabled=true])');
                if (event.key === 'Enter') {
                    if (event.target.value.trim()) match?.click();
                } else {
                    const target = event.key === 'ArrowUp' ? items[items.length - 1] : match ?? first ?? items[0];
                    target?.focus();
                }
                return;
            }
            if (event.key !== 'Escape') return;
            event.preventDefault();
            event.stopPropagation();
            close();
        });
        on(root, 'focusout', event => {
            if (event.relatedTarget && !root.contains(event.relatedTarget)) close(false);
        });
    } else if (picker) {
        const button = root.querySelector(':scope > [data-part=open]') ?? trigger;
        let editing = false;
        const current = '[aria-selected=true]:enabled';
        const columns = () => [...panel.querySelectorAll('[role=listbox]')];
        function center(column) {
            const active = column.querySelector(current);
            if (active) column.scrollTop += active.getBoundingClientRect().top - column.getBoundingClientRect().top
                - (column.clientHeight - active.offsetHeight) / 2;
        }
        focusPicker = () => {
            if (!visible()) return;
            place();
            columns().forEach(center);
            if (!editing) panel.querySelector('[tabindex="0"]:enabled')?.focus({preventScroll:true});
        };
        // WASM may finish rendering before the button's default action opens the popover.
        on(panel, 'toggle', focusPicker);
        // A range has a single native popover button. Editable fields also have an icon button.
        if (button !== trigger) {
            on(trigger, 'click', event => {
                if (button.disabled || visible()) return;
                editing = event.pointerType !== 'touch';
                button.click();
            });
            on(button, 'pointerdown', () => editing = false);
        }
        on(trigger, 'keydown', event => {
            if (event.key !== 'ArrowDown' || button.disabled || event.isComposing) return;
            event.preventDefault();
            editing = false;
            if (visible()) focusPicker();
            else button.click();
        });
        on(root, 'keydown', event => {
            if (!visible()) return;
            if (event.key === 'Escape') {
                event.preventDefault();
                event.stopPropagation();
                close();
                return;
            }
            const column = event.target.closest('[role=listbox]');
            if (!column) return;
            const items = [...column.querySelectorAll('button:enabled')];
            const index = items.indexOf(event.target);
            const all = columns();
            let target;
            switch (event.key) {
                case 'ArrowUp': target = items[Math.max(0, index - 1)]; break;
                case 'ArrowDown': target = items[Math.min(items.length - 1, index + 1)]; break;
                case 'Home': target = items[0]; break;
                case 'End': target = items.at(-1); break;
                case 'ArrowLeft':
                case 'ArrowRight':
                    event.preventDefault();
                    all[all.indexOf(column) + (event.key === 'ArrowLeft' ? -1 : 1)]?.querySelector(current)?.focus();
                    return;
                default: return;
            }
            event.preventDefault();
            target?.focus({preventScroll:true});
            target?.click();
        });
        const observer = new MutationObserver(records => {
            if (!visible()) return;
            for (const record of records) {
                if (record.target.matches(current)) center(record.target.parentElement);
            }
        });
        observer.observe(panel, {subtree:true, attributes:true, attributeFilter:['aria-selected']});
        lifetime.signal.addEventListener('abort', () => observer.disconnect());
        on(root, 'focusout', e => {
            if (e.relatedTarget && !root.contains(e.relatedTarget)) close(false);
        });
    } else if (kind === 'tooltip') {
        const original = trigger.getAttribute('aria-describedby');
        trigger.setAttribute('aria-describedby', [original, panel.id].filter(Boolean).join(' '));
        let timer;
        function show(delay) {
            clearTimeout(timer);
            timer = setTimeout(() => {
                if (!root.isConnected || visible()) return;
                panel.showPopover();
                place();
            }, delay);
        }
        function dismiss() {
            clearTimeout(timer);
            close(false);
        }
        on(root, 'pointerenter', () => show(Number(root.dataset.delay)));
        on(root, 'pointerleave', () => {
            clearTimeout(timer);
            if (!trigger.matches(':focus')) timer = setTimeout(dismiss, 140);
        });
        on(panel, 'pointerenter', () => clearTimeout(timer));
        on(root, 'focusin', () => show(0));
        on(root, 'focusout', dismiss);
        on(document, 'keydown', e => { if (e.key === 'Escape') dismiss(); });
        lifetime.signal.addEventListener('abort', () => {
            clearTimeout(timer);
            if (original === null) trigger.removeAttribute('aria-describedby');
            else trigger.setAttribute('aria-describedby', original);
        });
    } else if (kind === 'combo') {
        combobox(root, trigger, panel, on, visible, place, close, lifetime.signal);
    } else {
        // Tab leaves a non-modal panel naturally. Clicking its own trigger must still toggle it.
        on(root, 'focusout', e => {
            if (e.relatedTarget && !root.contains(e.relatedTarget)) close(false);
        });
        let last = false;
        const items = () => [...panel.querySelectorAll(':scope > [role=menuitem]:enabled')];
        on(panel, 'toggle', () => {
            if (!visible()) return;
            if (kind === 'menu') {
                items().at(last ? -1 : 0)?.focus({preventScroll:true});
                last = false;
            } else if (!panel.contains(document.activeElement)) {
                (panel.querySelector('[autofocus]') ?? panel).focus({preventScroll:true});
            }
        });
        if (kind === 'menu') {
            on(trigger, 'keydown', e => {
                if (!['ArrowUp','ArrowDown'].includes(e.key)) return;
                e.preventDefault();
                last = e.key === 'ArrowUp';
                if (visible()) items().at(last ? -1 : 0)?.focus();
                else trigger.click();
            });
            on(panel, 'keydown', e => {
                const options = items(), n = options.length;
                if (!n) return;
                if (e.key === 'Tab') { close(); return; }
                if (!['ArrowUp','ArrowDown','Home','End'].includes(e.key)) return;
                e.preventDefault();
                const step = e.key === 'ArrowDown' ? 1 : -1;
                const next = (options.indexOf(document.activeElement) + step + n) % n;
                options[e.key === 'Home' ? 0 : e.key === 'End' ? n - 1 : next].focus();
            });
            on(panel, 'click', e => { if (e.target.closest('[role=menuitem]:enabled')) close(); });
        }
    }
    if (visible()) track();
    return { focus: focusPicker, close: () => close(!navigation), dispose() { lifetime.abort(); close(false); } };
}

function combobox(root, input, panel, on, visible, place, close, signal) {
    // Filtering and roving stay local, even on a high-latency Blazor Server circuit.
    const empty = panel.querySelector('[data-part=empty]');
    const options = () => [...panel.querySelectorAll(':scope > [role=option]:not([data-part])')];
    const enabled = () => options().filter(o => !o.hidden && o.ariaDisabled !== 'true');
    let active;
    let term = '';
    function highlight(option) {
        active?.removeAttribute('data-active');
        active = option;
        if (!active) {
            input.removeAttribute('aria-activedescendant');
            return;
        }
        active.dataset.active = '';
        input.setAttribute('aria-activedescendant', active.id);
        active.scrollIntoView({block:'nearest'});
    }
    function search(text) {
        if (input.disabled || input.readOnly) return;
        term = text.trim().toLocaleLowerCase();
        const all = options();
        for (const option of all) option.hidden = !option.textContent.toLocaleLowerCase().includes(term);
        empty.hidden = all.some(o => !o.hidden);
        if (!visible()) panel.showPopover();
        input.ariaExpanded = 'true';
        place();
        const results = enabled();
        highlight((!term && results.find(o => o.ariaSelected === 'true')) || results[0]);
    }
    function reset() {
        highlight(null);
        input.value = root.dataset.selected ?? '';
        input.ariaExpanded = 'false';
        term = '';
    }
    on(input, 'focus', () => input.select());
    on(input, 'click', () => {
        if (!visible()) { search(''); input.select(); }
    });
    on(input, 'input', () => search(input.value));
    on(input, 'blur', () => { close(false); reset(); });
    on(panel, 'toggle', () => { if (!visible()) reset(); });
    on(panel, 'mousedown', e => e.preventDefault());
    on(panel, 'click', e => {
        if (e.target.matches('[role=option][aria-disabled=false]')) close(false);
    });
    on(input, 'keydown', e => {
        if (e.isComposing || e.ctrlKey || e.metaKey) return;
        if (e.key === 'Enter' && visible()) {
            e.preventDefault();
            active?.click();
            return;
        }
        if (e.key === 'Escape' && visible()) {
            e.preventDefault();
            close(false);
            reset();
            return;
        }
        if (!['ArrowUp','ArrowDown'].includes(e.key)) return;
        e.preventDefault();
        if (!visible()) {
            search('');
            if (e.key === 'ArrowUp') highlight(enabled().at(-1));
            return;
        }
        const results = enabled();
        if (!results.length) return;
        const step = e.key === 'ArrowDown' ? 1 : -1;
        highlight(results[(results.indexOf(active) + step + results.length) % results.length]);
    });
    const observer = new MutationObserver(() => {
        if (input.disabled) close(false);
        if (visible()) search(term);
        else reset();
    });
    observer.observe(root, {attributes:true,attributeFilter:['data-selected']});
    observer.observe(input, {attributes:true,attributeFilter:['disabled']});
    observer.observe(panel, {childList:true,subtree:true,characterData:true,attributes:true,attributeFilter:['aria-disabled','aria-selected']});
    signal.addEventListener('abort', () => observer.disconnect());
}
