// Browser helpers for the web build of Tech Library.
// While the game asks for a mouse lock, Unity does not report where a free (unlocked) pointer clicks.
// These functions record such clicks, so the game can test them against the PAUSE button.
mergeInto(LibraryManager.library, {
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
  TechLib_FreeClickY: function () { return window.techLibFreeClick ? window.techLibFreeClick.y : 0; }
});
