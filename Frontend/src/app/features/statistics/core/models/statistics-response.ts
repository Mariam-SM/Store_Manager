import { ProductsResponse } from "./products-response";
import { StatusChangeResponse } from "./status-change-response";
import { UsersResponse } from "./users-response";

export interface StatisticsResponse {
    users: UsersResponse;
    products: ProductsResponse;
    statusChanges: StatusChangeResponse;
}
