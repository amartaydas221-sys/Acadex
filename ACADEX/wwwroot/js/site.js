document.addEventListener('DOMContentLoaded', () => {
    const mobileMenuBtn = document.getElementById('mobileMenuBtn');
    const primaryNav = document.getElementById('primaryNav');

    if (mobileMenuBtn && primaryNav) {
        const closeMenu = () => {
            primaryNav.classList.remove('is-open');
            mobileMenuBtn.setAttribute('aria-expanded', 'false');
        };

        mobileMenuBtn.addEventListener('click', (event) => {
            event.stopPropagation();
            const isOpen = primaryNav.classList.toggle('is-open');
            mobileMenuBtn.setAttribute('aria-expanded', isOpen ? 'true' : 'false');
        });

        document.addEventListener('click', (event) => {
            if (primaryNav.classList.contains('is-open') &&
                !primaryNav.contains(event.target) &&
                !mobileMenuBtn.contains(event.target)) {
                closeMenu();
            }
        });

        document.addEventListener('keydown', (event) => {
            if (event.key === 'Escape' && primaryNav.classList.contains('is-open')) {
                closeMenu();
            }
        });
    }

    const openBtn = document.getElementById('openDemoModalBtn');
    const closeBtn = document.getElementById('closeDemoModalBtn');
    const modal = document.getElementById('demoModal');

    if (!openBtn || !closeBtn || !modal) {
        return;
    }

    const openModal = () => {
        modal.hidden = false;
        document.body.style.overflow = 'hidden';
    };

    const closeModal = () => {
        modal.hidden = true;
        document.body.style.overflow = '';
    };

    openBtn.addEventListener('click', openModal);
    closeBtn.addEventListener('click', closeModal);

    modal.addEventListener('click', (event) => {
        if (event.target === modal) {
            closeModal();
        }
    });

    document.addEventListener('keydown', (event) => {
        if (event.key === 'Escape' && !modal.hidden) {
            closeModal();
        }
    });
});
