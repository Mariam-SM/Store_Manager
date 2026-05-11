import { Injectable } from "@angular/core";
import { map, timeout } from "rxjs";
import { ApiResponse } from "../../../../core/models/_common/api-response.model";
import { BaseHttpService } from "../../../../core/services/_baseHttpService/base-http-service";
import { LoginRequest } from "../models/login-request.model";
import { LoginResponse } from "../models/login-response.model";


// core/services/auth/auth-http.service.ts
@Injectable({ providedIn: 'root' })
export class AuthHttpService extends BaseHttpService {

  login(request: LoginRequest) {
    return this.post<ApiResponse<LoginResponse>>('auth/login', request)
      .pipe(
        map(response => response.value)
      );
  }
  
}