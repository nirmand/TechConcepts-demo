import { getApiBaseUrl } from './config';

export interface ProductCategory {
  id: number;
  productCategoryName: string;
  createdAt?: string;
  // backend returns CreatedDate => serialized as `createdDate` (camelCase)
  createdDate?: string;
}

export interface Product {
  id: number;
  productName: string;
  productCategoryId: number;
  productCategoryName?: string;
  createdAt?: string;
  // backend returns CreatedDate => serialized as `createdDate` (camelCase)
  createdDate?: string;
}

export interface ApiListResponse<T> {
  items: T[];
  totalCount: number;
  page?: number;
  pageSize?: number;
  hasNextPage?: boolean;
  hasPreviousPage?: boolean;
}

export interface ApiCategoriesResponse {
  productCategories: ProductCategory[];
  totalCount: number;
  page?: number;
  pageSize?: number;
  hasNextPage?: boolean;
  hasPreviousPage?: boolean;
}

export interface ApiProductsResponse {
  products: Product[];
  totalCount: number;
  page?: number;
  pageSize?: number;
  hasNextPage?: boolean;
  hasPreviousPage?: boolean;
}

export interface ApiErrorDetail {
  field?: string;
  message?: string;
  errorMessage?: string;
  code?: string;
}

export class ApiError extends Error {
  status: number;
  details?: ApiErrorDetail[] | Record<string, unknown>;
  constructor(message: string, status: number, details?: ApiErrorDetail[] | Record<string, unknown>) {
    super(message);
    this.name = 'ApiError';
    this.status = status;
    this.details = details;
  }
}

async function request<T>(path: string, options: RequestInit = {}): Promise<T> {
  const base = getApiBaseUrl();
  const url = `${base}${path}`;
  
  try {
    const res = await fetch(url, {
      ...options,
      headers: {
        'Content-Type': 'application/json',
        ...(options.headers || {}),
      },
      cache: 'no-store',
    });
    
    if (!res.ok) {
      let details: ApiErrorDetail[] | Record<string, unknown> | undefined = undefined;
      try { 
        details = await res.json(); 
      } catch { 
        // ignore parse error 
      }
      throw new ApiError(`API ${res.status} ${res.statusText}`, res.status, details);
    }
    
    if (res.status === 204) return undefined as unknown as T;
    return res.json() as Promise<T>;
  } catch (error) {
    if (error instanceof ApiError) {
      throw error;
    }
    // Network or other errors
    throw new ApiError('Network error or API unavailable', 0, { message: error instanceof Error ? error.message : 'Unknown error' });
  }
}

// Product Categories
export const categoriesApi = {
  list: async (page?: number, pageSize?: number) => {
    const params = new URLSearchParams();
    if (page) params.append('page', page.toString());
    if (pageSize) params.append('pageSize', pageSize.toString());
    
    const url = `/productCategories${params.toString() ? `?${params.toString()}` : ''}`;
    const response = await request<ApiCategoriesResponse>(url);
    // normalize createdDate -> createdAt for frontend convenience
    const items = (response.productCategories || []).map(p => ({ 
      ...p, 
      createdAt: (p as ProductCategory & { createdDate?: string }).createdAt ?? 
                 (p as ProductCategory & { createdDate?: string }).createdDate 
    }));
    return { 
      items, 
      totalCount: response.totalCount,
      page: response.page || 1,
      pageSize: response.pageSize || 20,
      hasNextPage: response.hasNextPage || false,
      hasPreviousPage: response.hasPreviousPage || false
    };
  },
  get: (id: number) => request<ProductCategory>(`/productCategories/${id}`),
  create: (data: { productCategoryName: string }) => request<ProductCategory>('/productCategories', {
    method: 'POST',
    body: JSON.stringify(data),
  }),
  update: (id: number, data: { productCategoryName: string }) => request<ProductCategory>(`/productCategories/${id}`, {
    method: 'PUT',
    body: JSON.stringify(data),
  }),
  delete: (id: number) => request<void>(`/productCategories/${id}`, { method: 'DELETE' }),
};

// Products
export const productsApi = {
  list: async (page?: number, pageSize?: number) => {
    const params = new URLSearchParams();
    if (page) params.append('page', page.toString());
    if (pageSize) params.append('pageSize', pageSize.toString());
    
    const url = `/products${params.toString() ? `?${params.toString()}` : ''}`;
    const response = await request<ApiProductsResponse>(url);
    // normalize createdDate -> createdAt so UI can consistently read `createdAt`
    const items = (response.products || []).map(p => ({ 
      ...p, 
      createdAt: (p as Product & { createdDate?: string }).createdAt ?? 
                 (p as Product & { createdDate?: string }).createdDate 
    }));
    return { 
      items, 
      totalCount: response.totalCount,
      page: response.page || 1,
      pageSize: response.pageSize || 20,
      hasNextPage: response.hasNextPage || false,
      hasPreviousPage: response.hasPreviousPage || false
    };
  },
  get: async (id: number) => {
    const res = await request<Product>(`/products/${id}`);
    return { 
      ...res, 
      createdAt: (res as Product & { createdDate?: string }).createdAt ?? 
                 (res as Product & { createdDate?: string }).createdDate 
    } as Product;
  },
  create: (data: { productName: string; productCategoryId: number }) => request<Product>('/products', {
    method: 'POST',
    body: JSON.stringify(data),
  }),
  update: async (id: number, data: { productName: string; productCategoryId: number }) => {
    const res = await request<Product>(`/products/${id}`, {
      method: 'PUT',
      body: JSON.stringify(data),
    });
    return { 
      ...res, 
      createdAt: (res as Product & { createdDate?: string }).createdAt ?? 
                 (res as Product & { createdDate?: string }).createdDate 
    } as Product;
  },
  delete: (id: number) => request<void>(`/products/${id}`, { method: 'DELETE' }),
};