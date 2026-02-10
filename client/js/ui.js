class UI {
    static init() {
        if (Auth.isAuthenticated()) {
            this.showDashboard();
        } else {
            this.showAuth();
        }
    }

    static showAuth() {
        document.getElementById('navbar').classList.add('hidden');
        document.getElementById('auth-container').classList.remove('hidden');
        document.getElementById('dashboard-view').classList.add('hidden');
        document.getElementById('login-view').classList.remove('hidden');
        document.getElementById('register-view').classList.add('hidden');
    }

    static showDashboard() {
        document.getElementById('navbar').classList.remove('hidden');
        document.getElementById('auth-container').classList.add('hidden');
        document.getElementById('dashboard-view').classList.remove('hidden');

        const user = Auth.getUser();
        if (user) {
            document.getElementById('user-info').textContent = `${user.username} (${user.role})`;

            // Role-based UI
            if (user.role === 'Reporter') {
                // Reporters can't see assign button etc, but for now simple check
            }
        }

        this.loadBugs();
    }

    static switchAuthView(view) {
        if (view === 'login') {
            document.getElementById('login-view').classList.remove('hidden');
            document.getElementById('register-view').classList.add('hidden');
        } else {
            document.getElementById('login-view').classList.add('hidden');
            document.getElementById('register-view').classList.remove('hidden');
        }
    }

    static async loadBugs() {
        const status = document.getElementById('filter-status').value;
        const priority = document.getElementById('filter-priority').value;

        // Build query string
        const params = new URLSearchParams();
        if (status) params.append('status', status);
        if (priority) params.append('priority', priority);

        const bugs = await Api.get(`/bugs?${params.toString()}`);
        this.renderBugs(bugs || []);
    }

    static renderBugs(bugs) {
        const container = document.getElementById('bug-list');
        container.innerHTML = '';

        bugs.forEach(bug => {
            const card = document.createElement('div');
            card.className = 'bug-card';
            card.onclick = () => App.openBugModal(bug.id); // Tricky, need access to App or event binding

            card.innerHTML = `
                <div class="bug-header">
                    <h3>${this.escapeHtml(bug.title)}</h3>
                    <span class="badge priority-${bug.priority}">${bug.priority}</span>
                </div>
                <p class="status">Status: <strong>${bug.status}</strong></p>
                <p class="status">Assigned: ${bug.assignedUser ? bug.assignedUser.username : 'Unassigned'}</p>
            `;
            container.appendChild(card);
        });
    }

    static escapeHtml(text) {
        if (!text) return '';
        return text
            .replace(/&/g, "&amp;")
            .replace(/</g, "&lt;")
            .replace(/>/g, "&gt;")
            .replace(/"/g, "&quot;")
            .replace(/'/g, "&#039;");
    }

    static showModal(bug = null) {
        const modal = document.getElementById('bug-modal');
        const titleInput = document.getElementById('bug-title');
        const descInput = document.getElementById('bug-description');
        const prioInput = document.getElementById('bug-priority');
        const statusGroup = document.getElementById('status-group');
        const statusInput = document.getElementById('bug-status');
        const bugIdInput = document.getElementById('bug-id');
        const modalTitle = document.getElementById('modal-title');

        modal.classList.remove('hidden');

        if (bug) {
            // Edit Mode
            modalTitle.textContent = 'Edit Bug';
            bugIdInput.value = bug.id;
            titleInput.value = bug.title;
            // Disable title/desc editing if not reporter/admin? 
            // For now, allow editing.

            descInput.value = bug.description;
            prioInput.value = bug.priority;

            statusGroup.classList.remove('hidden');
            this.populateStatusOptions(bug.status);
            statusInput.value = bug.status;
        } else {
            // Create Mode
            modalTitle.textContent = 'Report Bug';
            bugIdInput.value = '';
            titleInput.value = '';
            descInput.value = '';
            prioInput.value = 'Low';
            statusGroup.classList.add('hidden');
        }
    }

    static hideModal() {
        document.getElementById('bug-modal').classList.add('hidden');
    }

    static populateStatusOptions(currentStatus) {
        const select = document.getElementById('bug-status');
        select.innerHTML = '';

        // Allowed transitions logic (Simplified for UI, backend enforces strictness)
        const allStatuses = ['Open', 'InProgress', 'InReview', 'Resolved', 'Closed', 'Reopened'];

        allStatuses.forEach(s => {
            const opt = document.createElement('option');
            opt.value = s;
            opt.textContent = s;
            if (s === currentStatus) opt.selected = true;
            select.appendChild(opt);
        });
    }
}
