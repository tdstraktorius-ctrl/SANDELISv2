import axios from 'axios';
import authHeader from './authHeader';

const API_URL = '/transactions/warehouse';

interface TransactionItem {
    productId: number;
    quantity: number;
}

interface WarehouseTransactionRequest {
    transactionType: 'receive' | 'pick' | 'return';
    items: TransactionItem[];
    siteId: number; // Assuming a default or selected siteId
}

const createWarehouseTransaction = async (request: WarehouseTransactionRequest) => {
    const response = await axios.post(API_URL, request, { headers: authHeader() });
    return response.data;
};

const warehouseService = {
    createWarehouseTransaction,
};

export default warehouseService;
