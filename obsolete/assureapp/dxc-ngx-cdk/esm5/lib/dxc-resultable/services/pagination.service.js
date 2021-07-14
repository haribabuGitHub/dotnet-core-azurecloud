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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoicGFnaW5hdGlvbi5zZXJ2aWNlLmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvZHhjLXJlc3VsdGFibGUvc2VydmljZXMvcGFnaW5hdGlvbi5zZXJ2aWNlLnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7O0FBQUEsT0FBTyxFQUFFLFVBQVUsRUFBRSxNQUFNLGVBQWUsQ0FBQzs7QUFFM0M7SUFTRTtRQUpBLFVBQUssR0FBRSxDQUFDLENBQUM7UUFFVCxRQUFHLEdBQUcsQ0FBQyxDQUFDO0lBRU8sQ0FBQzs7Ozs7OztJQUVoQiwrQ0FBbUI7Ozs7OztJQUFuQixVQUFvQixVQUFrQixFQUFDLFlBQW9CLEVBQUcsUUFBUTtRQUNwRSxJQUFJLFVBQVUsS0FBSyxDQUFDLEVBQUM7WUFDbkIsUUFBUSxDQUFDLEVBQUMsS0FBSyxFQUFDLENBQUMsRUFBRSxHQUFHLEVBQUUsQ0FBQyxFQUFDLENBQUMsQ0FBQztTQUM3QjtRQUNELElBQUksQ0FBQyxLQUFLLEdBQUcsVUFBVSxHQUFHLFlBQVksR0FBRyxZQUFZLENBQUM7UUFDdEQsSUFBSSxDQUFDLEdBQUcsR0FBRyxVQUFVLEdBQUcsWUFBWSxDQUFDO1FBQ3JDLFFBQVEsQ0FBQyxFQUFDLEtBQUssRUFBRSxJQUFJLENBQUMsS0FBSyxFQUFHLEdBQUcsRUFBRSxJQUFJLENBQUMsR0FBRyxFQUFDLENBQUMsQ0FBQztJQUNoRCxDQUFDOzs7O0lBRUQsMkNBQWU7OztJQUFmO1FBQ0UsT0FBTyxJQUFJLENBQUMsS0FBSyxDQUFDO0lBQ3BCLENBQUM7Ozs7SUFFRCx5Q0FBYTs7O0lBQWI7UUFDRSxPQUFPLElBQUksQ0FBQyxHQUFHLENBQUM7SUFDbEIsQ0FBQzs7Z0JBMUJGLFVBQVUsU0FBQztvQkFDVixVQUFVLEVBQUUsTUFBTTtpQkFDbkI7Ozs7OzRCQUpEO0NBNkJDLEFBM0JELElBMkJDO1NBeEJZLGlCQUFpQjs7O0lBRTVCLGtDQUFTOztJQUVULGdDQUFRIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgSW5qZWN0YWJsZSB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5cclxuQEluamVjdGFibGUoe1xyXG4gIHByb3ZpZGVkSW46ICdyb290J1xyXG59KVxyXG5leHBvcnQgY2xhc3MgUGFnaW5hdGlvblNlcnZpY2Uge1xyXG5cclxuICBzdGFydD0gMDtcclxuXHJcbiAgZW5kID0gNTsgXHJcblxyXG4gIGNvbnN0cnVjdG9yKCkge31cclxuXHJcbiAgY2FsY3VsYXRlUGFnaW5hdGlvbihwYWdlTnVtYmVyOiBudW1iZXIsaXRlbXNQZXJQYWdlOiBudW1iZXIsICBjYWxsYmFjayl7XHJcbiAgICBpZiAocGFnZU51bWJlciA9PT0gMCl7XHJcbiAgICAgIGNhbGxiYWNrKHtzdGFydDowLCBlbmQ6IDV9KTtcclxuICAgIH1cclxuICAgIHRoaXMuc3RhcnQgPSBwYWdlTnVtYmVyICogaXRlbXNQZXJQYWdlIC0gaXRlbXNQZXJQYWdlOyAgICBcclxuICAgIHRoaXMuZW5kID0gcGFnZU51bWJlciAqIGl0ZW1zUGVyUGFnZTsgICAgXHJcbiAgICBjYWxsYmFjayh7c3RhcnQ6IHRoaXMuc3RhcnQgLCBlbmQ6IHRoaXMuZW5kfSk7XHJcbiAgfVxyXG5cclxuICBnZXRDdXJyZW50U3RhcnQoKXtcclxuICAgIHJldHVybiB0aGlzLnN0YXJ0O1xyXG4gIH1cclxuXHJcbiAgZ2V0Q3VycmVudEVuZCgpe1xyXG4gICAgcmV0dXJuIHRoaXMuZW5kO1xyXG4gIH1cclxufVxyXG4iXX0=