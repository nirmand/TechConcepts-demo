/**
 * Application configuration settings
 * This file contains configurable values that can be modified without code changes
 * Configuration values can be overridden via environment variables
 */

import { ENV_CONFIG } from './environment';

/**
 * Pagination configuration settings
 * Can be overridden via environment variables:
 * - NEXT_PUBLIC_DEFAULT_PAGE_SIZE (default: 10)
 * - NEXT_PUBLIC_MAX_PAGE_SIZE (default: 100)
 * - NEXT_PUBLIC_MIN_PAGE_SIZE (default: 1)
 */
export const PAGINATION_CONFIG = {
  DEFAULT_PAGE_SIZE: ENV_CONFIG.DEFAULT_PAGE_SIZE,
  MAX_PAGE_SIZE: ENV_CONFIG.MAX_PAGE_SIZE,
  MIN_PAGE_SIZE: ENV_CONFIG.MIN_PAGE_SIZE,
} as const;

/**
 * React Query configuration settings
 * Can be overridden via environment variables:
 * - NEXT_PUBLIC_STALE_TIME_MINUTES (default: 5)
 * - NEXT_PUBLIC_GC_TIME_MINUTES (default: 10)
 * - NEXT_PUBLIC_MAX_RETRIES (default: 2)
 * - NEXT_PUBLIC_REFETCH_ON_FOCUS (default: false)
 */
export const QUERY_CONFIG = {
  STALE_TIME: ENV_CONFIG.STALE_TIME,
  GARBAGE_COLLECTION_TIME: ENV_CONFIG.GC_TIME,
  MAX_RETRIES: ENV_CONFIG.MAX_RETRIES,
  REFETCH_ON_WINDOW_FOCUS: ENV_CONFIG.REFETCH_ON_FOCUS,
} as const;

/**
 * Intersection Observer configuration for infinite scroll
 * Can be overridden via environment variables:
 * - NEXT_PUBLIC_INTERSECTION_THRESHOLD (default: 10, represents percentage)
 */
export const SCROLL_CONFIG = {
  INTERSECTION_THRESHOLD: ENV_CONFIG.INTERSECTION_THRESHOLD,
} as const;

/**
 * Helper function to get validated page size
 * Ensures page size is within acceptable bounds
 */
export function getValidatedPageSize(pageSize?: number): number {
  if (!pageSize) return PAGINATION_CONFIG.DEFAULT_PAGE_SIZE;
  
  return Math.max(
    PAGINATION_CONFIG.MIN_PAGE_SIZE,
    Math.min(pageSize, PAGINATION_CONFIG.MAX_PAGE_SIZE)
  );
}

/**
 * Helper function to determine if network error should be retried
 */
export function shouldRetryNetworkError(failureCount: number, error: unknown): boolean {
  if (failureCount >= QUERY_CONFIG.MAX_RETRIES) return false;
  if (error instanceof Error && error.message.includes('Network')) return true;
  return false;
}