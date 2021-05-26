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
/** @enum {number} */
const ViewMode = {
    NONE: 0,
    TAB: 1,
    ACCORDIAN: 2,
};
export { ViewMode };
ViewMode[ViewMode.NONE] = 'NONE';
ViewMode[ViewMode.TAB] = 'TAB';
ViewMode[ViewMode.ACCORDIAN] = 'ACCORDIAN';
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
    ONRENDER: 17,
    ONCLOSEPOPUP: 18,
    CHECKED: 19,
    UNCHECKED: 20,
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
EAction[EAction.ONRENDER] = 'ONRENDER';
EAction[EAction.ONCLOSEPOPUP] = 'ONCLOSEPOPUP';
EAction[EAction.CHECKED] = 'CHECKED';
EAction[EAction.UNCHECKED] = 'UNCHECKED';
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
    /** @type {?|undefined} */
    IRequest.prototype.headers;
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
    IDropdownOption.prototype.fieldname;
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
    orghLookup: 7,
    crudLookup: 8,
    supplementalGrid: 9,
};
export { EFieldsType };
EFieldsType[EFieldsType.codeLookup] = 'codeLookup';
EFieldsType[EFieldsType.userLookup] = 'userLookup';
EFieldsType[EFieldsType.dropdown] = 'dropdown';
EFieldsType[EFieldsType.textInput] = 'textInput';
EFieldsType[EFieldsType.dxcDate] = 'dxcDate';
EFieldsType[EFieldsType.checkbox] = 'checkbox';
EFieldsType[EFieldsType.textArea] = 'textArea';
EFieldsType[EFieldsType.orghLookup] = 'orghLookup';
EFieldsType[EFieldsType.crudLookup] = 'crudLookup';
EFieldsType[EFieldsType.supplementalGrid] = 'supplementalGrid';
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
    /** @type {?|undefined} */
    ICodeLookupProperties.prototype.isApplyChangeEvent;
    /** @type {?|undefined} */
    ICodeLookupProperties.prototype.autosearchrequired;
    /** @type {?|undefined} */
    ICodeLookupProperties.prototype.addrequired;
    /** @type {?|undefined} */
    ICodeLookupProperties.prototype.supplementalgridstateRequest;
    /** @type {?|undefined} */
    ICodeLookupProperties.prototype.allowServerFilter;
    /** @type {?|undefined} */
    ICodeLookupProperties.prototype.minimumColumns;
    /** @type {?|undefined} */
    ICodeLookupProperties.prototype.maximumColumns;
}
/**
 * @record
 */
export function IOrghLookupProperties() { }
if (false) {
    /** @type {?} */
    IOrghLookupProperties.prototype.lookupType;
    /** @type {?} */
    IOrghLookupProperties.prototype.removeiconarialabel;
    /** @type {?} */
    IOrghLookupProperties.prototype.mode;
    /** @type {?} */
    IOrghLookupProperties.prototype.gridMode;
    /** @type {?} */
    IOrghLookupProperties.prototype.key;
    /** @type {?} */
    IOrghLookupProperties.prototype.topnode;
    /** @type {?} */
    IOrghLookupProperties.prototype.treerequest;
    /** @type {?} */
    IOrghLookupProperties.prototype.orghStateRequest;
    /** @type {?} */
    IOrghLookupProperties.prototype.orghresourceRequest;
    /** @type {?|undefined} */
    IOrghLookupProperties.prototype.level;
    /** @type {?|undefined} */
    IOrghLookupProperties.prototype.isApplyChangeEvent;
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
    /** @type {?} */
    ITextInputProperties.prototype.columnSize;
}
/**
 * @record
 */
export function ITextAreaInputProperties() { }
if (false) {
    /** @type {?} */
    ITextAreaInputProperties.prototype.id;
    /** @type {?} */
    ITextAreaInputProperties.prototype.columnSize;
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiY29uZmlndXJhdGlvbi5tb2RlbC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2R4Yy1jbGFpbXMtbGliLyIsInNvdXJjZXMiOlsibGliL21vZGVscy9zdGFydHVwL2NvbmZpZ3VyYXRpb24ubW9kZWwudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7Ozs7QUFPQSw2QkFVQzs7O0lBVEMseUJBQWtDOztJQUNsQywwQkFBZ0I7O0lBQ2hCLG9DQUEwQjs7SUFDMUIsMkJBQWlCOztJQUNqQiwyQkFBeUI7O0lBQ3pCLDZCQUFzQzs7SUFDdEMsMkJBQW9DOztJQUNwQywyQkFBb0M7O0lBQ3BDLGlDQUEwRTs7O0FBSTVFLE1BQVksY0FBYztJQUN4QixTQUFTLEdBQUE7SUFDVCxJQUFJLEdBQUE7SUFDSixNQUFNLEdBQUE7RUFDUDs7Ozs7O0FBRUQsTUFBYSxRQUFRO0lBQ2pCLElBQUksR0FBSTtJQUNSLEdBQUcsR0FBSTtJQUNQLFNBQVMsR0FBSTtFQUNoQjs7Ozs7Ozs7QUFFRCw2QkFLQzs7O0lBSkMsZ0NBQW9DOztJQUNwQyxvQ0FBdUI7O0lBQ3ZCLGtDQUFxQjs7SUFDckIsMkJBQW1COzs7OztBQUdyQixtQ0FJQzs7O0lBSEMsNkNBQXNCOztJQUN0Qix5Q0FBa0I7O0lBQ2xCLCtDQUF5Qjs7Ozs7QUFHM0IsdUJBbUJDOzs7SUFsQkMsMENBQWdDOztJQUNoQyxrQ0FBd0I7O0lBQ3hCLDhCQUFtQjs7SUFDbkIsZ0NBQXFCOztJQUNyQixnQ0FBcUI7O0lBQ3JCLGlDQUE2Qjs7SUFDN0IsNEJBQWlCOztJQUNqQiw4QkFBbUI7O0lBQ25CLHVDQUE2Qjs7SUFDN0IsOEJBQW1COztJQUNuQix3Q0FBNkI7O0lBQzdCLDZDQUFrQzs7SUFDbEMsc0NBQTJCOztJQUMzQixtQ0FBd0I7O0lBQ3hCLG1DQUF3Qjs7SUFDeEIsNkJBQW9COztJQUNwQixrQ0FBeUI7O0lBQ3pCLG9DQUF5Qjs7Ozs7QUFHM0IsNEJBRUM7OztJQURDLHVDQUF3Qjs7Ozs7QUFHMUIsdUJBTUM7OztJQUxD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QUFpQjs7SUFDakIsNkNBQXVCOztJQUN2Qiw0Q0FBdUI7O0lBQ3ZCLDRDQUFzQjs7SUFDdEIscUNBQWU7O0lBQ2YsbUNBQVU7Ozs7O0FBR1osMENBYUM7OztJQVpDLHNDQUFnQjs7SUFDaEIsc0NBQWdCOztJQUNoQiw2Q0FBdUI7O0lBQ3ZCLDZDQUF1Qjs7SUFDdkIscUNBQWU7O0lBQ2YseUNBQW1COztJQUNuQix1Q0FBa0I7O0lBQ2xCLDZDQUF1Qjs7SUFDdkIsc0NBQWE7O0lBQ2Isb0NBQWM7O0lBQ2Qsb0NBQWM7O0lBQ2QsMENBQW1COzs7OztBQUdyQiw4Q0FRQzs7O0lBUEMsc0NBQVc7O0lBQ1gsOENBQW1COztJQUNuQixtREFBd0I7O0lBQ3hCLG1EQUF3Qjs7SUFDeEIsb0RBQTJCOztJQUMzQix5Q0FBYzs7SUFDZCw2Q0FBa0I7Ozs7O0FBR3BCLHFDQVNDOzs7SUFSQyxpQ0FBZTs7SUFDZixnQ0FBYzs7SUFDZCxrQ0FBaUI7O0lBQ2pCLHdDQUF1Qjs7SUFDdkIsa0NBQWlCOztJQUNqQix3Q0FBdUI7O0lBQ3ZCLGlDQUFnQjs7SUFDaEIsK0JBQWE7Ozs7O0FBSWYsMkNBV0M7OztJQVZDLHlDQUFrQjs7SUFDbEIseUNBQWtCOztJQUNsQixzQ0FBYzs7SUFDZCxzQ0FBYzs7SUFDZCx3Q0FBaUI7O0lBQ2pCLHlDQUFrQjs7SUFDbEIscUNBQWE7O0lBQ2IsOENBQXNCOztJQUN0QiwwQ0FBdUI7O0lBQ3ZCLHFEQUErQjs7Ozs7QUFHakMsNENBT0M7OztJQU5DLHdDQUFnQjs7SUFDaEIseUNBQWE7O0lBQ2Isc0NBQVU7O0lBQ1YseUNBQWE7O0lBQ2Isc0NBQWU7O0lBQ2YsdUNBQW1DIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgSUNvZGVzIH0gZnJvbSAnLi4vbG9va3VwL2xvb2t1cC5tb2RlbCc7XHJcbmltcG9ydCB7IEh0dHBQYXJhbXMsIEh0dHBIZWFkZXJzIH0gZnJvbSAnQGFuZ3VsYXIvY29tbW9uL2h0dHAnO1xyXG5pbXBvcnQgeyBMaXN0IH0gZnJvbSAnaW1tdXRhYmxlJztcclxuaW1wb3J0IHsgRUxvb2t1cFR5cGUsIE1vZGUsIEdyaWRNb2RlIH0gZnJvbSAnLi4vbG9va3VwL2xvb2t1cCc7XHJcbmltcG9ydCB7IEZvcm1Hcm91cCB9IGZyb20gJ0Bhbmd1bGFyL2Zvcm1zJztcclxuaW1wb3J0IHsgRVVzZXJMb29rdXBPcHRpb25zIH0gZnJvbSAnLi4vbG9va3VwL2xvb2t1cCdcclxuXHJcbmV4cG9ydCBpbnRlcmZhY2UgSUNvbmZpZyB7XHJcbiAgU0VSVkVSOiB7IFtrZXk6IHN0cmluZ106IHN0cmluZyB9O1xyXG4gIFRJTUVPVVQ6IHN0cmluZztcclxuICBBVVRIRU5USUNBVElPTktFWTogc3RyaW5nO1xyXG4gIEhFTFBMSU5LOiBzdHJpbmc7XHJcbiAgUkVRVUlSRUQ6IFJlcXVpcmVkRm9ybWF0O1xyXG4gIEJ1dHRvbkljb246IHsgW2tleTogc3RyaW5nXTogc3RyaW5nIH07XHJcbiAgU2V0dGluZ3M6IHsgW2tleTogc3RyaW5nXTogc3RyaW5nIH07XHJcbiAgUmVzb3VyY2U6IHsgW2tleTogc3RyaW5nXTogc3RyaW5nIH07XHJcbiAgR2xvYmFsUmVzb3VyY2U/OiB7IFtrZXk6IHN0cmluZ106IHsgZGVzY3JpcHRpb246IHN0cmluZywgdHlwZTogc3RyaW5nIH0gfTtcclxufVxyXG5cclxuXHJcbmV4cG9ydCBlbnVtIFJlcXVpcmVkRm9ybWF0IHtcclxuICBVTkRFUkxJTkUsXHJcbiAgU1RBUixcclxuICBCT1JERVJcclxufVxyXG5cclxuZXhwb3J0ICBlbnVtIFZpZXdNb2RlIHtcclxuICAgIE5PTkUgPSAwLFxyXG4gICAgVEFCID0gMSxcclxuICAgIEFDQ09SRElBTiA9IDJcclxufVxyXG5cclxuZXhwb3J0IGludGVyZmFjZSBJRm9ybWF0IHtcclxuICBhZGRyZXNzQ29uZmlnOiBJQWRkcmVzc0F1dG9jb21wbGV0ZTtcclxuICBjb21tb25WYWxpZGF0aW9uczogYW55O1xyXG4gIHJlZ2lvbmFsRm9ybWF0czogYW55O1xyXG4gIHNldHRpbmdzOiBJU2V0dGluZztcclxufVxyXG5cclxuaW50ZXJmYWNlIElBZGRyZXNzQXV0b2NvbXBsZXRlIHtcclxuICBhcGlUeXBlVmVuZG9yOiBJQ29kZXM7XHJcbiAgbWluTGVuZ3RoOiBudW1iZXI7XHJcbiAgdXNlQXV0b0NvbXBsZXRlOiBib29sZWFuO1xyXG59XHJcblxyXG5pbnRlcmZhY2UgSVNldHRpbmcge1xyXG4gIGFsbG93Tm90ZUNsYWltYW50TGV2ZWw6IGJvb2xlYW47XHJcbiAgYWxsb3dTYXZlU3RhdGU6IGJvb2xlYW47XHJcbiAgYXR0YWNobWVudDogc3RyaW5nO1xyXG4gIGJhc2VDdXJyZW5jeTogSUNvZGVzO1xyXG4gIGJ1aWxkVmVyc2lvbjogc3RyaW5nO1xyXG4gIGdsb2JhbHNldHRpbmc6IEdsb2JhbFNldHRpbmc7XHJcbiAgZ3JpZFR5cGU6IHN0cmluZztcclxuICBnc3RuTGVuZ3RoOiBzdHJpbmc7XHJcbiAgaXNBbGxvd05vdGlmaWNhdGlvbjogYm9vbGVhbjtcclxuICBtZW1vSGVpZ2h0OiBzdHJpbmc7XHJcbiAgbm90aWZpY2F0aW9uRHVyYXRpb246IG51bWJlcjtcclxuICBub3RpZmljYXRpb25Qb3B1cER1cmF0aW9uOiBudW1iZXI7XHJcbiAgdG9hc3RlckRpc3BsYXlUaW1lOiBudW1iZXI7XHJcbiAgdHlwZWFoZWFkRW50aXR5OiBzdHJpbmc7XHJcbiAgdHlwZWFoZWFkT3RoZXJzOiBudW1iZXI7XHJcbiAgdXNlcmxvY2FsOiBJTG9jYWxlSTtcclxuICB1dGlsaXR5U2V0dGluZzogSVV0aWxpdHk7XHJcbiAgd2luZG93UG9wdXBDb3VudDogc3RyaW5nO1xyXG59XHJcblxyXG5pbnRlcmZhY2UgR2xvYmFsU2V0dGluZyB7XHJcbiAgaXNFbnRpdHlSb2xlT246IGJvb2xlYW47XHJcbn1cclxuXHJcbmludGVyZmFjZSBJTG9jYWxlSSB7XHJcbiAgY3VsdHVyZTogc3RyaW5nO1xyXG4gIGRhdGVGb3JtYXQ6IHN0cmluZztcclxuICBsYW5ndWFnZUlkOiBzdHJpbmc7XHJcbiAgbGFuZ3VhZ2VOYW1lOiBzdHJpbmc7XHJcbiAgdGltZUZvcm1hdDogc3RyaW5nO1xyXG59XHJcblxyXG5pbnRlcmZhY2UgSVV0aWxpdHkge1xyXG4gIGlzTm9SZXF1aXJlZEZpZWxkOiBib29sZWFuO1xyXG59XHJcblxyXG5cclxuZXhwb3J0IGVudW0gRUFjdGlvbiB7XHJcbiAgQURELFxyXG4gIE9OTE9BRCxcclxuICBPTlJFQURZLFxyXG4gIFJFTU9WRSxcclxuICBTRUxFQ1QsXHJcbiAgQ0hBTkdFLFxyXG4gIERFTEVURSxcclxuICBCTFVSLFxyXG4gIEZPQ1VTLFxyXG4gIFBBTkVMT1BFTixcclxuICBBVVRPQ09NUExFVEVJTklULFxyXG4gIE5PU0VMRUNURURST1csXHJcbiAgQkVGT1JFU0FWRSxcclxuICBFRElULFxyXG4gIENMRUFSLFxyXG4gIEZPUk1ESVJUWSxcclxuICBERUxFVEVBTkRTQVZFLFxyXG4gIE9OUkVOREVSLFxyXG4gIE9OQ0xPU0VQT1BVUCxcclxuICBDSEVDS0VELFxyXG4gIFVOQ0hFQ0tFRFxyXG59XHJcblxyXG5leHBvcnQgaW50ZXJmYWNlIElSZXF1ZXN0IHtcclxuICB1cmw6IHN0cmluZztcclxuICBtZXRob2R0eXBlOiBFTWV0aG9kO1xyXG4gIHBhcmFtcz86IEh0dHBQYXJhbXM7XHJcbiAgYm9keT86IGFueTtcclxuICBzZXJ2ZXJTaWRlRmlsdGVyPzogYm9vbGVhbjtcclxuICBoZWFkZXJzPzogSHR0cEhlYWRlcnM7XHJcbn1cclxuXHJcbmV4cG9ydCBpbnRlcmZhY2UgSVJlc3BvbnNlIHtcclxuICBfZW1iZWRkZWQ6IEFycmF5PGFueT47XHJcbiAgY291bnQ6IG51bWJlcjtcclxuICBwYWdlU2l6ZTogbnVtYmVyO1xyXG4gIGN1cnJlbnRQYWdlTnVtYmVyOiBudW1iZXI7XHJcbiAgc3RhcnQ6IG51bWJlcjtcclxuICB0b3RhbDogbnVtYmVyO1xyXG4gIF9saW5rczogYW55O1xyXG59XHJcblxyXG5leHBvcnQgaW50ZXJmYWNlIElBZGRpdGlvbmFsUGFyYW1zIHtcclxuICBncmlkSWQ6IHN0cmluZztcclxuICB0b3RhbENvdW50OiBudW1iZXI7XHJcbiAgcGFnZVNpemU6IG51bWJlcjtcclxufVxyXG5cclxuZXhwb3J0IGVudW0gRU1ldGhvZCB7XHJcbiAgR0VULFxyXG4gIFBPU1QsXHJcbiAgUEFUQ0gsXHJcbiAgUFVULFxyXG4gIERFTEVURVxyXG59XHJcblxyXG5leHBvcnQgaW50ZXJmYWNlIE9yZ2hFbnRpdHkge1xyXG4gIHNob3J0Q29kZTogc3RyaW5nO1xyXG4gIGxhYmVsOiBzdHJpbmc7XHJcbiAgdmFsdWU6IG51bWJlcjtcclxufVxyXG5cclxuZXhwb3J0IGludGVyZmFjZSBCdXR0b24ge1xyXG4gIHJlbDogc3RyaW5nO1xyXG4gIHRpdGxlOiBzdHJpbmc7XHJcbiAgdHlwZT86IHN0cmluZztcclxuICBkaXNhYmxlZD86IGJvb2xlYW47XHJcbn1cclxuXHJcbmV4cG9ydCBpbnRlcmZhY2UgSURyb3Bkb3duT3B0aW9uIHtcclxuICBsYWJlbD86IHN0cmluZzsgdmFsdWU6IGFueTsgZmllbGRuYW1lPzogYW55OyBpY29uU3JjPzogc3RyaW5nIFxyXG59XHJcblxyXG5leHBvcnQgZW51bSBFRmllbGRzVHlwZSB7XHJcbiAgY29kZUxvb2t1cCA9IDAsXHJcbiAgdXNlckxvb2t1cCA9IDEsXHJcbiAgZHJvcGRvd24gPSAyLFxyXG4gIHRleHRJbnB1dCA9IDMsXHJcbiAgZHhjRGF0ZSA9IDQsXHJcbiAgY2hlY2tib3ggPSA1LFxyXG4gIHRleHRBcmVhID0gNixcclxuICBvcmdoTG9va3VwID0gNyxcclxuICBjcnVkTG9va3VwID0gOCxcclxuICBzdXBwbGVtZW50YWxHcmlkID0gOVxyXG59XHJcblxyXG5leHBvcnQgaW50ZXJmYWNlIElDb2RlTG9va3VwUHJvcGVydGllcyBleHRlbmRzIElGaWVsZHNCYXNlUHJvcGVydGllcyB7XHJcbiAgbG9va3VwVHlwZTogRUxvb2t1cFR5cGUsXHJcbiAgbW9kZTogTW9kZSxcclxuICBncmlkTW9kZTogR3JpZE1vZGUsXHJcbiAga2V5OiBzdHJpbmcsXHJcbiAgY29kZVJlcXVlc3Q6IElSZXF1ZXN0LFxyXG4gIGlzQXBwbHlDaGFuZ2VFdmVudD86IGJvb2xlYW4sXHJcbiAgYXV0b3NlYXJjaHJlcXVpcmVkPzogYm9vbGVhbixcclxuICBhZGRyZXF1aXJlZD86IGJvb2xlYW4sXHJcbiAgc3VwcGxlbWVudGFsZ3JpZHN0YXRlUmVxdWVzdD86IElSZXF1ZXN0LFxyXG4gIGFsbG93U2VydmVyRmlsdGVyPzogYm9vbGVhbixcclxuICBtaW5pbXVtQ29sdW1ucz86IG51bWJlcixcclxuICBtYXhpbXVtQ29sdW1ucz86IG51bWJlclxyXG4gIFxyXG59XHJcblxyXG5leHBvcnQgaW50ZXJmYWNlIElPcmdoTG9va3VwUHJvcGVydGllcyBleHRlbmRzIElGaWVsZHNCYXNlUHJvcGVydGllcyB7XHJcbiAgbG9va3VwVHlwZTogRUxvb2t1cFR5cGUsXHJcbiAgcmVtb3ZlaWNvbmFyaWFsYWJlbDogc3RyaW5nLFxyXG4gIG1vZGU6IE1vZGUsXHJcbiAgZ3JpZE1vZGU6IEdyaWRNb2RlLFxyXG4gIGtleTogc3RyaW5nLFxyXG4gIHRvcG5vZGU6IGFueSxcclxuICB0cmVlcmVxdWVzdDogSVJlcXVlc3QsXHJcbiAgb3JnaFN0YXRlUmVxdWVzdDogSVJlcXVlc3QsXHJcbiAgb3JnaHJlc291cmNlUmVxdWVzdDogSVJlcXVlc3QsXHJcbiAgbGV2ZWw/OiBzdHJpbmcsXHJcbiAgaXNBcHBseUNoYW5nZUV2ZW50PzogYm9vbGVhblxyXG59XHJcblxyXG5leHBvcnQgaW50ZXJmYWNlIElVc2VyTG9va3VwUHJvcGVydGllcyBleHRlbmRzIElGaWVsZHNCYXNlUHJvcGVydGllcyB7XHJcbiAgbG9va3VwVHlwZTogRUxvb2t1cFR5cGUsXHJcbiAgbW9kZTogTW9kZSxcclxuICBncmlkTW9kZTogR3JpZE1vZGUsXHJcbiAga2V5OiBzdHJpbmcsXHJcbiAgdXNlckxvb2t1cE9wdGlvbnM6IEFycmF5PEVVc2VyTG9va3VwT3B0aW9ucz5cclxufVxyXG5cclxuZXhwb3J0IGludGVyZmFjZSBJRHJvcGRvd25Qcm9wZXJ0aWVzIGV4dGVuZHMgSUZpZWxkc0Jhc2VQcm9wZXJ0aWVzIHtcclxuICB0aGVtZT86IHN0cmluZyxcclxuICBtdWx0aXBsZTogYm9vbGVhbixcclxuICBvcHRpb25zOiBJRHJvcGRvd25PcHRpb25bXSxcclxuICBkaXNhYmxlUmlwcGxlPzogYm9vbGVhbixcclxuICBpY29uUG9zaXRpb24/OiBzdHJpbmcsXHJcbiAgdmlld1ZhbHVlOiBzdHJpbmcsXHJcbiAgbWFyZ2luOiBhbnksXHJcbiAgaXNBcHBseUNoYW5nZUV2ZW50OiBib29sZWFuXHJcbn1cclxuXHJcbmV4cG9ydCBpbnRlcmZhY2UgSUNoZWNrYm94UHJvcGVydGllcyBleHRlbmRzIElGaWVsZHNCYXNlUHJvcGVydGllcyB7XHJcbiAgaWQ6IHN0cmluZyxcclxuICB0aGVtZTogc3RyaW5nLFxyXG4gIHZhbHVlOiBzdHJpbmcsXHJcbiAgY2hlY2tlZDogYm9vbGVhbixcclxuICBhcmlhbGFiZWxsZWRieTogc3RyaW5nLFxyXG4gIGRpc2FibGVSaXBwbGU6IGJvb2xlYW4sXHJcbiAgbGFiZWxQb3NpdGlvbjogc3RyaW5nLFxyXG4gIG1hcmdpbjogc3RyaW5nLFxyXG4gIHNpemU6IGFueTtcclxufVxyXG5cclxuZXhwb3J0IGludGVyZmFjZSBJVGV4dElucHV0UHJvcGVydGllcyBleHRlbmRzIElGaWVsZHNCYXNlUHJvcGVydGllcyB7XHJcbiAgcHJlZml4Pzogc3RyaW5nO1xyXG4gIHN1ZmZpeD86IHN0cmluZztcclxuICBwcmVmaXhJY29uU3JjPzogc3RyaW5nO1xyXG4gIHN1ZmZpeEljb25TcmM/OiBzdHJpbmc7XHJcbiAgdGhlbWU/OiBzdHJpbmc7XHJcbiAgbXVsdGlsaW5lOiBib29sZWFuO1xyXG4gIGludmFsaWQ/OiBib29sZWFuO1xyXG4gIGFzc2lzdGl2ZVRleHQ/OiBzdHJpbmc7XHJcbiAgbWFyZ2luPzogYW55O1xyXG4gIHNpemU/OiBzdHJpbmc7XHJcbiAgdHlwZT86IHN0cmluZztcclxuICBjb2x1bW5TaXplOiBudW1iZXI7XHJcbn1cclxuXHJcbmV4cG9ydCBpbnRlcmZhY2UgSVRleHRBcmVhSW5wdXRQcm9wZXJ0aWVzIGV4dGVuZHMgSUZpZWxkc0Jhc2VQcm9wZXJ0aWVzIHtcclxuICBpZDogc3RyaW5nO1xyXG4gIGNvbHVtblNpemU6IG51bWJlcjtcclxuICBhdXRvc2l6ZU1heFJvd3M6IG51bWJlcjtcclxuICBhdXRvc2l6ZU1pblJvd3M6IG51bWJlcjtcclxuICB0ZXh0YXJlYUF1dG9zaXplPzogYm9vbGVhbjtcclxuICB2YWx1ZTogc3RyaW5nO1xyXG4gIG1heExlbmd0aDogbnVtYmVyO1xyXG59XHJcblxyXG5leHBvcnQgaW50ZXJmYWNlIElEYXRlUHJvcGVydGllcyBleHRlbmRzIElGaWVsZHNCYXNlUHJvcGVydGllcyB7XHJcbiAgZm9ybWF0OiBzdHJpbmcsXHJcbiAgdGhlbWU6IHN0cmluZyxcclxuICBpY29uU3JjPzogc3RyaW5nLFxyXG4gIGFzc2lzdGl2ZVRleHQ/OiBzdHJpbmcsXHJcbiAgaW52YWxpZDogYm9vbGVhbixcclxuICBkaXNhYmxlUmlwcGxlOiBib29sZWFuLFxyXG4gIG1hcmdpbj86IHN0cmluZyxcclxuICBzaXplPzogc3RyaW5nXHJcbn1cclxuXHJcblxyXG5leHBvcnQgaW50ZXJmYWNlIElGaWVsZHNCYXNlUHJvcGVydGllcyB7XHJcbiAgZGlzYWJsZWQ6IGJvb2xlYW4sXHJcbiAgcmVhZG9ubHk6IGJvb2xlYW4sXHJcbiAgbGFiZWw6IHN0cmluZyxcclxuICBzdHlsZTogc3RyaW5nLFxyXG4gIHZpc2libGU6IGJvb2xlYW4sXHJcbiAgcmVxdWlyZWQ6IGJvb2xlYW4sXHJcbiAgbmFtZTogc3RyaW5nLFxyXG4gIHZhbHVlUHJvcGVydHk6IHN0cmluZyxcclxuICBmaWVsZFR5cGU6IEVGaWVsZHNUeXBlLFxyXG4gIGNvbnRyb2xDaGFuZ2VSZXF1ZXN0PzogSVJlcXVlc3RcclxufVxyXG5cclxuZXhwb3J0IGludGVyZmFjZSBJRm9ybVVwZGF0ZUV2ZW50Rm9ybWF0IHtcclxuICBhY3Rpb246IEVBY3Rpb24sXHJcbiAgY29sdW1uczogYW55LFxyXG4gIGRhdGE6IGFueSxcclxuICBjb250cm9sOiBhbnksXHJcbiAgZm9ybTogRm9ybUdyb3VwXHJcbiAgZXJyb3I6IHsgaXNFcnJvcjogZmFsc2UsIG1zZzogXCJcIiB9O1xyXG59XHJcbiJdfQ==