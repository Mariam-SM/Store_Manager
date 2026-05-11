import { Injectable } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { ApiResponse } from '../models/_common/api-response.model';

@Injectable({ providedIn: 'root' })
export class ErrorHandlerService {

  getMessage(error: unknown): string {

    if (error instanceof HttpErrorResponse) { // http error from HttpClient
      return this.handleHttpError(error);
    }
      
    if (this.isApiResponse(error)) {  // api response with isSuccess=false  
      return this.handleApiResponse(error);
    }

    if (typeof error === 'string') {   // any string error message
      return error;
    }

    return 'An unexpected error occurred.';
  }

  isApiResponse(obj: unknown): obj is ApiResponse<unknown> {  
    return (
      typeof obj === 'object' &&
      obj !== null &&
      'isSuccess' in obj &&
      'statusCode' in obj
    );
  }

  isValidResponse<T>(response: ApiResponse<T>): boolean {
    if (!response.isSuccess) return false;
    if (response.value === null || response.value === undefined) return false;
    return true;
  }

  private handleApiResponse(response: ApiResponse<unknown>): string {
    switch (response.statusCode) {
      case 400: return response.message || 'Invalid request.';
      case 401: return 'Unauthorized. Please log in again.';
      case 403: return 'You do not have access to this resource.';
      case 404: return 'Resource not found.';
      case 500: return 'Server error. Please try again later.';
      default:  return response.message || 'An unexpected error occurred.';
    }
  }

  private handleHttpError(error: HttpErrorResponse): string {
    if (error.status === 0) {
      return 'Unable to reach the server. Check your connection.';
    }

    const body = error.error;

    if (this.isApiResponse(body)) {
      return this.handleApiResponse(body);
    }

    switch (error.status) {
      case 400: return body?.message || 'Invalid request.';
      case 401: return 'Unauthorized. Please log in again.';
      case 403: return 'You do not have access to this resource.';
      case 404: return 'Resource not found.';
      case 500: return 'Server error. Please try again later.';
      default:  return `Unexpected error (${error.status}).`;
    }
  }
}