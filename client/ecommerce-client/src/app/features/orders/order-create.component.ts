import { CommonModule } from '@angular/common';
import { Component, OnInit, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { OrderService } from '../../core/services/order.service';
import { AlertService } from '../../core/services/alert.service';
import { CartItem, CartService } from '../../core/services/cart.service';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-order-create',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './order-create.component.html'
})
export class OrderCreateComponent implements OnInit {
  private readonly orderService = inject(OrderService);
  private readonly alertService = inject(AlertService);
  private readonly cartService = inject(CartService);
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);

  cartItems: CartItem[] = [];
  message = '';
  isError = false;
  isSubmitting = false;

  ngOnInit(): void {
    this.refreshCart();
  }

  get totalAmount(): number {
    return this.cartItems.reduce((total, item) => total + item.price * item.quantity, 0);
  }

  get totalQuantity(): number {
    return this.cartItems.reduce((total, item) => total + item.quantity, 0);
  }

  get isAuthenticated(): boolean {
    return this.authService.isAuthenticated();
  }

  increment(item: CartItem): void {
    this.updateQuantity(item, item.quantity + 1);
  }

  decrement(item: CartItem): void {
    this.updateQuantity(item, item.quantity - 1);
  }

  updateQuantity(item: CartItem, quantity: number): void {
    const normalizedQuantity = Math.min(Math.max(Math.floor(Number(quantity) || 1), 1), item.stockQuantity);
    this.cartService.updateQuantity(item.productId, normalizedQuantity);
    this.refreshCart();
  }

  removeItem(productId: string): void {
    this.cartService.removeItem(productId);
    this.refreshCart();
  }

  submit(): void {
    if (!this.cartItems.length || this.isSubmitting) {
      return;
    }

    if (!this.isAuthenticated) {
      this.router.navigate(['/auth/login'], {
        queryParams: {
          returnUrl: '/orders/create'
        }
      });
      return;
    }

    this.isSubmitting = true;

    this.orderService.createOrder(this.cartItems.map((item) => ({ productId: item.productId, quantity: item.quantity }))).subscribe({
      next: () => {
        this.isError = false;
        this.alertService.success('Sipariş Başarılı', 'Siparişiniz başarıyla oluşturuldu.');
        this.cartService.clear();
        this.refreshCart();
        this.isSubmitting = false;
      },
      error: (err: unknown) => {
        this.isError = true;
        this.alertService.error('Sipariş Başarısız', this.alertService.extractErrorMessage(err, 'Sipariş başarısız'));
        this.isSubmitting = false;
      }
    });
  }

  private refreshCart(): void {
    this.cartItems = this.cartService.getItems();
  }
}

