"use client";
import React, { useEffect, useState, useCallback } from 'react';
import { productsApi, categoriesApi, Product, ProductCategory, ApiError } from '@/lib/api';
import { DataTable, Column } from '@/components/DataTable';
import { Button } from '@/components/Button';
import { Modal } from '@/components/Modal';
import { Input } from '@/components/Input';
import { Select } from '@/components/Select';
import { ConfirmDialog } from '@/components/ConfirmDialog';
import { useToast } from '@/components/ToastProvider';
import { format } from 'date-fns';
import { toLocalDate } from '@/lib/date';

interface ProductFormState {
  productName: string;
  productCategoryId: string; // keep as string for select binding
}

export default function ProductsPage() {
  const { success, error } = useToast();
  const [products, setProducts] = useState<Product[]>([]);
  const [categories, setCategories] = useState<ProductCategory[]>([]);
  const [loading, setLoading] = useState(false);
  const [modalOpen, setModalOpen] = useState(false);
  const [deleteOpen, setDeleteOpen] = useState(false);
  const [saving, setSaving] = useState(false);
  const [deleting, setDeleting] = useState(false);
  const [current, setCurrent] = useState<Product | null>(null);
  const [form, setForm] = useState<ProductFormState>({ productName: '', productCategoryId: '' });

  const load = useCallback(async () => {
    setLoading(true);
    try {
      const [pRes, cRes] = await Promise.all([productsApi.list(), categoriesApi.list()]);
      setProducts(pRes.items || []);
      setCategories(cRes.items || []);
    } catch (err) {
      console.error('Failed to load products:', err);
      error('Failed to load products');
      setProducts([]);
      setCategories([]);
    } finally {
      setLoading(false);
    }
  }, [error]);

  useEffect(() => { load(); }, [load]);

  const openCreate = () => {
    setCurrent(null);
    setForm({ productName: '', productCategoryId: '' });
    setModalOpen(true);
  };
  const openEdit = (p: Product) => {
    setCurrent(p);
    setForm({ productName: p.productName, productCategoryId: String(p.productCategoryId) });
    setModalOpen(true);
  };
  const onSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!form.productCategoryId) return error('Select a category');
    setSaving(true);
    try {
      const payload = { productName: form.productName, productCategoryId: Number(form.productCategoryId) };
      if (current) {
        await productsApi.update(current.id, payload);
        success('Product updated');
      } else {
        await productsApi.create(payload);
        success('Product created');
      }
      setModalOpen(false);
      load();
    } catch (err) {
      const apiErr = err as ApiError;
      let message = 'Operation failed';
      const details = apiErr.details;
      if (Array.isArray(details) && details.length > 0) {
        const first = details[0] as Record<string, unknown>;
        const maybeMsg = (first.errorMessage || first.message) as string | undefined;
        if (maybeMsg) message = maybeMsg;
      }
      error(message);
    } finally {
      setSaving(false);
    }
  };
  const confirmDelete = (p: Product) => {
    setCurrent(p);
    setDeleteOpen(true);
  };
  const doDelete = async () => {
    if (!current) return;
    setDeleting(true);
    try {
      await productsApi.delete(current.id);
      success('Product deleted');
      setDeleteOpen(false);
      load();
    } catch {
      error('Delete failed');
    } finally {
      setDeleting(false);
    }
  };

  const columns: Column<Product>[] = [
    { key: 'productName', header: 'Name' },
    { key: 'productCategoryName', header: 'Category', render: r => r.productCategoryName || '—' },
    { key: 'createdAt', header: 'Created', render: r => {
      const d = toLocalDate(r.createdAt);
      return d ? format(d, 'PP p') : '—';
    } },
  ];

  return (
    <div className="space-y-6">
      <div className="flex items-center justify-between">
        <h1 className="text-xl font-semibold tracking-tight">Products</h1>
        <Button onClick={openCreate}>New Product</Button>
      </div>
      <DataTable
        data={products}
        columns={columns}
        loading={loading}
        onEdit={openEdit}
        onDelete={confirmDelete}
      />

      <Modal open={modalOpen} onClose={() => setModalOpen(false)} title={current ? 'Edit Product' : 'New Product'}>
        <form onSubmit={onSubmit} className="space-y-4">
          <Input
            label="Name"
            value={form.productName}
            onChange={e => setForm(prev => ({ ...prev, productName: e.target.value }))}
            required
          />
          <Select
            label="Category"
            value={form.productCategoryId}
            onChange={e => setForm(prev => ({ ...prev, productCategoryId: e.target.value }))}
            options={categories.map(c => ({ value: c.id, label: c.productCategoryName }))}
            required
          />
          <div className="flex justify-end gap-2 pt-2">
            <Button type="button" variant="ghost" onClick={() => setModalOpen(false)}>Cancel</Button>
            <Button type="submit" loading={saving}>{current ? 'Update' : 'Create'}</Button>
          </div>
        </form>
      </Modal>

      <ConfirmDialog
        open={deleteOpen}
        onCancel={() => setDeleteOpen(false)}
        onConfirm={doDelete}
        confirming={deleting}
        message={`Delete product "${current?.productName}"? This action cannot be undone.`}
      />
    </div>
  );
}
