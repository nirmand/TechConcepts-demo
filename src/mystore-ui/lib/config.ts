export const getApiBaseUrl = () => {
  if (typeof process === 'undefined') return '';
  return process.env.NEXT_PUBLIC_API_BASE_URL || 'https://localhost:2001/api/catalog';
};
