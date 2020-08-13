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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiY29uZmlndXJhdGlvbi5tb2RlbC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2Fzc3VyZWNsYWltcy1jb21tb24vIiwic291cmNlcyI6WyJsaWIvbW9kZWxzL3N0YXJ0dXAvY29uZmlndXJhdGlvbi5tb2RlbC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7Ozs7OztBQUlBLDZCQU9DOzs7SUFOQyx5QkFBa0M7O0lBQ2xDLDBCQUFnQjs7SUFDaEIsb0NBQTBCOztJQUMxQiwyQkFBaUI7O0lBQ2pCLDJCQUF5Qjs7SUFDekIsNkJBQXNDOzs7QUFJeEMsTUFBWSxjQUFjO0lBQ3hCLFNBQVMsR0FBQTtJQUNULElBQUksR0FBQTtJQUNKLE1BQU0sR0FBQTtFQUNQOzs7Ozs7OztBQUVELDZCQUtDOzs7SUFKQyxnQ0FBb0M7O0lBQ3BDLG9DQUF1Qjs7SUFDdkIsa0NBQXFCOztJQUNyQiwyQkFBbUI7Ozs7O0FBR3JCLG1DQUlDOzs7SUFIQyw2Q0FBc0I7O0lBQ3RCLHlDQUFrQjs7SUFDbEIsK0NBQXlCOzs7OztBQUczQix1QkFtQkM7OztJQWxCQywwQ0FBZ0M7O0lBQ2hDLGtDQUF3Qjs7SUFDeEIsOEJBQW1COztJQUNuQixnQ0FBcUI7O0lBQ3JCLGdDQUFxQjs7SUFDckIsaUNBQTZCOztJQUM3Qiw0QkFBaUI7O0lBQ2pCLDhCQUFtQjs7SUFDbkIsdUNBQTZCOztJQUM3Qiw4QkFBbUI7O0lBQ25CLHdDQUE2Qjs7SUFDN0IsNkNBQWtDOztJQUNsQyxzQ0FBMkI7O0lBQzNCLG1DQUF3Qjs7SUFDeEIsbUNBQXdCOztJQUN4Qiw2QkFBb0I7O0lBQ3BCLGtDQUF5Qjs7SUFDekIsb0NBQXlCOzs7OztBQUczQiw0QkFFQzs7O0lBREMsdUNBQXdCOzs7OztBQUcxQix1QkFNQzs7O0lBTEMsMkJBQWdCOztJQUNoQiw4QkFBbUI7O0lBQ25CLDhCQUFtQjs7SUFDbkIsZ0NBQXFCOztJQUNyQiw4QkFBbUI7Ozs7O0FBR3JCLHVCQUVDOzs7SUFEQyxxQ0FBMkI7OztBQUk3QixNQUFZLE9BQU87SUFDakIsR0FBRyxHQUFBO0lBQ0gsTUFBTSxHQUFBO0lBQ04sT0FBTyxHQUFBO0lBQ1AsTUFBTSxHQUFBO0lBQ04sTUFBTSxHQUFBO0lBQ04sTUFBTSxHQUFBO0lBQ04sTUFBTSxHQUFBO0lBQ04sSUFBSSxHQUFBO0lBQ0osS0FBSyxHQUFBO0lBQ0wsU0FBUyxHQUFBO0VBQ1Y7Ozs7Ozs7Ozs7Ozs7OztBQUVELDhCQU1DOzs7SUFMQyx1QkFBWTs7SUFDWiw4QkFBb0I7O0lBQ3BCLDBCQUFvQjs7SUFDcEIsd0JBQVc7O0lBQ1gsb0NBQTJCOzs7OztBQUc3QiwrQkFPQzs7O0lBTkMsOEJBQXNCOztJQUN0QiwwQkFBYzs7SUFDZCxzQ0FBMEI7O0lBQzFCLDBCQUFjOztJQUNkLDBCQUFjOztJQUNkLDJCQUFZOzs7OztBQUdkLHVDQUlDOzs7SUFIQyxtQ0FBZTs7SUFDZix1Q0FBbUI7O0lBQ25CLHFDQUFpQjs7O0FBR25CLE1BQVksT0FBTztJQUNqQixHQUFHLEdBQUE7SUFDSCxJQUFJLEdBQUE7SUFDSixLQUFLLEdBQUE7SUFDTCxHQUFHLEdBQUE7SUFDSCxNQUFNLEdBQUE7RUFDUDs7Ozs7Ozs7OztBQUVELGdDQUlDOzs7SUFIQywrQkFBa0I7O0lBQ2xCLDJCQUFjOztJQUNkLDJCQUFjOzs7OztBQUdoQiw0QkFLQzs7O0lBSkMscUJBQVk7O0lBQ1osdUJBQWM7O0lBQ2Qsc0JBQWM7O0lBQ2QsMEJBQW1CIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgSUNvZGVzIH0gZnJvbSAnLi4vbG9va3VwL2xvb2t1cC5tb2RlbCc7XHJcbmltcG9ydCB7IEh0dHBQYXJhbXMgfSBmcm9tICdAYW5ndWxhci9jb21tb24vaHR0cCc7XHJcbmltcG9ydCB7IExpc3QgfSBmcm9tICdpbW11dGFibGUnO1xyXG5cclxuZXhwb3J0IGludGVyZmFjZSBJQ29uZmlnIHtcclxuICBTRVJWRVI6IHsgW2tleTogc3RyaW5nXTogc3RyaW5nIH07XHJcbiAgVElNRU9VVDogc3RyaW5nO1xyXG4gIEFVVEhFTlRJQ0FUSU9OS0VZOiBzdHJpbmc7XHJcbiAgSEVMUExJTks6IHN0cmluZztcclxuICBSRVFVSVJFRDogUmVxdWlyZWRGb3JtYXQ7XHJcbiAgQnV0dG9uSWNvbjogeyBba2V5OiBzdHJpbmddOiBzdHJpbmcgfTtcclxufVxyXG5cclxuXHJcbmV4cG9ydCBlbnVtIFJlcXVpcmVkRm9ybWF0IHtcclxuICBVTkRFUkxJTkUsXHJcbiAgU1RBUixcclxuICBCT1JERVJcclxufVxyXG5cclxuZXhwb3J0IGludGVyZmFjZSBJRm9ybWF0IHtcclxuICBhZGRyZXNzQ29uZmlnOiBJQWRkcmVzc0F1dG9jb21wbGV0ZTtcclxuICBjb21tb25WYWxpZGF0aW9uczogYW55O1xyXG4gIHJlZ2lvbmFsRm9ybWF0czogYW55O1xyXG4gIHNldHRpbmdzOiBJU2V0dGluZztcclxufVxyXG5cclxuaW50ZXJmYWNlIElBZGRyZXNzQXV0b2NvbXBsZXRlIHtcclxuICBhcGlUeXBlVmVuZG9yOiBJQ29kZXM7XHJcbiAgbWluTGVuZ3RoOiBudW1iZXI7XHJcbiAgdXNlQXV0b0NvbXBsZXRlOiBib29sZWFuO1xyXG59XHJcblxyXG5pbnRlcmZhY2UgSVNldHRpbmcge1xyXG4gIGFsbG93Tm90ZUNsYWltYW50TGV2ZWw6IGJvb2xlYW47XHJcbiAgYWxsb3dTYXZlU3RhdGU6IGJvb2xlYW47XHJcbiAgYXR0YWNobWVudDogc3RyaW5nO1xyXG4gIGJhc2VDdXJyZW5jeTogSUNvZGVzO1xyXG4gIGJ1aWxkVmVyc2lvbjogc3RyaW5nO1xyXG4gIGdsb2JhbHNldHRpbmc6IEdsb2JhbFNldHRpbmc7XHJcbiAgZ3JpZFR5cGU6IHN0cmluZztcclxuICBnc3RuTGVuZ3RoOiBzdHJpbmc7XHJcbiAgaXNBbGxvd05vdGlmaWNhdGlvbjogYm9vbGVhbjtcclxuICBtZW1vSGVpZ2h0OiBzdHJpbmc7XHJcbiAgbm90aWZpY2F0aW9uRHVyYXRpb246IG51bWJlcjtcclxuICBub3RpZmljYXRpb25Qb3B1cER1cmF0aW9uOiBudW1iZXI7XHJcbiAgdG9hc3RlckRpc3BsYXlUaW1lOiBudW1iZXI7XHJcbiAgdHlwZWFoZWFkRW50aXR5OiBzdHJpbmc7XHJcbiAgdHlwZWFoZWFkT3RoZXJzOiBudW1iZXI7XHJcbiAgdXNlcmxvY2FsOiBJTG9jYWxlSTtcclxuICB1dGlsaXR5U2V0dGluZzogSVV0aWxpdHk7XHJcbiAgd2luZG93UG9wdXBDb3VudDogc3RyaW5nO1xyXG59XHJcblxyXG5pbnRlcmZhY2UgR2xvYmFsU2V0dGluZyB7XHJcbiAgaXNFbnRpdHlSb2xlT246IGJvb2xlYW47XHJcbn1cclxuXHJcbmludGVyZmFjZSBJTG9jYWxlSSB7XHJcbiAgY3VsdHVyZTogc3RyaW5nO1xyXG4gIGRhdGVGb3JtYXQ6IHN0cmluZztcclxuICBsYW5ndWFnZUlkOiBzdHJpbmc7XHJcbiAgbGFuZ3VhZ2VOYW1lOiBzdHJpbmc7XHJcbiAgdGltZUZvcm1hdDogc3RyaW5nO1xyXG59XHJcblxyXG5pbnRlcmZhY2UgSVV0aWxpdHkge1xyXG4gIGlzTm9SZXF1aXJlZEZpZWxkOiBib29sZWFuO1xyXG59XHJcblxyXG5cclxuZXhwb3J0IGVudW0gRUFjdGlvbiB7XHJcbiAgQURELFxyXG4gIE9OTE9BRCxcclxuICBPTlJFQURZLFxyXG4gIFJFTU9WRSxcclxuICBTRUxFQ1QsXHJcbiAgQ0hBTkdFLFxyXG4gIERFTEVURSxcclxuICBCTFVSLFxyXG4gIEZPQ1VTLFxyXG4gIFBBTkVMT1BFTlxyXG59XHJcblxyXG5leHBvcnQgaW50ZXJmYWNlIElSZXF1ZXN0IHtcclxuICB1cmw6IHN0cmluZztcclxuICBtZXRob2R0eXBlOiBFTWV0aG9kO1xyXG4gIHBhcmFtcz86IEh0dHBQYXJhbXM7XHJcbiAgYm9keT86IGFueTtcclxuICBzZXJ2ZXJTaWRlRmlsdGVyPzogYm9vbGVhbjtcclxufVxyXG5cclxuZXhwb3J0IGludGVyZmFjZSBJUmVzcG9uc2Uge1xyXG4gIF9lbWJlZGRlZDogQXJyYXk8YW55PjtcclxuICBjb3VudDogbnVtYmVyO1xyXG4gIGN1cnJlbnRQYWdlTnVtYmVyOiBudW1iZXI7XHJcbiAgc3RhcnQ6IG51bWJlcjtcclxuICB0b3RhbDogbnVtYmVyO1xyXG4gIF9saW5rczogYW55O1xyXG59XHJcblxyXG5leHBvcnQgaW50ZXJmYWNlIElBZGRpdGlvbmFsUGFyYW1zIHtcclxuICBncmlkSWQ6IHN0cmluZztcclxuICB0b3RhbENvdW50OiBudW1iZXI7XHJcbiAgcGFnZVNpemU6IG51bWJlcjtcclxufVxyXG5cclxuZXhwb3J0IGVudW0gRU1ldGhvZCB7XHJcbiAgR0VULFxyXG4gIFBPU1QsXHJcbiAgUEFUQ0gsXHJcbiAgUFVULFxyXG4gIERFTEVURVxyXG59XHJcblxyXG5leHBvcnQgaW50ZXJmYWNlIE9yZ2hFbnRpdHkge1xyXG4gIHNob3J0Q29kZTogc3RyaW5nO1xyXG4gIGxhYmVsOiBzdHJpbmc7XHJcbiAgdmFsdWU6IG51bWJlcjtcclxufVxyXG5cclxuZXhwb3J0IGludGVyZmFjZSBCdXR0b24ge1xyXG4gIHJlbDogc3RyaW5nO1xyXG4gIHRpdGxlOiBzdHJpbmc7XHJcbiAgdHlwZT86IHN0cmluZztcclxuICBkaXNhYmxlZD86IGJvb2xlYW47XHJcbn1cclxuIl19