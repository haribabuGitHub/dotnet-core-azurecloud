/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/code-editor/code-editor.service.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { HttpcallService } from './../../services/httpconfiguration/httpcall.service';
import { Injectable } from '@angular/core';
import * as i0 from "@angular/core";
import * as i1 from "../../services/httpconfiguration/httpcall.service";
export class CodeEditorService {
    /**
     * @param {?} callService
     */
    constructor(callService) {
        this.callService = callService;
    }
    /**
     * @param {?} url
     * @return {?}
     */
    getData(url) {
        return this.callService.get(url);
    }
}
CodeEditorService.decorators = [
    { type: Injectable, args: [{
                providedIn: 'root'
            },] }
];
/** @nocollapse */
CodeEditorService.ctorParameters = () => [
    { type: HttpcallService }
];
/** @nocollapse */ CodeEditorService.ngInjectableDef = i0.ɵɵdefineInjectable({ factory: function CodeEditorService_Factory() { return new CodeEditorService(i0.ɵɵinject(i1.HttpcallService)); }, token: CodeEditorService, providedIn: "root" });
if (false) {
    /**
     * @type {?}
     * @private
     */
    CodeEditorService.prototype.callService;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiY29kZS1lZGl0b3Iuc2VydmljZS5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2R4Yy1jbGFpbXMtbGliLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvY29kZS1lZGl0b3IvY29kZS1lZGl0b3Iuc2VydmljZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSxxREFBcUQsQ0FBQztBQUd0RixPQUFPLEVBQUUsVUFBVSxFQUFFLE1BQU0sZUFBZSxDQUFDOzs7QUFLM0MsTUFBTSxPQUFPLGlCQUFpQjs7OztJQUU1QixZQUFvQixXQUE0QjtRQUE1QixnQkFBVyxHQUFYLFdBQVcsQ0FBaUI7SUFBSSxDQUFDOzs7OztJQUNyRCxPQUFPLENBQUMsR0FBVztRQUNqQixPQUFPLElBQUksQ0FBQyxXQUFXLENBQUMsR0FBRyxDQUFDLEdBQUcsQ0FBQyxDQUFDO0lBQ25DLENBQUM7OztZQVJGLFVBQVUsU0FBQztnQkFDVixVQUFVLEVBQUUsTUFBTTthQUNuQjs7OztZQVBRLGVBQWU7Ozs7Ozs7O0lBVVYsd0NBQW9DIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgSHR0cGNhbGxTZXJ2aWNlIH0gZnJvbSAnLi8uLi8uLi9zZXJ2aWNlcy9odHRwY29uZmlndXJhdGlvbi9odHRwY2FsbC5zZXJ2aWNlJztcclxuaW1wb3J0IHsgSVJlcXVlc3QgfSBmcm9tICcuLy4uLy4uL21vZGVscy9zdGFydHVwL2NvbmZpZ3VyYXRpb24ubW9kZWwnO1xyXG5pbXBvcnQgeyBPYnNlcnZhYmxlLCBvYnNlcnZhYmxlIH0gZnJvbSAncnhqcyc7XHJcbmltcG9ydCB7IEluamVjdGFibGUgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuXHJcbkBJbmplY3RhYmxlKHtcclxuICBwcm92aWRlZEluOiAncm9vdCdcclxufSlcclxuZXhwb3J0IGNsYXNzIENvZGVFZGl0b3JTZXJ2aWNlIHtcclxuXHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSBjYWxsU2VydmljZTogSHR0cGNhbGxTZXJ2aWNlKSB7IH1cclxuICBnZXREYXRhKHVybDogc3RyaW5nKSB7XHJcbiAgICByZXR1cm4gdGhpcy5jYWxsU2VydmljZS5nZXQodXJsKTtcclxuICB9XHJcblxyXG59XHJcbiJdfQ==