import { Injectable } from '@angular/core';
import { BehaviorSubject, Observable, map } from 'rxjs';

export interface CartItem {
  productId: string;
  name: string;
  price: number;
  quantity: number;
  stockQuantity: number;
  imageUrl?: string;
}

@Injectable({ providedIn: 'root' })
export class CartService {
  private readonly storageKey = 'cart_items';
  private readonly itemsSubject = new BehaviorSubject<CartItem[]>(this.readFromStorage());

  readonly items$: Observable<CartItem[]> = this.itemsSubject.asObservable();
  readonly cartCount$: Observable<number> = this.items$.pipe(
    map((items) => items.reduce((total, item) => total + item.quantity, 0))
  );

  getItems(): CartItem[] {
    return [...this.itemsSubject.value];
  }

  addItem(item: CartItem): void {
    const items = this.getItems();
    const existingItem = items.find((cartItem) => cartItem.productId === item.productId);

    if (existingItem) {
      existingItem.quantity = Math.min(existingItem.quantity + item.quantity, existingItem.stockQuantity);
      existingItem.stockQuantity = item.stockQuantity;
      existingItem.price = item.price;
      existingItem.name = item.name;
      existingItem.imageUrl = item.imageUrl;
    } else {
      items.push({
        ...item,
        quantity: Math.min(item.quantity, item.stockQuantity)
      });
    }

    this.save(items);
  }

  updateQuantity(productId: string, quantity: number): void {
    const items = this.getItems();
    const item = items.find((cartItem) => cartItem.productId === productId);

    if (!item) {
      return;
    }

    if (quantity <= 0) {
      this.removeItem(productId);
      return;
    }

    item.quantity = Math.min(quantity, item.stockQuantity);
    this.save(items);
  }

  removeItem(productId: string): void {
    const items = this.getItems().filter((item) => item.productId !== productId);
    this.save(items);
  }

  clear(): void {
    this.save([]);
  }

  private save(items: CartItem[]): void {
    localStorage.setItem(this.storageKey, JSON.stringify(items));
    this.itemsSubject.next(items);
  }

  private readFromStorage(): CartItem[] {
    const raw = localStorage.getItem(this.storageKey);
    if (!raw) {
      return [];
    }

    try {
      const parsed = JSON.parse(raw) as unknown;
      return Array.isArray(parsed) ? (parsed as CartItem[]) : [];
    } catch {
      return [];
    }
  }
}