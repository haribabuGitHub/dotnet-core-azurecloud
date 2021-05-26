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
/** @type {?} */
export const DefaultColumnSize = 3;
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZ3JpZC5tb2RlbC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2R4Yy1jbGFpbXMtbGliLyIsInNvdXJjZXMiOlsibGliL21vZGVscy9ncmlkL2dyaWQubW9kZWwudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFHQSxNQUFNLE9BQU8sV0FBVztDQUV2Qjs7QUFHRCxNQUFZLE9BQU87SUFDakIsS0FBSyxHQUFBO0lBQ0wsUUFBUSxHQUFBO0lBQ1IsSUFBSSxHQUFBO0lBQ0osSUFBSSxHQUFBO0lBQ0osTUFBTSxHQUFBO0VBQ1A7Ozs7Ozs7Ozs7QUFFRCxvQ0FJQzs7O0lBSEMsbUNBQXFCOztJQUNyQiw4QkFBVzs7SUFDWCw4QkFBVzs7Ozs7QUFHYixtQ0FHQzs7O0lBRkMsa0NBQXFCOztJQUNyQiwwQ0FBNEI7OztBQUc5QixNQUFZLFNBQVM7SUFDbkIsTUFBTSxHQUFBO0lBQ04sU0FBUyxHQUFBO0lBQ1QsS0FBSyxHQUFBO0VBQ047Ozs7Ozs7O0FBRUQsK0JBY0M7OztJQWJDLDBCQUFjOztJQUNkLDRCQUFnQjs7SUFDaEIsNEJBQWdCOztJQUNoQix5QkFBYTs7SUFDYix5QkFBYTs7SUFDYiwyQkFBZTs7SUFDZiw2QkFBaUI7O0lBQ2pCLHdCQUFZOztJQUNaLDBCQUFjOztJQUNkLG9DQUF3Qjs7SUFDeEIsbUNBQXVCOztJQUN2Qix1Q0FBMkI7O0lBQzNCLHNDQUEwQjs7O0FBRzVCLE1BQVksZ0JBQWdCO0lBQzFCLE1BQU0sVUFBVztJQUNqQixLQUFLLFlBQWE7RUFDbkI7OztBQUVELE1BQU0sT0FBTyxpQkFBaUIsR0FBRyxDQUFDIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgSHR0cFBhcmFtcyB9IGZyb20gJ0Bhbmd1bGFyL2NvbW1vbi9odHRwJztcclxuaW1wb3J0IHsgSVJlcXVlc3QgfSBmcm9tICcuLi9zdGFydHVwL2NvbmZpZ3VyYXRpb24ubW9kZWwnO1xyXG5cclxuZXhwb3J0IGNsYXNzIEVudmlyb25tZW50IHtcclxuXHJcbn1cclxuXHJcblxyXG5leHBvcnQgZW51bSBFUGFnaW5nIHtcclxuICBGSVJTVCxcclxuICBQUkVWSU9VUyxcclxuICBORVhULFxyXG4gIExBU1QsXHJcbiAgTU9WRVRPXHJcbn1cclxuXHJcbmV4cG9ydCBpbnRlcmZhY2UgSUV2ZW50UmVzcG9uc2Uge1xyXG4gIGV2ZW50dHlwZTogRXZlbnRUeXBlO1xyXG4gIGNlbGw/OiBhbnk7XHJcbiAgZGF0YT86IGFueTtcclxufVxyXG5cclxuZXhwb3J0IGludGVyZmFjZSBJRXZlbnRSZXF1ZXN0IHtcclxuICBldmVudHR5cGU6IEV2ZW50VHlwZTtcclxuICBncmlkQ29uZmlndXJhdGlvbjogSVJlcXVlc3Q7XHJcbn1cclxuXHJcbmV4cG9ydCBlbnVtIEV2ZW50VHlwZSB7XHJcbiAgUkVMT0FELFxyXG4gIFNFTEVDVElPTixcclxuICBDTElDS1xyXG59XHJcblxyXG5leHBvcnQgaW50ZXJmYWNlIElSZXNvdXJjZSB7XHJcbiAgdGl0bGU6IHN0cmluZztcclxuICByZWZyZXNoOiBzdHJpbmc7XHJcbiAgc2V0dGluZzogc3RyaW5nO1xyXG4gIHNhdmU6IHN0cmluZztcclxuICBlZGl0OiBzdHJpbmc7XHJcbiAgcmVsb2FkOiBzdHJpbmc7XHJcbiAgaGlkZXNob3c6IHN0cmluZztcclxuICBwZGY6IHN0cmluZztcclxuICBleGNlbDogc3RyaW5nO1xyXG4gIGNvbHVtbmVkaXRsYWJlbDogc3RyaW5nO1xyXG4gIGNvbHVtbmVkaXRzYXZlOiBzdHJpbmc7XHJcbiAgY29sdW1uZGlzcGxheWxhYmVsOiBzdHJpbmc7XHJcbiAgY29sdW1uZGlzcGxheXNhdmU6IHN0cmluZztcclxufVxyXG5cclxuZXhwb3J0IGVudW0gUm93U2VsZWN0aW9uVHlwZSB7XHJcbiAgU0lOR0xFID0gJ3NpbmdsZScsXHJcbiAgTVVMVEkgPSAnbXVsdGlwbGUnXHJcbn1cclxuXHJcbmV4cG9ydCBjb25zdCBEZWZhdWx0Q29sdW1uU2l6ZSA9IDM7XHJcbiJdfQ==