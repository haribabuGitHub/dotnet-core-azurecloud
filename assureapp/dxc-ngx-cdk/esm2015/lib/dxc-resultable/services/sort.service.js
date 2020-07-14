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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoic29ydC5zZXJ2aWNlLmpzIiwic291cmNlUm9vdCI6Im5nOi8vQGRpYWFzL2R4Yy1uZ3gtY2RrLyIsInNvdXJjZXMiOlsibGliL2R4Yy1yZXN1bHRhYmxlL3NlcnZpY2VzL3NvcnQuc2VydmljZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxVQUFVLEVBQUUsTUFBTSxlQUFlLENBQUM7O0FBTTNDLE1BQU0sT0FBTyxXQUFXO0lBU3RCOztRQUZBLHFCQUFnQixHQUFHLElBQUksR0FBRyxFQUFFLENBQUM7SUFFYixDQUFDOzs7Ozs7OztJQUdqQixhQUFhLENBQUMsa0JBQWtCLEVBQUMsVUFBVSxFQUFFLEtBQUs7UUFDaEQsT0FBTyxrQkFBa0IsQ0FBQyxJQUFJLENBQUMsSUFBSSxDQUFDLGFBQWEsQ0FBQyxVQUFVLEVBQUMsS0FBSyxDQUFDLENBQUMsQ0FBQztJQUN2RSxDQUFDOzs7Ozs7OztJQUdPLGFBQWEsQ0FBQyxHQUFHLEVBQUUsS0FBSztRQUM5Qjs7Ozs7UUFBTyxTQUFTLFNBQVMsQ0FBQyxDQUFDLEVBQUUsQ0FBQztZQUM1QixJQUFJLENBQUMsQ0FBQyxDQUFDLGNBQWMsQ0FBQyxHQUFHLENBQUMsSUFBSSxDQUFDLENBQUMsQ0FBQyxjQUFjLENBQUMsR0FBRyxDQUFDLEVBQUU7Z0JBQ3BELE9BQU8sQ0FBQyxDQUFDO2FBQ1Y7O2dCQUNHLElBQUksR0FBRyxDQUFDLE9BQU8sQ0FBQyxDQUFDLEdBQUcsQ0FBQyxLQUFLLFFBQVEsQ0FBQyxDQUFDLENBQUMsQ0FBQyxDQUFDLENBQUMsR0FBRyxDQUFDLENBQUMsV0FBVyxFQUFFLENBQUMsQ0FBQyxDQUFDLENBQUMsQ0FBQyxHQUFHLENBQUM7O2dCQUNuRSxJQUFJLEdBQUcsQ0FBQyxPQUFPLENBQUMsQ0FBQyxHQUFHLENBQUMsS0FBSyxRQUFRLENBQUMsQ0FBQyxDQUFDLENBQUMsQ0FBQyxDQUFDLEdBQUcsQ0FBQyxDQUFDLFdBQVcsRUFBRSxDQUFDLENBQUMsQ0FBQyxDQUFDLENBQUMsR0FBRyxDQUFDOztnQkFDbkUsVUFBVSxHQUFHLENBQUM7WUFDbEIsSUFBSSxJQUFJLEdBQUcsSUFBSSxFQUFFO2dCQUNmLFVBQVUsR0FBRyxDQUFDLENBQUM7YUFDaEI7aUJBQ0ksSUFBSSxJQUFJLEdBQUcsSUFBSSxFQUFFO2dCQUNwQixVQUFVLEdBQUcsQ0FBQyxDQUFDLENBQUM7YUFDakI7WUFDRCxPQUFPLENBQ0wsQ0FBQyxLQUFLLEtBQUssTUFBTSxDQUFDLENBQUMsQ0FBQyxDQUFDLENBQUMsVUFBVSxHQUFHLENBQUMsQ0FBQyxDQUFDLENBQUMsQ0FBQyxDQUFDLFVBQVUsQ0FDcEQsQ0FBQztRQUNKLENBQUMsRUFBQztJQUNKLENBQUM7Ozs7OztJQUdGLG1CQUFtQixDQUFDLEVBQUU7O1lBQ2YsVUFBVSxHQUFHLEVBQUUsQ0FBQyxLQUFLLENBQUMsR0FBRyxDQUFDLENBQUMsQ0FBQyxDQUFDOztZQUM3QixTQUFTLEdBQUcsRUFBRSxDQUFDLEtBQUssQ0FBQyxHQUFHLENBQUMsQ0FBQyxDQUFDLENBQUM7O1lBQzVCLFFBQVEsR0FBRyxRQUFRLENBQUMsY0FBYyxDQUFDLFlBQVksVUFBVSxJQUFJLFNBQVMsRUFBRSxDQUFDO1FBQzdFLFFBQVEsQ0FBQyxTQUFTLEdBQUcsSUFBSSxDQUFDLGNBQWMsQ0FBQyxVQUFVLENBQUMsQ0FBQztRQUNyRCxJQUFJLENBQUMsZ0JBQWdCLENBQUMsR0FBRyxDQUFDLFVBQVUsRUFBQyxTQUFTLENBQUMsQ0FBQztRQUNoRCxRQUFRLENBQUMsY0FBYyxDQUFDLEVBQUUsQ0FBQyxDQUFDLFlBQVksQ0FBQyxPQUFPLEVBQUMsU0FBUyxDQUFDLENBQUM7SUFDOUQsQ0FBQzs7Ozs7O0lBR0Qsa0JBQWtCLENBQUMsRUFBWTs7WUFDekIsVUFBVSxHQUFHLEVBQUUsQ0FBQyxVQUFVLENBQUMsYUFBYSxDQUFDLEVBQUU7UUFDL0MsRUFBRSxDQUFDLFVBQVUsQ0FBQyxhQUFhLENBQUMsUUFBUSxDQUFDLENBQUMsQ0FBQyxDQUFDLFNBQVMsR0FBRyxJQUFJLENBQUMsY0FBYyxDQUFDLFVBQVUsQ0FBQyxDQUFDO0lBQ3RGLENBQUM7Ozs7OztJQUdELGNBQWMsQ0FBQyxFQUFZOztZQUNyQixVQUFVLEdBQUcsRUFBRSxDQUFDLFVBQVUsQ0FBQyxhQUFhLENBQUMsRUFBRTtRQUMvQyxFQUFFLENBQUMsVUFBVSxDQUFDLGFBQWEsQ0FBQyxRQUFRLENBQUMsQ0FBQyxDQUFDLENBQUMsU0FBUyxHQUFHLElBQUksQ0FBQyxVQUFVLENBQUMsVUFBVSxDQUFDLENBQUM7SUFDbEYsQ0FBQzs7Ozs7O0lBRUQsZUFBZSxDQUFDLEVBQVk7O1lBQ3RCLFVBQVUsR0FBRyxFQUFFLENBQUMsVUFBVSxDQUFDLGFBQWEsQ0FBQyxFQUFFO1FBQy9DLEVBQUUsQ0FBQyxVQUFVLENBQUMsYUFBYSxDQUFDLFFBQVEsQ0FBQyxDQUFDLENBQUMsQ0FBQyxTQUFTLEdBQUcsSUFBSSxDQUFDLFdBQVcsQ0FBQyxVQUFVLENBQUMsQ0FBQztJQUNuRixDQUFDOzs7Ozs7SUFHRCxjQUFjLENBQUMsVUFBa0I7UUFDL0IsT0FBTyx5QkFBeUIsVUFBVSw2UUFBNlEsQ0FBQztJQUMxVCxDQUFDOzs7Ozs7SUFHRCxVQUFVLENBQUMsVUFBa0I7UUFDM0IsT0FBTyxxQkFBcUIsVUFBVSxtTkFBbU4sQ0FBQztJQUM1UCxDQUFDOzs7Ozs7SUFHRCxXQUFXLENBQUMsVUFBa0I7UUFDNUIsT0FBTyxzQkFBc0IsVUFBVSxzTkFBc04sQ0FBQztJQUNoUSxDQUFDOzs7WUFoRkYsVUFBVSxTQUFDO2dCQUNWLFVBQVUsRUFBRSxNQUFNO2FBQ25COzs7Ozs7O0lBR0Msa0NBQW9COztJQUNwQiw4QkFBZ0I7O0lBQ2hCLCtCQUFpQjs7SUFHakIsdUNBQTZCIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgSW5qZWN0YWJsZSB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBPcmRlcmluZyB9IGZyb20gJy4uL2RpcmVjdGl2ZXMvc29ydGluZy5kaXJlY3RpdmUnO1xyXG5cclxuQEluamVjdGFibGUoe1xyXG4gIHByb3ZpZGVkSW46ICdyb290J1xyXG59KVxyXG5leHBvcnQgY2xhc3MgU29ydFNlcnZpY2Uge1xyXG5cclxuICBkZWZhdWx0U29ydDogc3RyaW5nO1xyXG4gIGFzY1NvcnQ6IHN0cmluZztcclxuICBkZXNjU29ydDogc3RyaW5nO1xyXG5cclxuICAvL01hcCB3aXRoIGFsbCBoZWFkZXIncyBzdGF0ZVxyXG4gIG1hcFN0YXRlc0hlYWRlcnMgPSBuZXcgTWFwKCk7XHJcblxyXG4gIGNvbnN0cnVjdG9yKCkgeyB9XHJcblxyXG4gIC8qKiBHZXQgc29ydGVkIGxpc3QgZnJvbSBnaXZlbiBsaXN0LCBoZWFkZXIncyBuYW1lIGFuZCB0eXBlIG9mIG9yZGVyIChcImFzY1wiIG9yIFwiZGVzY1wiKS4gKi9cclxuICBnZXRTb3J0ZWRMaXN0KGNvbGxlY3Rpb25SZXNvdXJjZSxjb2x1bW5OYW1lLCBvcmRlcil7XHJcbiAgICByZXR1cm4gY29sbGVjdGlvblJlc291cmNlLnNvcnQodGhpcy5jb21wYXJlVmFsdWVzKGNvbHVtbk5hbWUsb3JkZXIpKTtcclxuICB9XHJcblxyXG4gIC8qKiBDb21wYXJlIHZhbHVlcyBmb3Igc29ydGluZyB3aXRoIGdpdmVuIG9yZGVyIChcImFzY1wiIG9yIFwiZGVzY1wiKSBhbmQgaGVhZGVyJ3MgbmFtZS4gKi9cclxuICBwcml2YXRlIGNvbXBhcmVWYWx1ZXMoa2V5LCBvcmRlcikge1xyXG4gICAgcmV0dXJuIGZ1bmN0aW9uIGlubmVyU29ydChhLCBiKSB7XHJcbiAgICAgIGlmICghYS5oYXNPd25Qcm9wZXJ0eShrZXkpIHx8ICFiLmhhc093blByb3BlcnR5KGtleSkpIHtcclxuICAgICAgICByZXR1cm4gMDtcclxuICAgICAgfVxyXG4gICAgICBsZXQgdmFyQSA9ICh0eXBlb2YgYVtrZXldID09PSAnc3RyaW5nJykgPyBhW2tleV0udG9VcHBlckNhc2UoKSA6IGFba2V5XTtcclxuICAgICAgbGV0IHZhckIgPSAodHlwZW9mIGJba2V5XSA9PT0gJ3N0cmluZycpID8gYltrZXldLnRvVXBwZXJDYXNlKCkgOiBiW2tleV07XHJcbiAgICAgIGxldCBjb21wYXJpc29uID0gMDtcclxuICAgICAgaWYgKHZhckEgPiB2YXJCKSB7XHJcbiAgICAgICAgY29tcGFyaXNvbiA9IDE7XHJcbiAgICAgIH0gXHJcbiAgICAgIGVsc2UgaWYgKHZhckEgPCB2YXJCKSB7XHJcbiAgICAgICAgY29tcGFyaXNvbiA9IC0xO1xyXG4gICAgICB9XHJcbiAgICAgIHJldHVybiAoXHJcbiAgICAgICAgKG9yZGVyID09PSAnZGVzYycpID8gKGNvbXBhcmlzb24gKiAtMSkgOiBjb21wYXJpc29uXHJcbiAgICAgICk7XHJcbiAgICB9O1xyXG4gIH1cclxuXHJcbiAgLyoqIFNldCB0byBkZWZhdWx0IHN0YXRlIHRoZSBnaXZlbiBoZWFkZXIgaWQgKGxpa2UgXCJoZWFkZXItdXNlclwiKS4gKi9cclxuIHJlbW92ZU90aGVyU29ydGluZ3MoaWQpe1xyXG4gICAgbGV0IGNvbHVtbk5hbWUgPSBpZC5zcGxpdChcIi1cIilbMV07XHJcbiAgICBsZXQgY2xhc3NOYW1lID0gaWQuc3BsaXQoXCItXCIpWzJdO1xyXG4gICAgbGV0IHNwYW5JY29uID0gZG9jdW1lbnQuZ2V0RWxlbWVudEJ5SWQoYGljb25Tb3J0LSR7Y29sdW1uTmFtZX0tJHtjbGFzc05hbWV9YCk7XHJcbiAgICBzcGFuSWNvbi5pbm5lckhUTUwgPSB0aGlzLmdldERlZmF1bHRJY29uKGNvbHVtbk5hbWUpO1xyXG4gICAgdGhpcy5tYXBTdGF0ZXNIZWFkZXJzLnNldChjb2x1bW5OYW1lLFwiZGVmYXVsdFwiKTtcclxuICAgIGRvY3VtZW50LmdldEVsZW1lbnRCeUlkKGlkKS5zZXRBdHRyaWJ1dGUoXCJzdGF0ZVwiLFwiZGVmYXVsdFwiKTtcclxuICB9XHJcblxyXG4gIC8qKiBTZXQgZGVmYXVsdCBpY29uIHRvIHRoZSBoZWFkZXIuICovXHJcbiAgc2V0RGVmYXVsdEljb25Tb3J0KGVsOiBPcmRlcmluZyl7XHJcbiAgICBsZXQgY29sdW1uTmFtZSA9IGVsLmVsZW1lbnRSZWYubmF0aXZlRWxlbWVudC5pZDtcclxuICAgIGVsLmVsZW1lbnRSZWYubmF0aXZlRWxlbWVudC5jaGlsZHJlblswXS5pbm5lckhUTUwgPSB0aGlzLmdldERlZmF1bHRJY29uKGNvbHVtbk5hbWUpO1xyXG4gIH1cclxuXHJcbiAgLyoqIFNldCBhc2MgaWNvbiB0byB0aGUgaGVhZGVyLiAqL1xyXG4gIHNldEFzY0ljb25Tb3J0KGVsOiBPcmRlcmluZyl7XHJcbiAgICBsZXQgY29sdW1uTmFtZSA9IGVsLmVsZW1lbnRSZWYubmF0aXZlRWxlbWVudC5pZDtcclxuICAgIGVsLmVsZW1lbnRSZWYubmF0aXZlRWxlbWVudC5jaGlsZHJlblswXS5pbm5lckhUTUwgPSB0aGlzLmdldEFzY0ljb24oY29sdW1uTmFtZSk7XHJcbiAgfVxyXG4gIC8qKiBTZXQgZGVzYyBpY29uIHRvIHRoZSBoZWFkZXIuICovXHJcbiAgc2V0RGVzY0ljb25Tb3J0KGVsOiBPcmRlcmluZyl7XHJcbiAgICBsZXQgY29sdW1uTmFtZSA9IGVsLmVsZW1lbnRSZWYubmF0aXZlRWxlbWVudC5pZDtcclxuICAgIGVsLmVsZW1lbnRSZWYubmF0aXZlRWxlbWVudC5jaGlsZHJlblswXS5pbm5lckhUTUwgPSB0aGlzLmdldERlc2NJY29uKGNvbHVtbk5hbWUpO1xyXG4gIH1cclxuXHJcbiAgLyoqIFJldHVybiBkZWZhdWx0IGljb24gZm9yIHRoZSBnaXZlbiBoZWFkZXIuICovXHJcbiAgZ2V0RGVmYXVsdEljb24oY29sdW1uTmFtZTogc3RyaW5nKXtcclxuICAgIHJldHVybiBgPHN2ZyBpZD1cImljb25fZGVmYXVsdC0ke2NvbHVtbk5hbWV9XCIgeG1sbnM9XCJodHRwOi8vd3d3LnczLm9yZy8yMDAwL3N2Z1wiIGhlaWdodD1cIjE0XCIgdmlld0JveD1cIjAgMCAyNCAyNFwiIHdpZHRoPVwiMjRcIiBmaWxsPVwid2hpdGVcIj48cGF0aCBkPVwiTTAgMGgyNHYyNEgwelwiIGZpbGw9XCJub25lXCIvPjxwYXRoIGQ9XCJNMTIgNS44M0wxNS4xNyA5bDEuNDEtMS40MUwxMiAzIDcuNDEgNy41OSA4LjgzIDkgMTIgNS44M3ptMCAxMi4zNEw4LjgzIDE1bC0xLjQxIDEuNDFMMTIgMjFsNC41OS00LjU5TDE1LjE3IDE1IDEyIDE4LjE3elwiLz48L3N2Zz5gO1xyXG4gIH1cclxuXHJcbiAgLyoqIFJldHVybiBhc2MgaWNvbiBmb3IgdGhlIGdpdmVuIGhlYWRlci4gKi9cclxuICBnZXRBc2NJY29uKGNvbHVtbk5hbWU6IHN0cmluZyl7XHJcbiAgICByZXR1cm4gYDxzdmcgaWQ9XCJpY29uX2FzYy0ke2NvbHVtbk5hbWV9XCIgeG1sbnM9XCJodHRwOi8vd3d3LnczLm9yZy8yMDAwL3N2Z1wiIGhlaWdodD1cIjE0XCIgdmlld0JveD1cIjAgMCAyNCAyNFwiIHdpZHRoPVwiMjRcIiBmaWxsPVwid2hpdGVcIj48cGF0aCBkPVwiTTAgMGgyNHYyNEgwVjB6XCIgZmlsbD1cIm5vbmVcIi8+PHBhdGggZD1cIk00IDEybDEuNDEgMS40MUwxMSA3LjgzVjIwaDJWNy44M2w1LjU4IDUuNTlMMjAgMTJsLTgtOC04IDh6XCIvPjwvc3ZnPmA7XHJcbiAgfVxyXG5cclxuICAvKiogUmV0dXJuIGRlc2MgaWNvbiBmb3IgdGhlIGdpdmVuIGhlYWRlci4gKi9cclxuICBnZXREZXNjSWNvbihjb2x1bW5OYW1lOiBzdHJpbmcpe1xyXG4gICAgcmV0dXJuIGA8c3ZnIGlkPVwiaWNvbl9kZXNjLSR7Y29sdW1uTmFtZX1cIiB4bWxucz1cImh0dHA6Ly93d3cudzMub3JnLzIwMDAvc3ZnXCIgaGVpZ2h0PVwiMTRcIiB2aWV3Qm94PVwiMCAwIDI0IDI0XCIgd2lkdGg9XCIyNFwiIGZpbGw9XCJ3aGl0ZVwiPjxwYXRoIGQ9XCJNMCAwaDI0djI0SDBWMHpcIiBmaWxsPVwibm9uZVwiLz48cGF0aCBkPVwiTTIwIDEybC0xLjQxLTEuNDFMMTMgMTYuMTdWNGgtMnYxMi4xN2wtNS41OC01LjU5TDQgMTJsOCA4IDgtOHpcIi8+PC9zdmc+YDtcclxuICB9XHJcblxyXG59XHJcbiJdfQ==