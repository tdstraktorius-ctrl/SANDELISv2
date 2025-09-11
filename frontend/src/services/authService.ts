import axios from 'axios';
import { jwtDecode } from 'jwt-decode';

const API_URL = '/api/auth';

interface User {
    token: string;
}

interface DecodedToken {
    role: string;
    [key: string]: any;
}

const login = async (username: string, password: string): Promise<User> => {
    const response = await axios.post<User>(`${API_URL}/login`, {
        username,
        password,
    });
    if (response.data.token) {
        localStorage.setItem('user', JSON.stringify(response.data));
    }
    return response.data;
};

const logout = (): void => {
    localStorage.removeItem('user');
};

const getCurrentUser = (): User | null => {
    const userStr = localStorage.getItem('user');
    if (userStr) {
        return JSON.parse(userStr) as User;
    }
    return null;
};

const getRoleFromToken = (): string | null => {
    const user = getCurrentUser();
    if (user && user.token) {
        try {
            const decodedToken = jwtDecode<DecodedToken>(user.token);
            return decodedToken.role;
        } catch (error) {
            console.error('Failed to decode token:', error);
            return null;
        }
    }
    return null;
};

const authService = {
    login,
    logout,
    getCurrentUser,
    getRoleFromToken,
};

export default authService;
