// wwwroot/js/Banner.js
(function () {
    function initTrainJump() {
        const t = document.getElementById('tj-T');
        const j = document.getElementById('tj-J');
        if (!t || !j) return;

        // Respect user motion preferences
        if (window.matchMedia && window.matchMedia('(prefers-reduced-motion: reduce)').matches) {
            return;
        }

        const ampT = 10;        // pixels
        const ampJ = 10;        // pixels
        const speed = 1.2;      // radians/sec
        const phaseJ = Math.PI / 2;

        let start = null;
        let paused = false;

        const banner = t.closest('.trainjump-banner');
        if (banner) {
            banner.addEventListener('mouseenter', () => (paused = true));
            banner.addEventListener('mouseleave', () => (paused = false));
        }

        function tick(ts) {
            if (!start) start = ts;
            const elapsed = (ts - start) / 1000;

            if (!paused) {
                const yT = Math.sin(elapsed * speed) * ampT;
                const yJ = Math.sin(elapsed * speed + phaseJ) * ampJ;
                t.style.transform = `translateY(${yT.toFixed(2)}px)`;
                j.style.transform = `translateY(${yJ.toFixed(2)}px)`;
            }

            requestAnimationFrame(tick);
        }

        requestAnimationFrame(tick);
    }

    // Ensure elements exist before running
    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', initTrainJump);
    } else {
        initTrainJump();
    }
})();
