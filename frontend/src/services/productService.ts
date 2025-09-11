import axios from 'axios';
import authHeader from './authHeader';

const API_URL = '/products';

interface Product {
    id: number;
    name: string;
    price: number;
    description: string;
    legacyCode: string;
    barcode: string;
}

const getProducts = async (): Promise<Product[]> => {
    const response = await axios.get(API_URL, { headers: authHeader() });
    return response.data;
};

const searchProducts = async (query: string): Promise<Product[]> => {
    const response = await axios.get(`${API_URL}?search=${query}`, { headers: authHeader() });
    return response.data;
}

const createProduct = async (product: Omit<Product, 'id'>): Promise<Product> => {
    const response = await axios.post(API_URL, product, { headers: authHeader() });
    return response.data;
};

const updateProduct = async (product: Product): Promise<void> => {
    await axios.put(`${API_URL}/${product.id}`, product, { headers: authHeader() });
};

const deleteProduct = async (id: number): Promise<void> => {
    await axios.delete(`${API_URL}/${id}`, { headers: authHeader() });
};

const productService = {
    getProducts,
    searchProducts,
    createProduct,
    updateProduct,
    deleteProduct,
};

export default productService;
