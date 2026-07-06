import { CommonModule } from '@angular/common';
import { Component, OnInit, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { RouterLink } from '@angular/router';
import { AlertService } from '../../core/services/alert.service';
import { CartService } from '../../core/services/cart.service';
import { Product, ProductService } from '../../core/services/product.service';
import { environment } from '../../../environments/environment';

@Component({
  selector: 'app-product-detail',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './product-detail.component.html'
})
export class ProductDetailComponent implements OnInit {
  private readonly productService = inject(ProductService);
  private readonly alertService = inject(AlertService);
  private readonly cartService = inject(CartService);
  private readonly route = inject(ActivatedRoute);

  product?: Product;
  notFoundMessage = '';
  selectedQuantity = 1;

  ngOnInit(): void {
    this.route.paramMap.subscribe((params) => {
      const id = params.get('id');
      if (id) {
        this.loadProduct(id);
      }
    });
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

  decreaseQuantity(): void {
    this.selectedQuantity = Math.max(1, this.selectedQuantity - 1);
  }

  increaseQuantity(): void {
    if (!this.product) {
      return;
    }

    this.selectedQuantity = Math.min(this.product.stockQuantity, this.selectedQuantity + 1);
  }

  addToCart(): void {
    if (!this.product || this.product.stockQuantity === 0 || this.isQuantityInvalid()) {
      return;
    }

    const quantity = Math.min(Math.max(Number(this.selectedQuantity) || 1, 1), this.product.stockQuantity);
    this.selectedQuantity = quantity;

    this.cartService.addItem({
      productId: this.product.id,
      name: this.product.name,
      price: this.product.price,
      quantity,
      stockQuantity: this.product.stockQuantity,
      imageUrl: this.product.imageUrl ? this.getImageUrl(this.product) : undefined
    });

    this.alertService.success('Sepete eklendi', `${this.product.name} sepetinize eklendi.`);
    this.selectedQuantity = 1;
  }

  onQuantityInputChange(value: number | string): void {
    this.selectedQuantity = Number(value);
  }

  onQuantityBlur(): void {
    if (!this.product || this.product.stockQuantity === 0) {
      this.selectedQuantity = 0;
      return;
    }

    if (Number.isNaN(this.selectedQuantity) || !Number.isFinite(this.selectedQuantity)) {
      this.selectedQuantity = 1;
      return;
    }

    this.selectedQuantity = Math.min(Math.max(Math.floor(this.selectedQuantity), 1), this.product.stockQuantity);
  }

  isQuantityInvalid(): boolean {
    if (!this.product || this.product.stockQuantity === 0) {
      return false;
    }

    const quantity = Number(this.selectedQuantity);
    if (!Number.isFinite(quantity)) {
      return true;
    }

    return quantity < 1 || quantity > this.product.stockQuantity;
  }

  quantityValidationMessage(): string {
    if (!this.product || this.product.stockQuantity === 0) {
      return '';
    }

    const quantity = Number(this.selectedQuantity);
    if (!Number.isFinite(quantity)) {
      return 'Lütfen geçerli bir adet girin.';
    }

    if (quantity < 1) {
      return 'Minimum 1 adet seçmelisiniz.';
    }

    if (quantity > this.product.stockQuantity) {
      return `Maksimum ${this.product.stockQuantity} adet seçilebilir.`;
    }

    return '';
  }

  private loadProduct(id: string): void {
    this.productService.getProductById(id).subscribe({
      next: (response) => {
        this.product = response;
        this.notFoundMessage = '';
        this.selectedQuantity = response.stockQuantity > 0 ? 1 : 0;
      },
      error: (err: unknown) => {
        this.product = undefined;
        this.notFoundMessage = this.alertService.extractErrorMessage(err, 'Ürün bulunamadı.');
      }
    });
  }
}


