/**
 * @fileoverview added by tsickle
 * Generated from: lib/models/grid/grid.model.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
var Environment = /** @class */ (function () {
    function Environment() {
    }
    return Environment;
}());
export { Environment };
/** @enum {number} */
var EPaging = {
    FIRST: 0,
    PREVIOUS: 1,
    NEXT: 2,
    LAST: 3,
    MOVETO: 4,
};
export { EPaging };
EPaging[EPaging.FIRST] = 'FIRST';
EPaging[EPaging.PREVIOUS] = 'PREVIOUS';
EPaging[EPaging.NEXT] = 'NEXT';
EPaging[EPaging.LAST] = 'LAST';
EPaging[EPaging.MOVETO] = 'MOVETO';
/**
 * @record
 */
export function IEventResponse() { }
if (false) {
    /** @type {?} */
    IEventResponse.prototype.eventtype;
    /** @type {?|undefined} */
    IEventResponse.prototype.cell;
    /** @type {?|undefined} */
    IEventResponse.prototype.data;
}
/**
 * @record
 */
export function IEventRequest() { }
if (false) {
    /** @type {?} */
    IEventRequest.prototype.eventtype;
    /** @type {?} */
    IEventRequest.prototype.gridConfiguration;
}
/** @enum {number} */
var EventType = {
    RELOAD: 0,
    SELECTION: 1,
    CLICK: 2,
};
export { EventType };
EventType[EventType.RELOAD] = 'RELOAD';
EventType[EventType.SELECTION] = 'SELECTION';
EventType[EventType.CLICK] = 'CLICK';
/**
 * @record
 */
export function IResource() { }
if (false) {
    /** @type {?} */
    IResource.prototype.title;
    /** @type {?} */
    IResource.prototype.refresh;
    /** @type {?} */
    IResource.prototype.setting;
    /** @type {?} */
    IResource.prototype.save;
    /** @type {?} */
    IResource.prototype.edit;
    /** @type {?} */
    IResource.prototype.reload;
    /** @type {?} */
    IResource.prototype.hideshow;
    /** @type {?} */
    IResource.prototype.pdf;
    /** @type {?} */
    IResource.prototype.excel;
    /** @type {?} */
    IResource.prototype.columneditlabel;
    /** @type {?} */
    IResource.prototype.columneditsave;
    /** @type {?} */
    IResource.prototype.columndisplaylabel;
    /** @type {?} */
    IResource.prototype.columndisplaysave;
}
/** @enum {string} */
var RowSelectionType = {
    SINGLE: "single",
    MULTI: "multiple",
};
export { RowSelectionType };
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZ3JpZC5tb2RlbC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2Fzc3VyZWNsYWltcy1jb21tb24vIiwic291cmNlcyI6WyJsaWIvbW9kZWxzL2dyaWQvZ3JpZC5tb2RlbC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUdBO0lBQUE7SUFFQSxDQUFDO0lBQUQsa0JBQUM7QUFBRCxDQUFDLEFBRkQsSUFFQzs7O0FBR0QsSUFBWSxPQUFPO0lBQ2pCLEtBQUssR0FBQTtJQUNMLFFBQVEsR0FBQTtJQUNSLElBQUksR0FBQTtJQUNKLElBQUksR0FBQTtJQUNKLE1BQU0sR0FBQTtFQUNQOzs7Ozs7Ozs7O0FBRUQsb0NBSUM7OztJQUhDLG1DQUFxQjs7SUFDckIsOEJBQVc7O0lBQ1gsOEJBQVc7Ozs7O0FBR2IsbUNBR0M7OztJQUZDLGtDQUFxQjs7SUFDckIsMENBQTRCOzs7QUFHOUIsSUFBWSxTQUFTO0lBQ25CLE1BQU0sR0FBQTtJQUNOLFNBQVMsR0FBQTtJQUNULEtBQUssR0FBQTtFQUNOOzs7Ozs7OztBQUVELCtCQWNDOzs7SUFiQywwQkFBYzs7SUFDZCw0QkFBZ0I7O0lBQ2hCLDRCQUFnQjs7SUFDaEIseUJBQWE7O0lBQ2IseUJBQWE7O0lBQ2IsMkJBQWU7O0lBQ2YsNkJBQWlCOztJQUNqQix3QkFBWTs7SUFDWiwwQkFBYzs7SUFDZCxvQ0FBd0I7O0lBQ3hCLG1DQUF1Qjs7SUFDdkIsdUNBQTJCOztJQUMzQixzQ0FBMEI7OztBQUc1QixJQUFZLGdCQUFnQjtJQUMxQixNQUFNLFVBQVc7SUFDakIsS0FBSyxZQUFhO0VBQ25CIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgSHR0cFBhcmFtcyB9IGZyb20gJ0Bhbmd1bGFyL2NvbW1vbi9odHRwJztcclxuaW1wb3J0IHsgSVJlcXVlc3QgfSBmcm9tICcuLi9zdGFydHVwL2NvbmZpZ3VyYXRpb24ubW9kZWwnO1xyXG5cclxuZXhwb3J0IGNsYXNzIEVudmlyb25tZW50IHtcclxuXHJcbn1cclxuXHJcblxyXG5leHBvcnQgZW51bSBFUGFnaW5nIHtcclxuICBGSVJTVCxcclxuICBQUkVWSU9VUyxcclxuICBORVhULFxyXG4gIExBU1QsXHJcbiAgTU9WRVRPXHJcbn1cclxuXHJcbmV4cG9ydCBpbnRlcmZhY2UgSUV2ZW50UmVzcG9uc2Uge1xyXG4gIGV2ZW50dHlwZTogRXZlbnRUeXBlO1xyXG4gIGNlbGw/OiBhbnk7XHJcbiAgZGF0YT86IGFueTtcclxufVxyXG5cclxuZXhwb3J0IGludGVyZmFjZSBJRXZlbnRSZXF1ZXN0IHtcclxuICBldmVudHR5cGU6IEV2ZW50VHlwZTtcclxuICBncmlkQ29uZmlndXJhdGlvbjogSVJlcXVlc3Q7XHJcbn1cclxuXHJcbmV4cG9ydCBlbnVtIEV2ZW50VHlwZSB7XHJcbiAgUkVMT0FELFxyXG4gIFNFTEVDVElPTixcclxuICBDTElDS1xyXG59XHJcblxyXG5leHBvcnQgaW50ZXJmYWNlIElSZXNvdXJjZSB7XHJcbiAgdGl0bGU6IHN0cmluZztcclxuICByZWZyZXNoOiBzdHJpbmc7XHJcbiAgc2V0dGluZzogc3RyaW5nO1xyXG4gIHNhdmU6IHN0cmluZztcclxuICBlZGl0OiBzdHJpbmc7XHJcbiAgcmVsb2FkOiBzdHJpbmc7XHJcbiAgaGlkZXNob3c6IHN0cmluZztcclxuICBwZGY6IHN0cmluZztcclxuICBleGNlbDogc3RyaW5nO1xyXG4gIGNvbHVtbmVkaXRsYWJlbDogc3RyaW5nO1xyXG4gIGNvbHVtbmVkaXRzYXZlOiBzdHJpbmc7XHJcbiAgY29sdW1uZGlzcGxheWxhYmVsOiBzdHJpbmc7XHJcbiAgY29sdW1uZGlzcGxheXNhdmU6IHN0cmluZztcclxufVxyXG5cclxuZXhwb3J0IGVudW0gUm93U2VsZWN0aW9uVHlwZSB7XHJcbiAgU0lOR0xFID0gJ3NpbmdsZScsXHJcbiAgTVVMVEkgPSAnbXVsdGlwbGUnXHJcbn1cclxuIl19