import axios from 'axios';
import authHeader from './authHeader';

const API_URL = process.env.REACT_APP_API_URL || 'http://localhost:5000';

const getSitesReport = (format: 'pdf' | 'csv') => {
  return axios.get(`${API_URL}/api/reports/sites?format=${format}`, {
    headers: authHeader(),
    responseType: 'blob',
  });
};

const getProductsReport = (format: 'pdf' | 'csv') => {
    return axios.get(`${API_URL}/api/reports/products?format=${format}`, {
        headers: authHeader(),
        responseType: 'blob',
    });
};

const getInventoryReport = (format: 'pdf' | 'csv') => {
    return axios.get(`${API_URL}/api/reports/inventory?format=${format}`, {
        headers: authHeader(),
        responseType: 'blob',
    });
};

const getTransactionsReport = (format: 'pdf' | 'csv') => {
    return axios.get(`${API_URL}/api/reports/transactions?format=${format}`, {
        headers: authHeader(),
        responseType: 'blob',
    });
};

const reportService = {
  getSitesReport,
  getProductsReport,
  getInventoryReport,
  getTransactionsReport,
};

export default reportService;
