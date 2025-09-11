import React, { useState, useEffect } from 'react';
import transactionService from '../../services/transactionService';

interface Transaction {
    id: number;
    customerId: number;
    siteId: number;
    timestamp: string;
    transactionType: string;
}

const TransactionHistory: React.FC = () => {
    const [transactions, setTransactions] = useState<Transaction[]>([]);
    const [error, setError] = useState<string | null>(null);

    useEffect(() => {
        const fetchTransactions = async () => {
            try {
                const fetchedTransactions = await transactionService.getTransactions();
                setTransactions(fetchedTransactions);
            } catch (err) {
                setError('Failed to fetch transactions.');
                console.error(err);
            }
        };

        fetchTransactions();
    }, []);

    return (
        <div>
            <h2>Transaction History</h2>
            {error && <p style={{ color: 'red' }}>{error}</p>}
            <table style={{ width: '100%', marginTop: '20px' }}>
                <thead>
                    <tr>
                        <th>ID</th>
                        <th>Customer ID</th>
                        <th>Site ID</th>
                        <th>Timestamp</th>
                        <th>Type</th>
                    </tr>
                </thead>
                <tbody>
                    {transactions.map((transaction) => (
                        <tr key={transaction.id}>
                            <td>{transaction.id}</td>
                            <td>{transaction.customerId}</td>
                            <td>{transaction.siteId}</td>
                            <td>{new Date(transaction.timestamp).toLocaleString()}</td>
                            <td>{transaction.transactionType}</td>
                        </tr>
                    ))}
                </tbody>
            </table>
        </div>
    );
};

export default TransactionHistory;
