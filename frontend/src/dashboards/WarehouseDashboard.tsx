import React, { useState, useEffect } from 'react';
import inventoryService from '../services/inventoryService';
import WarehouseOperations from '../components/warehouse/WarehouseOperations';

interface InventoryItem {
    id: string;
    productId: number;
    dateOfReceipt: string;
    qrCode: string;
    status: number;
}

const WarehouseDashboard: React.FC = () => {
    const [inventory, setInventory] = useState<InventoryItem[]>([]);
    const [error, setError] = useState<string | null>(null);

    useEffect(() => {
        const fetchInventory = async () => {
            try {
                const fetchedInventory = await inventoryService.getInventory();
                setInventory(fetchedInventory);
            } catch (err) {
                setError('Failed to fetch inventory.');
                console.error(err);
            }
        };

        fetchInventory();
    }, []);

    const getStatusText = (status: number) => {
        return status === 0 ? 'In Stock' : 'Taken';
    };

    return (
        <div style={{ padding: '20px' }}>
            <WarehouseOperations />
            <hr style={{ margin: '40px 0' }} />
            <h1>Inventory</h1>
            {error && <p style={{ color: 'red' }}>{error}</p>}
            <table style={{ width: '100%', borderCollapse: 'collapse' }}>
                <thead>
                    <tr>
                        <th style={{ border: '1px solid #ccc', padding: '10px', textAlign: 'left' }}>Product ID</th>
                        <th style={{ border: '1px solid #ccc', padding: '10px', textAlign: 'left' }}>Status</th>
                        <th style={{ border: '1px solid #ccc', padding: '10px', textAlign: 'left' }}>Date of Receipt</th>
                    </tr>
                </thead>
                <tbody>
                    {inventory.map((item) => (
                        <tr key={item.id}>
                            <td style={{ border: '1px solid #ccc', padding: '10px' }}>{item.productId}</td>
                            <td style={{ border: '1px solid #ccc', padding: '10px' }}>{getStatusText(item.status)}</td>
                            <td style={{ border: '1px solid #ccc', padding: '10px' }}>{new Date(item.dateOfReceipt).toLocaleDateString()}</td>
                        </tr>
                    ))}
                </tbody>
            </table>
        </div>
    );
};

export default WarehouseDashboard;
