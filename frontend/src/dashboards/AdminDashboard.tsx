import React, { useState } from 'react';
import UserManagement from '../components/admin/UserManagement';
import SiteManagement from '../components/admin/SiteManagement';
import ReportsComponent from '../components/admin/ReportsComponent';

type Tab = 'users' | 'sites' | 'reports';

const AdminDashboard: React.FC = () => {
    const [activeTab, setActiveTab] = useState<Tab>('users');

    const renderContent = () => {
        switch (activeTab) {
            case 'users':
                return <UserManagement />;
            case 'sites':
                return <SiteManagement />;
            case 'reports':
                return <ReportsComponent />;
            default:
                return null;
        }
    };

    return (
        <div style={{ padding: '20px' }}>
            <style>
                {`
                    .nav-button {
                        background-color: #f0f0f0;
                        border: 1px solid #ccc;
                        padding: 10px 20px;
                        cursor: pointer;
                    }
                    .nav-button.active {
                        background-color: #fff;
                        border-bottom: 1px solid #fff;
                    }
                `}
            </style>
            <h1>Admin Dashboard</h1>
            <nav>
                <button onClick={() => setActiveTab('users')} className={`nav-button ${activeTab === 'users' ? 'active' : ''}`}>Users</button>
                <button onClick={() => setActiveTab('sites')} className={`nav-button ${activeTab === 'sites' ? 'active' : ''}`}>Sites</button>
                <button onClick={() => setActiveTab('reports')} className={`nav-button ${activeTab === 'reports' ? 'active' : ''}`}>Reports</button>
            </nav>
            <hr style={{ marginTop: 0 }} />
            <div>
                {renderContent()}
            </div>
        </div>
    );
};

export default AdminDashboard;
