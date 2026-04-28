import { HttpResponse } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { of, Observable } from 'rxjs';

interface CacheEntry {
  response: HttpResponse<unknown>;
  expiresAt: number;
}

@Injectable({
  providedIn: 'root',
})
export class CacheService {
  private store = new Map<string, CacheEntry>();

  // Default TTL: 60 seconds — matches the backend IMemoryCache TTL
  private readonly TTL_MS = 60_000;

  set(url: string, response: HttpResponse<unknown>): void {
    this.store.set(url, {
      response,
      expiresAt: Date.now() + this.TTL_MS,
    });
  }

  get(url: string): Observable<HttpResponse<unknown>> | null {
    const entry = this.store.get(url);

    if (!entry) return null;

    // Evict expired entry
    if (Date.now() > entry.expiresAt) {
      this.store.delete(url);
      return null;
    }

    return of(entry.response);
  }

  /** Remove all cache entries whose URL matches the given pattern */
  invalidateByPattern(pattern: RegExp): void {
    for (const key of this.store.keys()) {
      if (pattern.test(key)) {
        this.store.delete(key);
      }
    }
  }

  /** Remove a single entry by exact URL */
  invalidate(url: string): void {
    this.store.delete(url);
  }

  clearAll(): void {
    this.store.clear();
  }
}
