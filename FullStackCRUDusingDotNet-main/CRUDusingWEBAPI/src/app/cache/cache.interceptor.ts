import { HttpInterceptorFn, HttpRequest, HttpResponse } from '@angular/common/http';
import { inject } from '@angular/core';
import { tap } from 'rxjs';
import { CacheService } from './cache.service';

// Only cache GET requests to the Product API
const CACHEABLE_PATTERN = /\/api\/Product/i;

// Mutating methods that should bust the cache for the resource
const MUTATING_METHODS = ['POST', 'PUT', 'DELETE', 'PATCH'];

export const cacheInterceptor: HttpInterceptorFn = (req, next) => {
  const cacheService = inject(CacheService);

  // On any write operation, clear all product cache entries so the
  // next GET fetches fresh data from the server
  if (MUTATING_METHODS.includes(req.method) && CACHEABLE_PATTERN.test(req.url)) {
    cacheService.invalidateByPattern(CACHEABLE_PATTERN);
    return next(req);
  }

  // Only cache GET requests matching the product API
  if (req.method !== 'GET' || !CACHEABLE_PATTERN.test(req.url)) {
    return next(req);
  }

  // Return cached response immediately if still valid
  const cached = cacheService.get(req.url);
  if (cached) {
    return cached;
  }

  // Otherwise make the real request and cache the response
  return next(req).pipe(
    tap(event => {
      if (event instanceof HttpResponse && event.status === 200) {
        cacheService.set(req.url, event);
      }
    })
  );
};
