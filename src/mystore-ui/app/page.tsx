"use client";
import React, { useEffect, useState, useCallback } from 'react';
import { productsApi, Product, ApiError } from '@/lib/api';
import { DataTable, Column } from '@/components/DataTable';
import { format } from 'date-fns';
import { toLocalDate } from '@/lib/date';

export default function Home() {
  const [products, setProducts] = useState<Product[]>([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const load = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      const res = await productsApi.list();
      setProducts(res.items || []);
    } catch (err) {
      console.error('Failed to load products:', err);
      setError(err instanceof ApiError ? err.message : 'Failed to load products');
      setProducts([]); // Ensure products is always an array
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => { 
    load(); 
  }, [load]);

  const columns: Column<Product>[] = [
    { key: 'productName', header: 'Name' },
    { 
      key: 'productCategoryName', 
      header: 'Category', 
      render: (row) => row.productCategoryName || '—' 
    },
    {
      key: 'createdAt',
      header: 'Created',
      render: (row) => {
        const d = toLocalDate(row.createdAt);
        if (!d) return '—';
        try { return format(d, 'PP p'); } catch { return 'Invalid date'; }
      }
    },
  ];

  if (error) {
    return (
      <div className="space-y-6">
        <h1 className="text-xl font-semibold tracking-tight">Latest Products</h1>
        <div className="rounded-lg border border-red-200 bg-red-50 p-4">
          <div className="text-sm text-red-800">
            <strong>Error:</strong> {error}
          </div>
          <button 
            onClick={load}
            className="mt-2 rounded bg-red-100 px-3 py-1 text-sm font-medium text-red-800 hover:bg-red-200"
          >
            Try Again
          </button>
        </div>
      </div>
    );
  }

  return (
    <div className="space-y-6">
      <h1 className="text-xl font-semibold tracking-tight">Latest Products</h1>
      <DataTable 
        data={products} 
        columns={columns} 
        loading={loading}
        emptyMessage="No products available yet."
        aria-label="Latest products list"
      />
    </div>
  );
}
