import React, { useState, useEffect } from 'react';
import productService from '../../services/productService';
import ProductForm from './ProductForm';

interface Product {
    id: number;
    name: string;
    price: number;
    description: string;
}

const ProductManagement: React.FC = () => {
    const [products, setProducts] = useState<Product[]>([]);
    const [error, setError] = useState<string | null>(null);
    const [isModalOpen, setIsModalOpen] = useState(false);
    const [selectedProduct, setSelectedProduct] = useState<Product | null>(null);

    useEffect(() => {
        fetchProducts();
    }, []);

    const fetchProducts = async () => {
        try {
            const fetchedProducts = await productService.getProducts();
            setProducts(fetchedProducts);
        } catch (err) {
            setError('Failed to fetch products.');
            console.error(err);
        }
    };

    const handleDelete = async (id: number) => {
        if (window.confirm('Are you sure you want to delete this product?')) {
            try {
                await productService.deleteProduct(id);
                fetchProducts();
            } catch (err) {
                setError('Failed to delete product.');
                console.error(err);
            }
        }
    };

    const handleAdd = () => {
        setSelectedProduct(null);
        setIsModalOpen(true);
    };

    const handleEdit = (product: Product) => {
        setSelectedProduct(product);
        setIsModalOpen(true);
    };

    const handleSave = async (productData: Product | Omit<Product, 'id'>) => {
        try {
            if ('id' in productData) {
                await productService.updateProduct(productData);
            } else {
                await productService.createProduct(productData);
            }
            fetchProducts();
            setIsModalOpen(false);
            setSelectedProduct(null);
        } catch (err) {
            setError('Failed to save product.');
            console.error(err);
        }
    };

    return (
        <div>
            <h2>Product Management</h2>
            {error && <p style={{ color: 'red' }}>{error}</p>}
            <button onClick={handleAdd}>Add Product</button>
            {isModalOpen && (
                <ProductForm
                    product={selectedProduct}
                    onSave={handleSave}
                    onCancel={() => {
                        setIsModalOpen(false);
                        setSelectedProduct(null);
                    }}
                />
            )}
            <table style={{ width: '100%', marginTop: '20px' }}>
                <thead>
                    <tr>
                        <th>Name</th>
                        <th>Description</th>
                        <th>Price</th>
                        <th>Actions</th>
                    </tr>
                </thead>
                <tbody>
                    {products.map((product) => (
                        <tr key={product.id}>
                            <td>{product.name}</td>
                            <td>{product.description}</td>
                            <td>${product.price}</td>
                            <td>
                                <button onClick={() => handleEdit(product)}>Edit</button>
                                <button onClick={() => handleDelete(product.id)}>Delete</button>
                            </td>
                        </tr>
                    ))}
                </tbody>
            </table>
        </div>
    );
};

export default ProductManagement;
