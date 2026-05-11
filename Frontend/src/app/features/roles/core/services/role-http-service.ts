import { HttpClient, HttpParams } from "@angular/common/http";
import { Injectable, inject } from "@angular/core";
import { map } from "rxjs";
import { environment } from "../../../../../environments/environment";
import { GetRolesRequest } from "../models/get-roles-requset";
import { ApiResponse } from "../../../../core/models/_common/api-response.model";
import { PaginatedResult } from "../../../../core/models/_common/paginated-result.model";
import { RoleClaimsResponse } from "../models/role-claims-response";
import { BaseHttpService } from "../../../../core/services/_baseHttpService/base-http-service";

@Injectable({ providedIn: 'root' })
export class RoleHttpService extends BaseHttpService {


  getRoles(rolesQuery: GetRolesRequest) {
    let params = new HttpParams();

    if (rolesQuery.pageIndex != null) params = params.set('pageIndex', rolesQuery.pageIndex);
    if (rolesQuery.pageSize != null)  params = params.set('pageSize', rolesQuery.pageSize);

    return this.get<ApiResponse<PaginatedResult<any>>>(
      `Roles`,
      { params }
    ).pipe(
      map(response => ({
        ...response,
        value: response.value
          ? {
              ...response.value,
              items: response.value.items.map((r: any) => ({
                roleId: r.RoleId ?? r.roleId,
                roleName: r.RoleName ?? r.roleName,
              }))
            }
          : response.value
      }))
    );
  } 

  getRoleClaims(roleId: string) {
    return this.get<ApiResponse<RoleClaimsResponse[]>>(`Roles/${roleId}/Claims`);
  }
}