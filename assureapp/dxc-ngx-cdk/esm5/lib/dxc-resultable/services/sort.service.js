/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-resultable/services/sort.service.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Injectable } from '@angular/core';
import * as i0 from "@angular/core";
var SortService = /** @class */ (function () {
    function SortService() {
        //Map with all header's state
        this.mapStatesHeaders = new Map();
    }
    /** Get sorted list from given list, header's name and type of order ("asc" or "desc"). */
    /**
     * Get sorted list from given list, header's name and type of order ("asc" or "desc").
     * @param {?} collectionResource
     * @param {?} columnName
     * @param {?} order
     * @return {?}
     */
    SortService.prototype.getSortedList = /**
     * Get sorted list from given list, header's name and type of order ("asc" or "desc").
     * @param {?} collectionResource
     * @param {?} columnName
     * @param {?} order
     * @return {?}
     */
    function (collectionResource, columnName, order) {
        return collectionResource.sort(this.compareValues(columnName, order));
    };
    /** Compare values for sorting with given order ("asc" or "desc") and header's name. */
    /**
     * Compare values for sorting with given order ("asc" or "desc") and header's name.
     * @private
     * @param {?} key
     * @param {?} order
     * @return {?}
     */
    SortService.prototype.compareValues = /**
     * Compare values for sorting with given order ("asc" or "desc") and header's name.
     * @private
     * @param {?} key
     * @param {?} order
     * @return {?}
     */
    function (key, order) {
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
            var varA = (typeof a[key] === 'string') ? a[key].toUpperCase() : a[key];
            /** @type {?} */
            var varB = (typeof b[key] === 'string') ? b[key].toUpperCase() : b[key];
            /** @type {?} */
            var comparison = 0;
            if (varA > varB) {
                comparison = 1;
            }
            else if (varA < varB) {
                comparison = -1;
            }
            return ((order === 'desc') ? (comparison * -1) : comparison);
        });
    };
    /** Set to default state the given header id (like "header-user"). */
    /**
     * Set to default state the given header id (like "header-user").
     * @param {?} id
     * @return {?}
     */
    SortService.prototype.removeOtherSortings = /**
     * Set to default state the given header id (like "header-user").
     * @param {?} id
     * @return {?}
     */
    function (id) {
        /** @type {?} */
        var columnName = id.split("-")[1];
        /** @type {?} */
        var className = id.split("-")[2];
        /** @type {?} */
        var spanIcon = document.getElementById("iconSort-" + columnName + "-" + className);
        spanIcon.innerHTML = this.getDefaultIcon(columnName);
        this.mapStatesHeaders.set(columnName, "default");
        document.getElementById(id).setAttribute("state", "default");
    };
    /** Set default icon to the header. */
    /**
     * Set default icon to the header.
     * @param {?} el
     * @return {?}
     */
    SortService.prototype.setDefaultIconSort = /**
     * Set default icon to the header.
     * @param {?} el
     * @return {?}
     */
    function (el) {
        /** @type {?} */
        var columnName = el.elementRef.nativeElement.id;
        el.elementRef.nativeElement.children[0].innerHTML = this.getDefaultIcon(columnName);
    };
    /** Set asc icon to the header. */
    /**
     * Set asc icon to the header.
     * @param {?} el
     * @return {?}
     */
    SortService.prototype.setAscIconSort = /**
     * Set asc icon to the header.
     * @param {?} el
     * @return {?}
     */
    function (el) {
        /** @type {?} */
        var columnName = el.elementRef.nativeElement.id;
        el.elementRef.nativeElement.children[0].innerHTML = this.getAscIcon(columnName);
    };
    /** Set desc icon to the header. */
    /**
     * Set desc icon to the header.
     * @param {?} el
     * @return {?}
     */
    SortService.prototype.setDescIconSort = /**
     * Set desc icon to the header.
     * @param {?} el
     * @return {?}
     */
    function (el) {
        /** @type {?} */
        var columnName = el.elementRef.nativeElement.id;
        el.elementRef.nativeElement.children[0].innerHTML = this.getDescIcon(columnName);
    };
    /** Return default icon for the given header. */
    /**
     * Return default icon for the given header.
     * @param {?} columnName
     * @return {?}
     */
    SortService.prototype.getDefaultIcon = /**
     * Return default icon for the given header.
     * @param {?} columnName
     * @return {?}
     */
    function (columnName) {
        return "<svg id=\"icon_default-" + columnName + "\" xmlns=\"http://www.w3.org/2000/svg\" height=\"14\" viewBox=\"0 0 24 24\" width=\"24\" fill=\"white\"><path d=\"M0 0h24v24H0z\" fill=\"none\"/><path d=\"M12 5.83L15.17 9l1.41-1.41L12 3 7.41 7.59 8.83 9 12 5.83zm0 12.34L8.83 15l-1.41 1.41L12 21l4.59-4.59L15.17 15 12 18.17z\"/></svg>";
    };
    /** Return asc icon for the given header. */
    /**
     * Return asc icon for the given header.
     * @param {?} columnName
     * @return {?}
     */
    SortService.prototype.getAscIcon = /**
     * Return asc icon for the given header.
     * @param {?} columnName
     * @return {?}
     */
    function (columnName) {
        return "<svg id=\"icon_asc-" + columnName + "\" xmlns=\"http://www.w3.org/2000/svg\" height=\"14\" viewBox=\"0 0 24 24\" width=\"24\" fill=\"white\"><path d=\"M0 0h24v24H0V0z\" fill=\"none\"/><path d=\"M4 12l1.41 1.41L11 7.83V20h2V7.83l5.58 5.59L20 12l-8-8-8 8z\"/></svg>";
    };
    /** Return desc icon for the given header. */
    /**
     * Return desc icon for the given header.
     * @param {?} columnName
     * @return {?}
     */
    SortService.prototype.getDescIcon = /**
     * Return desc icon for the given header.
     * @param {?} columnName
     * @return {?}
     */
    function (columnName) {
        return "<svg id=\"icon_desc-" + columnName + "\" xmlns=\"http://www.w3.org/2000/svg\" height=\"14\" viewBox=\"0 0 24 24\" width=\"24\" fill=\"white\"><path d=\"M0 0h24v24H0V0z\" fill=\"none\"/><path d=\"M20 12l-1.41-1.41L13 16.17V4h-2v12.17l-5.58-5.59L4 12l8 8 8-8z\"/></svg>";
    };
    SortService.decorators = [
        { type: Injectable, args: [{
                    providedIn: 'root'
                },] }
    ];
    /** @nocollapse */
    SortService.ctorParameters = function () { return []; };
    /** @nocollapse */ SortService.ngInjectableDef = i0.ɵɵdefineInjectable({ factory: function SortService_Factory() { return new SortService(); }, token: SortService, providedIn: "root" });
    return SortService;
}());
export { SortService };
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoic29ydC5zZXJ2aWNlLmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvZHhjLXJlc3VsdGFibGUvc2VydmljZXMvc29ydC5zZXJ2aWNlLnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7O0FBQUEsT0FBTyxFQUFFLFVBQVUsRUFBRSxNQUFNLGVBQWUsQ0FBQzs7QUFHM0M7SUFZRTs7UUFGQSxxQkFBZ0IsR0FBRyxJQUFJLEdBQUcsRUFBRSxDQUFDO0lBRWIsQ0FBQztJQUVqQiwwRkFBMEY7Ozs7Ozs7O0lBQzFGLG1DQUFhOzs7Ozs7O0lBQWIsVUFBYyxrQkFBa0IsRUFBQyxVQUFVLEVBQUUsS0FBSztRQUNoRCxPQUFPLGtCQUFrQixDQUFDLElBQUksQ0FBQyxJQUFJLENBQUMsYUFBYSxDQUFDLFVBQVUsRUFBQyxLQUFLLENBQUMsQ0FBQyxDQUFDO0lBQ3ZFLENBQUM7SUFFRCx1RkFBdUY7Ozs7Ozs7O0lBQy9FLG1DQUFhOzs7Ozs7O0lBQXJCLFVBQXNCLEdBQUcsRUFBRSxLQUFLO1FBQzlCOzs7OztRQUFPLFNBQVMsU0FBUyxDQUFDLENBQUMsRUFBRSxDQUFDO1lBQzVCLElBQUksQ0FBQyxDQUFDLENBQUMsY0FBYyxDQUFDLEdBQUcsQ0FBQyxJQUFJLENBQUMsQ0FBQyxDQUFDLGNBQWMsQ0FBQyxHQUFHLENBQUMsRUFBRTtnQkFDcEQsT0FBTyxDQUFDLENBQUM7YUFDVjs7Z0JBQ0csSUFBSSxHQUFHLENBQUMsT0FBTyxDQUFDLENBQUMsR0FBRyxDQUFDLEtBQUssUUFBUSxDQUFDLENBQUMsQ0FBQyxDQUFDLENBQUMsQ0FBQyxHQUFHLENBQUMsQ0FBQyxXQUFXLEVBQUUsQ0FBQyxDQUFDLENBQUMsQ0FBQyxDQUFDLEdBQUcsQ0FBQzs7Z0JBQ25FLElBQUksR0FBRyxDQUFDLE9BQU8sQ0FBQyxDQUFDLEdBQUcsQ0FBQyxLQUFLLFFBQVEsQ0FBQyxDQUFDLENBQUMsQ0FBQyxDQUFDLENBQUMsR0FBRyxDQUFDLENBQUMsV0FBVyxFQUFFLENBQUMsQ0FBQyxDQUFDLENBQUMsQ0FBQyxHQUFHLENBQUM7O2dCQUNuRSxVQUFVLEdBQUcsQ0FBQztZQUNsQixJQUFJLElBQUksR0FBRyxJQUFJLEVBQUU7Z0JBQ2YsVUFBVSxHQUFHLENBQUMsQ0FBQzthQUNoQjtpQkFDSSxJQUFJLElBQUksR0FBRyxJQUFJLEVBQUU7Z0JBQ3BCLFVBQVUsR0FBRyxDQUFDLENBQUMsQ0FBQzthQUNqQjtZQUNELE9BQU8sQ0FDTCxDQUFDLEtBQUssS0FBSyxNQUFNLENBQUMsQ0FBQyxDQUFDLENBQUMsQ0FBQyxVQUFVLEdBQUcsQ0FBQyxDQUFDLENBQUMsQ0FBQyxDQUFDLENBQUMsVUFBVSxDQUNwRCxDQUFDO1FBQ0osQ0FBQyxFQUFDO0lBQ0osQ0FBQztJQUVELHFFQUFxRTs7Ozs7O0lBQ3RFLHlDQUFtQjs7Ozs7SUFBbkIsVUFBb0IsRUFBRTs7WUFDZixVQUFVLEdBQUcsRUFBRSxDQUFDLEtBQUssQ0FBQyxHQUFHLENBQUMsQ0FBQyxDQUFDLENBQUM7O1lBQzdCLFNBQVMsR0FBRyxFQUFFLENBQUMsS0FBSyxDQUFDLEdBQUcsQ0FBQyxDQUFDLENBQUMsQ0FBQzs7WUFDNUIsUUFBUSxHQUFHLFFBQVEsQ0FBQyxjQUFjLENBQUMsY0FBWSxVQUFVLFNBQUksU0FBVyxDQUFDO1FBQzdFLFFBQVEsQ0FBQyxTQUFTLEdBQUcsSUFBSSxDQUFDLGNBQWMsQ0FBQyxVQUFVLENBQUMsQ0FBQztRQUNyRCxJQUFJLENBQUMsZ0JBQWdCLENBQUMsR0FBRyxDQUFDLFVBQVUsRUFBQyxTQUFTLENBQUMsQ0FBQztRQUNoRCxRQUFRLENBQUMsY0FBYyxDQUFDLEVBQUUsQ0FBQyxDQUFDLFlBQVksQ0FBQyxPQUFPLEVBQUMsU0FBUyxDQUFDLENBQUM7SUFDOUQsQ0FBQztJQUVELHNDQUFzQzs7Ozs7O0lBQ3RDLHdDQUFrQjs7Ozs7SUFBbEIsVUFBbUIsRUFBWTs7WUFDekIsVUFBVSxHQUFHLEVBQUUsQ0FBQyxVQUFVLENBQUMsYUFBYSxDQUFDLEVBQUU7UUFDL0MsRUFBRSxDQUFDLFVBQVUsQ0FBQyxhQUFhLENBQUMsUUFBUSxDQUFDLENBQUMsQ0FBQyxDQUFDLFNBQVMsR0FBRyxJQUFJLENBQUMsY0FBYyxDQUFDLFVBQVUsQ0FBQyxDQUFDO0lBQ3RGLENBQUM7SUFFRCxrQ0FBa0M7Ozs7OztJQUNsQyxvQ0FBYzs7Ozs7SUFBZCxVQUFlLEVBQVk7O1lBQ3JCLFVBQVUsR0FBRyxFQUFFLENBQUMsVUFBVSxDQUFDLGFBQWEsQ0FBQyxFQUFFO1FBQy9DLEVBQUUsQ0FBQyxVQUFVLENBQUMsYUFBYSxDQUFDLFFBQVEsQ0FBQyxDQUFDLENBQUMsQ0FBQyxTQUFTLEdBQUcsSUFBSSxDQUFDLFVBQVUsQ0FBQyxVQUFVLENBQUMsQ0FBQztJQUNsRixDQUFDO0lBQ0QsbUNBQW1DOzs7Ozs7SUFDbkMscUNBQWU7Ozs7O0lBQWYsVUFBZ0IsRUFBWTs7WUFDdEIsVUFBVSxHQUFHLEVBQUUsQ0FBQyxVQUFVLENBQUMsYUFBYSxDQUFDLEVBQUU7UUFDL0MsRUFBRSxDQUFDLFVBQVUsQ0FBQyxhQUFhLENBQUMsUUFBUSxDQUFDLENBQUMsQ0FBQyxDQUFDLFNBQVMsR0FBRyxJQUFJLENBQUMsV0FBVyxDQUFDLFVBQVUsQ0FBQyxDQUFDO0lBQ25GLENBQUM7SUFFRCxnREFBZ0Q7Ozs7OztJQUNoRCxvQ0FBYzs7Ozs7SUFBZCxVQUFlLFVBQWtCO1FBQy9CLE9BQU8sNEJBQXlCLFVBQVUsaVNBQTZRLENBQUM7SUFDMVQsQ0FBQztJQUVELDRDQUE0Qzs7Ozs7O0lBQzVDLGdDQUFVOzs7OztJQUFWLFVBQVcsVUFBa0I7UUFDM0IsT0FBTyx3QkFBcUIsVUFBVSx1T0FBbU4sQ0FBQztJQUM1UCxDQUFDO0lBRUQsNkNBQTZDOzs7Ozs7SUFDN0MsaUNBQVc7Ozs7O0lBQVgsVUFBWSxVQUFrQjtRQUM1QixPQUFPLHlCQUFzQixVQUFVLDBPQUFzTixDQUFDO0lBQ2hRLENBQUM7O2dCQWhGRixVQUFVLFNBQUM7b0JBQ1YsVUFBVSxFQUFFLE1BQU07aUJBQ25COzs7OztzQkFMRDtDQXFGQyxBQWxGRCxJQWtGQztTQS9FWSxXQUFXOzs7SUFFdEIsa0NBQW9COztJQUNwQiw4QkFBZ0I7O0lBQ2hCLCtCQUFpQjs7SUFHakIsdUNBQTZCIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgSW5qZWN0YWJsZSB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBPcmRlcmluZyB9IGZyb20gJy4uL2RpcmVjdGl2ZXMvc29ydGluZy5kaXJlY3RpdmUnO1xyXG5cclxuQEluamVjdGFibGUoe1xyXG4gIHByb3ZpZGVkSW46ICdyb290J1xyXG59KVxyXG5leHBvcnQgY2xhc3MgU29ydFNlcnZpY2Uge1xyXG5cclxuICBkZWZhdWx0U29ydDogc3RyaW5nO1xyXG4gIGFzY1NvcnQ6IHN0cmluZztcclxuICBkZXNjU29ydDogc3RyaW5nO1xyXG5cclxuICAvL01hcCB3aXRoIGFsbCBoZWFkZXIncyBzdGF0ZVxyXG4gIG1hcFN0YXRlc0hlYWRlcnMgPSBuZXcgTWFwKCk7XHJcblxyXG4gIGNvbnN0cnVjdG9yKCkgeyB9XHJcblxyXG4gIC8qKiBHZXQgc29ydGVkIGxpc3QgZnJvbSBnaXZlbiBsaXN0LCBoZWFkZXIncyBuYW1lIGFuZCB0eXBlIG9mIG9yZGVyIChcImFzY1wiIG9yIFwiZGVzY1wiKS4gKi9cclxuICBnZXRTb3J0ZWRMaXN0KGNvbGxlY3Rpb25SZXNvdXJjZSxjb2x1bW5OYW1lLCBvcmRlcil7XHJcbiAgICByZXR1cm4gY29sbGVjdGlvblJlc291cmNlLnNvcnQodGhpcy5jb21wYXJlVmFsdWVzKGNvbHVtbk5hbWUsb3JkZXIpKTtcclxuICB9XHJcblxyXG4gIC8qKiBDb21wYXJlIHZhbHVlcyBmb3Igc29ydGluZyB3aXRoIGdpdmVuIG9yZGVyIChcImFzY1wiIG9yIFwiZGVzY1wiKSBhbmQgaGVhZGVyJ3MgbmFtZS4gKi9cclxuICBwcml2YXRlIGNvbXBhcmVWYWx1ZXMoa2V5LCBvcmRlcikge1xyXG4gICAgcmV0dXJuIGZ1bmN0aW9uIGlubmVyU29ydChhLCBiKSB7XHJcbiAgICAgIGlmICghYS5oYXNPd25Qcm9wZXJ0eShrZXkpIHx8ICFiLmhhc093blByb3BlcnR5KGtleSkpIHtcclxuICAgICAgICByZXR1cm4gMDtcclxuICAgICAgfVxyXG4gICAgICBsZXQgdmFyQSA9ICh0eXBlb2YgYVtrZXldID09PSAnc3RyaW5nJykgPyBhW2tleV0udG9VcHBlckNhc2UoKSA6IGFba2V5XTtcclxuICAgICAgbGV0IHZhckIgPSAodHlwZW9mIGJba2V5XSA9PT0gJ3N0cmluZycpID8gYltrZXldLnRvVXBwZXJDYXNlKCkgOiBiW2tleV07XHJcbiAgICAgIGxldCBjb21wYXJpc29uID0gMDtcclxuICAgICAgaWYgKHZhckEgPiB2YXJCKSB7XHJcbiAgICAgICAgY29tcGFyaXNvbiA9IDE7XHJcbiAgICAgIH0gXHJcbiAgICAgIGVsc2UgaWYgKHZhckEgPCB2YXJCKSB7XHJcbiAgICAgICAgY29tcGFyaXNvbiA9IC0xO1xyXG4gICAgICB9XHJcbiAgICAgIHJldHVybiAoXHJcbiAgICAgICAgKG9yZGVyID09PSAnZGVzYycpID8gKGNvbXBhcmlzb24gKiAtMSkgOiBjb21wYXJpc29uXHJcbiAgICAgICk7XHJcbiAgICB9O1xyXG4gIH1cclxuXHJcbiAgLyoqIFNldCB0byBkZWZhdWx0IHN0YXRlIHRoZSBnaXZlbiBoZWFkZXIgaWQgKGxpa2UgXCJoZWFkZXItdXNlclwiKS4gKi9cclxuIHJlbW92ZU90aGVyU29ydGluZ3MoaWQpe1xyXG4gICAgbGV0IGNvbHVtbk5hbWUgPSBpZC5zcGxpdChcIi1cIilbMV07XHJcbiAgICBsZXQgY2xhc3NOYW1lID0gaWQuc3BsaXQoXCItXCIpWzJdO1xyXG4gICAgbGV0IHNwYW5JY29uID0gZG9jdW1lbnQuZ2V0RWxlbWVudEJ5SWQoYGljb25Tb3J0LSR7Y29sdW1uTmFtZX0tJHtjbGFzc05hbWV9YCk7XHJcbiAgICBzcGFuSWNvbi5pbm5lckhUTUwgPSB0aGlzLmdldERlZmF1bHRJY29uKGNvbHVtbk5hbWUpO1xyXG4gICAgdGhpcy5tYXBTdGF0ZXNIZWFkZXJzLnNldChjb2x1bW5OYW1lLFwiZGVmYXVsdFwiKTtcclxuICAgIGRvY3VtZW50LmdldEVsZW1lbnRCeUlkKGlkKS5zZXRBdHRyaWJ1dGUoXCJzdGF0ZVwiLFwiZGVmYXVsdFwiKTtcclxuICB9XHJcblxyXG4gIC8qKiBTZXQgZGVmYXVsdCBpY29uIHRvIHRoZSBoZWFkZXIuICovXHJcbiAgc2V0RGVmYXVsdEljb25Tb3J0KGVsOiBPcmRlcmluZyl7XHJcbiAgICBsZXQgY29sdW1uTmFtZSA9IGVsLmVsZW1lbnRSZWYubmF0aXZlRWxlbWVudC5pZDtcclxuICAgIGVsLmVsZW1lbnRSZWYubmF0aXZlRWxlbWVudC5jaGlsZHJlblswXS5pbm5lckhUTUwgPSB0aGlzLmdldERlZmF1bHRJY29uKGNvbHVtbk5hbWUpO1xyXG4gIH1cclxuXHJcbiAgLyoqIFNldCBhc2MgaWNvbiB0byB0aGUgaGVhZGVyLiAqL1xyXG4gIHNldEFzY0ljb25Tb3J0KGVsOiBPcmRlcmluZyl7XHJcbiAgICBsZXQgY29sdW1uTmFtZSA9IGVsLmVsZW1lbnRSZWYubmF0aXZlRWxlbWVudC5pZDtcclxuICAgIGVsLmVsZW1lbnRSZWYubmF0aXZlRWxlbWVudC5jaGlsZHJlblswXS5pbm5lckhUTUwgPSB0aGlzLmdldEFzY0ljb24oY29sdW1uTmFtZSk7XHJcbiAgfVxyXG4gIC8qKiBTZXQgZGVzYyBpY29uIHRvIHRoZSBoZWFkZXIuICovXHJcbiAgc2V0RGVzY0ljb25Tb3J0KGVsOiBPcmRlcmluZyl7XHJcbiAgICBsZXQgY29sdW1uTmFtZSA9IGVsLmVsZW1lbnRSZWYubmF0aXZlRWxlbWVudC5pZDtcclxuICAgIGVsLmVsZW1lbnRSZWYubmF0aXZlRWxlbWVudC5jaGlsZHJlblswXS5pbm5lckhUTUwgPSB0aGlzLmdldERlc2NJY29uKGNvbHVtbk5hbWUpO1xyXG4gIH1cclxuXHJcbiAgLyoqIFJldHVybiBkZWZhdWx0IGljb24gZm9yIHRoZSBnaXZlbiBoZWFkZXIuICovXHJcbiAgZ2V0RGVmYXVsdEljb24oY29sdW1uTmFtZTogc3RyaW5nKXtcclxuICAgIHJldHVybiBgPHN2ZyBpZD1cImljb25fZGVmYXVsdC0ke2NvbHVtbk5hbWV9XCIgeG1sbnM9XCJodHRwOi8vd3d3LnczLm9yZy8yMDAwL3N2Z1wiIGhlaWdodD1cIjE0XCIgdmlld0JveD1cIjAgMCAyNCAyNFwiIHdpZHRoPVwiMjRcIiBmaWxsPVwid2hpdGVcIj48cGF0aCBkPVwiTTAgMGgyNHYyNEgwelwiIGZpbGw9XCJub25lXCIvPjxwYXRoIGQ9XCJNMTIgNS44M0wxNS4xNyA5bDEuNDEtMS40MUwxMiAzIDcuNDEgNy41OSA4LjgzIDkgMTIgNS44M3ptMCAxMi4zNEw4LjgzIDE1bC0xLjQxIDEuNDFMMTIgMjFsNC41OS00LjU5TDE1LjE3IDE1IDEyIDE4LjE3elwiLz48L3N2Zz5gO1xyXG4gIH1cclxuXHJcbiAgLyoqIFJldHVybiBhc2MgaWNvbiBmb3IgdGhlIGdpdmVuIGhlYWRlci4gKi9cclxuICBnZXRBc2NJY29uKGNvbHVtbk5hbWU6IHN0cmluZyl7XHJcbiAgICByZXR1cm4gYDxzdmcgaWQ9XCJpY29uX2FzYy0ke2NvbHVtbk5hbWV9XCIgeG1sbnM9XCJodHRwOi8vd3d3LnczLm9yZy8yMDAwL3N2Z1wiIGhlaWdodD1cIjE0XCIgdmlld0JveD1cIjAgMCAyNCAyNFwiIHdpZHRoPVwiMjRcIiBmaWxsPVwid2hpdGVcIj48cGF0aCBkPVwiTTAgMGgyNHYyNEgwVjB6XCIgZmlsbD1cIm5vbmVcIi8+PHBhdGggZD1cIk00IDEybDEuNDEgMS40MUwxMSA3LjgzVjIwaDJWNy44M2w1LjU4IDUuNTlMMjAgMTJsLTgtOC04IDh6XCIvPjwvc3ZnPmA7XHJcbiAgfVxyXG5cclxuICAvKiogUmV0dXJuIGRlc2MgaWNvbiBmb3IgdGhlIGdpdmVuIGhlYWRlci4gKi9cclxuICBnZXREZXNjSWNvbihjb2x1bW5OYW1lOiBzdHJpbmcpe1xyXG4gICAgcmV0dXJuIGA8c3ZnIGlkPVwiaWNvbl9kZXNjLSR7Y29sdW1uTmFtZX1cIiB4bWxucz1cImh0dHA6Ly93d3cudzMub3JnLzIwMDAvc3ZnXCIgaGVpZ2h0PVwiMTRcIiB2aWV3Qm94PVwiMCAwIDI0IDI0XCIgd2lkdGg9XCIyNFwiIGZpbGw9XCJ3aGl0ZVwiPjxwYXRoIGQ9XCJNMCAwaDI0djI0SDBWMHpcIiBmaWxsPVwibm9uZVwiLz48cGF0aCBkPVwiTTIwIDEybC0xLjQxLTEuNDFMMTMgMTYuMTdWNGgtMnYxMi4xN2wtNS41OC01LjU5TDQgMTJsOCA4IDgtOHpcIi8+PC9zdmc+YDtcclxuICB9XHJcblxyXG59XHJcbiJdfQ==