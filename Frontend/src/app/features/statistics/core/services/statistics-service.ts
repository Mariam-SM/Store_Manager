import { Injectable, inject } from "@angular/core";
import { BaseHttpService } from "../../../../core/services/_baseHttpService/base-http-service";
import { ApiResponse } from "../../../../core/models/_common/api-response.model";
import { StatisticsResponse } from "../models/statistics-response";
import { RoleHttpService } from "../../../roles/core/services/role-http-service";
import { ErrorHandlerService } from "../../../../core/services/error-handler";
import { map } from "rxjs";

@Injectable({ providedIn: 'root' })

export class StatisticsService extends BaseHttpService{
    
      private errorHandler = inject(ErrorHandlerService); 
  
    getStatistics() {
        return this.get<ApiResponse<StatisticsResponse>>(`Statistics`).pipe(
            map((response: ApiResponse<StatisticsResponse>) => {
                if (!this.errorHandler.isValidResponse(response)) {
                    throw response;
                }
                return response.value;
            })
        );
    }
}

