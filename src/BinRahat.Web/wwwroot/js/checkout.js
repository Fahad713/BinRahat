/* Checkout: three steps with per-step validation, the folding order summary, and the text-message code page.
   Progressive enhancement: without JavaScript the checkout is one long form and everything still works. */
(() => {
  'use strict';

  const $ = (sel, root = document) => root.querySelector(sel);
  const $$ = (sel, root = document) => Array.from(root.querySelectorAll(sel));
  const reducedMotion = window.matchMedia('(prefers-reduced-motion: reduce)');
  const hasValidator = () => !!(window.jQuery && window.jQuery.fn && window.jQuery.fn.valid);

  /* ---------- Steps ---------- */
  const form = $('[data-co-form]');
  if (form) {
    const steps = $$('[data-co-step]', form);
    const indicator = $('[data-co-steps]');
    const tabs = $$('[data-co-step-tab]');
    const last = steps.length;
    let current = 1;
    let reached = 1;

    const stepEl = (n) => steps[n - 1];
    const fieldsOf = (step) => $$('input:not([type=hidden]), select, textarea', step);

    const validateStep = (n) => {
      if (!hasValidator()) return true;
      let ok = true;
      let firstBad = null;
      for (const field of fieldsOf(stepEl(n))) {
        if (!window.jQuery(field).valid()) {
          ok = false;
          firstBad = firstBad || field;
        }
      }
      if (firstBad) firstBad.focus();
      return ok;
    };

    const fillReview = () => {
      const review = $('[data-co-review]', form);
      const text = $('[data-co-review-text]', form);
      if (!review || !text) return;
      const value = (name) => (form.elements[name] && form.elements[name].value || '').trim();
      const place = [value('Form.City'), value('Form.Province'), value('Form.PostalCode')].filter(Boolean).join(', ');
      const lines = [
        value('Form.FullName'),
        [value('Form.AddressLine1'), value('Form.AddressLine2')].filter(Boolean).join(', '),
        place,
        value('Form.Phone')
      ].filter(Boolean);
      text.textContent = lines.join('\n');
      review.hidden = lines.length === 0;
    };

    const updateTabs = () => {
      tabs.forEach((tab, i) => {
        const n = i + 1;
        const button = $('button', tab);
        tab.classList.toggle('is-current', n === current);
        tab.classList.toggle('is-done', n < current || (n <= reached && n !== current));
        if (button) {
          button.disabled = n > reached;
          if (n === current) button.setAttribute('aria-current', 'step');
          else button.removeAttribute('aria-current');
        }
      });
    };

    const show = (n, { focus = true } = {}) => {
      if (n < 1 || n > last) return;
      const back = n < current;
      current = n;
      steps.forEach((step, i) => {
        const on = i + 1 === n;
        step.hidden = !on;
        step.classList.remove('is-entering', 'is-back');
        if (on && focus && !reducedMotion.matches) {
          void step.offsetWidth; // restart the animation
          step.classList.add('is-entering');
          if (back) step.classList.add('is-back');
        }
      });
      if (n === 2) fillReview();
      updateTabs();

      if (focus) {
        const heading = $('h2', stepEl(n));
        if (heading) {
          heading.setAttribute('tabindex', '-1');
          heading.focus({ preventScroll: true });
        }
        const top = (indicator || form).getBoundingClientRect().top;
        if (top < 0 || top > window.innerHeight * 0.5) {
          (indicator || form).scrollIntoView({ behavior: reducedMotion.matches ? 'auto' : 'smooth', block: 'start' });
        }
      }
    };

    // Switch the long form into steps.
    form.classList.add('is-stepped');
    if (indicator) indicator.hidden = false;
    $$('[data-co-nav]', form).forEach((el) => { el.hidden = false; });

    form.addEventListener('click', (event) => {
      const next = event.target.closest('[data-co-next]');
      const prev = event.target.closest('[data-co-back]');
      const go = event.target.closest('[data-co-goto]');
      if (next) {
        if (validateStep(current)) {
          reached = Math.max(reached, current + 1);
          show(current + 1);
        }
      } else if (prev) {
        show(current - 1);
      } else if (go) {
        const n = Number(go.dataset.coGoto);
        if (n <= reached) show(n);
      }
    });

    if (indicator) {
      indicator.addEventListener('click', (event) => {
        const go = event.target.closest('[data-co-goto]');
        if (!go || go.disabled) return;
        const n = Number(go.dataset.coGoto);
        if (n < current || n <= reached) show(n);
      });
    }

    // Enter in a text field moves to the next step instead of submitting early.
    form.addEventListener('keydown', (event) => {
      if (event.key !== 'Enter' || current === last) return;
      const target = event.target;
      if (target.tagName === 'TEXTAREA' || target.tagName === 'BUTTON') return;
      event.preventDefault();
      const next = $('[data-co-next]', stepEl(current));
      if (next) next.click();
    });

    // Once the form validates, show that the order is on its way and block a double submit.
    form.addEventListener('submit', (event) => {
      if (hasValidator() && !window.jQuery(form).valid()) return;
      const submit = $('[data-co-submit]', form);
      if (submit) {
        if (submit.classList.contains('is-loading')) { event.preventDefault(); return; }
        submit.classList.add('is-loading');
        submit.textContent = 'Placing your order...';
      }
    });

    // After a failed post, open the step with the first problem (summary errors are about payment or the cart).
    const hasErrors = !!$('.validation-summary-errors', form);
    const firstWithError = steps.findIndex((step) => $('.field-validation-error, .input-validation-error', step));
    let start = 1;
    if (firstWithError >= 0) start = firstWithError + 1;
    else if (hasErrors) start = last;
    if (hasErrors || firstWithError >= 0) reached = last;
    show(start, { focus: false });
    if (firstWithError >= 0) {
      const bad = $('.input-validation-error', stepEl(start));
      if (bad) bad.focus();
    }
  }

  /* ---------- Order summary: open on wide screens, folded on phones ---------- */
  const summary = $('[data-co-summary]');
  if (summary) {
    const narrow = window.matchMedia('(max-width: 960px)');
    const sync = () => { summary.open = !narrow.matches; };
    sync();
    narrow.addEventListener('change', sync);
    // On wide screens the summary stays open (it is a plain heading there).
    summary.addEventListener('toggle', () => { if (!narrow.matches && !summary.open) summary.open = true; });
  }

  /* ---------- Text-message code ---------- */
  const otpInput = $('[data-otp-input]');
  if (otpInput) {
    const otpForm = otpInput.form;
    const length = Number(otpInput.getAttribute('maxlength')) || 6;
    let submitted = false;

    otpInput.addEventListener('input', () => {
      const digits = otpInput.value.replace(/\D/g, '').slice(0, length);
      if (digits !== otpInput.value) otpInput.value = digits;
      // Typed, pasted or filled in by the phone: send it straight away.
      if (digits.length === length && !submitted) {
        if (hasValidator() && !window.jQuery(otpForm).valid()) return;
        submitted = true;
        otpForm.requestSubmit ? otpForm.requestSubmit() : otpForm.submit();
      }
    });

    otpForm.addEventListener('submit', () => {
      const button = $('button[type=submit]', otpForm);
      if (button) {
        button.classList.add('is-loading');
        button.textContent = 'Checking...';
      }
    });
  }

  const resend = $('[data-otp-resend]');
  if (resend) {
    const countdown = $('[data-otp-countdown]');
    let left = Number(resend.dataset.resendAfter) || 0;
    const format = (s) => `${Math.floor(s / 60)}:${String(s % 60).padStart(2, '0')}`;
    const tick = () => {
      if (left <= 0) {
        resend.disabled = false;
        if (countdown) countdown.textContent = '';
        return;
      }
      resend.disabled = true;
      if (countdown) countdown.textContent = `You can ask again in ${format(left)}`;
      left -= 1;
      setTimeout(tick, 1000);
    };
    tick();
    resend.form.addEventListener('submit', () => { resend.disabled = true; });
  }
})();
