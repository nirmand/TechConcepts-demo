/**
 * Environment-based configuration loader
 * This allows configuration values to be overridden via environment variables
 */

/**
 * Get configuration value from environment or use default
 */
function getEnvNumber(key: string, defaultValue: number): number {
  if (typeof window === 'undefined') {
    // Server-side: use process.env
    const value = process.env[key];
    return value ? parseInt(value, 10) || defaultValue : defaultValue;
  } else {
    // Client-side: use window.ENV if available (for runtime configuration)
    const globalEnv = (window as any).ENV;
    if (globalEnv && globalEnv[key]) {
      return parseInt(globalEnv[key], 10) || defaultValue;
    }
    return defaultValue;
  }
}

function getEnvBoolean(key: string, defaultValue: boolean): boolean {
  if (typeof window === 'undefined') {
    // Server-side: use process.env
    const value = process.env[key];
    if (value === undefined) return defaultValue;
    return value.toLowerCase() === 'true';
  } else {
    // Client-side: use window.ENV if available
    const globalEnv = (window as any).ENV;
    if (globalEnv && globalEnv[key] !== undefined) {
      return globalEnv[key].toLowerCase() === 'true';
    }
    return defaultValue;
  }
}

/**
 * Load configuration from environment variables with fallbacks
 */
export const ENV_CONFIG = {
  // Pagination settings
  DEFAULT_PAGE_SIZE: getEnvNumber('NEXT_PUBLIC_DEFAULT_PAGE_SIZE', 10),
  MAX_PAGE_SIZE: getEnvNumber('NEXT_PUBLIC_MAX_PAGE_SIZE', 100),
  MIN_PAGE_SIZE: getEnvNumber('NEXT_PUBLIC_MIN_PAGE_SIZE', 1),
  
  // React Query settings
  STALE_TIME: getEnvNumber('NEXT_PUBLIC_STALE_TIME_MINUTES', 5) * 60 * 1000,
  GC_TIME: getEnvNumber('NEXT_PUBLIC_GC_TIME_MINUTES', 10) * 60 * 1000,
  MAX_RETRIES: getEnvNumber('NEXT_PUBLIC_MAX_RETRIES', 2),
  REFETCH_ON_FOCUS: getEnvBoolean('NEXT_PUBLIC_REFETCH_ON_FOCUS', false),
  
  // Scroll settings
  INTERSECTION_THRESHOLD: getEnvNumber('NEXT_PUBLIC_INTERSECTION_THRESHOLD', 10) / 100, // Convert percentage to decimal
} as const;