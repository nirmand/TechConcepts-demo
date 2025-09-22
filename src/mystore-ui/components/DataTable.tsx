import React from 'react';
import { PencilSquareIcon, TrashIcon } from '@heroicons/react/24/outline';
import clsx from 'clsx';

export interface Column<T> {
  key: string;
  header: string;
  render?: (row: T) => React.ReactNode;
  className?: string;
}

interface DataTableProps<T> {
  data: T[];
  columns: Column<T>[];
  onEdit?: (row: T) => void;
  onDelete?: (row: T) => void;
  loading?: boolean;
  emptyMessage?: string;
}

export function DataTable<T extends { id: number }>({ data, columns, onEdit, onDelete, loading, emptyMessage = 'No records found.' }: DataTableProps<T>) {
  return (
    <div className="overflow-hidden rounded-lg border border-slate-200 dark:border-slate-700">
      <table className="min-w-full divide-y divide-slate-200 dark:divide-slate-700">
        <thead className="bg-slate-50 dark:bg-slate-800">
          <tr>
            {columns.map(col => (
              <th key={col.key} className={clsx('px-4 py-2 text-left text-xs font-semibold uppercase tracking-wide text-slate-600 dark:text-slate-300', col.className)}>
                {col.header}
              </th>
            ))}
            {(onEdit || onDelete) && <th className="px-4 py-2 text-right text-xs font-semibold uppercase tracking-wide text-slate-600 dark:text-slate-300">Actions</th>}
          </tr>
        </thead>
        <tbody className="divide-y divide-slate-100 dark:divide-slate-800 bg-white dark:bg-slate-900">
          {loading ? (
            <tr><td colSpan={columns.length + 1}><div className="p-6 text-center text-sm text-slate-500 animate-pulse">Loading...</div></td></tr>
          ) : data.length === 0 ? (
            <tr><td colSpan={columns.length + 1}><div className="p-6 text-center text-sm text-slate-500">{emptyMessage}</div></td></tr>
          ) : data.map(row => (
            <tr key={row.id} className="hover:bg-slate-50/60 dark:hover:bg-slate-800/40">
              {columns.map(col => (
                <td key={col.key} className={clsx('px-4 py-2 text-sm text-slate-700 dark:text-slate-200', col.className)}>
                  {col.render ? col.render(row) : (row as Record<string, unknown>)[col.key] as React.ReactNode}
                </td>
              ))}
              {(onEdit || onDelete) && (
                <td className="px-4 py-2 text-sm text-right">
                  <div className="flex justify-end gap-2">
                    {onEdit && <button onClick={() => onEdit(row)} className="text-blue-600 hover:text-blue-500"><PencilSquareIcon className="h-5 w-5" /></button>}
                    {onDelete && <button onClick={() => onDelete(row)} className="text-red-600 hover:text-red-500"><TrashIcon className="h-5 w-5" /></button>}
                  </div>
                </td>
              )}
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}
