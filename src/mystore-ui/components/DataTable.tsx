import React from 'react';
import { PencilSquareIcon, TrashIcon } from '@heroicons/react/24/outline';
import clsx from 'clsx';
import { LoadingSpinner } from './LoadingSpinner';

export interface Column<T> {
  key: string;
  header: string;
  render?: (row: T) => React.ReactNode;
  className?: string;
  sortable?: boolean;
}

interface DataTableProps<T> {
  data?: T[] | null;
  columns: Column<T>[];
  onEdit?: (row: T) => void;
  onDelete?: (row: T) => void;
  loading?: boolean;
  emptyMessage?: string;
  className?: string;
  'aria-label'?: string;
}

export const DataTable = <T extends { id: number | string }>({ 
  data = [], 
  columns = [], 
  onEdit, 
  onDelete, 
  loading = false, 
  emptyMessage = 'No records found.',
  className,
  'aria-label': ariaLabel = 'Data table'
}: DataTableProps<T>) => {
  // Safely handle data and columns
  const safeData = Array.isArray(data) ? data : [];
  const safeColumns = Array.isArray(columns) ? columns : [];
  const hasActions = Boolean(onEdit || onDelete);

  if (safeColumns.length === 0) {
    return (
      <div className="rounded-lg border border-slate-200 dark:border-slate-700 p-6">
        <div className="text-center text-sm text-slate-500">No columns defined</div>
      </div>
    );
  }

  return (
    <div className={clsx(
      "overflow-hidden rounded-lg border border-slate-200 dark:border-slate-700",
      className
    )}>
      <table 
        className="min-w-full divide-y divide-slate-200 dark:divide-slate-700"
        role="table"
        aria-label={ariaLabel}
      >
        <thead className="bg-slate-50 dark:bg-slate-800">
          <tr role="row">
            {safeColumns.map(col => (
              <th 
                key={col.key} 
                className={clsx(
                  'px-4 py-2 text-left text-xs font-semibold uppercase tracking-wide text-slate-600 dark:text-slate-300',
                  col.className
                )}
                role="columnheader"
                scope="col"
              >
                {col.header}
              </th>
            ))}
            {hasActions && (
              <th 
                className="px-4 py-2 text-right text-xs font-semibold uppercase tracking-wide text-slate-600 dark:text-slate-300"
                role="columnheader"
                scope="col"
              >
                Actions
              </th>
            )}
          </tr>
        </thead>
        <tbody className="divide-y divide-slate-100 dark:divide-slate-800 bg-white dark:bg-slate-900">
          {loading && (
            <tr>
              <td 
                colSpan={safeColumns.length + (hasActions ? 1 : 0)}
              >
                <div className="p-6 text-center text-sm text-slate-500">
                  <div className="inline-flex items-center gap-2">
                    <LoadingSpinner size="sm" />
                    Loading...
                  </div>
                </div>
              </td>
            </tr>
          )}
          {!loading && safeData.length === 0 && (
            <tr>
              <td 
                colSpan={safeColumns.length + (hasActions ? 1 : 0)}
              >
                <div className="p-6 text-center text-sm text-slate-500">{emptyMessage}</div>
              </td>
            </tr>
          )}
          {!loading && safeData.length > 0 && (
            safeData.map((row, rowIndex) => (
              <tr 
                key={row.id} 
                className="hover:bg-slate-50/60 dark:hover:bg-slate-800/40"
              >
                {safeColumns.map(col => (
                  <td 
                    key={col.key} 
                    className={clsx('px-4 py-2 text-sm text-slate-700 dark:text-slate-200', col.className)}
                  >
                    {col.render ? col.render(row) : (row as Record<string, unknown>)[col.key] as React.ReactNode}
                  </td>
                ))}
                {hasActions && (
                  <td className="px-4 py-2 text-sm text-right">
                    <div className="flex justify-end gap-2">
                      {onEdit && (
                        <button 
                          onClick={() => onEdit(row)} 
                          className="text-blue-600 hover:text-blue-500 focus:outline-none focus:ring-2 focus:ring-blue-500 focus:ring-offset-1 rounded p-1"
                          aria-label={`Edit row ${rowIndex + 1}`}
                          type="button"
                        >
                          <PencilSquareIcon className="h-5 w-5" />
                        </button>
                      )}
                      {onDelete && (
                        <button 
                          onClick={() => onDelete(row)} 
                          className="text-red-600 hover:text-red-500 focus:outline-none focus:ring-2 focus:ring-red-500 focus:ring-offset-1 rounded p-1"
                          aria-label={`Delete row ${rowIndex + 1}`}
                          type="button"
                        >
                          <TrashIcon className="h-5 w-5" />
                        </button>
                      )}
                    </div>
                  </td>
                )}
              </tr>
            ))
          )}
        </tbody>
      </table>
    </div>
  );
}

// Add display name for debugging
(DataTable as unknown as { displayName: string }).displayName = 'DataTable';
