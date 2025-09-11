import React, { useState, useEffect } from 'react';

interface Site {
    id: number;
    name: string;
    location: string;
}

interface SiteFormProps {
    site: Site | null;
    onSave: (site: Site | Omit<Site, 'id'>) => void;
    onCancel: () => void;
}

const SiteForm: React.FC<SiteFormProps> = ({ site, onSave, onCancel }) => {
    const [formData, setFormData] = useState({
        name: '',
        location: '',
    });

    useEffect(() => {
        if (site) {
            setFormData({
                name: site.name,
                location: site.location,
            });
        }
    }, [site]);

    const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
        const { name, value } = e.target;
        setFormData((prev) => ({
            ...prev,
            [name]: value,
        }));
    };

    const handleSubmit = (e: React.FormEvent) => {
        e.preventDefault();
        onSave(site ? { ...site, ...formData } : formData);
    };

    return (
        <div style={{ position: 'fixed', top: 0, left: 0, right: 0, bottom: 0, backgroundColor: 'rgba(0,0,0,0.5)', display: 'flex', justifyContent: 'center', alignItems: 'center' }}>
            <div style={{ backgroundColor: 'white', padding: '20px', borderRadius: '5px' }}>
                <h2>{site ? 'Edit Site' : 'Add Site'}</h2>
                <form onSubmit={handleSubmit}>
                    <div>
                        <label>Name</label>
                        <input type="text" name="name" value={formData.name} onChange={handleChange} required />
                    </div>
                    <div>
                        <label>Location</label>
                        <input type="text" name="location" value={formData.location} onChange={handleChange} required />
                    </div>
                    <button type="submit">Save</button>
                    <button type="button" onClick={onCancel}>Cancel</button>
                </form>
            </div>
        </div>
    );
};

export default SiteForm;
