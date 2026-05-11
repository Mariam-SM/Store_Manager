export interface ProductStatusHistoryFilter {
    productId?: string;
    productName?: string;
    oldStatus?: number;
    newStatus?: number;
    fromDate?: string; 
    toDate?: string;  
    pageIndex?: number;
    pageSize?: number;

}