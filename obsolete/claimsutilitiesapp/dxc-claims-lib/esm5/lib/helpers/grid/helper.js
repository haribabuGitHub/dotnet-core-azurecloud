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
var GridHelper = /** @class */ (function () {
    function GridHelper() {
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
    GridHelper.prototype.gridEventRequest = /**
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
    GridHelper.prototype.gridSelectedRow = /**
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
    GridHelper.prototype.clearGridSelectedRow = /**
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
    GridHelper.prototype.gridAdditonalParams = /**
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
    GridHelper.prototype.loadGridOptions = /**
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
    GridHelper.prototype.onGridReady = /**
     * @param {?} params
     * @return {?}
     */
    function (params) {
        this.gridApi = params.api;
        this.gridColumnApi = params.columnApi;
    };
    GridHelper.decorators = [
        { type: Injectable, args: [{
                    providedIn: 'root'
                },] }
    ];
    /** @nocollapse */ GridHelper.ngInjectableDef = i0.ɵɵdefineInjectable({ factory: function GridHelper_Factory() { return new GridHelper(); }, token: GridHelper, providedIn: "root" });
    return GridHelper;
}());
export { GridHelper };
if (false) {
    /**
     * @type {?}
     * @private
     */
    GridHelper.prototype.gridEventCall;
    /**
     * @type {?}
     * @private
     */
    GridHelper.prototype.gridApi;
    /**
     * @type {?}
     * @private
     */
    GridHelper.prototype.gridColumnApi;
    /** @type {?} */
    GridHelper.prototype.gridEvent;
    /** @type {?} */
    GridHelper.prototype.gridMap;
    /** @type {?} */
    GridHelper.prototype.gridSelectedRows;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiaGVscGVyLmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLWNsYWltcy1saWIvIiwic291cmNlcyI6WyJsaWIvaGVscGVycy9ncmlkL2hlbHBlci50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxVQUFVLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFDM0MsT0FBTyxFQUFpQixTQUFTLEVBQUUsTUFBTSw4QkFBOEIsQ0FBQztBQUV4RSxPQUFPLEtBQUssU0FBUyxNQUFNLFdBQVcsQ0FBQztBQUN2QyxPQUFPLEVBQUUsT0FBTyxFQUFFLE1BQU0sTUFBTSxDQUFDOztBQUcvQjtJQUFBO1FBSVUsa0JBQWEsR0FBRyxJQUFJLE9BQU8sRUFBRSxDQUFDO1FBQzlCLFlBQU8sR0FBRyxJQUFJLENBQUM7UUFDZixrQkFBYSxHQUFHLElBQUksQ0FBQztRQUM3QixjQUFTLEdBQUcsSUFBSSxDQUFDLGFBQWEsQ0FBQyxZQUFZLEVBQUUsQ0FBQztRQUM5QyxZQUFPLEdBQVEsRUFBRSxDQUFDO1FBQ2xCLHFCQUFnQixHQUEwQixTQUFTLENBQUMsSUFBSSxDQUFDLEVBQUUsQ0FBQyxDQUFDO0tBdUU5RDs7Ozs7O0lBdEVDLHFDQUFnQjs7Ozs7SUFBaEIsVUFBaUIsU0FBaUIsRUFBRSxXQUFxQjs7WUFDakQsZ0JBQWdCLEdBQWtCO1lBQ3RDLFNBQVMsRUFBRSxTQUFTLENBQUMsTUFBTTtZQUMzQixpQkFBaUIsRUFBRSxXQUFXO1NBQy9CO1FBRUQsSUFBSSxDQUFDLGFBQWEsQ0FBQyxJQUFJLENBQUMsZ0JBQWdCLENBQUMsQ0FBQztJQUM1QyxDQUFDOzs7OztJQUVELG9DQUFlOzs7O0lBQWYsVUFBZ0IsSUFBVTtRQUN4QixJQUFJLElBQUksRUFBRTtZQUNSLElBQUksQ0FBQyxnQkFBZ0IsR0FBRyxTQUFTLENBQUMsSUFBSSxDQUFDLEVBQUUsQ0FBQyxDQUFDO1lBQzNDLEtBQUssSUFBSSxDQUFDLEdBQUcsQ0FBQyxFQUFFLENBQUMsR0FBRyxJQUFJLENBQUMsTUFBTSxFQUFFLENBQUMsRUFBRSxFQUFFO2dCQUNwQyxJQUFJLENBQUMsZ0JBQWdCLEdBQUcsSUFBSSxDQUFDLGdCQUFnQixDQUFDLElBQUksQ0FBQyxJQUFJLENBQUMsQ0FBQyxDQUFDLENBQUMsSUFBSSxDQUFDLENBQUM7YUFDbEU7U0FDRjtRQUNELE9BQU8sU0FBUyxDQUFDLE1BQU0sQ0FBQyxJQUFJLENBQUMsZ0JBQWdCLENBQUMsQ0FBQztJQUNqRCxDQUFDOzs7O0lBRUQseUNBQW9COzs7SUFBcEI7UUFDRSxJQUFJLENBQUMsZ0JBQWdCLEdBQUcsU0FBUyxDQUFDLElBQUksQ0FBQyxFQUFFLENBQUMsQ0FBQztJQUM3QyxDQUFDOzs7Ozs7SUFFRCx3Q0FBbUI7Ozs7O0lBQW5CLFVBQW9CLE1BQWMsRUFBRSxnQkFBc0I7UUFDeEQsSUFBSSxnQkFBZ0IsRUFBRTtZQUNwQixJQUFJLElBQUksQ0FBQyxPQUFPLENBQUMsTUFBTSxDQUFDLEVBQUU7Z0JBQ3hCLElBQUksQ0FBQyxPQUFPLENBQUMsTUFBTSxDQUFDLENBQUMsTUFBTSxHQUFHLGdCQUFnQixDQUFDO2FBQ2hEO2lCQUFNO2dCQUNMLElBQUksQ0FBQyxPQUFPLENBQUMsTUFBTSxDQUFDLEdBQUcsRUFBRSxDQUFDO2dCQUMxQixJQUFJLENBQUMsT0FBTyxDQUFDLE1BQU0sQ0FBQyxDQUFDLE1BQU0sR0FBRyxnQkFBZ0IsQ0FBQzthQUNoRDtTQUNGO1FBQ0QsT0FBTyxJQUFJLENBQUMsT0FBTyxDQUFDLE1BQU0sQ0FBQyxDQUFDLE1BQU0sQ0FBQztJQUNyQyxDQUFDOzs7OztJQUVELG9DQUFlOzs7O0lBQWYsVUFBZ0IsTUFBTTs7WUFDaEIsT0FBTyxHQUFnQjtZQUN6QixVQUFVLEVBQUUsRUFBRTtZQUNkLE9BQU8sRUFBRSxFQUFFO1lBQ1gsYUFBYSxFQUFFO2dCQUNiLFFBQVEsRUFBRSxJQUFJO2dCQUNkLE1BQU0sRUFBRSxLQUFLO2dCQUNiLFNBQVMsRUFBRSxJQUFJO2FBQ2hCO1lBQ0QsVUFBVSxFQUFFLEtBQUs7WUFDakIsdUJBQXVCLEVBQUUsSUFBSTtZQUM3QixjQUFjLEVBQUUsSUFBSTtZQUNwQixZQUFZLEVBQUUsSUFBSTtZQUNsQixTQUFTLEVBQUUsRUFBRTtZQUNiLE9BQU8sRUFBRTtnQkFDUCxlQUFlLEVBQUUsTUFBTTthQUN4QjtTQUNGO1FBRUQscUNBQXFDO1FBQ3JDLG1EQUFtRDtRQUNuRCxzREFBc0Q7UUFDdEQscURBQXFEO1FBQ3JELHNEQUFzRDtRQUN0RCwyREFBMkQ7UUFDM0Qsd0NBQXdDO1FBQ3hDLE9BQU87UUFDUCxPQUFPLE9BQU8sQ0FBQztJQUVqQixDQUFDOzs7OztJQUVELGdDQUFXOzs7O0lBQVgsVUFBWSxNQUFNO1FBQ2hCLElBQUksQ0FBQyxPQUFPLEdBQUcsTUFBTSxDQUFDLEdBQUcsQ0FBQztRQUMxQixJQUFJLENBQUMsYUFBYSxHQUFHLE1BQU0sQ0FBQyxTQUFTLENBQUM7SUFDeEMsQ0FBQzs7Z0JBL0VGLFVBQVUsU0FBQztvQkFDVixVQUFVLEVBQUUsTUFBTTtpQkFDbkI7OztxQkFURDtDQXVGQyxBQWhGRCxJQWdGQztTQTdFWSxVQUFVOzs7Ozs7SUFDckIsbUNBQXNDOzs7OztJQUN0Qyw2QkFBdUI7Ozs7O0lBQ3ZCLG1DQUE2Qjs7SUFDN0IsK0JBQThDOztJQUM5Qyw2QkFBa0I7O0lBQ2xCLHNDQUE2RCIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IEluamVjdGFibGUgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgSUV2ZW50UmVxdWVzdCwgRXZlbnRUeXBlIH0gZnJvbSAnLi4vLi4vbW9kZWxzL2dyaWQvZ3JpZC5tb2RlbCc7XHJcbmltcG9ydCB7IElSZXF1ZXN0IH0gZnJvbSAnLi4vLi4vbW9kZWxzL3N0YXJ0dXAvY29uZmlndXJhdGlvbi5tb2RlbCc7XHJcbmltcG9ydCAqIGFzIEltbXV0YWJsZSBmcm9tICdpbW11dGFibGUnO1xyXG5pbXBvcnQgeyBTdWJqZWN0IH0gZnJvbSAncnhqcyc7XHJcbmltcG9ydCB7IEdyaWRPcHRpb25zIH0gZnJvbSAnYWctZ3JpZC1jb21tdW5pdHknO1xyXG5cclxuQEluamVjdGFibGUoe1xyXG4gIHByb3ZpZGVkSW46ICdyb290J1xyXG59KVxyXG5leHBvcnQgY2xhc3MgR3JpZEhlbHBlciB7XHJcbiAgcHJpdmF0ZSBncmlkRXZlbnRDYWxsID0gbmV3IFN1YmplY3QoKTtcclxuICBwcml2YXRlIGdyaWRBcGkgPSBudWxsO1xyXG4gIHByaXZhdGUgZ3JpZENvbHVtbkFwaSA9IG51bGw7XHJcbiAgZ3JpZEV2ZW50ID0gdGhpcy5ncmlkRXZlbnRDYWxsLmFzT2JzZXJ2YWJsZSgpO1xyXG4gIGdyaWRNYXA6IGFueSA9IHt9O1xyXG4gIGdyaWRTZWxlY3RlZFJvd3M6IEltbXV0YWJsZS5MaXN0PGFueVtdPiA9IEltbXV0YWJsZS5MaXN0KFtdKTtcclxuICBncmlkRXZlbnRSZXF1ZXN0KGV2ZW50VHlwZTogc3RyaW5nLCBncmlkUmVxdWVzdDogSVJlcXVlc3QpIHtcclxuICAgIGNvbnN0IGdyaWRSZXF1ZXN0RXZlbnQ6IElFdmVudFJlcXVlc3QgPSB7XHJcbiAgICAgIGV2ZW50dHlwZTogRXZlbnRUeXBlLlJFTE9BRCxcclxuICAgICAgZ3JpZENvbmZpZ3VyYXRpb246IGdyaWRSZXF1ZXN0XHJcbiAgICB9O1xyXG5cclxuICAgIHRoaXMuZ3JpZEV2ZW50Q2FsbC5uZXh0KGdyaWRSZXF1ZXN0RXZlbnQpO1xyXG4gIH1cclxuXHJcbiAgZ3JpZFNlbGVjdGVkUm93KHJvd3M/OiBhbnkpIHtcclxuICAgIGlmIChyb3dzKSB7XHJcbiAgICAgIHRoaXMuZ3JpZFNlbGVjdGVkUm93cyA9IEltbXV0YWJsZS5MaXN0KFtdKTtcclxuICAgICAgZm9yIChsZXQgaSA9IDA7IGkgPCByb3dzLmxlbmd0aDsgaSsrKSB7XHJcbiAgICAgICAgdGhpcy5ncmlkU2VsZWN0ZWRSb3dzID0gdGhpcy5ncmlkU2VsZWN0ZWRSb3dzLnB1c2gocm93c1tpXS5kYXRhKTtcclxuICAgICAgfVxyXG4gICAgfVxyXG4gICAgcmV0dXJuIEltbXV0YWJsZS5mcm9tSlModGhpcy5ncmlkU2VsZWN0ZWRSb3dzKTtcclxuICB9XHJcblxyXG4gIGNsZWFyR3JpZFNlbGVjdGVkUm93KCkge1xyXG4gICAgdGhpcy5ncmlkU2VsZWN0ZWRSb3dzID0gSW1tdXRhYmxlLkxpc3QoW10pO1xyXG4gIH1cclxuXHJcbiAgZ3JpZEFkZGl0b25hbFBhcmFtcyhncmlkSWQ6IHN0cmluZywgYWRkaXRpb25hbFBhcmFtcz86IGFueSkge1xyXG4gICAgaWYgKGFkZGl0aW9uYWxQYXJhbXMpIHtcclxuICAgICAgaWYgKHRoaXMuZ3JpZE1hcFtncmlkSWRdKSB7XHJcbiAgICAgICAgdGhpcy5ncmlkTWFwW2dyaWRJZF0ucGFyYW1zID0gYWRkaXRpb25hbFBhcmFtcztcclxuICAgICAgfSBlbHNlIHtcclxuICAgICAgICB0aGlzLmdyaWRNYXBbZ3JpZElkXSA9IHt9O1xyXG4gICAgICAgIHRoaXMuZ3JpZE1hcFtncmlkSWRdLnBhcmFtcyA9IGFkZGl0aW9uYWxQYXJhbXM7XHJcbiAgICAgIH1cclxuICAgIH1cclxuICAgIHJldHVybiB0aGlzLmdyaWRNYXBbZ3JpZElkXS5wYXJhbXM7XHJcbiAgfVxyXG5cclxuICBsb2FkR3JpZE9wdGlvbnMob3B0aW9uKSB7XHJcbiAgICBsZXQgb3B0aW9uczogR3JpZE9wdGlvbnMgPSB7XHJcbiAgICAgIGNvbHVtbkRlZnM6IFtdLFxyXG4gICAgICByb3dEYXRhOiBbXSxcclxuICAgICAgZGVmYXVsdENvbERlZjoge1xyXG4gICAgICAgIHNvcnRhYmxlOiB0cnVlLFxyXG4gICAgICAgIGZpbHRlcjogZmFsc2UsXHJcbiAgICAgICAgcmVzaXphYmxlOiB0cnVlLFxyXG4gICAgICB9LFxyXG4gICAgICBwYWdpbmF0aW9uOiBmYWxzZSxcclxuICAgICAgc3VwcHJlc3NQYWdpbmF0aW9uUGFuZWw6IHRydWUsXHJcbiAgICAgIGZsb2F0aW5nRmlsdGVyOiB0cnVlLFxyXG4gICAgICBhY2NlbnRlZFNvcnQ6IHRydWUsXHJcbiAgICAgIHJvd0hlaWdodDogMzUsXHJcbiAgICAgIGNvbnRleHQ6IHtcclxuICAgICAgICBjb21wb25lbnRQYXJlbnQ6IG9wdGlvblxyXG4gICAgICB9XHJcbiAgICB9O1xyXG5cclxuICAgIC8vIC8vIGlmIChvcHRpb24uYWxsb3dSb3dTZWxlY3Rpb24pIHtcclxuICAgIC8vIC8vICAgb3B0aW9ucy5yb3dTZWxlY3Rpb24gPSBvcHRpb24ucm93U2VsZWN0aW9uO1xyXG4gICAgLy8gLy8gICAvLyB0c2xpbnQ6ZGlzYWJsZS1uZXh0LWxpbmU6IG5vLXN0cmluZy1saXRlcmFsXHJcbiAgICAvLyAvLyAgIG9wdGlvbnNbJ2NoZWNrYm94U2VsZWN0aW9uJ10gPSBpc0ZpcnN0Q29sdW1uO1xyXG4gICAgLy8gLy8gICAvLyB0c2xpbnQ6ZGlzYWJsZS1uZXh0LWxpbmU6IG5vLXN0cmluZy1saXRlcmFsXHJcbiAgICAvLyAvLyAgIG9wdGlvbnNbJ2hlYWRlckNoZWNrYm94U2VsZWN0aW9uJ10gPSBpc0ZpcnN0Q29sdW1uLFxyXG4gICAgLy8gLy8gICAgIG9wdGlvbnMucm93RGVzZWxlY3Rpb24gPSB0cnVlO1xyXG4gICAgLy8gLy8gfVxyXG4gICAgcmV0dXJuIG9wdGlvbnM7XHJcblxyXG4gIH1cclxuXHJcbiAgb25HcmlkUmVhZHkocGFyYW1zKSB7XHJcbiAgICB0aGlzLmdyaWRBcGkgPSBwYXJhbXMuYXBpO1xyXG4gICAgdGhpcy5ncmlkQ29sdW1uQXBpID0gcGFyYW1zLmNvbHVtbkFwaTtcclxuICB9XHJcbn1cclxuXHJcbiJdfQ==