import { Routes } from '@angular/router';
import { LoginComponent } from './features/auth/pages/login.component';
import { LayoutComponent } from './shared/components/layout/layout';
import { authGuard } from './core/guards/auth-guard';
import { permissionGuard } from './core/guards/permission-guard';
import { ProductsListComponent } from './features/product/pages/products-list/products-list.component';
import { AddProductComponent } from './features/product/pages/add-product/add-product.component';
import { ChangeProductStatusComponent } from './features/product/pages/change-product-status/change-product-status';
import { ForbiddenComponent } from './shared/components/forbidden/forbidden.component';
import { ViewProductComponent } from './features/product/pages/view-product/view-product';
import { ProductStatusHistoryComponent } from './features/product-status-history/pages/product-status-history-component';
import { RolesList } from './features/roles/pages/roles-list/roles-list';
import { UsersListComponent } from './features/user/pages/users-list/users-list-component';
import { ViewUserComponent } from './features/user/pages/view-user/view-user-component';
import { AddUserComponent } from './features/user/pages/add-user/add-user-component';
import { RoleClaims } from './features/roles/pages/role-claims/role-claims';
import { StatisticsList } from './features/statistics/pages/statistics-list/statistics-list';

export const routes: Routes = [
  { path: '', redirectTo: 'login', pathMatch: 'full' },
  { path: 'login', component: LoginComponent },
  { path: 'forbidden', component: ForbiddenComponent },

  {
    path: '',
    component: LayoutComponent,
    canActivate: [authGuard],
    children: [
      {
        path: 'products',
        children: [
          { path: '', component: ProductsListComponent, canActivate: [permissionGuard], data: { claim: 'products:view' } },
          { path: 'add-product', component: AddProductComponent, canActivate: [permissionGuard], data: { claim: 'products:create' } },
          { path: ':id/view', component: ViewProductComponent, canActivate: [permissionGuard], data: { claim: 'products:view' } },
          { path: ':id/change-product-status', component: ChangeProductStatusComponent, canActivate: [permissionGuard], data: { claim: 'products:change-status' } }
        ]
      },
      {
        path: 'product-status-history',
        component: ProductStatusHistoryComponent,
        canActivate: [permissionGuard],
        data: { claim: 'productsHistories:view' }
      },
      {
        path: 'roles',
        children: [
          { path: '', component: RolesList},
          { path: ':id/claims', component: RoleClaims }
        ]
      },
      {
        path: 'user',
        children: [
          { path: '', component: UsersListComponent, canActivate: [permissionGuard], data: { claim: 'users:view' } },
          { path: ':id/view', component: ViewUserComponent, canActivate: [permissionGuard], data: { claim: 'users:view' } },
          { path: 'add-user', component: AddUserComponent, canActivate: [permissionGuard], data: { claim: 'users:create' } }
        ]
      },
      {
        path: 'statistics',
        component : StatisticsList,
        canActivate: [permissionGuard],
        data: { claim: 'statistics:view' }
      }

    ]
  },

  { path: '**', redirectTo: 'login' }
];