"use client";
import React, { useEffect, useState, useCallback } from 'react';
import { productsApi, Product } from '@/lib/api';
import { DataTable, Column } from '@/components/DataTable';
import { format } from 'date-fns';

export default function Home() {
  const [products, setProducts] = useState<Product[]>([]);
  const [loading, setLoading] = useState(false);

  const load = useCallback(async () => {
    setLoading(true);
    try {
  const res = await productsApi.list();
  setProducts(res.items as Product[]);
    } catch {
      // silent for home page
    } finally {
      setLoading(false);
    }
  }, []);
  useEffect(() => { load(); }, [load]);

  const columns: Column<Product>[] = [
    { key: 'productName', header: 'Name' },
    { key: 'productCategoryName', header: 'Category', render: r => r.productCategoryName || '—' },
    { key: 'createdAt', header: 'Created', render: r => r.createdAt ? format(new Date(r.createdAt), 'PP p') : '—' },
  ];

  return (
    <div className="space-y-6">
      <h1 className="text-xl font-semibold tracking-tight">Latest Products</h1>
      <DataTable data={products} columns={columns} loading={loading} />
    </div>
  );
}
