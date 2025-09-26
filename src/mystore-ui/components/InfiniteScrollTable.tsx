import React from 'react';
import { PencilSquareIcon, TrashIcon } from '@heroicons/react/24/outline';
import clsx from 'clsx';
import { LoadingSpinner } from './LoadingSpinner';
import { Column } from './DataTable';

interface InfiniteScrollTableProps<T> {
  data?: T[] | null;
  columns: Column<T>[];
  onEdit?: (row: T) => void;
  onDelete?: (row: T) => void;
  loading?: boolean;
  loadingMore?: boolean;
  error?: string | null;
  hasMore?: boolean;
  emptyMessage?: string;
  errorMessage?: string;
  className?: string;
  'aria-label'?: string;
  onRetry?: () => void;
  observerRef?: (node: HTMLDivElement | null) => void;
}

export const InfiniteScrollTable = <T extends { id: number | string }>({
  data = [],
  columns = [],
  onEdit,
  onDelete,
  loading = false,
  loadingMore = false,
  error = null,
  hasMore = false,
  emptyMessage = 'No records found.',
  errorMessage = 'Failed to load data.',
  className,
  'aria-label': ariaLabel = 'Infinite scroll data table',
  onRetry,
  observerRef,
}: InfiniteScrollTableProps<T>) => {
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

  // Show initial loading state
  if (loading && safeData.length === 0) {
    return (
      <div className={clsx(
        "overflow-hidden rounded-lg border border-slate-200 dark:border-slate-700",
        className
      )}>
        <div className="p-12 text-center">
          <LoadingSpinner size="lg" />
          <p className="mt-4 text-sm text-slate-500">Loading...</p>
        </div>
      </div>
    );
  }

  // Show error state
  if (error && safeData.length === 0) {
    return (
      <div className={clsx(
        "overflow-hidden rounded-lg border border-slate-200 dark:border-slate-700",
        className
      )}>
        <div className="p-12 text-center">
          <div className="text-red-500 mb-4">
            <svg className="mx-auto h-12 w-12" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={1} d="M12 8v4m0 4h.01M21 12a9 9 0 11-18 0 9 9 0 0118 0z" />
            </svg>
          </div>
          <p className="text-sm text-slate-600 mb-4">{errorMessage}</p>
          {onRetry && (
            <button
              onClick={onRetry}
              className="inline-flex items-center px-4 py-2 text-sm font-medium text-blue-600 bg-blue-50 rounded-md hover:bg-blue-100 focus:outline-none focus:ring-2 focus:ring-blue-500 focus:ring-offset-2"
            >
              Try Again
            </button>
          )}
        </div>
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
        <tbody className="bg-white dark:bg-slate-900 divide-y divide-slate-200 dark:divide-slate-700">
          {safeData.length === 0 ? (
            <tr>
              <td 
                colSpan={safeColumns.length + (hasActions ? 1 : 0)} 
                className="px-4 py-8 text-center text-sm text-slate-500"
              >
                {emptyMessage}
              </td>
            </tr>
          ) : (
            safeData.map((row, index) => (
              <tr 
                key={row.id || index} 
                className="hover:bg-slate-50 dark:hover:bg-slate-800/50 transition-colors"
                role="row"
              >
                {safeColumns.map(col => (
                  <td 
                    key={col.key} 
                    className={clsx(
                      'px-4 py-3 text-sm text-slate-900 dark:text-slate-100',
                      col.className
                    )}
                    role="cell"
                  >
                    {col.render 
                      ? col.render(row)
                      : String((row as Record<string, unknown>)[col.key] || '—')
                    }
                  </td>
                ))}
                {hasActions && (
                  <td className="px-4 py-3 text-right text-sm" role="cell">
                    <div className="flex justify-end gap-2">
                      {onEdit && (
                        <button
                          onClick={() => onEdit(row)}
                          className="p-1 text-slate-400 hover:text-blue-600 transition-colors"
                          aria-label={`Edit ${row.id}`}
                        >
                          <PencilSquareIcon className="h-4 w-4" />
                        </button>
                      )}
                      {onDelete && (
                        <button
                          onClick={() => onDelete(row)}
                          className="p-1 text-slate-400 hover:text-red-600 transition-colors"
                          aria-label={`Delete ${row.id}`}
                        >
                          <TrashIcon className="h-4 w-4" />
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

      {/* Load more trigger */}
      {hasMore && (
        <div 
          ref={observerRef}
          className="p-4 text-center border-t border-slate-200 dark:border-slate-700"
        >
          {loadingMore ? (
            <div className="flex items-center justify-center gap-2">
              <LoadingSpinner size="sm" />
              <span className="text-sm text-slate-500">Loading more...</span>
            </div>
          ) : (
            <div className="text-sm text-slate-500">
              Scroll down to load more items
            </div>
          )}
        </div>
      )}

      {/* Error state for loading more */}
      {error && safeData.length > 0 && (
        <div className="p-4 text-center border-t border-slate-200 dark:border-slate-700 bg-red-50 dark:bg-red-900/10">
          <p className="text-sm text-red-600 dark:text-red-400 mb-2">
            Failed to load more items
          </p>
          {onRetry && (
            <button
              onClick={onRetry}
              className="inline-flex items-center px-3 py-1 text-xs font-medium text-red-600 bg-red-100 rounded hover:bg-red-200 focus:outline-none focus:ring-2 focus:ring-red-500 focus:ring-offset-2"
            >
              Retry
            </button>
          )}
        </div>
      )}
    </div>
  );
};

export default InfiniteScrollTable;