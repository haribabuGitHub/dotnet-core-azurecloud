/**
 * @fileoverview added by tsickle
 * Generated from: lib/directives/pipes/resource/resource.pipe.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Pipe } from '@angular/core';
var ResourcePipe = /** @class */ (function () {
    function ResourcePipe() {
    }
    /**
     * @param {?} value
     * @param {?} key
     * @return {?}
     */
    ResourcePipe.prototype.transform = /**
     * @param {?} value
     * @param {?} key
     * @return {?}
     */
    function (value, key) {
        if (value !== undefined && value !== null) {
            return value[key].description;
        }
    };
    ResourcePipe.decorators = [
        { type: Pipe, args: [{
                    name: 'resource'
                },] }
    ];
    return ResourcePipe;
}());
export { ResourcePipe };
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoicmVzb3VyY2UucGlwZS5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2R4Yy1jbGFpbXMtbGliLyIsInNvdXJjZXMiOlsibGliL2RpcmVjdGl2ZXMvcGlwZXMvcmVzb3VyY2UvcmVzb3VyY2UucGlwZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxJQUFJLEVBQWlCLE1BQU0sZUFBZSxDQUFDO0FBRXBEO0lBQUE7SUFTQSxDQUFDOzs7Ozs7SUFMQyxnQ0FBUzs7Ozs7SUFBVCxVQUFVLEtBQStELEVBQUUsR0FBVztRQUNwRixJQUFJLEtBQUssS0FBSyxTQUFTLElBQUksS0FBSyxLQUFLLElBQUksRUFBRTtZQUN6QyxPQUFPLEtBQUssQ0FBQyxHQUFHLENBQUMsQ0FBQyxXQUFXLENBQUM7U0FDL0I7SUFDSCxDQUFDOztnQkFSRixJQUFJLFNBQUM7b0JBQ0osSUFBSSxFQUFFLFVBQVU7aUJBQ2pCOztJQU9ELG1CQUFDO0NBQUEsQUFURCxJQVNDO1NBTlksWUFBWSIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IFBpcGUsIFBpcGVUcmFuc2Zvcm0gfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuXHJcbkBQaXBlKHtcclxuICBuYW1lOiAncmVzb3VyY2UnXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBSZXNvdXJjZVBpcGUgaW1wbGVtZW50cyBQaXBlVHJhbnNmb3JtIHtcclxuICB0cmFuc2Zvcm0odmFsdWU6IHsgW2tleTogc3RyaW5nXTogeyBkZXNjcmlwdGlvbjogc3RyaW5nLCB0eXBlOiBzdHJpbmcgfSB9LCBrZXk6IHN0cmluZyk6IGFueSB7XHJcbiAgICBpZiAodmFsdWUgIT09IHVuZGVmaW5lZCAmJiB2YWx1ZSAhPT0gbnVsbCkge1xyXG4gICAgICByZXR1cm4gdmFsdWVba2V5XS5kZXNjcmlwdGlvbjtcclxuICAgIH1cclxuICB9XHJcbn1cclxuIl19