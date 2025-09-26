import { useState, useCallback, useRef, useEffect } from 'react';
import { useIntersectionObserver } from './useIntersectionObserver';

export interface PaginationState {
  page: number;
  pageSize: number;
  totalCount: number;
  hasNextPage: boolean;
  hasPreviousPage: boolean;
}

export interface InfiniteScrollState<T> {
  items: T[];
  isLoading: boolean;
  isLoadingMore: boolean;
  error: string | null;
  hasMore: boolean;
  pagination: PaginationState;
}

export interface InfiniteScrollActions {
  loadMore: () => void;
  refresh: () => void;
  reset: () => void;
  retry: () => void;
}

interface UseInfiniteScrollProps<T> {
  fetchFunction: (page: number, pageSize?: number) => Promise<{
    items: T[];
    totalCount: number;
    page: number;
    pageSize: number;
    hasNextPage: boolean;
    hasPreviousPage: boolean;
  }>;
  pageSize?: number;
  enabled?: boolean;
  onError?: (error: string) => void;
  onSuccess?: (data: any) => void;
}

/**
 * Generic hook for infinite scrolling functionality
 * Manages pagination state, loading states, and data fetching
 */
export function useInfiniteScroll<T>({
  fetchFunction,
  pageSize = 20,
  enabled = true,
  onError,
  onSuccess,
}: UseInfiniteScrollProps<T>): InfiniteScrollState<T> & InfiniteScrollActions & { observerRef: (node: HTMLDivElement | null) => void } {
  const [items, setItems] = useState<T[]>([]);
  const [isLoading, setIsLoading] = useState(false);
  const [isLoadingMore, setIsLoadingMore] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [pagination, setPagination] = useState<PaginationState>({
    page: 1,
    pageSize,
    totalCount: 0,
    hasNextPage: false,
    hasPreviousPage: false,
  });

  const isInitialLoad = useRef(true);
  const isFetchingRef = useRef(false);

  // Calculate if there are more items to load
  const hasMore = pagination.hasNextPage && enabled && !error;

  const fetchData = useCallback(async (page: number, isLoadingMore = false) => {
    if (isFetchingRef.current) return;
    
    isFetchingRef.current = true;
    
    try {
      if (isLoadingMore) {
        setIsLoadingMore(true);
      } else {
        setIsLoading(true);
      }
      setError(null);

      const result = await fetchFunction(page, pageSize);

      if (isLoadingMore) {
        // Append new items to existing ones
        setItems(prevItems => [...prevItems, ...result.items]);
      } else {
        // Replace items (initial load or refresh)
        setItems(result.items);
      }

      setPagination({
        page: result.page,
        pageSize: result.pageSize,
        totalCount: result.totalCount,
        hasNextPage: result.hasNextPage,
        hasPreviousPage: result.hasPreviousPage,
      });

      onSuccess?.(result);
    } catch (err) {
      const errorMessage = err instanceof Error ? err.message : 'An error occurred while loading data';
      setError(errorMessage);
      onError?.(errorMessage);
    } finally {
      setIsLoading(false);
      setIsLoadingMore(false);
      isFetchingRef.current = false;
    }
  }, [fetchFunction, pageSize, onError, onSuccess]);

  // Load more data (next page)
  const loadMore = useCallback(() => {
    if (!hasMore || isFetchingRef.current) return;
    
    const nextPage = pagination.page + 1;
    fetchData(nextPage, true);
  }, [hasMore, pagination.page, fetchData]);

  // Refresh data (reload from page 1)
  const refresh = useCallback(() => {
    if (isFetchingRef.current) return;
    
    isInitialLoad.current = false;
    fetchData(1, false);
  }, [fetchData]);

  // Reset to initial state
  const reset = useCallback(() => {
    setItems([]);
    setError(null);
    setPagination({
      page: 1,
      pageSize,
      totalCount: 0,
      hasNextPage: false,
      hasPreviousPage: false,
    });
    isInitialLoad.current = true;
  }, [pageSize]);

  // Retry last failed operation
  const retry = useCallback(() => {
    if (items.length === 0) {
      // Retry initial load
      fetchData(1, false);
    } else {
      // Retry loading more
      loadMore();
    }
  }, [items.length, fetchData, loadMore]);

  // Intersection observer for triggering load more
  const { setRef: observerRef } = useIntersectionObserver({
    onIntersect: loadMore,
    enabled: hasMore && !isLoadingMore,
    threshold: 0.1,
    rootMargin: '100px',
  });

  // Initial data load
  useEffect(() => {
    if (enabled && isInitialLoad.current) {
      isInitialLoad.current = false;
      fetchData(1, false);
    }
  }, [enabled, fetchData]);

  return {
    items,
    isLoading,
    isLoadingMore,
    error,
    hasMore,
    pagination,
    loadMore,
    refresh,
    reset,
    retry,
    observerRef,
  };
}