import axios from 'axios';
import authHeader from './authHeader';

const API_URL = '/sites';

interface Site {
    id: number;
    name: string;
    location: string;
}

const getSites = async (): Promise<Site[]> => {
    const response = await axios.get(API_URL, { headers: authHeader() });
    return response.data;
};

const createSite = async (site: Omit<Site, 'id'>): Promise<Site> => {
    const response = await axios.post(API_URL, site, { headers: authHeader() });
    return response.data;
};

const updateSite = async (site: Site): Promise<void> => {
    await axios.put(`${API_URL}/${site.id}`, site, { headers: authHeader() });
};

const deleteSite = async (id: number): Promise<void> => {
    await axios.delete(`${API_URL}/${id}`, { headers: authHeader() });
};

const siteService = {
    getSites,
    createSite,
    updateSite,
    deleteSite,
};

export default siteService;
