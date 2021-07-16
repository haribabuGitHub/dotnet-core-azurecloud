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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoic2l6ZS1kZXRlY3Rvci5zZXJ2aWNlLmpzIiwic291cmNlUm9vdCI6Im5nOi8vYXNzdXJlY2xhaW1zLWNvbW1vbi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL3NpemUtZGV0ZWN0b3Iuc2VydmljZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxVQUFVLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFDM0MsT0FBTyxFQUF1QixlQUFlLEVBQUUsTUFBTSxNQUFNLENBQUM7QUFDNUQsT0FBTyxFQUFFLG9CQUFvQixFQUFFLE1BQU0sZ0JBQWdCLENBQUM7QUFDdEQsT0FBTyxFQUFFLFdBQVcsRUFBRSxNQUFNLGtDQUFrQyxDQUFDO0FBRS9EO0lBU0U7UUFDRSxJQUFJLENBQUMsYUFBYSxHQUFHLElBQUksZUFBZSxDQUFDLFdBQVcsQ0FBQyxFQUFFLENBQUMsQ0FBQztJQUMzRCxDQUFDO0lBUkQsc0JBQUksb0NBQVM7Ozs7UUFBYjtZQUNFLE9BQU8sSUFBSSxDQUFDLGFBQWEsQ0FBQyxZQUFZLEVBQUUsQ0FBQyxJQUFJLENBQUMsb0JBQW9CLEVBQUUsQ0FBQyxDQUFDO1FBQ3hFLENBQUM7OztPQUFBOzs7OztJQVFELGdDQUFROzs7O0lBQVIsVUFBUyxJQUFpQjtRQUN4QixJQUFJLENBQUMsYUFBYSxDQUFDLElBQUksQ0FBQyxJQUFJLENBQUMsQ0FBQztJQUNoQyxDQUFDOztnQkFmRixVQUFVOzs7O0lBZ0JYLG9CQUFDO0NBQUEsQUFoQkQsSUFnQkM7U0FmWSxhQUFhOzs7Ozs7SUFNeEIsc0NBQW9EIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgSW5qZWN0YWJsZSB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBPYnNlcnZhYmxlLCBTdWJqZWN0LCBCZWhhdmlvclN1YmplY3QgfSBmcm9tICdyeGpzJztcclxuaW1wb3J0IHsgZGlzdGluY3RVbnRpbENoYW5nZWQgfSBmcm9tICdyeGpzL29wZXJhdG9ycyc7XHJcbmltcG9ydCB7IFNDUkVFTl9TSVpFIH0gZnJvbSAnLi4vY29tcG9uZW50cy9zaXplLWRldGVjdG9yLmVudW0nO1xyXG5cclxuQEluamVjdGFibGUoKVxyXG5leHBvcnQgY2xhc3MgUmVzaXplU2VydmljZSB7XHJcblxyXG4gIGdldCBvblJlc2l6ZSQoKTogT2JzZXJ2YWJsZTxTQ1JFRU5fU0laRT4ge1xyXG4gICAgcmV0dXJuIHRoaXMucmVzaXplU3ViamVjdC5hc09ic2VydmFibGUoKS5waXBlKGRpc3RpbmN0VW50aWxDaGFuZ2VkKCkpO1xyXG4gIH1cclxuXHJcbiAgcHJpdmF0ZSByZXNpemVTdWJqZWN0OiBCZWhhdmlvclN1YmplY3Q8U0NSRUVOX1NJWkU+O1xyXG5cclxuICBjb25zdHJ1Y3RvcigpIHtcclxuICAgIHRoaXMucmVzaXplU3ViamVjdCA9IG5ldyBCZWhhdmlvclN1YmplY3QoU0NSRUVOX1NJWkUuTUQpO1xyXG4gIH1cclxuXHJcbiAgb25SZXNpemUoc2l6ZTogU0NSRUVOX1NJWkUpIHtcclxuICAgIHRoaXMucmVzaXplU3ViamVjdC5uZXh0KHNpemUpO1xyXG4gIH1cclxufVxyXG4iXX0=