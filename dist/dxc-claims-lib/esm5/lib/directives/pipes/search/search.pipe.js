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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoic2VhcmNoLnBpcGUuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9kaXJlY3RpdmVzL3BpcGVzL3NlYXJjaC9zZWFyY2gucGlwZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUNBLE9BQU8sRUFBRSxJQUFJLEVBQWlCLE1BQU0sZUFBZSxDQUFDO0FBRXBEO0lBQUE7SUFPQSxDQUFDOzs7Ozs7O0lBSEMsOEJBQVM7Ozs7OztJQUFULFVBQVUsS0FBZ0IsRUFBRSxhQUFxQixFQUFFLElBQVk7UUFDN0QsT0FBTyxLQUFLLENBQUMsTUFBTTs7OztRQUFDLFVBQUEsSUFBSSxJQUFJLE9BQUEsSUFBSSxDQUFDLGFBQWEsQ0FBQyxDQUFDLFdBQVcsRUFBRSxDQUFDLE9BQU8sQ0FBQyxJQUFJLENBQUMsV0FBVyxFQUFFLENBQUMsS0FBSyxDQUFDLENBQUMsRUFBcEUsQ0FBb0UsRUFBQyxDQUFDO0lBQ3BHLENBQUM7O2dCQU5GLElBQUksU0FBQztvQkFDSixJQUFJLEVBQUUsVUFBVTtpQkFDakI7O0lBS0QsaUJBQUM7Q0FBQSxBQVBELElBT0M7U0FKWSxVQUFVIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgTGlzdCB9IGZyb20gJ2ltbXV0YWJsZSc7XHJcbmltcG9ydCB7IFBpcGUsIFBpcGVUcmFuc2Zvcm0gfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuXHJcbkBQaXBlKHtcclxuICBuYW1lOiAnc2VhcmNoQnknXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBTZWFyY2hQaXBlIGltcGxlbWVudHMgUGlwZVRyYW5zZm9ybSB7XHJcbiAgdHJhbnNmb3JtKGl0ZW1zOiBMaXN0PGFueT4sIHNlYXJjaGVsZW1lbnQ6IHN0cmluZywgdGVybTogc3RyaW5nKTogYW55IHtcclxuICAgIHJldHVybiBpdGVtcy5maWx0ZXIoaXRlbSA9PiBpdGVtW3NlYXJjaGVsZW1lbnRdLnRvTG93ZXJDYXNlKCkuaW5kZXhPZih0ZXJtLnRvTG93ZXJDYXNlKCkpICE9PSAtMSk7XHJcbiAgfVxyXG59XHJcbiJdfQ==