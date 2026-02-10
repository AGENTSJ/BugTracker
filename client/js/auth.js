class Auth {
    static async login(email, password) {
        try {
            const data = await Api.post('/auth/login', { email, password });
            if (data && data.token) {
                this.setSession(data);
                return true;
            }
        } catch (e) {
            console.error(e);
        }
        return false;
    }

    static async register(username, email, password, role) {
        try {
            const data = await Api.post('/auth/register', { username, email, password, role });
            if (data && data.token) {
                this.setSession(data);
                return true;
            }
        } catch (e) {
            console.error(e);
        }
        return false;
    }

    static setSession(data) {
        localStorage.setItem('token', data.token);
        localStorage.setItem('user', JSON.stringify(data.user));
        UI.init();
    }

    static logout() {
        localStorage.removeItem('token');
        localStorage.removeItem('user');
        UI.showAuth();
    }

    static getUser() {
        const user = localStorage.getItem('user');
        return user ? JSON.parse(user) : null;
    }

    static isAuthenticated() {
        return !!localStorage.getItem('token');
    }
}
