document.addEventListener('DOMContentLoaded', () => {
    UI.init();

    // Auth Events
    document.getElementById('show-register').addEventListener('click', (e) => {
        e.preventDefault();
        UI.switchAuthView('register');
    });

    document.getElementById('show-login').addEventListener('click', (e) => {
        e.preventDefault();
        UI.switchAuthView('login');
    });

    document.getElementById('login-form').addEventListener('submit', async (e) => {
        e.preventDefault();
        const email = document.getElementById('login-email').value;
        const password = document.getElementById('login-password').value;
        const success = await Auth.login(email, password);
        if (!success) {
            alert('Login failed. Please check your credentials.');
        }
    });

    document.getElementById('register-form').addEventListener('submit', async (e) => {
        e.preventDefault();
        const username = document.getElementById('register-username').value;
        const email = document.getElementById('register-email').value;
        const password = document.getElementById('register-password').value;
        const role = document.getElementById('register-role').value;
        const success = await Auth.register(username, email, password, role);
        if (!success) {
            alert('Registration failed. Email might be taken.');
        }
    });

    document.getElementById('logout-btn').addEventListener('click', () => {
        Auth.logout();
    });

    // Dashboard Events
    document.getElementById('apply-filters').addEventListener('click', () => {
        UI.loadBugs();
    });

    document.getElementById('create-bug-btn').addEventListener('click', () => {
        UI.showModal();
    });

    // Modal Events
    document.querySelector('.close-modal').addEventListener('click', () => {
        UI.hideModal();
    });

    window.onclick = (event) => {
        const modal = document.getElementById('bug-modal');
        if (event.target === modal) {
            UI.hideModal();
        }
    };

    document.getElementById('bug-form').addEventListener('submit', async (e) => {
        e.preventDefault();
        const id = document.getElementById('bug-id').value;
        const title = document.getElementById('bug-title').value;
        const description = document.getElementById('bug-description').value;
        const priority = document.getElementById('bug-priority').value;
        const status = document.getElementById('bug-status').value;

        if (id) {
            // Update
            // 1. Update Status
            await Api.put(`/bugs/${id}/status`, { status });
            // 2. We don't have update details endpoint in this strict design, 
            // but usually we would update title/desc too. 
            // Ignoring title/desc update for existing bugs as per strict constraints or previous design.
            // If needed we can add it.
        } else {
            // Create
            await Api.post('/bugs', { title, description, priority });
        }

        UI.hideModal();
        UI.loadBugs();
    });
});

// Expose for onclick handlers
window.App = {
    openBugModal: async (id) => {
        const bug = await Api.get(`/bugs/${id}`);
        if (bug) {
            UI.showModal(bug);
        }
    }
};
