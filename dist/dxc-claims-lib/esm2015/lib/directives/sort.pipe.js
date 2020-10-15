/**
 * @fileoverview added by tsickle
 * Generated from: lib/directives/sort.pipe.ts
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoic29ydC5waXBlLmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLWNsYWltcy1saWIvIiwic291cmNlcyI6WyJsaWIvZGlyZWN0aXZlcy9zb3J0LnBpcGUudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFDQSxPQUFPLEVBQUUsSUFBSSxFQUFpQixNQUFNLGVBQWUsQ0FBQztBQUNwRCxPQUFPLEVBQUUsT0FBTyxFQUFFLE1BQU0sUUFBUSxDQUFDO0FBR2pDLE1BQU0sT0FBTyxVQUFVOzs7Ozs7O0lBRXJCLFNBQVMsQ0FBQyxLQUFnQixFQUFFLEtBQUssR0FBRyxFQUFFLEVBQUUsU0FBaUIsRUFBRTtRQUN6RCxJQUFJLEtBQUssS0FBSyxTQUFTLElBQUksQ0FBQyxLQUFLLElBQUksS0FBSyxLQUFLLEVBQUUsSUFBSSxDQUFDLEtBQUssRUFBRTtZQUFFLE9BQU8sS0FBSyxDQUFDO1NBQUUsQ0FBQyxXQUFXOzs7Y0FDcEYsVUFBVSxHQUFHLEtBQUssQ0FBQyxPQUFPLEVBQUU7UUFDbEMsSUFBSSxVQUFVLENBQUMsTUFBTSxJQUFJLENBQUMsRUFBRTtZQUFFLE9BQU8sS0FBSyxDQUFDO1NBQUU7UUFDN0MsSUFBSSxDQUFDLE1BQU0sSUFBSSxNQUFNLEtBQUssRUFBRSxFQUFFO1lBQzVCLElBQUksS0FBSyxLQUFLLEtBQUssRUFBRTtnQkFBRSxPQUFPLEtBQUssQ0FBQyxJQUFJLEVBQUUsQ0FBQzthQUFFO2lCQUFNO2dCQUFFLE9BQU8sS0FBSyxDQUFDLElBQUksRUFBRSxDQUFDLE9BQU8sRUFBRSxDQUFDO2FBQUU7U0FDdEY7UUFDRCxPQUFPLE9BQU8sQ0FBQyxVQUFVLEVBQUUsQ0FBQyxNQUFNLENBQUMsRUFBRSxDQUFDLEtBQUssQ0FBQyxDQUFDLENBQUM7SUFDaEQsQ0FBQzs7O1lBWEYsSUFBSSxTQUFDLEVBQUUsSUFBSSxFQUFFLFFBQVEsRUFBRSIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IExpc3QgfSBmcm9tICdpbW11dGFibGUnO1xuaW1wb3J0IHsgUGlwZSwgUGlwZVRyYW5zZm9ybSB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xuaW1wb3J0IHsgb3JkZXJCeSB9IGZyb20gJ2xvZGFzaCc7XG5cbkBQaXBlKHsgbmFtZTogJ3NvcnRCeScgfSlcbmV4cG9ydCBjbGFzcyBTb3J0QnlQaXBlIGltcGxlbWVudHMgUGlwZVRyYW5zZm9ybSB7XG5cbiAgdHJhbnNmb3JtKHZhbHVlOiBMaXN0PGFueT4sIG9yZGVyID0gJycsIGNvbHVtbjogc3RyaW5nID0gJycpOiBMaXN0PGFueT4ge1xuICAgIGlmICh2YWx1ZSA9PT0gdW5kZWZpbmVkIHx8ICF2YWx1ZSB8fCBvcmRlciA9PT0gJycgfHwgIW9yZGVyKSB7IHJldHVybiB2YWx1ZTsgfSAvLyBubyBhcnJheVxuICAgIGNvbnN0IHZhbHVlQXJyYXkgPSB2YWx1ZS50b0FycmF5KCk7XG4gICAgaWYgKHZhbHVlQXJyYXkubGVuZ3RoIDw9IDEpIHsgcmV0dXJuIHZhbHVlOyB9XG4gICAgaWYgKCFjb2x1bW4gfHwgY29sdW1uID09PSAnJykge1xuICAgICAgaWYgKG9yZGVyID09PSAnYXNjJykgeyByZXR1cm4gdmFsdWUuc29ydCgpOyB9IGVsc2UgeyByZXR1cm4gdmFsdWUuc29ydCgpLnJldmVyc2UoKTsgfVxuICAgIH1cbiAgICByZXR1cm4gb3JkZXJCeSh2YWx1ZUFycmF5LCBbY29sdW1uXSwgW29yZGVyXSk7XG4gIH1cbn1cbiJdfQ==