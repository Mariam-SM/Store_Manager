export interface Product {
  productId: string;
  name: string;
  description: string;
  price: number;
  quantity: number;
  status: number;
  createdAt: string;
  createdBy: string;
  updatedAt: string;
  updatedBy: string;
  isDeleted: boolean;
}