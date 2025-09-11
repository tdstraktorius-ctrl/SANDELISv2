import React from 'react';
import { Navigate } from 'react-router-dom';
import authService from '../services/authService';

interface ProtectedRouteProps {
    children: React.ReactElement;
    role: string;
}

const ProtectedRoute: React.FC<ProtectedRouteProps> = ({ children, role }) => {
    const currentUser = authService.getCurrentUser();
    const userRole = authService.getRoleFromToken();

    if (!currentUser || userRole !== role) {
        return <Navigate to="/login" />;
    }

    return children;
};

export default ProtectedRoute;
