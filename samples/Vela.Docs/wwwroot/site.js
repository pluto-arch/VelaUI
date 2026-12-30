window.velaDemo = {
  theme(mode) {
    document.documentElement.dataset.velaTheme = mode;
    try { localStorage.setItem('vela-demo-theme', mode); } catch {}
    return velaDemo.current();
  },
  mode: () => document.documentElement.dataset.velaTheme,
  preferences: () => ({ mode: velaDemo.mode(), dark: velaDemo.current(), theme: velaDemo.settings() }),
  current() {
    return getComputedStyle(document.documentElement).colorScheme === 'dark' ||
      (document.documentElement.dataset.velaTheme === 'system' && matchMedia('(prefers-color-scheme: dark)').matches);
  },
  revealActive() {
    const current = document.querySelector('.directory [aria-current="page"]');
    if (!current) return;
    const list = current.parentElement;
    if (current.offsetTop < list.scrollTop || current.offsetTop + current.offsetHeight > list.scrollTop + list.clientHeight)
      list.scrollTop = current.offsetTop - list.clientHeight / 2;
  },
  async copy(text) {
    if (navigator.clipboard) return navigator.clipboard.writeText(text);
    // HTTP on a LAN address may not expose the async clipboard API.
    const previous = document.activeElement;
    const field = document.createElement('textarea');
    field.readOnly = true;
    field.value = text;
    field.style.cssText = 'position:fixed;inset:0 auto auto 0;opacity:0';
    (previous?.closest('dialog[open]') ?? document.body).append(field);
    try {
      field.select();
      if (!document.execCommand('copy')) throw new Error('Clipboard unavailable');
    } finally {
      field.remove();
      previous?.focus({preventScroll:true});
    }
  }
};
try {
  const theme = localStorage.getItem('vela-demo-theme');
  if (['light', 'dark'].includes(theme)) velaDemo.theme(theme);
} catch {}

// Show the target while Blazor is waiting for the server. Only the router sets aria-current.
let finishNavigation;
document.addEventListener('click', event => {
  const link = event.target.closest?.('.bar nav a, .directory nav a');
  if (!link || event.button !== 0 || event.metaKey || event.ctrlKey || event.shiftKey || event.altKey) return;
  finishNavigation?.();
  if (link.matches('[aria-current]')) return;
  link.dataset.pending = '';
  const observer = new MutationObserver(() => {
    if (!link.isConnected || link.matches('[aria-current]')) finish();
  });
  const timeout = setTimeout(finish, 10000);
  function finish() {
    observer.disconnect();
    clearTimeout(timeout);
    delete link.dataset.pending;
    finishNavigation = null;
  }
  finishNavigation = finish;
  observer.observe(document.body, { childList:true, attributes:true, attributeFilter:['aria-current'], subtree:true });
}, true);
// Clear the tab's overrides before an immediate navigation can tear down the server circuit.
document.addEventListener('click', event => {
  if (event.target.closest?.('button[data-docs-toggle]')) {
    velaDemo.theme(velaDemo.current() ? 'light' : 'dark');
    return;
  }
  if (!event.target.closest?.('button[data-vela-reset]')) return;
  try { sessionStorage.removeItem('vela-demo-settings'); } catch {}
  document.getElementById('doc-theme')?.remove();
  velaDemo.theme('system');
}, true);
document.addEventListener('keydown', event => {
  if (!event.isComposing && (event.metaKey || event.ctrlKey) && event.key.toLowerCase() === 'k' && !document.querySelector('dialog[open]')) {
    event.preventDefault();
    document.getElementById('find')?.click();
  }
});
velaDemo.style = (options, css, mode) => {
  try { sessionStorage.setItem('vela-demo-settings', JSON.stringify(options)); } catch {}
  let theme = document.getElementById('doc-theme');
  if (!theme) {
    theme = document.createElement('style');
    theme.id = 'doc-theme';
    theme.setAttribute('data-permanent', '');
    document.head.append(theme);
  }
  theme.textContent = css;
  return mode ? velaDemo.theme(mode) : velaDemo.current();
};

velaDemo.settings = () => {
  try {
    const saved = JSON.parse(sessionStorage.getItem('vela-demo-settings'));
    if (!saved || typeof saved.light !== 'string' || !Number.isInteger(saved.radius)) return null;
    const result = {light:saved.light,radius:saved.radius};
    for (const key of ['height','space','font','focus','speed','typeface','buttonRadius','inputRadius','panelRadius'])
      if (Number.isInteger(saved[key]) && Math.abs(saved[key]) < 1000) result[key] = saved[key];
    if (typeof saved.dark === 'string') result.dark = saved.dark;
    result.accentButton = saved.accentButton === true;
    return result;
  } catch { return null; }
};

document.addEventListener('keydown', event => {
  if (event.isComposing || event.keyCode === 229 || event.altKey || event.ctrlKey || event.metaKey) return;
  const dialog = event.target.closest('.doc-search[open]');
  if (!dialog || !event.target.matches('input,.results a')) return;
  const links = [...dialog.querySelectorAll('.results a')];
  if (event.key === 'Enter' && event.target.matches('input')) {
    event.preventDefault();
    links[0]?.click();
  } else if (event.key === 'ArrowDown' || event.key === 'ArrowUp') {
    event.preventDefault();
    const next = links.indexOf(event.target) + (event.key === 'ArrowDown' ? 1 : -1);
    (links[next === -2 ? links.length - 1 : next] || dialog.querySelector('input')).focus();
  }
});

// A full request applies the same culture to prerendering and the new server circuit.
// Reload in place so component, example and fragment links survive the switch.
document.addEventListener('click', event => {
  const language = event.target.closest?.('[data-docs-language]')?.dataset.docsLanguage;
  if (language !== 'zh-CN' && language !== 'en-US') return;
  const path = new URL(document.baseURI).pathname;
  document.cookie = `vela-docs-language=c=${language}|uic=${language}; Path=${path}; Max-Age=31536000; SameSite=Lax`;
  location.reload();
});
