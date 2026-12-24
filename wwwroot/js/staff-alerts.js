(() => {
    const banner = document.getElementById('staff-alert');
    const bell = document.querySelector('.top-icon[title="Notifications"]');
    const badge = document.getElementById('nav-unread');
    const inbox = document.getElementById('staff-inbox');
    const key = 'announcement-dismissed-' + banner.dataset.account;
    let dismissed = 0;
    let busy = false;
    let pending = false;
    try { dismissed = Number(sessionStorage.getItem(key)); } catch {}

    banner.querySelector('button').addEventListener('click', () => {
        dismissed = Number(banner.dataset.id);
        banner.hidden = true;
        try { sessionStorage.setItem(key, String(dismissed)); } catch {}
    });

    async function refresh() {
        if (document.hidden) return;
        if (busy) {
            pending = true;
            return;
        }
        busy = true;
        try {
            const response = await fetch(banner.dataset.url, { redirect: 'error', cache: 'no-store' });
            if (!response.ok) return;
            const { account, unread, latest, announcementsEnabled } = await response.json();
            if (String(account) !== banner.dataset.account) {
                banner.hidden = true;
                return;
            }
            if (badge) {
                badge.textContent = unread;
                badge.hidden = unread === 0;
                badge.parentElement.setAttribute('aria-label', `Notifications, ${unread} unread`);
            }
            if (bell) {
                bell.setAttribute('aria-label', `Notifications, ${unread} unread`);
                const count = bell.querySelector('.bell-count') || document.createElement('b');
                if (unread) {
                    count.className = 'bell-count';
                    count.textContent = unread;
                    if (!count.isConnected) bell.append(count);
                } else count.remove();
            }
            if (inbox) {
                document.getElementById('announcement-access').hidden = announcementsEnabled;
                const matches = inbox.dataset.announcements !== 'yes' || latest?.kind === 'Announcements';
                if (matches && latest && latest.id > Number(inbox.dataset.last)) {
                    location.reload();
                    return;
                }
            }
            if (!latest || latest.id <= dismissed) {
                banner.hidden = true;
            } else if (banner.hidden || banner.dataset.id !== String(latest.id)) {
                banner.dataset.id = latest.id;
                banner.querySelector('strong').textContent = latest.title;
                banner.querySelector('p').textContent = latest.message;
                banner.hidden = false;
            }
        } catch {
            // Retry after a connection interruption.
        } finally {
            busy = false;
            if (pending) {
                pending = false;
                refresh();
            }
        }
    }
    let stream;
    function connect() {
        stream?.close();
        if (document.hidden) return;
        refresh();
        if (window.EventSource) {
            stream = new EventSource(banner.dataset.stream);
            stream.onmessage = refresh;
        }
    }
    connect();
    document.addEventListener('visibilitychange', connect);
    window.addEventListener('pagehide', () => stream?.close());
    window.addEventListener('pageshow', event => { if (event.persisted) connect(); });
    // Keep the unread count current for other notification types.
    setInterval(refresh, 5000);
})();
