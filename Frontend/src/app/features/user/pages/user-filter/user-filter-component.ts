import { Component, ChangeDetectionStrategy, output, OnInit, signal } from "@angular/core";
import { FormsModule } from "@angular/forms";
import { UserFilterRequest } from "../../core/models/user-filter-request";
import { RoleService } from "../../../roles/core/services/role-service";
import { GetRolesResponse } from "../../../roles/core/models/roles-response";

@Component({
  selector: 'app-user-filter',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './user-filter-component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class UserFilterComponent implements OnInit {

  filtersChanged = output<Partial<UserFilterRequest>>();
  filters: Partial<UserFilterRequest> = {};
  roles = signal<GetRolesResponse[]>([]);

  constructor(private roleService: RoleService) {}

  ngOnInit(): void {
    this.roleService.getRoles({ pageIndex: 1, pageSize: 10 }).subscribe({
      next: (res) => this.roles.set(res.items)
    });
  }

  apply() {
    this.filtersChanged.emit({ ...this.filters });
  }

  reset() {
    this.filters = {};
    this.filtersChanged.emit({});
  }
}