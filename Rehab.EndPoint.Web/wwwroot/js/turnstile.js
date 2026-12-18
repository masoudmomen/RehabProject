// Cloudflare Turnstile (explicit rendering) for static SSR forms.
// Markup: <div class="rn-turnstile" data-sitekey="..." data-action="contact"></div> inside a <form>.
// Turnstile adds a hidden input named "cf-turnstile-response" to that form; the server verifies it.
(function () {
    var SCRIPT_URL = "https://challenges.cloudflare.com/turnstile/v0/api.js?render=explicit&onload=rnTurnstileOnLoad";
    var SELECTOR = ".rn-turnstile[data-sitekey]";
    var widgets = new Map(); // widgetId -> container element
    var scriptRequested = false;
    var whenLoaded = []; // callbacks waiting for Cloudflare's api.js

    function hasContainers() {
        return document.querySelector(SELECTOR) !== null;
    }

    function loadScript() {
        if (scriptRequested) return;
        scriptRequested = true;
        var s = document.createElement("script");
        s.src = SCRIPT_URL;
        s.async = true;
        document.head.appendChild(s);
    }

    function renderAll() {
        if (!hasContainers()) return;
        if (!window.turnstile) { loadScript(); return; } // rnTurnstileOnLoad calls renderAll again

        // Forget widgets whose containers were removed by navigation.
        widgets.forEach(function (el, id) {
            if (!el.isConnected) {
                try { window.turnstile.remove(id); } catch (e) { /* already gone */ }
                widgets.delete(id);
            }
        });

        document.querySelectorAll(SELECTOR).forEach(function (el) {
            var existingId = null;
            widgets.forEach(function (container, id) { if (container === el) existingId = id; });
            if (existingId && el.childElementCount > 0) return; // widget still live

            if (existingId) {
                // Blazor's DOM merge emptied the container: drop the stale widget and render a new one.
                try { window.turnstile.remove(existingId); } catch (e) { /* already gone */ }
                widgets.delete(existingId);
            }

            var id = window.turnstile.render(el, {
                sitekey: el.dataset.sitekey,
                action: el.dataset.action || undefined
            });
            if (id) widgets.set(id, el);
        });
    }

    window.rnTurnstileOnLoad = function () {
        renderAll();
        whenLoaded.splice(0).forEach(function (fn) { fn(); });
    };

    function whenReady(fn) {
        if (window.turnstile) { fn(); return; }
        whenLoaded.push(fn);
        loadScript();
    }

    // Interactive (Blazor Server) components: the component renders/resets/removes its own widget
    // and receives the token through its [JSInvokable] SetTurnstileToken(string? token).
    // Their containers have no data-sitekey, so renderAll never touches them.
    window.rnTurnstile = {
        render: function (el, sitekey, action, dotNetRef) {
            return new Promise(function (resolve) {
                whenReady(function () {
                    if (!el || !el.isConnected || !sitekey) { resolve(null); return; }
                    var send = function (token) {
                        dotNetRef.invokeMethodAsync("SetTurnstileToken", token).catch(function () { /* component gone */ });
                    };
                    var id = window.turnstile.render(el, {
                        sitekey: sitekey,
                        action: action || undefined,
                        callback: function (token) { send(token); },
                        "expired-callback": function () { send(null); },
                        "timeout-callback": function () { send(null); },
                        "error-callback": function () { send(null); }
                    });
                    resolve(id || null);
                });
            });
        },
        reset: function (id) {
            if (id && window.turnstile) { try { window.turnstile.reset(id); } catch (e) { /* already gone */ } }
        },
        remove: function (id) {
            if (id && window.turnstile) { try { window.turnstile.remove(id); } catch (e) { /* already gone */ } }
        }
    };

    if (document.readyState === "loading") {
        document.addEventListener("DOMContentLoaded", renderAll);
    } else {
        renderAll();
    }
    // Blazor enhanced navigation swaps page content without a full load.
    if (window.Blazor && window.Blazor.addEventListener) {
        window.Blazor.addEventListener("enhancedload", renderAll);
    }
})();
