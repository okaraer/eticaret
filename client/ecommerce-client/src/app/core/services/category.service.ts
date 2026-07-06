import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';
import { environment } from '../../../environments/environment';

export interface Category {
  id: string;
  name: string;
  description?: string;
}

@Injectable({ providedIn: 'root' })
export class CategoryService {
  private readonly http = inject(HttpClient);

  getCategories(): Observable<Category[]> {
    return this.http.get<unknown>(`${environment.apiUrl}/categories`).pipe(map((payload) => this.normalizeCategories(payload)));
  }

  private normalizeCategories(payload: unknown): Category[] {
    const list = this.extractList(payload);
    return list
      .map((item) => this.toCategory(item))
      .filter((item): item is Category => item !== null);
  }

  private extractList(payload: unknown): unknown[] {
    if (Array.isArray(payload)) {
      return payload;
    }

    if (payload && typeof payload === 'object') {
      const obj = payload as Record<string, unknown>;
      if (Array.isArray(obj['items'])) {
        return obj['items'];
      }

      if (Array.isArray(obj['data'])) {
        return obj['data'];
      }

      if (Array.isArray(obj['categories'])) {
        return obj['categories'];
      }
    }

    return [];
  }

  private toCategory(item: unknown): Category | null {
    if (!item || typeof item !== 'object') {
      return null;
    }

    const obj = item as Record<string, unknown>;
    const rawId = obj['id'] ?? obj['categoryId'] ?? obj['Id'] ?? obj['CategoryId'];
    const rawName = obj['name'] ?? obj['categoryName'] ?? obj['Name'] ?? obj['CategoryName'];
    const rawDescription = obj['description'] ?? obj['Description'];

    if ((typeof rawId !== 'string' && typeof rawId !== 'number') || typeof rawName !== 'string') {
      return null;
    }

    return {
      id: String(rawId),
      name: rawName,
      description: typeof rawDescription === 'string' ? rawDescription : undefined
    };
  }
}
