import { Component, OnInit, signal } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { RoleService } from '../../core/services/role-service';
import { RoleClaimsResponse } from '../../core/models/role-claims-response';
import { GetRolesResponse } from '../../core/models/roles-response';

@Component({
  selector: 'app-role-claims',
  imports: [],
  templateUrl: './role-claims.html',
  styleUrl: './role-claims.scss',
})
export class RoleClaims implements OnInit {

  claims  = signal<RoleClaimsResponse[]>([]);
  role    = signal<GetRolesResponse | null>(null);
  loading = signal(false);

  roleId = '';

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private roleService: RoleService
  ) {}

  ngOnInit(): void {
    this.roleId = this.route.snapshot.paramMap.get('id') ?? '';

    const stateRole = this.router.getCurrentNavigation()?.extras?.state?.['role'] as GetRolesResponse;
    if (stateRole) this.role.set(stateRole);

    this.loadClaims();
  }

  loadClaims(): void {
    this.loading.set(true);
    this.roleService.getRoleClaims(this.roleId).subscribe({
      next: (res) => {
        this.claims.set(res);
        this.loading.set(false);
      },
      error: () => this.loading.set(false)
    });
  }

  goBack(): void {
    this.router.navigate(['/roles']);
  }
}