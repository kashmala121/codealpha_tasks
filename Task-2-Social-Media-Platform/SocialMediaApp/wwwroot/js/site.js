// ================== Alerts & character counters ==================
document.addEventListener('DOMContentLoaded', function () {
    var alerts = document.querySelectorAll('.alert');
    alerts.forEach(function (alert) {
        setTimeout(function () {
            var bsAlert = bootstrap.Alert.getOrCreateInstance(alert);
            if (bsAlert) bsAlert.close();
        }, 5000);
    });

    var textareas = document.querySelectorAll('textarea[maxlength]');
    textareas.forEach(function (ta) {
        var counter = document.createElement('div');
        counter.className = 'form-text text-end char-counter';
        ta.insertAdjacentElement('afterend', counter);

        function updateCounter() {
            var max = ta.getAttribute('maxlength');
            counter.textContent = ta.value.length + ' / ' + max;
        }
        updateCounter();
        ta.addEventListener('input', updateCounter);
    });

    initDarkMode();
    initInfiniteScroll();
});

// ================== Dark Mode ==================
function initDarkMode() {
    var toggleBtn = document.getElementById('darkModeToggle');
    var stored = localStorage.getItem('connectsphere-theme');

    if (stored === 'dark') {
        document.documentElement.setAttribute('data-theme', 'dark');
    }
    updateDarkModeIcon();

    if (toggleBtn) {
        toggleBtn.addEventListener('click', function () {
            var isDark = document.documentElement.getAttribute('data-theme') === 'dark';
            if (isDark) {
                document.documentElement.removeAttribute('data-theme');
                localStorage.setItem('connectsphere-theme', 'light');
            } else {
                document.documentElement.setAttribute('data-theme', 'dark');
                localStorage.setItem('connectsphere-theme', 'dark');
            }
            updateDarkModeIcon();
        });
    }
}

function updateDarkModeIcon() {
    var toggleBtn = document.getElementById('darkModeToggle');
    if (!toggleBtn) return;
    var isDark = document.documentElement.getAttribute('data-theme') === 'dark';
    toggleBtn.innerHTML = isDark
        ? '<i class="bi bi-sun-fill"></i>'
        : '<i class="bi bi-moon-stars-fill"></i>';
}

// ================== Fullscreen Image Viewer ==================
function openImageModal(src) {
    var overlay = document.getElementById('imageModalOverlay');
    var img = document.getElementById('imageModalImg');
    if (!overlay || !img) return;
    img.src = src;
    img.style.transform = 'scale(1)';
    overlay.classList.add('active');
    document.body.style.overflow = 'hidden';

    var zoomed = false;
    img.onclick = function (e) {
        e.stopPropagation();
        zoomed = !zoomed;
        img.style.transform = zoomed ? 'scale(1.6)' : 'scale(1)';
        img.style.cursor = zoomed ? 'zoom-out' : 'zoom-in';
    };
}

function closeImageModal(event) {
    var overlay = document.getElementById('imageModalOverlay');
    if (!overlay) return;
    overlay.classList.remove('active');
    document.body.style.overflow = '';
}

// ================== Share Post ==================
function sharePost(url) {
    if (navigator.share) {
        navigator.share({ title: 'ConnectSphere Post', url: url }).catch(function () { /* user cancelled */ });
        return;
    }

    if (navigator.clipboard && navigator.clipboard.writeText) {
        navigator.clipboard.writeText(url).then(showShareToast);
    } else {
        // Fallback for older browsers
        var temp = document.createElement('input');
        document.body.appendChild(temp);
        temp.value = url;
        temp.select();
        document.execCommand('copy');
        document.body.removeChild(temp);
        showShareToast();
    }
}

function showShareToast() {
    var toastEl = document.getElementById('shareToast');
    if (!toastEl) return;
    var toast = bootstrap.Toast.getOrCreateInstance(toastEl);
    toast.show();
}

// ================== Infinite Scroll ==================
function initInfiniteScroll() {
    var container = document.getElementById('postsContainer');
    if (!container || typeof window.infiniteScrollUrl === 'undefined') return;

    var loading = false;

    var observer = new IntersectionObserver(function (entries) {
        entries.forEach(function (entry) {
            if (entry.isIntersecting && !loading) {
                loadMorePosts(entry.target);
            }
        });
    }, { rootMargin: '200px' });

    function observeSentinel() {
        var sentinel = container.querySelector('.infinite-scroll-sentinel');
        if (sentinel) observer.observe(sentinel);
    }

    function loadMorePosts(sentinel) {
        var page = sentinel.getAttribute('data-next-page');
        if (!page) return;

        loading = true;
        observer.unobserve(sentinel);

        var skeleton = document.getElementById('loadingSkeleton');
        if (skeleton) skeleton.classList.remove('d-none');

        fetch(window.infiniteScrollUrl + '?page=' + page)
            .then(function (res) { return res.text(); })
            .then(function (html) {
                sentinel.remove();
                if (skeleton) skeleton.classList.add('d-none');

                var temp = document.createElement('div');
                temp.innerHTML = html;
                container.appendChild(temp);

                loading = false;
                observeSentinel();
            })
            .catch(function () {
                loading = false;
                if (skeleton) skeleton.classList.add('d-none');
            });
    }

    observeSentinel();
}
