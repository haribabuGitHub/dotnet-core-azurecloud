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
        if (value === undefined || !value || order === '' || !order) {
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoic29ydC5waXBlLmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLWNsYWltcy1saWIvIiwic291cmNlcyI6WyJsaWIvZGlyZWN0aXZlcy9waXBlcy9zb3J0L3NvcnQucGlwZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxJQUFJLEVBQUUsTUFBTSxXQUFXLENBQUM7QUFDakMsT0FBTyxFQUFFLElBQUksRUFBaUIsTUFBTSxlQUFlLENBQUM7QUFDcEQsT0FBTyxFQUFFLE9BQU8sRUFBRSxNQUFNLFFBQVEsQ0FBQztBQUdqQyxNQUFNLE9BQU8sVUFBVTs7Ozs7OztJQUVyQixTQUFTLENBQUMsS0FBZ0IsRUFBRSxLQUFLLEdBQUcsRUFBRSxFQUFFLFNBQWlCLEVBQUU7UUFDekQsSUFBSSxLQUFLLEtBQUssU0FBUyxJQUFJLENBQUMsS0FBSyxJQUFJLEtBQUssS0FBSyxFQUFFLElBQUksQ0FBQyxLQUFLLEVBQUU7WUFBRSxPQUFPLEtBQUssQ0FBQztTQUFFLENBQUMsV0FBVzs7O1lBQ3RGLFVBQVU7UUFDZCxJQUFJLElBQUksQ0FBQyxNQUFNLENBQUMsS0FBSyxDQUFDLEVBQUU7WUFDdEIsVUFBVSxHQUFHLEtBQUssQ0FBQyxPQUFPLEVBQUUsQ0FBQztTQUM5QjthQUFNO1lBQ0wsVUFBVSxHQUFHLEtBQUssQ0FBQztTQUNwQjtRQUdELElBQUksVUFBVSxDQUFDLE1BQU0sSUFBSSxDQUFDLEVBQUU7WUFBRSxPQUFPLEtBQUssQ0FBQztTQUFFO1FBQzdDLElBQUksQ0FBQyxNQUFNLElBQUksTUFBTSxLQUFLLEVBQUUsRUFBRTtZQUM1QixJQUFJLEtBQUssS0FBSyxLQUFLLEVBQUU7Z0JBQUUsT0FBTyxLQUFLLENBQUMsSUFBSSxFQUFFLENBQUM7YUFBRTtpQkFDeEM7Z0JBQUUsT0FBTyxLQUFLLENBQUMsSUFBSSxFQUFFLENBQUMsT0FBTyxFQUFFLENBQUM7YUFBRTtTQUN4QztRQUNELE9BQU8sT0FBTyxDQUFDLFVBQVUsRUFBRSxDQUFDLE1BQU0sQ0FBQyxFQUFFLENBQUMsS0FBSyxDQUFDLENBQUMsQ0FBQztJQUNoRCxDQUFDOzs7WUFuQkYsSUFBSSxTQUFDLEVBQUUsSUFBSSxFQUFFLFFBQVEsRUFBRSIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IExpc3QgfSBmcm9tICdpbW11dGFibGUnO1xyXG5pbXBvcnQgeyBQaXBlLCBQaXBlVHJhbnNmb3JtIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IG9yZGVyQnkgfSBmcm9tICdsb2Rhc2gnO1xyXG5cclxuQFBpcGUoeyBuYW1lOiAnc29ydEJ5JyB9KVxyXG5leHBvcnQgY2xhc3MgU29ydEJ5UGlwZSBpbXBsZW1lbnRzIFBpcGVUcmFuc2Zvcm0ge1xyXG5cclxuICB0cmFuc2Zvcm0odmFsdWU6IExpc3Q8YW55Piwgb3JkZXIgPSAnJywgY29sdW1uOiBzdHJpbmcgPSAnJyk6IExpc3Q8YW55PiB7XHJcbiAgICBpZiAodmFsdWUgPT09IHVuZGVmaW5lZCB8fCAhdmFsdWUgfHwgb3JkZXIgPT09ICcnIHx8ICFvcmRlcikgeyByZXR1cm4gdmFsdWU7IH0gLy8gbm8gYXJyYXlcclxuICAgIGxldCB2YWx1ZUFycmF5O1xyXG4gICAgaWYgKExpc3QuaXNMaXN0KHZhbHVlKSkge1xyXG4gICAgICB2YWx1ZUFycmF5ID0gdmFsdWUudG9BcnJheSgpO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdmFsdWVBcnJheSA9IHZhbHVlO1xyXG4gICAgfVxyXG5cclxuXHJcbiAgICBpZiAodmFsdWVBcnJheS5sZW5ndGggPD0gMSkgeyByZXR1cm4gdmFsdWU7IH1cclxuICAgIGlmICghY29sdW1uIHx8IGNvbHVtbiA9PT0gJycpIHtcclxuICAgICAgaWYgKG9yZGVyID09PSAnYXNjJykgeyByZXR1cm4gdmFsdWUuc29ydCgpOyB9XHJcbiAgICAgIGVsc2UgeyByZXR1cm4gdmFsdWUuc29ydCgpLnJldmVyc2UoKTsgfVxyXG4gICAgfVxyXG4gICAgcmV0dXJuIG9yZGVyQnkodmFsdWVBcnJheSwgW2NvbHVtbl0sIFtvcmRlcl0pO1xyXG4gIH1cclxufVxyXG4iXX0=