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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZ3JpZC5tb2RlbC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2R4Yy1jbGFpbXMtbGliLyIsInNvdXJjZXMiOlsibGliL21vZGVscy9ncmlkL2dyaWQubW9kZWwudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFHQTtJQUFBO0lBRUEsQ0FBQztJQUFELGtCQUFDO0FBQUQsQ0FBQyxBQUZELElBRUM7OztBQUdELElBQVksT0FBTztJQUNqQixLQUFLLEdBQUE7SUFDTCxRQUFRLEdBQUE7SUFDUixJQUFJLEdBQUE7SUFDSixJQUFJLEdBQUE7SUFDSixNQUFNLEdBQUE7RUFDUDs7Ozs7Ozs7OztBQUVELG9DQUlDOzs7SUFIQyxtQ0FBcUI7O0lBQ3JCLDhCQUFXOztJQUNYLDhCQUFXOzs7OztBQUdiLG1DQUdDOzs7SUFGQyxrQ0FBcUI7O0lBQ3JCLDBDQUE0Qjs7O0FBRzlCLElBQVksU0FBUztJQUNuQixNQUFNLEdBQUE7SUFDTixTQUFTLEdBQUE7SUFDVCxLQUFLLEdBQUE7RUFDTjs7Ozs7Ozs7QUFFRCwrQkFjQzs7O0lBYkMsMEJBQWM7O0lBQ2QsNEJBQWdCOztJQUNoQiw0QkFBZ0I7O0lBQ2hCLHlCQUFhOztJQUNiLHlCQUFhOztJQUNiLDJCQUFlOztJQUNmLDZCQUFpQjs7SUFDakIsd0JBQVk7O0lBQ1osMEJBQWM7O0lBQ2Qsb0NBQXdCOztJQUN4QixtQ0FBdUI7O0lBQ3ZCLHVDQUEyQjs7SUFDM0Isc0NBQTBCOzs7QUFHNUIsSUFBWSxnQkFBZ0I7SUFDMUIsTUFBTSxVQUFXO0lBQ2pCLEtBQUssWUFBYTtFQUNuQiIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IEh0dHBQYXJhbXMgfSBmcm9tICdAYW5ndWxhci9jb21tb24vaHR0cCc7XHJcbmltcG9ydCB7IElSZXF1ZXN0IH0gZnJvbSAnLi4vc3RhcnR1cC9jb25maWd1cmF0aW9uLm1vZGVsJztcclxuXHJcbmV4cG9ydCBjbGFzcyBFbnZpcm9ubWVudCB7XHJcblxyXG59XHJcblxyXG5cclxuZXhwb3J0IGVudW0gRVBhZ2luZyB7XHJcbiAgRklSU1QsXHJcbiAgUFJFVklPVVMsXHJcbiAgTkVYVCxcclxuICBMQVNULFxyXG4gIE1PVkVUT1xyXG59XHJcblxyXG5leHBvcnQgaW50ZXJmYWNlIElFdmVudFJlc3BvbnNlIHtcclxuICBldmVudHR5cGU6IEV2ZW50VHlwZTtcclxuICBjZWxsPzogYW55O1xyXG4gIGRhdGE/OiBhbnk7XHJcbn1cclxuXHJcbmV4cG9ydCBpbnRlcmZhY2UgSUV2ZW50UmVxdWVzdCB7XHJcbiAgZXZlbnR0eXBlOiBFdmVudFR5cGU7XHJcbiAgZ3JpZENvbmZpZ3VyYXRpb246IElSZXF1ZXN0O1xyXG59XHJcblxyXG5leHBvcnQgZW51bSBFdmVudFR5cGUge1xyXG4gIFJFTE9BRCxcclxuICBTRUxFQ1RJT04sXHJcbiAgQ0xJQ0tcclxufVxyXG5cclxuZXhwb3J0IGludGVyZmFjZSBJUmVzb3VyY2Uge1xyXG4gIHRpdGxlOiBzdHJpbmc7XHJcbiAgcmVmcmVzaDogc3RyaW5nO1xyXG4gIHNldHRpbmc6IHN0cmluZztcclxuICBzYXZlOiBzdHJpbmc7XHJcbiAgZWRpdDogc3RyaW5nO1xyXG4gIHJlbG9hZDogc3RyaW5nO1xyXG4gIGhpZGVzaG93OiBzdHJpbmc7XHJcbiAgcGRmOiBzdHJpbmc7XHJcbiAgZXhjZWw6IHN0cmluZztcclxuICBjb2x1bW5lZGl0bGFiZWw6IHN0cmluZztcclxuICBjb2x1bW5lZGl0c2F2ZTogc3RyaW5nO1xyXG4gIGNvbHVtbmRpc3BsYXlsYWJlbDogc3RyaW5nO1xyXG4gIGNvbHVtbmRpc3BsYXlzYXZlOiBzdHJpbmc7XHJcbn1cclxuXHJcbmV4cG9ydCBlbnVtIFJvd1NlbGVjdGlvblR5cGUge1xyXG4gIFNJTkdMRSA9ICdzaW5nbGUnLFxyXG4gIE1VTFRJID0gJ211bHRpcGxlJ1xyXG59XHJcbiJdfQ==