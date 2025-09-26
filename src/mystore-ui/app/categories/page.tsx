"use client";
import React, { useState, useRef, useEffect } from 'react';
import { categoriesApi, ProductCategory, ApiError } from '@/lib/api';
import { InfiniteScrollTable } from '@/components/InfiniteScrollTable';
import { Column } from '@/components/DataTable';
import { Button } from '@/components/Button';
import { Modal } from '@/components/Modal';
import { Input } from '@/components/Input';
import { ConfirmDialog } from '@/components/ConfirmDialog';
import { useToast } from '@/components/ToastProvider';
import { useInfiniteCategoriesFlat } from '@/hooks/useInfiniteCategories';
import { SCROLL_CONFIG } from '@/lib/config/pagination';
import { format } from 'date-fns';
import { toLocalDate } from '@/lib/date';

interface CategoryFormState {
  productCategoryName: string;
}

export default function CategoriesPage() {
  const { success, error } = useToast();
  const [modalOpen, setModalOpen] = useState(false);
  const [deleteOpen, setDeleteOpen] = useState(false);
  const [saving, setSaving] = useState(false);
  const [deleting, setDeleting] = useState(false);
  const [current, setCurrent] = useState<ProductCategory | null>(null);
  const [form, setForm] = useState<CategoryFormState>({ productCategoryName: '' });

  // Use React Query infinite scroll hook
  const {
    categories,
    isLoading,
    error: loadError,
    hasNextPage,
    isFetchingNextPage,
    fetchNextPage,
    refetch,
  } = useInfiniteCategoriesFlat(); // Uses default page size from configuration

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

  const openCreate = () => {
    setCurrent(null);
    setForm({ productCategoryName: '' });
    setModalOpen(true);
  };
  const openEdit = (c: ProductCategory) => {
    setCurrent(c);
    setForm({ productCategoryName: c.productCategoryName });
    setModalOpen(true);
  };
  const onSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setSaving(true);
    try {
      if (current) {
        await categoriesApi.update(current.id, form);
        success('Category updated');
      } else {
        await categoriesApi.create(form);
        success('Category created');
      }
      setModalOpen(false);
      refetch();
    } catch (err) {
      const apiErr = err as ApiError;
      let message = 'Operation failed';
      const details = apiErr.details as unknown;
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
  const confirmDelete = (c: ProductCategory) => {
    setCurrent(c);
    setDeleteOpen(true);
  };
  const doDelete = async () => {
    if (!current) return;
    setDeleting(true);
    try {
      await categoriesApi.delete(current.id);
      success('Category deleted');
      setDeleteOpen(false);
      refetch();
    } catch {
      error('Delete failed');
    } finally {
      setDeleting(false);
    }
  };

  const columns: Column<ProductCategory>[] = [
    { key: 'productCategoryName', header: 'Name' },
    { key: 'createdAt', header: 'Created', render: r => {
      const d = toLocalDate(r.createdAt);
      return d ? format(d, 'PP p') : '—';
    } },
  ];

  return (
    <div className="space-y-6">
      <div className="flex items-center justify-between">
        <h1 className="text-xl font-semibold tracking-tight">Product Categories</h1>
        <Button onClick={openCreate}>New Category</Button>
      </div>
      <InfiniteScrollTable
        data={categories}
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
        emptyMessage="No categories found. Click 'New Category' to create your first category."
      />
      {/* Invisible div for intersection observer */}
      {hasNextPage && <div ref={observerRef} className="h-4" />}

      <Modal open={modalOpen} onClose={() => setModalOpen(false)} title={current ? 'Edit Category' : 'New Category'}>
        <form onSubmit={onSubmit} className="space-y-4">
          <Input
            label="Name"
            value={form.productCategoryName}
            onChange={e => setForm({ productCategoryName: e.target.value })}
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
        message={`Delete category "${current?.productCategoryName}"? This action cannot be undone.`}
      />
    </div>
  );
}
