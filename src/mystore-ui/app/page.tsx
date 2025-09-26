"use client";
import React, { useRef, useEffect } from 'react';
import { Product } from '@/lib/api';
import { InfiniteScrollTable } from '@/components/InfiniteScrollTable';
import { Column } from '@/components/DataTable';
import { useInfiniteProductsFlat } from '@/hooks/useInfiniteProducts';
import { SCROLL_CONFIG } from '@/lib/config/pagination';
import { format } from 'date-fns';
import { toLocalDate } from '@/lib/date';

export default function Home() {
  // Use React Query infinite scroll hook
  const {
    products,
    isLoading,
    error,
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

  return (
    <div className="space-y-6">
      <h1 className="text-xl font-semibold tracking-tight">Latest Products</h1>
      <InfiniteScrollTable 
        data={products} 
        columns={columns} 
        loading={isLoading}
        loadingMore={isFetchingNextPage}
        error={error ? (error as Error).message || 'An error occurred' : null}
        hasMore={hasNextPage}
        onRetry={() => refetch()}
        observerRef={(node: HTMLDivElement | null) => {
          if (node) observerRef.current = node;
        }}
        emptyMessage="No products available yet."
        errorMessage="Failed to load products"
        aria-label="Latest products list"
      />
      {/* Invisible div for intersection observer */}
      {hasNextPage && <div ref={observerRef} className="h-4" />}
    </div>
  );
}
