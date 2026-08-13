(function () {
    const el = document.getElementById('licenseCountdown');
    if (!el) return;

    const expiry = new Date(el.dataset.expiry).getTime();
    const RING_CIRCUMFERENCE = 439.8;
    const WARNING_WINDOW_DAYS = 30; // ring is "full" at 30+ days remaining

    const ringEl = document.getElementById('lcRingProgress');
    const daysBigEl = document.getElementById('lcDaysBig');
    const hoursEl = document.getElementById('lcHours');
    const minutesEl = document.getElementById('lcMinutes');
    const secondsEl = document.getElementById('lcSeconds');

    function pad(n) {
        return n.toString().padStart(2, '0');
    }

    function tick() {
        const now = Date.now();
        let diff = expiry - now;

        if (diff <= 0) {
            daysBigEl.textContent = '0';
            hoursEl.textContent = '00';
            minutesEl.textContent = '00';
            secondsEl.textContent = '00';
            ringEl.style.strokeDashoffset = RING_CIRCUMFERENCE;
            el.classList.add('lc-critical');
            return;
        }

        const days = Math.floor(diff / 86400000);
        const hours = Math.floor((diff % 86400000) / 3600000);
        const minutes = Math.floor((diff % 3600000) / 60000);
        const seconds = Math.floor((diff % 60000) / 1000);

        daysBigEl.textContent = days;
        hoursEl.textContent = pad(hours);
        minutesEl.textContent = pad(minutes);
        secondsEl.textContent = pad(seconds);

        const remainingDaysFraction = Math.min(1, (diff / 86400000) / WARNING_WINDOW_DAYS);
        ringEl.style.strokeDashoffset = RING_CIRCUMFERENCE * (1 - remainingDaysFraction);

        el.classList.toggle('lc-critical', days < 3);
        el.classList.toggle('lc-warning', days >= 3 && days < 10);

        requestAnimationFrame(() => setTimeout(tick, 1000));
    }

    tick();
})();