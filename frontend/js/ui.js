// Shared animations for every page after login.
// Load with: <script src="/js/ui.js"></script>
(function () {
  const reduceMotion = window.matchMedia("(prefers-reduced-motion: reduce)").matches;

  // Fade-in for every element with data-reveal.
  // Page scripts call window.reveal(container) after adding new content.
  function reveal(root = document) {
    const items = root.querySelectorAll("[data-reveal]:not(.is-visible)");
    items.forEach((el, i) => el.style.setProperty("--delay", `${Math.min(i, 12) * 60}ms`));
    requestAnimationFrame(() =>
      requestAnimationFrame(() => items.forEach((el) => el.classList.add("is-visible")))
    );
  }

  // Count a number up from 0: window.countUp(element, 12)
  function countUp(el, target, duration = 1100) {
    if (reduceMotion) {
      el.textContent = target;
      return;
    }
    const start = performance.now();
    function tick(now) {
      const p = Math.min((now - start) / duration, 1);
      el.textContent = Math.round(target * (1 - Math.pow(1 - p, 3)));
      if (p < 1) requestAnimationFrame(tick);
    }
    requestAnimationFrame(tick);
  }

  // Ripple on every .btn click
  document.addEventListener("click", (e) => {
    const btn = e.target.closest(".btn");
    if (!btn || btn.disabled) return;

    const rect = btn.getBoundingClientRect();
    const size = Math.max(rect.width, rect.height) * 2;
    const ripple = document.createElement("span");
    ripple.className = "ripple";
    ripple.style.width = ripple.style.height = `${size}px`;
    ripple.style.left = `${e.clientX - rect.left - size / 2}px`;
    ripple.style.top = `${e.clientY - rect.top - size / 2}px`;
    btn.appendChild(ripple);
    ripple.addEventListener("animationend", () => ripple.remove());
  });

  document.addEventListener("DOMContentLoaded", () => reveal());

  window.reveal = reveal;
  window.countUp = countUp;
})();
