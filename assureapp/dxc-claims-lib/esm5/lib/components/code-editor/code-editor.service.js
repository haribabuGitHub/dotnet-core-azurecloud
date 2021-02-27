/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/code-editor/code-editor.service.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { HttpcallService } from './../../services/httpconfiguration/httpcall.service';
import { Injectable } from '@angular/core';
import * as i0 from "@angular/core";
import * as i1 from "../../services/httpconfiguration/httpcall.service";
var CodeEditorService = /** @class */ (function () {
    function CodeEditorService(callService) {
        this.callService = callService;
    }
    /**
     * @param {?} url
     * @return {?}
     */
    CodeEditorService.prototype.getData = /**
     * @param {?} url
     * @return {?}
     */
    function (url) {
        return this.callService.get(url);
    };
    CodeEditorService.decorators = [
        { type: Injectable, args: [{
                    providedIn: 'root'
                },] }
    ];
    /** @nocollapse */
    CodeEditorService.ctorParameters = function () { return [
        { type: HttpcallService }
    ]; };
    /** @nocollapse */ CodeEditorService.ngInjectableDef = i0.ɵɵdefineInjectable({ factory: function CodeEditorService_Factory() { return new CodeEditorService(i0.ɵɵinject(i1.HttpcallService)); }, token: CodeEditorService, providedIn: "root" });
    return CodeEditorService;
}());
export { CodeEditorService };
if (false) {
    /**
     * @type {?}
     * @private
     */
    CodeEditorService.prototype.callService;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiY29kZS1lZGl0b3Iuc2VydmljZS5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2R4Yy1jbGFpbXMtbGliLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvY29kZS1lZGl0b3IvY29kZS1lZGl0b3Iuc2VydmljZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSxxREFBcUQsQ0FBQztBQUd0RixPQUFPLEVBQUUsVUFBVSxFQUFFLE1BQU0sZUFBZSxDQUFDOzs7QUFFM0M7SUFLRSwyQkFBb0IsV0FBNEI7UUFBNUIsZ0JBQVcsR0FBWCxXQUFXLENBQWlCO0lBQUksQ0FBQzs7Ozs7SUFDckQsbUNBQU87Ozs7SUFBUCxVQUFRLEdBQVc7UUFDakIsT0FBTyxJQUFJLENBQUMsV0FBVyxDQUFDLEdBQUcsQ0FBQyxHQUFHLENBQUMsQ0FBQztJQUNuQyxDQUFDOztnQkFSRixVQUFVLFNBQUM7b0JBQ1YsVUFBVSxFQUFFLE1BQU07aUJBQ25COzs7O2dCQVBRLGVBQWU7Ozs0QkFBeEI7Q0FlQyxBQVZELElBVUM7U0FQWSxpQkFBaUI7Ozs7OztJQUVoQix3Q0FBb0MiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBIdHRwY2FsbFNlcnZpY2UgfSBmcm9tICcuLy4uLy4uL3NlcnZpY2VzL2h0dHBjb25maWd1cmF0aW9uL2h0dHBjYWxsLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBJUmVxdWVzdCB9IGZyb20gJy4vLi4vLi4vbW9kZWxzL3N0YXJ0dXAvY29uZmlndXJhdGlvbi5tb2RlbCc7XHJcbmltcG9ydCB7IE9ic2VydmFibGUsIG9ic2VydmFibGUgfSBmcm9tICdyeGpzJztcclxuaW1wb3J0IHsgSW5qZWN0YWJsZSB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5cclxuQEluamVjdGFibGUoe1xyXG4gIHByb3ZpZGVkSW46ICdyb290J1xyXG59KVxyXG5leHBvcnQgY2xhc3MgQ29kZUVkaXRvclNlcnZpY2Uge1xyXG5cclxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIGNhbGxTZXJ2aWNlOiBIdHRwY2FsbFNlcnZpY2UpIHsgfVxyXG4gIGdldERhdGEodXJsOiBzdHJpbmcpIHtcclxuICAgIHJldHVybiB0aGlzLmNhbGxTZXJ2aWNlLmdldCh1cmwpO1xyXG4gIH1cclxuXHJcbn1cclxuIl19