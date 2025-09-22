import { useCallback } from 'react';
import { ApiError, ApiErrorDetail } from '@/lib/api';

export interface UseApiOptions {
  onError?: (message: string) => void;
  onSuccess?: (message: string) => void;
}

export const useApi = (options: UseApiOptions = {}) => {
  const handleError = useCallback((error: unknown, defaultMessage = 'Operation failed') => {
    console.error('API Error:', error);
    
    let message = defaultMessage;
    
    if (error instanceof ApiError) {
      if (error.status === 0) {
        message = 'Network error. Please check your connection and try again.';
      } else if (error.details) {
        // Try to extract a meaningful error message
        const details = error.details as ApiErrorDetail[] | { message?: string } | unknown;
        
        if (Array.isArray(details) && details.length > 0) {
          const firstError = details[0];
          message = firstError.errorMessage || firstError.message || defaultMessage;
        } else if (typeof details === 'object' && details !== null && 'message' in details) {
          message = (details as { message: string }).message || defaultMessage;
        } else {
          message = error.message || defaultMessage;
        }
      } else {
        message = error.message || defaultMessage;
      }
    } else if (error instanceof Error) {
      message = error.message;
    }
    
    options.onError?.(message);
    return message;
  }, [options]);

  const executeAsync = useCallback(async <T>(
    apiCall: () => Promise<T>,
    successMessage?: string
  ): Promise<{ data?: T; error?: string }> => {
    try {
      const data = await apiCall();
      if (successMessage) {
        options.onSuccess?.(successMessage);
      }
      return { data };
    } catch (error) {
      const errorMessage = handleError(error);
      return { error: errorMessage };
    }
  }, [handleError, options]);

  return {
    executeAsync,
    handleError,
  };
};

export default useApi;