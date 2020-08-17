/**
 * @fileoverview added by tsickle
 * Generated from: lib/models/startup/configuration.model.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
/**
 * @record
 */
export function IConfig() { }
if (false) {
    /** @type {?} */
    IConfig.prototype.SERVER;
    /** @type {?} */
    IConfig.prototype.TIMEOUT;
    /** @type {?} */
    IConfig.prototype.AUTHENTICATIONKEY;
    /** @type {?} */
    IConfig.prototype.HELPLINK;
    /** @type {?} */
    IConfig.prototype.REQUIRED;
    /** @type {?} */
    IConfig.prototype.ButtonIcon;
}
/** @enum {number} */
const RequiredFormat = {
    UNDERLINE: 0,
    STAR: 1,
    BORDER: 2,
};
export { RequiredFormat };
RequiredFormat[RequiredFormat.UNDERLINE] = 'UNDERLINE';
RequiredFormat[RequiredFormat.STAR] = 'STAR';
RequiredFormat[RequiredFormat.BORDER] = 'BORDER';
/**
 * @record
 */
export function IFormat() { }
if (false) {
    /** @type {?} */
    IFormat.prototype.addressConfig;
    /** @type {?} */
    IFormat.prototype.commonValidations;
    /** @type {?} */
    IFormat.prototype.regionalFormats;
    /** @type {?} */
    IFormat.prototype.settings;
}
/**
 * @record
 */
function IAddressAutocomplete() { }
if (false) {
    /** @type {?} */
    IAddressAutocomplete.prototype.apiTypeVendor;
    /** @type {?} */
    IAddressAutocomplete.prototype.minLength;
    /** @type {?} */
    IAddressAutocomplete.prototype.useAutoComplete;
}
/**
 * @record
 */
function ISetting() { }
if (false) {
    /** @type {?} */
    ISetting.prototype.allowNoteClaimantLevel;
    /** @type {?} */
    ISetting.prototype.allowSaveState;
    /** @type {?} */
    ISetting.prototype.attachment;
    /** @type {?} */
    ISetting.prototype.baseCurrency;
    /** @type {?} */
    ISetting.prototype.buildVersion;
    /** @type {?} */
    ISetting.prototype.globalsetting;
    /** @type {?} */
    ISetting.prototype.gridType;
    /** @type {?} */
    ISetting.prototype.gstnLength;
    /** @type {?} */
    ISetting.prototype.isAllowNotification;
    /** @type {?} */
    ISetting.prototype.memoHeight;
    /** @type {?} */
    ISetting.prototype.notificationDuration;
    /** @type {?} */
    ISetting.prototype.notificationPopupDuration;
    /** @type {?} */
    ISetting.prototype.toasterDisplayTime;
    /** @type {?} */
    ISetting.prototype.typeaheadEntity;
    /** @type {?} */
    ISetting.prototype.typeaheadOthers;
    /** @type {?} */
    ISetting.prototype.userlocal;
    /** @type {?} */
    ISetting.prototype.utilitySetting;
    /** @type {?} */
    ISetting.prototype.windowPopupCount;
}
/**
 * @record
 */
function GlobalSetting() { }
if (false) {
    /** @type {?} */
    GlobalSetting.prototype.isEntityRoleOn;
}
/**
 * @record
 */
function ILocaleI() { }
if (false) {
    /** @type {?} */
    ILocaleI.prototype.culture;
    /** @type {?} */
    ILocaleI.prototype.dateFormat;
    /** @type {?} */
    ILocaleI.prototype.languageId;
    /** @type {?} */
    ILocaleI.prototype.languageName;
    /** @type {?} */
    ILocaleI.prototype.timeFormat;
}
/**
 * @record
 */
function IUtility() { }
if (false) {
    /** @type {?} */
    IUtility.prototype.isNoRequiredField;
}
/** @enum {number} */
const EAction = {
    ADD: 0,
    ONLOAD: 1,
    ONREADY: 2,
    REMOVE: 3,
    SELECT: 4,
    CHANGE: 5,
    DELETE: 6,
    BLUR: 7,
    FOCUS: 8,
    PANELOPEN: 9,
    AUTOCOMPLETEINIT: 10,
};
export { EAction };
EAction[EAction.ADD] = 'ADD';
EAction[EAction.ONLOAD] = 'ONLOAD';
EAction[EAction.ONREADY] = 'ONREADY';
EAction[EAction.REMOVE] = 'REMOVE';
EAction[EAction.SELECT] = 'SELECT';
EAction[EAction.CHANGE] = 'CHANGE';
EAction[EAction.DELETE] = 'DELETE';
EAction[EAction.BLUR] = 'BLUR';
EAction[EAction.FOCUS] = 'FOCUS';
EAction[EAction.PANELOPEN] = 'PANELOPEN';
EAction[EAction.AUTOCOMPLETEINIT] = 'AUTOCOMPLETEINIT';
/**
 * @record
 */
export function IRequest() { }
if (false) {
    /** @type {?} */
    IRequest.prototype.url;
    /** @type {?} */
    IRequest.prototype.methodtype;
    /** @type {?|undefined} */
    IRequest.prototype.params;
    /** @type {?|undefined} */
    IRequest.prototype.body;
    /** @type {?|undefined} */
    IRequest.prototype.serverSideFilter;
}
/**
 * @record
 */
export function IResponse() { }
if (false) {
    /** @type {?} */
    IResponse.prototype._embedded;
    /** @type {?} */
    IResponse.prototype.count;
    /** @type {?} */
    IResponse.prototype.currentPageNumber;
    /** @type {?} */
    IResponse.prototype.start;
    /** @type {?} */
    IResponse.prototype.total;
    /** @type {?} */
    IResponse.prototype._links;
}
/**
 * @record
 */
export function IAdditionalParams() { }
if (false) {
    /** @type {?} */
    IAdditionalParams.prototype.gridId;
    /** @type {?} */
    IAdditionalParams.prototype.totalCount;
    /** @type {?} */
    IAdditionalParams.prototype.pageSize;
}
/** @enum {number} */
const EMethod = {
    GET: 0,
    POST: 1,
    PATCH: 2,
    PUT: 3,
    DELETE: 4,
};
export { EMethod };
EMethod[EMethod.GET] = 'GET';
EMethod[EMethod.POST] = 'POST';
EMethod[EMethod.PATCH] = 'PATCH';
EMethod[EMethod.PUT] = 'PUT';
EMethod[EMethod.DELETE] = 'DELETE';
/**
 * @record
 */
export function OrghEntity() { }
if (false) {
    /** @type {?} */
    OrghEntity.prototype.shortCode;
    /** @type {?} */
    OrghEntity.prototype.label;
    /** @type {?} */
    OrghEntity.prototype.value;
}
/**
 * @record
 */
export function Button() { }
if (false) {
    /** @type {?} */
    Button.prototype.rel;
    /** @type {?} */
    Button.prototype.title;
    /** @type {?|undefined} */
    Button.prototype.type;
    /** @type {?|undefined} */
    Button.prototype.disabled;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiY29uZmlndXJhdGlvbi5tb2RlbC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2Fzc3VyZWNsYWltcy1jb21tb24vIiwic291cmNlcyI6WyJsaWIvbW9kZWxzL3N0YXJ0dXAvY29uZmlndXJhdGlvbi5tb2RlbC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7Ozs7OztBQUlBLDZCQU9DOzs7SUFOQyx5QkFBa0M7O0lBQ2xDLDBCQUFnQjs7SUFDaEIsb0NBQTBCOztJQUMxQiwyQkFBaUI7O0lBQ2pCLDJCQUF5Qjs7SUFDekIsNkJBQXNDOzs7QUFJeEMsTUFBWSxjQUFjO0lBQ3hCLFNBQVMsR0FBQTtJQUNULElBQUksR0FBQTtJQUNKLE1BQU0sR0FBQTtFQUNQOzs7Ozs7OztBQUVELDZCQUtDOzs7SUFKQyxnQ0FBb0M7O0lBQ3BDLG9DQUF1Qjs7SUFDdkIsa0NBQXFCOztJQUNyQiwyQkFBbUI7Ozs7O0FBR3JCLG1DQUlDOzs7SUFIQyw2Q0FBc0I7O0lBQ3RCLHlDQUFrQjs7SUFDbEIsK0NBQXlCOzs7OztBQUczQix1QkFtQkM7OztJQWxCQywwQ0FBZ0M7O0lBQ2hDLGtDQUF3Qjs7SUFDeEIsOEJBQW1COztJQUNuQixnQ0FBcUI7O0lBQ3JCLGdDQUFxQjs7SUFDckIsaUNBQTZCOztJQUM3Qiw0QkFBaUI7O0lBQ2pCLDhCQUFtQjs7SUFDbkIsdUNBQTZCOztJQUM3Qiw4QkFBbUI7O0lBQ25CLHdDQUE2Qjs7SUFDN0IsNkNBQWtDOztJQUNsQyxzQ0FBMkI7O0lBQzNCLG1DQUF3Qjs7SUFDeEIsbUNBQXdCOztJQUN4Qiw2QkFBb0I7O0lBQ3BCLGtDQUF5Qjs7SUFDekIsb0NBQXlCOzs7OztBQUczQiw0QkFFQzs7O0lBREMsdUNBQXdCOzs7OztBQUcxQix1QkFNQzs7O0lBTEMsMkJBQWdCOztJQUNoQiw4QkFBbUI7O0lBQ25CLDhCQUFtQjs7SUFDbkIsZ0NBQXFCOztJQUNyQiw4QkFBbUI7Ozs7O0FBR3JCLHVCQUVDOzs7SUFEQyxxQ0FBMkI7OztBQUk3QixNQUFZLE9BQU87SUFDakIsR0FBRyxHQUFBO0lBQ0gsTUFBTSxHQUFBO0lBQ04sT0FBTyxHQUFBO0lBQ1AsTUFBTSxHQUFBO0lBQ04sTUFBTSxHQUFBO0lBQ04sTUFBTSxHQUFBO0lBQ04sTUFBTSxHQUFBO0lBQ04sSUFBSSxHQUFBO0lBQ0osS0FBSyxHQUFBO0lBQ0wsU0FBUyxHQUFBO0lBQ1QsZ0JBQWdCLElBQUE7RUFDakI7Ozs7Ozs7Ozs7Ozs7Ozs7QUFFRCw4QkFNQzs7O0lBTEMsdUJBQVk7O0lBQ1osOEJBQW9COztJQUNwQiwwQkFBb0I7O0lBQ3BCLHdCQUFXOztJQUNYLG9DQUEyQjs7Ozs7QUFHN0IsK0JBT0M7OztJQU5DLDhCQUFzQjs7SUFDdEIsMEJBQWM7O0lBQ2Qsc0NBQTBCOztJQUMxQiwwQkFBYzs7SUFDZCwwQkFBYzs7SUFDZCwyQkFBWTs7Ozs7QUFHZCx1Q0FJQzs7O0lBSEMsbUNBQWU7O0lBQ2YsdUNBQW1COztJQUNuQixxQ0FBaUI7OztBQUduQixNQUFZLE9BQU87SUFDakIsR0FBRyxHQUFBO0lBQ0gsSUFBSSxHQUFBO0lBQ0osS0FBSyxHQUFBO0lBQ0wsR0FBRyxHQUFBO0lBQ0gsTUFBTSxHQUFBO0VBQ1A7Ozs7Ozs7Ozs7QUFFRCxnQ0FJQzs7O0lBSEMsK0JBQWtCOztJQUNsQiwyQkFBYzs7SUFDZCwyQkFBYzs7Ozs7QUFHaEIsNEJBS0M7OztJQUpDLHFCQUFZOztJQUNaLHVCQUFjOztJQUNkLHNCQUFjOztJQUNkLDBCQUFtQiIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IElDb2RlcyB9IGZyb20gJy4uL2xvb2t1cC9sb29rdXAubW9kZWwnO1xyXG5pbXBvcnQgeyBIdHRwUGFyYW1zIH0gZnJvbSAnQGFuZ3VsYXIvY29tbW9uL2h0dHAnO1xyXG5pbXBvcnQgeyBMaXN0IH0gZnJvbSAnaW1tdXRhYmxlJztcclxuXHJcbmV4cG9ydCBpbnRlcmZhY2UgSUNvbmZpZyB7XHJcbiAgU0VSVkVSOiB7IFtrZXk6IHN0cmluZ106IHN0cmluZyB9O1xyXG4gIFRJTUVPVVQ6IHN0cmluZztcclxuICBBVVRIRU5USUNBVElPTktFWTogc3RyaW5nO1xyXG4gIEhFTFBMSU5LOiBzdHJpbmc7XHJcbiAgUkVRVUlSRUQ6IFJlcXVpcmVkRm9ybWF0O1xyXG4gIEJ1dHRvbkljb246IHsgW2tleTogc3RyaW5nXTogc3RyaW5nIH07XHJcbn1cclxuXHJcblxyXG5leHBvcnQgZW51bSBSZXF1aXJlZEZvcm1hdCB7XHJcbiAgVU5ERVJMSU5FLFxyXG4gIFNUQVIsXHJcbiAgQk9SREVSXHJcbn1cclxuXHJcbmV4cG9ydCBpbnRlcmZhY2UgSUZvcm1hdCB7XHJcbiAgYWRkcmVzc0NvbmZpZzogSUFkZHJlc3NBdXRvY29tcGxldGU7XHJcbiAgY29tbW9uVmFsaWRhdGlvbnM6IGFueTtcclxuICByZWdpb25hbEZvcm1hdHM6IGFueTtcclxuICBzZXR0aW5nczogSVNldHRpbmc7XHJcbn1cclxuXHJcbmludGVyZmFjZSBJQWRkcmVzc0F1dG9jb21wbGV0ZSB7XHJcbiAgYXBpVHlwZVZlbmRvcjogSUNvZGVzO1xyXG4gIG1pbkxlbmd0aDogbnVtYmVyO1xyXG4gIHVzZUF1dG9Db21wbGV0ZTogYm9vbGVhbjtcclxufVxyXG5cclxuaW50ZXJmYWNlIElTZXR0aW5nIHtcclxuICBhbGxvd05vdGVDbGFpbWFudExldmVsOiBib29sZWFuO1xyXG4gIGFsbG93U2F2ZVN0YXRlOiBib29sZWFuO1xyXG4gIGF0dGFjaG1lbnQ6IHN0cmluZztcclxuICBiYXNlQ3VycmVuY3k6IElDb2RlcztcclxuICBidWlsZFZlcnNpb246IHN0cmluZztcclxuICBnbG9iYWxzZXR0aW5nOiBHbG9iYWxTZXR0aW5nO1xyXG4gIGdyaWRUeXBlOiBzdHJpbmc7XHJcbiAgZ3N0bkxlbmd0aDogc3RyaW5nO1xyXG4gIGlzQWxsb3dOb3RpZmljYXRpb246IGJvb2xlYW47XHJcbiAgbWVtb0hlaWdodDogc3RyaW5nO1xyXG4gIG5vdGlmaWNhdGlvbkR1cmF0aW9uOiBudW1iZXI7XHJcbiAgbm90aWZpY2F0aW9uUG9wdXBEdXJhdGlvbjogbnVtYmVyO1xyXG4gIHRvYXN0ZXJEaXNwbGF5VGltZTogbnVtYmVyO1xyXG4gIHR5cGVhaGVhZEVudGl0eTogc3RyaW5nO1xyXG4gIHR5cGVhaGVhZE90aGVyczogbnVtYmVyO1xyXG4gIHVzZXJsb2NhbDogSUxvY2FsZUk7XHJcbiAgdXRpbGl0eVNldHRpbmc6IElVdGlsaXR5O1xyXG4gIHdpbmRvd1BvcHVwQ291bnQ6IHN0cmluZztcclxufVxyXG5cclxuaW50ZXJmYWNlIEdsb2JhbFNldHRpbmcge1xyXG4gIGlzRW50aXR5Um9sZU9uOiBib29sZWFuO1xyXG59XHJcblxyXG5pbnRlcmZhY2UgSUxvY2FsZUkge1xyXG4gIGN1bHR1cmU6IHN0cmluZztcclxuICBkYXRlRm9ybWF0OiBzdHJpbmc7XHJcbiAgbGFuZ3VhZ2VJZDogc3RyaW5nO1xyXG4gIGxhbmd1YWdlTmFtZTogc3RyaW5nO1xyXG4gIHRpbWVGb3JtYXQ6IHN0cmluZztcclxufVxyXG5cclxuaW50ZXJmYWNlIElVdGlsaXR5IHtcclxuICBpc05vUmVxdWlyZWRGaWVsZDogYm9vbGVhbjtcclxufVxyXG5cclxuXHJcbmV4cG9ydCBlbnVtIEVBY3Rpb24ge1xyXG4gIEFERCxcclxuICBPTkxPQUQsXHJcbiAgT05SRUFEWSxcclxuICBSRU1PVkUsXHJcbiAgU0VMRUNULFxyXG4gIENIQU5HRSxcclxuICBERUxFVEUsXHJcbiAgQkxVUixcclxuICBGT0NVUyxcclxuICBQQU5FTE9QRU4sXHJcbiAgQVVUT0NPTVBMRVRFSU5JVFxyXG59XHJcblxyXG5leHBvcnQgaW50ZXJmYWNlIElSZXF1ZXN0IHtcclxuICB1cmw6IHN0cmluZztcclxuICBtZXRob2R0eXBlOiBFTWV0aG9kO1xyXG4gIHBhcmFtcz86IEh0dHBQYXJhbXM7XHJcbiAgYm9keT86IGFueTtcclxuICBzZXJ2ZXJTaWRlRmlsdGVyPzogYm9vbGVhbjtcclxufVxyXG5cclxuZXhwb3J0IGludGVyZmFjZSBJUmVzcG9uc2Uge1xyXG4gIF9lbWJlZGRlZDogQXJyYXk8YW55PjtcclxuICBjb3VudDogbnVtYmVyO1xyXG4gIGN1cnJlbnRQYWdlTnVtYmVyOiBudW1iZXI7XHJcbiAgc3RhcnQ6IG51bWJlcjtcclxuICB0b3RhbDogbnVtYmVyO1xyXG4gIF9saW5rczogYW55O1xyXG59XHJcblxyXG5leHBvcnQgaW50ZXJmYWNlIElBZGRpdGlvbmFsUGFyYW1zIHtcclxuICBncmlkSWQ6IHN0cmluZztcclxuICB0b3RhbENvdW50OiBudW1iZXI7XHJcbiAgcGFnZVNpemU6IG51bWJlcjtcclxufVxyXG5cclxuZXhwb3J0IGVudW0gRU1ldGhvZCB7XHJcbiAgR0VULFxyXG4gIFBPU1QsXHJcbiAgUEFUQ0gsXHJcbiAgUFVULFxyXG4gIERFTEVURVxyXG59XHJcblxyXG5leHBvcnQgaW50ZXJmYWNlIE9yZ2hFbnRpdHkge1xyXG4gIHNob3J0Q29kZTogc3RyaW5nO1xyXG4gIGxhYmVsOiBzdHJpbmc7XHJcbiAgdmFsdWU6IG51bWJlcjtcclxufVxyXG5cclxuZXhwb3J0IGludGVyZmFjZSBCdXR0b24ge1xyXG4gIHJlbDogc3RyaW5nO1xyXG4gIHRpdGxlOiBzdHJpbmc7XHJcbiAgdHlwZT86IHN0cmluZztcclxuICBkaXNhYmxlZD86IGJvb2xlYW47XHJcbn1cclxuIl19