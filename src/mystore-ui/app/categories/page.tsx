"use client";
import React, { useEffect, useState, useCallback } from 'react';
import { categoriesApi, ProductCategory, ApiError } from '@/lib/api';
import { DataTable, Column } from '@/components/DataTable';
import { Button } from '@/components/Button';
import { Modal } from '@/components/Modal';
import { Input } from '@/components/Input';
import { ConfirmDialog } from '@/components/ConfirmDialog';
import { useToast } from '@/components/ToastProvider';
import { format } from 'date-fns';
import { toLocalDate } from '@/lib/date';

interface CategoryFormState {
  productCategoryName: string;
}

export default function CategoriesPage() {
  const { success, error } = useToast();
  const [categories, setCategories] = useState<ProductCategory[]>([]);
  const [loading, setLoading] = useState(false);
  const [modalOpen, setModalOpen] = useState(false);
  const [deleteOpen, setDeleteOpen] = useState(false);
  const [saving, setSaving] = useState(false);
  const [deleting, setDeleting] = useState(false);
  const [current, setCurrent] = useState<ProductCategory | null>(null);
  const [form, setForm] = useState<CategoryFormState>({ productCategoryName: '' });

  const load = useCallback(async () => {
    setLoading(true);
    try {
      const res = await categoriesApi.list();
      setCategories(res.items || []);
    } catch (err) {
      console.error('Failed to load categories:', err);
      error('Failed to load categories');
      setCategories([]);
    } finally {
      setLoading(false);
    }
  }, [error]);

  useEffect(() => { load(); }, [load]);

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
      load();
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
      load();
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
      <DataTable
        data={categories}
        columns={columns}
        loading={loading}
        onEdit={openEdit}
        onDelete={confirmDelete}
      />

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
