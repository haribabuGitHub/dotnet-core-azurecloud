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
    /** @type {?} */
    IConfig.prototype.Settings;
    /** @type {?} */
    IConfig.prototype.Resource;
    /** @type {?|undefined} */
    IConfig.prototype.GlobalResource;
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
    NOSELECTEDROW: 11,
    BEFORESAVE: 12,
    EDIT: 13,
    CLEAR: 14,
    FORMDIRTY: 15,
    DELETEANDSAVE: 16,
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
EAction[EAction.NOSELECTEDROW] = 'NOSELECTEDROW';
EAction[EAction.BEFORESAVE] = 'BEFORESAVE';
EAction[EAction.EDIT] = 'EDIT';
EAction[EAction.CLEAR] = 'CLEAR';
EAction[EAction.FORMDIRTY] = 'FORMDIRTY';
EAction[EAction.DELETEANDSAVE] = 'DELETEANDSAVE';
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
    IResponse.prototype.pageSize;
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
/**
 * @record
 */
export function IDropdownOption() { }
if (false) {
    /** @type {?|undefined} */
    IDropdownOption.prototype.label;
    /** @type {?} */
    IDropdownOption.prototype.value;
    /** @type {?|undefined} */
    IDropdownOption.prototype.iconSrc;
}
/** @enum {number} */
const EFieldsType = {
    codeLookup: 0,
    userLookup: 1,
    dropdown: 2,
    textInput: 3,
    dxcDate: 4,
    checkbox: 5,
    textArea: 6,
    crudLookup: 8,
};
export { EFieldsType };
EFieldsType[EFieldsType.codeLookup] = 'codeLookup';
EFieldsType[EFieldsType.userLookup] = 'userLookup';
EFieldsType[EFieldsType.dropdown] = 'dropdown';
EFieldsType[EFieldsType.textInput] = 'textInput';
EFieldsType[EFieldsType.dxcDate] = 'dxcDate';
EFieldsType[EFieldsType.checkbox] = 'checkbox';
EFieldsType[EFieldsType.textArea] = 'textArea';
EFieldsType[EFieldsType.crudLookup] = 'crudLookup';
/**
 * @record
 */
export function ICodeLookupProperties() { }
if (false) {
    /** @type {?} */
    ICodeLookupProperties.prototype.lookupType;
    /** @type {?} */
    ICodeLookupProperties.prototype.mode;
    /** @type {?} */
    ICodeLookupProperties.prototype.gridMode;
    /** @type {?} */
    ICodeLookupProperties.prototype.key;
    /** @type {?} */
    ICodeLookupProperties.prototype.codeRequest;
    /** @type {?} */
    ICodeLookupProperties.prototype.isApplyChangeEvent;
    /** @type {?|undefined} */
    ICodeLookupProperties.prototype.autosearchrequired;
    /** @type {?|undefined} */
    ICodeLookupProperties.prototype.addrequired;
}
/**
 * @record
 */
export function IUserLookupProperties() { }
if (false) {
    /** @type {?} */
    IUserLookupProperties.prototype.lookupType;
    /** @type {?} */
    IUserLookupProperties.prototype.mode;
    /** @type {?} */
    IUserLookupProperties.prototype.gridMode;
    /** @type {?} */
    IUserLookupProperties.prototype.key;
    /** @type {?} */
    IUserLookupProperties.prototype.userLookupOptions;
}
/**
 * @record
 */
export function IDropdownProperties() { }
if (false) {
    /** @type {?|undefined} */
    IDropdownProperties.prototype.theme;
    /** @type {?} */
    IDropdownProperties.prototype.multiple;
    /** @type {?} */
    IDropdownProperties.prototype.options;
    /** @type {?|undefined} */
    IDropdownProperties.prototype.disableRipple;
    /** @type {?|undefined} */
    IDropdownProperties.prototype.iconPosition;
    /** @type {?} */
    IDropdownProperties.prototype.viewValue;
    /** @type {?} */
    IDropdownProperties.prototype.margin;
    /** @type {?} */
    IDropdownProperties.prototype.isApplyChangeEvent;
}
/**
 * @record
 */
export function ICheckboxProperties() { }
if (false) {
    /** @type {?} */
    ICheckboxProperties.prototype.id;
    /** @type {?} */
    ICheckboxProperties.prototype.theme;
    /** @type {?} */
    ICheckboxProperties.prototype.value;
    /** @type {?} */
    ICheckboxProperties.prototype.checked;
    /** @type {?} */
    ICheckboxProperties.prototype.arialabelledby;
    /** @type {?} */
    ICheckboxProperties.prototype.disableRipple;
    /** @type {?} */
    ICheckboxProperties.prototype.labelPosition;
    /** @type {?} */
    ICheckboxProperties.prototype.margin;
    /** @type {?} */
    ICheckboxProperties.prototype.size;
}
/**
 * @record
 */
export function ITextInputProperties() { }
if (false) {
    /** @type {?|undefined} */
    ITextInputProperties.prototype.prefix;
    /** @type {?|undefined} */
    ITextInputProperties.prototype.suffix;
    /** @type {?|undefined} */
    ITextInputProperties.prototype.prefixIconSrc;
    /** @type {?|undefined} */
    ITextInputProperties.prototype.suffixIconSrc;
    /** @type {?|undefined} */
    ITextInputProperties.prototype.theme;
    /** @type {?} */
    ITextInputProperties.prototype.multiline;
    /** @type {?|undefined} */
    ITextInputProperties.prototype.invalid;
    /** @type {?|undefined} */
    ITextInputProperties.prototype.assistiveText;
    /** @type {?|undefined} */
    ITextInputProperties.prototype.margin;
    /** @type {?|undefined} */
    ITextInputProperties.prototype.size;
    /** @type {?|undefined} */
    ITextInputProperties.prototype.type;
}
/**
 * @record
 */
export function ITextAreaInputProperties() { }
if (false) {
    /** @type {?} */
    ITextAreaInputProperties.prototype.id;
    /** @type {?} */
    ITextAreaInputProperties.prototype.autosizeMaxRows;
    /** @type {?} */
    ITextAreaInputProperties.prototype.autosizeMinRows;
    /** @type {?|undefined} */
    ITextAreaInputProperties.prototype.textareaAutosize;
    /** @type {?} */
    ITextAreaInputProperties.prototype.value;
    /** @type {?} */
    ITextAreaInputProperties.prototype.maxLength;
}
/**
 * @record
 */
export function IDateProperties() { }
if (false) {
    /** @type {?} */
    IDateProperties.prototype.format;
    /** @type {?} */
    IDateProperties.prototype.theme;
    /** @type {?|undefined} */
    IDateProperties.prototype.iconSrc;
    /** @type {?|undefined} */
    IDateProperties.prototype.assistiveText;
    /** @type {?} */
    IDateProperties.prototype.invalid;
    /** @type {?} */
    IDateProperties.prototype.disableRipple;
    /** @type {?|undefined} */
    IDateProperties.prototype.margin;
    /** @type {?|undefined} */
    IDateProperties.prototype.size;
}
/**
 * @record
 */
export function IFieldsBaseProperties() { }
if (false) {
    /** @type {?} */
    IFieldsBaseProperties.prototype.disabled;
    /** @type {?} */
    IFieldsBaseProperties.prototype.readonly;
    /** @type {?} */
    IFieldsBaseProperties.prototype.label;
    /** @type {?} */
    IFieldsBaseProperties.prototype.style;
    /** @type {?} */
    IFieldsBaseProperties.prototype.visible;
    /** @type {?} */
    IFieldsBaseProperties.prototype.required;
    /** @type {?} */
    IFieldsBaseProperties.prototype.name;
    /** @type {?} */
    IFieldsBaseProperties.prototype.valueProperty;
    /** @type {?} */
    IFieldsBaseProperties.prototype.fieldType;
    /** @type {?|undefined} */
    IFieldsBaseProperties.prototype.controlChangeRequest;
}
/**
 * @record
 */
export function IFormUpdateEventFormat() { }
if (false) {
    /** @type {?} */
    IFormUpdateEventFormat.prototype.action;
    /** @type {?} */
    IFormUpdateEventFormat.prototype.columns;
    /** @type {?} */
    IFormUpdateEventFormat.prototype.data;
    /** @type {?} */
    IFormUpdateEventFormat.prototype.control;
    /** @type {?} */
    IFormUpdateEventFormat.prototype.form;
    /** @type {?} */
    IFormUpdateEventFormat.prototype.error;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiY29uZmlndXJhdGlvbi5tb2RlbC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2R4Yy1jbGFpbXMtbGliLyIsInNvdXJjZXMiOlsibGliL21vZGVscy9zdGFydHVwL2NvbmZpZ3VyYXRpb24ubW9kZWwudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7Ozs7QUFPQSw2QkFVQzs7O0lBVEMseUJBQWtDOztJQUNsQywwQkFBZ0I7O0lBQ2hCLG9DQUEwQjs7SUFDMUIsMkJBQWlCOztJQUNqQiwyQkFBeUI7O0lBQ3pCLDZCQUFzQzs7SUFDdEMsMkJBQW9DOztJQUNwQywyQkFBb0M7O0lBQ3BDLGlDQUEyRTs7O0FBSTdFLE1BQVksY0FBYztJQUN4QixTQUFTLEdBQUE7SUFDVCxJQUFJLEdBQUE7SUFDSixNQUFNLEdBQUE7RUFDUDs7Ozs7Ozs7QUFFRCw2QkFLQzs7O0lBSkMsZ0NBQW9DOztJQUNwQyxvQ0FBdUI7O0lBQ3ZCLGtDQUFxQjs7SUFDckIsMkJBQW1COzs7OztBQUdyQixtQ0FJQzs7O0lBSEMsNkNBQXNCOztJQUN0Qix5Q0FBa0I7O0lBQ2xCLCtDQUF5Qjs7Ozs7QUFHM0IsdUJBbUJDOzs7SUFsQkMsMENBQWdDOztJQUNoQyxrQ0FBd0I7O0lBQ3hCLDhCQUFtQjs7SUFDbkIsZ0NBQXFCOztJQUNyQixnQ0FBcUI7O0lBQ3JCLGlDQUE2Qjs7SUFDN0IsNEJBQWlCOztJQUNqQiw4QkFBbUI7O0lBQ25CLHVDQUE2Qjs7SUFDN0IsOEJBQW1COztJQUNuQix3Q0FBNkI7O0lBQzdCLDZDQUFrQzs7SUFDbEMsc0NBQTJCOztJQUMzQixtQ0FBd0I7O0lBQ3hCLG1DQUF3Qjs7SUFDeEIsNkJBQW9COztJQUNwQixrQ0FBeUI7O0lBQ3pCLG9DQUF5Qjs7Ozs7QUFHM0IsNEJBRUM7OztJQURDLHVDQUF3Qjs7Ozs7QUFHMUIsdUJBTUM7OztJQUxDLDJCQUFnQjs7SUFDaEIsOEJBQW1COztJQUNuQiw4QkFBbUI7O0lBQ25CLGdDQUFxQjs7SUFDckIsOEJBQW1COzs7OztBQUdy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akIsd0NBQXVCOztJQUN2QixpQ0FBZ0I7O0lBQ2hCLCtCQUFhOzs7OztBQUlmLDJDQVdDOzs7SUFWQyx5Q0FBa0I7O0lBQ2xCLHlDQUFrQjs7SUFDbEIsc0NBQWM7O0lBQ2Qsc0NBQWM7O0lBQ2Qsd0NBQWlCOztJQUNqQix5Q0FBa0I7O0lBQ2xCLHFDQUFhOztJQUNiLDhDQUFzQjs7SUFDdEIsMENBQXVCOztJQUN2QixxREFBK0I7Ozs7O0FBR2pDLDRDQU9DOzs7SUFOQyx3Q0FBZ0I7O0lBQ2hCLHlDQUFxQzs7SUFDckMsc0NBQVU7O0lBQ1YseUNBQWE7O0lBQ2Isc0NBQWU7O0lBQ2YsdUNBQWtDIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgSUNvZGVzIH0gZnJvbSAnLi4vbG9va3VwL2xvb2t1cC5tb2RlbCc7XHJcbmltcG9ydCB7IEh0dHBQYXJhbXMgfSBmcm9tICdAYW5ndWxhci9jb21tb24vaHR0cCc7XHJcbmltcG9ydCB7IExpc3QgfSBmcm9tICdpbW11dGFibGUnO1xyXG5pbXBvcnQgeyBFTG9va3VwVHlwZSwgTW9kZSwgR3JpZE1vZGUgfSBmcm9tICcuLi9sb29rdXAvbG9va3VwJztcclxuaW1wb3J0IHsgRm9ybUdyb3VwIH0gZnJvbSAnQGFuZ3VsYXIvZm9ybXMnO1xyXG5pbXBvcnQgeyBFVXNlckxvb2t1cE9wdGlvbnMgfSBmcm9tICcuLi9sb29rdXAvbG9va3VwJ1xyXG5cclxuZXhwb3J0IGludGVyZmFjZSBJQ29uZmlnIHtcclxuICBTRVJWRVI6IHsgW2tleTogc3RyaW5nXTogc3RyaW5nIH07XHJcbiAgVElNRU9VVDogc3RyaW5nO1xyXG4gIEFVVEhFTlRJQ0FUSU9OS0VZOiBzdHJpbmc7XHJcbiAgSEVMUExJTks6IHN0cmluZztcclxuICBSRVFVSVJFRDogUmVxdWlyZWRGb3JtYXQ7XHJcbiAgQnV0dG9uSWNvbjogeyBba2V5OiBzdHJpbmddOiBzdHJpbmcgfTtcclxuICBTZXR0aW5nczogeyBba2V5OiBzdHJpbmddOiBzdHJpbmcgfTtcclxuICBSZXNvdXJjZTogeyBba2V5OiBzdHJpbmddOiBzdHJpbmcgfTtcclxuICBHbG9iYWxSZXNvdXJjZT86ICB7IFtrZXk6IHN0cmluZ106IHsgZGVzY3JpcHRpb246IHN0cmluZywgdHlwZTogc3RyaW5nIH0gfTtcclxufVxyXG5cclxuXHJcbmV4cG9ydCBlbnVtIFJlcXVpcmVkRm9ybWF0IHtcclxuICBVTkRFUkxJTkUsXHJcbiAgU1RBUixcclxuICBCT1JERVJcclxufVxyXG5cclxuZXhwb3J0IGludGVyZmFjZSBJRm9ybWF0IHtcclxuICBhZGRyZXNzQ29uZmlnOiBJQWRkcmVzc0F1dG9jb21wbGV0ZTtcclxuICBjb21tb25WYWxpZGF0aW9uczogYW55O1xyXG4gIHJlZ2lvbmFsRm9ybWF0czogYW55O1xyXG4gIHNldHRpbmdzOiBJU2V0dGluZztcclxufVxyXG5cclxuaW50ZXJmYWNlIElBZGRyZXNzQXV0b2NvbXBsZXRlIHtcclxuICBhcGlUeXBlVmVuZG9yOiBJQ29kZXM7XHJcbiAgbWluTGVuZ3RoOiBudW1iZXI7XHJcbiAgdXNlQXV0b0NvbXBsZXRlOiBib29sZWFuO1xyXG59XHJcblxyXG5pbnRlcmZhY2UgSVNldHRpbmcge1xyXG4gIGFsbG93Tm90ZUNsYWltYW50TGV2ZWw6IGJvb2xlYW47XHJcbiAgYWxsb3dTYXZlU3RhdGU6IGJvb2xlYW47XHJcbiAgYXR0YWNobWVudDogc3RyaW5nO1xyXG4gIGJhc2VDdXJyZW5jeTogSUNvZGVzO1xyXG4gIGJ1aWxkVmVyc2lvbjogc3RyaW5nO1xyXG4gIGdsb2JhbHNldHRpbmc6IEdsb2JhbFNldHRpbmc7XHJcbiAgZ3JpZFR5cGU6IHN0cmluZztcclxuICBnc3RuTGVuZ3RoOiBzdHJpbmc7XHJcbiAgaXNBbGxvd05vdGlmaWNhdGlvbjogYm9vbGVhbjtcclxuICBtZW1vSGVpZ2h0OiBzdHJpbmc7XHJcbiAgbm90aWZpY2F0aW9uRHVyYXRpb246IG51bWJlcjtcclxuICBub3RpZmljYXRpb25Qb3B1cER1cmF0aW9uOiBudW1iZXI7XHJcbiAgdG9hc3RlckRpc3BsYXlUaW1lOiBudW1iZXI7XHJcbiAgdHlwZWFoZWFkRW50aXR5OiBzdHJpbmc7XHJcbiAgdHlwZWFoZWFkT3RoZXJzOiBudW1iZXI7XHJcbiAgdXNlcmxvY2FsOiBJTG9jYWxlSTtcclxuICB1dGlsaXR5U2V0dGluZzogSVV0aWxpdHk7XHJcbiAgd2luZG93UG9wdXBDb3VudDogc3RyaW5nO1xyXG59XHJcblxyXG5pbnRlcmZhY2UgR2xvYmFsU2V0dGluZyB7XHJcbiAgaXNFbnRpdHlSb2xlT246IGJvb2xlYW47XHJcbn1cclxuXHJcbmludGVyZmFjZSBJTG9jYWxlSSB7XHJcbiAgY3VsdHVyZTogc3RyaW5nO1xyXG4gIGRhdGVGb3JtYXQ6IHN0cmluZztcclxuICBsYW5ndWFnZUlkOiBzdHJpbmc7XHJcbiAgbGFuZ3VhZ2VOYW1lOiBzdHJpbmc7XHJcbiAgdGltZUZvcm1hdDogc3RyaW5nO1xyXG59XHJcblxyXG5pbnRlcmZhY2UgSVV0aWxpdHkge1xyXG4gIGlzTm9SZXF1aXJlZEZpZWxkOiBib29sZWFuO1xyXG59XHJcblxyXG5cclxuZXhwb3J0IGVudW0gRUFjdGlvbiB7XHJcbiAgQURELFxyXG4gIE9OTE9BRCxcclxuICBPTlJFQURZLFxyXG4gIFJFTU9WRSxcclxuICBTRUxFQ1QsXHJcbiAgQ0hBTkdFLFxyXG4gIERFTEVURSxcclxuICBCTFVSLFxyXG4gIEZPQ1VTLFxyXG4gIFBBTkVMT1BFTixcclxuICBBVVRPQ09NUExFVEVJTklULFxyXG4gIE5PU0VMRUNURURST1csXHJcbiAgQkVGT1JFU0FWRSxcclxuICBFRElULFxyXG4gIENMRUFSLFxyXG4gIEZPUk1ESVJUWSxcclxuICBERUxFVEVBTkRTQVZFXHJcbn1cclxuXHJcbmV4cG9ydCBpbnRlcmZhY2UgSVJlcXVlc3Qge1xyXG4gIHVybDogc3RyaW5nO1xyXG4gIG1ldGhvZHR5cGU6IEVNZXRob2Q7XHJcbiAgcGFyYW1zPzogSHR0cFBhcmFtcztcclxuICBib2R5PzogYW55O1xyXG4gIHNlcnZlclNpZGVGaWx0ZXI/OiBib29sZWFuO1xyXG59XHJcblxyXG5leHBvcnQgaW50ZXJmYWNlIElSZXNwb25zZSB7XHJcbiAgX2VtYmVkZGVkOiBBcnJheTxhbnk+O1xyXG4gIGNvdW50OiBudW1iZXI7XHJcbiAgcGFnZVNpemU6IG51bWJlcjtcclxuICBjdXJyZW50UGFnZU51bWJlcjogbnVtYmVyO1xyXG4gIHN0YXJ0OiBudW1iZXI7XHJcbiAgdG90YWw6IG51bWJlcjtcclxuICBfbGlua3M6IGFueTtcclxufVxyXG5cclxuZXhwb3J0IGludGVyZmFjZSBJQWRkaXRpb25hbFBhcmFtcyB7XHJcbiAgZ3JpZElkOiBzdHJpbmc7XHJcbiAgdG90YWxDb3VudDogbnVtYmVyO1xyXG4gIHBhZ2VTaXplOiBudW1iZXI7XHJcbn1cclxuXHJcbmV4cG9ydCBlbnVtIEVNZXRob2Qge1xyXG4gIEdFVCxcclxuICBQT1NULFxyXG4gIFBBVENILFxyXG4gIFBVVCxcclxuICBERUxFVEVcclxufVxyXG5cclxuZXhwb3J0IGludGVyZmFjZSBPcmdoRW50aXR5IHtcclxuICBzaG9ydENvZGU6IHN0cmluZztcclxuICBsYWJlbDogc3RyaW5nO1xyXG4gIHZhbHVlOiBudW1iZXI7XHJcbn1cclxuXHJcbmV4cG9ydCBpbnRlcmZhY2UgQnV0dG9uIHtcclxuICByZWw6IHN0cmluZztcclxuICB0aXRsZTogc3RyaW5nO1xyXG4gIHR5cGU/OiBzdHJpbmc7XHJcbiAgZGlzYWJsZWQ/OiBib29sZWFuO1xyXG59XHJcblxyXG5leHBvcnQgaW50ZXJmYWNlIElEcm9wZG93bk9wdGlvbiB7XHJcbiAgbGFiZWw/OiBzdHJpbmc7IHZhbHVlOiBhbnk7IGljb25TcmM/OiBzdHJpbmdcclxufVxyXG5cclxuZXhwb3J0IGVudW0gRUZpZWxkc1R5cGUge1xyXG4gIGNvZGVMb29rdXAgPSAwLFxyXG4gIHVzZXJMb29rdXAgPSAxLFxyXG4gIGRyb3Bkb3duID0gMixcclxuICB0ZXh0SW5wdXQgPSAzLFxyXG4gIGR4Y0RhdGUgPSA0LFxyXG4gIGNoZWNrYm94ID0gNSxcclxuICB0ZXh0QXJlYSA9IDYsXHJcbiAgY3J1ZExvb2t1cCA9IDhcclxufVxyXG5cclxuZXhwb3J0IGludGVyZmFjZSBJQ29kZUxvb2t1cFByb3BlcnRpZXMgZXh0ZW5kcyBJRmllbGRzQmFzZVByb3BlcnRpZXMge1xyXG4gIGxvb2t1cFR5cGU6IEVMb29rdXBUeXBlLFxyXG4gIG1vZGU6IE1vZGUsXHJcbiAgZ3JpZE1vZGU6IEdyaWRNb2RlLFxyXG4gIGtleTogc3RyaW5nLFxyXG4gIGNvZGVSZXF1ZXN0OiBJUmVxdWVzdCxcclxuICBpc0FwcGx5Q2hhbmdlRXZlbnQ6Ym9vbGVhbixcclxuICBhdXRvc2VhcmNocmVxdWlyZWQ/OiBib29sZWFuLFxyXG4gIGFkZHJlcXVpcmVkPzogYm9vbGVhblxyXG59XHJcblxyXG5leHBvcnQgaW50ZXJmYWNlIElVc2VyTG9va3VwUHJvcGVydGllcyBleHRlbmRzIElGaWVsZHNCYXNlUHJvcGVydGllcyB7XHJcbiAgbG9va3VwVHlwZTogRUxvb2t1cFR5cGUsXHJcbiAgbW9kZTogTW9kZSxcclxuICBncmlkTW9kZTogR3JpZE1vZGUsXHJcbiAga2V5OiBzdHJpbmcsXHJcbiAgdXNlckxvb2t1cE9wdGlvbnM6QXJyYXk8RVVzZXJMb29rdXBPcHRpb25zPlxyXG59XHJcblxyXG5leHBvcnQgaW50ZXJmYWNlIElEcm9wZG93blByb3BlcnRpZXMgZXh0ZW5kcyBJRmllbGRzQmFzZVByb3BlcnRpZXMge1xyXG4gIHRoZW1lPzogc3RyaW5nLFxyXG4gIG11bHRpcGxlOiBib29sZWFuLFxyXG4gIG9wdGlvbnM6IElEcm9wZG93bk9wdGlvbltdLFxyXG4gIGRpc2FibGVSaXBwbGU/OiBib29sZWFuLFxyXG4gIGljb25Qb3NpdGlvbj86IHN0cmluZyxcclxuICB2aWV3VmFsdWU6IHN0cmluZyxcclxuICBtYXJnaW46IGFueSxcclxuICBpc0FwcGx5Q2hhbmdlRXZlbnQ6Ym9vbGVhblxyXG59XHJcblxyXG5leHBvcnQgaW50ZXJmYWNlIElDaGVja2JveFByb3BlcnRpZXMgZXh0ZW5kcyBJRmllbGRzQmFzZVByb3BlcnRpZXMge1xyXG4gIGlkOiBzdHJpbmcsXHJcbiAgdGhlbWU6IHN0cmluZyxcclxuICB2YWx1ZTogc3RyaW5nLFxyXG4gIGNoZWNrZWQ6IGJvb2xlYW4sXHJcbiAgYXJpYWxhYmVsbGVkYnk6c3RyaW5nLFxyXG4gIGRpc2FibGVSaXBwbGU6IGJvb2xlYW4sXHJcbiAgbGFiZWxQb3NpdGlvbjogc3RyaW5nLFxyXG4gIG1hcmdpbjogc3RyaW5nLFxyXG4gIHNpemU6IGFueTtcclxufVxyXG5cclxuZXhwb3J0IGludGVyZmFjZSBJVGV4dElucHV0UHJvcGVydGllcyBleHRlbmRzIElGaWVsZHNCYXNlUHJvcGVydGllcyB7XHJcbiAgcHJlZml4Pzogc3RyaW5nO1xyXG4gIHN1ZmZpeD86IHN0cmluZztcclxuICBwcmVmaXhJY29uU3JjPzogc3RyaW5nO1xyXG4gIHN1ZmZpeEljb25TcmM/OiBzdHJpbmc7XHJcbiAgdGhlbWU/OiBzdHJpbmc7XHJcbiAgbXVsdGlsaW5lOiBib29sZWFuO1xyXG4gIGludmFsaWQ/OiBib29sZWFuO1xyXG4gIGFzc2lzdGl2ZVRleHQ/OiBzdHJpbmc7XHJcbiAgbWFyZ2luPzogYW55O1xyXG4gIHNpemU/OiBzdHJpbmc7XHJcbiAgdHlwZT86IHN0cmluZztcclxufVxyXG5cclxuZXhwb3J0IGludGVyZmFjZSBJVGV4dEFyZWFJbnB1dFByb3BlcnRpZXMgZXh0ZW5kcyBJRmllbGRzQmFzZVByb3BlcnRpZXMge1xyXG4gIGlkOiBzdHJpbmc7XHJcbiAgYXV0b3NpemVNYXhSb3dzOiBudW1iZXI7XHJcbiAgYXV0b3NpemVNaW5Sb3dzOiBudW1iZXI7XHJcbiAgdGV4dGFyZWFBdXRvc2l6ZT86IGJvb2xlYW47XHJcbiAgdmFsdWU6IHN0cmluZztcclxuICBtYXhMZW5ndGg6IG51bWJlcjtcclxufVxyXG5cclxuZXhwb3J0IGludGVyZmFjZSBJRGF0ZVByb3BlcnRpZXMgZXh0ZW5kcyBJRmllbGRzQmFzZVByb3BlcnRpZXMge1xyXG4gIGZvcm1hdDogc3RyaW5nLFxyXG4gIHRoZW1lOiBzdHJpbmcsXHJcbiAgaWNvblNyYz86IHN0cmluZyxcclxuICBhc3Npc3RpdmVUZXh0Pzogc3RyaW5nLFxyXG4gIGludmFsaWQ6IGJvb2xlYW4sXHJcbiAgZGlzYWJsZVJpcHBsZTogYm9vbGVhbixcclxuICBtYXJnaW4/OiBzdHJpbmcsXHJcbiAgc2l6ZT86IHN0cmluZ1xyXG59XHJcblxyXG5cclxuZXhwb3J0IGludGVyZmFjZSBJRmllbGRzQmFzZVByb3BlcnRpZXMge1xyXG4gIGRpc2FibGVkOiBib29sZWFuLFxyXG4gIHJlYWRvbmx5OiBib29sZWFuLFxyXG4gIGxhYmVsOiBzdHJpbmcsXHJcbiAgc3R5bGU6IHN0cmluZyxcclxuICB2aXNpYmxlOiBib29sZWFuLFxyXG4gIHJlcXVpcmVkOiBib29sZWFuLFxyXG4gIG5hbWU6IHN0cmluZyxcclxuICB2YWx1ZVByb3BlcnR5OiBzdHJpbmcsXHJcbiAgZmllbGRUeXBlOiBFRmllbGRzVHlwZSxcclxuICBjb250cm9sQ2hhbmdlUmVxdWVzdD86IElSZXF1ZXN0XHJcbn1cclxuXHJcbmV4cG9ydCBpbnRlcmZhY2UgSUZvcm1VcGRhdGVFdmVudEZvcm1hdHtcclxuICBhY3Rpb246IEVBY3Rpb24sXHJcbiAgY29sdW1uczogTGlzdDxJRmllbGRzQmFzZVByb3BlcnRpZXM+LFxyXG4gIGRhdGE6IGFueSxcclxuICBjb250cm9sOiBhbnksXHJcbiAgZm9ybTogRm9ybUdyb3VwXHJcbiAgZXJyb3I6IHtpc0Vycm9yOiBmYWxzZSwgbXNnIDogXCJcIn07XHJcbn1cclxuIl19