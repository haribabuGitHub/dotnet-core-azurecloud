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
    FORMDIRTY: 14,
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiY29uZmlndXJhdGlvbi5tb2RlbC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2R4Yy1jbGFpbXMtbGliLyIsInNvdXJjZXMiOlsibGliL21vZGVscy9zdGFydHVwL2NvbmZpZ3VyYXRpb24ubW9kZWwudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7Ozs7QUFPQSw2QkFTQzs7O0lBUkMseUJBQWtDOztJQUNsQywwQkFBZ0I7O0lBQ2hCLG9DQUEwQjs7SUFDMUIsMkJBQWlCOztJQUNqQiwyQkFBeUI7O0lBQ3pCLDZCQUFzQzs7SUFDdEMsMkJBQW9DOztJQUNwQywyQkFBb0M7OztBQUl0QyxNQUFZLGNBQWM7SUFDeEIsU0FBUyxHQUFBO0lBQ1QsSUFBSSxHQUFBO0lBQ0osTUFBTSxHQUFBO0VBQ1A7Ozs7Ozs7O0FBRUQsNkJBS0M7OztJQUpDLGdDQUFvQzs7SUFDcEMsb0NBQXVCOztJQUN2QixrQ0FBcUI7O0lBQ3JCLDJCQUFtQjs7Ozs7QUFHckIsbUNBSUM7OztJQUhDLDZDQUFzQjs7SUFDdEIseUNBQWtCOztJQUNsQiwrQ0FBeUI7Ozs7O0FBRzNCLHVCQW1CQzs7O0lBbEJDLDBDQUFnQzs7SUFDaEMsa0NBQXdCOztJQUN4Qiw4QkFBbUI7O0lBQ25CLGdDQUFxQjs7SUFDckIsZ0NBQXFCOztJQUNyQixpQ0FBNkI7O0lBQzdCLDRCQUFpQjs7SUFDakIsOEJBQW1COztJQUNuQix1Q0FBNkI7O0lBQzdCLDhCQUFtQjs7SUFDbkIsd0NBQTZCOztJQUM3Qiw2Q0FBa0M7O0lBQ2xDLHNDQUEyQjs7SUFDM0IsbUNBQXdCOztJQUN4QixtQ0FBd0I7O0lBQ3hCLDZCQUFvQjs7SUFDcEIsa0NBQXlCOztJQUN6QixvQ0FBeUI7Ozs7O0FBRzNCLDRCQUVDOzs7SUFEQyx1Q0FBd0I7Ozs7O0FBRzFCLHVCQU1DOzs7SUFMQywyQkFBZ0I7O0lBQ2hCLDhCQUFtQjs7SUFDbkIsOEJBQW1COztJQUNuQixnQ0FBcUI7O0lBQ3JCLDhCQUFtQjs7Ozs7QUFHckIsdUJBRUM7OztJQURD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Yzs7SUFDZCx3Q0FBaUI7O0lBQ2pCLHlDQUFrQjs7SUFDbEIscUNBQWE7O0lBQ2IsOENBQXNCOztJQUN0QiwwQ0FBdUI7O0lBQ3ZCLHFEQUErQjs7Ozs7QUFHakMsNENBT0M7OztJQU5DLHdDQUFnQjs7SUFDaEIseUNBQXFDOztJQUNyQyxzQ0FBVTs7SUFDVix5Q0FBYTs7SUFDYixzQ0FBZTs7SUFDZix1Q0FBa0MiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBJQ29kZXMgfSBmcm9tICcuLi9sb29rdXAvbG9va3VwLm1vZGVsJztcclxuaW1wb3J0IHsgSHR0cFBhcmFtcyB9IGZyb20gJ0Bhbmd1bGFyL2NvbW1vbi9odHRwJztcclxuaW1wb3J0IHsgTGlzdCB9IGZyb20gJ2ltbXV0YWJsZSc7XHJcbmltcG9ydCB7IEVMb29rdXBUeXBlLCBNb2RlLCBHcmlkTW9kZSB9IGZyb20gJy4uL2xvb2t1cC9sb29rdXAnO1xyXG5pbXBvcnQgeyBGb3JtR3JvdXAgfSBmcm9tICdAYW5ndWxhci9mb3Jtcyc7XHJcbmltcG9ydCB7IEVVc2VyTG9va3VwT3B0aW9ucyB9IGZyb20gJy4uL2xvb2t1cC9sb29rdXAnXHJcblxyXG5leHBvcnQgaW50ZXJmYWNlIElDb25maWcge1xyXG4gIFNFUlZFUjogeyBba2V5OiBzdHJpbmddOiBzdHJpbmcgfTtcclxuICBUSU1FT1VUOiBzdHJpbmc7XHJcbiAgQVVUSEVOVElDQVRJT05LRVk6IHN0cmluZztcclxuICBIRUxQTElOSzogc3RyaW5nO1xyXG4gIFJFUVVJUkVEOiBSZXF1aXJlZEZvcm1hdDtcclxuICBCdXR0b25JY29uOiB7IFtrZXk6IHN0cmluZ106IHN0cmluZyB9O1xyXG4gIFNldHRpbmdzOiB7IFtrZXk6IHN0cmluZ106IHN0cmluZyB9O1xyXG4gIFJlc291cmNlOiB7IFtrZXk6IHN0cmluZ106IHN0cmluZyB9O1xyXG59XHJcblxyXG5cclxuZXhwb3J0IGVudW0gUmVxdWlyZWRGb3JtYXQge1xyXG4gIFVOREVSTElORSxcclxuICBTVEFSLFxyXG4gIEJPUkRFUlxyXG59XHJcblxyXG5leHBvcnQgaW50ZXJmYWNlIElGb3JtYXQge1xyXG4gIGFkZHJlc3NDb25maWc6IElBZGRyZXNzQXV0b2NvbXBsZXRlO1xyXG4gIGNvbW1vblZhbGlkYXRpb25zOiBhbnk7XHJcbiAgcmVnaW9uYWxGb3JtYXRzOiBhbnk7XHJcbiAgc2V0dGluZ3M6IElTZXR0aW5nO1xyXG59XHJcblxyXG5pbnRlcmZhY2UgSUFkZHJlc3NBdXRvY29tcGxldGUge1xyXG4gIGFwaVR5cGVWZW5kb3I6IElDb2RlcztcclxuICBtaW5MZW5ndGg6IG51bWJlcjtcclxuICB1c2VBdXRvQ29tcGxldGU6IGJvb2xlYW47XHJcbn1cclxuXHJcbmludGVyZmFjZSBJU2V0dGluZyB7XHJcbiAgYWxsb3dOb3RlQ2xhaW1hbnRMZXZlbDogYm9vbGVhbjtcclxuICBhbGxvd1NhdmVTdGF0ZTogYm9vbGVhbjtcclxuICBhdHRhY2htZW50OiBzdHJpbmc7XHJcbiAgYmFzZUN1cnJlbmN5OiBJQ29kZXM7XHJcbiAgYnVpbGRWZXJzaW9uOiBzdHJpbmc7XHJcbiAgZ2xvYmFsc2V0dGluZzogR2xvYmFsU2V0dGluZztcclxuICBncmlkVHlwZTogc3RyaW5nO1xyXG4gIGdzdG5MZW5ndGg6IHN0cmluZztcclxuICBpc0FsbG93Tm90aWZpY2F0aW9uOiBib29sZWFuO1xyXG4gIG1lbW9IZWlnaHQ6IHN0cmluZztcclxuICBub3RpZmljYXRpb25EdXJhdGlvbjogbnVtYmVyO1xyXG4gIG5vdGlmaWNhdGlvblBvcHVwRHVyYXRpb246IG51bWJlcjtcclxuICB0b2FzdGVyRGlzcGxheVRpbWU6IG51bWJlcjtcclxuICB0eXBlYWhlYWRFbnRpdHk6IHN0cmluZztcclxuICB0eXBlYWhlYWRPdGhlcnM6IG51bWJlcjtcclxuICB1c2VybG9jYWw6IElMb2NhbGVJO1xyXG4gIHV0aWxpdHlTZXR0aW5nOiBJVXRpbGl0eTtcclxuICB3aW5kb3dQb3B1cENvdW50OiBzdHJpbmc7XHJcbn1cclxuXHJcbmludGVyZmFjZSBHbG9iYWxTZXR0aW5nIHtcclxuICBpc0VudGl0eVJvbGVPbjogYm9vbGVhbjtcclxufVxyXG5cclxuaW50ZXJmYWNlIElMb2NhbGVJIHtcclxuICBjdWx0dXJlOiBzdHJpbmc7XHJcbiAgZGF0ZUZvcm1hdDogc3RyaW5nO1xyXG4gIGxhbmd1YWdlSWQ6IHN0cmluZztcclxuICBsYW5ndWFnZU5hbWU6IHN0cmluZztcclxuICB0aW1lRm9ybWF0OiBzdHJpbmc7XHJcbn1cclxuXHJcbmludGVyZmFjZSBJVXRpbGl0eSB7XHJcbiAgaXNOb1JlcXVpcmVkRmllbGQ6IGJvb2xlYW47XHJcbn1cclxuXHJcblxyXG5leHBvcnQgZW51bSBFQWN0aW9uIHtcclxuICBBREQsXHJcbiAgT05MT0FELFxyXG4gIE9OUkVBRFksXHJcbiAgUkVNT1ZFLFxyXG4gIFNFTEVDVCxcclxuICBDSEFOR0UsXHJcbiAgREVMRVRFLFxyXG4gIEJMVVIsXHJcbiAgRk9DVVMsXHJcbiAgUEFORUxPUEVOLFxyXG4gIEFVVE9DT01QTEVURUlOSVQsXHJcbiAgTk9TRUxFQ1RFRFJPVyxcclxuICBCRUZPUkVTQVZFLFxyXG4gIEVESVQsXHJcbiAgRk9STURJUlRZXHJcbn1cclxuXHJcbmV4cG9ydCBpbnRlcmZhY2UgSVJlcXVlc3Qge1xyXG4gIHVybDogc3RyaW5nO1xyXG4gIG1ldGhvZHR5cGU6IEVNZXRob2Q7XHJcbiAgcGFyYW1zPzogSHR0cFBhcmFtcztcclxuICBib2R5PzogYW55O1xyXG4gIHNlcnZlclNpZGVGaWx0ZXI/OiBib29sZWFuO1xyXG59XHJcblxyXG5leHBvcnQgaW50ZXJmYWNlIElSZXNwb25zZSB7XHJcbiAgX2VtYmVkZGVkOiBBcnJheTxhbnk+O1xyXG4gIGNvdW50OiBudW1iZXI7XHJcbiAgcGFnZVNpemU6IG51bWJlcjtcclxuICBjdXJyZW50UGFnZU51bWJlcjogbnVtYmVyO1xyXG4gIHN0YXJ0OiBudW1iZXI7XHJcbiAgdG90YWw6IG51bWJlcjtcclxuICBfbGlua3M6IGFueTtcclxufVxyXG5cclxuZXhwb3J0IGludGVyZmFjZSBJQWRkaXRpb25hbFBhcmFtcyB7XHJcbiAgZ3JpZElkOiBzdHJpbmc7XHJcbiAgdG90YWxDb3VudDogbnVtYmVyO1xyXG4gIHBhZ2VTaXplOiBudW1iZXI7XHJcbn1cclxuXHJcbmV4cG9ydCBlbnVtIEVNZXRob2Qge1xyXG4gIEdFVCxcclxuICBQT1NULFxyXG4gIFBBVENILFxyXG4gIFBVVCxcclxuICBERUxFVEVcclxufVxyXG5cclxuZXhwb3J0IGludGVyZmFjZSBPcmdoRW50aXR5IHtcclxuICBzaG9ydENvZGU6IHN0cmluZztcclxuICBsYWJlbDogc3RyaW5nO1xyXG4gIHZhbHVlOiBudW1iZXI7XHJcbn1cclxuXHJcbmV4cG9ydCBpbnRlcmZhY2UgQnV0dG9uIHtcclxuICByZWw6IHN0cmluZztcclxuICB0aXRsZTogc3RyaW5nO1xyXG4gIHR5cGU/OiBzdHJpbmc7XHJcbiAgZGlzYWJsZWQ/OiBib29sZWFuO1xyXG59XHJcblxyXG5leHBvcnQgaW50ZXJmYWNlIElEcm9wZG93bk9wdGlvbiB7XHJcbiAgbGFiZWw/OiBzdHJpbmc7IHZhbHVlOiBhbnk7IGljb25TcmM/OiBzdHJpbmdcclxufVxyXG5cclxuZXhwb3J0IGVudW0gRUZpZWxkc1R5cGUge1xyXG4gIGNvZGVMb29rdXAgPSAwLFxyXG4gIHVzZXJMb29rdXAgPSAxLFxyXG4gIGRyb3Bkb3duID0gMixcclxuICB0ZXh0SW5wdXQgPSAzLFxyXG4gIGR4Y0RhdGUgPSA0LFxyXG4gIGNoZWNrYm94ID0gNSxcclxuICB0ZXh0QXJlYSA9IDZcclxufVxyXG5cclxuZXhwb3J0IGludGVyZmFjZSBJQ29kZUxvb2t1cFByb3BlcnRpZXMgZXh0ZW5kcyBJRmllbGRzQmFzZVByb3BlcnRpZXMge1xyXG4gIGxvb2t1cFR5cGU6IEVMb29rdXBUeXBlLFxyXG4gIG1vZGU6IE1vZGUsXHJcbiAgZ3JpZE1vZGU6IEdyaWRNb2RlLFxyXG4gIGtleTogc3RyaW5nLFxyXG4gIGNvZGVSZXF1ZXN0OiBJUmVxdWVzdCxcclxuICBpc0FwcGx5Q2hhbmdlRXZlbnQ6Ym9vbGVhblxyXG59XHJcblxyXG5leHBvcnQgaW50ZXJmYWNlIElVc2VyTG9va3VwUHJvcGVydGllcyBleHRlbmRzIElGaWVsZHNCYXNlUHJvcGVydGllcyB7XHJcbiAgbG9va3VwVHlwZTogRUxvb2t1cFR5cGUsXHJcbiAgbW9kZTogTW9kZSxcclxuICBncmlkTW9kZTogR3JpZE1vZGUsXHJcbiAga2V5OiBzdHJpbmcsXHJcbiAgdXNlckxvb2t1cE9wdGlvbnM6QXJyYXk8RVVzZXJMb29rdXBPcHRpb25zPlxyXG59XHJcblxyXG5leHBvcnQgaW50ZXJmYWNlIElEcm9wZG93blByb3BlcnRpZXMgZXh0ZW5kcyBJRmllbGRzQmFzZVByb3BlcnRpZXMge1xyXG4gIHRoZW1lPzogc3RyaW5nLFxyXG4gIG11bHRpcGxlOiBib29sZWFuLFxyXG4gIG9wdGlvbnM6IElEcm9wZG93bk9wdGlvbltdLFxyXG4gIGRpc2FibGVSaXBwbGU/OiBib29sZWFuLFxyXG4gIGljb25Qb3NpdGlvbj86IHN0cmluZyxcclxuICB2aWV3VmFsdWU6IHN0cmluZyxcclxuICBtYXJnaW46IGFueSxcclxuICBpc0FwcGx5Q2hhbmdlRXZlbnQ6Ym9vbGVhblxyXG59XHJcblxyXG5leHBvcnQgaW50ZXJmYWNlIElDaGVja2JveFByb3BlcnRpZXMgZXh0ZW5kcyBJRmllbGRzQmFzZVByb3BlcnRpZXMge1xyXG4gIGlkOiBzdHJpbmcsXHJcbiAgdGhlbWU6IHN0cmluZyxcclxuICB2YWx1ZTogc3RyaW5nLFxyXG4gIGNoZWNrZWQ6IGJvb2xlYW4sXHJcbiAgYXJpYWxhYmVsbGVkYnk6c3RyaW5nLFxyXG4gIGRpc2FibGVSaXBwbGU6IGJvb2xlYW4sXHJcbiAgbGFiZWxQb3NpdGlvbjogc3RyaW5nLFxyXG4gIG1hcmdpbjogc3RyaW5nLFxyXG4gIHNpemU6IGFueTtcclxufVxyXG5cclxuZXhwb3J0IGludGVyZmFjZSBJVGV4dElucHV0UHJvcGVydGllcyBleHRlbmRzIElGaWVsZHNCYXNlUHJvcGVydGllcyB7XHJcbiAgcHJlZml4Pzogc3RyaW5nO1xyXG4gIHN1ZmZpeD86IHN0cmluZztcclxuICBwcmVmaXhJY29uU3JjPzogc3RyaW5nO1xyXG4gIHN1ZmZpeEljb25TcmM/OiBzdHJpbmc7XHJcbiAgdGhlbWU/OiBzdHJpbmc7XHJcbiAgbXVsdGlsaW5lOiBib29sZWFuO1xyXG4gIGludmFsaWQ/OiBib29sZWFuO1xyXG4gIGFzc2lzdGl2ZVRleHQ/OiBzdHJpbmc7XHJcbiAgbWFyZ2luPzogYW55O1xyXG4gIHNpemU/OiBzdHJpbmc7XHJcbiAgdHlwZT86IHN0cmluZztcclxufVxyXG5cclxuZXhwb3J0IGludGVyZmFjZSBJVGV4dEFyZWFJbnB1dFByb3BlcnRpZXMgZXh0ZW5kcyBJRmllbGRzQmFzZVByb3BlcnRpZXMge1xyXG4gIGlkOiBzdHJpbmc7XHJcbiAgYXV0b3NpemVNYXhSb3dzOiBudW1iZXI7XHJcbiAgYXV0b3NpemVNaW5Sb3dzOiBudW1iZXI7XHJcbiAgdGV4dGFyZWFBdXRvc2l6ZT86IGJvb2xlYW47XHJcbiAgdmFsdWU6IHN0cmluZztcclxufVxyXG5cclxuZXhwb3J0IGludGVyZmFjZSBJRGF0ZVByb3BlcnRpZXMgZXh0ZW5kcyBJRmllbGRzQmFzZVByb3BlcnRpZXMge1xyXG4gIGZvcm1hdDogc3RyaW5nLFxyXG4gIHRoZW1lOiBzdHJpbmcsXHJcbiAgaWNvblNyYz86IHN0cmluZyxcclxuICBhc3Npc3RpdmVUZXh0Pzogc3RyaW5nLFxyXG4gIGludmFsaWQ6IGJvb2xlYW4sXHJcbiAgZGlzYWJsZVJpcHBsZTogYm9vbGVhbixcclxuICBtYXJnaW4/OiBzdHJpbmcsXHJcbiAgc2l6ZT86IHN0cmluZ1xyXG59XHJcblxyXG5cclxuZXhwb3J0IGludGVyZmFjZSBJRmllbGRzQmFzZVByb3BlcnRpZXMge1xyXG4gIGRpc2FibGVkOiBib29sZWFuLFxyXG4gIHJlYWRvbmx5OiBib29sZWFuLFxyXG4gIGxhYmVsOiBzdHJpbmcsXHJcbiAgc3R5bGU6IHN0cmluZyxcclxuICB2aXNpYmxlOiBib29sZWFuLFxyXG4gIHJlcXVpcmVkOiBib29sZWFuLFxyXG4gIG5hbWU6IHN0cmluZyxcclxuICB2YWx1ZVByb3BlcnR5OiBzdHJpbmcsXHJcbiAgZmllbGRUeXBlOiBFRmllbGRzVHlwZSxcclxuICBjb250cm9sQ2hhbmdlUmVxdWVzdD86IElSZXF1ZXN0XHJcbn1cclxuXHJcbmV4cG9ydCBpbnRlcmZhY2UgSUZvcm1VcGRhdGVFdmVudEZvcm1hdHtcclxuICBhY3Rpb246IEVBY3Rpb24sXHJcbiAgY29sdW1uczogTGlzdDxJRmllbGRzQmFzZVByb3BlcnRpZXM+LFxyXG4gIGRhdGE6IGFueSxcclxuICBjb250cm9sOiBhbnksXHJcbiAgZm9ybTogRm9ybUdyb3VwXHJcbiAgZXJyb3I6IHtpc0Vycm9yOiBmYWxzZSwgbXNnIDogXCJcIn07XHJcbn1cclxuIl19