/**
 * @fileoverview added by tsickle
 * Generated from: lib/directives/sort.pipe.ts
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoic29ydC5waXBlLmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLWNsYWltcy1saWIvIiwic291cmNlcyI6WyJsaWIvZGlyZWN0aXZlcy9zb3J0LnBpcGUudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFDQSxPQUFPLEVBQUUsSUFBSSxFQUFpQixNQUFNLGVBQWUsQ0FBQztBQUNwRCxPQUFPLEVBQUUsT0FBTyxFQUFFLE1BQU0sUUFBUSxDQUFDO0FBRWpDO0lBQUE7SUFZQSxDQUFDOzs7Ozs7O0lBVEMsOEJBQVM7Ozs7OztJQUFULFVBQVUsS0FBZ0IsRUFBRSxLQUFVLEVBQUUsTUFBbUI7UUFBL0Isc0JBQUEsRUFBQSxVQUFVO1FBQUUsdUJBQUEsRUFBQSxXQUFtQjtRQUN6RCxJQUFJLEtBQUssS0FBSyxTQUFTLElBQUksQ0FBQyxLQUFLLElBQUksS0FBSyxLQUFLLEVBQUUsSUFBSSxDQUFDLEtBQUssRUFBRTtZQUFFLE9BQU8sS0FBSyxDQUFDO1NBQUUsQ0FBQyxXQUFXOzs7WUFDcEYsVUFBVSxHQUFHLEtBQUssQ0FBQyxPQUFPLEVBQUU7UUFDbEMsSUFBSSxVQUFVLENBQUMsTUFBTSxJQUFJLENBQUMsRUFBRTtZQUFFLE9BQU8sS0FBSyxDQUFDO1NBQUU7UUFDN0MsSUFBSSxDQUFDLE1BQU0sSUFBSSxNQUFNLEtBQUssRUFBRSxFQUFFO1lBQzVCLElBQUksS0FBSyxLQUFLLEtBQUssRUFBRTtnQkFBRSxPQUFPLEtBQUssQ0FBQyxJQUFJLEVBQUUsQ0FBQzthQUFFO2lCQUFNO2dCQUFFLE9BQU8sS0FBSyxDQUFDLElBQUksRUFBRSxDQUFDLE9BQU8sRUFBRSxDQUFDO2FBQUU7U0FDdEY7UUFDRCxPQUFPLE9BQU8sQ0FBQyxVQUFVLEVBQUUsQ0FBQyxNQUFNLENBQUMsRUFBRSxDQUFDLEtBQUssQ0FBQyxDQUFDLENBQUM7SUFDaEQsQ0FBQzs7Z0JBWEYsSUFBSSxTQUFDLEVBQUUsSUFBSSxFQUFFLFFBQVEsRUFBRTs7SUFZeEIsaUJBQUM7Q0FBQSxBQVpELElBWUM7U0FYWSxVQUFVIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgTGlzdCB9IGZyb20gJ2ltbXV0YWJsZSc7XG5pbXBvcnQgeyBQaXBlLCBQaXBlVHJhbnNmb3JtIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XG5pbXBvcnQgeyBvcmRlckJ5IH0gZnJvbSAnbG9kYXNoJztcblxuQFBpcGUoeyBuYW1lOiAnc29ydEJ5JyB9KVxuZXhwb3J0IGNsYXNzIFNvcnRCeVBpcGUgaW1wbGVtZW50cyBQaXBlVHJhbnNmb3JtIHtcblxuICB0cmFuc2Zvcm0odmFsdWU6IExpc3Q8YW55Piwgb3JkZXIgPSAnJywgY29sdW1uOiBzdHJpbmcgPSAnJyk6IExpc3Q8YW55PiB7XG4gICAgaWYgKHZhbHVlID09PSB1bmRlZmluZWQgfHwgIXZhbHVlIHx8IG9yZGVyID09PSAnJyB8fCAhb3JkZXIpIHsgcmV0dXJuIHZhbHVlOyB9IC8vIG5vIGFycmF5XG4gICAgY29uc3QgdmFsdWVBcnJheSA9IHZhbHVlLnRvQXJyYXkoKTtcbiAgICBpZiAodmFsdWVBcnJheS5sZW5ndGggPD0gMSkgeyByZXR1cm4gdmFsdWU7IH1cbiAgICBpZiAoIWNvbHVtbiB8fCBjb2x1bW4gPT09ICcnKSB7XG4gICAgICBpZiAob3JkZXIgPT09ICdhc2MnKSB7IHJldHVybiB2YWx1ZS5zb3J0KCk7IH0gZWxzZSB7IHJldHVybiB2YWx1ZS5zb3J0KCkucmV2ZXJzZSgpOyB9XG4gICAgfVxuICAgIHJldHVybiBvcmRlckJ5KHZhbHVlQXJyYXksIFtjb2x1bW5dLCBbb3JkZXJdKTtcbiAgfVxufVxuIl19