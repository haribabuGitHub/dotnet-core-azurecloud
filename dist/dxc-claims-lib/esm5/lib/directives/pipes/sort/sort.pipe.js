/**
 * @fileoverview added by tsickle
 * Generated from: lib/directives/pipes/sort/sort.pipe.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { List } from 'immutable';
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
        var valueArray;
        if (List.isList(value)) {
            valueArray = value.toArray();
        }
        else {
            valueArray = value;
        }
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoic29ydC5waXBlLmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLWNsYWltcy1saWIvIiwic291cmNlcyI6WyJsaWIvZGlyZWN0aXZlcy9waXBlcy9zb3J0L3NvcnQucGlwZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxJQUFJLEVBQUUsTUFBTSxXQUFXLENBQUM7QUFDakMsT0FBTyxFQUFFLElBQUksRUFBaUIsTUFBTSxlQUFlLENBQUM7QUFDcEQsT0FBTyxFQUFFLE9BQU8sRUFBRSxNQUFNLFFBQVEsQ0FBQztBQUVqQztJQUFBO0lBb0JBLENBQUM7Ozs7Ozs7SUFqQkMsOEJBQVM7Ozs7OztJQUFULFVBQVUsS0FBZ0IsRUFBRSxLQUFVLEVBQUUsTUFBbUI7UUFBL0Isc0JBQUEsRUFBQSxVQUFVO1FBQUUsdUJBQUEsRUFBQSxXQUFtQjtRQUN6RCxJQUFJLEtBQUssS0FBSyxTQUFTLElBQUksQ0FBQyxLQUFLLElBQUksS0FBSyxLQUFLLEVBQUUsSUFBSSxDQUFDLEtBQUssRUFBRTtZQUFFLE9BQU8sS0FBSyxDQUFDO1NBQUUsQ0FBQyxXQUFXOzs7WUFDdEYsVUFBVTtRQUNkLElBQUksSUFBSSxDQUFDLE1BQU0sQ0FBQyxLQUFLLENBQUMsRUFBRTtZQUN0QixVQUFVLEdBQUcsS0FBSyxDQUFDLE9BQU8sRUFBRSxDQUFDO1NBQzlCO2FBQU07WUFDTCxVQUFVLEdBQUcsS0FBSyxDQUFDO1NBQ3BCO1FBR0QsSUFBSSxVQUFVLENBQUMsTUFBTSxJQUFJLENBQUMsRUFBRTtZQUFFLE9BQU8sS0FBSyxDQUFDO1NBQUU7UUFDN0MsSUFBSSxDQUFDLE1BQU0sSUFBSSxNQUFNLEtBQUssRUFBRSxFQUFFO1lBQzVCLElBQUksS0FBSyxLQUFLLEtBQUssRUFBRTtnQkFBRSxPQUFPLEtBQUssQ0FBQyxJQUFJLEVBQUUsQ0FBQzthQUFFO2lCQUN4QztnQkFBRSxPQUFPLEtBQUssQ0FBQyxJQUFJLEVBQUUsQ0FBQyxPQUFPLEVBQUUsQ0FBQzthQUFFO1NBQ3hDO1FBQ0QsT0FBTyxPQUFPLENBQUMsVUFBVSxFQUFFLENBQUMsTUFBTSxDQUFDLEVBQUUsQ0FBQyxLQUFLLENBQUMsQ0FBQyxDQUFDO0lBQ2hELENBQUM7O2dCQW5CRixJQUFJLFNBQUMsRUFBRSxJQUFJLEVBQUUsUUFBUSxFQUFFOztJQW9CeEIsaUJBQUM7Q0FBQSxBQXBCRCxJQW9CQztTQW5CWSxVQUFVIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgTGlzdCB9IGZyb20gJ2ltbXV0YWJsZSc7XHJcbmltcG9ydCB7IFBpcGUsIFBpcGVUcmFuc2Zvcm0gfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgb3JkZXJCeSB9IGZyb20gJ2xvZGFzaCc7XHJcblxyXG5AUGlwZSh7IG5hbWU6ICdzb3J0QnknIH0pXHJcbmV4cG9ydCBjbGFzcyBTb3J0QnlQaXBlIGltcGxlbWVudHMgUGlwZVRyYW5zZm9ybSB7XHJcblxyXG4gIHRyYW5zZm9ybSh2YWx1ZTogTGlzdDxhbnk+LCBvcmRlciA9ICcnLCBjb2x1bW46IHN0cmluZyA9ICcnKTogTGlzdDxhbnk+IHtcclxuICAgIGlmICh2YWx1ZSA9PT0gdW5kZWZpbmVkIHx8ICF2YWx1ZSB8fCBvcmRlciA9PT0gJycgfHwgIW9yZGVyKSB7IHJldHVybiB2YWx1ZTsgfSAvLyBubyBhcnJheVxyXG4gICAgbGV0IHZhbHVlQXJyYXk7XHJcbiAgICBpZiAoTGlzdC5pc0xpc3QodmFsdWUpKSB7XHJcbiAgICAgIHZhbHVlQXJyYXkgPSB2YWx1ZS50b0FycmF5KCk7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB2YWx1ZUFycmF5ID0gdmFsdWU7XHJcbiAgICB9XHJcblxyXG5cclxuICAgIGlmICh2YWx1ZUFycmF5Lmxlbmd0aCA8PSAxKSB7IHJldHVybiB2YWx1ZTsgfVxyXG4gICAgaWYgKCFjb2x1bW4gfHwgY29sdW1uID09PSAnJykge1xyXG4gICAgICBpZiAob3JkZXIgPT09ICdhc2MnKSB7IHJldHVybiB2YWx1ZS5zb3J0KCk7IH1cclxuICAgICAgZWxzZSB7IHJldHVybiB2YWx1ZS5zb3J0KCkucmV2ZXJzZSgpOyB9XHJcbiAgICB9XHJcbiAgICByZXR1cm4gb3JkZXJCeSh2YWx1ZUFycmF5LCBbY29sdW1uXSwgW29yZGVyXSk7XHJcbiAgfVxyXG59XHJcbiJdfQ==