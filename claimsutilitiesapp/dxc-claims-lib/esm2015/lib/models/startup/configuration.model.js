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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiY29uZmlndXJhdGlvbi5tb2RlbC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2R4Yy1jbGFpbXMtbGliLyIsInNvdXJjZXMiOlsibGliL21vZGVscy9zdGFydHVwL2NvbmZpZ3VyYXRpb24ubW9kZWwudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7Ozs7QUFPQSw2QkFTQzs7O0lBUkMseUJBQWtDOztJQUNsQywwQkFBZ0I7O0lBQ2hCLG9DQUEwQjs7SUFDMUIsMkJBQWlCOztJQUNqQiwyQkFBeUI7O0lBQ3pCLDZCQUFzQzs7SUFDdEMsMkJBQW9DOztJQUNwQywyQkFBb0M7OztBQUl0QyxNQUFZLGNBQWM7SUFDeEIsU0FBUyxHQUFBO0lBQ1QsSUFBSSxHQUFBO0lBQ0osTUFBTSxHQUFBO0VBQ1A7Ozs7Ozs7O0FBRUQsNkJBS0M7OztJQUpDLGdDQUFvQzs7SUFDcEMsb0NBQXVCOztJQUN2QixrQ0FBcUI7O0lBQ3JCLDJCQUFtQjs7Ozs7QUFHckIsbUNBSUM7OztJQUhDLDZDQUFzQjs7SUFDdEIseUNBQWtCOztJQUNsQiwrQ0FBeUI7Ozs7O0FBRzNCLHVCQW1CQzs7O0lBbEJDLDBDQUFnQzs7SUFDaEMsa0NBQXdCOztJQUN4Qiw4QkFBbUI7O0lBQ25CLGdDQUFxQjs7SUFDckIsZ0NBQXFCOztJQUNyQixpQ0FBNkI7O0lBQzdCLDRCQUFpQjs7SUFDakIsOEJBQW1COztJQUNuQix1Q0FBNkI7O0lBQzdCLDhCQUFtQjs7SUFDbkIsd0NBQTZCOztJQUM3Qiw2Q0FBa0M7O0lBQ2xDLHNDQUEyQjs7SUFDM0IsbUNBQXdCOztJQUN4QixtQ0FBd0I7O0lBQ3hCLDZCQUFvQjs7SUFDcEIsa0NBQXlCOztJQUN6QixvQ0FBeUI7Ozs7O0FBRzNCLDRCQUVDOzs7SUFEQyx1Q0FBd0I7Ozs7O0FBRzFCLHVCQU1DOzs7SUFMQywyQkFBZ0I7O0lBQ2hCLDhCQUFtQjs7SUFDbkIsOEJBQW1COztJQUNuQixnQ0FBcUI7O0lBQ3JCLDhCQUFtQjs7Ozs7QUFHckIsdUJBRUM7OztJQURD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QWM7O0lBQ2Qsc0NBQWM7O0lBQ2Qsd0NBQWlCOztJQUNqQix5Q0FBa0I7O0lBQ2xCLHFDQUFhOztJQUNiLDhDQUFzQjs7SUFDdEIsMENBQXVCOztJQUN2QixxREFBK0I7Ozs7O0FBR2pDLDRDQU9DOzs7SUFOQyx3Q0FBZ0I7O0lBQ2hCLHlDQUFxQzs7SUFDckMsc0NBQVU7O0lBQ1YseUNBQWE7O0lBQ2Isc0NBQWU7O0lBQ2YsdUNBQWtDIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgSUNvZGVzIH0gZnJvbSAnLi4vbG9va3VwL2xvb2t1cC5tb2RlbCc7XHJcbmltcG9ydCB7IEh0dHBQYXJhbXMgfSBmcm9tICdAYW5ndWxhci9jb21tb24vaHR0cCc7XHJcbmltcG9ydCB7IExpc3QgfSBmcm9tICdpbW11dGFibGUnO1xyXG5pbXBvcnQgeyBFTG9va3VwVHlwZSwgTW9kZSwgR3JpZE1vZGUgfSBmcm9tICcuLi9sb29rdXAvbG9va3VwJztcclxuaW1wb3J0IHsgRm9ybUdyb3VwIH0gZnJvbSAnQGFuZ3VsYXIvZm9ybXMnO1xyXG5pbXBvcnQgeyBFVXNlckxvb2t1cE9wdGlvbnMgfSBmcm9tICcuLi9sb29rdXAvbG9va3VwJ1xyXG5cclxuZXhwb3J0IGludGVyZmFjZSBJQ29uZmlnIHtcclxuICBTRVJWRVI6IHsgW2tleTogc3RyaW5nXTogc3RyaW5nIH07XHJcbiAgVElNRU9VVDogc3RyaW5nO1xyXG4gIEFVVEhFTlRJQ0FUSU9OS0VZOiBzdHJpbmc7XHJcbiAgSEVMUExJTks6IHN0cmluZztcclxuICBSRVFVSVJFRDogUmVxdWlyZWRGb3JtYXQ7XHJcbiAgQnV0dG9uSWNvbjogeyBba2V5OiBzdHJpbmddOiBzdHJpbmcgfTtcclxuICBTZXR0aW5nczogeyBba2V5OiBzdHJpbmddOiBzdHJpbmcgfTtcclxuICBSZXNvdXJjZTogeyBba2V5OiBzdHJpbmddOiBzdHJpbmcgfTtcclxufVxyXG5cclxuXHJcbmV4cG9ydCBlbnVtIFJlcXVpcmVkRm9ybWF0IHtcclxuICBVTkRFUkxJTkUsXHJcbiAgU1RBUixcclxuICBCT1JERVJcclxufVxyXG5cclxuZXhwb3J0IGludGVyZmFjZSBJRm9ybWF0IHtcclxuICBhZGRyZXNzQ29uZmlnOiBJQWRkcmVzc0F1dG9jb21wbGV0ZTtcclxuICBjb21tb25WYWxpZGF0aW9uczogYW55O1xyXG4gIHJlZ2lvbmFsRm9ybWF0czogYW55O1xyXG4gIHNldHRpbmdzOiBJU2V0dGluZztcclxufVxyXG5cclxuaW50ZXJmYWNlIElBZGRyZXNzQXV0b2NvbXBsZXRlIHtcclxuICBhcGlUeXBlVmVuZG9yOiBJQ29kZXM7XHJcbiAgbWluTGVuZ3RoOiBudW1iZXI7XHJcbiAgdXNlQXV0b0NvbXBsZXRlOiBib29sZWFuO1xyXG59XHJcblxyXG5pbnRlcmZhY2UgSVNldHRpbmcge1xyXG4gIGFsbG93Tm90ZUNsYWltYW50TGV2ZWw6IGJvb2xlYW47XHJcbiAgYWxsb3dTYXZlU3RhdGU6IGJvb2xlYW47XHJcbiAgYXR0YWNobWVudDogc3RyaW5nO1xyXG4gIGJhc2VDdXJyZW5jeTogSUNvZGVzO1xyXG4gIGJ1aWxkVmVyc2lvbjogc3RyaW5nO1xyXG4gIGdsb2JhbHNldHRpbmc6IEdsb2JhbFNldHRpbmc7XHJcbiAgZ3JpZFR5cGU6IHN0cmluZztcclxuICBnc3RuTGVuZ3RoOiBzdHJpbmc7XHJcbiAgaXNBbGxvd05vdGlmaWNhdGlvbjogYm9vbGVhbjtcclxuICBtZW1vSGVpZ2h0OiBzdHJpbmc7XHJcbiAgbm90aWZpY2F0aW9uRHVyYXRpb246IG51bWJlcjtcclxuICBub3RpZmljYXRpb25Qb3B1cER1cmF0aW9uOiBudW1iZXI7XHJcbiAgdG9hc3RlckRpc3BsYXlUaW1lOiBudW1iZXI7XHJcbiAgdHlwZWFoZWFkRW50aXR5OiBzdHJpbmc7XHJcbiAgdHlwZWFoZWFkT3RoZXJzOiBudW1iZXI7XHJcbiAgdXNlcmxvY2FsOiBJTG9jYWxlSTtcclxuICB1dGlsaXR5U2V0dGluZzogSVV0aWxpdHk7XHJcbiAgd2luZG93UG9wdXBDb3VudDogc3RyaW5nO1xyXG59XHJcblxyXG5pbnRlcmZhY2UgR2xvYmFsU2V0dGluZyB7XHJcbiAgaXNFbnRpdHlSb2xlT246IGJvb2xlYW47XHJcbn1cclxuXHJcbmludGVyZmFjZSBJTG9jYWxlSSB7XHJcbiAgY3VsdHVyZTogc3RyaW5nO1xyXG4gIGRhdGVGb3JtYXQ6IHN0cmluZztcclxuICBsYW5ndWFnZUlkOiBzdHJpbmc7XHJcbiAgbGFuZ3VhZ2VOYW1lOiBzdHJpbmc7XHJcbiAgdGltZUZvcm1hdDogc3RyaW5nO1xyXG59XHJcblxyXG5pbnRlcmZhY2UgSVV0aWxpdHkge1xyXG4gIGlzTm9SZXF1aXJlZEZpZWxkOiBib29sZWFuO1xyXG59XHJcblxyXG5cclxuZXhwb3J0IGVudW0gRUFjdGlvbiB7XHJcbiAgQURELFxyXG4gIE9OTE9BRCxcclxuICBPTlJFQURZLFxyXG4gIFJFTU9WRSxcclxuICBTRUxFQ1QsXHJcbiAgQ0hBTkdFLFxyXG4gIERFTEVURSxcclxuICBCTFVSLFxyXG4gIEZPQ1VTLFxyXG4gIFBBTkVMT1BFTixcclxuICBBVVRPQ09NUExFVEVJTklULFxyXG4gIE5PU0VMRUNURURST1csXHJcbiAgQkVGT1JFU0FWRSxcclxuICBFRElULFxyXG4gIEZPUk1ESVJUWVxyXG59XHJcblxyXG5leHBvcnQgaW50ZXJmYWNlIElSZXF1ZXN0IHtcclxuICB1cmw6IHN0cmluZztcclxuICBtZXRob2R0eXBlOiBFTWV0aG9kO1xyXG4gIHBhcmFtcz86IEh0dHBQYXJhbXM7XHJcbiAgYm9keT86IGFueTtcclxuICBzZXJ2ZXJTaWRlRmlsdGVyPzogYm9vbGVhbjtcclxufVxyXG5cclxuZXhwb3J0IGludGVyZmFjZSBJUmVzcG9uc2Uge1xyXG4gIF9lbWJlZGRlZDogQXJyYXk8YW55PjtcclxuICBjb3VudDogbnVtYmVyO1xyXG4gIHBhZ2VTaXplOiBudW1iZXI7XHJcbiAgY3VycmVudFBhZ2VOdW1iZXI6IG51bWJlcjtcclxuICBzdGFydDogbnVtYmVyO1xyXG4gIHRvdGFsOiBudW1iZXI7XHJcbiAgX2xpbmtzOiBhbnk7XHJcbn1cclxuXHJcbmV4cG9ydCBpbnRlcmZhY2UgSUFkZGl0aW9uYWxQYXJhbXMge1xyXG4gIGdyaWRJZDogc3RyaW5nO1xyXG4gIHRvdGFsQ291bnQ6IG51bWJlcjtcclxuICBwYWdlU2l6ZTogbnVtYmVyO1xyXG59XHJcblxyXG5leHBvcnQgZW51bSBFTWV0aG9kIHtcclxuICBHRVQsXHJcbiAgUE9TVCxcclxuICBQQVRDSCxcclxuICBQVVQsXHJcbiAgREVMRVRFXHJcbn1cclxuXHJcbmV4cG9ydCBpbnRlcmZhY2UgT3JnaEVudGl0eSB7XHJcbiAgc2hvcnRDb2RlOiBzdHJpbmc7XHJcbiAgbGFiZWw6IHN0cmluZztcclxuICB2YWx1ZTogbnVtYmVyO1xyXG59XHJcblxyXG5leHBvcnQgaW50ZXJmYWNlIEJ1dHRvbiB7XHJcbiAgcmVsOiBzdHJpbmc7XHJcbiAgdGl0bGU6IHN0cmluZztcclxuICB0eXBlPzogc3RyaW5nO1xyXG4gIGRpc2FibGVkPzogYm9vbGVhbjtcclxufVxyXG5cclxuZXhwb3J0IGludGVyZmFjZSBJRHJvcGRvd25PcHRpb24ge1xyXG4gIGxhYmVsPzogc3RyaW5nOyB2YWx1ZTogYW55OyBpY29uU3JjPzogc3RyaW5nXHJcbn1cclxuXHJcbmV4cG9ydCBlbnVtIEVGaWVsZHNUeXBlIHtcclxuICBjb2RlTG9va3VwID0gMCxcclxuICB1c2VyTG9va3VwID0gMSxcclxuICBkcm9wZG93biA9IDIsXHJcbiAgdGV4dElucHV0ID0gMyxcclxuICBkeGNEYXRlID0gNCxcclxuICBjaGVja2JveCA9IDUsXHJcbiAgdGV4dEFyZWEgPSA2XHJcbn1cclxuXHJcbmV4cG9ydCBpbnRlcmZhY2UgSUNvZGVMb29rdXBQcm9wZXJ0aWVzIGV4dGVuZHMgSUZpZWxkc0Jhc2VQcm9wZXJ0aWVzIHtcclxuICBsb29rdXBUeXBlOiBFTG9va3VwVHlwZSxcclxuICBtb2RlOiBNb2RlLFxyXG4gIGdyaWRNb2RlOiBHcmlkTW9kZSxcclxuICBrZXk6IHN0cmluZyxcclxuICBjb2RlUmVxdWVzdDogSVJlcXVlc3QsXHJcbiAgaXNBcHBseUNoYW5nZUV2ZW50OmJvb2xlYW5cclxufVxyXG5cclxuZXhwb3J0IGludGVyZmFjZSBJVXNlckxvb2t1cFByb3BlcnRpZXMgZXh0ZW5kcyBJRmllbGRzQmFzZVByb3BlcnRpZXMge1xyXG4gIGxvb2t1cFR5cGU6IEVMb29rdXBUeXBlLFxyXG4gIG1vZGU6IE1vZGUsXHJcbiAgZ3JpZE1vZGU6IEdyaWRNb2RlLFxyXG4gIGtleTogc3RyaW5nLFxyXG4gIHVzZXJMb29rdXBPcHRpb25zOkFycmF5PEVVc2VyTG9va3VwT3B0aW9ucz5cclxufVxyXG5cclxuZXhwb3J0IGludGVyZmFjZSBJRHJvcGRvd25Qcm9wZXJ0aWVzIGV4dGVuZHMgSUZpZWxkc0Jhc2VQcm9wZXJ0aWVzIHtcclxuICB0aGVtZT86IHN0cmluZyxcclxuICBtdWx0aXBsZTogYm9vbGVhbixcclxuICBvcHRpb25zOiBJRHJvcGRvd25PcHRpb25bXSxcclxuICBkaXNhYmxlUmlwcGxlPzogYm9vbGVhbixcclxuICBpY29uUG9zaXRpb24/OiBzdHJpbmcsXHJcbiAgdmlld1ZhbHVlOiBzdHJpbmcsXHJcbiAgbWFyZ2luOiBhbnksXHJcbiAgaXNBcHBseUNoYW5nZUV2ZW50OmJvb2xlYW5cclxufVxyXG5cclxuZXhwb3J0IGludGVyZmFjZSBJQ2hlY2tib3hQcm9wZXJ0aWVzIGV4dGVuZHMgSUZpZWxkc0Jhc2VQcm9wZXJ0aWVzIHtcclxuICBpZDogc3RyaW5nLFxyXG4gIHRoZW1lOiBzdHJpbmcsXHJcbiAgdmFsdWU6IHN0cmluZyxcclxuICBjaGVja2VkOiBib29sZWFuLFxyXG4gIGFyaWFsYWJlbGxlZGJ5OnN0cmluZyxcclxuICBkaXNhYmxlUmlwcGxlOiBib29sZWFuLFxyXG4gIGxhYmVsUG9zaXRpb246IHN0cmluZyxcclxuICBtYXJnaW46IHN0cmluZyxcclxuICBzaXplOiBhbnk7XHJcbn1cclxuXHJcbmV4cG9ydCBpbnRlcmZhY2UgSVRleHRJbnB1dFByb3BlcnRpZXMgZXh0ZW5kcyBJRmllbGRzQmFzZVByb3BlcnRpZXMge1xyXG4gIHByZWZpeD86IHN0cmluZztcclxuICBzdWZmaXg/OiBzdHJpbmc7XHJcbiAgcHJlZml4SWNvblNyYz86IHN0cmluZztcclxuICBzdWZmaXhJY29uU3JjPzogc3RyaW5nO1xyXG4gIHRoZW1lPzogc3RyaW5nO1xyXG4gIG11bHRpbGluZTogYm9vbGVhbjtcclxuICBpbnZhbGlkPzogYm9vbGVhbjtcclxuICBhc3Npc3RpdmVUZXh0Pzogc3RyaW5nO1xyXG4gIG1hcmdpbj86IGFueTtcclxuICBzaXplPzogc3RyaW5nO1xyXG4gIHR5cGU/OiBzdHJpbmc7XHJcbn1cclxuXHJcbmV4cG9ydCBpbnRlcmZhY2UgSVRleHRBcmVhSW5wdXRQcm9wZXJ0aWVzIGV4dGVuZHMgSUZpZWxkc0Jhc2VQcm9wZXJ0aWVzIHtcclxuICBpZDogc3RyaW5nO1xyXG4gIGF1dG9zaXplTWF4Um93czogbnVtYmVyO1xyXG4gIGF1dG9zaXplTWluUm93czogbnVtYmVyO1xyXG4gIHRleHRhcmVhQXV0b3NpemU/OiBib29sZWFuO1xyXG4gIHZhbHVlOiBzdHJpbmc7XHJcbiAgbWF4TGVuZ3RoOiBudW1iZXI7XHJcbn1cclxuXHJcbmV4cG9ydCBpbnRlcmZhY2UgSURhdGVQcm9wZXJ0aWVzIGV4dGVuZHMgSUZpZWxkc0Jhc2VQcm9wZXJ0aWVzIHtcclxuICBmb3JtYXQ6IHN0cmluZyxcclxuICB0aGVtZTogc3RyaW5nLFxyXG4gIGljb25TcmM/OiBzdHJpbmcsXHJcbiAgYXNzaXN0aXZlVGV4dD86IHN0cmluZyxcclxuICBpbnZhbGlkOiBib29sZWFuLFxyXG4gIGRpc2FibGVSaXBwbGU6IGJvb2xlYW4sXHJcbiAgbWFyZ2luPzogc3RyaW5nLFxyXG4gIHNpemU/OiBzdHJpbmdcclxufVxyXG5cclxuXHJcbmV4cG9ydCBpbnRlcmZhY2UgSUZpZWxkc0Jhc2VQcm9wZXJ0aWVzIHtcclxuICBkaXNhYmxlZDogYm9vbGVhbixcclxuICByZWFkb25seTogYm9vbGVhbixcclxuICBsYWJlbDogc3RyaW5nLFxyXG4gIHN0eWxlOiBzdHJpbmcsXHJcbiAgdmlzaWJsZTogYm9vbGVhbixcclxuICByZXF1aXJlZDogYm9vbGVhbixcclxuICBuYW1lOiBzdHJpbmcsXHJcbiAgdmFsdWVQcm9wZXJ0eTogc3RyaW5nLFxyXG4gIGZpZWxkVHlwZTogRUZpZWxkc1R5cGUsXHJcbiAgY29udHJvbENoYW5nZVJlcXVlc3Q/OiBJUmVxdWVzdFxyXG59XHJcblxyXG5leHBvcnQgaW50ZXJmYWNlIElGb3JtVXBkYXRlRXZlbnRGb3JtYXR7XHJcbiAgYWN0aW9uOiBFQWN0aW9uLFxyXG4gIGNvbHVtbnM6IExpc3Q8SUZpZWxkc0Jhc2VQcm9wZXJ0aWVzPixcclxuICBkYXRhOiBhbnksXHJcbiAgY29udHJvbDogYW55LFxyXG4gIGZvcm06IEZvcm1Hcm91cFxyXG4gIGVycm9yOiB7aXNFcnJvcjogZmFsc2UsIG1zZyA6IFwiXCJ9O1xyXG59XHJcbiJdfQ==