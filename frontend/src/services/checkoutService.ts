import axios from 'axios';
import authHeader from './authHeader';

const API_URL = '/self-checkout';

interface CheckoutRequest {
    productIds: number[];
    siteId: number;
}

const checkout = (productIds: number[], siteId: number) => {
    return axios.post(
        `${API_URL}/checkout`,
        { productIds, siteId },
        { headers: authHeader() }
    );
};

const checkoutService = {
    checkout,
};

export default checkoutService;
