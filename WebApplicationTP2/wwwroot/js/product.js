// Scripts pour les pages Produit
document.addEventListener('DOMContentLoaded', function () {
    // Animation au scroll pour les cartes produits
    const observerOptions = {
        threshold: 0.1,
        rootMargin: '0px 0px -50px 0px'
    };

    const observer = new IntersectionObserver((entries) => {
        entries.forEach(entry => {
            if (entry.isIntersecting) {
                entry.target.style.opacity = '1';
                entry.target.style.transform = 'translateY(0)';
            }
        });
    }, observerOptions);

    // Observer les cartes produits
    document.querySelectorAll('.product-card').forEach(card => {
        card.style.opacity = '0';
        card.style.transform = 'translateY(20px)';
        card.style.transition = 'opacity 0.6s ease, transform 0.6s ease';
        observer.observe(card);
    });

    // Animation des cartes stats
    document.querySelectorAll('.stat-card').forEach(card => {
        card.style.opacity = '0';
        card.style.transform = 'translateY(20px)';
        card.style.transition = 'opacity 0.6s ease, transform 0.6s ease';
        observer.observe(card);
    });

    // Gestion du menu latéral mobile
    const categoriesCollapse = document.getElementById('categoriesCollapse');
    if (categoriesCollapse) {
        // Fermer le menu après sélection sur mobile
        const categoryLinks = categoriesCollapse.querySelectorAll('a');
        categoryLinks.forEach(link => {
            link.addEventListener('click', function () {
                if (window.innerWidth < 992) {
                    const collapse = new bootstrap.Collapse(categoriesCollapse);
                    collapse.hide();
                }
            });
        });
    }
});