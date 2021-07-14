export declare class PaginationService {
    start: number;
    end: number;
    constructor();
    calculatePagination(pageNumber: number, itemsPerPage: number, callback: any): void;
    getCurrentStart(): number;
    getCurrentEnd(): number;
}
