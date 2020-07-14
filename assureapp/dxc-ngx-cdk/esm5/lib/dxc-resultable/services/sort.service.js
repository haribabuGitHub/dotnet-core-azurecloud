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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoic29ydC5zZXJ2aWNlLmpzIiwic291cmNlUm9vdCI6Im5nOi8vQGRpYWFzL2R4Yy1uZ3gtY2RrLyIsInNvdXJjZXMiOlsibGliL2R4Yy1yZXN1bHRhYmxlL3NlcnZpY2VzL3NvcnQuc2VydmljZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxVQUFVLEVBQUUsTUFBTSxlQUFlLENBQUM7O0FBRzNDO0lBWUU7O1FBRkEscUJBQWdCLEdBQUcsSUFBSSxHQUFHLEVBQUUsQ0FBQztJQUViLENBQUM7SUFFakIsMEZBQTBGOzs7Ozs7OztJQUMxRixtQ0FBYTs7Ozs7OztJQUFiLFVBQWMsa0JBQWtCLEVBQUMsVUFBVSxFQUFFLEtBQUs7UUFDaEQsT0FBTyxrQkFBa0IsQ0FBQyxJQUFJLENBQUMsSUFBSSxDQUFDLGFBQWEsQ0FBQyxVQUFVLEVBQUMsS0FBSyxDQUFDLENBQUMsQ0FBQztJQUN2RSxDQUFDO0lBRUQsdUZBQXVGOzs7Ozs7OztJQUMvRSxtQ0FBYTs7Ozs7OztJQUFyQixVQUFzQixHQUFHLEVBQUUsS0FBSztRQUM5Qjs7Ozs7UUFBTyxTQUFTLFNBQVMsQ0FBQyxDQUFDLEVBQUUsQ0FBQztZQUM1QixJQUFJLENBQUMsQ0FBQyxDQUFDLGNBQWMsQ0FBQyxHQUFHLENBQUMsSUFBSSxDQUFDLENBQUMsQ0FBQyxjQUFjLENBQUMsR0FBRyxDQUFDLEVBQUU7Z0JBQ3BELE9BQU8sQ0FBQyxDQUFDO2FBQ1Y7O2dCQUNHLElBQUksR0FBRyxDQUFDLE9BQU8sQ0FBQyxDQUFDLEdBQUcsQ0FBQyxLQUFLLFFBQVEsQ0FBQyxDQUFDLENBQUMsQ0FBQyxDQUFDLENBQUMsR0FBRyxDQUFDLENBQUMsV0FBVyxFQUFFLENBQUMsQ0FBQyxDQUFDLENBQUMsQ0FBQyxHQUFHLENBQUM7O2dCQUNuRSxJQUFJLEdBQUcsQ0FBQyxPQUFPLENBQUMsQ0FBQyxHQUFHLENBQUMsS0FBSyxRQUFRLENBQUMsQ0FBQyxDQUFDLENBQUMsQ0FBQyxDQUFDLEdBQUcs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QUFsRkQsSUFrRkM7U0EvRVksV0FBVzs7O0lBRXRCLGtDQUFvQjs7SUFDcEIsOEJBQWdCOztJQUNoQiwrQkFBaUI7O0lBR2pCLHVDQUE2QiIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IEluamVjdGFibGUgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgT3JkZXJpbmcgfSBmcm9tICcuLi9kaXJlY3RpdmVzL3NvcnRpbmcuZGlyZWN0aXZlJztcclxuXHJcbkBJbmplY3RhYmxlKHtcclxuICBwcm92aWRlZEluOiAncm9vdCdcclxufSlcclxuZXhwb3J0IGNsYXNzIFNvcnRTZXJ2aWNlIHtcclxuXHJcbiAgZGVmYXVsdFNvcnQ6IHN0cmluZztcclxuICBhc2NTb3J0OiBzdHJpbmc7XHJcbiAgZGVzY1NvcnQ6IHN0cmluZztcclxuXHJcbiAgLy9NYXAgd2l0aCBhbGwgaGVhZGVyJ3Mgc3RhdGVcclxuICBtYXBTdGF0ZXNIZWFkZXJzID0gbmV3IE1hcCgpO1xyXG5cclxuICBjb25zdHJ1Y3RvcigpIHsgfVxyXG5cclxuICAvKiogR2V0IHNvcnRlZCBsaXN0IGZyb20gZ2l2ZW4gbGlzdCwgaGVhZGVyJ3MgbmFtZSBhbmQgdHlwZSBvZiBvcmRlciAoXCJhc2NcIiBvciBcImRlc2NcIikuICovXHJcbiAgZ2V0U29ydGVkTGlzdChjb2xsZWN0aW9uUmVzb3VyY2UsY29sdW1uTmFtZSwgb3JkZXIpe1xyXG4gICAgcmV0dXJuIGNvbGxlY3Rpb25SZXNvdXJjZS5zb3J0KHRoaXMuY29tcGFyZVZhbHVlcyhjb2x1bW5OYW1lLG9yZGVyKSk7XHJcbiAgfVxyXG5cclxuICAvKiogQ29tcGFyZSB2YWx1ZXMgZm9yIHNvcnRpbmcgd2l0aCBnaXZlbiBvcmRlciAoXCJhc2NcIiBvciBcImRlc2NcIikgYW5kIGhlYWRlcidzIG5hbWUuICovXHJcbiAgcHJpdmF0ZSBjb21wYXJlVmFsdWVzKGtleSwgb3JkZXIpIHtcclxuICAgIHJldHVybiBmdW5jdGlvbiBpbm5lclNvcnQoYSwgYikge1xyXG4gICAgICBpZiAoIWEuaGFzT3duUHJvcGVydHkoa2V5KSB8fCAhYi5oYXNPd25Qcm9wZXJ0eShrZXkpKSB7XHJcbiAgICAgICAgcmV0dXJuIDA7XHJcbiAgICAgIH1cclxuICAgICAgbGV0IHZhckEgPSAodHlwZW9mIGFba2V5XSA9PT0gJ3N0cmluZycpID8gYVtrZXldLnRvVXBwZXJDYXNlKCkgOiBhW2tleV07XHJcbiAgICAgIGxldCB2YXJCID0gKHR5cGVvZiBiW2tleV0gPT09ICdzdHJpbmcnKSA/IGJba2V5XS50b1VwcGVyQ2FzZSgpIDogYltrZXldO1xyXG4gICAgICBsZXQgY29tcGFyaXNvbiA9IDA7XHJcbiAgICAgIGlmICh2YXJBID4gdmFyQikge1xyXG4gICAgICAgIGNvbXBhcmlzb24gPSAxO1xyXG4gICAgICB9IFxyXG4gICAgICBlbHNlIGlmICh2YXJBIDwgdmFyQikge1xyXG4gICAgICAgIGNvbXBhcmlzb24gPSAtMTtcclxuICAgICAgfVxyXG4gICAgICByZXR1cm4gKFxyXG4gICAgICAgIChvcmRlciA9PT0gJ2Rlc2MnKSA/IChjb21wYXJpc29uICogLTEpIDogY29tcGFyaXNvblxyXG4gICAgICApO1xyXG4gICAgfTtcclxuICB9XHJcblxyXG4gIC8qKiBTZXQgdG8gZGVmYXVsdCBzdGF0ZSB0aGUgZ2l2ZW4gaGVhZGVyIGlkIChsaWtlIFwiaGVhZGVyLXVzZXJcIikuICovXHJcbiByZW1vdmVPdGhlclNvcnRpbmdzKGlkKXtcclxuICAgIGxldCBjb2x1bW5OYW1lID0gaWQuc3BsaXQoXCItXCIpWzFdO1xyXG4gICAgbGV0IGNsYXNzTmFtZSA9IGlkLnNwbGl0KFwiLVwiKVsyXTtcclxuICAgIGxldCBzcGFuSWNvbiA9IGRvY3VtZW50LmdldEVsZW1lbnRCeUlkKGBpY29uU29ydC0ke2NvbHVtbk5hbWV9LSR7Y2xhc3NOYW1lfWApO1xyXG4gICAgc3Bhbkljb24uaW5uZXJIVE1MID0gdGhpcy5nZXREZWZhdWx0SWNvbihjb2x1bW5OYW1lKTtcclxuICAgIHRoaXMubWFwU3RhdGVzSGVhZGVycy5zZXQoY29sdW1uTmFtZSxcImRlZmF1bHRcIik7XHJcbiAgICBkb2N1bWVudC5nZXRFbGVtZW50QnlJZChpZCkuc2V0QXR0cmlidXRlKFwic3RhdGVcIixcImRlZmF1bHRcIik7XHJcbiAgfVxyXG5cclxuICAvKiogU2V0IGRlZmF1bHQgaWNvbiB0byB0aGUgaGVhZGVyLiAqL1xyXG4gIHNldERlZmF1bHRJY29uU29ydChlbDogT3JkZXJpbmcpe1xyXG4gICAgbGV0IGNvbHVtbk5hbWUgPSBlbC5lbGVtZW50UmVmLm5hdGl2ZUVsZW1lbnQuaWQ7XHJcbiAgICBlbC5lbGVtZW50UmVmLm5hdGl2ZUVsZW1lbnQuY2hpbGRyZW5bMF0uaW5uZXJIVE1MID0gdGhpcy5nZXREZWZhdWx0SWNvbihjb2x1bW5OYW1lKTtcclxuICB9XHJcblxyXG4gIC8qKiBTZXQgYXNjIGljb24gdG8gdGhlIGhlYWRlci4gKi9cclxuICBzZXRBc2NJY29uU29ydChlbDogT3JkZXJpbmcpe1xyXG4gICAgbGV0IGNvbHVtbk5hbWUgPSBlbC5lbGVtZW50UmVmLm5hdGl2ZUVsZW1lbnQuaWQ7XHJcbiAgICBlbC5lbGVtZW50UmVmLm5hdGl2ZUVsZW1lbnQuY2hpbGRyZW5bMF0uaW5uZXJIVE1MID0gdGhpcy5nZXRBc2NJY29uKGNvbHVtbk5hbWUpO1xyXG4gIH1cclxuICAvKiogU2V0IGRlc2MgaWNvbiB0byB0aGUgaGVhZGVyLiAqL1xyXG4gIHNldERlc2NJY29uU29ydChlbDogT3JkZXJpbmcpe1xyXG4gICAgbGV0IGNvbHVtbk5hbWUgPSBlbC5lbGVtZW50UmVmLm5hdGl2ZUVsZW1lbnQuaWQ7XHJcbiAgICBlbC5lbGVtZW50UmVmLm5hdGl2ZUVsZW1lbnQuY2hpbGRyZW5bMF0uaW5uZXJIVE1MID0gdGhpcy5nZXREZXNjSWNvbihjb2x1bW5OYW1lKTtcclxuICB9XHJcblxyXG4gIC8qKiBSZXR1cm4gZGVmYXVsdCBpY29uIGZvciB0aGUgZ2l2ZW4gaGVhZGVyLiAqL1xyXG4gIGdldERlZmF1bHRJY29uKGNvbHVtbk5hbWU6IHN0cmluZyl7XHJcbiAgICByZXR1cm4gYDxzdmcgaWQ9XCJpY29uX2RlZmF1bHQtJHtjb2x1bW5OYW1lfVwiIHhtbG5zPVwiaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmdcIiBoZWlnaHQ9XCIxNFwiIHZpZXdCb3g9XCIwIDAgMjQgMjRcIiB3aWR0aD1cIjI0XCIgZmlsbD1cIndoaXRlXCI+PHBhdGggZD1cIk0wIDBoMjR2MjRIMHpcIiBmaWxsPVwibm9uZVwiLz48cGF0aCBkPVwiTTEyIDUuODNMMTUuMTcgOWwxLjQxLTEuNDFMMTIgMyA3LjQxIDcuNTkgOC44MyA5IDEyIDUuODN6bTAgMTIuMzRMOC44MyAxNWwtMS40MSAxLjQxTDEyIDIxbDQuNTktNC41OUwxNS4xNyAxNSAxMiAxOC4xN3pcIi8+PC9zdmc+YDtcclxuICB9XHJcblxyXG4gIC8qKiBSZXR1cm4gYXNjIGljb24gZm9yIHRoZSBnaXZlbiBoZWFkZXIuICovXHJcbiAgZ2V0QXNjSWNvbihjb2x1bW5OYW1lOiBzdHJpbmcpe1xyXG4gICAgcmV0dXJuIGA8c3ZnIGlkPVwiaWNvbl9hc2MtJHtjb2x1bW5OYW1lfVwiIHhtbG5zPVwiaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmdcIiBoZWlnaHQ9XCIxNFwiIHZpZXdCb3g9XCIwIDAgMjQgMjRcIiB3aWR0aD1cIjI0XCIgZmlsbD1cIndoaXRlXCI+PHBhdGggZD1cIk0wIDBoMjR2MjRIMFYwelwiIGZpbGw9XCJub25lXCIvPjxwYXRoIGQ9XCJNNCAxMmwxLjQxIDEuNDFMMTEgNy44M1YyMGgyVjcuODNsNS41OCA1LjU5TDIwIDEybC04LTgtOCA4elwiLz48L3N2Zz5gO1xyXG4gIH1cclxuXHJcbiAgLyoqIFJldHVybiBkZXNjIGljb24gZm9yIHRoZSBnaXZlbiBoZWFkZXIuICovXHJcbiAgZ2V0RGVzY0ljb24oY29sdW1uTmFtZTogc3RyaW5nKXtcclxuICAgIHJldHVybiBgPHN2ZyBpZD1cImljb25fZGVzYy0ke2NvbHVtbk5hbWV9XCIgeG1sbnM9XCJodHRwOi8vd3d3LnczLm9yZy8yMDAwL3N2Z1wiIGhlaWdodD1cIjE0XCIgdmlld0JveD1cIjAgMCAyNCAyNFwiIHdpZHRoPVwiMjRcIiBmaWxsPVwid2hpdGVcIj48cGF0aCBkPVwiTTAgMGgyNHYyNEgwVjB6XCIgZmlsbD1cIm5vbmVcIi8+PHBhdGggZD1cIk0yMCAxMmwtMS40MS0xLjQxTDEzIDE2LjE3VjRoLTJ2MTIuMTdsLTUuNTgtNS41OUw0IDEybDggOCA4LTh6XCIvPjwvc3ZnPmA7XHJcbiAgfVxyXG5cclxufVxyXG4iXX0=