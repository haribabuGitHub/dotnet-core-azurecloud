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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoicGFnaW5hdGlvbi5zZXJ2aWNlLmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvZHhjLXJlc3VsdGFibGUvc2VydmljZXMvcGFnaW5hdGlvbi5zZXJ2aWNlLnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7O0FBQUEsT0FBTyxFQUFFLFVBQVUsRUFBRSxNQUFNLGVBQWUsQ0FBQzs7QUFLM0MsTUFBTSxPQUFPLGlCQUFpQjtJQU01QjtRQUpBLFVBQUssR0FBRSxDQUFDLENBQUM7UUFFVCxRQUFHLEdBQUcsQ0FBQyxDQUFDO0lBRU8sQ0FBQzs7Ozs7OztJQUVoQixtQkFBbUIsQ0FBQyxVQUFrQixFQUFDLFlBQW9CLEVBQUcsUUFBUTtRQUNwRSxJQUFJLFVBQVUsS0FBSyxDQUFDLEVBQUM7WUFDbkIsUUFBUSxDQUFDLEVBQUMsS0FBSyxFQUFDLENBQUMsRUFBRSxHQUFHLEVBQUUsQ0FBQyxFQUFDLENBQUMsQ0FBQztTQUM3QjtRQUNELElBQUksQ0FBQyxLQUFLLEdBQUcsVUFBVSxHQUFHLFlBQVksR0FBRyxZQUFZLENBQUM7UUFDdEQsSUFBSSxDQUFDLEdBQUcsR0FBRyxVQUFVLEdBQUcsWUFBWSxDQUFDO1FBQ3JDLFFBQVEsQ0FBQyxFQUFDLEtBQUssRUFBRSxJQUFJLENBQUMsS0FBSyxFQUFHLEdBQUcsRUFBRSxJQUFJLENBQUMsR0FBRyxFQUFDLENBQUMsQ0FBQztJQUNoRCxDQUFDOzs7O0lBRUQsZUFBZTtRQUNiLE9BQU8sSUFBSSxDQUFDLEtBQUssQ0FBQztJQUNwQixDQUFDOzs7O0lBRUQsYUFBYTtRQUNYLE9BQU8sSUFBSSxDQUFDLEdBQUcsQ0FBQztJQUNsQixDQUFDOzs7WUExQkYsVUFBVSxTQUFDO2dCQUNWLFVBQVUsRUFBRSxNQUFNO2FBQ25COzs7Ozs7O0lBR0Msa0NBQVM7O0lBRVQsZ0NBQVEiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBJbmplY3RhYmxlIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcblxyXG5ASW5qZWN0YWJsZSh7XHJcbiAgcHJvdmlkZWRJbjogJ3Jvb3QnXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBQYWdpbmF0aW9uU2VydmljZSB7XHJcblxyXG4gIHN0YXJ0PSAwO1xyXG5cclxuICBlbmQgPSA1OyBcclxuXHJcbiAgY29uc3RydWN0b3IoKSB7fVxyXG5cclxuICBjYWxjdWxhdGVQYWdpbmF0aW9uKHBhZ2VOdW1iZXI6IG51bWJlcixpdGVtc1BlclBhZ2U6IG51bWJlciwgIGNhbGxiYWNrKXtcclxuICAgIGlmIChwYWdlTnVtYmVyID09PSAwKXtcclxuICAgICAgY2FsbGJhY2soe3N0YXJ0OjAsIGVuZDogNX0pO1xyXG4gICAgfVxyXG4gICAgdGhpcy5zdGFydCA9IHBhZ2VOdW1iZXIgKiBpdGVtc1BlclBhZ2UgLSBpdGVtc1BlclBhZ2U7ICAgIFxyXG4gICAgdGhpcy5lbmQgPSBwYWdlTnVtYmVyICogaXRlbXNQZXJQYWdlOyAgICBcclxuICAgIGNhbGxiYWNrKHtzdGFydDogdGhpcy5zdGFydCAsIGVuZDogdGhpcy5lbmR9KTtcclxuICB9XHJcblxyXG4gIGdldEN1cnJlbnRTdGFydCgpe1xyXG4gICAgcmV0dXJuIHRoaXMuc3RhcnQ7XHJcbiAgfVxyXG5cclxuICBnZXRDdXJyZW50RW5kKCl7XHJcbiAgICByZXR1cm4gdGhpcy5lbmQ7XHJcbiAgfVxyXG59XHJcbiJdfQ==