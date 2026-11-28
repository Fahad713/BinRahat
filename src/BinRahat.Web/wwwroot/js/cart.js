/* Bin Rahat cart: the slide-in cart drawer, cart page updates without a reload, and a small API
   for other scripts:
     window.BinRahat.cart.open()                 open the drawer (loads its body the first time)
     window.BinRahat.cart.close()
     window.BinRahat.cart.refresh(html, count)   swap in fresh drawer HTML and update every bag count
     window.BinRahat.cart.post(url, formData)    POST a cart change; resolves { ok, message, count }
   Every cart form is a plain form first (data-cart-form); this file only enhances it. */
(() => {
  'use strict';

  const $ = (sel, root = document) => root.querySelector(sel);
  const $$ = (sel, root = document) => Array.from(root.querySelectorAll(sel));
  const toast = (msg) => msg && window.BinRahat?.showToast?.(msg);
  const reducedMotion = window.matchMedia('(prefers-reduced-motion: reduce)');

  const drawer = $('[data-cart-drawer]');
  const panel = drawer ? $('.cart-drawer__panel', drawer) : null;
  const body = $('[data-cart-drawer-body]');
  const title = $('#cart-drawer-title');
  const countLabel = $('[data-cart-drawer-count]');
  const page = $('[data-cart-page]');
  const openers = $$('[data-cart-open]');

  let loaded = false;
  let loading = null;
  let lastFocus = null;

  /* ---------- Bag counts ---------- */
  const setCount = (count) => {
    const n = Number(count);
    if (!Number.isFinite(n) || n < 0) return;
    $$('[data-cart-count]').forEach((badge) => {
      const changed = badge.textContent.trim() !== String(n);
      badge.textContent = String(n);
      badge.classList.toggle('is-empty', n === 0);
      if (changed && n > 0) {
        badge.classList.remove('is-bump');
        void badge.offsetWidth; // restart the animation
        badge.classList.add('is-bump');
      }
    });
    openers.forEach((a) => a.setAttribute('aria-label', `Cart, ${n} ${n === 1 ? 'item' : 'items'}`));
    if (countLabel) countLabel.textContent = n > 0 ? `(${n})` : '';
  };

  /* ---------- Swapping HTML in, keeping focus and the delivery bar smooth ---------- */
  const swap = (container, html) => {
    const hadFocus = container.contains(document.activeElement);
    const key = hadFocus ? document.activeElement.dataset.focus : null;
    const oldFill = $('[data-ship-fill]', container);
    const from = oldFill ? oldFill.style.getPropertyValue('--p') : '0';

    container.innerHTML = html;

    // Grow the free delivery bar from where it was.
    const fill = $('[data-ship-fill]', container);
    const to = fill?.style.getPropertyValue('--p');
    if (fill && from !== to && !reducedMotion.matches) {
      fill.style.setProperty('--p', from);
      void fill.offsetWidth;
      requestAnimationFrame(() => fill.style.setProperty('--p', to));
    }

    if (!hadFocus) return;
    const usable = (el) => el && !el.disabled && el.offsetParent !== null;
    const find = (k) => (k ? container.querySelector(`[data-focus="${CSS.escape(k)}"]`) : null);
    let next = find(key);
    if (!usable(next) && key) next = find(key.replace(/-(dec|inc)$/, '-qty'));
    // Applying or removing a code swaps the form for the other one: focus its counterpart.
    if (!usable(next) && key?.startsWith('discount')) next = find('discount-remove') || find('discount-code');
    if (!usable(next)) next = container === page ? page : title;
    next?.focus({ preventScroll: next === page });
  };

  const refresh = (html, count) => {
    if (body && typeof html === 'string') {
      swap(body, html);
      loaded = true;
    }
    const fallback = body ? $('[data-cart-count-value]', body)?.dataset.cartCountValue : undefined;
    setCount(count ?? fallback);
  };

  /* ---------- Loading the drawer body ---------- */
  const load = () => {
    if (!body) return Promise.resolve();
    if (loading) return loading;
    body.classList.add('is-loading');
    body.setAttribute('aria-busy', 'true');
    loading = fetch('/cart/drawer', { headers: { 'X-Requested-With': 'XMLHttpRequest' }, credentials: 'same-origin', cache: 'no-store' })
      .then((res) => { if (!res.ok) throw new Error(String(res.status)); return res.text(); })
      .then((html) => {
        body.classList.add('is-fresh');
        refresh(html);
        setTimeout(() => body.classList.remove('is-fresh'), 400);
      })
      .catch(() => {
        body.innerHTML = '<div class="cart-empty"><p class="small muted">We could not load your cart just now.</p>'
          + '<a class="btn btn-outline" href="/cart">Open the cart page</a></div>';
      })
      .finally(() => {
        body.classList.remove('is-loading');
        body.removeAttribute('aria-busy');
        loading = null;
      });
    return loading;
  };

  /* ---------- Open / close ---------- */
  const isOpen = () => !!drawer?.classList.contains('is-open');

  const open = () => {
    if (!drawer) { location.href = '/cart'; return; }
    if (!loaded) load();
    if (isOpen()) { title?.focus(); return; }
    lastFocus = document.activeElement;
    drawer.inert = false;
    drawer.removeAttribute('inert');
    drawer.setAttribute('aria-hidden', 'false');
    drawer.classList.add('is-open');
    openers.forEach((a) => a.setAttribute('aria-expanded', 'true'));
    document.body.classList.add('is-locked');
    setTimeout(() => title?.focus(), 60);
  };

  const close = () => {
    if (!isOpen()) return;
    drawer.classList.remove('is-open');
    drawer.setAttribute('aria-hidden', 'true');
    drawer.inert = true;
    openers.forEach((a) => a.setAttribute('aria-expanded', 'false'));
    // Another layer (mobile menu, quick view) may still need the page locked.
    if (!$('.mobile-menu.is-open, dialog[open]')) document.body.classList.remove('is-locked');
    const back = lastFocus && lastFocus.isConnected && lastFocus.offsetParent !== null ? lastFocus : openers[0];
    back?.focus?.({ preventScroll: true });
  };

  const focusables = (root) =>
    $$('a[href], button:not([disabled]), input:not([disabled]), select, textarea, [tabindex]:not([tabindex="-1"])', root)
      .filter((el) => el.offsetParent !== null);

  if (drawer) {
    $$('[data-cart-close]', drawer).forEach((b) => b.addEventListener('click', close));
    drawer.addEventListener('keydown', (e) => {
      if (e.key === 'Escape') { e.stopPropagation(); close(); return; }
      if (e.key !== 'Tab' || !panel) return;
      const items = focusables(panel);
      if (!items.length) { e.preventDefault(); return; }
      const first = items[0], last = items[items.length - 1];
      const inside = panel.contains(document.activeElement);
      if (e.shiftKey && (document.activeElement === first || !inside || document.activeElement === title)) { last.focus(); e.preventDefault(); }
      else if (!e.shiftKey && (document.activeElement === last || !inside)) { first.focus(); e.preventDefault(); }
    });
  }

  openers.forEach((a) => {
    a.addEventListener('click', (e) => {
      // Let ctrl/cmd/shift-click open the cart page in a new tab.
      if (e.button !== 0 || e.metaKey || e.ctrlKey || e.shiftKey || e.altKey) return;
      e.preventDefault();
      open();
    });
    // Warm the drawer up when the shopper is about to click.
    const warm = () => { if (!loaded) load(); };
    a.addEventListener('pointerenter', warm, { once: true });
    a.addEventListener('focus', warm, { once: true });
  });

  /* ---------- Sending cart changes ---------- */
  const post = async (url, formData) => {
    const headers = { 'X-Requested-With': 'XMLHttpRequest', Accept: 'application/json' };
    if (page) headers['X-Cart-View'] = 'page';
    const res = await fetch(url, { method: 'POST', body: formData, headers, credentials: 'same-origin' });
    const data = await res.json().catch(() => ({}));
    if (typeof data.drawerHtml === 'string') refresh(data.drawerHtml, data.count);
    else if (data.count !== undefined) setCount(data.count);
    if (page && typeof data.pageHtml === 'string') swap(page, data.pageHtml);
    const ok = res.ok && data.ok !== false;
    return { ok, message: data.message || (ok ? '' : 'Please try again.'), count: data.count };
  };

  const showDiscountError = (message, code) => {
    const scope = page || document;
    const input = $('[data-cart-discount] input[name="code"]', scope);
    const error = $('[data-discount-error]', scope);
    if (error) error.textContent = message;
    if (input) {
      if (code !== undefined) input.value = code;
      input.setAttribute('aria-invalid', 'true');
      input.focus();
    }
  };

  const send = async (form, submitter) => {
    const scope = form.closest('[data-cart-drawer-body], [data-cart-page]');
    if (!scope || scope.classList.contains('is-busy')) return;
    const formData = new FormData(form);

    if (form.matches('[data-cart-qty]')) {
      const input = $('[data-cart-qty-input]', form);
      const max = Number(input?.max) || 1;
      let qty = Math.round(Number(submitter?.dataset.step ? submitter.value : input?.value));
      if (!Number.isFinite(qty) || qty < 1) qty = 1;
      qty = Math.min(max, qty);
      if (input) input.value = String(qty);
      if (String(qty) === input?.dataset.current) return;
      formData.set('quantity', String(qty));
    }

    const isDiscount = form.matches('[data-cart-discount]');
    const code = isDiscount ? String(formData.get('code') || '').trim() : undefined;
    if (isDiscount && !code) { showDiscountError('Enter a discount code.'); return; }

    const line = form.matches('[data-cart-remove]') ? form.closest('[data-cart-line]') : null;
    line?.classList.add('is-leaving');
    scope.classList.add('is-busy');
    try {
      const result = await post(form.action, formData);
      if (!result.ok && isDiscount) showDiscountError(result.message, code);
      else if (!result.ok || !form.matches('[data-cart-qty]')) toast(result.message);
      if (!result.ok) line?.classList.remove('is-leaving');
    } catch {
      line?.classList.remove('is-leaving');
      toast('Network problem. Please try again.');
    } finally {
      scope.classList.remove('is-busy');
    }
  };

  document.addEventListener('submit', (e) => {
    const form = e.target.closest?.('[data-cart-form]');
    if (!form) return;
    e.preventDefault();
    send(form, e.submitter);
  });

  // Typing a quantity: send it once the shopper leaves the box (Enter submits the form as usual).
  document.addEventListener('change', (e) => {
    const input = e.target.closest?.('[data-cart-qty-input]');
    if (input?.form) send(input.form, null);
  });

  if (page && !page.hasAttribute('tabindex')) page.setAttribute('tabindex', '-1');

  window.BinRahat = window.BinRahat || {};
  window.BinRahat.cart = { open, close, refresh, post, load };
})();
