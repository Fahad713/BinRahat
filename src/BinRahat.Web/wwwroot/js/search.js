/* Live search: suggestions under any [data-live-search] form (header panel and the search page). Loaded on every page. */
(() => {
  'use strict';

  const MIN_CHARS = 2;
  const DELAY = 200;

  const el = (tag, className, text) => {
    const node = document.createElement(tag);
    if (className) node.className = className;
    if (text != null) node.textContent = text;
    return node;
  };

  const init = (form, index) => {
    const input = form.querySelector('[data-live-input]');
    const box = form.parentElement && form.parentElement.querySelector('[data-live-results]');
    if (!input || !box) return;

    const listId = `live-results-${index}`;
    input.setAttribute('role', 'combobox');
    input.setAttribute('aria-autocomplete', 'list');
    input.setAttribute('aria-expanded', 'false');
    input.setAttribute('aria-controls', listId);

    const status = el('p', 'visually-hidden');
    status.setAttribute('aria-live', 'polite');
    form.appendChild(status);

    let timer = 0;
    let controller = null;
    let options = [];
    let active = -1;
    let shownQuery = '';
    const cache = new Map();

    const open = () => {
      box.hidden = false;
      input.setAttribute('aria-expanded', options.length ? 'true' : 'false');
    };
    const close = () => {
      box.hidden = true;
      input.setAttribute('aria-expanded', 'false');
      setActive(-1);
    };

    const setActive = (i) => {
      options.forEach((o, n) => {
        o.classList.toggle('is-active', n === i);
        o.setAttribute('aria-selected', n === i ? 'true' : 'false');
      });
      active = i;
      if (i >= 0 && options[i]) {
        input.setAttribute('aria-activedescendant', options[i].id);
        options[i].scrollIntoView({ block: 'nearest' });
      } else {
        input.removeAttribute('aria-activedescendant');
      }
    };

    const showMessage = (text) => {
      options = [];
      active = -1;
      box.replaceChildren(el('p', 'live-results__msg', text));
      box.classList.remove('is-loading');
      open();
    };

    const option = (href, className) => {
      const a = el('a', `live-results__item ${className || ''}`.trim());
      a.href = href;
      a.id = `${listId}-opt-${options.length}`;
      a.setAttribute('role', 'option');
      a.setAttribute('aria-selected', 'false');
      a.tabIndex = -1;
      const n = options.length;
      a.addEventListener('mousemove', () => { if (active !== n) setActive(n); });
      options.push(a);
      return a;
    };

    const group = (title, key) => {
      const g = el('div', 'live-results__group');
      g.setAttribute('role', 'group');
      const heading = el('div', 'live-results__group-title', title);
      heading.id = `${listId}-${key}`;
      heading.setAttribute('role', 'presentation');
      g.setAttribute('aria-labelledby', heading.id);
      g.appendChild(heading);
      return g;
    };

    const render = (data, q) => {
      shownQuery = q;
      options = [];
      active = -1;
      input.removeAttribute('aria-activedescendant');
      box.classList.remove('is-loading');

      const products = data.products || [];
      const categories = data.categories || [];
      if (!products.length && !categories.length) {
        showMessage(`No matches for “${q}”. Try a broader word.`);
        status.textContent = 'No matches';
        return;
      }

      const list = el('div', 'live-results__list');
      list.id = listId;
      list.setAttribute('role', 'listbox');
      list.setAttribute('aria-label', 'Search suggestions');
      if (!products.length || !categories.length) list.classList.add('live-results__list--single');

      if (products.length) {
        const g = group('Products', 'products');
        products.forEach((p) => {
          const a = option(p.url);
          const img = el('img', 'live-results__thumb');
          img.src = p.image;
          img.alt = '';
          img.width = 44;
          img.height = 55;
          img.decoding = 'async';
          const text = el('span', 'live-results__text');
          text.append(el('span', 'live-results__meta', p.category), el('span', 'live-results__name', p.name));
          const price = el('span', 'live-results__price');
          if (p.was) {
            const was = el('s', null, p.was);
            price.append(was, el('span', 'live-results__now', p.price));
          } else {
            price.textContent = p.price;
          }
          a.append(img, text, price);
          g.appendChild(a);
        });
        list.appendChild(g);
      }

      if (categories.length) {
        const g = group('Categories', 'categories');
        categories.forEach((c) => {
          const a = option(c.url, 'live-results__item--cat');
          a.append(el('span', 'live-results__name', c.name), el('span', 'live-results__meta', 'Category'));
          g.appendChild(a);
        });
        list.appendChild(g);
      }

      const foot = el('div', 'live-results__foot');
      const all = option(data.seeAllUrl, 'live-results__all');
      all.textContent = data.total > 0 ? `See all ${data.total} ${data.total === 1 ? 'result' : 'results'}` : 'Search all products';
      foot.appendChild(all);
      list.appendChild(foot);

      box.replaceChildren(list);
      open();
      status.textContent = `${data.total} ${data.total === 1 ? 'product' : 'products'} found. Use the arrow keys to browse.`;
    };

    const search = (q) => {
      if (controller) controller.abort();
      if (cache.has(q)) { render(cache.get(q), q); return; }

      controller = new AbortController();
      if (box.hidden || !options.length) showMessage('Searching…');
      else box.classList.add('is-loading');

      fetch(`/search/suggest?q=${encodeURIComponent(q)}`, { signal: controller.signal, headers: { Accept: 'application/json' } })
        .then((r) => (r.ok ? r.json() : Promise.reject(new Error(String(r.status)))))
        .then((data) => {
          cache.set(q, data);
          if (input.value.trim() === q) render(data, q);
        })
        .catch((err) => {
          if (err.name === 'AbortError') return;
          showMessage('Suggestions are not available right now. Press Enter to see all results.');
        });
    };

    input.addEventListener('input', () => {
      clearTimeout(timer);
      const q = input.value.trim();
      if (q.length < MIN_CHARS) {
        if (controller) controller.abort();
        shownQuery = '';
        close();
        return;
      }
      timer = setTimeout(() => search(q), DELAY);
    });

    input.addEventListener('focus', () => {
      const q = input.value.trim();
      if (q.length >= MIN_CHARS && q === shownQuery && box.childElementCount) open();
    });

    input.addEventListener('keydown', (e) => {
      const isOpen = !box.hidden && options.length > 0;
      if (e.key === 'ArrowDown') {
        if (!options.length) return;
        e.preventDefault();
        if (box.hidden) open();
        setActive(active + 1 >= options.length ? 0 : active + 1);
      } else if (e.key === 'ArrowUp') {
        if (!isOpen) return;
        e.preventDefault();
        setActive(active <= 0 ? (active === 0 ? -1 : options.length - 1) : active - 1);
      } else if (e.key === 'Enter') {
        if (isOpen && active >= 0) {
          e.preventDefault();
          window.location.href = options[active].href;
        }
      } else if (e.key === 'Escape') {
        if (!box.hidden) {
          // Close the suggestions first; a second Escape closes the header search panel (site.js).
          e.preventDefault();
          e.stopPropagation();
          close();
        }
      }
    });

    document.addEventListener('click', (e) => {
      if (!box.hidden && !form.contains(e.target) && !box.contains(e.target)) close();
    });
  };

  document.querySelectorAll('[data-live-search]').forEach(init);
})();
