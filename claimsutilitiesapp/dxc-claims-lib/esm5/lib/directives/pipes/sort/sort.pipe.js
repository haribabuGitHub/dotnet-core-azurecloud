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
        if (value === undefined || !value || order === '' || order === 'none' || !order) {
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoic29ydC5waXBlLmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLWNsYWltcy1saWIvIiwic291cmNlcyI6WyJsaWIvZGlyZWN0aXZlcy9waXBlcy9zb3J0L3NvcnQucGlwZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxJQUFJLEVBQUUsTUFBTSxXQUFXLENBQUM7QUFDakMsT0FBTyxFQUFFLElBQUksRUFBaUIsTUFBTSxlQUFlLENBQUM7QUFDcEQsT0FBTyxFQUFFLE9BQU8sRUFBRSxNQUFNLFFBQVEsQ0FBQztBQUVqQztJQUFBO0lBb0JBLENBQUM7Ozs7Ozs7SUFqQkMsOEJBQVM7Ozs7OztJQUFULFVBQVUsS0FBZ0IsRUFBRSxLQUFVLEVBQUUsTUFBbUI7UUFBL0Isc0JBQUEsRUFBQSxVQUFVO1FBQUUsdUJBQUEsRUFBQSxXQUFtQjtRQUN6RCxJQUFJLEtBQUssS0FBSyxTQUFTLElBQUksQ0FBQyxLQUFLLElBQUksS0FBSyxLQUFLLEVBQUUsSUFBSSxLQUFLLEtBQUssTUFBTSxJQUFJLENBQUMsS0FBSyxFQUFFO1lBQUUsT0FBTyxLQUFLLENBQUM7U0FBRSxDQUFDLFdBQVc7OztZQUMxRyxVQUFVO1FBQ2QsSUFBSSxJQUFJLENBQUMsTUFBTSxDQUFDLEtBQUssQ0FBQyxFQUFFO1lBQ3RCLFVBQVUsR0FBRyxLQUFLLENBQUMsT0FBTyxFQUFFLENBQUM7U0FDOUI7YUFBTTtZQUNMLFVBQVUsR0FBRyxLQUFLLENBQUM7U0FDcEI7UUFHRCxJQUFJLFVBQVUsQ0FBQyxNQUFNLElBQUksQ0FBQyxFQUFFO1lBQUUsT0FBTyxLQUFLLENBQUM7U0FBRTtRQUM3QyxJQUFJLENBQUMsTUFBTSxJQUFJLE1BQU0sS0FBSyxFQUFFLEVBQUU7WUFDNUIsSUFBSSxLQUFLLEtBQUssS0FBSyxFQUFFO2dCQUFFLE9BQU8sS0FBSyxDQUFDLElBQUksRUFBRSxDQUFDO2FBQUU7aUJBQ3hDO2dCQUFFLE9BQU8sS0FBSyxDQUFDLElBQUksRUFBRSxDQUFDLE9BQU8sRUFBRSxDQUFDO2FBQUU7U0FDeEM7UUFDRCxPQUFPLE9BQU8sQ0FBQyxVQUFVLEVBQUUsQ0FBQyxNQUFNLENBQUMsRUFBRSxDQUFDLEtBQUssQ0FBQyxDQUFDLENBQUM7SUFDaEQsQ0FBQzs7Z0JBbkJGLElBQUksU0FBQyxFQUFFLElBQUksRUFBRSxRQUFRLEVBQUU7O0lBb0J4QixpQkFBQztDQUFBLEFBcEJELElBb0JDO1NBbkJZLFVBQVUiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBMaXN0IH0gZnJvbSAnaW1tdXRhYmxlJztcclxuaW1wb3J0IHsgUGlwZSwgUGlwZVRyYW5zZm9ybSB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBvcmRlckJ5IH0gZnJvbSAnbG9kYXNoJztcclxuXHJcbkBQaXBlKHsgbmFtZTogJ3NvcnRCeScgfSlcclxuZXhwb3J0IGNsYXNzIFNvcnRCeVBpcGUgaW1wbGVtZW50cyBQaXBlVHJhbnNmb3JtIHtcclxuXHJcbiAgdHJhbnNmb3JtKHZhbHVlOiBMaXN0PGFueT4sIG9yZGVyID0gJycsIGNvbHVtbjogc3RyaW5nID0gJycpOiBMaXN0PGFueT4ge1xyXG4gICAgaWYgKHZhbHVlID09PSB1bmRlZmluZWQgfHwgIXZhbHVlIHx8IG9yZGVyID09PSAnJyB8fCBvcmRlciA9PT0gJ25vbmUnIHx8ICFvcmRlcikgeyByZXR1cm4gdmFsdWU7IH0gLy8gbm8gYXJyYXlcclxuICAgIGxldCB2YWx1ZUFycmF5O1xyXG4gICAgaWYgKExpc3QuaXNMaXN0KHZhbHVlKSkge1xyXG4gICAgICB2YWx1ZUFycmF5ID0gdmFsdWUudG9BcnJheSgpO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdmFsdWVBcnJheSA9IHZhbHVlO1xyXG4gICAgfVxyXG5cclxuXHJcbiAgICBpZiAodmFsdWVBcnJheS5sZW5ndGggPD0gMSkgeyByZXR1cm4gdmFsdWU7IH1cclxuICAgIGlmICghY29sdW1uIHx8IGNvbHVtbiA9PT0gJycpIHtcclxuICAgICAgaWYgKG9yZGVyID09PSAnYXNjJykgeyByZXR1cm4gdmFsdWUuc29ydCgpOyB9XHJcbiAgICAgIGVsc2UgeyByZXR1cm4gdmFsdWUuc29ydCgpLnJldmVyc2UoKTsgfVxyXG4gICAgfVxyXG4gICAgcmV0dXJuIG9yZGVyQnkodmFsdWVBcnJheSwgW2NvbHVtbl0sIFtvcmRlcl0pO1xyXG4gIH1cclxufVxyXG4iXX0=