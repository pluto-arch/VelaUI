// Only mounted indicators listen for navigation. No history patch or click interception.
function register(blazor) {
    const tag = 'vela-navigation-progress';
    if (customElements.get(tag)) return;

    customElements.define(tag, class extends HTMLElement {
        static observedAttributes = ['data-route', 'data-busy'];

        connectedCallback() {
            this.listeners = new AbortController();
            const options = {signal: this.listeners.signal};
            blazor?.addEventListener('enhancednavigationstart', this.startEnhanced);
            blazor?.addEventListener('enhancednavigationend', this.endEnhanced);
            blazor?.addEventListener('enhancedload', this.restore);
            if (window.navigation) {
                // Includes NavigateTo, replaceState and history traversal, after a navigation guard accepts.
                window.navigation.addEventListener('currententrychange', this.trackRoute, options);
                window.navigation.addEventListener('navigate', this.trackReload, options);
            } else {
                // Older browsers: check the committed location after Blazor dispatches a click.
                document.addEventListener('click', this.checkLink, {...options, capture:true});
                window.addEventListener('popstate', this.trackRoute, options);
            }
            window.addEventListener('pagehide', this.reset, options);
            window.addEventListener('pageshow', this.update, options);
            this.update();
        }

        disconnectedCallback() {
            this.listeners.abort();
            blazor?.removeEventListener('enhancednavigationstart', this.startEnhanced);
            blazor?.removeEventListener('enhancednavigationend', this.endEnhanced);
            blazor?.removeEventListener('enhancedload', this.restore);
            this.reset();
        }

        attributeChangedCallback(name) {
            if (!this.listeners || !this.isConnected) return;
            if (name === 'data-route') this.trackRoute();
            else this.update();
        }

        checkLink = event => {
            if (event.button || event.ctrlKey || event.metaKey || event.altKey || event.shiftKey) return;
            const link = event.target.closest?.('a[href]');
            if (!link || link.hasAttribute('download') || (link.target && link.target !== '_self')) return;
            clearTimeout(this.check);
            this.check = setTimeout(this.trackRoute, 0);
        };

        trackReload = event => {
            if (!event.destination.url || event.destination.sameDocument || event.downloadRequest != null) return;
            const destination = new URL(event.destination.url);
            if (destination.origin !== location.origin || !destination.href.startsWith(document.baseURI)) return;
            this.waitForRoute(true);
            event.signal.addEventListener('abort', () => this.waitForRoute(false),
                {once:true, signal:this.listeners.signal});
        };

        trackRoute = () => {
            // Compare the latest address, not just the first render received after a rapid second click.
            if (!this.dataset.route || this.enhanced) return;
            this.waitForRoute(location.pathname + location.search !== this.dataset.route);
        };

        startEnhanced = () => {
            this.enhanced = true;
            this.waitForRoute(true);
        };

        endEnhanced = () => {
            this.enhanced = false;
            this.waitForRoute(false);
        };

        waitForRoute(pending) {
            clearTimeout(this.timeout);
            this.pending = pending;
            // Recover from a broken circuit or a failed navigation without ending manual operations.
            if (pending) this.timeout = setTimeout(this.endEnhanced, 30000);
            this.update();
        }

        update = () => {
            const busy = this.pending || this.hasAttribute('data-busy');
            if (busy === this.busy) return;
            this.busy = busy;
            clearTimeout(this.timer);
            if (busy) {
                if (this.phase === 'running') return;
                this.setPhase(null);
                this.timer = setTimeout(() => {
                    this.started = performance.now();
                    this.setPhase('running');
                }, Number(this.dataset.delay));
            } else if (this.phase === 'running') {
                const remaining = Number(this.dataset.minimum) - (performance.now() - this.started);
                this.timer = setTimeout(() => {
                    this.setPhase('finishing');
                    this.timer = setTimeout(() => this.setPhase(null), 320);
                }, Math.max(0, remaining));
            }
        };

        setPhase(phase) {
            this.phase = phase;
            this.restore();
        }

        // Streaming SSR can patch attributes before the final enhancednavigationend.
        restore = () => {
            if (this.phase) this.dataset.state = this.phase;
            else delete this.dataset.state;
        };

        reset = () => {
            clearTimeout(this.check);
            clearTimeout(this.timer);
            clearTimeout(this.timeout);
            this.enhanced = this.pending = this.busy = false;
            this.setPhase(null);
        };
    });
}

export function afterWebStarted(blazor) { register(blazor); }
export function afterStarted() { register(); }
