import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { environment } from '../../../../../environments/environment';
import { CreateUserRequest } from '../models/create-user-request';
import { ApiResponse } from '../../../../core/models/_common/api-response.model';
import { PaginatedResult } from '../../../../core/models/_common/paginated-result.model';
import { UserResponse } from '../models/user.response';
import { UserFilterRequest } from '../models/user-filter-request';
import { BaseHttpService } from '../../../../core/services/_baseHttpService/base-http-service';
import { HttpParams } from "@angular/common/http";

@Injectable({
  providedIn: 'root',
})
export class UserHttpService extends BaseHttpService {

  createUser(request: CreateUserRequest) {
    return this.post<ApiResponse<void>>('user',request);
  }

  getUsers(request?: UserFilterRequest) {
    const params = this.buildParams(request);
    
    return this.get<ApiResponse<PaginatedResult<UserResponse>>>('user', { params }
    );
  }

  private buildParams(request?: UserFilterRequest): HttpParams {
    let params = new HttpParams();
    if (!request) return params;

    if (request.fullName) params = params.set('fullName', request.fullName);
    if (request.email)    params = params.set('email', request.email);
    if (request.role)    params = params.set('role', request.role);
    params = params.set('pageIndex', request.pageIndex.toString());
    params = params.set('pageSize', request.pageSize.toString());

    return params;
  }

  getUserById(userId: string) {
    return this.get<ApiResponse<UserResponse>>(`user/${userId}`);
  }

}
