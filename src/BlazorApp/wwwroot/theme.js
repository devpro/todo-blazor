// runs in the head and blocks the rendering, so that the page is never painted in the wrong theme first
(() => {
  const storageKey = 'theme';
  const root = document.documentElement;
  const systemDark = matchMedia('(prefers-color-scheme: dark)');

  const readPreference = () => {
    try {
      return localStorage.getItem(storageKey) ?? 'system';
    } catch {
      // falls back to the system theme, because a browser can block the storage
      return 'system';
    }
  };
  let preference = readPreference();

  const apply = () => {
    const isDark = preference === 'dark' || (preference === 'system' && systemDark.matches);
    const theme = isDark ? 'dark' : 'light';
    if (root.dataset.bsTheme !== theme) {
      root.dataset.bsTheme = theme;
    }
  };

  const showPreference = () => {
    document.querySelectorAll('[data-theme-choice]').forEach(button => {
      button.setAttribute('aria-pressed', String(button.dataset.themeChoice === preference));
    });
  };

  apply();
  systemDark.addEventListener('change', apply);
  // restores the attribute that Blazor removes on navigation, because the server does not render it
  new MutationObserver(apply).observe(root, { attributeFilter: ['data-bs-theme'] });

  const closeMenu = () => document.querySelector('.account-menu[open]')?.removeAttribute('open');

  // listens on the document, because Blazor replaces the elements on navigation
  document.addEventListener('toggle', showPreference, true);
  document.addEventListener('click', event => {
    const choice = event.target.closest('[data-theme-choice]');
    if (choice) {
      preference = choice.dataset.themeChoice;
      try {
        localStorage.setItem(storageKey, preference);
      } catch {
        // keeps the choice for this page only
      }
      apply();
      showPreference();
    } else if (!event.target.closest('.account-menu')) {
      closeMenu();
    }
  });
  document.addEventListener('keydown', event => {
    const menu = document.querySelector('.account-menu[open]');
    if (event.key === 'Escape' && menu) {
      closeMenu();
      menu.querySelector('summary').focus();
    }
  });
})();
