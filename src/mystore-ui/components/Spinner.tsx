import React from 'react';

export const Spinner: React.FC<{ size?: number; className?: string }> = ({ size = 32, className }) => (
  <div
    className={className}
    style={{ width: size, height: size }}
  >
    <span className="block w-full h-full animate-spin rounded-full border-4 border-blue-500 border-t-transparent" />
  </div>
);
