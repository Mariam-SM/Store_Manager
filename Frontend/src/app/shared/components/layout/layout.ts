import { Component, ChangeDetectionStrategy, inject } from '@angular/core';
import { Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { AuthService } from '../../../features/auth/core/services/auth.service';


@Component({
  selector: 'app-layout',
  standalone: true,
  imports: [ RouterOutlet, RouterLink, RouterLinkActive ],
  templateUrl: './layout.html',
  styleUrl: './layout.scss',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class LayoutComponent {

  private authService = inject(AuthService);
  private router = inject(Router);

  navItems = [
    {
      label: 'Products',
      icon: 'M20 7l-8-4-8 4m16 0l-8 4m8-4v10l-8 4m0-10L4 7m8 4v10M4 7v10l8 4',
      route: '/products',
      claim: 'products:view'
    },
    {
      label: 'Users',
      icon: 'M17 20h5v-2a3 3 0 00-5.356-1.857M17 20H7m10 0v-2c0-.656-.126-1.283-.356-1.857M7 20H2v-2a3 3 0 015.356-1.857M7 20v-2c0-.656.126-1.283.356-1.857m0 0a5.002 5.002 0 019.288 0M15 7a3 3 0 11-6 0 3 3 0 016 0z',
      route: '/user',
      claim: 'users:view'
    },

    { label: 'Roles',
      icon: 'M12 4.354a4 4 0 110 5.292M12 4.354a4 4 0 015.416 6.208A9 9 0 1112 21a9 9 0 015.416-15.646z',
      route: '/roles'
    },

    {
      label: 'Statistics',
      icon: 'M9 19v-6a2 2 0 00-2-2H5a2 2 0 00-2 2v6a2 2 0 002 2h2a2 2 0 002-2zm0 0V9a2 2 0 012-2h2a2 2 0 012 2v10m-6 0a2 2 0 002 2h2a2 2 0 002-2m0 0V5a2 2 0 012-2h2a2 2 0 012 2v14a2 2 0 01-2 2h-2a2 2 0 01-2-2z',
      route: '/statistics',
      claim: 'statistics:view'
    },
    {
      label: 'Status History',
      icon: 'M12 8v4l3 3m6-3a9 9 0 11-18 0 9 9 0 0118 0z',
      route: '/product-status-history',
      claim: 'productsHistories:view'
    },
  ];

  get visibleNavItems() {
    return this.navItems.filter(item => item.claim ? this.authService.hasClaim(item.claim) : true);
  }

  get currentUser() {
    const stored = localStorage.getItem('user');
    return stored ? JSON.parse(stored) : null;
  }

  logout() {
    this.authService.logout();
  }
}