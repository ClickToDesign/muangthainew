import { Routes } from '@angular/router';

/** เส้นทางเทียบเท่า $routeProvider ของ AngularJS เดิม (ทยอยย้ายทีละหน้า) */
export const routes: Routes = [
  { path: '', pathMatch: 'full', loadComponent: () => import('./pages/check-car/check-prem').then(m => m.CheckPrem) },
  { path: 'login', loadComponent: () => import('./pages/member/login').then(m => m.Login) },
  { path: 'register', loadComponent: () => import('./pages/member/register').then(m => m.Register) },
  { path: 'forget', loadComponent: () => import('./pages/member/forget').then(m => m.Forget) },
  { path: 'profile', loadComponent: () => import('./pages/member/profile').then(m => m.Profile) },
  { path: 'order', loadComponent: () => import('./pages/member/order').then(m => m.Order) },
  { path: 'quotation', loadComponent: () => import('./pages/member/quotation').then(m => m.Quotation) },
  { path: 'report-order', loadComponent: () => import('./pages/member/report-order').then(m => m.ReportOrder) },
  { path: 'report-order/:jobType', loadComponent: () => import('./pages/member/report-order').then(m => m.ReportOrder) },
  { path: 'check-prem', loadComponent: () => import('./pages/check-car/check-prem').then(m => m.CheckPrem) },
  { path: 'search/:key', loadComponent: () => import('./pages/check-car/search').then(m => m.Search) },
  { path: 'compare/:search/:key', loadComponent: () => import('./pages/check-car/compare').then(m => m.Compare) },
  { path: 'compare/:search/:key/:quotationNo', loadComponent: () => import('./pages/check-car/compare').then(m => m.Compare) },
  { path: 'payment', loadComponent: () => import('./pages/check-car/payment').then(m => m.Payment) },
  { path: 'buy-insure/:jobType/:carBrand/:carModel/:carYear/:engineSize/:key', loadComponent: () => import('./pages/check-car/buy-insure').then(m => m.BuyInsure) },
  { path: 'buy-insure/:jobType/:carBrand/:carModel/:carYear/:engineSize/:key/:quotationNo', loadComponent: () => import('./pages/check-car/buy-insure').then(m => m.BuyInsure) },
  { path: 'order-detail/:formType/:id', loadComponent: () => import('./pages/member/order-detail').then(m => m.OrderDetail) },
  { path: 'admin-login', loadComponent: () => import('./pages/admin/admin-login').then(m => m.AdminLogin) },
  { path: 'admin', loadComponent: () => import('./pages/admin/admin').then(m => m.Admin) },
  { path: 'about', loadComponent: () => import('./pages/about/about').then(m => m.About) },
  { path: 'contact', loadComponent: () => import('./pages/contact/contact').then(m => m.Contact) },
  { path: 'news/:id', loadComponent: () => import('./pages/news/news-detail').then(m => m.NewsDetail) },
  { path: 'news', loadComponent: () => import('./pages/news/news-list').then(m => m.NewsList) },
  { path: '**', redirectTo: '' },
];
