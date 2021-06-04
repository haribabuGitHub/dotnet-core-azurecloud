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
    /** @type {?|undefined} */
    ITextInputProperties.prototype.maxLength;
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
    /** @type {?|undefined} */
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiY29uZmlndXJhdGlvbi5tb2RlbC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2R4Yy1jbGFpbXMtbGliLyIsInNvdXJjZXMiOlsibGliL21vZGVscy9zdGFydHVwL2NvbmZpZ3VyYXRpb24ubW9kZWwudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7Ozs7QUFPQSw2QkFVQzs7O0lBVEMseUJBQWtDOztJQUNsQywwQkFBZ0I7O0lBQ2hCLG9DQUEwQjs7SUFDMUIsMkJBQWlCOztJQUNqQiwyQkFBeUI7O0lBQ3pCLDZCQUFzQzs7SUFDdEMsMkJBQW9DOztJQUNwQywyQkFBb0M7O0lBQ3BDLGlDQUEwRTs7O0FBSTVFLE1BQVksY0FBYztJQUN4QixTQUFTLEdBQUE7SUFDVCxJQUFJLEdBQUE7SUFDSixNQUFNLEdBQUE7RUFDUDs7Ozs7O0FBRUQsTUFBYSxRQUFRO0lBQ2pCLElBQUksR0FBSTtJQUNSLEdBQUcsR0FBSTtJQUNQLFNBQVMsR0FBSTtFQUNoQjs7Ozs7Ozs7QUFFRCw2QkFLQzs7O0lBSkMsZ0NBQW9DOztJQUNwQyxvQ0FBdUI7O0lBQ3ZCLGtDQUFxQjs7SUFDckIsMkJBQW1COzs7OztBQUdyQixtQ0FJQzs7O0lBSEMsNkNBQXNCOztJQUN0Qix5Q0FBa0I7O0lBQ2xCLCtDQUF5Qjs7Ozs7QUFHM0IsdUJBbUJDOzs7SUFsQkMsMENBQWdDOztJQUNoQyxrQ0FBd0I7O0lBQ3hCLDhCQUFtQjs7SUFDbkIsZ0NBQXFCOztJQUNyQixnQ0FBcUI7O0lBQ3JCLGlDQUE2Qjs7SUFDN0IsNEJBQWlCOztJQUNqQiw4QkFBbUI7O0lBQ25CLHVDQUE2Qjs7SUFDN0IsOEJBQW1COztJQUNuQix3Q0FBNkI7O0lBQzdCLDZDQUFrQzs7SUFDbEMsc0NBQTJCOztJQUMzQixtQ0FBd0I7O0lBQ3hCLG1DQUF3Qjs7SUFDeEIsNkJBQW9COztJQUNwQixrQ0FBeUI7O0lBQ3pCLG9DQUF5Qjs7Ozs7QUFHM0IsNEJBRUM7OztJQURDLHVDQUF3Qjs7Ozs7QUFHMUIsdUJBTUM7OztJQUxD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QUFpQjs7SUFDakIsNkNBQXVCOztJQUN2Qiw0Q0FBdUI7O0lBQ3ZCLDRDQUFzQjs7SUFDdEIscUNBQWU7O0lBQ2YsbUNBQVU7Ozs7O0FBR1osMENBY0M7OztJQWJDLHNDQUFnQjs7SUFDaEIsc0NBQWdCOztJQUNoQiw2Q0FBdUI7O0lBQ3ZCLDZDQUF1Qjs7SUFDdkIscUNBQWU7O0lBQ2YseUNBQW1COztJQUNuQix1Q0FBa0I7O0lBQ2xCLDZDQUF1Qjs7SUFDdkIsc0NBQWE7O0lBQ2Isb0NBQWM7O0lBQ2Qsb0NBQWM7O0lBQ2QsMENBQW1COztJQUNuQix5Q0FBa0I7Ozs7O0FBR3BCLDhDQVFDOzs7SUFQQyxzQ0FBVzs7SUFDWCw4Q0FBbUI7O0lBQ25CLG1EQUF3Qjs7SUFDeEIsbURBQXdCOztJQUN4QixvREFBMkI7O0lBQzNCLHlDQUFjOztJQUNkLDZDQUFtQjs7Ozs7QUFHckIscUNBU0M7OztJQVJDLGlDQUFlOztJQUNmLGdDQUFjOztJQUNkLGtDQUFpQjs7SUFDakIsd0NBQXVCOztJQUN2QixrQ0FBaUI7O0lBQ2pCLHdDQUF1Qjs7SUFDdkIsaUNBQWdCOztJQUNoQiwrQkFBYTs7Ozs7QUFJZiwyQ0FXQzs7O0lBVkMseUNBQWtCOztJQUNsQix5Q0FBa0I7O0lBQ2xCLHNDQUFjOztJQUNkLHNDQUFjOztJQUNkLHdDQUFpQjs7SUFDakIseUNBQWtCOztJQUNsQixxQ0FBYTs7SUFDYiw4Q0FBc0I7O0lBQ3RCLDBDQUF1Qjs7SUFDdkIscURBQStCOzs7OztBQUdqQyw0Q0FPQzs7O0lBTkMsd0NBQWdCOztJQUNoQix5Q0FBYTs7SUFDYixzQ0FBVTs7SUFDVix5Q0FBYTs7SUFDYixzQ0FBZTs7SUFDZix1Q0FBbUMiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBJQ29kZXMgfSBmcm9tICcuLi9sb29rdXAvbG9va3VwLm1vZGVsJztcclxuaW1wb3J0IHsgSHR0cFBhcmFtcywgSHR0cEhlYWRlcnMgfSBmcm9tICdAYW5ndWxhci9jb21tb24vaHR0cCc7XHJcbmltcG9ydCB7IExpc3QgfSBmcm9tICdpbW11dGFibGUnO1xyXG5pbXBvcnQgeyBFTG9va3VwVHlwZSwgTW9kZSwgR3JpZE1vZGUgfSBmcm9tICcuLi9sb29rdXAvbG9va3VwJztcclxuaW1wb3J0IHsgRm9ybUdyb3VwIH0gZnJvbSAnQGFuZ3VsYXIvZm9ybXMnO1xyXG5pbXBvcnQgeyBFVXNlckxvb2t1cE9wdGlvbnMgfSBmcm9tICcuLi9sb29rdXAvbG9va3VwJ1xyXG5cclxuZXhwb3J0IGludGVyZmFjZSBJQ29uZmlnIHtcclxuICBTRVJWRVI6IHsgW2tleTogc3RyaW5nXTogc3RyaW5nIH07XHJcbiAgVElNRU9VVDogc3RyaW5nO1xyXG4gIEFVVEhFTlRJQ0FUSU9OS0VZOiBzdHJpbmc7XHJcbiAgSEVMUExJTks6IHN0cmluZztcclxuICBSRVFVSVJFRDogUmVxdWlyZWRGb3JtYXQ7XHJcbiAgQnV0dG9uSWNvbjogeyBba2V5OiBzdHJpbmddOiBzdHJpbmcgfTtcclxuICBTZXR0aW5nczogeyBba2V5OiBzdHJpbmddOiBzdHJpbmcgfTtcclxuICBSZXNvdXJjZTogeyBba2V5OiBzdHJpbmddOiBzdHJpbmcgfTtcclxuICBHbG9iYWxSZXNvdXJjZT86IHsgW2tleTogc3RyaW5nXTogeyBkZXNjcmlwdGlvbjogc3RyaW5nLCB0eXBlOiBzdHJpbmcgfSB9O1xyXG59XHJcblxyXG5cclxuZXhwb3J0IGVudW0gUmVxdWlyZWRGb3JtYXQge1xyXG4gIFVOREVSTElORSxcclxuICBTVEFSLFxyXG4gIEJPUkRFUlxyXG59XHJcblxyXG5leHBvcnQgIGVudW0gVmlld01vZGUge1xyXG4gICAgTk9ORSA9IDAsXHJcbiAgICBUQUIgPSAxLFxyXG4gICAgQUNDT1JESUFOID0gMlxyXG59XHJcblxyXG5leHBvcnQgaW50ZXJmYWNlIElGb3JtYXQge1xyXG4gIGFkZHJlc3NDb25maWc6IElBZGRyZXNzQXV0b2NvbXBsZXRlO1xyXG4gIGNvbW1vblZhbGlkYXRpb25zOiBhbnk7XHJcbiAgcmVnaW9uYWxGb3JtYXRzOiBhbnk7XHJcbiAgc2V0dGluZ3M6IElTZXR0aW5nO1xyXG59XHJcblxyXG5pbnRlcmZhY2UgSUFkZHJlc3NBdXRvY29tcGxldGUge1xyXG4gIGFwaVR5cGVWZW5kb3I6IElDb2RlcztcclxuICBtaW5MZW5ndGg6IG51bWJlcjtcclxuICB1c2VBdXRvQ29tcGxldGU6IGJvb2xlYW47XHJcbn1cclxuXHJcbmludGVyZmFjZSBJU2V0dGluZyB7XHJcbiAgYWxsb3dOb3RlQ2xhaW1hbnRMZXZlbDogYm9vbGVhbjtcclxuICBhbGxvd1NhdmVTdGF0ZTogYm9vbGVhbjtcclxuICBhdHRhY2htZW50OiBzdHJpbmc7XHJcbiAgYmFzZUN1cnJlbmN5OiBJQ29kZXM7XHJcbiAgYnVpbGRWZXJzaW9uOiBzdHJpbmc7XHJcbiAgZ2xvYmFsc2V0dGluZzogR2xvYmFsU2V0dGluZztcclxuICBncmlkVHlwZTogc3RyaW5nO1xyXG4gIGdzdG5MZW5ndGg6IHN0cmluZztcclxuICBpc0FsbG93Tm90aWZpY2F0aW9uOiBib29sZWFuO1xyXG4gIG1lbW9IZWlnaHQ6IHN0cmluZztcclxuICBub3RpZmljYXRpb25EdXJhdGlvbjogbnVtYmVyO1xyXG4gIG5vdGlmaWNhdGlvblBvcHVwRHVyYXRpb246IG51bWJlcjtcclxuICB0b2FzdGVyRGlzcGxheVRpbWU6IG51bWJlcjtcclxuICB0eXBlYWhlYWRFbnRpdHk6IHN0cmluZztcclxuICB0eXBlYWhlYWRPdGhlcnM6IG51bWJlcjtcclxuICB1c2VybG9jYWw6IElMb2NhbGVJO1xyXG4gIHV0aWxpdHlTZXR0aW5nOiBJVXRpbGl0eTtcclxuICB3aW5kb3dQb3B1cENvdW50OiBzdHJpbmc7XHJcbn1cclxuXHJcbmludGVyZmFjZSBHbG9iYWxTZXR0aW5nIHtcclxuICBpc0VudGl0eVJvbGVPbjogYm9vbGVhbjtcclxufVxyXG5cclxuaW50ZXJmYWNlIElMb2NhbGVJIHtcclxuICBjdWx0dXJlOiBzdHJpbmc7XHJcbiAgZGF0ZUZvcm1hdDogc3RyaW5nO1xyXG4gIGxhbmd1YWdlSWQ6IHN0cmluZztcclxuICBsYW5ndWFnZU5hbWU6IHN0cmluZztcclxuICB0aW1lRm9ybWF0OiBzdHJpbmc7XHJcbn1cclxuXHJcbmludGVyZmFjZSBJVXRpbGl0eSB7XHJcbiAgaXNOb1JlcXVpcmVkRmllbGQ6IGJvb2xlYW47XHJcbn1cclxuXHJcblxyXG5leHBvcnQgZW51bSBFQWN0aW9uIHtcclxuICBBREQsXHJcbiAgT05MT0FELFxyXG4gIE9OUkVBRFksXHJcbiAgUkVNT1ZFLFxyXG4gIFNFTEVDVCxcclxuICBDSEFOR0UsXHJcbiAgREVMRVRFLFxyXG4gIEJMVVIsXHJcbiAgRk9DVVMsXHJcbiAgUEFORUxPUEVOLFxyXG4gIEFVVE9DT01QTEVURUlOSVQsXHJcbiAgTk9TRUxFQ1RFRFJPVyxcclxuICBCRUZPUkVTQVZFLFxyXG4gIEVESVQsXHJcbiAgQ0xFQVIsXHJcbiAgRk9STURJUlRZLFxyXG4gIERFTEVURUFORFNBVkUsXHJcbiAgT05SRU5ERVIsXHJcbiAgT05DTE9TRVBPUFVQLFxyXG4gIENIRUNLRUQsXHJcbiAgVU5DSEVDS0VEXHJcbn1cclxuXHJcbmV4cG9ydCBpbnRlcmZhY2UgSVJlcXVlc3Qge1xyXG4gIHVybDogc3RyaW5nO1xyXG4gIG1ldGhvZHR5cGU6IEVNZXRob2Q7XHJcbiAgcGFyYW1zPzogSHR0cFBhcmFtcztcclxuICBib2R5PzogYW55O1xyXG4gIHNlcnZlclNpZGVGaWx0ZXI/OiBib29sZWFuO1xyXG4gIGhlYWRlcnM/OiBIdHRwSGVhZGVycztcclxufVxyXG5cclxuZXhwb3J0IGludGVyZmFjZSBJUmVzcG9uc2Uge1xyXG4gIF9lbWJlZGRlZDogQXJyYXk8YW55PjtcclxuICBjb3VudDogbnVtYmVyO1xyXG4gIHBhZ2VTaXplOiBudW1iZXI7XHJcbiAgY3VycmVudFBhZ2VOdW1iZXI6IG51bWJlcjtcclxuICBzdGFydDogbnVtYmVyO1xyXG4gIHRvdGFsOiBudW1iZXI7XHJcbiAgX2xpbmtzOiBhbnk7XHJcbn1cclxuXHJcbmV4cG9ydCBpbnRlcmZhY2UgSUFkZGl0aW9uYWxQYXJhbXMge1xyXG4gIGdyaWRJZDogc3RyaW5nO1xyXG4gIHRvdGFsQ291bnQ6IG51bWJlcjtcclxuICBwYWdlU2l6ZTogbnVtYmVyO1xyXG59XHJcblxyXG5leHBvcnQgZW51bSBFTWV0aG9kIHtcclxuICBHRVQsXHJcbiAgUE9TVCxcclxuICBQQVRDSCxcclxuICBQVVQsXHJcbiAgREVMRVRFXHJcbn1cclxuXHJcbmV4cG9ydCBpbnRlcmZhY2UgT3JnaEVudGl0eSB7XHJcbiAgc2hvcnRDb2RlOiBzdHJpbmc7XHJcbiAgbGFiZWw6IHN0cmluZztcclxuICB2YWx1ZTogbnVtYmVyO1xyXG59XHJcblxyXG5leHBvcnQgaW50ZXJmYWNlIEJ1dHRvbiB7XHJcbiAgcmVsOiBzdHJpbmc7XHJcbiAgdGl0bGU6IHN0cmluZztcclxuICB0eXBlPzogc3RyaW5nO1xyXG4gIGRpc2FibGVkPzogYm9vbGVhbjtcclxufVxyXG5cclxuZXhwb3J0IGludGVyZmFjZSBJRHJvcGRvd25PcHRpb24ge1xyXG4gIGxhYmVsPzogc3RyaW5nOyB2YWx1ZTogYW55OyBmaWVsZG5hbWU/OiBhbnk7IGljb25TcmM/OiBzdHJpbmcgXHJcbn1cclxuXHJcbmV4cG9ydCBlbnVtIEVGaWVsZHNUeXBlIHtcclxuICBjb2RlTG9va3VwID0gMCxcclxuICB1c2VyTG9va3VwID0gMSxcclxuICBkcm9wZG93biA9IDIsXHJcbiAgdGV4dElucHV0ID0gMyxcclxuICBkeGNEYXRlID0gNCxcclxuICBjaGVja2JveCA9IDUsXHJcbiAgdGV4dEFyZWEgPSA2LFxyXG4gIG9yZ2hMb29rdXAgPSA3LFxyXG4gIGNydWRMb29rdXAgPSA4LFxyXG4gIHN1cHBsZW1lbnRhbEdyaWQgPSA5XHJcbn1cclxuXHJcbmV4cG9ydCBpbnRlcmZhY2UgSUNvZGVMb29rdXBQcm9wZXJ0aWVzIGV4dGVuZHMgSUZpZWxkc0Jhc2VQcm9wZXJ0aWVzIHtcclxuICBsb29rdXBUeXBlOiBFTG9va3VwVHlwZSxcclxuICBtb2RlOiBNb2RlLFxyXG4gIGdyaWRNb2RlOiBHcmlkTW9kZSxcclxuICBrZXk6IHN0cmluZyxcclxuICBjb2RlUmVxdWVzdDogSVJlcXVlc3QsXHJcbiAgaXNBcHBseUNoYW5nZUV2ZW50PzogYm9vbGVhbixcclxuICBhdXRvc2VhcmNocmVxdWlyZWQ/OiBib29sZWFuLFxyXG4gIGFkZHJlcXVpcmVkPzogYm9vbGVhbixcclxuICBzdXBwbGVtZW50YWxncmlkc3RhdGVSZXF1ZXN0PzogSVJlcXVlc3QsXHJcbiAgYWxsb3dTZXJ2ZXJGaWx0ZXI/OiBib29sZWFuLFxyXG4gIG1pbmltdW1Db2x1bW5zPzogbnVtYmVyLFxyXG4gIG1heGltdW1Db2x1bW5zPzogbnVtYmVyXHJcbiAgXHJcbn1cclxuXHJcbmV4cG9ydCBpbnRlcmZhY2UgSU9yZ2hMb29rdXBQcm9wZXJ0aWVzIGV4dGVuZHMgSUZpZWxkc0Jhc2VQcm9wZXJ0aWVzIHtcclxuICBsb29rdXBUeXBlOiBFTG9va3VwVHlwZSxcclxuICByZW1vdmVpY29uYXJpYWxhYmVsOiBzdHJpbmcsXHJcbiAgbW9kZTogTW9kZSxcclxuICBncmlkTW9kZTogR3JpZE1vZGUsXHJcbiAga2V5OiBzdHJpbmcsXHJcbiAgdG9wbm9kZTogYW55LFxyXG4gIHRyZWVyZXF1ZXN0OiBJUmVxdWVzdCxcclxuICBvcmdoU3RhdGVSZXF1ZXN0OiBJUmVxdWVzdCxcclxuICBvcmdocmVzb3VyY2VSZXF1ZXN0OiBJUmVxdWVzdCxcclxuICBsZXZlbD86IHN0cmluZyxcclxuICBpc0FwcGx5Q2hhbmdlRXZlbnQ/OiBib29sZWFuXHJcbn1cclxuXHJcbmV4cG9ydCBpbnRlcmZhY2UgSVVzZXJMb29rdXBQcm9wZXJ0aWVzIGV4dGVuZHMgSUZpZWxkc0Jhc2VQcm9wZXJ0aWVzIHtcclxuICBsb29rdXBUeXBlOiBFTG9va3VwVHlwZSxcclxuICBtb2RlOiBNb2RlLFxyXG4gIGdyaWRNb2RlOiBHcmlkTW9kZSxcclxuICBrZXk6IHN0cmluZyxcclxuICB1c2VyTG9va3VwT3B0aW9uczogQXJyYXk8RVVzZXJMb29rdXBPcHRpb25zPlxyXG59XHJcblxyXG5leHBvcnQgaW50ZXJmYWNlIElEcm9wZG93blByb3BlcnRpZXMgZXh0ZW5kcyBJRmllbGRzQmFzZVByb3BlcnRpZXMge1xyXG4gIHRoZW1lPzogc3RyaW5nLFxyXG4gIG11bHRpcGxlOiBib29sZWFuLFxyXG4gIG9wdGlvbnM6IElEcm9wZG93bk9wdGlvbltdLFxyXG4gIGRpc2FibGVSaXBwbGU/OiBib29sZWFuLFxyXG4gIGljb25Qb3NpdGlvbj86IHN0cmluZyxcclxuICB2aWV3VmFsdWU6IHN0cmluZyxcclxuICBtYXJnaW46IGFueSxcclxuICBpc0FwcGx5Q2hhbmdlRXZlbnQ6IGJvb2xlYW5cclxufVxyXG5cclxuZXhwb3J0IGludGVyZmFjZSBJQ2hlY2tib3hQcm9wZXJ0aWVzIGV4dGVuZHMgSUZpZWxkc0Jhc2VQcm9wZXJ0aWVzIHtcclxuICBpZDogc3RyaW5nLFxyXG4gIHRoZW1lOiBzdHJpbmcsXHJcbiAgdmFsdWU6IHN0cmluZyxcclxuICBjaGVja2VkOiBib29sZWFuLFxyXG4gIGFyaWFsYWJlbGxlZGJ5OiBzdHJpbmcsXHJcbiAgZGlzYWJsZVJpcHBsZTogYm9vbGVhbixcclxuICBsYWJlbFBvc2l0aW9uOiBzdHJpbmcsXHJcbiAgbWFyZ2luOiBzdHJpbmcsXHJcbiAgc2l6ZTogYW55O1xyXG59XHJcblxyXG5leHBvcnQgaW50ZXJmYWNlIElUZXh0SW5wdXRQcm9wZXJ0aWVzIGV4dGVuZHMgSUZpZWxkc0Jhc2VQcm9wZXJ0aWVzIHtcclxuICBwcmVmaXg/OiBzdHJpbmc7XHJcbiAgc3VmZml4Pzogc3RyaW5nO1xyXG4gIHByZWZpeEljb25TcmM/OiBzdHJpbmc7XHJcbiAgc3VmZml4SWNvblNyYz86IHN0cmluZztcclxuICB0aGVtZT86IHN0cmluZztcclxuICBtdWx0aWxpbmU6IGJvb2xlYW47XHJcbiAgaW52YWxpZD86IGJvb2xlYW47XHJcbiAgYXNzaXN0aXZlVGV4dD86IHN0cmluZztcclxuICBtYXJnaW4/OiBhbnk7XHJcbiAgc2l6ZT86IHN0cmluZztcclxuICB0eXBlPzogc3RyaW5nO1xyXG4gIGNvbHVtblNpemU6IG51bWJlcjtcclxuICBtYXhMZW5ndGg/Om51bWJlcjtcclxufVxyXG5cclxuZXhwb3J0IGludGVyZmFjZSBJVGV4dEFyZWFJbnB1dFByb3BlcnRpZXMgZXh0ZW5kcyBJRmllbGRzQmFzZVByb3BlcnRpZXMge1xyXG4gIGlkOiBzdHJpbmc7XHJcbiAgY29sdW1uU2l6ZTogbnVtYmVyO1xyXG4gIGF1dG9zaXplTWF4Um93czogbnVtYmVyO1xyXG4gIGF1dG9zaXplTWluUm93czogbnVtYmVyO1xyXG4gIHRleHRhcmVhQXV0b3NpemU/OiBib29sZWFuO1xyXG4gIHZhbHVlOiBzdHJpbmc7XHJcbiAgbWF4TGVuZ3RoPzogbnVtYmVyO1xyXG59XHJcblxyXG5leHBvcnQgaW50ZXJmYWNlIElEYXRlUHJvcGVydGllcyBleHRlbmRzIElGaWVsZHNCYXNlUHJvcGVydGllcyB7XHJcbiAgZm9ybWF0OiBzdHJpbmcsXHJcbiAgdGhlbWU6IHN0cmluZyxcclxuICBpY29uU3JjPzogc3RyaW5nLFxyXG4gIGFzc2lzdGl2ZVRleHQ/OiBzdHJpbmcsXHJcbiAgaW52YWxpZDogYm9vbGVhbixcclxuICBkaXNhYmxlUmlwcGxlOiBib29sZWFuLFxyXG4gIG1hcmdpbj86IHN0cmluZyxcclxuICBzaXplPzogc3RyaW5nXHJcbn1cclxuXHJcblxyXG5leHBvcnQgaW50ZXJmYWNlIElGaWVsZHNCYXNlUHJvcGVydGllcyB7XHJcbiAgZGlzYWJsZWQ6IGJvb2xlYW4sXHJcbiAgcmVhZG9ubHk6IGJvb2xlYW4sXHJcbiAgbGFiZWw6IHN0cmluZyxcclxuICBzdHlsZTogc3RyaW5nLFxyXG4gIHZpc2libGU6IGJvb2xlYW4sXHJcbiAgcmVxdWlyZWQ6IGJvb2xlYW4sXHJcbiAgbmFtZTogc3RyaW5nLFxyXG4gIHZhbHVlUHJvcGVydHk6IHN0cmluZyxcclxuICBmaWVsZFR5cGU6IEVGaWVsZHNUeXBlLFxyXG4gIGNvbnRyb2xDaGFuZ2VSZXF1ZXN0PzogSVJlcXVlc3RcclxufVxyXG5cclxuZXhwb3J0IGludGVyZmFjZSBJRm9ybVVwZGF0ZUV2ZW50Rm9ybWF0IHtcclxuICBhY3Rpb246IEVBY3Rpb24sXHJcbiAgY29sdW1uczogYW55LFxyXG4gIGRhdGE6IGFueSxcclxuICBjb250cm9sOiBhbnksXHJcbiAgZm9ybTogRm9ybUdyb3VwXHJcbiAgZXJyb3I6IHsgaXNFcnJvcjogZmFsc2UsIG1zZzogXCJcIiB9O1xyXG59XHJcbiJdfQ==