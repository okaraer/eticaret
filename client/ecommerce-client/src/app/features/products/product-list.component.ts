import { CommonModule } from '@angular/common';
import { Component, OnInit, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { AlertService } from '../../core/services/alert.service';
import { Category, CategoryService } from '../../core/services/category.service';
import { Product, ProductService } from '../../core/services/product.service';
import { environment } from '../../../environments/environment';

@Component({
  selector: 'app-product-list',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './product-list.component.html'
})
export class ProductListComponent implements OnInit {
  private readonly productService = inject(ProductService);
  private readonly categoryService = inject(CategoryService);
  private readonly alertService = inject(AlertService);

  products: Product[] = [];
  categories: Category[] = [];
  errorMessage = '';
  totalCount = 0;
  totalPages = 1;
  currentPage = 1;
  pageSize = 10;
  isLoading = false;

  searchText = '';
  selectedCategoryId = '';
  selectedSort: 'newest' | 'name-asc' | 'name-desc' | 'price-asc' | 'price-desc' = 'newest';

  ngOnInit(): void {
    this.loadCategories();
    this.loadProducts();
  }

  applyFilters(): void {
    this.currentPage = 1;
    this.loadProducts();
  }

  clearFilters(): void {
    this.searchText = '';
    this.selectedCategoryId = '';
    this.selectedSort = 'newest';
    this.currentPage = 1;
    this.loadProducts();
  }

  onPageSizeChange(): void {
    this.currentPage = 1;
    this.loadProducts();
  }

  goToPage(page: number): void {
    if (page < 1 || page > this.totalPages || page === this.currentPage || this.isLoading) {
      return;
    }

    this.currentPage = page;
    this.loadProducts();
  }

  goToPreviousPage(): void {
    this.goToPage(this.currentPage - 1);
  }

  goToNextPage(): void {
    this.goToPage(this.currentPage + 1);
  }

  goToFirstPage(): void {
    this.goToPage(1);
  }

  goToLastPage(): void {
    this.goToPage(this.totalPages);
  }

  visiblePages(): number[] {
    const maxVisible = 5;
    const pages: number[] = [];
    let start = Math.max(1, this.currentPage - Math.floor(maxVisible / 2));
    const end = Math.min(this.totalPages, start + maxVisible - 1);

    start = Math.max(1, end - maxVisible + 1);

    for (let page = start; page <= end; page++) {
      pages.push(page);
    }

    return pages;
  }

  getImageUrl(product: Product): string {
    if (!product.imageUrl) {
      return '';
    }
    if (product.imageUrl.startsWith('http')) {
      return product.imageUrl;
    }
    return `${environment.apiBaseUrl}${product.imageUrl}`;
  }

  getRating(product: Product): number {
    return 4.5;
  }

  getDiscountPercent(product: Product): number {
    return 15;
  }

  getOldPrice(product: Product): number {
    return product.price * 1.2;
  }

  isLowStock(product: Product): boolean {
    return product.stockQuantity < 10;
  }

  getSoldCount(product: Product): number {
    const seed = this.hashCode(product.id);
    return 20 + (seed % 180);
  }

  private hashCode(value: string): number {
    let hash = 0;
    for (let i = 0; i < value.length; i++) {
      hash = (hash * 31 + value.charCodeAt(i)) >>> 0;
    }
    return hash;
  }

  private loadCategories(): void {
    this.categoryService.getCategories().subscribe({
      next: (categories) => {
        this.categories = categories;
      },
      error: (err: unknown) => {
        this.alertService.extractErrorMessage(err, 'Kategoriler yüklenemedi.');
      }
    });
  }

  private loadProducts(): void {
    const sort = this.mapSort(this.selectedSort);
    this.isLoading = true;

    this.productService
      .getProducts({
        pageNumber: this.currentPage,
        pageSize: this.pageSize,
        search: this.searchText,
        categoryId: this.selectedCategoryId || undefined,
        sortBy: sort.sortBy,
        sortDescending: sort.sortDescending
      })
      .subscribe({
        next: (response) => {
          this.totalCount = response.totalCount;
          this.totalPages = Math.max(1, response.totalPages || 1);

          if (this.currentPage > this.totalPages) {
            this.currentPage = this.totalPages;
            this.loadProducts();
            return;
          }

          this.products = response.items;
          this.errorMessage = '';
          this.isLoading = false;
        },
        error: (err: unknown) => {
          this.products = [];
          this.totalCount = 0;
          this.totalPages = 1;
          this.currentPage = 1;
          this.errorMessage = this.alertService.extractErrorMessage(err, 'Ürünler yüklenemedi.');
          this.isLoading = false;
        }
      });
  }

  private mapSort(sortValue: ProductListComponent['selectedSort']): { sortBy?: 'name' | 'price'; sortDescending?: boolean } {
    switch (sortValue) {
      case 'name-asc':
        return { sortBy: 'name', sortDescending: false };
      case 'name-desc':
        return { sortBy: 'name', sortDescending: true };
      case 'price-asc':
        return { sortBy: 'price', sortDescending: false };
      case 'price-desc':
        return { sortBy: 'price', sortDescending: true };
      default:
        return {};
    }
  }
}
