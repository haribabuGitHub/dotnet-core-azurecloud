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
};
export { EFieldsType };
EFieldsType[EFieldsType.codeLookup] = 'codeLookup';
EFieldsType[EFieldsType.userLookup] = 'userLookup';
EFieldsType[EFieldsType.dropdown] = 'dropdown';
EFieldsType[EFieldsType.textInput] = 'textInput';
EFieldsType[EFieldsType.dxcDate] = 'dxcDate';
EFieldsType[EFieldsType.checkbox] = 'checkbox';
EFieldsType[EFieldsType.textArea] = 'textArea';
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiY29uZmlndXJhdGlvbi5tb2RlbC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2R4Yy1jbGFpbXMtbGliLyIsInNvdXJjZXMiOlsibGliL21vZGVscy9zdGFydHVwL2NvbmZpZ3VyYXRpb24ubW9kZWwudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7Ozs7QUFPQSw2QkFTQzs7O0lBUkMseUJBQWtDOztJQUNsQywwQkFBZ0I7O0lBQ2hCLG9DQUEwQjs7SUFDMUIsMkJBQWlCOztJQUNqQiwyQkFBeUI7O0lBQ3pCLDZCQUFzQzs7SUFDdEMsMkJBQW9DOztJQUNwQywyQkFBb0M7OztBQUl0QyxNQUFZLGNBQWM7SUFDeEIsU0FBUyxHQUFBO0lBQ1QsSUFBSSxHQUFBO0lBQ0osTUFBTSxHQUFBO0VBQ1A7Ozs7Ozs7O0FBRUQsNkJBS0M7OztJQUpDLGdDQUFvQzs7SUFDcEMsb0NBQXVCOztJQUN2QixrQ0FBcUI7O0lBQ3JCLDJCQUFtQjs7Ozs7QUFHckIsbUNBSUM7OztJQUhDLDZDQUFzQjs7SUFDdEIseUNBQWtCOztJQUNsQiwrQ0FBeUI7Ozs7O0FBRzNCLHVCQW1CQzs7O0lBbEJDLDBDQUFnQzs7SUFDaEMsa0NBQXdCOztJQUN4Qiw4QkFBbUI7O0lBQ25CLGdDQUFxQjs7SUFDckIsZ0NBQXFCOztJQUNyQixpQ0FBNkI7O0lBQzdCLDRCQUFpQjs7SUFDakIsOEJBQW1COztJQUNuQix1Q0FBNkI7O0lBQzdCLDhCQUFtQjs7SUFDbkIsd0NBQTZCOztJQUM3Qiw2Q0FBa0M7O0lBQ2xDLHNDQUEyQjs7SUFDM0IsbUNBQXdCOztJQUN4QixtQ0FBd0I7O0lBQ3hCLDZCQUFvQjs7SUFDcEIsa0NBQXlCOztJQUN6QixvQ0FBeUI7Ozs7O0FBRzNCLDRCQUVDOzs7SUFEQyx1Q0FBd0I7Ozs7O0FBRzFCLHVCQU1DOzs7SUFMQywyQkFBZ0I7O0lBQ2hCLDhCQUFtQjs7SUFDbkIsOEJBQW1COztJQUNuQixnQ0FBcUI7O0lBQ3JCLDhCQUFtQjs7Ozs7QUFHckIsdUJBRUM7OztJQURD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Q0FBa0I7O0lBQ2xCLHNDQUFjOztJQUNkLHNDQUFjOztJQUNkLHdDQUFpQjs7SUFDakIseUNBQWtCOztJQUNsQixxQ0FBYTs7SUFDYiw4Q0FBc0I7O0lBQ3RCLDBDQUF1Qjs7SUFDdkIscURBQStCOzs7OztBQUdqQyw0Q0FPQzs7O0lBTkMsd0NBQWdCOztJQUNoQix5Q0FBcUM7O0lBQ3JDLHNDQUFVOztJQUNWLHlDQUFhOztJQUNiLHNDQUFlOztJQUNmLHVDQUFrQyIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IElDb2RlcyB9IGZyb20gJy4uL2xvb2t1cC9sb29rdXAubW9kZWwnO1xyXG5pbXBvcnQgeyBIdHRwUGFyYW1zIH0gZnJvbSAnQGFuZ3VsYXIvY29tbW9uL2h0dHAnO1xyXG5pbXBvcnQgeyBMaXN0IH0gZnJvbSAnaW1tdXRhYmxlJztcclxuaW1wb3J0IHsgRUxvb2t1cFR5cGUsIE1vZGUsIEdyaWRNb2RlIH0gZnJvbSAnLi4vbG9va3VwL2xvb2t1cCc7XHJcbmltcG9ydCB7IEZvcm1Hcm91cCB9IGZyb20gJ0Bhbmd1bGFyL2Zvcm1zJztcclxuaW1wb3J0IHsgRVVzZXJMb29rdXBPcHRpb25zIH0gZnJvbSAnLi4vbG9va3VwL2xvb2t1cCdcclxuXHJcbmV4cG9ydCBpbnRlcmZhY2UgSUNvbmZpZyB7XHJcbiAgU0VSVkVSOiB7IFtrZXk6IHN0cmluZ106IHN0cmluZyB9O1xyXG4gIFRJTUVPVVQ6IHN0cmluZztcclxuICBBVVRIRU5USUNBVElPTktFWTogc3RyaW5nO1xyXG4gIEhFTFBMSU5LOiBzdHJpbmc7XHJcbiAgUkVRVUlSRUQ6IFJlcXVpcmVkRm9ybWF0O1xyXG4gIEJ1dHRvbkljb246IHsgW2tleTogc3RyaW5nXTogc3RyaW5nIH07XHJcbiAgU2V0dGluZ3M6IHsgW2tleTogc3RyaW5nXTogc3RyaW5nIH07XHJcbiAgUmVzb3VyY2U6IHsgW2tleTogc3RyaW5nXTogc3RyaW5nIH07XHJcbn1cclxuXHJcblxyXG5leHBvcnQgZW51bSBSZXF1aXJlZEZvcm1hdCB7XHJcbiAgVU5ERVJMSU5FLFxyXG4gIFNUQVIsXHJcbiAgQk9SREVSXHJcbn1cclxuXHJcbmV4cG9ydCBpbnRlcmZhY2UgSUZvcm1hdCB7XHJcbiAgYWRkcmVzc0NvbmZpZzogSUFkZHJlc3NBdXRvY29tcGxldGU7XHJcbiAgY29tbW9uVmFsaWRhdGlvbnM6IGFueTtcclxuICByZWdpb25hbEZvcm1hdHM6IGFueTtcclxuICBzZXR0aW5nczogSVNldHRpbmc7XHJcbn1cclxuXHJcbmludGVyZmFjZSBJQWRkcmVzc0F1dG9jb21wbGV0ZSB7XHJcbiAgYXBpVHlwZVZlbmRvcjogSUNvZGVzO1xyXG4gIG1pbkxlbmd0aDogbnVtYmVyO1xyXG4gIHVzZUF1dG9Db21wbGV0ZTogYm9vbGVhbjtcclxufVxyXG5cclxuaW50ZXJmYWNlIElTZXR0aW5nIHtcclxuICBhbGxvd05vdGVDbGFpbWFudExldmVsOiBib29sZWFuO1xyXG4gIGFsbG93U2F2ZVN0YXRlOiBib29sZWFuO1xyXG4gIGF0dGFjaG1lbnQ6IHN0cmluZztcclxuICBiYXNlQ3VycmVuY3k6IElDb2RlcztcclxuICBidWlsZFZlcnNpb246IHN0cmluZztcclxuICBnbG9iYWxzZXR0aW5nOiBHbG9iYWxTZXR0aW5nO1xyXG4gIGdyaWRUeXBlOiBzdHJpbmc7XHJcbiAgZ3N0bkxlbmd0aDogc3RyaW5nO1xyXG4gIGlzQWxsb3dOb3RpZmljYXRpb246IGJvb2xlYW47XHJcbiAgbWVtb0hlaWdodDogc3RyaW5nO1xyXG4gIG5vdGlmaWNhdGlvbkR1cmF0aW9uOiBudW1iZXI7XHJcbiAgbm90aWZpY2F0aW9uUG9wdXBEdXJhdGlvbjogbnVtYmVyO1xyXG4gIHRvYXN0ZXJEaXNwbGF5VGltZTogbnVtYmVyO1xyXG4gIHR5cGVhaGVhZEVudGl0eTogc3RyaW5nO1xyXG4gIHR5cGVhaGVhZE90aGVyczogbnVtYmVyO1xyXG4gIHVzZXJsb2NhbDogSUxvY2FsZUk7XHJcbiAgdXRpbGl0eVNldHRpbmc6IElVdGlsaXR5O1xyXG4gIHdpbmRvd1BvcHVwQ291bnQ6IHN0cmluZztcclxufVxyXG5cclxuaW50ZXJmYWNlIEdsb2JhbFNldHRpbmcge1xyXG4gIGlzRW50aXR5Um9sZU9uOiBib29sZWFuO1xyXG59XHJcblxyXG5pbnRlcmZhY2UgSUxvY2FsZUkge1xyXG4gIGN1bHR1cmU6IHN0cmluZztcclxuICBkYXRlRm9ybWF0OiBzdHJpbmc7XHJcbiAgbGFuZ3VhZ2VJZDogc3RyaW5nO1xyXG4gIGxhbmd1YWdlTmFtZTogc3RyaW5nO1xyXG4gIHRpbWVGb3JtYXQ6IHN0cmluZztcclxufVxyXG5cclxuaW50ZXJmYWNlIElVdGlsaXR5IHtcclxuICBpc05vUmVxdWlyZWRGaWVsZDogYm9vbGVhbjtcclxufVxyXG5cclxuXHJcbmV4cG9ydCBlbnVtIEVBY3Rpb24ge1xyXG4gIEFERCxcclxuICBPTkxPQUQsXHJcbiAgT05SRUFEWSxcclxuICBSRU1PVkUsXHJcbiAgU0VMRUNULFxyXG4gIENIQU5HRSxcclxuICBERUxFVEUsXHJcbiAgQkxVUixcclxuICBGT0NVUyxcclxuICBQQU5FTE9QRU4sXHJcbiAgQVVUT0NPTVBMRVRFSU5JVCxcclxuICBOT1NFTEVDVEVEUk9XLFxyXG4gIEJFRk9SRVNBVkUsXHJcbiAgRURJVCxcclxuICBDTEVBUixcclxuICBGT1JNRElSVFlcclxufVxyXG5cclxuZXhwb3J0IGludGVyZmFjZSBJUmVxdWVzdCB7XHJcbiAgdXJsOiBzdHJpbmc7XHJcbiAgbWV0aG9kdHlwZTogRU1ldGhvZDtcclxuICBwYXJhbXM/OiBIdHRwUGFyYW1zO1xyXG4gIGJvZHk/OiBhbnk7XHJcbiAgc2VydmVyU2lkZUZpbHRlcj86IGJvb2xlYW47XHJcbn1cclxuXHJcbmV4cG9ydCBpbnRlcmZhY2UgSVJlc3BvbnNlIHtcclxuICBfZW1iZWRkZWQ6IEFycmF5PGFueT47XHJcbiAgY291bnQ6IG51bWJlcjtcclxuICBwYWdlU2l6ZTogbnVtYmVyO1xyXG4gIGN1cnJlbnRQYWdlTnVtYmVyOiBudW1iZXI7XHJcbiAgc3RhcnQ6IG51bWJlcjtcclxuICB0b3RhbDogbnVtYmVyO1xyXG4gIF9saW5rczogYW55O1xyXG59XHJcblxyXG5leHBvcnQgaW50ZXJmYWNlIElBZGRpdGlvbmFsUGFyYW1zIHtcclxuICBncmlkSWQ6IHN0cmluZztcclxuICB0b3RhbENvdW50OiBudW1iZXI7XHJcbiAgcGFnZVNpemU6IG51bWJlcjtcclxufVxyXG5cclxuZXhwb3J0IGVudW0gRU1ldGhvZCB7XHJcbiAgR0VULFxyXG4gIFBPU1QsXHJcbiAgUEFUQ0gsXHJcbiAgUFVULFxyXG4gIERFTEVURVxyXG59XHJcblxyXG5leHBvcnQgaW50ZXJmYWNlIE9yZ2hFbnRpdHkge1xyXG4gIHNob3J0Q29kZTogc3RyaW5nO1xyXG4gIGxhYmVsOiBzdHJpbmc7XHJcbiAgdmFsdWU6IG51bWJlcjtcclxufVxyXG5cclxuZXhwb3J0IGludGVyZmFjZSBCdXR0b24ge1xyXG4gIHJlbDogc3RyaW5nO1xyXG4gIHRpdGxlOiBzdHJpbmc7XHJcbiAgdHlwZT86IHN0cmluZztcclxuICBkaXNhYmxlZD86IGJvb2xlYW47XHJcbn1cclxuXHJcbmV4cG9ydCBpbnRlcmZhY2UgSURyb3Bkb3duT3B0aW9uIHtcclxuICBsYWJlbD86IHN0cmluZzsgdmFsdWU6IGFueTsgaWNvblNyYz86IHN0cmluZ1xyXG59XHJcblxyXG5leHBvcnQgZW51bSBFRmllbGRzVHlwZSB7XHJcbiAgY29kZUxvb2t1cCA9IDAsXHJcbiAgdXNlckxvb2t1cCA9IDEsXHJcbiAgZHJvcGRvd24gPSAyLFxyXG4gIHRleHRJbnB1dCA9IDMsXHJcbiAgZHhjRGF0ZSA9IDQsXHJcbiAgY2hlY2tib3ggPSA1LFxyXG4gIHRleHRBcmVhID0gNlxyXG59XHJcblxyXG5leHBvcnQgaW50ZXJmYWNlIElDb2RlTG9va3VwUHJvcGVydGllcyBleHRlbmRzIElGaWVsZHNCYXNlUHJvcGVydGllcyB7XHJcbiAgbG9va3VwVHlwZTogRUxvb2t1cFR5cGUsXHJcbiAgbW9kZTogTW9kZSxcclxuICBncmlkTW9kZTogR3JpZE1vZGUsXHJcbiAga2V5OiBzdHJpbmcsXHJcbiAgY29kZVJlcXVlc3Q6IElSZXF1ZXN0LFxyXG4gIGlzQXBwbHlDaGFuZ2VFdmVudDpib29sZWFuXHJcbn1cclxuXHJcbmV4cG9ydCBpbnRlcmZhY2UgSVVzZXJMb29rdXBQcm9wZXJ0aWVzIGV4dGVuZHMgSUZpZWxkc0Jhc2VQcm9wZXJ0aWVzIHtcclxuICBsb29rdXBUeXBlOiBFTG9va3VwVHlwZSxcclxuICBtb2RlOiBNb2RlLFxyXG4gIGdyaWRNb2RlOiBHcmlkTW9kZSxcclxuICBrZXk6IHN0cmluZyxcclxuICB1c2VyTG9va3VwT3B0aW9uczpBcnJheTxFVXNlckxvb2t1cE9wdGlvbnM+XHJcbn1cclxuXHJcbmV4cG9ydCBpbnRlcmZhY2UgSURyb3Bkb3duUHJvcGVydGllcyBleHRlbmRzIElGaWVsZHNCYXNlUHJvcGVydGllcyB7XHJcbiAgdGhlbWU/OiBzdHJpbmcsXHJcbiAgbXVsdGlwbGU6IGJvb2xlYW4sXHJcbiAgb3B0aW9uczogSURyb3Bkb3duT3B0aW9uW10sXHJcbiAgZGlzYWJsZVJpcHBsZT86IGJvb2xlYW4sXHJcbiAgaWNvblBvc2l0aW9uPzogc3RyaW5nLFxyXG4gIHZpZXdWYWx1ZTogc3RyaW5nLFxyXG4gIG1hcmdpbjogYW55LFxyXG4gIGlzQXBwbHlDaGFuZ2VFdmVudDpib29sZWFuXHJcbn1cclxuXHJcbmV4cG9ydCBpbnRlcmZhY2UgSUNoZWNrYm94UHJvcGVydGllcyBleHRlbmRzIElGaWVsZHNCYXNlUHJvcGVydGllcyB7XHJcbiAgaWQ6IHN0cmluZyxcclxuICB0aGVtZTogc3RyaW5nLFxyXG4gIHZhbHVlOiBzdHJpbmcsXHJcbiAgY2hlY2tlZDogYm9vbGVhbixcclxuICBhcmlhbGFiZWxsZWRieTpzdHJpbmcsXHJcbiAgZGlzYWJsZVJpcHBsZTogYm9vbGVhbixcclxuICBsYWJlbFBvc2l0aW9uOiBzdHJpbmcsXHJcbiAgbWFyZ2luOiBzdHJpbmcsXHJcbiAgc2l6ZTogYW55O1xyXG59XHJcblxyXG5leHBvcnQgaW50ZXJmYWNlIElUZXh0SW5wdXRQcm9wZXJ0aWVzIGV4dGVuZHMgSUZpZWxkc0Jhc2VQcm9wZXJ0aWVzIHtcclxuICBwcmVmaXg/OiBzdHJpbmc7XHJcbiAgc3VmZml4Pzogc3RyaW5nO1xyXG4gIHByZWZpeEljb25TcmM/OiBzdHJpbmc7XHJcbiAgc3VmZml4SWNvblNyYz86IHN0cmluZztcclxuICB0aGVtZT86IHN0cmluZztcclxuICBtdWx0aWxpbmU6IGJvb2xlYW47XHJcbiAgaW52YWxpZD86IGJvb2xlYW47XHJcbiAgYXNzaXN0aXZlVGV4dD86IHN0cmluZztcclxuICBtYXJnaW4/OiBhbnk7XHJcbiAgc2l6ZT86IHN0cmluZztcclxuICB0eXBlPzogc3RyaW5nO1xyXG59XHJcblxyXG5leHBvcnQgaW50ZXJmYWNlIElUZXh0QXJlYUlucHV0UHJvcGVydGllcyBleHRlbmRzIElGaWVsZHNCYXNlUHJvcGVydGllcyB7XHJcbiAgaWQ6IHN0cmluZztcclxuICBhdXRvc2l6ZU1heFJvd3M6IG51bWJlcjtcclxuICBhdXRvc2l6ZU1pblJvd3M6IG51bWJlcjtcclxuICB0ZXh0YXJlYUF1dG9zaXplPzogYm9vbGVhbjtcclxuICB2YWx1ZTogc3RyaW5nO1xyXG4gIG1heExlbmd0aDogbnVtYmVyO1xyXG59XHJcblxyXG5leHBvcnQgaW50ZXJmYWNlIElEYXRlUHJvcGVydGllcyBleHRlbmRzIElGaWVsZHNCYXNlUHJvcGVydGllcyB7XHJcbiAgZm9ybWF0OiBzdHJpbmcsXHJcbiAgdGhlbWU6IHN0cmluZyxcclxuICBpY29uU3JjPzogc3RyaW5nLFxyXG4gIGFzc2lzdGl2ZVRleHQ/OiBzdHJpbmcsXHJcbiAgaW52YWxpZDogYm9vbGVhbixcclxuICBkaXNhYmxlUmlwcGxlOiBib29sZWFuLFxyXG4gIG1hcmdpbj86IHN0cmluZyxcclxuICBzaXplPzogc3RyaW5nXHJcbn1cclxuXHJcblxyXG5leHBvcnQgaW50ZXJmYWNlIElGaWVsZHNCYXNlUHJvcGVydGllcyB7XHJcbiAgZGlzYWJsZWQ6IGJvb2xlYW4sXHJcbiAgcmVhZG9ubHk6IGJvb2xlYW4sXHJcbiAgbGFiZWw6IHN0cmluZyxcclxuICBzdHlsZTogc3RyaW5nLFxyXG4gIHZpc2libGU6IGJvb2xlYW4sXHJcbiAgcmVxdWlyZWQ6IGJvb2xlYW4sXHJcbiAgbmFtZTogc3RyaW5nLFxyXG4gIHZhbHVlUHJvcGVydHk6IHN0cmluZyxcclxuICBmaWVsZFR5cGU6IEVGaWVsZHNUeXBlLFxyXG4gIGNvbnRyb2xDaGFuZ2VSZXF1ZXN0PzogSVJlcXVlc3RcclxufVxyXG5cclxuZXhwb3J0IGludGVyZmFjZSBJRm9ybVVwZGF0ZUV2ZW50Rm9ybWF0e1xyXG4gIGFjdGlvbjogRUFjdGlvbixcclxuICBjb2x1bW5zOiBMaXN0PElGaWVsZHNCYXNlUHJvcGVydGllcz4sXHJcbiAgZGF0YTogYW55LFxyXG4gIGNvbnRyb2w6IGFueSxcclxuICBmb3JtOiBGb3JtR3JvdXBcclxuICBlcnJvcjoge2lzRXJyb3I6IGZhbHNlLCBtc2cgOiBcIlwifTtcclxufVxyXG4iXX0=