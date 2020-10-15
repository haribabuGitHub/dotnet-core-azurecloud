/**
 * @fileoverview added by tsickle
 * Generated from: lib/directives/pipes/sort/sort.pipe.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Pipe } from '@angular/core';
import { orderBy } from 'lodash';
var SortByPipe = /** @class */ (function () {
    function SortByPipe() {
    }
    /**
     * @param {?} value
     * @param {?=} order
     * @param {?=} column
     * @return {?}
     */
    SortByPipe.prototype.transform = /**
     * @param {?} value
     * @param {?=} order
     * @param {?=} column
     * @return {?}
     */
    function (value, order, column) {
        if (order === void 0) { order = ''; }
        if (column === void 0) { column = ''; }
        if (value === undefined || !value || order === '' || !order) {
            return value;
        } // no array
        // no array
        /** @type {?} */
        var valueArray = value.toArray();
        if (valueArray.length <= 1) {
            return value;
        }
        if (!column || column === '') {
            if (order === 'asc') {
                return value.sort();
            }
            else {
                return value.sort().reverse();
            }
        }
        return orderBy(valueArray, [column], [order]);
    };
    SortByPipe.decorators = [
        { type: Pipe, args: [{ name: 'sortBy' },] }
    ];
    return SortByPipe;
}());
export { SortByPipe };
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoic29ydC5waXBlLmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLWNsYWltcy1saWIvIiwic291cmNlcyI6WyJsaWIvZGlyZWN0aXZlcy9waXBlcy9zb3J0L3NvcnQucGlwZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUNBLE9BQU8sRUFBRSxJQUFJLEVBQWlCLE1BQU0sZUFBZSxDQUFDO0FBQ3BELE9BQU8sRUFBRSxPQUFPLEVBQUUsTUFBTSxRQUFRLENBQUM7QUFFakM7SUFBQTtJQWFBLENBQUM7Ozs7Ozs7SUFWQyw4QkFBUzs7Ozs7O0lBQVQsVUFBVSxLQUFnQixFQUFFLEtBQVUsRUFBRSxNQUFtQjtRQUEvQixzQkFBQSxFQUFBLFVBQVU7UUFBRSx1QkFBQSxFQUFBLFdBQW1CO1FBQ3pELElBQUksS0FBSyxLQUFLLFNBQVMsSUFBSSxDQUFDLEtBQUssSUFBSSxLQUFLLEtBQUssRUFBRSxJQUFJLENBQUMsS0FBSyxFQUFFO1lBQUUsT0FBTyxLQUFLLENBQUM7U0FBRSxDQUFDLFdBQVc7OztZQUNwRixVQUFVLEdBQUcsS0FBSyxDQUFDLE9BQU8sRUFBRTtRQUNsQyxJQUFJLFVBQVUsQ0FBQyxNQUFNLElBQUksQ0FBQyxFQUFFO1lBQUUsT0FBTyxLQUFLLENBQUM7U0FBRTtRQUM3QyxJQUFJLENBQUMsTUFBTSxJQUFJLE1BQU0sS0FBSyxFQUFFLEVBQUU7WUFDNUIsSUFBSSxLQUFLLEtBQUssS0FBSyxFQUFFO2dCQUFFLE9BQU8sS0FBSyxDQUFDLElBQUksRUFBRSxDQUFDO2FBQUU7aUJBQ3hDO2dCQUFFLE9BQU8sS0FBSyxDQUFDLElBQUksRUFBRSxDQUFDLE9BQU8sRUFBRSxDQUFDO2FBQUU7U0FDeEM7UUFDRCxPQUFPLE9BQU8sQ0FBQyxVQUFVLEVBQUUsQ0FBQyxNQUFNLENBQUMsRUFBRSxDQUFDLEtBQUssQ0FBQyxDQUFDLENBQUM7SUFDaEQsQ0FBQzs7Z0JBWkYsSUFBSSxTQUFDLEVBQUUsSUFBSSxFQUFFLFFBQVEsRUFBRTs7SUFheEIsaUJBQUM7Q0FBQSxBQWJELElBYUM7U0FaWSxVQUFVIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgTGlzdCB9IGZyb20gJ2ltbXV0YWJsZSc7XHJcbmltcG9ydCB7IFBpcGUsIFBpcGVUcmFuc2Zvcm0gfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgb3JkZXJCeSB9IGZyb20gJ2xvZGFzaCc7XHJcblxyXG5AUGlwZSh7IG5hbWU6ICdzb3J0QnknIH0pXHJcbmV4cG9ydCBjbGFzcyBTb3J0QnlQaXBlIGltcGxlbWVudHMgUGlwZVRyYW5zZm9ybSB7XHJcblxyXG4gIHRyYW5zZm9ybSh2YWx1ZTogTGlzdDxhbnk+LCBvcmRlciA9ICcnLCBjb2x1bW46IHN0cmluZyA9ICcnKTogTGlzdDxhbnk+IHtcclxuICAgIGlmICh2YWx1ZSA9PT0gdW5kZWZpbmVkIHx8ICF2YWx1ZSB8fCBvcmRlciA9PT0gJycgfHwgIW9yZGVyKSB7IHJldHVybiB2YWx1ZTsgfSAvLyBubyBhcnJheVxyXG4gICAgY29uc3QgdmFsdWVBcnJheSA9IHZhbHVlLnRvQXJyYXkoKTtcclxuICAgIGlmICh2YWx1ZUFycmF5Lmxlbmd0aCA8PSAxKSB7IHJldHVybiB2YWx1ZTsgfVxyXG4gICAgaWYgKCFjb2x1bW4gfHwgY29sdW1uID09PSAnJykge1xyXG4gICAgICBpZiAob3JkZXIgPT09ICdhc2MnKSB7IHJldHVybiB2YWx1ZS5zb3J0KCk7IH1cclxuICAgICAgZWxzZSB7IHJldHVybiB2YWx1ZS5zb3J0KCkucmV2ZXJzZSgpOyB9XHJcbiAgICB9XHJcbiAgICByZXR1cm4gb3JkZXJCeSh2YWx1ZUFycmF5LCBbY29sdW1uXSwgW29yZGVyXSk7XHJcbiAgfVxyXG59XHJcbiJdfQ==