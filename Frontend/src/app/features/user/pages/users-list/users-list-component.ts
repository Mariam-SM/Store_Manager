import { Component, inject, OnInit, signal } from '@angular/core';
import { RouterModule } from '@angular/router';
import { DatePipe } from '@angular/common';
import { UserService } from '../../core/services/user-service';
import { AlertService } from '../../../../core/services/alert-service';
import { UserResponse } from '../../core/models/user.response';
import { UserFilterRequest } from '../../core/models/user-filter-request';
import { UserFilterComponent } from "../user-filter/user-filter-component";
import { PaginationComponent } from "../../../../shared/components/pagination/pagination-component";

@Component({
  selector: 'app-users-list',
  imports: [UserFilterComponent, PaginationComponent, RouterModule, DatePipe],
  templateUrl: './users-list-component.html',
  styleUrl: './users-list-component.scss',
})
export class UsersListComponent implements OnInit {

  users = signal<UserResponse[]>([]);
  totalCount    = signal<number>(0);
  pageIndex     = signal<number>(1);
  loading       = signal(false);
  activeFilters = signal<Partial<UserFilterRequest>>({});

  alertService = inject(AlertService);
  userService = inject(UserService);

    loadUsers(pageIndex: number = 1): void {
    this.loading.set(true);
    this.pageIndex.set(pageIndex);

    const filter: UserFilterRequest = {
      ...this.activeFilters(),
      pageIndex: this.pageIndex(),
      pageSize: 10
    };

    this.userService.getUsers(filter).subscribe({
      next: (res) => {
        this.users.set(res.items);
        this.totalCount.set(res.totalCount);
        this.loading.set(false);
      },
      error: () => {
        this.alertService.showError('Failed to load users.');
        this.loading.set(false);
      }
    }); 
  }

  ngOnInit() {
    this.loadUsers();
  }

  OnFilterChange(filters: Partial<UserFilterRequest>) {
    this.activeFilters.set(filters);
    this.loadUsers(1);
  }

  OnPageChange(newPage: number) {
    this.loadUsers(newPage);
  }

  
}
