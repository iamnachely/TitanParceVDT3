function toggleMenu() {
    var sidebar = document.getElementById('sidebar');
    var content = document.querySelector('.content');
    sidebar.classList.toggle('closed');
    if (content) content.classList.toggle('shifted');
}

// Modo claro/oscuro
document.addEventListener('DOMContentLoaded', function () {
    const themeToggleBtn = document.getElementById('theme-toggle-btn');
    const currentTheme = localStorage.getItem('theme') || 'light';
    if (currentTheme === 'dark') {
        document.body.classList.add('dark-theme');
        themeToggleBtn.innerHTML = '<i class="bi bi-sun-fill"></i>';
    } else {
        themeToggleBtn.innerHTML = '<i class="bi bi-moon-fill"></i>';
    }

    themeToggleBtn?.addEventListener('click', function () {
        document.body.classList.toggle('dark-theme');
        const isDark = document.body.classList.contains('dark-theme');
        themeToggleBtn.innerHTML = isDark
            ? '<i class="bi bi-sun-fill"></i>'
            : '<i class="bi bi-moon-fill"></i>';
        localStorage.setItem('theme', isDark ? 'dark' : 'light');
    });
});


// Inicializar Tom Select para todos los elementos con la clase tom-select
document.addEventListener('DOMContentLoaded', function () {
    const selectElements = document.querySelectorAll('.tom-select');

    selectElements.forEach(function (el) {
        new TomSelect(el, {
            plugins: ['remove_button'],
            create: false,
            sortField: {
                field: "text",
                direction: "asc"
            },
            placeholder: el.getAttribute('data-placeholder') || 'Seleccione una opción...',
        });
    });
});




        // Efectos adicionales para mejorar la experiencia
    document.addEventListener('DOMContentLoaded', function() {
            // Animación suave para los inputs editables al hacer focus
            const editableInputs = document.querySelectorAll('.form-editable');
            editableInputs.forEach(input => {
        input.addEventListener('focus', function () {
            this.parentElement.style.transform = 'scale(1.02)';
        });

    input.addEventListener('blur', function() {
        this.parentElement.style.transform = 'scale(1)';
                });
            });

    // Efecto pulsante en campos de solo lectura cuando se intenta editar
    const readonlyInputs = document.querySelectorAll('.form-readonly');
            readonlyInputs.forEach(input => {
        input.addEventListener('click', function () {
            this.style.animation = 'shake 0.5s ease-in-out';
            setTimeout(() => {
                this.style.animation = '';
            }, 500);
        });
            });
        });

    // Animación de shake para campos readonly
    const style = document.createElement('style');
    style.textContent = `
    @keyframes shake {
        0 %, 100 % { transform: translateX(0); }
                25% {transform: translateX(-5px); }
    75% {transform: translateX(5px); }
            }
    `;
    document.head.appendChild(style);
