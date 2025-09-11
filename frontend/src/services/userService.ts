import axios from 'axios';
import authHeader from './authHeader';

const API_URL = '/api/users';
const PERMISSIONS_API_URL = '/api/permissions';

interface User {
    id: number;
    username: string;
    role: string;
    permissions: string[];
}

const getUsers = async (): Promise<User[]> => {
    const response = await axios.get(API_URL, { headers: authHeader() });
    return response.data;
};

const createUser = async (userData: any): Promise<User> => {
    const response = await axios.post(API_URL, userData, { headers: authHeader() });
    return response.data;
};

const updateUser = async (id: number, userData: any): Promise<void> => {
    await axios.put(`${API_URL}/${id}`, userData, { headers: authHeader() });
};

const deleteUser = async (id: number): Promise<void> => {
    await axios.delete(`${API_URL}/${id}`, { headers: authHeader() });
};

const getPermissions = async (): Promise<string[]> => {
    const response = await axios.get(PERMISSIONS_API_URL, { headers: authHeader() });
    return response.data;
};

const assignPermission = async (userId: number, permission: string): Promise<void> => {
    await axios.post(`${API_URL}/${userId}/permissions`, { permission }, { headers: authHeader() });
};

const revokePermission = async (userId: number, permission: string): Promise<void> => {
    await axios.delete(`${API_URL}/${userId}/permissions`, { data: { permission }, headers: authHeader() });
};

const userService = {
    getUsers,
    createUser,
    updateUser,
    deleteUser,
    getPermissions,
    assignPermission,
    revokePermission,
};

export default userService;
