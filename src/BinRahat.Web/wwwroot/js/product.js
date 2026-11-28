/* Bin Rahat product page: hover zoom, swipe, full-screen lightbox, size guide, "Buy it now",
   SKU updates and the mobile sticky add-to-cart bar. The thumbnails, variant picker and add to cart
   themselves come from catalog.js (it fires "variant:change" on the purchase panel). */
(() => {
  'use strict';

  const $ = (sel, root = document) => root.querySelector(sel);
  const $$ = (sel, root = document) => Array.from(root.querySelectorAll(sel));
  const pdp = $('[data-pdp]');
  if (!pdp) return;

  const reduceMotion = matchMedia('(prefers-reduced-motion: reduce)').matches;
  const finePointer = matchMedia('(hover: hover) and (pointer: fine)');
  const main = $('[data-gallery-main]', pdp);
  const thumbs = $$('[data-gallery-thumb]', pdp);
  const thumbStrip = $('[data-thumbs]', pdp);
  const stage = $('[data-zoom-stage]', pdp);
  const zoomButton = $('[data-zoom]', pdp);
  const photoIndex = $('[data-photo-index]', pdp);
  const form = $('[data-add-to-cart]', pdp);
  const addButton = $('[data-add-button]', pdp);

  const currentIndex = () => Math.max(0, thumbs.findIndex((t) => t.classList.contains('is-on')));
  const showPhoto = (i) => {
    if (thumbs.length < 2) return;
    thumbs[(i + thumbs.length) % thumbs.length].click(); // catalog.js swaps the photo
  };

  /* ---------- Keep alt text, counter and the thumb strip in step with the photo ---------- */
  if (main && thumbs.length) {
    new MutationObserver(() => {
      const i = currentIndex();
      const thumb = thumbs[i];
      if (thumb?.dataset.alt) main.alt = thumb.dataset.alt;
      if (photoIndex) photoIndex.textContent = String(i + 1);
      if (thumbStrip && thumbStrip.scrollWidth > thumbStrip.clientWidth && thumb) {
        thumbStrip.scrollTo({ left: thumb.offsetLeft - 16, behavior: reduceMotion ? 'auto' : 'smooth' });
      }
    }).observe(main, { attributes: true, attributeFilter: ['src'] });
  }

  /* ---------- Hover zoom: the photo follows the pointer ---------- */
  if (stage && main) {
    stage.addEventListener('pointermove', (e) => {
      if (!finePointer.matches || e.pointerType !== 'mouse') return;
      const r = stage.getBoundingClientRect();
      const x = ((e.clientX - r.left) / r.width) * 100;
      const y = ((e.clientY - r.top) / r.height) * 100;
      main.style.transformOrigin = `${x.toFixed(1)}% ${y.toFixed(1)}%`;
    });
    stage.addEventListener('pointerleave', () => { main.style.transformOrigin = ''; });
  }

  /* ---------- Swipe between photos (touch) ---------- */
  const onSwipe = (el, handler) => {
    let x0 = null, y0 = 0;
    el.addEventListener('touchstart', (e) => { x0 = e.touches[0].clientX; y0 = e.touches[0].clientY; }, { passive: true });
    el.addEventListener('touchend', (e) => {
      if (x0 === null) return;
      const dx = e.changedTouches[0].clientX - x0;
      const dy = e.changedTouches[0].clientY - y0;
      x0 = null;
      if (Math.abs(dx) > 40 && Math.abs(dx) > Math.abs(dy) * 1.4) handler(dx < 0 ? 1 : -1);
    }, { passive: true });
  };
  let swipedAt = 0;
  if (stage) onSwipe(stage, (dir) => { swipedAt = Date.now(); showPhoto(currentIndex() + dir); });

  /* ---------- Lightbox ---------- */
  const lightbox = $('[data-lightbox]');
  if (lightbox && zoomButton && typeof lightbox.showModal === 'function') {
    const img = $('[data-lightbox-img]', lightbox);
    const count = $('[data-lightbox-index]', lightbox);
    const photos = $$('[data-lightbox-list] li', lightbox).map((li) => ({ url: li.dataset.url, alt: li.dataset.alt }));
    let index = 0;

    const render = (i) => {
      index = (i + photos.length) % photos.length;
      const photo = photos[index];
      img.src = photo.url;
      img.alt = photo.alt;
      img.style.animation = 'none';
      void img.offsetWidth; // restart the fade
      img.style.animation = '';
      if (count) count.textContent = String(index + 1);
    };

    zoomButton.addEventListener('click', () => {
      if (Date.now() - swipedAt < 400) return; // that was a swipe, not a tap
      const src = main.getAttribute('src');
      const found = photos.findIndex((p) => p.url === src);
      render(found >= 0 ? found : currentIndex());
      lightbox.showModal();
      document.body.classList.add('is-locked');
    });
    lightbox.addEventListener('close', () => {
      document.body.classList.remove('is-locked');
      if (thumbs.length > 1 && index !== currentIndex()) showPhoto(index); // land on the photo they were viewing
    });
    $('[data-lightbox-close]', lightbox)?.addEventListener('click', () => lightbox.close());
    $('[data-lightbox-prev]', lightbox)?.addEventListener('click', () => render(index - 1));
    $('[data-lightbox-next]', lightbox)?.addEventListener('click', () => render(index + 1));
    lightbox.addEventListener('click', (e) => { if (e.target === lightbox) lightbox.close(); });
    lightbox.addEventListener('keydown', (e) => {
      if (photos.length < 2) return;
      if (e.key === 'ArrowLeft') { e.preventDefault(); render(index - 1); }
      if (e.key === 'ArrowRight') { e.preventDefault(); render(index + 1); }
    });
    if (photos.length > 1) onSwipe(lightbox, (dir) => render(index + dir));
  }

  /* ---------- Size guide: sit next to the Size label, open a small dialog ---------- */
  const guide = $('[data-size-guide]');
  const guideLink = $('[data-size-guide-open]', pdp);
  if (guide && guideLink && typeof guide.showModal === 'function') {
    const sizeGroup = $$('.purchase__option', pdp).find((g) => /^\s*size/i.test($('legend', g)?.textContent || ''));
    if (sizeGroup) { sizeGroup.classList.add('has-guide'); sizeGroup.append(guideLink); }
    guideLink.addEventListener('click', () => guide.showModal());
    $('[data-size-guide-close]', guide)?.addEventListener('click', () => guide.close());
    guide.addEventListener('click', (e) => { if (e.target === guide) guide.close(); });
  } else if (guideLink) {
    guideLink.hidden = true;
  }

  /* ---------- Buy it now + sticky bar use the same add-to-cart form ---------- */
  const submitCart = () => {
    if (!form || addButton?.disabled) return;
    if (typeof form.requestSubmit === 'function') form.requestSubmit(); else addButton?.click();
  };
  const buyNow = $('[data-buy-now]', pdp);
  buyNow?.addEventListener('click', submitCart);

  const sticky = $('[data-sticky-bar]');
  const stickyAdd = $('[data-sticky-add]', sticky || document);
  const stickyPrice = $('[data-sticky-price]', sticky || document);
  const sku = $('[data-sku]', pdp);
  stickyAdd?.addEventListener('click', submitCart);

  const sync = (variant) => {
    const canBuy = addButton ? !addButton.disabled : !!variant && variant.stock > 0;
    if (buyNow) buyNow.disabled = !canBuy;
    if (stickyAdd) { stickyAdd.disabled = !canBuy; stickyAdd.textContent = canBuy ? 'Add to cart' : 'Sold out'; }
    if (stickyPrice) stickyPrice.textContent = variant?.price || $('[data-price]', pdp)?.textContent || stickyPrice.textContent;
    if (sku && variant?.sku) sku.textContent = variant.sku;
  };
  pdp.addEventListener('variant:change', (e) => sync(e.detail?.variant));
  sync(null); // catalog.js has already drawn the starting variant

  if (sticky && addButton && 'IntersectionObserver' in window) {
    new IntersectionObserver(([entry]) => {
      const show = !entry.isIntersecting && entry.boundingClientRect.top < 0;
      sticky.classList.toggle('is-visible', show);
      sticky.setAttribute('aria-hidden', String(!show));
      sticky.inert = !show;
    }).observe(addButton);
  }
})();
