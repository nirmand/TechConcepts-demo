"use client";
import React, { useEffect, useState, useCallback, useRef } from 'react';
import { productsApi, categoriesApi, Product, ProductCategory, ApiError } from '@/lib/api';
import { InfiniteScrollTable } from '@/components/InfiniteScrollTable';
import { Column } from '@/components/DataTable';
import { Button } from '@/components/Button';
import { Modal } from '@/components/Modal';
import { Input } from '@/components/Input';
import { Select } from '@/components/Select';
import { ConfirmDialog } from '@/components/ConfirmDialog';
import { useToast } from '@/components/ToastProvider';
import { useInfiniteProductsFlat } from '@/hooks/useInfiniteProducts';
import { SCROLL_CONFIG } from '@/lib/config/pagination';
import { format } from 'date-fns';
import { toLocalDate } from '@/lib/date';

interface ProductFormState {
  productName: string;
  productCategoryId: string; // keep as string for select binding
}

export default function ProductsPage() {
  const { success, error } = useToast();
  const [categories, setCategories] = useState<ProductCategory[]>([]);
  const [modalOpen, setModalOpen] = useState(false);
  const [deleteOpen, setDeleteOpen] = useState(false);
  const [saving, setSaving] = useState(false);
  const [deleting, setDeleting] = useState(false);
  const [current, setCurrent] = useState<Product | null>(null);
  const [form, setForm] = useState<ProductFormState>({ productName: '', productCategoryId: '' });

  // Use React Query infinite scroll hook
  const {
    products,
    isLoading,
    error: loadError,
    hasNextPage,
    isFetchingNextPage,
    fetchNextPage,
    refetch,
  } = useInfiniteProductsFlat(); // Uses default page size from configuration

  // Create refs for intersection observer
  const observerRef = useRef<HTMLDivElement>(null);
  
  // Auto-fetch next page when reaching the bottom
  useEffect(() => {
    if (!hasNextPage || isFetchingNextPage) return;

    const observer = new IntersectionObserver(
      (entries) => {
        if (entries[0].isIntersecting) {
          fetchNextPage();
        }
      },
      { threshold: SCROLL_CONFIG.INTERSECTION_THRESHOLD }
    );

    if (observerRef.current) {
      observer.observe(observerRef.current);
    }

    return () => observer.disconnect();
  }, [hasNextPage, isFetchingNextPage, fetchNextPage]);

  // Load categories separately (they're needed for the form dropdown)
  const loadCategories = useCallback(async () => {
    try {
      const cRes = await categoriesApi.list();
      setCategories(cRes.items || []);
    } catch (err) {
      console.error('Failed to load categories:', err);
      error('Failed to load categories');
    }
  }, [error]);

  useEffect(() => { 
    loadCategories();
  }, [loadCategories]);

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
      refetch();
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
      refetch();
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
      <InfiniteScrollTable
        data={products}
        columns={columns}
        loading={isLoading}
        loadingMore={isFetchingNextPage}
        error={loadError ? (loadError as Error).message || 'An error occurred' : null}
        hasMore={hasNextPage}
        onEdit={openEdit}
        onDelete={confirmDelete}
        onRetry={() => refetch()}
        observerRef={(node: HTMLDivElement | null) => {
          if (node) observerRef.current = node;
        }}
        emptyMessage="No products found. Click 'New Product' to create your first product."
      />
      {/* Invisible div for intersection observer */}
      {hasNextPage && <div ref={observerRef} className="h-4" />}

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
