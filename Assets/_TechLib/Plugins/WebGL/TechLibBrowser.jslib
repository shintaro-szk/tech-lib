mergeInto(LibraryManager.library, {
  TechLib_InitFreeClicks: function () {
    var state = window.techLibFreeClick;
    if (!state) {
      state = window.techLibFreeClick = { x: 0, y: 0, pending: 0 };
      var canvas = Module["canvas"] || document.querySelector("#unity-canvas");
      canvas.addEventListener("mousedown", function (e) {
        if (document.pointerLockElement || e.button !== 0) return;
        var r = canvas.getBoundingClientRect();
        state.x = (e.clientX - r.left) / Math.max(1, r.width);
        state.y = (e.clientY - r.top) / Math.max(1, r.height);
        state.pending = 1;
      }, true);
    }
    state.pending = 0;
  },

  TechLib_TakeFreeClick: function () {
    var state = window.techLibFreeClick;
    if (!state || !state.pending) return 0;
    state.pending = 0;
    return 1;
  },

  TechLib_FreeClickX: function () { return window.techLibFreeClick ? window.techLibFreeClick.x : 0; },
  TechLib_FreeClickY: function () { return window.techLibFreeClick ? window.techLibFreeClick.y : 0; },

  TechLib_IsPointerLocked: function () { return document.pointerLockElement ? 1 : 0; },

  TechLib_SetWantPointerLock: function (want) {
    var s = window.techLibLock;
    if (!s) {
      s = window.techLibLock = { want: 0 };
      var canvas = Module["canvas"] || document.querySelector("#unity-canvas");
      canvas.addEventListener("mousedown", function (e) {
        if (!s.want || document.pointerLockElement || e.button !== 0) return;
        try {
          var p = canvas.requestPointerLock();
          if (p && p.catch) p.catch(function () {});
        } catch (err) {}
      });
    }
    s.want = want;
    if (!want && document.pointerLockElement && document.exitPointerLock) {
      try { document.exitPointerLock(); } catch (err) {}
    }
  },

  TechLib_OpenLink: function (urlPtr) {
    var url = UTF8ToString(urlPtr);
    var open = function (u) {
      var w = null;
      try { w = window.open(u, "_blank"); } catch (e) {}
      if (w) { try { w.opener = null; } catch (e) {} }
      return !!w;
    };
    if (open(url)) return;
    window.techLibLinkPending = { url: url, until: Date.now() + 10000 };
    if (window.techLibLinkWatch) return;
    window.techLibLinkWatch = true;
    var handler = function () {
      var p = window.techLibLinkPending;
      window.techLibLinkPending = null;
      if (p && Date.now() < p.until) open(p.url);
    };
    ["pointerup", "touchend", "keyup"].forEach(function (t) { document.addEventListener(t, handler, true); });
  },

  TechLib_CssShortSide: function () {
    return Math.min(window.innerWidth || 0, window.innerHeight || 0);
  },

  TechLib_SetWantFullscreen: function (want, persist) {
    var fs = window.techLibFullscreen || (window.techLibFullscreen = { want: true, enter: function () {} });
    fs.want = !!want;
    if (persist) { try { localStorage.setItem("techlib.fullscreen", want ? "1" : "0"); } catch (e) {} }
    var current = document.fullscreenElement || document.webkitFullscreenElement;
    if (want) { fs.enter(); }
    else if (current) {
      var exit = document.exitFullscreen || document.webkitExitFullscreen;
      if (exit) { try { var p = exit.call(document); if (p && p.catch) p.catch(function () {}); } catch (e) {} }
    }
  }
});
