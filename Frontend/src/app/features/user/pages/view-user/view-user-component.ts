import { Component, inject, OnInit, signal } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { AlertService } from '../../../../core/services/alert-service';
import { UserResponse } from '../../core/models/user.response';
import { UserService } from '../../core/services/user-service';
import { DatePipe } from '@angular/common';

@Component({
  selector: 'app-view-user',
  imports: [DatePipe],
  templateUrl: './view-user-component.html',
  styleUrl: './view-user-component.scss',
})
export class ViewUserComponent implements OnInit {

  user = signal<UserResponse | null>(null);
  loading = signal(false);

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private userService: UserService,
    private alertService: AlertService
  ) {}


    ngOnInit() {
    const userId = this.route.snapshot.paramMap.get('id');
    if (userId) {
      this.loading.set(true);
      this.userService.getUserById(userId).subscribe({
        next: (res) => {
          this.user.set(res.value);
          this.loading.set(false);
        },
        error: () => {
          this.alertService.showError('Failed to load user details.');
        }
      });
    }
  }

   goBack(): void {
    this.router.navigate(['/user']);
  }
}
