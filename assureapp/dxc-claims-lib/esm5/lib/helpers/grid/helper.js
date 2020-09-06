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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiaGVscGVyLmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLWNsYWltcy1saWIvIiwic291cmNlcyI6WyJsaWIvaGVscGVycy9ncmlkL2hlbHBlci50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxVQUFVLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFDM0MsT0FBTyxFQUFpQixTQUFTLEVBQUUsTUFBTSw4QkFBOEIsQ0FBQztBQUV4RSxPQUFPLEtBQUssU0FBUyxNQUFNLFdBQVcsQ0FBQztBQUN2QyxPQUFPLEVBQUUsT0FBTyxFQUFFLE1BQU0sTUFBTSxDQUFDOztBQUcvQjtJQUFBO1FBSVUsa0JBQWEsR0FBRyxJQUFJLE9BQU8sRUFBRSxDQUFDO1FBQzlCLFlBQU8sR0FBRyxJQUFJLENBQUM7UUFDZixrQkFBYSxHQUFHLElBQUksQ0FBQztRQUM3QixjQUFTLEdBQUcsSUFBSSxDQUFDLGFBQWEsQ0FBQyxZQUFZLEVBQUUsQ0FBQztRQUM5QyxZQUFPLEdBQVEsRUFBRSxDQUFDO1FBQ2xCLHFCQUFnQixHQUEwQixTQUFTLENBQUMsSUFBSSxDQUFDLEVBQUUsQ0FBQyxDQUFDO0tBdUU5RDs7Ozs7O0lBdEVDLGlDQUFnQjs7Ozs7SUFBaEIsVUFBaUIsU0FBaUIsRUFBRSxXQUFxQjs7WUFDakQsZ0JBQWdCLEdBQWtCO1lBQ3RDLFNBQVMsRUFBRSxTQUFTLENBQUMsTUFBTTtZQUMzQixpQkFBaUIsRUFBRSxXQUFXO1NBQy9CO1FBRUQsSUFBSSxDQUFDLGFBQWEsQ0FBQyxJQUFJLENBQUMsZ0JBQWdCLENBQUMsQ0FBQztJQUM1QyxDQUFDOzs7OztJQUVELGdDQUFlOzs7O0lBQWYsVUFBZ0IsSUFBVTtRQUN4QixJQUFJLElBQUksRUFBRTtZQUNSLElBQUksQ0FBQyxnQkFBZ0IsR0FBRyxTQUFTLENBQUMsSUFBSSxDQUFDLEVBQUUsQ0FBQyxDQUFDO1lBQzNDLEtBQUssSUFBSSxDQUFDLEdBQUcsQ0FBQyxFQUFFLENBQUMsR0FBRyxJQUFJLENBQUMsTUFBTSxFQUFFLENBQUMsRUFBRSxFQUFFO2dCQUNwQyxJQUFJLENBQUMsZ0JBQWdCLEdBQUcsSUFBSSxDQUFDLGdCQUFnQixDQUFDLElBQUksQ0FBQyxJQUFJLENBQUMsQ0FBQyxDQUFDLENBQUMsSUFBSSxDQUFDLENBQUM7YUFDbEU7U0FDRjtRQUNELE9BQU8sU0FBUyxDQUFDLE1BQU0sQ0FBQyxJQUFJLENBQUMsZ0JBQWdCLENBQUMsQ0FBQztJQUNqRCxDQUFDOzs7O0lBRUQscUNBQW9COzs7SUFBcEI7UUFDRSxJQUFJLENBQUMsZ0JBQWdCLEdBQUcsU0FBUyxDQUFDLElBQUksQ0FBQyxFQUFFLENBQUMsQ0FBQztJQUM3QyxDQUFDOzs7Ozs7SUFFRCxvQ0FBbUI7Ozs7O0lBQW5CLFVBQW9CLE1BQWMsRUFBRSxnQkFBc0I7UUFDeEQsSUFBSSxnQkFBZ0IsRUFBRTtZQUNwQixJQUFJLElBQUksQ0FBQyxPQUFPLENBQUMsTUFBTSxDQUFDLEVBQUU7Z0JBQ3hCLElBQUksQ0FBQyxPQUFPLENBQUMsTUFBTSxDQUFDLENBQUMsTUFBTSxHQUFHLGdCQUFnQixDQUFDO2FBQ2hEO2lCQUFNO2dCQUNMLElBQUksQ0FBQyxPQUFPLENBQUMsTUFBTSxDQUFDLEdBQUcsRUFBRSxDQUFDO2dCQUMxQixJQUFJLENBQUMsT0FBTyxDQUFDLE1BQU0sQ0FBQyxDQUFDLE1BQU0sR0FBRyxnQkFBZ0IsQ0FBQzthQUNoRDtTQUNGO1FBQ0QsT0FBTyxJQUFJLENBQUMsT0FBTyxDQUFDLE1BQU0sQ0FBQyxDQUFDLE1BQU0sQ0FBQztJQUNyQyxDQUFDOzs7OztJQUVELGdDQUFlOzs7O0lBQWYsVUFBZ0IsTUFBTTs7WUFDaEIsT0FBTyxHQUFnQjtZQUN6QixVQUFVLEVBQUUsRUFBRTtZQUNkLE9BQU8sRUFBRSxFQUFFO1lBQ1gsYUFBYSxFQUFFLElBQUk7WUFDbkIsWUFBWSxFQUFFLElBQUk7WUFDbEIsZUFBZSxFQUFFLElBQUk7WUFDckIsVUFBVSxFQUFFLEtBQUs7WUFDakIsdUJBQXVCLEVBQUUsSUFBSTtZQUM3Qix1QkFBdUIsRUFBRSxLQUFLO1lBQzlCLHNCQUFzQixFQUFFLEtBQUs7WUFDN0IsY0FBYyxFQUFFLElBQUk7WUFDcEIsWUFBWSxFQUFFLElBQUk7WUFDbEIsU0FBUyxFQUFFLEVBQUU7WUFDYixPQUFPLEVBQUU7Z0JBQ1AsZUFBZSxFQUFFLE1BQU07YUFDeEI7U0FDRjtRQUVELHFDQUFxQztRQUNyQyxtREFBbUQ7UUFDbkQsc0RBQXNEO1FBQ3RELHFEQUFxRDtRQUNyRCxzREFBc0Q7UUFDdEQsMkRBQTJEO1FBQzNELHdDQUF3QztRQUN4QyxPQUFPO1FBQ1AsT0FBTyxPQUFPLENBQUM7SUFFakIsQ0FBQzs7Ozs7SUFFRCw0QkFBVzs7OztJQUFYLFVBQVksTUFBTTtRQUNoQixJQUFJLENBQUMsT0FBTyxHQUFHLE1BQU0sQ0FBQyxHQUFHLENBQUM7UUFDMUIsSUFBSSxDQUFDLGFBQWEsR0FBRyxNQUFNLENBQUMsU0FBUyxDQUFDO0lBQ3hDLENBQUM7O2dCQS9FRixVQUFVLFNBQUM7b0JBQ1YsVUFBVSxFQUFFLE1BQU07aUJBQ25COzs7aUJBVEQ7Q0F1RkMsQUFoRkQsSUFnRkM7U0E3RVksTUFBTTs7Ozs7O0lBQ2pCLCtCQUFzQzs7Ozs7SUFDdEMseUJBQXVCOzs7OztJQUN2QiwrQkFBNkI7O0lBQzdCLDJCQUE4Qzs7SUFDOUMseUJBQWtCOztJQUNsQixrQ0FBNkQiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBJbmplY3RhYmxlIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IElFdmVudFJlcXVlc3QsIEV2ZW50VHlwZSB9IGZyb20gJy4uLy4uL21vZGVscy9ncmlkL2dyaWQubW9kZWwnO1xyXG5pbXBvcnQgeyBJUmVxdWVzdCB9IGZyb20gJy4uLy4uL21vZGVscy9zdGFydHVwL2NvbmZpZ3VyYXRpb24ubW9kZWwnO1xyXG5pbXBvcnQgKiBhcyBJbW11dGFibGUgZnJvbSAnaW1tdXRhYmxlJztcclxuaW1wb3J0IHsgU3ViamVjdCB9IGZyb20gJ3J4anMnO1xyXG5pbXBvcnQgeyBHcmlkT3B0aW9ucyB9IGZyb20gJ2FnLWdyaWQtY29tbXVuaXR5JztcclxuXHJcbkBJbmplY3RhYmxlKHtcclxuICBwcm92aWRlZEluOiAncm9vdCdcclxufSlcclxuZXhwb3J0IGNsYXNzIEhlbHBlciB7XHJcbiAgcHJpdmF0ZSBncmlkRXZlbnRDYWxsID0gbmV3IFN1YmplY3QoKTtcclxuICBwcml2YXRlIGdyaWRBcGkgPSBudWxsO1xyXG4gIHByaXZhdGUgZ3JpZENvbHVtbkFwaSA9IG51bGw7XHJcbiAgZ3JpZEV2ZW50ID0gdGhpcy5ncmlkRXZlbnRDYWxsLmFzT2JzZXJ2YWJsZSgpO1xyXG4gIGdyaWRNYXA6IGFueSA9IHt9O1xyXG4gIGdyaWRTZWxlY3RlZFJvd3M6IEltbXV0YWJsZS5MaXN0PGFueVtdPiA9IEltbXV0YWJsZS5MaXN0KFtdKTtcclxuICBncmlkRXZlbnRSZXF1ZXN0KGV2ZW50VHlwZTogc3RyaW5nLCBncmlkUmVxdWVzdDogSVJlcXVlc3QpIHtcclxuICAgIGNvbnN0IGdyaWRSZXF1ZXN0RXZlbnQ6IElFdmVudFJlcXVlc3QgPSB7XHJcbiAgICAgIGV2ZW50dHlwZTogRXZlbnRUeXBlLlJFTE9BRCxcclxuICAgICAgZ3JpZENvbmZpZ3VyYXRpb246IGdyaWRSZXF1ZXN0XHJcbiAgICB9O1xyXG5cclxuICAgIHRoaXMuZ3JpZEV2ZW50Q2FsbC5uZXh0KGdyaWRSZXF1ZXN0RXZlbnQpO1xyXG4gIH1cclxuXHJcbiAgZ3JpZFNlbGVjdGVkUm93KHJvd3M/OiBhbnkpIHtcclxuICAgIGlmIChyb3dzKSB7XHJcbiAgICAgIHRoaXMuZ3JpZFNlbGVjdGVkUm93cyA9IEltbXV0YWJsZS5MaXN0KFtdKTtcclxuICAgICAgZm9yIChsZXQgaSA9IDA7IGkgPCByb3dzLmxlbmd0aDsgaSsrKSB7XHJcbiAgICAgICAgdGhpcy5ncmlkU2VsZWN0ZWRSb3dzID0gdGhpcy5ncmlkU2VsZWN0ZWRSb3dzLnB1c2gocm93c1tpXS5kYXRhKTtcclxuICAgICAgfVxyXG4gICAgfVxyXG4gICAgcmV0dXJuIEltbXV0YWJsZS5mcm9tSlModGhpcy5ncmlkU2VsZWN0ZWRSb3dzKTtcclxuICB9XHJcblxyXG4gIGNsZWFyR3JpZFNlbGVjdGVkUm93KCkge1xyXG4gICAgdGhpcy5ncmlkU2VsZWN0ZWRSb3dzID0gSW1tdXRhYmxlLkxpc3QoW10pO1xyXG4gIH1cclxuXHJcbiAgZ3JpZEFkZGl0b25hbFBhcmFtcyhncmlkSWQ6IHN0cmluZywgYWRkaXRpb25hbFBhcmFtcz86IGFueSkge1xyXG4gICAgaWYgKGFkZGl0aW9uYWxQYXJhbXMpIHtcclxuICAgICAgaWYgKHRoaXMuZ3JpZE1hcFtncmlkSWRdKSB7XHJcbiAgICAgICAgdGhpcy5ncmlkTWFwW2dyaWRJZF0ucGFyYW1zID0gYWRkaXRpb25hbFBhcmFtcztcclxuICAgICAgfSBlbHNlIHtcclxuICAgICAgICB0aGlzLmdyaWRNYXBbZ3JpZElkXSA9IHt9O1xyXG4gICAgICAgIHRoaXMuZ3JpZE1hcFtncmlkSWRdLnBhcmFtcyA9IGFkZGl0aW9uYWxQYXJhbXM7XHJcbiAgICAgIH1cclxuICAgIH1cclxuICAgIHJldHVybiB0aGlzLmdyaWRNYXBbZ3JpZElkXS5wYXJhbXM7XHJcbiAgfVxyXG5cclxuICBsb2FkR3JpZE9wdGlvbnMob3B0aW9uKSB7XHJcbiAgICBsZXQgb3B0aW9uczogR3JpZE9wdGlvbnMgPSB7XHJcbiAgICAgIGNvbHVtbkRlZnM6IFtdLFxyXG4gICAgICByb3dEYXRhOiBbXSxcclxuICAgICAgZW5hYmxlU29ydGluZzogdHJ1ZSxcclxuICAgICAgZW5hYmxlRmlsdGVyOiB0cnVlLFxyXG4gICAgICBlbmFibGVDb2xSZXNpemU6IHRydWUsXHJcbiAgICAgIHBhZ2luYXRpb246IGZhbHNlLFxyXG4gICAgICBzdXBwcmVzc1BhZ2luYXRpb25QYW5lbDogdHJ1ZSxcclxuICAgICAgZW5hYmxlU2VydmVyU2lkZVNvcnRpbmc6IGZhbHNlLFxyXG4gICAgICBlbmFibGVTZXJ2ZXJTaWRlRmlsdGVyOiBmYWxzZSxcclxuICAgICAgZmxvYXRpbmdGaWx0ZXI6IHRydWUsXHJcbiAgICAgIGFjY2VudGVkU29ydDogdHJ1ZSxcclxuICAgICAgcm93SGVpZ2h0OiAzNSxcclxuICAgICAgY29udGV4dDoge1xyXG4gICAgICAgIGNvbXBvbmVudFBhcmVudDogb3B0aW9uXHJcbiAgICAgIH1cclxuICAgIH07XHJcblxyXG4gICAgLy8gLy8gaWYgKG9wdGlvbi5hbGxvd1Jvd1NlbGVjdGlvbikge1xyXG4gICAgLy8gLy8gICBvcHRpb25zLnJvd1NlbGVjdGlvbiA9IG9wdGlvbi5yb3dTZWxlY3Rpb247XHJcbiAgICAvLyAvLyAgIC8vIHRzbGludDpkaXNhYmxlLW5leHQtbGluZTogbm8tc3RyaW5nLWxpdGVyYWxcclxuICAgIC8vIC8vICAgb3B0aW9uc1snY2hlY2tib3hTZWxlY3Rpb24nXSA9IGlzRmlyc3RDb2x1bW47XHJcbiAgICAvLyAvLyAgIC8vIHRzbGludDpkaXNhYmxlLW5leHQtbGluZTogbm8tc3RyaW5nLWxpdGVyYWxcclxuICAgIC8vIC8vICAgb3B0aW9uc1snaGVhZGVyQ2hlY2tib3hTZWxlY3Rpb24nXSA9IGlzRmlyc3RDb2x1bW4sXHJcbiAgICAvLyAvLyAgICAgb3B0aW9ucy5yb3dEZXNlbGVjdGlvbiA9IHRydWU7XHJcbiAgICAvLyAvLyB9XHJcbiAgICByZXR1cm4gb3B0aW9ucztcclxuXHJcbiAgfVxyXG5cclxuICBvbkdyaWRSZWFkeShwYXJhbXMpIHtcclxuICAgIHRoaXMuZ3JpZEFwaSA9IHBhcmFtcy5hcGk7XHJcbiAgICB0aGlzLmdyaWRDb2x1bW5BcGkgPSBwYXJhbXMuY29sdW1uQXBpO1xyXG4gIH1cclxufVxyXG5cclxuIl19