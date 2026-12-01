// Browser helpers for the web build of Tech Library (see Assets/_TechLib/Scripts/Core/Browser.cs).
mergeInto(LibraryManager.library, {
  // ---------- free clicks ----------
  // While the game asks for a mouse lock, Unity does not report where a free (unlocked) pointer clicks.
  // These functions record such clicks, so the game can test them against the PAUSE button.

  // Starts recording mouse clicks that happen while the pointer is free. Safe to call again.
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

  // 1 once for each recorded free click, else 0.
  TechLib_TakeFreeClick: function () {
    var state = window.techLibFreeClick;
    if (!state || !state.pending) return 0;
    state.pending = 0;
    return 1;
  },

  // Position of the last free click: 0 to 1 from the left edge, and 0 to 1 from the top edge.
  TechLib_FreeClickX: function () { return window.techLibFreeClick ? window.techLibFreeClick.x : 0; },
  TechLib_FreeClickY: function () { return window.techLibFreeClick ? window.techLibFreeClick.y : 0; },

  // ---------- mouse lock ----------

  // 1 while the mouse is locked to the game canvas.
  TechLib_IsPointerLocked: function () { return document.pointerLockElement ? 1 : 0; },

  // The game wants the mouse locked. The next mouse press on the game canvas asks the browser for the lock.
  // want 0 (a pop-up or the Pause menu is open) also releases the lock at once, so the cursor shows.
  // In fullscreen the Keyboard Lock (index.html) sends Esc to the game, and then the browser itself
  // does not release the mouse, so the game must do it.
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

  // ---------- links ----------

  // Opens a web address in a new tab. If a pop-up blocker stops it, the address opens on the next
  // click, tap or key press (a real user action, which the browser always allows).
  TechLib_OpenLink: function (urlPtr) {
    var url = UTF8ToString(urlPtr);
    var open = function (u) {
      var w = null;
      try { w = window.open(u, "_blank"); } catch (e) {}
      if (w) { try { w.opener = null; } catch (e) {} }   // the new tab cannot reach back into the game
      return !!w;
    };
    if (open(url)) return;
    // blocked: keep it for 10 seconds and open it on the next real user action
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

  // ---------- page size ----------

  // The short side of the visible page in CSS pixels.
  TechLib_CssShortSide: function () {
    return Math.min(window.innerWidth || 0, window.innerHeight || 0);
  },

  // ---------- fullscreen (whole page, see index.html) ----------

  // want: 1 = fullscreen, 0 = windowed. persist: 1 = remember for the next visit.
  // Turning it on also tries at once: right after a tap the browser still allows it.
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
