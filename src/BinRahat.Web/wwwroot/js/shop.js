/* Shop, category and search pages: auto-applying filters, price slider, filter drawer on small screens, sort. */
(() => {
  'use strict';

  const SCROLL_KEY = 'binrahat:shop-scroll';
  const money = new Intl.NumberFormat('en-US', { maximumFractionDigits: 0 });
  const rs = (n) => `Rs ${money.format(n)}`;

  const storage = {
    get(key) { try { return sessionStorage.getItem(key); } catch { return null; } },
    set(key, value) { try { sessionStorage.setItem(key, value); } catch { /* private mode */ } },
    remove(key) { try { sessionStorage.removeItem(key); } catch { /* private mode */ } }
  };

  /* Back where the customer was after a filter change reloads the page. */
  const savedScroll = storage.get(SCROLL_KEY);
  if (savedScroll !== null) {
    storage.remove(SCROLL_KEY);
    window.scrollTo({ top: Number(savedScroll) || 0, behavior: 'instant' });
  }

  const submitForm = (form) => (form.requestSubmit ? form.requestSubmit() : form.submit());

  /* Sort menus apply straight away (shop toolbar and search results). */
  document.querySelectorAll('[data-sort]').forEach((select) => {
    select.addEventListener('change', () => select.form && submitForm(select.form));
  });

  const root = document.querySelector('[data-shop]');
  if (!root) return;

  const form = root.querySelector('[data-filter-form]');
  const drawer = root.querySelector('[data-filters]');
  const results = root.querySelector('.shop-results');
  const openButton = root.querySelector('[data-filters-open]');
  const drawerMode = window.matchMedia('(max-width: 960px)');
  root.classList.add('is-enhanced');
  requestAnimationFrame(() => requestAnimationFrame(() => root.classList.add('is-ready')));

  /* Clean URLs: leave out empty prices and the default sort. */
  form.addEventListener('formdata', (e) => {
    const data = e.formData;
    ['min', 'max'].forEach((key) => { if (!String(data.get(key) ?? '').trim()) data.delete(key); });
    if (data.get('sort') === 'featured') data.delete('sort');
  });

  form.addEventListener('submit', () => {
    results?.classList.add('is-loading');
    if (!drawerMode.matches) {
      // Desktop: stay at the same place on the page instead of jumping to #results.
      storage.set(SCROLL_KEY, String(window.scrollY));
      form.action = form.action.split('#')[0];
    }
  });

  /* Desktop: every change applies itself after a short pause. In the drawer the Apply button does it. */
  let timer = 0;
  const queueSubmit = (delay = 450) => {
    if (drawerMode.matches) return;
    clearTimeout(timer);
    timer = setTimeout(() => submitForm(form), delay);
  };
  form.addEventListener('change', (e) => {
    if (e.target.matches('[data-range-min], [data-range-max]')) return; // handled by the slider below
    queueSubmit(e.target.type === 'number' ? 700 : 450);
  });

  /* ---------- Price slider: two range inputs kept in step with the number boxes ---------- */
  const range = form.querySelector('[data-price-range]');
  if (range) {
    const lo = Number(range.dataset.min);
    const hi = Number(range.dataset.max);
    const minRange = range.querySelector('[data-range-min]');
    const maxRange = range.querySelector('[data-range-max]');
    const sel = range.querySelector('[data-range-sel]');
    const out = form.querySelector('[data-range-out]');
    const minBox = form.querySelector('[data-price-min]');
    const maxBox = form.querySelector('[data-price-max]');
    const step = Number(minRange.step) || 1;
    range.hidden = false;
    if (out) out.hidden = false;

    const paint = () => {
      const a = Number(minRange.value);
      const b = Number(maxRange.value);
      sel.style.left = `${((a - lo) / (hi - lo)) * 100}%`;
      sel.style.right = `${100 - ((b - lo) / (hi - lo)) * 100}%`;
      minRange.setAttribute('aria-valuetext', rs(a));
      maxRange.setAttribute('aria-valuetext', rs(b));
      if (out) out.textContent = `${rs(a)} – ${rs(b)}`;
    };

    const fromSlider = (moved) => {
      let a = Number(minRange.value);
      let b = Number(maxRange.value);
      if (a > b - step) {
        if (moved === minRange) a = Math.max(lo, b - step); else b = Math.min(hi, a + step);
        minRange.value = a;
        maxRange.value = b;
      }
      minBox.value = a <= lo ? '' : a;
      maxBox.value = b >= hi ? '' : b;
      paint();
    };

    const fromBoxes = () => {
      const a = Number(minBox.value) || lo;
      const b = Number(maxBox.value) || hi;
      minRange.value = Math.min(Math.max(a, lo), hi);
      maxRange.value = Math.min(Math.max(b, lo), hi);
      paint();
    };

    [minRange, maxRange].forEach((input) => {
      input.addEventListener('input', () => fromSlider(input));
      input.addEventListener('change', () => queueSubmit(350));
    });
    [minBox, maxBox].forEach((input) => input.addEventListener('input', fromBoxes));
    // The max thumb sits on top; lift the min thumb when both are at the right edge so it can still be dragged.
    minRange.addEventListener('pointerdown', () => { minRange.style.zIndex = 3; maxRange.style.zIndex = 2; });
    maxRange.addEventListener('pointerdown', () => { maxRange.style.zIndex = 3; minRange.style.zIndex = 2; });
    paint();
  }

  /* ---------- Filter drawer (small screens) ---------- */
  const focusables = () =>
    Array.from(drawer.querySelectorAll('a[href], button:not([disabled]), input:not([disabled]), select'))
      .filter((n) => n.offsetParent !== null || n.matches('.opt-input'));

  const openDrawer = () => {
    root.classList.add('is-drawer-open');
    drawer.setAttribute('role', 'dialog');
    drawer.setAttribute('aria-modal', 'true');
    document.body.classList.add('is-locked');
    openButton?.setAttribute('aria-expanded', 'true');
    drawer.querySelector('[data-filters-close]')?.focus();
  };

  const closeDrawer = (restoreFocus = true) => {
    if (!root.classList.contains('is-drawer-open')) return;
    root.classList.remove('is-drawer-open');
    drawer.removeAttribute('role');
    drawer.removeAttribute('aria-modal');
    document.body.classList.remove('is-locked');
    openButton?.setAttribute('aria-expanded', 'false');
    if (restoreFocus) openButton?.focus();
  };

  openButton?.addEventListener('click', openDrawer);
  root.querySelectorAll('[data-filters-close]').forEach((b) => b.addEventListener('click', () => closeDrawer()));
  drawerMode.addEventListener('change', (e) => { if (!e.matches) closeDrawer(false); });

  drawer.addEventListener('keydown', (e) => {
    if (!root.classList.contains('is-drawer-open')) return;
    if (e.key === 'Escape') { e.stopPropagation(); closeDrawer(); return; }
    if (e.key !== 'Tab') return;
    const items = focusables();
    if (!items.length) return;
    const first = items[0];
    const last = items[items.length - 1];
    if (e.shiftKey && document.activeElement === first) { e.preventDefault(); last.focus(); }
    else if (!e.shiftKey && document.activeElement === last) { e.preventDefault(); first.focus(); }
  });
})();
