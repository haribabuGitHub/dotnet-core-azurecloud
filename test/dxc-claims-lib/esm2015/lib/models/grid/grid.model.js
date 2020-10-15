/**
 * @fileoverview added by tsickle
 * Generated from: lib/models/grid/grid.model.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
export class Environment {
}
/** @enum {number} */
const EPaging = {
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
const EventType = {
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
const RowSelectionType = {
    SINGLE: "single",
    MULTI: "multiple",
};
export { RowSelectionType };
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZ3JpZC5tb2RlbC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2R4Yy1jbGFpbXMtbGliLyIsInNvdXJjZXMiOlsibGliL21vZGVscy9ncmlkL2dyaWQubW9kZWwudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFHQSxNQUFNLE9BQU8sV0FBVztDQUV2Qjs7QUFHRCxNQUFZLE9BQU87SUFDakIsS0FBSyxHQUFBO0lBQ0wsUUFBUSxHQUFBO0lBQ1IsSUFBSSxHQUFBO0lBQ0osSUFBSSxHQUFBO0lBQ0osTUFBTSxHQUFBO0VBQ1A7Ozs7Ozs7Ozs7QUFFRCxvQ0FJQzs7O0lBSEMsbUNBQXFCOztJQUNyQiw4QkFBVzs7SUFDWCw4QkFBVzs7Ozs7QUFHYixtQ0FHQzs7O0lBRkMsa0NBQXFCOztJQUNyQiwwQ0FBNEI7OztBQUc5QixNQUFZLFNBQVM7SUFDbkIsTUFBTSxHQUFBO0lBQ04sU0FBUyxHQUFBO0lBQ1QsS0FBSyxHQUFBO0VBQ047Ozs7Ozs7O0FBRUQsK0JBY0M7OztJQWJDLDBCQUFjOztJQUNkLDRCQUFnQjs7SUFDaEIsNEJBQWdCOztJQUNoQix5QkFBYTs7SUFDYix5QkFBYTs7SUFDYiwyQkFBZTs7SUFDZiw2QkFBaUI7O0lBQ2pCLHdCQUFZOztJQUNaLDBCQUFjOztJQUNkLG9DQUF3Qjs7SUFDeEIsbUNBQXVCOztJQUN2Qix1Q0FBMkI7O0lBQzNCLHNDQUEwQjs7O0FBRzVCLE1BQVksZ0JBQWdCO0lBQzFCLE1BQU0sVUFBVztJQUNqQixLQUFLLFlBQWE7RUFDbkIiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBIdHRwUGFyYW1zIH0gZnJvbSAnQGFuZ3VsYXIvY29tbW9uL2h0dHAnO1xyXG5pbXBvcnQgeyBJUmVxdWVzdCB9IGZyb20gJy4uL3N0YXJ0dXAvY29uZmlndXJhdGlvbi5tb2RlbCc7XHJcblxyXG5leHBvcnQgY2xhc3MgRW52aXJvbm1lbnQge1xyXG5cclxufVxyXG5cclxuXHJcbmV4cG9ydCBlbnVtIEVQYWdpbmcge1xyXG4gIEZJUlNULFxyXG4gIFBSRVZJT1VTLFxyXG4gIE5FWFQsXHJcbiAgTEFTVCxcclxuICBNT1ZFVE9cclxufVxyXG5cclxuZXhwb3J0IGludGVyZmFjZSBJRXZlbnRSZXNwb25zZSB7XHJcbiAgZXZlbnR0eXBlOiBFdmVudFR5cGU7XHJcbiAgY2VsbD86IGFueTtcclxuICBkYXRhPzogYW55O1xyXG59XHJcblxyXG5leHBvcnQgaW50ZXJmYWNlIElFdmVudFJlcXVlc3Qge1xyXG4gIGV2ZW50dHlwZTogRXZlbnRUeXBlO1xyXG4gIGdyaWRDb25maWd1cmF0aW9uOiBJUmVxdWVzdDtcclxufVxyXG5cclxuZXhwb3J0IGVudW0gRXZlbnRUeXBlIHtcclxuICBSRUxPQUQsXHJcbiAgU0VMRUNUSU9OLFxyXG4gIENMSUNLXHJcbn1cclxuXHJcbmV4cG9ydCBpbnRlcmZhY2UgSVJlc291cmNlIHtcclxuICB0aXRsZTogc3RyaW5nO1xyXG4gIHJlZnJlc2g6IHN0cmluZztcclxuICBzZXR0aW5nOiBzdHJpbmc7XHJcbiAgc2F2ZTogc3RyaW5nO1xyXG4gIGVkaXQ6IHN0cmluZztcclxuICByZWxvYWQ6IHN0cmluZztcclxuICBoaWRlc2hvdzogc3RyaW5nO1xyXG4gIHBkZjogc3RyaW5nO1xyXG4gIGV4Y2VsOiBzdHJpbmc7XHJcbiAgY29sdW1uZWRpdGxhYmVsOiBzdHJpbmc7XHJcbiAgY29sdW1uZWRpdHNhdmU6IHN0cmluZztcclxuICBjb2x1bW5kaXNwbGF5bGFiZWw6IHN0cmluZztcclxuICBjb2x1bW5kaXNwbGF5c2F2ZTogc3RyaW5nO1xyXG59XHJcblxyXG5leHBvcnQgZW51bSBSb3dTZWxlY3Rpb25UeXBlIHtcclxuICBTSU5HTEUgPSAnc2luZ2xlJyxcclxuICBNVUxUSSA9ICdtdWx0aXBsZSdcclxufVxyXG4iXX0=