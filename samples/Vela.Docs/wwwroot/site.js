window.velaDemo = {
  theme(mode) {
    document.documentElement.dataset.velaTheme = mode;
    try { localStorage.setItem('vela-demo-theme', mode); } catch {}
  },
  mode: () => document.documentElement.dataset.velaTheme,
  current() {
    return getComputedStyle(document.documentElement).colorScheme === 'dark' ||
      (document.documentElement.dataset.velaTheme === 'system' && matchMedia('(prefers-color-scheme: dark)').matches);
  },
  revealActive() {
    const current = document.querySelector('.directory [aria-current="page"]');
    if (!current) return;
    const list = current.parentElement;
    if (current.offsetTop + current.offsetHeight > list.clientHeight)
      list.scrollTop = current.offsetTop - list.clientHeight / 2;
  },
  copy: text => navigator.clipboard.writeText(text)
};
try {
  const theme = localStorage.getItem('vela-demo-theme');
  if (['light', 'dark'].includes(theme)) velaDemo.theme(theme);
} catch {}
document.addEventListener('keydown', event => {
  if (!event.isComposing && (event.metaKey || event.ctrlKey) && event.key.toLowerCase() === 'k' && !document.querySelector('dialog[open]')) {
    event.preventDefault();
    document.getElementById('find')?.click();
  }
});
velaDemo.style = (options, css) => {
  try { sessionStorage.setItem('vela-demo-settings', JSON.stringify(options)); } catch {}
  let theme = document.getElementById('doc-theme');
  if (!theme) {
    theme = document.createElement('style');
    theme.id = 'doc-theme';
    theme.setAttribute('data-permanent', '');
    document.head.append(theme);
  }
  theme.textContent = css;
};

velaDemo.settings = () => {
  try {
    const saved = JSON.parse(sessionStorage.getItem('vela-demo-settings'));
    if (!saved || typeof saved.light !== 'string' || !Number.isInteger(saved.radius)) return null;
    const result = {light:saved.light,radius:saved.radius};
    for (const key of ['height','space','font','focus'])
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
