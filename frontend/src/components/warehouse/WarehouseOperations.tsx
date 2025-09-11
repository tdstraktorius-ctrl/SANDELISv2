import React, { useState, useRef, useEffect } from 'react';
import productService from '../../services/productService';
import warehouseService from '../../services/warehouseService';

// I'll define these interfaces in a more appropriate place later
interface Product {
    id: number;
    name: string;
    legacyCode: string;
    barcode: string;
}

interface TransactionItem {
    productId: number;
    productName: string;
    quantity: number;
}

const WarehouseOperations: React.FC = () => {
    const [transactionType, setTransactionType] = useState<'receive' | 'pick' | 'return'>('receive');
    const [searchQuery, setSearchQuery] = useState('');
    const [foundProduct, setFoundProduct] = useState<Product | null>(null);
    const [quantity, setQuantity] = useState(1);
    const [transactionItems, setTransactionItems] = useState<TransactionItem[]>([]);
    const [isLoading, setIsLoading] = useState(false);
    const [error, setError] = useState<string | null>(null);

    const quantityInputRef = useRef<HTMLInputElement>(null);

    useEffect(() => {
        if (foundProduct && quantityInputRef.current) {
            quantityInputRef.current.focus();
        }
    }, [foundProduct]);

    const handleSearch = async (e: React.FormEvent) => {
        e.preventDefault();
        setError(null);
        setFoundProduct(null);

        if (!searchQuery.trim()) {
            setError("Please enter a search term.");
            return;
        }

        setIsLoading(true);
        try {
            const results = await productService.searchProducts(searchQuery);
            if (results.length === 1) {
                setFoundProduct(results[0]);
                setSearchQuery(''); // Clear search input
            } else if (results.length > 1) {
                // For now, just take the first result.
                // A better implementation would show a selection list.
                setFoundProduct(results[0]);
                setSearchQuery(''); // Clear search input
            } else {
                setError('No product found.');
            }
        } catch (err) {
            setError('Failed to search for products.');
            console.error(err);
        } finally {
            setIsLoading(false);
        }
    };

    const handleAddItem = () => {
        if (!foundProduct) return;

        // Check if item already exists in the list to avoid duplicates
        // A better implementation would be to increment the quantity
        const existingItem = transactionItems.find(item => item.productId === foundProduct.id);
        if (existingItem) {
            setError("Product already added to the transaction. You can edit it from the list.");
            return;
        }

        const newItem: TransactionItem = {
            productId: foundProduct.id,
            productName: foundProduct.name,
            quantity: quantity,
        };

        setTransactionItems([...transactionItems, newItem]);

        // Reset for next item
        setFoundProduct(null);
        setQuantity(1);
        setError(null);
    };

    const handleCompleteTransaction = async () => {
        if (transactionItems.length === 0) {
            setError("Cannot complete an empty transaction.");
            return;
        }

        setIsLoading(true);
        setError(null);
        try {
            await warehouseService.createWarehouseTransaction({
                transactionType: transactionType,
                items: transactionItems.map(({ productId, quantity }) => ({ productId, quantity })),
                siteId: 1, // Hardcoded for now
            });

            // Reset state after successful transaction
            setTransactionItems([]);
            setFoundProduct(null);
            setSearchQuery('');
            setQuantity(1);
            alert('Transaction completed successfully!');
        } catch (err) {
            setError('Failed to complete transaction.');
            console.error(err);
        } finally {
            setIsLoading(false);
        }
    };

    return (
        <div>
            <h2>Warehouse Operations</h2>
            <div>
                <button onClick={() => setTransactionType('receive')}>Receive</button>
                <button onClick={() => setTransactionType('pick')}>Pick</button>
                <button onClick={() => setTransactionType('return')}>Return</button>
            </div>
            <hr />
            <h3>{transactionType.toUpperCase()} Transaction</h3>

            <form onSubmit={handleSearch}>
                <label>
                    Find Product (Name, Barcode, Legacy Code):
                    <input
                        type="text"
                        value={searchQuery}
                        onChange={(e) => setSearchQuery(e.target.value)}
                        placeholder="Scan or type..."
                    />
                </label>
                <button type="submit" disabled={isLoading}>
                    {isLoading ? 'Searching...' : 'Search'}
                </button>
            </form>

            {foundProduct && (
                <div>
                    <h4>{foundProduct.name}</h4>
                    <label>
                        Quantity:
                        <input
                            ref={quantityInputRef}
                            type="number"
                            value={quantity}
                            onChange={(e) => setQuantity(parseInt(e.target.value, 10))}
                            min="1"
                        />
                    </label>
                    <button onClick={handleAddItem}>Add to Transaction</button>
                </div>
            )}

            <hr />

            <h3>Current Transaction</h3>
            <ul>
                {transactionItems.map((item, index) => (
                    <li key={index}>
                        {item.productName} - Quantity: {item.quantity}
                    </li>
                ))}
            </ul>

            {transactionItems.length > 0 && (
                <button onClick={handleCompleteTransaction} disabled={isLoading}>
                    {isLoading ? 'Processing...' : `Complete ${transactionType.toUpperCase()} Transaction`}
                </button>
            )}

            {error && <p style={{ color: 'red' }}>{error}</p>}
        </div>
    );
};

export default WarehouseOperations;
