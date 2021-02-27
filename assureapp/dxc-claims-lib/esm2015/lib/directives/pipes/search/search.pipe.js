/**
 * @fileoverview added by tsickle
 * Generated from: lib/directives/pipes/search/search.pipe.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { List } from 'immutable';
import { Pipe } from '@angular/core';
export class SearchPipe {
    /**
     * @param {?} items
     * @param {?} searchelement
     * @param {?} term
     * @param {?=} searchelementstring
     * @return {?}
     */
    transform(items, searchelement, term, searchelementstring) {
        /** @type {?} */
        let valueArray;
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
            item => (item[searchelement].toLowerCase().indexOf(term.toLowerCase()) !== -1) || (item[searchelementstring].toLowerCase().indexOf(term.toLowerCase()) !== -1)));
        }
        else {
            if (valueArray && valueArray.length > 0)
                return valueArray.filter((/**
                 * @param {?} item
                 * @return {?}
                 */
                item => (item[searchelement].toLowerCase().indexOf(term.toLowerCase()) !== -1)));
        }
    }
}
SearchPipe.decorators = [
    { type: Pipe, args: [{
                name: 'searchBy'
            },] }
];
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoic2VhcmNoLnBpcGUuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9kaXJlY3RpdmVzL3BpcGVzL3NlYXJjaC9zZWFyY2gucGlwZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxJQUFJLEVBQUUsTUFBTSxXQUFXLENBQUM7QUFDakMsT0FBTyxFQUFFLElBQUksRUFBaUIsTUFBTSxlQUFlLENBQUM7QUFLcEQsTUFBTSxPQUFPLFVBQVU7Ozs7Ozs7O0lBQ3JCLFNBQVMsQ0FBQyxLQUFnQixFQUFFLGFBQXFCLEVBQUUsSUFBWSxFQUFFLG1CQUE0Qjs7WUFDdkYsVUFBVTtRQUNkLElBQUksSUFBSSxDQUFDLE1BQU0sQ0FBQyxLQUFLLENBQUMsRUFBRTtZQUN0QixVQUFVLEdBQUcsS0FBSyxDQUFDLElBQUksRUFBRSxDQUFDO1NBQzNCO2FBQU07WUFDTCxVQUFVLEdBQUcsS0FBSyxDQUFDO1NBQ3BCO1FBRUQsSUFBSSxtQkFBbUIsSUFBSSxTQUFTLElBQUksbUJBQW1CLElBQUksRUFBRSxJQUFJLFVBQVUsSUFBSSxVQUFVLENBQUMsTUFBTSxHQUFHLENBQUMsRUFBRTtZQUN4RyxPQUFPLFVBQVUsQ0FBQyxNQUFNOzs7O1lBQUMsSUFBSSxDQUFDLEVBQUUsQ0FBQyxDQUFDLElBQUksQ0FBQyxhQUFhLENBQUMsQ0FBQyxXQUFXLEVBQUUsQ0FBQyxPQUFPLENBQUMsSUFBSSxDQUFDLFdBQVcsRUFBRSxDQUFDLEtBQUssQ0FBQyxDQUFDLENBQUMsSUFBSSxDQUFDLElBQUksQ0FBQyxtQkFBbUIsQ0FBQyxDQUFDLFdBQVcsRUFBRSxDQUFDLE9BQU8sQ0FBQyxJQUFJLENBQUMsV0FBVyxFQUFFLENBQUMsS0FBSyxDQUFDLENBQUMsQ0FBQyxFQUFDLENBQUM7U0FDMUw7YUFDSTtZQUNILElBQUksVUFBVSxJQUFJLFVBQVUsQ0FBQyxNQUFNLEdBQUcsQ0FBQztnQkFDckMsT0FBTyxVQUFVLENBQUMsTUFBTTs7OztnQkFBQyxJQUFJLENBQUMsRUFBRSxDQUFDLENBQUMsSUFBSSxDQUFDLGFBQWEsQ0FBQyxDQUFDLFdBQVcsRUFBRSxDQUFDLE9BQU8sQ0FBQyxJQUFJLENBQUMsV0FBVyxFQUFFLENBQUMsS0FBSyxDQUFDLENBQUMsQ0FBQyxFQUFDLENBQUM7U0FDNUc7SUFFSCxDQUFDOzs7WUFwQkYsSUFBSSxTQUFDO2dCQUNKLElBQUksRUFBRSxVQUFVO2FBQ2pCIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgTGlzdCB9IGZyb20gJ2ltbXV0YWJsZSc7XHJcbmltcG9ydCB7IFBpcGUsIFBpcGVUcmFuc2Zvcm0gfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuXHJcbkBQaXBlKHtcclxuICBuYW1lOiAnc2VhcmNoQnknXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBTZWFyY2hQaXBlIGltcGxlbWVudHMgUGlwZVRyYW5zZm9ybSB7XHJcbiAgdHJhbnNmb3JtKGl0ZW1zOiBMaXN0PGFueT4sIHNlYXJjaGVsZW1lbnQ6IHN0cmluZywgdGVybTogc3RyaW5nLCBzZWFyY2hlbGVtZW50c3RyaW5nPzogc3RyaW5nKTogYW55IHtcclxuICAgIGxldCB2YWx1ZUFycmF5O1xyXG4gICAgaWYgKExpc3QuaXNMaXN0KGl0ZW1zKSkge1xyXG4gICAgICB2YWx1ZUFycmF5ID0gaXRlbXMudG9KUygpO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdmFsdWVBcnJheSA9IGl0ZW1zO1xyXG4gICAgfVxyXG5cclxuICAgIGlmIChzZWFyY2hlbGVtZW50c3RyaW5nICE9IHVuZGVmaW5lZCAmJiBzZWFyY2hlbGVtZW50c3RyaW5nICE9ICcnICYmIHZhbHVlQXJyYXkgJiYgdmFsdWVBcnJheS5sZW5ndGggPiAwKSB7XHJcbiAgICAgIHJldHVybiB2YWx1ZUFycmF5LmZpbHRlcihpdGVtID0+IChpdGVtW3NlYXJjaGVsZW1lbnRdLnRvTG93ZXJDYXNlKCkuaW5kZXhPZih0ZXJtLnRvTG93ZXJDYXNlKCkpICE9PSAtMSkgfHwgKGl0ZW1bc2VhcmNoZWxlbWVudHN0cmluZ10udG9Mb3dlckNhc2UoKS5pbmRleE9mKHRlcm0udG9Mb3dlckNhc2UoKSkgIT09IC0xKSk7XHJcbiAgICB9XHJcbiAgICBlbHNlIHtcclxuICAgICAgaWYgKHZhbHVlQXJyYXkgJiYgdmFsdWVBcnJheS5sZW5ndGggPiAwKVxyXG4gICAgICAgIHJldHVybiB2YWx1ZUFycmF5LmZpbHRlcihpdGVtID0+IChpdGVtW3NlYXJjaGVsZW1lbnRdLnRvTG93ZXJDYXNlKCkuaW5kZXhPZih0ZXJtLnRvTG93ZXJDYXNlKCkpICE9PSAtMSkpO1xyXG4gICAgfVxyXG5cclxuICB9XHJcbn1cclxuIl19