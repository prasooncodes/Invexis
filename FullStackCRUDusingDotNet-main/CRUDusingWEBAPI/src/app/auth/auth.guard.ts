import { inject, PLATFORM_ID } from '@angular/core';
import { isPlatformBrowser } from '@angular/common';
import { CanActivateFn, Router } from '@angular/router';

export const authGuard: CanActivateFn = (route, state) => {
  const router = inject(Router);
  const platformId = inject(PLATFORM_ID);

  // Check if we are running in the browser
  if (isPlatformBrowser(platformId)) {
    const user = localStorage.getItem('currentUserToken');
    if (user) {
      return true;
    }

    router.navigate(['/login']);
    return false;
  }
  
  return true;
};
