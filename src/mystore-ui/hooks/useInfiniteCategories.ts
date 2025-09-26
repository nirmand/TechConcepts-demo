'use client';

import { useInfiniteQuery } from '@tanstack/react-query';
import { categoriesApi, type ProductCategory } from '@/lib/api';
import { 
  getValidatedPageSize, 
  shouldRetryNetworkError, 
  QUERY_CONFIG 
} from '@/lib/config/pagination';

export interface InfiniteCategoriesOptions {
  pageSize?: number;
  enabled?: boolean;
}

export function useInfiniteCategories(options: InfiniteCategoriesOptions = {}) {
  const { pageSize, enabled = true } = options;
  const validatedPageSize = getValidatedPageSize(pageSize);

  return useInfiniteQuery({
    queryKey: ['categories', { pageSize: validatedPageSize }],
    queryFn: async ({ pageParam = 1 }) => {
      const response = await categoriesApi.list(pageParam, validatedPageSize);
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

export function useInfiniteCategoriesFlat(options: InfiniteCategoriesOptions = {}) {
  const query = useInfiniteCategories(options);
  
  const categories = query.data?.pages.flatMap(page => page.items) ?? [];
  const totalCount = query.data?.pages[0]?.totalCount ?? 0;
  
  return {
    ...query,
    categories,
    totalCount,
    hasItems: categories.length > 0,
  };
}