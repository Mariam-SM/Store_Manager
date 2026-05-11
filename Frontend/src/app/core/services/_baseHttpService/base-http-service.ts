// core/http/base-http.service.ts
import { inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { environment } from '../../../../environments/environment';

export abstract class BaseHttpService {

  private readonly apiUrl = environment.apiUrl;
  protected http = inject(HttpClient);

  protected get<T>(endpoint: string, options?: { params: HttpParams; }) {
    return this.http.get<T>(`${this.apiUrl}/${endpoint}`, {  params: options?.params });
  }

  protected post<T>(endpoint: string, body: unknown) {
    return this.http.post<T>(`${this.apiUrl}/${endpoint}`, body);
  }

  protected put<T>(endpoint: string, body: unknown) {
    return this.http.put<T>(`${this.apiUrl}/${endpoint}`, body);
  }

  protected patch<T>(endpoint: string, body: unknown) {
  return this.http.patch<T>(`${this.apiUrl}/${endpoint}`, body);
  }
  
  protected delete<T>(endpoint: string) {
    return this.http.delete<T>(`${this.apiUrl}/${endpoint}`);
  }
}