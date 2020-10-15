/**
 * @fileoverview added by tsickle
 * Generated from: lib/directives/pipes/sort/sort.pipe.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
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
        if (value === undefined || !value || order === '' || !order) {
            return value;
        } // no array
        // no array
        /** @type {?} */
        const valueArray = value.toArray();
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoic29ydC5waXBlLmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLWNsYWltcy1saWIvIiwic291cmNlcyI6WyJsaWIvZGlyZWN0aXZlcy9waXBlcy9zb3J0L3NvcnQucGlwZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUNBLE9BQU8sRUFBRSxJQUFJLEVBQWlCLE1BQU0sZUFBZSxDQUFDO0FBQ3BELE9BQU8sRUFBRSxPQUFPLEVBQUUsTUFBTSxRQUFRLENBQUM7QUFHakMsTUFBTSxPQUFPLFVBQVU7Ozs7Ozs7SUFFckIsU0FBUyxDQUFDLEtBQWdCLEVBQUUsS0FBSyxHQUFHLEVBQUUsRUFBRSxTQUFpQixFQUFFO1FBQ3pELElBQUksS0FBSyxLQUFLLFNBQVMsSUFBSSxDQUFDLEtBQUssSUFBSSxLQUFLLEtBQUssRUFBRSxJQUFJLENBQUMsS0FBSyxFQUFFO1lBQUUsT0FBTyxLQUFLLENBQUM7U0FBRSxDQUFDLFdBQVc7OztjQUNwRixVQUFVLEdBQUcsS0FBSyxDQUFDLE9BQU8sRUFBRTtRQUNsQyxJQUFJLFVBQVUsQ0FBQyxNQUFNLElBQUksQ0FBQyxFQUFFO1lBQUUsT0FBTyxLQUFLLENBQUM7U0FBRTtRQUM3QyxJQUFJLENBQUMsTUFBTSxJQUFJLE1BQU0sS0FBSyxFQUFFLEVBQUU7WUFDNUIsSUFBSSxLQUFLLEtBQUssS0FBSyxFQUFFO2dCQUFFLE9BQU8sS0FBSyxDQUFDLElBQUksRUFBRSxDQUFDO2FBQUU7aUJBQ3hDO2dCQUFFLE9BQU8sS0FBSyxDQUFDLElBQUksRUFBRSxDQUFDLE9BQU8sRUFBRSxDQUFDO2FBQUU7U0FDeEM7UUFDRCxPQUFPLE9BQU8sQ0FBQyxVQUFVLEVBQUUsQ0FBQyxNQUFNLENBQUMsRUFBRSxDQUFDLEtBQUssQ0FBQyxDQUFDLENBQUM7SUFDaEQsQ0FBQzs7O1lBWkYsSUFBSSxTQUFDLEVBQUUsSUFBSSxFQUFFLFFBQVEsRUFBRSIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IExpc3QgfSBmcm9tICdpbW11dGFibGUnO1xyXG5pbXBvcnQgeyBQaXBlLCBQaXBlVHJhbnNmb3JtIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IG9yZGVyQnkgfSBmcm9tICdsb2Rhc2gnO1xyXG5cclxuQFBpcGUoeyBuYW1lOiAnc29ydEJ5JyB9KVxyXG5leHBvcnQgY2xhc3MgU29ydEJ5UGlwZSBpbXBsZW1lbnRzIFBpcGVUcmFuc2Zvcm0ge1xyXG5cclxuICB0cmFuc2Zvcm0odmFsdWU6IExpc3Q8YW55Piwgb3JkZXIgPSAnJywgY29sdW1uOiBzdHJpbmcgPSAnJyk6IExpc3Q8YW55PiB7XHJcbiAgICBpZiAodmFsdWUgPT09IHVuZGVmaW5lZCB8fCAhdmFsdWUgfHwgb3JkZXIgPT09ICcnIHx8ICFvcmRlcikgeyByZXR1cm4gdmFsdWU7IH0gLy8gbm8gYXJyYXlcclxuICAgIGNvbnN0IHZhbHVlQXJyYXkgPSB2YWx1ZS50b0FycmF5KCk7XHJcbiAgICBpZiAodmFsdWVBcnJheS5sZW5ndGggPD0gMSkgeyByZXR1cm4gdmFsdWU7IH1cclxuICAgIGlmICghY29sdW1uIHx8IGNvbHVtbiA9PT0gJycpIHtcclxuICAgICAgaWYgKG9yZGVyID09PSAnYXNjJykgeyByZXR1cm4gdmFsdWUuc29ydCgpOyB9XHJcbiAgICAgIGVsc2UgeyByZXR1cm4gdmFsdWUuc29ydCgpLnJldmVyc2UoKTsgfVxyXG4gICAgfVxyXG4gICAgcmV0dXJuIG9yZGVyQnkodmFsdWVBcnJheSwgW2NvbHVtbl0sIFtvcmRlcl0pO1xyXG4gIH1cclxufVxyXG4iXX0=