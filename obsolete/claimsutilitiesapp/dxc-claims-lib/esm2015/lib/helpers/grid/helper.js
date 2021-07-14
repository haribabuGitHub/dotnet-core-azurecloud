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
export class GridHelper {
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
     * @return {?}
     */
    clearGridSelectedRow() {
        this.gridSelectedRows = Immutable.List([]);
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
GridHelper.decorators = [
    { type: Injectable, args: [{
                providedIn: 'root'
            },] }
];
/** @nocollapse */ GridHelper.ngInjectableDef = i0.ɵɵdefineInjectable({ factory: function GridHelper_Factory() { return new GridHelper(); }, token: GridHelper, providedIn: "root" });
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiaGVscGVyLmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLWNsYWltcy1saWIvIiwic291cmNlcyI6WyJsaWIvaGVscGVycy9ncmlkL2hlbHBlci50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxVQUFVLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFDM0MsT0FBTyxFQUFpQixTQUFTLEVBQUUsTUFBTSw4QkFBOEIsQ0FBQztBQUV4RSxPQUFPLEtBQUssU0FBUyxNQUFNLFdBQVcsQ0FBQztBQUN2QyxPQUFPLEVBQUUsT0FBTyxFQUFFLE1BQU0sTUFBTSxDQUFDOztBQU0vQixNQUFNLE9BQU8sVUFBVTtJQUh2QjtRQUlVLGtCQUFhLEdBQUcsSUFBSSxPQUFPLEVBQUUsQ0FBQztRQUM5QixZQUFPLEdBQUcsSUFBSSxDQUFDO1FBQ2Ysa0JBQWEsR0FBRyxJQUFJLENBQUM7UUFDN0IsY0FBUyxHQUFHLElBQUksQ0FBQyxhQUFhLENBQUMsWUFBWSxFQUFFLENBQUM7UUFDOUMsWUFBTyxHQUFRLEVBQUUsQ0FBQztRQUNsQixxQkFBZ0IsR0FBMEIsU0FBUyxDQUFDLElBQUksQ0FBQyxFQUFFLENBQUMsQ0FBQztLQXVFOUQ7Ozs7OztJQXRFQyxnQkFBZ0IsQ0FBQyxTQUFpQixFQUFFLFdBQXFCOztjQUNqRCxnQkFBZ0IsR0FBa0I7WUFDdEMsU0FBUyxFQUFFLFNBQVMsQ0FBQyxNQUFNO1lBQzNCLGlCQUFpQixFQUFFLFdBQVc7U0FDL0I7UUFFRCxJQUFJLENBQUMsYUFBYSxDQUFDLElBQUksQ0FBQyxnQkFBZ0IsQ0FBQyxDQUFDO0lBQzVDLENBQUM7Ozs7O0lBRUQsZUFBZSxDQUFDLElBQVU7UUFDeEIsSUFBSSxJQUFJLEVBQUU7WUFDUixJQUFJLENBQUMsZ0JBQWdCLEdBQUcsU0FBUyxDQUFDLElBQUksQ0FBQyxFQUFFLENBQUMsQ0FBQztZQUMzQyxLQUFLLElBQUksQ0FBQyxHQUFHLENBQUMsRUFBRSxDQUFDLEdBQUcsSUFBSSxDQUFDLE1BQU0sRUFBRSxDQUFDLEVBQUUsRUFBRTtnQkFDcEMsSUFBSSxDQUFDLGdCQUFnQixHQUFHLElBQUksQ0FBQyxnQkFBZ0IsQ0FBQyxJQUFJLENBQUMsSUFBSSxDQUFDLENBQUMsQ0FBQyxDQUFDLElBQUksQ0FBQyxDQUFDO2FBQ2xFO1NBQ0Y7UUFDRCxPQUFPLFNBQVMsQ0FBQyxNQUFNLENBQUMsSUFBSSxDQUFDLGdCQUFnQixDQUFDLENBQUM7SUFDakQsQ0FBQzs7OztJQUVELG9CQUFvQjtRQUNsQixJQUFJLENBQUMsZ0JBQWdCLEdBQUcsU0FBUyxDQUFDLElBQUksQ0FBQyxFQUFFLENBQUMsQ0FBQztJQUM3QyxDQUFDOzs7Ozs7SUFFRCxtQkFBbUIsQ0FBQyxNQUFjLEVBQUUsZ0JBQXNCO1FBQ3hELElBQUksZ0JBQWdCLEVBQUU7WUFDcEIsSUFBSSxJQUFJLENBQUMsT0FBTyxDQUFDLE1BQU0sQ0FBQyxFQUFFO2dCQUN4QixJQUFJLENBQUMsT0FBTyxDQUFDLE1BQU0sQ0FBQyxDQUFDLE1BQU0sR0FBRyxnQkFBZ0IsQ0FBQzthQUNoRDtpQkFBTTtnQkFDTCxJQUFJLENBQUMsT0FBTyxDQUFDLE1BQU0sQ0FBQyxHQUFHLEVBQUUsQ0FBQztnQkFDMUIsSUFBSSxDQUFDLE9BQU8sQ0FBQyxNQUFNLENBQUMsQ0FBQyxNQUFNLEdBQUcsZ0JBQWdCLENBQUM7YUFDaEQ7U0FDRjtRQUNELE9BQU8sSUFBSSxDQUFDLE9BQU8sQ0FBQyxNQUFNLENBQUMsQ0FBQyxNQUFNLENBQUM7SUFDckMsQ0FBQzs7Ozs7SUFFRCxlQUFlLENBQUMsTUFBTTs7WUFDaEIsT0FBTyxHQUFnQjtZQUN6QixVQUFVLEVBQUUsRUFBRTtZQUNkLE9BQU8sRUFBRSxFQUFFO1lBQ1gsYUFBYSxFQUFFO2dCQUNiLFFBQVEsRUFBRSxJQUFJO2dCQUNkLE1BQU0sRUFBRSxLQUFLO2dCQUNiLFNBQVMsRUFBRSxJQUFJO2FBQ2hCO1lBQ0QsVUFBVSxFQUFFLEtBQUs7WUFDakIsdUJBQXVCLEVBQUUsSUFBSTtZQUM3QixjQUFjLEVBQUUsSUFBSTtZQUNwQixZQUFZLEVBQUUsSUFBSTtZQUNsQixTQUFTLEVBQUUsRUFBRTtZQUNiLE9BQU8sRUFBRTtnQkFDUCxlQUFlLEVBQUUsTUFBTTthQUN4QjtTQUNGO1FBRUQscUNBQXFDO1FBQ3JDLG1EQUFtRDtRQUNuRCxzREFBc0Q7UUFDdEQscURBQXFEO1FBQ3JELHNEQUFzRDtRQUN0RCwyREFBMkQ7UUFDM0Qsd0NBQXdDO1FBQ3hDLE9BQU87UUFDUCxPQUFPLE9BQU8sQ0FBQztJQUVqQixDQUFDOzs7OztJQUVELFdBQVcsQ0FBQyxNQUFNO1FBQ2hCLElBQUksQ0FBQyxPQUFPLEdBQUcsTUFBTSxDQUFDLEdBQUcsQ0FBQztRQUMxQixJQUFJLENBQUMsYUFBYSxHQUFHLE1BQU0sQ0FBQyxTQUFTLENBQUM7SUFDeEMsQ0FBQzs7O1lBL0VGLFVBQVUsU0FBQztnQkFDVixVQUFVLEVBQUUsTUFBTTthQUNuQjs7Ozs7Ozs7SUFFQyxtQ0FBc0M7Ozs7O0lBQ3RDLDZCQUF1Qjs7Ozs7SUFDdkIsbUNBQTZCOztJQUM3QiwrQkFBOEM7O0lBQzlDLDZCQUFrQjs7SUFDbEIsc0NBQTZEIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgSW5qZWN0YWJsZSB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBJRXZlbnRSZXF1ZXN0LCBFdmVudFR5cGUgfSBmcm9tICcuLi8uLi9tb2RlbHMvZ3JpZC9ncmlkLm1vZGVsJztcclxuaW1wb3J0IHsgSVJlcXVlc3QgfSBmcm9tICcuLi8uLi9tb2RlbHMvc3RhcnR1cC9jb25maWd1cmF0aW9uLm1vZGVsJztcclxuaW1wb3J0ICogYXMgSW1tdXRhYmxlIGZyb20gJ2ltbXV0YWJsZSc7XHJcbmltcG9ydCB7IFN1YmplY3QgfSBmcm9tICdyeGpzJztcclxuaW1wb3J0IHsgR3JpZE9wdGlvbnMgfSBmcm9tICdhZy1ncmlkLWNvbW11bml0eSc7XHJcblxyXG5ASW5qZWN0YWJsZSh7XHJcbiAgcHJvdmlkZWRJbjogJ3Jvb3QnXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBHcmlkSGVscGVyIHtcclxuICBwcml2YXRlIGdyaWRFdmVudENhbGwgPSBuZXcgU3ViamVjdCgpO1xyXG4gIHByaXZhdGUgZ3JpZEFwaSA9IG51bGw7XHJcbiAgcHJpdmF0ZSBncmlkQ29sdW1uQXBpID0gbnVsbDtcclxuICBncmlkRXZlbnQgPSB0aGlzLmdyaWRFdmVudENhbGwuYXNPYnNlcnZhYmxlKCk7XHJcbiAgZ3JpZE1hcDogYW55ID0ge307XHJcbiAgZ3JpZFNlbGVjdGVkUm93czogSW1tdXRhYmxlLkxpc3Q8YW55W10+ID0gSW1tdXRhYmxlLkxpc3QoW10pO1xyXG4gIGdyaWRFdmVudFJlcXVlc3QoZXZlbnRUeXBlOiBzdHJpbmcsIGdyaWRSZXF1ZXN0OiBJUmVxdWVzdCkge1xyXG4gICAgY29uc3QgZ3JpZFJlcXVlc3RFdmVudDogSUV2ZW50UmVxdWVzdCA9IHtcclxuICAgICAgZXZlbnR0eXBlOiBFdmVudFR5cGUuUkVMT0FELFxyXG4gICAgICBncmlkQ29uZmlndXJhdGlvbjogZ3JpZFJlcXVlc3RcclxuICAgIH07XHJcblxyXG4gICAgdGhpcy5ncmlkRXZlbnRDYWxsLm5leHQoZ3JpZFJlcXVlc3RFdmVudCk7XHJcbiAgfVxyXG5cclxuICBncmlkU2VsZWN0ZWRSb3cocm93cz86IGFueSkge1xyXG4gICAgaWYgKHJvd3MpIHtcclxuICAgICAgdGhpcy5ncmlkU2VsZWN0ZWRSb3dzID0gSW1tdXRhYmxlLkxpc3QoW10pO1xyXG4gICAgICBmb3IgKGxldCBpID0gMDsgaSA8IHJvd3MubGVuZ3RoOyBpKyspIHtcclxuICAgICAgICB0aGlzLmdyaWRTZWxlY3RlZFJvd3MgPSB0aGlzLmdyaWRTZWxlY3RlZFJvd3MucHVzaChyb3dzW2ldLmRhdGEpO1xyXG4gICAgICB9XHJcbiAgICB9XHJcbiAgICByZXR1cm4gSW1tdXRhYmxlLmZyb21KUyh0aGlzLmdyaWRTZWxlY3RlZFJvd3MpO1xyXG4gIH1cclxuXHJcbiAgY2xlYXJHcmlkU2VsZWN0ZWRSb3coKSB7XHJcbiAgICB0aGlzLmdyaWRTZWxlY3RlZFJvd3MgPSBJbW11dGFibGUuTGlzdChbXSk7XHJcbiAgfVxyXG5cclxuICBncmlkQWRkaXRvbmFsUGFyYW1zKGdyaWRJZDogc3RyaW5nLCBhZGRpdGlvbmFsUGFyYW1zPzogYW55KSB7XHJcbiAgICBpZiAoYWRkaXRpb25hbFBhcmFtcykge1xyXG4gICAgICBpZiAodGhpcy5ncmlkTWFwW2dyaWRJZF0pIHtcclxuICAgICAgICB0aGlzLmdyaWRNYXBbZ3JpZElkXS5wYXJhbXMgPSBhZGRpdGlvbmFsUGFyYW1zO1xyXG4gICAgICB9IGVsc2Uge1xyXG4gICAgICAgIHRoaXMuZ3JpZE1hcFtncmlkSWRdID0ge307XHJcbiAgICAgICAgdGhpcy5ncmlkTWFwW2dyaWRJZF0ucGFyYW1zID0gYWRkaXRpb25hbFBhcmFtcztcclxuICAgICAgfVxyXG4gICAgfVxyXG4gICAgcmV0dXJuIHRoaXMuZ3JpZE1hcFtncmlkSWRdLnBhcmFtcztcclxuICB9XHJcblxyXG4gIGxvYWRHcmlkT3B0aW9ucyhvcHRpb24pIHtcclxuICAgIGxldCBvcHRpb25zOiBHcmlkT3B0aW9ucyA9IHtcclxuICAgICAgY29sdW1uRGVmczogW10sXHJcbiAgICAgIHJvd0RhdGE6IFtdLFxyXG4gICAgICBkZWZhdWx0Q29sRGVmOiB7XHJcbiAgICAgICAgc29ydGFibGU6IHRydWUsXHJcbiAgICAgICAgZmlsdGVyOiBmYWxzZSxcclxuICAgICAgICByZXNpemFibGU6IHRydWUsXHJcbiAgICAgIH0sXHJcbiAgICAgIHBhZ2luYXRpb246IGZhbHNlLFxyXG4gICAgICBzdXBwcmVzc1BhZ2luYXRpb25QYW5lbDogdHJ1ZSxcclxuICAgICAgZmxvYXRpbmdGaWx0ZXI6IHRydWUsXHJcbiAgICAgIGFjY2VudGVkU29ydDogdHJ1ZSxcclxuICAgICAgcm93SGVpZ2h0OiAzNSxcclxuICAgICAgY29udGV4dDoge1xyXG4gICAgICAgIGNvbXBvbmVudFBhcmVudDogb3B0aW9uXHJcbiAgICAgIH1cclxuICAgIH07XHJcblxyXG4gICAgLy8gLy8gaWYgKG9wdGlvbi5hbGxvd1Jvd1NlbGVjdGlvbikge1xyXG4gICAgLy8gLy8gICBvcHRpb25zLnJvd1NlbGVjdGlvbiA9IG9wdGlvbi5yb3dTZWxlY3Rpb247XHJcbiAgICAvLyAvLyAgIC8vIHRzbGludDpkaXNhYmxlLW5leHQtbGluZTogbm8tc3RyaW5nLWxpdGVyYWxcclxuICAgIC8vIC8vICAgb3B0aW9uc1snY2hlY2tib3hTZWxlY3Rpb24nXSA9IGlzRmlyc3RDb2x1bW47XHJcbiAgICAvLyAvLyAgIC8vIHRzbGludDpkaXNhYmxlLW5leHQtbGluZTogbm8tc3RyaW5nLWxpdGVyYWxcclxuICAgIC8vIC8vICAgb3B0aW9uc1snaGVhZGVyQ2hlY2tib3hTZWxlY3Rpb24nXSA9IGlzRmlyc3RDb2x1bW4sXHJcbiAgICAvLyAvLyAgICAgb3B0aW9ucy5yb3dEZXNlbGVjdGlvbiA9IHRydWU7XHJcbiAgICAvLyAvLyB9XHJcbiAgICByZXR1cm4gb3B0aW9ucztcclxuXHJcbiAgfVxyXG5cclxuICBvbkdyaWRSZWFkeShwYXJhbXMpIHtcclxuICAgIHRoaXMuZ3JpZEFwaSA9IHBhcmFtcy5hcGk7XHJcbiAgICB0aGlzLmdyaWRDb2x1bW5BcGkgPSBwYXJhbXMuY29sdW1uQXBpO1xyXG4gIH1cclxufVxyXG5cclxuIl19