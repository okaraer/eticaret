import { Injectable } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import Swal, { SweetAlertIcon } from 'sweetalert2';

@Injectable({ providedIn: 'root' })
export class AlertService {
  show(title: string, text: string, icon: SweetAlertIcon = 'info'): Promise<void> {
    return Swal.fire({
      title,
      text,
      icon,
      confirmButtonText: 'Tamam'
    }).then(() => undefined);
  }

  confirm(title: string, text: string): Promise<boolean> {
    return Swal.fire({
      title,
      text,
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Evet',
      cancelButtonText: 'Hayır',
      reverseButtons: true,
      focusCancel: true
    }).then((result) => result.isConfirmed);
  }

  success(title: string, text: string): Promise<void> {
    return this.show(title, text, 'success');
  }

  error(title: string, text: string): Promise<void> {
    return this.show(title, text, 'error');
  }

  extractErrorMessage(error: unknown, fallback: string): string {
    if (error instanceof HttpErrorResponse) {
      const parsed = this.extractFromPayload(error.error);
      if (parsed) {
        return parsed;
      }

      if (typeof error.message === 'string' && error.message.trim().length > 0) {
        return error.message;
      }
    }

    const genericParsed = this.extractFromPayload(error);
    return genericParsed ?? fallback;
  }

  showHttpError(title: string, error: unknown, fallback: string): Promise<void> {
    return this.error(title, this.extractErrorMessage(error, fallback));
  }

  private extractFromPayload(payload: unknown): string | null {
    if (payload == null) {
      return null;
    }

    if (typeof payload === 'string') {
      const text = payload.trim();
      if (!text) {
        return null;
      }

      if (text.startsWith('{') || text.startsWith('[')) {
        try {
          const parsedJson = JSON.parse(text) as unknown;
          const parsed = this.extractFromPayload(parsedJson);
          if (parsed) {
            return parsed;
          }
        } catch {
          // Keep raw text fallback when payload is plain string.
        }
      }

      if (text.toLowerCase().includes('<!doctype html')) {
        return null;
      }

      return text;
    }

    if (Array.isArray(payload)) {
      const messages = payload
        .map((item) => this.extractFromPayload(item))
        .filter((item): item is string => typeof item === 'string' && item.trim().length > 0);

      return messages.length > 0 ? messages.join(' ') : null;
    }

    if (typeof payload === 'object') {
      const obj = payload as Record<string, unknown>;

      // Check field/general validation errors first (ASP.NET Core ValidationProblemDetails.errors).
      // These are the most specific, user-actionable messages (e.g. "Şifre en az 8 karakter olmalıdır."),
      // and must win over the generic "title" ("Doğrulama hatası oluştu.") that the API always sets.
      const errors = obj['errors'];
      if (errors && typeof errors === 'object') {
        const flatErrors = Object.values(errors as Record<string, unknown>)
          .flatMap((value) => (Array.isArray(value) ? value : [value]))
          .map((value) => this.extractFromPayload(value))
          .filter((value): value is string => typeof value === 'string' && value.trim().length > 0);

        if (flatErrors.length > 0) {
          return flatErrors.join(' ');
        }
      }

      const preferredKeys = ['errorMessage', 'message', 'detail', 'title', 'content', 'text', 'description'];
      for (const key of preferredKeys) {
        const value = obj[key];
        if (typeof value === 'string' && value.trim().length > 0) {
          return value;
        }
      }

      const nestedError = this.extractFromPayload(obj['error']);
      if (nestedError) {
        return nestedError;
      }

      const nestedInner = this.extractFromPayload(obj['innerException']);
      if (nestedInner) {
        return nestedInner;
      }
    }

    return null;
  }
}
