/**
 * @fileoverview added by tsickle
 * Generated from: lib/directives/pipes/resource/resource.pipe.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Pipe } from '@angular/core';
export class ResourcePipe {
    /**
     * @param {?} value
     * @param {...?} key
     * @return {?}
     */
    transform(value, ...key) {
        if (value !== undefined && value !== null) {
            if (key.length === 1) {
                if (value[key[0]]) {
                    return value[key[0]].description;
                }
            }
            else {
                /** @type {?} */
                let result = '';
                key.forEach((/**
                 * @param {?} element
                 * @return {?}
                 */
                element => {
                    result += value[element].description + ' ';
                }));
                return result;
            }
        }
    }
}
ResourcePipe.decorators = [
    { type: Pipe, args: [{
                name: 'resource'
            },] }
];
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoicmVzb3VyY2UucGlwZS5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2R4Yy1jbGFpbXMtbGliLyIsInNvdXJjZXMiOlsibGliL2RpcmVjdGl2ZXMvcGlwZXMvcmVzb3VyY2UvcmVzb3VyY2UucGlwZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxJQUFJLEVBQWlCLE1BQU0sZUFBZSxDQUFDO0FBS3BELE1BQU0sT0FBTyxZQUFZOzs7Ozs7SUFDdkIsU0FBUyxDQUFDLEtBQStELEVBQ3ZFLEdBQUcsR0FBYTtRQUNoQixJQUFJLEtBQUssS0FBSyxTQUFTLElBQUksS0FBSyxLQUFLLElBQUksRUFBRTtZQUN6QyxJQUFJLEdBQUcsQ0FBQyxNQUFNLEtBQUssQ0FBQyxFQUFFO2dCQUNwQixJQUFHLEtBQUssQ0FBQyxHQUFHLENBQUMsQ0FBQyxDQUFDLENBQUMsRUFBQztvQkFDZixPQUFPLEtBQUssQ0FBQyxHQUFHLENBQUMsQ0FBQyxDQUFDLENBQUMsQ0FBQyxXQUFXLENBQUM7aUJBQ2xDO2FBQ0Y7aUJBQU07O29CQUNELE1BQU0sR0FBRyxFQUFFO2dCQUNmLEdBQUcsQ0FBQyxPQUFPOzs7O2dCQUFDLE9BQU8sQ0FBQyxFQUFFO29CQUNwQixNQUFNLElBQUksS0FBSyxDQUFDLE9BQU8sQ0FBQyxDQUFDLFdBQVcsR0FBRyxHQUFHLENBQUM7Z0JBQzdDLENBQUMsRUFBQyxDQUFDO2dCQUNILE9BQU8sTUFBTSxDQUFDO2FBQ2Y7U0FDRjtJQUNILENBQUM7OztZQW5CRixJQUFJLFNBQUM7Z0JBQ0osSUFBSSxFQUFFLFVBQVU7YUFDakIiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBQaXBlLCBQaXBlVHJhbnNmb3JtIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcblxyXG5AUGlwZSh7XHJcbiAgbmFtZTogJ3Jlc291cmNlJ1xyXG59KVxyXG5leHBvcnQgY2xhc3MgUmVzb3VyY2VQaXBlIGltcGxlbWVudHMgUGlwZVRyYW5zZm9ybSB7XHJcbiAgdHJhbnNmb3JtKHZhbHVlOiB7IFtrZXk6IHN0cmluZ106IHsgZGVzY3JpcHRpb246IHN0cmluZywgdHlwZTogc3RyaW5nIH0gfSxcclxuICAgIC4uLmtleTogc3RyaW5nW10pOiBhbnkge1xyXG4gICAgaWYgKHZhbHVlICE9PSB1bmRlZmluZWQgJiYgdmFsdWUgIT09IG51bGwpIHtcclxuICAgICAgaWYgKGtleS5sZW5ndGggPT09IDEpIHtcclxuICAgICAgICBpZih2YWx1ZVtrZXlbMF1dKXtcclxuICAgICAgICAgIHJldHVybiB2YWx1ZVtrZXlbMF1dLmRlc2NyaXB0aW9uO1xyXG4gICAgICAgIH1cclxuICAgICAgfSBlbHNlIHtcclxuICAgICAgICBsZXQgcmVzdWx0ID0gJyc7XHJcbiAgICAgICAga2V5LmZvckVhY2goZWxlbWVudCA9PiB7XHJcbiAgICAgICAgICByZXN1bHQgKz0gdmFsdWVbZWxlbWVudF0uZGVzY3JpcHRpb24gKyAnICc7XHJcbiAgICAgICAgfSk7XHJcbiAgICAgICAgcmV0dXJuIHJlc3VsdDtcclxuICAgICAgfVxyXG4gICAgfVxyXG4gIH1cclxufVxyXG4iXX0=