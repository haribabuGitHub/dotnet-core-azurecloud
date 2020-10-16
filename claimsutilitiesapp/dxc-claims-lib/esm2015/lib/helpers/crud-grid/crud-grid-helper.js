/**
 * @fileoverview added by tsickle
 * Generated from: lib/helpers/crud-grid/crud-grid-helper.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Injectable } from '@angular/core';
import * as i0 from "@angular/core";
export class CrudGridHelper {
    constructor() {
        this.calculateTableHeight = (/**
         * @param {?} dataSource
         * @return {?}
         */
        (dataSource) => {
            /** @type {?} */
            let rowsCount = dataSource.length;
            /** @type {?} */
            let tableHeight = ((rowsCount + 1) * 50) + 'px';
            if (rowsCount > 10) {
                tableHeight = (10 * 50) + 'px';
            }
            return tableHeight;
        });
        this.calculateFormHeight = (/**
         * @param {?} isExpand
         * @param {?} tableHeight
         * @return {?}
         */
        (isExpand, tableHeight) => {
            /** @type {?} */
            let height = parseInt(tableHeight.substring(0, tableHeight.length - 2));
            tableHeight = (isExpand ? (height + 290) : (height - 290)) + 'px';
            return tableHeight;
        });
    }
}
CrudGridHelper.decorators = [
    { type: Injectable, args: [{
                providedIn: 'root'
            },] }
];
/** @nocollapse */ CrudGridHelper.ngInjectableDef = i0.ɵɵdefineInjectable({ factory: function CrudGridHelper_Factory() { return new CrudGridHelper(); }, token: CrudGridHelper, providedIn: "root" });
if (false) {
    /** @type {?} */
    CrudGridHelper.prototype.calculateTableHeight;
    /** @type {?} */
    CrudGridHelper.prototype.calculateFormHeight;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiY3J1ZC1ncmlkLWhlbHBlci5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2R4Yy1jbGFpbXMtbGliLyIsInNvdXJjZXMiOlsibGliL2hlbHBlcnMvY3J1ZC1ncmlkL2NydWQtZ3JpZC1oZWxwZXIudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUsVUFBVSxFQUFFLE1BQU0sZUFBZSxDQUFDOztBQUszQyxNQUFNLE9BQU8sY0FBYztJQUgzQjtRQUlJLHlCQUFvQjs7OztRQUFHLENBQUMsVUFBZSxFQUFXLEVBQUU7O2dCQUM1QyxTQUFTLEdBQUcsVUFBVSxDQUFDLE1BQU07O2dCQUM3QixXQUFXLEdBQUcsQ0FBQyxDQUFDLFNBQVMsR0FBRyxDQUFDLENBQUMsR0FBRyxFQUFFLENBQUMsR0FBRyxJQUFJO1lBQy9DLElBQUcsU0FBUyxHQUFHLEVBQUUsRUFBQztnQkFDaEIsV0FBVyxHQUFHLENBQUMsRUFBRSxHQUFHLEVBQUUsQ0FBQyxHQUFJLElBQUksQ0FBQzthQUNqQztZQUNELE9BQU8sV0FBVyxDQUFBO1FBQ3RCLENBQUMsRUFBQTtRQUVELHdCQUFtQjs7Ozs7UUFBRyxDQUFDLFFBQWlCLEVBQUUsV0FBbUIsRUFBVyxFQUFFOztnQkFDbEUsTUFBTSxHQUFHLFFBQVEsQ0FBQyxXQUFXLENBQUMsU0FBUyxDQUFDLENBQUMsRUFBRSxXQUFXLENBQUMsTUFBTSxHQUFHLENBQUMsQ0FBQyxDQUFDO1lBQ3ZFLFdBQVcsR0FBRyxDQUFDLFFBQVEsQ0FBQyxDQUFDLENBQUMsQ0FBQyxNQUFNLEdBQUcsR0FBRyxDQUFDLENBQUMsQ0FBQyxDQUFDLENBQUMsTUFBTSxHQUFHLEdBQUcsQ0FBQyxDQUFDLEdBQUcsSUFBSSxDQUFDO1lBQ2xFLE9BQU8sV0FBVyxDQUFDO1FBQ3ZCLENBQUMsRUFBQTtLQUNKOzs7WUFsQkEsVUFBVSxTQUFDO2dCQUNSLFVBQVUsRUFBRSxNQUFNO2FBQ3JCOzs7OztJQUVHLDhDQU9DOztJQUVELDZDQUlDIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgSW5qZWN0YWJsZSB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5cclxuQEluamVjdGFibGUoe1xyXG4gICAgcHJvdmlkZWRJbjogJ3Jvb3QnXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBDcnVkR3JpZEhlbHBlciB7XHJcbiAgICBjYWxjdWxhdGVUYWJsZUhlaWdodCA9IChkYXRhU291cmNlOiBhbnkpIDogc3RyaW5nID0+IHtcclxuICAgICAgICBsZXQgcm93c0NvdW50ID0gZGF0YVNvdXJjZS5sZW5ndGg7XHJcbiAgICAgICAgbGV0IHRhYmxlSGVpZ2h0ID0gKChyb3dzQ291bnQgKyAxKSAqIDUwKSArICdweCc7XHJcbiAgICAgICAgaWYocm93c0NvdW50ID4gMTApe1xyXG4gICAgICAgICAgdGFibGVIZWlnaHQgPSAoMTAgKiA1MCkgICsgJ3B4JztcclxuICAgICAgICB9XHJcbiAgICAgICAgcmV0dXJuIHRhYmxlSGVpZ2h0XHJcbiAgICB9XHJcbiAgICBcclxuICAgIGNhbGN1bGF0ZUZvcm1IZWlnaHQgPSAoaXNFeHBhbmQ6IGJvb2xlYW4sIHRhYmxlSGVpZ2h0OiBzdHJpbmcpIDogc3RyaW5nID0+IHtcclxuICAgICAgICBsZXQgaGVpZ2h0ID0gcGFyc2VJbnQodGFibGVIZWlnaHQuc3Vic3RyaW5nKDAsIHRhYmxlSGVpZ2h0Lmxlbmd0aCAtIDIpKTtcclxuICAgICAgICB0YWJsZUhlaWdodCA9IChpc0V4cGFuZCA/IChoZWlnaHQgKyAyOTApIDogKGhlaWdodCAtIDI5MCkpICsgJ3B4JztcclxuICAgICAgICByZXR1cm4gdGFibGVIZWlnaHQ7XHJcbiAgICB9XHJcbn1cclxuIl19