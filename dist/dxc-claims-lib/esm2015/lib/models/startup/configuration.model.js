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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiY29uZmlndXJhdGlvbi5tb2RlbC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2R4Yy1jbGFpbXMtbGliLyIsInNvdXJjZXMiOlsibGliL21vZGVscy9zdGFydHVwL2NvbmZpZ3VyYXRpb24ubW9kZWwudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7Ozs7QUFPQSw2QkFVQzs7O0lBVEMseUJBQWtDOztJQUNsQywwQkFBZ0I7O0lBQ2hCLG9DQUEwQjs7SUFDMUIsMkJBQWlCOztJQUNqQiwyQkFBeUI7O0lBQ3pCLDZCQUFzQzs7SUFDdEMsMkJBQW9DOztJQUNwQywyQkFBb0M7O0lBQ3BDLGlDQUEwRTs7O0FBSTVFLE1BQVksY0FBYztJQUN4QixTQUFTLEdBQUE7SUFDVCxJQUFJLEdBQUE7SUFDSixNQUFNLEdBQUE7RUFDUDs7Ozs7O0FBRUQsTUFBYSxRQUFRO0lBQ2pCLElBQUksR0FBSTtJQUNSLEdBQUcsR0FBSTtJQUNQLFNBQVMsR0FBSTtFQUNoQjs7Ozs7Ozs7QUFFRCw2QkFLQzs7O0lBSkMsZ0NBQW9DOztJQUNwQyxvQ0FBdUI7O0lBQ3ZCLGtDQUFxQjs7SUFDckIsMkJBQW1COzs7OztBQUdyQixtQ0FJQzs7O0lBSEMsNkNBQXNCOztJQUN0Qix5Q0FBa0I7O0lBQ2xCLCtDQUF5Qjs7Ozs7QUFHM0IsdUJBbUJDOzs7SUFsQkMsMENBQWdDOztJQUNoQyxrQ0FBd0I7O0lBQ3hCLDhCQUFtQjs7SUFDbkIsZ0NBQXFCOztJQUNyQixnQ0FBcUI7O0lBQ3JCLGlDQUE2Qjs7SUFDN0IsNEJBQWlCOztJQUNqQiw4QkFBbUI7O0lBQ25CLHVDQUE2Qjs7SUFDN0IsOEJBQW1COztJQUNuQix3Q0FBNkI7O0lBQzdCLDZDQUFrQzs7SUFDbEMsc0NBQTJCOztJQUMzQixtQ0FBd0I7O0lBQ3hCLG1DQUF3Qjs7SUFDeEIsNkJBQW9COztJQUNwQixrQ0FBeUI7O0lBQ3pCLG9DQUF5Qjs7Ozs7QUFHM0IsNEJBRUM7OztJQURDLHVDQUF3Qjs7Ozs7QUFHMUIsdUJBTUM7OztJQUxDLDJCQUFnQjs7SUFDaEIsOEJBQW1COztJQUNuQiw4QkFBbUI7O0lBQ25CLGdDQUFxQjs7SUFDckIsOEJBQW1COzs7OztBQUdyQix1QkFFQzs7O0lBREMscUNBQTJCOzs7QUFJN0IsTUFBWSxPQUFPO0lBQ2pCLEdBQUcsR0FBQTtJQUNILE1BQU0sR0FBQTtJQUNOLE9BQU8sR0FBQTtJQUNQLE1BQU0sR0FBQTtJQUNOLE1BQU0sR0FBQTtJQUNOLE1BQU0sR0FBQTtJQUNOLE1BQU0sR0FBQTtJQUNOLElBQUksR0FBQTtJQUNKLEtBQUssR0FBQTtJQUNMLFNBQVMsR0FBQTtJQUNULGdCQUFnQixJQUFBO0lBQ2hCLGFBQWEsSUFBQTtJQUNiLFVBQVUsSUFBQTtJQUNWLElBQUksSUFBQTtJQUNKLEtBQUssSUFBQTtJQUNMLFNBQVMsSUFBQTtJQUNULGFBQWEsSUFBQTtJQUNiLFFBQVEsSUFBQTtJQUNSLFlBQVksSUFBQTtFQUNiOzs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7QUFFRCw4QkFNQzs7O0lBTEMsdUJBQVk7O0lBQ1osOEJBQW9COztJQUNwQiwwQkFBb0I7O0lBQ3BCLHdCQUFXOztJQUNYLG9DQUEyQjs7Ozs7QUFHN0IsK0JBUUM7OztJQVBDLDhCQUFzQjs7SUFDdEIsMEJBQWM7O0lBQ2QsNkJBQWlCOztJQUNqQixzQ0FBMEI7O0lBQzFCLDBCQUFjOztJQUNkLDBCQUFjOztJQUNkLDJCQUFZOzs7OztBQUdkLHVDQUlDOzs7SUFIQyxtQ0FBZTs7SUFDZix1Q0FBbUI7O0lBQ25CLHFDQUFpQjs7O0FBR25CLE1BQVksT0FBTztJQUNqQixHQUFHLEdBQUE7SUFDSCxJQUFJLEdBQUE7SUFDSixLQUFLLEdBQUE7SUFDTCxHQUFHLEdBQUE7SUFDSCxNQUFNLEdBQUE7RUFDUDs7Ozs7Ozs7OztBQUVELGdDQUlDOzs7SUFIQywrQkFBa0I7O0lBQ2xCLDJCQUFjOztJQUNkLDJCQUFjOzs7OztBQUdoQiw0QkFLQzs7O0lBSkMscUJBQVk7O0lBQ1osdUJBQWM7O0lBQ2Qsc0JBQWM7O0lBQ2QsMEJBQW1COzs7OztBQUdyQixxQ0FFQzs7O0lBREMsZ0NBQWU7O0lBQUMsZ0NBQVc7O0lBQUMsb0NBQWdCOztJQUFDLGtDQUFnQjs7O0FBRy9ELE1BQVksV0FBVztJQUNyQixVQUFVLEdBQUk7SUFDZCxVQUFVLEdBQUk7SUFDZCxRQUFRLEdBQUk7SUFDWixTQUFTLEdBQUk7SUFDYixPQUFPLEdBQUk7SUFDWCxRQUFRLEdBQUk7SUFDWixRQUFRLEdBQUk7SUFDWixVQUFVLEdBQUk7SUFDZCxVQUFVLEdBQUk7SUFDZCxnQkFBZ0IsR0FBSTtFQUNyQjs7Ozs7Ozs7Ozs7Ozs7O0FBRUQsMkNBWUM7OztJQVhDLDJDQUF3Qjs7SUFDeEIscUNBQVc7O0lBQ1gseUNBQW1COztJQUNuQixvQ0FBWTs7SUFDWiw0Q0FBc0I7O0lBQ3RCLG1EQUE2Qjs7SUFDN0IsbURBQTZCOztJQUM3Qiw0Q0FBc0I7O0lBQ3RCLDZEQUF3Qzs7SUFDeEMsa0RBQTJCOzs7OztBQUk3QiwyQ0FXQzs7O0lBVkMsMkNBQXdCOztJQUN4QixvREFBNEI7O0lBQzVCLHFDQUFXOztJQUNYLHlDQUFtQjs7SUFDbkIsb0NBQVk7O0lBQ1osd0NBQWE7O0lBQ2IsNENBQXNCOztJQUN0QixpREFBMkI7O0lBQzNCLG9EQUE4Qjs7SUFDOUIsbURBQTRCOzs7OztBQUc5QiwyQ0FNQzs7O0lBTEMsMkNBQXdCOztJQUN4QixxQ0FBVzs7SUFDWCx5Q0FBbUI7O0lBQ25CLG9DQUFZOztJQUNaLGtEQUE0Qzs7Ozs7QUFHOUMseUNBU0M7OztJQVJDLG9DQUFlOztJQUNmLHVDQUFrQjs7SUFDbEIsc0NBQTJCOztJQUMzQiw0Q0FBd0I7O0lBQ3hCLDJDQUFzQjs7SUFDdEIsd0NBQWtCOztJQUNsQixxQ0FBWTs7SUFDWixpREFBMkI7Ozs7O0FBRzdCLHlDQVVDOzs7SUFUQyxpQ0FBVzs7SUFDWCxvQ0FBYzs7SUFDZCxvQ0FBYzs7SUFDZCxzQ0FBaUI7O0lBQ2pCLDZDQUF1Qjs7SUFDdkIsNENBQXVCOztJQUN2Qiw0Q0FBc0I7O0lBQ3RCLHFDQUFlOztJQUNmLG1DQUFVOzs7OztBQUdaLDBDQVlDOzs7SUFYQyxzQ0FBZ0I7O0lBQ2hCLHNDQUFnQjs7SUFDaEIsNkNBQXVCOztJQUN2Qiw2Q0FBdUI7O0lBQ3ZCLHFDQUFlOztJQUNmLHlDQUFtQjs7SUFDbkIsdUNBQWtCOztJQUNsQiw2Q0FBdUI7O0lBQ3ZCLHNDQUFhOztJQUNiLG9DQUFjOztJQUNkLG9DQUFjOzs7OztBQUdoQiw4Q0FPQzs7O0lBTkMsc0NBQVc7O0lBQ1gsbURBQXdCOztJQUN4QixtREFBd0I7O0lBQ3hCLG9EQUEyQjs7SUFDM0IseUNBQWM7O0lBQ2QsNkNBQWtCOzs7OztBQUdwQixxQ0FTQzs7O0lBUkMsaUNBQWU7O0lBQ2YsZ0NBQWM7O0lBQ2Qsa0NBQWlCOztJQUNqQix3Q0FBdUI7O0lBQ3ZCLGtDQUFpQjs7SUFDakIsd0NBQXVCOztJQUN2QixpQ0FBZ0I7O0lBQ2hCLCtCQUFhOzs7OztBQUlmLDJDQVdDOzs7SUFWQyx5Q0FBa0I7O0lBQ2xCLHlDQUFrQjs7SUFDbEIsc0NBQWM7O0lBQ2Qsc0NBQWM7O0lBQ2Qsd0NBQWlCOztJQUNqQix5Q0FBa0I7O0lBQ2xCLHFDQUFhOztJQUNiLDhDQUFzQjs7SUFDdEIsMENBQXVCOztJQUN2QixxREFBK0I7Ozs7O0FBR2pDLDRDQU9DOzs7SUFOQyx3Q0FBZ0I7O0lBQ2hCLHlDQUFhOztJQUNiLHNDQUFVOztJQUNWLHlDQUFhOztJQUNiLHNDQUFlOztJQUNmLHVDQUFtQyIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IElDb2RlcyB9IGZyb20gJy4uL2xvb2t1cC9sb29rdXAubW9kZWwnO1xyXG5pbXBvcnQgeyBIdHRwUGFyYW1zIH0gZnJvbSAnQGFuZ3VsYXIvY29tbW9uL2h0dHAnO1xyXG5pbXBvcnQgeyBMaXN0IH0gZnJvbSAnaW1tdXRhYmxlJztcclxuaW1wb3J0IHsgRUxvb2t1cFR5cGUsIE1vZGUsIEdyaWRNb2RlIH0gZnJvbSAnLi4vbG9va3VwL2xvb2t1cCc7XHJcbmltcG9ydCB7IEZvcm1Hcm91cCB9IGZyb20gJ0Bhbmd1bGFyL2Zvcm1zJztcclxuaW1wb3J0IHsgRVVzZXJMb29rdXBPcHRpb25zIH0gZnJvbSAnLi4vbG9va3VwL2xvb2t1cCdcclxuXHJcbmV4cG9ydCBpbnRlcmZhY2UgSUNvbmZpZyB7XHJcbiAgU0VSVkVSOiB7IFtrZXk6IHN0cmluZ106IHN0cmluZyB9O1xyXG4gIFRJTUVPVVQ6IHN0cmluZztcclxuICBBVVRIRU5USUNBVElPTktFWTogc3RyaW5nO1xyXG4gIEhFTFBMSU5LOiBzdHJpbmc7XHJcbiAgUkVRVUlSRUQ6IFJlcXVpcmVkRm9ybWF0O1xyXG4gIEJ1dHRvbkljb246IHsgW2tleTogc3RyaW5nXTogc3RyaW5nIH07XHJcbiAgU2V0dGluZ3M6IHsgW2tleTogc3RyaW5nXTogc3RyaW5nIH07XHJcbiAgUmVzb3VyY2U6IHsgW2tleTogc3RyaW5nXTogc3RyaW5nIH07XHJcbiAgR2xvYmFsUmVzb3VyY2U/OiB7IFtrZXk6IHN0cmluZ106IHsgZGVzY3JpcHRpb246IHN0cmluZywgdHlwZTogc3RyaW5nIH0gfTtcclxufVxyXG5cclxuXHJcbmV4cG9ydCBlbnVtIFJlcXVpcmVkRm9ybWF0IHtcclxuICBVTkRFUkxJTkUsXHJcbiAgU1RBUixcclxuICBCT1JERVJcclxufVxyXG5cclxuZXhwb3J0ICBlbnVtIFZpZXdNb2RlIHtcclxuICAgIE5PTkUgPSAwLFxyXG4gICAgVEFCID0gMSxcclxuICAgIEFDQ09SRElBTiA9IDJcclxufVxyXG5cclxuZXhwb3J0IGludGVyZmFjZSBJRm9ybWF0IHtcclxuICBhZGRyZXNzQ29uZmlnOiBJQWRkcmVzc0F1dG9jb21wbGV0ZTtcclxuICBjb21tb25WYWxpZGF0aW9uczogYW55O1xyXG4gIHJlZ2lvbmFsRm9ybWF0czogYW55O1xyXG4gIHNldHRpbmdzOiBJU2V0dGluZztcclxufVxyXG5cclxuaW50ZXJmYWNlIElBZGRyZXNzQXV0b2NvbXBsZXRlIHtcclxuICBhcGlUeXBlVmVuZG9yOiBJQ29kZXM7XHJcbiAgbWluTGVuZ3RoOiBudW1iZXI7XHJcbiAgdXNlQXV0b0NvbXBsZXRlOiBib29sZWFuO1xyXG59XHJcblxyXG5pbnRlcmZhY2UgSVNldHRpbmcge1xyXG4gIGFsbG93Tm90ZUNsYWltYW50TGV2ZWw6IGJvb2xlYW47XHJcbiAgYWxsb3dTYXZlU3RhdGU6IGJvb2xlYW47XHJcbiAgYXR0YWNobWVudDogc3RyaW5nO1xyXG4gIGJhc2VDdXJyZW5jeTogSUNvZGVzO1xyXG4gIGJ1aWxkVmVyc2lvbjogc3RyaW5nO1xyXG4gIGdsb2JhbHNldHRpbmc6IEdsb2JhbFNldHRpbmc7XHJcbiAgZ3JpZFR5cGU6IHN0cmluZztcclxuICBnc3RuTGVuZ3RoOiBzdHJpbmc7XHJcbiAgaXNBbGxvd05vdGlmaWNhdGlvbjogYm9vbGVhbjtcclxuICBtZW1vSGVpZ2h0OiBzdHJpbmc7XHJcbiAgbm90aWZpY2F0aW9uRHVyYXRpb246IG51bWJlcjtcclxuICBub3RpZmljYXRpb25Qb3B1cER1cmF0aW9uOiBudW1iZXI7XHJcbiAgdG9hc3RlckRpc3BsYXlUaW1lOiBudW1iZXI7XHJcbiAgdHlwZWFoZWFkRW50aXR5OiBzdHJpbmc7XHJcbiAgdHlwZWFoZWFkT3RoZXJzOiBudW1iZXI7XHJcbiAgdXNlcmxvY2FsOiBJTG9jYWxlSTtcclxuICB1dGlsaXR5U2V0dGluZzogSVV0aWxpdHk7XHJcbiAgd2luZG93UG9wdXBDb3VudDogc3RyaW5nO1xyXG59XHJcblxyXG5pbnRlcmZhY2UgR2xvYmFsU2V0dGluZyB7XHJcbiAgaXNFbnRpdHlSb2xlT246IGJvb2xlYW47XHJcbn1cclxuXHJcbmludGVyZmFjZSBJTG9jYWxlSSB7XHJcbiAgY3VsdHVyZTogc3RyaW5nO1xyXG4gIGRhdGVGb3JtYXQ6IHN0cmluZztcclxuICBsYW5ndWFnZUlkOiBzdHJpbmc7XHJcbiAgbGFuZ3VhZ2VOYW1lOiBzdHJpbmc7XHJcbiAgdGltZUZvcm1hdDogc3RyaW5nO1xyXG59XHJcblxyXG5pbnRlcmZhY2UgSVV0aWxpdHkge1xyXG4gIGlzTm9SZXF1aXJlZEZpZWxkOiBib29sZWFuO1xyXG59XHJcblxyXG5cclxuZXhwb3J0IGVudW0gRUFjdGlvbiB7XHJcbiAgQURELFxyXG4gIE9OTE9BRCxcclxuICBPTlJFQURZLFxyXG4gIFJFTU9WRSxcclxuICBTRUxFQ1QsXHJcbiAgQ0hBTkdFLFxyXG4gIERFTEVURSxcclxuICBCTFVSLFxyXG4gIEZPQ1VTLFxyXG4gIFBBTkVMT1BFTixcclxuICBBVVRPQ09NUExFVEVJTklULFxyXG4gIE5PU0VMRUNURURST1csXHJcbiAgQkVGT1JFU0FWRSxcclxuICBFRElULFxyXG4gIENMRUFSLFxyXG4gIEZPUk1ESVJUWSxcclxuICBERUxFVEVBTkRTQVZFLFxyXG4gIE9OUkVOREVSLFxyXG4gIE9OQ0xPU0VQT1BVUFxyXG59XHJcblxyXG5leHBvcnQgaW50ZXJmYWNlIElSZXF1ZXN0IHtcclxuICB1cmw6IHN0cmluZztcclxuICBtZXRob2R0eXBlOiBFTWV0aG9kO1xyXG4gIHBhcmFtcz86IEh0dHBQYXJhbXM7XHJcbiAgYm9keT86IGFueTtcclxuICBzZXJ2ZXJTaWRlRmlsdGVyPzogYm9vbGVhbjtcclxufVxyXG5cclxuZXhwb3J0IGludGVyZmFjZSBJUmVzcG9uc2Uge1xyXG4gIF9lbWJlZGRlZDogQXJyYXk8YW55PjtcclxuICBjb3VudDogbnVtYmVyO1xyXG4gIHBhZ2VTaXplOiBudW1iZXI7XHJcbiAgY3VycmVudFBhZ2VOdW1iZXI6IG51bWJlcjtcclxuICBzdGFydDogbnVtYmVyO1xyXG4gIHRvdGFsOiBudW1iZXI7XHJcbiAgX2xpbmtzOiBhbnk7XHJcbn1cclxuXHJcbmV4cG9ydCBpbnRlcmZhY2UgSUFkZGl0aW9uYWxQYXJhbXMge1xyXG4gIGdyaWRJZDogc3RyaW5nO1xyXG4gIHRvdGFsQ291bnQ6IG51bWJlcjtcclxuICBwYWdlU2l6ZTogbnVtYmVyO1xyXG59XHJcblxyXG5leHBvcnQgZW51bSBFTWV0aG9kIHtcclxuICBHRVQsXHJcbiAgUE9TVCxcclxuICBQQVRDSCxcclxuICBQVVQsXHJcbiAgREVMRVRFXHJcbn1cclxuXHJcbmV4cG9ydCBpbnRlcmZhY2UgT3JnaEVudGl0eSB7XHJcbiAgc2hvcnRDb2RlOiBzdHJpbmc7XHJcbiAgbGFiZWw6IHN0cmluZztcclxuICB2YWx1ZTogbnVtYmVyO1xyXG59XHJcblxyXG5leHBvcnQgaW50ZXJmYWNlIEJ1dHRvbiB7XHJcbiAgcmVsOiBzdHJpbmc7XHJcbiAgdGl0bGU6IHN0cmluZztcclxuICB0eXBlPzogc3RyaW5nO1xyXG4gIGRpc2FibGVkPzogYm9vbGVhbjtcclxufVxyXG5cclxuZXhwb3J0IGludGVyZmFjZSBJRHJvcGRvd25PcHRpb24ge1xyXG4gIGxhYmVsPzogc3RyaW5nOyB2YWx1ZTogYW55OyBmaWVsZG5hbWU/OiBhbnk7IGljb25TcmM/OiBzdHJpbmcgXHJcbn1cclxuXHJcbmV4cG9ydCBlbnVtIEVGaWVsZHNUeXBlIHtcclxuICBjb2RlTG9va3VwID0gMCxcclxuICB1c2VyTG9va3VwID0gMSxcclxuICBkcm9wZG93biA9IDIsXHJcbiAgdGV4dElucHV0ID0gMyxcclxuICBkeGNEYXRlID0gNCxcclxuICBjaGVja2JveCA9IDUsXHJcbiAgdGV4dEFyZWEgPSA2LFxyXG4gIG9yZ2hMb29rdXAgPSA3LFxyXG4gIGNydWRMb29rdXAgPSA4LFxyXG4gIHN1cHBsZW1lbnRhbEdyaWQgPSA5XHJcbn1cclxuXHJcbmV4cG9ydCBpbnRlcmZhY2UgSUNvZGVMb29rdXBQcm9wZXJ0aWVzIGV4dGVuZHMgSUZpZWxkc0Jhc2VQcm9wZXJ0aWVzIHtcclxuICBsb29rdXBUeXBlOiBFTG9va3VwVHlwZSxcclxuICBtb2RlOiBNb2RlLFxyXG4gIGdyaWRNb2RlOiBHcmlkTW9kZSxcclxuICBrZXk6IHN0cmluZyxcclxuICBjb2RlUmVxdWVzdDogSVJlcXVlc3QsXHJcbiAgaXNBcHBseUNoYW5nZUV2ZW50PzogYm9vbGVhbixcclxuICBhdXRvc2VhcmNocmVxdWlyZWQ/OiBib29sZWFuLFxyXG4gIGFkZHJlcXVpcmVkPzogYm9vbGVhbixcclxuICBzdXBwbGVtZW50YWxncmlkc3RhdGVSZXF1ZXN0PzogSVJlcXVlc3QsXHJcbiAgYWxsb3dTZXJ2ZXJGaWx0ZXI/OiBib29sZWFuXHJcbiAgXHJcbn1cclxuXHJcbmV4cG9ydCBpbnRlcmZhY2UgSU9yZ2hMb29rdXBQcm9wZXJ0aWVzIGV4dGVuZHMgSUZpZWxkc0Jhc2VQcm9wZXJ0aWVzIHtcclxuICBsb29rdXBUeXBlOiBFTG9va3VwVHlwZSxcclxuICByZW1vdmVpY29uYXJpYWxhYmVsOiBzdHJpbmcsXHJcbiAgbW9kZTogTW9kZSxcclxuICBncmlkTW9kZTogR3JpZE1vZGUsXHJcbiAga2V5OiBzdHJpbmcsXHJcbiAgdG9wbm9kZTogYW55LFxyXG4gIHRyZWVyZXF1ZXN0OiBJUmVxdWVzdCxcclxuICBvcmdoU3RhdGVSZXF1ZXN0OiBJUmVxdWVzdCxcclxuICBvcmdocmVzb3VyY2VSZXF1ZXN0OiBJUmVxdWVzdCxcclxuICBpc0FwcGx5Q2hhbmdlRXZlbnQ/OiBib29sZWFuXHJcbn1cclxuXHJcbmV4cG9ydCBpbnRlcmZhY2UgSVVzZXJMb29rdXBQcm9wZXJ0aWVzIGV4dGVuZHMgSUZpZWxkc0Jhc2VQcm9wZXJ0aWVzIHtcclxuICBsb29rdXBUeXBlOiBFTG9va3VwVHlwZSxcclxuICBtb2RlOiBNb2RlLFxyXG4gIGdyaWRNb2RlOiBHcmlkTW9kZSxcclxuICBrZXk6IHN0cmluZyxcclxuICB1c2VyTG9va3VwT3B0aW9uczogQXJyYXk8RVVzZXJMb29rdXBPcHRpb25zPlxyXG59XHJcblxyXG5leHBvcnQgaW50ZXJmYWNlIElEcm9wZG93blByb3BlcnRpZXMgZXh0ZW5kcyBJRmllbGRzQmFzZVByb3BlcnRpZXMge1xyXG4gIHRoZW1lPzogc3RyaW5nLFxyXG4gIG11bHRpcGxlOiBib29sZWFuLFxyXG4gIG9wdGlvbnM6IElEcm9wZG93bk9wdGlvbltdLFxyXG4gIGRpc2FibGVSaXBwbGU/OiBib29sZWFuLFxyXG4gIGljb25Qb3NpdGlvbj86IHN0cmluZyxcclxuICB2aWV3VmFsdWU6IHN0cmluZyxcclxuICBtYXJnaW46IGFueSxcclxuICBpc0FwcGx5Q2hhbmdlRXZlbnQ6IGJvb2xlYW5cclxufVxyXG5cclxuZXhwb3J0IGludGVyZmFjZSBJQ2hlY2tib3hQcm9wZXJ0aWVzIGV4dGVuZHMgSUZpZWxkc0Jhc2VQcm9wZXJ0aWVzIHtcclxuICBpZDogc3RyaW5nLFxyXG4gIHRoZW1lOiBzdHJpbmcsXHJcbiAgdmFsdWU6IHN0cmluZyxcclxuICBjaGVja2VkOiBib29sZWFuLFxyXG4gIGFyaWFsYWJlbGxlZGJ5OiBzdHJpbmcsXHJcbiAgZGlzYWJsZVJpcHBsZTogYm9vbGVhbixcclxuICBsYWJlbFBvc2l0aW9uOiBzdHJpbmcsXHJcbiAgbWFyZ2luOiBzdHJpbmcsXHJcbiAgc2l6ZTogYW55O1xyXG59XHJcblxyXG5leHBvcnQgaW50ZXJmYWNlIElUZXh0SW5wdXRQcm9wZXJ0aWVzIGV4dGVuZHMgSUZpZWxkc0Jhc2VQcm9wZXJ0aWVzIHtcclxuICBwcmVmaXg/OiBzdHJpbmc7XHJcbiAgc3VmZml4Pzogc3RyaW5nO1xyXG4gIHByZWZpeEljb25TcmM/OiBzdHJpbmc7XHJcbiAgc3VmZml4SWNvblNyYz86IHN0cmluZztcclxuICB0aGVtZT86IHN0cmluZztcclxuICBtdWx0aWxpbmU6IGJvb2xlYW47XHJcbiAgaW52YWxpZD86IGJvb2xlYW47XHJcbiAgYXNzaXN0aXZlVGV4dD86IHN0cmluZztcclxuICBtYXJnaW4/OiBhbnk7XHJcbiAgc2l6ZT86IHN0cmluZztcclxuICB0eXBlPzogc3RyaW5nO1xyXG59XHJcblxyXG5leHBvcnQgaW50ZXJmYWNlIElUZXh0QXJlYUlucHV0UHJvcGVydGllcyBleHRlbmRzIElGaWVsZHNCYXNlUHJvcGVydGllcyB7XHJcbiAgaWQ6IHN0cmluZztcclxuICBhdXRvc2l6ZU1heFJvd3M6IG51bWJlcjtcclxuICBhdXRvc2l6ZU1pblJvd3M6IG51bWJlcjtcclxuICB0ZXh0YXJlYUF1dG9zaXplPzogYm9vbGVhbjtcclxuICB2YWx1ZTogc3RyaW5nO1xyXG4gIG1heExlbmd0aDogbnVtYmVyO1xyXG59XHJcblxyXG5leHBvcnQgaW50ZXJmYWNlIElEYXRlUHJvcGVydGllcyBleHRlbmRzIElGaWVsZHNCYXNlUHJvcGVydGllcyB7XHJcbiAgZm9ybWF0OiBzdHJpbmcsXHJcbiAgdGhlbWU6IHN0cmluZyxcclxuICBpY29uU3JjPzogc3RyaW5nLFxyXG4gIGFzc2lzdGl2ZVRleHQ/OiBzdHJpbmcsXHJcbiAgaW52YWxpZDogYm9vbGVhbixcclxuICBkaXNhYmxlUmlwcGxlOiBib29sZWFuLFxyXG4gIG1hcmdpbj86IHN0cmluZyxcclxuICBzaXplPzogc3RyaW5nXHJcbn1cclxuXHJcblxyXG5leHBvcnQgaW50ZXJmYWNlIElGaWVsZHNCYXNlUHJvcGVydGllcyB7XHJcbiAgZGlzYWJsZWQ6IGJvb2xlYW4sXHJcbiAgcmVhZG9ubHk6IGJvb2xlYW4sXHJcbiAgbGFiZWw6IHN0cmluZyxcclxuICBzdHlsZTogc3RyaW5nLFxyXG4gIHZpc2libGU6IGJvb2xlYW4sXHJcbiAgcmVxdWlyZWQ6IGJvb2xlYW4sXHJcbiAgbmFtZTogc3RyaW5nLFxyXG4gIHZhbHVlUHJvcGVydHk6IHN0cmluZyxcclxuICBmaWVsZFR5cGU6IEVGaWVsZHNUeXBlLFxyXG4gIGNvbnRyb2xDaGFuZ2VSZXF1ZXN0PzogSVJlcXVlc3RcclxufVxyXG5cclxuZXhwb3J0IGludGVyZmFjZSBJRm9ybVVwZGF0ZUV2ZW50Rm9ybWF0IHtcclxuICBhY3Rpb246IEVBY3Rpb24sXHJcbiAgY29sdW1uczogYW55LFxyXG4gIGRhdGE6IGFueSxcclxuICBjb250cm9sOiBhbnksXHJcbiAgZm9ybTogRm9ybUdyb3VwXHJcbiAgZXJyb3I6IHsgaXNFcnJvcjogZmFsc2UsIG1zZzogXCJcIiB9O1xyXG59XHJcbiJdfQ==