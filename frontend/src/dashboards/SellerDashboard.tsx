import React, { useState } from 'react';
import ProductManagement from '../components/seller/ProductManagement';
import CustomerManagement from '../components/seller/CustomerManagement';
import TransactionHistory from '../components/seller/TransactionHistory';

type Tab = 'products' | 'customers' | 'transactions';

const SellerDashboard: React.FC = () => {
    const [activeTab, setActiveTab] = useState<Tab>('products');

    const renderContent = () => {
        switch (activeTab) {
            case 'products':
                return <ProductManagement />;
            case 'customers':
                return <CustomerManagement />;
            case 'transactions':
                return <TransactionHistory />;
            default:
                return null;
        }
    };

    return (
        <div style={{ padding: '20px' }}>
            <h1>Seller Dashboard</h1>
            <nav>
                <button onClick={() => setActiveTab('products')} disabled={activeTab === 'products'}>Products</button>
                <button onClick={() => setActiveTab('customers')} disabled={activeTab === 'customers'}>Customers</button>
                <button onClick={() => setActiveTab('transactions')} disabled={activeTab === 'transactions'}>Transactions</button>
            </nav>
            <hr />
            <div>
                {renderContent()}
            </div>
        </div>
    );
};

export default SellerDashboard;
