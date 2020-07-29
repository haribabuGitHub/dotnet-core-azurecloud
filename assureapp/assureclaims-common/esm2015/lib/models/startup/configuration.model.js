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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiY29uZmlndXJhdGlvbi5tb2RlbC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2Fzc3VyZWNsYWltcy1jb21tb24vIiwic291cmNlcyI6WyJsaWIvbW9kZWxzL3N0YXJ0dXAvY29uZmlndXJhdGlvbi5tb2RlbC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7Ozs7OztBQUlBLDZCQU1DOzs7SUFMQyx5QkFBa0M7O0lBQ2xDLDBCQUFnQjs7SUFDaEIsb0NBQTBCOztJQUMxQiwyQkFBaUI7O0lBQ2pCLDJCQUF5Qjs7O0FBSTNCLE1BQVksY0FBYztJQUN4QixTQUFTLEdBQUE7SUFDVCxJQUFJLEdBQUE7SUFDSixNQUFNLEdBQUE7RUFDUDs7Ozs7Ozs7QUFFRCw2QkFLQzs7O0lBSkMsZ0NBQW9DOztJQUNwQyxvQ0FBdUI7O0lBQ3ZCLGtDQUFxQjs7SUFDckIsMkJBQW1COzs7OztBQUdyQixtQ0FJQzs7O0lBSEMsNkNBQXNCOztJQUN0Qix5Q0FBa0I7O0lBQ2xCLCtDQUF5Qjs7Ozs7QUFHM0IsdUJBbUJDOzs7SUFsQkMsMENBQWdDOztJQUNoQyxrQ0FBd0I7O0lBQ3hCLDhCQUFtQjs7SUFDbkIsZ0NBQXFCOztJQUNyQixnQ0FBcUI7O0lBQ3JCLGlDQUE2Qjs7SUFDN0IsNEJBQWlCOztJQUNqQiw4QkFBbUI7O0lBQ25CLHVDQUE2Qjs7SUFDN0IsOEJBQW1COztJQUNuQix3Q0FBNkI7O0lBQzdCLDZDQUFrQzs7SUFDbEMsc0NBQTJCOztJQUMzQixtQ0FBd0I7O0lBQ3hCLG1DQUF3Qjs7SUFDeEIsNkJBQW9COztJQUNwQixrQ0FBeUI7O0lBQ3pCLG9DQUF5Qjs7Ozs7QUFHM0IsNEJBRUM7OztJQURDLHVDQUF3Qjs7Ozs7QUFHMUIsdUJBTUM7OztJQUxDLDJCQUFnQjs7SUFDaEIsOEJBQW1COztJQUNuQiw4QkFBbUI7O0lBQ25CLGdDQUFxQjs7SUFDckIsOEJBQW1COzs7OztBQUdyQix1QkFFQzs7O0lBREMscUNBQTJCOzs7QUFJN0IsTUFBWSxPQUFPO0lBQ2pCLEdBQUcsR0FBQTtJQUNILE1BQU0sR0FBQTtJQUNOLE9BQU8sR0FBQTtJQUNQLE1BQU0sR0FBQTtJQUNOLE1BQU0sR0FBQTtJQUNOLE1BQU0sR0FBQTtJQUNOLE1BQU0sR0FBQTtJQUNOLElBQUksR0FBQTtJQUNKLEtBQUssR0FBQTtJQUNMLFNBQVMsR0FBQTtFQUNWOzs7Ozs7Ozs7Ozs7Ozs7QUFFRCw4QkFNQzs7O0lBTEMsdUJBQVk7O0lBQ1osOEJBQW9COztJQUNwQiwwQkFBb0I7O0lBQ3BCLHdCQUFXOztJQUNYLG9DQUEyQjs7Ozs7QUFHN0IsK0JBT0M7OztJQU5DLDhCQUFzQjs7SUFDdEIsMEJBQWM7O0lBQ2Qsc0NBQTBCOztJQUMxQiwwQkFBYzs7SUFDZCwwQkFBYzs7SUFDZCwyQkFBWTs7Ozs7QUFHZCx1Q0FJQzs7O0lBSEMsbUNBQWU7O0lBQ2YsdUNBQW1COztJQUNuQixxQ0FBaUI7OztBQUduQixNQUFZLE9BQU87SUFDakIsR0FBRyxHQUFBO0lBQ0gsSUFBSSxHQUFBO0lBQ0osS0FBSyxHQUFBO0lBQ0wsR0FBRyxHQUFBO0lBQ0gsTUFBTSxHQUFBO0VBQ1A7Ozs7Ozs7Ozs7QUFFRCxnQ0FJQzs7O0lBSEMsK0JBQWtCOztJQUNsQiwyQkFBYzs7SUFDZCwyQkFBYyIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IElDb2RlcyB9IGZyb20gJy4uL2xvb2t1cC9sb29rdXAubW9kZWwnO1xyXG5pbXBvcnQgeyBIdHRwUGFyYW1zIH0gZnJvbSAnQGFuZ3VsYXIvY29tbW9uL2h0dHAnO1xyXG5pbXBvcnQgeyBMaXN0IH0gZnJvbSAnaW1tdXRhYmxlJztcclxuXHJcbmV4cG9ydCBpbnRlcmZhY2UgSUNvbmZpZyB7XHJcbiAgU0VSVkVSOiB7IFtrZXk6IHN0cmluZ106IHN0cmluZyB9O1xyXG4gIFRJTUVPVVQ6IHN0cmluZztcclxuICBBVVRIRU5USUNBVElPTktFWTogc3RyaW5nO1xyXG4gIEhFTFBMSU5LOiBzdHJpbmc7XHJcbiAgUkVRVUlSRUQ6IFJlcXVpcmVkRm9ybWF0O1xyXG59XHJcblxyXG5cclxuZXhwb3J0IGVudW0gUmVxdWlyZWRGb3JtYXQge1xyXG4gIFVOREVSTElORSxcclxuICBTVEFSLFxyXG4gIEJPUkRFUlxyXG59XHJcblxyXG5leHBvcnQgaW50ZXJmYWNlIElGb3JtYXQge1xyXG4gIGFkZHJlc3NDb25maWc6IElBZGRyZXNzQXV0b2NvbXBsZXRlO1xyXG4gIGNvbW1vblZhbGlkYXRpb25zOiBhbnk7XHJcbiAgcmVnaW9uYWxGb3JtYXRzOiBhbnk7XHJcbiAgc2V0dGluZ3M6IElTZXR0aW5nO1xyXG59XHJcblxyXG5pbnRlcmZhY2UgSUFkZHJlc3NBdXRvY29tcGxldGUge1xyXG4gIGFwaVR5cGVWZW5kb3I6IElDb2RlcztcclxuICBtaW5MZW5ndGg6IG51bWJlcjtcclxuICB1c2VBdXRvQ29tcGxldGU6IGJvb2xlYW47XHJcbn1cclxuXHJcbmludGVyZmFjZSBJU2V0dGluZyB7XHJcbiAgYWxsb3dOb3RlQ2xhaW1hbnRMZXZlbDogYm9vbGVhbjtcclxuICBhbGxvd1NhdmVTdGF0ZTogYm9vbGVhbjtcclxuICBhdHRhY2htZW50OiBzdHJpbmc7XHJcbiAgYmFzZUN1cnJlbmN5OiBJQ29kZXM7XHJcbiAgYnVpbGRWZXJzaW9uOiBzdHJpbmc7XHJcbiAgZ2xvYmFsc2V0dGluZzogR2xvYmFsU2V0dGluZztcclxuICBncmlkVHlwZTogc3RyaW5nO1xyXG4gIGdzdG5MZW5ndGg6IHN0cmluZztcclxuICBpc0FsbG93Tm90aWZpY2F0aW9uOiBib29sZWFuO1xyXG4gIG1lbW9IZWlnaHQ6IHN0cmluZztcclxuICBub3RpZmljYXRpb25EdXJhdGlvbjogbnVtYmVyO1xyXG4gIG5vdGlmaWNhdGlvblBvcHVwRHVyYXRpb246IG51bWJlcjtcclxuICB0b2FzdGVyRGlzcGxheVRpbWU6IG51bWJlcjtcclxuICB0eXBlYWhlYWRFbnRpdHk6IHN0cmluZztcclxuICB0eXBlYWhlYWRPdGhlcnM6IG51bWJlcjtcclxuICB1c2VybG9jYWw6IElMb2NhbGVJO1xyXG4gIHV0aWxpdHlTZXR0aW5nOiBJVXRpbGl0eTtcclxuICB3aW5kb3dQb3B1cENvdW50OiBzdHJpbmc7XHJcbn1cclxuXHJcbmludGVyZmFjZSBHbG9iYWxTZXR0aW5nIHtcclxuICBpc0VudGl0eVJvbGVPbjogYm9vbGVhbjtcclxufVxyXG5cclxuaW50ZXJmYWNlIElMb2NhbGVJIHtcclxuICBjdWx0dXJlOiBzdHJpbmc7XHJcbiAgZGF0ZUZvcm1hdDogc3RyaW5nO1xyXG4gIGxhbmd1YWdlSWQ6IHN0cmluZztcclxuICBsYW5ndWFnZU5hbWU6IHN0cmluZztcclxuICB0aW1lRm9ybWF0OiBzdHJpbmc7XHJcbn1cclxuXHJcbmludGVyZmFjZSBJVXRpbGl0eSB7XHJcbiAgaXNOb1JlcXVpcmVkRmllbGQ6IGJvb2xlYW47XHJcbn1cclxuXHJcblxyXG5leHBvcnQgZW51bSBFQWN0aW9uIHtcclxuICBBREQsXHJcbiAgT05MT0FELFxyXG4gIE9OUkVBRFksXHJcbiAgUkVNT1ZFLFxyXG4gIFNFTEVDVCxcclxuICBDSEFOR0UsXHJcbiAgREVMRVRFLFxyXG4gIEJMVVIsXHJcbiAgRk9DVVMsXHJcbiAgUEFORUxPUEVOXHJcbn1cclxuXHJcbmV4cG9ydCBpbnRlcmZhY2UgSVJlcXVlc3Qge1xyXG4gIHVybDogc3RyaW5nO1xyXG4gIG1ldGhvZHR5cGU6IEVNZXRob2Q7XHJcbiAgcGFyYW1zPzogSHR0cFBhcmFtcztcclxuICBib2R5PzogYW55O1xyXG4gIHNlcnZlclNpZGVGaWx0ZXI/OiBib29sZWFuO1xyXG59XHJcblxyXG5leHBvcnQgaW50ZXJmYWNlIElSZXNwb25zZSB7XHJcbiAgX2VtYmVkZGVkOiBBcnJheTxhbnk+O1xyXG4gIGNvdW50OiBudW1iZXI7XHJcbiAgY3VycmVudFBhZ2VOdW1iZXI6IG51bWJlcjtcclxuICBzdGFydDogbnVtYmVyO1xyXG4gIHRvdGFsOiBudW1iZXI7XHJcbiAgX2xpbmtzOiBhbnk7XHJcbn1cclxuXHJcbmV4cG9ydCBpbnRlcmZhY2UgSUFkZGl0aW9uYWxQYXJhbXMge1xyXG4gIGdyaWRJZDogc3RyaW5nO1xyXG4gIHRvdGFsQ291bnQ6IG51bWJlcjtcclxuICBwYWdlU2l6ZTogbnVtYmVyO1xyXG59XHJcblxyXG5leHBvcnQgZW51bSBFTWV0aG9kIHtcclxuICBHRVQsXHJcbiAgUE9TVCxcclxuICBQQVRDSCxcclxuICBQVVQsXHJcbiAgREVMRVRFXHJcbn1cclxuXHJcbmV4cG9ydCBpbnRlcmZhY2UgT3JnaEVudGl0eSB7XHJcbiAgc2hvcnRDb2RlOiBzdHJpbmc7XHJcbiAgbGFiZWw6IHN0cmluZztcclxuICB2YWx1ZTogbnVtYmVyO1xyXG59XHJcbiJdfQ==