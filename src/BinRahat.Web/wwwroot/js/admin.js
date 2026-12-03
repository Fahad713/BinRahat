/* Bin Rahat admin: menu on small screens, image uploads, confirmations and small form helpers. */
(() => {
  'use strict';
  const $ = (s, el = document) => el.querySelector(s);
  const $$ = (s, el = document) => Array.from(el.querySelectorAll(s));
  const toast = (m) => window.BinRahat?.showToast?.(m);
  const token = () => $('input[name="__RequestVerificationToken"]')?.value ?? '';

  // ---------- Menu (phones and tablets) ----------
  const side = $('#adm-side');
  const burger = $('[data-admin-menu]');
  const scrim = $('[data-admin-scrim]');
  const setMenu = (open) => {
    if (!side || !burger) return;
    side.classList.toggle('is-open', open);
    burger.setAttribute('aria-expanded', String(open));
    if (scrim) scrim.hidden = !open;
    document.body.classList.toggle('is-locked', open);
    if (open) side.querySelector('a')?.focus();
  };
  burger?.addEventListener('click', () => setMenu(!side.classList.contains('is-open')));
  scrim?.addEventListener('click', () => setMenu(false));
  document.addEventListener('keydown', (e) => { if (e.key === 'Escape' && side?.classList.contains('is-open')) { setMenu(false); burger.focus(); } });
  $('.adm-nav .is-on')?.scrollIntoView({ block: 'center' });

  // ---------- "Are you sure?" on forms with data-confirm ----------
  document.addEventListener('submit', (e) => {
    const form = e.target.closest('form[data-confirm]');
    if (form && !window.confirm(form.dataset.confirm)) e.preventDefault();
  }, true);

  // Buttons that post somewhere else (formaction) can ask too.
  document.addEventListener('click', (e) => {
    const btn = e.target.closest('[data-confirm-click]');
    if (btn && !window.confirm(btn.dataset.confirmClick)) e.preventDefault();
  });

  // ---------- Upload as soon as files are picked ----------
  $('[data-autosubmit]').forEach((input) => input.addEventListener('change', () => {
    if (!input.files?.length) return;
    input.closest('label')?.classList.add('is-loading');
    input.form.submit();
  }));

  // ---------- Busy state on submit ----------
  document.addEventListener('submit', (e) => {
    if (e.defaultPrevented) return;
    const form = e.target;
    if (window.jQuery && window.jQuery(form).valid && !window.jQuery(form).valid()) return;
    form.querySelectorAll('button[type="submit"]').forEach((b) => b.classList.add('is-loading'));
  });

  // ---------- Image fields: upload, preview, remove ----------
  const preview = (field, url) => {
    const box = $('[data-image-preview]', field);
    if (!box) return;
    box.innerHTML = '';
    if (url) {
      const img = document.createElement('img');
      img.src = url; img.alt = '';
      box.appendChild(img);
    } else {
      const span = document.createElement('span');
      span.textContent = 'No image';
      box.appendChild(span);
    }
  };

  $$('[data-image-field]').forEach((field) => {
    const urlInput = $('[data-image-url]', field);
    const fileInput = $('[data-image-file]', field);
    const status = $('[data-image-status]', field);

    urlInput?.addEventListener('change', () => preview(field, urlInput.value.trim()));
    $('[data-image-clear]', field)?.addEventListener('click', () => { urlInput.value = ''; preview(field, ''); });

    fileInput?.addEventListener('change', async () => {
      const file = fileInput.files?.[0];
      if (!file) return;
      if (file.size > 5 * 1024 * 1024) { status.textContent = 'Images must be 5 MB or smaller.'; return; }

      const data = new FormData();
      data.append('file', file);
      data.append('folder', field.dataset.folder || 'content');
      status.textContent = 'Uploading…';
      field.classList.add('is-busy');
      try {
        const res = await fetch('/admin/media/upload', {
          method: 'POST',
          body: data,
          headers: { 'RequestVerificationToken': token(), 'X-Requested-With': 'XMLHttpRequest' }
        });
        const json = await res.json().catch(() => ({}));
        if (!res.ok) throw new Error(json.message || 'Upload failed. Please try again.');
        urlInput.value = json.url;
        preview(field, json.url);
        status.textContent = 'Uploaded. Save the form to keep it.';
      } catch (err) {
        status.textContent = err.message;
      } finally {
        field.classList.remove('is-busy');
        fileInput.value = '';
      }
    });
  });

  // ---------- Colour fields: live swatch ----------
  $$('[data-color-field]').forEach((field) => {
    const input = $('input', field);
    const dot = $('.af-color__dot', field);
    input?.addEventListener('input', () => { dot.style.background = /^#[0-9a-f]{3,8}$/i.test(input.value) ? input.value : 'transparent'; });
  });

  // ---------- Product options: add a preset line ----------
  const optionsBox = $('[data-options-text]');
  $$('[data-option-preset]').forEach((btn) => btn.addEventListener('click', () => {
    if (!optionsBox) return;
    const line = btn.dataset.optionPreset;
    const name = line.split(':')[0].trim().toLowerCase();
    const lines = optionsBox.value.split('\n').filter((l) => l.trim() !== '');
    const at = lines.findIndex((l) => l.split(':')[0].trim().toLowerCase() === name);
    if (at >= 0) lines[at] = line; else lines.push(line);
    optionsBox.value = lines.join('\n');
    optionsBox.focus();
    toast(`${line.split(':')[0]} added. Save the options to build the variants.`);
  }));

  // ---------- Variants table: fill a column ----------
  $$('[data-fill-column]').forEach((btn) => btn.addEventListener('click', () => {
    const col = btn.dataset.fillColumn;
    const source = $(`[data-fill-source="${col}"]`);
    if (!source || source.value === '') { source?.focus(); return; }
    $$(`[data-col="${col}"]`).forEach((input) => { input.value = source.value; });
    toast('Filled in. Save the variants to keep it.');
  }));

  // ---------- Copy buttons (e.g. a password reset link) ----------
  $$('[data-copy]').forEach((btn) => btn.addEventListener('click', async () => {
    try { await navigator.clipboard.writeText(btn.dataset.copy); toast('Copied.'); } catch { /* ignore */ }
  }));

  // ---------- Print (invoice) ----------
  $$('[data-print]').forEach((btn) => btn.addEventListener('click', () => window.print()));
})();
