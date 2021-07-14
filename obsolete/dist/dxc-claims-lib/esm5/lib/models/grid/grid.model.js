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
/** @type {?} */
export var DefaultColumnSize = 3;
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZ3JpZC5tb2RlbC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2R4Yy1jbGFpbXMtbGliLyIsInNvdXJjZXMiOlsibGliL21vZGVscy9ncmlkL2dyaWQubW9kZWwudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFHQTtJQUFBO0lBRUEsQ0FBQztJQUFELGtCQUFDO0FBQUQsQ0FBQyxBQUZELElBRUM7OztBQUdELElBQVksT0FBTztJQUNqQixLQUFLLEdBQUE7SUFDTCxRQUFRLEdBQUE7SUFDUixJQUFJLEdBQUE7SUFDSixJQUFJLEdBQUE7SUFDSixNQUFNLEdBQUE7RUFDUDs7Ozs7Ozs7OztBQUVELG9DQUlDOzs7SUFIQyxtQ0FBcUI7O0lBQ3JCLDhCQUFXOztJQUNYLDhCQUFXOzs7OztBQUdiLG1DQUdDOzs7SUFGQyxrQ0FBcUI7O0lBQ3JCLDBDQUE0Qjs7O0FBRzlCLElBQVksU0FBUztJQUNuQixNQUFNLEdBQUE7SUFDTixTQUFTLEdBQUE7SUFDVCxLQUFLLEdBQUE7RUFDTjs7Ozs7Ozs7QUFFRCwrQkFjQzs7O0lBYkMsMEJBQWM7O0lBQ2QsNEJBQWdCOztJQUNoQiw0QkFBZ0I7O0lBQ2hCLHlCQUFhOztJQUNiLHlCQUFhOztJQUNiLDJCQUFlOztJQUNmLDZCQUFpQjs7SUFDakIsd0JBQVk7O0lBQ1osMEJBQWM7O0lBQ2Qsb0NBQXdCOztJQUN4QixtQ0FBdUI7O0lBQ3ZCLHVDQUEyQjs7SUFDM0Isc0NBQTBCOzs7QUFHNUIsSUFBWSxnQkFBZ0I7SUFDMUIsTUFBTSxVQUFXO0lBQ2pCLEtBQUssWUFBYTtFQUNuQjs7O0FBRUQsTUFBTSxLQUFPLGlCQUFpQixHQUFHLENBQUMiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBIdHRwUGFyYW1zIH0gZnJvbSAnQGFuZ3VsYXIvY29tbW9uL2h0dHAnO1xyXG5pbXBvcnQgeyBJUmVxdWVzdCB9IGZyb20gJy4uL3N0YXJ0dXAvY29uZmlndXJhdGlvbi5tb2RlbCc7XHJcblxyXG5leHBvcnQgY2xhc3MgRW52aXJvbm1lbnQge1xyXG5cclxufVxyXG5cclxuXHJcbmV4cG9ydCBlbnVtIEVQYWdpbmcge1xyXG4gIEZJUlNULFxyXG4gIFBSRVZJT1VTLFxyXG4gIE5FWFQsXHJcbiAgTEFTVCxcclxuICBNT1ZFVE9cclxufVxyXG5cclxuZXhwb3J0IGludGVyZmFjZSBJRXZlbnRSZXNwb25zZSB7XHJcbiAgZXZlbnR0eXBlOiBFdmVudFR5cGU7XHJcbiAgY2VsbD86IGFueTtcclxuICBkYXRhPzogYW55O1xyXG59XHJcblxyXG5leHBvcnQgaW50ZXJmYWNlIElFdmVudFJlcXVlc3Qge1xyXG4gIGV2ZW50dHlwZTogRXZlbnRUeXBlO1xyXG4gIGdyaWRDb25maWd1cmF0aW9uOiBJUmVxdWVzdDtcclxufVxyXG5cclxuZXhwb3J0IGVudW0gRXZlbnRUeXBlIHtcclxuICBSRUxPQUQsXHJcbiAgU0VMRUNUSU9OLFxyXG4gIENMSUNLXHJcbn1cclxuXHJcbmV4cG9ydCBpbnRlcmZhY2UgSVJlc291cmNlIHtcclxuICB0aXRsZTogc3RyaW5nO1xyXG4gIHJlZnJlc2g6IHN0cmluZztcclxuICBzZXR0aW5nOiBzdHJpbmc7XHJcbiAgc2F2ZTogc3RyaW5nO1xyXG4gIGVkaXQ6IHN0cmluZztcclxuICByZWxvYWQ6IHN0cmluZztcclxuICBoaWRlc2hvdzogc3RyaW5nO1xyXG4gIHBkZjogc3RyaW5nO1xyXG4gIGV4Y2VsOiBzdHJpbmc7XHJcbiAgY29sdW1uZWRpdGxhYmVsOiBzdHJpbmc7XHJcbiAgY29sdW1uZWRpdHNhdmU6IHN0cmluZztcclxuICBjb2x1bW5kaXNwbGF5bGFiZWw6IHN0cmluZztcclxuICBjb2x1bW5kaXNwbGF5c2F2ZTogc3RyaW5nO1xyXG59XHJcblxyXG5leHBvcnQgZW51bSBSb3dTZWxlY3Rpb25UeXBlIHtcclxuICBTSU5HTEUgPSAnc2luZ2xlJyxcclxuICBNVUxUSSA9ICdtdWx0aXBsZSdcclxufVxyXG5cclxuZXhwb3J0IGNvbnN0IERlZmF1bHRDb2x1bW5TaXplID0gMztcclxuIl19