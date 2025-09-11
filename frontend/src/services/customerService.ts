import axios from 'axios';
import authHeader from './authHeader';

const API_URL = '/customers';

interface Customer {
    id: number;
    name: string;
    email: string;
    phone: string;
}

const getCustomers = async (): Promise<Customer[]> => {
    const response = await axios.get(API_URL, { headers: authHeader() });
    return response.data;
};

const createCustomer = async (customer: Omit<Customer, 'id'>): Promise<Customer> => {
    const response = await axios.post(API_URL, customer, { headers: authHeader() });
    return response.data;
};

const updateCustomer = async (customer: Customer): Promise<void> => {
    await axios.put(`${API_URL}/${customer.id}`, customer, { headers: authHeader() });
};

const deleteCustomer = async (id: number): Promise<void> => {
    await axios.delete(`${API_URL}/${id}`, { headers: authHeader() });
};

const customerService = {
    getCustomers,
    createCustomer,
    updateCustomer,
    deleteCustomer,
};

export default customerService;
