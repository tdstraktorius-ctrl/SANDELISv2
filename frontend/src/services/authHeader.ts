import authService from './authService';

export default function authHeader(): { [key: string]: string } {
    const user = authService.getCurrentUser();

    if (user && user.token) {
        return { Authorization: 'Bearer ' + user.token };
    } else {
        return {};
    }
}
