// PortfolioSaaS - Site JavaScript

// Dark/Light mode toggle
(function () {
    const toggle = document.getElementById('theme-toggle');
    const html = document.documentElement;

    // Khôi phục theme từ localStorage
    if (localStorage.getItem('theme') === 'dark' ||
        (!localStorage.getItem('theme') && window.matchMedia('(prefers-color-scheme: dark)').matches)) {
        html.classList.add('dark');
    }

    if (toggle) {
        toggle.addEventListener('click', function () {
            html.classList.toggle('dark');
            localStorage.setItem('theme', html.classList.contains('dark') ? 'dark' : 'light');
        });
    }
})();

// Mobile menu toggle
(function () {
    const btn = document.getElementById('mobile-menu-btn');
    const menu = document.getElementById('mobile-menu');

    if (btn && menu) {
        btn.addEventListener('click', function () {
            menu.classList.toggle('hidden');
        });
    }
})();

// Scroll fade-in animation (IntersectionObserver)
(function () {
    const elements = document.querySelectorAll('.scroll-fade');
    if (!elements.length) return;

    const observer = new IntersectionObserver(function (entries) {
        entries.forEach(function (entry) {
            if (entry.isIntersecting) {
                entry.target.classList.add('visible');
                observer.unobserve(entry.target);
            }
        });
    }, { threshold: 0.1, rootMargin: '0px 0px -50px 0px' });

    elements.forEach(function (el) {
        observer.observe(el);
    });
})();

// Navbar hide on scroll down, show on scroll up
(function () {
    const navbar = document.getElementById('navbar');
    if (!navbar) return;

    let lastScrollY = window.scrollY;

    window.addEventListener('scroll', function () {
        const currentScrollY = window.scrollY;
        if (currentScrollY > lastScrollY && currentScrollY > 100) {
            navbar.style.transform = 'translate(-50%, -100px)';
            navbar.style.opacity = '0';
        } else {
            navbar.style.transform = 'translate(-50%, 0)';
            navbar.style.opacity = '1';
        }
        navbar.style.transition = 'transform 0.3s ease, opacity 0.3s ease';
        lastScrollY = currentScrollY;
    });
})();
