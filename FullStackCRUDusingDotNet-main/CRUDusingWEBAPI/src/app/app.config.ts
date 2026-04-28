import { ApplicationConfig, provideBrowserGlobalErrorListeners } from '@angular/core';
import { provideRouter, withHashLocation } from '@angular/router';

import { routes } from './app.routes';
import { provideClientHydration, withEventReplay } from '@angular/platform-browser';
import { provideHttpClient, withFetch, withInterceptors } from '@angular/common/http';

import { isPlatformBrowser } from '@angular/common';
import { inject, PLATFORM_ID, InjectionToken } from '@angular/core';
import { authInterceptor } from './auth/auth.interceptor';
import { cacheInterceptor } from './cache/cache.interceptor';
export const LOCAL_STORAGE = new InjectionToken<Storage | null>('LOCAL_STORAGE');

export const appConfig: ApplicationConfig = {
  providers: [
    provideBrowserGlobalErrorListeners(),
    provideRouter(routes),
    provideClientHydration(withEventReplay()),
    // Interceptor order: auth runs first (attaches token), then cache
    provideHttpClient(withInterceptors([authInterceptor, cacheInterceptor]), withFetch()),
    {
      provide: LOCAL_STORAGE,
      useFactory: () => (isPlatformBrowser(inject(PLATFORM_ID)) ? window.localStorage : null),
    },
  ]
};
