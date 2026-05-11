import { Component, inject, OnInit, signal } from '@angular/core';
import { RoleService } from '../../core/services/role-service';
import { GetRolesResponse } from '../../core/models/roles-response';
import { AlertService } from '../../../../core/services/alert-service';
import { PaginationComponent } from "../../../../shared/components/pagination/pagination-component";
import { Router } from '@angular/router';

@Component({
  selector: 'app-roles-list',
  imports: [PaginationComponent],
  templateUrl: './roles-list.html',
  styleUrl: './roles-list.scss',
})
export class RolesList implements OnInit {

  private roleService = inject(RoleService);
  private alertService = inject(AlertService);

  constructor(
    private router: Router
  ) {}

  roles      = signal<GetRolesResponse[]>([]);
  loading    = signal(false);
  totalCount = signal(0);
  pageIndex  = signal(1);
  pageSize   = signal(10);

  ngOnInit(): void {
    this.loadRoles();
  }

  loadRoles(): void {
    this.loading.set(true);

    this.roleService.getRoles({
      pageIndex: this.pageIndex(),
      pageSize: this.pageSize()
    }).subscribe({
      next: (response) => {
        this.roles.set(response?.items ?? []);
        this.totalCount.set(response?.totalCount ?? 0);
        this.loading.set(false);
      },
      error: () => {
        this.alertService.showError('Failed to load roles. Please try again later.');
        this.loading.set(false);
      }
    });
  }

  onPageChange(newPage: number): void {
    this.pageIndex.set(newPage);
    this.loadRoles();
  }

  OnClaimsClick(roleId: string): void {
   this.router.navigate(['/roles', roleId, 'claims']); 

  }
}
