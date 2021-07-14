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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiaGVscGVyLmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLWNsYWltcy1saWIvIiwic291cmNlcyI6WyJsaWIvaGVscGVycy9ncmlkL2hlbHBlci50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxVQUFVLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFDM0MsT0FBTyxFQUFpQixTQUFTLEVBQUUsTUFBTSw4QkFBOEIsQ0FBQztBQUV4RSxPQUFPLEtBQUssU0FBUyxNQUFNLFdBQVcsQ0FBQztBQUN2QyxPQUFPLEVBQUUsT0FBTyxFQUFFLE1BQU0sTUFBTSxDQUFDOztBQU0vQixNQUFNLE9BQU8sTUFBTTtJQUhuQjtRQUlVLGtCQUFhLEdBQUcsSUFBSSxPQUFPLEVBQUUsQ0FBQztRQUM5QixZQUFPLEdBQUcsSUFBSSxDQUFDO1FBQ2Ysa0JBQWEsR0FBRyxJQUFJLENBQUM7UUFDN0IsY0FBUyxHQUFHLElBQUksQ0FBQyxhQUFhLENBQUMsWUFBWSxFQUFFLENBQUM7UUFDOUMsWUFBTyxHQUFRLEVBQUUsQ0FBQztRQUNsQixxQkFBZ0IsR0FBMEIsU0FBUyxDQUFDLElBQUksQ0FBQyxFQUFFLENBQUMsQ0FBQztLQXVFOUQ7Ozs7OztJQXRFQyxnQkFBZ0IsQ0FBQyxTQUFpQixFQUFFLFdBQXFCOztjQUNqRCxnQkFBZ0IsR0FBa0I7WUFDdEMsU0FBUyxFQUFFLFNBQVMsQ0FBQyxNQUFNO1lBQzNCLGlCQUFpQixFQUFFLFdBQVc7U0FDL0I7UUFFRCxJQUFJLENBQUMsYUFBYSxDQUFDLElBQUksQ0FBQyxnQkFBZ0IsQ0FBQyxDQUFDO0lBQzVDLENBQUM7Ozs7O0lBRUQsZUFBZSxDQUFDLElBQVU7UUFDeEIsSUFBSSxJQUFJLEVBQUU7WUFDUixJQUFJLENBQUMsZ0JBQWdCLEdBQUcsU0FBUyxDQUFDLElBQUksQ0FBQyxFQUFFLENBQUMsQ0FBQztZQUMzQyxLQUFLLElBQUksQ0FBQyxHQUFHLENBQUMsRUFBRSxDQUFDLEdBQUcsSUFBSSxDQUFDLE1BQU0sRUFBRSxDQUFDLEVBQUUsRUFBRTtnQkFDcEMsSUFBSSxDQUFDLGdCQUFnQixHQUFHLElBQUksQ0FBQyxnQkFBZ0IsQ0FBQyxJQUFJLENBQUMsSUFBSSxDQUFDLENBQUMsQ0FBQyxDQUFDLElBQUksQ0FBQyxDQUFDO2FBQ2xFO1NBQ0Y7UUFDRCxPQUFPLFNBQVMsQ0FBQyxNQUFNLENBQUMsSUFBSSxDQUFDLGdCQUFnQixDQUFDLENBQUM7SUFDakQsQ0FBQzs7OztJQUVELG9CQUFvQjtRQUNsQixJQUFJLENBQUMsZ0JBQWdCLEdBQUcsU0FBUyxDQUFDLElBQUksQ0FBQyxFQUFFLENBQUMsQ0FBQztJQUM3QyxDQUFDOzs7Ozs7SUFFRCxtQkFBbUIsQ0FBQyxNQUFjLEVBQUUsZ0JBQXNCO1FBQ3hELElBQUksZ0JBQWdCLEVBQUU7WUFDcEIsSUFBSSxJQUFJLENBQUMsT0FBTyxDQUFDLE1BQU0sQ0FBQyxFQUFFO2dCQUN4QixJQUFJLENBQUMsT0FBTyxDQUFDLE1BQU0sQ0FBQyxDQUFDLE1BQU0sR0FBRyxnQkFBZ0IsQ0FBQzthQUNoRDtpQkFBTTtnQkFDTCxJQUFJLENBQUMsT0FBTyxDQUFDLE1BQU0sQ0FBQyxHQUFHLEVBQUUsQ0FBQztnQkFDMUIsSUFBSSxDQUFDLE9BQU8sQ0FBQyxNQUFNLENBQUMsQ0FBQyxNQUFNLEdBQUcsZ0JBQWdCLENBQUM7YUFDaEQ7U0FDRjtRQUNELE9BQU8sSUFBSSxDQUFDLE9BQU8sQ0FBQyxNQUFNLENBQUMsQ0FBQyxNQUFNLENBQUM7SUFDckMsQ0FBQzs7Ozs7SUFFRCxlQUFlLENBQUMsTUFBTTs7WUFDaEIsT0FBTyxHQUFnQjtZQUN6QixVQUFVLEVBQUUsRUFBRTtZQUNkLE9BQU8sRUFBRSxFQUFFO1lBQ1gsYUFBYSxFQUFFO2dCQUNiLFFBQVEsRUFBRSxJQUFJO2dCQUNkLE1BQU0sRUFBRSxLQUFLO2dCQUNiLFNBQVMsRUFBRSxJQUFJO2FBQ2hCO1lBQ0QsVUFBVSxFQUFFLEtBQUs7WUFDakIsdUJBQXVCLEVBQUUsSUFBSTtZQUM3QixjQUFjLEVBQUUsSUFBSTtZQUNwQixZQUFZLEVBQUUsSUFBSTtZQUNsQixTQUFTLEVBQUUsRUFBRTtZQUNiLE9BQU8sRUFBRTtnQkFDUCxlQUFlLEVBQUUsTUFBTTthQUN4QjtTQUNGO1FBRUQscUNBQXFDO1FBQ3JDLG1EQUFtRDtRQUNuRCxzREFBc0Q7UUFDdEQscURBQXFEO1FBQ3JELHNEQUFzRDtRQUN0RCwyREFBMkQ7UUFDM0Qsd0NBQXdDO1FBQ3hDLE9BQU87UUFDUCxPQUFPLE9BQU8sQ0FBQztJQUVqQixDQUFDOzs7OztJQUVELFdBQVcsQ0FBQyxNQUFNO1FBQ2hCLElBQUksQ0FBQyxPQUFPLEdBQUcsTUFBTSxDQUFDLEdBQUcsQ0FBQztRQUMxQixJQUFJLENBQUMsYUFBYSxHQUFHLE1BQU0sQ0FBQyxTQUFTLENBQUM7SUFDeEMsQ0FBQzs7O1lBL0VGLFVBQVUsU0FBQztnQkFDVixVQUFVLEVBQUUsTUFBTTthQUNuQjs7Ozs7Ozs7SUFFQywrQkFBc0M7Ozs7O0lBQ3RDLHlCQUF1Qjs7Ozs7SUFDdkIsK0JBQTZCOztJQUM3QiwyQkFBOEM7O0lBQzlDLHlCQUFrQjs7SUFDbEIsa0NBQTZEIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgSW5qZWN0YWJsZSB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBJRXZlbnRSZXF1ZXN0LCBFdmVudFR5cGUgfSBmcm9tICcuLi8uLi9tb2RlbHMvZ3JpZC9ncmlkLm1vZGVsJztcclxuaW1wb3J0IHsgSVJlcXVlc3QgfSBmcm9tICcuLi8uLi9tb2RlbHMvc3RhcnR1cC9jb25maWd1cmF0aW9uLm1vZGVsJztcclxuaW1wb3J0ICogYXMgSW1tdXRhYmxlIGZyb20gJ2ltbXV0YWJsZSc7XHJcbmltcG9ydCB7IFN1YmplY3QgfSBmcm9tICdyeGpzJztcclxuaW1wb3J0IHsgR3JpZE9wdGlvbnMgfSBmcm9tICdhZy1ncmlkLWNvbW11bml0eSc7XHJcblxyXG5ASW5qZWN0YWJsZSh7XHJcbiAgcHJvdmlkZWRJbjogJ3Jvb3QnXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBIZWxwZXIge1xyXG4gIHByaXZhdGUgZ3JpZEV2ZW50Q2FsbCA9IG5ldyBTdWJqZWN0KCk7XHJcbiAgcHJpdmF0ZSBncmlkQXBpID0gbnVsbDtcclxuICBwcml2YXRlIGdyaWRDb2x1bW5BcGkgPSBudWxsO1xyXG4gIGdyaWRFdmVudCA9IHRoaXMuZ3JpZEV2ZW50Q2FsbC5hc09ic2VydmFibGUoKTtcclxuICBncmlkTWFwOiBhbnkgPSB7fTtcclxuICBncmlkU2VsZWN0ZWRSb3dzOiBJbW11dGFibGUuTGlzdDxhbnlbXT4gPSBJbW11dGFibGUuTGlzdChbXSk7XHJcbiAgZ3JpZEV2ZW50UmVxdWVzdChldmVudFR5cGU6IHN0cmluZywgZ3JpZFJlcXVlc3Q6IElSZXF1ZXN0KSB7XHJcbiAgICBjb25zdCBncmlkUmVxdWVzdEV2ZW50OiBJRXZlbnRSZXF1ZXN0ID0ge1xyXG4gICAgICBldmVudHR5cGU6IEV2ZW50VHlwZS5SRUxPQUQsXHJcbiAgICAgIGdyaWRDb25maWd1cmF0aW9uOiBncmlkUmVxdWVzdFxyXG4gICAgfTtcclxuXHJcbiAgICB0aGlzLmdyaWRFdmVudENhbGwubmV4dChncmlkUmVxdWVzdEV2ZW50KTtcclxuICB9XHJcblxyXG4gIGdyaWRTZWxlY3RlZFJvdyhyb3dzPzogYW55KSB7XHJcbiAgICBpZiAocm93cykge1xyXG4gICAgICB0aGlzLmdyaWRTZWxlY3RlZFJvd3MgPSBJbW11dGFibGUuTGlzdChbXSk7XHJcbiAgICAgIGZvciAobGV0IGkgPSAwOyBpIDwgcm93cy5sZW5ndGg7IGkrKykge1xyXG4gICAgICAgIHRoaXMuZ3JpZFNlbGVjdGVkUm93cyA9IHRoaXMuZ3JpZFNlbGVjdGVkUm93cy5wdXNoKHJvd3NbaV0uZGF0YSk7XHJcbiAgICAgIH1cclxuICAgIH1cclxuICAgIHJldHVybiBJbW11dGFibGUuZnJvbUpTKHRoaXMuZ3JpZFNlbGVjdGVkUm93cyk7XHJcbiAgfVxyXG5cclxuICBjbGVhckdyaWRTZWxlY3RlZFJvdygpIHtcclxuICAgIHRoaXMuZ3JpZFNlbGVjdGVkUm93cyA9IEltbXV0YWJsZS5MaXN0KFtdKTtcclxuICB9XHJcblxyXG4gIGdyaWRBZGRpdG9uYWxQYXJhbXMoZ3JpZElkOiBzdHJpbmcsIGFkZGl0aW9uYWxQYXJhbXM/OiBhbnkpIHtcclxuICAgIGlmIChhZGRpdGlvbmFsUGFyYW1zKSB7XHJcbiAgICAgIGlmICh0aGlzLmdyaWRNYXBbZ3JpZElkXSkge1xyXG4gICAgICAgIHRoaXMuZ3JpZE1hcFtncmlkSWRdLnBhcmFtcyA9IGFkZGl0aW9uYWxQYXJhbXM7XHJcbiAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgdGhpcy5ncmlkTWFwW2dyaWRJZF0gPSB7fTtcclxuICAgICAgICB0aGlzLmdyaWRNYXBbZ3JpZElkXS5wYXJhbXMgPSBhZGRpdGlvbmFsUGFyYW1zO1xyXG4gICAgICB9XHJcbiAgICB9XHJcbiAgICByZXR1cm4gdGhpcy5ncmlkTWFwW2dyaWRJZF0ucGFyYW1zO1xyXG4gIH1cclxuXHJcbiAgbG9hZEdyaWRPcHRpb25zKG9wdGlvbikge1xyXG4gICAgbGV0IG9wdGlvbnM6IEdyaWRPcHRpb25zID0ge1xyXG4gICAgICBjb2x1bW5EZWZzOiBbXSxcclxuICAgICAgcm93RGF0YTogW10sXHJcbiAgICAgIGRlZmF1bHRDb2xEZWY6IHtcclxuICAgICAgICBzb3J0YWJsZTogdHJ1ZSxcclxuICAgICAgICBmaWx0ZXI6IGZhbHNlLFxyXG4gICAgICAgIHJlc2l6YWJsZTogdHJ1ZSxcclxuICAgICAgfSxcclxuICAgICAgcGFnaW5hdGlvbjogZmFsc2UsXHJcbiAgICAgIHN1cHByZXNzUGFnaW5hdGlvblBhbmVsOiB0cnVlLFxyXG4gICAgICBmbG9hdGluZ0ZpbHRlcjogdHJ1ZSxcclxuICAgICAgYWNjZW50ZWRTb3J0OiB0cnVlLFxyXG4gICAgICByb3dIZWlnaHQ6IDM1LFxyXG4gICAgICBjb250ZXh0OiB7XHJcbiAgICAgICAgY29tcG9uZW50UGFyZW50OiBvcHRpb25cclxuICAgICAgfVxyXG4gICAgfTtcclxuXHJcbiAgICAvLyAvLyBpZiAob3B0aW9uLmFsbG93Um93U2VsZWN0aW9uKSB7XHJcbiAgICAvLyAvLyAgIG9wdGlvbnMucm93U2VsZWN0aW9uID0gb3B0aW9uLnJvd1NlbGVjdGlvbjtcclxuICAgIC8vIC8vICAgLy8gdHNsaW50OmRpc2FibGUtbmV4dC1saW5lOiBuby1zdHJpbmctbGl0ZXJhbFxyXG4gICAgLy8gLy8gICBvcHRpb25zWydjaGVja2JveFNlbGVjdGlvbiddID0gaXNGaXJzdENvbHVtbjtcclxuICAgIC8vIC8vICAgLy8gdHNsaW50OmRpc2FibGUtbmV4dC1saW5lOiBuby1zdHJpbmctbGl0ZXJhbFxyXG4gICAgLy8gLy8gICBvcHRpb25zWydoZWFkZXJDaGVja2JveFNlbGVjdGlvbiddID0gaXNGaXJzdENvbHVtbixcclxuICAgIC8vIC8vICAgICBvcHRpb25zLnJvd0Rlc2VsZWN0aW9uID0gdHJ1ZTtcclxuICAgIC8vIC8vIH1cclxuICAgIHJldHVybiBvcHRpb25zO1xyXG5cclxuICB9XHJcblxyXG4gIG9uR3JpZFJlYWR5KHBhcmFtcykge1xyXG4gICAgdGhpcy5ncmlkQXBpID0gcGFyYW1zLmFwaTtcclxuICAgIHRoaXMuZ3JpZENvbHVtbkFwaSA9IHBhcmFtcy5jb2x1bW5BcGk7XHJcbiAgfVxyXG59XHJcblxyXG4iXX0=