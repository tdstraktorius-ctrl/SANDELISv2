import React, { useState, useEffect } from 'react';
import productService from '../services/productService';
import checkoutService from '../services/checkoutService';

interface Product {
    id: number;
    name: string;
    price: number;
    description: string;
}

const ClientDashboard: React.FC = () => {
    const [products, setProducts] = useState<Product[]>([]);
    const [cart, setCart] = useState<Product[]>([]);
    const [error, setError] = useState<string | null>(null);
    const [checkoutStatus, setCheckoutStatus] = useState<'idle' | 'loading' | 'success' | 'error'>('idle');

    useEffect(() => {
        const fetchProducts = async () => {
            try {
                const fetchedProducts = await productService.getProducts();
                setProducts(fetchedProducts);
            } catch (err) {
                setError('Failed to fetch products.');
                console.error(err);
            }
        };

        fetchProducts();
    }, []);

    const addToCart = (product: Product) => {
        setCart([...cart, product]);
    };

    const handleCheckout = async () => {
        setCheckoutStatus('loading');
        try {
            const productIds = cart.map((item) => item.id);
            await checkoutService.checkout(productIds, 1); // Hardcoded siteId
            setCheckoutStatus('success');
            setCart([]);
        } catch (err) {
            setCheckoutStatus('error');
            setError('Checkout failed. Please try again.');
            console.error(err);
        }
    };

    return (
        <div style={{ padding: '20px' }}>
            <h1>Products</h1>
            {error && <p style={{ color: 'red' }}>{error}</p>}
            <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fill, minmax(200px, 1fr))', gap: '20px' }}>
                {products.map((product) => (
                    <div key={product.id} style={{ border: '1px solid #ccc', padding: '10px', borderRadius: '5px' }}>
                        <h2>{product.name}</h2>
                        <p>{product.description}</p>
                        <p>Price: ${product.price}</p>
                        <button onClick={() => addToCart(product)} style={{ width: '100%', padding: '10px', fontSize: '16px' }}>
                            Add to Cart
                        </button>
                    </div>
                ))}
            </div>

            <hr style={{ margin: '20px 0' }} />

            <h1>Cart</h1>
            {cart.length === 0 ? (
                <p>Your cart is empty.</p>
            ) : (
                <div>
                    <ul>
                        {cart.map((item, index) => (
                            <li key={index}>{item.name} - ${item.price}</li>
                        ))}
                    </ul>
                    <button onClick={handleCheckout} style={{ padding: '15px', fontSize: '20px' }} disabled={checkoutStatus === 'loading'}>
                        {checkoutStatus === 'loading' ? 'Processing...' : 'Checkout'}
                    </button>
                    {checkoutStatus === 'success' && <p style={{ color: 'green' }}>Checkout successful!</p>}
                    {checkoutStatus === 'error' && <p style={{ color: 'red' }}>{error}</p>}
                </div>
            )}
        </div>
    );
};

export default ClientDashboard;
