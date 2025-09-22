import React from 'react';
import clsx from 'clsx';

interface LoadingSpinnerProps {
  size?: 'sm' | 'md' | 'lg';
  className?: string;
  'aria-label'?: string;
}

export const LoadingSpinner: React.FC<LoadingSpinnerProps> = ({ 
  size = 'md', 
  className,
  'aria-label': ariaLabel = 'Loading'
}) => {
  const sizeClasses = {
    sm: 'h-4 w-4 border-2',
    md: 'h-6 w-6 border-2',
    lg: 'h-8 w-8 border-3'
  };

  return (
    <output
      className={clsx(
        'animate-spin rounded-full border-slate-300 border-t-slate-600',
        sizeClasses[size],
        className
      )}
      aria-label={ariaLabel}
    >
      <span className="sr-only">{ariaLabel}</span>
    </output>
  );
};

interface LoadingStateProps {
  message?: string;
  className?: string;
}

export const LoadingState: React.FC<LoadingStateProps> = ({ 
  message = 'Loading...', 
  className 
}) => {
  return (
    <div className={clsx('flex items-center justify-center p-6', className)}>
      <div className="flex items-center gap-3">
        <LoadingSpinner />
        <span className="text-sm text-slate-600 dark:text-slate-400">
          {message}
        </span>
      </div>
    </div>
  );
};

export default LoadingSpinner;