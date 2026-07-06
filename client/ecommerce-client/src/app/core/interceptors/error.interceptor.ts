import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, throwError } from 'rxjs';
import { AuthService } from '../services/auth.service';

export const errorInterceptor: HttpInterceptorFn = (req, next) => {
  const authService = inject(AuthService);
  const isAuthRequest = req.url.includes('/auth/login') || req.url.includes('/auth/register');

  return next(req).pipe(
    catchError((error: HttpErrorResponse) => {
      if (error.status === 401 && !isAuthRequest) {
        authService.logout();
      }

      const friendlyMessage = mapFriendlyMessage(error, isAuthRequest);
      const normalized = new HttpErrorResponse({
        error: {
          message: friendlyMessage,
          originalError: error.error
        },
        headers: error.headers,
        status: error.status,
        statusText: error.statusText,
        url: error.url ?? undefined
      });

      return throwError(() => normalized);
    })
  );
};

function mapFriendlyMessage(error: HttpErrorResponse, isAuthRequest: boolean): string {
  if (error.status === 0) {
    return 'Sunucuya ulaşılamıyor. Lütfen internet bağlantınızı ve servis durumunu kontrol edin.';
  }

  if (error.status === 400) {
    const backendMessage = extractBackendMessage(error.error);
    if (backendMessage) {
      return backendMessage;
    }

    return 'Gönderilen bilgiler geçersiz. Lütfen alanları kontrol edip tekrar deneyin.';
  }

  if (error.status === 401) {
    return isAuthRequest
      ? 'E-posta veya şifre hatalı. Bilgilerinizi kontrol ederek tekrar deneyin.'
      : 'Oturumunuz sona erdi. Lütfen tekrar giriş yapın.';
  }

  if (error.status === 403) {
    return 'Bu işlem için yetkiniz bulunmuyor.';
  }

  if (error.status === 404) {
    return 'İstenen kaynak bulunamadı.';
  }

  if (error.status === 409) {
    return 'Bu işlem mevcut durumla çakıştığı için tamamlanamadı.';
  }

  if (error.status >= 500) {
    return 'Sunucu tarafında bir hata oluştu. Lütfen daha sonra tekrar deneyin.';
  }

  return 'Beklenmeyen bir hata oluştu. Lütfen tekrar deneyin.';
}

function extractBackendMessage(payload: unknown): string | null {
  if (payload == null) {
    return null;
  }

  if (typeof payload === 'string') {
    const text = payload.trim();
    return text.length > 0 ? text : null;
  }

  if (Array.isArray(payload)) {
    for (const item of payload) {
      const message = extractBackendMessage(item);
      if (message) {
        return message;
      }
    }

    return null;
  }

  if (typeof payload === 'object') {
    const data = payload as Record<string, unknown>;

    const preferredKeys = ['errorMessage', 'message', 'detail', 'title'];
    for (const key of preferredKeys) {
      const value = data[key];
      if (typeof value === 'string' && value.trim().length > 0) {
        return value.trim();
      }
    }

    const errors = data['errors'];
    if (errors && typeof errors === 'object') {
      for (const value of Object.values(errors as Record<string, unknown>)) {
        const message = extractBackendMessage(value);
        if (message) {
          return message;
        }
      }
    }
  }

  return null;
}
