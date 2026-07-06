import { CommonModule } from '@angular/common';
import { Component, OnInit, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { AlertService } from '../../core/services/alert.service';
import { Product, ProductService } from '../../core/services/product.service';
import { environment } from '../../../environments/environment';

@Component({
  selector: 'app-admin-products',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './admin-products.component.html'
})
export class AdminProductsComponent implements OnInit {
  private readonly productService = inject(ProductService);
  private readonly alertService = inject(AlertService);

  products: Product[] = [];
  errorMessage = '';
  totalCount = 0;
  totalPages = 1;
  currentPage = 1;
  pageSize = 10;
  isLoading = false;

  ngOnInit(): void {
    this.load();
  }

  async delete(id: string): Promise<void> {
    const confirmed = await this.alertService.confirm('Ürünü silmek istiyor musunuz?', 'Bu işlem geri alınamaz.');

    if (!confirmed) {
      return;
    }

    this.productService.deleteProduct(id).subscribe({
      next: () => this.load(),
      error: (err: unknown) => this.alertService.showHttpError('Silme Başarısız', err, 'Ürün silinemedi.')
    });
  }

  onPageSizeChange(): void {
    this.currentPage = 1;
    this.load();
  }

  goToPage(page: number): void {
    if (page < 1 || page > this.totalPages || page === this.currentPage || this.isLoading) {
      return;
    }

    this.currentPage = page;
    this.load();
  }

  goToPreviousPage(): void {
    this.goToPage(this.currentPage - 1);
  }

  goToNextPage(): void {
    this.goToPage(this.currentPage + 1);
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

  getImageUrl(imageUrl?: string): string {
    if (!imageUrl) {
      return '';
    }
    if (imageUrl.startsWith('http')) {
      return imageUrl;
    }
    return `${environment.apiBaseUrl}${imageUrl}`;
  }

  private load(): void {
    this.isLoading = true;

    this.productService
      .getAdminProducts({
        pageNumber: this.currentPage,
        pageSize: this.pageSize,
        sortBy: 'name',
        sortDescending: false
      })
      .subscribe({
        next: (response) => {
          this.totalCount = response.totalCount;
          this.totalPages = Math.max(1, response.totalPages || 1);

          if (this.currentPage > this.totalPages) {
            this.currentPage = this.totalPages;
            this.load();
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
}



