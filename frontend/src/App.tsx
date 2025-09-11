import React from 'react';
import { BrowserRouter as Router, Route, Routes, Link } from 'react-router-dom';
import HomePage from './components/HomePage';
import LoginPage from './components/LoginPage';
import ProtectedRoute from './components/ProtectedRoute';
import ClientDashboard from './dashboards/ClientDashboard';
import WarehouseDashboard from './dashboards/WarehouseDashboard';
import SellerDashboard from './dashboards/SellerDashboard';
import AdminDashboard from './dashboards/AdminDashboard';

const App: React.FC = () => {
    return (
        <Router>
            <div>
                <nav>
                    <ul>
                        <li><Link to="/">Home</Link></li>
                        <li><Link to="/login">Login</Link></li>
                        <li><Link to="/client">Client Dashboard</Link></li>
                        <li><Link to="/warehouse">Warehouse Dashboard</Link></li>
                        <li><Link to="/seller">Seller Dashboard</Link></li>
                        <li><Link to="/admin">Admin Dashboard</Link></li>
                    </ul>
                </nav>

                <hr />

                <Routes>
                    <Route path="/" element={<HomePage />} />
                    <Route path="/login" element={<LoginPage />} />
                    <Route path="/client" element={<ProtectedRoute role="Client"><ClientDashboard /></ProtectedRoute>} />
                    <Route path="/warehouse" element={<ProtectedRoute role="Warehouse"><WarehouseDashboard /></ProtectedRoute>} />
                    <Route path="/seller" element={<ProtectedRoute role="Seller"><SellerDashboard /></ProtectedRoute>} />
                    <Route path="/admin" element={<ProtectedRoute role="Admin"><AdminDashboard /></ProtectedRoute>} />
                </Routes>
            </div>
        </Router>
    );
};

export default App;
