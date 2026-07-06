import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface OrderItem {
  productId: string;
  quantity: number;
}

export interface Order {
  id: string;
  customerId: string;
  totalAmount: number;
  status: number;
  createdAt: string;
  items: Array<{
    productId: string;
    productName: string;
    quantity: number;
    unitPrice: number;
    totalPrice: number;
  }>;
}

@Injectable({ providedIn: 'root' })
export class OrderService {
  private readonly http = inject(HttpClient);

  createOrder(items: OrderItem[]): Observable<Order> {
    return this.http.post<Order>(`${environment.apiUrl}/orders`, { items });
  }

  getOrders(): Observable<Order[]> {
    return this.http.get<Order[]>(`${environment.apiUrl}/orders`);
  }

  getAdminOrders(): Observable<Order[]> {
    return this.http.get<Order[]>(`${environment.apiUrl}/orders/admin`);
  }

  updateOrderStatus(orderId: string, status: number): Observable<Order> {
    return this.http.put<Order>(`${environment.apiUrl}/orders/${orderId}/status`, { status });
  }
}
