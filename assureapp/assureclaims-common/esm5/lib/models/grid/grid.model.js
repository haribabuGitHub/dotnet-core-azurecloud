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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZ3JpZC5tb2RlbC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2Fzc3VyZWNsYWltcy1jb21tb24vIiwic291cmNlcyI6WyJsaWIvbW9kZWxzL2dyaWQvZ3JpZC5tb2RlbC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUdBO0lBQUE7SUFFQSxDQUFDO0lBQUQsa0JBQUM7QUFBRCxDQUFDLEFBRkQsSUFFQzs7O0FBR0QsSUFBWSxPQUFPO0lBQ2pCLEtBQUssR0FBQTtJQUNMLFFBQVEsR0FBQTtJQUNSLElBQUksR0FBQTtJQUNKLElBQUksR0FBQTtJQUNKLE1BQU0sR0FBQTtFQUNQOzs7Ozs7Ozs7O0FBRUQsb0NBSUM7OztJQUhDLG1DQUFxQjs7SUFDckIsOEJBQVc7O0lBQ1gsOEJBQVc7Ozs7O0FBR2IsbUNBR0M7OztJQUZDLGtDQUFxQjs7SUFDckIsMENBQTRCOzs7QUFHOUIsSUFBWSxTQUFTO0lBQ25CLE1BQU0sR0FBQTtJQUNOLFNBQVMsR0FBQTtJQUNULEtBQUssR0FBQTtFQUNOOzs7Ozs7OztBQUVELCtCQWNDOzs7SUFiQywwQkFBYzs7SUFDZCw0QkFBZ0I7O0lBQ2hCLDRCQUFnQjs7SUFDaEIseUJBQWE7O0lBQ2IseUJBQWE7O0lBQ2IsMkJBQWU7O0lBQ2YsNkJBQWlCOztJQUNqQix3QkFBWTs7SUFDWiwwQkFBYzs7SUFDZCxvQ0FBd0I7O0lBQ3hCLG1DQUF1Qjs7SUFDdkIsdUNBQTJCOztJQUMzQixzQ0FBMEI7OztBQUc1QixJQUFZLGdCQUFnQjtJQUMxQixNQUFNLFVBQVc7SUFDakIsS0FBSyxZQUFhO0VBQ25CIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgSHR0cFBhcmFtcyB9IGZyb20gJ0Bhbmd1bGFyL2NvbW1vbi9odHRwJztcbmltcG9ydCB7IElSZXF1ZXN0IH0gZnJvbSAnLi4vc3RhcnR1cC9jb25maWd1cmF0aW9uLm1vZGVsJztcblxuZXhwb3J0IGNsYXNzIEVudmlyb25tZW50IHtcblxufVxuXG5cbmV4cG9ydCBlbnVtIEVQYWdpbmcge1xuICBGSVJTVCxcbiAgUFJFVklPVVMsXG4gIE5FWFQsXG4gIExBU1QsXG4gIE1PVkVUT1xufVxuXG5leHBvcnQgaW50ZXJmYWNlIElFdmVudFJlc3BvbnNlIHtcbiAgZXZlbnR0eXBlOiBFdmVudFR5cGU7XG4gIGNlbGw/OiBhbnk7XG4gIGRhdGE/OiBhbnk7XG59XG5cbmV4cG9ydCBpbnRlcmZhY2UgSUV2ZW50UmVxdWVzdCB7XG4gIGV2ZW50dHlwZTogRXZlbnRUeXBlO1xuICBncmlkQ29uZmlndXJhdGlvbjogSVJlcXVlc3Q7XG59XG5cbmV4cG9ydCBlbnVtIEV2ZW50VHlwZSB7XG4gIFJFTE9BRCxcbiAgU0VMRUNUSU9OLFxuICBDTElDS1xufVxuXG5leHBvcnQgaW50ZXJmYWNlIElSZXNvdXJjZSB7XG4gIHRpdGxlOiBzdHJpbmc7XG4gIHJlZnJlc2g6IHN0cmluZztcbiAgc2V0dGluZzogc3RyaW5nO1xuICBzYXZlOiBzdHJpbmc7XG4gIGVkaXQ6IHN0cmluZztcbiAgcmVsb2FkOiBzdHJpbmc7XG4gIGhpZGVzaG93OiBzdHJpbmc7XG4gIHBkZjogc3RyaW5nO1xuICBleGNlbDogc3RyaW5nO1xuICBjb2x1bW5lZGl0bGFiZWw6IHN0cmluZztcbiAgY29sdW1uZWRpdHNhdmU6IHN0cmluZztcbiAgY29sdW1uZGlzcGxheWxhYmVsOiBzdHJpbmc7XG4gIGNvbHVtbmRpc3BsYXlzYXZlOiBzdHJpbmc7XG59XG5cbmV4cG9ydCBlbnVtIFJvd1NlbGVjdGlvblR5cGUge1xuICBTSU5HTEUgPSAnc2luZ2xlJyxcbiAgTVVMVEkgPSAnbXVsdGlwbGUnXG59XG4iXX0=