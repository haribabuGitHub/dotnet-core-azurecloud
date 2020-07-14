/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-resultable/services/pagination.service.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Injectable } from '@angular/core';
import * as i0 from "@angular/core";
var PaginationService = /** @class */ (function () {
    function PaginationService() {
        this.start = 0;
        this.end = 5;
    }
    /**
     * @param {?} pageNumber
     * @param {?} itemsPerPage
     * @param {?} callback
     * @return {?}
     */
    PaginationService.prototype.calculatePagination = /**
     * @param {?} pageNumber
     * @param {?} itemsPerPage
     * @param {?} callback
     * @return {?}
     */
    function (pageNumber, itemsPerPage, callback) {
        if (pageNumber === 0) {
            callback({ start: 0, end: 5 });
        }
        this.start = pageNumber * itemsPerPage - itemsPerPage;
        this.end = pageNumber * itemsPerPage;
        callback({ start: this.start, end: this.end });
    };
    /**
     * @return {?}
     */
    PaginationService.prototype.getCurrentStart = /**
     * @return {?}
     */
    function () {
        return this.start;
    };
    /**
     * @return {?}
     */
    PaginationService.prototype.getCurrentEnd = /**
     * @return {?}
     */
    function () {
        return this.end;
    };
    PaginationService.decorators = [
        { type: Injectable, args: [{
                    providedIn: 'root'
                },] }
    ];
    /** @nocollapse */
    PaginationService.ctorParameters = function () { return []; };
    /** @nocollapse */ PaginationService.ngInjectableDef = i0.ɵɵdefineInjectable({ factory: function PaginationService_Factory() { return new PaginationService(); }, token: PaginationService, providedIn: "root" });
    return PaginationService;
}());
export { PaginationService };
if (false) {
    /** @type {?} */
    PaginationService.prototype.start;
    /** @type {?} */
    PaginationService.prototype.end;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoicGFnaW5hdGlvbi5zZXJ2aWNlLmpzIiwic291cmNlUm9vdCI6Im5nOi8vQGRpYWFzL2R4Yy1uZ3gtY2RrLyIsInNvdXJjZXMiOlsibGliL2R4Yy1yZXN1bHRhYmxlL3NlcnZpY2VzL3BhZ2luYXRpb24uc2VydmljZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxVQUFVLEVBQUUsTUFBTSxlQUFlLENBQUM7O0FBRTNDO0lBU0U7UUFKQSxVQUFLLEdBQUUsQ0FBQyxDQUFDO1FBRVQsUUFBRyxHQUFHLENBQUMsQ0FBQztJQUVPLENBQUM7Ozs7Ozs7SUFFaEIsK0NBQW1COzs7Ozs7SUFBbkIsVUFBb0IsVUFBa0IsRUFBQyxZQUFvQixFQUFHLFFBQVE7UUFDcEUsSUFBSSxVQUFVLEtBQUssQ0FBQyxFQUFDO1lBQ25CLFFBQVEsQ0FBQyxFQUFDLEtBQUssRUFBQyxDQUFDLEVBQUUsR0FBRyxFQUFFLENBQUMsRUFBQyxDQUFDLENBQUM7U0FDN0I7UUFDRCxJQUFJLENBQUMsS0FBSyxHQUFHLFVBQVUsR0FBRyxZQUFZLEdBQUcsWUFBWSxDQUFDO1FBQ3RELElBQUksQ0FBQyxHQUFHLEdBQUcsVUFBVSxHQUFHLFlBQVksQ0FBQztRQUNyQyxRQUFRLENBQUMsRUFBQyxLQUFLLEVBQUUsSUFBSSxDQUFDLEtBQUssRUFBRyxHQUFHLEVBQUUsSUFBSSxDQUFDLEdBQUcsRUFBQyxDQUFDLENBQUM7SUFDaEQsQ0FBQzs7OztJQUVELDJDQUFlOzs7SUFBZjtRQUNFLE9BQU8sSUFBSSxDQUFDLEtBQUssQ0FBQztJQUNwQixDQUFDOzs7O0lBRUQseUNBQWE7OztJQUFiO1FBQ0UsT0FBTyxJQUFJLENBQUMsR0FBRyxDQUFDO0lBQ2xCLENBQUM7O2dCQTFCRixVQUFVLFNBQUM7b0JBQ1YsVUFBVSxFQUFFLE1BQU07aUJBQ25COzs7Ozs0QkFKRDtDQTZCQyxBQTNCRCxJQTJCQztTQXhCWSxpQkFBaUI7OztJQUU1QixrQ0FBUzs7SUFFVCxnQ0FBUSIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IEluamVjdGFibGUgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuXHJcbkBJbmplY3RhYmxlKHtcclxuICBwcm92aWRlZEluOiAncm9vdCdcclxufSlcclxuZXhwb3J0IGNsYXNzIFBhZ2luYXRpb25TZXJ2aWNlIHtcclxuXHJcbiAgc3RhcnQ9IDA7XHJcblxyXG4gIGVuZCA9IDU7IFxyXG5cclxuICBjb25zdHJ1Y3RvcigpIHt9XHJcblxyXG4gIGNhbGN1bGF0ZVBhZ2luYXRpb24ocGFnZU51bWJlcjogbnVtYmVyLGl0ZW1zUGVyUGFnZTogbnVtYmVyLCAgY2FsbGJhY2spe1xyXG4gICAgaWYgKHBhZ2VOdW1iZXIgPT09IDApe1xyXG4gICAgICBjYWxsYmFjayh7c3RhcnQ6MCwgZW5kOiA1fSk7XHJcbiAgICB9XHJcbiAgICB0aGlzLnN0YXJ0ID0gcGFnZU51bWJlciAqIGl0ZW1zUGVyUGFnZSAtIGl0ZW1zUGVyUGFnZTsgICAgXHJcbiAgICB0aGlzLmVuZCA9IHBhZ2VOdW1iZXIgKiBpdGVtc1BlclBhZ2U7ICAgIFxyXG4gICAgY2FsbGJhY2soe3N0YXJ0OiB0aGlzLnN0YXJ0ICwgZW5kOiB0aGlzLmVuZH0pO1xyXG4gIH1cclxuXHJcbiAgZ2V0Q3VycmVudFN0YXJ0KCl7XHJcbiAgICByZXR1cm4gdGhpcy5zdGFydDtcclxuICB9XHJcblxyXG4gIGdldEN1cnJlbnRFbmQoKXtcclxuICAgIHJldHVybiB0aGlzLmVuZDtcclxuICB9XHJcbn1cclxuIl19