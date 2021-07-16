/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/size-detector.service.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';
import { distinctUntilChanged } from 'rxjs/operators';
import { SCREEN_SIZE } from '../components/size-detector.enum';
var ResizeService = /** @class */ (function () {
    function ResizeService() {
        this.resizeSubject = new BehaviorSubject(SCREEN_SIZE.MD);
    }
    Object.defineProperty(ResizeService.prototype, "onResize$", {
        get: /**
         * @return {?}
         */
        function () {
            return this.resizeSubject.asObservable().pipe(distinctUntilChanged());
        },
        enumerable: true,
        configurable: true
    });
    /**
     * @param {?} size
     * @return {?}
     */
    ResizeService.prototype.onResize = /**
     * @param {?} size
     * @return {?}
     */
    function (size) {
        this.resizeSubject.next(size);
    };
    ResizeService.decorators = [
        { type: Injectable }
    ];
    /** @nocollapse */
    ResizeService.ctorParameters = function () { return []; };
    return ResizeService;
}());
export { ResizeService };
if (false) {
    /**
     * @type {?}
     * @private
     */
    ResizeService.prototype.resizeSubject;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoic2l6ZS1kZXRlY3Rvci5zZXJ2aWNlLmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLWNsYWltcy1saWIvIiwic291cmNlcyI6WyJsaWIvY29tcG9uZW50cy9zaXplLWRldGVjdG9yLnNlcnZpY2UudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUsVUFBVSxFQUFFLE1BQU0sZUFBZSxDQUFDO0FBQzNDLE9BQU8sRUFBdUIsZUFBZSxFQUFFLE1BQU0sTUFBTSxDQUFDO0FBQzVELE9BQU8sRUFBRSxvQkFBb0IsRUFBRSxNQUFNLGdCQUFnQixDQUFDO0FBQ3RELE9BQU8sRUFBRSxXQUFXLEVBQUUsTUFBTSxrQ0FBa0MsQ0FBQztBQUUvRDtJQVNFO1FBQ0UsSUFBSSxDQUFDLGFBQWEsR0FBRyxJQUFJLGVBQWUsQ0FBQyxXQUFXLENBQUMsRUFBRSxDQUFDLENBQUM7SUFDM0QsQ0FBQztJQVJELHNCQUFJLG9DQUFTOzs7O1FBQWI7WUFDRSxPQUFPLElBQUksQ0FBQyxhQUFhLENBQUMsWUFBWSxFQUFFLENBQUMsSUFBSSxDQUFDLG9CQUFvQixFQUFFLENBQUMsQ0FBQztRQUN4RSxDQUFDOzs7T0FBQTs7Ozs7SUFRRCxnQ0FBUTs7OztJQUFSLFVBQVMsSUFBaUI7UUFDeEIsSUFBSSxDQUFDLGFBQWEsQ0FBQyxJQUFJLENBQUMsSUFBSSxDQUFDLENBQUM7SUFDaEMsQ0FBQzs7Z0JBZkYsVUFBVTs7OztJQWdCWCxvQkFBQztDQUFBLEFBaEJELElBZ0JDO1NBZlksYUFBYTs7Ozs7O0lBTXhCLHNDQUFvRCIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IEluamVjdGFibGUgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgT2JzZXJ2YWJsZSwgU3ViamVjdCwgQmVoYXZpb3JTdWJqZWN0IH0gZnJvbSAncnhqcyc7XHJcbmltcG9ydCB7IGRpc3RpbmN0VW50aWxDaGFuZ2VkIH0gZnJvbSAncnhqcy9vcGVyYXRvcnMnO1xyXG5pbXBvcnQgeyBTQ1JFRU5fU0laRSB9IGZyb20gJy4uL2NvbXBvbmVudHMvc2l6ZS1kZXRlY3Rvci5lbnVtJztcclxuXHJcbkBJbmplY3RhYmxlKClcclxuZXhwb3J0IGNsYXNzIFJlc2l6ZVNlcnZpY2Uge1xyXG5cclxuICBnZXQgb25SZXNpemUkKCk6IE9ic2VydmFibGU8U0NSRUVOX1NJWkU+IHtcclxuICAgIHJldHVybiB0aGlzLnJlc2l6ZVN1YmplY3QuYXNPYnNlcnZhYmxlKCkucGlwZShkaXN0aW5jdFVudGlsQ2hhbmdlZCgpKTtcclxuICB9XHJcblxyXG4gIHByaXZhdGUgcmVzaXplU3ViamVjdDogQmVoYXZpb3JTdWJqZWN0PFNDUkVFTl9TSVpFPjtcclxuXHJcbiAgY29uc3RydWN0b3IoKSB7XHJcbiAgICB0aGlzLnJlc2l6ZVN1YmplY3QgPSBuZXcgQmVoYXZpb3JTdWJqZWN0KFNDUkVFTl9TSVpFLk1EKTtcclxuICB9XHJcblxyXG4gIG9uUmVzaXplKHNpemU6IFNDUkVFTl9TSVpFKSB7XHJcbiAgICB0aGlzLnJlc2l6ZVN1YmplY3QubmV4dChzaXplKTtcclxuICB9XHJcbn1cclxuIl19