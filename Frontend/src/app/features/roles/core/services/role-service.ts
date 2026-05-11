import { Injectable, inject } from "@angular/core";
import { ErrorHandlerService } from "../../../../core/services/error-handler";
import { RoleHttpService } from "./role-http-service";
import { map } from "rxjs";
import { GetRolesRequest } from "../models/get-roles-requset";

@Injectable({ providedIn: 'root' })
export class RoleService {

  private errorHandler = inject(ErrorHandlerService);  
  private roleHttpService = inject(RoleHttpService);

  getRoles(rolesQuery : GetRolesRequest) {
    return this.roleHttpService.getRoles(rolesQuery).pipe(
       map(response => {
              if (!this.errorHandler.isValidResponse(response)) {
                throw response;
              }
              return response.value;
            })
    );
  }

  getRoleClaims(roleId: string) {
    return this.roleHttpService.getRoleClaims(roleId).pipe(
      map(response => {
        if (!this.errorHandler.isValidResponse(response)) {
          throw response;
        }
        return response.value;
      })
    );
  }
}
