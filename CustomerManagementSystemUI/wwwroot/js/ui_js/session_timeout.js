(function () {
    const WARNING_AFTER = 10 * 60 * 1000; // 10 minutes inactivity
    const SESSION_DURATION = 60 * 60 * 1000; // 60 minutes total

    const LAST_ACTIVITY_KEY = "cmsLastActivity";
    const SESSION_START_KEY = "cmsSessionStart";

    const modal = document.getElementById("sessionWarningModal");
    const countdown = document.getElementById("sessionCountdown");
    const continueButton = document.getElementById("continueSessionBtn");
    const logoutForm = document.getElementById("autoLogoutForm");

    if (!modal || !countdown || !logoutForm) {
        return;
    }

    let logoutStarted = false;
    let lastActivity = Number(localStorage.getItem(LAST_ACTIVITY_KEY));
    let sessionStart = Number(localStorage.getItem(SESSION_START_KEY));

    // First authenticated page load
    if (!sessionStart || Number.isNaN(sessionStart)) {
        sessionStart = Date.now();
        localStorage.setItem(SESSION_START_KEY, sessionStart);
    }

    if (!lastActivity || Number.isNaN(lastActivity)) {
        lastActivity = Date.now();
        localStorage.setItem(LAST_ACTIVITY_KEY, lastActivity);
    }

    function logoutAutomatically() {
        if (logoutStarted) return;

        logoutStarted = true;

        localStorage.removeItem(LAST_ACTIVITY_KEY);
        localStorage.removeItem(SESSION_START_KEY);

        logoutForm.submit();
    }

    function hideWarning() {
        modal.style.display = "none";
    }

    function registerActivity() {
        if (logoutStarted) return;

        lastActivity = Date.now();
        localStorage.setItem(LAST_ACTIVITY_KEY, lastActivity);

        hideWarning();
    }

    function formatTime(milliseconds) {
        const totalSeconds = Math.max(
            0,
            Math.floor(milliseconds / 1000)
        );

        const hours = Math.floor(totalSeconds / 3600);
        const minutes = Math.floor((totalSeconds % 3600) / 60);
        const seconds = totalSeconds % 60;

        return [
            String(hours).padStart(2, "0"),
            String(minutes).padStart(2, "0"),
            String(seconds).padStart(2, "0")
        ].join(":");
    }

    function checkSession() {
        if (logoutStarted) return;

        const now = Date.now();

        // Fixed 60-minute session limit
        const sessionElapsed = now - sessionStart;
        const sessionRemaining = SESSION_DURATION - sessionElapsed;

        if (sessionRemaining <= 0) {
            logoutAutomatically();
            return;
        }

        // Inactivity warning after 10 minutes
        const idleTime = now - lastActivity;

        if (idleTime >= WARNING_AFTER) {
            modal.style.display = "flex";
            countdown.textContent = formatTime(sessionRemaining);
        } else {
            hideWarning();
        }
    }

    // User activity events
    const activityEvents = [
        "mousemove",
        "mousedown",
        "keydown",
        "scroll",
        "touchstart",
        "click"
    ];

    activityEvents.forEach(function (eventName) {
        document.addEventListener(eventName, registerActivity, {
            passive: true
        });
    });

    continueButton.addEventListener("click", registerActivity);

    // Sync activity between multiple tabs
    window.addEventListener("storage", function (event) {
        if (event.key === LAST_ACTIVITY_KEY && event.newValue) {
            lastActivity = Number(event.newValue);
            hideWarning();
            checkSession();
        }
    });

    // Check when user returns to the tab
    document.addEventListener("visibilitychange", function () {
        if (!document.hidden) {
            checkSession();
        }
    });

    // Check every second
    checkSession();
    setInterval(checkSession, 1000);
})();