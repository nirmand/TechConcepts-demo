"use client";
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { useState } from 'react';

interface QueryProviderProps {
  children: React.ReactNode;
}

export function QueryProvider({ children }: QueryProviderProps) {
  // Create a new query client instance only once per component mount
  // This prevents hydration mismatches in Next.js
  const [queryClient] = useState(() => new QueryClient({
    defaultOptions: {
      queries: {
        // Stale time: how long until data is considered stale (5 minutes)
        staleTime: 5 * 60 * 1000,
        // Cache time: how long to keep unused data in cache (10 minutes)
        gcTime: 10 * 60 * 1000,
        // Retry failed requests 2 times with exponential backoff
        retry: 2,
        // Refetch on window focus for better data consistency
        refetchOnWindowFocus: false,
        // Refetch on reconnect for better offline support
        refetchOnReconnect: true,
      },
      mutations: {
        // Retry failed mutations once
        retry: 1,
      },
    },
  }));

  return (
    <QueryClientProvider client={queryClient}>
      {children}
    </QueryClientProvider>
  );
}