import { provideHttpClient, withFetch, withInterceptors, withXsrfConfiguration } from '@angular/common/http';
import { ApplicationConfig, provideBrowserGlobalErrorListeners, provideZoneChangeDetection } from '@angular/core';
import { provideRouter, withComponentInputBinding, withNavigationErrorHandler } from '@angular/router';
import { routes } from './app.routes';
import { authInterceptor } from './core/auth.interceptor';

export const appConfig: ApplicationConfig = {
  providers: [
    provideBrowserGlobalErrorListeners(),
    provideZoneChangeDetection({ eventCoalescing: true }),   // หน้ากรอกใบคำขอพอร์ตมาจาก AngularJS ใช้ฟิลด์ธรรมดา จึงต้องมี zone.js
    provideHttpClient(withFetch(), withInterceptors([authInterceptor]), withXsrfConfiguration({ cookieName: 'XSRF-TOKEN', headerName: 'X-XSRF-TOKEN' })),
    // หลัง deploy เวอร์ชันใหม่ ไฟล์ chunk เดิมจะหายไป หน้าที่เปิดค้างไว้จึงโหลดหน้าถัดไปไม่ได้ → โหลดหน้าปลายทางใหม่ทั้งหน้า
    provideRouter(routes, withComponentInputBinding(), withNavigationErrorHandler(e => {
      const msg = String((e.error as Error)?.message ?? e.error ?? '');
      if (/dynamically imported module|Importing a module script failed|ChunkLoadError|Loading chunk/i.test(msg)) window.location.assign(e.url);
    })),
  ],
};
