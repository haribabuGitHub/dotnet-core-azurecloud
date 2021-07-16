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
                if (value[key[0]]) {
                    return value[key[0]].description;
                }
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoicmVzb3VyY2UucGlwZS5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2R4Yy1jbGFpbXMtbGliLyIsInNvdXJjZXMiOlsibGliL2RpcmVjdGl2ZXMvcGlwZXMvcmVzb3VyY2UvcmVzb3VyY2UucGlwZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxJQUFJLEVBQWlCLE1BQU0sZUFBZSxDQUFDO0FBRXBEO0lBQUE7SUFvQkEsQ0FBQzs7Ozs7O0lBaEJDLGdDQUFTOzs7OztJQUFULFVBQVUsS0FBK0Q7UUFDdkUsYUFBZ0I7YUFBaEIsVUFBZ0IsRUFBaEIscUJBQWdCLEVBQWhCLElBQWdCO1lBQWhCLDRCQUFnQjs7UUFDaEIsSUFBSSxLQUFLLEtBQUssU0FBUyxJQUFJLEtBQUssS0FBSyxJQUFJLEVBQUU7WUFDekMsSUFBSSxHQUFHLENBQUMsTUFBTSxLQUFLLENBQUMsRUFBRTtnQkFDcEIsSUFBRyxLQUFLLENBQUMsR0FBRyxDQUFDLENBQUMsQ0FBQyxDQUFDLEVBQUM7b0JBQ2YsT0FBTyxLQUFLLENBQUMsR0FBRyxDQUFDLENBQUMsQ0FBQyxDQUFDLENBQUMsV0FBVyxDQUFDO2lCQUNsQzthQUNGO2lCQUFNOztvQkFDRCxRQUFNLEdBQUcsRUFBRTtnQkFDZixHQUFHLENBQUMsT0FBTzs7OztnQkFBQyxVQUFBLE9BQU87b0JBQ2pCLFFBQU0sSUFBSSxLQUFLLENBQUMsT0FBTyxDQUFDLENBQUMsV0FBVyxHQUFHLEdBQUcsQ0FBQztnQkFDN0MsQ0FBQyxFQUFDLENBQUM7Z0JBQ0gsT0FBTyxRQUFNLENBQUM7YUFDZjtTQUNGO0lBQ0gsQ0FBQzs7Z0JBbkJGLElBQUksU0FBQztvQkFDSixJQUFJLEVBQUUsVUFBVTtpQkFDakI7O0lBa0JELG1CQUFDO0NBQUEsQUFwQkQsSUFvQkM7U0FqQlksWUFBWSIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IFBpcGUsIFBpcGVUcmFuc2Zvcm0gfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuXHJcbkBQaXBlKHtcclxuICBuYW1lOiAncmVzb3VyY2UnXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBSZXNvdXJjZVBpcGUgaW1wbGVtZW50cyBQaXBlVHJhbnNmb3JtIHtcclxuICB0cmFuc2Zvcm0odmFsdWU6IHsgW2tleTogc3RyaW5nXTogeyBkZXNjcmlwdGlvbjogc3RyaW5nLCB0eXBlOiBzdHJpbmcgfSB9LFxyXG4gICAgLi4ua2V5OiBzdHJpbmdbXSk6IGFueSB7XHJcbiAgICBpZiAodmFsdWUgIT09IHVuZGVmaW5lZCAmJiB2YWx1ZSAhPT0gbnVsbCkge1xyXG4gICAgICBpZiAoa2V5Lmxlbmd0aCA9PT0gMSkge1xyXG4gICAgICAgIGlmKHZhbHVlW2tleVswXV0pe1xyXG4gICAgICAgICAgcmV0dXJuIHZhbHVlW2tleVswXV0uZGVzY3JpcHRpb247XHJcbiAgICAgICAgfVxyXG4gICAgICB9IGVsc2Uge1xyXG4gICAgICAgIGxldCByZXN1bHQgPSAnJztcclxuICAgICAgICBrZXkuZm9yRWFjaChlbGVtZW50ID0+IHtcclxuICAgICAgICAgIHJlc3VsdCArPSB2YWx1ZVtlbGVtZW50XS5kZXNjcmlwdGlvbiArICcgJztcclxuICAgICAgICB9KTtcclxuICAgICAgICByZXR1cm4gcmVzdWx0O1xyXG4gICAgICB9XHJcbiAgICB9XHJcbiAgfVxyXG59XHJcbiJdfQ==