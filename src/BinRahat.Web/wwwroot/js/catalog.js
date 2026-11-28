/* Bin Rahat shared catalogue behaviour: quick view, wishlist hearts, variant picker, add to cart.
   Small and dependency-free. Exposes window.BinRahatCatalog.initPurchase(root) and
   window.BinRahatCatalog.initGallery(root) so page scripts can wire panels they add later. */
(() => {
  'use strict';

  const $ = (sel, root = document) => root.querySelector(sel);
  const $$ = (sel, root = document) => Array.from(root.querySelectorAll(sel));
  const toast = (msg) => window.BinRahat?.showToast?.(msg);
  const token = () => $('[data-antiforgery] input[name="__RequestVerificationToken"]')?.value ?? '';

  /* ---------- Wishlist hearts (cards, quick view, product page) ---------- */
  const setHeart = (productId, saved) => {
    $$(`[data-wishlist="${productId}"]`).forEach((btn) => {
      btn.classList.toggle('is-on', saved);
      btn.setAttribute('aria-pressed', String(saved));
      btn.setAttribute('aria-label', saved ? 'Remove from wishlist' : 'Add to wishlist');
      btn.classList.remove('is-pop');
      void btn.offsetWidth; // restart the animation
      if (saved) btn.classList.add('is-pop');
    });
  };

  document.addEventListener('click', async (e) => {
    const btn = e.target.closest('[data-wishlist]');
    if (!btn) return;
    e.preventDefault();
    if (btn.dataset.busy) return;
    btn.dataset.busy = '1';

    const body = new FormData();
    body.append('productId', btn.dataset.wishlist);
    body.append('returnUrl', location.pathname + location.search);
    body.append('__RequestVerificationToken', token());
    try {
      const res = await fetch('/wishlist/toggle', { method: 'POST', body, headers: { 'X-Requested-With': 'XMLHttpRequest' } });
      const data = await res.json().catch(() => ({}));
      if (res.status === 401 && data.login) { location.href = data.login; return; }
      if (res.ok) setHeart(btn.dataset.wishlist, !!data.saved);
      toast(data.message || (res.ok ? 'Saved.' : 'Please try again.'));
    } catch {
      toast('Network problem. Please try again.');
    } finally {
      delete btn.dataset.busy;
    }
  });

  /* ---------- Gallery: thumbnails swap the main photo ---------- */
  const initGallery = (root) => {
    if (!root || root.dataset.galleryReady) return;
    root.dataset.galleryReady = '1';
    const main = $('[data-gallery-main]', root);
    const thumbs = $$('[data-gallery-thumb]', root);
    const show = (thumb) => {
      if (!main || !thumb) return;
      main.src = thumb.dataset.galleryThumb;
      thumbs.forEach((t) => { const on = t === thumb; t.classList.toggle('is-on', on); t.setAttribute('aria-pressed', String(on)); });
    };
    thumbs.forEach((t) => t.addEventListener('click', () => show(t)));
    // When a colour is picked, show that variant's photo.
    root.addEventListener('variant:change', (e) => {
      const imageId = e.detail?.variant?.image;
      if (imageId) show(thumbs.find((t) => t.dataset.imageId === String(imageId)));
    });
  };

  /* ---------- Variant picker + quantity + add to cart ---------- */
  const initPurchase = (root) => {
    if (!root || root.dataset.purchaseReady) return;
    root.dataset.purchaseReady = '1';

    let variants = [];
    try { variants = JSON.parse($('[data-variants]', root)?.textContent || '[]'); } catch { variants = []; }
    const groups = $$('[data-option]', root);
    const idInput = $('[data-variant-id]', root);
    const qtyInput = $('[data-qty-input]', root);
    const addButton = $('[data-add-button]', root);
    const stock = $('[data-stock]', root);
    const priceEl = $('[data-price]', root);
    const wasEl = $('[data-was]', root);
    const offEl = $('[data-off]', root);

    // selected[groupIndex] = value id
    const selected = groups.map(() => null);
    const start = variants.find((v) => String(v.id) === idInput?.value) || variants.find((v) => v.stock > 0) || variants[0];
    if (start) {
      groups.forEach((g, i) => {
        const match = $$('[data-value-id]', g).find((b) => start.values.includes(Number(b.dataset.valueId)));
        selected[i] = match ? Number(match.dataset.valueId) : null;
      });
    }

    const matches = (v, picks) => picks.every((id) => id === null || v.values.includes(id));
    const current = () => (groups.length ? variants.find((v) => matches(v, selected) && selected.every((s) => s !== null)) : variants[0]);

    const render = () => {
      groups.forEach((g, gi) => {
        $$('[data-value-id]', g).forEach((b) => {
          const id = Number(b.dataset.valueId);
          const on = selected[gi] === id;
          // Out if no in-stock variant has this value together with the other picks.
          const picks = selected.map((s, i) => (i === gi ? id : s));
          const available = variants.some((v) => matches(v, picks) && v.stock > 0);
          b.classList.toggle('is-on', on);
          b.classList.toggle('is-out', !available);
          b.setAttribute('aria-checked', String(on));
          if (on) $('[data-option-label]', g).textContent = b.dataset.value;
        });
        if (selected[gi] === null) $('[data-option-label]', g).textContent = 'Choose one';
      });

      const v = current();
      if (idInput) idInput.value = v ? v.id : '';

      if (v && priceEl) {
        priceEl.textContent = v.price;
        priceEl.classList.toggle('now', !!v.was);
        if (wasEl) { wasEl.hidden = !v.was; $('[data-was-text]', wasEl).textContent = v.was || ''; }
        if (offEl) { offEl.hidden = !v.off; $('[data-off-text]', offEl).textContent = v.off || ''; }
      }

      let text = '', cls = '';
      if (!v) { text = groups.length ? 'This combination is not available.' : ''; cls = 'is-out'; }
      else if (v.stock <= 0) { text = 'Sold out'; cls = 'is-out'; }
      else if (v.stock <= v.low) { text = `Only ${v.stock} left in stock`; cls = 'is-low'; }
      else { text = 'In stock, ready to ship'; }
      if (stock) { stock.textContent = text; stock.className = `stock ${cls}`; }

      const canBuy = !!v && v.stock > 0;
      if (addButton) { addButton.disabled = !canBuy; addButton.textContent = canBuy ? 'Add to cart' : 'Sold out'; }
      if (qtyInput) {
        const max = canBuy ? Math.min(10, v.stock) : 1;
        qtyInput.max = String(max);
        if (Number(qtyInput.value) > max) qtyInput.value = String(max);
      }

      root.dispatchEvent(new CustomEvent('variant:change', { bubbles: true, detail: { variant: v || null } }));
    };

    groups.forEach((g, gi) => {
      $$('[data-value-id]', g).forEach((b) => b.addEventListener('click', () => {
        const id = Number(b.dataset.valueId);
        selected[gi] = id;
        // If that pick leaves no variant, keep this value and drop conflicting picks in other groups.
        if (!variants.some((v) => matches(v, selected))) {
          const best = variants.filter((v) => v.values.includes(id)).sort((a, z) => z.stock - a.stock)[0];
          if (best) groups.forEach((og, oi) => {
            if (oi === gi) return;
            const m = $$('[data-value-id]', og).find((ob) => best.values.includes(Number(ob.dataset.valueId)));
            selected[oi] = m ? Number(m.dataset.valueId) : null;
          });
        }
        render();
      }));
    });

    const step = (delta) => {
      if (!qtyInput) return;
      const max = Number(qtyInput.max) || 10;
      qtyInput.value = String(Math.min(max, Math.max(1, (Number(qtyInput.value) || 1) + delta)));
    };
    $('[data-qty-dec]', root)?.addEventListener('click', () => step(-1));
    $('[data-qty-inc]', root)?.addEventListener('click', () => step(1));
    qtyInput?.addEventListener('change', () => step(0));

    // Add to cart with fetch, then show the updated cart drawer (cart.js). Without cart.js the form posts normally.
    const addForm = $('[data-add-to-cart]', root);
    addForm?.addEventListener('submit', async (e) => {
      const cart = window.BinRahat?.cart;
      if (!cart) return;
      e.preventDefault();
      const v = current();
      if (!v || v.stock <= 0 || addForm.dataset.busy) return;
      addForm.dataset.busy = '1';
      addButton?.classList.add('is-loading');
      try {
        const res = await fetch(addForm.action, {
          method: 'POST',
          body: new FormData(addForm),
          headers: { 'X-Requested-With': 'XMLHttpRequest', Accept: 'application/json' },
          credentials: 'same-origin'
        });
        const data = await res.json().catch(() => ({}));
        if (typeof data.drawerHtml === 'string' || data.count !== undefined) cart.refresh(data.drawerHtml, data.count);
        if (!res.ok || data.ok === false) { toast(data.message || 'Please try again.'); return; }

        // Close the quick view first and wait for it, so its focus return does not fight the drawer.
        const qv = $('[data-quick-view-dialog]');
        if (qv?.open) await new Promise((done) => { qv.addEventListener('close', () => setTimeout(done), { once: true }); qv.close(); });
        cart.open();
        const name = root.dataset.productName || 'Item';
        const variantTitle = v.title && v.title !== 'Default' ? ` (${v.title})` : '';
        // On phones the drawer fills the screen and already shows the item; a toast would cover its buttons.
        if (window.matchMedia('(min-width: 768px)').matches) toast(`${name}${variantTitle} is in your cart.`);
      } catch {
        toast('Network problem. Please try again.');
      } finally {
        delete addForm.dataset.busy;
        addButton?.classList.remove('is-loading');
      }
    });

    render();
  };

  $$('[data-purchase]').forEach(initPurchase);
  $$('[data-gallery]').forEach(initGallery);

  /* ---------- Quick view dialog ---------- */
  const dialog = $('[data-quick-view-dialog]');
  const dialogBody = $('[data-quick-view-body]');
  let opener = null;
  const cache = new Map();

  const closeQuickView = () => { if (dialog?.open) dialog.close(); };
  dialog?.addEventListener('close', () => { opener?.focus(); dialogBody.innerHTML = ''; });
  dialog?.addEventListener('click', (e) => { if (e.target === dialog) closeQuickView(); }); // backdrop click
  $('[data-quick-view-close]')?.addEventListener('click', closeQuickView);

  const openQuickView = async (slug, focusCart) => {
    if (!dialog || typeof dialog.showModal !== 'function') { location.href = `/products/${slug}`; return; }
    dialogBody.innerHTML = '';
    dialogBody.classList.add('is-loading');
    if (!dialog.open) dialog.showModal();
    document.body.classList.add('is-locked');
    try {
      let html = cache.get(slug);
      if (!html) {
        const res = await fetch(`/products/${encodeURIComponent(slug)}/quick-view`, { headers: { 'X-Requested-With': 'XMLHttpRequest' } });
        if (!res.ok) throw new Error(String(res.status));
        html = await res.text();
        cache.set(slug, html);
      }
      dialogBody.innerHTML = html;
      initGallery($('[data-gallery]', dialogBody));
      initPurchase($('[data-purchase]', dialogBody));
      (focusCart ? $('[data-add-button]', dialogBody) : $('#qv-title', dialogBody))?.focus?.();
    } catch {
      closeQuickView();
      location.href = `/products/${slug}`;
    } finally {
      dialogBody.classList.remove('is-loading');
    }
  };
  dialog?.addEventListener('close', () => document.body.classList.remove('is-locked'));

  document.addEventListener('click', (e) => {
    const btn = e.target.closest('[data-quick-view]');
    if (!btn) return;
    e.preventDefault();
    opener = btn;
    openQuickView(btn.dataset.quickView, btn.dataset.quickViewAction === 'cart');
  });

  window.BinRahatCatalog = { initPurchase, initGallery, openQuickView };
})();
