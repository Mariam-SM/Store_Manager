import { inject, Injectable } from '@angular/core';
import { CreateUserRequest } from '../models/create-user-request';
import { UserHttpService } from './user-http-service';
import { ErrorHandlerService } from '../../../../core/services/error-handler';
import { ApiResponse } from '../../../../core/models/_common/api-response.model';
import { map } from 'rxjs';
import { UserFilterRequest } from '../models/user-filter-request';

@Injectable({
  providedIn: 'root',
})
export class UserService {

  private userHttpService = inject(UserHttpService);
  private errorHandler = inject(ErrorHandlerService);

  createUser(request: CreateUserRequest) {
    return this.userHttpService.createUser(request).pipe(
      map(response => {
        if (!this.errorHandler.isValidResponse(response)) {
          throw response;
        }
        return response;
      })
    );  
  }

  getUsers( request?: UserFilterRequest) {
    return this.userHttpService.getUsers(request).pipe(
      map(response => {
        if (!this.errorHandler.isValidResponse(response)) {
          throw response;
        }
        return response.value;
      })
    );
  }

  getUserById(userId: string) {
    return this.userHttpService.getUserById(userId).pipe(
      map(response => {
        if (!this.errorHandler.isValidResponse(response)) {
          throw response;
        }
        return response;
      })
    );
  }

}
