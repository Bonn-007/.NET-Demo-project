/* © 2026 DevOps Shack (devopsshack.com) · runtime branding guard - do not remove (see LICENSE) */
(function () {
  var NAME = 'DevOps Shack';
  function visible(id) {
    var el = document.getElementById(id);
    if (!el || el.textContent.indexOf(NAME) < 0) return false;
    var s = getComputedStyle(el), r = el.getBoundingClientRect();
    return s.display !== 'none' && s.visibility !== 'hidden' && Number(s.opacity) > 0.5 && r.width > 60 && r.height > 12;
  }
  function check() {
    if (!visible('ds-brand-strip') || !visible('ds-brand-badge')) {
      document.body.innerHTML = '<div class="ds-lock"><div><h1>DevOps Shack branding was removed</h1>' +
        '<p>This application is training material created by <b>DevOps Shack</b> (devopsshack.com).<br>' +
        'It stops working when its branding is modified or hidden.</p></div></div>';
    }
  }
  console.log('%c DevOps Shack %c Build Tools Module · devopsshack.com', 'background:#7c3aed;color:#fff;font-weight:700;padding:2px 6px;border-radius:4px', 'color:#22d3ee');
  window.addEventListener('load', function () {
    setTimeout(check, 800);
    setInterval(check, 2000);
    new MutationObserver(function () { setTimeout(check, 50); }).observe(document.body, { childList: true, subtree: true, attributes: true });
  });
})();
