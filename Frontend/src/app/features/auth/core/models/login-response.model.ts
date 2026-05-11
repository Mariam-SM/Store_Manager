export interface LoginResponse {
  id: string;
  fullName: string;
  email: string;
  roles: string[];
  claims: string[];
  token: string;
  expiresAt: string;
}