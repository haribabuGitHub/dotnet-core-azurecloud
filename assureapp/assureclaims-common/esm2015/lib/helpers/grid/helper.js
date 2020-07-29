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
export class Helper {
    constructor() {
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
    gridEventRequest(eventType, gridRequest) {
        /** @type {?} */
        const gridRequestEvent = {
            eventtype: EventType.RELOAD,
            gridConfiguration: gridRequest
        };
        this.gridEventCall.next(gridRequestEvent);
    }
    /**
     * @param {?=} rows
     * @return {?}
     */
    gridSelectedRow(rows) {
        if (rows) {
            this.gridSelectedRows = Immutable.List([]);
            for (let i = 0; i < rows.length; i++) {
                this.gridSelectedRows = this.gridSelectedRows.push(rows[i].data);
            }
        }
        return Immutable.fromJS(this.gridSelectedRows);
    }
    /**
     * @param {?} gridId
     * @param {?=} additionalParams
     * @return {?}
     */
    gridAdditonalParams(gridId, additionalParams) {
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
    }
    /**
     * @param {?} option
     * @return {?}
     */
    loadGridOptions(option) {
        /** @type {?} */
        let options = {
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
    }
    /**
     * @param {?} params
     * @return {?}
     */
    onGridReady(params) {
        this.gridApi = params.api;
        this.gridColumnApi = params.columnApi;
    }
}
Helper.decorators = [
    { type: Injectable, args: [{
                providedIn: 'root'
            },] }
];
/** @nocollapse */ Helper.ngInjectableDef = i0.ɵɵdefineInjectable({ factory: function Helper_Factory() { return new Helper(); }, token: Helper, providedIn: "root" });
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiaGVscGVyLmpzIiwic291cmNlUm9vdCI6Im5nOi8vYXNzdXJlY2xhaW1zLWNvbW1vbi8iLCJzb3VyY2VzIjpbImxpYi9oZWxwZXJzL2dyaWQvaGVscGVyLnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7O0FBQUEsT0FBTyxFQUFFLFVBQVUsRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUMzQyxPQUFPLEVBQWlCLFNBQVMsRUFBRSxNQUFNLDhCQUE4QixDQUFDO0FBRXhFLE9BQU8sS0FBSyxTQUFTLE1BQU0sV0FBVyxDQUFDO0FBQ3ZDLE9BQU8sRUFBRSxPQUFPLEVBQUUsTUFBTSxNQUFNLENBQUM7O0FBTS9CLE1BQU0sT0FBTyxNQUFNO0lBSG5CO1FBSVUsa0JBQWEsR0FBRyxJQUFJLE9BQU8sRUFBRSxDQUFDO1FBQzlCLFlBQU8sR0FBRyxJQUFJLENBQUM7UUFDZixrQkFBYSxHQUFHLElBQUksQ0FBQztRQUM3QixjQUFTLEdBQUcsSUFBSSxDQUFDLGFBQWEsQ0FBQyxZQUFZLEVBQUUsQ0FBQztRQUM5QyxZQUFPLEdBQVEsRUFBRSxDQUFDO1FBQ2xCLHFCQUFnQixHQUEwQixTQUFTLENBQUMsSUFBSSxDQUFDLEVBQUUsQ0FBQyxDQUFDO0tBa0U5RDs7Ozs7O0lBakVDLGdCQUFnQixDQUFDLFNBQWlCLEVBQUUsV0FBcUI7O2NBQ2pELGdCQUFnQixHQUFrQjtZQUN0QyxTQUFTLEVBQUUsU0FBUyxDQUFDLE1BQU07WUFDM0IsaUJBQWlCLEVBQUUsV0FBVztTQUMvQjtRQUVELElBQUksQ0FBQyxhQUFhLENBQUMsSUFBSSxDQUFDLGdCQUFnQixDQUFDLENBQUM7SUFDNUMsQ0FBQzs7Ozs7SUFFRCxlQUFlLENBQUMsSUFBVTtRQUN4QixJQUFJLElBQUksRUFBRTtZQUNSLElBQUksQ0FBQyxnQkFBZ0IsR0FBRyxTQUFTLENBQUMsSUFBSSxDQUFDLEVBQUUsQ0FBQyxDQUFDO1lBQzNDLEtBQUssSUFBSSxDQUFDLEdBQUcsQ0FBQyxFQUFFLENBQUMsR0FBRyxJQUFJLENBQUMsTUFBTSxFQUFFLENBQUMsRUFBRSxFQUFFO2dCQUNwQyxJQUFJLENBQUMsZ0JBQWdCLEdBQUcsSUFBSSxDQUFDLGdCQUFnQixDQUFDLElBQUksQ0FBQyxJQUFJLENBQUMsQ0FBQyxDQUFDLENBQUMsSUFBSSxDQUFDLENBQUM7YUFDbEU7U0FDRjtRQUNELE9BQU8sU0FBUyxDQUFDLE1BQU0sQ0FBQyxJQUFJLENBQUMsZ0JBQWdCLENBQUMsQ0FBQztJQUNqRCxDQUFDOzs7Ozs7SUFFRCxtQkFBbUIsQ0FBQyxNQUFjLEVBQUUsZ0JBQXNCO1FBQ3hELElBQUksZ0JBQWdCLEVBQUU7WUFDcEIsSUFBSSxJQUFJLENBQUMsT0FBTyxDQUFDLE1BQU0sQ0FBQyxFQUFFO2dCQUN4QixJQUFJLENBQUMsT0FBTyxDQUFDLE1BQU0sQ0FBQyxDQUFDLE1BQU0sR0FBRyxnQkFBZ0IsQ0FBQzthQUNoRDtpQkFBTTtnQkFDTCxJQUFJLENBQUMsT0FBTyxDQUFDLE1BQU0sQ0FBQyxHQUFHLEVBQUUsQ0FBQztnQkFDMUIsSUFBSSxDQUFDLE9BQU8sQ0FBQyxNQUFNLENBQUMsQ0FBQyxNQUFNLEdBQUcsZ0JBQWdCLENBQUM7YUFDaEQ7U0FDRjtRQUNELE9BQU8sSUFBSSxDQUFDLE9BQU8sQ0FBQyxNQUFNLENBQUMsQ0FBQyxNQUFNLENBQUM7SUFDckMsQ0FBQzs7Ozs7SUFFRCxlQUFlLENBQUMsTUFBTTs7WUFDaEIsT0FBTyxHQUFnQjtZQUN6QixVQUFVLEVBQUUsRUFBRTtZQUNkLE9BQU8sRUFBRSxFQUFFO1lBQ1gsYUFBYSxFQUFFLElBQUk7WUFDbkIsWUFBWSxFQUFFLElBQUk7WUFDbEIsZUFBZSxFQUFFLElBQUk7WUFDckIsVUFBVSxFQUFFLEtBQUs7WUFDakIsdUJBQXVCLEVBQUUsSUFBSTtZQUM3Qix1QkFBdUIsRUFBRSxLQUFLO1lBQzlCLHNCQUFzQixFQUFFLEtBQUs7WUFDN0IsY0FBYyxFQUFFLElBQUk7WUFDcEIsU0FBUyxFQUFFLEVBQUU7WUFDYixPQUFPLEVBQUU7Z0JBQ1AsZUFBZSxFQUFFLE1BQU07YUFDeEI7U0FDRjtRQUVELHFDQUFxQztRQUNyQyxtREFBbUQ7UUFDbkQsc0RBQXNEO1FBQ3RELHFEQUFxRDtRQUNyRCxzREFBc0Q7UUFDdEQsMkRBQTJEO1FBQzNELHdDQUF3QztRQUN4QyxPQUFPO1FBQ1AsT0FBTyxPQUFPLENBQUM7SUFFakIsQ0FBQzs7Ozs7SUFFRCxXQUFXLENBQUMsTUFBTTtRQUNoQixJQUFJLENBQUMsT0FBTyxHQUFHLE1BQU0sQ0FBQyxHQUFHLENBQUM7UUFDMUIsSUFBSSxDQUFDLGFBQWEsR0FBRyxNQUFNLENBQUMsU0FBUyxDQUFDO0lBQ3hDLENBQUM7OztZQTFFRixVQUFVLFNBQUM7Z0JBQ1YsVUFBVSxFQUFFLE1BQU07YUFDbkI7Ozs7Ozs7O0lBRUMsK0JBQXNDOzs7OztJQUN0Qyx5QkFBdUI7Ozs7O0lBQ3ZCLCtCQUE2Qjs7SUFDN0IsMkJBQThDOztJQUM5Qyx5QkFBa0I7O0lBQ2xCLGtDQUE2RCIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IEluamVjdGFibGUgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgSUV2ZW50UmVxdWVzdCwgRXZlbnRUeXBlIH0gZnJvbSAnLi4vLi4vbW9kZWxzL2dyaWQvZ3JpZC5tb2RlbCc7XHJcbmltcG9ydCB7IElSZXF1ZXN0IH0gZnJvbSAnLi4vLi4vbW9kZWxzL3N0YXJ0dXAvY29uZmlndXJhdGlvbi5tb2RlbCc7XHJcbmltcG9ydCAqIGFzIEltbXV0YWJsZSBmcm9tICdpbW11dGFibGUnO1xyXG5pbXBvcnQgeyBTdWJqZWN0IH0gZnJvbSAncnhqcyc7XHJcbmltcG9ydCB7IEdyaWRPcHRpb25zIH0gZnJvbSAnYWctZ3JpZC1jb21tdW5pdHknO1xyXG5cclxuQEluamVjdGFibGUoe1xyXG4gIHByb3ZpZGVkSW46ICdyb290J1xyXG59KVxyXG5leHBvcnQgY2xhc3MgSGVscGVyIHtcclxuICBwcml2YXRlIGdyaWRFdmVudENhbGwgPSBuZXcgU3ViamVjdCgpO1xyXG4gIHByaXZhdGUgZ3JpZEFwaSA9IG51bGw7XHJcbiAgcHJpdmF0ZSBncmlkQ29sdW1uQXBpID0gbnVsbDtcclxuICBncmlkRXZlbnQgPSB0aGlzLmdyaWRFdmVudENhbGwuYXNPYnNlcnZhYmxlKCk7XHJcbiAgZ3JpZE1hcDogYW55ID0ge307XHJcbiAgZ3JpZFNlbGVjdGVkUm93czogSW1tdXRhYmxlLkxpc3Q8YW55W10+ID0gSW1tdXRhYmxlLkxpc3QoW10pO1xyXG4gIGdyaWRFdmVudFJlcXVlc3QoZXZlbnRUeXBlOiBzdHJpbmcsIGdyaWRSZXF1ZXN0OiBJUmVxdWVzdCkge1xyXG4gICAgY29uc3QgZ3JpZFJlcXVlc3RFdmVudDogSUV2ZW50UmVxdWVzdCA9IHtcclxuICAgICAgZXZlbnR0eXBlOiBFdmVudFR5cGUuUkVMT0FELFxyXG4gICAgICBncmlkQ29uZmlndXJhdGlvbjogZ3JpZFJlcXVlc3RcclxuICAgIH07XHJcblxyXG4gICAgdGhpcy5ncmlkRXZlbnRDYWxsLm5leHQoZ3JpZFJlcXVlc3RFdmVudCk7XHJcbiAgfVxyXG5cclxuICBncmlkU2VsZWN0ZWRSb3cocm93cz86IGFueSkge1xyXG4gICAgaWYgKHJvd3MpIHtcclxuICAgICAgdGhpcy5ncmlkU2VsZWN0ZWRSb3dzID0gSW1tdXRhYmxlLkxpc3QoW10pO1xyXG4gICAgICBmb3IgKGxldCBpID0gMDsgaSA8IHJvd3MubGVuZ3RoOyBpKyspIHtcclxuICAgICAgICB0aGlzLmdyaWRTZWxlY3RlZFJvd3MgPSB0aGlzLmdyaWRTZWxlY3RlZFJvd3MucHVzaChyb3dzW2ldLmRhdGEpO1xyXG4gICAgICB9XHJcbiAgICB9XHJcbiAgICByZXR1cm4gSW1tdXRhYmxlLmZyb21KUyh0aGlzLmdyaWRTZWxlY3RlZFJvd3MpO1xyXG4gIH1cclxuXHJcbiAgZ3JpZEFkZGl0b25hbFBhcmFtcyhncmlkSWQ6IHN0cmluZywgYWRkaXRpb25hbFBhcmFtcz86IGFueSkge1xyXG4gICAgaWYgKGFkZGl0aW9uYWxQYXJhbXMpIHtcclxuICAgICAgaWYgKHRoaXMuZ3JpZE1hcFtncmlkSWRdKSB7XHJcbiAgICAgICAgdGhpcy5ncmlkTWFwW2dyaWRJZF0ucGFyYW1zID0gYWRkaXRpb25hbFBhcmFtcztcclxuICAgICAgfSBlbHNlIHtcclxuICAgICAgICB0aGlzLmdyaWRNYXBbZ3JpZElkXSA9IHt9O1xyXG4gICAgICAgIHRoaXMuZ3JpZE1hcFtncmlkSWRdLnBhcmFtcyA9IGFkZGl0aW9uYWxQYXJhbXM7XHJcbiAgICAgIH1cclxuICAgIH1cclxuICAgIHJldHVybiB0aGlzLmdyaWRNYXBbZ3JpZElkXS5wYXJhbXM7XHJcbiAgfVxyXG5cclxuICBsb2FkR3JpZE9wdGlvbnMob3B0aW9uKSB7XHJcbiAgICBsZXQgb3B0aW9uczogR3JpZE9wdGlvbnMgPSB7XHJcbiAgICAgIGNvbHVtbkRlZnM6IFtdLFxyXG4gICAgICByb3dEYXRhOiBbXSxcclxuICAgICAgZW5hYmxlU29ydGluZzogdHJ1ZSxcclxuICAgICAgZW5hYmxlRmlsdGVyOiB0cnVlLFxyXG4gICAgICBlbmFibGVDb2xSZXNpemU6IHRydWUsXHJcbiAgICAgIHBhZ2luYXRpb246IGZhbHNlLFxyXG4gICAgICBzdXBwcmVzc1BhZ2luYXRpb25QYW5lbDogdHJ1ZSxcclxuICAgICAgZW5hYmxlU2VydmVyU2lkZVNvcnRpbmc6IGZhbHNlLFxyXG4gICAgICBlbmFibGVTZXJ2ZXJTaWRlRmlsdGVyOiBmYWxzZSxcclxuICAgICAgZmxvYXRpbmdGaWx0ZXI6IHRydWUsXHJcbiAgICAgIHJvd0hlaWdodDogMzUsXHJcbiAgICAgIGNvbnRleHQ6IHtcclxuICAgICAgICBjb21wb25lbnRQYXJlbnQ6IG9wdGlvblxyXG4gICAgICB9XHJcbiAgICB9O1xyXG5cclxuICAgIC8vIC8vIGlmIChvcHRpb24uYWxsb3dSb3dTZWxlY3Rpb24pIHtcclxuICAgIC8vIC8vICAgb3B0aW9ucy5yb3dTZWxlY3Rpb24gPSBvcHRpb24ucm93U2VsZWN0aW9uO1xyXG4gICAgLy8gLy8gICAvLyB0c2xpbnQ6ZGlzYWJsZS1uZXh0LWxpbmU6IG5vLXN0cmluZy1saXRlcmFsXHJcbiAgICAvLyAvLyAgIG9wdGlvbnNbJ2NoZWNrYm94U2VsZWN0aW9uJ10gPSBpc0ZpcnN0Q29sdW1uO1xyXG4gICAgLy8gLy8gICAvLyB0c2xpbnQ6ZGlzYWJsZS1uZXh0LWxpbmU6IG5vLXN0cmluZy1saXRlcmFsXHJcbiAgICAvLyAvLyAgIG9wdGlvbnNbJ2hlYWRlckNoZWNrYm94U2VsZWN0aW9uJ10gPSBpc0ZpcnN0Q29sdW1uLFxyXG4gICAgLy8gLy8gICAgIG9wdGlvbnMucm93RGVzZWxlY3Rpb24gPSB0cnVlO1xyXG4gICAgLy8gLy8gfVxyXG4gICAgcmV0dXJuIG9wdGlvbnM7XHJcblxyXG4gIH1cclxuXHJcbiAgb25HcmlkUmVhZHkocGFyYW1zKSB7XHJcbiAgICB0aGlzLmdyaWRBcGkgPSBwYXJhbXMuYXBpO1xyXG4gICAgdGhpcy5ncmlkQ29sdW1uQXBpID0gcGFyYW1zLmNvbHVtbkFwaTtcclxuICB9XHJcbn1cclxuXHJcbiJdfQ==