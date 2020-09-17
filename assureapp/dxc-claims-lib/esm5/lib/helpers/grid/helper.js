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
            defaultColDef: {
                sortable: true,
                filter: false,
                resizable: true,
            },
            pagination: false,
            suppressPaginationPanel: true,
            floatingFilter: true,
            accentedSort: true,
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiaGVscGVyLmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLWNsYWltcy1saWIvIiwic291cmNlcyI6WyJsaWIvaGVscGVycy9ncmlkL2hlbHBlci50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxVQUFVLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFDM0MsT0FBTyxFQUFpQixTQUFTLEVBQUUsTUFBTSw4QkFBOEIsQ0FBQztBQUV4RSxPQUFPLEtBQUssU0FBUyxNQUFNLFdBQVcsQ0FBQztBQUN2QyxPQUFPLEVBQUUsT0FBTyxFQUFFLE1BQU0sTUFBTSxDQUFDOztBQUcvQjtJQUFBO1FBSVUsa0JBQWEsR0FBRyxJQUFJLE9BQU8sRUFBRSxDQUFDO1FBQzlCLFlBQU8sR0FBRyxJQUFJLENBQUM7UUFDZixrQkFBYSxHQUFHLElBQUksQ0FBQztRQUM3QixjQUFTLEdBQUcsSUFBSSxDQUFDLGFBQWEsQ0FBQyxZQUFZLEVBQUUsQ0FBQztRQUM5QyxZQUFPLEdBQVEsRUFBRSxDQUFDO1FBQ2xCLHFCQUFnQixHQUEwQixTQUFTLENBQUMsSUFBSSxDQUFDLEVBQUUsQ0FBQyxDQUFDO0tBdUU5RDs7Ozs7O0lBdEVDLGlDQUFnQjs7Ozs7SUFBaEIsVUFBaUIsU0FBaUIsRUFBRSxXQUFxQjs7WUFDakQsZ0JBQWdCLEdBQWtCO1lBQ3RDLFNBQVMsRUFBRSxTQUFTLENBQUMsTUFBTTtZQUMzQixpQkFBaUIsRUFBRSxXQUFXO1NBQy9CO1FBRUQsSUFBSSxDQUFDLGFBQWEsQ0FBQyxJQUFJLENBQUMsZ0JBQWdCLENBQUMsQ0FBQztJQUM1QyxDQUFDOzs7OztJQUVELGdDQUFlOzs7O0lBQWYsVUFBZ0IsSUFBVTtRQUN4QixJQUFJLElBQUksRUFBRTtZQUNSLElBQUksQ0FBQyxnQkFBZ0IsR0FBRyxTQUFTLENBQUMsSUFBSSxDQUFDLEVBQUUsQ0FBQyxDQUFDO1lBQzNDLEtBQUssSUFBSSxDQUFDLEdBQUcsQ0FBQyxFQUFFLENBQUMsR0FBRyxJQUFJLENBQUMsTUFBTSxFQUFFLENBQUMsRUFBRSxFQUFFO2dCQUNwQyxJQUFJLENBQUMsZ0JBQWdCLEdBQUcsSUFBSSxDQUFDLGdCQUFnQixDQUFDLElBQUksQ0FBQyxJQUFJLENBQUMsQ0FBQyxDQUFDLENBQUMsSUFBSSxDQUFDLENBQUM7YUFDbEU7U0FDRjtRQUNELE9BQU8sU0FBUyxDQUFDLE1BQU0sQ0FBQyxJQUFJLENBQUMsZ0JBQWdCLENBQUMsQ0FBQztJQUNqRCxDQUFDOzs7O0lBRUQscUNBQW9COzs7SUFBcEI7UUFDRSxJQUFJLENBQUMsZ0JBQWdCLEdBQUcsU0FBUyxDQUFDLElBQUksQ0FBQyxFQUFFLENBQUMsQ0FBQztJQUM3QyxDQUFDOzs7Ozs7SUFFRCxvQ0FBbUI7Ozs7O0lBQW5CLFVBQW9CLE1BQWMsRUFBRSxnQkFBc0I7UUFDeEQsSUFBSSxnQkFBZ0IsRUFBRTtZQUNwQixJQUFJLElBQUksQ0FBQyxPQUFPLENBQUMsTUFBTSxDQUFDLEVBQUU7Z0JBQ3hCLElBQUksQ0FBQyxPQUFPLENBQUMsTUFBTSxDQUFDLENBQUMsTUFBTSxHQUFHLGdCQUFnQixDQUFDO2FBQ2hEO2lCQUFNO2dCQUNMLElBQUksQ0FBQyxPQUFPLENBQUMsTUFBTSxDQUFDLEdBQUcsRUFBRSxDQUFDO2dCQUMxQixJQUFJLENBQUMsT0FBTyxDQUFDLE1BQU0sQ0FBQyxDQUFDLE1BQU0sR0FBRyxnQkFBZ0IsQ0FBQzthQUNoRDtTQUNGO1FBQ0QsT0FBTyxJQUFJLENBQUMsT0FBTyxDQUFDLE1BQU0sQ0FBQyxDQUFDLE1BQU0sQ0FBQztJQUNyQyxDQUFDOzs7OztJQUVELGdDQUFlOzs7O0lBQWYsVUFBZ0IsTUFBTTs7WUFDaEIsT0FBTyxHQUFnQjtZQUN6QixVQUFVLEVBQUUsRUFBRTtZQUNkLE9BQU8sRUFBRSxFQUFFO1lBQ1gsYUFBYSxFQUFFO2dCQUNiLFFBQVEsRUFBRSxJQUFJO2dCQUNkLE1BQU0sRUFBRSxLQUFLO2dCQUNiLFNBQVMsRUFBRSxJQUFJO2FBQ2hCO1lBQ0QsVUFBVSxFQUFFLEtBQUs7WUFDakIsdUJBQXVCLEVBQUUsSUFBSTtZQUM3QixjQUFjLEVBQUUsSUFBSTtZQUNwQixZQUFZLEVBQUUsSUFBSTtZQUNsQixTQUFTLEVBQUUsRUFBRTtZQUNiLE9BQU8sRUFBRTtnQkFDUCxlQUFlLEVBQUUsTUFBTTthQUN4QjtTQUNGO1FBRUQscUNBQXFDO1FBQ3JDLG1EQUFtRDtRQUNuRCxzREFBc0Q7UUFDdEQscURBQXFEO1FBQ3JELHNEQUFzRDtRQUN0RCwyREFBMkQ7UUFDM0Qsd0NBQXdDO1FBQ3hDLE9BQU87UUFDUCxPQUFPLE9BQU8sQ0FBQztJQUVqQixDQUFDOzs7OztJQUVELDRCQUFXOzs7O0lBQVgsVUFBWSxNQUFNO1FBQ2hCLElBQUksQ0FBQyxPQUFPLEdBQUcsTUFBTSxDQUFDLEdBQUcsQ0FBQztRQUMxQixJQUFJLENBQUMsYUFBYSxHQUFHLE1BQU0sQ0FBQyxTQUFTLENBQUM7SUFDeEMsQ0FBQzs7Z0JBL0VGLFVBQVUsU0FBQztvQkFDVixVQUFVLEVBQUUsTUFBTTtpQkFDbkI7OztpQkFURDtDQXVGQyxBQWhGRCxJQWdGQztTQTdFWSxNQUFNOzs7Ozs7SUFDakIsK0JBQXNDOzs7OztJQUN0Qyx5QkFBdUI7Ozs7O0lBQ3ZCLCtCQUE2Qjs7SUFDN0IsMkJBQThDOztJQUM5Qyx5QkFBa0I7O0lBQ2xCLGtDQUE2RCIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IEluamVjdGFibGUgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgSUV2ZW50UmVxdWVzdCwgRXZlbnRUeXBlIH0gZnJvbSAnLi4vLi4vbW9kZWxzL2dyaWQvZ3JpZC5tb2RlbCc7XHJcbmltcG9ydCB7IElSZXF1ZXN0IH0gZnJvbSAnLi4vLi4vbW9kZWxzL3N0YXJ0dXAvY29uZmlndXJhdGlvbi5tb2RlbCc7XHJcbmltcG9ydCAqIGFzIEltbXV0YWJsZSBmcm9tICdpbW11dGFibGUnO1xyXG5pbXBvcnQgeyBTdWJqZWN0IH0gZnJvbSAncnhqcyc7XHJcbmltcG9ydCB7IEdyaWRPcHRpb25zIH0gZnJvbSAnYWctZ3JpZC1jb21tdW5pdHknO1xyXG5cclxuQEluamVjdGFibGUoe1xyXG4gIHByb3ZpZGVkSW46ICdyb290J1xyXG59KVxyXG5leHBvcnQgY2xhc3MgSGVscGVyIHtcclxuICBwcml2YXRlIGdyaWRFdmVudENhbGwgPSBuZXcgU3ViamVjdCgpO1xyXG4gIHByaXZhdGUgZ3JpZEFwaSA9IG51bGw7XHJcbiAgcHJpdmF0ZSBncmlkQ29sdW1uQXBpID0gbnVsbDtcclxuICBncmlkRXZlbnQgPSB0aGlzLmdyaWRFdmVudENhbGwuYXNPYnNlcnZhYmxlKCk7XHJcbiAgZ3JpZE1hcDogYW55ID0ge307XHJcbiAgZ3JpZFNlbGVjdGVkUm93czogSW1tdXRhYmxlLkxpc3Q8YW55W10+ID0gSW1tdXRhYmxlLkxpc3QoW10pO1xyXG4gIGdyaWRFdmVudFJlcXVlc3QoZXZlbnRUeXBlOiBzdHJpbmcsIGdyaWRSZXF1ZXN0OiBJUmVxdWVzdCkge1xyXG4gICAgY29uc3QgZ3JpZFJlcXVlc3RFdmVudDogSUV2ZW50UmVxdWVzdCA9IHtcclxuICAgICAgZXZlbnR0eXBlOiBFdmVudFR5cGUuUkVMT0FELFxyXG4gICAgICBncmlkQ29uZmlndXJhdGlvbjogZ3JpZFJlcXVlc3RcclxuICAgIH07XHJcblxyXG4gICAgdGhpcy5ncmlkRXZlbnRDYWxsLm5leHQoZ3JpZFJlcXVlc3RFdmVudCk7XHJcbiAgfVxyXG5cclxuICBncmlkU2VsZWN0ZWRSb3cocm93cz86IGFueSkge1xyXG4gICAgaWYgKHJvd3MpIHtcclxuICAgICAgdGhpcy5ncmlkU2VsZWN0ZWRSb3dzID0gSW1tdXRhYmxlLkxpc3QoW10pO1xyXG4gICAgICBmb3IgKGxldCBpID0gMDsgaSA8IHJvd3MubGVuZ3RoOyBpKyspIHtcclxuICAgICAgICB0aGlzLmdyaWRTZWxlY3RlZFJvd3MgPSB0aGlzLmdyaWRTZWxlY3RlZFJvd3MucHVzaChyb3dzW2ldLmRhdGEpO1xyXG4gICAgICB9XHJcbiAgICB9XHJcbiAgICByZXR1cm4gSW1tdXRhYmxlLmZyb21KUyh0aGlzLmdyaWRTZWxlY3RlZFJvd3MpO1xyXG4gIH1cclxuXHJcbiAgY2xlYXJHcmlkU2VsZWN0ZWRSb3coKSB7XHJcbiAgICB0aGlzLmdyaWRTZWxlY3RlZFJvd3MgPSBJbW11dGFibGUuTGlzdChbXSk7XHJcbiAgfVxyXG5cclxuICBncmlkQWRkaXRvbmFsUGFyYW1zKGdyaWRJZDogc3RyaW5nLCBhZGRpdGlvbmFsUGFyYW1zPzogYW55KSB7XHJcbiAgICBpZiAoYWRkaXRpb25hbFBhcmFtcykge1xyXG4gICAgICBpZiAodGhpcy5ncmlkTWFwW2dyaWRJZF0pIHtcclxuICAgICAgICB0aGlzLmdyaWRNYXBbZ3JpZElkXS5wYXJhbXMgPSBhZGRpdGlvbmFsUGFyYW1zO1xyXG4gICAgICB9IGVsc2Uge1xyXG4gICAgICAgIHRoaXMuZ3JpZE1hcFtncmlkSWRdID0ge307XHJcbiAgICAgICAgdGhpcy5ncmlkTWFwW2dyaWRJZF0ucGFyYW1zID0gYWRkaXRpb25hbFBhcmFtcztcclxuICAgICAgfVxyXG4gICAgfVxyXG4gICAgcmV0dXJuIHRoaXMuZ3JpZE1hcFtncmlkSWRdLnBhcmFtcztcclxuICB9XHJcblxyXG4gIGxvYWRHcmlkT3B0aW9ucyhvcHRpb24pIHtcclxuICAgIGxldCBvcHRpb25zOiBHcmlkT3B0aW9ucyA9IHtcclxuICAgICAgY29sdW1uRGVmczogW10sXHJcbiAgICAgIHJvd0RhdGE6IFtdLFxyXG4gICAgICBkZWZhdWx0Q29sRGVmOiB7XHJcbiAgICAgICAgc29ydGFibGU6IHRydWUsXHJcbiAgICAgICAgZmlsdGVyOiBmYWxzZSxcclxuICAgICAgICByZXNpemFibGU6IHRydWUsXHJcbiAgICAgIH0sXHJcbiAgICAgIHBhZ2luYXRpb246IGZhbHNlLFxyXG4gICAgICBzdXBwcmVzc1BhZ2luYXRpb25QYW5lbDogdHJ1ZSxcclxuICAgICAgZmxvYXRpbmdGaWx0ZXI6IHRydWUsXHJcbiAgICAgIGFjY2VudGVkU29ydDogdHJ1ZSxcclxuICAgICAgcm93SGVpZ2h0OiAzNSxcclxuICAgICAgY29udGV4dDoge1xyXG4gICAgICAgIGNvbXBvbmVudFBhcmVudDogb3B0aW9uXHJcbiAgICAgIH1cclxuICAgIH07XHJcblxyXG4gICAgLy8gLy8gaWYgKG9wdGlvbi5hbGxvd1Jvd1NlbGVjdGlvbikge1xyXG4gICAgLy8gLy8gICBvcHRpb25zLnJvd1NlbGVjdGlvbiA9IG9wdGlvbi5yb3dTZWxlY3Rpb247XHJcbiAgICAvLyAvLyAgIC8vIHRzbGludDpkaXNhYmxlLW5leHQtbGluZTogbm8tc3RyaW5nLWxpdGVyYWxcclxuICAgIC8vIC8vICAgb3B0aW9uc1snY2hlY2tib3hTZWxlY3Rpb24nXSA9IGlzRmlyc3RDb2x1bW47XHJcbiAgICAvLyAvLyAgIC8vIHRzbGludDpkaXNhYmxlLW5leHQtbGluZTogbm8tc3RyaW5nLWxpdGVyYWxcclxuICAgIC8vIC8vICAgb3B0aW9uc1snaGVhZGVyQ2hlY2tib3hTZWxlY3Rpb24nXSA9IGlzRmlyc3RDb2x1bW4sXHJcbiAgICAvLyAvLyAgICAgb3B0aW9ucy5yb3dEZXNlbGVjdGlvbiA9IHRydWU7XHJcbiAgICAvLyAvLyB9XHJcbiAgICByZXR1cm4gb3B0aW9ucztcclxuXHJcbiAgfVxyXG5cclxuICBvbkdyaWRSZWFkeShwYXJhbXMpIHtcclxuICAgIHRoaXMuZ3JpZEFwaSA9IHBhcmFtcy5hcGk7XHJcbiAgICB0aGlzLmdyaWRDb2x1bW5BcGkgPSBwYXJhbXMuY29sdW1uQXBpO1xyXG4gIH1cclxufVxyXG5cclxuIl19