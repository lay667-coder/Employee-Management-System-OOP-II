(() => {
    const recoveryToken = document.querySelector("[data-recovery-token]");
    if (recoveryToken && window.location.hash) {
        recoveryToken.value = window.location.hash.slice(1);
        window.history.replaceState(null, "", window.location.pathname + window.location.search);
    }

    const body = document.body;
    const themeButton = document.getElementById("themeToggle");
    const menuButton = document.querySelector("[data-sidebar-toggle]");
    const closeButton = document.querySelector("[data-sidebar-close]");
    const sidebar = document.getElementById("appSidebar");
    const mobileNavigation = window.matchMedia("(max-width: 780px)");

    const setTheme = (isDark) => {
        body.classList.toggle("dark", isDark);
        localStorage.setItem("ems-theme", isDark ? "dark" : "light");
        themeButton?.setAttribute("aria-pressed", String(isDark));
    };

    if (localStorage.getItem("ems-theme") === "dark") {
        body.classList.add("dark");
        themeButton?.setAttribute("aria-pressed", "true");
    } else {
        themeButton?.setAttribute("aria-pressed", "false");
    }

    themeButton?.addEventListener("click", () => setTheme(!body.classList.contains("dark")));

    const syncNavigation = () => {
        const mobile = mobileNavigation.matches;
        const expanded = mobile ? body.classList.contains("sidebar-open") : !body.classList.contains("sidebar-collapsed");
        menuButton?.setAttribute("aria-expanded", String(expanded));
        menuButton?.setAttribute("aria-label", mobile
            ? (expanded ? "Close navigation" : "Open navigation")
            : (expanded ? "Collapse navigation" : "Expand navigation"));
        if (sidebar) sidebar.inert = mobile && !expanded;
        if (closeButton) closeButton.inert = !mobile || !expanded;
    };

    const closeNavigation = () => {
        if (!body.classList.contains("sidebar-open")) return;
        body.classList.remove("sidebar-open");
        menuButton?.focus();
        syncNavigation();
    };

    menuButton?.addEventListener("click", () => {
        if (mobileNavigation.matches) {
            if (body.classList.contains("sidebar-open")) {
                closeNavigation();
                return;
            }
            body.classList.add("sidebar-open");
            syncNavigation();
            (sidebar?.querySelector("[aria-current='page']") ?? sidebar?.querySelector(".brand"))?.focus();
        } else {
            const isCollapsed = body.classList.toggle("sidebar-collapsed");
            localStorage.setItem("ems-sidebar-collapsed", String(isCollapsed));
            syncNavigation();
        }
    });

    closeButton?.addEventListener("click", closeNavigation);
    document.addEventListener("keydown", (event) => {
        if (event.key === "Escape") closeNavigation();
    });
    document.querySelectorAll("[data-nav-link]").forEach((link) => {
        const target = new URL(link.href, window.location.origin);
        const targetPath = target.pathname.replace(/\/$/, "").toLowerCase();
        const currentPath = window.location.pathname.replace(/\/$/, "").toLowerCase();
        if (targetPath === currentPath || (currentPath === "" && targetPath === "/home/index")) {
            link.classList.add("active");
            link.setAttribute("aria-current", "page");
        }
        link.addEventListener("click", () => {
            if (mobileNavigation.matches) closeNavigation();
        });
    });

    if (localStorage.getItem("ems-sidebar-collapsed") === "true") {
        body.classList.add("sidebar-collapsed");
    }
    mobileNavigation.addEventListener("change", () => {
        closeNavigation();
        syncNavigation();
    });
    syncNavigation();

    const animateCounter = (element) => {
        if (element.dataset.counterAnimated) return;
        const original = element.textContent.trim();
        const match = original.match(/^([^\d-]*)(-?\d[\d,]*(?:\.\d+)?)(.*)$/);
        if (!match) return;

        const target = Number(match[2].replaceAll(",", ""));
        if (!Number.isFinite(target) || Math.abs(target) > 1e12) return;
        element.dataset.counterAnimated = "true";
        const decimals = (match[2].split(".")[1] || "").length;
        const startedAt = performance.now();
        const duration = 720;
        const tick = (now) => {
            const progress = Math.min((now - startedAt) / duration, 1);
            const eased = 1 - Math.pow(1 - progress, 3);
            const value = target * eased;
            element.textContent = `${match[1]}${value.toLocaleString(undefined, {
                minimumFractionDigits: decimals,
                maximumFractionDigits: decimals
            })}${match[3]}`;
            if (progress < 1) requestAnimationFrame(tick);
            else element.textContent = original;
        };
        requestAnimationFrame(tick);
    };

    const counters = document.querySelectorAll(".metric > strong");
    if ("IntersectionObserver" in window && !window.matchMedia("(prefers-reduced-motion: reduce)").matches) {
        const observer = new IntersectionObserver((entries, currentObserver) => {
            entries.forEach((entry) => {
                if (entry.isIntersecting) {
                    animateCounter(entry.target);
                    currentObserver.unobserve(entry.target);
                }
            });
        }, { threshold: 0.4 });
        counters.forEach((counter) => observer.observe(counter));
    }
})();
document.querySelectorAll('select[data-staff-picker]').forEach(select => {
    const portrait = document.createElement('span');
    portrait.setAttribute('aria-hidden', 'true');
    select.before(portrait);
    function showSelection() {
        const option = select.selectedOptions[0];
        portrait.replaceChildren();
        if (!option?.dataset.initials) return;
        const photo = option.dataset.photo;
        const avatar = document.createElement(photo ? 'img' : 'span');
        avatar.className = 'avatar pastel staff-portrait';
        if (photo) {
            avatar.alt = '';
            avatar.src = photo;
        } else avatar.textContent = option.dataset.initials;
        portrait.append(avatar);
    }
    select.addEventListener('change', showSelection);
    showSelection();
});

