import { CommonModule } from '@angular/common';
import { Component, OnInit, inject } from '@angular/core';
import { catchError, forkJoin, map, of } from 'rxjs';
import { AlertService } from '../../core/services/alert.service';
import { Order, OrderService } from '../../core/services/order.service';
import { ProductService } from '../../core/services/product.service';
import { environment } from '../../../environments/environment';

@Component({
  selector: 'app-admin-orders',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './admin-orders.component.html'
})
export class AdminOrdersComponent implements OnInit {
  private readonly orderService = inject(OrderService);
  private readonly alertService = inject(AlertService);
  private readonly productService = inject(ProductService);
  orders: Order[] = [];
  errorMessage = '';
  productImages: Record<string, string> = {};
  updatingOrderId: string | null = null;

  ngOnInit(): void {
    this.load();
  }

  setStatus(order: Order, targetStatus: number): void {
    if (this.isStatusActionDisabled(order, targetStatus)) {
      return;
    }

    this.updatingOrderId = order.id;
    this.orderService.updateOrderStatus(order.id, targetStatus).subscribe({
      next: () => {
        this.updatingOrderId = null;
        this.load();
      },
      error: (err: unknown) => {
        this.updatingOrderId = null;
        this.alertService.showHttpError('İşlem Başarısız', err, 'Sipariş durumu güncellenemedi.');
      }
    });
  }

  isStatusActionDisabled(order: Order, targetStatus: number): boolean {
    if (this.updatingOrderId === order.id) {
      return true;
    }

    return !this.canTransition(order.status, targetStatus);
  }

  private load(): void {
    this.orderService.getAdminOrders().subscribe({
      next: (response) => {
        this.orders = response;
        this.errorMessage = '';
        this.loadProductImages();
      },
      error: (err: unknown) => {
        this.orders = [];
        this.errorMessage = this.alertService.extractErrorMessage(err, 'Siparişler yüklenemedi.');
      }
    });
  }

  statusLabel(status: number): string {
    const statusMap: Record<number, string> = {
      0: 'Beklemede',
      1: 'Hazırlanıyor',
      2: 'Onaylandı',
      3: 'Kargoda',
      4: 'İptal'
    };

    return statusMap[status] ?? `Durum ${status}`;
  }

  statusClass(status: number): string {
    if (status === 2) {
      return 'text-bg-success';
    }

    if (status === 3) {
      return 'text-bg-primary';
    }

    if (status === 4) {
      return 'text-bg-danger';
    }

    return 'text-bg-secondary';
  }

  totalItems(order: Order): number {
    return order.items.reduce((total, item) => total + item.quantity, 0);
  }

  get totalAmount(): number {
    return this.orders.reduce((sum, order) => sum + order.totalAmount, 0);
  }

  getProductImage(productId: string): string {
    return this.productImages[productId] ?? '';
  }

  private canTransition(currentStatus: number, targetStatus: number): boolean {
    if (currentStatus === targetStatus) {
      return false;
    }

    if (currentStatus === 4) {
      return false;
    }

    switch (targetStatus) {
      case 2:
        return currentStatus === 0 || currentStatus === 1;
      case 3:
        return currentStatus === 2;
      case 4:
        return currentStatus === 0 || currentStatus === 1 || currentStatus === 2;
      default:
        return false;
    }
  }

  private loadProductImages(): void {
    const uniqueProductIds = [...new Set(this.orders.flatMap((order) => order.items.map((item) => item.productId)))];

    if (!uniqueProductIds.length) {
      return;
    }

    forkJoin(
      uniqueProductIds.map((productId) =>
        this.productService.getProductById(productId).pipe(
          map((product) => ({
            productId,
            imageUrl: product.imageUrl
              ? product.imageUrl.startsWith('http')
                ? product.imageUrl
                : `${environment.apiBaseUrl}${product.imageUrl}`
              : ''
          })),
          catchError(() => of({ productId, imageUrl: '' }))
        )
      )
    ).subscribe({
      next: (results) => {
        this.productImages = results.reduce<Record<string, string>>((accumulator, item) => {
          if (item.imageUrl) {
            accumulator[item.productId] = item.imageUrl;
          }

          return accumulator;
        }, {});
      }
    });
  }
}

