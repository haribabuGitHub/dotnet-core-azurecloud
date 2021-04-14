/**
 * @fileoverview added by tsickle
 * Generated from: lib/directives/pipes/sort/sort.pipe.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { List } from 'immutable';
import { Pipe } from '@angular/core';
import { orderBy } from 'lodash';
export class SortByPipe {
    /**
     * @param {?} value
     * @param {?=} order
     * @param {?=} column
     * @return {?}
     */
    transform(value, order = '', column = '') {
        if (value === undefined || !value || order === '' || order === 'none' || !order) {
            return value;
        } // no array
        // no array
        /** @type {?} */
        let valueArray;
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
    }
}
SortByPipe.decorators = [
    { type: Pipe, args: [{ name: 'sortBy' },] }
];
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoic29ydC5waXBlLmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLWNsYWltcy1saWIvIiwic291cmNlcyI6WyJsaWIvZGlyZWN0aXZlcy9waXBlcy9zb3J0L3NvcnQucGlwZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxJQUFJLEVBQUUsTUFBTSxXQUFXLENBQUM7QUFDakMsT0FBTyxFQUFFLElBQUksRUFBaUIsTUFBTSxlQUFlLENBQUM7QUFDcEQsT0FBTyxFQUFFLE9BQU8sRUFBRSxNQUFNLFFBQVEsQ0FBQztBQUdqQyxNQUFNLE9BQU8sVUFBVTs7Ozs7OztJQUVyQixTQUFTLENBQUMsS0FBZ0IsRUFBRSxLQUFLLEdBQUcsRUFBRSxFQUFFLFNBQWlCLEVBQUU7UUFDekQsSUFBSSxLQUFLLEtBQUssU0FBUyxJQUFJLENBQUMsS0FBSyxJQUFJLEtBQUssS0FBSyxFQUFFLElBQUksS0FBSyxLQUFLLE1BQU0sSUFBSSxDQUFDLEtBQUssRUFBRTtZQUFFLE9BQU8sS0FBSyxDQUFDO1NBQUUsQ0FBQyxXQUFXOzs7WUFDMUcsVUFBVTtRQUNkLElBQUksSUFBSSxDQUFDLE1BQU0sQ0FBQyxLQUFLLENBQUMsRUFBRTtZQUN0QixVQUFVLEdBQUcsS0FBSyxDQUFDLE9BQU8sRUFBRSxDQUFDO1NBQzlCO2FBQU07WUFDTCxVQUFVLEdBQUcsS0FBSyxDQUFDO1NBQ3BCO1FBR0QsSUFBSSxVQUFVLENBQUMsTUFBTSxJQUFJLENBQUMsRUFBRTtZQUFFLE9BQU8sS0FBSyxDQUFDO1NBQUU7UUFDN0MsSUFBSSxDQUFDLE1BQU0sSUFBSSxNQUFNLEtBQUssRUFBRSxFQUFFO1lBQzVCLElBQUksS0FBSyxLQUFLLEtBQUssRUFBRTtnQkFBRSxPQUFPLEtBQUssQ0FBQyxJQUFJLEVBQUUsQ0FBQzthQUFFO2lCQUN4QztnQkFBRSxPQUFPLEtBQUssQ0FBQyxJQUFJLEVBQUUsQ0FBQyxPQUFPLEVBQUUsQ0FBQzthQUFFO1NBQ3hDO1FBQ0QsT0FBTyxPQUFPLENBQUMsVUFBVSxFQUFFLENBQUMsTUFBTSxDQUFDLEVBQUUsQ0FBQyxLQUFLLENBQUMsQ0FBQyxDQUFDO0lBQ2hELENBQUM7OztZQW5CRixJQUFJLFNBQUMsRUFBRSxJQUFJLEVBQUUsUUFBUSxFQUFFIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgTGlzdCB9IGZyb20gJ2ltbXV0YWJsZSc7XHJcbmltcG9ydCB7IFBpcGUsIFBpcGVUcmFuc2Zvcm0gfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgb3JkZXJCeSB9IGZyb20gJ2xvZGFzaCc7XHJcblxyXG5AUGlwZSh7IG5hbWU6ICdzb3J0QnknIH0pXHJcbmV4cG9ydCBjbGFzcyBTb3J0QnlQaXBlIGltcGxlbWVudHMgUGlwZVRyYW5zZm9ybSB7XHJcblxyXG4gIHRyYW5zZm9ybSh2YWx1ZTogTGlzdDxhbnk+LCBvcmRlciA9ICcnLCBjb2x1bW46IHN0cmluZyA9ICcnKTogTGlzdDxhbnk+IHtcclxuICAgIGlmICh2YWx1ZSA9PT0gdW5kZWZpbmVkIHx8ICF2YWx1ZSB8fCBvcmRlciA9PT0gJycgfHwgb3JkZXIgPT09ICdub25lJyB8fCAhb3JkZXIpIHsgcmV0dXJuIHZhbHVlOyB9IC8vIG5vIGFycmF5XHJcbiAgICBsZXQgdmFsdWVBcnJheTtcclxuICAgIGlmIChMaXN0LmlzTGlzdCh2YWx1ZSkpIHtcclxuICAgICAgdmFsdWVBcnJheSA9IHZhbHVlLnRvQXJyYXkoKTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHZhbHVlQXJyYXkgPSB2YWx1ZTtcclxuICAgIH1cclxuXHJcblxyXG4gICAgaWYgKHZhbHVlQXJyYXkubGVuZ3RoIDw9IDEpIHsgcmV0dXJuIHZhbHVlOyB9XHJcbiAgICBpZiAoIWNvbHVtbiB8fCBjb2x1bW4gPT09ICcnKSB7XHJcbiAgICAgIGlmIChvcmRlciA9PT0gJ2FzYycpIHsgcmV0dXJuIHZhbHVlLnNvcnQoKTsgfVxyXG4gICAgICBlbHNlIHsgcmV0dXJuIHZhbHVlLnNvcnQoKS5yZXZlcnNlKCk7IH1cclxuICAgIH1cclxuICAgIHJldHVybiBvcmRlckJ5KHZhbHVlQXJyYXksIFtjb2x1bW5dLCBbb3JkZXJdKTtcclxuICB9XHJcbn1cclxuIl19