/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-resultable/services/pagination.service.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Injectable } from '@angular/core';
import * as i0 from "@angular/core";
export class PaginationService {
    constructor() {
        this.start = 0;
        this.end = 5;
    }
    /**
     * @param {?} pageNumber
     * @param {?} itemsPerPage
     * @param {?} callback
     * @return {?}
     */
    calculatePagination(pageNumber, itemsPerPage, callback) {
        if (pageNumber === 0) {
            callback({ start: 0, end: 5 });
        }
        this.start = pageNumber * itemsPerPage - itemsPerPage;
        this.end = pageNumber * itemsPerPage;
        callback({ start: this.start, end: this.end });
    }
    /**
     * @return {?}
     */
    getCurrentStart() {
        return this.start;
    }
    /**
     * @return {?}
     */
    getCurrentEnd() {
        return this.end;
    }
}
PaginationService.decorators = [
    { type: Injectable, args: [{
                providedIn: 'root'
            },] }
];
/** @nocollapse */
PaginationService.ctorParameters = () => [];
/** @nocollapse */ PaginationService.ngInjectableDef = i0.ɵɵdefineInjectable({ factory: function PaginationService_Factory() { return new PaginationService(); }, token: PaginationService, providedIn: "root" });
if (false) {
    /** @type {?} */
    PaginationService.prototype.start;
    /** @type {?} */
    PaginationService.prototype.end;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoicGFnaW5hdGlvbi5zZXJ2aWNlLmpzIiwic291cmNlUm9vdCI6Im5nOi8vQGRpYWFzL2R4Yy1uZ3gtY2RrLyIsInNvdXJjZXMiOlsibGliL2R4Yy1yZXN1bHRhYmxlL3NlcnZpY2VzL3BhZ2luYXRpb24uc2VydmljZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxVQUFVLEVBQUUsTUFBTSxlQUFlLENBQUM7O0FBSzNDLE1BQU0sT0FBTyxpQkFBaUI7SUFNNUI7UUFKQSxVQUFLLEdBQUUsQ0FBQyxDQUFDO1FBRVQsUUFBRyxHQUFHLENBQUMsQ0FBQztJQUVPLENBQUM7Ozs7Ozs7SUFFaEIsbUJBQW1CLENBQUMsVUFBa0IsRUFBQyxZQUFvQixFQUFHLFFBQVE7UUFDcEUsSUFBSSxVQUFVLEtBQUssQ0FBQyxFQUFDO1lBQ25CLFFBQVEsQ0FBQyxFQUFDLEtBQUssRUFBQyxDQUFDLEVBQUUsR0FBRyxFQUFFLENBQUMsRUFBQyxDQUFDLENBQUM7U0FDN0I7UUFDRCxJQUFJLENBQUMsS0FBSyxHQUFHLFVBQVUsR0FBRyxZQUFZLEdBQUcsWUFBWSxDQUFDO1FBQ3RELElBQUksQ0FBQyxHQUFHLEdBQUcsVUFBVSxHQUFHLFlBQVksQ0FBQztRQUNyQyxRQUFRLENBQUMsRUFBQyxLQUFLLEVBQUUsSUFBSSxDQUFDLEtBQUssRUFBRyxHQUFHLEVBQUUsSUFBSSxDQUFDLEdBQUcsRUFBQyxDQUFDLENBQUM7SUFDaEQsQ0FBQzs7OztJQUVELGVBQWU7UUFDYixPQUFPLElBQUksQ0FBQyxLQUFLLENBQUM7SUFDcEIsQ0FBQzs7OztJQUVELGFBQWE7UUFDWCxPQUFPLElBQUksQ0FBQyxHQUFHLENBQUM7SUFDbEIsQ0FBQzs7O1lBMUJGLFVBQVUsU0FBQztnQkFDVixVQUFVLEVBQUUsTUFBTTthQUNuQjs7Ozs7OztJQUdDLGtDQUFTOztJQUVULGdDQUFRIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgSW5qZWN0YWJsZSB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5cclxuQEluamVjdGFibGUoe1xyXG4gIHByb3ZpZGVkSW46ICdyb290J1xyXG59KVxyXG5leHBvcnQgY2xhc3MgUGFnaW5hdGlvblNlcnZpY2Uge1xyXG5cclxuICBzdGFydD0gMDtcclxuXHJcbiAgZW5kID0gNTsgXHJcblxyXG4gIGNvbnN0cnVjdG9yKCkge31cclxuXHJcbiAgY2FsY3VsYXRlUGFnaW5hdGlvbihwYWdlTnVtYmVyOiBudW1iZXIsaXRlbXNQZXJQYWdlOiBudW1iZXIsICBjYWxsYmFjayl7XHJcbiAgICBpZiAocGFnZU51bWJlciA9PT0gMCl7XHJcbiAgICAgIGNhbGxiYWNrKHtzdGFydDowLCBlbmQ6IDV9KTtcclxuICAgIH1cclxuICAgIHRoaXMuc3RhcnQgPSBwYWdlTnVtYmVyICogaXRlbXNQZXJQYWdlIC0gaXRlbXNQZXJQYWdlOyAgICBcclxuICAgIHRoaXMuZW5kID0gcGFnZU51bWJlciAqIGl0ZW1zUGVyUGFnZTsgICAgXHJcbiAgICBjYWxsYmFjayh7c3RhcnQ6IHRoaXMuc3RhcnQgLCBlbmQ6IHRoaXMuZW5kfSk7XHJcbiAgfVxyXG5cclxuICBnZXRDdXJyZW50U3RhcnQoKXtcclxuICAgIHJldHVybiB0aGlzLnN0YXJ0O1xyXG4gIH1cclxuXHJcbiAgZ2V0Q3VycmVudEVuZCgpe1xyXG4gICAgcmV0dXJuIHRoaXMuZW5kO1xyXG4gIH1cclxufVxyXG4iXX0=