'use client';

import { useInfiniteQuery } from '@tanstack/react-query';
import { categoriesApi, type ProductCategory } from '@/lib/api';

export interface InfiniteCategoriesOptions {
  pageSize?: number;
  enabled?: boolean;
}

export function useInfiniteCategories(options: InfiniteCategoriesOptions = {}) {
  const { pageSize = 20, enabled = true } = options;

  return useInfiniteQuery({
    queryKey: ['categories', { pageSize }],
    queryFn: async ({ pageParam = 1 }) => {
      const response = await categoriesApi.list(pageParam, pageSize);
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