import React, { useState } from 'react';
import UserManagement from '../components/admin/UserManagement';
import SiteManagement from '../components/admin/SiteManagement';

type Tab = 'users' | 'sites';

const AdminDashboard: React.FC = () => {
    const [activeTab, setActiveTab] = useState<Tab>('users');

    const renderContent = () => {
        switch (activeTab) {
            case 'users':
                return <UserManagement />;
            case 'sites':
                return <SiteManagement />;
            default:
                return null;
        }
    };

    return (
        <div style={{ padding: '20px' }}>
            <h1>Admin Dashboard</h1>
            <nav>
                <button onClick={() => setActiveTab('users')} disabled={activeTab === 'users'}>Users</button>
                <button onClick={() => setActiveTab('sites')} disabled={activeTab === 'sites'}>Sites</button>
            </nav>
            <hr />
            <div>
                {renderContent()}
            </div>
        </div>
    );
};

export default AdminDashboard;
