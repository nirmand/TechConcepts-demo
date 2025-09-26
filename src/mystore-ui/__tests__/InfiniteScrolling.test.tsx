/**
 * Test file for infinite scrolling functionality
 * Run this with: npm test -- InfiniteScrolling.test.tsx
 */
import '@testing-library/jest-dom';
import { render, screen, waitFor, fireEvent } from '@testing-library/react';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { useInfiniteProductsFlat } from '@/hooks/useInfiniteProducts';
import { useInfiniteCategoriesFlat } from '@/hooks/useInfiniteCategories';

// Mock the API
jest.mock('@/lib/api', () => ({
  productsApi: {
    list: jest.fn(),
  },
  categoriesApi: {
    list: jest.fn(),
  },
}));

// Mock intersection observer
const mockIntersectionObserver = jest.fn();
mockIntersectionObserver.mockReturnValue({
  observe: () => null,
  unobserve: () => null,
  disconnect: () => null,
});
window.IntersectionObserver = mockIntersectionObserver;

describe('Infinite Scrolling Hooks', () => {
  let queryClient: QueryClient;

  beforeEach(() => {
    queryClient = new QueryClient({
      defaultOptions: {
        queries: {
          retry: false,
        },
      },
    });
  });

  afterEach(() => {
    queryClient.clear();
  });

  const wrapper = ({ children }: { children: React.ReactNode }) => (
    <QueryClientProvider client={queryClient}>{children}</QueryClientProvider>
  );

  describe('useInfiniteProductsFlat', () => {
    it('should fetch products successfully', async () => {
      const { productsApi } = require('@/lib/api');
      
      const mockProducts = {
        items: [
          { id: 1, productName: 'Product 1', productCategoryId: 1 },
          { id: 2, productName: 'Product 2', productCategoryId: 1 },
        ],
        totalCount: 2,
        page: 1,
        pageSize: 20,
        hasNextPage: false,
        hasPreviousPage: false,
      };

      productsApi.list.mockResolvedValue(mockProducts);

      function TestComponent() {
        const { products, isLoading, totalCount } = useInfiniteProductsFlat();
        
        if (isLoading) return <div>Loading...</div>;
        
        return (
          <div>
            <div data-testid="total-count">{totalCount}</div>
            <div data-testid="products-count">{products.length}</div>
            {products.map((product: any) => (
              <div key={product.id} data-testid={`product-${product.id}`}>
                {product.productName}
              </div>
            ))}
          </div>
        );
      }

      render(<TestComponent />, { wrapper });

      await waitFor(() => {
        expect(screen.queryByText('Loading...')).not.toBeInTheDocument();
      });

      expect(screen.getByTestId('total-count')).toHaveTextContent('2');
      expect(screen.getByTestId('products-count')).toHaveTextContent('2');
      expect(screen.getByTestId('product-1')).toHaveTextContent('Product 1');
      expect(screen.getByTestId('product-2')).toHaveTextContent('Product 2');
    });

    it('should handle pagination correctly', async () => {
      const { productsApi } = require('@/lib/api');
      
      // First page
      const mockPage1 = {
        items: [{ id: 1, productName: 'Product 1', productCategoryId: 1 }],
        totalCount: 2,
        page: 1,
        pageSize: 1,
        hasNextPage: true,
        hasPreviousPage: false,
      };

      // Second page
      const mockPage2 = {
        items: [{ id: 2, productName: 'Product 2', productCategoryId: 1 }],
        totalCount: 2,
        page: 2,
        pageSize: 1,
        hasNextPage: false,
        hasPreviousPage: true,
      };

      productsApi.list
        .mockResolvedValueOnce(mockPage1)
        .mockResolvedValueOnce(mockPage2);

      function TestComponent() {
        const { products, hasNextPage, fetchNextPage, isFetchingNextPage } = useInfiniteProductsFlat({
          pageSize: 1,
        });
        
        return (
          <div>
            <div data-testid="products-count">{products.length}</div>
            {products.map((product: any) => (
              <div key={product.id} data-testid={`product-${product.id}`}>
                {product.productName}
              </div>
            ))}
            {hasNextPage && (
              <button 
                onClick={() => fetchNextPage()} 
                disabled={isFetchingNextPage}
                data-testid="load-more"
              >
                Load More
              </button>
            )}
          </div>
        );
      }

      render(<TestComponent />, { wrapper });

      // Wait for first page to load
      await waitFor(() => {
        expect(screen.getByTestId('products-count')).toHaveTextContent('1');
      });

      expect(screen.getByTestId('product-1')).toBeInTheDocument();
      expect(screen.getByTestId('load-more')).toBeInTheDocument();

      // Click load more
      fireEvent.click(screen.getByTestId('load-more'));

      // Wait for second page to load
      await waitFor(() => {
        expect(screen.getByTestId('products-count')).toHaveTextContent('2');
      });

      expect(screen.getByTestId('product-1')).toBeInTheDocument();
      expect(screen.getByTestId('product-2')).toBeInTheDocument();
      expect(screen.queryByTestId('load-more')).not.toBeInTheDocument();
    });
  });

  describe('useInfiniteCategoriesFlat', () => {
    it('should fetch categories successfully', async () => {
      const { categoriesApi } = require('@/lib/api');
      
      const mockCategories = {
        items: [
          { id: 1, productCategoryName: 'Category 1' },
          { id: 2, productCategoryName: 'Category 2' },
        ],
        totalCount: 2,
        page: 1,
        pageSize: 20,
        hasNextPage: false,
        hasPreviousPage: false,
      };

      categoriesApi.list.mockResolvedValue(mockCategories);

      function TestComponent() {
        const { categories, isLoading, totalCount } = useInfiniteCategoriesFlat();
        
        if (isLoading) return <div>Loading...</div>;
        
        return (
          <div>
            <div data-testid="total-count">{totalCount}</div>
            <div data-testid="categories-count">{categories.length}</div>
            {categories.map((category: any) => (
              <div key={category.id} data-testid={`category-${category.id}`}>
                {category.productCategoryName}
              </div>
            ))}
          </div>
        );
      }

      render(<TestComponent />, { wrapper });

      await waitFor(() => {
        expect(screen.queryByText('Loading...')).not.toBeInTheDocument();
      });

      expect(screen.getByTestId('total-count')).toHaveTextContent('2');
      expect(screen.getByTestId('categories-count')).toHaveTextContent('2');
      expect(screen.getByTestId('category-1')).toHaveTextContent('Category 1');
      expect(screen.getByTestId('category-2')).toHaveTextContent('Category 2');
    });
  });

  describe('Error Handling', () => {
    it('should handle API errors gracefully', async () => {
      const { productsApi } = require('@/lib/api');
      
      productsApi.list.mockRejectedValue(new Error('API Error'));

      function TestComponent() {
        const { products, isLoading, isError, error } = useInfiniteProductsFlat();
        
        if (isLoading) return <div>Loading...</div>;
        if (isError) return <div data-testid="error">{error?.message}</div>;
        
        return <div>Products loaded</div>;
      }

      render(<TestComponent />, { wrapper });

      await waitFor(() => {
        expect(screen.getByTestId('error')).toHaveTextContent('API Error');
      });
    });
  });

  describe('Caching Behavior', () => {
    it('should cache results between component mounts', async () => {
      const { productsApi } = require('@/lib/api');
      
      const mockProducts = {
        items: [{ id: 1, productName: 'Product 1', productCategoryId: 1 }],
        totalCount: 1,
        page: 1,
        pageSize: 20,
        hasNextPage: false,
        hasPreviousPage: false,
      };

      productsApi.list.mockResolvedValue(mockProducts);

      function TestComponent() {
        const { products, isLoading } = useInfiniteProductsFlat();
        
        if (isLoading) return <div>Loading...</div>;
        
        return (
          <div data-testid="products-count">{products.length}</div>
        );
      }

      const { unmount } = render(<TestComponent />, { wrapper });

      await waitFor(() => {
        expect(screen.getByTestId('products-count')).toHaveTextContent('1');
      });

      // API should be called once
      expect(productsApi.list).toHaveBeenCalledTimes(1);

      // Unmount and remount
      unmount();
      render(<TestComponent />, { wrapper });

      // Should show cached result immediately (no loading state)
      expect(screen.getByTestId('products-count')).toHaveTextContent('1');
      
      // API should still only be called once due to caching
      expect(productsApi.list).toHaveBeenCalledTimes(1);
    });
  });
});