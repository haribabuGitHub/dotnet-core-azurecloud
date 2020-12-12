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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiY29uZmlndXJhdGlvbi5tb2RlbC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2R4Yy1jbGFpbXMtbGliLyIsInNvdXJjZXMiOlsibGliL21vZGVscy9zdGFydHVwL2NvbmZpZ3VyYXRpb24ubW9kZWwudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7Ozs7QUFPQSw2QkFTQzs7O0lBUkMseUJBQWtDOztJQUNsQywwQkFBZ0I7O0lBQ2hCLG9DQUEwQjs7SUFDMUIsMkJBQWlCOztJQUNqQiwyQkFBeUI7O0lBQ3pCLDZCQUFzQzs7SUFDdEMsMkJBQW9DOztJQUNwQywyQkFBb0M7OztBQUl0QyxNQUFZLGNBQWM7SUFDeEIsU0FBUyxHQUFBO0lBQ1QsSUFBSSxHQUFBO0lBQ0osTUFBTSxHQUFBO0VBQ1A7Ozs7Ozs7O0FBRUQsNkJBS0M7OztJQUpDLGdDQUFvQzs7SUFDcEMsb0NBQXVCOztJQUN2QixrQ0FBcUI7O0lBQ3JCLDJCQUFtQjs7Ozs7QUFHckIsbUNBSUM7OztJQUhDLDZDQUFzQjs7SUFDdEIseUNBQWtCOztJQUNsQiwrQ0FBeUI7Ozs7O0FBRzNCLHVCQW1CQzs7O0lBbEJDLDBDQUFnQzs7SUFDaEMsa0NBQXdCOztJQUN4Qiw4QkFBbUI7O0lBQ25CLGdDQUFxQjs7SUFDckIsZ0NBQXFCOztJQUNyQixpQ0FBNkI7O0lBQzdCLDRCQUFpQjs7SUFDakIsOEJBQW1COztJQUNuQix1Q0FBNkI7O0lBQzdCLDhCQUFtQjs7SUFDbkIsd0NBQTZCOztJQUM3Qiw2Q0FBa0M7O0lBQ2xDLHNDQUEyQjs7SUFDM0IsbUNBQXdCOztJQUN4QixtQ0FBd0I7O0lBQ3hCLDZCQUFvQjs7SUFDcEIsa0NBQXlCOztJQUN6QixvQ0FBeUI7Ozs7O0FBRzNCLDRCQUVDOzs7SUFEQyx1Q0FBd0I7Ozs7O0FBRzFCLHVCQU1DOzs7SUFMQywyQkFBZ0I7O0lBQ2hCLDhCQUFtQjs7SUFDbkIsOEJBQW1COztJQUNuQixnQ0FBcUI7O0lBQ3JCLDhCQUFtQjs7Ozs7QUFHckIsdUJBRUM7OztJQURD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dkIsaUNBQWdCOztJQUNoQiwrQkFBYTs7Ozs7QUFJZiwyQ0FXQzs7O0lBVkMseUNBQWtCOztJQUNsQix5Q0FBa0I7O0lBQ2xCLHNDQUFjOztJQUNkLHNDQUFjOztJQUNkLHdDQUFpQjs7SUFDakIseUNBQWtCOztJQUNsQixxQ0FBYTs7SUFDYiw4Q0FBc0I7O0lBQ3RCLDBDQUF1Qjs7SUFDdkIscURBQStCOzs7OztBQUdqQyw0Q0FPQzs7O0lBTkMsd0NBQWdCOztJQUNoQix5Q0FBcUM7O0lBQ3JDLHNDQUFVOztJQUNWLHlDQUFhOztJQUNiLHNDQUFlOztJQUNmLHVDQUFrQyIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IElDb2RlcyB9IGZyb20gJy4uL2xvb2t1cC9sb29rdXAubW9kZWwnO1xyXG5pbXBvcnQgeyBIdHRwUGFyYW1zIH0gZnJvbSAnQGFuZ3VsYXIvY29tbW9uL2h0dHAnO1xyXG5pbXBvcnQgeyBMaXN0IH0gZnJvbSAnaW1tdXRhYmxlJztcclxuaW1wb3J0IHsgRUxvb2t1cFR5cGUsIE1vZGUsIEdyaWRNb2RlIH0gZnJvbSAnLi4vbG9va3VwL2xvb2t1cCc7XHJcbmltcG9ydCB7IEZvcm1Hcm91cCB9IGZyb20gJ0Bhbmd1bGFyL2Zvcm1zJztcclxuaW1wb3J0IHsgRVVzZXJMb29rdXBPcHRpb25zIH0gZnJvbSAnLi4vbG9va3VwL2xvb2t1cCdcclxuXHJcbmV4cG9ydCBpbnRlcmZhY2UgSUNvbmZpZyB7XHJcbiAgU0VSVkVSOiB7IFtrZXk6IHN0cmluZ106IHN0cmluZyB9O1xyXG4gIFRJTUVPVVQ6IHN0cmluZztcclxuICBBVVRIRU5USUNBVElPTktFWTogc3RyaW5nO1xyXG4gIEhFTFBMSU5LOiBzdHJpbmc7XHJcbiAgUkVRVUlSRUQ6IFJlcXVpcmVkRm9ybWF0O1xyXG4gIEJ1dHRvbkljb246IHsgW2tleTogc3RyaW5nXTogc3RyaW5nIH07XHJcbiAgU2V0dGluZ3M6IHsgW2tleTogc3RyaW5nXTogc3RyaW5nIH07XHJcbiAgUmVzb3VyY2U6IHsgW2tleTogc3RyaW5nXTogc3RyaW5nIH07XHJcbn1cclxuXHJcblxyXG5leHBvcnQgZW51bSBSZXF1aXJlZEZvcm1hdCB7XHJcbiAgVU5ERVJMSU5FLFxyXG4gIFNUQVIsXHJcbiAgQk9SREVSXHJcbn1cclxuXHJcbmV4cG9ydCBpbnRlcmZhY2UgSUZvcm1hdCB7XHJcbiAgYWRkcmVzc0NvbmZpZzogSUFkZHJlc3NBdXRvY29tcGxldGU7XHJcbiAgY29tbW9uVmFsaWRhdGlvbnM6IGFueTtcclxuICByZWdpb25hbEZvcm1hdHM6IGFueTtcclxuICBzZXR0aW5nczogSVNldHRpbmc7XHJcbn1cclxuXHJcbmludGVyZmFjZSBJQWRkcmVzc0F1dG9jb21wbGV0ZSB7XHJcbiAgYXBpVHlwZVZlbmRvcjogSUNvZGVzO1xyXG4gIG1pbkxlbmd0aDogbnVtYmVyO1xyXG4gIHVzZUF1dG9Db21wbGV0ZTogYm9vbGVhbjtcclxufVxyXG5cclxuaW50ZXJmYWNlIElTZXR0aW5nIHtcclxuICBhbGxvd05vdGVDbGFpbWFudExldmVsOiBib29sZWFuO1xyXG4gIGFsbG93U2F2ZVN0YXRlOiBib29sZWFuO1xyXG4gIGF0dGFjaG1lbnQ6IHN0cmluZztcclxuICBiYXNlQ3VycmVuY3k6IElDb2RlcztcclxuICBidWlsZFZlcnNpb246IHN0cmluZztcclxuICBnbG9iYWxzZXR0aW5nOiBHbG9iYWxTZXR0aW5nO1xyXG4gIGdyaWRUeXBlOiBzdHJpbmc7XHJcbiAgZ3N0bkxlbmd0aDogc3RyaW5nO1xyXG4gIGlzQWxsb3dOb3RpZmljYXRpb246IGJvb2xlYW47XHJcbiAgbWVtb0hlaWdodDogc3RyaW5nO1xyXG4gIG5vdGlmaWNhdGlvbkR1cmF0aW9uOiBudW1iZXI7XHJcbiAgbm90aWZpY2F0aW9uUG9wdXBEdXJhdGlvbjogbnVtYmVyO1xyXG4gIHRvYXN0ZXJEaXNwbGF5VGltZTogbnVtYmVyO1xyXG4gIHR5cGVhaGVhZEVudGl0eTogc3RyaW5nO1xyXG4gIHR5cGVhaGVhZE90aGVyczogbnVtYmVyO1xyXG4gIHVzZXJsb2NhbDogSUxvY2FsZUk7XHJcbiAgdXRpbGl0eVNldHRpbmc6IElVdGlsaXR5O1xyXG4gIHdpbmRvd1BvcHVwQ291bnQ6IHN0cmluZztcclxufVxyXG5cclxuaW50ZXJmYWNlIEdsb2JhbFNldHRpbmcge1xyXG4gIGlzRW50aXR5Um9sZU9uOiBib29sZWFuO1xyXG59XHJcblxyXG5pbnRlcmZhY2UgSUxvY2FsZUkge1xyXG4gIGN1bHR1cmU6IHN0cmluZztcclxuICBkYXRlRm9ybWF0OiBzdHJpbmc7XHJcbiAgbGFuZ3VhZ2VJZDogc3RyaW5nO1xyXG4gIGxhbmd1YWdlTmFtZTogc3RyaW5nO1xyXG4gIHRpbWVGb3JtYXQ6IHN0cmluZztcclxufVxyXG5cclxuaW50ZXJmYWNlIElVdGlsaXR5IHtcclxuICBpc05vUmVxdWlyZWRGaWVsZDogYm9vbGVhbjtcclxufVxyXG5cclxuXHJcbmV4cG9ydCBlbnVtIEVBY3Rpb24ge1xyXG4gIEFERCxcclxuICBPTkxPQUQsXHJcbiAgT05SRUFEWSxcclxuICBSRU1PVkUsXHJcbiAgU0VMRUNULFxyXG4gIENIQU5HRSxcclxuICBERUxFVEUsXHJcbiAgQkxVUixcclxuICBGT0NVUyxcclxuICBQQU5FTE9QRU4sXHJcbiAgQVVUT0NPTVBMRVRFSU5JVCxcclxuICBOT1NFTEVDVEVEUk9XLFxyXG4gIEJFRk9SRVNBVkUsXHJcbiAgRURJVCxcclxuICBDTEVBUixcclxuICBGT1JNRElSVFksXHJcbiAgREVMRVRFQU5EU0FWRVxyXG59XHJcblxyXG5leHBvcnQgaW50ZXJmYWNlIElSZXF1ZXN0IHtcclxuICB1cmw6IHN0cmluZztcclxuICBtZXRob2R0eXBlOiBFTWV0aG9kO1xyXG4gIHBhcmFtcz86IEh0dHBQYXJhbXM7XHJcbiAgYm9keT86IGFueTtcclxuICBzZXJ2ZXJTaWRlRmlsdGVyPzogYm9vbGVhbjtcclxufVxyXG5cclxuZXhwb3J0IGludGVyZmFjZSBJUmVzcG9uc2Uge1xyXG4gIF9lbWJlZGRlZDogQXJyYXk8YW55PjtcclxuICBjb3VudDogbnVtYmVyO1xyXG4gIHBhZ2VTaXplOiBudW1iZXI7XHJcbiAgY3VycmVudFBhZ2VOdW1iZXI6IG51bWJlcjtcclxuICBzdGFydDogbnVtYmVyO1xyXG4gIHRvdGFsOiBudW1iZXI7XHJcbiAgX2xpbmtzOiBhbnk7XHJcbn1cclxuXHJcbmV4cG9ydCBpbnRlcmZhY2UgSUFkZGl0aW9uYWxQYXJhbXMge1xyXG4gIGdyaWRJZDogc3RyaW5nO1xyXG4gIHRvdGFsQ291bnQ6IG51bWJlcjtcclxuICBwYWdlU2l6ZTogbnVtYmVyO1xyXG59XHJcblxyXG5leHBvcnQgZW51bSBFTWV0aG9kIHtcclxuICBHRVQsXHJcbiAgUE9TVCxcclxuICBQQVRDSCxcclxuICBQVVQsXHJcbiAgREVMRVRFXHJcbn1cclxuXHJcbmV4cG9ydCBpbnRlcmZhY2UgT3JnaEVudGl0eSB7XHJcbiAgc2hvcnRDb2RlOiBzdHJpbmc7XHJcbiAgbGFiZWw6IHN0cmluZztcclxuICB2YWx1ZTogbnVtYmVyO1xyXG59XHJcblxyXG5leHBvcnQgaW50ZXJmYWNlIEJ1dHRvbiB7XHJcbiAgcmVsOiBzdHJpbmc7XHJcbiAgdGl0bGU6IHN0cmluZztcclxuICB0eXBlPzogc3RyaW5nO1xyXG4gIGRpc2FibGVkPzogYm9vbGVhbjtcclxufVxyXG5cclxuZXhwb3J0IGludGVyZmFjZSBJRHJvcGRvd25PcHRpb24ge1xyXG4gIGxhYmVsPzogc3RyaW5nOyB2YWx1ZTogYW55OyBpY29uU3JjPzogc3RyaW5nXHJcbn1cclxuXHJcbmV4cG9ydCBlbnVtIEVGaWVsZHNUeXBlIHtcclxuICBjb2RlTG9va3VwID0gMCxcclxuICB1c2VyTG9va3VwID0gMSxcclxuICBkcm9wZG93biA9IDIsXHJcbiAgdGV4dElucHV0ID0gMyxcclxuICBkeGNEYXRlID0gNCxcclxuICBjaGVja2JveCA9IDUsXHJcbiAgdGV4dEFyZWEgPSA2LFxyXG4gIGNydWRMb29rdXAgPSA4XHJcbn1cclxuXHJcbmV4cG9ydCBpbnRlcmZhY2UgSUNvZGVMb29rdXBQcm9wZXJ0aWVzIGV4dGVuZHMgSUZpZWxkc0Jhc2VQcm9wZXJ0aWVzIHtcclxuICBsb29rdXBUeXBlOiBFTG9va3VwVHlwZSxcclxuICBtb2RlOiBNb2RlLFxyXG4gIGdyaWRNb2RlOiBHcmlkTW9kZSxcclxuICBrZXk6IHN0cmluZyxcclxuICBjb2RlUmVxdWVzdDogSVJlcXVlc3QsXHJcbiAgaXNBcHBseUNoYW5nZUV2ZW50OmJvb2xlYW4sXHJcbiAgYXV0b3NlYXJjaHJlcXVpcmVkPzogYm9vbGVhbixcclxuICBhZGRyZXF1aXJlZD86IGJvb2xlYW5cclxufVxyXG5cclxuZXhwb3J0IGludGVyZmFjZSBJVXNlckxvb2t1cFByb3BlcnRpZXMgZXh0ZW5kcyBJRmllbGRzQmFzZVByb3BlcnRpZXMge1xyXG4gIGxvb2t1cFR5cGU6IEVMb29rdXBUeXBlLFxyXG4gIG1vZGU6IE1vZGUsXHJcbiAgZ3JpZE1vZGU6IEdyaWRNb2RlLFxyXG4gIGtleTogc3RyaW5nLFxyXG4gIHVzZXJMb29rdXBPcHRpb25zOkFycmF5PEVVc2VyTG9va3VwT3B0aW9ucz5cclxufVxyXG5cclxuZXhwb3J0IGludGVyZmFjZSBJRHJvcGRvd25Qcm9wZXJ0aWVzIGV4dGVuZHMgSUZpZWxkc0Jhc2VQcm9wZXJ0aWVzIHtcclxuICB0aGVtZT86IHN0cmluZyxcclxuICBtdWx0aXBsZTogYm9vbGVhbixcclxuICBvcHRpb25zOiBJRHJvcGRvd25PcHRpb25bXSxcclxuICBkaXNhYmxlUmlwcGxlPzogYm9vbGVhbixcclxuICBpY29uUG9zaXRpb24/OiBzdHJpbmcsXHJcbiAgdmlld1ZhbHVlOiBzdHJpbmcsXHJcbiAgbWFyZ2luOiBhbnksXHJcbiAgaXNBcHBseUNoYW5nZUV2ZW50OmJvb2xlYW5cclxufVxyXG5cclxuZXhwb3J0IGludGVyZmFjZSBJQ2hlY2tib3hQcm9wZXJ0aWVzIGV4dGVuZHMgSUZpZWxkc0Jhc2VQcm9wZXJ0aWVzIHtcclxuICBpZDogc3RyaW5nLFxyXG4gIHRoZW1lOiBzdHJpbmcsXHJcbiAgdmFsdWU6IHN0cmluZyxcclxuICBjaGVja2VkOiBib29sZWFuLFxyXG4gIGFyaWFsYWJlbGxlZGJ5OnN0cmluZyxcclxuICBkaXNhYmxlUmlwcGxlOiBib29sZWFuLFxyXG4gIGxhYmVsUG9zaXRpb246IHN0cmluZyxcclxuICBtYXJnaW46IHN0cmluZyxcclxuICBzaXplOiBhbnk7XHJcbn1cclxuXHJcbmV4cG9ydCBpbnRlcmZhY2UgSVRleHRJbnB1dFByb3BlcnRpZXMgZXh0ZW5kcyBJRmllbGRzQmFzZVByb3BlcnRpZXMge1xyXG4gIHByZWZpeD86IHN0cmluZztcclxuICBzdWZmaXg/OiBzdHJpbmc7XHJcbiAgcHJlZml4SWNvblNyYz86IHN0cmluZztcclxuICBzdWZmaXhJY29uU3JjPzogc3RyaW5nO1xyXG4gIHRoZW1lPzogc3RyaW5nO1xyXG4gIG11bHRpbGluZTogYm9vbGVhbjtcclxuICBpbnZhbGlkPzogYm9vbGVhbjtcclxuICBhc3Npc3RpdmVUZXh0Pzogc3RyaW5nO1xyXG4gIG1hcmdpbj86IGFueTtcclxuICBzaXplPzogc3RyaW5nO1xyXG4gIHR5cGU/OiBzdHJpbmc7XHJcbn1cclxuXHJcbmV4cG9ydCBpbnRlcmZhY2UgSVRleHRBcmVhSW5wdXRQcm9wZXJ0aWVzIGV4dGVuZHMgSUZpZWxkc0Jhc2VQcm9wZXJ0aWVzIHtcclxuICBpZDogc3RyaW5nO1xyXG4gIGF1dG9zaXplTWF4Um93czogbnVtYmVyO1xyXG4gIGF1dG9zaXplTWluUm93czogbnVtYmVyO1xyXG4gIHRleHRhcmVhQXV0b3NpemU/OiBib29sZWFuO1xyXG4gIHZhbHVlOiBzdHJpbmc7XHJcbiAgbWF4TGVuZ3RoOiBudW1iZXI7XHJcbn1cclxuXHJcbmV4cG9ydCBpbnRlcmZhY2UgSURhdGVQcm9wZXJ0aWVzIGV4dGVuZHMgSUZpZWxkc0Jhc2VQcm9wZXJ0aWVzIHtcclxuICBmb3JtYXQ6IHN0cmluZyxcclxuICB0aGVtZTogc3RyaW5nLFxyXG4gIGljb25TcmM/OiBzdHJpbmcsXHJcbiAgYXNzaXN0aXZlVGV4dD86IHN0cmluZyxcclxuICBpbnZhbGlkOiBib29sZWFuLFxyXG4gIGRpc2FibGVSaXBwbGU6IGJvb2xlYW4sXHJcbiAgbWFyZ2luPzogc3RyaW5nLFxyXG4gIHNpemU/OiBzdHJpbmdcclxufVxyXG5cclxuXHJcbmV4cG9ydCBpbnRlcmZhY2UgSUZpZWxkc0Jhc2VQcm9wZXJ0aWVzIHtcclxuICBkaXNhYmxlZDogYm9vbGVhbixcclxuICByZWFkb25seTogYm9vbGVhbixcclxuICBsYWJlbDogc3RyaW5nLFxyXG4gIHN0eWxlOiBzdHJpbmcsXHJcbiAgdmlzaWJsZTogYm9vbGVhbixcclxuICByZXF1aXJlZDogYm9vbGVhbixcclxuICBuYW1lOiBzdHJpbmcsXHJcbiAgdmFsdWVQcm9wZXJ0eTogc3RyaW5nLFxyXG4gIGZpZWxkVHlwZTogRUZpZWxkc1R5cGUsXHJcbiAgY29udHJvbENoYW5nZVJlcXVlc3Q/OiBJUmVxdWVzdFxyXG59XHJcblxyXG5leHBvcnQgaW50ZXJmYWNlIElGb3JtVXBkYXRlRXZlbnRGb3JtYXR7XHJcbiAgYWN0aW9uOiBFQWN0aW9uLFxyXG4gIGNvbHVtbnM6IExpc3Q8SUZpZWxkc0Jhc2VQcm9wZXJ0aWVzPixcclxuICBkYXRhOiBhbnksXHJcbiAgY29udHJvbDogYW55LFxyXG4gIGZvcm06IEZvcm1Hcm91cFxyXG4gIGVycm9yOiB7aXNFcnJvcjogZmFsc2UsIG1zZyA6IFwiXCJ9O1xyXG59XHJcbiJdfQ==