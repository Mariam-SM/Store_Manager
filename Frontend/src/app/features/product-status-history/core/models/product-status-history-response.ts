export interface ProductStatusHistoryResponse {
  productId: string;
  productName: string;
  oldStatus: number;
  newStatus: number;
  createdBy: string;
  createdAt: string;
}