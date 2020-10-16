/**
 * @fileoverview added by tsickle
 * Generated from: lib/directives/pipes/search/search.pipe.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Pipe } from '@angular/core';
var SearchPipe = /** @class */ (function () {
    function SearchPipe() {
    }
    /**
     * @param {?} items
     * @param {?} searchelement
     * @param {?} term
     * @return {?}
     */
    SearchPipe.prototype.transform = /**
     * @param {?} items
     * @param {?} searchelement
     * @param {?} term
     * @return {?}
     */
    function (items, searchelement, term) {
        return items.filter((/**
         * @param {?} item
         * @return {?}
         */
        function (item) { return item[searchelement].toLowerCase().indexOf(term.toLowerCase()) !== -1; }));
    };
    SearchPipe.decorators = [
        { type: Pipe, args: [{
                    name: 'searchBy'
                },] }
    ];
    return SearchPipe;
}());
export { SearchPipe };
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoic2VhcmNoLnBpcGUuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9kaXJlY3RpdmVzL3BpcGVzL3NlYXJjaC9zZWFyY2gucGlwZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxJQUFJLEVBQWlCLE1BQU0sZUFBZSxDQUFDO0FBRXBEO0lBQUE7SUFPQSxDQUFDOzs7Ozs7O0lBSEMsOEJBQVM7Ozs7OztJQUFULFVBQVUsS0FBWSxFQUFFLGFBQXFCLEVBQUUsSUFBWTtRQUN6RCxPQUFPLEtBQUssQ0FBQyxNQUFNOzs7O1FBQUMsVUFBQSxJQUFJLElBQUksT0FBQSxJQUFJLENBQUMsYUFBYSxDQUFDLENBQUMsV0FBVyxFQUFFLENBQUMsT0FBTyxDQUFDLElBQUksQ0FBQyxXQUFXLEVBQUUsQ0FBQyxLQUFLLENBQUMsQ0FBQyxFQUFwRSxDQUFvRSxFQUFDLENBQUM7SUFDcEcsQ0FBQzs7Z0JBTkYsSUFBSSxTQUFDO29CQUNKLElBQUksRUFBRSxVQUFVO2lCQUNqQjs7SUFLRCxpQkFBQztDQUFBLEFBUEQsSUFPQztTQUpZLFVBQVUiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBQaXBlLCBQaXBlVHJhbnNmb3JtIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcblxyXG5AUGlwZSh7XHJcbiAgbmFtZTogJ3NlYXJjaEJ5J1xyXG59KVxyXG5leHBvcnQgY2xhc3MgU2VhcmNoUGlwZSBpbXBsZW1lbnRzIFBpcGVUcmFuc2Zvcm0ge1xyXG4gIHRyYW5zZm9ybShpdGVtczogYW55W10sIHNlYXJjaGVsZW1lbnQ6IHN0cmluZywgdGVybTogc3RyaW5nKTogYW55IHtcclxuICAgIHJldHVybiBpdGVtcy5maWx0ZXIoaXRlbSA9PiBpdGVtW3NlYXJjaGVsZW1lbnRdLnRvTG93ZXJDYXNlKCkuaW5kZXhPZih0ZXJtLnRvTG93ZXJDYXNlKCkpICE9PSAtMSk7XHJcbiAgfVxyXG59XHJcbiJdfQ==