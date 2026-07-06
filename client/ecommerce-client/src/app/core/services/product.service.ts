import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface Product {
  id: string;
  name: string;
  description?: string;
  price: number;
  stockQuantity: number;
  categoryId: string;
  categoryName?: string;
  imageUrl?: string;
}

export interface PagedResult<T> {
  items: T[];
  pageNumber: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
}

export interface ProductQueryOptions {
  pageNumber?: number;
  pageSize?: number;
  search?: string;
  categoryId?: string;
  sortBy?: 'name' | 'price' | '';
  sortDescending?: boolean;
}

@Injectable({ providedIn: 'root' })
export class ProductService {
  private readonly http = inject(HttpClient);

  getProducts(options: ProductQueryOptions = {}): Observable<PagedResult<Product>> {
    const normalized = this.normalizeOptions(options);
    return this.http.get<PagedResult<Product>>(`${environment.apiUrl}/products`, {
      params: this.buildProductsParams(normalized)
    });
  }

  getAdminProducts(options: ProductQueryOptions = {}): Observable<PagedResult<Product>> {
    const normalized = this.normalizeOptions(options);
    return this.http.get<PagedResult<Product>>(`${environment.apiUrl}/products/admin`, {
      params: this.buildProductsParams(normalized)
    });
  }

  getProductById(id: string): Observable<Product> {
    return this.http.get<Product>(`${environment.apiUrl}/products/${id}`);
  }

  createProduct(payload: Omit<Product, 'id' | 'categoryName'>): Observable<Product> {
    return this.http.post<Product>(`${environment.apiUrl}/products`, payload);
  }

  updateProduct(id: string, payload: Omit<Product, 'id' | 'categoryName'>): Observable<Product> {
    return this.http.put<Product>(`${environment.apiUrl}/products/${id}`, payload);
  }

  deleteProduct(id: string): Observable<void> {
    return this.http.delete<void>(`${environment.apiUrl}/products/${id}`);
  }

  private normalizeOptions(options: ProductQueryOptions): ProductQueryOptions {
    const pageNumber = options.pageNumber && options.pageNumber > 0 ? options.pageNumber : 1;
    const pageSize = options.pageSize && options.pageSize > 0 ? options.pageSize : 10;

    return {
      ...options,
      pageNumber,
      pageSize,
      search: options.search?.trim()
    };
  }

  private buildProductsParams(options: ProductQueryOptions): HttpParams {
    let params = new HttpParams()
      .set('pageNumber', String(options.pageNumber ?? 1))
      .set('pageSize', String(options.pageSize ?? 10));

    if (options.search) {
      params = params.set('search', options.search);
    }

    if (options.categoryId) {
      params = params.set('categoryId', options.categoryId);
    }

    if (options.sortBy) {
      params = params.set('sortBy', options.sortBy);
    }

    if (typeof options.sortDescending === 'boolean') {
      params = params.set('sortDescending', String(options.sortDescending));
    }

    return params;
  }
}

