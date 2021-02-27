/**
 * @fileoverview added by tsickle
 * Generated from: lib/directives/pipes/search/search.pipe.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { List } from 'immutable';
import { Pipe } from '@angular/core';
var SearchPipe = /** @class */ (function () {
    function SearchPipe() {
    }
    /**
     * @param {?} items
     * @param {?} searchelement
     * @param {?} term
     * @param {?=} searchelementstring
     * @return {?}
     */
    SearchPipe.prototype.transform = /**
     * @param {?} items
     * @param {?} searchelement
     * @param {?} term
     * @param {?=} searchelementstring
     * @return {?}
     */
    function (items, searchelement, term, searchelementstring) {
        /** @type {?} */
        var valueArray;
        if (List.isList(items)) {
            valueArray = items.toJS();
        }
        else {
            valueArray = items;
        }
        if (searchelementstring != undefined && searchelementstring != '' && valueArray && valueArray.length > 0) {
            return valueArray.filter((/**
             * @param {?} item
             * @return {?}
             */
            function (item) { return (item[searchelement].toLowerCase().indexOf(term.toLowerCase()) !== -1) || (item[searchelementstring].toLowerCase().indexOf(term.toLowerCase()) !== -1); }));
        }
        else {
            if (valueArray && valueArray.length > 0)
                return valueArray.filter((/**
                 * @param {?} item
                 * @return {?}
                 */
                function (item) { return (item[searchelement].toLowerCase().indexOf(term.toLowerCase()) !== -1); }));
        }
    };
    SearchPipe.decorators = [
        { type: Pipe, args: [{
                    name: 'searchBy'
                },] }
    ];
    return SearchPipe;
}());
export { SearchPipe };
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoic2VhcmNoLnBpcGUuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9kaXJlY3RpdmVzL3BpcGVzL3NlYXJjaC9zZWFyY2gucGlwZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxJQUFJLEVBQUUsTUFBTSxXQUFXLENBQUM7QUFDakMsT0FBTyxFQUFFLElBQUksRUFBaUIsTUFBTSxlQUFlLENBQUM7QUFFcEQ7SUFBQTtJQXFCQSxDQUFDOzs7Ozs7OztJQWpCQyw4QkFBUzs7Ozs7OztJQUFULFVBQVUsS0FBZ0IsRUFBRSxhQUFxQixFQUFFLElBQVksRUFBRSxtQkFBNEI7O1lBQ3ZGLFVBQVU7UUFDZCxJQUFJLElBQUksQ0FBQyxNQUFNLENBQUMsS0FBSyxDQUFDLEVBQUU7WUFDdEIsVUFBVSxHQUFHLEtBQUssQ0FBQyxJQUFJLEVBQUUsQ0FBQztTQUMzQjthQUFNO1lBQ0wsVUFBVSxHQUFHLEtBQUssQ0FBQztTQUNwQjtRQUVELElBQUksbUJBQW1CLElBQUksU0FBUyxJQUFJLG1CQUFtQixJQUFJLEVBQUUsSUFBSSxVQUFVLElBQUksVUFBVSxDQUFDLE1BQU0sR0FBRyxDQUFDLEVBQUU7WUFDeEcsT0FBTyxVQUFVLENBQUMsTUFBTTs7OztZQUFDLFVBQUEsSUFBSSxJQUFJLE9BQUEsQ0FBQyxJQUFJLENBQUMsYUFBYSxDQUFDLENBQUMsV0FBVyxFQUFFLENBQUMsT0FBTyxDQUFDLElBQUksQ0FBQyxXQUFXLEVBQUUsQ0FBQyxLQUFLLENBQUMsQ0FBQyxDQUFDLElBQUksQ0FBQyxJQUFJLENBQUMsbUJBQW1CLENBQUMsQ0FBQyxXQUFXLEVBQUUsQ0FBQyxPQUFPLENBQUMsSUFBSSxDQUFDLFdBQVcsRUFBRSxDQUFDLEtBQUssQ0FBQyxDQUFDLENBQUMsRUFBdEosQ0FBc0osRUFBQyxDQUFDO1NBQzFMO2FBQ0k7WUFDSCxJQUFJLFVBQVUsSUFBSSxVQUFVLENBQUMsTUFBTSxHQUFHLENBQUM7Z0JBQ3JDLE9BQU8sVUFBVSxDQUFDLE1BQU07Ozs7Z0JBQUMsVUFBQSxJQUFJLElBQUksT0FBQSxDQUFDLElBQUksQ0FBQyxhQUFhLENBQUMsQ0FBQyxXQUFXLEVBQUUsQ0FBQyxPQUFPLENBQUMsSUFBSSxDQUFDLFdBQVcsRUFBRSxDQUFDLEtBQUssQ0FBQyxDQUFDLENBQUMsRUFBdEUsQ0FBc0UsRUFBQyxDQUFDO1NBQzVHO0lBRUgsQ0FBQzs7Z0JBcEJGLElBQUksU0FBQztvQkFDSixJQUFJLEVBQUUsVUFBVTtpQkFDakI7O0lBbUJELGlCQUFDO0NBQUEsQUFyQkQsSUFxQkM7U0FsQlksVUFBVSIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IExpc3QgfSBmcm9tICdpbW11dGFibGUnO1xyXG5pbXBvcnQgeyBQaXBlLCBQaXBlVHJhbnNmb3JtIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcblxyXG5AUGlwZSh7XHJcbiAgbmFtZTogJ3NlYXJjaEJ5J1xyXG59KVxyXG5leHBvcnQgY2xhc3MgU2VhcmNoUGlwZSBpbXBsZW1lbnRzIFBpcGVUcmFuc2Zvcm0ge1xyXG4gIHRyYW5zZm9ybShpdGVtczogTGlzdDxhbnk+LCBzZWFyY2hlbGVtZW50OiBzdHJpbmcsIHRlcm06IHN0cmluZywgc2VhcmNoZWxlbWVudHN0cmluZz86IHN0cmluZyk6IGFueSB7XHJcbiAgICBsZXQgdmFsdWVBcnJheTtcclxuICAgIGlmIChMaXN0LmlzTGlzdChpdGVtcykpIHtcclxuICAgICAgdmFsdWVBcnJheSA9IGl0ZW1zLnRvSlMoKTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHZhbHVlQXJyYXkgPSBpdGVtcztcclxuICAgIH1cclxuXHJcbiAgICBpZiAoc2VhcmNoZWxlbWVudHN0cmluZyAhPSB1bmRlZmluZWQgJiYgc2VhcmNoZWxlbWVudHN0cmluZyAhPSAnJyAmJiB2YWx1ZUFycmF5ICYmIHZhbHVlQXJyYXkubGVuZ3RoID4gMCkge1xyXG4gICAgICByZXR1cm4gdmFsdWVBcnJheS5maWx0ZXIoaXRlbSA9PiAoaXRlbVtzZWFyY2hlbGVtZW50XS50b0xvd2VyQ2FzZSgpLmluZGV4T2YodGVybS50b0xvd2VyQ2FzZSgpKSAhPT0gLTEpIHx8IChpdGVtW3NlYXJjaGVsZW1lbnRzdHJpbmddLnRvTG93ZXJDYXNlKCkuaW5kZXhPZih0ZXJtLnRvTG93ZXJDYXNlKCkpICE9PSAtMSkpO1xyXG4gICAgfVxyXG4gICAgZWxzZSB7XHJcbiAgICAgIGlmICh2YWx1ZUFycmF5ICYmIHZhbHVlQXJyYXkubGVuZ3RoID4gMClcclxuICAgICAgICByZXR1cm4gdmFsdWVBcnJheS5maWx0ZXIoaXRlbSA9PiAoaXRlbVtzZWFyY2hlbGVtZW50XS50b0xvd2VyQ2FzZSgpLmluZGV4T2YodGVybS50b0xvd2VyQ2FzZSgpKSAhPT0gLTEpKTtcclxuICAgIH1cclxuXHJcbiAgfVxyXG59XHJcbiJdfQ==