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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoic2l6ZS1kZXRlY3Rvci5zZXJ2aWNlLmpzIiwic291cmNlUm9vdCI6Im5nOi8vYXNzdXJlY2xhaW1zLWNvbW1vbi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL3NpemUtZGV0ZWN0b3Iuc2VydmljZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxVQUFVLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFDM0MsT0FBTyxFQUF1QixlQUFlLEVBQUUsTUFBTSxNQUFNLENBQUM7QUFDNUQsT0FBTyxFQUFFLG9CQUFvQixFQUFFLE1BQU0sZ0JBQWdCLENBQUM7QUFDdEQsT0FBTyxFQUFFLFdBQVcsRUFBRSxNQUFNLGtDQUFrQyxDQUFDO0FBRS9EO0lBU0U7UUFDRSxJQUFJLENBQUMsYUFBYSxHQUFHLElBQUksZUFBZSxDQUFDLFdBQVcsQ0FBQyxFQUFFLENBQUMsQ0FBQztJQUMzRCxDQUFDO0lBUkQsc0JBQUksb0NBQVM7Ozs7UUFBYjtZQUNFLE9BQU8sSUFBSSxDQUFDLGFBQWEsQ0FBQyxZQUFZLEVBQUUsQ0FBQyxJQUFJLENBQUMsb0JBQW9CLEVBQUUsQ0FBQyxDQUFDO1FBQ3hFLENBQUM7OztPQUFBOzs7OztJQVFELGdDQUFROzs7O0lBQVIsVUFBUyxJQUFpQjtRQUN4QixJQUFJLENBQUMsYUFBYSxDQUFDLElBQUksQ0FBQyxJQUFJLENBQUMsQ0FBQztJQUNoQyxDQUFDOztnQkFmRixVQUFVOzs7O0lBZ0JYLG9CQUFDO0NBQUEsQUFoQkQsSUFnQkM7U0FmWSxhQUFhOzs7Ozs7SUFNeEIsc0NBQW9EIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgSW5qZWN0YWJsZSB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xuaW1wb3J0IHsgT2JzZXJ2YWJsZSwgU3ViamVjdCwgQmVoYXZpb3JTdWJqZWN0IH0gZnJvbSAncnhqcyc7XG5pbXBvcnQgeyBkaXN0aW5jdFVudGlsQ2hhbmdlZCB9IGZyb20gJ3J4anMvb3BlcmF0b3JzJztcbmltcG9ydCB7IFNDUkVFTl9TSVpFIH0gZnJvbSAnLi4vY29tcG9uZW50cy9zaXplLWRldGVjdG9yLmVudW0nO1xuXG5ASW5qZWN0YWJsZSgpXG5leHBvcnQgY2xhc3MgUmVzaXplU2VydmljZSB7XG5cbiAgZ2V0IG9uUmVzaXplJCgpOiBPYnNlcnZhYmxlPFNDUkVFTl9TSVpFPiB7XG4gICAgcmV0dXJuIHRoaXMucmVzaXplU3ViamVjdC5hc09ic2VydmFibGUoKS5waXBlKGRpc3RpbmN0VW50aWxDaGFuZ2VkKCkpO1xuICB9XG5cbiAgcHJpdmF0ZSByZXNpemVTdWJqZWN0OiBCZWhhdmlvclN1YmplY3Q8U0NSRUVOX1NJWkU+O1xuXG4gIGNvbnN0cnVjdG9yKCkge1xuICAgIHRoaXMucmVzaXplU3ViamVjdCA9IG5ldyBCZWhhdmlvclN1YmplY3QoU0NSRUVOX1NJWkUuTUQpO1xuICB9XG5cbiAgb25SZXNpemUoc2l6ZTogU0NSRUVOX1NJWkUpIHtcbiAgICB0aGlzLnJlc2l6ZVN1YmplY3QubmV4dChzaXplKTtcbiAgfVxufVxuIl19