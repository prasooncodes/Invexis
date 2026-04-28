import { HttpInterceptorFn } from '@angular/common/http';

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const token = localStorage.getItem('currentUserToken');

  // Clone the request and attach the bearer token if it exists
  if (token) {
    const cloned = req.clone({
      setHeaders: {
        Authorization: `Bearer ${token}` // This matches what C# [Authorize] expects
      }
    });
    return next(cloned);
  }

  // If no token exists (like during login), proceed with the original request
  return next(req);
};
