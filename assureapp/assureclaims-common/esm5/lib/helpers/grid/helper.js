/**
 * @fileoverview added by tsickle
 * Generated from: lib/helpers/grid/helper.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Injectable } from '@angular/core';
import { EventType } from '../../models/grid/grid.model';
import * as Immutable from 'immutable';
import { Subject } from 'rxjs';
import * as i0 from "@angular/core";
var Helper = /** @class */ (function () {
    function Helper() {
        this.gridEventCall = new Subject();
        this.gridApi = null;
        this.gridColumnApi = null;
        this.gridEvent = this.gridEventCall.asObservable();
        this.gridMap = {};
        this.gridSelectedRows = Immutable.List([]);
    }
    /**
     * @param {?} eventType
     * @param {?} gridRequest
     * @return {?}
     */
    Helper.prototype.gridEventRequest = /**
     * @param {?} eventType
     * @param {?} gridRequest
     * @return {?}
     */
    function (eventType, gridRequest) {
        /** @type {?} */
        var gridRequestEvent = {
            eventtype: EventType.RELOAD,
            gridConfiguration: gridRequest
        };
        this.gridEventCall.next(gridRequestEvent);
    };
    /**
     * @param {?=} rows
     * @return {?}
     */
    Helper.prototype.gridSelectedRow = /**
     * @param {?=} rows
     * @return {?}
     */
    function (rows) {
        if (rows) {
            this.gridSelectedRows = Immutable.List([]);
            for (var i = 0; i < rows.length; i++) {
                this.gridSelectedRows = this.gridSelectedRows.push(rows[i].data);
            }
        }
        return Immutable.fromJS(this.gridSelectedRows);
    };
    /**
     * @return {?}
     */
    Helper.prototype.clearGridSelectedRow = /**
     * @return {?}
     */
    function () {
        this.gridSelectedRows = Immutable.List([]);
    };
    /**
     * @param {?} gridId
     * @param {?=} additionalParams
     * @return {?}
     */
    Helper.prototype.gridAdditonalParams = /**
     * @param {?} gridId
     * @param {?=} additionalParams
     * @return {?}
     */
    function (gridId, additionalParams) {
        if (additionalParams) {
            if (this.gridMap[gridId]) {
                this.gridMap[gridId].params = additionalParams;
            }
            else {
                this.gridMap[gridId] = {};
                this.gridMap[gridId].params = additionalParams;
            }
        }
        return this.gridMap[gridId].params;
    };
    /**
     * @param {?} option
     * @return {?}
     */
    Helper.prototype.loadGridOptions = /**
     * @param {?} option
     * @return {?}
     */
    function (option) {
        /** @type {?} */
        var options = {
            columnDefs: [],
            rowData: [],
            enableSorting: true,
            enableFilter: true,
            enableColResize: true,
            pagination: false,
            suppressPaginationPanel: true,
            enableServerSideSorting: false,
            enableServerSideFilter: false,
            floatingFilter: true,
            rowHeight: 35,
            context: {
                componentParent: option
            }
        };
        // // if (option.allowRowSelection) {
        // //   options.rowSelection = option.rowSelection;
        // //   // tslint:disable-next-line: no-string-literal
        // //   options['checkboxSelection'] = isFirstColumn;
        // //   // tslint:disable-next-line: no-string-literal
        // //   options['headerCheckboxSelection'] = isFirstColumn,
        // //     options.rowDeselection = true;
        // // }
        return options;
    };
    /**
     * @param {?} params
     * @return {?}
     */
    Helper.prototype.onGridReady = /**
     * @param {?} params
     * @return {?}
     */
    function (params) {
        this.gridApi = params.api;
        this.gridColumnApi = params.columnApi;
    };
    Helper.decorators = [
        { type: Injectable, args: [{
                    providedIn: 'root'
                },] }
    ];
    /** @nocollapse */ Helper.ngInjectableDef = i0.ɵɵdefineInjectable({ factory: function Helper_Factory() { return new Helper(); }, token: Helper, providedIn: "root" });
    return Helper;
}());
export { Helper };
if (false) {
    /**
     * @type {?}
     * @private
     */
    Helper.prototype.gridEventCall;
    /**
     * @type {?}
     * @private
     */
    Helper.prototype.gridApi;
    /**
     * @type {?}
     * @private
     */
    Helper.prototype.gridColumnApi;
    /** @type {?} */
    Helper.prototype.gridEvent;
    /** @type {?} */
    Helper.prototype.gridMap;
    /** @type {?} */
    Helper.prototype.gridSelectedRows;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiaGVscGVyLmpzIiwic291cmNlUm9vdCI6Im5nOi8vYXNzdXJlY2xhaW1zLWNvbW1vbi8iLCJzb3VyY2VzIjpbImxpYi9oZWxwZXJzL2dyaWQvaGVscGVyLnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7O0FBQUEsT0FBTyxFQUFFLFVBQVUsRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUMzQyxPQUFPLEVBQWlCLFNBQVMsRUFBRSxNQUFNLDhCQUE4QixDQUFDO0FBRXhFLE9BQU8sS0FBSyxTQUFTLE1BQU0sV0FBVyxDQUFDO0FBQ3ZDLE9BQU8sRUFBRSxPQUFPLEVBQUUsTUFBTSxNQUFNLENBQUM7O0FBRy9CO0lBQUE7UUFJVSxrQkFBYSxHQUFHLElBQUksT0FBTyxFQUFFLENBQUM7UUFDOUIsWUFBTyxHQUFHLElBQUksQ0FBQztRQUNmLGtCQUFhLEdBQUcsSUFBSSxDQUFDO1FBQzdCLGNBQVMsR0FBRyxJQUFJLENBQUMsYUFBYSxDQUFDLFlBQVksRUFBRSxDQUFDO1FBQzlDLFlBQU8sR0FBUSxFQUFFLENBQUM7UUFDbEIscUJBQWdCLEdBQTBCLFNBQVMsQ0FBQyxJQUFJLENBQUMsRUFBRSxDQUFDLENBQUM7S0FzRTlEOzs7Ozs7SUFyRUMsaUNBQWdCOzs7OztJQUFoQixVQUFpQixTQUFpQixFQUFFLFdBQXFCOztZQUNqRCxnQkFBZ0IsR0FBa0I7WUFDdEMsU0FBUyxFQUFFLFNBQVMsQ0FBQyxNQUFNO1lBQzNCLGlCQUFpQixFQUFFLFdBQVc7U0FDL0I7UUFFRCxJQUFJLENBQUMsYUFBYSxDQUFDLElBQUksQ0FBQyxnQkFBZ0IsQ0FBQyxDQUFDO0lBQzVDLENBQUM7Ozs7O0lBRUQsZ0NBQWU7Ozs7SUFBZixVQUFnQixJQUFVO1FBQ3hCLElBQUksSUFBSSxFQUFFO1lBQ1IsSUFBSSxDQUFDLGdCQUFnQixHQUFHLFNBQVMsQ0FBQyxJQUFJLENBQUMsRUFBRSxDQUFDLENBQUM7WUFDM0MsS0FBSyxJQUFJLENBQUMsR0FBRyxDQUFDLEVBQUUsQ0FBQyxHQUFHLElBQUksQ0FBQyxNQUFNLEVBQUUsQ0FBQyxFQUFFLEVBQUU7Z0JBQ3BDLElBQUksQ0FBQyxnQkFBZ0IsR0FBRyxJQUFJLENBQUMsZ0JBQWdCLENBQUMsSUFBSSxDQUFDLElBQUksQ0FBQyxDQUFDLENBQUMsQ0FBQyxJQUFJLENBQUMsQ0FBQzthQUNsRTtTQUNGO1FBQ0QsT0FBTyxTQUFTLENBQUMsTUFBTSxDQUFDLElBQUksQ0FBQyxnQkFBZ0IsQ0FBQyxDQUFDO0lBQ2pELENBQUM7Ozs7SUFFRCxxQ0FBb0I7OztJQUFwQjtRQUNFLElBQUksQ0FBQyxnQkFBZ0IsR0FBRyxTQUFTLENBQUMsSUFBSSxDQUFDLEVBQUUsQ0FBQyxDQUFDO0lBQzdDLENBQUM7Ozs7OztJQUVELG9DQUFtQjs7Ozs7SUFBbkIsVUFBb0IsTUFBYyxFQUFFLGdCQUFzQjtRQUN4RCxJQUFJLGdCQUFnQixFQUFFO1lBQ3BCLElBQUksSUFBSSxDQUFDLE9BQU8sQ0FBQyxNQUFNLENBQUMsRUFBRTtnQkFDeEIsSUFBSSxDQUFDLE9BQU8sQ0FBQyxNQUFNLENBQUMsQ0FBQyxNQUFNLEdBQUcsZ0JBQWdCLENBQUM7YUFDaEQ7aUJBQU07Z0JBQ0wsSUFBSSxDQUFDLE9BQU8sQ0FBQyxNQUFNLENBQUMsR0FBRyxFQUFFLENBQUM7Z0JBQzFCLElBQUksQ0FBQyxPQUFPLENBQUMsTUFBTSxDQUFDLENBQUMsTUFBTSxHQUFHLGdCQUFnQixDQUFDO2FBQ2hEO1NBQ0Y7UUFDRCxPQUFPLElBQUksQ0FBQyxPQUFPLENBQUMsTUFBTSxDQUFDLENBQUMsTUFBTSxDQUFDO0lBQ3JDLENBQUM7Ozs7O0lBRUQsZ0NBQWU7Ozs7SUFBZixVQUFnQixNQUFNOztZQUNoQixPQUFPLEdBQWdCO1lBQ3pCLFVBQVUsRUFBRSxFQUFFO1lBQ2QsT0FBTyxFQUFFLEVBQUU7WUFDWCxhQUFhLEVBQUUsSUFBSTtZQUNuQixZQUFZLEVBQUUsSUFBSTtZQUNsQixlQUFlLEVBQUUsSUFBSTtZQUNyQixVQUFVLEVBQUUsS0FBSztZQUNqQix1QkFBdUIsRUFBRSxJQUFJO1lBQzdCLHVCQUF1QixFQUFFLEtBQUs7WUFDOUIsc0JBQXNCLEVBQUUsS0FBSztZQUM3QixjQUFjLEVBQUUsSUFBSTtZQUNwQixTQUFTLEVBQUUsRUFBRTtZQUNiLE9BQU8sRUFBRTtnQkFDUCxlQUFlLEVBQUUsTUFBTTthQUN4QjtTQUNGO1FBRUQscUNBQXFDO1FBQ3JDLG1EQUFtRDtRQUNuRCxzREFBc0Q7UUFDdEQscURBQXFEO1FBQ3JELHNEQUFzRDtRQUN0RCwyREFBMkQ7UUFDM0Qsd0NBQXdDO1FBQ3hDLE9BQU87UUFDUCxPQUFPLE9BQU8sQ0FBQztJQUVqQixDQUFDOzs7OztJQUVELDRCQUFXOzs7O0lBQVgsVUFBWSxNQUFNO1FBQ2hCLElBQUksQ0FBQyxPQUFPLEdBQUcsTUFBTSxDQUFDLEdBQUcsQ0FBQztRQUMxQixJQUFJLENBQUMsYUFBYSxHQUFHLE1BQU0sQ0FBQyxTQUFTLENBQUM7SUFDeEMsQ0FBQzs7Z0JBOUVGLFVBQVUsU0FBQztvQkFDVixVQUFVLEVBQUUsTUFBTTtpQkFDbkI7OztpQkFURDtDQXNGQyxBQS9FRCxJQStFQztTQTVFWSxNQUFNOzs7Ozs7SUFDakIsK0JBQXNDOzs7OztJQUN0Qyx5QkFBdUI7Ozs7O0lBQ3ZCLCtCQUE2Qjs7SUFDN0IsMkJBQThDOztJQUM5Qyx5QkFBa0I7O0lBQ2xCLGtDQUE2RCIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IEluamVjdGFibGUgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgSUV2ZW50UmVxdWVzdCwgRXZlbnRUeXBlIH0gZnJvbSAnLi4vLi4vbW9kZWxzL2dyaWQvZ3JpZC5tb2RlbCc7XHJcbmltcG9ydCB7IElSZXF1ZXN0IH0gZnJvbSAnLi4vLi4vbW9kZWxzL3N0YXJ0dXAvY29uZmlndXJhdGlvbi5tb2RlbCc7XHJcbmltcG9ydCAqIGFzIEltbXV0YWJsZSBmcm9tICdpbW11dGFibGUnO1xyXG5pbXBvcnQgeyBTdWJqZWN0IH0gZnJvbSAncnhqcyc7XHJcbmltcG9ydCB7IEdyaWRPcHRpb25zIH0gZnJvbSAnYWctZ3JpZC1jb21tdW5pdHknO1xyXG5cclxuQEluamVjdGFibGUoe1xyXG4gIHByb3ZpZGVkSW46ICdyb290J1xyXG59KVxyXG5leHBvcnQgY2xhc3MgSGVscGVyIHtcclxuICBwcml2YXRlIGdyaWRFdmVudENhbGwgPSBuZXcgU3ViamVjdCgpO1xyXG4gIHByaXZhdGUgZ3JpZEFwaSA9IG51bGw7XHJcbiAgcHJpdmF0ZSBncmlkQ29sdW1uQXBpID0gbnVsbDtcclxuICBncmlkRXZlbnQgPSB0aGlzLmdyaWRFdmVudENhbGwuYXNPYnNlcnZhYmxlKCk7XHJcbiAgZ3JpZE1hcDogYW55ID0ge307XHJcbiAgZ3JpZFNlbGVjdGVkUm93czogSW1tdXRhYmxlLkxpc3Q8YW55W10+ID0gSW1tdXRhYmxlLkxpc3QoW10pO1xyXG4gIGdyaWRFdmVudFJlcXVlc3QoZXZlbnRUeXBlOiBzdHJpbmcsIGdyaWRSZXF1ZXN0OiBJUmVxdWVzdCkge1xyXG4gICAgY29uc3QgZ3JpZFJlcXVlc3RFdmVudDogSUV2ZW50UmVxdWVzdCA9IHtcclxuICAgICAgZXZlbnR0eXBlOiBFdmVudFR5cGUuUkVMT0FELFxyXG4gICAgICBncmlkQ29uZmlndXJhdGlvbjogZ3JpZFJlcXVlc3RcclxuICAgIH07XHJcblxyXG4gICAgdGhpcy5ncmlkRXZlbnRDYWxsLm5leHQoZ3JpZFJlcXVlc3RFdmVudCk7XHJcbiAgfVxyXG5cclxuICBncmlkU2VsZWN0ZWRSb3cocm93cz86IGFueSkge1xyXG4gICAgaWYgKHJvd3MpIHtcclxuICAgICAgdGhpcy5ncmlkU2VsZWN0ZWRSb3dzID0gSW1tdXRhYmxlLkxpc3QoW10pO1xyXG4gICAgICBmb3IgKGxldCBpID0gMDsgaSA8IHJvd3MubGVuZ3RoOyBpKyspIHtcclxuICAgICAgICB0aGlzLmdyaWRTZWxlY3RlZFJvd3MgPSB0aGlzLmdyaWRTZWxlY3RlZFJvd3MucHVzaChyb3dzW2ldLmRhdGEpO1xyXG4gICAgICB9XHJcbiAgICB9XHJcbiAgICByZXR1cm4gSW1tdXRhYmxlLmZyb21KUyh0aGlzLmdyaWRTZWxlY3RlZFJvd3MpO1xyXG4gIH1cclxuXHJcbiAgY2xlYXJHcmlkU2VsZWN0ZWRSb3coKXtcclxuICAgIHRoaXMuZ3JpZFNlbGVjdGVkUm93cyA9IEltbXV0YWJsZS5MaXN0KFtdKTtcclxuICB9XHJcblxyXG4gIGdyaWRBZGRpdG9uYWxQYXJhbXMoZ3JpZElkOiBzdHJpbmcsIGFkZGl0aW9uYWxQYXJhbXM/OiBhbnkpIHtcclxuICAgIGlmIChhZGRpdGlvbmFsUGFyYW1zKSB7XHJcbiAgICAgIGlmICh0aGlzLmdyaWRNYXBbZ3JpZElkXSkge1xyXG4gICAgICAgIHRoaXMuZ3JpZE1hcFtncmlkSWRdLnBhcmFtcyA9IGFkZGl0aW9uYWxQYXJhbXM7XHJcbiAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgdGhpcy5ncmlkTWFwW2dyaWRJZF0gPSB7fTtcclxuICAgICAgICB0aGlzLmdyaWRNYXBbZ3JpZElkXS5wYXJhbXMgPSBhZGRpdGlvbmFsUGFyYW1zO1xyXG4gICAgICB9XHJcbiAgICB9XHJcbiAgICByZXR1cm4gdGhpcy5ncmlkTWFwW2dyaWRJZF0ucGFyYW1zO1xyXG4gIH1cclxuXHJcbiAgbG9hZEdyaWRPcHRpb25zKG9wdGlvbikge1xyXG4gICAgbGV0IG9wdGlvbnM6IEdyaWRPcHRpb25zID0ge1xyXG4gICAgICBjb2x1bW5EZWZzOiBbXSxcclxuICAgICAgcm93RGF0YTogW10sXHJcbiAgICAgIGVuYWJsZVNvcnRpbmc6IHRydWUsXHJcbiAgICAgIGVuYWJsZUZpbHRlcjogdHJ1ZSxcclxuICAgICAgZW5hYmxlQ29sUmVzaXplOiB0cnVlLFxyXG4gICAgICBwYWdpbmF0aW9uOiBmYWxzZSxcclxuICAgICAgc3VwcHJlc3NQYWdpbmF0aW9uUGFuZWw6IHRydWUsXHJcbiAgICAgIGVuYWJsZVNlcnZlclNpZGVTb3J0aW5nOiBmYWxzZSxcclxuICAgICAgZW5hYmxlU2VydmVyU2lkZUZpbHRlcjogZmFsc2UsXHJcbiAgICAgIGZsb2F0aW5nRmlsdGVyOiB0cnVlLFxyXG4gICAgICByb3dIZWlnaHQ6IDM1LFxyXG4gICAgICBjb250ZXh0OiB7XHJcbiAgICAgICAgY29tcG9uZW50UGFyZW50OiBvcHRpb25cclxuICAgICAgfVxyXG4gICAgfTtcclxuXHJcbiAgICAvLyAvLyBpZiAob3B0aW9uLmFsbG93Um93U2VsZWN0aW9uKSB7XHJcbiAgICAvLyAvLyAgIG9wdGlvbnMucm93U2VsZWN0aW9uID0gb3B0aW9uLnJvd1NlbGVjdGlvbjtcclxuICAgIC8vIC8vICAgLy8gdHNsaW50OmRpc2FibGUtbmV4dC1saW5lOiBuby1zdHJpbmctbGl0ZXJhbFxyXG4gICAgLy8gLy8gICBvcHRpb25zWydjaGVja2JveFNlbGVjdGlvbiddID0gaXNGaXJzdENvbHVtbjtcclxuICAgIC8vIC8vICAgLy8gdHNsaW50OmRpc2FibGUtbmV4dC1saW5lOiBuby1zdHJpbmctbGl0ZXJhbFxyXG4gICAgLy8gLy8gICBvcHRpb25zWydoZWFkZXJDaGVja2JveFNlbGVjdGlvbiddID0gaXNGaXJzdENvbHVtbixcclxuICAgIC8vIC8vICAgICBvcHRpb25zLnJvd0Rlc2VsZWN0aW9uID0gdHJ1ZTtcclxuICAgIC8vIC8vIH1cclxuICAgIHJldHVybiBvcHRpb25zO1xyXG5cclxuICB9XHJcblxyXG4gIG9uR3JpZFJlYWR5KHBhcmFtcykge1xyXG4gICAgdGhpcy5ncmlkQXBpID0gcGFyYW1zLmFwaTtcclxuICAgIHRoaXMuZ3JpZENvbHVtbkFwaSA9IHBhcmFtcy5jb2x1bW5BcGk7XHJcbiAgfVxyXG59XHJcblxyXG4iXX0=