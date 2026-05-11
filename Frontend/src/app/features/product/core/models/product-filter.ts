export interface ProductFilter {
  // id?: string;
  name?: string;
  description?: string;
  status?: number;
  price?: number;
  quantity?: number;
  pageIndex: number;
  pageSize: number;
}