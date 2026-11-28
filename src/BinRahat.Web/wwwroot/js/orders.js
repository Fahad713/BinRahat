/* Orders: copy buttons, password show/hide, tracking result focus and the admin status form. */
(() => {
  'use strict';
  const $$ = (sel, root = document) => Array.from(root.querySelectorAll(sel));
  const toast = (message) => window.BinRahat?.showToast?.(message);

  /* ---------- Copy order / tracking number ---------- */
  const copyText = async (text) => {
    if (navigator.clipboard && window.isSecureContext) {
      await navigator.clipboard.writeText(text);
      return;
    }
    const area = document.createElement('textarea');
    area.value = text;
    area.setAttribute('readonly', '');
    area.style.position = 'fixed';
    area.style.opacity = '0';
    document.body.appendChild(area);
    area.select();
    document.execCommand('copy');
    area.remove();
  };

  $$('[data-copy]').forEach((button) => {
    const label = button.querySelector('[data-copy-label]');
    let timer;
    button.addEventListener('click', async () => {
      try {
        await copyText(button.dataset.copy);
        button.classList.add('is-copied');
        if (label) label.textContent = 'Copied';
        toast('Copied ' + button.dataset.copy);
        clearTimeout(timer);
        timer = setTimeout(() => {
          button.classList.remove('is-copied');
          if (label) label.textContent = 'Copy';
        }, 2200);
      } catch {
        toast('Please copy it by hand: ' + button.dataset.copy);
      }
    });
  });

  /* ---------- Password show / hide ---------- */
  $$('[data-password-toggle]').forEach((button) => {
    const input = document.getElementById(button.getAttribute('aria-controls'));
    if (!input) return;
    button.addEventListener('click', () => {
      const show = input.type === 'password';
      input.type = show ? 'text' : 'password';
      button.textContent = show ? 'Hide' : 'Show';
      button.setAttribute('aria-pressed', String(show));
      button.setAttribute('aria-label', show ? 'Hide password' : 'Show password');
      input.focus();
    });
  });

  /* Stop double submits on the account and admin forms. */
  $$('[data-account-form], [data-status-form]').forEach((form) => {
    form.addEventListener('submit', () => {
      const button = form.querySelector('button[type="submit"]');
      if (button) setTimeout(() => button.classList.add('is-loading'), 0);
    });
  });

  /* ---------- Tracking: move focus to the result for screen readers ---------- */
  const focusTarget = document.querySelector('[data-focus-on-load]');
  if (focusTarget) {
    focusTarget.focus({ preventScroll: true });
    const reduce = window.matchMedia('(prefers-reduced-motion: reduce)').matches;
    focusTarget.scrollIntoView({ behavior: reduce ? 'auto' : 'smooth', block: 'start' });
  }

  /* ---------- Admin: courier fields only matter for Shipped ---------- */
  $$('[data-status-form]').forEach((form) => {
    const select = form.querySelector('[data-status-select]');
    const shipping = form.querySelector('[data-shipping-fields]');
    if (!select || !shipping) return;
    const sync = () => {
      shipping.hidden = select.value !== 'Shipped' && !shipping.querySelector('.field-validation-error');
    };
    select.addEventListener('change', sync);
    sync();
  });
})();
