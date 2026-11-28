/* Homepage: hero slider, featured tabs, testimonials carousel. Progressive enhancement only. */
(() => {
  'use strict';
  const $$ = (sel, root = document) => Array.from(root.querySelectorAll(sel));
  const reduceMotion = window.matchMedia('(prefers-reduced-motion: reduce)').matches;

  /* ---------- Hero slider ---------- */
  const hero = document.querySelector('[data-hero]');
  const slides = hero ? $$('[data-slide]', hero) : [];
  if (slides.length > 1) {
    const dots = $$('[data-hero-dot]', hero);
    let current = 0;
    let timer = null;
    let hovered = false;
    let focused = false;

    $$('[data-hero-controls]', hero).forEach((el) => { el.hidden = false; });

    const show = (index) => {
      current = (index + slides.length) % slides.length;
      slides.forEach((slide, i) => {
        const on = i === current;
        slide.classList.toggle('is-active', on);
        slide.toggleAttribute('inert', !on);
        slide.setAttribute('aria-hidden', on ? 'false' : 'true');
        if (on) $$('img[loading="lazy"]', slide).forEach((img) => { img.loading = 'eager'; });
      });
      dots.forEach((dot, i) => {
        dot.classList.toggle('is-on', i === current);
        dot.setAttribute('aria-current', i === current ? 'true' : 'false');
      });
    };

    const stop = () => { clearInterval(timer); timer = null; };
    const start = () => {
      stop();
      if (reduceMotion || hovered || focused || document.hidden) return;
      timer = setInterval(() => show(current + 1), 6000);
    };
    // Manual change: announce the new slide to screen readers, restart the clock.
    const go = (index) => {
      hero.querySelector('#hh-slides').setAttribute('aria-live', 'polite');
      show(index);
      start();
    };

    show(0);
    dots.forEach((dot) => dot.addEventListener('click', () => go(Number(dot.dataset.heroDot))));
    hero.querySelector('[data-hero-prev]').addEventListener('click', () => go(current - 1));
    hero.querySelector('[data-hero-next]').addEventListener('click', () => go(current + 1));

    hero.addEventListener('mouseenter', () => { hovered = true; stop(); });
    hero.addEventListener('mouseleave', () => { hovered = false; start(); });
    hero.addEventListener('focusin', () => { focused = true; stop(); });
    hero.addEventListener('focusout', (e) => {
      if (!hero.contains(e.relatedTarget)) { focused = false; start(); }
    });
    document.addEventListener('visibilitychange', start);

    // Swipe on touch screens.
    let startX = 0;
    let startY = 0;
    hero.addEventListener('touchstart', (e) => {
      startX = e.touches[0].clientX;
      startY = e.touches[0].clientY;
    }, { passive: true });
    hero.addEventListener('touchend', (e) => {
      const dx = e.changedTouches[0].clientX - startX;
      const dy = e.changedTouches[0].clientY - startY;
      if (Math.abs(dx) > 50 && Math.abs(dx) > Math.abs(dy)) go(current + (dx < 0 ? 1 : -1));
    }, { passive: true });

    start();
  }

  /* ---------- Featured tabs (WAI-ARIA tabs pattern) ---------- */
  $$('[data-tabs]').forEach((list) => {
    const tabs = $$('[role="tab"]', list);
    const select = (tab, focus) => {
      tabs.forEach((t) => {
        const on = t === tab;
        t.setAttribute('aria-selected', on ? 'true' : 'false');
        t.tabIndex = on ? 0 : -1;
        document.getElementById(t.getAttribute('aria-controls')).hidden = !on;
      });
      if (focus) tab.focus();
    };
    tabs.forEach((tab, i) => {
      tab.addEventListener('click', () => select(tab, false));
      tab.addEventListener('keydown', (e) => {
        const keys = { ArrowRight: i + 1, ArrowLeft: i - 1, Home: 0, End: tabs.length - 1 };
        if (!(e.key in keys)) return;
        e.preventDefault();
        select(tabs[(keys[e.key] + tabs.length) % tabs.length], true);
      });
    });
  });

  /* ---------- Testimonials (scroll-snap carousel) ---------- */
  $$('[data-reviews]').forEach((root) => {
    const track = root.querySelector('[data-reviews-track]');
    const nav = root.querySelector('[data-reviews-nav]');
    const count = root.querySelector('[data-reviews-count]');
    const prev = root.querySelector('[data-reviews-prev]');
    const next = root.querySelector('[data-reviews-next]');
    const items = track.children;

    const perView = () => {
      const first = items[0];
      return first ? Math.max(1, Math.round(track.clientWidth / first.getBoundingClientRect().width)) : 1;
    };
    const update = () => {
      const per = perView();
      const pages = Math.ceil(items.length / per);
      const step = track.scrollWidth / items.length;
      const maxScroll = track.scrollWidth - track.clientWidth;
      const page = track.scrollLeft >= maxScroll - 2 ? pages : Math.floor(Math.round(track.scrollLeft / step) / per) + 1;
      nav.hidden = pages <= 1;
      count.textContent = `${page} / ${pages}`;
      prev.disabled = track.scrollLeft <= 2;
      next.disabled = track.scrollLeft >= maxScroll - 2;
    };
    const page = (dir) => track.scrollBy({ left: dir * track.clientWidth, behavior: reduceMotion ? 'auto' : 'smooth' });

    prev.addEventListener('click', () => page(-1));
    next.addEventListener('click', () => page(1));
    track.addEventListener('scroll', update, { passive: true });
    window.addEventListener('resize', update);
    update();
  });
})();
