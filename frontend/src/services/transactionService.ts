import axios from 'axios';
import authHeader from './authHeader';

const API_URL = '/transactions';

interface Transaction {
    id: number;
    customerId: number;
    siteId: number;
    timestamp: string;
    transactionType: string;
}

const getTransactions = async (): Promise<Transaction[]> => {
    const response = await axios.get(API_URL, { headers: authHeader() });
    return response.data;
};

const transactionService = {
    getTransactions,
};

export default transactionService;
