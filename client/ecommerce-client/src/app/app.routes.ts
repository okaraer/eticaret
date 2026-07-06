import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth.guard';
import { roleGuard } from './core/guards/role.guard';
import { LoginComponent } from './features/auth/login.component';
import { RegisterComponent } from './features/auth/register.component';
import { ProductListComponent } from './features/products/product-list.component';
import { ProductDetailComponent } from './features/products/product-detail.component';
import { OrderCreateComponent } from './features/orders/order-create.component';
import { OrderHistoryComponent } from './features/orders/order-history.component';
import { AdminProductsComponent } from './features/admin/admin-products.component';
import { AdminOrdersComponent } from './features/admin/admin-orders.component';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'products' },
  { path: 'auth/login', component: LoginComponent },
  { path: 'auth/register', component: RegisterComponent },
  { path: 'products', component: ProductListComponent },
  { path: 'products/:id', component: ProductDetailComponent },
  { path: 'orders/create', component: OrderCreateComponent },
  { path: 'orders/history', component: OrderHistoryComponent, canActivate: [authGuard] },
  {
    path: 'admin/products',
    component: AdminProductsComponent,
    canActivate: [authGuard, roleGuard],
    data: { roles: ['Admin'] }
  },
  {
    path: 'admin/orders',
    component: AdminOrdersComponent,
    canActivate: [authGuard, roleGuard],
    data: { roles: ['Admin'] }
  },
  { path: '**', redirectTo: 'products' }
];
