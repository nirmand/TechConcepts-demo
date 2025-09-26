'use client';

import { useInfiniteQuery } from '@tanstack/react-query';
import { productsApi, type Product } from '@/lib/api';

export interface InfiniteProductsOptions {
  pageSize?: number;
  enabled?: boolean;
}

export function useInfiniteProducts(options: InfiniteProductsOptions = {}) {
  const { pageSize = 20, enabled = true } = options;

  return useInfiniteQuery({
    queryKey: ['products', { pageSize }],
    queryFn: async ({ pageParam = 1 }) => {
      const response = await productsApi.list(pageParam, pageSize);
      return response;
    },
    initialPageParam: 1,
    getNextPageParam: (lastPage) => {
      return lastPage.hasNextPage ? lastPage.page + 1 : undefined;
    },
    enabled,
    staleTime: 5 * 60 * 1000, // 5 minutes
    gcTime: 10 * 60 * 1000, // 10 minutes
    refetchOnWindowFocus: false,
    retry: (failureCount, error) => {
      // Retry up to 2 times for network errors
      if (failureCount >= 2) return false;
      if (error instanceof Error && error.message.includes('Network')) return true;
      return false;
    },
  });
}

export function useInfiniteProductsFlat(options: InfiniteProductsOptions = {}) {
  const query = useInfiniteProducts(options);
  
  const products = query.data?.pages.flatMap(page => page.items) ?? [];
  const totalCount = query.data?.pages[0]?.totalCount ?? 0;
  
  return {
    ...query,
    products,
    totalCount,
    hasItems: products.length > 0,
  };
}