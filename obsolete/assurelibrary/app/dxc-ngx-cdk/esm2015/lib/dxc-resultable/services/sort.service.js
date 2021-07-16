/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-resultable/services/sort.service.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Injectable } from '@angular/core';
import * as i0 from "@angular/core";
export class SortService {
    constructor() {
        //Map with all header's state
        this.mapStatesHeaders = new Map();
    }
    /**
     * Get sorted list from given list, header's name and type of order ("asc" or "desc").
     * @param {?} collectionResource
     * @param {?} columnName
     * @param {?} order
     * @return {?}
     */
    getSortedList(collectionResource, columnName, order) {
        return collectionResource.sort(this.compareValues(columnName, order));
    }
    /**
     * Compare values for sorting with given order ("asc" or "desc") and header's name.
     * @private
     * @param {?} key
     * @param {?} order
     * @return {?}
     */
    compareValues(key, order) {
        return (/**
         * @param {?} a
         * @param {?} b
         * @return {?}
         */
        function innerSort(a, b) {
            if (!a.hasOwnProperty(key) || !b.hasOwnProperty(key)) {
                return 0;
            }
            /** @type {?} */
            let varA = (typeof a[key] === 'string') ? a[key].toUpperCase() : a[key];
            /** @type {?} */
            let varB = (typeof b[key] === 'string') ? b[key].toUpperCase() : b[key];
            /** @type {?} */
            let comparison = 0;
            if (varA > varB) {
                comparison = 1;
            }
            else if (varA < varB) {
                comparison = -1;
            }
            return ((order === 'desc') ? (comparison * -1) : comparison);
        });
    }
    /**
     * Set to default state the given header id (like "header-user").
     * @param {?} id
     * @return {?}
     */
    removeOtherSortings(id) {
        /** @type {?} */
        let columnName = id.split("-")[1];
        /** @type {?} */
        let className = id.split("-")[2];
        /** @type {?} */
        let spanIcon = document.getElementById(`iconSort-${columnName}-${className}`);
        spanIcon.innerHTML = this.getDefaultIcon(columnName);
        this.mapStatesHeaders.set(columnName, "default");
        document.getElementById(id).setAttribute("state", "default");
    }
    /**
     * Set default icon to the header.
     * @param {?} el
     * @return {?}
     */
    setDefaultIconSort(el) {
        /** @type {?} */
        let columnName = el.elementRef.nativeElement.id;
        el.elementRef.nativeElement.children[0].innerHTML = this.getDefaultIcon(columnName);
    }
    /**
     * Set asc icon to the header.
     * @param {?} el
     * @return {?}
     */
    setAscIconSort(el) {
        /** @type {?} */
        let columnName = el.elementRef.nativeElement.id;
        el.elementRef.nativeElement.children[0].innerHTML = this.getAscIcon(columnName);
    }
    /**
     * Set desc icon to the header.
     * @param {?} el
     * @return {?}
     */
    setDescIconSort(el) {
        /** @type {?} */
        let columnName = el.elementRef.nativeElement.id;
        el.elementRef.nativeElement.children[0].innerHTML = this.getDescIcon(columnName);
    }
    /**
     * Return default icon for the given header.
     * @param {?} columnName
     * @return {?}
     */
    getDefaultIcon(columnName) {
        return `<svg id="icon_default-${columnName}" xmlns="http://www.w3.org/2000/svg" height="14" viewBox="0 0 24 24" width="24" fill="white"><path d="M0 0h24v24H0z" fill="none"/><path d="M12 5.83L15.17 9l1.41-1.41L12 3 7.41 7.59 8.83 9 12 5.83zm0 12.34L8.83 15l-1.41 1.41L12 21l4.59-4.59L15.17 15 12 18.17z"/></svg>`;
    }
    /**
     * Return asc icon for the given header.
     * @param {?} columnName
     * @return {?}
     */
    getAscIcon(columnName) {
        return `<svg id="icon_asc-${columnName}" xmlns="http://www.w3.org/2000/svg" height="14" viewBox="0 0 24 24" width="24" fill="white"><path d="M0 0h24v24H0V0z" fill="none"/><path d="M4 12l1.41 1.41L11 7.83V20h2V7.83l5.58 5.59L20 12l-8-8-8 8z"/></svg>`;
    }
    /**
     * Return desc icon for the given header.
     * @param {?} columnName
     * @return {?}
     */
    getDescIcon(columnName) {
        return `<svg id="icon_desc-${columnName}" xmlns="http://www.w3.org/2000/svg" height="14" viewBox="0 0 24 24" width="24" fill="white"><path d="M0 0h24v24H0V0z" fill="none"/><path d="M20 12l-1.41-1.41L13 16.17V4h-2v12.17l-5.58-5.59L4 12l8 8 8-8z"/></svg>`;
    }
}
SortService.decorators = [
    { type: Injectable, args: [{
                providedIn: 'root'
            },] }
];
/** @nocollapse */
SortService.ctorParameters = () => [];
/** @nocollapse */ SortService.ngInjectableDef = i0.ɵɵdefineInjectable({ factory: function SortService_Factory() { return new SortService(); }, token: SortService, providedIn: "root" });
if (false) {
    /** @type {?} */
    SortService.prototype.defaultSort;
    /** @type {?} */
    SortService.prototype.ascSort;
    /** @type {?} */
    SortService.prototype.descSort;
    /** @type {?} */
    SortService.prototype.mapStatesHeaders;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoic29ydC5zZXJ2aWNlLmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvZHhjLXJlc3VsdGFibGUvc2VydmljZXMvc29ydC5zZXJ2aWNlLnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7O0FBQUEsT0FBTyxFQUFFLFVBQVUsRUFBRSxNQUFNLGVBQWUsQ0FBQzs7QUFNM0MsTUFBTSxPQUFPLFdBQVc7SUFTdEI7O1FBRkEscUJBQWdCLEdBQUcsSUFBSSxHQUFHLEVBQUUsQ0FBQztJQUViLENBQUM7Ozs7Ozs7O0lBR2pCLGFBQWEsQ0FBQyxrQkFBa0IsRUFBQyxVQUFVLEVBQUUsS0FBSztRQUNoRCxPQUFPLGtCQUFrQixDQUFDLElBQUksQ0FBQyxJQUFJLENBQUMsYUFBYSxDQUFDLFVBQVUsRUFBQyxLQUFLLENBQUMsQ0FBQyxDQUFDO0lBQ3ZFLENBQUM7Ozs7Ozs7O0lBR08sYUFBYSxDQUFDLEdBQUcsRUFBRSxLQUFLO1FBQzlCOzs7OztRQUFPLFNBQVMsU0FBUyxDQUFDLENBQUMsRUFBRSxDQUFDO1lBQzVCLElBQUksQ0FBQyxDQUFDLENBQUMsY0FBYyxDQUFDLEdBQUcsQ0FBQyxJQUFJLENBQUMsQ0FBQyxDQUFDLGNBQWMsQ0FBQyxHQUFHLENBQUMsRUFBRTtnQkFDcEQsT0FBTyxDQUFDLENBQUM7YUFDVjs7Z0JBQ0csSUFBSSxHQUFHLENBQUMsT0FBTyxDQUFDLENBQUMsR0FBRyxDQUFDLEtBQUssUUFBUSxDQUFDLENBQUMsQ0FBQyxDQUFDLENBQUMsQ0FBQyxHQUFHLENBQUMsQ0FBQyxXQUFXLEVBQUUsQ0FBQyxDQUFDLENBQUMsQ0FBQyxDQUFDLEdBQUcsQ0FBQzs7Z0JBQ25FLElBQUksR0FBRyxDQUFDLE9BQU8sQ0FBQyxDQUFDLEdBQUcsQ0FBQyxLQUFLLFFBQVEsQ0FBQyxDQUFDLENBQUMsQ0FBQyxDQUFDLENBQUMsR0FBRyxDQUFDLENBQUMsV0FBVyxFQUFFLENBQUMsQ0FBQyxDQUFDLENBQUMsQ0FBQyxHQUFHLENBQUM7O2dCQUNuRSxVQUFVLEdBQUcsQ0FBQztZQUNsQixJQUFJLElBQUksR0FBRyxJQUFJLEVBQUU7Z0JBQ2YsVUFBVSxHQUFHLENBQUMsQ0FBQzthQUNoQjtpQkFDSSxJQUFJLElBQUksR0FBRyxJQUFJLEVBQUU7Z0JBQ3BCLFVBQVUsR0FBRyxDQUFDLENBQUMsQ0FBQzthQUNqQjtZQUNELE9BQU8sQ0FDTCxDQUFDLEtBQUssS0FBSyxNQUFNLENBQUMsQ0FBQyxDQUFDLENBQUMsQ0FBQyxVQUFVLEdBQUcsQ0FBQyxDQUFDLENBQUMsQ0FBQyxDQUFDLENBQUMsVUFBVSxDQUNwRCxDQUFDO1FBQ0osQ0FBQyxFQUFDO0lBQ0osQ0FBQzs7Ozs7O0lBR0YsbUJBQW1CLENBQUMsRUFBRTs7WUFDZixVQUFVLEdBQUcsRUFBRSxDQUFDLEtBQUssQ0FBQyxHQUFHLENBQUMsQ0FBQyxDQUFDLENBQUM7O1lBQzdCLFNBQVMsR0FBRyxFQUFFLENBQUMsS0FBSyxDQUFDLEdBQUcsQ0FBQyxDQUFDLENBQUMsQ0FBQzs7WUFDNUIsUUFBUSxHQUFHLFFBQVEsQ0FBQyxjQUFjLENBQUMsWUFBWSxVQUFVLElBQUksU0FBUyxFQUFFLENBQUM7UUFDN0UsUUFBUSxDQUFDLFNBQVMsR0FBRyxJQUFJLENBQUMsY0FBYyxDQUFDLFVBQVUsQ0FBQyxDQUFDO1FBQ3JELElBQUksQ0FBQyxnQkFBZ0IsQ0FBQyxHQUFHLENBQUMsVUFBVSxFQUFDLFNBQVMsQ0FBQyxDQUFDO1FBQ2hELFFBQVEsQ0FBQyxjQUFjLENBQUMsRUFBRSxDQUFDLENBQUMsWUFBWSxDQUFDLE9BQU8sRUFBQyxTQUFTLENBQUMsQ0FBQztJQUM5RCxDQUFDOzs7Ozs7SUFHRCxrQkFBa0IsQ0FBQyxFQUFZOztZQUN6QixVQUFVLEdBQUcsRUFBRSxDQUFDLFVBQVUsQ0FBQyxhQUFhLENBQUMsRUFBRTtRQUMvQyxFQUFFLENBQUMsVUFBVSxDQUFDLGFBQWEsQ0FBQyxRQUFRLENBQUMsQ0FBQyxDQUFDLENBQUMsU0FBUyxHQUFHLElBQUksQ0FBQyxjQUFjLENBQUMsVUFBVSxDQUFDLENBQUM7SUFDdEYsQ0FBQzs7Ozs7O0lBR0QsY0FBYyxDQUFDLEVBQVk7O1lBQ3JCLFVBQVUsR0FBRyxFQUFFLENBQUMsVUFBVSxDQUFDLGFBQWEsQ0FBQyxFQUFFO1FBQy9DLEVBQUUsQ0FBQyxVQUFVLENBQUMsYUFBYSxDQUFDLFFBQVEsQ0FBQyxDQUFDLENBQUMsQ0FBQyxTQUFTLEdBQUcsSUFBSSxDQUFDLFVBQVUsQ0FBQyxVQUFVLENBQUMsQ0FBQztJQUNsRixDQUFDOzs7Ozs7SUFFRCxlQUFlLENBQUMsRUFBWTs7WUFDdEIsVUFBVSxHQUFHLEVBQUUsQ0FBQyxVQUFVLENBQUMsYUFBYSxDQUFDLEVBQUU7UUFDL0MsRUFBRSxDQUFDLFVBQVUsQ0FBQyxhQUFhLENBQUMsUUFBUSxDQUFDLENBQUMsQ0FBQyxDQUFDLFNBQVMsR0FBRyxJQUFJLENBQUMsV0FBVyxDQUFDLFVBQVUsQ0FBQyxDQUFDO0lBQ25GLENBQUM7Ozs7OztJQUdELGNBQWMsQ0FBQyxVQUFrQjtRQUMvQixPQUFPLHlCQUF5QixVQUFVLDZRQUE2USxDQUFDO0lBQzFULENBQUM7Ozs7OztJQUdELFVBQVUsQ0FBQyxVQUFrQjtRQUMzQixPQUFPLHFCQUFxQixVQUFVLG1OQUFtTixDQUFDO0lBQzVQLENBQUM7Ozs7OztJQUdELFdBQVcsQ0FBQyxVQUFrQjtRQUM1QixPQUFPLHNCQUFzQixVQUFVLHNOQUFzTixDQUFDO0lBQ2hRLENBQUM7OztZQWhGRixVQUFVLFNBQUM7Z0JBQ1YsVUFBVSxFQUFFLE1BQU07YUFDbkI7Ozs7Ozs7SUFHQyxrQ0FBb0I7O0lBQ3BCLDhCQUFnQjs7SUFDaEIsK0JBQWlCOztJQUdqQix1Q0FBNkIiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBJbmplY3RhYmxlIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IE9yZGVyaW5nIH0gZnJvbSAnLi4vZGlyZWN0aXZlcy9zb3J0aW5nLmRpcmVjdGl2ZSc7XHJcblxyXG5ASW5qZWN0YWJsZSh7XHJcbiAgcHJvdmlkZWRJbjogJ3Jvb3QnXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBTb3J0U2VydmljZSB7XHJcblxyXG4gIGRlZmF1bHRTb3J0OiBzdHJpbmc7XHJcbiAgYXNjU29ydDogc3RyaW5nO1xyXG4gIGRlc2NTb3J0OiBzdHJpbmc7XHJcblxyXG4gIC8vTWFwIHdpdGggYWxsIGhlYWRlcidzIHN0YXRlXHJcbiAgbWFwU3RhdGVzSGVhZGVycyA9IG5ldyBNYXAoKTtcclxuXHJcbiAgY29uc3RydWN0b3IoKSB7IH1cclxuXHJcbiAgLyoqIEdldCBzb3J0ZWQgbGlzdCBmcm9tIGdpdmVuIGxpc3QsIGhlYWRlcidzIG5hbWUgYW5kIHR5cGUgb2Ygb3JkZXIgKFwiYXNjXCIgb3IgXCJkZXNjXCIpLiAqL1xyXG4gIGdldFNvcnRlZExpc3QoY29sbGVjdGlvblJlc291cmNlLGNvbHVtbk5hbWUsIG9yZGVyKXtcclxuICAgIHJldHVybiBjb2xsZWN0aW9uUmVzb3VyY2Uuc29ydCh0aGlzLmNvbXBhcmVWYWx1ZXMoY29sdW1uTmFtZSxvcmRlcikpO1xyXG4gIH1cclxuXHJcbiAgLyoqIENvbXBhcmUgdmFsdWVzIGZvciBzb3J0aW5nIHdpdGggZ2l2ZW4gb3JkZXIgKFwiYXNjXCIgb3IgXCJkZXNjXCIpIGFuZCBoZWFkZXIncyBuYW1lLiAqL1xyXG4gIHByaXZhdGUgY29tcGFyZVZhbHVlcyhrZXksIG9yZGVyKSB7XHJcbiAgICByZXR1cm4gZnVuY3Rpb24gaW5uZXJTb3J0KGEsIGIpIHtcclxuICAgICAgaWYgKCFhLmhhc093blByb3BlcnR5KGtleSkgfHwgIWIuaGFzT3duUHJvcGVydHkoa2V5KSkge1xyXG4gICAgICAgIHJldHVybiAwO1xyXG4gICAgICB9XHJcbiAgICAgIGxldCB2YXJBID0gKHR5cGVvZiBhW2tleV0gPT09ICdzdHJpbmcnKSA/IGFba2V5XS50b1VwcGVyQ2FzZSgpIDogYVtrZXldO1xyXG4gICAgICBsZXQgdmFyQiA9ICh0eXBlb2YgYltrZXldID09PSAnc3RyaW5nJykgPyBiW2tleV0udG9VcHBlckNhc2UoKSA6IGJba2V5XTtcclxuICAgICAgbGV0IGNvbXBhcmlzb24gPSAwO1xyXG4gICAgICBpZiAodmFyQSA+IHZhckIpIHtcclxuICAgICAgICBjb21wYXJpc29uID0gMTtcclxuICAgICAgfSBcclxuICAgICAgZWxzZSBpZiAodmFyQSA8IHZhckIpIHtcclxuICAgICAgICBjb21wYXJpc29uID0gLTE7XHJcbiAgICAgIH1cclxuICAgICAgcmV0dXJuIChcclxuICAgICAgICAob3JkZXIgPT09ICdkZXNjJykgPyAoY29tcGFyaXNvbiAqIC0xKSA6IGNvbXBhcmlzb25cclxuICAgICAgKTtcclxuICAgIH07XHJcbiAgfVxyXG5cclxuICAvKiogU2V0IHRvIGRlZmF1bHQgc3RhdGUgdGhlIGdpdmVuIGhlYWRlciBpZCAobGlrZSBcImhlYWRlci11c2VyXCIpLiAqL1xyXG4gcmVtb3ZlT3RoZXJTb3J0aW5ncyhpZCl7XHJcbiAgICBsZXQgY29sdW1uTmFtZSA9IGlkLnNwbGl0KFwiLVwiKVsxXTtcclxuICAgIGxldCBjbGFzc05hbWUgPSBpZC5zcGxpdChcIi1cIilbMl07XHJcbiAgICBsZXQgc3Bhbkljb24gPSBkb2N1bWVudC5nZXRFbGVtZW50QnlJZChgaWNvblNvcnQtJHtjb2x1bW5OYW1lfS0ke2NsYXNzTmFtZX1gKTtcclxuICAgIHNwYW5JY29uLmlubmVySFRNTCA9IHRoaXMuZ2V0RGVmYXVsdEljb24oY29sdW1uTmFtZSk7XHJcbiAgICB0aGlzLm1hcFN0YXRlc0hlYWRlcnMuc2V0KGNvbHVtbk5hbWUsXCJkZWZhdWx0XCIpO1xyXG4gICAgZG9jdW1lbnQuZ2V0RWxlbWVudEJ5SWQoaWQpLnNldEF0dHJpYnV0ZShcInN0YXRlXCIsXCJkZWZhdWx0XCIpO1xyXG4gIH1cclxuXHJcbiAgLyoqIFNldCBkZWZhdWx0IGljb24gdG8gdGhlIGhlYWRlci4gKi9cclxuICBzZXREZWZhdWx0SWNvblNvcnQoZWw6IE9yZGVyaW5nKXtcclxuICAgIGxldCBjb2x1bW5OYW1lID0gZWwuZWxlbWVudFJlZi5uYXRpdmVFbGVtZW50LmlkO1xyXG4gICAgZWwuZWxlbWVudFJlZi5uYXRpdmVFbGVtZW50LmNoaWxkcmVuWzBdLmlubmVySFRNTCA9IHRoaXMuZ2V0RGVmYXVsdEljb24oY29sdW1uTmFtZSk7XHJcbiAgfVxyXG5cclxuICAvKiogU2V0IGFzYyBpY29uIHRvIHRoZSBoZWFkZXIuICovXHJcbiAgc2V0QXNjSWNvblNvcnQoZWw6IE9yZGVyaW5nKXtcclxuICAgIGxldCBjb2x1bW5OYW1lID0gZWwuZWxlbWVudFJlZi5uYXRpdmVFbGVtZW50LmlkO1xyXG4gICAgZWwuZWxlbWVudFJlZi5uYXRpdmVFbGVtZW50LmNoaWxkcmVuWzBdLmlubmVySFRNTCA9IHRoaXMuZ2V0QXNjSWNvbihjb2x1bW5OYW1lKTtcclxuICB9XHJcbiAgLyoqIFNldCBkZXNjIGljb24gdG8gdGhlIGhlYWRlci4gKi9cclxuICBzZXREZXNjSWNvblNvcnQoZWw6IE9yZGVyaW5nKXtcclxuICAgIGxldCBjb2x1bW5OYW1lID0gZWwuZWxlbWVudFJlZi5uYXRpdmVFbGVtZW50LmlkO1xyXG4gICAgZWwuZWxlbWVudFJlZi5uYXRpdmVFbGVtZW50LmNoaWxkcmVuWzBdLmlubmVySFRNTCA9IHRoaXMuZ2V0RGVzY0ljb24oY29sdW1uTmFtZSk7XHJcbiAgfVxyXG5cclxuICAvKiogUmV0dXJuIGRlZmF1bHQgaWNvbiBmb3IgdGhlIGdpdmVuIGhlYWRlci4gKi9cclxuICBnZXREZWZhdWx0SWNvbihjb2x1bW5OYW1lOiBzdHJpbmcpe1xyXG4gICAgcmV0dXJuIGA8c3ZnIGlkPVwiaWNvbl9kZWZhdWx0LSR7Y29sdW1uTmFtZX1cIiB4bWxucz1cImh0dHA6Ly93d3cudzMub3JnLzIwMDAvc3ZnXCIgaGVpZ2h0PVwiMTRcIiB2aWV3Qm94PVwiMCAwIDI0IDI0XCIgd2lkdGg9XCIyNFwiIGZpbGw9XCJ3aGl0ZVwiPjxwYXRoIGQ9XCJNMCAwaDI0djI0SDB6XCIgZmlsbD1cIm5vbmVcIi8+PHBhdGggZD1cIk0xMiA1LjgzTDE1LjE3IDlsMS40MS0xLjQxTDEyIDMgNy40MSA3LjU5IDguODMgOSAxMiA1Ljgzem0wIDEyLjM0TDguODMgMTVsLTEuNDEgMS40MUwxMiAyMWw0LjU5LTQuNTlMMTUuMTcgMTUgMTIgMTguMTd6XCIvPjwvc3ZnPmA7XHJcbiAgfVxyXG5cclxuICAvKiogUmV0dXJuIGFzYyBpY29uIGZvciB0aGUgZ2l2ZW4gaGVhZGVyLiAqL1xyXG4gIGdldEFzY0ljb24oY29sdW1uTmFtZTogc3RyaW5nKXtcclxuICAgIHJldHVybiBgPHN2ZyBpZD1cImljb25fYXNjLSR7Y29sdW1uTmFtZX1cIiB4bWxucz1cImh0dHA6Ly93d3cudzMub3JnLzIwMDAvc3ZnXCIgaGVpZ2h0PVwiMTRcIiB2aWV3Qm94PVwiMCAwIDI0IDI0XCIgd2lkdGg9XCIyNFwiIGZpbGw9XCJ3aGl0ZVwiPjxwYXRoIGQ9XCJNMCAwaDI0djI0SDBWMHpcIiBmaWxsPVwibm9uZVwiLz48cGF0aCBkPVwiTTQgMTJsMS40MSAxLjQxTDExIDcuODNWMjBoMlY3LjgzbDUuNTggNS41OUwyMCAxMmwtOC04LTggOHpcIi8+PC9zdmc+YDtcclxuICB9XHJcblxyXG4gIC8qKiBSZXR1cm4gZGVzYyBpY29uIGZvciB0aGUgZ2l2ZW4gaGVhZGVyLiAqL1xyXG4gIGdldERlc2NJY29uKGNvbHVtbk5hbWU6IHN0cmluZyl7XHJcbiAgICByZXR1cm4gYDxzdmcgaWQ9XCJpY29uX2Rlc2MtJHtjb2x1bW5OYW1lfVwiIHhtbG5zPVwiaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmdcIiBoZWlnaHQ9XCIxNFwiIHZpZXdCb3g9XCIwIDAgMjQgMjRcIiB3aWR0aD1cIjI0XCIgZmlsbD1cIndoaXRlXCI+PHBhdGggZD1cIk0wIDBoMjR2MjRIMFYwelwiIGZpbGw9XCJub25lXCIvPjxwYXRoIGQ9XCJNMjAgMTJsLTEuNDEtMS40MUwxMyAxNi4xN1Y0aC0ydjEyLjE3bC01LjU4LTUuNTlMNCAxMmw4IDggOC04elwiLz48L3N2Zz5gO1xyXG4gIH1cclxuXHJcbn1cclxuIl19