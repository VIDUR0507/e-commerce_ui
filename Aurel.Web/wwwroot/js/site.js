(function () {
  'use strict';
  var reduce = window.matchMedia && window.matchMedia('(prefers-reduced-motion: reduce)').matches;
  document.documentElement.classList.add('js');

  // Mobile navigation
  var navBtn = document.querySelector('[data-nav-toggle]');
  var nav = document.getElementById('primary-nav');
  if (navBtn && nav) navBtn.addEventListener('click', function () {
    var open = nav.classList.toggle('open');
    navBtn.setAttribute('aria-expanded', String(open));
  });

  // Mobile filter sheet
  var filters = document.getElementById('filters');
  document.querySelectorAll('[data-filter-toggle]').forEach(function (b) {
    b.addEventListener('click', function () {
      if (!filters) return;
      var open = filters.classList.toggle('open');
      document.querySelectorAll('[data-filter-toggle][aria-expanded]').forEach(function (x) { x.setAttribute('aria-expanded', String(open)); });
    });
  });
  if (filters) filters.addEventListener('click', function (e) { if (e.target === filters) filters.classList.remove('open'); });

  // Auto-submit selects / quantity inputs (forms still work with a normal button without JS)
  document.querySelectorAll('[data-autosubmit]').forEach(function (el) {
    el.addEventListener('change', function () { if (el.form) el.form.submit(); });
  });

  // Quantity steppers
  document.querySelectorAll('.stepper').forEach(function (s) {
    var input = s.querySelector('input');
    s.querySelectorAll('button[data-step]').forEach(function (b) {
      b.addEventListener('click', function () {
        var min = input.min === '' ? 1 : parseInt(input.min, 10);
        var max = input.max === '' ? 99 : parseInt(input.max, 10);
        var v = (parseInt(input.value, 10) || min) + parseInt(b.dataset.step, 10);
        input.value = Math.min(max, Math.max(min, v));
        input.dispatchEvent(new Event('change', { bubbles: true }));
      });
    });
  });

  // Section reveal
  var items = document.querySelectorAll('.reveal');
  if (!('IntersectionObserver' in window) || reduce) {
    items.forEach(function (i) { i.classList.add('in'); });
  } else {
    var io = new IntersectionObserver(function (entries) {
      entries.forEach(function (e) { if (e.isIntersecting) { e.target.classList.add('in'); io.unobserve(e.target); } });
    }, { threshold: 0.12 });
    items.forEach(function (i) { io.observe(i); });
  }

  // Product viewer: drag-to-rotate / zoom over the illustration.
  // Swap the contents of [data-viewer-stage] for a Three.js canvas that loads the GLB named in data-model
  // (keep this as the static fallback when the model is missing or WebGL is unavailable).
  document.querySelectorAll('[data-viewer]').forEach(function (viewer) {
    var stage = viewer.querySelector('[data-viewer-stage]');
    var art = stage && stage.querySelector('svg');
    if (!art) return;
    var rotY = 0, rotX = 0, zoom = 1, dragging = false, sx = 0, sy = 0, bx = 0, by = 0;
    function apply() {
      art.style.transform = 'rotateY(' + rotY + 'deg) rotateX(' + rotX + 'deg) scale(' + zoom + ')';
    }
    function clamp(v, a, b) { return Math.min(b, Math.max(a, v)); }
    viewer.addEventListener('pointerdown', function (e) {
      if (e.target.closest('button')) return;
      dragging = true; sx = e.clientX; sy = e.clientY; bx = rotY; by = rotX;
      viewer.setPointerCapture(e.pointerId);
    });
    viewer.addEventListener('pointermove', function (e) {
      if (!dragging) return;
      rotY = clamp(bx + (e.clientX - sx) * 0.35, -45, 45);
      rotX = clamp(by - (e.clientY - sy) * 0.2, -18, 18);
      apply();
    });
    function end() { dragging = false; }
    viewer.addEventListener('pointerup', end);
    viewer.addEventListener('pointercancel', end);
    viewer.addEventListener('wheel', function (e) {
      if (!e.ctrlKey) return; // never hijack normal page scrolling
      e.preventDefault();
      zoom = clamp(zoom - e.deltaY * 0.002, 0.8, 1.8); apply();
    }, { passive: false });
    viewer.addEventListener('keydown', function (e) {
      var k = e.key;
      if (k === 'ArrowLeft') rotY = clamp(rotY - 8, -45, 45);
      else if (k === 'ArrowRight') rotY = clamp(rotY + 8, -45, 45);
      else if (k === '+' || k === '=') zoom = clamp(zoom + 0.1, 0.8, 1.8);
      else if (k === '-') zoom = clamp(zoom - 0.1, 0.8, 1.8);
      else if (k === '0') { rotY = 0; rotX = 0; zoom = 1; }
      else return;
      e.preventDefault(); apply();
    });
    viewer.querySelectorAll('[data-viewer-zoom]').forEach(function (b) {
      b.addEventListener('click', function () { zoom = clamp(zoom + parseInt(b.dataset.viewerZoom, 10) * 0.15, 0.8, 1.8); apply(); });
    });
    var reset = viewer.querySelector('[data-viewer-reset]');
    if (reset) reset.addEventListener('click', function () { rotY = 0; rotX = 0; zoom = 1; apply(); });
  });

  // Finish selector recolours the viewer and updates the label
  var finishInputs = document.querySelectorAll('input[name="finish"][data-hex]');
  finishInputs.forEach(function (i) {
    i.addEventListener('change', function () {
      var art = document.querySelector('[data-viewer] svg');
      if (art) art.style.setProperty('--finish', i.dataset.hex);
      var label = document.querySelector('[data-finish-label]');
      if (label) label.textContent = i.value;
    });
  });
})();

// ===== Motion layer =====
(function () {
  'use strict';
  var reduce = window.matchMedia && window.matchMedia('(prefers-reduced-motion: reduce)').matches;
  var fine = window.matchMedia && window.matchMedia('(hover: hover) and (pointer: fine)').matches;

  // Scroll progress + header hide/show
  var bar = document.createElement('div'); bar.className = 'progress'; bar.setAttribute('aria-hidden', 'true'); document.body.appendChild(bar);
  var header = document.querySelector('.site-header'); var lastY = window.scrollY, ticking = false;
  function onScroll() {
    var y = window.scrollY, h = document.documentElement.scrollHeight - window.innerHeight;
    bar.style.width = (h > 0 ? (y / h) * 100 : 0) + '%';
    if (header) {
      header.classList.toggle('scrolled', y > 20);
      if (!reduce) header.classList.toggle('hide', y > lastY && y > 160 && !(document.getElementById('primary-nav') || {}).classList.contains('open'));
    }
    lastY = y; ticking = false;
  }
  window.addEventListener('scroll', function () { if (!ticking) { ticking = true; requestAnimationFrame(onScroll); } }, { passive: true });
  onScroll();

  // Hero parallax follows the pointer
  var hero = document.querySelector('[data-hero]'), vis = document.querySelector('[data-parallax]');
  if (hero && vis && fine && !reduce) {
    hero.addEventListener('pointermove', function (e) {
      var r = hero.getBoundingClientRect();
      var x = (e.clientX - r.left) / r.width - 0.5, y = (e.clientY - r.top) / r.height - 0.5;
      vis.style.transform = 'translate3d(' + (x * -22) + 'px,' + (y * -16) + 'px,0) rotate(' + (x * 2) + 'deg)';
    });
    hero.addEventListener('pointerleave', function () { vis.style.transform = ''; });
  }

  // Collection index: floating preview follows the cursor
  document.querySelectorAll('[data-work-list]').forEach(function (list) {
    if (!fine || reduce) return;
    list.querySelectorAll('.work-row').forEach(function (row) {
      var thumb = row.querySelector('.work-thumb');
      row.addEventListener('pointerenter', function () { row.classList.add('hovering'); });
      row.addEventListener('pointerleave', function () { row.classList.remove('hovering'); });
      row.addEventListener('pointermove', function (e) {
        if (!thumb) return;
        thumb.style.setProperty('--x', Math.min(e.clientX + 24, window.innerWidth - 270) + 'px');
        thumb.style.setProperty('--y', Math.min(e.clientY - 120, window.innerHeight - 280) + 'px');
      });
    });
  });

  // Product photo gallery
  document.querySelectorAll('[data-gallery]').forEach(function (g) {
    var main = g.querySelector('[data-gallery-main]');
    g.querySelectorAll('[data-gallery-thumb]').forEach(function (t) {
      t.addEventListener('click', function () {
        g.querySelectorAll('[data-gallery-thumb]').forEach(function (x) { x.classList.remove('active'); });
        t.classList.add('active'); main.classList.add('swap');
        setTimeout(function () { main.src = t.dataset.galleryThumb; main.classList.remove('swap'); }, reduce ? 0 : 200);
      });
    });
  });

  // Bag counter bump after adding an item
  if (document.querySelector('.toast')) { var c = document.querySelector('.bag-count'); if (c && !reduce) c.classList.add('bump'); }
})();



// ===== Best Sellers 3D Perspective Showcase =====
(function () {
    'use strict';
    var root = document.querySelector('[data-showcase]');
    if (!root) return;

    var slides = Array.prototype.slice.call(root.querySelectorAll('.showcase-slide'));
    var bgs = Array.prototype.slice.call(root.querySelectorAll('.showcase-bg-layer'));
    var counter = root.querySelector('[data-showcase-counter]');
    var prevBtn = root.querySelector('[data-showcase-prev]');
    var nextBtn = root.querySelector('[data-showcase-next]');
    var total = slides.length;
    if (!total) return;

    var active = 0;

    function render(index) {
        active = ((index % total) + total) % total;
        var prevIdx = (active - 1 + total) % total;
        var nextIdx = (active + 1) % total;

        slides.forEach(function (slide, i) {
            slide.classList.remove('is-active', 'is-prev', 'is-next', 'is-hidden');
            if (i === active) slide.classList.add('is-active');
            else if (i === prevIdx) slide.classList.add('is-prev');
            else if (i === nextIdx) slide.classList.add('is-next');
            else slide.classList.add('is-hidden');
        });

        bgs.forEach(function (bg, i) {
            bg.classList.toggle('is-active', i === active);
        });

        if (counter) {
            var cur = active + 1 < 10 ? '0' + (active + 1) : String(active + 1);
            var max = total < 10 ? '0' + total : String(total);
            counter.textContent = cur + ' / ' + max;
        }
    }

    if (prevBtn) {
        prevBtn.addEventListener('click', function (e) {
            e.preventDefault();
            render(active - 1);
        });
    }

    if (nextBtn) {
        nextBtn.addEventListener('click', function (e) {
            e.preventDefault();
            render(active + 1);
        });
    }

    slides.forEach(function (slide, i) {
        slide.addEventListener('click', function (e) {
            if (slide.classList.contains('is-prev') || slide.classList.contains('is-next')) {
                e.preventDefault();
                render(i);
            }
        });
    });

    render(0);
})();


// ===== Ambient Cursor Light =====
(function () {
    'use strict';
    var reduce = window.matchMedia && window.matchMedia('(prefers-reduced-motion: reduce)').matches;
    var fine = window.matchMedia && window.matchMedia('(hover: hover) and (pointer: fine)').matches;
    if (reduce || !fine) return;

    var light = document.createElement('div');
    light.className = 'cursor-light';
    light.setAttribute('aria-hidden', 'true');
    document.body.appendChild(light);

    var radius = 170; // Half of 340px width/height
    var targetX = -999, targetY = -999;
    var currentX = -999, currentY = -999;
    var active = false;

    document.addEventListener('pointermove', function (e) {
        targetX = e.clientX - radius;
        targetY = e.clientY - radius;
        if (!active) {
            currentX = targetX;
            currentY = targetY;
            active = true;
            light.classList.add('is-visible');
        }
    }, { passive: true });

    document.addEventListener('mouseleave', function () {
        active = false;
        light.classList.remove('is-visible');
    });

    function tick() {
        if (active) {
            currentX += (targetX - currentX) * 0.18;
            currentY += (targetY - currentY) * 0.18;
            light.style.transform = 'translate3d(' + currentX.toFixed(1) + 'px,' + currentY.toFixed(1) + 'px,0)';
        }
        requestAnimationFrame(tick);
    }
    requestAnimationFrame(tick);
})();