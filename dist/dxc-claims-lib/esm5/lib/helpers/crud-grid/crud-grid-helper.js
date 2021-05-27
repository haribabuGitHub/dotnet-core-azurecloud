/**
 * @fileoverview added by tsickle
 * Generated from: lib/helpers/crud-grid/crud-grid-helper.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Injectable } from '@angular/core';
import * as i0 from "@angular/core";
var CrudGridHelper = /** @class */ (function () {
    function CrudGridHelper() {
        this.calculateTableHeight = (/**
         * @param {?} dataSource
         * @return {?}
         */
        function (dataSource) {
            /** @type {?} */
            var rowsCount = dataSource.length;
            /** @type {?} */
            var tableHeight = ((rowsCount * 48) + 65) + 'px';
            if (rowsCount > 10) {
                tableHeight = ((9 * 48) + 65) + 'px';
            }
            return tableHeight;
        });
        this.calculateFormHeight = (/**
         * @param {?} isExpand
         * @param {?} tableHeight
         * @return {?}
         */
        function (isExpand, tableHeight) {
            /** @type {?} */
            var height = parseInt(tableHeight.substring(0, tableHeight.length - 2));
            tableHeight = (isExpand ? (height + 290) : (height - 290)) + 'px';
            return tableHeight;
        });
    }
    CrudGridHelper.decorators = [
        { type: Injectable, args: [{
                    providedIn: 'root'
                },] }
    ];
    /** @nocollapse */ CrudGridHelper.ngInjectableDef = i0.ɵɵdefineInjectable({ factory: function CrudGridHelper_Factory() { return new CrudGridHelper(); }, token: CrudGridHelper, providedIn: "root" });
    return CrudGridHelper;
}());
export { CrudGridHelper };
if (false) {
    /** @type {?} */
    CrudGridHelper.prototype.calculateTableHeight;
    /** @type {?} */
    CrudGridHelper.prototype.calculateFormHeight;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiY3J1ZC1ncmlkLWhlbHBlci5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2R4Yy1jbGFpbXMtbGliLyIsInNvdXJjZXMiOlsibGliL2hlbHBlcnMvY3J1ZC1ncmlkL2NydWQtZ3JpZC1oZWxwZXIudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUsVUFBVSxFQUFFLE1BQU0sZUFBZSxDQUFDOztBQUUzQztJQUFBO1FBSUkseUJBQW9COzs7O1FBQUcsVUFBQyxVQUFlOztnQkFDL0IsU0FBUyxHQUFHLFVBQVUsQ0FBQyxNQUFNOztnQkFDN0IsV0FBVyxHQUFHLENBQUMsQ0FBQyxTQUFTLEdBQUcsRUFBRSxDQUFDLEdBQUcsRUFBRSxDQUFDLEdBQUcsSUFBSTtZQUNoRCxJQUFHLFNBQVMsR0FBRyxFQUFFLEVBQUM7Z0JBQ2hCLFdBQVcsR0FBRyxDQUFDLENBQUMsQ0FBQyxHQUFHLEVBQUUsQ0FBQyxHQUFHLEVBQUUsQ0FBQyxHQUFJLElBQUksQ0FBQzthQUN2QztZQUNELE9BQU8sV0FBVyxDQUFBO1FBQ3RCLENBQUMsRUFBQTtRQUVELHdCQUFtQjs7Ozs7UUFBRyxVQUFDLFFBQWlCLEVBQUUsV0FBbUI7O2dCQUNyRCxNQUFNLEdBQUcsUUFBUSxDQUFDLFdBQVcsQ0FBQyxTQUFTLENBQUMsQ0FBQyxFQUFFLFdBQVcsQ0FBQyxNQUFNLEdBQUcsQ0FBQyxDQUFDLENBQUM7WUFDdkUsV0FBVyxHQUFHLENBQUMsUUFBUSxDQUFDLENBQUMsQ0FBQyxDQUFDLE1BQU0sR0FBRyxHQUFHLENBQUMsQ0FBQyxDQUFDLENBQUMsQ0FBQyxNQUFNLEdBQUcsR0FBRyxDQUFDLENBQUMsR0FBRyxJQUFJLENBQUM7WUFDbEUsT0FBTyxXQUFXLENBQUM7UUFDdkIsQ0FBQyxFQUFBO0tBQ0o7O2dCQWxCQSxVQUFVLFNBQUM7b0JBQ1IsVUFBVSxFQUFFLE1BQU07aUJBQ3JCOzs7eUJBSkQ7Q0FvQkMsQUFsQkQsSUFrQkM7U0FmWSxjQUFjOzs7SUFDdkIsOENBT0M7O0lBRUQsNkNBSUMiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBJbmplY3RhYmxlIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcblxyXG5ASW5qZWN0YWJsZSh7XHJcbiAgICBwcm92aWRlZEluOiAncm9vdCdcclxufSlcclxuZXhwb3J0IGNsYXNzIENydWRHcmlkSGVscGVyIHtcclxuICAgIGNhbGN1bGF0ZVRhYmxlSGVpZ2h0ID0gKGRhdGFTb3VyY2U6IGFueSkgOiBzdHJpbmcgPT4ge1xyXG4gICAgICAgIGxldCByb3dzQ291bnQgPSBkYXRhU291cmNlLmxlbmd0aDtcclxuICAgICAgICBsZXQgdGFibGVIZWlnaHQgPSAoKHJvd3NDb3VudCAqIDQ4KSArIDY1KSArICdweCc7XHJcbiAgICAgICAgaWYocm93c0NvdW50ID4gMTApe1xyXG4gICAgICAgICAgdGFibGVIZWlnaHQgPSAoKDkgKiA0OCkgKyA2NSkgICsgJ3B4JztcclxuICAgICAgICB9XHJcbiAgICAgICAgcmV0dXJuIHRhYmxlSGVpZ2h0XHJcbiAgICB9XHJcbiAgICBcclxuICAgIGNhbGN1bGF0ZUZvcm1IZWlnaHQgPSAoaXNFeHBhbmQ6IGJvb2xlYW4sIHRhYmxlSGVpZ2h0OiBzdHJpbmcpIDogc3RyaW5nID0+IHtcclxuICAgICAgICBsZXQgaGVpZ2h0ID0gcGFyc2VJbnQodGFibGVIZWlnaHQuc3Vic3RyaW5nKDAsIHRhYmxlSGVpZ2h0Lmxlbmd0aCAtIDIpKTtcclxuICAgICAgICB0YWJsZUhlaWdodCA9IChpc0V4cGFuZCA/IChoZWlnaHQgKyAyOTApIDogKGhlaWdodCAtIDI5MCkpICsgJ3B4JztcclxuICAgICAgICByZXR1cm4gdGFibGVIZWlnaHQ7XHJcbiAgICB9XHJcbn1cclxuIl19