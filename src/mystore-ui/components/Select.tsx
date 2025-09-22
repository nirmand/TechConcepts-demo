import React from 'react';
import clsx from 'clsx';

interface SelectProps extends React.SelectHTMLAttributes<HTMLSelectElement> {
  label?: string;
  error?: string;
  options: { value: string | number; label: string }[];
}

export const Select: React.FC<SelectProps> = ({ label, error, className, options, ...rest }) => (
  <label className="flex flex-col gap-1 text-sm font-medium text-slate-700 dark:text-slate-200">
    {label && <span>{label}</span>}
    <select
      className={clsx(
        'w-full rounded-md border border-slate-300 dark:border-slate-600 bg-white dark:bg-slate-800 px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500',
        error && 'border-red-500 focus:ring-red-500',
        className
      )}
      {...rest}
    >
      <option value="">Select...</option>
      {options.map(o => (
        <option key={o.value} value={o.value}>{o.label}</option>
      ))}
    </select>
    {error && <span className="text-xs text-red-600">{error}</span>}
  </label>
);
