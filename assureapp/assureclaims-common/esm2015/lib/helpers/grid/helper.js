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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiaGVscGVyLmpzIiwic291cmNlUm9vdCI6Im5nOi8vYXNzdXJlY2xhaW1zLWNvbW1vbi8iLCJzb3VyY2VzIjpbImxpYi9oZWxwZXJzL2dyaWQvaGVscGVyLnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7O0FBQUEsT0FBTyxFQUFFLFVBQVUsRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUMzQyxPQUFPLEVBQWlCLFNBQVMsRUFBRSxNQUFNLDhCQUE4QixDQUFDO0FBRXhFLE9BQU8sS0FBSyxTQUFTLE1BQU0sV0FBVyxDQUFDO0FBQ3ZDLE9BQU8sRUFBRSxPQUFPLEVBQUUsTUFBTSxNQUFNLENBQUM7O0FBTS9CLE1BQU0sT0FBTyxNQUFNO0lBSG5CO1FBSVUsa0JBQWEsR0FBRyxJQUFJLE9BQU8sRUFBRSxDQUFDO1FBQzlCLFlBQU8sR0FBRyxJQUFJLENBQUM7UUFDZixrQkFBYSxHQUFHLElBQUksQ0FBQztRQUM3QixjQUFTLEdBQUcsSUFBSSxDQUFDLGFBQWEsQ0FBQyxZQUFZLEVBQUUsQ0FBQztRQUM5QyxZQUFPLEdBQVEsRUFBRSxDQUFDO1FBQ2xCLHFCQUFnQixHQUEwQixTQUFTLENBQUMsSUFBSSxDQUFDLEVBQUUsQ0FBQyxDQUFDO0tBa0U5RDs7Ozs7O0lBakVDLGdCQUFnQixDQUFDLFNBQWlCLEVBQUUsV0FBcUI7O2NBQ2pELGdCQUFnQixHQUFrQjtZQUN0QyxTQUFTLEVBQUUsU0FBUyxDQUFDLE1BQU07WUFDM0IsaUJBQWlCLEVBQUUsV0FBVztTQUMvQjtRQUVELElBQUksQ0FBQyxhQUFhLENBQUMsSUFBSSxDQUFDLGdCQUFnQixDQUFDLENBQUM7SUFDNUMsQ0FBQzs7Ozs7SUFFRCxlQUFlLENBQUMsSUFBVTtRQUN4QixJQUFJLElBQUksRUFBRTtZQUNSLElBQUksQ0FBQyxnQkFBZ0IsR0FBRyxTQUFTLENBQUMsSUFBSSxDQUFDLEVBQUUsQ0FBQyxDQUFDO1lBQzNDLEtBQUssSUFBSSxDQUFDLEdBQUcsQ0FBQyxFQUFFLENBQUMsR0FBRyxJQUFJLENBQUMsTUFBTSxFQUFFLENBQUMsRUFBRSxFQUFFO2dCQUNwQyxJQUFJLENBQUMsZ0JBQWdCLEdBQUcsSUFBSSxDQUFDLGdCQUFnQixDQUFDLElBQUksQ0FBQyxJQUFJLENBQUMsQ0FBQyxDQUFDLENBQUMsSUFBSSxDQUFDLENBQUM7YUFDbEU7U0FDRjtRQUNELE9BQU8sU0FBUyxDQUFDLE1BQU0sQ0FBQyxJQUFJLENBQUMsZ0JBQWdCLENBQUMsQ0FBQztJQUNqRCxDQUFDOzs7Ozs7SUFFRCxtQkFBbUIsQ0FBQyxNQUFjLEVBQUUsZ0JBQXNCO1FBQ3hELElBQUksZ0JBQWdCLEVBQUU7WUFDcEIsSUFBSSxJQUFJLENBQUMsT0FBTyxDQUFDLE1BQU0sQ0FBQyxFQUFFO2dCQUN4QixJQUFJLENBQUMsT0FBTyxDQUFDLE1BQU0sQ0FBQyxDQUFDLE1BQU0sR0FBRyxnQkFBZ0IsQ0FBQzthQUNoRDtpQkFBTTtnQkFDTCxJQUFJLENBQUMsT0FBTyxDQUFDLE1BQU0sQ0FBQyxHQUFHLEVBQUUsQ0FBQztnQkFDMUIsSUFBSSxDQUFDLE9BQU8sQ0FBQyxNQUFNLENBQUMsQ0FBQyxNQUFNLEdBQUcsZ0JBQWdCLENBQUM7YUFDaEQ7U0FDRjtRQUNELE9BQU8sSUFBSSxDQUFDLE9BQU8sQ0FBQyxNQUFNLENBQUMsQ0FBQyxNQUFNLENBQUM7SUFDckMsQ0FBQzs7Ozs7SUFFRCxlQUFlLENBQUMsTUFBTTs7WUFDaEIsT0FBTyxHQUFnQjtZQUN6QixVQUFVLEVBQUUsRUFBRTtZQUNkLE9BQU8sRUFBRSxFQUFFO1lBQ1gsYUFBYSxFQUFFLElBQUk7WUFDbkIsWUFBWSxFQUFFLElBQUk7WUFDbEIsZUFBZSxFQUFFLElBQUk7WUFDckIsVUFBVSxFQUFFLEtBQUs7WUFDakIsdUJBQXVCLEVBQUUsSUFBSTtZQUM3Qix1QkFBdUIsRUFBRSxLQUFLO1lBQzlCLHNCQUFzQixFQUFFLEtBQUs7WUFDN0IsY0FBYyxFQUFFLElBQUk7WUFDcEIsU0FBUyxFQUFFLEVBQUU7WUFDYixPQUFPLEVBQUU7Z0JBQ1AsZUFBZSxFQUFFLE1BQU07YUFDeEI7U0FDRjtRQUVELHFDQUFxQztRQUNyQyxtREFBbUQ7UUFDbkQsc0RBQXNEO1FBQ3RELHFEQUFxRDtRQUNyRCxzREFBc0Q7UUFDdEQsMkRBQTJEO1FBQzNELHdDQUF3QztRQUN4QyxPQUFPO1FBQ1AsT0FBTyxPQUFPLENBQUM7SUFFakIsQ0FBQzs7Ozs7SUFFRCxXQUFXLENBQUMsTUFBTTtRQUNoQixJQUFJLENBQUMsT0FBTyxHQUFHLE1BQU0sQ0FBQyxHQUFHLENBQUM7UUFDMUIsSUFBSSxDQUFDLGFBQWEsR0FBRyxNQUFNLENBQUMsU0FBUyxDQUFDO0lBQ3hDLENBQUM7OztZQTFFRixVQUFVLFNBQUM7Z0JBQ1YsVUFBVSxFQUFFLE1BQU07YUFDbkI7Ozs7Ozs7O0lBRUMsK0JBQXNDOzs7OztJQUN0Qyx5QkFBdUI7Ozs7O0lBQ3ZCLCtCQUE2Qjs7SUFDN0IsMkJBQThDOztJQUM5Qyx5QkFBa0I7O0lBQ2xCLGtDQUE2RCIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IEluamVjdGFibGUgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcbmltcG9ydCB7IElFdmVudFJlcXVlc3QsIEV2ZW50VHlwZSB9IGZyb20gJy4uLy4uL21vZGVscy9ncmlkL2dyaWQubW9kZWwnO1xuaW1wb3J0IHsgSVJlcXVlc3QgfSBmcm9tICcuLi8uLi9tb2RlbHMvc3RhcnR1cC9jb25maWd1cmF0aW9uLm1vZGVsJztcbmltcG9ydCAqIGFzIEltbXV0YWJsZSBmcm9tICdpbW11dGFibGUnO1xuaW1wb3J0IHsgU3ViamVjdCB9IGZyb20gJ3J4anMnO1xuaW1wb3J0IHsgR3JpZE9wdGlvbnMgfSBmcm9tICdhZy1ncmlkLWNvbW11bml0eSc7XG5cbkBJbmplY3RhYmxlKHtcbiAgcHJvdmlkZWRJbjogJ3Jvb3QnXG59KVxuZXhwb3J0IGNsYXNzIEhlbHBlciB7XG4gIHByaXZhdGUgZ3JpZEV2ZW50Q2FsbCA9IG5ldyBTdWJqZWN0KCk7XG4gIHByaXZhdGUgZ3JpZEFwaSA9IG51bGw7XG4gIHByaXZhdGUgZ3JpZENvbHVtbkFwaSA9IG51bGw7XG4gIGdyaWRFdmVudCA9IHRoaXMuZ3JpZEV2ZW50Q2FsbC5hc09ic2VydmFibGUoKTtcbiAgZ3JpZE1hcDogYW55ID0ge307XG4gIGdyaWRTZWxlY3RlZFJvd3M6IEltbXV0YWJsZS5MaXN0PGFueVtdPiA9IEltbXV0YWJsZS5MaXN0KFtdKTtcbiAgZ3JpZEV2ZW50UmVxdWVzdChldmVudFR5cGU6IHN0cmluZywgZ3JpZFJlcXVlc3Q6IElSZXF1ZXN0KSB7XG4gICAgY29uc3QgZ3JpZFJlcXVlc3RFdmVudDogSUV2ZW50UmVxdWVzdCA9IHtcbiAgICAgIGV2ZW50dHlwZTogRXZlbnRUeXBlLlJFTE9BRCxcbiAgICAgIGdyaWRDb25maWd1cmF0aW9uOiBncmlkUmVxdWVzdFxuICAgIH07XG5cbiAgICB0aGlzLmdyaWRFdmVudENhbGwubmV4dChncmlkUmVxdWVzdEV2ZW50KTtcbiAgfVxuXG4gIGdyaWRTZWxlY3RlZFJvdyhyb3dzPzogYW55KSB7XG4gICAgaWYgKHJvd3MpIHtcbiAgICAgIHRoaXMuZ3JpZFNlbGVjdGVkUm93cyA9IEltbXV0YWJsZS5MaXN0KFtdKTtcbiAgICAgIGZvciAobGV0IGkgPSAwOyBpIDwgcm93cy5sZW5ndGg7IGkrKykge1xuICAgICAgICB0aGlzLmdyaWRTZWxlY3RlZFJvd3MgPSB0aGlzLmdyaWRTZWxlY3RlZFJvd3MucHVzaChyb3dzW2ldLmRhdGEpO1xuICAgICAgfVxuICAgIH1cbiAgICByZXR1cm4gSW1tdXRhYmxlLmZyb21KUyh0aGlzLmdyaWRTZWxlY3RlZFJvd3MpO1xuICB9XG5cbiAgZ3JpZEFkZGl0b25hbFBhcmFtcyhncmlkSWQ6IHN0cmluZywgYWRkaXRpb25hbFBhcmFtcz86IGFueSkge1xuICAgIGlmIChhZGRpdGlvbmFsUGFyYW1zKSB7XG4gICAgICBpZiAodGhpcy5ncmlkTWFwW2dyaWRJZF0pIHtcbiAgICAgICAgdGhpcy5ncmlkTWFwW2dyaWRJZF0ucGFyYW1zID0gYWRkaXRpb25hbFBhcmFtcztcbiAgICAgIH0gZWxzZSB7XG4gICAgICAgIHRoaXMuZ3JpZE1hcFtncmlkSWRdID0ge307XG4gICAgICAgIHRoaXMuZ3JpZE1hcFtncmlkSWRdLnBhcmFtcyA9IGFkZGl0aW9uYWxQYXJhbXM7XG4gICAgICB9XG4gICAgfVxuICAgIHJldHVybiB0aGlzLmdyaWRNYXBbZ3JpZElkXS5wYXJhbXM7XG4gIH1cblxuICBsb2FkR3JpZE9wdGlvbnMob3B0aW9uKSB7XG4gICAgbGV0IG9wdGlvbnM6IEdyaWRPcHRpb25zID0ge1xuICAgICAgY29sdW1uRGVmczogW10sXG4gICAgICByb3dEYXRhOiBbXSxcbiAgICAgIGVuYWJsZVNvcnRpbmc6IHRydWUsXG4gICAgICBlbmFibGVGaWx0ZXI6IHRydWUsXG4gICAgICBlbmFibGVDb2xSZXNpemU6IHRydWUsXG4gICAgICBwYWdpbmF0aW9uOiBmYWxzZSxcbiAgICAgIHN1cHByZXNzUGFnaW5hdGlvblBhbmVsOiB0cnVlLFxuICAgICAgZW5hYmxlU2VydmVyU2lkZVNvcnRpbmc6IGZhbHNlLFxuICAgICAgZW5hYmxlU2VydmVyU2lkZUZpbHRlcjogZmFsc2UsXG4gICAgICBmbG9hdGluZ0ZpbHRlcjogdHJ1ZSxcbiAgICAgIHJvd0hlaWdodDogMzUsXG4gICAgICBjb250ZXh0OiB7XG4gICAgICAgIGNvbXBvbmVudFBhcmVudDogb3B0aW9uXG4gICAgICB9XG4gICAgfTtcblxuICAgIC8vIC8vIGlmIChvcHRpb24uYWxsb3dSb3dTZWxlY3Rpb24pIHtcbiAgICAvLyAvLyAgIG9wdGlvbnMucm93U2VsZWN0aW9uID0gb3B0aW9uLnJvd1NlbGVjdGlvbjtcbiAgICAvLyAvLyAgIC8vIHRzbGludDpkaXNhYmxlLW5leHQtbGluZTogbm8tc3RyaW5nLWxpdGVyYWxcbiAgICAvLyAvLyAgIG9wdGlvbnNbJ2NoZWNrYm94U2VsZWN0aW9uJ10gPSBpc0ZpcnN0Q29sdW1uO1xuICAgIC8vIC8vICAgLy8gdHNsaW50OmRpc2FibGUtbmV4dC1saW5lOiBuby1zdHJpbmctbGl0ZXJhbFxuICAgIC8vIC8vICAgb3B0aW9uc1snaGVhZGVyQ2hlY2tib3hTZWxlY3Rpb24nXSA9IGlzRmlyc3RDb2x1bW4sXG4gICAgLy8gLy8gICAgIG9wdGlvbnMucm93RGVzZWxlY3Rpb24gPSB0cnVlO1xuICAgIC8vIC8vIH1cbiAgICByZXR1cm4gb3B0aW9ucztcblxuICB9XG5cbiAgb25HcmlkUmVhZHkocGFyYW1zKSB7XG4gICAgdGhpcy5ncmlkQXBpID0gcGFyYW1zLmFwaTtcbiAgICB0aGlzLmdyaWRDb2x1bW5BcGkgPSBwYXJhbXMuY29sdW1uQXBpO1xuICB9XG59XG5cbiJdfQ==