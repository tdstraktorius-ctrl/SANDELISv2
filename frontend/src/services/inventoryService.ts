import axios from 'axios';
import authHeader from './authHeader';

const API_URL = '/inventory';

interface InventoryItem {
    id: string;
    productId: number;
    dateOfReceipt: string;
    qrCode: string;
    status: number;
}

const getInventory = async (): Promise<InventoryItem[]> => {
    const response = await axios.get(API_URL, { headers: authHeader() });
    return response.data;
};

const inventoryService = {
    getInventory,
};

export default inventoryService;
