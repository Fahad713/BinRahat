/* Bin Rahat storefront behaviour: small, dependency-free, progressive enhancement. */
(() => {
  'use strict';
  document.documentElement.classList.add('js');

  const $ = (sel, root = document) => root.querySelector(sel);
  const $$ = (sel, root = document) => Array.from(root.querySelectorAll(sel));

  /* ---------- Sticky header that slims on scroll ---------- */
  const header = $('[data-header]');
  if (header) {
    let ticking = false;
    const update = () => {
      header.classList.toggle('is-scrolled', window.scrollY > 40);
      ticking = false;
    };
    window.addEventListener('scroll', () => {
      if (!ticking) { requestAnimationFrame(update); ticking = true; }
    }, { passive: true });
    update();
  }

  /* ---------- Focus trap helper for dialogs ---------- */
  const focusables = (root) =>
    $$('a[href], button:not([disabled]), input:not([disabled]), select, textarea, [tabindex]:not([tabindex="-1"])', root)
      .filter((el) => el.offsetParent !== null);

  const trapFocus = (root, event) => {
    if (event.key !== 'Tab') return;
    const items = focusables(root);
    if (!items.length) return;
    const first = items[0], last = items[items.length - 1];
    if (event.shiftKey && document.activeElement === first) { last.focus(); event.preventDefault(); }
    else if (!event.shiftKey && document.activeElement === last) { first.focus(); event.preventDefault(); }
  };

  /* ---------- Mobile menu (slide-in drawer) ---------- */
  const menu = $('[data-mobile-menu]');
  const menuOpeners = $$('[data-menu-open]');
  let lastFocus = null;

  const openMenu = () => {
    if (!menu) return;
    lastFocus = document.activeElement;
    menu.classList.add('is-open');
    menu.setAttribute('aria-hidden', 'false');
    menuOpeners.forEach((b) => b.setAttribute('aria-expanded', 'true'));
    document.body.classList.add('is-locked');
    setTimeout(() => $('[data-menu-close].icon-btn', menu)?.focus(), 50);
  };
  const closeMenu = () => {
    if (!menu || !menu.classList.contains('is-open')) return;
    menu.classList.remove('is-open');
    menu.setAttribute('aria-hidden', 'true');
    menuOpeners.forEach((b) => b.setAttribute('aria-expanded', 'false'));
    document.body.classList.remove('is-locked');
    lastFocus?.focus();
  };

  menuOpeners.forEach((b) => b.addEventListener('click', openMenu));
  $$('[data-menu-close]').forEach((b) => b.addEventListener('click', closeMenu));
  menu?.addEventListener('keydown', (e) => trapFocus($('.mobile-menu__panel', menu), e));
  window.matchMedia('(min-width: 961px)').addEventListener('change', (e) => e.matches && closeMenu());

  /* Accordions inside the mobile menu */
  $$('[data-accordion]').forEach((toggle) => {
    toggle.addEventListener('click', () => {
      const panel = document.getElementById(toggle.getAttribute('aria-controls'));
      const open = toggle.getAttribute('aria-expanded') === 'true';
      toggle.setAttribute('aria-expanded', String(!open));
      if (panel) panel.hidden = open;
    });
  });

  /* ---------- Search panel ---------- */
  const searchPanel = $('[data-search-panel]');
  const searchOpeners = $$('[data-search-open]');
  const openSearch = () => {
    if (!searchPanel) return;
    searchPanel.hidden = false;
    searchOpeners.forEach((b) => b.setAttribute('aria-expanded', 'true'));
    $('input', searchPanel)?.focus();
  };
  const closeSearch = () => {
    if (!searchPanel || searchPanel.hidden) return;
    searchPanel.hidden = true;
    searchOpeners.forEach((b) => b.setAttribute('aria-expanded', 'false'));
    searchOpeners[0]?.focus();
  };
  searchOpeners.forEach((b) => b.addEventListener('click', () => (searchPanel?.hidden ? openSearch() : closeSearch())));
  $$('[data-search-close]').forEach((b) => b.addEventListener('click', closeSearch));
  document.addEventListener('click', (e) => {
    if (searchPanel && !searchPanel.hidden && !header.contains(e.target)) closeSearch();
  });

  document.addEventListener('keydown', (e) => {
    if (e.key === 'Escape') { closeMenu(); closeSearch(); }
  });

  /* ---------- Toast ---------- */
  const toast = $('[data-toast]');
  let toastTimer;
  const showToast = (message) => {
    if (!toast) return;
    if (message) toast.textContent = message;
    toast.classList.add('is-visible');
    clearTimeout(toastTimer);
    toastTimer = setTimeout(() => toast.classList.remove('is-visible'), 4200);
  };
  if (toast?.classList.contains('is-visible')) showToast();
  window.BinRahat = { showToast };

  /* ---------- Newsletter (inline submit, falls back to normal POST) ---------- */
  $$('[data-newsletter]').forEach((form) => {
    const msg = form.parentElement.querySelector('[data-newsletter-msg]');
    const setMsg = (text, isError) => {
      if (!msg) return;
      msg.textContent = text;
      msg.classList.toggle('is-error', !!isError);
    };

    form.addEventListener('submit', async (e) => {
      e.preventDefault();
      const email = form.elements.Email;
      if (!email.value.trim() || !email.checkValidity()) {
        setMsg('Enter a valid email address.', true);
        email.focus();
        return;
      }
      const button = form.querySelector('button[type="submit"]');
      button.disabled = true;
      try {
        const res = await fetch(form.action, {
          method: 'POST',
          body: new FormData(form),
          headers: { 'X-Requested-With': 'XMLHttpRequest' }
        });
        const data = await res.json().catch(() => ({}));
        setMsg(data.message || (res.ok ? 'Thank you.' : 'Please try again.'), !res.ok);
        if (res.ok) form.reset();
      } catch {
        setMsg('Network problem. Please try again.', true);
      } finally {
        button.disabled = false;
      }
    });
  });

  /* ---------- Reveal sections as they scroll into view ---------- */
  const reveals = $$('.reveal-on-scroll');
  if ('IntersectionObserver' in window && reveals.length) {
    const io = new IntersectionObserver((entries) => {
      entries.forEach((entry) => {
        if (entry.isIntersecting) {
          entry.target.classList.add('is-visible');
          io.unobserve(entry.target);
        }
      });
    }, { rootMargin: '0px 0px -8% 0px', threshold: 0.08 });
    reveals.forEach((el) => io.observe(el));
  } else {
    reveals.forEach((el) => el.classList.add('is-visible'));
  }
})();
