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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZ3JpZC5tb2RlbC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2Fzc3VyZWNsYWltcy1jb21tb24vIiwic291cmNlcyI6WyJsaWIvbW9kZWxzL2dyaWQvZ3JpZC5tb2RlbC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUdBLE1BQU0sT0FBTyxXQUFXO0NBRXZCOztBQUdELE1BQVksT0FBTztJQUNqQixLQUFLLEdBQUE7SUFDTCxRQUFRLEdBQUE7SUFDUixJQUFJLEdBQUE7SUFDSixJQUFJLEdBQUE7SUFDSixNQUFNLEdBQUE7RUFDUDs7Ozs7Ozs7OztBQUVELG9DQUlDOzs7SUFIQyxtQ0FBcUI7O0lBQ3JCLDhCQUFXOztJQUNYLDhCQUFXOzs7OztBQUdiLG1DQUdDOzs7SUFGQyxrQ0FBcUI7O0lBQ3JCLDBDQUE0Qjs7O0FBRzlCLE1BQVksU0FBUztJQUNuQixNQUFNLEdBQUE7SUFDTixTQUFTLEdBQUE7SUFDVCxLQUFLLEdBQUE7RUFDTjs7Ozs7Ozs7QUFFRCwrQkFjQzs7O0lBYkMsMEJBQWM7O0lBQ2QsNEJBQWdCOztJQUNoQiw0QkFBZ0I7O0lBQ2hCLHlCQUFhOztJQUNiLHlCQUFhOztJQUNiLDJCQUFlOztJQUNmLDZCQUFpQjs7SUFDakIsd0JBQVk7O0lBQ1osMEJBQWM7O0lBQ2Qsb0NBQXdCOztJQUN4QixtQ0FBdUI7O0lBQ3ZCLHVDQUEyQjs7SUFDM0Isc0NBQTBCOzs7QUFHNUIsTUFBWSxnQkFBZ0I7SUFDMUIsTUFBTSxVQUFXO0lBQ2pCLEtBQUssWUFBYTtFQUNuQiIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IEh0dHBQYXJhbXMgfSBmcm9tICdAYW5ndWxhci9jb21tb24vaHR0cCc7XG5pbXBvcnQgeyBJUmVxdWVzdCB9IGZyb20gJy4uL3N0YXJ0dXAvY29uZmlndXJhdGlvbi5tb2RlbCc7XG5cbmV4cG9ydCBjbGFzcyBFbnZpcm9ubWVudCB7XG5cbn1cblxuXG5leHBvcnQgZW51bSBFUGFnaW5nIHtcbiAgRklSU1QsXG4gIFBSRVZJT1VTLFxuICBORVhULFxuICBMQVNULFxuICBNT1ZFVE9cbn1cblxuZXhwb3J0IGludGVyZmFjZSBJRXZlbnRSZXNwb25zZSB7XG4gIGV2ZW50dHlwZTogRXZlbnRUeXBlO1xuICBjZWxsPzogYW55O1xuICBkYXRhPzogYW55O1xufVxuXG5leHBvcnQgaW50ZXJmYWNlIElFdmVudFJlcXVlc3Qge1xuICBldmVudHR5cGU6IEV2ZW50VHlwZTtcbiAgZ3JpZENvbmZpZ3VyYXRpb246IElSZXF1ZXN0O1xufVxuXG5leHBvcnQgZW51bSBFdmVudFR5cGUge1xuICBSRUxPQUQsXG4gIFNFTEVDVElPTixcbiAgQ0xJQ0tcbn1cblxuZXhwb3J0IGludGVyZmFjZSBJUmVzb3VyY2Uge1xuICB0aXRsZTogc3RyaW5nO1xuICByZWZyZXNoOiBzdHJpbmc7XG4gIHNldHRpbmc6IHN0cmluZztcbiAgc2F2ZTogc3RyaW5nO1xuICBlZGl0OiBzdHJpbmc7XG4gIHJlbG9hZDogc3RyaW5nO1xuICBoaWRlc2hvdzogc3RyaW5nO1xuICBwZGY6IHN0cmluZztcbiAgZXhjZWw6IHN0cmluZztcbiAgY29sdW1uZWRpdGxhYmVsOiBzdHJpbmc7XG4gIGNvbHVtbmVkaXRzYXZlOiBzdHJpbmc7XG4gIGNvbHVtbmRpc3BsYXlsYWJlbDogc3RyaW5nO1xuICBjb2x1bW5kaXNwbGF5c2F2ZTogc3RyaW5nO1xufVxuXG5leHBvcnQgZW51bSBSb3dTZWxlY3Rpb25UeXBlIHtcbiAgU0lOR0xFID0gJ3NpbmdsZScsXG4gIE1VTFRJID0gJ211bHRpcGxlJ1xufVxuIl19