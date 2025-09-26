'use client';

import { useInfiniteQuery } from '@tanstack/react-query';
import { productsApi, type Product } from '@/lib/api';
import { 
  getValidatedPageSize, 
  shouldRetryNetworkError, 
  QUERY_CONFIG 
} from '@/lib/config/pagination';

export interface InfiniteProductsOptions {
  pageSize?: number;
  enabled?: boolean;
}

export function useInfiniteProducts(options: InfiniteProductsOptions = {}) {
  const { pageSize, enabled = true } = options;
  const validatedPageSize = getValidatedPageSize(pageSize);

  return useInfiniteQuery({
    queryKey: ['products', { pageSize: validatedPageSize }],
    queryFn: async ({ pageParam = 1 }) => {
      const response = await productsApi.list(pageParam, validatedPageSize);
      return response;
    },
    initialPageParam: 1,
    getNextPageParam: (lastPage) => {
      return lastPage.hasNextPage ? lastPage.page + 1 : undefined;
    },
    enabled,
    staleTime: QUERY_CONFIG.STALE_TIME,
    gcTime: QUERY_CONFIG.GARBAGE_COLLECTION_TIME,
    refetchOnWindowFocus: QUERY_CONFIG.REFETCH_ON_WINDOW_FOCUS,
    retry: shouldRetryNetworkError,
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