import { Routes } from '@angular/router';
import { adminGuard, memberGuard } from './core/guards';
import { MemberLayout } from './layouts/member-layout/member-layout';
import { PublicLayout } from './layouts/public-layout/public-layout';

/** โครง: PublicLayout (หน้าสาธารณะ + สมาชิก) → MemberLayout (ต้องล็อกอิน) ; AdminLayout (ผู้ดูแล) แยกต่างหาก */
export const routes: Routes = [
  {
    path: '',
    component: PublicLayout,
    children: [
      { path: '', pathMatch: 'full', loadComponent: () => import('./features/check-car/check-prem').then(m => m.CheckPrem) },
      { path: 'check-prem', loadComponent: () => import('./features/check-car/check-prem').then(m => m.CheckPrem) },
      { path: 'search/:key', loadComponent: () => import('./features/check-car/search').then(m => m.Search) },
      { path: 'compare/:search/:key', loadComponent: () => import('./features/check-car/compare').then(m => m.Compare) },
      { path: 'compare/:search/:key/:quotationNo', loadComponent: () => import('./features/check-car/compare').then(m => m.Compare) },
      { path: 'payment', loadComponent: () => import('./features/check-car/payment').then(m => m.Payment) },
      { path: 'payment/:carBrand/:carModel/:carYear/:key', loadComponent: () => import('./features/check-car/payment').then(m => m.Payment) },
      { path: 'buy-insure/:jobType/:carBrand/:carModel/:carYear/:engineSize/:key', loadComponent: () => import('./features/check-car/buy-insure').then(m => m.BuyInsure) },
      { path: 'buy-insure/:jobType/:carBrand/:carModel/:carYear/:engineSize/:key/:quotationNo', loadComponent: () => import('./features/check-car/buy-insure').then(m => m.BuyInsure) },
      { path: 'webadmin/login', loadComponent: () => import('./features/auth/admin-login').then(m => m.AdminLogin) },
      { path: 'admin-login', redirectTo: 'webadmin/login', pathMatch: 'full' },
      { path: 'admin', redirectTo: 'webadmin/slidehome', pathMatch: 'full' },
      {
        path: 'webadmin',
        canActivate: [adminGuard],
        children: [
          { path: 'slidehome', loadComponent: () => import('./features/web-admin/slide-home').then(m => m.SlideHome) },
          { path: 'whymake', loadComponent: () => import('./features/web-admin/why-make').then(m => m.WhyMake) },
          { path: 'insurecompany', loadComponent: () => import('./features/web-admin/insure-company').then(m => m.InsureCompany) },
          { path: '', pathMatch: 'full', redirectTo: 'slidehome' },
        ],
      },
      { path: 'about', loadComponent: () => import('./features/home/about').then(m => m.About) },
      { path: 'contact', loadComponent: () => import('./features/home/contact').then(m => m.Contact) },
      { path: 'login', loadComponent: () => import('./features/auth/login').then(m => m.Login) },
      {
        path: '',
        component: MemberLayout,
        canActivate: [memberGuard],
        children: [
          { path: 'profile', loadComponent: () => import('./features/member/profile').then(m => m.Profile) },
          { path: 'order', loadComponent: () => import('./features/member/order').then(m => m.Order) },
          { path: 'order-detail/:formType/:id', loadComponent: () => import('./features/member/order-detail').then(m => m.OrderDetail) },
          { path: 'report-order', loadComponent: () => import('./features/member/report-order').then(m => m.ReportOrder) },
          { path: 'report-order/:jobType', loadComponent: () => import('./features/member/report-order').then(m => m.ReportOrder) },
          { path: 'quotation', loadComponent: () => import('./features/quotation/quotation').then(m => m.Quotation) },
        ],
      },
    ],
  },
  // เอกสาร (เดิม Reports/Quotation.aspx, Reports/Preview.aspx) เปิดเป็นหน้าเดี่ยว ไม่มีเมนู/ส่วนท้ายของเว็บ
  { path: 'report-viewer/:kind/:id', canActivate: [memberGuard], loadComponent: () => import('./features/reports/report-viewer').then(m => m.ReportViewer) },
  { path: '**', redirectTo: '' },
];
