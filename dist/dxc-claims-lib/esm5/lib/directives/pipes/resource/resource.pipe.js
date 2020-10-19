/**
 * @fileoverview added by tsickle
 * Generated from: lib/directives/pipes/resource/resource.pipe.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Pipe } from '@angular/core';
var ResourcePipe = /** @class */ (function () {
    function ResourcePipe() {
    }
    /**
     * @param {?} value
     * @param {...?} key
     * @return {?}
     */
    ResourcePipe.prototype.transform = /**
     * @param {?} value
     * @param {...?} key
     * @return {?}
     */
    function (value) {
        var key = [];
        for (var _i = 1; _i < arguments.length; _i++) {
            key[_i - 1] = arguments[_i];
        }
        if (value !== undefined && value !== null) {
            if (key.length === 1) {
                return value[key[0]].description;
            }
            else {
                /** @type {?} */
                var result_1 = '';
                key.forEach((/**
                 * @param {?} element
                 * @return {?}
                 */
                function (element) {
                    result_1 += value[element].description + ' ';
                }));
                return result_1;
            }
        }
    };
    ResourcePipe.decorators = [
        { type: Pipe, args: [{
                    name: 'resource'
                },] }
    ];
    return ResourcePipe;
}());
export { ResourcePipe };
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoicmVzb3VyY2UucGlwZS5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2R4Yy1jbGFpbXMtbGliLyIsInNvdXJjZXMiOlsibGliL2RpcmVjdGl2ZXMvcGlwZXMvcmVzb3VyY2UvcmVzb3VyY2UucGlwZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxJQUFJLEVBQWlCLE1BQU0sZUFBZSxDQUFDO0FBRXBEO0lBQUE7SUFrQkEsQ0FBQzs7Ozs7O0lBZEMsZ0NBQVM7Ozs7O0lBQVQsVUFBVSxLQUErRDtRQUN2RSxhQUFnQjthQUFoQixVQUFnQixFQUFoQixxQkFBZ0IsRUFBaEIsSUFBZ0I7WUFBaEIsNEJBQWdCOztRQUNoQixJQUFJLEtBQUssS0FBSyxTQUFTLElBQUksS0FBSyxLQUFLLElBQUksRUFBRTtZQUN6QyxJQUFJLEdBQUcsQ0FBQyxNQUFNLEtBQUssQ0FBQyxFQUFFO2dCQUNwQixPQUFPLEtBQUssQ0FBQyxHQUFHLENBQUMsQ0FBQyxDQUFDLENBQUMsQ0FBQyxXQUFXLENBQUM7YUFDbEM7aUJBQU07O29CQUNELFFBQU0sR0FBRyxFQUFFO2dCQUNmLEdBQUcsQ0FBQyxPQUFPOzs7O2dCQUFDLFVBQUEsT0FBTztvQkFDakIsUUFBTSxJQUFJLEtBQUssQ0FBQyxPQUFPLENBQUMsQ0FBQyxXQUFXLEdBQUcsR0FBRyxDQUFDO2dCQUM3QyxDQUFDLEVBQUMsQ0FBQztnQkFDSCxPQUFPLFFBQU0sQ0FBQzthQUNmO1NBQ0Y7SUFDSCxDQUFDOztnQkFqQkYsSUFBSSxTQUFDO29CQUNKLElBQUksRUFBRSxVQUFVO2lCQUNqQjs7SUFnQkQsbUJBQUM7Q0FBQSxBQWxCRCxJQWtCQztTQWZZLFlBQVkiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBQaXBlLCBQaXBlVHJhbnNmb3JtIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcblxyXG5AUGlwZSh7XHJcbiAgbmFtZTogJ3Jlc291cmNlJ1xyXG59KVxyXG5leHBvcnQgY2xhc3MgUmVzb3VyY2VQaXBlIGltcGxlbWVudHMgUGlwZVRyYW5zZm9ybSB7XHJcbiAgdHJhbnNmb3JtKHZhbHVlOiB7IFtrZXk6IHN0cmluZ106IHsgZGVzY3JpcHRpb246IHN0cmluZywgdHlwZTogc3RyaW5nIH0gfSxcclxuICAgIC4uLmtleTogc3RyaW5nW10pOiBhbnkge1xyXG4gICAgaWYgKHZhbHVlICE9PSB1bmRlZmluZWQgJiYgdmFsdWUgIT09IG51bGwpIHtcclxuICAgICAgaWYgKGtleS5sZW5ndGggPT09IDEpIHtcclxuICAgICAgICByZXR1cm4gdmFsdWVba2V5WzBdXS5kZXNjcmlwdGlvbjtcclxuICAgICAgfSBlbHNlIHtcclxuICAgICAgICBsZXQgcmVzdWx0ID0gJyc7XHJcbiAgICAgICAga2V5LmZvckVhY2goZWxlbWVudCA9PiB7XHJcbiAgICAgICAgICByZXN1bHQgKz0gdmFsdWVbZWxlbWVudF0uZGVzY3JpcHRpb24gKyAnICc7XHJcbiAgICAgICAgfSk7XHJcbiAgICAgICAgcmV0dXJuIHJlc3VsdDtcclxuICAgICAgfVxyXG4gICAgfVxyXG4gIH1cclxufVxyXG4iXX0=