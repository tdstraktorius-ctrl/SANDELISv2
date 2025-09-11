import React, { useState, useEffect } from 'react';
import userService from '../../services/userService';

interface User {
    id: number;
    username: string;
    role: string;
    permissions: string[];
}

interface PermissionFormProps {
    user: User;
    onClose: () => void;
}

const PermissionForm: React.FC<PermissionFormProps> = ({ user, onClose }) => {
    const [allPermissions, setAllPermissions] = useState<string[]>([]);
    const [userPermissions, setUserPermissions] = useState<string[]>(user.permissions);

    useEffect(() => {
        const fetchPermissions = async () => {
            const fetchedPermissions = await userService.getPermissions();
            setAllPermissions(fetchedPermissions);
        };
        fetchPermissions();
    }, []);

    const handlePermissionChange = async (permission: string, isAssigned: boolean) => {
        if (isAssigned) {
            await userService.assignPermission(user.id, permission);
            setUserPermissions([...userPermissions, permission]);
        } else {
            await userService.revokePermission(user.id, permission);
            setUserPermissions(userPermissions.filter((p) => p !== permission));
        }
    };

    return (
        <div style={{ position: 'fixed', top: 0, left: 0, right: 0, bottom: 0, backgroundColor: 'rgba(0,0,0,0.5)', display: 'flex', justifyContent: 'center', alignItems: 'center' }}>
            <div style={{ backgroundColor: 'white', padding: '20px', borderRadius: '5px' }}>
                <h2>Manage Permissions for {user.username}</h2>
                <div>
                    {allPermissions.map((permission) => (
                        <div key={permission}>
                            <label>
                                <input
                                    type="checkbox"
                                    checked={userPermissions.includes(permission)}
                                    onChange={(e) => handlePermissionChange(permission, e.target.checked)}
                                />
                                {permission}
                            </label>
                        </div>
                    ))}
                </div>
                <button onClick={onClose}>Close</button>
            </div>
        </div>
    );
};

export default PermissionForm;
