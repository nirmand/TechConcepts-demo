import { parseISO } from 'date-fns';

/**
 * Parse an ISO-like date string from the backend and ensure it's interpreted as UTC
 * when the string has no timezone designator. Many .NET serializers emit
 * "2025-09-11T16:08:06.2803169" (no offset) which the JS Date constructor
 * treats as local. To treat those as UTC, append a 'Z' when there's no offset.
 */
export function toLocalDate(dateStr?: string | null): Date | null {
  if (!dateStr) return null;
  // If the string already contains a timezone offset or Z, parse as-is
  if (/(?:[zZ]|[+-]\d{2}:?\d{2}$)/.test(dateStr)) {
    try { return parseISO(dateStr); } catch { return new Date(dateStr); }
  }

  // No timezone info present: assume backend intended UTC -> append 'Z'
  try { return parseISO(dateStr + 'Z'); } catch { return new Date(dateStr + 'Z'); }
}

export default toLocalDate;
