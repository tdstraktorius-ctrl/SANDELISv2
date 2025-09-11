import React, { useState, useEffect } from 'react';
import userService from '../../services/userService';
import UserForm from './UserForm';
import PermissionForm from './PermissionForm';

interface User {
    id: number;
    username: string;
    role: string;
    permissions: string[];
}

const UserManagement: React.FC = () => {
    const [users, setUsers] = useState<User[]>([]);
    const [error, setError] = useState<string | null>(null);
    const [isUserModalOpen, setIsUserModalOpen] = useState(false);
    const [isPermissionModalOpen, setIsPermissionModalOpen] = useState(false);
    const [selectedUser, setSelectedUser] = useState<User | null>(null);

    useEffect(() => {
        fetchUsers();
    }, []);

    const fetchUsers = async () => {
        try {
            const fetchedUsers = await userService.getUsers();
            setUsers(fetchedUsers);
        } catch (err) {
            setError('Failed to fetch users.');
            console.error(err);
        }
    };

    const handleAddUser = () => {
        setSelectedUser(null);
        setIsUserModalOpen(true);
    };

    const handleEditUser = (user: User) => {
        setSelectedUser(user);
        setIsUserModalOpen(true);
    };

    const handleManagePermissions = (user: User) => {
        setSelectedUser(user);
        setIsPermissionModalOpen(true);
    };

    const handleSaveUser = async (userData: any) => {
        try {
            if (selectedUser) {
                await userService.updateUser(selectedUser.id, userData);
            } else {
                await userService.createUser(userData);
            }
            fetchUsers();
            setIsUserModalOpen(false);
            setSelectedUser(null);
        } catch (err) {
            setError('Failed to save user.');
            console.error(err);
        }
    };

    const handleDeleteUser = async (id: number) => {
        if (window.confirm('Are you sure you want to delete this user?')) {
            try {
                await userService.deleteUser(id);
                fetchUsers();
            } catch (err) {
                setError('Failed to delete user.');
                console.error(err);
            }
        }
    };

    return (
        <div>
            <h2>User Management</h2>
            {error && <p style={{ color: 'red' }}>{error}</p>}
            <button onClick={handleAddUser}>Add User</button>
            {isUserModalOpen && (
                <UserForm
                    user={selectedUser}
                    onSave={handleSaveUser}
                    onCancel={() => {
                        setIsUserModalOpen(false);
                        setSelectedUser(null);
                    }}
                />
            )}
            {isPermissionModalOpen && selectedUser && (
                <PermissionForm
                    user={selectedUser}
                    onClose={() => {
                        setIsPermissionModalOpen(false);
                        setSelectedUser(null);
                        fetchUsers(); // Refetch users to see updated permissions
                    }}
                />
            )}
            <table style={{ width: '100%', marginTop: '20px' }}>
                <thead>
                    <tr>
                        <th>Username</th>
                        <th>Role</th>
                        <th>Permissions</th>
                        <th>Actions</th>
                    </tr>
                </thead>
                <tbody>
                    {users.map((user) => (
                        <tr key={user.id}>
                            <td>{user.username}</td>
                            <td>{user.role}</td>
                            <td>{user.permissions.join(', ')}</td>
                            <td>
                                <button onClick={() => handleEditUser(user)}>Edit</button>
                                <button onClick={() => handleDeleteUser(user.id)}>Delete</button>
                                <button onClick={() => handleManagePermissions(user)}>Manage Permissions</button>
                            </td>
                        </tr>
                    ))}
                </tbody>
            </table>
        </div>
    );
};

export default UserManagement;
