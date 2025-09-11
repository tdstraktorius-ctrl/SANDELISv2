import React, { useState, useEffect } from 'react';
import customerService from '../../services/customerService';
import CustomerForm from './CustomerForm';

interface Customer {
    id: number;
    name: string;
    email: string;
    phone: string;
}

const CustomerManagement: React.FC = () => {
    const [customers, setCustomers] = useState<Customer[]>([]);
    const [error, setError] = useState<string | null>(null);
    const [isModalOpen, setIsModalOpen] = useState(false);
    const [selectedCustomer, setSelectedCustomer] = useState<Customer | null>(null);

    useEffect(() => {
        fetchCustomers();
    }, []);

    const fetchCustomers = async () => {
        try {
            const fetchedCustomers = await customerService.getCustomers();
            setCustomers(fetchedCustomers);
        } catch (err) {
            setError('Failed to fetch customers.');
            console.error(err);
        }
    };

    const handleAdd = () => {
        setSelectedCustomer(null);
        setIsModalOpen(true);
    };

    const handleEdit = (customer: Customer) => {
        setSelectedCustomer(customer);
        setIsModalOpen(true);
    };

    const handleSave = async (customerData: Customer | Omit<Customer, 'id'>) => {
        try {
            if ('id' in customerData) {
                await customerService.updateCustomer(customerData);
            } else {
                await customerService.createCustomer(customerData);
            }
            fetchCustomers();
            setIsModalOpen(false);
            setSelectedCustomer(null);
        } catch (err) {
            setError('Failed to save customer.');
            console.error(err);
        }
    };

    const handleDelete = async (id: number) => {
        if (window.confirm('Are you sure you want to delete this customer?')) {
            try {
                await customerService.deleteCustomer(id);
                fetchCustomers();
            } catch (err) {
                setError('Failed to delete customer.');
                console.error(err);
            }
        }
    };

    return (
        <div>
            <h2>Customer Management</h2>
            {error && <p style={{ color: 'red' }}>{error}</p>}
            <button onClick={handleAdd}>Add Customer</button>
            {isModalOpen && (
                <CustomerForm
                    customer={selectedCustomer}
                    onSave={handleSave}
                    onCancel={() => {
                        setIsModalOpen(false);
                        setSelectedCustomer(null);
                    }}
                />
            )}
            <table style={{ width: '100%', marginTop: '20px' }}>
                <thead>
                    <tr>
                        <th>Name</th>
                        <th>Email</th>
                        <th>Phone</th>
                        <th>Actions</th>
                    </tr>
                </thead>
                <tbody>
                    {customers.map((customer) => (
                        <tr key={customer.id}>
                            <td>{customer.name}</td>
                            <td>{customer.email}</td>
                            <td>{customer.phone}</td>
                            <td>
                                <button onClick={() => handleEdit(customer)}>Edit</button>
                                <button onClick={() => handleDelete(customer.id)}>Delete</button>
                            </td>
                        </tr>
                    ))}
                </tbody>
            </table>
        </div>
    );
};

export default CustomerManagement;
