export interface UserFilterRequest {
    fullName?: string;
    email?: string;
    role?: string;
    pageIndex: number;
    pageSize: number;
}