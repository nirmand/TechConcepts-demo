import { getApiBaseUrl } from './config';

export interface ProductCategory {
  id: number;
  productCategoryName: string;
  createdAt?: string;
}

export interface Product {
  id: number;
  productName: string;
  productCategoryId: number;
  productCategoryName?: string;
  createdAt?: string;
}

export interface ApiListResponse<T> {
  items: T[];
  totalCount: number;
}

export interface ApiCategoriesResponse {
  productCategories: ProductCategory[];
  totalCount: number;
}

export interface ApiProductsResponse {
  products: Product[];
  totalCount: number;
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
  list: async () => {
    const response = await request<ApiCategoriesResponse>('/productCategories');
    return { items: response.productCategories, totalCount: response.totalCount };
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
  list: async () => {
    const response = await request<ApiProductsResponse>('/products');
    return { items: response.products, totalCount: response.totalCount };
  },
  get: (id: number) => request<Product>(`/products/${id}`),
  create: (data: { productName: string; productCategoryId: number }) => request<Product>('/products', {
    method: 'POST',
    body: JSON.stringify(data),
  }),
  update: (id: number, data: { productName: string; productCategoryId: number }) => request<Product>(`/products/${id}`, {
    method: 'PUT',
    body: JSON.stringify(data),
  }),
  delete: (id: number) => request<void>(`/products/${id}`, { method: 'DELETE' }),
};