import React from 'react';
import reportService from '../../services/reportService';

const ReportsComponent: React.FC = () => {
    const handleDownload = async (reportType: 'sites' | 'products' | 'inventory' | 'transactions', format: 'pdf' | 'csv') => {
        try {
            let response;
            if (reportType === 'sites') {
                response = await reportService.getSitesReport(format);
            } else if (reportType === 'products') {
                response = await reportService.getProductsReport(format);
            } else if (reportType === 'inventory') {
                response = await reportService.getInventoryReport(format);
            } else {
                response = await reportService.getTransactionsReport(format);
            }

            const url = window.URL.createObjectURL(new Blob([response.data]));
            const link = document.createElement('a');
            link.href = url;
            link.setAttribute('download', `${reportType}-report.${format}`);
            document.body.appendChild(link);
            link.click();
        } catch (error) {
            console.error('Error downloading report:', error);
        }
    };

    return (
        <div>
            <h2>Reports</h2>
            <div style={{ marginBottom: '20px' }}>
                <h3>Sites</h3>
                <button onClick={() => handleDownload('sites', 'pdf')}>Download Sites Report (PDF)</button>
                <button onClick={() => handleDownload('sites', 'csv')}>Download Sites Report (CSV)</button>
            </div>
            <div style={{ marginBottom: '20px' }}>
                <h3>Products</h3>
                <button onClick={() => handleDownload('products', 'pdf')}>Download Products Report (PDF)</button>
                <button onClick={() => handleDownload('products', 'csv')}>Download Products Report (CSV)</button>
            </div>
            <div style={{ marginBottom: '20px' }}>
                <h3>Inventory</h3>
                <button onClick={() => handleDownload('inventory', 'pdf')}>Download Inventory Report (PDF)</button>
                <button onClick={() => handleDownload('inventory', 'csv')}>Download Inventory Report (CSV)</button>
            </div>
            <div style={{ marginBottom: '20px' }}>
                <h3>Transactions</h3>
                <button onClick={() => handleDownload('transactions', 'pdf')}>Download Transactions Report (PDF)</button>
                <button onClick={() => handleDownload('transactions', 'csv')}>Download Transactions Report (CSV)</button>
            </div>
        </div>
    );
};

export default ReportsComponent;
