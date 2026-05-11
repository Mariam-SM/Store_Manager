import { Component, OnInit, signal } from '@angular/core';
import { Router } from '@angular/router';
import { AlertService } from '../../../../core/services/alert-service';
import { UserService } from '../../core/services/user-service';
import { RoleService } from '../../../roles/core/services/role-service';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators, AbstractControl, ValidationErrors } from '@angular/forms';
import { GetRolesResponse } from '../../../roles/core/models/roles-response';
import { CommonModule } from '@angular/common';

function passwordMatchValidator(group: AbstractControl): ValidationErrors | null {
  const password        = group.get('password')?.value;
  const confirmPassword = group.get('confirmPassword')?.value;
  return password === confirmPassword ? null : { mismatch: true };
}

@Component({
  selector: 'app-add-user',
  imports: [ReactiveFormsModule, CommonModule],
  templateUrl: './add-user-component.html',
  styleUrl: './add-user-component.scss',
})
export class AddUserComponent implements OnInit {

  form!: FormGroup;
  isSubmitting  = signal(false);
  roles         = signal<GetRolesResponse[]>([]);
  selectedRoles = signal<string[]>([]);
  selectedRoleClaims = signal<{ [roleName: string]: string[] }>({});

  constructor(
    private fb: FormBuilder,
    private userService: UserService,
    private roleService: RoleService,
    private alertService: AlertService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.form = this.fb.group({
      fullName: ['', [Validators.required, Validators.minLength(3), Validators.maxLength(100)]],
      email: ['', [Validators.required, Validators.email]],
      password: ['', [
        Validators.required,
        Validators.minLength(8),
        Validators.pattern(/^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$/)
      ]],
      confirmPassword: ['', [Validators.required]],
    }, { validators: passwordMatchValidator });

    this.loadRoles();
  }

  loadRoles(): void {
    this.roleService.getRoles({ pageIndex: 1, pageSize: 10 }).subscribe({
      next: (res) => this.roles.set(res.items)
    });
  }

toggleRole(roleName: string, roleId: string): void {
    const current = this.selectedRoles();
    if (current.includes(roleName)) {
      this.selectedRoles.set(current.filter(r => r !== roleName));
      const claims = { ...this.selectedRoleClaims() };
      delete claims[roleName];
      this.selectedRoleClaims.set(claims);
    } else {
      this.selectedRoles.set([...current, roleName]);
      this.roleService.getRoleClaims(roleId).subscribe({
        next: (res) => {
          this.selectedRoleClaims.set({
            ...this.selectedRoleClaims(),
            [roleName]: res.map(c => c.value)
          });
        }
      });
    }
  }

  isRoleSelected(roleName: string): boolean {
    return this.selectedRoles().includes(roleName);
  }

  onSubmit(): void {
    if (this.form.invalid || this.isSubmitting()) return;
    if (this.selectedRoles().length === 0) {
      this.alertService.showError('Please select at least one role');
      return;
    }

    this.isSubmitting.set(true);

    const payload = {
      ...this.form.value,
      roles: this.selectedRoles()
    };

    this.userService.createUser(payload).subscribe({
      next: () => {
        this.alertService.showSuccess('User created successfully');
        this.router.navigate(['/user']);
      },
      error: () => this.isSubmitting.set(false)
    });
  }

  goBack(): void {
    this.router.navigate(['/user']);
  }

  get fullName()        { return this.form.get('fullName'); }
  get email()           { return this.form.get('email'); }
  get password()        { return this.form.get('password'); }
  get confirmPassword() { return this.form.get('confirmPassword'); }

}