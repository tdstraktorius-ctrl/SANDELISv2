import React, { useState, useEffect } from 'react';
import siteService from '../../services/siteService';
import SiteForm from './SiteForm';

interface Site {
    id: number;
    name: string;
    location: string;
}

const SiteManagement: React.FC = () => {
    const [sites, setSites] = useState<Site[]>([]);
    const [error, setError] = useState<string | null>(null);
    const [isModalOpen, setIsModalOpen] = useState(false);
    const [selectedSite, setSelectedSite] = useState<Site | null>(null);

    useEffect(() => {
        fetchSites();
    }, []);

    const fetchSites = async () => {
        try {
            const fetchedSites = await siteService.getSites();
            setSites(fetchedSites);
        } catch (err) {
            setError('Failed to fetch sites.');
            console.error(err);
        }
    };

    const handleAdd = () => {
        setSelectedSite(null);
        setIsModalOpen(true);
    };

    const handleEdit = (site: Site) => {
        setSelectedSite(site);
        setIsModalOpen(true);
    };

    const handleSave = async (siteData: Site | Omit<Site, 'id'>) => {
        try {
            if ('id' in siteData) {
                await siteService.updateSite(siteData);
            } else {
                await siteService.createSite(siteData);
            }
            fetchSites();
            setIsModalOpen(false);
            setSelectedSite(null);
        } catch (err) {
            setError('Failed to save site.');
            console.error(err);
        }
    };

    const handleDelete = async (id: number) => {
        if (window.confirm('Are you sure you want to delete this site?')) {
            try {
                await siteService.deleteSite(id);
                fetchSites();
            } catch (err) {
                setError('Failed to delete site.');
                console.error(err);
            }
        }
    };

    return (
        <div>
            <h2>Site Management</h2>
            {error && <p style={{ color: 'red' }}>{error}</p>}
            <button onClick={handleAdd}>Add Site</button>
            {isModalOpen && (
                <SiteForm
                    site={selectedSite}
                    onSave={handleSave}
                    onCancel={() => {
                        setIsModalOpen(false);
                        setSelectedSite(null);
                    }}
                />
            )}
            <table style={{ width: '100%', marginTop: '20px' }}>
                <thead>
                    <tr>
                        <th>Name</th>
                        <th>Location</th>
                        <th>Actions</th>
                    </tr>
                </thead>
                <tbody>
                    {sites.map((site) => (
                        <tr key={site.id}>
                            <td>{site.name}</td>
                            <td>{site.location}</td>
                            <td>
                                <button onClick={() => handleEdit(site)}>Edit</button>
                                <button onClick={() => handleDelete(site.id)}>Delete</button>
                            </td>
                        </tr>
                    ))}
                </tbody>
            </table>
        </div>
    );
};

export default SiteManagement;
