import { Injectable, ɵɵdefineInjectable, ɵɵinject, Component, Injector, INJECTOR, NgModule, EventEmitter, Input, Output, ElementRef, Renderer2, ViewChild, ChangeDetectionStrategy, ChangeDetectorRef, forwardRef, HostBinding, ViewEncapsulation, ContentChild, TemplateRef, HostListener, Inject, Pipe } from '@angular/core';
import { LocalStorageService } from 'angular-2-local-storage';
import { HttpClient, HttpHeaders, HttpResponse, HttpErrorResponse, HttpClientModule, HTTP_INTERCEPTORS, HttpParams } from '@angular/common/http';
import { trigger, state, style, transition, animate, keyframes } from '@angular/animations';
import { Toast, ToastrService, ToastPackage, ToastrModule, ToastContainerModule } from 'ngx-toastr';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';
import { CommonModule, DatePipe } from '@angular/common';
import { FormsModule, ReactiveFormsModule, FormControl, NG_VALUE_ACCESSOR, Validators, FormBuilder, ControlContainer } from '@angular/forms';
import { tap, startWith, map, distinctUntilChanged, delay, debounceTime, switchMap, finalize, take } from 'rxjs/operators';
import { Subject, BehaviorSubject, Observable, of } from 'rxjs';
import { CookieService } from 'ngx-cookie-service';
import { Router, RouterModule } from '@angular/router';
import { CognitoUserPool, CognitoIdToken, CognitoAccessToken, CognitoUserSession, CognitoUser, CognitoRefreshToken } from 'amazon-cognito-identity-js';
import { MdePopoverModule } from '@material-extended/mde';
import { MatTooltipModule, MatIconModule, MatInputModule, MatAutocompleteModule, MatChipsModule, MatSelectModule, MatListModule, MatMenuModule, MatCardModule, MatCheckboxModule, MatRadioModule, MatFormFieldModule, MatOptionModule, MatTabsModule, MatSidenavModule, MAT_DATE_LOCALE, DateAdapter, MAT_DATE_FORMATS, MAT_DIALOG_DATA, MatDialogRef, MatDialog, MatTableDataSource, MatPaginator, MatSort, MatTableModule, MatPaginatorModule, MatDialogModule, MatButtonModule, MatGridListModule, MatSortModule, MatDatepickerModule, MatNativeDateModule } from '@angular/material';
import { ENTER, COMMA } from '@angular/cdk/keycodes';
import { MatAutocompleteTrigger } from '@angular/material/autocomplete';
import { List, fromJS, Map } from 'immutable';
import { saveAs } from 'file-saver';
import pdfMake from 'pdfmake/build/pdfmake';
import pdfFonts from 'pdfmake/build/vfs_fonts';
import { utils, write } from 'xlsx';
import { AgGridModule } from 'ag-grid-angular';
import { DxcPaginatorModule, DxcCheckboxModule, DXCInputTextModule, DxcButtonModule, DxcBoxModule, DXCSelectModule, DXCDialogModule, DxcDateModule, DxcSpinnerModule, DxcAccordionModule } from 'dxc-ngx-cdk';
import { InfiniteScrollModule } from 'ngx-infinite-scroll';
import { css } from 'emotion';
import { AutofocusModule } from 'angular-autofocus-fix';
import '@angular/material/select';
import { NgxMaterialTimepickerModule } from 'ngx-material-timepicker';
import { MomentDateAdapter } from '@angular/material-moment-adapter';
import { MAT_FORM_FIELD_DEFAULT_OPTIONS } from '@angular/material/form-field';
import * as moment_ from 'moment';
import { MatDialog as MatDialog$1 } from '@angular/material/dialog';
import { orderBy } from 'lodash';
import { FroalaEditorModule } from 'angular-froala-wysiwyg';
import 'froala-editor/js/plugins/align.min.js';
import 'froala-editor/js/plugins/char_counter.min.js';
import 'froala-editor/js/plugins/code_beautifier.min.js';
import 'froala-editor/js/plugins/code_view.min.js';
import 'froala-editor/js/plugins/colors.min.js';
import 'froala-editor/js/plugins/entities.min.js';
import 'froala-editor/js/plugins/font_family.min.js';
import 'froala-editor/js/plugins/font_size.min.js';
import 'froala-editor/js/plugins/fullscreen.min.js';
import 'froala-editor/js/plugins/inline_style.min.js';
import 'froala-editor/js/plugins/line_breaker.min.js';
import 'froala-editor/js/plugins/link.min.js';
import 'froala-editor/js/plugins/lists.min.js';
import 'froala-editor/js/plugins/paragraph_format.min.js';
import 'froala-editor/js/plugins/quote.min.js';
import 'froala-editor/js/plugins/save.min.js';
import 'froala-editor/js/plugins/table.min.js';
import 'froala-editor/js/plugins/url.min.js';
import 'froala-editor/js/plugins/word_paste.min.js';
import { showHint, defineExtension, copyState, StringStream, innerMode, Pos } from 'codemirror/lib/codemirror';
import { CodemirrorModule } from '@ctrl/ngx-codemirror';
import 'codemirror/mode/vb/vb';
import 'codemirror/mode/clike/clike';
import 'codemirror/addon/hint/show-hint';
import 'codemirror/addon/hint/css-hint';
import { DomSanitizer } from '@angular/platform-browser';

/**
 * @fileoverview added by tsickle
 * Generated from: lib/models/startup/configuration.model.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
/**
 * @record
 */
function IConfig() { }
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
RequiredFormat[RequiredFormat.UNDERLINE] = 'UNDERLINE';
RequiredFormat[RequiredFormat.STAR] = 'STAR';
RequiredFormat[RequiredFormat.BORDER] = 'BORDER';
/** @enum {number} */
const ViewMode = {
    NONE: 0,
    TAB: 1,
    ACCORDIAN: 2,
};
ViewMode[ViewMode.NONE] = 'NONE';
ViewMode[ViewMode.TAB] = 'TAB';
ViewMode[ViewMode.ACCORDIAN] = 'ACCORDIAN';
/**
 * @record
 */
function IFormat() { }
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
function IRequest() { }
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
function IResponse() { }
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
function IAdditionalParams() { }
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
EMethod[EMethod.GET] = 'GET';
EMethod[EMethod.POST] = 'POST';
EMethod[EMethod.PATCH] = 'PATCH';
EMethod[EMethod.PUT] = 'PUT';
EMethod[EMethod.DELETE] = 'DELETE';
/**
 * @record
 */
function OrghEntity() { }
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
function Button() { }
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
function IDropdownOption() { }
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
function ICodeLookupProperties() { }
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
function IOrghLookupProperties() { }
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
function IUserLookupProperties() { }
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
function IDropdownProperties() { }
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
function ICheckboxProperties() { }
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
function ITextInputProperties() { }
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
function ITextAreaInputProperties() { }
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
function IDateProperties() { }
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
function IFieldsBaseProperties() { }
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
function IFormUpdateEventFormat() { }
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

/**
 * @fileoverview added by tsickle
 * Generated from: lib/services/httpconfiguration/httpcall.service.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class HttpcallService {
    /**
     * @param {?} http
     * @param {?} _localStorageService
     */
    constructor(http, _localStorageService) {
        this.http = http;
        this._localStorageService = _localStorageService;
        this.processExecution = (/**
         * @return {?}
         */
        () => {
            if (sessionStorage.getItem('session') != null &&
                (this._localStorageService.get('session') == null ||
                    this._localStorageService.get('session') === '')) {
                this._localStorageService.set('session', sessionStorage.getItem('session'));
            }
            if (this._localStorageService.get('session') != null &&
                sessionStorage.getItem('session') == null) {
                //Now we remove localStorage for session if sessionStorage does not have session
                this._localStorageService.remove('session');
            }
            if ((this._localStorageService.get('session') != null && sessionStorage.getItem('session') != null) && (this._localStorageService.get('session') != sessionStorage.getItem('session'))) {
                sessionStorage.setItem('session', this._localStorageService.get('session'));
            }
        });
    }
    /**
     * @template T
     * @param {?} url
     * @param {?=} paramsQ
     * @return {?}
     */
    get(url, paramsQ) {
        this.processExecution();
        return this.http.get(url, { params: paramsQ });
    }
    /**
     * @template T
     * @param {?} url
     * @param {?} body
     * @param {?=} paramsQ
     * @return {?}
     */
    post(url, body, paramsQ) {
        this.processExecution();
        return this.http.post(url, body, { params: paramsQ });
    }
    /**
     * @template T
     * @param {?} url
     * @param {?} body
     * @return {?}
     */
    put(url, body) {
        this.processExecution();
        return this.http.put(url, body);
    }
    /**
     * @template T
     * @param {?} url
     * @return {?}
     */
    delete(url) {
        this.processExecution();
        return this.http.delete(url);
    }
    /**
     * @template T
     * @param {?} url
     * @param {?} body
     * @return {?}
     */
    patch(url, body) {
        this.processExecution();
        return this.http.patch(url, body);
    }
    /**
     * @template T
     * @param {?} url
     * @param {?=} optionsData
     * @return {?}
     */
    getWithHeaders(url, optionsData) {
        return this.http.get(url, optionsData);
    }
    /**
     * @template T
     * @param {?} url
     * @param {?} body
     * @param {?=} optionsData
     * @return {?}
     */
    postWithHeaders(url, body, optionsData) {
        return this.http.post(url, body, optionsData);
    }
}
HttpcallService.decorators = [
    { type: Injectable, args: [{
                providedIn: 'root'
            },] }
];
/** @nocollapse */
HttpcallService.ctorParameters = () => [
    { type: HttpClient },
    { type: LocalStorageService }
];
/** @nocollapse */ HttpcallService.ngInjectableDef = ɵɵdefineInjectable({ factory: function HttpcallService_Factory() { return new HttpcallService(ɵɵinject(HttpClient), ɵɵinject(LocalStorageService)); }, token: HttpcallService, providedIn: "root" });
if (false) {
    /** @type {?} */
    HttpcallService.prototype.processExecution;
    /**
     * @type {?}
     * @private
     */
    HttpcallService.prototype.http;
    /**
     * @type {?}
     * @private
     */
    HttpcallService.prototype._localStorageService;
}

/**
 * @fileoverview added by tsickle
 * Generated from: lib/service-resource.constant.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
/** @type {?} */
const baseCodesPath = 'codestable/{codetable}/codes';
/** @type {?} */
const baseResourcePath = 'pages/{pageid}/resources?format=all';
/** @type {?} */
const baseGridStatePath = 'grids/{gridid}/state';
/** @type {?} */
const baseUsersPath = 'users';
/** @type {?} */
const baseGroupsPath = 'groups';
/** @type {?} */
const tpacodemappingURL = 'generalsystemparameter/tpacodemappings';
/** @type {?} */
const tpacodemappingdeleteURL = 'generalsystemparameter/tpacodemappings/{tpaId}';
/** @type {?} */
const scheduledateURL = 'paymentparameter/scheduledates';
/** @type {?} */
const supplementalfieldsURL = 'supplementaltables/grids/{gridId}/fields';
/** @type {?} */
const scheduledatedeleteURL = 'paymentparameter/scheduledates/{scheduleId}';
/** @type {?} */
const financialkeyURL = 'paymentparameter/financialkeys/{keyId}';
/** @type {?} */
const financialkeyControlDataURL = 'paymentparameter/lineofbusiness/{lobId}/financialcriterias';
/** @type {?} */
const financialkeydeleteURL = 'paymentparameter/financialkeys/{rowId}';
/** @type {?} */
const financiallistURL = 'paymentparameter/financialkeys';
/** @type {?} */
const financialKeySetingURL = 'paymentparameter/financialkeytypes/{financialkeytypeId}';
/** @type {?} */
const deductibleMappingURL = 'lineofbusinesses/{lobCode}/deductibleReserveMappings';
/** @type {?} */
const deductibleMappingDeleteURL = 'lineofbusinesses/{lobCode}/deductibleReserveMappings/{mappingRowId}';
/** @type {?} */
const scriptEditorRoute = { base: 'scripts', delete: '{scriptId}', get: '{scriptId}' };
/** @type {?} */
const scriptEditorTemplateRoute = { base: 'scripttemplates' };
/** @type {?} */
const scriptModelsRoute = { base: 'scriptmodels' };
/** @type {?} */
const scriptServiceRoute = { base: 'scriptservice' };
/** @type {?} */
const indexListUrl = '{formname}/{tablename}/indexes';
/** @type {?} */
const indexCreateUrl = '{formname}/{tablename}/indexes';
/** @type {?} */
const fieldListUrl = '{formname}/{tablename}/controls';
/** @type {?} */
const fieldCreateUrl = '{formname}/{tablename}/controls/{controlId}';
/** @enum {string} */
const ServiceRequest = {
    CLAIMSERVER: "CLAIMSERVER",
    CODESERVER: "CODESERVER",
    ENTITYSERVER: "ENTITYSERVER",
    RESOURCESERVER: "RESOURCESERVER",
    UTITILTYSERVER: "UTITILTYSERVER",
    RMASERVER: "RMASERVER",
    CLAIMSROOTURI: "CLAIMSROOTURI",
    USERSERVER: "USERSERVER",
    WORKFLOW: "WORKFLOWSERVER",
};

/**
 * @fileoverview added by tsickle
 * Generated from: lib/services/startup/configurationsetup.service.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class ConfigurationsetupService {
    constructor() {
        this.config = (/**
         * @param {?=} config
         * @return {?}
         */
        (config) => {
            this.configservice = config;
            return this.configservice;
        });
    }
    /**
     * @param {?} serviceRequest
     * @param {?} config
     * @return {?}
     */
    getServer(serviceRequest, config) {
        /** @type {?} */
        let server = '';
        server = config.SERVER[serviceRequest];
        if (server === undefined || server === null) {
            server = config.SERVER[ServiceRequest.CLAIMSROOTURI];
        }
        return server;
    }
}
ConfigurationsetupService.decorators = [
    { type: Injectable, args: [{
                providedIn: 'root'
            },] }
];
/** @nocollapse */
ConfigurationsetupService.ctorParameters = () => [];
/** @nocollapse */ ConfigurationsetupService.ngInjectableDef = ɵɵdefineInjectable({ factory: function ConfigurationsetupService_Factory() { return new ConfigurationsetupService(); }, token: ConfigurationsetupService, providedIn: "root" });
if (false) {
    /** @type {?} */
    ConfigurationsetupService.prototype.configservice;
    /** @type {?} */
    ConfigurationsetupService.prototype.config;
}

/**
 * @fileoverview added by tsickle
 * Generated from: lib/services/httpconfiguration/resourcerequest.service.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class ResourceRequestService {
    /**
     * @param {?} config
     * @param {?} serviceRequest
     */
    constructor(config, serviceRequest) {
        this.config = config;
        this.serviceRequest = serviceRequest;
    }
    /**
     * @param {?} request
     * @return {?}
     */
    claimResource(request) {
        /** @type {?} */
        const server = this.getServer(ServiceRequest.CLAIMSERVER, this.config.configservice);
        request.url = server + '/' + request.url;
        return this.resourceRequest(request);
    }
    /**
     * @param {?} request
     * @param {?=} allowOverideServer
     * @return {?}
     */
    utilityResource(request, allowOverideServer = false) {
        if (!allowOverideServer) {
            /** @type {?} */
            const server = this.getServer(ServiceRequest.UTITILTYSERVER, this.config.configservice);
            request.url = server + '/' + request.url;
        }
        return this.resourceRequest(request);
    }
    /**
     * @param {?} request
     * @param {?=} allowOverideServer
     * @return {?}
     */
    workFlowResource(request, allowOverideServer = false) {
        if (!allowOverideServer) {
            /** @type {?} */
            const server = this.getServer(ServiceRequest.WORKFLOW, this.config.configservice);
            request.url = server + '/' + request.url;
        }
        return this.resourceRequest(request);
    }
    /**
     * @param {?} request
     * @return {?}
     */
    codesResource(request) {
        /** @type {?} */
        const server = this.getServer(ServiceRequest.CODESERVER, this.config.configservice);
        request.url = server + '/' + request.url;
        return this.resourceRequest(request);
    }
    /**
     * @param {?} request
     * @return {?}
     */
    userResource(request) {
        /** @type {?} */
        const server = this.getServer(ServiceRequest.USERSERVER, this.config.configservice);
        request.url = server + '/' + request.url;
        return this.resourceRequest(request);
    }
    /**
     * @param {?} request
     * @return {?}
     */
    multiLingualResource(request) {
        /** @type {?} */
        const server = this.getServer(ServiceRequest.RESOURCESERVER, this.config.configservice);
        request.url = server + '/' + request.url;
        return this.resourceRequest(request);
    }
    /**
     * @param {?} request
     * @return {?}
     */
    claimAPIResource(request) {
        /** @type {?} */
        const server = this.getServer(ServiceRequest.RMASERVER, this.config.configservice);
        request.url = server + '/' + request.url;
        return this.resourceRequest(request);
    }
    /**
     * @param {?} href
     * @return {?}
     */
    createClaimAPIPath(href) {
        return this.getServer(ServiceRequest.RMASERVER, this.config.configservice) + '/' + href;
    }
    /**
     * @param {?} href
     * @return {?}
     */
    createClaimPath(href) {
        return this.getServer(ServiceRequest.CLAIMSERVER, this.config.configservice) + '/' + href;
    }
    /**
     * @param {?} href
     * @return {?}
     */
    createUserPath(href) {
        return this.getServer(ServiceRequest.USERSERVER, this.config.configservice) + '/' + href;
    }
    /**
     * @param {?} href
     * @return {?}
     */
    createCodePath(href) {
        return this.getServer(ServiceRequest.CODESERVER, this.config.configservice) + '/' + href;
    }
    /**
     * @param {?} href
     * @return {?}
     */
    createUtiltyPath(href) {
        return this.getServer(ServiceRequest.UTITILTYSERVER, this.config.configservice) + '/' + href;
    }
    /**
     * @param {?} href
     * @return {?}
     */
    createResourcePath(href) {
        return this.getServer(ServiceRequest.RESOURCESERVER, this.config.configservice) + '/' + href;
    }
    /**
     * @param {?} href
     * @return {?}
     */
    createWorkFlowPath(href) {
        return this.getServer(ServiceRequest.WORKFLOW, this.config.configservice) + '/' + href;
    }
    /**
     * @param {?} href
     * @return {?}
     */
    createEnitiyPath(href) {
        return this.getServer(ServiceRequest.ENTITYSERVER, this.config.configservice) + '/' + href;
    }
    /**
     * @private
     * @param {?} request
     * @return {?}
     */
    resourceRequest(request) {
        switch (request.methodtype) {
            case EMethod.GET:
                return this.serviceRequest.get(request.url, request.params);
                break;
            case EMethod.PATCH:
                return this.serviceRequest.patch(request.url, request.body);
                break;
            case EMethod.PUT:
                return this.serviceRequest.put(request.url, request.body);
                break;
            case EMethod.POST:
                return this.serviceRequest.post(request.url, request.body, request.params);
            case EMethod.DELETE:
                return this.serviceRequest.delete(request.url);
                break;
            default:
                break;
        }
    }
    /**
     * @private
     * @param {?} serviceRequest
     * @param {?} config
     * @return {?}
     */
    getServer(serviceRequest, config) {
        /** @type {?} */
        let server = '';
        server = config.SERVER[serviceRequest];
        if (server === undefined || server === null) {
            server = config.SERVER[ServiceRequest.CLAIMSROOTURI];
        }
        return server;
    }
}
ResourceRequestService.decorators = [
    { type: Injectable, args: [{
                providedIn: 'root'
            },] }
];
/** @nocollapse */
ResourceRequestService.ctorParameters = () => [
    { type: ConfigurationsetupService },
    { type: HttpcallService }
];
/** @nocollapse */ ResourceRequestService.ngInjectableDef = ɵɵdefineInjectable({ factory: function ResourceRequestService_Factory() { return new ResourceRequestService(ɵɵinject(ConfigurationsetupService), ɵɵinject(HttpcallService)); }, token: ResourceRequestService, providedIn: "root" });
if (false) {
    /**
     * @type {?}
     * @private
     */
    ResourceRequestService.prototype.config;
    /**
     * @type {?}
     * @private
     */
    ResourceRequestService.prototype.serviceRequest;
}

/**
 * @fileoverview added by tsickle
 * Generated from: lib/services/toaster/message.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class MessageToast extends Toast {
    // constructor is only necessary when not using AoT
    /**
     * @param {?} toastrService
     * @param {?} toastPackage
     */
    constructor(toastrService, toastPackage) {
        super(toastrService, toastPackage);
        this.toastrService = toastrService;
        this.toastPackage = toastPackage;
        // used for demo purposes
        this.undoString = 'undo';
    }
    /**
     * @param {?} event
     * @return {?}
     */
    action(event) {
        event.stopPropagation();
        this.undoString = 'undid';
        this.toastPackage.triggerAction();
        return false;
    }
}
MessageToast.decorators = [
    { type: Component, args: [{
                selector: '[pink-toast-component]',
                template: `
  <div class="row" [style.display]="state.value === 'inactive' ? 'none' : ''">
    <div class="col-9">
      <div *ngIf="title" [class]="options.titleClass" [attr.aria-label]="title">
        {{ title }}
      </div>
      <div *ngIf="message && options.enableHtml" role="alert" aria-live="polite"
        [class]="options.messageClass" [innerHTML]="message">
      </div>
      <div *ngIf="message && !options.enableHtml" role="alert" aria-live="polite"
        [class]="options.messageClass" [attr.aria-label]="message">
        {{ message }}
      </div>
    </div>
    <div class="col-3 text-right">
      <!-- <a *ngIf="!options.closeButton" class="btn btn-pink btn-sm" (click)="action($event)">
        {{ undoString }}
      </a> -->
      <a *ngIf="options.closeButton" (click)="remove()" class="btn btn-pink btn-sm">
        close
      </a>
    </div>
  </div>
  <div *ngIf="options.progressBar">
    <div class="toast-progress" [style.width]="width + '%'"></div>
  </div>
  `,
                animations: [
                    trigger('flyInOut', [
                        state('inactive', style({
                            opacity: 0,
                        })),
                        transition('inactive => active', animate('400ms ease-out', keyframes([
                            style({
                                transform: 'translate3d(100%, 0, 0) skewX(-30deg)',
                                opacity: 0,
                            }),
                            style({
                                transform: 'skewX(20deg)',
                                opacity: 1,
                            }),
                            style({
                                transform: 'skewX(-5deg)',
                                opacity: 1,
                            }),
                            style({
                                transform: 'none',
                                opacity: 1,
                            }),
                        ]))),
                        transition('active => removed', animate('400ms ease-out', keyframes([
                            style({
                                opacity: 1,
                            }),
                            style({
                                transform: 'translate3d(100%, 0, 0) skewX(30deg)',
                                opacity: 0,
                            }),
                        ]))),
                    ]),
                ],
                preserveWhitespaces: false,
                styles: [`
    :host {
      /* background-color: #cb2431; */
      position: relative;
      overflow: hidden;
      margin: 0 0 6px;
      padding: 10px 10px 10px 10px;
      width: 300px;
      border-radius: 3px 3px 3px 3px;
      color: #FFFFFF;
      pointer-events: all;
      cursor: pointer;
    }
    .btn-pink {
      -webkit-backface-visibility: hidden;
      -webkit-transform: translateZ(0);
    }
  `]
            }] }
];
/** @nocollapse */
MessageToast.ctorParameters = () => [
    { type: ToastrService },
    { type: ToastPackage }
];
if (false) {
    /** @type {?} */
    MessageToast.prototype.undoString;
    /**
     * @type {?}
     * @protected
     */
    MessageToast.prototype.toastrService;
    /** @type {?} */
    MessageToast.prototype.toastPackage;
}

/**
 * @fileoverview added by tsickle
 * Generated from: lib/services/toaster/message.service.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class MessageService {
    /**
     * @param {?} toastr
     * @param {?} config
     */
    constructor(toastr, config) {
        this.toastr = toastr;
        this.config = config;
        this.toasterTime = 2000;
    }
    /**
     * @param {?} message
     * @param {?=} header
     * @return {?}
     */
    Success(message, header) {
        this.toastr.success(message, header, {
            timeOut: parseInt(this.config.configservice.Settings.toasterDisplayTime, 0),
            positionClass: 'toast-bottom-right',
        });
    }
    /**
     * @param {?} message
     * @param {?=} header
     * @param {?=} source
     * @return {?}
     */
    Error(message, header, source) {
        /** @type {?} */
        var toasterDisplayTime = "2000";
        /** @type {?} */
        let activeToast = this.toastr.error(message, header, {
            disableTimeOut: true,
            positionClass: 'toast-top-full-width',
        });
        activeToast.onHidden.subscribe((/**
         * @param {?} response
         * @return {?}
         */
        (response) => {
            try {
                if (window.document.getElementById(source) != null) {
                    if (window.document.getElementById(source).getElementsByTagName('input')[0] != undefined) {
                        window.document.getElementById(source).getElementsByTagName('input')[0].focus();
                    }
                    else {
                        window.document.getElementById(source).focus();
                    }
                }
            }
            catch (ex) {
                console.log(ex);
            }
        }));
    }
    /**
     * @param {?} message
     * @param {?=} header
     * @return {?}
     */
    Warning(message, header) {
        this.toastr.warning(message, header, {
            disableTimeOut: true,
            positionClass: 'toast-top-full',
        });
    }
    /**
     * @param {?} message
     * @param {?=} header
     * @return {?}
     */
    Info(message, header) {
        this.toastr.info(message, header, {
            disableTimeOut: true,
            positionClass: 'toast-bottom-right',
        });
    }
    /**
     * @param {?=} toastId
     * @return {?}
     */
    Clear(toastId) {
        this.toastr.clear(toastId);
    }
    /**
     * @private
     * @param {?} message
     * @return {?}
     */
    Custom(message) {
    }
}
MessageService.decorators = [
    { type: Injectable, args: [{
                providedIn: 'root'
            },] }
];
/** @nocollapse */
MessageService.ctorParameters = () => [
    { type: ToastrService },
    { type: ConfigurationsetupService }
];
/** @nocollapse */ MessageService.ngInjectableDef = ɵɵdefineInjectable({ factory: function MessageService_Factory() { return new MessageService(ɵɵinject(ToastrService), ɵɵinject(ConfigurationsetupService)); }, token: MessageService, providedIn: "root" });
if (false) {
    /** @type {?} */
    MessageService.prototype.toasterTime;
    /**
     * @type {?}
     * @private
     */
    MessageService.prototype.toastr;
    /**
     * @type {?}
     * @private
     */
    MessageService.prototype.config;
}

/**
 * @fileoverview added by tsickle
 * Generated from: lib/services/spinner/loader.service.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
/**
 * @record
 */
function LoaderState() { }
if (false) {
    /** @type {?} */
    LoaderState.prototype.show;
}
class LoaderService {
    constructor() {
        this.loaderSubject = new Subject();
        this.loaderState = this.loaderSubject.asObservable();
    }
    /**
     * @return {?}
     */
    show() {
        this.loaderSubject.next({ show: true });
    }
    /**
     * @return {?}
     */
    hide() {
        this.loaderSubject.next({ show: false });
    }
}
LoaderService.decorators = [
    { type: Injectable, args: [{
                providedIn: 'root'
            },] }
];
/** @nocollapse */
LoaderService.ctorParameters = () => [];
/** @nocollapse */ LoaderService.ngInjectableDef = ɵɵdefineInjectable({ factory: function LoaderService_Factory() { return new LoaderService(); }, token: LoaderService, providedIn: "root" });
if (false) {
    /**
     * @type {?}
     * @private
     */
    LoaderService.prototype.loaderSubject;
    /** @type {?} */
    LoaderService.prototype.loaderState;
}

/**
 * @fileoverview added by tsickle
 * Generated from: lib/services/httpconfiguration/interceptor.service.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class InterceptorService {
    /**
     * @param {?} http
     * @param {?} injector
     * @param {?} _localStorageService
     * @param {?} config
     * @param {?} cookieService
     * @param {?} router
     */
    constructor(http, injector, _localStorageService, config, cookieService, router) {
        this.http = http;
        this.injector = injector;
        this._localStorageService = _localStorageService;
        this.config = config;
        this.cookieService = cookieService;
        this.router = router;
        this._prefixChild = '';
        this.processRequest = (/**
         * @return {?}
         */
        () => {
            try {
                this._prefixChild = this._localStorageService['prefixChild'] != null ? this._localStorageService['prefixChild'] : '';
                /** @type {?} */
                const configData = this.config.configservice;
                /** @type {?} */
                const newDateTime = new Date().getTime() / 1000;
                /** @type {?} */
                const newTime = Math.trunc(newDateTime);
                /** @type {?} */
                const currentAccessToken = (/** @type {?} */ (this._localStorageService.get(`${this._prefixChild}session`)));
                /** @type {?} */
                const isCognitoAuthentication = this._localStorageService.get('isCognitoAuthentication');
                /** @type {?} */
                let injector = this.injector;
                if (currentAccessToken != null && isCognitoAuthentication != null && isCognitoAuthentication == "true") {
                    /** @type {?} */
                    const splitToken = currentAccessToken.split('.');
                    /** @type {?} */
                    const decodeToken = atob(splitToken[1]);
                    /** @type {?} */
                    const tokenObj = JSON.parse(decodeToken);
                    /** @type {?} */
                    const newTimeMin = ((newTime) + (5 * 60));
                    /** @type {?} */
                    let refreshedAccessToken;
                    /** @type {?} */
                    let refreshedIdToken;
                    if (newTimeMin > tokenObj.exp && !(this._localStorageService.get('refreshtokenstatus'))) {
                        this._localStorageService.set('refreshtokenstatus', true);
                        /** @type {?} */
                        const userpooldata = {
                            UserPoolId: this._localStorageService.get('cognito-UserPoolId'),
                            ClientId: this._localStorageService.get('cognito-UserPoolClientId')
                        };
                        /** @type {?} */
                        const userPool = new CognitoUserPool(userpooldata);
                        /** @type {?} */
                        const userData = {
                            Username: tokenObj.username,
                            Pool: userPool
                        };
                        /** @type {?} */
                        const IdToken = new CognitoIdToken({ IdToken: this._localStorageService.get('cognito-idToken') });
                        /** @type {?} */
                        const AccessToken = new CognitoAccessToken({ AccessToken: this._localStorageService.get('cognito-accesstoken') });
                        /** @type {?} */
                        const tokenData = { IdToken, AccessToken };
                        /** @type {?} */
                        const session = new CognitoUserSession(tokenData);
                        /** @type {?} */
                        const sessionData = {
                            IdToken: this._localStorageService.get('cognito-idToken'),
                            AccessToken: this._localStorageService.get('cognito-accesstoken'),
                            RefreshToken: this._localStorageService.get('cognito-refreshToken')
                        };
                        /** @type {?} */
                        const cognitoUser = new CognitoUser(userData);
                        // cognitoUser.setSignInUserSession = sessionData;
                        // cognitoUser.setSignInUserSession = sessionData;
                        ((/** @type {?} */ (cognitoUser))).signInUserSession = session;
                        /** @type {?} */
                        const refresh_token = new CognitoRefreshToken({
                            RefreshToken: this._localStorageService.get('cognito-refreshToken')
                        });
                        /** @type {?} */
                        let vm = this;
                        //cognitoUser.refreshSession(refresh_token, (refErr, session) => {
                        cognitoUser.refreshSession(refresh_token, (/**
                         * @param {?} refErr
                         * @param {?} session
                         * @return {?}
                         */
                        function (refErr, session) {
                            if (refErr) {
                                throw refErr;
                            }
                            else {
                                /** @type {?} */
                                const cognitoUserSession = session;
                                refreshedIdToken = cognitoUserSession.getIdToken().jwtToken;
                                refreshedAccessToken = cognitoUserSession.getAccessToken().jwtToken;
                                /** @type {?} */
                                const config = {
                                    headers: {
                                        'Content-Type': 'application/json',
                                        'Authorization': 'bearer ' + vm._localStorageService.get(`${this._prefixChild}session`),
                                        'clientId': vm._localStorageService.get('clientId'),
                                        'IsFromUX': true,
                                        'ViewId': vm._localStorageService.get('currentViewId')
                                    }
                                };
                                vm.http.post(configData.SERVER.RMASERVER + '/refreshcognitotoken', {
                                    currentRefreshToken: vm._localStorageService.get('cognito-refreshToken'),
                                    newAccessToken: refreshedAccessToken,
                                    oldAccessToken: vm._localStorageService.get('cognito-accesstoken')
                                }, {
                                    headers: {
                                        'Content-Type': 'application/json',
                                        'Authorization': 'bearer ' + vm._localStorageService.get(`${this._prefixChild}session`),
                                        'clientId': vm.
                                            _localStorageService.get('clientId'),
                                        'IsFromUX': 'true',
                                        'ViewId': vm._localStorageService.get('currentViewId')
                                    }
                                }).subscribe((/**
                                 * @param {?} response
                                 * @return {?}
                                 */
                                function (response) {
                                    vm._localStorageService.set('session', refreshedAccessToken);
                                    vm._localStorageService.set('cognito-idToken', refreshedIdToken);
                                    vm._localStorageService.set('cognito-accesstoken', refreshedAccessToken);
                                    vm._localStorageService.set('refreshtokenstatus', false);
                                    vm._localStorageService.set('Cognito-RefreshActivity', new Date());
                                }));
                            }
                        }));
                    }
                }
            }
            catch (ex) {
                console.log('isCognitoAuthentication', ex);
            }
        });
        this._loaderService = this.injector.get(LoaderService);
        this._logService = this.injector.get(MessageService);
    }
    /**
     * @param {?} request
     * @param {?} next
     * @return {?}
     */
    intercept(request, next) {
        this._prefixChild = this._localStorageService['prefixChild'] != null ? this._localStorageService['prefixChild'] : '';
        if (!request.url.endsWith('.json')) {
            this._loaderService.show();
            this.processRequest();
        }
        if (this.config && this.config.configservice && this.config.configservice.SERVER &&
            Object.values(this.config.configservice.SERVER).findIndex((((/**
             * @param {?} x
             * @return {?}
             */
            (x) => { return request.url.startsWith(x); }))), request.url) > -1) {
            /** @type {?} */
            const header = new HttpHeaders();
            /** @type {?} */
            const headerJson = {
                'Content-Type': 'application/json',
                Accept: 'application/json',
                Authorization: (/** @type {?} */ ('bearer ' + this._localStorageService.get(`${this._prefixChild}session`))),
                clientId: (/** @type {?} */ (this._localStorageService.get('clientId')))
            };
            if (this._localStorageService.get('cognito-idToken')) {
                headerJson['cognito-idToken'] = this._localStorageService.get('cognito-idToken');
            }
            /** @type {?} */
            const headersConfig = new HttpHeaders(headerJson);
            request = request.clone({
                headers: headersConfig
            });
        }
        return next.handle(request).pipe(tap((/**
         * @param {?} ev
         * @return {?}
         */
        ev => {
            if (ev.type !== 0 && !request.url.endsWith('.json')) {
                this._loaderService.hide();
                if (ev.type === 4 && ev['body'] !== undefined && ev['body'] !== null
                    && ev['body'].errors !== undefined && ev['body'].errors !== null) {
                    ev['body'].errors.forEach((/**
                     * @param {?} err
                     * @return {?}
                     */
                    err => {
                        if (err.type === 2) {
                            this._logService.Error(err.message, '');
                        }
                    }));
                }
            }
            else if (ev.type === 2 && !request.url.endsWith('.json')) {
                this._logService.Error(ev);
            }
            if (!request.url.endsWith('.json')) {
                try {
                    /** @type {?} */
                    const sessionTimeData = this._localStorageService.get('TimeOutSettings');
                    /** @type {?} */
                    const timeout = (sessionTimeData !== undefined && sessionTimeData != null) ? sessionTimeData[0] :
                        this.config.configservice.TIMEOUT;
                    /** @type {?} */
                    const cookieWarningMessage = this.cookieService.get('cookieWarningMessage');
                    if (cookieWarningMessage !== undefined) {
                        if (parseInt(cookieWarningMessage) < timeout / 2) {
                            SetCookie('cookieWarningMessage', timeout - 1, 1);
                            this.http.post(this.config.configservice.SERVER.RMUISERVER + '/RMXPortal/AsyncrhonousCallBack.aspx/RenewAuthTicketFromUX', { message: 'Renew Auth Ticket' });
                        }
                    }
                }
                catch (ex) {
                }
            }
            if (ev instanceof HttpResponse) {
            }
        }), (/**
         * @param {?} error
         * @return {?}
         */
        error => {
            if (error instanceof HttpErrorResponse) {
                if (error.url.indexOf('config.json') < 0) {
                    // tslint:disable-next-line: no-shadowed-variable
                    // const header: string = error.status + ': ' + error.statusText;
                    try {
                        if (error.error != null && !error.error.hasOwnProperty('message')) {
                            /** @type {?} */
                            const message = error.error.Message === undefined ? error.error : error.error.Message;
                            this._loaderService.hide();
                            this._logService.Error(message, '');
                        }
                        else {
                            this._loaderService.hide();
                        }
                    }
                    catch (ex) {
                    }
                }
                if (error.status === 401) {
                    this.router.navigate(['/logout'], { queryParams: { status: error.status } });
                }
                else if (error.status === 403) {
                    this.router.navigate(['/forbidden'], { queryParams: { status: error.status, message: error.error.Message } });
                }
            }
        })));
    }
}
InterceptorService.decorators = [
    { type: Injectable, args: [{
                providedIn: 'root'
            },] }
];
/** @nocollapse */
InterceptorService.ctorParameters = () => [
    { type: HttpClient },
    { type: Injector },
    { type: LocalStorageService },
    { type: ConfigurationsetupService },
    { type: CookieService },
    { type: Router }
];
/** @nocollapse */ InterceptorService.ngInjectableDef = ɵɵdefineInjectable({ factory: function InterceptorService_Factory() { return new InterceptorService(ɵɵinject(HttpClient), ɵɵinject(INJECTOR), ɵɵinject(LocalStorageService), ɵɵinject(ConfigurationsetupService), ɵɵinject(CookieService), ɵɵinject(Router)); }, token: InterceptorService, providedIn: "root" });
if (false) {
    /**
     * @type {?}
     * @private
     */
    InterceptorService.prototype._localstorage;
    /**
     * @type {?}
     * @private
     */
    InterceptorService.prototype._logService;
    /**
     * @type {?}
     * @private
     */
    InterceptorService.prototype._loaderService;
    /**
     * @type {?}
     * @private
     */
    InterceptorService.prototype._prefixChild;
    /** @type {?} */
    InterceptorService.prototype.processRequest;
    /**
     * @type {?}
     * @private
     */
    InterceptorService.prototype.http;
    /**
     * @type {?}
     * @private
     */
    InterceptorService.prototype.injector;
    /**
     * @type {?}
     * @private
     */
    InterceptorService.prototype._localStorageService;
    /**
     * @type {?}
     * @private
     */
    InterceptorService.prototype.config;
    /**
     * @type {?}
     * @private
     */
    InterceptorService.prototype.cookieService;
    /**
     * @type {?}
     * @private
     */
    InterceptorService.prototype.router;
}
/**
 * @param {?} cookieName
 * @param {?} cookieValue
 * @param {?} nDays
 * @return {?}
 */
function SetCookie(cookieName, cookieValue, nDays) {
    /** @type {?} */
    var today = new Date();
    /** @type {?} */
    var expire = new Date();
    if (nDays == null || nDays == 0)
        nDays = 1;
    expire.setTime(today.getTime() + 3600000 * 24 * nDays);
    document.cookie = cookieName + "=" + escape(cookieValue)
        + ";path=/;expires=" + expire['toGMTString']();
}

/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-claims-lib.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class AssureclaimsCommonModule {
    /**
     * @return {?}
     */
    static forRoot() {
        return {
            ngModule: AssureclaimsCommonModule,
            providers: [HttpcallService, LoaderService, MessageService,
                ConfigurationsetupService, InterceptorService,
                ResourceRequestService]
        };
    }
}
AssureclaimsCommonModule.decorators = [
    { type: NgModule, args: [{
                declarations: [
                    MessageToast
                    // SortByPipe, ResourcePipe, SearchPipe
                ],
                entryComponents: [MessageToast],
                imports: [
                    CommonModule,
                    BrowserAnimationsModule,
                    FormsModule,
                    ReactiveFormsModule,
                    HttpClientModule,
                    MdePopoverModule,
                    ToastrModule.forRoot({ toastComponent: MessageToast }),
                    ToastContainerModule
                ],
                providers: [HttpcallService,
                    InterceptorService,
                    {
                        provide: HTTP_INTERCEPTORS,
                        useClass: InterceptorService,
                        multi: true,
                    }],
                exports: [HttpClientModule, MessageToast]
            },] }
];

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/button/button.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class ButtonComponent {
    constructor() {
        this.iconname = '';
        this.name = '';
        this.title = '';
        this.position = 'below';
        this.disabled = false;
        this.border = true;
        this.onclick = new EventEmitter();
        this.isBtnText = false;
        this.onClick = (/**
         * @return {?}
         */
        () => {
            this.onclick.emit();
        });
    }
    /**
     * @return {?}
     */
    ngOnInit() {
    }
}
ButtonComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-claims-button',
                template: "<button *ngIf=\"border\" type=\"button\" id=\"{{name}}\" [class.disabled]=\"disabled\" mat-mini-fab\r\n[class.icon-dxc]=\"!isBtnText\" [class.btn-dxc]=\"isBtnText\"\r\nclass=\"icon-dxc-border icon-primary mr-1 ml-1\"\r\n   attr.aria-label=\"{{title}}\" [matTooltip]=\"title\" [matTooltipPosition]=\"position\" (click)=\"onClick()\"\r\n  [disabled]=\"disabled\">\r\n  <span class=\"icon-dxc-wrapper\" *ngIf=\"iconname\">\r\n    <mat-icon class=\"mat-icon material-icons\">{{iconname}}</mat-icon>\r\n  </span>\r\n  <ng-container *ngIf=\"isBtnText\">\r\n    {{title}}\r\n  </ng-container>\r\n</button>\r\n<button *ngIf=\"!border\" type=\"button\" id=\"{{name}}\"\r\n[class.disabled]=\"disabled\" mat-mini-fab\r\nclass=\"icon-dxc icon-dxc-border icon-primary mr-1 ml-1\"\r\n   attr.aria-label=\"{{title}}\" [matTooltip]=\"title\" [matTooltipPosition]=\"position\" (click)=\"onClick()\"\r\n  [disabled]=\"disabled\" style=\"border: none !important;\">\r\n  <span class=\"icon-dxc-wrapper\">\r\n    <mat-icon class=\"mat-icon material-icons\">{{iconname}}</mat-icon>\r\n  </span>\r\n  <ng-container *ngIf=\"isBtnText\">\r\n    {{title}}\r\n  </ng-container>\r\n</button>\r\n",
                styles: [".btnIcon{background-color:rgba(0,0,0,.18)!important}.icon-dxc{box-sizing:flex;position:relative;-webkit-user-select:none;-moz-user-select:none;-ms-user-select:none;user-select:none;cursor:pointer;outline:0;border:none;-webkit-tap-highlight-color:transparent;display:inline-block;white-space:nowrap;text-decoration:none;vertical-align:baseline;text-align:center;margin:0;min-width:64px;line-height:36px;padding:0;box-shadow:0 1px 2px 0 rgba(34,36,38,.15);min-height:2.85714286em;background:#fff;font-weight:400;overflow:visible;-webkit-transform:translate3d(0,0,0);transform:translate3d(0,0,0);-webkit-transition:background .4s cubic-bezier(.25,.8,.25,1),box-shadow 280ms cubic-bezier(.4,0,.2,1);transition:background .4s cubic-bezier(.25,.8,.25,1),box-shadow 280ms cubic-bezier(.4,0,.2,1);min-width:0;width:37px;height:37px;flex-shrink:0}.icon-dxc-border{border:1px solid rgba(34,36,38,.15);border-radius:.4rem}.btn-dxc{background-color:#6f2c91;border-color:#00558d!important;color:#fff!important;width:58px;height:37px;box-shadow:3px 3px 3px rgba(0,0,0,.5);display:inline-block;white-space:nowrap;text-decoration:none}.icon-dxc .icon-dxc-wrapper{padding:unset;display:inline-block}.mat-icon{background-repeat:no-repeat;display:inline-block;fill:currentColor;color:#776d6d!important;height:22px;width:24px;text-align:center;vertical-align:middle;font-weight:800}.mat-button-wrapper{padding:unset!important;display:inline-block!important;line-height:0!important}.disabled{cursor:not-allowed;pointer-events:none;opacity:.3;color:rgba(0,0,0,.26)}"]
            }] }
];
/** @nocollapse */
ButtonComponent.ctorParameters = () => [];
ButtonComponent.propDecorators = {
    iconname: [{ type: Input }],
    name: [{ type: Input }],
    title: [{ type: Input }],
    position: [{ type: Input }],
    disabled: [{ type: Input }],
    border: [{ type: Input }],
    onclick: [{ type: Output }],
    isBtnText: [{ type: Input }]
};
if (false) {
    /** @type {?} */
    ButtonComponent.prototype.iconname;
    /** @type {?} */
    ButtonComponent.prototype.name;
    /** @type {?} */
    ButtonComponent.prototype.title;
    /** @type {?} */
    ButtonComponent.prototype.position;
    /** @type {?} */
    ButtonComponent.prototype.disabled;
    /** @type {?} */
    ButtonComponent.prototype.border;
    /** @type {?} */
    ButtonComponent.prototype.onclick;
    /** @type {?} */
    ButtonComponent.prototype.isBtnText;
    /** @type {?} */
    ButtonComponent.prototype.onClick;
}

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/button/button.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class ButtonModule {
    /**
     * @return {?}
     */
    static forRoot() {
        return {
            ngModule: ButtonModule
        };
    }
}
ButtonModule.decorators = [
    { type: NgModule, args: [{
                declarations: [ButtonComponent],
                imports: [
                    CommonModule,
                    MatTooltipModule,
                    MatIconModule
                ],
                exports: [ButtonComponent]
            },] }
];

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/search/search.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
/**
 * @record
 */
function IFilter() { }
if (false) {
    /** @type {?} */
    IFilter.prototype.field;
    /** @type {?} */
    IFilter.prototype.headerName;
    /** @type {?} */
    IFilter.prototype.chipText;
    /** @type {?} */
    IFilter.prototype.hide;
    /** @type {?|undefined} */
    IFilter.prototype.allowfilter;
    /** @type {?|undefined} */
    IFilter.prototype.type;
    /** @type {?|undefined} */
    IFilter.prototype.value;
}
class SearchComponent {
    /**
     * @param {?} el
     * @param {?} renderer
     */
    constructor(el, renderer) {
        // // this.filteredCriteriaList = this.searchCtrl.valueChanges.pipe(
        // //   startWith(null),
        // //   map((filterCriteriaCol: IFilter | null) => filterCriteriaCol ?
        // //     this._filter(filterCriteriaCol) : this.allCriteriaList.slice()));
        this.el = el;
        this.renderer = renderer;
        this.filterList = new Array();
        this.opertaor = ':';
        this.widthcontent = 0;
        this.searchEvent = new EventEmitter();
        this.resultSet = new EventEmitter();
        this.visible = true;
        this.selectable = true;
        this.removable = true;
        this.separatorKeysCodes = [ENTER, COMMA];
        this.searchCtrl = new FormControl();
        this.resultDisplay = [];
        this.result = new Array();
        this.allCriteriaList = new Array();
        this.chipCount = 0;
        this.onFocus = (/**
         * @param {?} event
         * @return {?}
         */
        (event) => {
            //// this.calcStyle();
            this.searchEvent.emit(EAction.FOCUS);
        });
        this.onBlur = (/**
         * @param {?} event
         * @return {?}
         */
        (event) => {
            // const chipWrapper = (this.el.nativeElement)
            //   .querySelector('.mat-chip-list-wrapper');
            // if (chipWrapper) {
            //   chipWrapper.style.height = '40px';
            //   chipWrapper.style.overflow = 'hidden';
            // }
            this.searchEvent.emit(EAction.BLUR);
        });
        this.onBlur1 = (/**
         * @param {?} event
         * @return {?}
         */
        (event) => {
            this.searchEvent.emit(EAction.BLUR);
        });
        this.filteredCriteriaList = this.searchCtrl.valueChanges
            .pipe(startWith(''), map((/**
         * @param {?} value
         * @return {?}
         */
        value => ((typeof value === 'string') || value === null) ? value : value.headerName)), map((/**
         * @param {?} name
         * @return {?}
         */
        name => name ? this._filter(name) : this.allCriteriaList.slice())));
    }
    /**
     * @return {?}
     */
    ngAfterViewInit() {
        setTimeout((/**
         * @return {?}
         */
        () => {
            /** @type {?} */
            let el = this.field.nativeElement.querySelector('.mat-form-field-infix');
            el.style.width = 'auto';
            el.style['margin-left'] = '2%';
            el = this.field.nativeElement.querySelector('input.mat-chip-input');
            //// el.style.width = '800px';
            el = this.field.nativeElement.querySelector('mat-form-field-flex');
            if (el) {
                el.style['background-color'] = '#23608a';
                el.style['border-bottom'] = '2px solid white';
            }
        }));
    }
    /**
     * @return {?}
     */
    ngOnInit() {
    }
    /**
     * @param {?} changes
     * @return {?}
     */
    ngOnChanges(changes) {
        if (changes.filterList && (!changes.filterList.firstChange && (changes.filterList.previousValue !== changes.filterList.currentValue))) {
            this.allCriteriaList = changes.filterList.currentValue;
            /** @type {?} */
            const filteredArray = this.allCriteriaList.filter((/**
             * @param {?} filterCol
             * @return {?}
             */
            (filterCol) => {
                return filterCol.allowfilter === true;
            }));
            this.allCriteriaList = filteredArray;
        }
    }
    /**
     * @param {?} event
     * @return {?}
     */
    add(event) {
        /** @type {?} */
        const input = event.input;
        /** @type {?} */
        const value = event.value;
        if ((value || '').trim()) {
            /** @type {?} */
            const searchCriteria = value.split(':');
            if (searchCriteria.length === 2) {
                if (value.split(':')[1] === '') {
                    return;
                }
                /** @type {?} */
                const valueFilter = this.allCriteriaList
                    .filter((/**
                 * @param {?} option
                 * @param {?} index
                 * @return {?}
                 */
                (option, index) => option.headerName.toLowerCase()
                    .indexOf(searchCriteria[0].toLowerCase().trim()) === 0));
                if (valueFilter && valueFilter.length === 1) {
                    valueFilter[0].hide = false;
                    /** @type {?} */
                    const resultSet = {
                        field: valueFilter[0].field,
                        chipText: value,
                        headerName: valueFilter[0].headerName,
                        value: searchCriteria[1].trim(),
                        type: valueFilter[0].type,
                        hide: false
                    };
                    this.result.push(resultSet);
                    this.resultDisplay.push(resultSet);
                    this.searchEvent.emit(EAction.ADD);
                    this.search();
                }
            }
        }
        if (input) {
            input.value = '';
        }
        this.searchCtrl.setValue('');
        setTimeout((/**
         * @return {?}
         */
        () => {
            this.calcStyle();
        }), 0);
    }
    /**
     * @return {?}
     */
    search() {
        this.resultSet.emit(this.result);
    }
    /**
     * @param {?} filterCriteriaCol
     * @return {?}
     */
    remove(filterCriteriaCol) {
        this.remoevFilterOption(filterCriteriaCol);
        this.search();
        setTimeout((/**
         * @return {?}
         */
        () => {
            this.calcStyle();
        }), 0);
    }
    /**
     * @return {?}
     */
    removeAll() {
        /** @type {?} */
        const allfilter = [...this.resultDisplay];
        // tslint:disable-next-line: prefer-for-of
        for (let i = 0; i < allfilter.length; i++) {
            this.remove(allfilter[i]);
        }
    }
    /**
     * @param {?} event
     * @return {?}
     */
    selected(event) {
        //// this.resultDisplay.push(event.option.viewValue);
        /** @type {?} */
        let val = event.option.viewValue;
        val = val.replace(':', '');
        val += ':';
        this.filterInput.nativeElement.value = val;
        this.searchEvent.emit(EAction.ADD);
        this.searchCtrl.setValue(null);
    }
    /**
     * @param {?} user
     * @return {?}
     */
    displayFn(user) {
        return user && user.headerName ? user.headerName : '';
    }
    /**
     * @private
     * @param {?} name
     * @return {?}
     */
    _filter(name) {
        /** @type {?} */
        const filterValue = name.toLowerCase();
        return this.allCriteriaList.filter((/**
         * @param {?} option
         * @return {?}
         */
        option => option.headerName.toLowerCase().indexOf(filterValue) === 0));
    }
    /**
     * @private
     * @param {?} filterCriteriaCol
     * @return {?}
     */
    remoevFilterOption(filterCriteriaCol) {
        /** @type {?} */
        const index = this.resultDisplay.indexOf(filterCriteriaCol);
        /** @type {?} */
        const resultIndex = this.result.indexOf(filterCriteriaCol);
        if (index >= 0) {
            // tslint:disable-next-line: prefer-for-of
            for (let i = 0; i < this.allCriteriaList.length; i++) {
                if (this.allCriteriaList[i].field.toLowerCase() === filterCriteriaCol.field.toLowerCase()) {
                    this.allCriteriaList[i].hide = false;
                    break;
                }
            }
            this.resultDisplay.splice(index, 1);
            this.result.splice(resultIndex, 1);
            this.searchEvent.emit(EAction.REMOVE);
        }
    }
    /**
     * @private
     * @return {?}
     */
    calcStyle() {
        /** @type {?} */
        const chipElementList = ((/** @type {?} */ (this.el.nativeElement)))
            .querySelectorAll('.mat-chip');
        /** @type {?} */
        let calcWidth = 0;
        if (chipElementList) {
            this.chipCount = 0;
            // tslint:disable-next-line: prefer-for-of
            for (let i = 0; i < chipElementList.length; i++) {
                calcWidth += chipElementList[i].clientWidth;
                if (calcWidth >= (this.widthcontent - 80)) {
                    if (chipElementList.length === (i + 1) && calcWidth < (this.widthcontent - 80)) {
                    }
                    else {
                        this.chipCount = chipElementList.length - i;
                    }
                    break;
                }
            }
        }
        if (calcWidth >= (this.widthcontent - 180)) {
            /** @type {?} */
            const chipWrapper = (this.el.nativeElement)
                .querySelector('.mat-chip-list-wrapper');
            if (chipWrapper) {
                this.renderer.addClass(chipWrapper, 'content');
                chipWrapper.style.height = '54px';
                chipWrapper.style['overflow-y'] = 'auto';
                // this.renderer.listen(chipWrapper, 'click', () => {
                //   removewrapper(chipWrapper);
                // });
            }
        }
        else {
            /** @type {?} */
            const chipWrapper = (this.el.nativeElement)
                .querySelector('.mat-chip-list-wrapper');
            removewrapper(chipWrapper);
        }
    }
}
SearchComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-claims-search',
                template: "<mat-form-field class=\"example-chip-list\" #field (blur)=\"onBlur1($event)\">\r\n  <mat-chip-list #chipList aria-label=\"Filter selection\">\r\n    <mat-chip *ngFor=\"let selectedFilter of resultDisplay\" class=\"chipfilter\" [selectable]=\"selectable\"\r\n      [removable]=\"removable\" (removed)=\"remove(selectedFilter)\">\r\n      {{selectedFilter.chipText}}\r\n      <mat-icon matChipRemove *ngIf=\"removable\">cancel</mat-icon>\r\n    </mat-chip>\r\n    <!-- <div *ngIf=\"chipCount > 0\" style=\"position: absolute;\r\n  top: 0;\r\n  bottom: 0;\r\n  right: 0;\r\n  line-height: 1; top: 12px;\">\r\n      <a target=\"_self\" id=\"gwt-debug-filterBox-Expand\" style=\"    color: #16b;\r\n      text-decoration: none;\">({{chipCount}})</a>\r\n    </div> -->\r\n    <!-- <div style=\"display: inline-flex;\">\r\n      <img matPrefix class=\"prefixElement\" src=\"../assets/images/search-white-18dp.svg\" (click)=\"search()\"\r\n        style=\"padding-left: 5px;\" />\r\n\r\n    </div> -->\r\n    <input class=\"searchcontainer\" (focus)=\"onFocus($event)\" (blur)=\"onBlur($event)\"\r\n      placeholder=\"{{resultDisplay.length > 0 ? 'Add more filter': 'Filter by column name....'}}\" #filterInput\r\n      [formControl]=\"searchCtrl\" [matAutocomplete]=\"auto\" [matChipInputFor]=\"chipList\"\r\n      [matChipInputSeparatorKeyCodes]=\"separatorKeysCodes\" (matChipInputTokenEnd)=\"add($event)\">\r\n  </mat-chip-list>\r\n  <mat-autocomplete #auto=\"matAutocomplete\" (optionSelected)=\"selected($event)\" [displayWith]=\"displayFn\">\r\n    <ng-container *ngFor=\"let filterCriteriaCol of filteredCriteriaList | async\">\r\n      <mat-option *ngIf=\"!filterCriteriaCol.hide\" [value]=\"filterCriteriaCol\">\r\n        {{filterCriteriaCol.headerName}}\r\n      </mat-option>\r\n    </ng-container>\r\n  </mat-autocomplete>\r\n</mat-form-field>\r\n",
                styles: [".mat-form-field-infix{display:block;position:relative;-webkit-box-flex:1;flex:auto;min-width:0;width:100%}font{color:#fff}.searchcontainer{width:200px}@media (min-width:576px){.searchcontainer{width:200px}}@media (min-width:768px){.searchcontainer{width:400px}}@media (min-width:992px){.searchcontainer{width:700px}}mat-form-field::ng-deep .mat-form-field-infix{border-top:0!important}.chipfilter{margin-bottom:4%}.chipdxc{top:50%}"]
            }] }
];
/** @nocollapse */
SearchComponent.ctorParameters = () => [
    { type: ElementRef },
    { type: Renderer2 }
];
SearchComponent.propDecorators = {
    filterList: [{ type: Input }],
    opertaor: [{ type: Input }],
    widthcontent: [{ type: Input }],
    searchEvent: [{ type: Output }],
    resultSet: [{ type: Output }],
    filterInput: [{ type: ViewChild, args: ['filterInput', { static: false },] }],
    field: [{ type: ViewChild, args: ['field', { read: ElementRef, static: false },] }],
    matAutocomplete: [{ type: ViewChild, args: ['auto', { static: false },] }],
    chiplist: [{ type: ViewChild, args: ['chipList', { read: ElementRef, static: false },] }]
};
if (false) {
    /** @type {?} */
    SearchComponent.prototype.filterList;
    /** @type {?} */
    SearchComponent.prototype.opertaor;
    /** @type {?} */
    SearchComponent.prototype.widthcontent;
    /** @type {?} */
    SearchComponent.prototype.searchEvent;
    /** @type {?} */
    SearchComponent.prototype.resultSet;
    /** @type {?} */
    SearchComponent.prototype.visible;
    /** @type {?} */
    SearchComponent.prototype.selectable;
    /** @type {?} */
    SearchComponent.prototype.removable;
    /** @type {?} */
    SearchComponent.prototype.separatorKeysCodes;
    /** @type {?} */
    SearchComponent.prototype.searchCtrl;
    /** @type {?} */
    SearchComponent.prototype.filteredCriteriaList;
    /** @type {?} */
    SearchComponent.prototype.resultDisplay;
    /** @type {?} */
    SearchComponent.prototype.result;
    /** @type {?} */
    SearchComponent.prototype.listenerHandler;
    /** @type {?} */
    SearchComponent.prototype.allCriteriaList;
    /** @type {?} */
    SearchComponent.prototype.chipCount;
    /** @type {?} */
    SearchComponent.prototype.filterInput;
    /** @type {?} */
    SearchComponent.prototype.field;
    /** @type {?} */
    SearchComponent.prototype.matAutocomplete;
    /** @type {?} */
    SearchComponent.prototype.chiplist;
    /** @type {?} */
    SearchComponent.prototype.onFocus;
    /** @type {?} */
    SearchComponent.prototype.onBlur;
    /** @type {?} */
    SearchComponent.prototype.onBlur1;
    /**
     * @type {?}
     * @private
     */
    SearchComponent.prototype.el;
    /**
     * @type {?}
     * @private
     */
    SearchComponent.prototype.renderer;
}
/**
 * @param {?} chipWrapper
 * @return {?}
 */
function removewrapper(chipWrapper) {
    chipWrapper.style.height = '';
    chipWrapper.style.overflow = '';
    chipWrapper.removeAllListeners();
}

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/size-detector.enum.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
/** @enum {number} */
const SCREEN_SIZE = {
    XS: 0,
    SM: 1,
    MD: 2,
    LG: 3,
    XL: 4,
};
SCREEN_SIZE[SCREEN_SIZE.XS] = 'XS';
SCREEN_SIZE[SCREEN_SIZE.SM] = 'SM';
SCREEN_SIZE[SCREEN_SIZE.MD] = 'MD';
SCREEN_SIZE[SCREEN_SIZE.LG] = 'LG';
SCREEN_SIZE[SCREEN_SIZE.XL] = 'XL';

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/size-detector.service.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class ResizeService {
    constructor() {
        this.resizeSubject = new BehaviorSubject(SCREEN_SIZE.MD);
    }
    /**
     * @return {?}
     */
    get onResize$() {
        return this.resizeSubject.asObservable().pipe(distinctUntilChanged());
    }
    /**
     * @param {?} size
     * @return {?}
     */
    onResize(size) {
        this.resizeSubject.next(size);
    }
}
ResizeService.decorators = [
    { type: Injectable }
];
/** @nocollapse */
ResizeService.ctorParameters = () => [];
if (false) {
    /**
     * @type {?}
     * @private
     */
    ResizeService.prototype.resizeSubject;
}

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/grid/gridaction.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
/** @enum {number} */
const Action = {
    SAVE: 0,
    RESTORE: 1,
    EXCEL: 2,
    PDF: 3,
    EDIT: 4,
    VISIBILTY: 5,
    REFRESH: 6,
};
Action[Action.SAVE] = 'SAVE';
Action[Action.RESTORE] = 'RESTORE';
Action[Action.EXCEL] = 'EXCEL';
Action[Action.PDF] = 'PDF';
Action[Action.EDIT] = 'EDIT';
Action[Action.VISIBILTY] = 'VISIBILTY';
Action[Action.REFRESH] = 'REFRESH';
/** @type {?} */
const gridaction = [
    {
        value: Action.SAVE,
        iconName: 'save',
        label: 'save',
        hide: true
    },
    {
        value: Action.EDIT,
        iconName: 'create',
        label: 'edit',
        hide: true
    },
    {
        value: Action.RESTORE,
        iconName: 'restore',
        label: 'Reload',
        hide: true,
        name: 'tltrefresh',
    },
    {
        value: Action.VISIBILTY,
        iconName: 'remove_red_eye',
        label: 'hideshow',
        hide: true
    },
    {
        value: Action.PDF,
        iconName: 'picture_as_pdf',
        label: 'PDF',
        hide: false,
        name: 'lblpdf'
    },
    {
        value: Action.EXCEL,
        iconName: 'insert_drive_file',
        label: 'Excel',
        hide: false,
        name: 'lblexcel'
    },
];
/** @enum {number} */
const PagingAction = {
    First: 0,
    Next: 1,
    Prev: 2,
    Last: 3,
};
PagingAction[PagingAction.First] = 'First';
PagingAction[PagingAction.Next] = 'Next';
PagingAction[PagingAction.Prev] = 'Prev';
PagingAction[PagingAction.Last] = 'Last';

/**
 * @fileoverview added by tsickle
 * Generated from: lib/services/grid/grid.service.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class GridService {
    /**
     * @param {?} uxapicall
     * @param {?} configuration
     */
    constructor(uxapicall, configuration) {
        this.uxapicall = uxapicall;
        this.configuration = configuration;
        this.gridRequestEvent = new Subject();
    }
    /**
     * @param {?} gridRequest
     * @return {?}
     */
    getState(gridRequest) {
        return this.uxapicall.get(gridRequest.url, gridRequest.params);
    }
    /**
     * @param {?} gridRequest
     * @param {?} params
     * @param {?=} headers
     * @return {?}
     */
    getData(gridRequest, params, headers) {
        /** @type {?} */
        const url = gridRequest.url;
        switch (gridRequest.methodtype) {
            case EMethod.GET:
                if (headers != null) {
                    return this.uxapicall.getWithHeaders(url, { headers, params });
                }
                else {
                    return this.uxapicall.get(url, params);
                }
                break;
            case EMethod.POST:
                if (headers != null) {
                    return this.uxapicall.postWithHeaders(url, gridRequest.body, { headers, params });
                }
                else {
                    return this.uxapicall.post(url, gridRequest.body, params);
                }
            default:
                return this.uxapicall.get(url, params);
                break;
        }
    }
    /**
     * @param {?} gridRequest
     * @return {?}
     */
    getResource(gridRequest) {
        /** @type {?} */
        const url = gridRequest.url;
        switch (gridRequest.methodtype) {
            case EMethod.GET:
                return this.uxapicall.get(url, gridRequest.params);
                break;
            case EMethod.POST:
                return this.uxapicall.post(url, gridRequest.body, gridRequest.params);
            default:
                return this.uxapicall.get(url, gridRequest.params);
                break;
        }
    }
    /**
     * @param {?} gridState
     * @param {?} gridId
     * @return {?}
     */
    saveState(gridState, gridId) {
        /** @type {?} */
        const coldef = { columns: {} };
        coldef.columns = gridState;
        /** @type {?} */
        const url = '/commongrid/gridStates?global=false&gridId=' + gridId;
        return this.uxapicall.post(url, coldef);
    }
    /**
     * @param {?} gridId
     * @return {?}
     */
    restoreState(gridId) {
        /** @type {?} */
        const url = '/commongrid/gridStates/' + gridId + '/restore';
        return this.uxapicall.get(url);
    }
}
GridService.decorators = [
    { type: Injectable, args: [{
                providedIn: 'root'
            },] }
];
/** @nocollapse */
GridService.ctorParameters = () => [
    { type: HttpcallService },
    { type: ConfigurationsetupService }
];
/** @nocollapse */ GridService.ngInjectableDef = ɵɵdefineInjectable({ factory: function GridService_Factory() { return new GridService(ɵɵinject(HttpcallService), ɵɵinject(ConfigurationsetupService)); }, token: GridService, providedIn: "root" });
if (false) {
    /**
     * @type {?}
     * @private
     */
    GridService.prototype.gridRequestEvent;
    /**
     * @type {?}
     * @private
     */
    GridService.prototype.uxapicall;
    /**
     * @type {?}
     * @private
     */
    GridService.prototype.configuration;
}

/**
 * @fileoverview added by tsickle
 * Generated from: lib/models/grid/grid.model.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class Environment {
}
/** @enum {number} */
const EPaging = {
    FIRST: 0,
    PREVIOUS: 1,
    NEXT: 2,
    LAST: 3,
    MOVETO: 4,
};
EPaging[EPaging.FIRST] = 'FIRST';
EPaging[EPaging.PREVIOUS] = 'PREVIOUS';
EPaging[EPaging.NEXT] = 'NEXT';
EPaging[EPaging.LAST] = 'LAST';
EPaging[EPaging.MOVETO] = 'MOVETO';
/**
 * @record
 */
function IEventResponse() { }
if (false) {
    /** @type {?} */
    IEventResponse.prototype.eventtype;
    /** @type {?|undefined} */
    IEventResponse.prototype.cell;
    /** @type {?|undefined} */
    IEventResponse.prototype.data;
}
/**
 * @record
 */
function IEventRequest() { }
if (false) {
    /** @type {?} */
    IEventRequest.prototype.eventtype;
    /** @type {?} */
    IEventRequest.prototype.gridConfiguration;
}
/** @enum {number} */
const EventType = {
    RELOAD: 0,
    SELECTION: 1,
    CLICK: 2,
};
EventType[EventType.RELOAD] = 'RELOAD';
EventType[EventType.SELECTION] = 'SELECTION';
EventType[EventType.CLICK] = 'CLICK';
/**
 * @record
 */
function IResource() { }
if (false) {
    /** @type {?} */
    IResource.prototype.title;
    /** @type {?} */
    IResource.prototype.refresh;
    /** @type {?} */
    IResource.prototype.setting;
    /** @type {?} */
    IResource.prototype.save;
    /** @type {?} */
    IResource.prototype.edit;
    /** @type {?} */
    IResource.prototype.reload;
    /** @type {?} */
    IResource.prototype.hideshow;
    /** @type {?} */
    IResource.prototype.pdf;
    /** @type {?} */
    IResource.prototype.excel;
    /** @type {?} */
    IResource.prototype.columneditlabel;
    /** @type {?} */
    IResource.prototype.columneditsave;
    /** @type {?} */
    IResource.prototype.columndisplaylabel;
    /** @type {?} */
    IResource.prototype.columndisplaysave;
}
/** @enum {string} */
const RowSelectionType = {
    SINGLE: "single",
    MULTI: "multiple",
};
/** @type {?} */
const DefaultColumnSize = 3;

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/grid/cellrender/cellrender.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class CellrenderComponent {
    /**
     * @param {?} params
     * @return {?}
     */
    agInit(params) {
        this.params = params;
        this.gridAPIRow = params.data;
    }
    /**
     * @return {?}
     */
    invokeParentMethod() {
        this.params.context.componentParent.gridEventCall(this.params.colDef, this.params.data, 'click');
    }
    /**
     * @return {?}
     */
    refresh() {
        return false;
    }
}
CellrenderComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-claims-cellrender',
                template: "<div class=\"cell-wrap-text\" *ngIf=\"params.colDef.field == 'entryNotes'\">\r\n  <div style=\"float:left;\">\r\n    <span [ngSwitch]=\"gridAPIRow.img\">\r\n      <span *ngSwitchCase=\"'IMG_USER'\"> <img src=\"assets/images/img_user.png\" title=\"Same user diary ,  not overdue\">\r\n      </span>\r\n      <span *ngSwitchCase=\"'IMG_USERS'\"> <img src=\"assets/images/img_users.png\" title=\"Other user diary ,  not overdue\">\r\n      </span>\r\n      <span *ngSwitchCase=\"'IMG_USERS_OVERDUE'\"> <img src=\"assets/images/user_task_overdue.png\"\r\n          title=\"Other user diary , Overdue\">\r\n      </span>\r\n      <span *ngSwitchCase=\"'IMG_USER_OVERDUE'\"> <img src=\"./assets/images/img_user_overdue.png\"\r\n          title=\"Same user diary ,  Overdue\">\r\n      </span>\r\n      <span *ngSwitchCase=\"'IMG_SYSTEM_OVERDUE'\"> <img src=\"assets/images/img_system_overdue.png\"\r\n          title=\"System diary ,  overdue\">\r\n      </span>\r\n      <span *ngSwitchCase=\"'IMG_SYSTEM'\"> <img src=\"assets/images/img_system_overdue.png\"\r\n          title=\"System diary ,  notoverdue\">\r\n      </span>\r\n    </span>\r\n    <span [ngSwitch]=\"gridAPIRow.grpflag\"> <span *ngSwitchCase=\"true\"> <img src=\"assets/images/diary-users.png\"\r\n          title=\"Group\"> </span> <span *ngSwitchCase=\"false\"> <img src=\"assets/images/diary-user.png\" title=\"User\">\r\n      </span> </span>\r\n  </div>\r\n  <div [ngSwitch]=\"gridAPIRow.priority\">\r\n    <div *ngSwitchCase=\"'Important'\">\r\n      <div\r\n        style=\"float: left;width: 23px;    background: #EC4242;border-radius: 19px;font-size: 15px;font-weight:bold;padding-left: 10px;padding-top: 1%;padding-right: 11px;\"\r\n        class=\"cRadius\" class=\"bw35\">I</div>\r\n      <div style=\" margin-left: 26px;\">{{gridAPIRow.priority }}</div>\r\n    </div>\r\n    <div *ngSwitchCase=\"'Required'\">\r\n      <div>\r\n        <div\r\n          style=\"float: left;width: 23px;background: #BADA55;border-radius: 157px;font-size: 14px;font-weight:bold;padding-left: 6px; padding-top: 1%;padding-right: 11px;\">\r\n          R</div>\r\n        <div style=\"     margin-left: 26px;\">{{gridAPIRow.priority }}</div>\r\n      </div>\r\n    </div>\r\n    <div *ngSwitchCase=\"'Optional'\">\r\n      <div>\r\n        <div\r\n          style=\"float: left;width: 23px;background: #73BBDC;border-radius: 19px;font-size: 16px;font-weight:bold;padding-left: 6px; padding-top: 1%;padding-right: 11px;\">\r\n          O</div>\r\n        <div style=\" margin-left: 26px;\">{{gridAPIRow.priority }}</div>\r\n      </div>\r\n    </div>\r\n  </div>\r\n</div>\r\n<div class=\"ui-grid-cell-contents\" *ngIf=\"params.colDef.field == 'tasksubject'\">\r\n  <a style=\"cursor:pointer\" title=\"{{gridAPIRow.tasksubject }}  {{gridAPIRow.entryNotes}} {{gridAPIRow.regarding}}\"\r\n    (click)=\"invokeParentMethod();\">\r\n    <span class=\"ng-cell-headerName \"><b>Entry Id{{gridAPIRow.entry_id }} - {{gridAPIRow.tasksubject }}</b>\r\n    </span>\r\n  </a>\r\n  <br>\r\n  <span class=\"ng-cell-text txt1\">{{gridAPIRow.entryNotes}}</span><br> <span\r\n    class=\"ng-cell-text txt1\">{{gridAPIRow.regarding}}</span>\r\n</div>\r\n<div *ngIf=\"params.colDef.field == 'action'\">\r\n  <span><i class=\"mdi mdi-content-copy\" (click)=\"invokeParentMethod();\"></i> </span>\r\n</div>\r\n\r\n<div *ngIf=\"params.colDef.field == 'errorLog' && gridAPIRow.errorLogList?.length\">\r\n  <span><i class=\"mdi mdi-alert-circle-outline\" style=\"color: #EC4242;\" (click)=\"invokeParentMethod();\"></i> </span>\r\n</div>\r\n\r\n<div *ngIf=\"params.colDef.field == 'noteMemoCareTech'\">\r\n  <span><i class=\"materialdesign-icons mdi mdi-magnify\" style=\"border:none\" (click)=\"invokeParentMethod();\"></i>\r\n    {{gridAPIRow.noteMemoCareTech}}</span>\r\n</div>\r\n<div *ngIf=\"params.colDef.field == 'colorcode'\" class=\"ui-grid-cell-contents\">\r\n  <div style=\"float:left;\">\r\n    <span [ngSwitch]=\"gridAPIRow.colorCode\">\r\n      <span *ngSwitchCase=\"'5d9cec'\">\r\n        <i class=\"materialdesign-icons mdi mdi-briefcase icon-blue\"></i>\r\n      </span>\r\n      <span *ngSwitchCase=\"'0a8a28'\">\r\n        <i class=\"materialdesign-icons mdi mdi-briefcase icon-green\"></i>\r\n      </span>\r\n      <span *ngSwitchCase=\"'f05050'\">\r\n        <i class=\"materialdesign-icons mdi mdi-briefcase icon-red\"></i>\r\n      </span>\r\n      <span *ngSwitchCase=\"'ff902b'\">\r\n        <i class=\"materialdesign-icons mdi mdi-briefcase icon-orange\"></i>\r\n      </span>\r\n      <span *ngSwitchCase=\"'8929ef'\">\r\n        <i class=\"materialdesign-icons mdi mdi-briefcase icon-purple\"></i>\r\n      </span>\r\n      <span *ngSwitchCase=\"'f5c962'\">\r\n        <i class=\"materialdesign-icons mdi mdi-briefcase icon-yellow\"></i>\r\n      </span>\r\n      <span *ngSwitchCase=\"'A52A2A'\">\r\n        <i class=\"materialdesign-icons mdi mdi-briefcase icon-brown\"></i>\r\n      </span>\r\n      <span *ngSwitchCase=\"'7266ba'\">\r\n        <i class=\"materialdesign-icons mdi mdi-briefcase icon-voilet\"></i></span>\r\n      <span *ngSwitchCase=\"'6fd487'\">\r\n        <i class=\"materialdesign-icons mdi mdi-briefcase icon-lightgreen\"></i>\r\n      </span>\r\n      <span *ngSwitchCase=\"'fb59ee'\">\r\n        <i class=\"material-icons icon-pink\"></i>\r\n      </span>\r\n    </span>\r\n  </div>\r\n</div>\r\n<div *ngIf=\"params.colDef.field == 'timestamp'\">\r\n  <span class=\"ng-cell-headerName \">{{gridAPIRow.timestampText }}\r\n  </span>\r\n</div>\r\n\r\n<div *ngIf=\"params.colDef.field == 'isFavorite'\">\r\n  <div [ngSwitch]=\"gridAPIRow.isFavorite\">\r\n    <a *ngSwitchCase=\"true\" class=\"row-icon-padding-top7\" href=\"javascript:void(0)\" tabindex=\"0\"\r\n      (click)=\"gridAPIRow.isFavorite = !gridAPIRow.isFavorite; invokeParentMethod();\" title=\"Mark Unfavorite\">\r\n      <span class=\"material-icons\">star</span>\r\n    </a>\r\n    <a *ngSwitchCase=\"false\" class=\"row-icon-padding-top7\" href=\"javascript:void(0)\" tabindex=\"0\"\r\n      (click)=\"gridAPIRow.isFavorite = !gridAPIRow.isFavorite; invokeParentMethod();\" title=\"Mark Favorite\">\r\n      <span class=\"material-icons\">star_border</span>\r\n    </a>\r\n  </div>\r\n</div>\r\n\r\n<div *ngIf=\"params.colDef.field == 'history'\">\r\n  <a class=\"row-icon-padding-top7\" href=\"javascript:void(0)\" tabindex=\"0\" (click)=\"invokeParentMethod();\"\r\n    title=\"History\">\r\n    <span class=\"material-icons\">history_edu</span>\r\n  </a>\r\n</div>\r\n\r\n\r\n<div *ngIf=\"params.colDef.field == 'proressstatus'\" class=\"progress bg-light\" style=\"width: 100px; border-bottom: none !important; height: 20px;\">\r\n  <div *ngIf=\"gridAPIRow.isFavorite == 0 || gridAPIRow.isFavorite == 1 || gridAPIRow.isFavorite == 2\" class=\"progress-bar progress-bar-striped progress-bar-animated\" style=\"width:33.3%\"></div>\r\n  <div *ngIf=\"gridAPIRow.isFavorite == 1 || gridAPIRow.isFavorite == 2\" class=\"progress-bar bg-success progress-bar-striped progress-bar-animated\" style=\"width:33.3%\"></div>\r\n  <div *ngIf=\"gridAPIRow.isFavorite == 2\" class=\"progress-bar bg-warning progress-bar-striped progress-bar-animated\" style=\"width:33.4%\"></div>\r\n  <div *ngIf=\"gridAPIRow.isFavorite == 3\" class=\"progress-bar bg-dark progress-bar-striped progress-bar-animated\" style=\"width:100%\">Rejected</div>\r\n</div>\r\n",
                styles: [".row-icon-padding-top7{padding-top:\"7px\"}"]
            }] }
];
if (false) {
    /** @type {?} */
    CellrenderComponent.prototype.params;
    /** @type {?} */
    CellrenderComponent.prototype.gridAPIRow;
}

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/grid/simplecellclickrenderer/simplecellclick.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class SimplecellclickComponent {
    constructor() { }
    /**
     * @param {?} params
     * @return {?}
     */
    agInit(params) {
        this.params = params;
        this.cellValue = params.value;
        this.params.context.componentParent.gridEventCall(this.params.colDef, this.params.data, 'click');
    }
    /**
     * @return {?}
     */
    getValue() {
        return this.cellValue;
    }
    /**
     * @return {?}
     */
    getGui() {
        return document.createElement('div');
    }
    /**
     * @return {?}
     */
    destroy() {
    }
}
SimplecellclickComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-claims-simplecellclick',
                template: "\r\n",
                styles: [""]
            }] }
];
/** @nocollapse */
SimplecellclickComponent.ctorParameters = () => [];
if (false) {
    /** @type {?} */
    SimplecellclickComponent.prototype.params;
    /**
     * @type {?}
     * @private
     */
    SimplecellclickComponent.prototype.cellValue;
}

/**
 * @fileoverview added by tsickle
 * Generated from: lib/helpers/grid/helper.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class GridHelper {
    constructor() {
        this.gridEventCall = new Subject();
        this.gridApi = null;
        this.gridColumnApi = null;
        this.gridEvent = this.gridEventCall.asObservable();
        this.gridMap = {};
        this.gridSelectedRows = List([]);
    }
    /**
     * @param {?} eventType
     * @param {?} gridRequest
     * @return {?}
     */
    gridEventRequest(eventType, gridRequest) {
        /** @type {?} */
        const gridRequestEvent = {
            eventtype: EventType.RELOAD,
            gridConfiguration: gridRequest
        };
        this.gridEventCall.next(gridRequestEvent);
    }
    /**
     * @param {?=} rows
     * @return {?}
     */
    gridSelectedRow(rows) {
        if (rows) {
            this.gridSelectedRows = List([]);
            for (let i = 0; i < rows.length; i++) {
                this.gridSelectedRows = this.gridSelectedRows.push(rows[i].data);
            }
        }
        return fromJS(this.gridSelectedRows);
    }
    /**
     * @return {?}
     */
    clearGridSelectedRow() {
        this.gridSelectedRows = List([]);
    }
    /**
     * @param {?} gridId
     * @param {?=} additionalParams
     * @return {?}
     */
    gridAdditonalParams(gridId, additionalParams) {
        if (additionalParams) {
            if (this.gridMap[gridId]) {
                this.gridMap[gridId].params = additionalParams;
            }
            else {
                this.gridMap[gridId] = {};
                this.gridMap[gridId].params = additionalParams;
            }
        }
        return this.gridMap[gridId].params;
    }
    /**
     * @param {?} option
     * @return {?}
     */
    loadGridOptions(option) {
        /** @type {?} */
        let options = {
            columnDefs: [],
            rowData: [],
            defaultColDef: {
                sortable: true,
                filter: false,
                resizable: true,
            },
            pagination: false,
            suppressPaginationPanel: true,
            floatingFilter: true,
            accentedSort: true,
            rowHeight: 35,
            context: {
                componentParent: option
            }
        };
        // // if (option.allowRowSelection) {
        // //   options.rowSelection = option.rowSelection;
        // //   // tslint:disable-next-line: no-string-literal
        // //   options['checkboxSelection'] = isFirstColumn;
        // //   // tslint:disable-next-line: no-string-literal
        // //   options['headerCheckboxSelection'] = isFirstColumn,
        // //     options.rowDeselection = true;
        // // }
        return options;
    }
    /**
     * @param {?} params
     * @return {?}
     */
    onGridReady(params) {
        this.gridApi = params.api;
        this.gridColumnApi = params.columnApi;
    }
}
GridHelper.decorators = [
    { type: Injectable, args: [{
                providedIn: 'root'
            },] }
];
/** @nocollapse */ GridHelper.ngInjectableDef = ɵɵdefineInjectable({ factory: function GridHelper_Factory() { return new GridHelper(); }, token: GridHelper, providedIn: "root" });
if (false) {
    /**
     * @type {?}
     * @private
     */
    GridHelper.prototype.gridEventCall;
    /**
     * @type {?}
     * @private
     */
    GridHelper.prototype.gridApi;
    /**
     * @type {?}
     * @private
     */
    GridHelper.prototype.gridColumnApi;
    /** @type {?} */
    GridHelper.prototype.gridEvent;
    /** @type {?} */
    GridHelper.prototype.gridMap;
    /** @type {?} */
    GridHelper.prototype.gridSelectedRows;
}

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/basecomponent.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class BaseComponent {
}

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/grid/grid.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
pdfMake.vfs = pdfFonts.pdfMake.vfs;
class GridComponent extends BaseComponent {
    /**
     * @param {?} gridService
     * @param {?} commonServiceEvent
     * @param {?} resizeService
     * @param {?} config
     * @param {?} changeDetecorRef
     */
    constructor(gridService, commonServiceEvent, resizeService, config, changeDetecorRef) {
        super();
        this.gridService = gridService;
        this.commonServiceEvent = commonServiceEvent;
        this.resizeService = resizeService;
        this.config = config;
        this.changeDetecorRef = changeDetecorRef;
        this.page = 1;
        this.frameworkComponents = { cellRenderer: CellrenderComponent, simplecellClickRenderer: SimplecellclickComponent };
        this.components = { simpleCellRenderer: SimpleCellRenderer };
        this.showmenu = false;
        this.toggle = Map({});
        this.additionalParams = { gridId: '', totalCount: -1, pageSize: 0 };
        this.checked = true;
        this.paginationActions = ['prev', 'next', 'first', 'last'];
        this.visibilitySelected = [];
        this.actionSelected = '';
        this.gridActionOptions = gridaction;
        this.gridColumnModalOpen = false;
        this.gridColumnModalVisibilityOpen = false;
        this.gridAction = Action;
        this.pdfMake = pdfMake;
        this.searchBoxWidth = 0;
        this.paginatorWidth = 350;
        this.displayPanel = true;
        this.hideGridSection = false;
        this.pagingAction = PagingAction;
        this.searchCriteria = new Array();
        this.gridReqURL = '';
        this.allowPaging = false;
        this.allowServerSideFilter = false;
        this.allowCleintSideFilter = false;
        this.allowServerSideSort = false;
        this.allowClientSideSort = false;
        this.allowRowSelection = false;
        this.rowSelection = RowSelectionType.SINGLE;
        this.width = 0;
        this.label = '';
        this.sharedParameter = '';
        this.node = '';
        // tslint:disable-next-line: no-output-rename
        this.gridEvent = new EventEmitter();
        this.inputValue = '';
        this.searchChange = (/**
         * @param {?} action
         * @return {?}
         */
        (action) => {
            switch (action) {
                case EAction.FOCUS:
                    this.calcStyle(false);
                    break;
                default:
                    break;
            }
        });
        this.openPanel = (/**
         * @return {?}
         */
        () => {
            this.calcStyle(true);
        });
        this.saveState = (/**
         * @return {?}
         */
        () => {
            /** @type {?} */
            const columnState = this.gridColumnApi.getColumnState();
            /** @type {?} */
            const sortState = this.gridApi.getSortModel();
            /** @type {?} */
            const originalColumnState = this.gridOptions.columnDefs;
            /** @type {?} */
            let colDef = List([]);
            colDef = buildColumnState(originalColumnState, columnState, sortState);
            this.gridService.saveState(colDef.toArray(), this.gridId).subscribe((/**
             * @param {?} response
             * @return {?}
             */
            (response) => {
                console.log(response);
            }));
            this.gridColumnApi.setColumnState(colDef);
            this.gridColumnModalVisibilityOpen = false;
            this.gridColumnModalOpen = false;
        });
        this.restorestate = (/**
         * @return {?}
         */
        () => {
            this.gridService.restoreState(this.gridId).subscribe((/**
             * @param {?} response
             * @return {?}
             */
            (response) => {
                /** @type {?} */
                const gridContextMenu = Map(JSON.parse(response));
                this.gridOptions.columnDefs = JSON.parse(response).columns;
                this.gridColumnApi.setColumnState(JSON.parse(response).columns);
                this.changeDetecorRef.markForCheck();
            }));
        });
        this.onHeaderChange = (/**
         * @param {?} column
         * @return {?}
         */
        (column) => {
            /** @type {?} */
            const col = this.gridOptions.columnApi.getColumn(column.colId);
            // obtain the column definition from the column
            /** @type {?} */
            const colDef = col.getColDef();
            // update the header name
            colDef.headerName = column.headerName;
            // the column is now updated. to reflect the header change, get the grid refresh the header
            this.gridOptions.api.refreshHeader();
        });
        this.pagingCall = (/**
         * @param {?} pageNumber
         * @param {?} action
         * @return {?}
         */
        (pageNumber, action) => {
            /** @type {?} */
            let recordFetchLink = {
                url: '',
                methodtype: EMethod.GET
            };
            switch (action) {
                case this.pagingAction.First:
                    recordFetchLink.url = this.links.first.href;
                    break;
                case this.pagingAction.Next:
                    recordFetchLink.url = this.links.next.href;
                    break;
                case this.pagingAction.Prev:
                    recordFetchLink.url = this.links.prev.href;
                    break;
                case this.pagingAction.Last:
                    recordFetchLink.url = this.links.last.href;
                    break;
                default:
                    break;
            }
            if (recordFetchLink.url === null) {
                return;
            }
            this.page = pageNumber;
            this.nextRecord(recordFetchLink, pageNumber);
        });
        this.searchCall = (/**
         * @param {?} searchCriteria
         * @return {?}
         */
        (searchCriteria) => {
            if (this.allowCleintSideFilter) {
                this.gridOptions.api.setFilterModel(null);
                searchCriteria.forEach((/**
                 * @param {?} col
                 * @return {?}
                 */
                (col) => {
                    /** @type {?} */
                    const filterInstance = this.gridApi.getFilterInstance(col.field);
                    switch (col.type) {
                        case 'string':
                            filterInstance.setModel({ type: 'constains', filter: col.value });
                            break;
                        case 'number':
                            filterInstance.setModel({ type: 'equals', filter: col.value });
                            break;
                        default:
                            filterInstance.setModel({ type: 'constains', filter: col.value });
                            break;
                    }
                    filterInstance.applyModel();
                }));
                this.gridApi.onFilterChanged();
            }
            else if (this.allowServerSideFilter) {
                this.searchCriteria = [...searchCriteria];
                /** @type {?} */
                let parmsQueryReq = new HttpParams();
                /** @type {?} */
                const initialQueryKeys = this.gridRequest.params ? this.gridRequest.params.keys() : [];
                initialQueryKeys.forEach((/**
                 * @param {?} key
                 * @return {?}
                 */
                (key) => {
                    if (key.indexOf('_sort') < 0) {
                        parmsQueryReq = parmsQueryReq.append(key, this.gridRequest.params.get(key));
                    }
                }));
                if (searchCriteria.length > 0) {
                    searchCriteria.forEach((/**
                     * @param {?} filter
                     * @return {?}
                     */
                    filter => {
                        if (parmsQueryReq.has(filter.field)) {
                            parmsQueryReq = parmsQueryReq.delete(filter.field);
                        }
                        parmsQueryReq = parmsQueryReq.set(filter.field, filter.value);
                    }));
                }
                /** @type {?} */
                const sortinManager = this.gridApi.getSortModel();
                if (sortinManager !== null && sortinManager.length > 0) {
                    if (parmsQueryReq.has('_sort')) {
                        parmsQueryReq.delete('_sort');
                    }
                    parmsQueryReq = parmsQueryReq.append('_sort', (sortinManager[0].sort === 'desc' ? '-' : '') + sortinManager[0].colId);
                }
                if (parmsQueryReq.has('_start')) {
                    parmsQueryReq.delete('_start');
                }
                parmsQueryReq = parmsQueryReq.set('_start', '1');
                this.page = 1;
                this.gridRequest.url = this.gridReqURL;
                this.gridUpdateRequestCall(this.gridRequest, parmsQueryReq);
                this.searchCriteria = [...searchCriteria];
            }
        });
        this.visibilityChange = (/**
         * @param {?} fields
         * @return {?}
         */
        (fields) => {
            this.columnVisibiltyOptions.forEach((/**
             * @param {?} field
             * @return {?}
             */
            (field) => {
                this.gridColumnApi.setColumnVisible(field.value, !(fields.indexOf(field.value) < 0));
            }));
        });
        this.gridActionChange = (/**
         * @param {?} action
         * @return {?}
         */
        (action) => {
            // tslint:disable-next-line: radix
            switch (parseInt(action)) {
                case Action.SAVE:
                    this.saveState();
                    break;
                case Action.REFRESH:
                    this.gridApi.setSortModel(null);
                    this.searchCriteria = new Array();
                    this.searchComp.removeAll();
                    this.filterQuery = new HttpParams();
                    /** @type {?} */
                    const queryKeys = this.gridRequest.params ? this.gridRequest.params.keys() : [];
                    if (queryKeys.length > 0) {
                        queryKeys.forEach((/**
                         * @param {?} key
                         * @return {?}
                         */
                        key => {
                            /** @type {?} */
                            let value = this.gridRequest.params ? this.gridRequest.params.get(key) : null;
                            this.filterQuery = this.filterQuery.set(key, value);
                        }));
                    }
                    this.filterQuery = this.filterQuery.set('_start', '1');
                    this.page = 1;
                    this.gridRequestCall(this.gridRequest, this.filterQuery);
                    /** @type {?} */
                    const arg = {
                        eventtype: EventType.RELOAD
                    };
                    this.gridEvent.emit(arg);
                    break;
                case Action.EXCEL:
                    // const params = { processCellCallback: exportToColumn };
                    // this.gridApi.exportDataAsCsv(params);
                    this.exportXLSX();
                    break;
                case Action.PDF:
                    ////this.generatePdf();
                    this.pdfExport();
                    break;
                case Action.RESTORE:
                    this.restorestate();
                    break;
                case Action.EDIT:
                    this.gridColumnModalOpen = true;
                    break;
                case Action.VISIBILTY:
                    this.gridColumnModalVisibilityOpen = true;
                    break;
                default:
                    break;
            }
            this.actionSelected = '';
        });
        this.exportXLSX = (/**
         * @return {?}
         */
        () => {
            /** @type {?} */
            const data = [
                [] // header row
            ];
            /** @type {?} */
            const rows = this.gridOptions.rowData;
            /** @type {?} */
            const sheet = {};
            /** @type {?} */
            let j = 0;
            /** @type {?} */
            const columns = this.gridOptions.columnDefs;
            /** @type {?} */
            const leftCol = [];
            /** @type {?} */
            const midCol = [];
            /** @type {?} */
            const rightCol = [];
            columns.forEach((/**
             * @param {?} col
             * @return {?}
             */
            (col) => {
                if ((col.headerName) && (col.headerName !== '')) {
                    if (col.pinnedLeft && col.pinnedLeft === true) {
                        leftCol.push(col);
                    }
                    else if (col.pinnedRight && col.pinnedRight === true) {
                        rightCol.push(col);
                    }
                    else {
                        midCol.push(col);
                    }
                }
            }));
            /** @type {?} */
            const fin = leftCol.concat(midCol).concat(rightCol);
            fin.forEach((/**
             * @param {?} col
             * @param {?} i
             * @return {?}
             */
            (col, i) => {
                // hide column header in export
                /** @type {?} */
                let showColHeader = true;
                if (col.exportToCol != null
                    && col.exportToCol !== '' && col.exportToCol === false) {
                    showColHeader = false;
                }
                if (col.headerName) {
                    if (!col.hide && col.headerName !== '') {
                        /** @type {?} */
                        const loc = utils.encode_cell({
                            r: 0,
                            c: j
                        });
                        if (showColHeader) {
                            sheet[loc] = {
                                v: col.headerName
                            };
                            j++;
                        }
                    }
                }
            }));
            /** @type {?} */
            let endLoc;
            rows.forEach((/**
             * @param {?} row
             * @param {?} ri
             * @return {?}
             */
            (row, ri) => {
                ri += 1;
                /** @type {?} */
                let ci = 0;
                fin.forEach((/**
                 * @param {?} col
                 * @return {?}
                 */
                (col) => {
                    if (col.field !== 'selectionRowHeaderCol') {
                        // hide column from export to excel
                        /** @type {?} */
                        let showCol = true;
                        if (col.exportToCol != null &&
                            col.exportToCol !== ''
                            && col.exportToCol === false) {
                            showCol = false;
                        }
                        if (showCol && !col.hide) {
                            /** @type {?} */
                            const loc = utils.encode_cell({
                                r: ri,
                                c: ci
                            });
                            if (col.exportToCol != null &&
                                col.exportToCol !== '' &&
                                col.exportToCol.length > 0) {
                                /** @type {?} */
                                let val = '';
                                col.exportToCol.forEach(col.exportToCol, (/**
                                 * @param {?} item
                                 * @return {?}
                                 */
                                (item) => {
                                    // val += row.entity[item.col];
                                    val += (row.entity[item.col]
                                        && row.entity[item.col] != null) ? row.entity[item.col] + ' ' : '';
                                }));
                                sheet[loc] = {
                                    v: val,
                                    t: 's'
                                };
                            }
                            else {
                                //if (col.colDef.visible) {
                                sheet[loc] = {
                                    v: ((row[col.field])
                                        && row[col.field] != null) ?
                                        row[col.field] : '',
                                    t: 's'
                                };
                            }
                            endLoc = loc;
                            ci += 1;
                        }
                    }
                }));
            }));
            /** @type {?} */
            const aaa = 'A1';
            sheet['!ref'] = utils.encode_range({
                s: aaa,
                e: endLoc
            });
            /** @type {?} */
            const workbook = {
                SheetNames: ['Sheet1'],
                Sheets: {
                    Sheet1: sheet
                }
            };
            /** @type {?} */
            const wopts = {};
            /** @type {?} */
            const wbout = write(workbook, {
                bookType: 'xlsx',
                bookSST: false,
                type: 'binary'
            });
            saveAs(new Blob([s2ab(wbout)], {
                type: ''
            }), this.gridId + '.xlsx');
            /**
             * @param {?} s
             * @return {?}
             */
            function s2ab(s) {
                /** @type {?} */
                const buf = new ArrayBuffer(s.length);
                /** @type {?} */
                const view = new Uint8Array(buf);
                for (var i = 0; i != s.length; ++i)
                    view[i] = s.charCodeAt(i) & 0xFF;
                return buf;
            }
        });
        // gridColumnModalClose = () => {
        // }
        this.gridColumnModalClose = (/**
         * @return {?}
         */
        () => {
            this.gridColumnModalOpen = !this.gridColumnModalOpen;
        });
        this.gridColumnModalVisibilityClose = (/**
         * @return {?}
         */
        () => {
            this.gridColumnModalVisibilityOpen = !this.gridColumnModalVisibilityOpen;
        });
        this.pdfExport = (/**
         * @return {?}
         */
        () => {
            /** @type {?} */
            const exportColumnHeaders = this.getColumnHeaders();
            /** @type {?} */
            const exportData = this.getData(exportColumnHeaders);
            /** @type {?} */
            const docDefinition = this.prepareAsPdf(exportColumnHeaders, exportData);
            /** @type {?} */
            const isIEOrEdge = /msie\s|trident\/|edge\//i.test(window.navigator.userAgent);
            if (isIEOrEdge) {
                this.downloadPDF(this.label, docDefinition);
            }
            else {
                pdfMake.createPdf(docDefinition).open();
            }
        });
        this.downloadPDF = (/**
         * @param {?} fileName
         * @param {?} docDefinition
         * @return {?}
         */
        (fileName, docDefinition) => {
            /** @type {?} */
            const D = document;
            /** @type {?} */
            const a = D.createElement('a');
            /** @type {?} */
            const strMimeType = 'application/octet-stream;charset=utf-8';
            /** @type {?} */
            let rawFile;
            /** @type {?} */
            let ieVersion;
            ieVersion = /*@cc_on!@*/ false || !!document['documentMode'];
            /** @type {?} */
            const doc = pdfMake.createPdf(docDefinition);
            /** @type {?} */
            let blob;
            doc.getBuffer((/**
             * @param {?} buffer
             * @return {?}
             */
            (buffer) => {
                blob = new Blob([buffer]);
                // IE10+
                if (navigator.msSaveBlob) {
                    return navigator.msSaveBlob(blob, fileName);
                }
                // Previously:  && ieVersion < 10
                // ieVersion now returns a boolean for the
                // sake of sanity. We just check `msSaveBlob` first.
                if (ieVersion) {
                    /** @type {?} */
                    const frame = D.createElement('iframe');
                    document.body.appendChild(frame);
                    frame.contentWindow.document.open('text/html', 'replace');
                    frame.contentWindow.document.write(blob);
                    frame.contentWindow.document.close();
                    frame.contentWindow.focus();
                    frame.contentWindow.document.execCommand('SaveAs', true, fileName);
                    document.body.removeChild(frame);
                    return true;
                }
            }));
        });
        this.getColumnHeaders = (/**
         * @return {?}
         */
        () => {
            /** @type {?} */
            let headers = [];
            this.gridOptions.columnDefs.forEach((/**
             * @param {?} gridCol
             * @param {?} index
             * @return {?}
             */
            (gridCol, index) => {
                if ((!gridCol.hide) &&
                    gridCol.exporterSuppressExport !== true) {
                    headers.push({
                        name: gridCol.field,
                        displayName: gridCol.headerName,
                        width: gridCol.width,
                        exportToCol: gridCol.gridCol,
                        align: gridCol.type === 'number' ? 'right' : 'left'
                    });
                }
            }));
            headers = headers.slice(0, 11);
            return headers;
        });
        this.getData = (/**
         * @param {?} columnHeader
         * @return {?}
         */
        (columnHeader) => {
            /** @type {?} */
            const data = [];
            this.gridOptions.rowData.forEach((/**
             * @param {?} row
             * @param {?} index
             * @return {?}
             */
            (row, index) => {
                if (row.exporterEnableExporting !== false) {
                    /** @type {?} */
                    const extractedRow = [];
                    columnHeader.forEach((/**
                     * @param {?} gridCol
                     * @param {?} index
                     * @return {?}
                     */
                    (gridCol, index) => {
                        /** @type {?} */
                        const cellValue = row[gridCol.name];
                        /** @type {?} */
                        const extractedField = {
                            value: this.exporterFieldCallback(row, gridCol, cellValue)
                        };
                        extractedRow.push(extractedField);
                    }));
                    data.push(extractedRow);
                }
            }));
            return data;
        });
        this.formatRowAsPdf = (/**
         * @return {?}
         */
        () => {
            return (/**
             * @param {?} row
             * @return {?}
             */
            (row) => {
                return row.map(this.formatFieldAsPdfString);
            });
        });
        this.prepareAsPdf = (/**
         * @param {?} exportColumnHeaders
         * @param {?} exportData
         * @return {?}
         */
        (exportColumnHeaders, exportData) => {
            /** @type {?} */
            const headerWidths = this.calculatePdfHeaderWidths(exportColumnHeaders);
            /** @type {?} */
            const headerColumns = exportColumnHeaders.map((/**
             * @param {?} header
             * @return {?}
             */
            (header) => {
                return { text: header.headerName === undefined ? header.displayName : header.headerName, style: 'tableHeader' };
            }));
            /** @type {?} */
            const stringData = exportData.map(this.formatRowAsPdf());
            /** @type {?} */
            const allData = [headerColumns].concat(stringData);
            /** @type {?} */
            let docDefinition = {
                pageOrientation: 'landscape',
                pageSize: 'A4',
                content: [{
                        style: 'tableStyle',
                        table: {
                            headerRows: 1,
                            widths: headerWidths,
                            body: allData
                        }
                    }],
                styles: {
                    tableStyle: {
                        padding: [0, 0, 0, 0]
                    },
                    tableHeader: {
                        fontSize: 9,
                        bold: true,
                        italics: false,
                        color: 'black'
                    }
                },
                defaultStyle: {
                    fontSize: 7
                }
            };
            docDefinition.header = {
                text: this.label,
                style: 'headerStyle'
            };
            ////if (grid.options.exporterPdfFooter) {
            docDefinition.footer = (/**
             * @param {?} currentPage
             * @param {?} pageCount
             * @return {?}
             */
            function (currentPage, pageCount) {
                return {
                    text: currentPage.toString() + ' of ' + pageCount.toString(),
                    style: 'footerStyle'
                };
            });
            //// }
            ////  docDefinition = () => {
            docDefinition.styles.footerStyle = {
                fontSize: 10,
                bold: true,
                margin: [40, 0, 0, 0]
            };
            docDefinition.styles.headerStyle = {
                fontSize: 10,
                bold: true,
                margin: [40, 20, 0, 0]
            };
            //// return docDefinition;
            //// };
            return docDefinition;
        });
        this.calculatePdfHeaderWidths = (/**
         * @param {?} exportHeaders
         * @return {?}
         */
        (exportHeaders) => {
            /** @type {?} */
            let baseGridWidth = 0;
            exportHeaders.forEach((/**
             * @param {?} value
             * @return {?}
             */
            (value) => {
                if (typeof (value.width) === 'number') {
                    baseGridWidth += value.width;
                }
            }));
            /** @type {?} */
            let extraColumns = 0;
            exportHeaders.forEach((/**
             * @param {?} value
             * @return {?}
             */
            (value) => {
                if (value.width === '*') {
                    extraColumns += 100;
                }
                if (typeof (value.width) === 'string' && value.width.match(/(\d)*%/)) {
                    // tslint:disable-next-line: radix
                    /** @type {?} */
                    const percent = parseInt(value.width.match(/(\d)*%/)[0]);
                    value.width = baseGridWidth * percent / 100;
                    extraColumns += value.width;
                }
            }));
            /** @type {?} */
            const gridWidth = baseGridWidth + extraColumns;
            return exportHeaders.map((/**
             * @param {?} header
             * @return {?}
             */
            (header) => {
                return header.width === '*' ? header.width : header.width *
                    675 / gridWidth;
            }));
        });
        this.exporterFieldCallback = (/**
         * @param {?} row
         * @param {?} col
         * @param {?} value
         * @return {?}
         */
        (row, col, value) => {
            if (col.exportToCol && col.exportToCol !== null
                && col.exportToCol !== '') {
                /** @type {?} */
                let val = '';
                col.exportToCol.forEach((/**
                 * @param {?} item
                 * @return {?}
                 */
                (item) => {
                    val += row[item.col] ? row[item.col] + ' ' : '';
                }));
                value = val.trim();
            }
            return value;
        });
        this.formatFieldAsPdfString = (/**
         * @param {?} field
         * @return {?}
         */
        (field) => {
            /** @type {?} */
            let returnVal;
            if (field.value == null) { // we want to catch anything null-ish, hence just == not ===
                returnVal = '';
            }
            else if (typeof (field.value) === 'number') {
                returnVal = field.value.toString();
            }
            else if (typeof (field.value) === 'boolean') {
                returnVal = (field.value ? 'TRUE' : 'FALSE');
            }
            else if (typeof (field.value) === 'string') {
                returnVal = field.value.replace(/"/g, '""');
            }
            else {
                returnVal = JSON.stringify(field.value).replace(/^"/, '').replace(/"$/, '');
            }
            if (field.alignment && typeof (field.alignment) === 'string') {
                returnVal = { text: returnVal, alignment: field.alignment };
            }
            return returnVal;
        });
        this.gridUpdateRequestCall = (/**
         * @param {?} request
         * @param {?=} filterQuery
         * @return {?}
         */
        (request, filterQuery) => {
            this.gridRequestCall(request, filterQuery);
        });
        this.gridRequestCall = (/**
         * @param {?} gridRequest
         * @param {?} filterQuery
         * @return {?}
         */
        (gridRequest, filterQuery) => {
            this.watcherSubscription = this.gridService.getData(gridRequest, filterQuery, this.gridRequest.headers).subscribe((/**
             * @param {?} response
             * @return {?}
             */
            (response) => {
                this.gridOptions.rowData = response._embedded[this.node];
                ///this.gridId = response.additionalParams['gridId'];
                if (response._links !== null &&
                    response._links !== undefined &&
                    response._links.self !== null &&
                    response._links.self !== undefined) {
                    /** @type {?} */
                    const parmValue = getURLParameter(response._links.self.href, '_num');
                    this.additionalParams.pageSize = parseInt(parmValue);
                    /** @type {?} */
                    const parmValueTotal = getURLParameter(response._links.self.href, '_count');
                    this.additionalParams.totalCount = parseInt(parmValueTotal);
                }
                else {
                    this.additionalParams.pageSize = response.count;
                }
                this.links = response._links;
                this.gridOptions.api.setRowData(this.gridOptions.rowData);
                /// this.additionalParams = response.additionalParams;
                ///this.commonServiceEvent.gridAdditonalParams(this.gridId, response.additionalParams);
                this.changeDetecorRef.markForCheck();
                if (this.gridApi.api && this.gridApi.api.sizeColumnsToFit) {
                    this.gridApi.api.sizeColumnsToFit();
                }
                setTimeout((/**
                 * @return {?}
                 */
                () => {
                    this.gridApi.api.resetRowHeights();
                }), 500);
                this.watcherSubscription.unsubscribe();
            }));
        });
        this.nextRecord = (/**
         * @param {?} pageRequest
         * @param {?} pageNumber
         * @return {?}
         */
        (pageRequest, pageNumber) => {
            this.gridUpdateRequestCall(pageRequest);
        });
        this.calcStyle = (/**
         * @param {?=} displayPanelV
         * @return {?}
         */
        (displayPanelV = true) => {
            if (this.width === 0) {
                this.width = this.field.nativeElement.clientWidth;
            }
            /** @type {?} */
            const widthLeft = this.width - this.paginatorWidth;
            if (widthLeft < 400) {
                if (!displayPanelV) {
                    this.searchBoxWidth = this.width - 100;
                }
                else {
                    this.searchBoxWidth = 350;
                }
                this.displayPanel = displayPanelV;
            }
            else {
                this.searchBoxWidth = widthLeft - 40;
            }
        });
        this.gridEventCall = (/**
         * @param {?} colDef
         * @param {?} data
         * @param {?} eventType
         * @return {?}
         */
        (colDef, data, eventType) => {
            /** @type {?} */
            const arg = {
                cell: colDef,
                data,
                eventtype: EventType.CLICK
            };
            this.gridEvent.emit(arg);
        });
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        this.gridReqURL = this.gridRequest.url;
        // this.gridReqParams = this.gridRequest.params;
        this.globalResource = this.config.configservice.Resource;
        this.resizeService.onResize$
            .pipe(delay(0))
            .subscribe((/**
         * @param {?} x
         * @return {?}
         */
        x => {
            if (x > 2) {
                this.hideGridSection = false;
            }
            else {
                this.hideGridSection = true;
            }
        }));
        this.gridOptions = this.commonServiceEvent.loadGridOptions(this);
        this.gridService.getState(this.gridStateRequest).subscribe((/**
         * @param {?} response
         * @return {?}
         */
        (response) => {
            this.gridOptions.columnDefs = JSON.parse(response).columns;
            this.columnVisibiltyOptions =
                this.processColumnVisibiltyState(this.gridOptions.columnDefs);
            if (this.gridOptions.rowData.length > 0) {
                this.gridOptions.api.setColumnDefs(this.gridOptions.columnDefs);
            }
        }));
        this.gridService.getResource(this.respourceAPI).subscribe((/**
         * @param {?} resource
         * @return {?}
         */
        (resource) => {
            this.resource = resource;
        }));
        this.defaultColDef = {
            sortable: true,
            filter: false,
            resizable: true
        };
        if (this.allowRowSelection) {
            this.defaultColDef.checkboxSelection = isFirstColumn;
        }
        ;
        if (this.allowRowSelection && this.rowSelection == RowSelectionType.MULTI) {
            this.defaultColDef.headerCheckboxSelection = isFirstColumn;
        }
        ;
        this.gridEventSubscription = this.commonServiceEvent.gridEvent
            .subscribe((/**
         * @param {?} gridRequestEvent
         * @return {?}
         */
        (gridRequestEvent) => {
            switch (gridRequestEvent.eventtype) {
                case EventType.RELOAD:
                    this.gridRequestCall(gridRequestEvent.gridConfiguration, gridRequestEvent.gridConfiguration.params);
                    break;
                default:
                    break;
            }
        }));
    }
    /**
     * @return {?}
     */
    ngOnDestroy() {
        this.filterQuery = null;
        this.gridRequest = null;
    }
    /**
     * @return {?}
     */
    onScroll() {
        console.log('scrolled!!');
    }
    /**
     * @return {?}
     */
    ngAfterViewInit() {
        this.calcStyle();
        console.log(this.field);
    }
    /**
     * @param {?} params
     * @return {?}
     */
    onGridReady(params) {
        this.gridApi = params.api;
        this.gridColumnApi = params.columnApi;
        this.gridService.getData(this.gridRequest, this.gridRequest.params, this.gridRequest.headers).subscribe((/**
         * @param {?} response
         * @return {?}
         */
        (response) => {
            this.commonServiceEvent.gridSelectedRows = List([]);
            this.gridOptions.api.setColumnDefs(this.gridOptions.columnDefs);
            this.gridOptions.rowData = response._embedded[this.node];
            this.gridOptions.api.setRowData(this.gridOptions.rowData);
            if (response._links !== null &&
                response._links !== undefined &&
                response._links.self !== null &&
                response._links.self !== undefined) {
                /** @type {?} */
                const parmValue = getURLParameter(response._links.self.href, '_num');
                this.additionalParams.pageSize = parseInt(parmValue);
                /** @type {?} */
                const parmValueTotal = getURLParameter(response._links.self.href, '_count');
                this.additionalParams.totalCount = parseInt(parmValueTotal);
            }
            else {
                this.additionalParams.pageSize = response.count;
            }
            this.links = response._links;
            //// this.commonServiceEvent.gridAdditonalParams(this.gridId, response.additionalParams);
            this.changeDetecorRef.markForCheck();
            if (this.sharedParameter && response[this.sharedParameter]) {
                this.label = (response[this.sharedParameter].label) ?
                    response[this.sharedParameter].label : this.label;
            }
            if (params.api && params.api.sizeColumnsToFit) {
                params.api.sizeColumnsToFit();
            }
            setTimeout((/**
             * @return {?}
             */
            () => {
                params.api.resetRowHeights();
            }), 500);
        }));
    }
    /**
     * @param {?} column
     * @return {?}
     */
    columnSelection(column) {
        this.gridColumnApi.setColumnVisible(column.field, column.hide);
        column.hide = !column.hide;
    }
    /**
     * @param {?} params
     * @return {?}
     */
    onFirstDataRendered(params) {
        if (params.api && params.api.sizeColumnsToFit) {
            params.api.sizeColumnsToFit();
        }
    }
    /**
     * @param {?} event
     * @return {?}
     */
    onSelectionChanged(event) {
        /** @type {?} */
        const row = event.api.getSelectedNodes();
        this.commonServiceEvent.gridSelectedRow(row);
        /** @type {?} */
        const arg = {
            eventtype: EventType.SELECTION
        };
        this.gridEvent.emit(arg);
    }
    /**
     * @param {?} column
     * @param {?} key
     * @return {?}
     */
    pinSelection(column, key) {
        this.gridColumnApi.setColumnPinned(column.field, key);
        column.pinned = key;
    }
    /**
     * @param {?} parms
     * @return {?}
     */
    onFilterChanged(parms) {
        if (!this.allowServerSideFilter) {
            return;
        }
        /** @type {?} */
        const filterManager = parms.api.filterManager.allFilters;
        /** @type {?} */
        const columns = Object.keys(filterManager);
        /** @type {?} */
        let filterQuery = new HttpParams();
        if (columns.length > 0) {
            // tslint:disable-next-line: prefer-for-of
            /** @type {?} */
            const queryKeys = this.gridRequest.params ? this.gridRequest.params.keys() : [];
            queryKeys.forEach((/**
             * @param {?} key
             * @return {?}
             */
            (key) => {
                /** @type {?} */
                let value = this.gridRequest.params ? this.gridRequest.params.get(key) : null;
                if (value === undefined || value == null) {
                    value = this.filterQuery.get(key);
                }
                filterQuery = filterQuery.append(key, value);
            }));
            for (let i = 0; i < columns.length; i++) {
                /** @type {?} */
                const filterVal = filterManager[columns[i]].filterPromise.resolution.getModel();
                if (filterVal && filterVal.filter && filterVal.filter !== '') {
                    filterQuery = filterQuery.append(columns[i], filterVal.filter);
                }
            }
            this.gridUpdateRequestCall(this.gridRequest, this.gridRequest.params);
        }
    }
    /**
     * @param {?} parms
     * @return {?}
     */
    onFilterModified(parms) {
    }
    /**
     * @param {?} event
     * @return {?}
     */
    onColumnResized(event) {
        if (event.finished) {
            this.gridApi.resetRowHeights();
        }
    }
    /**
     * @param {?} parms
     * @return {?}
     */
    onSortChanged(parms) {
        if (!this.allowServerSideSort) {
            return;
        }
        /** @type {?} */
        const sortinManager = parms.api.getSortModel();
        if (sortinManager.length > 0) {
            /** @type {?} */
            let parmsQueryReq = new HttpParams();
            parmsQueryReq = parmsQueryReq.append('_sort', (sortinManager[0].sort === 'desc' ? '-' : '') + sortinManager[0].colId);
            /** @type {?} */
            const initialQueryKeys = this.gridRequest.params ? this.gridRequest.params.keys() : [];
            // // const filterQueryKeys = this.filterQuery ? this.filterQuery.keys() : [];
            initialQueryKeys.forEach((/**
             * @param {?} key
             * @return {?}
             */
            (key) => {
                if (key.indexOf('_sort') < 0) {
                    parmsQueryReq = parmsQueryReq.append(key, this.gridRequest.params.get(key));
                }
            }));
            if (this.searchCriteria.length > 0) {
                this.searchCriteria.forEach((/**
                 * @param {?} filter
                 * @return {?}
                 */
                filter => {
                    if (parmsQueryReq.has(filter.field)) {
                        parmsQueryReq = parmsQueryReq.delete(filter.field);
                    }
                    parmsQueryReq = parmsQueryReq.set(filter.field, filter.value);
                }));
            }
            if (parmsQueryReq.has('_start')) {
                parmsQueryReq.delete('_start');
            }
            parmsQueryReq = parmsQueryReq.set('_start', (((this.page - 1) * this.additionalParams.pageSize) + 1).toString());
            this.gridUpdateRequestCall(this.gridRequest, parmsQueryReq);
        }
    }
    /**
     * @param {?} colDef
     * @return {?}
     */
    processColumnVisibiltyState(colDef) {
        /** @type {?} */
        const options = [];
        colDef.forEach((/**
         * @param {?} col
         * @return {?}
         */
        (col) => {
            /** @type {?} */
            const option = { value: '' };
            option.value = col.field,
                option.label = col.headerName;
            if (!col.hide) {
                this.visibilitySelected.push(col.field);
            }
            options.push(option);
        }));
        return options;
    }
    /**
     * @return {?}
     */
    generatePdf() {
        /** @type {?} */
        let keysArray = [];
        this.gridOptions.columnDefs.forEach((/**
         * @param {?} column
         * @return {?}
         */
        (column) => {
            keysArray.push(column['field']);
        }));
        /** @type {?} */
        let documentDefinition = {
            content: [
                {
                    layout: 'lightHorizontalLines',
                    // optional
                    table: {
                        // headers are automatically repeated if the table spans over multiple pages
                        // you can declare how many rows should be treated as headers
                        headerRows: 1,
                        //  widths: [ '*', 'auto', 100, '*' ],
                        body: []
                    }
                }
            ],
            styles: {
                footerStyle: {
                    fontSize: 10,
                    bold: true,
                    margin: [40, 0, 0, 0]
                },
                header: {
                    fontSize: 20,
                    bold: true,
                    margin: [40, 20, 0, 0]
                }
            }
        };
        documentDefinition.content[0].table.body.push(keysArray);
        for (let i = 0; i < this.gridOptions.rowData.length; i++) {
            /** @type {?} */
            const row = [];
            for (let j = 0; j < keysArray.length; j++) {
                /** @type {?} */
                const key = keysArray[j];
                row.push(this.gridOptions.rowData[i][key]);
            }
            documentDefinition.content[0].table.body.push(row);
        }
        //const documentDefinition = { content: 'This is an sample PDF printed with pdfMake' };
        /** @type {?} */
        const tableLayouts = {
            exampleLayout: {
                hLineWidth: (/**
                 * @param {?} i
                 * @param {?} node
                 * @return {?}
                 */
                (i, node) => {
                    if (i === 0 || i === node.table.body.length) {
                        return 0;
                    }
                    return (i === node.table.headerRows) ? 2 : 1;
                }),
                vLineWidth: (/**
                 * @param {?} i
                 * @param {?} node
                 * @return {?}
                 */
                (i, node) => {
                    return (i === 0 || i === node.table.widths.length) ? 2 : 1;
                }),
                hLineColor: (/**
                 * @param {?} i
                 * @param {?} node
                 * @return {?}
                 */
                (i, node) => {
                    return (i === 0 || i === node.table.body.length) ? 'black' : 'gray';
                }),
                paddingLeft: (/**
                 * @param {?} i
                 * @param {?} node
                 * @return {?}
                 */
                (i, node) => {
                    return (i === 0 || i === node.table.widths.length) ? 'black' : 'gray';
                }),
                paddingRight: (/**
                 * @param {?} i
                 * @param {?} node
                 * @return {?}
                 */
                (i, node) => {
                    return (i === node.table.widths.length - 1) ? 0 : 8;
                })
            }
        };
        this.pdfMake.createPdf(documentDefinition, tableLayouts).open();
    }
}
GridComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-claims-grid',
                template: "<div class=\"row mb-4 grid-margin\">\r\n  <div class=\"col-12 mb-4\">\r\n    <div class=\"card\">\r\n      <div class=\"card-body grid-card-body\">\r\n        <div class=\"paginator-container\" #assuregrid>\r\n          <div className=\"test-case\" id=\"fillParent-size\" class=\"outer-div\">\r\n            <dxc-box size=\"fillParent\" margin=\"\" padding=\"\">\r\n              <div class=\"w-50 pt-1 pb-1 ml-1\">\r\n                <dxc-claims-search #searchcomp [widthcontent]=\"searchBoxWidth\" [filterList]=\"gridOptions?.columnDefs\"\r\n                  (resultSet)=\"searchCall($event)\" (searchEvent)=\"searchChange($event)\">\r\n                </dxc-claims-search>\r\n              </div>\r\n              <div class=\"w-50 pt-2 pb-2\">\r\n                <dxc-claims-paginator *ngIf=\"allowPaging && displayPanel\" [totalItems]=\"additionalParams.totalCount\"\r\n                  [itemsPerPage]=\"additionalParams.pageSize\" [currentPage]=\"page\"\r\n                  (nextFunction)=\"pagingCall($event,  pagingAction.Next)\"\r\n                  (prevFunction)=\"pagingCall($event, pagingAction.Prev)\"\r\n                  (firstFunction)=\"pagingCall($event,  pagingAction.First)\"\r\n                  (lastFunction)=\"pagingCall($event,  pagingAction.Last)\" [paginationActions]=\"paginationActions\" class=\"float-right pt-2\">\r\n                </dxc-claims-paginator>\r\n\r\n              </div>\r\n              <div [hidden]=\"!displayPanel\" role=\"refresh\" class=\"pt-3 pb-3\">\r\n                <dxc-claims-button id=\"gridrefresh\" [title]=\"globalResource.tltrefresh\" iconname=\"refresh\"\r\n                  [border]=\"false\" (onclick)=\"gridActionChange(gridAction.REFRESH)\"></dxc-claims-button>\r\n              </div>\r\n              <div [hidden]=\"!displayPanel\" role=\"setting\" class=\"pt-3 pb-3\">\r\n                <dxc-claims-button id=\"gridsetting\" [title]=\"globalResource['uxmdimenu.gridconfig']\"\r\n                  [matMenuTriggerFor]=\"gridaction\" iconname=\"settings\" [border]=\"false\"></dxc-claims-button>\r\n                <mat-menu #gridaction=\"matMenu\">\r\n                  <ng-container *ngFor=\"let action of gridActionOptions\">\r\n                    <ng-template *ngIf=\"action.triggerFor;then showBlock; else notShowBlock\">\r\n                    </ng-template>\r\n                    <ng-template #showBlock>\r\n                      <dxc-select (valueChange)=\"visibilityChange($event)\" [(value)]=\"visibilitySelected\"\r\n                        multiple=\"true\" size=\"small\" label=\"\" [options]=\"columnVisibiltyOptions\"></dxc-select>\r\n                    </ng-template>\r\n                    <ng-template #notShowBlock>\r\n                      <a href=\"javascript:void(0);\" target=\"_self\" mat-menu-item\r\n                        (click)=\"gridActionChange(action.value)\" *ngIf=\"!action.hide\" [attr.label]=\"globalResource[action.name]\r\n                      && globalResource[action.name] !== '' ?\r\n                      globalResource[action.name]: action.label\">\r\n                        <mat-icon aria-hidden=\"false\" aria-label=\"action.label\">{{action.iconName}}</mat-icon>\r\n                        <ng-container\r\n                          *ngIf=\"globalResource[action.name] && globalResource[action.name] !== ''; else noresource\">\r\n                          {{globalResource[action.name]}}\r\n                        </ng-container>\r\n                        <ng-template #noresource>\r\n                          {{action.label}}\r\n                        </ng-template>\r\n                      </a>\r\n                    </ng-template>\r\n                  </ng-container>\r\n                </mat-menu>\r\n              </div>\r\n              <div [hidden]=\"displayPanel\" class=\"btn-refresh-grid\">\r\n                <span (click)=\"openPanel()\">\r\n                  <a target=\"_self\">\r\n                    <span class=\"material-icons\">\r\n                      keyboard_backspace\r\n                    </span>\r\n                  </a>\r\n                </span>\r\n              </div>\r\n            </dxc-box>\r\n          </div>\r\n          <ag-grid-angular #agGrid style=\"max-height: calc(100vh - 370px); min-height: 200px; height: 240px;\"\r\n            id=\"myGrid\" class=\"ag-theme-balham ag-grid\" [gridOptions]=\"gridOptions\" (gridReady)=\"onGridReady($event)\"\r\n            (columnResized)=\"onColumnResized($event)\" (filterChanged)=\"onFilterChanged($event)\"\r\n            (sortChanged)=\"onSortChanged($event)\" (filterModified)=\"onFilterModified($event);\"\r\n            [frameworkComponents]=\"frameworkComponents\" [components]=\"components\"\r\n            (selectionChanged)=\"onSelectionChanged($event)\" [rowSelection]=\"rowSelection\"\r\n            [suppressRowClickSelection]=\"true\" [defaultColDef]=\"defaultColDef\"\r\n            (firstDataRendered)=\"onFirstDataRendered($event)\" [floatingFilter]=\"false\">\r\n          </ag-grid-angular>\r\n        </div>\r\n      </div>\r\n    </div>\r\n  </div>\r\n</div>\r\n\r\n<dxc-dialog *ngIf=\"gridColumnModalVisibilityOpen\" isCloseVisible=\"true\"\r\n  (onCloseClick)=\"gridColumnModalVisibilityClose()\">\r\n  <h3 matSubheader>{{resource?.columndisplaylabel}}</h3>\r\n  <mat-divider></mat-divider>\r\n  <span matTooltip=\"resource?.columndisplaysave\">\r\n    <a target=\"_self\" (click)=\"saveState()\">\r\n      <img matPrefix class=\"prefixElement image-icon\" src=\"../assets/images/save-black-36dp.svg\" />\r\n    </a>\r\n  </span>\r\n  <mat-list>\r\n    <mat-list-item *ngFor=\"let column of gridOptions.columnDefs\">\r\n      <mat-icon matListIcon>class</mat-icon>\r\n      <dxc-checkbox [(checked)]=\"!column.hide\" [label]=\"column.headerName\" labelPosition=\"after\"\r\n        (checkedChange)=\"columnSelection(column)\">\r\n      </dxc-checkbox>\r\n      <mat-label>{{column.headerName}}</mat-label>\r\n    </mat-list-item>\r\n  </mat-list>\r\n</dxc-dialog>\r\n\r\n<dxc-dialog *ngIf=\"gridColumnModalOpen\" isCloseVisible=\"true\" (onCloseClick)=\"gridColumnModalClose()\">\r\n  <h3 matSubheader>{{resource?.columneditlabel}}</h3>\r\n  <mat-divider></mat-divider>\r\n  <span matTooltip=\"resource?.columneditsave\">\r\n    <!-- <a target=\"_self\" (click)=\"saveState()\">\r\n      <img matPrefix class=\"prefixElement image-icon\" src=\"../assets/images/save-black-36dp.svg\" />\r\n    </a> -->\r\n    <dxc-claims-button iconname=\"save\" (onclick)=\"saveState()\"></dxc-claims-button>\r\n  </span>\r\n  <mat-list>\r\n    <mat-list-item *ngFor=\"let column of gridOptions.columnDefs\">\r\n      <mat-icon matListIcon>class</mat-icon>\r\n      <mat-form-field class=\"example-full-width\">\r\n        <mat-label>{{column.headerName}}</mat-label>\r\n        <input matInput placeholder=\"column.headerName\" [(ngModel)]=\"column.headerName\" (blur)=\"onHeaderChange(column)\">\r\n      </mat-form-field>\r\n    </mat-list-item>\r\n  </mat-list>\r\n</dxc-dialog>\r\n",
                changeDetection: ChangeDetectionStrategy.OnPush,
                styles: [".outer-div{background-color:#fff!important}.box-height{height:50px}.search-box{background-color:#617888!important;margin:2px}.paginator{float:right;position:absolute;right:4%}.bar-icon{display:-webkit-box;display:flex;float:right;height:50px;position:absolute;right:4%;top:3%}.bar-icon2{display:-webkit-box;display:flex;float:right;height:50px;position:absolute;right:2%;top:3%}.image-icon{display:block;margin-left:18px}dxc-paginator::ng-deep .paginator-container{display:-webkit-box;display:flex;height:50px;background-color:#d1d9e0!important}dxc-paginator::ng-deep .paginator-container button:disabled{background-color:transparent!important;opacity:.3!important}dxc-paginator::ng-deep .labels-container{display:-webkit-box;display:flex;width:100%;-webkit-box-pack:end;justify-content:flex-end;-webkit-box-align:center;align-items:center;margin:0 40px 0 20px;font-size:12px}dxc-paginator::ng-deep .mat-flat-button{padding:8px;min-width:calc(100% - 22px);border-radius:4px;width:100%;line-height:14px;font-size:8px;font-weight:500;white-space:normal;letter-spacing:1px}.search__container{padding-top:64px}.search__input{width:10%;padding:12px 24px;-webkit-transition:250ms ease-in-out;transition:transform 250ms ease-in-out;transition:250ms ease-in-out,_ 250ms ease-in-out;font-size:14px;line-height:18px;color:#575756;background-color:transparent;background-image:url(\"data:image/svg+xml;charset=utf8,%3Csvg xmlns='http://www.w3.org/2000/svg' width='24' height='24' viewBox='0 0 24 24'%3E%3Cpath d='M15.5 14h-.79l-.28-.27C15.41 12.59 16 11.11 16 9.5 16 5.91 13.09 3 9.5 3S3 5.91 3 9.5 5.91 16 9.5 16c1.61 0 3.09-.59 4.23-1.57l.27.28v.79l5 4.99L20.49 19l-4.99-5zm-6 0C7.01 14 5 11.99 5 9.5S7.01 5 9.5 5 14 7.01 14 9.5 11.99 14 9.5 14z'/%3E%3Cpath d='M0 0h24v24H0z' fill='none'/%3E%3C/svg%3E\");background-repeat:no-repeat;background-size:18px 18px;background-position:95% center;border:1px solid transparent;border-bottom:1px solid #575756;border-radius:0;-webkit-backface-visibility:hidden;backface-visibility:hidden;-webkit-transform-style:preserve-3d;transform-style:preserve-3d}.search__input:focus,.search__input:hover{width:90%;padding:12px 10px;border-radius:50px;border:1px solid #575756;border-bottom:1px solid #575756;background-position:100% center}.nameSearch{width:100%;font-size:13px;padding:7px 10px;-webkit-transition:.25s;transition:.25s;background:0 0;outline:initial!important;border-radius:15px;line-height:1;border:1px solid #8f8f8f;color:#3a3a3a;height:initial}.card{border:initial;background:#fff;border-radius:.75rem;box-shadow:0 1px 15px rgba(0,0,0,.04),0 1px 6px rgba(0,0,0,.04)}.buttonHover{background-color:rgba(60,64,67,.08);border-radius:50%;padding:8px;outline:0}.numbers{background-color:rgba(60,64,67,.08);border-radius:4px;height:36px;min-width:80px;outline:0}.grid-card-body{padding:0!important}.grid-margin{margin:0!important}.refreshicon{display:-webkit-box;display:flex;text-align:center;right:0;float:right;margin-top:10px;position:inherit}.settingicon{display:-webkit-box;display:flex;text-align:center;margin-right:15px;right:0;float:right;margin-top:10px;position:inherit}.btn-refresh-grid{display:-webkit-box;display:flex;text-align:center;margin-right:15px;margin-top:20px;position:inherit;z-index:999}"]
            }] }
];
/** @nocollapse */
GridComponent.ctorParameters = () => [
    { type: GridService },
    { type: GridHelper },
    { type: ResizeService },
    { type: ConfigurationsetupService },
    { type: ChangeDetectorRef }
];
GridComponent.propDecorators = {
    field: [{ type: ViewChild, args: ['assuregrid', { read: ElementRef, static: false },] }],
    searchComp: [{ type: ViewChild, args: ['searchcomp', { static: false },] }],
    gridId: [{ type: Input, args: ['gridid',] }],
    gridRequest: [{ type: Input, args: ['gridrequest',] }],
    respourceAPI: [{ type: Input, args: ['resource',] }],
    gridStateRequest: [{ type: Input, args: ['gridstaterequest',] }],
    allowPaging: [{ type: Input, args: ['paging',] }],
    allowServerSideFilter: [{ type: Input, args: ['serversidefilter',] }],
    allowCleintSideFilter: [{ type: Input, args: ['clientsidefilter',] }],
    allowServerSideSort: [{ type: Input, args: ['serversidesort',] }],
    allowClientSideSort: [{ type: Input, args: ['clientsidesort',] }],
    allowRowSelection: [{ type: Input, args: ['allowrowselection',] }],
    rowSelection: [{ type: Input, args: ['rowselection',] }],
    width: [{ type: Input, args: ['width',] }],
    label: [{ type: Input, args: ['label',] }],
    sharedParameter: [{ type: Input, args: ['sharedparameter',] }],
    node: [{ type: Input }],
    gridEvent: [{ type: Output, args: ['gridEvent',] }]
};
if (false) {
    /** @type {?} */
    GridComponent.prototype.field;
    /** @type {?} */
    GridComponent.prototype.searchComp;
    /** @type {?} */
    GridComponent.prototype.gridApi;
    /** @type {?} */
    GridComponent.prototype.gridColumnApi;
    /** @type {?} */
    GridComponent.prototype.page;
    /** @type {?} */
    GridComponent.prototype.frameworkComponents;
    /** @type {?} */
    GridComponent.prototype.components;
    /** @type {?} */
    GridComponent.prototype.showmenu;
    /** @type {?} */
    GridComponent.prototype.toggle;
    /** @type {?} */
    GridComponent.prototype.gridOptions;
    /**
     * @type {?}
     * @private
     */
    GridComponent.prototype.watcherSubscription;
    /** @type {?} */
    GridComponent.prototype.gridEventSubscription;
    /** @type {?} */
    GridComponent.prototype.additionalParams;
    /** @type {?} */
    GridComponent.prototype.checked;
    /** @type {?} */
    GridComponent.prototype.paginationActions;
    /** @type {?} */
    GridComponent.prototype.visibilitySelected;
    /** @type {?} */
    GridComponent.prototype.actionSelected;
    /** @type {?} */
    GridComponent.prototype.columnVisibiltyOptions;
    /** @type {?} */
    GridComponent.prototype.gridActionOptions;
    /** @type {?} */
    GridComponent.prototype.gridColumnModalOpen;
    /** @type {?} */
    GridComponent.prototype.gridColumnModalVisibilityOpen;
    /** @type {?} */
    GridComponent.prototype.gridAction;
    /** @type {?} */
    GridComponent.prototype.pdfMake;
    /** @type {?} */
    GridComponent.prototype.resource;
    /** @type {?} */
    GridComponent.prototype.searchBoxWidth;
    /** @type {?} */
    GridComponent.prototype.paginatorWidth;
    /** @type {?} */
    GridComponent.prototype.defaultColDef;
    /** @type {?} */
    GridComponent.prototype.displayPanel;
    /** @type {?} */
    GridComponent.prototype.links;
    /** @type {?} */
    GridComponent.prototype.filterQuery;
    /** @type {?} */
    GridComponent.prototype.hideGridSection;
    /** @type {?} */
    GridComponent.prototype.pagingAction;
    /** @type {?} */
    GridComponent.prototype.searchCriteria;
    /** @type {?} */
    GridComponent.prototype.globalResource;
    /**
     * @type {?}
     * @private
     */
    GridComponent.prototype.gridReqURL;
    /** @type {?} */
    GridComponent.prototype.gridId;
    /** @type {?} */
    GridComponent.prototype.gridRequest;
    /** @type {?} */
    GridComponent.prototype.respourceAPI;
    /** @type {?} */
    GridComponent.prototype.gridStateRequest;
    /** @type {?} */
    GridComponent.prototype.allowPaging;
    /** @type {?} */
    GridComponent.prototype.allowServerSideFilter;
    /** @type {?} */
    GridComponent.prototype.allowCleintSideFilter;
    /** @type {?} */
    GridComponent.prototype.allowServerSideSort;
    /** @type {?} */
    GridComponent.prototype.allowClientSideSort;
    /** @type {?} */
    GridComponent.prototype.allowRowSelection;
    /** @type {?} */
    GridComponent.prototype.rowSelection;
    /** @type {?} */
    GridComponent.prototype.width;
    /** @type {?} */
    GridComponent.prototype.label;
    /** @type {?} */
    GridComponent.prototype.sharedParameter;
    /** @type {?} */
    GridComponent.prototype.node;
    /** @type {?} */
    GridComponent.prototype.gridEvent;
    /** @type {?} */
    GridComponent.prototype.inputValue;
    /** @type {?} */
    GridComponent.prototype.searchChange;
    /** @type {?} */
    GridComponent.prototype.openPanel;
    /** @type {?} */
    GridComponent.prototype.saveState;
    /** @type {?} */
    GridComponent.prototype.restorestate;
    /** @type {?} */
    GridComponent.prototype.onHeaderChange;
    /** @type {?} */
    GridComponent.prototype.pagingCall;
    /** @type {?} */
    GridComponent.prototype.searchCall;
    /** @type {?} */
    GridComponent.prototype.visibilityChange;
    /** @type {?} */
    GridComponent.prototype.gridActionChange;
    /** @type {?} */
    GridComponent.prototype.exportXLSX;
    /** @type {?} */
    GridComponent.prototype.gridColumnModalClose;
    /** @type {?} */
    GridComponent.prototype.gridColumnModalVisibilityClose;
    /** @type {?} */
    GridComponent.prototype.pdfExport;
    /** @type {?} */
    GridComponent.prototype.downloadPDF;
    /** @type {?} */
    GridComponent.prototype.getColumnHeaders;
    /** @type {?} */
    GridComponent.prototype.getData;
    /** @type {?} */
    GridComponent.prototype.formatRowAsPdf;
    /** @type {?} */
    GridComponent.prototype.prepareAsPdf;
    /** @type {?} */
    GridComponent.prototype.calculatePdfHeaderWidths;
    /** @type {?} */
    GridComponent.prototype.exporterFieldCallback;
    /** @type {?} */
    GridComponent.prototype.formatFieldAsPdfString;
    /**
     * @type {?}
     * @private
     */
    GridComponent.prototype.gridUpdateRequestCall;
    /**
     * @type {?}
     * @private
     */
    GridComponent.prototype.gridRequestCall;
    /**
     * @type {?}
     * @private
     */
    GridComponent.prototype.nextRecord;
    /**
     * @type {?}
     * @private
     */
    GridComponent.prototype.calcStyle;
    /** @type {?} */
    GridComponent.prototype.gridEventCall;
    /**
     * @type {?}
     * @private
     */
    GridComponent.prototype.gridService;
    /**
     * @type {?}
     * @private
     */
    GridComponent.prototype.commonServiceEvent;
    /**
     * @type {?}
     * @private
     */
    GridComponent.prototype.resizeService;
    /**
     * @type {?}
     * @private
     */
    GridComponent.prototype.config;
    /**
     * @type {?}
     * @private
     */
    GridComponent.prototype.changeDetecorRef;
}
/**
 * @param {?} params
 * @return {?}
 */
function SimpleCellRenderer(params) {
    /** @type {?} */
    const eDiv = document.createElement('div');
    eDiv.innerHTML = '<span class="my-css-class"><b><a class="btn-simple">' + params.data[params.colDef.field] + '</a ></b></span>';
    /** @type {?} */
    const eButton = eDiv.querySelectorAll('.btn-simple')[0];
    eButton.addEventListener('click', (/**
     * @return {?}
     */
    () => {
        params.context.componentParent.gridEventCall(params.colDef, params.data, 'click');
    }));
    return eDiv;
}
/**
 * @param {?} originalColumnState
 * @param {?} columnState
 * @param {?} sortState
 * @return {?}
 */
function buildColumnState(originalColumnState, columnState, sortState) {
    /** @type {?} */
    let colDef = List([]);
    for (let i = 0; i < columnState.length; i++) {
        /** @type {?} */
        const column = originalColumnState.filter((/**
         * @param {?} x
         * @return {?}
         */
        x => x.field === columnState[i].colId))[0];
        if (column) {
            colDef = colDef.push({
                colId: columnState[i].colId,
                headerName: column.headerName ? column.headerName.replace(':', '') : '',
                field: columnState[i].colId,
                minWidth: column.minWidth,
                width: columnState[i].width,
                filter: column.filter,
                hide: columnState[i].hide,
                cellRenderer: column.cellRenderer,
                filterParams: column.filterParams,
                suppressFilter: column.suppressFilter,
                sortable: column.sortable,
                autoHeight: column.autoHeight,
                cellClass: column.cellClass,
                draggable: column.draggable,
                resizeable: column.resizeable,
                pinned: columnState[i].pinned
            });
        }
    }
    return colDef;
}
/**
 * @param {?} params
 * @return {?}
 */
function exportToColumn(params) {
    if (params.column.colDef.exportToCol) {
        /** @type {?} */
        let val = '';
        params.column.colDef.exportToCol.forEach((/**
         * @param {?} column
         * @return {?}
         */
        (column) => {
            val += params.node.data[column.name] ? params.node.data[column.name] : '';
        }));
        return val;
    }
    else {
        return params.value;
    }
}
/**
 * @param {?} params
 * @return {?}
 */
function isFirstColumn(params) {
    /** @type {?} */
    const displayedColumns = params.columnApi.getAllDisplayedColumns();
    /** @type {?} */
    const thisIsFirstColumn = displayedColumns[0] === params.column;
    return thisIsFirstColumn;
}
/**
 * @param {?} url
 * @param {?} parameter
 * @return {?}
 */
function removeURLParameter(url, parameter) {
    //prefer to use l.search if you have a location/link object
    /** @type {?} */
    var urlparts = url.split('?');
    if (urlparts.length >= 2) {
        /** @type {?} */
        var prefix = encodeURIComponent(parameter) + '=';
        /** @type {?} */
        var pars = urlparts[1].split(/[&;]/g);
        //reverse iteration as may be destructive
        for (var i = pars.length; i-- > 0;) {
            //idiom for string.startsWith
            if (pars[i].lastIndexOf(prefix, 0) !== -1) {
                pars.splice(i, 1);
            }
        }
        url = urlparts[0] + '?' + pars.join('&');
        return url;
    }
    else {
        return url;
    }
}
/**
 * @param {?} url
 * @param {?} parameter
 * @return {?}
 */
function getURLParameter(url, parameter) {
    /** @type {?} */
    let value = '';
    /** @type {?} */
    const urlparts = url.split('?');
    if (urlparts.length >= 2) {
        /** @type {?} */
        const prefix = encodeURIComponent(parameter) + '=';
        /** @type {?} */
        const pars = urlparts[1].split(/[&;]/g);
        for (let i = pars.length; i-- > 0;) {
            if (pars[i].lastIndexOf(prefix, 0) !== -1) {
                value = pars[i].split('=')[1];
                break;
            }
        }
        return value;
    }
}

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/paginator/paginator.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class PaginatorComponent {
    /**
     * @param {?} config
     */
    constructor(config) {
        this.config = config;
        this.firstFunction = new EventEmitter();
        this.nextFunction = new EventEmitter();
        this.prevFunction = new EventEmitter();
        this.lastFunction = new EventEmitter();
        this.buttonMargin = { left: 'xxsmall', right: 'xxsmall' };
        this.firstImgSrc = "../../assets/previousPage.svg";
        this.prevImgSrc = "../../assets/previous.svg";
        this.nextImgSrc = "../../assets/next.svg";
        this.lastImgSrc = "../../assets/nextPage.svg";
        this.showFirst = false;
        this.showLast = false;
        this.showNext = false;
        this.showPrev = false;
        this.defaultInputs = new BehaviorSubject({
            currentPage: 1,
            itemsPerPage: 5,
            totalItems: 1,
            paginationActions: 0,
        });
        this.currentPage = 1;
        this.itemsPerPage = 5;
        this.totalItems = 1;
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        this.globalResource = this.config.configservice.Resource;
        this.calculateInternalValues(this.defaultInputs.getValue());
        this.setButtonVisibility(this.paginationActions);
    }
    /**
     * @param {?} changes
     * @return {?}
     */
    ngOnChanges(changes) {
        /** @type {?} */
        const inputs = Object.keys(changes).reduce((/**
         * @param {?} result
         * @param {?} item
         * @return {?}
         */
        (result, item) => {
            result[item] = changes[item].currentValue;
            return result;
        }), {});
        this.defaultInputs.next(Object.assign({}, this.defaultInputs.getValue(), inputs));
        this.calculateInternalValues(this.defaultInputs.getValue());
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    onFirstHandler($event) {
        this.currentPage = 1;
        this.firstFunction.emit(this.currentPage);
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    onNextHandler($event) {
        this.currentPage = +this.currentPage + 1;
        this.nextFunction.emit(this.currentPage);
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    onPrevHandler($event) {
        this.currentPage = +this.currentPage - 1;
        this.prevFunction.emit(this.currentPage);
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    onLastHandler($event) {
        this.currentPage = this.totalPages;
        this.lastFunction.emit(this.currentPage);
    }
    /**
     * @private
     * @param {?} paginationActions
     * @return {?}
     */
    setButtonVisibility(paginationActions) {
        if (paginationActions) {
            paginationActions.forEach((/**
             * @param {?} item
             * @return {?}
             */
            item => {
                switch (item) {
                    case 'first':
                        this.showFirst = true;
                        break;
                    case 'next':
                        this.showNext = true;
                        break;
                    case 'prev':
                        this.showPrev = true;
                        break;
                    case 'last':
                        this.showLast = true;
                        break;
                }
                ;
            }));
        }
        else {
            this.showFirst = true;
            this.showNext = true;
            this.showPrev = true;
            this.showLast = true;
        }
    }
    /**
     * @private
     * @param {?} input
     * @return {?}
     */
    calculateInternalValues(input) {
        if (input.itemsPerPage == 0 && input.totalItems == 0) {
            this.totalPages = 1;
            this.currentPageInternal = 1;
            this.minItemsPerPage = 0;
            this.maxItemsPerPage = 0;
        }
        else {
            this.totalPages = Math.ceil(input.totalItems / input.itemsPerPage);
            this.currentPageInternal = input.currentPage === -1 ? input.totalPages : input.currentPage;
            this.minItemsPerPage = this.currentPageInternal === 1 ?
                this.currentPageInternal : (this.currentPageInternal - 1) * input.itemsPerPage + 1;
            this.maxItemsPerPage = this.minItemsPerPage - 1 + input.itemsPerPage > input.totalItems
                ? input.totalItems : this.minItemsPerPage - 1 + input.itemsPerPage;
        }
    }
}
PaginatorComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-claims-paginator',
                template: "<div class=\"paginator-container\" style=\"display: flex;\">\r\n  <div class=\"labels-container\">\r\n    <dxc-claims-button id=\"firstpage\" class=\"pagesize\" [title]=\"globalResource.tltfirstPage\"\r\n      (onclick)=\"onFirstHandler($event)\" [disabled]=\"currentPageInternal === 1\" iconname=\"first_page\">\r\n    </dxc-claims-button>\r\n    <dxc-claims-button id=\"previouspage\" class=\"pagesize\" [title]=\"globalResource.tltPreviousPage\"\r\n      (onclick)=\"onPrevHandler($event)\" [disabled]=\"currentPageInternal === 1\" iconname=\"arrow_back_ios\">\r\n    </dxc-claims-button>\r\n    <span style=\"font-size: 12px;\">\r\n      {{minItemsPerPage}} to {{maxItemsPerPage}} of {{totalItems}}\r\n    </span>\r\n    <dxc-claims-button id=\"nextpage\" class=\"pagesize\" [title]=\"globalResource.tltnextPage\"\r\n      (onclick)=\"onNextHandler($event)\" [disabled]=\"currentPageInternal === totalPages\" iconname=\"navigate_next\">\r\n    </dxc-claims-button>\r\n    <dxc-claims-button id=\"lastpage\" class=\"pagesize\" [title]=\"globalResource.tltLastPage\"\r\n      (onclick)=\"onLastHandler($event)\" [disabled]=\"currentPageInternal === totalPages\" iconname=\"last_page\">\r\n    </dxc-claims-button>\r\n  </div>\r\n</div>\r\n",
                styles: ["dxc-button::ng-deep .mat-flat-button{box-shadow:none!important;background:0 0!important;padding:0!important}.pagesize{margin-left:2px;margin-right:2px;width:22px}"]
            }] }
];
/** @nocollapse */
PaginatorComponent.ctorParameters = () => [
    { type: ConfigurationsetupService }
];
PaginatorComponent.propDecorators = {
    currentPage: [{ type: Input }],
    itemsPerPage: [{ type: Input }],
    totalItems: [{ type: Input }],
    paginationActions: [{ type: Input }],
    firstFunction: [{ type: Output }],
    nextFunction: [{ type: Output }],
    prevFunction: [{ type: Output }],
    lastFunction: [{ type: Output }]
};
if (false) {
    /** @type {?} */
    PaginatorComponent.prototype.currentPage;
    /** @type {?} */
    PaginatorComponent.prototype.itemsPerPage;
    /** @type {?} */
    PaginatorComponent.prototype.totalItems;
    /** @type {?} */
    PaginatorComponent.prototype.paginationActions;
    /** @type {?} */
    PaginatorComponent.prototype.firstFunction;
    /** @type {?} */
    PaginatorComponent.prototype.nextFunction;
    /** @type {?} */
    PaginatorComponent.prototype.prevFunction;
    /** @type {?} */
    PaginatorComponent.prototype.lastFunction;
    /** @type {?} */
    PaginatorComponent.prototype.globalResource;
    /** @type {?} */
    PaginatorComponent.prototype.buttonMargin;
    /** @type {?} */
    PaginatorComponent.prototype.firstImgSrc;
    /** @type {?} */
    PaginatorComponent.prototype.prevImgSrc;
    /** @type {?} */
    PaginatorComponent.prototype.nextImgSrc;
    /** @type {?} */
    PaginatorComponent.prototype.lastImgSrc;
    /** @type {?} */
    PaginatorComponent.prototype.totalPages;
    /** @type {?} */
    PaginatorComponent.prototype.currentPageInternal;
    /** @type {?} */
    PaginatorComponent.prototype.minItemsPerPage;
    /** @type {?} */
    PaginatorComponent.prototype.maxItemsPerPage;
    /** @type {?} */
    PaginatorComponent.prototype.showFirst;
    /** @type {?} */
    PaginatorComponent.prototype.showLast;
    /** @type {?} */
    PaginatorComponent.prototype.showNext;
    /** @type {?} */
    PaginatorComponent.prototype.showPrev;
    /** @type {?} */
    PaginatorComponent.prototype.defaultInputs;
    /**
     * @type {?}
     * @private
     */
    PaginatorComponent.prototype.config;
}

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/paginator/paginator.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class PaginatorModule {
    /**
     * @return {?}
     */
    static forRoot() {
        return {
            ngModule: PaginatorModule
        };
    }
}
PaginatorModule.decorators = [
    { type: NgModule, args: [{
                declarations: [PaginatorComponent],
                imports: [
                    CommonModule,
                    ButtonModule,
                    DxcPaginatorModule,
                    MatTooltipModule
                ],
                exports: [PaginatorComponent]
            },] }
];

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/grid/grid.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class GridModule {
    /**
     * @return {?}
     */
    static forRoot() {
        return {
            ngModule: GridModule,
            providers: [GridService, GridHelper]
        };
    }
}
GridModule.decorators = [
    { type: NgModule, args: [{
                declarations: [GridComponent, CellrenderComponent, SearchComponent, SimplecellclickComponent],
                imports: [
                    CommonModule,
                    CommonModule,
                    InfiniteScrollModule,
                    FormsModule,
                    ReactiveFormsModule,
                    HttpClientModule,
                    MatIconModule,
                    MatInputModule,
                    MatAutocompleteModule,
                    MatChipsModule,
                    MatSelectModule,
                    MatListModule,
                    MatMenuModule,
                    MatTooltipModule,
                    MatCardModule,
                    DxcCheckboxModule, DXCInputTextModule, DxcButtonModule,
                    DxcBoxModule,
                    DXCSelectModule,
                    DXCDialogModule,
                    PaginatorModule,
                    ButtonModule,
                    AgGridModule.withComponents([]),
                ],
                exports: [GridComponent],
                entryComponents: [
                    CellrenderComponent,
                    SimplecellclickComponent
                ]
            },] }
];

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/checkbox/checkbox.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class CheckboxComponent {
    constructor() {
        this.checkedChange = new EventEmitter();
        this.OnChange = new EventEmitter();
        this.onCheckedclk = (/**
         * @param {?} value
         * @return {?}
         */
        (value) => {
            this.checked = value;
            this.onChecked(this.checked);
            this.checkedChange.emit(this.checked);
            this.OnChange.emit(this.checked);
        });
        this.onTouched = (/**
         * @return {?}
         */
        () => { });
        this.onChecked = (/**
         * @param {?} value
         * @return {?}
         */
        (value) => { this.checked = value; });
    }
    /**
     * @return {?}
     */
    ngOnInit() {
    }
    /**
     * @param {?} val
     * @return {?}
     */
    writeValue(val) {
        this.checked = val;
    }
    /**
     * @param {?} fn
     * @return {?}
     */
    registerOnChange(fn) {
        this.onChecked = fn;
    }
    /**
     * @param {?} fn
     * @return {?}
     */
    registerOnTouched(fn) {
        this.onTouched = fn;
    }
    /**
     * @param {?} boolV
     * @return {?}
     */
    setDisabledState(boolV) {
        this.disabled = boolV;
    }
}
CheckboxComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-claims-checkbox',
                template: "<dxc-checkbox [arialabelledby]=\"arialabelledby\" [id]=\"id\" [checked]=\"checked\" [label]=\"label\" (onChange)=\"onCheckedclk($event)\"\r\n[labelPosition]=\"labelPosition\" [disabled]=\"disabled\"></dxc-checkbox>\r\n",
                providers: [
                    {
                        provide: NG_VALUE_ACCESSOR,
                        useExisting: forwardRef((/**
                         * @return {?}
                         */
                        () => CheckboxComponent)),
                        multi: true
                    }
                ],
                styles: [""]
            }] }
];
/** @nocollapse */
CheckboxComponent.ctorParameters = () => [];
CheckboxComponent.propDecorators = {
    id: [{ type: Input }],
    value: [{ type: Input }],
    theme: [{ type: Input }],
    checked: [{ type: Input }],
    arialabelledby: [{ type: Input }],
    disableRipple: [{ type: Input }],
    disabled: [{ type: Input }],
    required: [{ type: Input }],
    label: [{ type: Input }],
    name: [{ type: Input }],
    labelPosition: [{ type: Input }],
    margin: [{ type: Input }],
    size: [{ type: Input }],
    checkedChange: [{ type: Output }],
    OnChange: [{ type: Output }]
};
if (false) {
    /** @type {?} */
    CheckboxComponent.prototype.id;
    /** @type {?} */
    CheckboxComponent.prototype.value;
    /** @type {?} */
    CheckboxComponent.prototype.theme;
    /** @type {?} */
    CheckboxComponent.prototype.checked;
    /** @type {?} */
    CheckboxComponent.prototype.arialabelledby;
    /** @type {?} */
    CheckboxComponent.prototype.disableRipple;
    /** @type {?} */
    CheckboxComponent.prototype.disabled;
    /** @type {?} */
    CheckboxComponent.prototype.required;
    /** @type {?} */
    CheckboxComponent.prototype.label;
    /** @type {?} */
    CheckboxComponent.prototype.name;
    /** @type {?} */
    CheckboxComponent.prototype.labelPosition;
    /** @type {?} */
    CheckboxComponent.prototype.margin;
    /** @type {?} */
    CheckboxComponent.prototype.size;
    /** @type {?} */
    CheckboxComponent.prototype.checkedChange;
    /** @type {?} */
    CheckboxComponent.prototype.OnChange;
    /** @type {?} */
    CheckboxComponent.prototype.onCheckedclk;
    /** @type {?} */
    CheckboxComponent.prototype.onTouched;
    /** @type {?} */
    CheckboxComponent.prototype.onChecked;
}

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/checkbox/checkbox.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class CheckboxModule {
    /**
     * @return {?}
     */
    static forRoot() {
        return {
            ngModule: CheckboxModule
        };
    }
}
CheckboxModule.decorators = [
    { type: NgModule, args: [{
                declarations: [CheckboxComponent],
                imports: [
                    CommonModule,
                    DxcCheckboxModule
                ],
                exports: [CheckboxComponent]
            },] }
];

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/textinput/textinput.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class TextinputComponent {
    constructor() {
        this.allowVisibility = false;
        this.theme = 'light';
        this.disabled = false;
        this.required = false;
        this.multiline = false;
        this.invalid = false;
        this.toolTip = '';
        this.toolTipPosition = 'below';
        this.type = 'text';
        this.allowDecimalValue = false;
        this.onClickSuffix = new EventEmitter();
        this.onClickPrefix = new EventEmitter();
        this.onChange = new EventEmitter();
        this.onBlur = new EventEmitter();
        this.valueChange = new EventEmitter();
        this.onTouched = (/**
         * @return {?}
         */
        () => { });
        this.onChangeRegister = (/**
         * @param {?} val
         * @return {?}
         */
        (val) => { });
        this.visibleIconName = 'visibility';
        this.onChanges = (/**
         * @param {?} value
         * @return {?}
         */
        (value) => {
            this.value = value;
            this.valueChange.emit(value);
            this.onChangeRegister(value);
            this.onChange.emit(value);
        });
        this.changeVisible = (/**
         * @return {?}
         */
        () => {
            if (this.type === 'password') {
                this.type = 'text';
                this.visibleIconName = 'visibility_off';
            }
            else {
                this.type = 'password';
                this.visibleIconName = 'visibility';
            }
        });
        this.onClickPrefixs = (/**
         * @return {?}
         */
        () => {
            this.onClickPrefix.emit();
        });
        this.onClickSuffixs = (/**
         * @return {?}
         */
        () => {
            this.onClickSuffix.emit();
        });
        this.onBlurs = (/**
         * @param {?} value
         * @return {?}
         */
        (value) => {
            if (this.type === 'number' && this.allowDecimalValue && value) {
                value = parseFloat(value);
            }
            this.value = value;
            this.valueChange.emit(value);
            this.onChangeRegister(value);
            this.onBlur.emit(value);
        });
    }
    /**
     * @return {?}
     */
    ngOnInit() {
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    onClickSuffixHandler($event) {
        this.onClickSuffix.emit($event);
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    onClickPrefixHandler($event) {
        this.onClickPrefix.emit($event);
    }
    /**
     * @param {?} val
     * @return {?}
     */
    writeValue(val) {
        this.value = val;
    }
    /**
     * @param {?} fn
     * @return {?}
     */
    registerOnChange(fn) {
        this.onChangeRegister = fn;
    }
    /**
     * @param {?} fn
     * @return {?}
     */
    registerOnTouched(fn) {
        this.onTouched = fn;
    }
    /**
     * @param {?} boolv
     * @return {?}
     */
    setDisabledState(boolv) {
        this.disabled = boolv;
    }
}
TextinputComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-claims-textinput',
                template: "<dxc-input-text id=\"cl_{{id}}\" [name]=\"'cl_'+id\" [arialabelledby]=\"arialabelledby\" label=\"\"\r\n  [assistiveText]=\"assistiveText\" [suffixIconSrc]=\"suffixIconSrc\" [suffix]=\"suffix\" [prefix]=\"prefix\"\r\n  [prefixIconSrc]=\"prefixIconSrc\" [(value)]=\"value\" [size]=\"'fillParent'\" [type]=\"type\" (onChange)=\"onChanges($event)\"\r\n  (onBlur)=\"onBlurs($event)\" (onClickSuffix)=\"onClickSuffixs()\" (onClickPrefix)=\"onClickPrefixs()\" [size]=\"size\"\r\n  [required]=\"required\" [tooltip]=\"toolTip\" [tooltipposition]=\"toolTipPosition\" [disabled]=\"disabled\"\r\n  [maxLength]=\"maxLength\" [minLength]=\"minLength\" [min]=\"min\" [max]=\"max\" [allowDecimalValue]=\"allowDecimalValue\">\r\n</dxc-input-text>\r\n<dxc-claims-button *ngIf=\"allowVisibility\" [border]=\"false\" [iconname]=\"visibleIconName\"\r\n  (onclick)=\"changeVisible()\" [disabled]=\"disabled\">\r\n</dxc-claims-button>\r\n<!-- <mat-form-field [class.disabled]=\"disabled\" appearance=\"standard\">\r\n      <span\r\n        matPrefix\r\n        (click)=\"onClickPrefixHandler($event)\"\r\n        class=\"prefixElement\"\r\n        *ngIf=\"prefix && !prefixIconSrc\">\r\n        {{ prefix }}</span\r\n      >\r\n      <img\r\n        matPrefix\r\n        (click)=\"onClickPrefixHandler($event)\"\r\n        class=\"prefixElement\"\r\n        *ngIf=\"prefixIconSrc\"\r\n        src=\"{{ prefixIconSrc }}\"\r\n      />\r\n      <mat-label *ngIf=\"label\">{{ label }}</mat-label>\r\n      <input\r\n        *ngIf=\"!multiline\"\r\n        matInput\r\n        #dxcSingleInput\r\n        [value]=\"renderedValue\"\r\n        (input)=\"onChanged($event)\"\r\n        (blur)=\"onBlurHandle($event)\"\r\n        (click)=\"onClickHandle($event)\"\r\n        [required]=\"required\"\r\n        [name]=\"name\"\r\n        [type]=\"type\"\r\n        [placeholder]=\"placeholder\"\r\n        />\r\n      <textarea\r\n        *ngIf=\"multiline\"\r\n        matInput\r\n        #dxcMultiInput\r\n        [value]=\"renderedValue\"\r\n        [required]=\"required\"\r\n        [name]=\"name\"\r\n        [type]=\"'text'\"\r\n        [errorStateMatcher]=\"matcher\"\r\n        (blur)=\"onBlurHandle($event)\"\r\n        (input)=\"onChanged($event)\"\r\n        (click)=\"onClickHandle($event)\"\r\n        [placeholder]=\"placeholder\"\r\n        >\r\n      </textarea>\r\n      <span\r\n        matSuffix\r\n        (click)=\"onClickSuffixHandler($event)\"\r\n        class=\"suffixElement\"\r\n        *ngIf=\"suffix && !suffixIconSrc\"\r\n        >{{ suffix }}</span\r\n      >\r\n      <img\r\n        matSuffix\r\n        (click)=\"onClickSuffixHandler($event)\"\r\n        class=\"suffixElement\"\r\n        *ngIf=\"suffixIconSrc\"\r\n        src=\"{{ suffixIconSrc }}\"\r\n      />\r\n      <mat-hint *ngIf=\"assistiveText\">{{ assistiveText }}</mat-hint>\r\n    </mat-form-field> -->\r\n",
                providers: [
                    {
                        provide: NG_VALUE_ACCESSOR,
                        useExisting: forwardRef((/**
                         * @return {?}
                         */
                        () => TextinputComponent)),
                        multi: true
                    }
                ],
                styles: ["dxc-input-text::ng-deep .mat-form-field-appearance-standard .mat-form-field-flex{padding-top:0!important}"]
            }] }
];
/** @nocollapse */
TextinputComponent.ctorParameters = () => [];
TextinputComponent.propDecorators = {
    prefix: [{ type: Input }],
    suffix: [{ type: Input }],
    prefixIconSrc: [{ type: Input }],
    suffixIconSrc: [{ type: Input }],
    allowVisibility: [{ type: Input }],
    theme: [{ type: Input }],
    disabled: [{ type: Input }],
    required: [{ type: Input }],
    multiline: [{ type: Input }],
    invalid: [{ type: Input }],
    min: [{ type: Input }],
    maxLength: [{ type: Input }],
    minLength: [{ type: Input }],
    toolTip: [{ type: Input, args: ['tooltip',] }],
    toolTipPosition: [{ type: Input, args: ['tooltipposition',] }],
    max: [{ type: Input }],
    label: [{ type: Input }],
    assistiveText: [{ type: Input }],
    name: [{ type: Input }],
    value: [{ type: Input }],
    margin: [{ type: Input }],
    size: [{ type: Input }],
    type: [{ type: Input }],
    id: [{ type: Input }],
    arialabelledby: [{ type: Input }],
    allowDecimalValue: [{ type: Input }],
    onClickSuffix: [{ type: Output }],
    onClickPrefix: [{ type: Output }],
    onChange: [{ type: Output }],
    onBlur: [{ type: Output }],
    valueChange: [{ type: Output }]
};
if (false) {
    /** @type {?} */
    TextinputComponent.prototype.prefix;
    /** @type {?} */
    TextinputComponent.prototype.suffix;
    /** @type {?} */
    TextinputComponent.prototype.prefixIconSrc;
    /** @type {?} */
    TextinputComponent.prototype.suffixIconSrc;
    /** @type {?} */
    TextinputComponent.prototype.allowVisibility;
    /** @type {?} */
    TextinputComponent.prototype.theme;
    /** @type {?} */
    TextinputComponent.prototype.disabled;
    /** @type {?} */
    TextinputComponent.prototype.required;
    /** @type {?} */
    TextinputComponent.prototype.multiline;
    /** @type {?} */
    TextinputComponent.prototype.invalid;
    /** @type {?} */
    TextinputComponent.prototype.min;
    /** @type {?} */
    TextinputComponent.prototype.maxLength;
    /** @type {?} */
    TextinputComponent.prototype.minLength;
    /** @type {?} */
    TextinputComponent.prototype.toolTip;
    /** @type {?} */
    TextinputComponent.prototype.toolTipPosition;
    /** @type {?} */
    TextinputComponent.prototype.max;
    /** @type {?} */
    TextinputComponent.prototype.label;
    /** @type {?} */
    TextinputComponent.prototype.assistiveText;
    /** @type {?} */
    TextinputComponent.prototype.name;
    /** @type {?} */
    TextinputComponent.prototype.value;
    /** @type {?} */
    TextinputComponent.prototype.margin;
    /** @type {?} */
    TextinputComponent.prototype.size;
    /** @type {?} */
    TextinputComponent.prototype.type;
    /** @type {?} */
    TextinputComponent.prototype.id;
    /** @type {?} */
    TextinputComponent.prototype.arialabelledby;
    /** @type {?} */
    TextinputComponent.prototype.allowDecimalValue;
    /** @type {?} */
    TextinputComponent.prototype.onClickSuffix;
    /** @type {?} */
    TextinputComponent.prototype.onClickPrefix;
    /** @type {?} */
    TextinputComponent.prototype.onChange;
    /** @type {?} */
    TextinputComponent.prototype.onBlur;
    /** @type {?} */
    TextinputComponent.prototype.valueChange;
    /** @type {?} */
    TextinputComponent.prototype.onTouched;
    /** @type {?} */
    TextinputComponent.prototype.onChangeRegister;
    /** @type {?} */
    TextinputComponent.prototype.visibleIconName;
    /** @type {?} */
    TextinputComponent.prototype.onChanges;
    /** @type {?} */
    TextinputComponent.prototype.changeVisible;
    /** @type {?} */
    TextinputComponent.prototype.onClickPrefixs;
    /** @type {?} */
    TextinputComponent.prototype.onClickSuffixs;
    /** @type {?} */
    TextinputComponent.prototype.onBlurs;
}

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/textinput/textinput.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class TextinputModule {
    /**
     * @return {?}
     */
    static forRoot() {
        return {
            ngModule: TextinputModule
        };
    }
}
TextinputModule.decorators = [
    { type: NgModule, args: [{
                declarations: [TextinputComponent],
                imports: [
                    CommonModule,
                    ReactiveFormsModule,
                    MatInputModule,
                    MatTooltipModule,
                    MatCheckboxModule,
                    DXCInputTextModule,
                    ButtonModule
                ],
                exports: [TextinputComponent]
            },] }
];

/**
 * @fileoverview added by tsickle
 * Generated from: lib/scss/variables.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
/** @type {?} */
const colors = {
    black: "#000000",
    lightBlack: "#212121",
    white: "#FFFFFF",
    darkWhite: "#EEEEEE",
    yellow: "#FFED00",
    darkGrey: "#666666",
    lightGrey: "#D9D9D9",
    darkRed: "#D0011B",
    lightRed: "#FF6161",
    //Alert colors
    lightBlue: "#CEE0F5",
    lightYellow: "#FCF2BD",
    lightPink: "#F9CFCF",
    lightGreen: "#DBF1C4"
};
/** @type {?} */
const spaces = {
    xxsmall: "6px",
    xsmall: "16px",
    small: "24px",
    medium: "36px",
    large: "48px",
    xlarge: "64px",
    xxlarge: "100px"
};
/** @type {?} */
const responsiveSizes = {
    mobileSmall: "320",
    mobileMedium: "375",
    mobileLarge: "425",
    tablet: "768",
    laptop: "1024",
    desktop: "1440"
};

/**
 * @fileoverview added by tsickle
 * Generated from: lib/scss/utils.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class CssUtils {
    /**
     * @param {?} margin
     * @return {?}
     */
    getMargins(margin) {
        return margin && typeof margin !== "object"
            ? css `
          margin: ${spaces[margin]};
        `
            : margin && margin !== null
                ? css `
          margin-left: ${spaces[margin["left"]]};
          margin-top: ${spaces[margin["top"]]};
          margin-right: ${spaces[margin["right"]]};
          margin-bottom: ${spaces[margin["bottom"]]};
        `
                : css `
          margin: 0px;
        `;
    }
    /**
     * @param {?} margin
     * @return {?}
     */
    getTopMargin(margin) {
        return margin && typeof margin !== "object"
            ? css `
          margin-top: ${spaces[margin]};
        `
            : margin && margin !== null
                ? css `
          margin-top: ${spaces[margin["top"]]};
        `
                : css `
          margin: 0px;
        `;
    }
    /**
     * @param {?} padding
     * @return {?}
     */
    getPaddings(padding) {
        return padding && typeof padding !== "object"
            ? css `
          padding: ${spaces[padding]};
        `
            : padding && padding !== null
                ? css `
          padding-left: ${spaces[padding["left"]]};
          padding-top: ${spaces[padding["top"]]};
          padding-right: ${spaces[padding["right"]]};
          padding-bottom: ${spaces[padding["bottom"]]};
        `
                : css `
          padding: 0px;
        `;
    }
    /**
     * @param {?} sizes
     * @param {?} inputs
     * @return {?}
     */
    calculateWidth(sizes, inputs) {
        /** @type {?} */
        const width = sizes[inputs.size];
        /** @type {?} */
        let margins = "";
        if (inputs.size === "fillParent" && inputs.margin) {
            margins = this.getPaddingOrMargin(sizes, inputs.margin);
        }
        /** @type {?} */
        let paddings = "";
        if (inputs.padding) {
            paddings = this.getPaddingOrMargin(sizes, inputs.padding);
        }
        if (paddings || margins) {
            return css `
        width: calc(${width} ${paddings} ${margins});
      `;
        }
        else {
            return css `
        width: ${width};
      `;
        }
    }
    /**
     * @param {?} size
     * @param {?} paddingOrMargin
     * @return {?}
     */
    getPaddingOrMargin(size, paddingOrMargin) {
        /** @type {?} */
        let finalPaddingOrMargin = "";
        if (paddingOrMargin && typeof paddingOrMargin !== "object") {
            finalPaddingOrMargin =
                " - " + spaces[paddingOrMargin] + " - " + spaces[paddingOrMargin];
        }
        else if (size) {
            if (!paddingOrMargin["right"] && paddingOrMargin["left"]) {
                finalPaddingOrMargin = " - " + spaces[paddingOrMargin["left"]];
            }
            else if (!paddingOrMargin["left"] && paddingOrMargin["right"]) {
                finalPaddingOrMargin = " - " + spaces[paddingOrMargin["right"]];
            }
            else if (paddingOrMargin["left"] && paddingOrMargin["right"]) {
                finalPaddingOrMargin =
                    " - " +
                        spaces[paddingOrMargin["left"]] +
                        " - " +
                        spaces[paddingOrMargin["right"]];
            }
        }
        return finalPaddingOrMargin;
    }
    /**
     * @param {?} size
     * @param {?} padding
     * @return {?}
     */
    calculateWidthWithSize(size, padding) {
        /** @type {?} */
        let paddings = "";
        if (padding) {
            paddings =
                padding && typeof padding !== "object"
                    ? " - " + spaces[padding] + " - " + spaces[padding]
                    : padding && size
                        ? padding["right"] === undefined && padding["left"]
                            ? " - " + spaces[padding["left"]]
                            : padding["left"] === undefined && padding["right"]
                                ? " - " + spaces[padding["right"]]
                                : padding["left"] && padding["right"]
                                    ? " - " + spaces[padding["left"]] + " - " + spaces[padding["right"]]
                                    : ""
                        : "";
        }
        return css `
      width: calc(${size} ${paddings});
    `;
    }
    /**
     * @param {?} sizes
     * @param {?} margin
     * @return {?}
     */
    calculateMinWidth(sizes, margin) {
        /** @type {?} */
        const value = margin && typeof margin !== "object"
            ? css `
            min-width: calc(
              ${sizes["small"]} - ${spaces[margin]} - ${spaces[margin]}
            );
          `
            : margin
                ? margin["right"] === undefined && margin["left"]
                    ? css `
              min-width: calc(${sizes["small"]} - ${spaces[margin["left"]]});
            `
                    : margin["left"] === undefined && margin["right"]
                        ? css `
              min-width: calc(${sizes["small"]} - ${spaces[margin["right"]]});
            `
                        : margin["left"] && margin["right"]
                            ? css `
              min-width: calc(
                ${sizes["small"]} - ${spaces[margin["left"]]} -${spaces[margin["right"]]}
              );
            `
                            : css `
              min-width: ${sizes["small"]};
            `
                : css `
            min-width: ${sizes["small"]};
          `;
        return value;
    }
    /**
     * @param {?} shadowDepth
     * @return {?}
     */
    getBoxShadow(shadowDepth) {
        switch (shadowDepth) {
            case "1":
                return css `
          box-shadow: 0px 2px 1px -1px rgba(0, 0, 0, 0.2),
            0px 1px 1px 0px rgba(0, 0, 0, 0.14),
            0px 1px 3px 0px rgba(0, 0, 0, 0.12);
        `;
            case "2":
                return css `
          box-shadow: 0px 3px 3px -2px rgba(0, 0, 0, 0.2),
            0px 3px 4px 0px rgba(0, 0, 0, 0.14),
            0px 1px 8px 0px rgba(0, 0, 0, 0.12);
        `;
            default:
                return css `
          box-shadow: none;
        `;
        }
    }
}

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/password/password.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class PasswordComponent {
    /**
     * @param {?} utils
     */
    constructor(utils) {
        this.utils = utils;
        this.theme = "light";
        this.disabled = false;
        this.required = false;
        this.multiline = false;
        this.invalid = false;
        this.allowVisibility = false;
        this.onClickSuffix = new EventEmitter();
        this.onClickPrefix = new EventEmitter();
        this.onChange = new EventEmitter();
        this.onBlur = new EventEmitter();
        this.renderedValue = '';
        this.selectionStart = 0;
        this.selectionEnd = 0;
        this.clicked = false;
        this.type = 'password';
        this.visibleIconName = 'visibility';
        this.sizes = {
            small: "42px",
            medium: "240px",
            large: "480px",
            fillParent: "100%"
        };
        this.defaultInputs = new BehaviorSubject({
            prefix: null,
            suffix: null,
            prefixIconSrc: null,
            suffixIconSrc: null,
            theme: "light",
            disabled: false,
            required: false,
            multiline: false,
            invalid: false,
            label: null,
            assistiveText: null,
            placeholder: null,
            name: null,
            value: null,
            margin: null,
            size: "medium"
        });
        this.formControl = new FormControl();
        this.matcher = new InvalidStateMatcher();
        this.onTouched = (/**
         * @return {?}
         */
        () => { });
        this.onChangeRegister = (/**
         * @param {?} val
         * @return {?}
         */
        (val) => { });
        this.changeVisible = (/**
         * @return {?}
         */
        () => {
            if (this.type === 'password') {
                this.type = 'text';
                this.visibleIconName = 'visibility_off';
            }
            else {
                this.type = 'password';
                this.visibleIconName = 'visibility';
            }
        });
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        this.renderedValue = this.value || '';
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
    }
    /**
     * @return {?}
     */
    ngAfterViewChecked() {
        if (this._valueChangeTrack) {
            this._valueChangeTrack = false;
            this.multiline ? this.setCursorSelection(this.multiInput) : this.setCursorSelection(this.singleInput);
        }
    }
    /**
     * @param {?} val
     * @return {?}
     */
    writeValue(val) {
        this.value = val;
    }
    /**
     * @param {?} fn
     * @return {?}
     */
    registerOnChange(fn) {
        this.onChangeRegister = fn;
    }
    /**
     * @param {?} fn
     * @return {?}
     */
    registerOnTouched(fn) {
        this.onTouched = fn;
    }
    /**
     * @param {?} changes
     * @return {?}
     */
    ngOnChanges(changes) {
        // if (this.theme === "dark") {
        //   this.isLight = false;
        //   this.isDark = true;
        // } else {
        //   this.isLight = true;
        //   this.isDark = false;
        // }
        // this.isDisabled = this.disabled;
        this.renderedValue = this.value || '';
        this.label = this.label || '';
        this.matcher.setInvalid(this.invalid);
        /** @type {?} */
        const inputs = Object.keys(changes).reduce((/**
         * @param {?} result
         * @param {?} item
         * @return {?}
         */
        (result, item) => {
            result[item] = changes[item].currentValue;
            return result;
        }), {});
        this.defaultInputs.next(Object.assign({}, this.defaultInputs.getValue(), inputs));
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
        this._valueChangeTrack = true;
        this.onChangeRegister(this.renderedValue);
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    onChanged($event) {
        this.clicked = false;
        // this.selectionStart = $event.target.selectionStart;
        // this.selectionEnd = $event.target.selectionEnd;
        this.onChange.emit($event.target.value);
        this.renderedValue = $event.target.value;
        this.onChangeRegister(this.renderedValue);
    }
    /**
     * internal click event handler
     *
     * @param {?} $event
     * @return {?}
     */
    onClickHandle($event) {
        this.clicked = true;
    }
    /**
     * Executed when input lost the focus
     * @param {?} $event
     * @return {?}
     */
    onBlurHandle($event) {
        this.onBlur.emit(this.renderedValue);
        this.onChangeRegister(this.renderedValue);
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    onClickSuffixHandler($event) {
        this.onClickSuffix.emit($event);
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    onClickPrefixHandler($event) {
        this.onClickPrefix.emit($event);
    }
    /**
     * @private
     * @param {?} input
     * @return {?}
     */
    setCursorSelection(input) {
        if (!this.clicked && input) {
            // input.nativeElement.selectionStart = this.selectionStart;
            // input.nativeElement.selectionEnd = this.selectionEnd;
        }
    }
    /**
     * @param {?} inputs
     * @return {?}
     */
    calculateWidth(inputs) {
        if (inputs.size === "fillParent") {
            return this.utils.calculateWidth(this.sizes, inputs);
        }
        // return css`
        //   width: ${this.sizes[inputs.size]};
        // `;
    }
    /**
     * @param {?} inputs
     * @return {?}
     */
    getDynamicStyle(inputs) {
        return css `
      min-height: 34px;
      max-height: 74px;
      ${this.calculateWidth(inputs)}
      ${this.utils.getMargins(inputs.margin)}
      display: inline-flex;

      .prefixElement {
        margin-right: 12px;
      }
      .suffixElement {
        margin-left: 8px;
        margin-right: 8px;
      }

      textarea {
        min-height: 76px;
        max-height: 100px;
        ${this.utils.calculateMinWidth(this.sizes, inputs.margin)}
        max-width: 726px;
        &::-webkit-scrollbar {
          width: 3px;
        }
        &::-webkit-scrollbar-track {
          background-color: var(--lightGrey, #D9D9D9);
          border-radius: 3px;
        }
        &::-webkit-scrollbar-thumb {
          background-color: var(--darkGrey, #666666);
          border-radius: 3px;
        }
      }

      &.disabled {
        cursor: not-allowed;
      }
      .mat-form-field {
        line-height: unset;
        width: 100%;
        max-height: 74px;
        input {
          min-height: 22px;
          text-overflow: ellipsis;
        }
        img {
          width: 20px;
          height: 20px;
        }
        &.disabled {
          pointer-events: none;
        }
      }

      .mat-form-field {
        &.mat-form-field-should-float {
          .mat-form-field-infix {
            padding-bottom: 7px;
          }
          mat-label {
            font-size: 15px;
          }
        }

        .mat-form-field-label-wrapper {
          display: flex;
          .mat-form-field-label {
            flex-direction: row-reverse;
            justify-content: flex-end;
            display: flex;
          }
        }
        .mat-form-field-subscript-wrapper {
          margin-top: 6px;
        }

        .mat-form-field-infix {
          padding-top: 6px;
        }
      }

      .mat-form-field-flex {
        align-items: center;
        .mat-form-field-infix {
          border-top: unset;
        }
      }
    `;
    }
}
PasswordComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-claims-password',
                template: "\r\n<mat-form-field [class.disabled]=\"disabled\" appearance=\"standard\">\r\n  <span\r\n    matPrefix\r\n    (click)=\"onClickPrefixHandler($event)\"\r\n    class=\"prefixElement\"\r\n    *ngIf=\"prefix && !prefixIconSrc\">\r\n    {{ prefix }}</span\r\n  >\r\n  <img\r\n    matPrefix\r\n    (click)=\"onClickPrefixHandler($event)\"\r\n    class=\"prefixElement\"\r\n    *ngIf=\"prefixIconSrc\"\r\n    src=\"{{ prefixIconSrc }}\"\r\n  />\r\n  <mat-label *ngIf=\"label\">{{ label }}</mat-label>\r\n  <input\r\n    *ngIf=\"!multiline\"\r\n    matInput\r\n    #dxcSingleInput\r\n    [value]=\"renderedValue\"\r\n    (input)=\"onChanged($event)\"\r\n    (blur)=\"onBlurHandle($event)\"\r\n    (click)=\"onClickHandle($event)\"\r\n    [required]=\"required\"\r\n    [name]=\"name\"\r\n    [type]=\"type\"\r\n    [errorStateMatcher]=\"matcher\"\r\n    [placeholder]=\"placeholder\"\r\n    />\r\n  <span\r\n    matSuffix\r\n    (click)=\"onClickSuffixHandler($event)\"\r\n    class=\"suffixElement\"\r\n    *ngIf=\"suffix && !suffixIconSrc\"\r\n    >{{ suffix }}</span\r\n  >\r\n  <img\r\n    matSuffix\r\n    (click)=\"onClickSuffixHandler($event)\"\r\n    class=\"suffixElement\"\r\n    *ngIf=\"suffixIconSrc\"\r\n    src=\"{{ suffixIconSrc }}\"\r\n  />\r\n  <dxc-claims-button *ngIf=\"allowVisibility\" [iconname]=\"visibleIconName\" (onclick)=\"changeVisible()\"></dxc-claims-button>\r\n  <mat-hint *ngIf=\"assistiveText\">{{ assistiveText }}</mat-hint>\r\n</mat-form-field>\r\n",
                providers: [CssUtils, {
                        provide: NG_VALUE_ACCESSOR,
                        useExisting: forwardRef((/**
                         * @return {?}
                         */
                        () => PasswordComponent)),
                        multi: true
                    }],
                styles: [""]
            }] }
];
/** @nocollapse */
PasswordComponent.ctorParameters = () => [
    { type: CssUtils }
];
PasswordComponent.propDecorators = {
    className: [{ type: HostBinding, args: ["class",] }],
    prefix: [{ type: Input }],
    suffix: [{ type: Input }],
    prefixIconSrc: [{ type: Input }],
    suffixIconSrc: [{ type: Input }],
    theme: [{ type: Input }],
    disabled: [{ type: Input }],
    required: [{ type: Input }],
    multiline: [{ type: Input }],
    invalid: [{ type: Input }],
    label: [{ type: Input }],
    assistiveText: [{ type: Input }],
    name: [{ type: Input }],
    value: [{ type: Input }],
    placeholder: [{ type: Input }],
    allowVisibility: [{ type: Input }],
    margin: [{ type: Input }],
    size: [{ type: Input }],
    onClickSuffix: [{ type: Output }],
    onClickPrefix: [{ type: Output }],
    onChange: [{ type: Output }],
    onBlur: [{ type: Output }],
    singleInput: [{ type: ViewChild, args: ['dxcSingleInput', { static: false },] }],
    multiInput: [{ type: ViewChild, args: ['dxcMultiInput', { static: false },] }]
};
if (false) {
    /** @type {?} */
    PasswordComponent.prototype.className;
    /** @type {?} */
    PasswordComponent.prototype.prefix;
    /** @type {?} */
    PasswordComponent.prototype.suffix;
    /** @type {?} */
    PasswordComponent.prototype.prefixIconSrc;
    /** @type {?} */
    PasswordComponent.prototype.suffixIconSrc;
    /** @type {?} */
    PasswordComponent.prototype.theme;
    /** @type {?} */
    PasswordComponent.prototype.disabled;
    /** @type {?} */
    PasswordComponent.prototype.required;
    /** @type {?} */
    PasswordComponent.prototype.multiline;
    /** @type {?} */
    PasswordComponent.prototype.invalid;
    /** @type {?} */
    PasswordComponent.prototype.label;
    /** @type {?} */
    PasswordComponent.prototype.assistiveText;
    /** @type {?} */
    PasswordComponent.prototype.name;
    /** @type {?} */
    PasswordComponent.prototype.value;
    /** @type {?} */
    PasswordComponent.prototype.placeholder;
    /** @type {?} */
    PasswordComponent.prototype.allowVisibility;
    /** @type {?} */
    PasswordComponent.prototype.margin;
    /** @type {?} */
    PasswordComponent.prototype.size;
    /** @type {?} */
    PasswordComponent.prototype.onClickSuffix;
    /** @type {?} */
    PasswordComponent.prototype.onClickPrefix;
    /** @type {?} */
    PasswordComponent.prototype.onChange;
    /** @type {?} */
    PasswordComponent.prototype.onBlur;
    /** @type {?} */
    PasswordComponent.prototype.renderedValue;
    /**
     * @type {?}
     * @private
     */
    PasswordComponent.prototype._valueChangeTrack;
    /** @type {?} */
    PasswordComponent.prototype.singleInput;
    /** @type {?} */
    PasswordComponent.prototype.multiInput;
    /** @type {?} */
    PasswordComponent.prototype.selectionStart;
    /** @type {?} */
    PasswordComponent.prototype.selectionEnd;
    /** @type {?} */
    PasswordComponent.prototype.clicked;
    /** @type {?} */
    PasswordComponent.prototype.type;
    /** @type {?} */
    PasswordComponent.prototype.visibleIconName;
    /** @type {?} */
    PasswordComponent.prototype.sizes;
    /** @type {?} */
    PasswordComponent.prototype.defaultInputs;
    /** @type {?} */
    PasswordComponent.prototype.formControl;
    /** @type {?} */
    PasswordComponent.prototype.matcher;
    /** @type {?} */
    PasswordComponent.prototype.onTouched;
    /** @type {?} */
    PasswordComponent.prototype.onChangeRegister;
    /** @type {?} */
    PasswordComponent.prototype.changeVisible;
    /**
     * @type {?}
     * @private
     */
    PasswordComponent.prototype.utils;
}
/**
 * Error when invalid control is dirty, touched, or submitted.
 */
class InvalidStateMatcher {
    /**
     * @return {?}
     */
    isErrorState() {
        return this.invalid;
    }
    /**
     * @param {?} invalid
     * @return {?}
     */
    setInvalid(invalid) {
        this.invalid = invalid;
    }
}
if (false) {
    /**
     * @type {?}
     * @private
     */
    InvalidStateMatcher.prototype.invalid;
}

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/password/password.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class PasswordModule {
    /**
     * @return {?}
     */
    static forRoot() {
        return {
            ngModule: PasswordModule
        };
    }
}
PasswordModule.decorators = [
    { type: NgModule, args: [{
                declarations: [PasswordComponent],
                imports: [
                    CommonModule,
                    MatInputModule,
                    MatCheckboxModule,
                    ButtonModule
                ], exports: [PasswordComponent]
            },] }
];

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/number/number.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class NumberComponent {
    /**
     * @param {?} utils
     */
    constructor(utils) {
        this.utils = utils;
        this.theme = "light";
        this.disabled = false;
        this.required = false;
        this.multiline = false;
        this.invalid = false;
        this.allowVisibility = false;
        this.minValue = 0;
        this.maxValue = -1;
        this.decimalPlace = 0;
        this.allowDecimal = false;
        this.onClickSuffix = new EventEmitter();
        this.onClickPrefix = new EventEmitter();
        this.onChange = new EventEmitter();
        this.onBlur = new EventEmitter();
        this.renderedValue = '';
        this.selectionStart = 0;
        this.selectionEnd = 0;
        this.clicked = false;
        this.type = 'number';
        this.sizes = {
            small: "42px",
            medium: "240px",
            large: "480px",
            fillParent: "100%"
        };
        this.defaultInputs = new BehaviorSubject({
            prefix: null,
            suffix: null,
            prefixIconSrc: null,
            suffixIconSrc: null,
            theme: "light",
            disabled: false,
            required: false,
            multiline: false,
            invalid: false,
            label: null,
            assistiveText: null,
            placeholder: null,
            name: null,
            value: null,
            margin: null,
            size: "medium"
        });
        this.formControl = new FormControl();
        this.matcher = new InvalidStateMatcher$1();
        this.onTouched = (/**
         * @return {?}
         */
        () => { });
        this.onChangeRegister = (/**
         * @param {?} val
         * @return {?}
         */
        (val) => { });
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        this.renderedValue = formatNumber(this.minValue, this.maxValue, this.allowDecimal, this.decimalPlace, this.value || '');
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
    }
    /**
     * @return {?}
     */
    ngAfterViewChecked() {
        if (this._valueChangeTrack) {
            this._valueChangeTrack = false;
            this.multiline ? this.setCursorSelection(this.multiInput) : this.setCursorSelection(this.singleInput);
        }
    }
    /**
     * @param {?} val
     * @return {?}
     */
    writeValue(val) {
        this.value = formatNumber(this.minValue, this.maxValue, this.allowDecimal, this.decimalPlace, val);
        this.renderedValue = this.value;
    }
    /**
     * @param {?} fn
     * @return {?}
     */
    registerOnChange(fn) {
        this.onChangeRegister = fn;
    }
    /**
     * @param {?} fn
     * @return {?}
     */
    registerOnTouched(fn) {
        this.onTouched = fn;
    }
    /**
     * @param {?} changes
     * @return {?}
     */
    ngOnChanges(changes) {
        // if (this.theme === "dark") {
        //   this.isLight = false;
        //   this.isDark = true;
        // } else {
        //   this.isLight = true;
        //   this.isDark = false;
        // }
        // this.isDisabled = this.disabled;
        this.renderedValue = formatNumber(this.minValue, this.maxValue, this.allowDecimal, this.decimalPlace, this.value || '');
        this.label = this.label || '';
        this.matcher.setInvalid(this.invalid);
        /** @type {?} */
        const inputs = Object.keys(changes).reduce((/**
         * @param {?} result
         * @param {?} item
         * @return {?}
         */
        (result, item) => {
            result[item] = changes[item].currentValue;
            return result;
        }), {});
        this.defaultInputs.next(Object.assign({}, this.defaultInputs.getValue(), inputs));
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
        this._valueChangeTrack = true;
        this.onChangeRegister(this.renderedValue);
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    onChanged($event) {
        this.clicked = false;
        $event.target.value = formatNumber(this.minValue, this.maxValue, this.allowDecimal, this.decimalPlace, $event.target.value);
        this.onChange.emit($event.target.value);
        this.renderedValue = $event.target.value;
        this.onChangeRegister(this.renderedValue);
    }
    /**
     * internal click event handler
     *
     * @param {?} $event
     * @return {?}
     */
    onClickHandle($event) {
        this.clicked = true;
    }
    /**
     * Executed when input lost the focus
     * @param {?} $event
     * @return {?}
     */
    onBlurHandle($event) {
        this.renderedValue = formatNumber(this.minValue, this.maxValue, this.allowDecimal, this.decimalPlace, this.renderedValue);
        this.onBlur.emit(this.renderedValue);
        this.onChangeRegister(this.renderedValue);
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    onClickSuffixHandler($event) {
        this.onClickSuffix.emit($event);
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    onClickPrefixHandler($event) {
        this.onClickPrefix.emit($event);
    }
    /**
     * @private
     * @param {?} input
     * @return {?}
     */
    setCursorSelection(input) {
        if (!this.clicked && input) {
            // input.nativeElement.selectionStart = this.selectionStart;
            // input.nativeElement.selectionEnd = this.selectionEnd;
        }
    }
    /**
     * @param {?} inputs
     * @return {?}
     */
    calculateWidth(inputs) {
        if (inputs.size === "fillParent") {
            return this.utils.calculateWidth(this.sizes, inputs);
        }
        // return css`
        //   width: ${this.sizes[inputs.size]};
        // `;
    }
    /**
     * @param {?} inputs
     * @return {?}
     */
    getDynamicStyle(inputs) {
        return css `
      min-height: 34px;
      max-height: 74px;
      ${this.calculateWidth(inputs)}
      ${this.utils.getMargins(inputs.margin)}
      display: inline-flex;

      .prefixElement {
        margin-right: 12px;
      }
      .suffixElement {
        margin-left: 8px;
        margin-right: 8px;
      }

      textarea {
        min-height: 76px;
        max-height: 100px;
        ${this.utils.calculateMinWidth(this.sizes, inputs.margin)}
        max-width: 726px;
        &::-webkit-scrollbar {
          width: 3px;
        }
        &::-webkit-scrollbar-track {
          background-color: var(--lightGrey, #D9D9D9);
          border-radius: 3px;
        }
        &::-webkit-scrollbar-thumb {
          background-color: var(--darkGrey, #666666);
          border-radius: 3px;
        }
      }

      &.disabled {
        cursor: not-allowed;
      }
      .mat-form-field {
        line-height: unset;
        width: 100%;
        max-height: 74px;
        input {
          min-height: 22px;
          text-overflow: ellipsis;
        }
        img {
          width: 20px;
          height: 20px;
        }
        &.disabled {
          pointer-events: none;
        }
      }

      .mat-form-field {
        &.mat-form-field-should-float {
          .mat-form-field-infix {
            padding-bottom: 7px;
          }
          mat-label {
            font-size: 15px;
          }
        }

        .mat-form-field-label-wrapper {
          display: flex;
          .mat-form-field-label {
            flex-direction: row-reverse;
            justify-content: flex-end;
            display: flex;
          }
        }
        .mat-form-field-subscript-wrapper {
          margin-top: 6px;
        }

        .mat-form-field-infix {
          padding-top: 6px;
        }
      }

      .mat-form-field-flex {
        align-items: center;
        .mat-form-field-infix {
          border-top: unset;
        }
      }
    `;
    }
}
NumberComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-claims-number',
                template: "\r\n<mat-form-field [class.disabled]=\"disabled\" appearance=\"standard\">\r\n  <span\r\n    matPrefix\r\n    (click)=\"onClickPrefixHandler($event)\"\r\n    class=\"prefixElement\"\r\n    *ngIf=\"prefix && !prefixIconSrc\">\r\n    {{ prefix }}</span\r\n  >\r\n  <img\r\n    matPrefix\r\n    (click)=\"onClickPrefixHandler($event)\"\r\n    class=\"prefixElement\"\r\n    *ngIf=\"prefixIconSrc\"\r\n    src=\"{{ prefixIconSrc }}\"\r\n  />\r\n  <mat-label *ngIf=\"label\">{{ label }}</mat-label>\r\n  <input\r\n    *ngIf=\"!multiline\"\r\n    matInput\r\n    #dxcSingleInput\r\n    [value]=\"renderedValue\"\r\n    (input)=\"onChanged($event)\"\r\n    (blur)=\"onBlurHandle($event)\"\r\n    (click)=\"onClickHandle($event)\"\r\n    [required]=\"required\"\r\n    [name]=\"name\"\r\n    [type]=\"type\"\r\n    [errorStateMatcher]=\"matcher\"\r\n    [placeholder]=\"placeholder\"\r\n    />\r\n  <span\r\n    matSuffix\r\n    (click)=\"onClickSuffixHandler($event)\"\r\n    class=\"suffixElement\"\r\n    *ngIf=\"suffix && !suffixIconSrc\"\r\n    >{{ suffix }}</span\r\n  >\r\n  <img\r\n    matSuffix\r\n    (click)=\"onClickSuffixHandler($event)\"\r\n    class=\"suffixElement\"\r\n    *ngIf=\"suffixIconSrc\"\r\n    src=\"{{ suffixIconSrc }}\"\r\n  />\r\n  <mat-hint *ngIf=\"assistiveText\">{{ assistiveText }}</mat-hint>\r\n</mat-form-field>\r\n",
                providers: [CssUtils, {
                        provide: NG_VALUE_ACCESSOR,
                        useExisting: forwardRef((/**
                         * @return {?}
                         */
                        () => NumberComponent)),
                        multi: true
                    }],
                styles: [""]
            }] }
];
/** @nocollapse */
NumberComponent.ctorParameters = () => [
    { type: CssUtils }
];
NumberComponent.propDecorators = {
    className: [{ type: HostBinding, args: ["class",] }],
    prefix: [{ type: Input }],
    suffix: [{ type: Input }],
    prefixIconSrc: [{ type: Input }],
    suffixIconSrc: [{ type: Input }],
    theme: [{ type: Input }],
    disabled: [{ type: Input }],
    required: [{ type: Input }],
    multiline: [{ type: Input }],
    invalid: [{ type: Input }],
    label: [{ type: Input }],
    assistiveText: [{ type: Input }],
    name: [{ type: Input }],
    value: [{ type: Input }],
    placeholder: [{ type: Input }],
    allowVisibility: [{ type: Input }],
    margin: [{ type: Input }],
    size: [{ type: Input }],
    minValue: [{ type: Input }],
    maxValue: [{ type: Input }],
    decimalPlace: [{ type: Input }],
    allowDecimal: [{ type: Input }],
    onClickSuffix: [{ type: Output }],
    onClickPrefix: [{ type: Output }],
    onChange: [{ type: Output }],
    onBlur: [{ type: Output }],
    singleInput: [{ type: ViewChild, args: ['dxcSingleInput', { static: false },] }],
    multiInput: [{ type: ViewChild, args: ['dxcMultiInput', { static: false },] }]
};
if (false) {
    /** @type {?} */
    NumberComponent.prototype.className;
    /** @type {?} */
    NumberComponent.prototype.prefix;
    /** @type {?} */
    NumberComponent.prototype.suffix;
    /** @type {?} */
    NumberComponent.prototype.prefixIconSrc;
    /** @type {?} */
    NumberComponent.prototype.suffixIconSrc;
    /** @type {?} */
    NumberComponent.prototype.theme;
    /** @type {?} */
    NumberComponent.prototype.disabled;
    /** @type {?} */
    NumberComponent.prototype.required;
    /** @type {?} */
    NumberComponent.prototype.multiline;
    /** @type {?} */
    NumberComponent.prototype.invalid;
    /** @type {?} */
    NumberComponent.prototype.label;
    /** @type {?} */
    NumberComponent.prototype.assistiveText;
    /** @type {?} */
    NumberComponent.prototype.name;
    /** @type {?} */
    NumberComponent.prototype.value;
    /** @type {?} */
    NumberComponent.prototype.placeholder;
    /** @type {?} */
    NumberComponent.prototype.allowVisibility;
    /** @type {?} */
    NumberComponent.prototype.margin;
    /** @type {?} */
    NumberComponent.prototype.size;
    /** @type {?} */
    NumberComponent.prototype.minValue;
    /** @type {?} */
    NumberComponent.prototype.maxValue;
    /** @type {?} */
    NumberComponent.prototype.decimalPlace;
    /** @type {?} */
    NumberComponent.prototype.allowDecimal;
    /** @type {?} */
    NumberComponent.prototype.onClickSuffix;
    /** @type {?} */
    NumberComponent.prototype.onClickPrefix;
    /** @type {?} */
    NumberComponent.prototype.onChange;
    /** @type {?} */
    NumberComponent.prototype.onBlur;
    /** @type {?} */
    NumberComponent.prototype.renderedValue;
    /**
     * @type {?}
     * @private
     */
    NumberComponent.prototype._valueChangeTrack;
    /** @type {?} */
    NumberComponent.prototype.singleInput;
    /** @type {?} */
    NumberComponent.prototype.multiInput;
    /** @type {?} */
    NumberComponent.prototype.selectionStart;
    /** @type {?} */
    NumberComponent.prototype.selectionEnd;
    /** @type {?} */
    NumberComponent.prototype.clicked;
    /** @type {?} */
    NumberComponent.prototype.type;
    /** @type {?} */
    NumberComponent.prototype.sizes;
    /** @type {?} */
    NumberComponent.prototype.defaultInputs;
    /** @type {?} */
    NumberComponent.prototype.formControl;
    /** @type {?} */
    NumberComponent.prototype.matcher;
    /** @type {?} */
    NumberComponent.prototype.onTouched;
    /** @type {?} */
    NumberComponent.prototype.onChangeRegister;
    /**
     * @type {?}
     * @private
     */
    NumberComponent.prototype.utils;
}
/**
 * Error when invalid control is dirty, touched, or submitted.
 */
class InvalidStateMatcher$1 {
    /**
     * @return {?}
     */
    isErrorState() {
        return this.invalid;
    }
    /**
     * @param {?} invalid
     * @return {?}
     */
    setInvalid(invalid) {
        this.invalid = invalid;
    }
}
if (false) {
    /**
     * @type {?}
     * @private
     */
    InvalidStateMatcher$1.prototype.invalid;
}
/**
 * @param {?} minValue
 * @param {?} maxValue
 * @param {?} allowdecimalvalue
 * @param {?} decimalPlace
 * @param {?} value
 * @return {?}
 */
function formatNumber(minValue, maxValue, allowdecimalvalue, decimalPlace, value) {
    /** @type {?} */
    let transformedInput;
    if (value) {
        if (allowdecimalvalue) {
            /** @type {?} */
            const valString = value.toString();
            transformedInput = parseFloat(valString.replace(/[^0-9\.]/g, ''));
        }
        else {
            /** @type {?} */
            const valString = value.toString();
            transformedInput = parseFloat(valString.replace(/[^0-9]/g, ''));
        }
        if (maxValue && maxValue !== -1) {
            if (parseFloat(transformedInput) > parseFloat(maxValue)) {
                transformedInput = 0;
            }
        }
        if (transformedInput !== 0) {
            /** @type {?} */
            const transformedInputV = transformedInput.toString();
            transformedInput = parseFloat(transformedInputV.replace(/\b(?:0*(0\.\d+)|0+)/g, '$1'));
        }
        if (transformedInput === '')
            transformedInput = 0;
        return transformedInput;
    }
    else {
        return 0;
    }
}

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/number/number.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class NumberModule {
    /**
     * @return {?}
     */
    static forRoot() {
        return {
            ngModule: NumberModule
        };
    }
}
NumberModule.decorators = [
    { type: NgModule, args: [{
                declarations: [NumberComponent],
                imports: [
                    CommonModule,
                    MatInputModule,
                    MatCheckboxModule
                ],
                exports: [NumberComponent]
            },] }
];

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/radio/radio.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class RadioComponent {
    constructor() {
        this.registerOnChangeFn = (/**
         * @param {?} val
         * @return {?}
         */
        (val) => { });
        this.registerOnTouchFn = (/**
         * @return {?}
         */
        () => { });
        this.onCheckedChange = (/**
         * @param {?} value
         * @return {?}
         */
        (value) => {
            this.registerOnChangeFn(value);
            this.onChange.emit(value);
        });
        this.onChange = new EventEmitter();
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        this.renderedChecked = this.checked;
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    onValueChange($event) {
        this.onChange.emit($event.source.checked);
        if (this.checked === undefined || this.checked === null) {
            this.renderedChecked = $event.source.checked;
        }
        else {
            $event.source.checked = this.renderedChecked;
            $event.source._inputElement.nativeElement.checked = this.renderedChecked;
        }
        this.onCheckedChange(this.renderedChecked);
    }
    /**
     * @param {?} changes
     * @return {?}
     */
    ngOnChanges(changes) {
        this.renderedChecked = this.checked;
    }
    /**
     * @param {?} val
     * @return {?}
     */
    writeValue(val) {
        this.checked = val;
    }
    /**
     * @param {?} fn
     * @return {?}
     */
    registerOnChange(fn) {
        this.registerOnChangeFn = fn;
    }
    /**
     * @param {?} fn
     * @return {?}
     */
    registerOnTouched(fn) {
        this.registerOnTouchFn = fn;
    }
    /**
     * @param {?} boolV
     * @return {?}
     */
    setDisabledState(boolV) {
        this.disabled = boolV;
    }
}
RadioComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-claims-radio',
                template: "<!-- <dxc-radio [label]=\"label\" [required]=\"required\" [(checked)]=\"checked\"\r\n(checkedChange)=\"onCheckedChange($event)\" [size]=\"size\">\r\n</dxc-radio> -->\r\n<mat-radio-button\r\n[labelPosition]=\"labelPosition ? labelPosition :  'after'\" [disabled]=\"disabled\" [name]=\"name\"\r\n  [required]=\"required\" (change)=\"onValueChange($event)\" [disableRipple]=\"disableRipple\"\r\n   [checked]=\"checked\"\r\n  [value]=\"value\">\r\n  <span *ngIf=\"label\" [ngClass]=\"labelPosition === 'before' ? 'label-before' : 'label-after'\">\r\n    <span *ngIf=\"required\" class=\"mat-radio-required\">*</span>\r\n    <span>{{label}}</span>\r\n  </span>\r\n</mat-radio-button>\r\n",
                providers: [{
                        provide: NG_VALUE_ACCESSOR,
                        useExisting: forwardRef((/**
                         * @return {?}
                         */
                        () => RadioComponent)),
                        multi: true
                    }],
                styles: [""]
            }] }
];
/** @nocollapse */
RadioComponent.ctorParameters = () => [];
RadioComponent.propDecorators = {
    checked: [{ type: Input }],
    theme: [{ type: Input }],
    disableRipple: [{ type: Input }],
    disabled: [{ type: Input }],
    label: [{ type: Input }],
    name: [{ type: Input }],
    required: [{ type: Input }],
    labelPosition: [{ type: Input }],
    margin: [{ type: Input }],
    size: [{ type: Input }],
    value: [{ type: Input }],
    onChange: [{ type: Output }]
};
if (false) {
    /** @type {?} */
    RadioComponent.prototype.checked;
    /** @type {?} */
    RadioComponent.prototype.theme;
    /** @type {?} */
    RadioComponent.prototype.disableRipple;
    /** @type {?} */
    RadioComponent.prototype.disabled;
    /** @type {?} */
    RadioComponent.prototype.label;
    /** @type {?} */
    RadioComponent.prototype.name;
    /** @type {?} */
    RadioComponent.prototype.required;
    /** @type {?} */
    RadioComponent.prototype.labelPosition;
    /** @type {?} */
    RadioComponent.prototype.margin;
    /** @type {?} */
    RadioComponent.prototype.size;
    /** @type {?} */
    RadioComponent.prototype.value;
    /** @type {?} */
    RadioComponent.prototype.onChange;
    /** @type {?} */
    RadioComponent.prototype.renderedChecked;
    /** @type {?} */
    RadioComponent.prototype.registerOnChangeFn;
    /** @type {?} */
    RadioComponent.prototype.registerOnTouchFn;
    /** @type {?} */
    RadioComponent.prototype.onCheckedChange;
}

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/radio/radio.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class RadioModule {
    /**
     * @return {?}
     */
    static forRoot() {
        return {
            ngModule: RadioModule,
        };
    }
}
RadioModule.decorators = [
    { type: NgModule, args: [{
                declarations: [RadioComponent],
                imports: [
                    CommonModule,
                    MatRadioModule
                ],
                exports: [RadioComponent]
            },] }
];

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/dialog/dialog.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class DialogComponent {
    constructor() {
        this.overlay = true;
        this.closeTitle = 'Close';
        this.onCloseClick = new EventEmitter();
        this.onBackgroundClick = new EventEmitter();
    }
    /**
     * @return {?}
     */
    ngOnInit() {
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    startKeyPress($event) {
        if ($event.shiftKey && $event.keyCode == 9 && $event.srcElement == this.dialogstart.nativeElement) {
            if (this.returntoend.nativeElement.focus) {
                this.returntoend.nativeElement.tabindex = "0";
                this.returntoend.nativeElement.focus();
            }
        }
        else if ($event.keyCode == 27) {
            this.onCloseClick.emit($event);
        }
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    endFocus($event) {
        if (this.dialogstart.nativeElement.focus)
            this.dialogstart.nativeElement.focus();
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    returnFocusOut($event) {
        this.returntoend.nativeElement.tabindex = "-1";
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    onCloseHandler($event) {
        this.onCloseClick.emit($event);
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    onBackgroundClickHandler($event) {
        this.onBackgroundClick.emit($event);
    }
}
DialogComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-claims-dialog',
                template: "<dxc-dialog mat-dialog-title cdkDrag cdkDragRootElement=\".cdk-overlay-pane\" cdkDragHandle [overlay]=\"overlay\" [padding]=\"padding\" [isCloseVisible]=\"false\" (onCloseClick)=\"onCloseHandler($event)\"\r\n  (onBackgroundClick)=\"onBackgroundClickHandler($event)\">\r\n  <div #dialogstart (keydown)=\"startKeyPress($event)\" tabindex=\"0\" role=\"dialog\"\r\n    attr.aria-labelledby=\"{{arialabelledby}}\" attr.aria-describedby=\"{{ariadescribedby}}\" attr.aria-modal='true'\r\n    autofocus=\"true\">\r\n    <dxc-claims-button id=\"close\" *ngIf=\"isCloseVisible\" iconname=\"close\" role=\"link\" [border]=\"false\" [title]=\"closeTitle\" (onclick)=\"onCloseHandler($event)\" class=\"closeIcon closeStyle\">\r\n    </dxc-claims-button>\r\n    <ng-content></ng-content>\r\n    <span #returntoend tabindex=\"-1\" (onblur)=\"returnFocusOut($event)\"></span>\r\n    <span #dialogend tabindex=\"0\" (focus)=\"endFocus($event)\"></span>\r\n  </div>\r\n</dxc-dialog>\r\n",
                styles: ["::ng-deep .dialog .backOverlay{top:0;left:0;right:0;bottom:0;position:fixed;opacity:1;background-color:rgba(0,0,0,.37)!important;-webkit-transition:opacity 225ms cubic-bezier(.4,0,.2,1);transition:opacity 225ms cubic-bezier(.4,0,.2,1)}.closeStyle{z-index:999;top:9px!important;right:5px!important}::ng-deep .dialogContainer{max-height:calc(100% - 32px)!important}"]
            }] }
];
/** @nocollapse */
DialogComponent.ctorParameters = () => [];
DialogComponent.propDecorators = {
    overlay: [{ type: Input }],
    isCloseVisible: [{ type: Input }],
    padding: [{ type: Input }],
    arialabelledby: [{ type: Input }],
    ariadescribedby: [{ type: Input }],
    closeTitle: [{ type: Input }],
    onCloseClick: [{ type: Output }],
    onBackgroundClick: [{ type: Output }],
    dialogstart: [{ type: ViewChild, args: ['dialogstart', { read: ElementRef, static: false },] }],
    returntoend: [{ type: ViewChild, args: ['returntoend', { read: ElementRef, static: false },] }],
    dialogend: [{ type: ViewChild, args: ['dialogend', { read: ElementRef, static: false },] }]
};
if (false) {
    /** @type {?} */
    DialogComponent.prototype.overlay;
    /** @type {?} */
    DialogComponent.prototype.isCloseVisible;
    /** @type {?} */
    DialogComponent.prototype.padding;
    /** @type {?} */
    DialogComponent.prototype.arialabelledby;
    /** @type {?} */
    DialogComponent.prototype.ariadescribedby;
    /** @type {?} */
    DialogComponent.prototype.closeTitle;
    /** @type {?} */
    DialogComponent.prototype.onCloseClick;
    /** @type {?} */
    DialogComponent.prototype.onBackgroundClick;
    /** @type {?} */
    DialogComponent.prototype.dialogstart;
    /** @type {?} */
    DialogComponent.prototype.returntoend;
    /** @type {?} */
    DialogComponent.prototype.dialogend;
}

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/dialog/dialog.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class DialogModule {
    /**
     * @return {?}
     */
    static forRoot() {
        return {
            ngModule: DialogModule
        };
    }
}
DialogModule.decorators = [
    { type: NgModule, args: [{
                declarations: [DialogComponent],
                imports: [
                    CommonModule,
                    MatTooltipModule,
                    MatIconModule,
                    DXCDialogModule,
                    AutofocusModule,
                    ButtonModule
                ],
                exports: [DialogComponent]
            },] }
];

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/label/label.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class LabelComponent {
    /**
     * @param {?} changeDetecorRef
     * @param {?} configService
     */
    constructor(changeDetecorRef, configService) {
        this.changeDetecorRef = changeDetecorRef;
        this.configService = configService;
        this.text = '';
        this.required = false;
        this.infoToolTip = false;
        this.infoToolTipText = '';
        this.infoToolTipPos = 'right';
        this.showInfoToolTip = false;
        this.requiredFormat = RequiredFormat.STAR;
        this.requiredFormatList = RequiredFormat;
        this.infoHide = (/**
         * @return {?}
         */
        () => {
            if (this.matTooltip) {
                this.matTooltip.hide();
            }
        });
        this.infoShow = (/**
         * @return {?}
         */
        () => {
            if (this.matTooltip) {
                this.matTooltip.show();
            }
        });
        this.requiredFormat = this.configService.configservice !== undefined ? this.configService.configservice.REQUIRED : 0;
    }
    /**
     * @return {?}
     */
    ngOnInit() {
    }
    /**
     * @param {?} change
     * @return {?}
     */
    ngOnChanges(change) {
        if (change.text !== undefined
            && (change.text.currentValue !== change.text.previousValue)) {
            this.changeDetecorRef.markForCheck();
        }
    }
}
LabelComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-claims-label',
                template: "<div class=\"row ml-0 mr-0 mt-2\">\r\n  <span class=\"col-md col-sm padding-zero\">\r\n    <label id=\"cl_{{id}}\" for=\"{{text}}\" class=\"control-label text-decoration label-mx-width\" matTooltip=\"{{text}}\"\r\n      attr.aria-label=\"{{text}}\" [class.borderlineformat]=\"required && requiredFormat === requiredFormatList.BORDER\"\r\n      [class.underlineformat]=\"required && requiredFormat === requiredFormatList.UNDERLINE\">{{text}}</label>\r\n    <span class=\"col-md col-sm label-accociate padding-zero\">\r\n      <span class=\"required label-required-icon\" *ngIf=\"required && requiredFormat === requiredFormatList.STAR\">*</span>\r\n      <span class=\"label-help-container\">\r\n        <sup id=\"info_{{id}}\" class=\"icon-dxc-wrapper\" *ngIf=\"infoToolTip\" tabindex=\"0\"\r\n          [attr.aria-label]=\"infoToolTipText\" role=\"info\">\r\n          <mat-icon #tooltip1=\"matTooltip\" class=\"mat-icon material-icons infoicon label-icon\"\r\n            [matTooltip]=\"infoToolTipText\" [matTooltipPosition]=\"infoToolTipPos\">info</mat-icon>\r\n        </sup>\r\n      </span>\r\n    </span>\r\n  </span>\r\n\r\n</div>\r\n",
                changeDetection: ChangeDetectionStrategy.OnPush,
                styles: [".text-decoration{overflow:hidden;white-space:nowrap;text-overflow:ellipsis}.underlineformat{text-decoration:underline;font-weight:800}.borderlineformat{border-left:5px solid red}.required{vertical-align:top;color:red;font-size:100%;font-weight:700}.tooltip{vertical-align:top;font-size:100%;font-weight:700}.infoicon{font-size:17px!important;line-height:2.003}.label-mx-width{max-width:calc(100% - 30px)!important;float:left}.padding-zero{padding:0!important}.label-accociate{position:relative;float:left;margin:0!important;width:30px}.label-accociate .label-help-container,.label-accociate .label-required-icon{position:absolute!important}.label-accociate .label-required-icon{top:-4px!important;left:0!important}.label-accociate .label-help-container{left:10px!important;top:-1px!important}.label-accociate .label-icon{height:16px!important;width:16px!important}"]
            }] }
];
/** @nocollapse */
LabelComponent.ctorParameters = () => [
    { type: ChangeDetectorRef },
    { type: ConfigurationsetupService }
];
LabelComponent.propDecorators = {
    text: [{ type: Input }],
    id: [{ type: Input }],
    required: [{ type: Input }],
    infoToolTip: [{ type: Input, args: ['infotooltip',] }],
    infoToolTipText: [{ type: Input, args: ['infotooltiptext',] }],
    infoToolTipPos: [{ type: Input, args: ['infotooltippos',] }],
    showInfoToolTip: [{ type: Input, args: ['showinfotooltip',] }],
    matTooltip: [{ type: ViewChild, args: ['tooltip1', { static: false },] }]
};
if (false) {
    /** @type {?} */
    LabelComponent.prototype.text;
    /** @type {?} */
    LabelComponent.prototype.id;
    /** @type {?} */
    LabelComponent.prototype.required;
    /** @type {?} */
    LabelComponent.prototype.infoToolTip;
    /** @type {?} */
    LabelComponent.prototype.infoToolTipText;
    /** @type {?} */
    LabelComponent.prototype.infoToolTipPos;
    /** @type {?} */
    LabelComponent.prototype.showInfoToolTip;
    /** @type {?} */
    LabelComponent.prototype.matTooltip;
    /** @type {?} */
    LabelComponent.prototype.requiredFormat;
    /** @type {?} */
    LabelComponent.prototype.requiredFormatList;
    /** @type {?} */
    LabelComponent.prototype.infoHide;
    /** @type {?} */
    LabelComponent.prototype.infoShow;
    /**
     * @type {?}
     * @private
     */
    LabelComponent.prototype.changeDetecorRef;
    /**
     * @type {?}
     * @private
     */
    LabelComponent.prototype.configService;
}

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/label/label.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class LabelModule {
    /**
     * @return {?}
     */
    static forRoot() {
        return {
            ngModule: LabelModule
        };
    }
}
LabelModule.decorators = [
    { type: NgModule, args: [{
                declarations: [LabelComponent],
                imports: [
                    CommonModule,
                    MatTooltipModule,
                    MatIconModule
                ],
                exports: [LabelComponent]
            },] }
];

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/dropdown/dropdown.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class DropdownComponent {
    constructor() {
        this.isLight = true;
        this.isDark = false;
        this.onlyHasIcons = false;
        this.theme = "light";
        this.disableRipple = false;
        this.disabled = false;
        this.required = false;
        this.disableOptionCentering = true;
        this.iconPosition = "before";
        this.size = "fillParent";
        this.arialabelledby = '';
        this.onChange = new EventEmitter();
        this.onBlur = new EventEmitter();
        this.valueChange = new EventEmitter();
        this.onSelect = (/**
         * @param {?} val
         * @return {?}
         */
        (val) => { this.value = val; });
        this.onTouched = (/**
         * @return {?}
         */
        () => { });
        this.iconsToShow = []; //Auxiliar property used to get iconSRC for several values
        //Auxiliar property used to get iconSRC for several values
        this.labeltoShow = []; //The value is not the correct valur to display. Use label instead
        this.defaultInputs = new BehaviorSubject({
            theme: "light",
            multiple: false,
            disableRipple: true,
            disabled: false,
            required: false,
            disableOptionCentering: true,
            iconPosition: "before",
            label: "",
            size: "medium"
        });
        this.sizes = {
            small: "60px",
            medium: "240px",
            large: "480px",
            fillParent: "100%"
        };
        this.onChangeRegister = (/**
         * @param {?} val
         * @return {?}
         */
        (val) => { });
        this.onBlurs = (/**
         * @param {?} value
         * @return {?}
         */
        (value) => {
            this.value = value;
            this.valueChange.emit(value);
            this.onChangeRegister(value);
            this.onBlur.emit(value);
        });
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        if (this.multiple) {
            this.renderedValue = this.value || [];
        }
        else {
            this.renderedValue = this.value || '';
        }
    }
    /**
     * @param {?} changes
     * @return {?}
     */
    ngOnChanges(changes) {
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    valueChanged($event) {
        if (this.multiple) {
            $event = $event.value;
            this.value = $event;
            this.onChange.emit($event);
            this.onSelect($event);
        }
        else {
            this.value = $event;
            this.onChange.emit($event);
            this.onSelect($event);
        }
    }
    /**
     * @param {?} val
     * @return {?}
     */
    writeValue(val) {
        this.value = val;
        this.renderedValue = this.value;
    }
    /**
     * @param {?} fn
     * @return {?}
     */
    registerOnChange(fn) {
        this.onSelect = fn;
    }
    /**
     * @param {?} fn
     * @return {?}
     */
    registerOnTouched(fn) {
        this.onTouched = fn;
    }
    /**
     * @param {?} boolV
     * @return {?}
     */
    setDisabledState(boolV) {
        this.disabled = boolV;
    }
    /**
     * @param {?} item1
     * @param {?} item2
     * @return {?}
     */
    compareWithFn(item1, item2) {
        return item1 && item2 ? (item1.value === item2.value && item1.type === item2.type) : item1 === item2;
    }
}
DropdownComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-claims-dropdown',
                template: "<dxc-select *ngIf=\"!multiple\" role=\"combobox\" [options]=\"options\" [disabled]=\"disabled\" [value]=\"value\"\r\n  [arialabelledby]=\"arialabelledby\" [multiple]=\"multiple\" [required]=\"required\" [size]=\"size\"\r\n  (onChange)=\"valueChanged($event)\">\r\n</dxc-select>\r\n<mat-form-field appearance=\"fill\" *ngIf=\"multiple\">\r\n  <mat-select [disabled]=\"disabled\" (selectionChange)=\"valueChanged($event)\" disableOptionCentering=\"disableOptionCentering\" [aria-labelledby]=\"arialabelledby\"\r\n    [compareWith]=\"compareWithFn\" multiple [value]=\"value\">\r\n    <mat-option theme role=\"option\" *ngFor=\"let option of options; index as i\" [disabled]=\"disabled\" [value]=\"option\"\r\n      [ngClass]=\"iconPosition === 'after' ? 'icon-after' : 'icon-before'\">\r\n      <img *ngIf=\"option.iconSrc\" src=\"{{ option.iconSrc }}\" />\r\n      <span *ngIf=\"option.label\">{{ option.label }}</span>\r\n    </mat-option>\r\n  </mat-select>\r\n</mat-form-field>\r\n",
                providers: [{
                        provide: NG_VALUE_ACCESSOR,
                        useExisting: forwardRef((/**
                         * @return {?}
                         */
                        () => DropdownComponent)),
                        multi: true
                    }],
                styles: [":host.dxc-dark .menu-buttom-label-wrapper{color:var(--white,#fff);background:var(--black,#000)}:host.dxc-dark .menu-buttom-label-wrapper.menu-opened{background:var(--lightBlack,#212121)}:host.dxc-dark .menu-buttom-label{color:var(--white,#fff)}:host.dxc-dark .arrow-down{border-top:5px solid var(--white,#fff)}:host.dxc-dark .arrow-up{border-bottom:5px solid var(--white,#fff)}:host.dxc-dark button.mat-button.basic{background-color:var(--white,#fff);color:var(--black,#000);border:none}:host.dxc-dark button.mat-button.basic .menu-buttom-label{color:var(--black,#000)}:host.dxc-dark button.mat-button.basic .arrow-down{border-top:5px solid var(--black,#000)}:host.dxc-dark button.mat-button.basic .arrow-up{border-bottom:5px solid var(--black,#000)}::ng-deep .dxc-dropdown-menu.dxc-dark .mat-menu-content{background:var(--black,#000)}::ng-deep .dxc-dropdown-menu.dxc-dark .mat-menu-content .mat-menu-item:hover{color:var(--black,#000);background:var(--darkWhite,#eee)}::ng-deep .dxc-dropdown-menu.dxc-dark .mat-menu-content .mat-menu-item:active{color:var(--white,#fff);background:var(--darkGrey,#666)}::ng-deep .dxc-dropdown-menu.dxc-dark.basic{background-color:var(--white,#fff)}::ng-deep .dxc-dropdown-menu.dxc-dark.basic .mat-menu-content{background-color:var(--white,#fff)}::ng-deep .dxc-dropdown-menu.dxc-dark.basic .mat-menu-content .mat-menu-item{color:var(--black,#000)}"]
            }] }
];
/** @nocollapse */
DropdownComponent.ctorParameters = () => [];
DropdownComponent.propDecorators = {
    className: [{ type: HostBinding, args: ["class",] }],
    isLight: [{ type: HostBinding, args: ["class.dxc-light",] }],
    isDark: [{ type: HostBinding, args: ["class.dxc-dark",] }],
    onlyHasIcons: [{ type: HostBinding, args: ["class.select-icons",] }],
    theme: [{ type: Input }],
    multiple: [{ type: Input }],
    value: [{ type: Input }],
    options: [{ type: Input }],
    disableRipple: [{ type: Input }],
    disabled: [{ type: Input }],
    required: [{ type: Input }],
    disableOptionCentering: [{ type: Input }],
    name: [{ type: Input }],
    iconPosition: [{ type: Input }],
    label: [{ type: Input }],
    margin: [{ type: Input }],
    size: [{ type: Input }],
    arialabelledby: [{ type: Input }],
    onChange: [{ type: Output }],
    onBlur: [{ type: Output }],
    valueChange: [{ type: Output }],
    _dxcSelect: [{ type: ViewChild, args: ['dxcSelect', { static: false },] }]
};
if (false) {
    /** @type {?} */
    DropdownComponent.prototype.className;
    /** @type {?} */
    DropdownComponent.prototype.isLight;
    /** @type {?} */
    DropdownComponent.prototype.isDark;
    /** @type {?} */
    DropdownComponent.prototype.onlyHasIcons;
    /** @type {?} */
    DropdownComponent.prototype.theme;
    /** @type {?} */
    DropdownComponent.prototype.multiple;
    /** @type {?} */
    DropdownComponent.prototype.value;
    /** @type {?} */
    DropdownComponent.prototype.options;
    /** @type {?} */
    DropdownComponent.prototype.disableRipple;
    /** @type {?} */
    DropdownComponent.prototype.disabled;
    /** @type {?} */
    DropdownComponent.prototype.required;
    /** @type {?} */
    DropdownComponent.prototype.disableOptionCentering;
    /** @type {?} */
    DropdownComponent.prototype.name;
    /** @type {?} */
    DropdownComponent.prototype.iconPosition;
    /** @type {?} */
    DropdownComponent.prototype.label;
    /** @type {?} */
    DropdownComponent.prototype.margin;
    /** @type {?} */
    DropdownComponent.prototype.size;
    /** @type {?} */
    DropdownComponent.prototype.arialabelledby;
    /** @type {?} */
    DropdownComponent.prototype.onChange;
    /** @type {?} */
    DropdownComponent.prototype.onBlur;
    /** @type {?} */
    DropdownComponent.prototype.valueChange;
    /** @type {?} */
    DropdownComponent.prototype.renderedValue;
    /** @type {?} */
    DropdownComponent.prototype.onSelect;
    /** @type {?} */
    DropdownComponent.prototype.onTouched;
    /** @type {?} */
    DropdownComponent.prototype.iconsToShow;
    /** @type {?} */
    DropdownComponent.prototype.labeltoShow;
    /** @type {?} */
    DropdownComponent.prototype._dxcSelect;
    /** @type {?} */
    DropdownComponent.prototype.defaultInputs;
    /** @type {?} */
    DropdownComponent.prototype.sizes;
    /** @type {?} */
    DropdownComponent.prototype.onChangeRegister;
    /** @type {?} */
    DropdownComponent.prototype.onBlurs;
}

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/dropdown/dropdown.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class DropdownModule {
    /**
     * @return {?}
     */
    static forRoot() {
        return {
            ngModule: DropdownModule
        };
    }
}
DropdownModule.decorators = [
    { type: NgModule, args: [{
                declarations: [DropdownComponent],
                imports: [
                    CommonModule,
                    MatSelectModule,
                    MatFormFieldModule,
                    FormsModule,
                    DXCSelectModule
                ],
                exports: [DropdownComponent]
            },] }
];

/**
 * @fileoverview added by tsickle
 * Generated from: lib/services/org-tree.service.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class OrgTreeService {
    /**
     * @param {?} uxapicall
     */
    constructor(uxapicall) {
        this.uxapicall = uxapicall;
    }
    /**
     * @param {?} request
     * @return {?}
     */
    getTreeList(request) {
        switch (request.methodtype) {
            case EMethod.GET:
                return this.uxapicall.get(request.url, request.params);
                break;
            case EMethod.POST:
                return this.uxapicall.post(request.url, request.body, request.params);
                break;
            default:
                break;
        }
    }
    /**
     * @param {?} request
     * @return {?}
     */
    childNodeList(request) {
        switch (request.methodtype) {
            case EMethod.GET:
                return this.uxapicall.get(request.url);
                break;
            case EMethod.POST:
                return this.uxapicall.post(request.url, request.body, request.params);
                break;
            default:
                break;
        }
    }
}
OrgTreeService.decorators = [
    { type: Injectable, args: [{
                providedIn: 'root'
            },] }
];
/** @nocollapse */
OrgTreeService.ctorParameters = () => [
    { type: HttpcallService }
];
/** @nocollapse */ OrgTreeService.ngInjectableDef = ɵɵdefineInjectable({ factory: function OrgTreeService_Factory() { return new OrgTreeService(ɵɵinject(HttpcallService)); }, token: OrgTreeService, providedIn: "root" });
if (false) {
    /**
     * @type {?}
     * @private
     */
    OrgTreeService.prototype.uxapicall;
}

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/tree/tree.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class TreeComponent {
    /**
     * @param {?} helper
     */
    constructor(helper) {
        this.helper = helper;
        this.errorText = '';
        this.topNode = new Array();
        this.allowMultipleSelection = false;
        this.reload = false;
        this.allowCheckbox = false;
        this.checkboxProperty = {
            three_state: false,
            whole_node: false,
            tie_selection: false
        };
        this.treeDataChange = new EventEmitter();
        this.action = new EventEmitter();
        this.resultChange = new EventEmitter();
        this.registerOnChangeFn = (/**
         * @param {?} val
         * @return {?}
         */
        (val) => { });
        this.registerOnTouchFn = (/**
         * @return {?}
         */
        () => { });
    }
    /**
     * @return {?}
     */
    get result() {
        return this.resultValue;
    }
    /**
     * @param {?} val
     * @return {?}
     */
    set result(val) {
        this.resultValue = val;
        this.resultChange.emit(this.resultValue);
        this.registerOnChangeFn(this.resultValue);
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        this.populateTree();
    }
    /**
     * @param {?} changes
     * @return {?}
     */
    ngOnChanges(changes) {
        if (changes.reload !== undefined && (changes.reload.firstChange ||
            (changes.reload.currentValue !== changes.reload.previousValue))) {
            if (this.reload) {
                if (this.allowCheckbox == true)
                    $('#treecontainer').jstree('destroy');
                this.populateTree(null, null, { reload: true });
                this.reload = false;
            }
        }
    }
    /**
     * @private
     * @param {?=} level
     * @param {?=} type
     * @param {?=} config
     * @return {?}
     */
    populateTree(level, type, config) {
        this.helper.getTreeList(this.treeRequest).subscribe((/**
         * @param {?} response
         * @return {?}
         */
        (response) => {
            /** @type {?} */
            let topNode = this.topNode;
            topNode[0].children = response.client;
            this.errorText = response.errorText;
            this.treeData = response;
            this.treeDataChange.emit(response);
            this.treeDOM(topNode, config);
            this.action.emit(EAction.ONREADY);
        }));
    }
    /**
     * @param {?} data
     * @param {?} config
     * @return {?}
     */
    treeDOM(data, config) {
        if (config && config.reload) {
            if (!$('#treecontainer').jstree(true)) {
                this.CreateTreeDOM(data);
            }
            else {
                /** @type {?} */
                let self = this;
                $('#treecontainer').jstree(true).settings.core.data = (/**
                 * @param {?} obj
                 * @param {?} cb
                 * @return {?}
                 */
                function (obj, cb) {
                    if (obj.id === '#') {
                        cb.call(this, data);
                        $('#treecontainer').jstree(true)._data.core.state.core.open = [];
                    }
                    else {
                        // this.rghChildNode.parentFuncId = obj.original.id;
                        /** @type {?} */
                        let requestI = {
                            url: obj.original._links.children.href,
                            methodtype: EMethod.GET
                        };
                        self.helper.childNodeList(requestI).subscribe((/**
                         * @param {?} childNode
                         * @return {?}
                         */
                        (childNode) => {
                            cb.call(this, childNode);
                        }));
                    }
                });
                $('#treecontainer').jstree().refresh();
            }
        }
        else {
            this.CreateTreeDOM(data);
        }
    }
    /**
     * @param {?} data
     * @return {?}
     */
    CreateTreeDOM(data) {
        /** @type {?} */
        var self = this;
        $('#treecontainer').jstree({
            core: {
                multiple: this.allowMultipleSelection,
                data: (/**
                 * @param {?} obj
                 * @param {?} cb
                 * @return {?}
                 */
                function (obj, cb) {
                    if (obj.id === '#') {
                        cb.call(this, data);
                    }
                    else {
                        /** @type {?} */
                        let requestI = {
                            url: obj.original._links.children.href,
                            methodtype: EMethod.GET
                        };
                        self.helper.childNodeList(requestI).subscribe((/**
                         * @param {?} childNode
                         * @return {?}
                         */
                        (childNode) => {
                            cb.call(this, childNode);
                        }));
                    }
                })
            },
            themes: {
                theme: 'classic',
                dots: true,
                icons: true
            },
            checkbox: this.getCheckboxProperties(),
            plugins: this.getPlugins(),
            contextmenu: {
                select_node: false,
                items: this.reportMenu
            }
        });
        $('#treecontainer').on('changed.jstree', (/**
         * @param {?} e
         * @param {?} node
         * @return {?}
         */
        (e, node) => {
            if (this.allowCheckbox != true) {
                if (node.action === 'select_node') {
                    this.result = (/** @type {?} */ (node.node.original));
                    this.action.emit(EAction.SELECT);
                }
            }
        }));
        $('#treecontainer').on('click', '.jstree-disabled', (/**
         * @param {?} e
         * @param {?} data
         * @return {?}
         */
        (e, data) => {
            if (this.allowCheckbox != true) {
                /** @type {?} */
                let nodeModel = new Object();
                /** @type {?} */
                const nodeId = e.currentTarget.id.split('_')[0];
                if (nodeId) {
                    /** @type {?} */
                    const jstreeDomModel = $('#treecontainer').jstree(true)._model.data;
                    if (jstreeDomModel) {
                        nodeModel = jstreeDomModel[nodeId].original;
                    }
                }
                if (nodeModel['id']) {
                    this.result = (/** @type {?} */ (nodeModel));
                    this.action.emit(EAction.SELECT);
                }
            }
        }));
        $('#treecontainer').on('open_node.jstree', (/**
         * @param {?} e
         * @param {?} data
         * @return {?}
         */
        function (e, data) {
            console.log('event', e);
            console.log('event data', data);
            // orghierarchyService.getTreeDetails().then(function (response) {
            //        data.instance.create_node(data.node, [{ "id": 2, "text": "Child node 1", "children": true },{ "id": 3, "text": "Child node 2" }])
            //     // cb.call(this,
            //     //     ['Root 22', 'Root 2']);
            // })
        }));
        $('#treecontainer').on("check_node.jstree uncheck_node.jstree", (/**
         * @param {?} e
         * @param {?} data
         * @return {?}
         */
        (e, data) => {
            if (this.allowMultipleSelection == true) {
                this.result = [];
                /** @type {?} */
                let selectedNodes = $('#treecontainer').jstree(true).get_checked();
                selectedNodes.forEach((/**
                 * @param {?} element
                 * @return {?}
                 */
                element => {
                    ((/** @type {?} */ (this.result))).push((/** @type {?} */ ($('#treecontainer').jstree(true)._model.data[element].original)));
                }));
            }
            else {
                if (data.node.state.checked)
                    this.result = (/** @type {?} */ (data.node.original));
                else
                    this.result = (/** @type {?} */ ({}));
                this.action.emit(EAction.CHECKED);
            }
        }));
    }
    /**
     * @return {?}
     */
    getPlugins() {
        /** @type {?} */
        let plugins = ['contextmenu', 'themes', 'json_data'];
        if (this.allowCheckbox == true) {
            plugins.push("checkbox");
        }
        return plugins;
    }
    /**
     * @return {?}
     */
    getCheckboxProperties() {
        /** @type {?} */
        let properties = {};
        if (this.allowCheckbox == true && this.checkboxProperty != null && Object.keys(this.checkboxProperty).length > 0) {
            Object.assign(properties, this.checkboxProperty);
        }
        return properties;
    }
    /**
     * @param {?} val
     * @return {?}
     */
    writeValue(val) {
        this.resultValue = val;
    }
    /**
     * @param {?} fn
     * @return {?}
     */
    registerOnChange(fn) {
        this.registerOnChangeFn = fn;
    }
    /**
     * @param {?} fn
     * @return {?}
     */
    registerOnTouched(fn) {
        this.registerOnTouchFn = fn;
    }
    /**
     * @param {?} node
     * @return {?}
     */
    reportMenu(node) {
        // build your menu depending on node id
        return {
            createItem: {
                label: 'Expand',
                // "action": function (obj) { alert(obj.text()) },
                _class: 'class',
                submenu: {
                    company: {
                        label: 'Comapny',
                        action: (/**
                         * @param {?} node
                         * @return {?}
                         */
                        (node) => { this.expandTreeNode(node); }),
                        _class: 'class',
                        level: { value: 'CO', text: 'Company', id: 1006, level: 2 },
                        _disabled: (/**
                         * @param {?} node
                         * @return {?}
                         */
                        (node) => {
                            return this.disableNodeLevel(node);
                        })
                    },
                    operation: {
                        label: 'Operation',
                        action: (/**
                         * @param {?} node
                         * @return {?}
                         */
                        (node) => { this.expandTreeNode(node); }),
                        _class: 'class',
                        level: { value: 'O', text: 'Operation', id: 1007, level: 3 },
                        _disabled: (/**
                         * @param {?} node
                         * @return {?}
                         */
                        (node) => {
                            return this.disableNodeLevel(node);
                        })
                    },
                    region: {
                        label: 'Region',
                        action: (/**
                         * @param {?} node
                         * @return {?}
                         */
                        (node) => { this.expandTreeNode(node); }),
                        _class: 'class',
                        level: { value: 'R', text: 'Region', id: 1008, level: 4 },
                        _disabled: (/**
                         * @param {?} node
                         * @return {?}
                         */
                        (node) => {
                            return this.disableNodeLevel(node);
                        })
                    },
                    division: {
                        label: 'Division',
                        action: (/**
                         * @param {?} node
                         * @return {?}
                         */
                        (node) => { this.expandTreeNode(node); }),
                        _class: 'class',
                        level: { value: 'D', text: 'Division', id: 1009, level: 5 },
                        _disabled: (/**
                         * @param {?} node
                         * @return {?}
                         */
                        (node) => {
                            return this.disableNodeLevel(node);
                        })
                    },
                    location: {
                        label: 'Location',
                        action: (/**
                         * @param {?} node
                         * @return {?}
                         */
                        (node) => { this.expandTreeNode(node); }),
                        _class: 'class',
                        level: { value: 'L', text: 'Location', id: 1010, level: 6 },
                        _disabled: (/**
                         * @param {?} node
                         * @return {?}
                         */
                        (node) => {
                            return this.disableNodeLevel(node);
                        })
                    },
                    facility: {
                        label: 'Facility',
                        action: (/**
                         * @param {?} node
                         * @return {?}
                         */
                        (node) => { this.expandTreeNode(node); }),
                        _class: 'class',
                        level: { value: 'F', text: 'Facility', id: 1011, level: 7 },
                        _disabled: (/**
                         * @param {?} node
                         * @return {?}
                         */
                        (node) => {
                            return this.disableNodeLevel(node);
                        })
                    },
                    department: {
                        label: 'Department',
                        action: (/**
                         * @param {?} node
                         * @return {?}
                         */
                        (node) => { this.expandTreeNode(node); }),
                        _class: 'class',
                        level: { value: 'DT', text: 'Department', id: 1012, level: 8 },
                        _disabled: (/**
                         * @param {?} node
                         * @return {?}
                         */
                        (node) => {
                            return this.disableNodeLevel(node);
                        })
                    }
                }
            }
        };
    }
    /**
     * @param {?} node
     * @return {?}
     */
    expandTreeNode(node) {
        /** @type {?} */
        let inst = $.jstree.reference(node.reference);
        /** @type {?} */
        let item = inst.get_node(node.reference);
        /** @type {?} */
        let level = node.item.level;
    }
    /**
     * @param {?} node
     * @return {?}
     */
    disableNodeLevel(node) {
        /** @type {?} */
        var inst = $.jstree.reference(node.reference);
        /** @type {?} */
        var item = inst.get_node(node.reference);
        /** @type {?} */
        var level = node.item.level;
    }
}
TreeComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-claims-org-tree',
                template: "<div id=\"treecontainer\" style=\"max-height: calc(100vh - 320px); min-height: 315px; overflow-y: auto;\"></div>",
                providers: [{
                        provide: NG_VALUE_ACCESSOR,
                        useExisting: forwardRef((/**
                         * @return {?}
                         */
                        () => TreeComponent)),
                        multi: true
                    }],
                styles: [".jstree-node{display:block;margin:0;padding:0;list-style-type:none;list-style-image:none;white-space:nowrap}.jstree-children,.jstree-container-ul{display:block;margin:0;padding:0;list-style-type:none;list-style-image:none}.jstree-anchor{display:inline-block;color:#000;white-space:nowrap;padding:0 4px 0 1px;margin:0;vertical-align:top;text-decoration:none;color:inherit}.jstree-anchor:focus{outline:0}.jstree-anchor:active,.jstree-anchor:hover,.jstree-anchor:link,.jstree-anchor:visited{text-decoration:none;color:inherit}.jstree-anchor>.jstree-themeicon{margin-right:2px}.jstree-anchor>.jstree-themeicon-hidden{display:none}.jstree-icon,.jstree-icon:empty{display:inline-block;text-decoration:none;margin:0;padding:0;vertical-align:top;text-align:center}.jstree-ocl{cursor:pointer}.jstree-leaf>.jstree-ocl{cursor:default}.jstree .jstree-open>.jstree-children{display:block}.jstree .jstree-closed>.jstree-children,.jstree .jstree-leaf>.jstree-children,.jstree-hidden,.jstree-no-icons .jstree-themeicon,.jstree-node.jstree-hidden{display:none}.jstree-rtl .jstree-anchor{padding:0 1px 0 4px}.jstree-rtl .jstree-anchor>.jstree-themeicon{margin-left:2px;margin-right:0}.jstree-rtl .jstree-node{margin-left:0}.jstree-rtl .jstree-container-ul>.jstree-node{margin-right:0}.jstree-wholerow-ul{position:relative;display:inline-block;min-width:100%}.jstree-wholerow-ul .jstree-leaf>.jstree-ocl{cursor:pointer}.jstree-wholerow-ul .jstree-anchor,.jstree-wholerow-ul .jstree-icon{position:relative}.jstree-wholerow-ul .jstree-wholerow{width:100%;cursor:pointer;position:absolute;left:0;-webkit-user-select:none;-moz-user-select:none;-ms-user-select:none;user-select:none}.jstree-contextmenu .jstree-anchor{-webkit-user-select:none;-webkit-touch-callout:none}.vakata-context{display:none;margin:0;padding:2px;position:absolute;background:#f5f5f5;border:1px solid #979797;box-shadow:2px 2px 2px #999}.vakata-context ul{margin:-2.7em 0 0 -4px;padding:2px;position:absolute;background:#f5f5f5;border:1px solid #979797;box-shadow:2px 2px 2px #999;list-style:none;left:100%}.vakata-context .vakata-context-right ul{left:auto;right:100%;margin-left:auto;margin-right:-4px}.vakata-context li{list-style:none}.vakata-context li>a{display:block;padding:0 2em;text-decoration:none;width:auto;color:#000;white-space:nowrap;line-height:2.4em;text-shadow:1px 1px 0 #fff;border-radius:1px}.vakata-context li>a:hover{position:relative;background-color:#e8eff7;box-shadow:0 0 2px #0a6aa1}.vakata-context li>a:focus{outline:0}.vakata-context li>a>i{text-decoration:none;display:inline-block;width:2.4em;height:2.4em;background:0 0;margin:0 0 0 -2em;vertical-align:top;text-align:center;line-height:2.4em}.vakata-context li>a>i:empty{width:2.4em;line-height:2.4em}.vakata-context li>a .vakata-contextmenu-sep{display:inline-block;width:1px;height:2.4em;background:#fff;margin:0 .5em 0 0;border-left:1px solid #e2e3e3}.vakata-context li>a.vakata-context-parent{background-image:url(data:image/gif;base64,R0lGODlhCwAHAIAAACgoKP///yH5BAEAAAEALAAAAAALAAcAAAIORI4JlrqN1oMSnmmZDQUAOw==);background-position:right center;background-repeat:no-repeat}.vakata-context .vakata-context-hover>a{position:relative;background-color:#e8eff7;box-shadow:0 0 2px #0a6aa1}.vakata-context .vakata-context-separator>a,.vakata-context .vakata-context-separator>a:hover{background:#fff;border:0;border-top:1px solid #e2e3e3;height:1px;min-height:1px;max-height:1px;padding:0;margin:0 0 0 2.4em;border-left:1px solid #e0e0e0;text-shadow:0 0 0 transparent;box-shadow:0 0 0 transparent;border-radius:0}.vakata-context .vakata-contextmenu-disabled a,.vakata-context .vakata-contextmenu-disabled a:hover{color:silver;background-color:transparent;border:0;box-shadow:0 0 0}.vakata-context .vakata-contextmenu-disabled>a>i{-webkit-filter:grayscale(100%);filter:grayscale(100%)}.vakata-context .vakata-contextmenu-shortcut{font-size:.8em;color:silver;opacity:.5;display:none}.vakata-context-rtl ul{left:auto;right:100%;margin-left:auto;margin-right:-4px}.vakata-context-rtl li>a.vakata-context-parent{background-image:url(data:image/gif;base64,R0lGODlhCwAHAIAAACgoKP///yH5BAEAAAEALAAAAAALAAcAAAINjI+AC7rWHIsPtmoxLAA7);background-position:left center;background-repeat:no-repeat}.vakata-context-rtl li>a>i{margin:0 -2em 0 0}.vakata-context-rtl li>a .vakata-contextmenu-sep{margin:0 0 0 .5em;border-left-color:#fff;background:#e2e3e3}.vakata-context-rtl .vakata-context-separator>a{margin:0 2.4em 0 0;border-left:0;border-right:1px solid #e2e3e3}.vakata-context-rtl .vakata-context-left ul{right:auto;left:100%;margin-left:-4px;margin-right:auto}#jstree-marker{position:absolute;top:0;left:0;margin:-5px 0 0;padding:0;border-right:0;border-top:5px solid transparent;border-bottom:5px solid transparent;border-left:5px solid;width:0;height:0;font-size:0;line-height:0}#jstree-dnd{line-height:16px;margin:0;padding:4px}#jstree-dnd .jstree-icon{display:inline-block;text-decoration:none;margin:0 2px 0 0;padding:0;width:16px;height:16px}#jstree-dnd .jstree-copy{display:inline-block;text-decoration:none;margin:0 2px;padding:0;width:16px;height:16px}#jstree-dnd .jstree-ok{background:green}#jstree-dnd .jstree-er{background:red}.jstree-default .jstree-node{background-color:transparent;min-height:24px;line-height:24px;margin-left:24px;min-width:24px;background-image:url(32px.png);background-position:-292px -4px;background-repeat:repeat-y}.jstree-default .jstree-icon{background-repeat:no-repeat;background-color:transparent;width:24px;height:24px;line-height:24px;background-image:url(32px.png)}.jstree-default .jstree-icon:empty{width:24px;height:24px;line-height:24px}.jstree-default .jstree-anchor{-webkit-transition:background-color .15s,box-shadow .15s;transition:background-color .15s,box-shadow .15s;line-height:24px;height:24px}.jstree-default .jstree-anchor>.jstree-undetermined{background-position:-196px -4px}.jstree-default .jstree-anchor>.jstree-undetermined:hover{background-position:-196px -36px}.jstree-default .jstree-animated{-webkit-transition:background-color .15s,box-shadow .15s;transition:background-color .15s,box-shadow .15s}.jstree-default .jstree-wholerow{-webkit-transition:background-color .15s,box-shadow .15s;transition:background-color .15s,box-shadow .15s;box-sizing:border-box;height:24px}.jstree-default .jstree-context,.jstree-default .jstree-hovered{box-shadow:inset 0 0 1px #ccc}.jstree-default .jstree-clicked{background:#beebff;border-radius:2px;box-shadow:inset 0 0 1px #999}.jstree-default .jstree-no-icons .jstree-anchor>.jstree-themeicon{display:none}.jstree-default .jstree-disabled{background:0 0;color:#666}.jstree-default .jstree-disabled>.jstree-icon{opacity:.8;filter:url(\"data:image/svg+xml;utf8,<svg xmlns='http://www.w3.org/2000/svg'><filter id='jstree-grayscale'><feColorMatrix type='matrix' values='0.3333 0.3333 0.3333 0 0 0.3333 0.3333 0.3333 0 0 0.3333 0.3333 0.3333 0 0 0 0 0 1 0'/></filter></svg>#jstree-grayscale\");filter:gray;-webkit-filter:grayscale(100%)}.jstree-default .jstree-disabled.jstree-hovered{background:0 0;box-shadow:none}.jstree-default .jstree-disabled.jstree-clicked{background:#efefef}.jstree-default .jstree-search{font-style:italic;color:#8b0000;font-weight:700}.jstree-default .jstree-no-checkboxes .jstree-checkbox{display:none!important}.jstree-default>.jstree-striped{min-width:100%;display:inline-block;background:url(data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAAAEAAAAkCAMAAAB/qqA+AAAABlBMVEUAAAAAAAClZ7nPAAAAAnRSTlMNAMM9s3UAAAAXSURBVHjajcEBAQAAAIKg/H/aCQZ70AUBjAATb6YPDgAAAABJRU5ErkJggg==) left top/auto 48px}.jstree-default>.jstree-wholerow-ul .jstree-clicked,.jstree-default>.jstree-wholerow-ul .jstree-hovered{background:0 0;box-shadow:none;border-radius:0}.jstree-default .jstree-wholerow-hovered{background:#e7f4f9}.jstree-default .jstree-wholerow-clicked{background:#beebff;background:-webkit-gradient(linear,left top,left bottom,from(#beebff),to(#a8e4ff));background:linear-gradient(to bottom,#beebff 0,#a8e4ff 100%)}.jstree-default .jstree-last{background:0 0}.jstree-default .jstree-open>.jstree-ocl{background-position:-132px -4px}.jstree-default .jstree-closed>.jstree-ocl{background-position:-100px -4px}.jstree-default .jstree-leaf>.jstree-ocl{background-position:-68px -4px}.jstree-default .jstree-themeicon{background-position:-260px -4px}.jstree-default>.jstree-no-dots .jstree-leaf>.jstree-ocl,.jstree-default>.jstree-no-dots .jstree-node{background:0 0}.jstree-default>.jstree-no-dots .jstree-open>.jstree-ocl{background-position:-36px -4px}.jstree-default>.jstree-no-dots .jstree-closed>.jstree-ocl{background-position:-4px -4px}.jstree-default .jstree-checkbox{background-position:-164px -4px}.jstree-default .jstree-checkbox:hover{background-position:-164px -36px}.jstree-default .jstree-checked>.jstree-checkbox{background-position:-228px -4px}.jstree-default .jstree-checked>.jstree-checkbox:hover{background-position:-228px -36px}.jstree-default .jstree-checkbox-disabled{opacity:.8;filter:url(\"data:image/svg+xml;utf8,<svg xmlns='http://www.w3.org/2000/svg'><filter id='jstree-grayscale'><feColorMatrix type='matrix' values='0.3333 0.3333 0.3333 0 0 0.3333 0.3333 0.3333 0 0 0.3333 0.3333 0.3333 0 0 0 0 0 1 0'/></filter></svg>#jstree-grayscale\");filter:gray;-webkit-filter:grayscale(100%)}.jstree-default .jstree-themeicon-custom{background-color:transparent;background-image:none;background-position:0 0}.jstree-default>.jstree-container-ul .jstree-loading>.jstree-ocl{background:url(throbber.gif) center center no-repeat}.jstree-default>.jstree-container-ul>.jstree-node{margin-left:0;margin-right:0}.jstree-default .jstree-file{background:url(32px.png) -100px -68px no-repeat}.jstree-default .jstree-folder{background:url(32px.png) -260px -4px no-repeat}.jstree-default .jstree-ellipsis{overflow:hidden}.jstree-default .jstree-ellipsis .jstree-anchor{width:calc(100% - 29px);text-overflow:ellipsis;overflow:hidden}.jstree-default.jstree-checkbox-no-clicked .jstree-clicked{background:0 0;box-shadow:none}.jstree-default.jstree-checkbox-no-clicked .jstree-clicked.jstree-hovered{background:#e7f4f9}.jstree-default.jstree-checkbox-no-clicked>.jstree-wholerow-ul .jstree-wholerow-clicked{background:0 0}.jstree-default.jstree-checkbox-no-clicked>.jstree-wholerow-ul .jstree-wholerow-clicked.jstree-wholerow-hovered{background:#e7f4f9}.jstree-default.jstree-rtl .jstree-node{margin-right:24px;background-position:100% 1px;background-repeat:repeat-y;background-image:url(data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAABgAAAACAQMAAAB49I5GAAAABlBMVEUAAAAdHRvEkCwcAAAAAXRSTlMAQObYZgAAAAxJREFUCNdjAAMOBgAAGAAJMwQHdQAAAABJRU5ErkJggg==)}.jstree-default.jstree-rtl .jstree-last{background:0 0}.jstree-default.jstree-rtl .jstree-open>.jstree-ocl{background-position:-132px -36px}.jstree-default.jstree-rtl .jstree-closed>.jstree-ocl{background-position:-100px -36px}.jstree-default.jstree-rtl .jstree-leaf>.jstree-ocl{background-position:-68px -36px}.jstree-default.jstree-rtl>.jstree-no-dots .jstree-leaf>.jstree-ocl,.jstree-default.jstree-rtl>.jstree-no-dots .jstree-node{background:0 0}.jstree-default.jstree-rtl>.jstree-no-dots .jstree-open>.jstree-ocl{background-position:-36px -36px}.jstree-default.jstree-rtl>.jstree-no-dots .jstree-closed>.jstree-ocl{background-position:-4px -36px}.jstree-default.jstree-checkbox-selection .jstree-clicked>.jstree-checkbox{background-position:-228px -4px}.jstree-default.jstree-checkbox-selection .jstree-clicked>.jstree-checkbox:hover{background-position:-228px -36px}#jstree-dnd.jstree-default{line-height:24px;padding:0 4px}#jstree-dnd.jstree-default .jstree-ok{background-image:url(32px.png);background-repeat:no-repeat;background-color:transparent;background-position:-4px -68px}#jstree-dnd.jstree-default .jstree-er{background-image:url(32px.png);background-repeat:no-repeat;background-color:transparent;background-position:-36px -68px}#jstree-dnd.jstree-default i{background:0 0;width:24px;height:24px;line-height:24px}.jstree-default-small .jstree-node{min-height:18px;line-height:18px;margin-left:18px;min-width:18px;background-image:url(32px.png);background-position:-295px -7px;background-repeat:repeat-y}.jstree-default-small .jstree-anchor{line-height:18px;height:18px}.jstree-default-small .jstree-anchor>.jstree-undetermined{background-position:-199px -7px}.jstree-default-small .jstree-anchor>.jstree-undetermined:hover{background-position:-199px -39px}.jstree-default-small .jstree-icon{width:18px;height:18px;line-height:18px;background-image:url(32px.png)}.jstree-default-small .jstree-icon:empty{width:18px;height:18px;line-height:18px}.jstree-default-small .jstree-wholerow{height:18px}.jstree-default-small .jstree-last{background:0 0}.jstree-default-small .jstree-open>.jstree-ocl{background-position:-135px -7px}.jstree-default-small .jstree-closed>.jstree-ocl{background-position:-103px -7px}.jstree-default-small .jstree-leaf>.jstree-ocl{background-position:-71px -7px}.jstree-default-small .jstree-themeicon{background-position:-263px -7px}.jstree-default-small>.jstree-no-dots .jstree-leaf>.jstree-ocl,.jstree-default-small>.jstree-no-dots .jstree-node{background:0 0}.jstree-default-small>.jstree-no-dots .jstree-open>.jstree-ocl{background-position:-39px -7px}.jstree-default-small>.jstree-no-dots .jstree-closed>.jstree-ocl{background-position:-7px -7px}.jstree-default-small .jstree-disabled,.jstree-default-small .jstree-disabled.jstree-hovered{background:0 0}.jstree-default-small .jstree-disabled.jstree-clicked{background:#efefef}.jstree-default-small .jstree-checkbox{background-position:-167px -7px}.jstree-default-small .jstree-checkbox:hover{background-position:-167px -39px}.jstree-default-small .jstree-checked>.jstree-checkbox{background-position:-231px -7px}.jstree-default-small .jstree-checked>.jstree-checkbox:hover{background-position:-231px -39px}.jstree-default-small .jstree-checkbox-disabled{opacity:.8;filter:url(\"data:image/svg+xml;utf8,<svg xmlns='http://www.w3.org/2000/svg'><filter id='jstree-grayscale'><feColorMatrix type='matrix' values='0.3333 0.3333 0.3333 0 0 0.3333 0.3333 0.3333 0 0 0.3333 0.3333 0.3333 0 0 0 0 0 1 0'/></filter></svg>#jstree-grayscale\");filter:gray;-webkit-filter:grayscale(100%)}.jstree-default-small>.jstree-striped{background-size:auto 36px}.jstree-default-small .jstree-themeicon-custom{background-color:transparent;background-image:none;background-position:0 0}.jstree-default-small>.jstree-container-ul .jstree-loading>.jstree-ocl{background:url(throbber.gif) center center no-repeat}.jstree-default-small>.jstree-container-ul>.jstree-node{margin-left:0;margin-right:0}.jstree-default-small .jstree-file{background:url(32px.png) -103px -71px no-repeat}.jstree-default-small .jstree-folder{background:url(32px.png) -263px -7px no-repeat}.jstree-default-small .jstree-ellipsis{overflow:hidden}.jstree-default-small .jstree-ellipsis .jstree-anchor{width:calc(100% - 23px);text-overflow:ellipsis;overflow:hidden}.jstree-default-small.jstree-rtl .jstree-node{margin-right:18px;background-position:100% 1px;background-repeat:repeat-y;background-image:url(data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAABIAAAACAQMAAABv1h6PAAAABlBMVEUAAAAdHRvEkCwcAAAAAXRSTlMAQObYZgAAAAxJREFUCNdjAAMHBgAAiABBI4gz9AAAAABJRU5ErkJggg==)}.jstree-default-small.jstree-rtl .jstree-last{background:0 0}.jstree-default-small.jstree-rtl .jstree-open>.jstree-ocl{background-position:-135px -39px}.jstree-default-small.jstree-rtl .jstree-closed>.jstree-ocl{background-position:-103px -39px}.jstree-default-small.jstree-rtl .jstree-leaf>.jstree-ocl{background-position:-71px -39px}.jstree-default-small.jstree-rtl>.jstree-no-dots .jstree-leaf>.jstree-ocl,.jstree-default-small.jstree-rtl>.jstree-no-dots .jstree-node{background:0 0}.jstree-default-small.jstree-rtl>.jstree-no-dots .jstree-open>.jstree-ocl{background-position:-39px -39px}.jstree-default-small.jstree-rtl>.jstree-no-dots .jstree-closed>.jstree-ocl{background-position:-7px -39px}.jstree-default-small.jstree-checkbox-selection .jstree-clicked>.jstree-checkbox{background-position:-231px -7px}.jstree-default-small.jstree-checkbox-selection .jstree-clicked>.jstree-checkbox:hover{background-position:-231px -39px}#jstree-dnd.jstree-default-small{line-height:18px;padding:0 4px}#jstree-dnd.jstree-default-small .jstree-ok{background-image:url(32px.png);background-repeat:no-repeat;background-color:transparent;background-position:-7px -71px}#jstree-dnd.jstree-default-small .jstree-er{background-image:url(32px.png);background-repeat:no-repeat;background-color:transparent;background-position:-39px -71px}#jstree-dnd.jstree-default-small i{background:0 0;width:18px;height:18px;line-height:18px}.jstree-default-large .jstree-node{min-height:32px;line-height:32px;margin-left:32px;min-width:32px;background-image:url(32px.png);background-position:-288px 0;background-repeat:repeat-y}.jstree-default-large .jstree-anchor{line-height:32px;height:32px}.jstree-default-large .jstree-anchor>.jstree-undetermined{background-position:-192px 0}.jstree-default-large .jstree-anchor>.jstree-undetermined:hover{background-position:-192px -32px}.jstree-default-large .jstree-icon{width:32px;height:32px;line-height:32px;background-image:url(32px.png)}.jstree-default-large .jstree-icon:empty{width:32px;height:32px;line-height:32px}.jstree-default-large .jstree-wholerow{height:32px}.jstree-default-large .jstree-last{background:0 0}.jstree-default-large .jstree-open>.jstree-ocl{background-position:-128px 0}.jstree-default-large .jstree-closed>.jstree-ocl{background-position:-96px 0}.jstree-default-large .jstree-leaf>.jstree-ocl{background-position:-64px 0}.jstree-default-large .jstree-themeicon{background-position:-256px 0}.jstree-default-large>.jstree-no-dots .jstree-leaf>.jstree-ocl,.jstree-default-large>.jstree-no-dots .jstree-node{background:0 0}.jstree-default-large>.jstree-no-dots .jstree-open>.jstree-ocl{background-position:-32px 0}.jstree-default-large>.jstree-no-dots .jstree-closed>.jstree-ocl{background-position:0 0}.jstree-default-large .jstree-disabled,.jstree-default-large .jstree-disabled.jstree-hovered{background:0 0}.jstree-default-large .jstree-disabled.jstree-clicked{background:#efefef}.jstree-default-large .jstree-checkbox{background-position:-160px 0}.jstree-default-large .jstree-checkbox:hover{background-position:-160px -32px}.jstree-default-large .jstree-checked>.jstree-checkbox{background-position:-224px 0}.jstree-default-large .jstree-checked>.jstree-checkbox:hover{background-position:-224px -32px}.jstree-default-large .jstree-checkbox-disabled{opacity:.8;filter:url(\"data:image/svg+xml;utf8,<svg xmlns='http://www.w3.org/2000/svg'><filter id='jstree-grayscale'><feColorMatrix type='matrix' values='0.3333 0.3333 0.3333 0 0 0.3333 0.3333 0.3333 0 0 0.3333 0.3333 0.3333 0 0 0 0 0 1 0'/></filter></svg>#jstree-grayscale\");filter:gray;-webkit-filter:grayscale(100%)}.jstree-default-large>.jstree-striped{background-size:auto 64px}.jstree-default-large .jstree-themeicon-custom{background-color:transparent;background-image:none;background-position:0 0}.jstree-default-large>.jstree-container-ul .jstree-loading>.jstree-ocl{background:url(throbber.gif) center center no-repeat}.jstree-default-large>.jstree-container-ul>.jstree-node{margin-left:0;margin-right:0}.jstree-default-large .jstree-file{background:url(32px.png) -96px -64px no-repeat}.jstree-default-large .jstree-folder{background:url(32px.png) -256px 0 no-repeat}.jstree-default-large .jstree-ellipsis{overflow:hidden}.jstree-default-large .jstree-ellipsis .jstree-anchor{width:calc(100% - 37px);text-overflow:ellipsis;overflow:hidden}.jstree-default-large.jstree-rtl .jstree-node{margin-right:32px;background-position:100% 1px;background-repeat:repeat-y;background-image:url(data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAACAAAAACAQMAAAAD0EyKAAAABlBMVEUAAAAdHRvEkCwcAAAAAXRSTlMAQObYZgAAAAxJREFUCNdjgIIGBgABCgCBvVLXcAAAAABJRU5ErkJggg==)}.jstree-default-large.jstree-rtl .jstree-last{background:0 0}.jstree-default-large.jstree-rtl .jstree-open>.jstree-ocl{background-position:-128px -32px}.jstree-default-large.jstree-rtl .jstree-closed>.jstree-ocl{background-position:-96px -32px}.jstree-default-large.jstree-rtl .jstree-leaf>.jstree-ocl{background-position:-64px -32px}.jstree-default-large.jstree-rtl>.jstree-no-dots .jstree-leaf>.jstree-ocl,.jstree-default-large.jstree-rtl>.jstree-no-dots .jstree-node{background:0 0}.jstree-default-large.jstree-rtl>.jstree-no-dots .jstree-open>.jstree-ocl{background-position:-32px -32px}.jstree-default-large.jstree-rtl>.jstree-no-dots .jstree-closed>.jstree-ocl{background-position:0 -32px}.jstree-default-large.jstree-checkbox-selection .jstree-clicked>.jstree-checkbox{background-position:-224px 0}.jstree-default-large.jstree-checkbox-selection .jstree-clicked>.jstree-checkbox:hover{background-position:-224px -32px}#jstree-dnd.jstree-default-large{line-height:32px;padding:0 4px}#jstree-dnd.jstree-default-large .jstree-ok{background-image:url(32px.png);background-repeat:no-repeat;background-color:transparent;background-position:0 -64px}#jstree-dnd.jstree-default-large .jstree-er{background-image:url(32px.png);background-repeat:no-repeat;background-color:transparent;background-position:-32px -64px}#jstree-dnd.jstree-default-large i{background:0 0;width:32px;height:32px;line-height:32px}@media (max-width:768px){#jstree-dnd.jstree-dnd-responsive{line-height:40px;font-weight:700;font-size:1.1em;text-shadow:1px 1px #fff}#jstree-dnd.jstree-dnd-responsive>i{background:0 0;width:40px;height:40px}#jstree-dnd.jstree-dnd-responsive>.jstree-ok{background-image:url(40px.png);background-position:0 -200px;background-size:120px 240px}#jstree-dnd.jstree-dnd-responsive>.jstree-er{background-image:url(40px.png);background-position:-40px -200px;background-size:120px 240px}#jstree-marker.jstree-dnd-responsive{border-left-width:10px;border-top-width:10px;border-bottom-width:10px;margin-top:-10px}.jstree-default-responsive .jstree-icon{width:40px;height:40px;line-height:40px;background-image:url(40px.png);background-size:120px 240px}.jstree-default-responsive .jstree-icon:empty{width:40px;height:40px;line-height:40px}.jstree-default-responsive .jstree-node{background:url(40px.png) -80px 0/120px 240px repeat-y;min-height:40px;line-height:40px;margin-left:40px;min-width:40px;white-space:nowrap}.jstree-default-responsive .jstree-node>.jstree-ocl{background-image:url(40px.png);background-size:120px 240px}.jstree-default-responsive .jstree-leaf>.jstree-ocl{background:-40px -120px}.jstree-default-responsive .jstree-anchor{line-height:40px;height:40px;font-weight:700;font-size:1.1em;text-shadow:1px 1px #fff}.jstree-default-responsive .jstree-anchor>.jstree-undetermined,.jstree-default-responsive .jstree-anchor>.jstree-undetermined:hover{background-position:0 -120px}.jstree-default-responsive>.jstree-container-ul>.jstree-node{margin-left:0;margin-right:0}.jstree-default-responsive .jstree-ocl{background-size:120px 240px}.jstree-default-responsive .jstree-themeicon{background-position:-40px -40px;background-image:url(40px.png);background-size:120px 240px}.jstree-default-responsive .jstree-checkbox{background-position:-40px -80px;background-image:url(40px.png);background-size:120px 240px}.jstree-default-responsive .jstree-checkbox:hover{background-position:-40px -80px}.jstree-default-responsive .jstree-open>.jstree-ocl{background-position:0 0!important}.jstree-default-responsive .jstree-closed>.jstree-ocl{background-position:0 -40px!important}.jstree-default-responsive .jstree-checked>.jstree-checkbox,.jstree-default-responsive .jstree-checked>.jstree-checkbox:hover{background-position:0 -80px}.jstree-default-responsive>.jstree-striped{background:0 0}.jstree-default-responsive .jstree-wholerow{border-top:1px solid rgba(255,255,255,.7);border-bottom:1px solid rgba(64,64,64,.2);background:#ebebeb;height:40px}.jstree-default-responsive .jstree-wholerow-hovered{background:#e7f4f9}.jstree-default-responsive .jstree-wholerow-clicked{background:#beebff}.jstree-default-responsive .jstree-children .jstree-last>.jstree-wholerow{box-shadow:inset 0 -6px 3px -5px #666}.jstree-default-responsive .jstree-children .jstree-open>.jstree-wholerow{box-shadow:inset 0 6px 3px -5px #666;border-top:0}.jstree-default-responsive .jstree-children .jstree-open+.jstree-open{box-shadow:none}.jstree-default-responsive .jstree-last{background:0 0}.jstree-default-responsive .jstree-last>.jstree-ocl{background-position:-40px -160px}.jstree-default-responsive .jstree-themeicon-custom{background-color:transparent;background-image:none;background-position:0 0}.jstree-default-responsive .jstree-file{background:url(40px.png) 0 -160px/120px 240px no-repeat}.jstree-default-responsive .jstree-folder{background:url(40px.png) -40px -40px/120px 240px no-repeat}.jstree-default-responsive.jstree-rtl .jstree-node{margin-left:0;margin-right:40px;background:0 0}.jstree-default-responsive.jstree-rtl .jstree-container-ul>.jstree-node{margin-right:0}.jstree-default-responsive.jstree-rtl .jstree-leaf>.jstree-ocl{background:0 0}.jstree-default-responsive.jstree-rtl .jstree-closed>.jstree-ocl{background-position:-40px 0!important}.jstree-default-responsive.jstree-checkbox-selection .jstree-clicked>.jstree-checkbox,.jstree-default-responsive.jstree-checkbox-selection .jstree-clicked>.jstree-checkbox:hover{background-position:0 -80px}}.jstree-default .jstree-context,.jstree-default .jstree-hovered{background:#e7f4f9;border-radius:2px;box-shadow:inset 0 0 1px #ccc}"]
            }] }
];
/** @nocollapse */
TreeComponent.ctorParameters = () => [
    { type: OrgTreeService }
];
TreeComponent.propDecorators = {
    treeRequest: [{ type: Input, args: ['treerequest',] }],
    topNode: [{ type: Input, args: ['topnode',] }],
    allowMultipleSelection: [{ type: Input, args: ['allowmultipleselection',] }],
    reload: [{ type: Input }],
    allowCheckbox: [{ type: Input }],
    checkboxProperty: [{ type: Input }],
    treeData: [{ type: Input }],
    treeDataChange: [{ type: Output }],
    resource: [{ type: Input }],
    action: [{ type: Output }],
    resultChange: [{ type: Output }],
    result: [{ type: Input }]
};
if (false) {
    /** @type {?} */
    TreeComponent.prototype.resultValue;
    /** @type {?} */
    TreeComponent.prototype.errorText;
    /** @type {?} */
    TreeComponent.prototype.treeRequest;
    /** @type {?} */
    TreeComponent.prototype.topNode;
    /** @type {?} */
    TreeComponent.prototype.allowMultipleSelection;
    /** @type {?} */
    TreeComponent.prototype.reload;
    /** @type {?} */
    TreeComponent.prototype.allowCheckbox;
    /** @type {?} */
    TreeComponent.prototype.checkboxProperty;
    /** @type {?} */
    TreeComponent.prototype.treeData;
    /** @type {?} */
    TreeComponent.prototype.treeDataChange;
    /** @type {?} */
    TreeComponent.prototype.resource;
    /** @type {?} */
    TreeComponent.prototype.action;
    /** @type {?} */
    TreeComponent.prototype.resultChange;
    /** @type {?} */
    TreeComponent.prototype.registerOnChangeFn;
    /** @type {?} */
    TreeComponent.prototype.registerOnTouchFn;
    /**
     * @type {?}
     * @private
     */
    TreeComponent.prototype.helper;
}

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/tree/tree.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class TreeModule {
    /**
     * @return {?}
     */
    static forRoot() {
        return {
            ngModule: TreeModule
        };
    }
}
TreeModule.decorators = [
    { type: NgModule, args: [{
                declarations: [TreeComponent],
                imports: [
                    CommonModule
                ],
                exports: [TreeComponent]
            },] }
];

/**
 * @fileoverview added by tsickle
 * Generated from: lib/services/lookup/lookup.service.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class LookupService {
    /**
     * @param {?} callService
     * @param {?} configuration
     */
    constructor(callService, configuration) {
        this.callService = callService;
        this.configuration = configuration;
    }
    /**
     * @param {?} request
     * @return {?}
     */
    getData(request) {
        /** @type {?} */
        const url = request.url;
        switch (request.methodtype) {
            case EMethod.POST:
                return this.callService.post(url, request.body, request.params);
                break;
            default:
                return this.callService.get(url, request.params);
                break;
        }
    }
    /**
     * @param {?} request
     * @return {?}
     */
    updateFavoriteUser(request) {
        /** @type {?} */
        const url = request.url;
        switch (request.methodtype) {
            case EMethod.POST:
                return this.callService.post(url, request.body, request.params);
                break;
            case EMethod.PATCH:
                return this.callService.patch(url, request.body);
                break;
            default:
                return this.callService.patch(url, request.body);
                break;
        }
    }
    /**
     * @param {?} gridRequest
     * @return {?}
     */
    getResource(gridRequest) {
        /** @type {?} */
        const url = gridRequest.url;
        switch (gridRequest.methodtype) {
            case EMethod.GET:
                return this.callService.get(url, gridRequest.params);
                break;
            case EMethod.POST:
                return this.callService.post(url, gridRequest.body, gridRequest.params);
            default:
                return this.callService.get(url, gridRequest.params);
                break;
        }
    }
}
LookupService.decorators = [
    { type: Injectable, args: [{
                providedIn: 'root'
            },] }
];
/** @nocollapse */
LookupService.ctorParameters = () => [
    { type: HttpcallService },
    { type: ConfigurationsetupService }
];
/** @nocollapse */ LookupService.ngInjectableDef = ɵɵdefineInjectable({ factory: function LookupService_Factory() { return new LookupService(ɵɵinject(HttpcallService), ɵɵinject(ConfigurationsetupService)); }, token: LookupService, providedIn: "root" });
if (false) {
    /**
     * @type {?}
     * @private
     */
    LookupService.prototype.callService;
    /**
     * @type {?}
     * @private
     */
    LookupService.prototype.configuration;
}

/**
 * @fileoverview added by tsickle
 * Generated from: lib/models/lookup/lookup.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class Lookup {
}
/** @enum {number} */
const ELookupType = {
    SINGLE: 0,
    MULTI: 1,
};
ELookupType[ELookupType.SINGLE] = 'SINGLE';
ELookupType[ELookupType.MULTI] = 'MULTI';
/** @enum {number} */
const Mode = {
    SELECT: 0,
    GRID: 1,
};
Mode[Mode.SELECT] = 'SELECT';
Mode[Mode.GRID] = 'GRID';
/** @enum {number} */
const GridMode = {
    SELECT: 0,
    MODAl: 1,
};
GridMode[GridMode.SELECT] = 'SELECT';
GridMode[GridMode.MODAl] = 'MODAl';
/**
 * @record
 */
function Code() { }
if (false) {
    /** @type {?} */
    Code.prototype.id;
    /** @type {?} */
    Code.prototype.table;
    /** @type {?} */
    Code.prototype.shortCode;
    /** @type {?} */
    Code.prototype.desc;
}
/** @enum {number} */
const EUserLookupOptions = {
    MyUsers: 0,
    Users: 1,
    Groups: 2,
};
EUserLookupOptions[EUserLookupOptions.MyUsers] = 'MyUsers';
EUserLookupOptions[EUserLookupOptions.Users] = 'Users';
EUserLookupOptions[EUserLookupOptions.Groups] = 'Groups';

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/lookup/baselookup/baselookup.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
/**
 * @template T
 */
class BaselookupComponent {
    /**
     * @param {?} config
     * @param {?} lookupService
     * @param {?} commonServiceEvent
     * @param {?} messageService
     * @param {?} gridService
     */
    constructor(config, lookupService, commonServiceEvent, messageService, gridService) {
        this.config = config;
        this.lookupService = lookupService;
        this.commonServiceEvent = commonServiceEvent;
        this.messageService = messageService;
        this.gridService = gridService;
        this.lookupType = ELookupType.SINGLE;
        this.mode = Mode.SELECT;
        this.gridMode = GridMode.MODAl;
        this.addrequired = false;
        this.autosearchrequired = true;
        this.defaulttoolbar = true;
        this.customtoolbar = false;
        this.customPanel = false;
        this.overrideModal = false;
        this.disabled = false;
        this.node = '';
        this.enableQuickLookup = true;
        this.typeAheadLength = 0;
        this.resultChange = new EventEmitter();
        this.lookupEvent = new EventEmitter();
        this.isPanelOpen = false;
        this.isPanelOpenChange = new EventEmitter();
        this.visible = true;
        this.selectable = true;
        this.removable = true;
        this.separatorKeysCodes = [ENTER, COMMA];
        this.lookupCtrl = new FormControl();
        this.lookupTypeValues = ELookupType;
        this.lookupModeValues = Mode;
        this.chipwidth = 332;
        this.displayValue = '';
        this.hideTemplateBox = false;
        this.RowSelectionTypeValues = RowSelectionType;
        this.gridModeValues = GridMode;
        this.calcRight = undefined;
        this.calcBottom = undefined;
        this.showGrid = true;
        this.gridEventResponse = (/**
         * @param {?} ev
         * @return {?}
         */
        (ev) => {
            if (this.lookupGridEvent) {
                if (this.lookupGridEvent(ev) == true) {
                    this.gridResponse(ev);
                }
            }
            else {
                this.gridResponse(ev);
            }
        });
        this.gridResponse = (/**
         * @param {?} ev
         * @return {?}
         */
        (ev) => {
            this.calcWidth();
            switch (ev.eventtype) {
                case EventType.CLICK:
                    // this.setResult(ev.data);
                    this.result = ev.data;
                    this.lookupDisplayFn(this.result);
                    this.lookupEvent.emit(EAction.ADD);
                    this.isPanelOpen = !this.isPanelOpen;
                    break;
                default:
                    break;
            }
        });
        this.open = (/**
         * @param {?} event
         * @return {?}
         */
        (event) => {
            this.hideTemplateBox = false;
            setTimeout((/**
             * @return {?}
             */
            () => {
                this.isPanelOpen = !this.isPanelOpen;
                this.calcGridWidth();
            }), 0);
            this.lookupEvent.emit(EAction.PANELOPEN);
        });
        this.addColumn = (/**
         * @param {?} event
         * @return {?}
         */
        (event) => {
            /** @type {?} */
            const filteredValue = this.result.filter((/**
             * @param {?} x
             * @return {?}
             */
            (x) => x.desc === this.lookupCtrl.value));
            if ((!filteredValue || filteredValue.length === 0) && this.lookupCtrl.value != '' && this.lookupCtrl.value != null) {
                if (this.result.length < this.maximumColumns) {
                    this.result.push({ shortCode: '', desc: this.lookupCtrl.value });
                }
                else {
                    this.messageService.Error('You have reached the maximum allowable columns limit. No more columns can be added to the Grid');
                }
            }
            this.lookupCtrl.setValue(null);
            this.lookupEvent.emit(EAction.ADD);
        });
        this.openPanelList = (/**
         * @param {?} event
         * @return {?}
         */
        (event) => {
            setTimeout((/**
             * @return {?}
             */
            () => {
                this.searchInput2.openPanel();
            }), 0);
        });
        this.calcWidth = (/**
         * @return {?}
         */
        () => {
            // tslint:disable-next-line: radix
            if (this.lookupformfield && this.lookupformfield.nativeElement && this.lookupformfield.nativeElement.offsetWidth) {
                this.chipwidth = (this.lookupformfield.nativeElement.offsetWidth - 42);
            }
        });
        this.chipmouseEnter = (/**
         * @return {?}
         */
        () => {
            this.removable = true;
        });
        this.chipmouseLeave = (/**
         * @return {?}
         */
        () => {
            this.removable = false;
        });
        this.lookupDisplayFn = (/**
         * @param {?} item
         * @return {?}
         */
        (item) => {
            if (this.displayFn) {
                this.displayValue = this.displayFn(item);
                return this.displayValue;
            }
        });
        this.resultLookupDisplayFn = (/**
         * @param {?} item
         * @return {?}
         */
        (item) => {
            if (this.displayFn) {
                return this.displayFn(item);
            }
        });
        this.clearLookup = (/**
         * @return {?}
         */
        () => {
            switch (this.lookupType) {
                case ELookupType.SINGLE:
                    this.resultValue = (/** @type {?} */ ({}));
                    break;
                case ELookupType.MULTI:
                    this.resultValue = [];
                    break;
            }
            this.lookupEvent.emit(EAction.CLEAR);
        });
        this.rowSelection = (/**
         * @return {?}
         */
        () => {
            /** @type {?} */
            const selectedRows = this.commonServiceEvent.gridSelectedRows.toJS();
            if (selectedRows == null || selectedRows.length <= 0) {
                this.lookupEvent.emit(EAction.NOSELECTEDROW);
            }
            else {
                this.result = selectedRows;
                this.isPanelOpen = false;
                this.lookupEvent.emit(EAction.ADD);
                this.commonServiceEvent.clearGridSelectedRow();
            }
        });
        this.calcGridWidth = (/**
         * @return {?}
         */
        () => {
            setTimeout((/**
             * @return {?}
             */
            () => {
                if (this.gridTemplate1 && this.gridTemplate1.nativeElement && this.gridTemplate1.nativeElement.offsetLeft) {
                    this.calcRight = (window.innerWidth - this.gridTemplate1.nativeElement.offsetLeft) < 850 ?
                        0 : this.gridTemplate1.nativeElement.offsetLeft;
                }
                if (this.gridTemplate1 && this.gridTemplate1.nativeElement && this.gridTemplate1.nativeElement.offsetTop) {
                    this.calcBottom = (window.innerHeight) - (this.gridTemplate1.nativeElement.offsetTop) < 250 ?
                        '150px' : this.gridTemplate1.nativeElement.offsetTop + 'px';
                }
            }), 0);
        });
        this.filterFn = this.lookupCtrl.valueChanges.pipe(debounceTime(400), distinctUntilChanged(), switchMap((/**
         * @param {?} value
         * @return {?}
         */
        (value) => {
            if (value !== null && value !== '') {
                if (value.length >= this.typeAheadLength) {
                    return this._filter(value);
                }
                else {
                    this.filteredOptions = new Observable();
                    setTimeout((/**
                     * @return {?}
                     */
                    () => {
                        this.filteredOptions = this.filterFn;
                    }));
                    return new Observable();
                }
            }
            else {
                this.filteredOptions = new Observable();
                setTimeout((/**
                 * @return {?}
                 */
                () => {
                    this.filteredOptions = this.filterFn;
                }));
                return new Observable();
            }
        })), finalize((/**
         * @return {?}
         */
        () => { this.lookupEvent.emit(EAction.ONREADY); })));
        console.log('this.type', this.lookupType);
    }
    /**
     * @return {?}
     */
    get result() {
        return this.resultValue;
    }
    /**
     * @param {?} val
     * @return {?}
     */
    set result(val) {
        this.setResult(val);
        this.resultChange.emit(this.resultValue);
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        this.globalResource = this.config.configservice.Resource;
        if (this.lookupType === this.lookupTypeValues.SINGLE) {
            this.removable = false;
        }
        this.configureFilteredOptions();
        if (this.lookupCtrl !== null) {
            if (this.disabled) {
                this.lookupCtrl.disable();
            }
            else {
                this.lookupCtrl.enable();
            }
        }
        this.lookupEvent.emit(EAction.ONLOAD);
    }
    /**
     * @return {?}
     */
    ngOnChanges() {
        if (this.lookupCtrl !== null) {
            if (this.disabled) {
                this.lookupCtrl.disable();
            }
            else {
                this.lookupCtrl.enable();
            }
        }
    }
    /**
     * @return {?}
     */
    ngOnDestroy() {
        this.codeRequest = null;
    }
    /**
     * @return {?}
     */
    ngAfterViewInit() {
        if (this.lookupType === this.lookupTypeValues.SINGLE) {
            this.calcWidth();
        }
        if (this.searchInputAutoTrigger) {
            this.searchInputAutoTrigger.panelClosingActions.subscribe((/**
             * @param {?} result
             * @return {?}
             */
            (result) => {
                /** @type {?} */
                let selectedOption = undefined;
                if (this.searchInputAutoTrigger.activeOption && this.searchInputAutoTrigger.autocomplete) {
                    selectedOption = {};
                    selectedOption.option = this.searchInputAutoTrigger.activeOption;
                    selectedOption.source = this.searchInputAutoTrigger.autocomplete;
                }
                if (selectedOption) {
                    this.selected(selectedOption);
                }
            }));
        }
    }
    /**
     * @param {?} event
     * @return {?}
     */
    add(event) {
        /** @type {?} */
        const input = event.input;
        /** @type {?} */
        const value = event.value;
        if ((value || '').trim()) {
            this.result.push(value.trim());
        }
        if (input) {
            input.value = '';
        }
        this.lookupCtrl.setValue(null);
        this.lookupEvent.emit(EAction.ADD);
    }
    /**
     * @param {?} code
     * @return {?}
     */
    remove(code) {
        switch (this.lookupType) {
            case this.lookupTypeValues.MULTI:
                /** @type {?} */
                const index = this.result.indexOf(code);
                if (index >= 0) {
                    this.result.splice(index, 1);
                }
                break;
            default:
                this.hideTemplateBox = false;
                this.result = {};
                this.lookupCtrl.setValue(null);
                this.displayValue = '';
                break;
        }
        this.lookupEvent.emit(EAction.REMOVE);
    }
    /**
     * @param {?} event
     * @return {?}
     */
    selected(event) {
        this.calcWidth();
        /** @type {?} */
        let selectedOption = [];
        this.lookupType === ELookupType.MULTI ? selectedOption.push(event.option.value) : selectedOption = event.option.value;
        if (this.resultFormatfn) {
            this.result = this.resultFormatfn(selectedOption);
        }
        else {
            this.result = ((/** @type {?} */ (selectedOption)));
        }
        this.searchInput.nativeElement.value = '';
        // this.lookupCtrl.setValue(null);
        this.hideTemplateBox = true;
        this.lookupEvent.emit(EAction.ADD);
    }
    /**
     * @return {?}
     */
    panelOpen() {
        //// this.isPanelOpen = true;
        this.isPanelOpen = false;
    }
    /**
     * @return {?}
     */
    panelClose() {
        //// this.isPanelOpen = false;
    }
    /**
     * @private
     * @return {?}
     */
    _clearFilter() {
        /** @type {?} */
        let list = [];
        return list.filter((/**
         * @param {?} option
         * @return {?}
         */
        option => {
            return this.displayFn(option);
        }));
    }
    /**
     * @private
     * @param {?} val
     * @return {?}
     */
    _filter(val) {
        // Add Querystring parms for Auto-complete
        if (!this.enableQuickLookup) {
            return of(undefined)
                .pipe(finalize((/**
             * @return {?}
             */
            () => { })));
        }
        /** @type {?} */
        let request;
        this.lookupEvent.emit(EAction.AUTOCOMPLETEINIT);
        if (this.quickLookupRequest) {
            request = Object.assign({}, this.quickLookupRequest);
        }
        else {
            request = Object.assign({}, this.codeRequest);
        }
        if (val) {
            request.params = (!request.params) ? new HttpParams().set("lookupstring", val) : request.params.append("lookupstring", val);
        }
        return this.lookupService.getData(request)
            .pipe(map((/**
         * @param {?} response
         * @return {?}
         */
        response => response._embedded[this.node].filter((/**
         * @param {?} option
         * @return {?}
         */
        option => {
            return this.displayFn(option);
        })))));
    }
    /**
     * @private
     * @param {?} val
     * @return {?}
     */
    setResult(val) {
        if (this.lookupType === ELookupType.MULTI) {
            if (!this.resultValue) {
                this.resultValue = [];
            }
        }
        if (this.setSelectionResult) {
            /** @type {?} */
            let updatedElement = this.setSelectionResult(val, this.resultValue);
            if (this.lookupType === ELookupType.MULTI) {
                if (updatedElement != null && Array.isArray(updatedElement)) {
                    updatedElement.forEach((/**
                     * @param {?} element
                     * @return {?}
                     */
                    element => {
                        this.resultValue.push(element);
                        this.lookupDisplayFn(element);
                    }));
                }
            }
            else {
                this.resultValue = updatedElement;
                this.lookupDisplayFn(this.resultValue);
            }
        }
        else {
            switch (this.lookupType) {
                case ELookupType.MULTI:
                    if (val && val.constructor === Array) {
                        val.forEach((/**
                         * @param {?} element
                         * @return {?}
                         */
                        element => {
                            /** @type {?} */
                            const filteredValue = this.resultValue.filter((/**
                             * @param {?} x
                             * @return {?}
                             */
                            (x) => (x.id === element.id)));
                            if (!filteredValue || filteredValue.length === 0) {
                                this.resultValue.push(element);
                                this.lookupDisplayFn(element);
                            }
                        }));
                        if (val.length === 0) {
                            this.resultValue = [];
                        }
                    }
                    else {
                        /** @type {?} */
                        const filteredValue = this.resultValue.filter((/**
                         * @param {?} x
                         * @return {?}
                         */
                        (x) => x.id === val.id));
                        if ((!filteredValue) || (filteredValue && filteredValue.length <= 0)) {
                            if (val.id != undefined && val.id > 0) {
                                this.resultValue.push(val);
                                this.lookupDisplayFn(val);
                            }
                        }
                    }
                    break;
                default:
                    this.resultValue = val;
                    this.lookupCtrl.setValue(null);
                    this.lookupDisplayFn(val);
                    break;
            }
        }
    }
    /**
     * @private
     * @return {?}
     */
    configureFilteredOptions() {
        if (this.mode === Mode.SELECT) {
            this.filteredOptions = this._filter('');
        }
        else {
            this.filteredOptions = this.filterFn;
        }
    }
}
BaselookupComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-claims-baselookup',
                template: "<!-- <button mat-raised-button color=\"primary\" (click)=\"open()\">Primary</button> -->\r\n<mat-form-field [attr.tabindex]=\"disabled ? -1 : 0\" class=\"example-chip-list\" [attr.aria-label]=\"label\" #lookupformfield\r\n  [class.disabled]=\"disabled\">\r\n  <ng-container *ngIf=\"lookupType === lookupTypeValues.MULTI\">\r\n    <div id=\"multichips\">\r\n      <mat-chip-list disabled=\"{{disabled ? true : false}}\" id=\"multichips\" #chipList [attr.aria-label]=\"label\">\r\n        <mat-chip *ngFor=\"let item of result\" [selectable]=\"selectable\" [removable]=\"removable\" (removed)=\"remove(item)\"\r\n          >\r\n          <span [attr.tabindex]=\"disabled ? -1 : 0\" role=\"\"\r\n            [attr.aria-label]=\"removeiconarialabel + ', ' + lookupDisplayFn(item)\">\r\n            {{lookupDisplayFn(item)}}</span>\r\n          <mat-icon matChipRemove *ngIf=\"removable\">cancel</mat-icon>\r\n        </mat-chip>\r\n      </mat-chip-list>\r\n    </div>\r\n  </ng-container>\r\n  <ng-container *ngIf=\"lookupType === lookupTypeValues.SINGLE\">\r\n    <mat-chip-list disabled=\"{{disabled ? true : false}}\" #chipList [attr.aria-label]=\"label\">\r\n      <mat-chip *ngIf=\"displayValue !==''\" [style.width.px]=\"chipwidth\" [style.display]=\"'block'\"\r\n        [style.background-color]=\"'#fafafa'\" [selectable]=\"selectable\" [removable]=\"removable\"\r\n        (removed)=\"remove(result)\" (mouseenter)=\"chipmouseEnter()\" (focus)=\"chipmouseEnter()\"\r\n        (mouseleave)=\"chipmouseLeave()\">\r\n        <span [attr.tabindex]=\"disabled ? -1 : 0\"\r\n          [attr.aria-label]=\"removeiconarialabel + ', ' + lookupDisplayFn(result)\" class=\"w-75 float-left\">\r\n          <label class=\"text-truncate\">\r\n            {{lookupDisplayFn(result)}}\r\n          </label>\r\n        </span>\r\n        <span *ngIf=\"removable\">\r\n          <mat-icon matChipRemove class=\"close-chip-icon\" [style.float]=\"'right'\">cancel</mat-icon>\r\n        </span>\r\n      </mat-chip>\r\n      <ng-container *ngTemplateOutlet=\"modeSingleTemplate\">\r\n      </ng-container>\r\n    </mat-chip-list>\r\n  </ng-container>\r\n</mat-form-field>\r\n\r\n<ng-container *ngIf=\"lookupType === lookupTypeValues.MULTI\">\r\n  <ng-container *ngTemplateOutlet=\"modeMultiTemplate\">\r\n  </ng-container>\r\n</ng-container>\r\n<ng-container [ngSwitch]=\"mode\">\r\n  <ng-container *ngSwitchCase=\"lookupModeValues.GRID\">\r\n    <ng-container *ngTemplateOutlet=\"gridoverlaytemplate;\">\r\n    </ng-container>\r\n  </ng-container>\r\n</ng-container>\r\n\r\n\r\n<ng-template #modeSingleTemplate>\r\n  <ng-container [ngSwitch]=\"mode\">\r\n    <ng-container *ngSwitchCase=\"lookupModeValues.SELECT\">\r\n      <ng-container *ngTemplateOutlet=\"estimateTemplate;\">\r\n      </ng-container>\r\n    </ng-container>\r\n    <ng-container *ngSwitchCase=\"lookupModeValues.GRID\">\r\n      <input [attr.id]=\"'lookupinput_'+id\" [name]=\"id\" [class.disabled]=\"disabled\" matInput *ngIf=\"displayValue ===''\" focus=\"true\"\r\n        placeholder=\"Search\" [attr.aria-label]=\"label\" #searchInput [formControl]=\"lookupCtrl\" class=\"mat-input-element\"\r\n        #input=\"matAutocompleteTrigger\" [matAutocomplete]=\"auto\" [disabled]=\"disabled\">\r\n      <!-- <span title=\"Search\" value=\"?\" type=\"submit\" class=\"button\" (click)=\"open($event)\" style=\"right: 0;\r\n        float: right;\r\n        position: absolute;\">\r\n        <span class=\"material-icons\" style=\"line-height: 1.5\">\r\n          expand_more\r\n        </span>\r\n      </span> -->\r\n      <div class=\"mat-select-arrow-wrapper\" [attr.tabindex]=\"disabled ? -1 : 0\" [class.disabled]=\"disabled\"\r\n        role=\"button\" aria-haspopup=\"true\" [attr.aria-label]=\"label\" (keyup.enter)=\"open($event)\" (click)=\"open($event)\"\r\n        style=\"width:4%; right: 32px;float: right;\r\n      position: absolute;\" [attr.disabled]=\"disabled\">\r\n        <div class=\"mat-select-arrow mat-select-padding\"></div>\r\n      </div>\r\n      <mat-autocomplete #auto=\"matAutocomplete\" (closed)=\"panelClose()\" (opened)=\"panelOpen()\"\r\n        (optionSelected)=\"selected($event)\">\r\n        <mat-option *ngFor=\"let code of filteredOptions | async\" [value]=\"code\">\r\n          {{resultLookupDisplayFn(code)}}\r\n        </mat-option>\r\n      </mat-autocomplete>\r\n    </ng-container>\r\n  </ng-container>\r\n</ng-template>\r\n\r\n<ng-template #estimateTemplate>\r\n  <input [attr.id]=\"'lookupinput_'+id\" [name]=\"id\" matInput [class.disabled]=\"disabled\" *ngIf=\"!hideTemplateBox\" focus=\"true\" placeholder=\"Search\"\r\n    [attr.aria-label]=\"label\" #searchInput [formControl]=\"lookupCtrl\" #input=\"matAutocompleteTrigger\"\r\n    [matAutocomplete]=\"auto\" class=\"mat-input-element\" [disabled]=\"disabled\" />\r\n  <!-- <span title=\"Search\" value=\"?\" type=\"submit\" class=\"button\" (click)=\"openPanelList($event)\" style=\"right: 0;\r\n      float: right;\r\n      position: absolute;\">\r\n    <input type=\"hidden\" #input=\"matAutocompleteTrigger\" [matAutocomplete]=\"auto\">\r\n    <span class=\"material-icons\" style=\"line-height: 1.5\">\r\n      expand_more\r\n    </span>\r\n  </span> -->\r\n  <div class=\"mat-select-arrow-wrapper\" [attr.tabindex]=\"disabled ? -1 : 0\" [class.disabled]=\"disabled\" role=\"button\"\r\n    aria-haspopup=\"true\" [attr.aria-label]=\"label\" (keyup.enter)=\"openPanelList($event)\" (click)=\"openPanelList($event)\"\r\n    style=\"right: 0; float: right;\r\n  position: absolute;\" [attr.disabled]=\"disabled\">\r\n    <input type=\"hidden\" #input=\"matAutocompleteTrigger\" [matAutocomplete]=\"auto\">\r\n    <div class=\"mat-select-arrow mat-select-padding\"></div>\r\n  </div>\r\n  <mat-autocomplete #auto=\"matAutocomplete\" (closed)=\"panelClose()\" (opened)=\"panelOpen()\"\r\n    (optionSelected)=\"selected($event)\">\r\n    <mat-option *ngFor=\"let code of filteredOptions | async\" [value]=\"code\">\r\n      {{code['desc']}}\r\n    </mat-option>\r\n  </mat-autocomplete>\r\n</ng-template>\r\n\r\n\r\n<ng-template #modeMultiTemplate>\r\n  <ng-container [ngSwitch]=\"mode\">\r\n    <ng-container *ngSwitchCase=\"lookupModeValues.SELECT\">\r\n      <ng-container *ngTemplateOutlet=\"estimateMultiTemplate;\">\r\n      </ng-container>\r\n    </ng-container>\r\n    <ng-container *ngSwitchCase=\"lookupModeValues.GRID\">\r\n      <div class=\"lookup-mode-container px-1\">\r\n        <input [attr.id]=\"'lookupinput_'+id\" [name]=\"id\" matInput focus=\"true\" [class.disabled]=\"disabled\" placeholder=\"Search\"\r\n          [attr.aria-label]=\"label\" #searchInput [formControl]=\"lookupCtrl\" #input=\"matAutocompleteTrigger\"\r\n          [matAutocomplete]=\"auto\" class=\"mat-input-element\" [disabled]=\"disabled\">\r\n        <div class=\"addcolumn-icon\" *ngIf=\"addrequired\" [attr.tabindex]=\"disabled ? -1 : 0\" [class.disabled]=\"disabled\"\r\n          role=\"button\" aria-haspopup=\"true\" [attr.aria-label]=\"label\" (keyup.enter)=\"addColumn($event)\"\r\n          (click)=\"addColumn($event)\" [attr.disabled]=\"disabled\">\r\n          <mat-icon>add</mat-icon>\r\n        </div>\r\n        <div class=\"mat-select-arrow-wrapper multi-arrow\" *ngIf=\"autosearchrequired\" [attr.tabindex]=\"disabled ? -1 : 0\"\r\n          [class.disabled]=\"disabled\" role=\"button\" aria-haspopup=\"true\" [attr.aria-label]=\"label\"\r\n          (keyup.enter)=\"open($event)\" (click)=\"open($event)\" [attr.disabled]=\"disabled\">\r\n          <div class=\"mat-select-arrow mat-select-padding\"></div>\r\n        </div>\r\n        <mat-autocomplete #auto=\"matAutocomplete\" (closed)=\"panelClose()\" (opened)=\"panelOpen()\"\r\n          (optionSelected)=\"selected($event)\">\r\n          <mat-option *ngFor=\"let code of filteredOptions | async\" [value]=\"code\">\r\n            {{resultLookupDisplayFn(code)}}\r\n          </mat-option>\r\n        </mat-autocomplete>\r\n      </div>\r\n    </ng-container>\r\n  </ng-container>\r\n</ng-template>\r\n\r\n<ng-template #estimateMultiTemplate>\r\n  <div style=\"display: flex; margin-top: -20px; border-bottom: .001em solid;\">\r\n    <input [attr.id]=\"'lookupinput_'+id\" [name]=\"id\" matInput focus=\"true\" [class.disabled]=\"disabled\" placeholder=\"Search\" [attr.aria-label]=\"label\"\r\n      #searchInput [formControl]=\"lookupCtrl\" #input=\"matAutocompleteTrigger\" [matAutocomplete]=\"auto\"\r\n      class=\"mat-input-element\" [disabled]=\"disabled\">\r\n    <!-- <span title=\"Search\" value=\"?\" type=\"submit\" class=\"button\" (click)=\"openPanelList($event)\" style=\"right: 0;\">\r\n      <span class=\"material-icons\" style=\"line-height: 1.5\">\r\n        expand_more\r\n      </span>\r\n    </span> -->\r\n    <div class=\"mat-select-arrow-wrapper\" [attr.tabindex]=\"disabled ? -1 : 0\" [class.disabled]=\"disabled\"\r\n      (click)=\"openPanelList($event)\" (keyup.enter)=\"openPanelList($event)\" role=\"button\" aria-haspopup=\"true\" style=\"width:4%; right: 0;float: right;\r\n    position: absolute; bottom: 10%;\" [attr.disabled]=\"disabled\">\r\n      <div class=\"mat-select-arrow mat-select-padding\"></div>\r\n    </div>\r\n  </div>\r\n  <mat-autocomplete #auto=\"matAutocomplete\" (closed)=\"panelClose()\" (opened)=\"panelOpen()\"\r\n    (optionSelected)=\"selected($event)\">\r\n    <mat-option *ngFor=\"let code of filteredOptions | async\" [value]=\"code\">\r\n      {{resultLookupDisplayFn(code)}}\r\n    </mat-option>\r\n  </mat-autocomplete>\r\n</ng-template>\r\n\r\n<ng-template #gridoverlaytemplate>\r\n  <div id=\"{{id}}_gridtemplate\" #gridTemplate1 class=\"cdk-overlay-pane-grid\" [style.right]=\"calcRight\"\r\n    [style.bottom]=\"calcBottom\" *ngIf=\"isPanelOpen && gridMode === gridModeValues.SELECT\">\r\n    <div class=\"mat-autocomplete-panel mat-autocomplete-visible\">\r\n      <ng-container *ngTemplateOutlet=\"gridTemplate; context:{width: 800, close: true}\"></ng-container>\r\n    </div>\r\n  </div>\r\n</ng-template>\r\n\r\n<ng-template #gridTemplate let-gridwidth=\"width\" let-gridclose=\"close\">\r\n  <div class=\"base-lookup-grid_height p-1\">\r\n    <div class=\"mb-2 mt-2 btnhieght text-right mr-3\" *ngIf=\"defaulttoolbar\">\r\n      <dxc-claims-button id=\"rowdone\" iconname=\"done\" [title]=\"globalResource.tltokButton\" (onclick)=\"rowSelection()\">\r\n      </dxc-claims-button>\r\n    </div>\r\n    <ng-content *ngIf=\"customtoolbar\" select=\"[content='toolbar']\"></ng-content>\r\n    <dxc-claims-grid *ngIf=\"showGrid\" [gridid]=\"'grid'+id\" [paging]=\"true\" [width]=\"gridwidth\"\r\n      [resource]=\"resourceRequest\" (gridEvent)=\"gridEventResponse($event)\"\r\n      [allowrowselection]=\"lookupType === lookupTypeValues.MULTI ? true: false\"\r\n      [rowselection]=\"lookupType === lookupTypeValues.MULTI ? RowSelectionTypeValues.MULTI : RowSelectionTypeValues.SINGLE\"\r\n      [gridrequest]=\"codeRequest\" [gridstaterequest]=\"gridStateRequest\" [node]=\"node\" [serversidefilter]=\"allowServerFilter\"\r\n\t  [clientsidefilter] = \"!allowServerFilter\"\r\n      [serversidesort]=\"true\">\r\n    </dxc-claims-grid>\r\n  </div>\r\n</ng-template>\r\n<dxc-claims-dialog #activationdialog arialabelledby=\"lblBaseLookupDialogHeader\"\r\n  *ngIf=\"!overrideModal && isPanelOpen && gridMode === gridModeValues.MODAl\" isCloseVisible=\"true\"\r\n  (onCloseClick)=\"isPanelOpen = !isPanelOpen\">\r\n  <div class=\"p-0\">\r\n    <div class=\"modal-header pb-2 pt-2\">\r\n      <h6 class=\"modal-title ml-2\">\r\n        <dxc-claims-label id=\"lblBaseLookupDialogHeader\" [text]=\"label\"></dxc-claims-label>\r\n      </h6>\r\n    </div>\r\n  </div>\r\n  <div class=\"modal-body baselookup-modal-body\">\r\n    <ng-container *ngTemplateOutlet=\"gridTemplate; context:{width: 800, close: false}\"></ng-container>\r\n  </div>\r\n</dxc-claims-dialog>\r\n",
                encapsulation: ViewEncapsulation.None,
                styles: [".example-chip-list{width:100%}.btnhieght{height:38px}.mat-input-element{-webkit-animation:0s 1ms cdk-text-field-autofill-end;animation:0s 1ms cdk-text-field-autofill-end;-webkit-appearance:none;font:inherit;background:0 0;color:currentColor;border:none;outline:0;padding:0;margin:0;height:36px;width:100%;max-width:100%;vertical-align:bottom;text-align:inherit}[hidden]:not([broken]){display:none!important}.button{outline:0;background:rgba(38,50,56,.8);float:left;height:42px;width:42px;text-align:center;border:0;color:#fff;font:16px/1 FontAwesome;text-rendering:auto;text-shadow:0 1px 1px rgba(0,0,0,.2);-webkit-transition:background-color .4s;transition:background-color .4s;border-radius:0 4px 4px 0}.button:hover{background-color:rgba(0,150,136,.8)}mat-form-field::ng-deep .mat-form-field-flex{background-color:rgba(246,246,246,.04);padding:0}mat-form-field::ng-deep .mat-form-field-infix{padding:.15em 0 .3em}::-webkit-scrollbar-track{-webkit-box-shadow:inset 0 0 6px rgba(0,0,0,.3);border-radius:10px}::-webkit-scrollbar-thumb{border-radius:10px;-webkit-box-shadow:inset 0 0 6px rgba(0,0,0,.5)}#multichips .mat-chip-list-wrapper{display:block!important;-webkit-box-orient:horizontal;-webkit-box-direction:normal;flex-direction:row;flex-wrap:wrap;-webkit-box-align:center;align-items:center;margin:0!important;width:100%;height:100px;overflow-y:scroll;background:#fff;border:1px solid #d7d7d7}#multichips .mat-chip-list-wrapper::-webkit-scrollbar{background:#54544136!important;width:10px}#multichips .mat-chip.mat-standard-chip{border:1px solid #d7d7d7;background-color:#fff;color:rgba(0,0,0,.87)}#multichips .mat-chip-list-wrapper:hover::-webkit-scrollbar{background:#ffffe0}.mat-chip-list-wrapper{display:-webkit-box;display:flex;-webkit-box-orient:horizontal;-webkit-box-direction:normal;flex-direction:row;flex-wrap:wrap;-webkit-box-align:center;align-items:center;margin:-4px -10px -10px!important}.matremove:hover{color:rgba(0,0,0,.87)!important}.matremove{color:#ffff!important}.mat-chip{font-size:12px!important;font-weight:400!important}.cdk-overlay-pane-grid{position:fixed;pointer-events:auto;box-sizing:border-box;z-index:1000;display:-webkit-box;display:flex;width:850px;max-height:100%}.search__container{padding-top:64px}.search__input{width:10%;padding:12px 24px;-webkit-transition:250ms ease-in-out;transition:transform 250ms ease-in-out;transition:250ms ease-in-out,_ 250ms ease-in-out;font-size:14px;line-height:18px;color:#575756;background-color:transparent;background-image:url(\"data:image/svg+xml;charset=utf8,%3Csvg xmlns='http://www.w3.org/2000/svg' width='24' height='24' viewBox='0 0 24 24'%3E%3Cpath d='M15.5 14h-.79l-.28-.27C15.41 12.59 16 11.11 16 9.5 16 5.91 13.09 3 9.5 3S3 5.91 3 9.5 5.91 16 9.5 16c1.61 0 3.09-.59 4.23-1.57l.27.28v.79l5 4.99L20.49 19l-4.99-5zm-6 0C7.01 14 5 11.99 5 9.5S7.01 5 9.5 5 14 7.01 14 9.5 11.99 14 9.5 14z'/%3E%3Cpath d='M0 0h24v24H0z' fill='none'/%3E%3C/svg%3E\");background-repeat:no-repeat;background-size:18px 18px;background-position:95% center;border:1px solid transparent;border-bottom:1px solid #575756;border-radius:0;-webkit-backface-visibility:hidden;backface-visibility:hidden;-webkit-transform-style:preserve-3d;transform-style:preserve-3d}.search__input:focus,.search__input:hover{width:90%;padding:12px 10px;border-radius:50px;border:1px solid #575756;border-bottom:1px solid #575756;background-position:100% center}dxc-claims-baselookup .mat-form-field-appearance-legacy .mat-form-field-wrapper{padding-bottom:1.05em!important}dxc-claims-baselookup .mat-form-field-type-mat-chip-list .mat-form-field-wrapper .mat-form-field-flex .mat-form-field-infix{border-top:.2rem;padding:0!important}.mat-form-field-appearance-legacy .mat-form-field-infix{padding:0}.mat-select-arrow{width:0;height:0;border-left:7px solid transparent!important;border-right:7px solid transparent!important;border-top:7px solid!important;margin:0 4px}.disabled{cursor:not-allowed;pointer-events:none}.disabled .mat-form-field-suffix{opacity:.3}.disabled .mat-form-field-underline{background-color:var(--lightGrey,#d9d9d9)}.disabled ::ng-deep .mat-form-field-label-wrapper label mat-label,.disabled ::ng-deep .mat-hint,.disabled ::ng-deep input{color:var(--darkGrey,#666)}.disabled ::ng-deep .mat-form-field-ripple,.disabled ::ng-deep .mat-form-field-underline{background-color:var(--lightGrey,#d9d9d9)}.dialog{position:fixed;z-index:3300;right:0;bottom:0;top:54px!important;left:0}.outermodalpadding{padding:15px}.base-lookup-grid_height .ag-height{height:calc(100vh - 370px)!important}.base-lookup-dialog{padding:10px 7px 3px;position:inherit}.base-lookup-dialog .modal-header,.baselookup-modal-body{padding:0!important}.lookup-mode-container{display:-webkit-box;display:flex;border:1px solid #d7d7d7;border-top-right-radius:25px;border-bottom-right-radius:25px}.multi-arrow{width:9%;right:22px;float:right;position:absolute;bottom:9%}dxc-claims-baselookup[ng-reflect-lookup-type=\"1\"] .mat-form-field-type-mat-chip-list .mat-form-field-wrapper{padding-bottom:0!important}dxc-claims-baselookup[ng-reflect-lookup-type=\"1\"] .mat-form-field-type-mat-chip-list .mat-form-field-wrapper .mat-form-field-underline{display:none}.addcolumn-icon{margin-top:6px;font-weight:900}"]
            }] }
];
/** @nocollapse */
BaselookupComponent.ctorParameters = () => [
    { type: ConfigurationsetupService },
    { type: LookupService },
    { type: GridHelper },
    { type: MessageService },
    { type: GridService }
];
BaselookupComponent.propDecorators = {
    searchInput: [{ type: ViewChild, args: ['searchInput', { read: ElementRef, static: false },] }],
    searchInputAutoTrigger: [{ type: ViewChild, args: ['searchInput', { read: MatAutocompleteTrigger, static: false },] }],
    searchInput2: [{ type: ViewChild, args: ['input', { static: false },] }],
    matAutocomplete: [{ type: ViewChild, args: ['auto', { static: false },] }],
    lookupformfield: [{ type: ViewChild, args: ['lookupformfield', { read: ElementRef, static: false },] }],
    gridTemplate1: [{ type: ViewChild, args: ['gridTemplate1', { read: ElementRef, static: false },] }],
    id: [{ type: Input, args: ['id',] }],
    lookupType: [{ type: Input, args: ['lookuptype',] }],
    mode: [{ type: Input, args: ['mode',] }],
    gridMode: [{ type: Input, args: ['gridmode',] }],
    label: [{ type: Input, args: ['label',] }],
    removeiconarialabel: [{ type: Input, args: ['removeiconarialabel',] }],
    addrequired: [{ type: Input, args: ['addrequired',] }],
    minimumColumns: [{ type: Input, args: ['minimumColumns',] }],
    maximumColumns: [{ type: Input, args: ['maximumColumns',] }],
    autosearchrequired: [{ type: Input, args: ['autosearchrequired',] }],
    key: [{ type: Input, args: ['key',] }],
    required: [{ type: Input, args: ['required',] }],
    codeRequest: [{ type: Input, args: ['sourcerequest',] }],
    resourceRequest: [{ type: Input, args: ['resourcerequest',] }],
    codeGridStateReq: [{ type: Input }],
    defaulttoolbar: [{ type: Input, args: ['defaulttoolbar',] }],
    customtoolbar: [{ type: Input, args: ['customtoolbar',] }],
    customPanel: [{ type: Input, args: ['custompanel',] }],
    overrideModal: [{ type: Input, args: ['overridemodal',] }],
    allowServerFilter: [{ type: Input, args: ['allowServerFilter',] }],
    disabled: [{ type: Input }],
    displayFn: [{ type: Input, args: ['displayfn',] }],
    resultFormatfn: [{ type: Input, args: ['resultformatfn',] }],
    node: [{ type: Input }],
    setSelectionResult: [{ type: Input, args: ['setSelectionResult',] }],
    lookupGridEvent: [{ type: Input, args: ['lookupGridEvent',] }],
    gridStateRequest: [{ type: Input, args: ['gridstaterequest',] }],
    enableQuickLookup: [{ type: Input, args: ['enablequicklookup',] }],
    quickLookupRequest: [{ type: Input, args: ['quicklookuprequest',] }],
    typeAheadLength: [{ type: Input, args: ['typeaheadlength',] }],
    resultChange: [{ type: Output }],
    lookupEvent: [{ type: Output }],
    result: [{ type: Input }],
    isPanelOpen: [{ type: Input }],
    isPanelOpenChange: [{ type: Output }],
    templateRef: [{ type: ContentChild, args: [TemplateRef, { static: true },] }]
};
if (false) {
    /** @type {?} */
    BaselookupComponent.prototype.searchInput;
    /** @type {?} */
    BaselookupComponent.prototype.searchInputAutoTrigger;
    /** @type {?} */
    BaselookupComponent.prototype.searchInput2;
    /** @type {?} */
    BaselookupComponent.prototype.matAutocomplete;
    /** @type {?} */
    BaselookupComponent.prototype.lookupformfield;
    /** @type {?} */
    BaselookupComponent.prototype.gridTemplate1;
    /** @type {?} */
    BaselookupComponent.prototype.id;
    /** @type {?} */
    BaselookupComponent.prototype.lookupType;
    /** @type {?} */
    BaselookupComponent.prototype.mode;
    /** @type {?} */
    BaselookupComponent.prototype.gridMode;
    /** @type {?} */
    BaselookupComponent.prototype.label;
    /** @type {?} */
    BaselookupComponent.prototype.removeiconarialabel;
    /** @type {?} */
    BaselookupComponent.prototype.addrequired;
    /** @type {?} */
    BaselookupComponent.prototype.minimumColumns;
    /** @type {?} */
    BaselookupComponent.prototype.maximumColumns;
    /** @type {?} */
    BaselookupComponent.prototype.autosearchrequired;
    /** @type {?} */
    BaselookupComponent.prototype.key;
    /** @type {?} */
    BaselookupComponent.prototype.required;
    /** @type {?} */
    BaselookupComponent.prototype.codeRequest;
    /** @type {?} */
    BaselookupComponent.prototype.resourceRequest;
    /** @type {?} */
    BaselookupComponent.prototype.codeGridStateReq;
    /** @type {?} */
    BaselookupComponent.prototype.defaulttoolbar;
    /** @type {?} */
    BaselookupComponent.prototype.customtoolbar;
    /** @type {?} */
    BaselookupComponent.prototype.customPanel;
    /** @type {?} */
    BaselookupComponent.prototype.overrideModal;
    /** @type {?} */
    BaselookupComponent.prototype.allowServerFilter;
    /** @type {?} */
    BaselookupComponent.prototype.disabled;
    /** @type {?} */
    BaselookupComponent.prototype.displayFn;
    /** @type {?} */
    BaselookupComponent.prototype.resultFormatfn;
    /** @type {?} */
    BaselookupComponent.prototype.node;
    /** @type {?} */
    BaselookupComponent.prototype.setSelectionResult;
    /** @type {?} */
    BaselookupComponent.prototype.lookupGridEvent;
    /** @type {?} */
    BaselookupComponent.prototype.gridStateRequest;
    /** @type {?} */
    BaselookupComponent.prototype.enableQuickLookup;
    /** @type {?} */
    BaselookupComponent.prototype.quickLookupRequest;
    /** @type {?} */
    BaselookupComponent.prototype.typeAheadLength;
    /** @type {?} */
    BaselookupComponent.prototype.resultChange;
    /** @type {?} */
    BaselookupComponent.prototype.lookupEvent;
    /** @type {?} */
    BaselookupComponent.prototype.resultValue;
    /** @type {?} */
    BaselookupComponent.prototype.isPanelOpen;
    /** @type {?} */
    BaselookupComponent.prototype.isPanelOpenChange;
    /** @type {?} */
    BaselookupComponent.prototype.globalResource;
    /** @type {?} */
    BaselookupComponent.prototype.visible;
    /** @type {?} */
    BaselookupComponent.prototype.selectable;
    /** @type {?} */
    BaselookupComponent.prototype.removable;
    /** @type {?} */
    BaselookupComponent.prototype.separatorKeysCodes;
    /** @type {?} */
    BaselookupComponent.prototype.lookupCtrl;
    /** @type {?} */
    BaselookupComponent.prototype.filteredOptions;
    /** @type {?} */
    BaselookupComponent.prototype.lookupTypeValues;
    /** @type {?} */
    BaselookupComponent.prototype.lookupModeValues;
    /** @type {?} */
    BaselookupComponent.prototype.chipwidth;
    /** @type {?} */
    BaselookupComponent.prototype.displayValue;
    /** @type {?} */
    BaselookupComponent.prototype.hideTemplateBox;
    /** @type {?} */
    BaselookupComponent.prototype.RowSelectionTypeValues;
    /** @type {?} */
    BaselookupComponent.prototype.gridModeValues;
    /** @type {?} */
    BaselookupComponent.prototype.calcRight;
    /** @type {?} */
    BaselookupComponent.prototype.calcBottom;
    /** @type {?} */
    BaselookupComponent.prototype.showGrid;
    /** @type {?} */
    BaselookupComponent.prototype.templateRef;
    /** @type {?} */
    BaselookupComponent.prototype.gridEventResponse;
    /** @type {?} */
    BaselookupComponent.prototype.gridResponse;
    /** @type {?} */
    BaselookupComponent.prototype.open;
    /** @type {?} */
    BaselookupComponent.prototype.addColumn;
    /** @type {?} */
    BaselookupComponent.prototype.openPanelList;
    /** @type {?} */
    BaselookupComponent.prototype.calcWidth;
    /** @type {?} */
    BaselookupComponent.prototype.chipmouseEnter;
    /** @type {?} */
    BaselookupComponent.prototype.chipmouseLeave;
    /** @type {?} */
    BaselookupComponent.prototype.lookupDisplayFn;
    /** @type {?} */
    BaselookupComponent.prototype.resultLookupDisplayFn;
    /** @type {?} */
    BaselookupComponent.prototype.clearLookup;
    /** @type {?} */
    BaselookupComponent.prototype.rowSelection;
    /** @type {?} */
    BaselookupComponent.prototype.calcGridWidth;
    /**
     * @type {?}
     * @private
     */
    BaselookupComponent.prototype.filterFn;
    /**
     * @type {?}
     * @private
     */
    BaselookupComponent.prototype.config;
    /**
     * @type {?}
     * @private
     */
    BaselookupComponent.prototype.lookupService;
    /**
     * @type {?}
     * @private
     */
    BaselookupComponent.prototype.commonServiceEvent;
    /**
     * @type {?}
     * @private
     */
    BaselookupComponent.prototype.messageService;
    /**
     * @type {?}
     * @private
     */
    BaselookupComponent.prototype.gridService;
}

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/lookup/codelookup/codelookup.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class CodeLookupComponent extends BaseComponent {
    /**
     * @param {?} config
     */
    constructor(config) {
        super();
        this.config = config;
        this.defaulttoolbar = true;
        this.lookupType = ELookupType.SINGLE;
        this.mode = Mode.SELECT;
        this.gridMode = GridMode.MODAl;
        this.typeAheadLength = 0;
        this.lookupEventAction = new EventEmitter();
        this.resultChange = new EventEmitter();
        this.isPanelOpen = false;
        this.registerOnChangeFn = (/**
         * @param {?} val
         * @return {?}
         */
        (val) => { this.result = val; });
        this.registerOnTouchFn = (/**
         * @return {?}
         */
        () => { });
        this.displayFn = (/**
         * @param {?} code
         * @return {?}
         */
        (code) => {
            if (code && (code.shortCode || code.desc)) {
                return code.shortCode + ' ' + code.desc;
            }
            else {
                return '';
            }
        });
        this.lookupEvent = (/**
         * @param {?} action
         * @return {?}
         */
        (action) => {
            switch (action) {
                case EAction.ADD:
                    this.registerOnChangeFn(this.result);
                    break;
                case EAction.REMOVE:
                    this.registerOnChangeFn(this.result);
                    break;
                case EAction.NOSELECTEDROW:
                    this.isPanelOpen = !this.isPanelOpen;
                    setTimeout((/**
                     * @return {?}
                     */
                    () => { this.isPanelOpen = false; }));
                    break;
                default:
                    break;
            }
            this.lookupEventAction.emit(action);
        });
        this.clearLookup = (/**
         * @return {?}
         */
        () => {
            switch (this.lookupType) {
                case ELookupType.SINGLE:
                    this.result = (/** @type {?} */ ({}));
                    break;
                case ELookupType.MULTI:
                    this.result = [];
                    break;
            }
            this.codeLookRef.clearLookup();
            this.lookupEventAction.emit(EAction.CLEAR);
        });
    }
    /**
     * @return {?}
     */
    get result() {
        return this.resultValue;
    }
    /**
     * @param {?} val
     * @return {?}
     */
    set result(val) {
        this.resultValue = val;
        this.resultChange.emit(this.resultValue);
        // this.registerOnChangeFn(this.resultValue);
    }
    /**
     * @return {?}
     */
    ngOnChange() {
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        if (this.config.configservice.Settings && this.config.configservice.Settings.typeaheadOthers) {
            this.typeAheadLength = parseInt(this.config.configservice.Settings.typeaheadOthers);
        }
        if (this.lookupType === ELookupType.SINGLE) {
            this.defaulttoolbar = false;
        }
    }
    /**
     * @param {?} val
     * @return {?}
     */
    writeValue(val) {
        // this.resultValue = val;
        this.result = val;
    }
    /**
     * @return {?}
     */
    ngOnDestroy() {
        this.codeRequest = null;
    }
    /**
     * @param {?} fn
     * @return {?}
     */
    registerOnChange(fn) {
        this.registerOnChangeFn = fn;
    }
    /**
     * @param {?} fn
     * @return {?}
     */
    registerOnTouched(fn) {
        this.registerOnTouchFn = fn;
    }
    /**
     * @param {?} boolV
     * @return {?}
     */
    setDisabledState(boolV) {
        this.disabled = boolV;
    }
}
CodeLookupComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-claims-code-lookup',
                template: "<dxc-claims-baselookup #coderef [id]=\"id\" [lookuptype]=\"lookupType\" [mode]=\"mode\" [label]=\"label\" [key]=\"key\"\r\n  [required]=\"required\" [(result)]=\"result\" [gridmode]=\"gridMode\" [sourcerequest]=\"codeRequest\"\r\n  [(isPanelOpen)]=\"isPanelOpen\" [resourcerequest]=\"resourceRequest\" (lookupEvent)=\"lookupEvent($event)\"\r\n  [typeaheadlength]=\"typeAheadLength\" [gridstaterequest]=\"gridStateRequest\" [removeiconarialabel]=\"removeiconarialabel\"\r\n   [allowServerFilter]=\"allowServerFilter\"\r\n  [displayfn]=\"displayFn\" node=\"codes\" [disabled]=\"disabled\" [defaulttoolbar]=\"defaulttoolbar\">\r\n</dxc-claims-baselookup>\r\n",
                providers: [{
                        provide: NG_VALUE_ACCESSOR,
                        useExisting: forwardRef((/**
                         * @return {?}
                         */
                        () => CodeLookupComponent)),
                        multi: true
                    }],
                styles: [""]
            }] }
];
/** @nocollapse */
CodeLookupComponent.ctorParameters = () => [
    { type: ConfigurationsetupService }
];
CodeLookupComponent.propDecorators = {
    codeLookRef: [{ type: ViewChild, args: ['coderef', { static: false },] }],
    id: [{ type: Input, args: ['id',] }],
    lookupType: [{ type: Input, args: ['lookuptype',] }],
    mode: [{ type: Input, args: ['mode',] }],
    gridMode: [{ type: Input, args: ['gridmode',] }],
    label: [{ type: Input, args: ['label',] }],
    removeiconarialabel: [{ type: Input, args: ['removeiconarialabel',] }],
    key: [{ type: Input, args: ['key',] }],
    required: [{ type: Input, args: ['isrequired',] }],
    allowServerFilter: [{ type: Input, args: ['allowServerFilter',] }],
    codeRequest: [{ type: Input, args: ['sourcerequest',] }],
    gridStateRequest: [{ type: Input, args: ['gridstaterequest',] }],
    resourceRequest: [{ type: Input, args: ['resourcerequest',] }],
    disabled: [{ type: Input, args: ['disabled',] }],
    typeAheadLength: [{ type: Input, args: ['typeaheadlength',] }],
    lookupEventAction: [{ type: Output, args: ['lookupeventaction',] }],
    resultChange: [{ type: Output }],
    result: [{ type: Input }]
};
if (false) {
    /** @type {?} */
    CodeLookupComponent.prototype.resultValue;
    /** @type {?} */
    CodeLookupComponent.prototype.defaulttoolbar;
    /** @type {?} */
    CodeLookupComponent.prototype.codeLookRef;
    /** @type {?} */
    CodeLookupComponent.prototype.id;
    /** @type {?} */
    CodeLookupComponent.prototype.lookupType;
    /** @type {?} */
    CodeLookupComponent.prototype.mode;
    /** @type {?} */
    CodeLookupComponent.prototype.gridMode;
    /** @type {?} */
    CodeLookupComponent.prototype.label;
    /** @type {?} */
    CodeLookupComponent.prototype.removeiconarialabel;
    /** @type {?} */
    CodeLookupComponent.prototype.key;
    /** @type {?} */
    CodeLookupComponent.prototype.required;
    /** @type {?} */
    CodeLookupComponent.prototype.allowServerFilter;
    /** @type {?} */
    CodeLookupComponent.prototype.codeRequest;
    /** @type {?} */
    CodeLookupComponent.prototype.gridStateRequest;
    /** @type {?} */
    CodeLookupComponent.prototype.resourceRequest;
    /** @type {?} */
    CodeLookupComponent.prototype.disabled;
    /** @type {?} */
    CodeLookupComponent.prototype.typeAheadLength;
    /** @type {?} */
    CodeLookupComponent.prototype.lookupEventAction;
    /** @type {?} */
    CodeLookupComponent.prototype.resultChange;
    /** @type {?} */
    CodeLookupComponent.prototype.isPanelOpen;
    /** @type {?} */
    CodeLookupComponent.prototype.registerOnChangeFn;
    /** @type {?} */
    CodeLookupComponent.prototype.registerOnTouchFn;
    /** @type {?} */
    CodeLookupComponent.prototype.displayFn;
    /** @type {?} */
    CodeLookupComponent.prototype.lookupEvent;
    /** @type {?} */
    CodeLookupComponent.prototype.clearLookup;
    /**
     * @type {?}
     * @private
     */
    CodeLookupComponent.prototype.config;
}

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/lookup/crudlookup/crudlookup.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class CrudLookupComponent extends BaseComponent {
    /**
     * @param {?} config
     */
    constructor(config) {
        super();
        this.config = config;
        this.defaulttoolbar = true;
        this.lookupType = ELookupType.SINGLE;
        this.mode = Mode.SELECT;
        this.gridMode = GridMode.MODAl;
        this.resultChange = new EventEmitter();
        this.isPanelOpen = false;
        this.registerOnChangeFn = (/**
         * @param {?} val
         * @return {?}
         */
        (val) => { this.result = val; });
        this.registerOnTouchFn = (/**
         * @return {?}
         */
        () => { });
        this.displayFn = (/**
         * @param {?} code
         * @return {?}
         */
        (code) => {
            if (code && (code.shortCode || code.desc)) {
                return code.shortCode + ' ' + code.desc;
            }
            else {
                return '';
            }
        });
        this.lookupEvent = (/**
         * @param {?} action
         * @return {?}
         */
        (action) => {
            switch (action) {
                case EAction.ADD:
                    this.registerOnChangeFn(this.result);
                    break;
                case EAction.REMOVE:
                    this.registerOnChangeFn(this.result);
                    break;
                case EAction.NOSELECTEDROW:
                    this.isPanelOpen = !this.isPanelOpen;
                    setTimeout((/**
                     * @return {?}
                     */
                    () => { this.isPanelOpen = false; }));
                    break;
                default:
                    break;
            }
        });
    }
    /**
     * @return {?}
     */
    get result() {
        return this.resultValue;
    }
    /**
     * @param {?} val
     * @return {?}
     */
    set result(val) {
        this.resultValue = val;
        this.resultChange.emit(this.resultValue);
    }
    /**
     * @return {?}
     */
    ngOnChange() {
    }
    /**
     * @return {?}
     */
    ngOnInit() {
    }
    /**
     * @param {?} val
     * @return {?}
     */
    writeValue(val) {
        this.resultValue = val;
    }
    /**
     * @return {?}
     */
    ngOnDestroy() {
    }
    /**
     * @param {?} fn
     * @return {?}
     */
    registerOnChange(fn) {
        this.registerOnChangeFn = fn;
    }
    /**
     * @param {?} fn
     * @return {?}
     */
    registerOnTouched(fn) {
        this.registerOnTouchFn = fn;
    }
    /**
     * @param {?} boolV
     * @return {?}
     */
    setDisabledState(boolV) {
        this.disabled = boolV;
    }
}
CrudLookupComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-claims-crud-lookup',
                template: "<dxc-claims-baselookup  #coderef [id]=\"id\" [lookuptype]=\"lookupType\" [mode]=\"mode\" [label]=\"label\" [key]=\"key\"\r\n  [required]=\"required\" [(result)]=\"result\" [gridmode]=\"gridMode\" (lookupEvent)=\"lookupEvent($event)\"\r\n  [addrequired]=\"addrequired\" [minimumColumns]=\"minimumColumns\" [maximumColumns]=\"maximumColumns\"\r\n  [removeiconarialabel]=\"removeiconarialabel\" [autosearchrequired]=\"autosearchrequired\"\r\n  [displayfn]=\"displayFn\" [disabled]=\"disabled\">\r\n</dxc-claims-baselookup>\r\n",
                providers: [{
                        provide: NG_VALUE_ACCESSOR,
                        useExisting: forwardRef((/**
                         * @return {?}
                         */
                        () => CrudLookupComponent)),
                        multi: true
                    }],
                styles: [""]
            }] }
];
/** @nocollapse */
CrudLookupComponent.ctorParameters = () => [
    { type: ConfigurationsetupService }
];
CrudLookupComponent.propDecorators = {
    appFoo: [{ type: ViewChild, args: ['appFoo', { static: false },] }],
    id: [{ type: Input, args: ['id',] }],
    lookupType: [{ type: Input, args: ['lookuptype',] }],
    mode: [{ type: Input, args: ['mode',] }],
    gridMode: [{ type: Input, args: ['gridmode',] }],
    label: [{ type: Input, args: ['label',] }],
    removeiconarialabel: [{ type: Input, args: ['removeiconarialabel',] }],
    addrequired: [{ type: Input, args: ['addrequired',] }],
    autosearchrequired: [{ type: Input, args: ['autosearchrequired',] }],
    minimumColumns: [{ type: Input, args: ['minimumColumns',] }],
    maximumColumns: [{ type: Input, args: ['maximumColumns',] }],
    key: [{ type: Input, args: ['key',] }],
    required: [{ type: Input, args: ['isrequired',] }],
    disabled: [{ type: Input, args: ['disabled',] }],
    resultChange: [{ type: Output }],
    result: [{ type: Input }]
};
if (false) {
    /** @type {?} */
    CrudLookupComponent.prototype.resultValue;
    /** @type {?} */
    CrudLookupComponent.prototype.defaulttoolbar;
    /** @type {?} */
    CrudLookupComponent.prototype.appFoo;
    /** @type {?} */
    CrudLookupComponent.prototype.id;
    /** @type {?} */
    CrudLookupComponent.prototype.lookupType;
    /** @type {?} */
    CrudLookupComponent.prototype.mode;
    /** @type {?} */
    CrudLookupComponent.prototype.gridMode;
    /** @type {?} */
    CrudLookupComponent.prototype.label;
    /** @type {?} */
    CrudLookupComponent.prototype.removeiconarialabel;
    /** @type {?} */
    CrudLookupComponent.prototype.addrequired;
    /** @type {?} */
    CrudLookupComponent.prototype.autosearchrequired;
    /** @type {?} */
    CrudLookupComponent.prototype.minimumColumns;
    /** @type {?} */
    CrudLookupComponent.prototype.maximumColumns;
    /** @type {?} */
    CrudLookupComponent.prototype.key;
    /** @type {?} */
    CrudLookupComponent.prototype.required;
    /** @type {?} */
    CrudLookupComponent.prototype.disabled;
    /** @type {?} */
    CrudLookupComponent.prototype.resultChange;
    /** @type {?} */
    CrudLookupComponent.prototype.isPanelOpen;
    /** @type {?} */
    CrudLookupComponent.prototype.registerOnChangeFn;
    /** @type {?} */
    CrudLookupComponent.prototype.registerOnTouchFn;
    /** @type {?} */
    CrudLookupComponent.prototype.displayFn;
    /** @type {?} */
    CrudLookupComponent.prototype.lookupEvent;
    /**
     * @type {?}
     * @private
     */
    CrudLookupComponent.prototype.config;
}

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/lookup/userlookup/userlookup.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class UserLookupComponent extends BaseComponent {
    /**
     * @param {?} commonServiceEvent
     * @param {?} lookupService
     * @param {?} messageService
     */
    constructor(commonServiceEvent, lookupService, messageService) {
        super();
        this.commonServiceEvent = commonServiceEvent;
        this.lookupService = lookupService;
        this.messageService = messageService;
        this.lookupType = ELookupType.MULTI;
        this.mode = Mode.GRID;
        this.gridMode = GridMode.MODAl;
        this.userlookupoptions = [EUserLookupOptions.MyUsers, EUserLookupOptions.Users, EUserLookupOptions.Groups];
        this.resultChange = new EventEmitter();
        this.lookupTypeValues = ELookupType;
        this.selectedIndex = 0;
        this.allowMyUsers = false;
        this.allowUsers = false;
        this.allowGroups = false;
        this.gridId = '';
        this.rowIdentity = '';
        this.enableQuickLookup = false;
        this.registerOnChangeFn = (/**
         * @param {?} value
         * @return {?}
         */
        (value) => { });
        this.registerOnTouchFn = (/**
         * @return {?}
         */
        () => { });
        this.lookupEvent = (/**
         * @param {?} value
         * @return {?}
         */
        (value) => {
            switch (value) {
                case EAction.ADD:
                    this.registerOnChangeFn(this.result);
                    break;
                case EAction.REMOVE:
                    this.registerOnChangeFn(this.result);
                    break;
                case EAction.NOSELECTEDROW:
                    switch (this.selectedTab) {
                        case EUserLookupOptions.MyUsers:
                        case EUserLookupOptions.Users:
                            this.messageService.Error(this.resources.usersselectionerror.description);
                            break;
                        case EUserLookupOptions.Groups:
                            this.messageService.Error(this.resources.groupsselectionerror.description);
                            break;
                    }
                    break;
                case EAction.PANELOPEN:
                    this.selectedIndex = 0;
                    break;
            }
        });
        this.getMyUsersList = (/**
         * @return {?}
         */
        () => {
            this.gridStateRequest = this.userGridStateRequest;
            this.gridId = "myusersgrid";
            this.rowIdentity = "users";
            this.gridRequest = this.myUserGridRequest;
            this.selectedTab = EUserLookupOptions.MyUsers;
        });
        this.getUsersList = (/**
         * @return {?}
         */
        () => {
            this.gridStateRequest = this.userGridStateRequest;
            this.gridId = "usersgrid";
            this.rowIdentity = "users";
            this.gridRequest = this.userGridRequest;
            this.selectedTab = EUserLookupOptions.Users;
        });
        this.getGroupsList = (/**
         * @return {?}
         */
        () => {
            this.gridStateRequest = this.groupGridStateRequest;
            this.gridId = "groupsgrid";
            this.rowIdentity = "groups";
            this.gridRequest = this.groupGridRequest;
            this.selectedTab = EUserLookupOptions.Groups;
        });
        this.tabSelection = (/**
         * @param {?} tabInfo
         * @return {?}
         */
        (tabInfo) => {
            if (tabInfo && tabInfo.tab) {
                /** @type {?} */
                let tabLabel = tabInfo.tab.textLabel;
                this.baseLookup.showGrid = false;
                switch (tabLabel) {
                    case EUserLookupOptions.MyUsers:
                        this.getMyUsersList();
                        break;
                    case EUserLookupOptions.Users:
                        this.getUsersList();
                        break;
                    case EUserLookupOptions.Groups:
                        this.getGroupsList();
                        break;
                }
                this.selectedIndex = tabInfo.index;
                setTimeout((/**
                 * @return {?}
                 */
                () => { this.baseLookup.showGrid = true; }));
                //this.baseLookup.reloadLookupGrid();
            }
        });
        this.gridEventResponse = (/**
         * @param {?} ev
         * @return {?}
         */
        (ev) => {
            /** @type {?} */
            let returnValue = false;
            switch (ev.eventtype) {
                case EventType.CLICK:
                    if (ev.cell && ev.cell.colId == 'isFavorite') {
                        /** @type {?} */
                        const row = ev.data;
                        if (row && row._options && row._options.links) {
                            /** @type {?} */
                            let link = row._options.links.filter((/**
                             * @param {?} x
                             * @return {?}
                             */
                            (x) => (x.rel && x.rel.toLowerCase() === 'update' && x.method && x.method.toLowerCase() === 'patch')));
                            if (link.length > 0) {
                                /** @type {?} */
                                let request = {
                                    url: link[0].href,
                                    methodtype: EMethod.PATCH,
                                    body: {
                                        IsFavorite: row.isFavorite
                                    }
                                };
                                this.lookupService.updateFavoriteUser(request).subscribe((/**
                                 * @param {?} response
                                 * @return {?}
                                 */
                                (response) => {
                                    if (this.selectedTab == EUserLookupOptions.MyUsers) {
                                        this.baseLookup.showGrid = false;
                                        returnValue = false;
                                        setTimeout((/**
                                         * @return {?}
                                         */
                                        () => { this.baseLookup.showGrid = true; }), 100);
                                    }
                                }));
                            }
                        }
                    }
                    else {
                        returnValue = true;
                    }
                    break;
                default:
                    returnValue = true;
                    break;
            }
            return returnValue;
        });
        this.displayFn = (/**
         * @param {?} user
         * @return {?}
         */
        (user) => {
            if (user && user.name) {
                return user.name;
            }
            else {
                return '';
            }
        });
        this.setResult = (/**
         * @param {?} val
         * @param {?} baseResult
         * @return {?}
         */
        (val, baseResult) => {
            /** @type {?} */
            var resultValues = [];
            switch (this.lookupType) {
                case ELookupType.MULTI:
                    if (!this.resultValue || (baseResult == null || baseResult.length == 0)) {
                        this.resultValue = [];
                    }
                    if (val.constructor === Array) {
                        val.forEach((/**
                         * @param {?} element
                         * @return {?}
                         */
                        element => {
                            /** @type {?} */
                            const filteredValue = this.resultValue.filter((/**
                             * @param {?} x
                             * @return {?}
                             */
                            (x) => (x.id === element.id && (x.type != null && element.type != null && x.type.toLowerCase() === element.type.toLowerCase()))));
                            if (filteredValue == null || (filteredValue != null && filteredValue.length === 0) && element != null && element.id > 0) {
                                resultValues.push(element);
                            }
                        }));
                    }
                    else {
                        /** @type {?} */
                        const filteredValue = this.resultValue.filter((/**
                         * @param {?} x
                         * @return {?}
                         */
                        (x) => (x.id === val.id && x.type === val.type)));
                        if (!filteredValue && val.id > 0) {
                            resultValues.push(val);
                        }
                    }
                    break;
                default:
                    resultValues = val != null && val.id > 0 ? val : { id: 0, groupId: 0, name: '' };
                    break;
            }
            return resultValues;
        });
    }
    ;
    /**
     * @return {?}
     */
    get result() {
        return this.resultValue;
    }
    /**
     * @param {?} val
     * @return {?}
     */
    set result(val) {
        this.resultValue = val;
        this.resultChange.emit(this.resultValue);
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        this.UpdateLookupOptions();
        this.GetLookupResources();
    }
    /**
     * @param {?} val
     * @return {?}
     */
    writeValue(val) {
        if (val)
            this.resultValue = val;
        else
            this.resultValue = this.lookupType === ELookupType.MULTI ? [] : {};
    }
    /**
     * @param {?} fn
     * @return {?}
     */
    registerOnChange(fn) {
        this.registerOnChangeFn = fn;
    }
    /**
     * @param {?} fn
     * @return {?}
     */
    registerOnTouched(fn) {
        this.registerOnTouchFn = fn;
    }
    /**
     * @param {?} value
     * @return {?}
     */
    setDisabledState(value) {
        this.disabled = value;
    }
    /**
     * @private
     * @return {?}
     */
    UpdateLookupOptions() {
        this.userlookupoptions.forEach((/**
         * @param {?} option
         * @return {?}
         */
        option => {
            switch (option) {
                case EUserLookupOptions.MyUsers:
                    this.allowMyUsers = true;
                    break;
                case EUserLookupOptions.Users:
                    this.allowUsers = true;
                    break;
                case EUserLookupOptions.Groups:
                    this.allowGroups = true;
                    break;
            }
        }));
        if (this.userlookupoptions.indexOf(EUserLookupOptions.MyUsers) >= 0)
            this.getMyUsersList();
        else if (this.userlookupoptions.indexOf(EUserLookupOptions.Users) >= 0)
            this.getUsersList();
        else if (this.userlookupoptions.indexOf(EUserLookupOptions.Groups) >= 0)
            this.getGroupsList();
        this.selectedIndex = 0;
        if (this.userGridRequest) {
            this.enableQuickLookup = true;
            this.quickLookupRequest = this.userGridRequest;
        }
    }
    /**
     * @private
     * @return {?}
     */
    GetLookupResources() {
        this.lookupService.getResource(this.lookupResourceRequest).subscribe((/**
         * @param {?} resource
         * @return {?}
         */
        (resource) => {
            if (resource && resource._embedded && resource._embedded.pageResources)
                this.resources = resource._embedded.pageResources;
        }));
    }
}
UserLookupComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-claims-user-lookup',
                template: "<dxc-claims-baselookup [id]=\"gridId\" [lookuptype]=\"lookupType\" (lookupEvent)=\"lookupEvent($event)\"\r\n  [customtoolbar]=\"true\" [mode]=\"mode\" [label]=\"label\" [key]=\"key\" [required]=\"required\" [(result)]=\"result\"\r\n  [gridmode]=\"gridMode\" [removeiconarialabel]=\"removeiconarialabel\" [sourcerequest]=\"gridRequest\" [gridstaterequest]=\"gridStateRequest\"\r\n  [defaulttoolbar]=\"lookupType === lookupTypeValues.SINGLE ? false : true\" [enablequicklookup]=\"enableQuickLookup\"\r\n  [quicklookuprequest]=\"quickLookupRequest\" [setSelectionResult]=\"setResult\" [disabled]=\"disabled\" [node]=\"rowIdentity\"\r\n  [lookupGridEvent]=\"gridEventResponse\" [resourcerequest]=\"resourceRequest\" [displayfn]=\"displayFn\" #baseLookup>\r\n  <ng-container content=\"toolbar\">\r\n    <mat-tab-group animationDuration=\"900ms\" class=\"hidden-tab-content tabs-holder\" [(selectedIndex)]=\"selectedIndex\"\r\n      (selectedTabChange)=\"tabSelection($event)\">\r\n      <mat-tab *ngFor=\"let userlookupoption of userlookupoptions;\" [label]=\"userlookupoption\">\r\n        <ng-template *ngIf=\"userlookupoption == 0\" mat-tab-label>\r\n          <mat-icon style=\"margin-right: 10px;\">emoji_people</mat-icon>\r\n          <span>{{resources?.lblMyUsers.description}}</span>\r\n        </ng-template>\r\n        <ng-template *ngIf=\"userlookupoption == 1\" mat-tab-label>\r\n          <mat-icon style=\"margin-right: 10px;\">person</mat-icon>\r\n          <span>{{resources?.lblUsers.description}}</span>\r\n        </ng-template>\r\n        <ng-template *ngIf=\"userlookupoption == 2\" mat-tab-label>\r\n          <mat-icon style=\"margin-right: 10px;\">group</mat-icon>\r\n          <span>{{resources?.lblGroups.description}}</span>\r\n        </ng-template>\r\n      </mat-tab>\r\n    </mat-tab-group>\r\n  </ng-container>\r\n</dxc-claims-baselookup>\r\n",
                encapsulation: ViewEncapsulation.None,
                providers: [{
                        provide: NG_VALUE_ACCESSOR,
                        useExisting: forwardRef((/**
                         * @return {?}
                         */
                        () => UserLookupComponent)),
                        multi: true,
                    }],
                styles: [".hidden-tab-content .mat-tab-body{height:0!important;overflow:hidden!important;display:none!important;min-height:0!important}.tabs-holder .mat-ink-bar{min-width:160px}"]
            }] }
];
/** @nocollapse */
UserLookupComponent.ctorParameters = () => [
    { type: GridHelper },
    { type: LookupService },
    { type: MessageService }
];
UserLookupComponent.propDecorators = {
    baseLookup: [{ type: ViewChild, args: ['baseLookup', { static: false },] }],
    id: [{ type: Input, args: ['id',] }],
    lookupType: [{ type: Input, args: ['lookuptype',] }],
    mode: [{ type: Input, args: ['mode',] }],
    gridMode: [{ type: Input, args: ['gridmode',] }],
    label: [{ type: Input, args: ['label',] }],
    removeiconarialabel: [{ type: Input, args: ['removeiconarialabel',] }],
    key: [{ type: Input, args: ['key',] }],
    required: [{ type: Input, args: ['isrequired',] }],
    myUserGridRequest: [{ type: Input, args: ['myusergridrequest',] }],
    userGridRequest: [{ type: Input, args: ['usergridrequest',] }],
    groupGridRequest: [{ type: Input, args: ['groupgridrequest',] }],
    userGridStateRequest: [{ type: Input, args: ['usergridstaterequest',] }],
    groupGridStateRequest: [{ type: Input, args: ['groupgridstaterequest',] }],
    resourceRequest: [{ type: Input, args: ['resourcerequest',] }],
    lookupResourceRequest: [{ type: Input, args: ['lookupresourcerequest',] }],
    disabled: [{ type: Input, args: ['disabled',] }],
    userlookupoptions: [{ type: Input, args: ['userlookupoptions',] }],
    resultChange: [{ type: Output }],
    result: [{ type: Input }]
};
if (false) {
    /** @type {?} */
    UserLookupComponent.prototype.baseLookup;
    /** @type {?} */
    UserLookupComponent.prototype.id;
    /** @type {?} */
    UserLookupComponent.prototype.lookupType;
    /** @type {?} */
    UserLookupComponent.prototype.mode;
    /** @type {?} */
    UserLookupComponent.prototype.gridMode;
    /** @type {?} */
    UserLookupComponent.prototype.label;
    /** @type {?} */
    UserLookupComponent.prototype.removeiconarialabel;
    /** @type {?} */
    UserLookupComponent.prototype.key;
    /** @type {?} */
    UserLookupComponent.prototype.required;
    /** @type {?} */
    UserLookupComponent.prototype.myUserGridRequest;
    /** @type {?} */
    UserLookupComponent.prototype.userGridRequest;
    /** @type {?} */
    UserLookupComponent.prototype.groupGridRequest;
    /** @type {?} */
    UserLookupComponent.prototype.userGridStateRequest;
    /** @type {?} */
    UserLookupComponent.prototype.groupGridStateRequest;
    /** @type {?} */
    UserLookupComponent.prototype.resourceRequest;
    /** @type {?} */
    UserLookupComponent.prototype.lookupResourceRequest;
    /** @type {?} */
    UserLookupComponent.prototype.disabled;
    /** @type {?} */
    UserLookupComponent.prototype.userlookupoptions;
    /** @type {?} */
    UserLookupComponent.prototype.resultChange;
    /** @type {?} */
    UserLookupComponent.prototype.resultValue;
    /** @type {?} */
    UserLookupComponent.prototype.lookupTypeValues;
    /** @type {?} */
    UserLookupComponent.prototype.selectedIndex;
    /** @type {?} */
    UserLookupComponent.prototype.selectedTab;
    /** @type {?} */
    UserLookupComponent.prototype.allowMyUsers;
    /** @type {?} */
    UserLookupComponent.prototype.allowUsers;
    /** @type {?} */
    UserLookupComponent.prototype.allowGroups;
    /** @type {?} */
    UserLookupComponent.prototype.gridRequest;
    /** @type {?} */
    UserLookupComponent.prototype.gridStateRequest;
    /** @type {?} */
    UserLookupComponent.prototype.gridId;
    /** @type {?} */
    UserLookupComponent.prototype.rowIdentity;
    /** @type {?} */
    UserLookupComponent.prototype.resources;
    /** @type {?} */
    UserLookupComponent.prototype.quickLookupRequest;
    /** @type {?} */
    UserLookupComponent.prototype.enableQuickLookup;
    /** @type {?} */
    UserLookupComponent.prototype.registerOnChangeFn;
    /** @type {?} */
    UserLookupComponent.prototype.registerOnTouchFn;
    /** @type {?} */
    UserLookupComponent.prototype.lookupEvent;
    /** @type {?} */
    UserLookupComponent.prototype.getMyUsersList;
    /** @type {?} */
    UserLookupComponent.prototype.getUsersList;
    /** @type {?} */
    UserLookupComponent.prototype.getGroupsList;
    /** @type {?} */
    UserLookupComponent.prototype.tabSelection;
    /** @type {?} */
    UserLookupComponent.prototype.gridEventResponse;
    /** @type {?} */
    UserLookupComponent.prototype.displayFn;
    /** @type {?} */
    UserLookupComponent.prototype.setResult;
    /**
     * @type {?}
     * @private
     */
    UserLookupComponent.prototype.commonServiceEvent;
    /**
     * @type {?}
     * @private
     */
    UserLookupComponent.prototype.lookupService;
    /**
     * @type {?}
     * @private
     */
    UserLookupComponent.prototype.messageService;
    /* Skipping unhandled member: ;*/
}

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/lookup/orghlookup/orghlookup.service.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class OrghlookupService {
    /**
     * @param {?} config
     * @param {?} serviceRequest
     */
    constructor(config, serviceRequest) {
        this.config = config;
        this.serviceRequest = serviceRequest;
    }
    /**
     * @param {?} request
     * @return {?}
     */
    multiLingualResource(request) {
        return this.serviceRequest.get(request.url, request.params);
    }
}
OrghlookupService.decorators = [
    { type: Injectable, args: [{
                providedIn: 'root'
            },] }
];
/** @nocollapse */
OrghlookupService.ctorParameters = () => [
    { type: ConfigurationsetupService },
    { type: HttpcallService }
];
/** @nocollapse */ OrghlookupService.ngInjectableDef = ɵɵdefineInjectable({ factory: function OrghlookupService_Factory() { return new OrghlookupService(ɵɵinject(ConfigurationsetupService), ɵɵinject(HttpcallService)); }, token: OrghlookupService, providedIn: "root" });
if (false) {
    /**
     * @type {?}
     * @private
     */
    OrghlookupService.prototype.config;
    /**
     * @type {?}
     * @private
     */
    OrghlookupService.prototype.serviceRequest;
}

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/lookup/orghlookup/orghlookup-search/orghlookup-search.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
/** @type {?} */
const ResourceRequest = {
    url: '',
    methodtype: EMethod.GET
};
/** @type {?} */
const GridStateRequest = {
    url: baseCodesPath.replace('{codetable}', 'DOCUMENT_TYPE'),
    methodtype: EMethod.GET,
    params: new HttpParams()
        .set('gridId', 'codelookuptext1')
        .set('start', '0')
};
/** @type {?} */
const stateCodeRequest = {
    url: '',
    methodtype: EMethod.GET,
};
/** @enum {number} */
const SEARCHEVENT = {
    DEFAULTLEVEl: 0,
    SPECIFICBRANCH: 1,
};
SEARCHEVENT[SEARCHEVENT.DEFAULTLEVEl] = 'DEFAULTLEVEl';
SEARCHEVENT[SEARCHEVENT.SPECIFICBRANCH] = 'SPECIFICBRANCH';
class OrghlookupSearchComponent {
    /**
     * @param {?} config
     */
    constructor(config) {
        this.config = config;
        this.textSearchValue = '';
        this.searchSpecificBranchValue = false;
        this.sChkFilterValue = false;
        this.orghLevelSearchValue = 0;
        this.orghCityValue = '';
        this.stateValue = { id: 0, desc: '', shortCode: '', table: '' };
        this.orghZipCodeValue = '';
        this.lookupType = ELookupType;
        this.lookupModeType = Mode;
        this.GridModeValues = GridMode;
        this.clonedNextDisabled = true;
        this.clonedThroughDisabled = true;
        this.disableCloneThrough = true;
        this.gridStateRequest = GridStateRequest;
        this.stateCodeRequest = stateCodeRequest;
        this.resourceRequest = ResourceRequest;
        this.defaultParamsConfiguration = new HttpParams();
        this.searchSpecificBranchDisabled = false;
        this.defaultOrghLevelDisabled = false;
        this.orghLevelSearchDisabled = false;
        this.searchClick = new EventEmitter();
        this.searchMainClick = new EventEmitter();
        this.escapeClose = new EventEmitter();
        this.searchSpecificBranchChange = new EventEmitter();
        this.sChkFilterChange = new EventEmitter();
        this.orghLevelSearchChange = new EventEmitter();
        this.textSearchChange = new EventEmitter();
        this.orghCityChange = new EventEmitter();
        this.stateChange = new EventEmitter();
        this.orghZipCodeChange = new EventEmitter();
        this.defaultOrghLevelChange = new EventEmitter();
        this.clonetoNext = (/**
         * @return {?}
         */
        () => {
        });
        this.controlEvent = (/**
         * @param {?} controlName
         * @param {?} value
         * @return {?}
         */
        (controlName, value) => {
            switch (controlName.toLowerCase()) {
                case 'searchspecificbranch':
                    this.searchClick.emit(SEARCHEVENT.SPECIFICBRANCH);
                    break;
                case 'defaultorghlevel':
                    this.defaultOrghLevel = value;
                    this.orghLevelSearch = value;
                    this.searchClick.emit(SEARCHEVENT.DEFAULTLEVEl);
                    break;
                default:
                    break;
            }
        });
        this.orghLevelSearchFn = (/**
         * @param {?} value
         * @return {?}
         */
        (value) => {
            this.orghLevelSearch = value;
        });
        this.cloneThroughLevel = (/**
         * @return {?}
         */
        () => {
        });
        this.resetSearch = (/**
         * @return {?}
         */
        () => {
            this.orghCity = '';
            this.orghZipCode = '';
            this.textSearch = '';
            /** @type {?} */
            const defaultlevelCode = this.defaultParamsConfiguration.get('defaultlevel') !== null ?
                this.defaultParamsConfiguration.get('defaultlevel') : '';
            for (let i = 0; i < this.orghLevel.length; i++) {
                /** @type {?} */
                const l = this.orghLevel[i];
                if (defaultlevelCode.toLowerCase() === l.shortCode.toLowerCase()) {
                    this.defaultOrghLevel = l.value;
                    break;
                }
            }
            /** @type {?} */
            const allowedlevelCode = this.defaultParamsConfiguration.get('allowedlevel') !== null ?
                this.defaultParamsConfiguration.get('allowedlevel') : 'DT';
            // tslint:disable-next-line: prefer-for-of
            for (let i = 0; i < this.orghLevel.length; i++) {
                /** @type {?} */
                const l = this.orghLevel[i];
                if (allowedlevelCode.toLowerCase() === l.shortCode.toLowerCase()) {
                    //this.allowedlevel = l.value;
                }
            }
            this.stateValue = { id: 0, desc: '', shortCode: '', table: '' };
            // this.effdatefilter = false;
            //this.searchSpecificBranch = false;
        });
        /** @type {?} */
        let url = '';
        /** @type {?} */
        let server = '';
        server = this.config.getServer(ServiceRequest.CODESERVER, this.config.configservice);
        url = server + '/' + baseCodesPath.replace('{codetable}', 'states');
        this.stateCodeRequest.url = url;
        url = '';
        server = this.config.getServer(ServiceRequest.RESOURCESERVER, this.config.configservice);
        url = server
            + '/' + baseGridStatePath.replace('{gridid}', 'codelookuptextnew');
        this.gridStateRequest.url = url;
        url = '';
        server = this.config.getServer(ServiceRequest.RESOURCESERVER, this.config.configservice);
        url = server
            + '/' + baseResourcePath.replace('{pageid}', '9112');
        this.resourceRequest.url = url;
    }
    /**
     * @return {?}
     */
    get searchSpecificBranch() {
        return this.searchSpecificBranchValue;
    }
    /**
     * @param {?} value
     * @return {?}
     */
    set searchSpecificBranch(value) {
        this.searchSpecificBranchValue = value;
        this.searchSpecificBranchChange.emit(value);
    }
    /**
     * @return {?}
     */
    get sChkFilter() {
        return this.sChkFilterValue;
    }
    /**
     * @param {?} value
     * @return {?}
     */
    set sChkFilter(value) {
        this.sChkFilterValue = value;
        this.sChkFilterChange.emit(value);
    }
    /**
     * @return {?}
     */
    get orghLevelSearch() {
        return this.orghLevelSearchValue;
    }
    /**
     * @param {?} value
     * @return {?}
     */
    set orghLevelSearch(value) {
        this.orghLevelSearchValue = value;
        this.orghLevelSearchChange.emit(value);
    }
    /**
     * @return {?}
     */
    get textSearch() {
        return this.textSearchValue;
    }
    /**
     * @param {?} value
     * @return {?}
     */
    set textSearch(value) {
        this.textSearchValue = value;
        this.textSearchChange.emit(value);
    }
    /**
     * @return {?}
     */
    get orghCity() {
        return this.orghCityValue;
    }
    /**
     * @param {?} value
     * @return {?}
     */
    set orghCity(value) {
        this.orghCityValue = value;
        this.orghCityChange.emit(value);
    }
    /**
     * @return {?}
     */
    get state() {
        return this.stateValue;
    }
    /**
     * @param {?} value
     * @return {?}
     */
    set state(value) {
        this.stateValue = value;
        this.stateChange.emit(value);
    }
    /**
     * @return {?}
     */
    get orghZipCode() {
        return this.orghZipCodeValue;
    }
    /**
     * @param {?} value
     * @return {?}
     */
    set orghZipCode(value) {
        this.orghZipCodeValue = value;
        this.orghZipCodeChange.emit(value);
    }
    /**
     * @return {?}
     */
    get defaultOrghLevel() {
        return this.defaultOrghLevelValue;
    }
    /**
     * @param {?} value
     * @return {?}
     */
    set defaultOrghLevel(value) {
        this.defaultOrghLevelValue = value;
        this.defaultOrghLevelChange.emit(value);
    }
    /**
     * @return {?}
     */
    ngOnInit() {
    }
    /**
     * @return {?}
     */
    SearchMain() {
        this.searchMainClick.emit();
    }
    /**
     * @return {?}
     */
    onkeyup() {
        this.escapeClose.emit();
    }
}
OrghlookupSearchComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-claims-orghlookup-search',
                template: "<div class=\"panel panel-info\" panel-class=\"panel-info\" is-open=\"isAccordianOpen\">\r\n\r\n  <div class=\"mb-2 mt-2 btnhieght\">\r\n    <dxc-claims-button id=\"search\" iconname=\"search\" [title]=\"resource?.ttsearch.description\" (onclick)=\"SearchMain()\">\r\n    </dxc-claims-button>\r\n    <dxc-claims-button id=\"resetsearch\"  [title]=\"resource?.ttreset.description\" iconname=\"restore\"\r\n      (onclick)=\"resetSearch()\"> \r\n    </dxc-claims-button>\r\n  </div>\r\n  <div>\r\n    <div class=\"row panel-heading active\" tabindex=\"0\">\r\n      <label>{{resource?.lblorganizationhierarchy.description}}\r\n      </label>\r\n    </div>\r\n    <div class=\"row\">\r\n      <div class=\"col-md-12 ng-binding\" style=\"font-size:12px;float:left;font-weight:700;\r\n        color:#1f74ad;background-color:#f0f8ff;\">\r\n        {{resource?.lblfilterOrgHierarchy.description}}</div>\r\n    </div>\r\n    <div class=\"row\">\r\n      <div class=\"form-group col-md-3\">\r\n        <dxc-claims-label id=\"lbl_lblDefaultExpansion\" [text]=\"resource?.lblDefaultExpansion.description\"></dxc-claims-label>\r\n        <div>\r\n          <dxc-claims-dropdown arialabelledby=\"lbl_lblDefaultExpansion\" labelPosition=\"after\" [value]=\"defaultOrghLevel\" [options]=\"orghLevel\"\r\n            (onChange)=\"controlEvent('defaultorghlevel', $event)\" [disabled]=\"defaultOrghLevelDisabled\">\r\n          </dxc-claims-dropdown>\r\n        </div>\r\n      </div>\r\n    </div>\r\n    <div class=\"row\">\r\n      <div class=\"col-md-12 ng-binding\" style=\"font-size:12px;float:left;font-weight:700;\r\n        color:#1f74ad;background-color:#f0f8ff;\">\r\n        {{resource?.lblSearchOrgHierarchy.description}}</div>\r\n    </div>\r\n    <div class=\"row\">\r\n      <div class=\"form-group col-md-3\">\r\n        <dxc-claims-label id=\"lbl_lblSearchSelectedBranch\" [text]=\"resource?.lblSearchSelectedBranch.description\"></dxc-claims-label>\r\n        <div>\r\n          <dxc-claims-checkbox arialabelledby=\"lbl_lblSearchSelectedBranch\"  labelPosition=\"after\" [(checked)]=\"searchSpecificBranch\"\r\n            (OnChange)=\"controlEvent('searchSpecificBranch', $event)\" [disabled]=\"searchSpecificBranchDisabled\">\r\n          </dxc-claims-checkbox>\r\n        </div>\r\n      </div>\r\n      <div class=\"form-group col-md-3\">\r\n        <dxc-claims-label id=\"lbl_lblFilterEffectiveDate\" [text]=\"resource?.lblFilterEffectiveDate.description\"></dxc-claims-label>\r\n        <div>\r\n          <dxc-claims-checkbox arialabelledby=\"lbl_lblFilterEffectiveDate\" labelPosition=\"after\" [(checked)]=\"sChkFilter\">\r\n          </dxc-claims-checkbox>\r\n        </div>\r\n      </div>\r\n      <div class=\"form-group col-md-3\">\r\n        <dxc-claims-label id=\"lbl_lblSearchSpecific\" [text]=\"resource?.lblSearchSpecific.description\"></dxc-claims-label>\r\n        <div>\r\n          <dxc-claims-dropdown arialabelledby=\"lbl_lblSearchSpecific\" labelPosition=\"after\" [value]=\"orghLevelSearch\" (onChange)=\"orghLevelSearchFn($event)\"\r\n            [options]=\"orghLevel\" [disabled]=\"orghLevelSearchDisabled\">\r\n          </dxc-claims-dropdown>\r\n        </div>\r\n      </div>\r\n    </div>\r\n    <div class=\"row\">\r\n      <div class=\"form-group col-md-3\">\r\n        <dxc-claims-label id=\"lbl_lblSearchString\" [text]=\"resource?.lblSearchString.description\"></dxc-claims-label>\r\n        <div>\r\n          <dxc-claims-textinput arialabelledby=\"lbl_lblSearchString\" size=\"fillParent\" [(value)]=\"textSearch\"></dxc-claims-textinput>\r\n        </div>\r\n      </div>\r\n      <div class=\"form-group col-md-3\">\r\n        <dxc-claims-label id=\"lbl_lblCity\" [text]=\"resource?.lblCity.description\"></dxc-claims-label>\r\n        <div>\r\n          <dxc-claims-textinput arialabelledby=\"lbl_lblCity\" size=\"fillParent\" [(value)]=\"orghCity\"></dxc-claims-textinput>\r\n        </div>\r\n      </div>\r\n      <div class=\"form-group col-md-3\">\r\n        <dxc-claims-label [text]=\"resource?.lblState.description\"></dxc-claims-label>\r\n        <div>\r\n          <dxc-claims-code-lookup [mode]=\"lookupModeType.GRID\" [label]=\"resource?.lblState.description\"\r\n            [gridmode]=\"GridModeValues.MODAl\" [lookuptype]=\"lookupType.SINGLE\" [(result)]=\"state\"\r\n            [gridstaterequest]=\"gridStateRequest\" [sourcerequest]=\"stateCodeRequest\"\r\n            [resourcerequest]=\"resourceRequest\"></dxc-claims-code-lookup>\r\n        </div>\r\n      </div>\r\n      <div class=\"form-group col-md-3\">\r\n        <dxc-claims-label id=\"lbl_lblZipCode\" [text]=\"resource?.lblZipCode.description\"></dxc-claims-label>\r\n        <div>\r\n          <dxc-claims-textinput arialabelledby=\"lbl_lblZipCode\" [(value)]=\"orghZipCode\"></dxc-claims-textinput>\r\n        </div>\r\n      </div>\r\n    </div>\r\n  </div>\r\n</div>\r\n",
                styles: [""]
            }] }
];
/** @nocollapse */
OrghlookupSearchComponent.ctorParameters = () => [
    { type: ConfigurationsetupService }
];
OrghlookupSearchComponent.propDecorators = {
    apiResource: [{ type: Input }],
    resource: [{ type: Input }],
    searchSpecificBranchDisabled: [{ type: Input }],
    defaultOrghLevelDisabled: [{ type: Input }],
    orghLevelSearchDisabled: [{ type: Input }],
    searchClick: [{ type: Output }],
    searchMainClick: [{ type: Output }],
    escapeClose: [{ type: Output }],
    orghLevel: [{ type: Input }],
    searchSpecificBranchChange: [{ type: Output }],
    searchSpecificBranch: [{ type: Input }],
    sChkFilterChange: [{ type: Output }],
    sChkFilter: [{ type: Input }],
    orghLevelSearchChange: [{ type: Output }],
    orghLevelSearch: [{ type: Input }],
    textSearchChange: [{ type: Output }],
    textSearch: [{ type: Input }],
    orghCityChange: [{ type: Output }],
    orghCity: [{ type: Input }],
    stateChange: [{ type: Output }],
    state: [{ type: Input }],
    orghZipCodeChange: [{ type: Output }],
    orghZipCode: [{ type: Input }],
    defaultOrghLevelChange: [{ type: Output }],
    defaultOrghLevel: [{ type: Input }],
    onkeyup: [{ type: HostListener, args: ["document:keyup.esc",] }]
};
if (false) {
    /** @type {?} */
    OrghlookupSearchComponent.prototype.textSearchValue;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.searchSpecificBranchValue;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.sChkFilterValue;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.orghLevelSearchValue;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.orghCityValue;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.stateValue;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.orghZipCodeValue;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.defaultOrghLevelValue;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.lookupType;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.lookupModeType;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.GridModeValues;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.clonedNextDisabled;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.clonedThroughDisabled;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.disableCloneThrough;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.gridStateRequest;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.stateCodeRequest;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.resourceRequest;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.defaultParamsConfiguration;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.apiResource;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.resource;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.searchSpecificBranchDisabled;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.defaultOrghLevelDisabled;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.orghLevelSearchDisabled;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.searchClick;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.searchMainClick;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.escapeClose;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.orghLevel;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.searchSpecificBranchChange;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.sChkFilterChange;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.orghLevelSearchChange;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.textSearchChange;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.orghCityChange;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.stateChange;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.orghZipCodeChange;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.defaultOrghLevelChange;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.clonetoNext;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.controlEvent;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.orghLevelSearchFn;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.cloneThroughLevel;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.resetSearch;
    /**
     * @type {?}
     * @private
     */
    OrghlookupSearchComponent.prototype.config;
}

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/lookup/orghlookup/orghlookup.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
/** @enum {number} */
const View = {
    GRID: 0,
    TREE: 1,
};
View[View.GRID] = 'GRID';
View[View.TREE] = 'TREE';
/** @type {?} */
const orghLevel = [
    {
        shortCode: 'C',
        label: 'Client',
        value: 1005
    },
    {
        shortCode: 'CO',
        label: 'Company',
        value: 1006
    },
    {
        shortCode: 'O',
        label: 'Operation',
        value: 1007
    },
    {
        shortCode: 'R',
        label: 'Region',
        value: 1008
    },
    {
        shortCode: 'D',
        label: 'Division',
        value: 1009
    },
    {
        shortCode: 'L',
        label: 'Location',
        value: 1010
    },
    {
        shortCode: 'F',
        label: 'Facility',
        value: 1011
    },
    {
        shortCode: 'DT',
        label: 'Department',
        value: 1012
    }
];
class OrghlookupComponent extends BaseComponent {
    /**
     * @param {?} helper
     * @param {?} messageService
     */
    constructor(helper, messageService) {
        super();
        this.helper = helper;
        this.messageService = messageService;
        this.topNode = new Array();
        this.label = 'Orgh Lookup';
        this.lookupType = ELookupType.SINGLE;
        this.allowMultipleSelection = this.lookupType === ELookupType.SINGLE ? false : true;
        this.mode = Mode.GRID;
        this.gridMode = GridMode.MODAl;
        this.disableDefaultLevel = false;
        this.orghLevelSearchDisabled = false;
        this.allowTreeView = true;
        this.action = new EventEmitter();
        this.resultChange = new EventEmitter();
        this.treeresultChange = new EventEmitter();
        this.isSearch = false;
        this.searchSpecificBranchDisabled = false;
        this.defaultOrghLevelDisabled = false;
        this.reloadTree = false;
        this.isPanelOpen1 = false;
        this.ViewType = View;
        this.currentView = View.TREE;
        this.selectedIndex = 0;
        this.defaultParamsConfiguration = new HttpParams();
        this.params = new HttpParams();
        this.orghLevel = orghLevel;
        this.gridId = '';
        this.isfromlookup = true;
        this.searchSpecificBranch = false;
        this.effdatefilter = false;
        this.orghLevelSearch = 1005;
        this.textSearch = '';
        this.orghCity = '';
        this.orghZipCode = '';
        this.allowedlevel = 8;
        this.registerOnChangeFn = (/**
         * @param {?} value
         * @return {?}
         */
        (value) => { this.result = value; });
        this.registerOnTouchFn = (/**
         * @return {?}
         */
        () => { });
        this.errorText = '';
        this.reset = (/**
         * @return {?}
         */
        () => {
        });
        this.lookupEvent = (/**
         * @param {?} value
         * @return {?}
         */
        (value) => {
            switch (value) {
                case EAction.ADD:
                    if (this.allowMultipleSelection) {
                        this.selectednodes = (this.selectednodes === undefined) ? [] : this.selectednodes;
                        ((/** @type {?} */ (this.selectednodes))).push(this.result);
                    }
                    else {
                        ((/** @type {?} */ (this.selectednodes))) = this.result;
                    }
                    this.registerOnChangeFn(this.result);
                    break;
                case EAction.AUTOCOMPLETEINIT:
                    /** @type {?} */
                    let lstParams = new HttpParams();
                    lstParams = this.lisRequest.params;
                    if (lstParams.has('defaultlevel'))
                        lstParams = lstParams.delete('defaultlevel');
                    //this.lisRequest.params = lstParams.append('defaultlevel', 'DT');
                    for (let i = 0; i < this.orghLevel.length; i++) {
                        if (this.allowedlevel === this.orghLevel[i].value) {
                            this.lisRequest.params = lstParams.append('defaultlevel', this.orghLevel[i].shortCode);
                        }
                    }
                    break;
                case EAction.PANELOPEN:
                    if (this.allowTreeView) {
                        this.treeView();
                    }
                    else {
                        this.gridView();
                    }
                    if (this.level != undefined) {
                        /** @type {?} */
                        let levelParams = new HttpParams();
                        levelParams = this.treeRequest.params;
                        if (levelParams.has('allowedlevel')) {
                            levelParams = levelParams.delete('allowedlevel');
                        }
                        this.treeRequest.params = levelParams.append('allowedlevel', this.level);
                    }
                    /** @type {?} */
                    let keys = this.treeRequest.params.keys();
                    /** @type {?} */
                    let parmasConfig = new HttpParams();
                    for (let i = 0; i < keys.length; i++) {
                        this.defaultParamsConfiguration = this.defaultParamsConfiguration.set(keys[i], this.treeRequest.params.get(keys[i]));
                    }
                    this.resetSearch();
                    this.helper.multiLingualResource(this.resourceRequest).subscribe((/**
                     * @param {?} response
                     * @return {?}
                     */
                    (response) => {
                        this.resource = response._embedded.pageResources;
                    }));
                    this.isPanelOpen1 = true;
                    break;
                case EAction.REMOVE:
                    if (this.lookupType === ELookupType.SINGLE) {
                        this.result = (/** @type {?} */ ({ shortCode: '', id: 0, desc: '' }));
                        this.registerOnChangeFn(this.result);
                    }
                    if (this.lookupType === ELookupType.MULTI) {
                        //this.result = { shortCode: '', id: 0, desc: '' } as Code;
                        /** @type {?} */
                        const index = this.result.indexOf(value);
                        if (index >= 0) {
                            this.result.splice(index, 1);
                        }
                        this.registerOnChangeFn(this.result);
                    }
                    break;
                default:
                    break;
            }
        });
        this.openedChange = (/**
         * @param {?} event
         * @return {?}
         */
        (event) => {
        });
        this.displayFn = (/**
         * @param {?} code
         * @return {?}
         */
        (code) => {
            if (code && (code.shortCode || code.desc)) {
                return code.shortCode + ' ' + code.desc;
            }
            else if (code && code.name) {
                return code.name;
            }
            else {
                return '';
            }
        });
        this.resultFormatfn = (/**
         * @param {?} code
         * @return {?}
         */
        (code) => {
            /** @type {?} */
            let result = { id: 0, shortCode: '', desc: '' };
            switch (this.lookupType) {
                case ELookupType.SINGLE:
                    if (code && (code.shortCode || code.desc)) {
                        result.id = code.id;
                        result.shortCode = code.shortCode;
                        result.desc = code.desc;
                    }
                    else if (code && code.lastName) {
                        result.id = parseInt(code.entityid);
                        result.shortCode = code.abbreviation;
                        result.desc = code.lastName;
                    }
                    else {
                        result = code;
                    }
                    break;
                case ELookupType.MULTI:
                    code = code[0];
                    if (code && (code.shortCode || code.desc)) {
                        result.id = code.id;
                        result.shortCode = code.shortCode;
                        result.desc = code.desc;
                    }
                    else if (code && code.lastName) {
                        result.id = parseInt(code.entityid);
                        result.shortCode = code.abbreviation;
                        result.desc = code.lastName;
                    }
                    else {
                        result = code;
                    }
                    break;
            }
            return result;
        });
        this.search = (/**
         * @return {?}
         */
        () => {
            if (this.sidenav.opened) {
                this.isSearch = true;
                /** @type {?} */
                let params = new HttpParams();
                params = params.append('format', this.currentView === View.TREE ? 'ux' : 'list');
                //Start Not required while search
                params = params.append('defaultlevel', 'DT');
                //End Not required while search
                params = params.append('searchlevel', getNodeLevelName(this.orghLevel, this.orghLevelSearch, 'level').shortCode);
                params = params.append('cityname', this.orghCity);
                params = params.append('zipcode', this.orghZipCode);
                params = params.append('lookupstring', this.textSearch);
                params = params.append('stateid', (this.state !== undefined && this.state.id >= 0) ?
                    this.state.id.toString() : '0');
                //Start Not required while search
                if (this.currentView === View.TREE) {
                    for (let i = 0; i < this.orghLevel.length; i++) {
                        if (this.defaultOrghLevel === this.orghLevel[i].value) {
                            params = params.set('defaultlevel', this.orghLevel[i].shortCode);
                            break;
                        }
                    }
                }
                else {
                    if (params.has('defaultlevel'))
                        params = params.delete('defaultlevel');
                    params = params.append('defaultlevel', getNodeLevelName(this.orghLevel, this.orghLevelSearch, 'level').shortCode);
                }
                params = params.append('allowedlevel', 'DT');
                for (let i = 0; i < this.orghLevel.length; i++) {
                    if (this.allowedlevel === this.orghLevel[i].value) {
                        params = params.set('allowedlevel', this.orghLevel[i].shortCode);
                    }
                }
                //End Not required while search
                params = params.append('isfromlookup', this.isfromlookup.toString());
                params = params.append('effdatefilter', this.effdatefilter.toString());
                if (this.currentSelectedNode && this.currentSelectedNode.id > 0) {
                    params = params.append('treenode', this.currentSelectedNode.code);
                    params = params.append('nodeid', this.currentSelectedNode.id.toString());
                }
                this.treeRequest.params = params;
                if (this.currentView === View.TREE) {
                    this.reloadTree = true;
                    setTimeout((/**
                     * @return {?}
                     */
                    () => {
                        this.reloadTree = false;
                    }));
                    this.treeresult = undefined;
                }
                else {
                    this.currentView = undefined;
                    setTimeout((/**
                     * @return {?}
                     */
                    () => {
                        this.currentView = View.GRID;
                    }));
                }
                this.sidenav.close();
                this.isSearch = false;
            }
            else {
                this.sidenav.open();
                this.isSearch = true;
            }
        });
        this.actionChange = (/**
         * @param {?} event
         * @return {?}
         */
        (event) => {
            switch (event) {
                case EAction.SELECT:
                    if (getNodeLevelName(this.orghLevel, this.currentSelectedNode.code, 'code').value === this.allowedlevel) {
                        if (this.allowMultipleSelection && this.result.length > 0) {
                            /** @type {?} */
                            let list = [];
                            list = this.selectednodes;
                            /** @type {?} */
                            let selectedValue = list[list.length - 1];
                            /** @type {?} */
                            const filteredValue = this.result.filter((/**
                             * @param {?} x
                             * @return {?}
                             */
                            (x) => (x.id === selectedValue.id)));
                            if (filteredValue.length === 0) {
                                this.result.push(selectedValue);
                            }
                        }
                        else {
                            this.result = this.selectednodes;
                        }
                        if (this.isfromlookup) {
                            this.isPanelOpen1 = false;
                        }
                        if (this.result && this.result.id > 0) {
                            this.registerOnChangeFn(this.result);
                        }
                        else if (this.allowMultipleSelection && this.result.length > 0) {
                            this.registerOnChangeFn(this.result);
                        }
                    }
                    break;
                case EAction.REMOVE:
                    this.registerOnChangeFn(this.result);
                    break;
                case EAction.ONREADY:
                    /** @type {?} */
                    const treeResponse = this.treeData;
                    /** @type {?} */
                    const defaultlevelCode = treeResponse['selectedlevel'];
                    this.errorText = treeResponse['errorText'];
                    break;
                default:
                    break;
            }
            this.action.emit(event);
        });
        this.resetSearch = (/**
         * @return {?}
         */
        () => {
            this.orghCity = '';
            this.orghZipCode = '';
            this.textSearch = '';
            // this.orghLevelSearch = 1012;
            // this.defaultOrghLevel = 1012;
            /** @type {?} */
            const defaultlevelCode = this.defaultParamsConfiguration.get('defaultlevel') !== null ?
                this.defaultParamsConfiguration.get('defaultlevel') : '';
            // tslint:disable-next-line: prefer-for-of
            for (let i = 0; i < this.orghLevel.length; i++) {
                /** @type {?} */
                const l = this.orghLevel[i];
                if (defaultlevelCode.toLowerCase() === l.shortCode.toLowerCase()) {
                    this.defaultOrghLevel = l.value;
                    break;
                }
            }
            /** @type {?} */
            const allowedlevelCode = this.defaultParamsConfiguration.get('allowedlevel') !== null ?
                this.defaultParamsConfiguration.get('allowedlevel') : 'DT';
            // tslint:disable-next-line: prefer-for-of
            for (let i = 0; i < this.orghLevel.length; i++) {
                /** @type {?} */
                const l = this.orghLevel[i];
                if (allowedlevelCode.toLowerCase() === l.shortCode.toLowerCase()) {
                    this.allowedlevel = l.value;
                }
            }
            this.state = { id: 0, shortCode: '', desc: '' };
            // this.effdatefilter = false;
            this.searchSpecificBranch = false;
        });
        this.searchClickFn = (/**
         * @param {?} event
         * @return {?}
         */
        (event) => {
            switch (event) {
                case SEARCHEVENT.DEFAULTLEVEl:
                    // tslint:disable-next-line: prefer-for-of
                    for (let i = 0; i < this.orghLevel.length; i++) {
                        /** @type {?} */
                        const currentLevel = this.orghLevel[i].value;
                        if (currentLevel === this.defaultOrghLevel) {
                            /** @type {?} */
                            let allowedLevelValue = this.treeRequest.params.has('allowedlevel') ? this.treeRequest.params.get('allowedlevel') : 'DT';
                            this.treeRequest.params = new HttpParams()
                                .set('defaultlevel', this.orghLevel[i].shortCode)
                                .set('format', this.currentView === View.TREE ? 'ux' : 'list')
                                .set('allowedlevel', allowedLevelValue)
                                .set('isfromlookup', 'true')
                                .set('effdatefilter', 'false');
                            this.reloadTree = true;
                            this.orghCity = '';
                            this.orghZipCode = '';
                            this.textSearch = '';
                            this.state = { id: 0, shortCode: '', desc: '' };
                            setTimeout((/**
                             * @return {?}
                             */
                            () => {
                                this.reloadTree = false;
                            }));
                            this.sidenav.close();
                            break;
                        }
                    }
                    break;
                case SEARCHEVENT.SPECIFICBRANCH:
                    if (this.searchSpecificBranch) {
                        if (this.currentSelectedNode !== undefined && this.currentSelectedNode.id > 0) {
                        }
                        else {
                            this.messageService.Error(this.resource.branchselection.description);
                            setTimeout((/**
                             * @return {?}
                             */
                            () => {
                                this.searchSpecificBranch = false;
                            }), 0);
                        }
                    }
                    break;
                default:
                    break;
            }
            this.treeresult = undefined;
        });
        this.treeView = (/**
         * @param {?=} isSwitch
         * @return {?}
         */
        (isSwitch = false) => {
            this.currentView = View.TREE;
            this.defaultOrghLevelDisabled = this.disableDefaultLevel;
            this.searchSpecificBranchDisabled = false;
            /** @type {?} */
            let params = new HttpParams();
            params = params.append('format', 'ux');
            if (isSwitch) {
                this.getViewSwitchSearchParams(params);
            }
            // tslint:disable-next-line: prefer-for-of
            for (let i = 0; i < this.orghLevel.length; i++) {
                if (this.defaultOrghLevel === this.orghLevel[i].value) {
                    params = params.set('defaultlevel', this.orghLevel[i].shortCode);
                    break;
                }
            }
            // tslint:disable-next-line: prefer-for-of
            for (let i = 0; i < this.orghLevel.length; i++) {
                if (this.allowedlevel === this.orghLevel[i].value) {
                    params = params.set('allowedlevel', this.orghLevel[i].shortCode);
                    break;
                }
            }
            params = params.append('isfromlookup', this.isfromlookup.toString());
            params = params.append('effdatefilter', this.effdatefilter.toString());
            this.treeRequest.params = params;
            this.treeresult = undefined;
        });
        this.gridView = (/**
         * @param {?=} isSwitch
         * @return {?}
         */
        (isSwitch = false) => {
            this.currentView = View.GRID;
            this.defaultOrghLevelDisabled = true;
            this.searchSpecificBranchDisabled = true;
            /** @type {?} */
            let params = new HttpParams();
            params = params.set('format', 'list');
            if (isSwitch) {
                this.getViewSwitchSearchParams(params);
            }
            if (params.has('defaultlevel'))
                params = params.delete('defaultlevel');
            params = params.append('defaultlevel', getNodeLevelName(this.orghLevel, this.orghLevelSearch, 'level').shortCode);
            // tslint:disable-next-line: prefer-for-of
            for (let i = 0; i < this.orghLevel.length; i++) {
                if (this.allowedlevel === this.orghLevel[i].value) {
                    params = params.set('allowedlevel', this.orghLevel[i].shortCode);
                    break;
                }
            }
            params = params.append('isfromlookup', this.isfromlookup.toString());
            // params = params.append('effdatefilter', this.effdatefilter.toString());
            this.treeRequest.params = params;
            this.lisRequest.params = params;
        });
        this.gridEventResponse = (/**
         * @param {?} ev
         * @return {?}
         */
        (ev) => {
            switch (ev.eventtype) {
                case EventType.CLICK:
                    if (this.defaultOrghLevel === this.allowedlevel && (getNodeLevelName(this.orghLevel, this.orghLevelSearch, 'level').value === this.allowedlevel && this.currentView === View.GRID)) {
                        switch (this.lookupType) {
                            case ELookupType.SINGLE:
                            case ELookupType.MULTI:
                                /** @type {?} */
                                const targetValue = { shortCode: '', desc: '', id: -1, table: '' };
                                if (ev.data !== undefined && ev.data.entityid >= 0) {
                                    targetValue.id = (/** @type {?} */ (ev.data.entityid));
                                    targetValue.desc = ev.data.name;
                                    targetValue.shortCode = '';
                                }
                                this.result = targetValue;
                                this.currentSelectedNode = null;
                                this.showSelected(targetValue, true);
                                if (this.result && this.result.id > 0) {
                                    this.registerOnChangeFn(this.result);
                                }
                                break;
                            default:
                                break;
                        }
                        if (this.isfromlookup) {
                            this.isPanelOpen1 = false;
                        }
                    } // this.setResult(ev.data);
                    break;
                default:
                    break;
            }
        });
        this.showSelected = (/**
         * @param {?} node
         * @param {?} selected
         * @return {?}
         */
        (node, selected) => {
            if ((node.name !== 'Organization Hierarchy') || (node.lastname !== '3102016_PT21')) {
                if (this.isfromlookup) {
                    if (this.allowMultipleSelection) {
                        if (selected) {
                            this.selectednodes = (this.selectednodes === undefined) ? [] : this.selectednodes;
                            ((/** @type {?} */ (this.selectednodes))).push(node);
                        }
                        else {
                            if (this.selectednodes !== undefined) {
                                /** @type {?} */
                                const index = ((/** @type {?} */ (this.selectednodes))).indexOf(node);
                                ((/** @type {?} */ (this.selectednodes))).splice(index, 1);
                            }
                        }
                    }
                    else {
                        ((/** @type {?} */ (this.selectednodes))) = node;
                    }
                }
            }
        });
        this.getViewSwitchSearchParams = (/**
         * @param {?} params
         * @return {?}
         */
        (params) => {
            params = params.append('searchlevel', getNodeLevelName(this.orghLevel, this.orghLevelSearch, 'level').shortCode);
            params = params.append('cityname', this.orghCity);
            params = params.append('zipcode', this.orghZipCode);
            params = params.append('lookupstring', this.textSearch);
            params = params.append('stateid', (this.state !== undefined && this.state.id >= 0) ?
                this.state.id.toString() : '0');
            if (this.currentSelectedNode && this.currentView === View.TREE) {
                params = params.append('treenode', this.currentSelectedNode.code);
                params = params.append('nodeid', this.currentSelectedNode.id.toString());
            }
        });
    }
    /**
     * @return {?}
     */
    get treeresult() {
        return this.treeResultValue;
    }
    /**
     * @param {?} val
     * @return {?}
     */
    set treeresult(val) {
        if (val !== undefined) {
            if (this.lookupType === ELookupType.MULTI) {
                if (this.treeResultValue == undefined) {
                    this.treeResultValue = [];
                }
            }
            else {
                this.treeResultValue = val;
            }
            if (val !== undefined) {
                if (val.name !== 'Organization Hierarchy') {
                    this.currentLevel = getNodeLevelName(this.orghLevel, val.code, 'code') ?
                        getNodeLevelName(this.orghLevel, val.code, 'code').label : '';
                }
                else {
                    this.currentLevel = this.resource.nonodeselect.description;
                }
            }
            switch (this.lookupType) {
                case ELookupType.SINGLE:
                    /** @type {?} */
                    const targetValue = { shortCode: '', desc: '', id: -1, table: '' };
                    if (val !== undefined && val.id >= 0) {
                        targetValue.id = val.id;
                        targetValue.desc = val.lastName;
                        targetValue.shortCode = val.abbreviation;
                    }
                    this.currentSelectedNode = val.id <= 0 ? undefined : val;
                    this.showSelected(targetValue, true);
                    break;
                case ELookupType.MULTI:
                    /** @type {?} */
                    const filteredValue = this.treeResultValue.filter((/**
                     * @param {?} x
                     * @return {?}
                     */
                    (x) => (x.id === val.id)));
                    if (!filteredValue && val.id > 0) {
                        this.treeResultValue.push(val);
                    }
                    /** @type {?} */
                    const targetValues = { shortCode: '', desc: '', id: -1, table: '' };
                    if (val !== undefined && val.id >= 0) {
                        targetValues.id = val.id;
                        targetValues.desc = val.lastName;
                        targetValues.shortCode = val.abbreviation;
                    }
                    this.currentSelectedNode = val.id <= 0 ? undefined : val;
                    if (getNodeLevelName(this.orghLevel, this.currentSelectedNode.code, 'code').value === this.allowedlevel) {
                        if (targetValues.id > 0) {
                            this.showSelected(targetValues, true);
                        }
                    }
                    break;
                default:
                    break;
            }
        }
        else {
            switch (this.lookupType) {
                case ELookupType.SINGLE:
                    /** @type {?} */
                    const targetValue = { shortCode: '', desc: '', id: -1, table: '' };
                    this.currentLevel = '';
                    this.treeResultValue = targetValue;
                    this.currentSelectedNode = null;
                    this.searchSpecificBranch = false;
                    this.showSelected(targetValue, true);
                    break;
            }
        }
    }
    /**
     * @return {?}
     */
    get result() {
        return this.resultValue;
    }
    /**
     * @param {?} val
     * @return {?}
     */
    set result(val) {
        this.resultValue = val;
        this.resultChange.emit(this.resultValue);
        // this.registerOnChangeFn(this.resultValue);
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        this.topNode = [{
                abbreviation: '',
                name: 'Organization Hierarchy',
                text: 'Organization Hierarchy',
                lastName: '3102016_PT21',
                ischild: '1',
                child_name: 'company',
                code: 'C',
                id: -20000,
                level: '1',
                children: [],
                icon: 'material-icons mdi mdi-file-tree icontree',
                state: { opened: true, disabled: true }
            }];
        /** @type {?} */
        let keys = this.treeRequest.params.keys();
        /** @type {?} */
        let parmasConfig = new HttpParams();
        for (let i = 0; i < keys.length; i++) {
            this.defaultParamsConfiguration = this.defaultParamsConfiguration.set(keys[i], this.treeRequest.params.get(keys[i]));
        }
        this.initializeParams();
        if (this.lookupType === ELookupType.SINGLE) {
            this.allowMultipleSelection = false;
        }
        else {
            this.allowMultipleSelection = true;
        }
    }
    /**
     * @param {?} changes
     * @return {?}
     */
    ngOnChanges(changes) {
    }
    /**
     * @return {?}
     */
    closePopup() {
        this.isPanelOpen1 = !this.isPanelOpen1;
        this.isSearch = false;
    }
    /**
     * @return {?}
     */
    initializeParams() {
        if (this.allowTreeView) {
            this.currentView = View.TREE;
        }
        else {
            this.currentView = View.GRID;
        }
        this.defaultOrghLevelDisabled = this.disableDefaultLevel;
        /** @type {?} */
        const defaultlevelCode = this.treeRequest.params.get('defaultlevel') !== null ?
            this.treeRequest.params.get('defaultlevel') : '';
        // tslint:disable-next-line: prefer-for-of
        for (let i = 0; i < this.orghLevel.length; i++) {
            /** @type {?} */
            const l = this.orghLevel[i];
            if (defaultlevelCode.toLowerCase() === l.shortCode.toLowerCase()) {
                this.defaultOrghLevel = l.value;
                break;
            }
        }
        /** @type {?} */
        const allowedlevelCode = this.treeRequest.params.get('allowedlevel') !== null ?
            this.treeRequest.params.get('allowedlevel') : 'DT';
        // tslint:disable-next-line: prefer-for-of
        for (let i = 0; i < this.orghLevel.length; i++) {
            /** @type {?} */
            const l = this.orghLevel[i];
            if (allowedlevelCode.toLowerCase() === l.shortCode.toLowerCase()) {
                this.allowedlevel = l.value;
            }
        }
        this.isfromlookup = this.treeRequest.params.get('isfromlookup') !== null ?
            (/** @type {?} */ ((/** @type {?} */ (this.treeRequest.params.get('isfromlookup'))))) : true;
        this.effdatefilter = this.treeRequest.params.get('effdatefilter') !== null ?
            (/** @type {?} */ ((/** @type {?} */ (this.treeRequest.params.get('effdatefilter'))))) : false;
        this.lisRequest = Object.assign({}, this.treeRequest);
        this.lisRequest.params = this.lisRequest.params.set('format', 'list');
    }
    /**
     * @param {?} val
     * @return {?}
     */
    writeValue(val) {
        if (val) {
            this.resultValue = val;
        }
        else {
            this.resultValue = this.lookupType === ELookupType.MULTI ? [] : {};
        }
    }
    /**
     * @param {?} fn
     * @return {?}
     */
    registerOnChange(fn) {
        this.registerOnChangeFn = fn;
    }
    /**
     * @param {?} fn
     * @return {?}
     */
    registerOnTouched(fn) {
        this.registerOnTouchFn = fn;
    }
    /**
     * @return {?}
     */
    escapefromChild() {
        this.sidenav.opened = true;
        this.search();
    }
    /**
     * @param {?} boolV
     * @return {?}
     */
    setDisabledState(boolV) {
        this.disabled = boolV;
    }
}
OrghlookupComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-claims-orghlookup',
                template: "<dxc-claims-baselookup [id]=\"id\" [lookuptype]=\"lookupType\" (lookupEvent)=\"lookupEvent($event)\"\r\n  [customtoolbar]=\"true\" [defaulttoolbar]=\"false\" [custompanel]=\"true\" [mode]=\"mode\" [label]=\"label\" [key]=\"key\"\r\n  [required]=\"required\" [(result)]=\"result\" [gridmode]=\"gridMode\" [sourcerequest]=\"lisRequest\" [overridemodal]=\"true\"\r\n  [resourcerequest]=\"resourceRequest\" [displayfn]=\"displayFn\" [removeiconarialabel]=\"removeiconarialabel\"\r\n  [resultformatfn]=\"resultFormatfn\" node=\"orgHierarchy\" [disabled]=\"disabled\" #appFoo>\r\n</dxc-claims-baselookup>\r\n<dxc-claims-dialog #activationdialog arialabelledby=\"lblOrgDialogHeader\" *ngIf=\"isPanelOpen1\" isCloseVisible=\"true\"\r\n  (onCloseClick)=\"closePopup()\">\r\n  \r\n   <div>\r\n    <div class=\"modal-header pb-2 pt-2\">\r\n      <h6 class=\"modal-title ml-2\">\r\n       <dxc-claims-label id=\"lblOrgDialogHeader\" [text]=\"label\"></dxc-claims-label>\r\n      </h6>\r\n    </div>\r\n  </div>\r\n  <div class=\"modal-body\">\r\n    <div [ngClass]=\"isSearch === true ? 'mb-2 mt-2 btnhieghthdn float-right mr-1 ml-1':'mb-2 mt-2 btnhieght float-right mr-1 ml-1'\">\r\n      <dxc-claims-button id=\"search\" iconname=\"search\" [title]=\"resource?.ttsearch.description\" (onclick)=\"search()\">\r\n      </dxc-claims-button>\r\n      <div class=\"float-md-right\">\r\n        <span class=\"mr-3 mb-2 d-inline-block float-md-left\">\r\n          <dxc-claims-button id=\"treeview\" *ngIf=\"allowTreeView\" iconname=\"account_tree\" [title]=\"resource?.tttreeview.description\"\r\n            (onclick)=\"treeView(true)\">\r\n          </dxc-claims-button>\r\n          <dxc-claims-button id=\"gridview\" *ngIf=\"allowTreeView\" iconname=\"view_module\" [title]=\"resource?.ttgridview.description\"\r\n            (onclick)=\"gridView(true)\">\r\n          </dxc-claims-button>\r\n        </span>\r\n      </div>\r\n    </div>\r\n    <div>\r\n      <mat-drawer-container class=\"example-container org-search-model clear-both\" [hasBackdrop]=\"true\">\r\n        <mat-drawer #drawer class=\"example-sidenav sidenavwidth\" mode=\"over\" (openedChange)=\"openedChange($event)\">\r\n          <div class=\"container-fluid\">\r\n            <div class=\"row mb-4\">\r\n              <div class=\"col-12 mb-4\">\r\n                <div class=\"card\">\r\n                  <div class=\"card-body\">\r\n                    <dxc-claims-orghlookup-search [orghLevel]=\"orghLevel\" [(defaultOrghLevel)]=\"defaultOrghLevel\"\r\n                      [(searchSpecificBranch)]=\"searchSpecificBranch\" [(sChkFilter)]=\"effdatefilter\"\r\n                      [(orghLevelSearch)]=\"orghLevelSearch\" [(textSearch)]=\"textSearch\" [(orghCity)]=\"orghCity\"\r\n                      [(state)]=\"state\" [resource]=\"resource\" [(orghZipCode)]=\"orghZipCode\"\r\n                      (searchClick)=\"searchClickFn($event)\" (searchMainClick) =\"search()\" (escapeClose) =\"escapefromChild()\"\r\n                      [searchSpecificBranchDisabled]=\"searchSpecificBranchDisabled\"\r\n                      [defaultOrghLevelDisabled]=\"defaultOrghLevelDisabled\" [orghLevelSearchDisabled]=\"orghLevelSearchDisabled\">\r\n                    </dxc-claims-orghlookup-search>\r\n                  </div>\r\n                </div>\r\n              </div>\r\n            </div>\r\n          </div>\r\n        </mat-drawer>\r\n        <div class=\"example-sidenav-content\">\r\n          <!-- <div class=\"togglePnlColps\">\r\n            <div class=\"toggleSliderBtn\"><span (click)=\"drawer.toggle()\" title=\"Collapse\" class=\"toggleBtnBox ng-binding\"\r\n                role=\"button\" tabindex=\"0\">&lt;</span></div>\r\n          </div> -->\r\n          <div *ngIf=\"currentView === ViewType.TREE\">\r\n            <label class=\"spanNode\">{{currentLevel}}</label>\r\n            <label class=\"spanNode\" style=\"color: red; float:right;\">{{errorText}}</label>\r\n          </div>\r\n          <dxc-claims-org-tree *ngIf=\"currentView != null && currentView === ViewType.TREE\" [treerequest]=\"treeRequest\"\r\n            [allowmultipleselection]=\"allowMultipleSelection\" (action)=\"actionChange($event)\" [topnode]=\"topNode\"\r\n            [(result)]=\"treeresult\" [reload]=\"reloadTree\" [(treeData)]=\"treeData\"></dxc-claims-org-tree>\r\n          <dxc-claims-grid *ngIf=\"currentView != null && currentView === ViewType.GRID\" [gridid]=\"id\" [paging]=\"true\"\r\n            [resource]=\"resourceRequest\" (gridEvent)=\"gridEventResponse($event)\" [allowrowselection]=\"false\"\r\n            rowselection=\"0\" node=\"orgHierarchy\" [gridrequest]=\"treeRequest\" [gridstaterequest]=\"gridStateRequest\"\r\n            serversidefilter=\"false\">\r\n          </dxc-claims-grid>\r\n        </div>\r\n      </mat-drawer-container>\r\n    </div>\r\n  </div>\r\n</dxc-claims-dialog>\r\n",
                providers: [{
                        provide: NG_VALUE_ACCESSOR,
                        useExisting: forwardRef((/**
                         * @return {?}
                         */
                        () => OrghlookupComponent)),
                        multi: true
                    }],
                styles: [".toggleSliderBtn{height:75px;width:15px;color:#000;box-shadow:0 1px 1px 1px #bebebe;margin-top:50%;background:#fff;background:-webkit-gradient(linear,left top,right top,from(white),to(#f2f2f2));background:linear-gradient(to right,#fff 0,#f2f2f2 100%);border:1px solid #bebebe;border-left:0;border-top-right-radius:30px;border-bottom-right-radius:30px}.toggleBtnBox{cursor:pointer;display:inline-block;height:100%;padding:22px 0;width:100%;text-align:center;font-weight:bolder;font-family:cursive;font-size:20px}.togglePnlColps{width:1.2%;float:left;padding-top:calc(50vh - 84px)}.sidenavwidth{width:100%!important;height:50vh}::ng-deep.dialogContainer{overflow:unset;max-width:100%;min-width:0!important;width:100%;min-height:72px;box-shadow:rgba(0,0,0,.2) 0 1px 3px;padding:0;display:-webkit-box;display:flex;max-height:calc(100% - 96px);-webkit-box-orient:vertical;-webkit-box-direction:normal;flex-direction:column;position:relative;overflow-y:auto;border-radius:4px;color:rgba(0,0,0,.87);-webkit-transition:box-shadow .3s cubic-bezier(.4,0,.2,1);transition:box-shadow .3s cubic-bezier(.4,0,.2,1);background-color:var(--white)}dxc-select ::ng-deep{width:unset!important}#org-container{font-family:Arial;height:420px;border:2px dashed #aaa;border-radius:5px;overflow:auto;text-align:center}.node1{position:relative;right:10px}.node2{position:relative;right:4px}.orgchart{box-sizing:border-box;display:inline-block;min-height:202px;min-width:202px;-webkit-touch-callout:none;-webkit-user-select:none;-moz-user-select:none;-ms-user-select:none;user-select:none;background:#fff;border:1px dashed transparent;padding:0 6%}.orgchart>table:first-child{margin:20px auto}.orgchart table{border-spacing:0;border-collapse:separate}.orgchart td{text-align:center;vertical-align:top;padding:0}.orgchart .lines .downLine{border:1px dotted #005488;margin:0 auto;height:20px;width:2px;float:none}.orgchart .lines .rightLine{border-right:1px dotted #005488;float:none;border-radius:0}.orgchart .lines:nth-child(3) td{box-sizing:border-box;height:20px}.orgchart .lines .leftLine{border-left:1px dotted #005488;float:none;border-radius:0}.orgchart .lines .topLine{border-top:2px dotted #005488}.bdrRight{border-right:1px solid #005488}.orgchart .node .edge{font-size:15px;position:absolute;color:#776d6d;cursor:default;-webkit-transition:.2s;transition:.2s}.orgchart .node .verticalEdge{width:calc(100% - 10px);width:-moz-calc(100% - 10px);left:5px}.orgchart .node .bottomEdge{bottom:-4px}.search-popup{color:#333;border-radius:0 0 .3rem .3rem;box-shadow:0 .2rem .4rem .2rem rgba(0,0,0,.19);width:100%;position:absolute;left:0;top:50px;background:#fff;z-index:999;display:none;padding-left:50px!important;padding-right:50px!important}.search-popup .search-wrapper{max-width:1100px;margin:auto;position:relative;height:90px}.search-popup .search-heading{font-family:HelveticaNeue,Helvetica Neue,Helvetica,Arial,Lucida Grande,sans-serif;font-weight:700;font-size:20px;color:#333}.search-popup .search-header{display:none;-webkit-box-pack:center;justify-content:center;position:relative}.ek-global-navigation *{margin:0;padding:0}.search-popup .search-container{width:100%;box-sizing:border-box;padding-left:120px;padding-top:15px;display:-webkit-box;display:flex;-webkit-box-orient:horizontal;-webkit-box-direction:normal;flex-direction:row;line-height:normal}.search-popup .search-box{-webkit-box-flex:8.3;flex:8.3;position:relative;margin-right:16px}.search-popup .search-box__input{background:#fff;border:1px solid #666;border-radius:3px;width:100%;box-sizing:border-box;font-size:20px;color:#333;outline:0;box-shadow:inset 4px 4px 0 0 #f2f2f2;padding:25px 30px 10px 20px}.search-popup .search-box__label{font-family:HelveticaNeue,Helvetica Neue,Helvetica,Arial,Lucida Grande,sans-serif;font-weight:200;font-size:16px;color:#333;position:absolute;top:20px;left:20px}.search-popup .search-button{-webkit-box-flex:1.5;flex:1.5}.search-popup .search-button-input{font-family:HelveticaNeue,Helvetica Neue,Helvetica,Arial,Lucida Grande,sans-serif;background:#015488;border-radius:3px;padding:22px;width:100%;box-sizing:border-box;border:0;font-weight:700;font-size:14px;color:#fff}.search-popup .search-close-btn{position:absolute;top:30px;text-align:center;box-sizing:border-box;cursor:pointer;right:10px}@media only screen and (min-width:1023px){.ek-global-navigation__secondarymenu>ul>li a.search-selector-list-item-link{padding-bottom:15px;margin:auto 3px}}.search-popup .search-close-btn a{font-size:10px;text-decoration:none;padding:10px;opacity:1;color:#000;cursor:pointer}.ek-global-navigation__secondarymenu ul li a{font-family:HelveticaNeue,Helvetica Neue,Helvetica,Arial,Lucida Grande,sans-serif;color:#fff;text-decoration:none;padding:20px 10px;font-weight:700;font-size:14px;text-transform:uppercase;text-align:center;display:-webkit-box;display:flex;line-height:normal;height:100%;box-sizing:border-box;-webkit-box-align:center;align-items:center;position:relative}.search-popup .search-close-btn a>span{font-family:HelveticaNeue-Light,Helvetica Neue Light,Helvetica Neue,Helvetica,Arial,Lucida Grande,sans-serif;font-weight:200}.ek-global-navigation .sr-only{position:absolute;width:1px;height:1px;padding:0;margin:-1px;overflow:hidden;clip:rect(0,0,0,0);border:0}.btnhieght{height:38px}.clear-both{clear:both}"]
            }] }
];
/** @nocollapse */
OrghlookupComponent.ctorParameters = () => [
    { type: OrghlookupService },
    { type: MessageService }
];
OrghlookupComponent.propDecorators = {
    treeRequest: [{ type: Input, args: ['treerequest',] }],
    topNode: [{ type: Input, args: ['topnode',] }],
    label: [{ type: Input }],
    sidenav: [{ type: ViewChild, args: ['drawer', { static: false },] }],
    id: [{ type: Input, args: ['id',] }],
    lookupType: [{ type: Input, args: ['lookuptype',] }],
    allowMultipleSelection: [{ type: Input, args: ['allowmultipleselection',] }],
    removeiconarialabel: [{ type: Input, args: ['removeiconarialabel',] }],
    mode: [{ type: Input, args: ['mode',] }],
    gridMode: [{ type: Input, args: ['gridmode',] }],
    key: [{ type: Input, args: ['key',] }],
    required: [{ type: Input, args: ['isrequired',] }],
    disableDefaultLevel: [{ type: Input }],
    orghLevelSearchDisabled: [{ type: Input }],
    allowTreeView: [{ type: Input }],
    gridStateRequest: [{ type: Input }],
    resourceRequest: [{ type: Input, args: ['resourcerequest',] }],
    level: [{ type: Input, args: ['level',] }],
    action: [{ type: Output }],
    disabled: [{ type: Input, args: ['disabled',] }],
    resultChange: [{ type: Output }],
    treeresultChange: [{ type: Output }],
    treeresult: [{ type: Input }],
    result: [{ type: Input }]
};
if (false) {
    /** @type {?} */
    OrghlookupComponent.prototype.treeRequest;
    /** @type {?} */
    OrghlookupComponent.prototype.topNode;
    /** @type {?} */
    OrghlookupComponent.prototype.label;
    /** @type {?} */
    OrghlookupComponent.prototype.sidenav;
    /** @type {?} */
    OrghlookupComponent.prototype.id;
    /** @type {?} */
    OrghlookupComponent.prototype.lookupType;
    /** @type {?} */
    OrghlookupComponent.prototype.allowMultipleSelection;
    /** @type {?} */
    OrghlookupComponent.prototype.removeiconarialabel;
    /** @type {?} */
    OrghlookupComponent.prototype.mode;
    /** @type {?} */
    OrghlookupComponent.prototype.gridMode;
    /** @type {?} */
    OrghlookupComponent.prototype.key;
    /** @type {?} */
    OrghlookupComponent.prototype.required;
    /** @type {?} */
    OrghlookupComponent.prototype.disableDefaultLevel;
    /** @type {?} */
    OrghlookupComponent.prototype.orghLevelSearchDisabled;
    /** @type {?} */
    OrghlookupComponent.prototype.allowTreeView;
    /** @type {?} */
    OrghlookupComponent.prototype.gridStateRequest;
    /** @type {?} */
    OrghlookupComponent.prototype.resourceRequest;
    /** @type {?} */
    OrghlookupComponent.prototype.level;
    /** @type {?} */
    OrghlookupComponent.prototype.action;
    /** @type {?} */
    OrghlookupComponent.prototype.disabled;
    /** @type {?} */
    OrghlookupComponent.prototype.resultChange;
    /** @type {?} */
    OrghlookupComponent.prototype.treeresultChange;
    /** @type {?} */
    OrghlookupComponent.prototype.isSearch;
    /** @type {?} */
    OrghlookupComponent.prototype.searchSpecificBranchDisabled;
    /** @type {?} */
    OrghlookupComponent.prototype.defaultOrghLevelDisabled;
    /** @type {?} */
    OrghlookupComponent.prototype.selectednodes;
    /** @type {?} */
    OrghlookupComponent.prototype.currentSelectedNode;
    /** @type {?} */
    OrghlookupComponent.prototype.currentLevel;
    /** @type {?} */
    OrghlookupComponent.prototype.reloadTree;
    /** @type {?} */
    OrghlookupComponent.prototype.isPanelOpen1;
    /** @type {?} */
    OrghlookupComponent.prototype.resource;
    /** @type {?} */
    OrghlookupComponent.prototype.ViewType;
    /** @type {?} */
    OrghlookupComponent.prototype.currentView;
    /** @type {?} */
    OrghlookupComponent.prototype.resultValue;
    /** @type {?} */
    OrghlookupComponent.prototype.treeResultValue;
    /** @type {?} */
    OrghlookupComponent.prototype.selectedIndex;
    /** @type {?} */
    OrghlookupComponent.prototype.lisRequest;
    /** @type {?} */
    OrghlookupComponent.prototype.defaultParamsConfiguration;
    /** @type {?} */
    OrghlookupComponent.prototype.params;
    /** @type {?} */
    OrghlookupComponent.prototype.orghLevel;
    /** @type {?} */
    OrghlookupComponent.prototype.gridId;
    /** @type {?} */
    OrghlookupComponent.prototype.defaultOrghLevel;
    /** @type {?} */
    OrghlookupComponent.prototype.isfromlookup;
    /** @type {?} */
    OrghlookupComponent.prototype.searchSpecificBranch;
    /** @type {?} */
    OrghlookupComponent.prototype.effdatefilter;
    /** @type {?} */
    OrghlookupComponent.prototype.orghLevelSearch;
    /** @type {?} */
    OrghlookupComponent.prototype.textSearch;
    /** @type {?} */
    OrghlookupComponent.prototype.orghCity;
    /** @type {?} */
    OrghlookupComponent.prototype.state;
    /** @type {?} */
    OrghlookupComponent.prototype.orghZipCode;
    /** @type {?} */
    OrghlookupComponent.prototype.allowedlevel;
    /** @type {?} */
    OrghlookupComponent.prototype.registerOnChangeFn;
    /** @type {?} */
    OrghlookupComponent.prototype.registerOnTouchFn;
    /** @type {?} */
    OrghlookupComponent.prototype.treeData;
    /** @type {?} */
    OrghlookupComponent.prototype.errorText;
    /** @type {?} */
    OrghlookupComponent.prototype.reset;
    /** @type {?} */
    OrghlookupComponent.prototype.lookupEvent;
    /** @type {?} */
    OrghlookupComponent.prototype.openedChange;
    /** @type {?} */
    OrghlookupComponent.prototype.displayFn;
    /** @type {?} */
    OrghlookupComponent.prototype.resultFormatfn;
    /** @type {?} */
    OrghlookupComponent.prototype.search;
    /** @type {?} */
    OrghlookupComponent.prototype.actionChange;
    /** @type {?} */
    OrghlookupComponent.prototype.resetSearch;
    /** @type {?} */
    OrghlookupComponent.prototype.searchClickFn;
    /** @type {?} */
    OrghlookupComponent.prototype.treeView;
    /** @type {?} */
    OrghlookupComponent.prototype.gridView;
    /** @type {?} */
    OrghlookupComponent.prototype.gridEventResponse;
    /** @type {?} */
    OrghlookupComponent.prototype.showSelected;
    /** @type {?} */
    OrghlookupComponent.prototype.getViewSwitchSearchParams;
    /**
     * @type {?}
     * @private
     */
    OrghlookupComponent.prototype.helper;
    /**
     * @type {?}
     * @private
     */
    OrghlookupComponent.prototype.messageService;
}
/**
 * @param {?} options
 * @param {?} value
 * @param {?=} key
 * @return {?}
 */
function getNodeLevelName(options, value, key = 'level') {
    /** @type {?} */
    let level;
    switch (key) {
        case 'code':
            // tslint:disable-next-line: prefer-for-of
            for (let i = 0; i < options.length; i++) {
                /** @type {?} */
                const opt = options[i];
                if (opt.shortCode === value) {
                    level = opt;
                    break;
                }
            }
            break;
        case 'level':
            // tslint:disable-next-line: prefer-for-of
            for (let i = 0; i < options.length; i++) {
                /** @type {?} */
                const opt = options[i];
                if (opt.value === value) {
                    level = opt;
                    break;
                }
            }
        default:
            break;
    }
    return level;
}

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/lookup/lookup.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class LookupModule {
    /**
     * @return {?}
     */
    static forRoot() {
        return {
            ngModule: LookupModule
        };
    }
}
LookupModule.decorators = [
    { type: NgModule, args: [{
                declarations: [CodeLookupComponent, CrudLookupComponent, BaselookupComponent, OrghlookupComponent, OrghlookupSearchComponent,
                    UserLookupComponent],
                imports: [
                    CommonModule,
                    FormsModule,
                    ReactiveFormsModule,
                    MatAutocompleteModule,
                    MatOptionModule,
                    MatChipsModule,
                    MatIconModule,
                    MatFormFieldModule,
                    GridModule,
                    MatTabsModule,
                    DXCDialogModule,
                    ButtonModule,
                    TreeModule,
                    DialogModule,
                    CheckboxModule,
                    DropdownModule,
                    TextinputModule,
                    LabelModule,
                    MatTabsModule,
                    MatSidenavModule,
                    MatTooltipModule
                ],
                exports: [CodeLookupComponent, CrudLookupComponent, UserLookupComponent, OrghlookupComponent],
                providers: [LookupService],
                entryComponents: [
                    CellrenderComponent,
                    SimplecellclickComponent
                ]
            },] }
];

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/timepicker/timepicker.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class TimepickerComponent {
    constructor() {
        this.disabled = false;
        this.defaultTimeChange = new EventEmitter();
        this.arialabel = "";
        this.iconarialabel = "";
        this.min = '00:00';
        this.max = "23:59";
        this.userTime = '';
        this.value = "";
        this._format = 12;
        this.onTouched = (/**
         * @return {?}
         */
        () => { });
        this.onChangeRegister = (/**
         * @param {?} val
         * @return {?}
         */
        (val) => {
        });
        this.timeChanged = (/**
         * @param {?} val
         * @return {?}
         */
        (val) => {
            this.defaultTime = this.convertTimeToUserFormat(val);
            this.onChangeRegister(this.defaultTime);
            this.defaultTimeChange.emit(val);
        });
    }
    /**
     * @return {?}
     */
    get format() {
        return this._format;
    }
    ;
    /**
     * @param {?} val
     * @return {?}
     */
    set format(val) {
        if (val && parseInt(val.toString()) === parseInt(val.toString())) {
            this._format = parseInt(val.toString());
        }
        else {
            this._format = 24;
        }
    }
    ;
    /**
     * @return {?}
     */
    get defaultTime() {
        return this.userTime;
    }
    /**
     * @param {?} val
     * @return {?}
     */
    set defaultTime(val) {
        this.userTime = (!val ? '' : val);
        this.value = this.convertTimeToControlFormat(val);
        this.defaultTimeChange.emit(this.defaultTime);
    }
    /**
     * @return {?}
     */
    ngOnInit() {
    }
    /**
     * @param {?} val
     * @return {?}
     */
    writeValue(val) {
        this.defaultTime = val;
    }
    /**
     * @param {?} fn
     * @return {?}
     */
    registerOnChange(fn) {
        this.onChangeRegister = fn;
    }
    /**
     * @param {?} fn
     * @return {?}
     */
    registerOnTouched(fn) {
        this.onTouched = fn;
    }
    /**
     * @param {?} value
     * @return {?}
     */
    setDisabledState(value) {
        this.disabled = value;
    }
    /**
     * @private
     * @param {?} time
     * @return {?}
     */
    convertTimeToControlFormat(time) {
        /** @type {?} */
        let returnTime = '';
        if (time && time != '') {
            returnTime = (time.substr(0, 2) == '' ? '00:' : time.substr(0, 2).concat(':'));
            returnTime = returnTime.concat(time.substr(2, 2) == '' ? '00' : time.substr(2, 2));
            if (this.format == 12)
                returnTime = returnTime.concat((time.substr(0, 2) == '' ? 0 : parseInt(time.substr(0, 2))) < 12 ? ' AM' : ' PM');
        }
        return returnTime;
    }
    /**
     * @private
     * @param {?} time
     * @return {?}
     */
    convertTimeToUserFormat(time) {
        /** @type {?} */
        let returnTime = '';
        if (time && time != '' && time.split(':').length > 1) {
            /** @type {?} */
            let hours = Number(time.match(/^(\d+)/)[1]);
            /** @type {?} */
            let minutes = Number(time.match(/:(\d+)/)[1]);
            if (this.format == 12) {
                /** @type {?} */
                let sufix = time.match(/\s(.*)$/)[1];
                hours = (sufix == "PM" && hours < 12) ? (hours + 12) : (sufix == "AM" && hours == 12) ? (hours - 12) : hours;
            }
            /** @type {?} */
            let sHours = hours < 10 ? "0".concat(hours.toString()) : hours.toString();
            /** @type {?} */
            let sMinutes = minutes < 10 ? "0".concat(minutes.toString()) : minutes.toString();
            returnTime = (sHours.concat(sMinutes.concat('00')));
        }
        else {
            returnTime = time.concat('');
        }
        return returnTime;
    }
}
TimepickerComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-claims-timepicker',
                template: "<div class=\"mat-form-field-infix border-bottom-timepicker\">\r\n<div  tabindex=\"0\" class=\"time-picker-holder\" enableKeyboardInput=\"true\" [attr.aria-label]=\"arialabel + ' ' + value\">\r\n  <ngx-timepicker-field [format]=\"format\" [toggleIcon]=\"icon\"  [defaultTime]=\"value\" [disabled]=\"disabled\"\r\n  (timeChanged)=\"timeChanged($event)\"></ngx-timepicker-field>\r\n  <ng-template #icon>\r\n    <span class=\"material-icons\" [attr.aria-label]=\"iconarialabel\">query_builder</span>\r\n</ng-template>\r\n</div>\r\n</div>\r\n",
                providers: [{
                        provide: NG_VALUE_ACCESSOR,
                        useExisting: forwardRef((/**
                         * @return {?}
                         */
                        () => TimepickerComponent)),
                        multi: true
                    }],
                styles: [".table{width:unset!important;margin-bottom:1rem;color:#212529}.time-picker-holder:focus{outline:0!important}"]
            }] }
];
/** @nocollapse */
TimepickerComponent.ctorParameters = () => [];
TimepickerComponent.propDecorators = {
    disabled: [{ type: Input }],
    defaultTimeChange: [{ type: Output }],
    arialabel: [{ type: Input }],
    iconarialabel: [{ type: Input }],
    format: [{ type: Input }],
    min: [{ type: Input }],
    max: [{ type: Input }],
    defaultTime: [{ type: Input }]
};
if (false) {
    /** @type {?} */
    TimepickerComponent.prototype.disabled;
    /** @type {?} */
    TimepickerComponent.prototype.defaultTimeChange;
    /** @type {?} */
    TimepickerComponent.prototype.arialabel;
    /** @type {?} */
    TimepickerComponent.prototype.iconarialabel;
    /** @type {?} */
    TimepickerComponent.prototype.min;
    /** @type {?} */
    TimepickerComponent.prototype.max;
    /** @type {?} */
    TimepickerComponent.prototype.userTime;
    /** @type {?} */
    TimepickerComponent.prototype.value;
    /** @type {?} */
    TimepickerComponent.prototype._format;
    /** @type {?} */
    TimepickerComponent.prototype.onTouched;
    /** @type {?} */
    TimepickerComponent.prototype.onChangeRegister;
    /** @type {?} */
    TimepickerComponent.prototype.timeChanged;
    /* Skipping unhandled member: ;*/
    /* Skipping unhandled member: ;*/
}

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/timepicker/timepicker.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class TimepickerModule {
    /**
     * @return {?}
     */
    static forRoot() {
        return {
            ngModule: TimepickerModule
        };
    }
}
TimepickerModule.decorators = [
    { type: NgModule, args: [{
                declarations: [TimepickerComponent],
                imports: [
                    CommonModule,
                    FormsModule,
                    NgxMaterialTimepickerModule
                ],
                exports: [TimepickerComponent, NgxMaterialTimepickerModule]
            },] }
];

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/datepicker/date.validator.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
/** @type {?} */
const AppDateFormat = {
    parse: {
        dateInput: 'DD/MM/YYYY',
    },
    display: {
        dateInput: 'DD/MM/YYYY',
        monthYearLabel: 'MMM YYYY',
        dateA11yLabel: 'LL',
        monthYearA11yLabel: 'MMMM YYYY',
    },
};

/**
 * @fileoverview added by tsickle
 * Generated from: lib/helpers/date/helper.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
/** @type {?} */
const moment = moment_;
class Helper {
    /**
     * @param {?} config
     * @param {?} messageService
     * @param {?} datePipe
     * @param {?} _localStorageService
     */
    constructor(config, messageService, datePipe, _localStorageService) {
        this.config = config;
        this.messageService = messageService;
        this.datePipe = datePipe;
        this._localStorageService = _localStorageService;
    }
    /**
     * @param {?} date
     * @param {?} userFormat
     * @return {?}
     */
    convertDateToControlFormat(date, userFormat) {
        /** @type {?} */
        let returnDate;
        if (date && date != '') {
            /** @type {?} */
            let year = date.substring(0, 4);
            /** @type {?} */
            let month = (parseInt(date.substring(4, 6)) - 1).toString();
            /** @type {?} */
            let day = date.substring(6, 8);
            /** @type {?} */
            let dateDbDate = new Date(parseInt(year), parseInt(month), parseInt(day));
            returnDate = this.datePipe.transform(dateDbDate, userFormat);
        }
        return returnDate;
    }
    /**
     * @param {?} dateValue
     * @return {?}
     */
    convertDateToUserFormat(dateValue) {
        /** @type {?} */
        let returnDate = '';
        if (dateValue && dateValue != null) {
            /** @type {?} */
            let monthYear = dateValue.getMonth() + 1;
            /** @type {?} */
            let month = monthYear < 10 ? '0' + monthYear : monthYear;
            /** @type {?} */
            let day = dateValue.getDate() < 10 ? '0' + dateValue.getDate() : dateValue.getDate();
            /** @type {?} */
            let year = dateValue.getFullYear();
            returnDate = `${year}${month}${day}`;
        }
        return returnDate;
    }
    /**
     * @param {?} dateValue
     * @return {?}
     */
    convertDateToUserFormatString(dateValue) {
        /** @type {?} */
        let returnDate = '';
        if (dateValue && dateValue != null) {
            /** @type {?} */
            let year = dateValue.substring(6, 10);
            /** @type {?} */
            let month = dateValue.substring(3, 5);
            /** @type {?} */
            let day = dateValue.substring(0, 2);
            return `${year}${month}${day}`;
        }
        return returnDate;
    }
    /**
     * @param {?} dateValue
     * @param {?} userFormat
     * @return {?}
     */
    dateLostFocus(dateValue, userFormat) {
        /** @type {?} */
        var format = userFormat.replace('YYYY', 'yy').replace('yyyy', 'yy');
        /** @type {?} */
        var format1 = format.substr(0, 2).toUpperCase();
        /** @type {?} */
        var format2 = format.substr(3, 2).toUpperCase();
        /** @type {?} */
        var format3 = format.substr(6, 4).toUpperCase();
        /** @type {?} */
        var sDateSeparator = format.substr(2, 1);
        /** @type {?} */
        var iDayPos = 0;
        /** @type {?} */
        var iMonthPos = 0;
        /** @type {?} */
        var d = new Date(1999, 11, 22);
        /** @type {?} */
        var s = d.toLocaleString();
        /** @type {?} */
        var sRet = '';
        /** @type {?} */
        var sDate = dateValue;
        if (sDate == '') {
            return '';
        }
        if (sDate.length == 4 && sDate.indexOf('/') == -1) {
            sDate = '0' + sDate.substr(0, 1) + '/' + '0' + sDate.substr(1, 1) + '/' + sDate.substr(2, 2);
        }
        else if (sDate.length == 6 && sDate.indexOf('/') == -1) {
            sDate = sDate.substr(0, 2) + '/' + sDate.substr(2, 2) + '/' + sDate.substr(4, 4);
        }
        else if (sDate.length == 8 && sDate.indexOf('/') == -1) {
            if (format1 != 'YY') {
                sDate = sDate.substr(0, 2) + '/' + sDate.substr(2, 2) + '/' + sDate.substr(4, 4);
            }
            else {
                if (format2 == 'MM' || format2 == 'mm')
                    sDate = sDate.substr(0, 4) + '/' + sDate.substr(4, 2) + '/' + sDate.substr(6, 2);
                else
                    sDate = sDate.substr(0, 4) + '/' + sDate.substr(6, 2) + '/' + sDate.substr(4, 2);
            }
        }
        else if (sDate.length == 10 && sDate.indexOf('/') == -1) {
            /** @type {?} */
            var re = new RegExp('\\' + sDateSeparator, 'g');
            /** @type {?} */
            var stringSep = '/';
            sDate = sDate.replace(re, stringSep);
        }
        /** @type {?} */
        var iMonth = 0;
        /** @type {?} */
        var iDay = 0;
        /** @type {?} */
        var iYear = 0;
        /** @type {?} */
        var monthDays = new Array(31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31);
        iDayPos = s.indexOf('22');
        iMonthPos = s.indexOf('11');
        sDateSeparator = '/';
        /** @type {?} */
        var sArr = sDate.split(sDateSeparator);
        /** @type {?} */
        var dArr = new Array();
        if (sArr.length == 3) {
            //Rakhel - Modified for ML - Start
            if (format1.substring(0, 1) === 'D') {
                dArr[1] = new String(parseInt(sArr[0], 10));
                if (format3.substring(0, 1) === 'Y') {
                    // ddmmyy
                    dArr[0] = new String(parseInt(sArr[1], 10));
                    dArr[2] = new String(parseInt(sArr[2], 10));
                }
                else {
                    //ddyymm
                    dArr[0] = new String(parseInt(sArr[2], 10));
                    dArr[2] = new String(parseInt(sArr[1], 10));
                }
            }
            if (format1.substring(0, 1) === 'M') {
                dArr[0] = new String(parseInt(sArr[0], 10));
                if (format3.substring(0, 1) === 'Y') {
                    // mmddyy
                    dArr[1] = new String(parseInt(sArr[1], 10));
                    dArr[2] = new String(parseInt(sArr[2], 10));
                }
                else {
                    //mmyydd
                    dArr[1] = new String(parseInt(sArr[2], 10));
                    dArr[2] = new String(parseInt(sArr[1], 10));
                }
            }
            if (format1.substring(0, 1) === 'Y') {
                dArr[2] = new String(parseInt(sArr[0], 10));
                if (format3.substring(0, 1) === 'M') {
                    // yyddmm
                    dArr[1] = new String(parseInt(sArr[1], 10));
                    dArr[0] = new String(parseInt(sArr[2], 10));
                }
                else {
                    //yymmdd
                    dArr[1] = new String(parseInt(sArr[2], 10));
                    dArr[0] = new String(parseInt(sArr[1], 10));
                }
            }
            dArr[2] = this.Get4DigitYear(dArr[2]);
            /** @type {?} */
            var valid = true;
            if (dArr[0] < 1 || dArr[0] > 12)
                valid = false;
            else if (dArr[1] < 1 || dArr[1] > 31)
                valid = false;
            else if (dArr[2] < 1900 || dArr[2] > 9999)
                valid = false;
            else if ((dArr[0] == 4 || dArr[0] == 6 || dArr[0] == 9 || dArr[0] == 11) && dArr[1] > 30)
                valid = false;
            else if (dArr[0] == 2 && (dArr[2] % 400 == 0 || dArr[2] % 4 == 0) && dArr[2] % 100 != 0 && dArr[1] > 29)
                valid = false;
            else if (dArr[0] == 2 && dArr[2] % 100 == 0 && dArr[1] > 29)
                valid = false;
            if (!valid || (dateValue instanceof Date && dateValue.getFullYear() < 1990)) {
                /** @type {?} */
                var msg = 'Please enter a valid date greater than or equal to ' + this.datePipe.transform(new Date(1900, 0, 1), userFormat);
                this.messageService.Error(msg);
                return '';
            }
            /** @type {?} */
            var inst = Object();
            inst.currentDay = parseInt(dArr[1]);
            inst.currentMonth = parseInt(dArr[0]) - 1;
            inst.currentYear = parseInt(dArr[2]);
            if (isNaN(inst.currentDay) || isNaN(inst.currentMonth) || isNaN(inst.currentYear)) {
                return '';
            }
            if (inst.currentDay < 10) {
                inst.currentDay = '0' + inst.currentDay;
            }
            if (inst.currentMonth < 10) {
                inst.currentMonth = '0' + inst.currentMonth;
            }
            /** @type {?} */
            var newDate = new Date(inst.currentYear, inst.currentMonth, inst.currentDay);
            /** @type {?} */
            var dateStr = this.datePipe.transform(newDate, userFormat);
            return dateStr;
        }
        else {
            return '';
        }
    }
    /**
     * @private
     * @param {?} sInputYear
     * @return {?}
     */
    Get4DigitYear(sInputYear) {
        /** @type {?} */
        var sGuessedYear = sInputYear;
        /** @type {?} */
        var dCurrentDate = this.getSystemOverrideDate();
        //var dCurrentDate = new Date();
        /** @type {?} */
        var iCurrentYear = dCurrentDate.getFullYear();
        /** @type {?} */
        var sCurrentYear = new String(iCurrentYear);
        if (sInputYear.length == 1) {
            sInputYear = '0' + sInputYear;
        }
        if (sInputYear.length < 3) {
            sGuessedYear = sCurrentYear.substr(0, 4 - sInputYear.length) + sInputYear;
            /** @type {?} */
            var iGuessedYear = parseInt(sGuessedYear);
            if (iGuessedYear - iCurrentYear > 20) {
                iGuessedYear = iGuessedYear - 100;
                sGuessedYear = new String(iGuessedYear);
            }
        }
        return sGuessedYear;
    }
    /**
     * @return {?}
     */
    getSystemOverrideDate() {
        /** @type {?} */
        var dCurrentDateTime = new Date();
        /** @type {?} */
        let sSystemDate = this._localStorageService.get('systemOverrideDate');
        if (!sSystemDate) {
            return dCurrentDateTime;
        }
        else {
            /** @type {?} */
            var overrideDate = new Date(sSystemDate.toString());
            if (!(overrideDate instanceof Date && overrideDate)) {
                return dCurrentDateTime;
            }
            else {
                /** @type {?} */
                var _dSystemDate = new Date(sSystemDate.toString());
                _dSystemDate.setHours(dCurrentDateTime.getHours());
                _dSystemDate.setMinutes(dCurrentDateTime.getMinutes());
                _dSystemDate.setSeconds(dCurrentDateTime.getSeconds());
                _dSystemDate.setMilliseconds(dCurrentDateTime.getMilliseconds());
                return _dSystemDate;
            }
        }
    }
}
Helper.decorators = [
    { type: Injectable, args: [{
                providedIn: 'root'
            },] }
];
/** @nocollapse */
Helper.ctorParameters = () => [
    { type: ConfigurationsetupService },
    { type: MessageService },
    { type: DatePipe },
    { type: LocalStorageService }
];
/** @nocollapse */ Helper.ngInjectableDef = ɵɵdefineInjectable({ factory: function Helper_Factory() { return new Helper(ɵɵinject(ConfigurationsetupService), ɵɵinject(MessageService), ɵɵinject(DatePipe), ɵɵinject(LocalStorageService)); }, token: Helper, providedIn: "root" });
if (false) {
    /**
     * @type {?}
     * @private
     */
    Helper.prototype.config;
    /**
     * @type {?}
     * @private
     */
    Helper.prototype.messageService;
    /**
     * @type {?}
     * @private
     */
    Helper.prototype.datePipe;
    /**
     * @type {?}
     * @private
     */
    Helper.prototype._localStorageService;
}

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/datepicker/datepicker.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
/** @type {?} */
const moment$1 = moment_;
class DatepickerComponent extends BaseComponent {
    /**
     * @param {?} config
     * @param {?} messageService
     * @param {?} datePipe
     * @param {?} _localStorageService
     * @param {?} helper
     */
    constructor(config, messageService, datePipe, _localStorageService, helper) {
        super();
        this.config = config;
        this.messageService = messageService;
        this.datePipe = datePipe;
        this._localStorageService = _localStorageService;
        this.helper = helper;
        this.disabled = false;
        this.view = 'month';
        this.seletiondisabled = false;
        this.startDate = new Date();
        this.label = '';
        this.iconSrc = '';
        this.size = 'fillParent';
        this.name = '';
        this.disableRipple = false;
        this.defaultDateChange = new EventEmitter();
        this.dateOnBlur = new EventEmitter();
        this.userDate = '';
        this.onTouched = (/**
         * @return {?}
         */
        () => { });
        this.onChangeRegister = (/**
         * @param {?} val
         * @return {?}
         */
        (val) => {
        });
        this.formAtDateStrtoObj = (/**
         * @param {?} dateStr
         * @param {?} format
         * @return {?}
         */
        (dateStr, format) => {
            if (dateStr) {
                if (dateStr.toString().length == 10) {
                    return ((/** @type {?} */ (moment$1(dateStr, format.toUpperCase()))))._d;
                }
            }
        });
        /** @type {?} */
        const currentYear = new Date().getFullYear();
        this.min = new Date(1900, 0, 1);
        this.max = new Date(currentYear + 100, 11, 31);
    }
    /**
     * @return {?}
     */
    get Date() {
        return this.userDate;
    }
    /**
     * @param {?} val
     * @return {?}
     */
    set Date(val) {
        if (val && val != '') {
            this.value = this.helper.dateLostFocus(val, this.userFormat);
            if (this.value == '') {
                this.userDate = '';
                this.value = null;
            }
            /** @type {?} */
            let ustDate = '';
            if (this.value && this.value != null) {
                ustDate = this.helper.convertDateToUserFormat(this.formAtDateStrtoObj(this.value, this.userFormat));
                this.userDate = this.value;
            }
        }
        else {
            this.value = null;
            this.userDate = '';
        }
    }
    /**
     * @return {?}
     */
    get format() {
        return this._format;
    }
    /**
     * @param {?} val
     * @return {?}
     */
    set format(val) {
        this._format = val;
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        this.userFormat = (this._format && this._format != '') ? this._format : 'MM/dd/yyyy';
        this._format = this.userFormat;
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    onKeyPress($event) {
        /** @type {?} */
        var keyCode = $event.keyCode || $event.charCode;
        /** @type {?} */
        var value = String.fromCharCode(keyCode);
        if (!$event.ctrlKey && !value.match(/^[0-9\/]+$/) && keyCode != 9 && keyCode != 37 &&
            keyCode != 39 && keyCode != 8 && keyCode != 46 && keyCode != 35 && keyCode != 36) {
            $event.preventDefault();
        }
    }
    /**
     * @param {?} event
     * @return {?}
     */
    onBlurHandler(event) {
        if (event != '' && event != null) {
            this.Date = event;
        }
        else {
            this.Date = '';
        }
        this.onChangeRegister(this.Date);
    }
    /**
     * @param {?} event
     * @return {?}
     */
    onChange(event) {
        if (event.dateValue instanceof Date) {
            this.Date = this.datePipe.transform(event.dateValue, this.userFormat);
        }
        else if (event.stringValue.length > 10) {
            this.Date = event.stringValue.substring(0, 10);
        }
        else if (event.stringValue.length == 0) {
            this.Date = '';
        }
        else {
            this.value = event.stringValue;
            this.onChangeRegister(this.Date);
            return false;
        }
        this.onChangeRegister(this.Date);
    }
    /**
     * @param {?} val
     * @return {?}
     */
    writeValue(val) {
        if (val && val != '') {
            this.Date = val; ///this.helper.convertDateToControlFormat(val, this.userFormat);
        }
        else {
            this.Date = null;
        }
    }
    /**
     * @param {?} fn
     * @return {?}
     */
    registerOnChange(fn) {
        this.onChangeRegister = fn;
    }
    /**
     * @param {?} fn
     * @return {?}
     */
    registerOnTouched(fn) {
        this.onTouched = fn;
    }
    /**
     * @param {?} value
     * @return {?}
     */
    setDisabledState(value) {
        this.disabled = value;
    }
}
DatepickerComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-claims-datepicker',
                template: "<dxc-date  [format]='_format' [iconSrc]=\"iconSrc\" [name]=\"name\"\r\n[disabled]=\"disabled\" [required]=\"required\" \u00A0[disableRipple]=\"disableRipple\"\r\n(keypress)=\"onKeyPress($event)\" [size]=\"size\" [value]='value'\r\n(onBlur)=\"onBlurHandler($event)\"\r\n(onInputChange)=\"onChange($event)\" [arialabelledby]=\"arialabelledby\">\r\n</dxc-date>\r\n",
                providers: [{
                        provide: NG_VALUE_ACCESSOR,
                        useExisting: forwardRef((/**
                         * @return {?}
                         */
                        () => DatepickerComponent)),
                        multi: true
                    }, DatePipe, Helper],
                styles: [""]
            }] }
];
/** @nocollapse */
DatepickerComponent.ctorParameters = () => [
    { type: ConfigurationsetupService },
    { type: MessageService },
    { type: DatePipe },
    { type: LocalStorageService },
    { type: Helper }
];
DatepickerComponent.propDecorators = {
    disabled: [{ type: Input }],
    view: [{ type: Input }],
    seletiondisabled: [{ type: Input }],
    startDate: [{ type: Input }],
    min: [{ type: Input }],
    max: [{ type: Input }],
    label: [{ type: Input }],
    iconSrc: [{ type: Input }],
    required: [{ type: Input }],
    size: [{ type: Input }],
    name: [{ type: Input }],
    disableRipple: [{ type: Input }],
    arialabelledby: [{ type: Input }],
    defaultDateChange: [{ type: Output }],
    dateOnBlur: [{ type: Output }],
    Date: [{ type: Input }],
    format: [{ type: Input }]
};
if (false) {
    /** @type {?} */
    DatepickerComponent.prototype.disabled;
    /** @type {?} */
    DatepickerComponent.prototype.view;
    /** @type {?} */
    DatepickerComponent.prototype.seletiondisabled;
    /** @type {?} */
    DatepickerComponent.prototype.startDate;
    /** @type {?} */
    DatepickerComponent.prototype.min;
    /** @type {?} */
    DatepickerComponent.prototype.max;
    /** @type {?} */
    DatepickerComponent.prototype.label;
    /** @type {?} */
    DatepickerComponent.prototype.iconSrc;
    /** @type {?} */
    DatepickerComponent.prototype.required;
    /** @type {?} */
    DatepickerComponent.prototype.size;
    /** @type {?} */
    DatepickerComponent.prototype.name;
    /** @type {?} */
    DatepickerComponent.prototype.disableRipple;
    /** @type {?} */
    DatepickerComponent.prototype.arialabelledby;
    /** @type {?} */
    DatepickerComponent.prototype.defaultDateChange;
    /** @type {?} */
    DatepickerComponent.prototype.dateOnBlur;
    /** @type {?} */
    DatepickerComponent.prototype.userDate;
    /** @type {?} */
    DatepickerComponent.prototype.value;
    /** @type {?} */
    DatepickerComponent.prototype._format;
    /** @type {?} */
    DatepickerComponent.prototype.userFormat;
    /** @type {?} */
    DatepickerComponent.prototype.systemOverrideDate;
    /** @type {?} */
    DatepickerComponent.prototype.userCulture;
    /** @type {?} */
    DatepickerComponent.prototype.userIgnoreSsnChecking;
    /** @type {?} */
    DatepickerComponent.prototype.onTouched;
    /** @type {?} */
    DatepickerComponent.prototype.onChangeRegister;
    /** @type {?} */
    DatepickerComponent.prototype.formAtDateStrtoObj;
    /**
     * @type {?}
     * @private
     */
    DatepickerComponent.prototype.config;
    /**
     * @type {?}
     * @private
     */
    DatepickerComponent.prototype.messageService;
    /**
     * @type {?}
     * @private
     */
    DatepickerComponent.prototype.datePipe;
    /**
     * @type {?}
     * @private
     */
    DatepickerComponent.prototype._localStorageService;
    /**
     * @type {?}
     * @private
     */
    DatepickerComponent.prototype.helper;
}

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/datepicker/datepicker.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
const ɵ0 = { appearance: 'fill' }, ɵ1 = AppDateFormat;
class DatepickerModule {
    /**
     * @return {?}
     */
    static forRoot() {
        return {
            ngModule: DatepickerModule
        };
    }
}
DatepickerModule.decorators = [
    { type: NgModule, args: [{
                declarations: [DatepickerComponent],
                imports: [
                    CommonModule,
                    FormsModule,
                    DxcDateModule
                ],
                exports: [DatepickerComponent],
                providers: [DatePipe,
                    { provide: MAT_FORM_FIELD_DEFAULT_OPTIONS, useValue: ɵ0 },
                    { provide: MAT_DATE_LOCALE, useValue: "en-GB" },
                    {
                        provide: DateAdapter,
                        useClass: MomentDateAdapter,
                        deps: [MAT_DATE_LOCALE]
                    },
                    { provide: MAT_DATE_FORMATS, useValue: ɵ1 }
                ]
            },] }
];

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/textarea/textarea.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class TextareaComponent {
    constructor() {
        this.autosizeMaxRows = 5;
        this.autosizeMinRows = 2;
        this.textareaAutosize = true;
        this.value = '';
        this.valueChange = new EventEmitter();
        this.disabled = false;
        this.onTouched = (/**
         * @return {?}
         */
        () => { });
        this.onChangeRegister = (/**
         * @param {?} val
         * @return {?}
         */
        (val) => { });
        this.onChanges = (/**
         * @param {?} value
         * @return {?}
         */
        (value) => {
            this.value = value;
            this.valueChange.emit(value);
            this.onChangeRegister(value);
        });
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    onChanged($event) {
        this.value = $event.target.value;
        this.valueChange.emit(this.value);
        this.onChangeRegister(this.value);
    }
    /**
     * @param {?} val
     * @return {?}
     */
    writeValue(val) {
        this.value = val;
    }
    /**
     * @param {?} fn
     * @return {?}
     */
    registerOnChange(fn) {
        this.onChangeRegister = fn;
    }
    /**
     * @param {?} fn
     * @return {?}
     */
    registerOnTouched(fn) {
        this.onTouched = fn;
    }
    /**
     * @param {?} boolv
     * @return {?}
     */
    setDisabledState(boolv) {
        this.disabled = boolv;
    }
}
TextareaComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-claims-textarea',
                template: "<mat-form-field class=\"area-description\">\r\n  <textarea type=\"textarea\" class=\"mt-n4 pt-4 cdk-textarea-autosize-measuring\" matInput matTextareaAutosize [value]=\"value\" (input)=\"onChanged($event)\" [attr.id]=\"id\"\r\n    [matAutosizeMaxRows]=\"autosizeMaxRows\" [attr.maxlength]=\"maxLength\" [attr.aria-label]=\"label\" [attr.aria-labelledby]=\"arialabelledby\"\r\n    [disabled]=\"disabled\" [matAutosizeMinRows]=\"autosizeMinRows\" [matTextareaAutosize]=\"textareaAutosize\"></textarea>\r\n</mat-form-field>\r\n",
                providers: [{
                        provide: NG_VALUE_ACCESSOR,
                        useExisting: forwardRef((/**
                         * @return {?}
                         */
                        () => TextareaComponent)),
                        multi: true
                    }],
                styles: ["textarea.cdk-textarea-autosize{resize:auto!important;height:55px;min-height:52px!important}"]
            }] }
];
/** @nocollapse */
TextareaComponent.ctorParameters = () => [];
TextareaComponent.propDecorators = {
    id: [{ type: Input }],
    autosizeMaxRows: [{ type: Input }],
    autosizeMinRows: [{ type: Input }],
    textareaAutosize: [{ type: Input }],
    value: [{ type: Input }],
    valueChange: [{ type: Output }],
    arialabelledby: [{ type: Input }],
    label: [{ type: Input }],
    disabled: [{ type: Input }],
    maxLength: [{ type: Input }]
};
if (false) {
    /** @type {?} */
    TextareaComponent.prototype.id;
    /** @type {?} */
    TextareaComponent.prototype.autosizeMaxRows;
    /** @type {?} */
    TextareaComponent.prototype.autosizeMinRows;
    /** @type {?} */
    TextareaComponent.prototype.textareaAutosize;
    /** @type {?} */
    TextareaComponent.prototype.value;
    /** @type {?} */
    TextareaComponent.prototype.valueChange;
    /** @type {?} */
    TextareaComponent.prototype.arialabelledby;
    /** @type {?} */
    TextareaComponent.prototype.label;
    /** @type {?} */
    TextareaComponent.prototype.disabled;
    /** @type {?} */
    TextareaComponent.prototype.maxLength;
    /** @type {?} */
    TextareaComponent.prototype.onTouched;
    /** @type {?} */
    TextareaComponent.prototype.onChangeRegister;
    /** @type {?} */
    TextareaComponent.prototype.onChanges;
}

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/textarea/textarea.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class TextareaModule {
    /**
     * @return {?}
     */
    static forRoot() {
        return {
            ngModule: TextareaModule
        };
    }
}
TextareaModule.decorators = [
    { type: NgModule, args: [{
                declarations: [TextareaComponent],
                imports: [
                    CommonModule,
                    MatInputModule
                ],
                exports: [TextareaComponent]
            },] }
];

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/error-template.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class ShowErrorsComponent {
    /**
     * @return {?}
     */
    shouldShowErrors() {
        return this.control &&
            this.control.errors &&
            (this.control.dirty || this.control.touched);
    }
    /**
     * @return {?}
     */
    listOfErrors() {
        return Object.keys(this.control.errors)
            .map((/**
         * @param {?} field
         * @return {?}
         */
        field => this.getMessage(field, this.control.errors[field])));
    }
    /**
     * @private
     * @param {?} type
     * @param {?} params
     * @return {?}
     */
    getMessage(type, params) {
        return ShowErrorsComponent.errorMessages[type];
    }
}
ShowErrorsComponent.errorMessages = {
    required: 'This field is required'
};
ShowErrorsComponent.decorators = [
    { type: Component, args: [{
                selector: 'show-errors',
                template: `
   <ul *ngIf="shouldShowErrors()">
     <li style="color: red" *ngFor="let error of listOfErrors()">{{error}}</li>
   </ul>
 `
            }] }
];
ShowErrorsComponent.propDecorators = {
    control: [{ type: Input }]
};
if (false) {
    /**
     * @type {?}
     * @private
     */
    ShowErrorsComponent.errorMessages;
    /**
     * @type {?}
     * @private
     */
    ShowErrorsComponent.prototype.control;
}

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/confirmation-dialog/confirmation-dialog.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
/**
 * @record
 */
function DialogData() { }
if (false) {
    /** @type {?} */
    DialogData.prototype.cancelText;
    /** @type {?} */
    DialogData.prototype.confirmText;
    /** @type {?} */
    DialogData.prototype.message;
    /** @type {?} */
    DialogData.prototype.title;
}
class ConfirmationDialogComponent {
    /**
     * @param {?} data
     * @param {?} mdDialogRef
     */
    constructor(data, mdDialogRef) {
        this.data = data;
        this.mdDialogRef = mdDialogRef;
    }
    /**
     * @return {?}
     */
    cancel() {
        this.close(false);
    }
    /**
     * @param {?} value
     * @return {?}
     */
    close(value) {
        this.mdDialogRef.close(value);
    }
    /**
     * @return {?}
     */
    confirm() {
        this.close(true);
    }
    /**
     * @return {?}
     */
    onEsc() {
        this.close(false);
    }
}
ConfirmationDialogComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-claims-confirmation-dialog',
                template: "<div class=\"header\">\r\n  <h1 id=\"confirm-dialog-header\" class=\"border-bottom\" mat-dialog-title>{{ data.title }}</h1>\r\n</div>\r\n<div mat-dialog-content>\r\n  <p id=\"confirm-dialog-desc\" class=\"dialog-message\">{{ data.message }}</p>\r\n</div>\r\n<div mat-dialog-actions>\r\n  <button class=\"btn btn-cancel\" matTooltip=\"{{data.cancelText}}\" (click)=\"cancel()\">{{data.cancelText}}</button>\r\n  <button class=\"btn btn-confirm\" matTooltip=\"{{data.confirmText}}\" (click)=\"confirm()\">{{data.confirmText}}</button>\r\n</div>\r\n",
                styles: [".btn-confirm{background-color:#145388;color:#fff}"]
            }] }
];
/** @nocollapse */
ConfirmationDialogComponent.ctorParameters = () => [
    { type: undefined, decorators: [{ type: Inject, args: [MAT_DIALOG_DATA,] }] },
    { type: MatDialogRef }
];
ConfirmationDialogComponent.propDecorators = {
    onEsc: [{ type: HostListener, args: ["keydown.esc",] }]
};
if (false) {
    /** @type {?} */
    ConfirmationDialogComponent.prototype.data;
    /**
     * @type {?}
     * @private
     */
    ConfirmationDialogComponent.prototype.mdDialogRef;
}

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/confirmation-dialog/confirmation-dialog.service.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class ConfirmationDialogService {
    /**
     * @param {?} dialog
     */
    constructor(dialog) {
        this.dialog = dialog;
    }
    /**
     * @param {?} options
     * @return {?}
     */
    confirm(options) {
        /** @type {?} */
        const dialogwidth = '40vw';
        this.dialogRef = this.dialog.open(ConfirmationDialogComponent, {
            data: {
                title: options.title,
                message: options.message,
                cancelText: options.cancelText,
                confirmText: options.confirmText
            },
            ariaLabel: options.title + ' ' + options.message,
            autoFocus: false,
            width: options.dialogwidth ? options.dialogwidth : dialogwidth
        });
    }
    /**
     * @return {?}
     */
    confirmed() {
        return this.dialogRef.afterClosed().pipe(take(1), map((/**
         * @param {?} res
         * @return {?}
         */
        res => {
            return res;
        })));
    }
}
ConfirmationDialogService.decorators = [
    { type: Injectable, args: [{
                providedIn: 'root'
            },] }
];
/** @nocollapse */
ConfirmationDialogService.ctorParameters = () => [
    { type: MatDialog }
];
/** @nocollapse */ ConfirmationDialogService.ngInjectableDef = ɵɵdefineInjectable({ factory: function ConfirmationDialogService_Factory() { return new ConfirmationDialogService(ɵɵinject(MatDialog$1)); }, token: ConfirmationDialogService, providedIn: "root" });
if (false) {
    /** @type {?} */
    ConfirmationDialogService.prototype.dialogRef;
    /**
     * @type {?}
     * @private
     */
    ConfirmationDialogService.prototype.dialog;
}

/**
 * @fileoverview added by tsickle
 * Generated from: lib/services/crud-table/crud-table.service.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class CrudTableService {
    /**
     * @param {?} callService
     * @param {?} configuration
     */
    constructor(callService, configuration) {
        this.callService = callService;
        this.configuration = configuration;
    }
    /**
     * @param {?} request
     * @return {?}
     */
    getData(request) {
        /** @type {?} */
        const url = request.url;
        switch (request.methodtype) {
            case EMethod.POST:
                return this.callService.post(url, request.body, request.params);
                break;
            default:
                return this.callService.get(url, request.params);
                break;
        }
    }
    /**
     * @param {?} request
     * @param {?} data
     * @return {?}
     */
    saveData(request, data) {
        /** @type {?} */
        const url = request.url;
        switch (request.methodtype) {
            case EMethod.POST:
                return this.callService.post(url, data, request.params);
                break;
            case EMethod.PATCH:
                return this.callService.patch(url, data);
                break;
            case EMethod.DELETE:
                return this.callService.delete(url);
                break;
            case EMethod.PUT:
                return this.callService.put(url, data);
                break;
        }
    }
    /**
     * @param {?} request
     * @param {?} identifier
     * @param {?} row
     * @return {?}
     */
    deleteData(request, identifier, row) {
        /** @type {?} */
        const url = request.url.replace('{' + identifier + '}', row[identifier]);
        return this.callService.delete(url);
    }
}
CrudTableService.decorators = [
    { type: Injectable }
];
/** @nocollapse */
CrudTableService.ctorParameters = () => [
    { type: HttpcallService },
    { type: ConfigurationsetupService }
];
if (false) {
    /**
     * @type {?}
     * @private
     */
    CrudTableService.prototype.callService;
    /**
     * @type {?}
     * @private
     */
    CrudTableService.prototype.configuration;
}

/**
 * @fileoverview added by tsickle
 * Generated from: lib/helpers/crud-grid/crud-grid-helper.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class CrudGridHelper {
    constructor() {
        this.calculateTableHeight = (/**
         * @param {?} dataSource
         * @return {?}
         */
        (dataSource) => {
            /** @type {?} */
            let rowsCount = dataSource.length;
            /** @type {?} */
            let tableHeight = ((rowsCount * 48) + 65) + 'px';
            if (rowsCount > 10) {
                tableHeight = ((9 * 48) + 65) + 'px';
            }
            return tableHeight;
        });
        this.calculateFormHeight = (/**
         * @param {?} isExpand
         * @param {?} tableHeight
         * @return {?}
         */
        (isExpand, tableHeight) => {
            /** @type {?} */
            let height = parseInt(tableHeight.substring(0, tableHeight.length - 2));
            tableHeight = (isExpand ? (height + 290) : (height - 290)) + 'px';
            return tableHeight;
        });
    }
}
CrudGridHelper.decorators = [
    { type: Injectable, args: [{
                providedIn: 'root'
            },] }
];
/** @nocollapse */ CrudGridHelper.ngInjectableDef = ɵɵdefineInjectable({ factory: function CrudGridHelper_Factory() { return new CrudGridHelper(); }, token: CrudGridHelper, providedIn: "root" });
if (false) {
    /** @type {?} */
    CrudGridHelper.prototype.calculateTableHeight;
    /** @type {?} */
    CrudGridHelper.prototype.calculateFormHeight;
}

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/crud-table/crud-table.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
/** @type {?} */
const ResourceRequest$1 = {
    url: '',
    methodtype: EMethod.GET
};
/** @type {?} */
const GridStateRequest$1 = {
    url: '',
    methodtype: EMethod.GET
};
/** @type {?} */
const UserGridStateRequest = {
    url: '',
    methodtype: EMethod.GET
};
/** @type {?} */
const UserGridRequest = {
    url: '',
    methodtype: EMethod.GET,
};
/** @type {?} */
const OrghResourceRequest = {
    url: '',
    methodtype: EMethod.GET
};
/** @type {?} */
const TreeSourceRequest = {
    url: '',
    methodtype: EMethod.GET,
    params: new HttpParams()
};
/** @type {?} */
const OrghGridStateRequest = {
    url: '',
    methodtype: EMethod.GET
};
class AssureCrudTableComponent {
    /**
     * @param {?} fb
     * @param {?} dialog
     * @param {?} helper
     * @param {?} messageService
     * @param {?} confirmationDialogService
     * @param {?} config
     * @param {?} crudHelper
     * @param {?} elRef
     * @param {?} dateHelper
     * @param {?} _localStorageService
     */
    constructor(fb, dialog, helper, messageService, confirmationDialogService, config, crudHelper, elRef, dateHelper, _localStorageService) {
        this.fb = fb;
        this.dialog = dialog;
        this.helper = helper;
        this.messageService = messageService;
        this.confirmationDialogService = confirmationDialogService;
        this.config = config;
        this.crudHelper = crudHelper;
        this.elRef = elRef;
        this.dateHelper = dateHelper;
        this._localStorageService = _localStorageService;
        this.allowpagination = false;
        this.searchable = true;
        this.allowserverSideRequest = false;
        this.isAddRequired = false;
        this.isPopupVisible = false;
        this.isEditRequired = false;
        this.isDeleteRequired = false;
        this.uniqueIdentifier = '';
        //Child to Parent
        this.action = new EventEmitter();
        this.customColumnRenderer = new EventEmitter();
        this.formControlUpdater = new EventEmitter();
        this.stateChange = new EventEmitter();
        this.displayedColumns = null;
        this.dateFields = [];
        this.paginationOptions = [];
        this.selectedRowIndex = -1;
        this.expandedElement = null;
        this.loaded = false;
        this.dataSource = new MatTableDataSource(null);
        this.fieldsType = EFieldsType;
        this.viewMode = ViewMode[ViewMode.TAB];
        this.isUnSavedData = false;
        this.gridStateRequest = GridStateRequest$1;
        this.userGridStateRequest = UserGridStateRequest;
        this.resourceRequest = ResourceRequest$1;
        this.lookupResourceRequest = ResourceRequest$1;
        this.lookupMode = Mode;
        this.GridModeValues = GridMode;
        this.lookupType = ELookupType;
        this.distributionValue = { id: 0, desc: '', shortCode: '', table: '' };
        this.isEditForm = false;
        this.showPopup = false;
        this.fieldOptions = [];
        this.userGridRequest = UserGridRequest;
        this.orghgridStateRequest = OrghGridStateRequest;
        this.treeSourceRequest = TreeSourceRequest;
        this.orghresourceRequest = OrghResourceRequest;
        this.columnsarray = [];
        this.editablefieldsArray = [];
        this.topNode = [{
                name: 'Organization Hierarchy',
                text: 'Organization Hierarchy',
                lastname: '3102016_PT21',
                ischild: '1',
                child_name: 'company',
                code: 'C',
                id: -20000,
                level: '1',
                children: [],
                icon: 'material-icons mdi mdi-file-tree icontree',
                state: { opened: true, disabled: true }
            }];
        this.reload = (/**
         * @return {?}
         */
        () => {
            this.bindOptions();
        });
        this.setDataSourceAttributes = (/**
         * @return {?}
         */
        () => {
            this.dataSource.sort = this.sort;
        });
        this.onChangeRegister = (/**
         * @param {?} val
         * @return {?}
         */
        (val) => { });
        this.onClosePopup = (/**
         * @return {?}
         */
        () => {
            this.showPopup = !this.showPopup;
            this.expandedElement = null;
            this.claimsForm = this.fb.group({});
            this.isEditForm = false;
            this.suppgridForm = this.fb.group({});
            this.tableHeight = this.crudHelper.calculateFormHeight(false, this.tableHeight);
            this.formControlUpdater.emit({ action: EAction.ONCLOSEPOPUP });
        });
        this.addRow = (/**
         * @return {?}
         */
        () => {
            if (this.isPopupVisible) {
                this.showPopup = true;
            }
            if (this.isAddRequired) {
                if (Object.keys(this.claimsForm.controls).length) {
                    return;
                }
                this.isEditForm = false;
                this.selectedRowIndex = -1;
                /** @type {?} */
                let crudFormModel = {};
                crudFormModel[this.uniqueIdentifier] = "";
                this.claimsForm = this.fb.group({});
                if (this.editableColumns.viewmode != "TAB") {
                    this.editableFields.forEach((/**
                     * @param {?} col
                     * @return {?}
                     */
                    (col) => {
                        this.addRowFields(col, crudFormModel);
                    }));
                }
                else {
                    this.editableFields.section.forEach((/**
                     * @param {?} col1
                     * @return {?}
                     */
                    (col1) => {
                        col1.fields.forEach((/**
                         * @param {?} col
                         * @return {?}
                         */
                        (col) => {
                            this.addRowFields(col, crudFormModel);
                        }));
                    }));
                }
                this.registerFormValueChange(this.claimsForm);
                /** @type {?} */
                const data = [...this.dataSource.data];
                data.unshift(crudFormModel);
                this.expandedElement = crudFormModel;
                this.dataSource.data = [...data];
                this.tableHeight = this.crudHelper.calculateFormHeight(true, this.tableHeight);
                /** @type {?} */
                let dataToEmit;
                this.columnsarray = [];
                if (this.editableColumns.viewmode === "TAB") {
                    this.editableFields.section.forEach((/**
                     * @param {?} col1
                     * @return {?}
                     */
                    (col1) => {
                        col1.fields.forEach((/**
                         * @param {?} col
                         * @return {?}
                         */
                        (col) => {
                            this.columnsarray.push(col);
                        }));
                    }));
                    dataToEmit = {
                        action: EAction.ONLOAD,
                        columns: this.columnsarray,
                        data: this.dataSource.data,
                        error: { isError: false, msg: "" },
                        form: this.claimsForm,
                        control: this.columnsarray[0]
                    };
                }
                else {
                    dataToEmit = {
                        action: EAction.ONLOAD,
                        columns: this.editableFields,
                        data: this.dataSource.data,
                        error: { isError: false, msg: "" },
                        form: this.claimsForm,
                        control: this.editableFields.get(0)
                    };
                }
                this.formControlUpdater.emit(dataToEmit);
            }
            this.suppgridForm = this.claimsForm;
            this.setFocus();
        });
        this.onRowSelection = (/**
         * @param {?} row
         * @return {?}
         */
        (row) => {
            this.action.emit(row);
        });
        this.deleteRow = (/**
         * @param {?} row
         * @return {?}
         */
        (row) => {
            /** @type {?} */
            const options = {
                title: this.config.configservice.Resource.confirmation,
                message: (this.parentForm.dirty && this.deleteRequest) ? this.config.configservice.Resource.crudGridDeleteSaveMsg : this.config.configservice.Resource.confirmDeleteMsg,
                cancelText: this.config.configservice.Resource.cancelButtonText,
                confirmText: this.config.configservice.Resource.confirmTitle
            };
            this.confirmationDialogService.confirm(options);
            this.confirmationDialogService.confirmed().subscribe((/**
             * @param {?} confirmed
             * @return {?}
             */
            confirmed => {
                if (confirmed) {
                    if (this.deleteRequest) {
                        this.helper.deleteData(this.deleteRequest, this.uniqueIdentifier, row).subscribe((/**
                         * @param {?} response
                         * @return {?}
                         */
                        (response) => {
                            if (response == true) {
                                this.removeRowFromDataSource(row);
                                this.data = [...this.dataSource.data];
                                this.tableHeight = this.crudHelper.calculateTableHeight(this.dataSource.data);
                                if (this.parentForm.dirty) {
                                    // After Delete Event Emitterv
                                    this.formControlUpdater.emit({ action: EAction.DELETEANDSAVE, columns: this.editableFields, data: row });
                                }
                                else {
                                    this.messageService.Success(this.resource.deleteSuccess);
                                    this.formControlUpdater.emit({ action: EAction.DELETEANDSAVE, columns: this.editableFields, data: row });
                                }
                                this.setFocus('searchInput');
                            }
                            else {
                                this.messageService.Error(response);
                            }
                        }));
                    }
                    else {
                        this.removeRowFromDataSource(row);
                        this.tableHeight = this.crudHelper.calculateTableHeight(this.dataSource.data);
                        this.onChangeRegister(this.dataSource.data);
                        // After Delete Event Emitter
                        this.formControlUpdater.emit({ action: EAction.DELETE, columns: this.editableFields, data: row });
                        this.setFocus('searchInput');
                    }
                }
            }));
        });
        this.removeRowFromDataSource = (/**
         * @param {?} row
         * @return {?}
         */
        (row) => {
            /** @type {?} */
            const index = this.dataSource.data.indexOf(row);
            this.dataSource.data.splice(index, 1);
            /** @type {?} */
            const data = this.dataSource.data;
            this.dataSource.data = [...data];
        });
        this.rowsave = (/**
         * @param {?} row
         * @return {?}
         */
        (row) => {
            if (this.claimsForm.invalid) {
                Object.values(this.claimsForm.controls).forEach((/**
                 * @param {?} control
                 * @return {?}
                 */
                control => {
                    if (control.errors && control.errors.required)
                        control.markAsTouched();
                }));
                return false;
            }
            // Befor Save Event Emitter
            /** @type {?} */
            let objDataToEmit;
            this.columnsarray = [];
            if (this.editableColumns.viewmode === "TAB") {
                this.editableFields.section.forEach((/**
                 * @param {?} col1
                 * @return {?}
                 */
                (col1) => {
                    col1.fields.forEach((/**
                     * @param {?} col
                     * @return {?}
                     */
                    (col) => {
                        this.columnsarray.push(col);
                    }));
                }));
                objDataToEmit = {
                    action: EAction.BEFORESAVE,
                    columns: this.columnsarray,
                    data: this.claimsForm.getRawValue(),
                    error: { isError: false, msg: "" },
                    form: this.claimsForm,
                    control: this.columnsarray[0]
                };
            }
            else {
                objDataToEmit = {
                    action: EAction.BEFORESAVE,
                    columns: this.editableFields,
                    data: this.dataSource.data,
                    error: { isError: false, msg: "" },
                    form: this.claimsForm,
                    control: this.editableFields.get(0)
                };
            }
            this.formControlUpdater.emit(objDataToEmit);
            if (this.claimsForm.invalid) {
                return false;
            }
            if (!objDataToEmit.error.isError) {
                if (!this.isEditForm) {
                    /** @type {?} */
                    const minUniqueIdentifier = Math.min.apply(null, this.dataSource.data.map((/**
                     * @param {?} data
                     * @return {?}
                     */
                    (data) => data[this.uniqueIdentifier])));
                    if (minUniqueIdentifier < 0) {
                        this.expandedElement[this.uniqueIdentifier] = minUniqueIdentifier - 1;
                    }
                    else {
                        this.expandedElement[this.uniqueIdentifier] = -1;
                    }
                }
                if (this.editableColumns.viewmode != "TAB") {
                    this.editableFields.forEach((/**
                     * @param {?} col
                     * @return {?}
                     */
                    (col) => {
                        this.rowSaveFields(col);
                    }));
                }
                else {
                    this.editableFields.section.forEach((/**
                     * @param {?} col1
                     * @return {?}
                     */
                    (col1) => {
                        col1.fields.forEach((/**
                         * @param {?} col
                         * @return {?}
                         */
                        (col) => {
                            this.rowSaveFields(col);
                        }));
                    }));
                }
                this.customColumnRenderer.emit(this.expandedElement);
                /** @type {?} */
                let serverRequest = undefined;
                /** @type {?} */
                const data = this.dataSource.data;
                if (this.selectedRowIndex > -1) {
                    serverRequest = this.editRequest;
                    data[this.selectedRowIndex] = this.expandedElement;
                }
                else {
                    serverRequest = this.createRequest;
                }
                if (this.dataNodeName === 'fieldlist') {
                    this.expandedElement = serverRequest.body;
                }
                if (serverRequest != null && this.expandedElement) {
                    /** @type {?} */
                    let selectedRowIndex = this.selectedRowIndex;
                    this.helper.saveData(serverRequest, this.expandedElement).subscribe((/**
                     * @param {?} response
                     * @return {?}
                     */
                    (response) => {
                        if (response || response == true || response.msgStatus.msgStatusCd === 'Success') {
                            this.claimsForm.markAsPristine();
                            this.claimsForm.markAsUntouched();
                            if (selectedRowIndex > -1)
                                this.dataSource.data = data;
                            else
                                this.getData();
                            selectedRowIndex = -1;
                            // After save Event Emitter
                            this.formControlUpdater.emit({ action: EAction.ADD, columns: this.editableFields, data: this.expandedElement });
                            this.showPopup = false;
                            this.setFocus('searchInput');
                        }
                        else {
                            this.messageService.Error(response);
                        }
                    }), (/**
                     * @param {?} err
                     * @return {?}
                     */
                    (err) => {
                        this.getData();
                    }));
                }
                else {
                    this.onChangeRegister(data);
                    this.dataSource.data = data;
                    // After save Event Emitter
                    this.formControlUpdater.emit({ action: EAction.ADD, columns: this.editableFields, data: this.expandedElement });
                    this.setFocus('searchInput');
                    // For save and continue future implementation
                    //this.addRow();
                }
                // for Save
                this.expandedElement = null;
                this.claimsForm = this.fb.group({});
            }
            else {
                this.messageService.Error(objDataToEmit.error.msg);
                return false;
            }
            this.isEditForm = false;
        });
        this.closeExpandRow = (/**
         * @param {?} row
         * @return {?}
         */
        (row) => {
            this.expandedElement = null;
            this.claimsForm = this.fb.group({});
            if (!this.isEditForm) {
                /** @type {?} */
                let dataDef = [...this.dataSource.data];
                /** @type {?} */
                const rowId = row[this.uniqueIdentifier];
                /** @type {?} */
                let index = -1;
                for (let i = 0; i < dataDef.length; i++) {
                    if (dataDef[i][this.uniqueIdentifier] === rowId) {
                        index = i;
                        break;
                    }
                }
                dataDef.splice(index, 1);
                this.dataSource.data = [...dataDef];
                this.onChangeRegister(this.dataSource.data);
            }
            else {
                this.isEditForm = false;
            }
            this.tableHeight = this.crudHelper.calculateFormHeight(false, this.tableHeight);
        });
        this.expandRow = (/**
         * @param {?} index
         * @param {?} row
         * @return {?}
         */
        (index, row) => {
            if (this.isPopupVisible) {
                this.showPopup = true;
            }
            if (Object.keys(this.claimsForm.controls).length) {
                /** @type {?} */
                let dataDef = [...this.dataSource.data];
                dataDef.splice(0, 1);
                this.dataSource.data = [...dataDef];
            }
            this.isEditForm = true;
            if (this.dataNodeName === 'fieldlist') {
                row.selectedfieldType = row.fieldType.value;
                row.required = row.required == 'True' ? true : false;
                row.delete = row.delete == 'True' ? true : false;
                row.fasReportable = row.fasReportable == 'True' ? true : false;
            }
            this.selectedRowIndex = this.dataSource.filteredData.indexOf(row);
            this.expandedElement = this.expandedElement === row ? null : row;
            this.claimsForm = this.fb.group({});
            if (!(this.expandedElement === null)) {
                this.claimsForm.addControl(this.uniqueIdentifier, new FormControl(row[this.uniqueIdentifier]));
                if (this.editableColumns.viewmode != "TAB") {
                    this.editableFields.forEach((/**
                     * @param {?} col
                     * @return {?}
                     */
                    (col) => {
                        this.expandRowFields(col);
                    }));
                }
                else {
                    this.editableFields.section.forEach((/**
                     * @param {?} col1
                     * @return {?}
                     */
                    (col1) => {
                        col1.fields.forEach((/**
                         * @param {?} col
                         * @return {?}
                         */
                        (col) => {
                            this.expandRowFields(col);
                        }));
                    }));
                }
                this.tableHeight = this.crudHelper.calculateFormHeight(true, this.tableHeight);
            }
            this.registerFormValueChange(this.claimsForm);
            // Edit Event dispatcher
            /** @type {?} */
            let objDataToEmit;
            this.columnsarray = [];
            if (this.editableColumns.viewmode === "TAB") {
                this.editableFields.section.forEach((/**
                 * @param {?} col1
                 * @return {?}
                 */
                (col1) => {
                    col1.fields.forEach((/**
                     * @param {?} col
                     * @return {?}
                     */
                    (col) => {
                        this.columnsarray.push(col);
                    }));
                }));
                objDataToEmit = {
                    action: EAction.EDIT,
                    columns: this.columnsarray,
                    data: this.expandedElement,
                    error: { isError: false, msg: "" },
                    form: this.claimsForm,
                    control: this.columnsarray[0]
                };
            }
            else {
                objDataToEmit = {
                    action: EAction.EDIT,
                    columns: this.editableFields,
                    data: this.expandedElement,
                    error: { isError: false, msg: "" },
                    form: this.claimsForm,
                    control: this.editableFields.get(0)
                };
            }
            this.formControlUpdater.emit(objDataToEmit);
            this.suppgridForm = this.claimsForm;
            this.setFocus();
        });
        this.bindOptions = (/**
         * @return {?}
         */
        () => {
            this.displayedColumns = this.columns;
            if (this.editableFields.viewmode != this.viewMode) {
                this.editableFields = this.fieldOptions.map((/**
                 * @param {?} obj
                 * @return {?}
                 */
                obj => (Object.assign({}, obj))));
                this.editableColumns = this.fieldOptions.map((/**
                 * @param {?} obj
                 * @return {?}
                 */
                obj => (Object.assign({}, obj))));
            }
            this.claimsForm = this.fb.group({});
            if (this.sourceRequest) {
                this.getData();
            }
            else {
                this.dataSource.data = [...this.data];
                this.paginationOptions = this.pageSizeOptions; // page size options
                this.dataSource.paginator = this.paginator; // pagination
                this.loaded = true;
                this.tableHeight = this.crudHelper.calculateTableHeight(this.dataSource.data);
                this.onChangeRegister(this.dataSource.data);
            }
            if (this.displayedColumns.length === 0) {
                //// future Implementation
            }
        });
        this.getData = (/**
         * @return {?}
         */
        () => {
            this.helper.getData(this.sourceRequest).subscribe((/**
             * @param {?} response
             * @return {?}
             */
            (response) => {
                if (this.dataNodeName === 'fieldlist') {
                    this.dataSource.data = response.fieldList._embedded.listrow;
                    this.editablefieldsArray = response.fieldList._embedded.listrow;
                    this.editablefieldsArray.forEach((/**
                     * @param {?} field
                     * @return {?}
                     */
                    (field) => {
                        field.selectedfieldType = field.fieldType.text;
                        field.SelectedfieldId = field.fieldType.value;
                    }));
                }
                else if (this.dataNodeName === 'indexlist') {
                    this.dataSource.data = response.indexList._embedded.listrow;
                }
                else {
                    this.dataSource.data = response._embedded[this.dataNodeName];
                }
                this.tableHeight = this.crudHelper.calculateTableHeight(this.dataSource.data);
                this.formControlUpdater.emit({ action: EAction.ONRENDER, data: this.dataSource.data });
            }));
        });
        this.onBlur = (/**
         * @param {?} data
         * @return {?}
         */
        (data) => { });
        this.isToShowRow = (/**
         * @param {?} index
         * @param {?} row
         * @return {?}
         */
        (index, row) => {
            if (!(row[this.uniqueColumn])) {
                return false;
            }
            return true;
        });
        this.setFocus = (/**
         * @param {?=} id
         * @return {?}
         */
        (id = "saveBtn") => {
            setTimeout((/**
             * @return {?}
             */
            () => {
                /** @type {?} */
                let element = this.elRef.nativeElement.querySelector('#' + id);
                if (element)
                    this.elRef.nativeElement.querySelector('#' + id).focus();
            }), 0);
        });
        this.userName = this._localStorageService.get('userName');
        /** @type {?} */
        let url = '';
        /** @type {?} */
        let server = '';
        server = this.config.getServer(ServiceRequest.RESOURCESERVER, this.config.configservice);
        url = server + '/' + baseGridStatePath.replace('{gridid}', 'codelookuptextnew');
        this.gridStateRequest.url = url;
        url = '';
        url = server + '/' + baseGridStatePath.replace('{gridid}', 'userlookuptextnew');
        this.userGridStateRequest.url = url;
        url = '';
        server = this.config.getServer(ServiceRequest.RESOURCESERVER, this.config.configservice);
        url = server + '/' + baseResourcePath.replace('{pageid}', '9112');
        this.resourceRequest.url = url;
        url = '';
        server = this.config.getServer(ServiceRequest.RESOURCESERVER, this.config.configservice);
        url = server + '/' + baseResourcePath.replace('{pageid}', '1018');
        this.orghresourceRequest.url = url;
        url = '';
        server = this.config.getServer(ServiceRequest.RESOURCESERVER, this.config.configservice);
        url = server + '/' + baseGridStatePath.replace('{gridid}', 'orghierarchyGridNew');
        this.orghgridStateRequest.url = url;
        url = '';
        server = this.config.getServer(ServiceRequest.ENTITYSERVER, this.config.configservice);
        url = server + '/organisationhierarchy';
        this.treeSourceRequest.url = url;
        /** @type {?} */
        let params = new HttpParams();
        params = params.append('format', 'ux');
        params = params.append('defaultlevel', 'DT');
        params = params.append('isfromlookup', 'true');
        this.treeSourceRequest.params = new HttpParams();
        this.treeSourceRequest.params = params;
        url = '';
        server = this.config.getServer(ServiceRequest.RESOURCESERVER, this.config.configservice);
        url = server + '/' + baseResourcePath.replace('{pageid}', '559');
        this.lookupResourceRequest.url = url;
        url = '';
        server = this.config.getServer(ServiceRequest.RESOURCESERVER, this.config.configservice);
        url = server + '/' + baseUsersPath;
        this.userGridRequest.url = url;
        this.userGridRequest.params = new HttpParams()
            .set('start', '0');
    }
    /**
     * @return {?}
     */
    get state() {
        return this.distributionValue;
    }
    /**
     * @param {?} value
     * @return {?}
     */
    set state(value) {
        this.distributionValue = value;
        this.stateChange.emit(value);
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        this.isSearchable = this.searchable; // search
        this.maxCharsInColumn = this.maxChar; // maximum charatcters in a column
        this.dataSource.data = [];
        this.globalResource = this.config.configservice.Resource;
        this.saveIconName = this.createRequest ? 'save' : 'done';
        this.uniqueColumn = this.uniqueIdentifier;
    }
    /**
     * @return {?}
     */
    ngAfterViewInit() {
        this.dataSource.paginator = this.paginator;
        this.dataSource.sort = this.sort;
    }
    // Search
    /**
     * @param {?} filterValue
     * @return {?}
     */
    applyFilter(filterValue) {
        this.filterPredicate();
        this.dataSource.filter = filterValue.trim().toLowerCase();
    }
    /**
     * @param {?} rowData
     * @param {?} i
     * @return {?}
     */
    openEdit(rowData, i) {
        this.k = i;
        this.highlight(rowData);
    }
    /**
     * @param {?} rowData
     * @return {?}
     */
    closeEdit(rowData) {
        this.k = -1;
        this.selectedRowIndex = -1;
    }
    /**
     * @param {?} date
     * @return {?}
     */
    formatDate(date) {
        /** @type {?} */
        var monthNames = ["January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"];
        /** @type {?} */
        var day = date.getDate();
        /** @type {?} */
        var monthIndex = date.getMonth();
        /** @type {?} */
        var year = date.getFullYear();
        return year + '-' + [monthIndex + 1] + '-' + day;
    }
    /**
     * @param {?} rowData
     * @return {?}
     */
    doneEdit(rowData) {
        for (let prop in rowData) {
            if (rowData[prop] instanceof Date) {
                rowData[prop] = this.formatDate(rowData[prop]);
            }
        }
        rowData["operation"] = 'updated';
        this.action.emit(rowData);
    }
    /**
     * @param {?} rowData
     * @return {?}
     */
    openDialog(rowData) {
        // const dialogRef = this.dialog.open(DialogComponent, {
        //   width: rowData === 'add' ? '300px' : '250px',
        //   data: rowData === 'add' ? { 'columns': this.columns, 'dateFields': this.dateColumns } : rowData
        // });
        // dialogRef.afterClosed().subscribe(result => {
        //   if (result.data && result.data.operation === 'deleted') { //doneDelete
        //     this.action.emit(result.data);
        //     this.removeFromArray(result.data)
        //     if (this.notification && this.notification.length > 0)
        //       this.UI_notifications(this.notification[0], this.notification[1]);
        //     else
        //       this.UI_notifications('', 'Delete action completed!');// default delete notification
        //   }
        //   if (result.data && result.data.operation === 'added') { //doneAdd
        //     this.action.emit(result.data);
        //     if (this.notification && this.notification.length > 0)
        //       this.UI_notifications(this.notification[0], this.notification[1]);
        //     else
        //       this.UI_notifications('', 'Add action completed!');// default add notification
        //   }
        // });
    }
    /**
     * @param {?} elementToBeDeleted
     * @return {?}
     */
    removeFromArray(elementToBeDeleted) {
        /** @type {?} */
        const index = this.data.indexOf(elementToBeDeleted);
        if (index !== -1) {
            this.data.splice(index, 1);
            this.dataSource.data = this.data;
        }
    }
    // Highlight row on edit click
    /**
     * @param {?} row
     * @return {?}
     */
    highlight(row) {
        this.selectedRowIndex = row.id;
    }
    /**
     * @param {?} val
     * @return {?}
     */
    writeValue(val) {
        this.displayedColumns = this.columns;
        this.editableFields = this.editableColumns;
        this.claimsForm = this.fb.group({});
        this.suppgridForm = this.fb.group({});
        if (this.sourceRequest) {
            this.getData();
        }
        else {
            this.data = val;
            this.dataSource.data = [...this.data];
            this.paginationOptions = this.pageSizeOptions; // page size options
            this.loaded = true;
            this.tableHeight = this.crudHelper.calculateTableHeight(this.dataSource.data);
        }
        if (this.editableColumns.viewmode != "TAB") {
            this.fieldOptions = this.editableFields.map((/**
             * @param {?} obj
             * @return {?}
             */
            obj => (Object.assign({}, obj))));
        }
        else {
            this.fieldOptions = this.editableFields.section.map((/**
             * @param {?} obj
             * @return {?}
             */
            obj => (Object.assign({}, obj))));
        }
    }
    /**
     * @return {?}
     */
    filterPredicate() {
        /** @type {?} */
        var columnNames = this.columns;
        this.dataSource.filterPredicate = (/**
         * @param {?} data
         * @param {?} filter
         * @return {?}
         */
        function (data, filter) {
            /** @type {?} */
            const filteredColumns = columnNames.reduce((/**
             * @param {?} obj
             * @param {?} key
             * @return {?}
             */
            (obj, key) => { obj[key] = data[key]; return obj; }), {});
            /** @type {?} */
            let dataList = (Object.values(filteredColumns)).filter((/**
             * @param {?} item
             * @return {?}
             */
            (item) => (item && (item.toString().toLowerCase().indexOf(filter.toLowerCase()) > -1))));
            return dataList.length > 0 ? true : false;
        });
    }
    /**
     * @param {?} fn
     * @return {?}
     */
    registerOnChange(fn) {
        this.onChangeRegister = fn;
    }
    /**
     * @param {?} fn
     * @return {?}
     */
    registerOnTouched(fn) { }
    /**
     * @param {?} e
     * @param {?} value
     * @return {?}
     */
    onChange(e, value) { }
    // UI toast notifications
    /**
     * @param {?} status
     * @param {?} message
     * @return {?}
     */
    UI_notifications(status, message) {
        this.closeEdit('UI_notifications');
    }
    /**
     * @param {?} formGroup
     * @return {?}
     */
    registerFormValueChange(formGroup) {
        if (this.isPopupVisible && this.editableColumns.viewmode === "TAB") {
            this.columnsarray = [];
            this.editableFields.section.forEach((/**
             * @param {?} col1
             * @return {?}
             */
            (col1) => {
                col1.fields.forEach((/**
                 * @param {?} col
                 * @return {?}
                 */
                (col) => {
                    this.columnsarray.push(col);
                }));
            }));
            formGroup.valueChanges.subscribe((/**
             * @return {?}
             */
            () => {
                /** @type {?} */
                let objDataToEmit = {
                    action: EAction.FORMDIRTY,
                    columns: this.columnsarray,
                    data: this.suppgridForm.getRawValue(),
                    error: { isError: false, msg: "" },
                    form: this.suppgridForm,
                    control: this.columnsarray[0]
                };
                this.formControlUpdater.emit(objDataToEmit);
                this.parentForm.markAsDirty();
            }));
        }
        else {
            formGroup.valueChanges.subscribe((/**
             * @return {?}
             */
            () => {
                /** @type {?} */
                let objDataToEmit = {
                    action: EAction.FORMDIRTY,
                    columns: this.editableFields,
                    data: this.claimsForm.getRawValue(),
                    error: { isError: false, msg: "" },
                    form: this.claimsForm,
                    control: this.editableFields.get(0)
                };
                this.formControlUpdater.emit(objDataToEmit);
                this.parentForm.markAsDirty();
            }));
        }
    }
    /**
     * @param {?} col
     * @return {?}
     */
    rowSaveFields(col) {
        if (col && col.name.toLowerCase() !== 'action' && col.name.toLowerCase() != this.uniqueIdentifier.toLowerCase()) {
            /** @type {?} */
            let row = this.claimsForm.getRawValue();
            if (col.fieldType == EFieldsType.dropdown) {
                /** @type {?} */
                let dropdownFieldProp = ((/** @type {?} */ (col)));
                /** @type {?} */
                let filteredRecord = ((/** @type {?} */ (dropdownFieldProp.options))).filter((/**
                 * @param {?} option
                 * @return {?}
                 */
                option => { return option.value == row[dropdownFieldProp.name]; }));
                this.expandedElement[col.name] = row[col.name];
                this.expandedElement[dropdownFieldProp.viewValue] = filteredRecord.length > 0 ? filteredRecord[0].label : '';
                this.expandedElement[dropdownFieldProp.valueProperty] = row[dropdownFieldProp.valueProperty];
            }
            else if (col.fieldType == EFieldsType.codeLookup || col.fieldType == EFieldsType.supplementalGrid) {
                if (row && Array.isArray(row[col.name])) {
                    this.expandedElement[col.name] = row[col.name];
                    this.expandedElement[col.label] = row[col.name].map((/**
                     * @param {?} a
                     * @return {?}
                     */
                    function (a) { return a.shortCode + " " + a.desc; })).join(',');
                    row[col.name].forEach((/**
                     * @param {?} element
                     * @return {?}
                     */
                    element => {
                        /** @type {?} */
                        const filteredValue = row[col.name].filter((/**
                         * @param {?} x
                         * @return {?}
                         */
                        (x) => (x.id === element.id)));
                        if (!filteredValue || filteredValue.length === 0) {
                            this.expandedElement[col.valueProperty].push(element);
                        }
                    }));
                }
                else {
                    this.expandedElement[col.name] = row[col.name];
                    this.expandedElement[col.label] = row[col.name].shortCode + " " + row[col.name].desc;
                    this.expandedElement[col.valueProperty] = row[col.name].id;
                }
            }
            else if (col.fieldType == EFieldsType.orghLookup) {
                this.expandedElement[col.name] = row[col.name];
                this.expandedElement[col.label] = row[col.name].shortCode + " " + row[col.name].desc;
                this.expandedElement[col.valueProperty] = row[col.name].id;
            }
            else if (col.fieldType == EFieldsType.crudLookup) {
                this.expandedElement[col.name] = row[col.name];
                this.expandedElement[col.label] = row[col.name].name;
            }
            else if (col.fieldType == EFieldsType.userLookup) {
                this.expandedElement[col.name] = row[col.name];
                this.expandedElement[col.label] = row[col.name].name;
                this.expandedElement[col.valueProperty] = row[col.name].id;
            }
            else if (col.fieldType == EFieldsType.dxcDate) {
                this.expandedElement[col.name] = row[col.name]; //// this.dateHelper.convertDateToControlFormat(row[col.name], (col as IDateProperties).format);
            }
            else {
                this.expandedElement[col.name] = row[col.name];
            }
        }
    }
    /**
     * @param {?} col
     * @return {?}
     */
    expandRowFields(col) {
        if (col && col.name.toLowerCase() !== 'action') {
            if (col && col.name.toLowerCase() === this.uniqueIdentifier.toLowerCase()) {
                this.expandedElement[col.valueProperty] = 0;
                this.claimsForm.addControl(col.name, new FormControl(this.expandedElement[col.name], (col.required && col.required == true) ? Validators.required : null));
            }
            else {
                if (col.fieldType == this.fieldsType.codeLookup && !(this.expandedElement[col.name] instanceof Object)) {
                    this.expandedElement[col.name] = { id: parseInt(this.expandedElement[col.name]), shortCode: "", desc: this.expandedElement[col.label], codeTable: "", relatedShortCode: "" };
                }
                if (col.fieldType == this.fieldsType.supplementalGrid && !(this.expandedElement[col.name] instanceof Object)) {
                    this.expandedElement[col.name] = { id: parseInt(this.expandedElement[col.name]), shortCode: "", desc: this.expandedElement[col.label], codeTable: "", relatedShortCode: "" };
                }
                if (col.fieldType == this.fieldsType.orghLookup && !(this.expandedElement[col.name] instanceof Object)) {
                    this.expandedElement[col.name] = { id: parseInt(this.expandedElement[col.name]), shortCode: "", desc: this.expandedElement[col.label], codeTable: "", relatedShortCode: "" };
                }
                if (col.fieldType == this.fieldsType.crudLookup && !(this.expandedElement[col.name] instanceof Object)) {
                    this.expandedElement[col.name] = { id: parseInt(this.expandedElement[col.name]), shortCode: "", desc: this.expandedElement[col.label], codeTable: "", relatedShortCode: "" };
                }
                else
                    this.expandedElement[col.name] = this.expandedElement[col.name];
                if (col.fieldType == this.fieldsType.dropdown) {
                    this.expandedElement[((/** @type {?} */ (col))).viewValue] = this.expandedElement[((/** @type {?} */ (col))).viewValue];
                    this.claimsForm.addControl(col.name, new FormControl(this.expandedElement[col.name], (col.required && col.required == true) ? Validators.required : null));
                    if (((/** @type {?} */ (col))).isApplyChangeEvent) {
                        /** @type {?} */
                        const control = (/** @type {?} */ (col));
                        /** @type {?} */
                        const formControlUpdater = this.formControlUpdater;
                        this.claimsForm.get(col.name).valueChanges.subscribe((/**
                         * @param {?} data
                         * @return {?}
                         */
                        (data) => {
                            this.parentForm.markAsDirty();
                            formControlUpdater.emit({ action: EAction.CHANGE, columns: this.editableFields, data: data, control: control, form: this.claimsForm });
                        }));
                    }
                }
                if (col.fieldType == this.fieldsType.dxcDate) {
                    // // let date = this.dateHelper.convertDateToUserFormat(new Date(this.expandedElement[col.name]));
                    this.claimsForm.addControl(col.name, new FormControl(this.expandedElement[col.name], (col.required && col.required == true) ? Validators.required : null));
                }
                else {
                    this.claimsForm.addControl(col.name, new FormControl(this.expandedElement[col.name], (col.required && col.required == true) ? Validators.required : null));
                }
            }
        }
    }
    /**
     * @param {?} col
     * @param {?} crudFormModel
     * @return {?}
     */
    addRowFields(col, crudFormModel) {
        if (col && col.name.toLowerCase() !== 'action') {
            if (col && col.name.toLowerCase() === this.uniqueIdentifier.toLowerCase()) {
                crudFormModel[col.valueProperty] = 0;
                this.claimsForm.addControl(col.name, new FormControl(0, (col.required && col.required == true) ? Validators.required : null));
            }
            else {
                crudFormModel[col.name] = '';
                if (col.fieldType == this.fieldsType.dropdown) {
                    crudFormModel[((/** @type {?} */ (col))).viewValue] = '';
                    this.claimsForm.addControl(col.name, new FormControl(((/** @type {?} */ (col))).options.length < 1 ? '' : ((/** @type {?} */ (col))).options[0].value, (col.required && col.required == true) ? Validators.required : null));
                    if (((/** @type {?} */ (col))).isApplyChangeEvent) {
                        /** @type {?} */
                        const control = (/** @type {?} */ (col));
                        /** @type {?} */
                        const formControlUpdater = this.formControlUpdater;
                        this.claimsForm.get(col.name).valueChanges.subscribe((/**
                         * @param {?} data
                         * @return {?}
                         */
                        (data) => {
                            this.parentForm.markAsDirty();
                            formControlUpdater.emit({ action: EAction.CHANGE, columns: this.editableFields, data: data, control: control, form: this.claimsForm });
                        }));
                    }
                }
                else if (col.fieldType == this.fieldsType.checkbox) {
                    this.claimsForm.addControl(col.name, new FormControl(((/** @type {?} */ (col))).checked, (col.required && col.required == true) ? Validators.required : null));
                }
                else if (col.fieldType == this.fieldsType.crudLookup) {
                    crudFormModel[col.name] = {};
                    this.claimsForm.addControl(col.name, new FormControl(crudFormModel[col.name], (col.required && col.required == true) ? Validators.required : null));
                }
                else if (col.fieldType == this.fieldsType.codeLookup || col.fieldType == this.fieldsType.supplementalGrid || col.fieldType == this.fieldsType.userLookup) {
                    crudFormModel[col.name] = {};
                    this.claimsForm.addControl(col.name, new FormControl(crudFormModel[col.name], (col.required && col.required == true) ? Validators.required : null));
                    if (((/** @type {?} */ (col))).isApplyChangeEvent) {
                        /** @type {?} */
                        const control = (/** @type {?} */ (col));
                        /** @type {?} */
                        const formControlUpdater = this.formControlUpdater;
                        this.claimsForm.get(col.name).valueChanges.subscribe((/**
                         * @param {?} data
                         * @return {?}
                         */
                        (data) => {
                            this.parentForm.markAsDirty();
                            formControlUpdater.emit({ action: EAction.CHANGE, columns: this.editableFields, data: data, control: control, form: this.claimsForm });
                        }));
                    }
                }
                else if (col.fieldType == this.fieldsType.orghLookup) {
                    crudFormModel[col.name] = {};
                    this.claimsForm.addControl(col.name, new FormControl(crudFormModel[col.name], (col.required && col.required == true) ? Validators.required : null));
                    if (((/** @type {?} */ (col))).isApplyChangeEvent) {
                        /** @type {?} */
                        const control = (/** @type {?} */ (col));
                        /** @type {?} */
                        const formControlUpdater = this.formControlUpdater;
                        this.claimsForm.get(col.name).valueChanges.subscribe((/**
                         * @param {?} data
                         * @return {?}
                         */
                        (data) => {
                            this.parentForm.markAsDirty();
                            formControlUpdater.emit({ action: EAction.CHANGE, columns: this.editableFields, data: data, control: control, form: this.claimsForm });
                        }));
                    }
                }
                else {
                    this.claimsForm.addControl(col.name, new FormControl('', (col.required && col.required == true) ? Validators.required : null));
                }
            }
        }
    }
}
AssureCrudTableComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-claims-crud-table',
                template: "<mat-form-field *ngIf=\"isSearchable\" class=\"col-md-12\">\r\n  <input *ngIf=\"isSearchable\" class=\"col-md-8\" matInput #search id=\"searchInput\" (keyup)=\"applyFilter($event.target.value)\" placeholder=\"Search here....\">\r\n  <div class=\"col-md-1 float-right\"> \r\n    <div id=\"addRowDv\" class=\"example-flex-container display-flex-d float-right\" *ngIf=\"isAddRequired\">\r\n      <div class=\"example-button-container mr-2\">\r\n        <dxc-claims-button iconname=\"add\" [title]=\"globalResource.add\" (onclick)=\"addRow()\">\r\n        </dxc-claims-button>\r\n      </div>\r\n      <div class=\"example-button-container\">\r\n        <dxc-claims-button iconname=\"restore\" [title]=\"globalResource.tltrefresh\" (onclick)=\"reload()\">\r\n        </dxc-claims-button>\r\n      </div>\r\n    </div>\r\n  </div>\r\n</mat-form-field>\r\n\r\n<!--  Add row -->\r\n\r\n<!-- Table -->\r\n<div class=\"crud-scroll\" [style.max-height]=\"tableHeight\">\r\n  <table mat-table [dataSource]=\"dataSource\" class=\"mat-elevation-z8\" multiTemplateDataRows>\r\n    <ng-container matColumnDef=\"{{column}}\" *ngFor=\"let column of columns;  let i = index; let last = last; let first = first;\">\r\n      <th tabindex=\"0\" mat-header-cell *matHeaderCellDef class=\"pr-3 px-2 gridHeaderClr\">\r\n        <p [ngClass]=\"{'cellContentPostion': first}\" *ngIf=\"(column && column.toLowerCase() !=='action')\">{{resource[column]}}</p>      \r\n      </th>\r\n      <td mat-cell *matCellDef=\"let element; let j = index\" class=\"cell-position cell-focus pr-3 px-2\"> \r\n        <button aria-label=\"true\" class=\"cellIcon\"\r\n          *ngIf=\"column && column.toLowerCase() !=='action' && element[column].toLowerCase() == 'true'\">\r\n          <mat-icon class=\"green-icon\">check</mat-icon>\r\n        </button>\r\n        <button tabindex=\"0\" aria-label=\"false\" class=\"cellIcon\"\r\n          *ngIf=\"column && column.toLowerCase() !=='action' && element[column].toLowerCase() == 'false'\">\r\n          <mat-icon class=\"red-icon\">close</mat-icon>\r\n        </button>\r\n        <div class=\"row gridBtnPostion\" *ngIf=\"first\" >\r\n            <span  class=\"iconPostion\">\r\n              <span class=\"material-icons iconProp\" *ngIf=\"isEditRequired && element[uniqueIdentifier] != '' && (!isEditForm || !showPopup)\" (click)=\"expandRow(j, element)\" >mode_edit</span>\r\n              <span class=\"material-icons iconProp\" *ngIf=\"isDeleteRequired && element[uniqueIdentifier] != '' && !isEditForm\"\r\n                 (click)=\"deleteRow(element)\"\r\n                >delete</span>\r\n            </span>\r\n          </div>\r\n          <p tabindex=\"0\" [ngClass]=\"{'cellContentPostion': first}\" *ngIf=\"(column && column.toLowerCase() !=='action' && element[column] && element[column].toLowerCase() != 'false' && element[column].toLowerCase() != 'true')\" (click)=\"onRowSelection(element)\">\r\n          {{element[column]}} {{j}}\r\n        </p>\r\n      </td>\r\n\r\n    </ng-container>\r\n\r\n    <ng-container matColumnDef=\"expandedDetail\">\r\n      <td mat-cell *matCellDef=\"let element\" [attr.colspan]=\"displayedColumns.length\" class=\"pr-3\">\r\n        <div class=\"example-element-detail\" *ngIf=\"element == expandedElement && !isPopupVisible\"\r\n          [@detailExpand]=\"element == expandedElement ? 'expanded' : 'collapsed'\">\r\n          <form [formGroup]=\"claimsForm\" #crudForm (ngSubmit)=\"rowsave(element)\"\r\n            class=\"form-width form-height crud-scroll\">\r\n            <div class=\"example-flex-container display-flex-d float-right mt-2\">\r\n              <div class=\"example-button-container mr-2\">\r\n                <dxc-claims-button name=\"saveBtn\" iconname=\"{{saveIconName}}\"\r\n                  [title]=\"saveIconName == 'save' ? globalResource.save : globalResource.okayButtonText\"\r\n                  (onclick)=\"rowsave(element)\" class=\"save-icon-align\">\r\n                </dxc-claims-button>\r\n              </div>\r\n              <div class=\"example-button-container\">\r\n                <dxc-claims-button iconname=\"cancel\" [title]=\"globalResource.closes\" (click)=\"closeExpandRow(element)\">\r\n                </dxc-claims-button>\r\n              </div>\r\n            </div>\r\n            <div *ngIf=\"this.editableFields.viewmode != viewMode\"  class=\"row col-md-12\">\r\n              <ng-container *ngFor=\"let editField of editableFields\">\r\n                <ng-container [ngSwitch]=\"editField.fieldType\" *ngIf=\"editField.visible == true\">\r\n                  <div class=\"col-md-{{editField.columnSize}} mb-4\" *ngSwitchCase=\"fieldsType.textInput\">\r\n                    <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                      [id]=\"editField.name\"></dxc-claims-label>\r\n                    <div>\r\n                      <dxc-claims-textinput id=\"{{editField.name}}\" arialabelledby=\"cl_{{editField.name}}\"\r\n                        formControlName=\"{{editField.name}}\" [type]=\"editField.type\" [attr.aria-disabled]=\"editField.disabled\"\r\n                        multiline=\"{{editField.multiline}}\" [maxLength]=\"editField.maxLength\" size=\"fillParent\"  [disabled]=\"editField.disabled\"\r\n                        [className]=\"claimsForm.get(editField.name).errors?.required ? 'classinavlid' : 'classvalid'\">\r\n                      </dxc-claims-textinput>\r\n                      <show-errors [control]=\"claimsForm.controls[editField.name]\"></show-errors>\r\n                    </div>\r\n                  </div>\r\n                  <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.dropdown\">\r\n                    <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                      [id]=\"editField.name\"></dxc-claims-label>\r\n                    <div>\r\n                      <dxc-claims-dropdown arialabelledby=\"cl_{{editField.name}}\" sizes=\"fitContent\" margin=\"small\"\r\n                        [attr.aria-disabled]=\"editField.disabled\" [options]=\"editField.options\"  [disabled]=\"editField.disabled\"\r\n                        formControlName=\"{{editField.name}}\" [multiple]=\"editField.multiple\"\r\n                        [className]=\"claimsForm.get(editField.name).errors?.required ? 'classinavlid' : 'classvalid'\">\r\n                      </dxc-claims-dropdown>\r\n                      <show-errors [control]=\"claimsForm.controls[editField.name]\"></show-errors>\r\n                    </div>\r\n                  </div>\r\n                  <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.dxcDate\">\r\n                    <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                      [id]=\"editField.name\"></dxc-claims-label>\r\n                    <div>\r\n                      <dxc-claims-datepicker arialabelledby=\"cl_{{editField.name}}\" [label]=\"resource[editField.label]\"\r\n                        [format]=\"editField.format\" id=\"{{editField.name}}\" [required]=\"editField.required\"\r\n                        disableRipple=\"true\" view=\"multi-year\" [iconSrc]=\"editField.iconSrc\"\r\n                        formControlName=\"{{editField.name}}\"></dxc-claims-datepicker>\r\n                      <show-errors [control]=\"claimsForm.controls[editField.name]\"></show-errors>\r\n                    </div>\r\n                  </div>\r\n                  <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.checkbox\">\r\n                    <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                      [id]=\"editField.name\"></dxc-claims-label>\r\n                    <div>\r\n                      <dxc-claims-checkbox id=\"{{editField.name}}\" arialabelledby=\"cl_{{editField.name}}\"\r\n                        [disabled]=\"editField.disabled\" [checked]=\"editField.checked\" labelPosition=\"after\"\r\n                        formControlName=\"{{editField.name}}\"></dxc-claims-checkbox>\r\n                      <show-errors [control]=\"claimsForm.controls[editField.name]\"></show-errors>\r\n                    </div>\r\n                  </div>\r\n                  <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.codeLookup\">\r\n                    <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                      [id]=\"editField.name\"></dxc-claims-label>\r\n                    <div>\r\n                      <dxc-claims-code-lookup [mode]=\"lookupMode.GRID\" [removeiconarialabel]=\"resource[editField.label]\"\r\n                        [label]=\"resource[editField.label]\" [gridmode]=\"GridModeValues.MODAl\"\r\n                        [lookuptype]=\"editField.lookupType\" [sourcerequest]=\"editField.codeRequest\"\r\n                        [resourcerequest]=\"resourceRequest\" [gridstaterequest]=\"gridStateRequest\"\r\n                        formControlName=\"{{editField.name}}\"></dxc-claims-code-lookup>\r\n                      <show-errors [control]=\"claimsForm.controls[editField.name]\"></show-errors>\r\n                    </div>\r\n                  </div>\r\n                 <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.supplementalGrid\">\r\n                    <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                      [id]=\"editField.name\"></dxc-claims-label>\r\n                    <div>\r\n                      <dxc-claims-code-lookup [mode]=\"lookupMode.GRID\" [removeiconarialabel]=\"resource[editField.label]\"\r\n                        [label]=\"resource[editField.label]\" [gridmode]=\"GridModeValues.MODAl\"\r\n                         [lookuptype]=\"editField.lookupType\" [sourcerequest]=\"editField.codeRequest\"\r\n                        [resourcerequest]=\"resourceRequest\" [gridstaterequest]=\"editField.supplementalgridstateRequest\"\r\n                        formControlName=\"{{editField.name}}\"></dxc-claims-code-lookup>\r\n                      <show-errors [control]=\"claimsForm.controls[editField.name]\"></show-errors>\r\n                    </div>\r\n                  </div>\r\n                  <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.orghLookup\">\r\n                    <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                      [id]=\"editField.name\"></dxc-claims-label>\r\n                    <div>\r\n                      <dxc-claims-orghlookup [removeiconarialabel]=\"resource[editField.label]\"\r\n                        [label]=\"resource[editField.label]\" [lookuptype]=\"editField.lookupType\" [level]=\"editField.level\"\r\n                        [resourcerequest]=\"orghresourceRequest\" [topnode]=\"topNode\" [treerequest]=\"treeSourceRequest\"\r\n                        [gridStateRequest]=\"orghgridStateRequest\" formControlName=\"{{editField.name}}\">\r\n                      </dxc-claims-orghlookup>\r\n                      <show-errors [control]=\"claimsForm.controls[editField.name]\"></show-errors>\r\n                    </div>\r\n                  </div>\r\n                  <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.crudLookup\">\r\n                    <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                      [id]=\"editField.name\"></dxc-claims-label>\r\n                    <div>\r\n                      <dxc-claims-crud-lookup [mode]=\"lookupMode.GRID\" [removeiconarialabel]=\"resource[editField.label]\"\r\n                        [addrequired]=\"editField.addrequired\" [autosearchrequired]=\"editField.autosearchrequired\"\r\n                        [minimumColumns]=\"editField.minimumColumns\" [maximumColumns]=\"editField.maximumColumns\"\r\n                        [label]=\"resource[editField.label]\" [gridmode]=\"GridModeValues.MODAl\"\r\n                        [lookuptype]=\"lookupType.MULTI\" formControlName=\"{{editField.name}}\"></dxc-claims-crud-lookup>\r\n                      <show-errors [control]=\"claimsForm.controls[editField.name]\"></show-errors>\r\n                    </div>\r\n                  </div>\r\n                  <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.userLookup\">\r\n                    <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                      id=\"lbl_{{editField.name}}\"></dxc-claims-label>\r\n                    <div>\r\n                      <dxc-claims-user-lookup [label]=\"resource[editField.label]\"\r\n                        [userlookupoptions]=\"editField.userLookupOptions\" id=\"{{editField.name}}\"\r\n                        [mode]=\"lookupMode.GRID\" [removeiconarialabel]=\"resource[editField.label]\"\r\n                        [gridmode]=\"GridModeValues.MODAl\" [lookuptype]=\"lookupType.SINGLE\"\r\n                        [usergridrequest]=\"userGridRequest\" [lookupresourcerequest]=\"lookupResourceRequest\"\r\n                        [usergridstaterequest]=\"userGridStateRequest\" [resourcerequest]=\"resourceRequest\"\r\n                        formControlName=\"{{editField.name}}\">\r\n                      </dxc-claims-user-lookup>\r\n                      <show-errors [control]=\"claimsForm.controls[editField.name]\"></show-errors>\r\n                    </div>\r\n                  </div>\r\n                  <div class=\"col-md-{{editField.columnSize}} mb-4\" *ngSwitchCase=\"fieldsType.textArea\">\r\n                    <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                      [id]=\"editField.name\"></dxc-claims-label>\r\n                    <div>\r\n                      <dxc-claims-textarea id=\"{{editField.id}}\" formControlName=\"{{editField.name}}\"\r\n                        [attr.aria-disabled]=\"editField.disabled\" autosizeMaxRows=\"{{editField.autosizeMaxRows}}\"\r\n                        maxLength={{editField.maxLength}} autosizeMinRows=\"{{editField.autosizeMinRows}}\"\r\n                        textareaAutosize=\"{{editField.textareaAutosize}}\">\r\n                      </dxc-claims-textarea>\r\n                      <show-errors [control]=\"claimsForm.controls[editField.name]\"></show-errors>\r\n                    </div>\r\n                  </div>\r\n                </ng-container>\r\n                <!-- <div class=\"col-md-4\">\r\n\t\t\t          <span *ngIf=\"this.requiredField.includes(editField)\" class=\"mandatory-Field\">*</span>\r\n                <dxc-claims-label [text]=\"resource[editField]\"></dxc-claims-label>\r\n                <dxc-claims-textinput formControlName=\"{{editField}}\" aria-disabled=\"true\" size=\"fillParent\"\r\n                  [className]=\"claimsForm.get(editField).errors?.required ? 'classinavlid' : 'classvalid'\">\r\n                </dxc-claims-textinput>\r\n                <show-errors [control]=\"claimsForm.controls[editField]\"></show-errors>\r\n              </div> -->\r\n              </ng-container>\r\n            </div>\r\n\t\t\r\n          </form>\r\n        </div>\r\n      </td>\r\n    </ng-container>\r\n\r\n    <!--  Columns -->\r\n    <!-- <ng-container *ngFor=\"let column of columns; let i = index\" matColumnDef=\"{{column}}\">\r\n\r\n    <td mat-cell *matCellDef=\"let data; let j = index\" (click)=\"openEdit(data, j)\">\r\n\r\n      <p *ngIf=\"j!==k\">{{data[column]}}</p>\r\n\r\n      <mat-icon *ngIf=\"(column && column.toLowerCase()==='actions' && j!==k )\" matTooltip=\"Delete row\"\r\n        class=\"material-icons\" color=\"primary\" (click)=\"openDialog(data)\">delete</mat-icon>\r\n      <mat-icon id='edit{{j}}' *ngIf=\"(column && column.toLowerCase()==='actions' && j!==k )\" matTooltip=\"Edit row\"\r\n        class=\"material-icons\" color=\"primary\" (click)=\"openEdit(data, j)\">editors</mat-icon>\r\n\r\n      <mat-icon *ngIf=\"(column && column.toLowerCase()==='actions' && j===k )\" matTooltip=\"Update row\"\r\n        class=\"material-icons\" color=\"primary\" (click)=\"doneEdit(data)\">done</mat-icon>\r\n      <mat-icon *ngIf=\"(column && column.toLowerCase()==='actions' && j===k )\" matTooltip=\"Cancel\"\r\n        class=\"material-icons\" color=\"primary\" (click)=\"closeEdit(data)\">clear</mat-icon>\r\n    </td>\r\n\r\n  </ng-container> -->\r\n\r\n\r\n    <tr mat-header-row *matHeaderRowDef=\"displayedColumns;sticky:true\"></tr>\r\n    <tr mat-row *matRowDef=\"let element; columns: displayedColumns; when:isToShowRow\"\r\n      class=\"container example-element-row\" [class.example-expanded-row]=\"expandedElement === element\">\r\n    </tr>\r\n    <tr mat-row *matRowDef=\"let row; columns: ['expandedDetail']\" class=\"example-detail-row\"></tr>\r\n\r\n    <!-- <tr mat-header-row *matHeaderRowDef=\"displayedColumns\"></tr>\r\n  <tr mat-row *matRowDef=\"let row; columns: displayedColumns;\" [ngClass]=\"{'highlight': selectedRowIndex == row.id}\">\r\n\r\n  </tr> -->\r\n\r\n  </table>\r\n</div>\r\n<mat-paginator [pageSizeOptions]=\"paginationOptions\" showFirstLastButtons *ngIf=\"allowpagination && loaded\">\r\n</mat-paginator>\r\n<dxc-claims-dialog #activationdialog arialabelledby=\"lblActivationCode\" *ngIf=\"showPopup\" isCloseVisible=\"true\"\r\n  (onCloseClick)=\"onClosePopup()\">\r\n  <div>\r\n    <div class=\"modal-header pb-2 pt-2\">\r\n\t<h6 class=\"modal-title ml-2\">\r\n      <dxc-claims-label id=\"lblActivationCode\" [text]=\"label\"></dxc-claims-label>\r\n    </h6>\r\n\t</div>\r\n  </div>\r\n  <form [formGroup]=\"suppgridForm\">\r\n    <div class=\"modal-body supp-grid-scroll\">\r\n      <div>\r\n        <div class=\"row float-right mr-1 mb-2\">\r\n\r\n\t\t   <dxc-claims-button id=\"rowsave\" iconname=\"save\" [title]=\"resource['saveButton']\" (onclick)=\"rowsave(suppgridForm)\">\r\n      </dxc-claims-button>\r\n        </div>\r\n      </div>\r\n      <div class=\"\">\r\n        <div  class=\"row float-left mx-2\">\r\n\t\t \r\n      <div *ngIf=\"this.editableFields.viewmode === viewMode\" class=\"row\">\r\n        <ng-container *ngFor=\"let editField1 of editableFields.section \">\r\n      \r\n\t\t\t\t\t  \r\n                    <dxc-claims-sub-heading class=\"col-md-12 px-0\" [heading]=\"editField1.title\">\r\n                    </dxc-claims-sub-heading>\r\n              <ng-container *ngFor=\"let editField of editField1.fields\">\r\n                <ng-container [ngSwitch]=\"editField.fieldType\" *ngIf=\"editField.visible == true\">\r\n                     <div class=\"col-md-4 mb-4\" *ngSwitchCase=\"fieldsType.textInput\">\r\n                      <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                        [id]=\"editField.name\"></dxc-claims-label>\r\n                      <div>\r\n                        <dxc-claims-textinput id=\"{{editField.name}}\" arialabelledby=\"cl_{{editField.name}}\"\r\n                          formControlName=\"{{editField.name}}\" [attr.aria-disabled]=\"editField.disabled\"\r\n                          multiline=\"{{editField.multiline}}\" size=\"fillParent\"  [disabled]=\"editField.disabled\"\r\n                          [className]=\"suppgridForm.get(editField.name).errors?.required ? 'classinavlid' : 'classvalid'\">\r\n                        </dxc-claims-textinput>\r\n                        <show-errors [control]=\"suppgridForm.controls[editField.name]\"></show-errors>\r\n                      </div>\r\n                    </div>\r\n                    <div class=\"col-md-2 mb-4\" *ngSwitchCase=\"fieldsType.dropdown\">\r\n                      <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                        [id]=\"editField.name\"></dxc-claims-label>\r\n                      <div>\r\n                        <dxc-claims-dropdown arialabelledby=\"cl_{{editField.name}}\" sizes=\"fitContent\" margin=\"small\"\r\n                          [attr.aria-disabled]=\"editField.disabled\" [options]=\"editField.options\"  [disabled]=\"editField.disabled\"\r\n                          formControlName=\"{{editField.name}}\" [multiple]=\"editField.multiple\"\r\n                          [className]=\"suppgridForm.get(editField.name).errors?.required ? 'classinavlid' : 'classvalid'\">\r\n                        </dxc-claims-dropdown>\r\n                        <show-errors [control]=\"suppgridForm.controls[editField.name]\"></show-errors>\r\n                      </div>\r\n                    </div>\r\n                    <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.dxcDate\">\r\n                      <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                        [id]=\"editField.name\"></dxc-claims-label>\r\n                      <div>\r\n                        <dxc-claims-datepicker arialabelledby=\"cl_{{editField.name}}\" [label]=\"resource[editField.label]\"\r\n                          [format]=\"editField.format\" id=\"{{editField.name}}\" [required]=\"editField.required\"\r\n                          disableRipple=\"true\" view=\"multi-year\" [iconSrc]=\"editField.iconSrc\"\r\n                          formControlName=\"{{editField.name}}\"></dxc-claims-datepicker>\r\n                        <show-errors [control]=\"suppgridForm.controls[editField.name]\"></show-errors>\r\n                      </div>\r\n                    </div>\r\n                    <div class=\"col-md-2 mb-4\" *ngSwitchCase=\"fieldsType.checkbox\">\r\n                      <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                        [id]=\"editField.name\"></dxc-claims-label>\r\n                      <div>\r\n                        <dxc-claims-checkbox id=\"{{editField.name}}\" arialabelledby=\"cl_{{editField.name}}\"\r\n                          [disabled]=\"editField.disabled\" [checked]=\"editField.checked\" labelPosition=\"after\"\r\n                          formControlName=\"{{editField.name}}\"></dxc-claims-checkbox>\r\n                        <show-errors [control]=\"suppgridForm.controls[editField.name]\"></show-errors>\r\n                      </div>\r\n                    </div>\r\n                    <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.codeLookup\">\r\n                      <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                        [id]=\"editField.name\"></dxc-claims-label>\r\n                      <div>\r\n                        <dxc-claims-code-lookup [mode]=\"lookupMode.GRID\" [removeiconarialabel]=\"resource[editField.label]\"\r\n                          [label]=\"resource[editField.label]\" [gridmode]=\"GridModeValues.MODAl\" [disabled]=\"editField.disabled\" \r\n                           [lookuptype]=\"editField.lookupType\" [sourcerequest]=\"editField.codeRequest\"\r\n                          [resourcerequest]=\"resourceRequest\" [gridstaterequest]=\"gridStateRequest\"\r\n                          formControlName=\"{{editField.name}}\"></dxc-claims-code-lookup>\r\n                        <show-errors [control]=\"suppgridForm.controls[editField.name]\"></show-errors>\r\n                      </div>\r\n                    </div>\r\n                   <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.supplementalGrid\">\r\n                      <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                        [id]=\"editField.name\"></dxc-claims-label>\r\n                      <div>\r\n                        <dxc-claims-code-lookup [mode]=\"lookupMode.GRID\" [removeiconarialabel]=\"resource[editField.label]\"\r\n                          [label]=\"resource[editField.label]\" [gridmode]=\"GridModeValues.MODAl\"\r\n                           [lookuptype]=\"editField.lookupType\" [sourcerequest]=\"editField.codeRequest\"\r\n\t\t\t\t\t\t    [allowServerFilter]=\"editField.allowServerFilter\"\r\n                          [resourcerequest]=\"resourceRequest\" [gridstaterequest]=\"editField.supplementalgridstateRequest\"\r\n                          formControlName=\"{{editField.name}}\"></dxc-claims-code-lookup>\r\n                        <show-errors [control]=\"suppgridForm.controls[editField.name]\"></show-errors>\r\n                      </div>\r\n                    </div>\r\n                    <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.orghLookup\">\r\n                      <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                        [id]=\"editField.name\"></dxc-claims-label>\r\n                      <div>\r\n                        <dxc-claims-orghlookup [removeiconarialabel]=\"resource[editField.label]\"\r\n                          [label]=\"resource[editField.label]\" [lookuptype]=\"editField.lookupType\" [disabled]=\"editField.disabled\"\r\n                          [resourcerequest]=\"orghresourceRequest\" [topnode]=\"topNode\" [level]=\"editField.level\" [treerequest]=\"treeSourceRequest\"\r\n                          [gridStateRequest]=\"orghgridStateRequest\" formControlName=\"{{editField.name}}\">\r\n                        </dxc-claims-orghlookup>\r\n                        <show-errors [control]=\"suppgridForm.controls[editField.name]\"></show-errors>\r\n                      </div>\r\n                    </div>\r\n                    <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.crudLookup\">\r\n                      <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                        [id]=\"editField.name\"></dxc-claims-label>\r\n                      <div>\r\n                        <dxc-claims-crud-lookup [mode]=\"lookupMode.GRID\" [removeiconarialabel]=\"resource[editField.label]\"\r\n                          [addrequired]=\"editField.addrequired\" [autosearchrequired]=\"editField.autosearchrequired\"\r\n\t                        [minimumColumns]=\"editField.minimumColumns\" [maximumColumns]=\"editField.maximumColumns\"\t\r\n                          [label]=\"resource[editField.label]\" [gridmode]=\"GridModeValues.MODAl\"\r\n                          [lookuptype]=\"lookupType.MULTI\" formControlName=\"{{editField.name}}\"></dxc-claims-crud-lookup>\r\n                        <show-errors [control]=\"suppgridForm.controls[editField.name]\"></show-errors>\r\n                      </div>\r\n                    </div>\r\n                    <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.userLookup\">\r\n                      <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                        id=\"lbl_{{editField.name}}\"></dxc-claims-label>\r\n                      <div>\r\n                        <dxc-claims-user-lookup [label]=\"resource[editField.label]\"\r\n                          [userlookupoptions]=\"editField.userLookupOptions\" id=\"{{editField.name}}\"\r\n                          [mode]=\"lookupMode.GRID\" [removeiconarialabel]=\"resource[editField.label]\"\r\n                          [gridmode]=\"GridModeValues.MODAl\" [lookuptype]=\"lookupType.SINGLE\"\r\n                          [usergridrequest]=\"userGridRequest\" [lookupresourcerequest]=\"lookupResourceRequest\"\r\n                          [usergridstaterequest]=\"userGridStateRequest\" [resourcerequest]=\"resourceRequest\"\r\n                          formControlName=\"{{editField.name}}\">\r\n                        </dxc-claims-user-lookup>\r\n                        <show-errors [control]=\"suppgridForm.controls[editField.name]\"></show-errors>\r\n                      </div>\r\n                    </div>\r\n                    <div class=\"col-md-{{editField.columnSize}} mb-4\" *ngSwitchCase=\"fieldsType.textArea\">\r\n                      <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                        [id]=\"editField.name\"></dxc-claims-label>\r\n                      <div>\r\n                        <dxc-claims-textarea id=\"{{editField.id}}\" formControlName=\"{{editField.name}}\"\r\n                          [attr.aria-disabled]=\"editField.disabled\" autosizeMaxRows=\"{{editField.autosizeMaxRows}}\"\r\n                          maxLength={{editField.maxLength}} autosizeMinRows=\"{{editField.autosizeMinRows}}\"\r\n                          textareaAutosize=\"{{editField.textareaAutosize}}\">\r\n                        </dxc-claims-textarea>\r\n                        <show-errors [control]=\"suppgridForm.controls[editField.name]\"></show-errors>\r\n                      </div>\r\n                    </div>\r\n                </ng-container>\r\n                 \r\n              </ng-container>\r\n        </ng-container>\r\n            </div>\r\n    </div>\r\n      </div>\r\n    </div>\r\n  </form>\r\n</dxc-claims-dialog>\r\n<!-- <mat-paginator [pageSizeOptions]=\"[5, 10, 25, 100]\"></mat-paginator> -->",
                providers: [CrudTableService, {
                        provide: NG_VALUE_ACCESSOR,
                        useExisting: forwardRef((/**
                         * @return {?}
                         */
                        () => AssureCrudTableComponent)),
                        multi: true
                    }],
                animations: [
                    trigger('detailExpand', [
                        state('collapsed', style({ height: '0px', minHeight: '0' })),
                        state('expanded', style({ height: '*' })),
                        transition('expanded <=> collapsed', animate('225ms cubic-bezier(0.4, 0.0, 0.2, 1)')),
                    ]),
                ],
                styles: ["table{height:50%;width:100%}.material-icons{cursor:pointer}.highlight{background:#f5f5f5}tr.example-detail-row{height:0}tr.example-element-row:not(.example-expanded-row):hover{background:#f5f5f5}tr.example-element-row:not(.example-expanded-row):active{background:#efefef}.example-element-row td{border-bottom-width:0}.example-element-detail{overflow:hidden;display:-webkit-box;display:flex}.example-element-diagram{min-width:80px;border:2px solid #000;padding:8px;font-weight:lighter;margin:8px 0;height:104px}.example-element-symbol{font-weight:700;font-size:40px;line-height:normal}.example-element-description{padding:16px}.example-element-description-attribution{opacity:.5}button{margin:2px}.container{position:relative;width:300px}td{position:relative!important}.container>img{border:1px solid red}.container>td>div{display:block;visibility:hidden;top:0;position:absolute;text-align:center;background:#ffffff26}.cell-focus:focus>div,.container:focus-within>td>div,.container:hover>td>div{visibility:visible}.table-icons{margin-top:-8%}.row-create{float:right;right:1%;position:absolute}.expand-row-class{display:-webkit-box;display:flex;position:absolute;right:4%;float:right}.display-flex-d{display:-webkit-box;display:flex}.button-margin{margin-right:20%}.cell-position{position:relative!important}.form-width{width:100%}.form-height{max-height:400px}.group-button{display:-webkit-inline-box;display:inline-flex;float:right;width:10%}.close-icon{position:absolute;right:0;top:0}.mandatory-Field{color:red;float:left}.save-icon-align{margin-right:-1px}.crud-scroll{overflow:auto;box-shadow:0 5px 5px -3px rgba(0,0,0,.2),0 8px 10px 1px rgba(0,0,0,.14),0 3px 14px 2px rgba(0,0,0,.12)}::-webkit-scrollbar{width:8px;height:8px}.crud-scroll .mat-cell:focus,.crud-scroll .mat-header-cell:focus,.crud-scroll .mat-row:focus{outline:solid 2px;outline-color:#499fea!important}td.mat-cell:last-of-type,td.mat-footer-cell:last-of-type,th.mat-header-cell:last-of-type{padding-right:2%}.cellIcon{border:none;background:0 0}.green-icon{color:green}.red-icon{color:red}.subsection-heading{background:#d9d9d9;top:7px}.link--btn-next:before{top:3px!important;width:30px!important;height:30px!important;left:14px!important}.link--btn-next:after{margin:-1rem 1.3rem;top:27px!important;left:5px!important}.supp-grid-scroll{height:calc(100vh - 150px)!important;overflow-y:auto}.gridBtnPostion{text-align:center;overflow:hidden;width:80px;position:absolute;height:30px;background-color:#f8f8f8;border-left:0;left:-70px;float:left;margin-top:14px}.iconPostion{position:absolute;left:0;width:100%;white-space:nowrap}.cellContentPostion{padding-left:60px;padding-top:14px;float:left}.iconProp{font-size:20px;margin:0 5px;border:1px solid rgba(34,36,38,.15);border-radius:.2rem;color:#776d6d}.example-element-row:hover>td>div{left:9px}"]
            }] }
];
/** @nocollapse */
AssureCrudTableComponent.ctorParameters = () => [
    { type: FormBuilder },
    { type: MatDialog },
    { type: CrudTableService },
    { type: MessageService },
    { type: ConfirmationDialogService },
    { type: ConfigurationsetupService },
    { type: CrudGridHelper },
    { type: ElementRef },
    { type: Helper },
    { type: LocalStorageService }
];
AssureCrudTableComponent.propDecorators = {
    data: [{ type: Input }],
    columns: [{ type: Input }],
    editableColumns: [{ type: Input }],
    dateColumns: [{ type: Input }],
    requiredField: [{ type: Input }],
    allowpagination: [{ type: Input }],
    pageSizeOptions: [{ type: Input }],
    notification: [{ type: Input }],
    searchable: [{ type: Input }],
    multiple: [{ type: Input }],
    maxChar: [{ type: Input }],
    sourceRequest: [{ type: Input }],
    deleteRequest: [{ type: Input }],
    editRequest: [{ type: Input }],
    createRequest: [{ type: Input }],
    allowserverSideRequest: [{ type: Input }],
    isAddRequired: [{ type: Input }],
    label: [{ type: Input }],
    isPopupVisible: [{ type: Input }],
    isEditRequired: [{ type: Input }],
    isDeleteRequired: [{ type: Input }],
    uniqueIdentifier: [{ type: Input }],
    resource: [{ type: Input }],
    dataNodeName: [{ type: Input }],
    parentForm: [{ type: Input }],
    action: [{ type: Output }],
    customColumnRenderer: [{ type: Output }],
    formControlUpdater: [{ type: Output }],
    stateChange: [{ type: Output }],
    state: [{ type: Input }],
    paginator: [{ type: ViewChild, args: [MatPaginator, { static: false },] }],
    sort: [{ type: ViewChild, args: [MatSort, { static: false },] }]
};
if (false) {
    /** @type {?} */
    AssureCrudTableComponent.prototype.data;
    /** @type {?} */
    AssureCrudTableComponent.prototype.columns;
    /** @type {?} */
    AssureCrudTableComponent.prototype.editableColumns;
    /** @type {?} */
    AssureCrudTableComponent.prototype.dateColumns;
    /** @type {?} */
    AssureCrudTableComponent.prototype.requiredField;
    /** @type {?} */
    AssureCrudTableComponent.prototype.allowpagination;
    /** @type {?} */
    AssureCrudTableComponent.prototype.pageSizeOptions;
    /** @type {?} */
    AssureCrudTableComponent.prototype.notification;
    /** @type {?} */
    AssureCrudTableComponent.prototype.searchable;
    /** @type {?} */
    AssureCrudTableComponent.prototype.multiple;
    /** @type {?} */
    AssureCrudTableComponent.prototype.maxChar;
    /** @type {?} */
    AssureCrudTableComponent.prototype.sourceRequest;
    /** @type {?} */
    AssureCrudTableComponent.prototype.deleteRequest;
    /** @type {?} */
    AssureCrudTableComponent.prototype.editRequest;
    /** @type {?} */
    AssureCrudTableComponent.prototype.createRequest;
    /** @type {?} */
    AssureCrudTableComponent.prototype.allowserverSideRequest;
    /** @type {?} */
    AssureCrudTableComponent.prototype.isAddRequired;
    /** @type {?} */
    AssureCrudTableComponent.prototype.label;
    /** @type {?} */
    AssureCrudTableComponent.prototype.isPopupVisible;
    /** @type {?} */
    AssureCrudTableComponent.prototype.isEditRequired;
    /** @type {?} */
    AssureCrudTableComponent.prototype.isDeleteRequired;
    /** @type {?} */
    AssureCrudTableComponent.prototype.uniqueIdentifier;
    /** @type {?} */
    AssureCrudTableComponent.prototype.resource;
    /** @type {?} */
    AssureCrudTableComponent.prototype.dataNodeName;
    /** @type {?} */
    AssureCrudTableComponent.prototype.parentForm;
    /** @type {?} */
    AssureCrudTableComponent.prototype.suppgridForm;
    /** @type {?} */
    AssureCrudTableComponent.prototype.action;
    /** @type {?} */
    AssureCrudTableComponent.prototype.customColumnRenderer;
    /** @type {?} */
    AssureCrudTableComponent.prototype.formControlUpdater;
    /** @type {?} */
    AssureCrudTableComponent.prototype.stateChange;
    /** @type {?} */
    AssureCrudTableComponent.prototype.paginator;
    /** @type {?} */
    AssureCrudTableComponent.prototype.sort;
    /** @type {?} */
    AssureCrudTableComponent.prototype.claimsForm;
    /** @type {?} */
    AssureCrudTableComponent.prototype.displayedColumns;
    /** @type {?} */
    AssureCrudTableComponent.prototype.editableFields;
    /** @type {?} */
    AssureCrudTableComponent.prototype.dateFields;
    /** @type {?} */
    AssureCrudTableComponent.prototype.paginationOptions;
    /** @type {?} */
    AssureCrudTableComponent.prototype.k;
    /** @type {?} */
    AssureCrudTableComponent.prototype.rowData;
    /** @type {?} */
    AssureCrudTableComponent.prototype.isSearchable;
    /** @type {?} */
    AssureCrudTableComponent.prototype.selectedRowIndex;
    /** @type {?} */
    AssureCrudTableComponent.prototype.maxCharsInColumn;
    /** @type {?} */
    AssureCrudTableComponent.prototype.message;
    /** @type {?} */
    AssureCrudTableComponent.prototype.isEnabled;
    /** @type {?} */
    AssureCrudTableComponent.prototype.expandedElement;
    /** @type {?} */
    AssureCrudTableComponent.prototype.loaded;
    /** @type {?} */
    AssureCrudTableComponent.prototype.dataSource;
    /** @type {?} */
    AssureCrudTableComponent.prototype.fieldsType;
    /** @type {?} */
    AssureCrudTableComponent.prototype.viewMode;
    /** @type {?} */
    AssureCrudTableComponent.prototype.globalResource;
    /** @type {?} */
    AssureCrudTableComponent.prototype.isUnSavedData;
    /** @type {?} */
    AssureCrudTableComponent.prototype.gridStateRequest;
    /** @type {?} */
    AssureCrudTableComponent.prototype.userGridStateRequest;
    /** @type {?} */
    AssureCrudTableComponent.prototype.resourceRequest;
    /** @type {?} */
    AssureCrudTableComponent.prototype.lookupResourceRequest;
    /** @type {?} */
    AssureCrudTableComponent.prototype.lookupMode;
    /** @type {?} */
    AssureCrudTableComponent.prototype.GridModeValues;
    /** @type {?} */
    AssureCrudTableComponent.prototype.lookupType;
    /** @type {?} */
    AssureCrudTableComponent.prototype.distributionValue;
    /** @type {?} */
    AssureCrudTableComponent.prototype.isEditForm;
    /** @type {?} */
    AssureCrudTableComponent.prototype.showPopup;
    /** @type {?} */
    AssureCrudTableComponent.prototype.objDataToEmit;
    /** @type {?} */
    AssureCrudTableComponent.prototype.fieldOptions;
    /** @type {?} */
    AssureCrudTableComponent.prototype.tableHeight;
    /** @type {?} */
    AssureCrudTableComponent.prototype.saveIconName;
    /** @type {?} */
    AssureCrudTableComponent.prototype.uniqueColumn;
    /** @type {?} */
    AssureCrudTableComponent.prototype.userGridRequest;
    /** @type {?} */
    AssureCrudTableComponent.prototype.orghgridStateRequest;
    /** @type {?} */
    AssureCrudTableComponent.prototype.treeSourceRequest;
    /** @type {?} */
    AssureCrudTableComponent.prototype.orghresourceRequest;
    /** @type {?} */
    AssureCrudTableComponent.prototype.columnsarray;
    /** @type {?} */
    AssureCrudTableComponent.prototype.editablefieldsArray;
    /** @type {?} */
    AssureCrudTableComponent.prototype.userName;
    /** @type {?} */
    AssureCrudTableComponent.prototype.topNode;
    /** @type {?} */
    AssureCrudTableComponent.prototype.reload;
    /** @type {?} */
    AssureCrudTableComponent.prototype.setDataSourceAttributes;
    /** @type {?} */
    AssureCrudTableComponent.prototype.onChangeRegister;
    /** @type {?} */
    AssureCrudTableComponent.prototype.onClosePopup;
    /** @type {?} */
    AssureCrudTableComponent.prototype.addRow;
    /** @type {?} */
    AssureCrudTableComponent.prototype.onRowSelection;
    /** @type {?} */
    AssureCrudTableComponent.prototype.deleteRow;
    /**
     * @type {?}
     * @private
     */
    AssureCrudTableComponent.prototype.removeRowFromDataSource;
    /** @type {?} */
    AssureCrudTableComponent.prototype.rowsave;
    /** @type {?} */
    AssureCrudTableComponent.prototype.closeExpandRow;
    /** @type {?} */
    AssureCrudTableComponent.prototype.expandRow;
    /** @type {?} */
    AssureCrudTableComponent.prototype.bindOptions;
    /** @type {?} */
    AssureCrudTableComponent.prototype.getData;
    /** @type {?} */
    AssureCrudTableComponent.prototype.onBlur;
    /** @type {?} */
    AssureCrudTableComponent.prototype.isToShowRow;
    /** @type {?} */
    AssureCrudTableComponent.prototype.setFocus;
    /**
     * @type {?}
     * @private
     */
    AssureCrudTableComponent.prototype.fb;
    /** @type {?} */
    AssureCrudTableComponent.prototype.dialog;
    /**
     * @type {?}
     * @private
     */
    AssureCrudTableComponent.prototype.helper;
    /**
     * @type {?}
     * @private
     */
    AssureCrudTableComponent.prototype.messageService;
    /**
     * @type {?}
     * @private
     */
    AssureCrudTableComponent.prototype.confirmationDialogService;
    /**
     * @type {?}
     * @private
     */
    AssureCrudTableComponent.prototype.config;
    /**
     * @type {?}
     * @private
     */
    AssureCrudTableComponent.prototype.crudHelper;
    /**
     * @type {?}
     * @private
     */
    AssureCrudTableComponent.prototype.elRef;
    /**
     * @type {?}
     * @private
     */
    AssureCrudTableComponent.prototype.dateHelper;
    /**
     * @type {?}
     * @private
     */
    AssureCrudTableComponent.prototype._localStorageService;
}

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/sub-heading/sub-heading.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class SubHeadingComponent {
    constructor() { }
    /**
     * @return {?}
     */
    ngOnInit() {
    }
}
SubHeadingComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-claims-sub-heading',
                template: "<div *ngIf=\"relationicon\" class=\"row ml-0 mr-0  pt-1 pb-1 codrelhdrbg\">\r\n    <mat-icon class=\"mat-icon material-icons mat-icon-no-color notranslate topBarIcons ml-2 mt-0 mb-1 mr-2 purple-text\"\r\n        role=\"img\">play_circle_filled</mat-icon>\r\n    <h6 id=\"lbl_scriptModel\" class=\"mb-0 font-weight-bold mt-2 mr-2 ml-2\" tabindex=\"0\" role=\"heading\">\r\n        {{heading}}\r\n        {{relation}}\r\n    </h6>\r\n    <span class=\"mt-2\">\r\n        <mat-icon class=\"mat-icon material-icons notranslate mat-icon-no-color\" role=\"img\" aria-hidden=\"true\">\r\n            {{relationicon}}</mat-icon>\r\n    </span>\r\n    <h6 class=\"mb-0 font-weight-bold mt-2 mr-2 ml-2\" tabindex=\"0\" role=\"heading\"> {{subheading}}</h6>\r\n</div>\r\n<div *ngIf=\"!relationicon\" class=\"row ml-0 mr-0 pt-1 pb-2 codrelhdrbg\">\r\n    <mat-icon class=\"mat-icon material-icons mat-icon-no-color notranslate topBarIcons ml-2 mt-0 mb-1 mr-2 purple-text\"\r\n        role=\"img\">play_circle_filled</mat-icon>\r\n    <h6 id=\"lbl_scriptModel\" class=\"mb-0 font-weight-bold mt-2 mr-2 ml-2\" tabindex=\"0\" role=\"heading\">\r\n        {{heading}} {{relation}}\r\n    </h6>\r\n</div>",
                styles: [".purple-text{font-size:2rem;color:#6f2c91}.codrelhdrbg{background:#d9d9d9}.codeRelMaparrow .mat-icon{position:relative;top:.3rem}"]
            }] }
];
/** @nocollapse */
SubHeadingComponent.ctorParameters = () => [];
SubHeadingComponent.propDecorators = {
    heading: [{ type: Input }],
    relation: [{ type: Input }],
    relationicon: [{ type: Input }],
    subheading: [{ type: Input }]
};
if (false) {
    /** @type {?} */
    SubHeadingComponent.prototype.heading;
    /** @type {?} */
    SubHeadingComponent.prototype.relation;
    /** @type {?} */
    SubHeadingComponent.prototype.relationicon;
    /** @type {?} */
    SubHeadingComponent.prototype.subheading;
}

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/sub-heading/sub-heading.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class SubHeadingModule {
    /**
     * @return {?}
     */
    static forRoot() {
        return {
            ngModule: SubHeadingModule
        };
    }
}
SubHeadingModule.decorators = [
    { type: NgModule, args: [{
                declarations: [SubHeadingComponent],
                imports: [
                    CommonModule,
                    MatIconModule
                ],
                exports: [SubHeadingComponent]
            },] }
];

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/crud-table/crud-table.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class CrudTableModule {
    /**
     * @return {?}
     */
    static forRoot() {
        return {
            ngModule: CrudTableModule,
            providers: [CrudGridHelper]
        };
    }
}
CrudTableModule.decorators = [
    { type: NgModule, args: [{
                declarations: [AssureCrudTableComponent, ShowErrorsComponent],
                imports: [
                    CommonModule, MatTableModule, MatPaginatorModule, MatFormFieldModule, MatInputModule, MatDialogModule,
                    MatButtonModule, MatIconModule,
                    MatGridListModule, MatSortModule, MatCardModule, MatTooltipModule, MatDatepickerModule, MatNativeDateModule,
                    FormsModule,
                    ReactiveFormsModule,
                    ButtonModule,
                    TextinputModule,
                    DropdownModule,
                    DatepickerModule,
                    TextareaModule,
                    LabelModule,
                    LookupModule,
                    CheckboxModule,
                    DXCDialogModule,
                    DialogModule,
                    SubHeadingModule
                ],
                exports: [AssureCrudTableComponent]
            },] }
];

/**
 * @fileoverview added by tsickle
 * Generated from: lib/models/lookup/lookup.model.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
/**
 * @record
 */
function ILookup() { }
if (false) {
    /** @type {?} */
    ILookup.prototype.ClaimantEid;
    /** @type {?} */
    ILookup.prototype.CoverageKey;
    /** @type {?} */
    ILookup.prototype.CovgSeqNum;
    /** @type {?} */
    ILookup.prototype.CovTypeCodeId;
    /** @type {?} */
    ILookup.prototype.CurrentPageNumber;
    /** @type {?} */
    ILookup.prototype.DeptEId;
    /** @type {?} */
    ILookup.prototype.DescriptionSearch;
    /** @type {?} */
    ILookup.prototype.EventDate;
    /** @type {?} */
    ILookup.prototype.EventId;
    /** @type {?} */
    ILookup.prototype.FieldName;
    /** @type {?} */
    ILookup.prototype.Filter;
    /** @type {?} */
    ILookup.prototype.FormName;
    /** @type {?} */
    ILookup.prototype.Index;
    /** @type {?} */
    ILookup.prototype.InsuredEid;
    /** @type {?} */
    ILookup.prototype.IsFFPmt;
    /** @type {?} */
    ILookup.prototype.Jurisdiction;
    /** @type {?} */
    ILookup.prototype.LOB;
    /** @type {?} */
    ILookup.prototype.LookupString;
    /** @type {?} */
    ILookup.prototype.LookupType;
    /** @type {?} */
    ILookup.prototype.LossTypeCodeId;
    /** @type {?} */
    ILookup.prototype.orgLevel;
    /** @type {?} */
    ILookup.prototype.ParentCodeID;
    /** @type {?} */
    ILookup.prototype.PolicyId;
    /** @type {?} */
    ILookup.prototype.PolicyLOB;
    /** @type {?} */
    ILookup.prototype.PolUnitRowId;
    /** @type {?} */
    ILookup.prototype.RcRowId;
    /** @type {?} */
    ILookup.prototype.RsvStatusParent;
    /** @type {?} */
    ILookup.prototype.SessionClaimId;
    /** @type {?} */
    ILookup.prototype.SessionLOB;
    /** @type {?} */
    ILookup.prototype.sPayCol;
    /** @type {?} */
    ILookup.prototype.Title;
    /** @type {?} */
    ILookup.prototype.TransId;
    /** @type {?} */
    ILookup.prototype.TransSeqNum;
    /** @type {?} */
    ILookup.prototype.TriggerDate;
    /** @type {?} */
    ILookup.prototype.TypeLimits;
}
/**
 * @record
 */
function ICodes() { }
if (false) {
    /** @type {?} */
    ICodes.prototype.id;
    /** @type {?} */
    ICodes.prototype.shortCode;
    /** @type {?} */
    ICodes.prototype.desc;
    /** @type {?|undefined} */
    ICodes.prototype.codeTable;
    /** @type {?|undefined} */
    ICodes.prototype.display;
}
/**
 * @record
 */
function ICodeLookup() { }
if (false) {
    /** @type {?} */
    ICodeLookup.prototype.bIsMobileAdjuster;
    /** @type {?} */
    ICodeLookup.prototype.bIsMobilityAdjuster;
    /** @type {?} */
    ICodeLookup.prototype.ClaimantEid;
    /** @type {?} */
    ICodeLookup.prototype.CoverageKey;
    /** @type {?} */
    ICodeLookup.prototype.CovgSeqNum;
    /** @type {?} */
    ICodeLookup.prototype.CovTypeCodeId;
    /** @type {?} */
    ICodeLookup.prototype.DeptEId;
    /** @type {?} */
    ICodeLookup.prototype.EventDate;
    /** @type {?} */
    ICodeLookup.prototype.EventId;
    /** @type {?} */
    ICodeLookup.prototype.FieldName;
    /** @type {?} */
    ICodeLookup.prototype.Filter;
    /** @type {?} */
    ICodeLookup.prototype.FormName;
    /** @type {?} */
    ICodeLookup.prototype.InsuredEid;
    /** @type {?} */
    ICodeLookup.prototype.IsFFPmt;
    /** @type {?} */
    ICodeLookup.prototype.Jurisdiction;
    /** @type {?} */
    ICodeLookup.prototype.LOB;
    /** @type {?} */
    ICodeLookup.prototype.LossTypeCodeId;
    /** @type {?} */
    ICodeLookup.prototype.PageNumber;
    /** @type {?} */
    ICodeLookup.prototype.ParentCodeID;
    /** @type {?} */
    ICodeLookup.prototype.PolicyId;
    /** @type {?} */
    ICodeLookup.prototype.PolicyLOB;
    /** @type {?} */
    ICodeLookup.prototype.PolUnitRowId;
    /** @type {?} */
    ICodeLookup.prototype.RcRowId;
    /** @type {?} */
    ICodeLookup.prototype.RecordCount;
    /** @type {?} */
    ICodeLookup.prototype.RsvStatusParent;
    /** @type {?} */
    ICodeLookup.prototype.SessionClaimId;
    /** @type {?} */
    ICodeLookup.prototype.SessionLOB;
    /** @type {?} */
    ICodeLookup.prototype.ShowCheckBox;
    /** @type {?} */
    ICodeLookup.prototype.SortColumn;
    /** @type {?} */
    ICodeLookup.prototype.SortOrder;
    /** @type {?} */
    ICodeLookup.prototype.sPayCol;
    /** @type {?} */
    ICodeLookup.prototype.TableName;
    /** @type {?} */
    ICodeLookup.prototype.Title;
    /** @type {?} */
    ICodeLookup.prototype.TransId;
    /** @type {?} */
    ICodeLookup.prototype.TransSeqNum;
    /** @type {?} */
    ICodeLookup.prototype.TriggerDate;
    /** @type {?} */
    ICodeLookup.prototype.TypeLimits;
    /** @type {?} */
    ICodeLookup.prototype.ClaimType;
    /** @type {?} */
    ICodeLookup.prototype.CountryID;
}
/**
 * @record
 */
function ILookupResponse() { }
if (false) {
    /** @type {?} */
    ILookupResponse.prototype.codes;
}
/**
 * @record
 */
function ILookupParams() { }
if (false) {
    /** @type {?} */
    ILookupParams.prototype.tableName;
    /** @type {?} */
    ILookupParams.prototype.fieldName;
    /** @type {?} */
    ILookupParams.prototype.fieldTitle;
    /** @type {?} */
    ILookupParams.prototype.search;
    /** @type {?} */
    ILookupParams.prototype.filter;
    /** @type {?} */
    ILookupParams.prototype.key;
}
/**
 * @record
 */
function IUsers() { }
if (false) {
    /** @type {?} */
    IUsers.prototype.id;
    /** @type {?} */
    IUsers.prototype.name;
    /** @type {?} */
    IUsers.prototype.email;
    /** @type {?} */
    IUsers.prototype.type;
}

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/assurespinner/assurespinner.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class AssurespinnerComponent {
    /**
     * @param {?} loaderService
     */
    constructor(loaderService) {
        this.loaderService = loaderService;
        this.show = false;
        this.type = 'indeterminate';
        this.theme = 'light';
        this.showValue = false;
        this.mode = 'large';
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        this.subscription = this.loaderService.loaderState
            .subscribe((/**
         * @param {?} state
         * @return {?}
         */
        (state) => {
            this.show = state.show;
            //     this.changeDetectionRef.markForCheck();
        }));
    }
}
AssurespinnerComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-claims-spinner',
                template: "<div [hidden]=\"!show\" class=\"spinner-wrapper\">\r\n  <dxc-spinner class=\"marginspinner\" [overlay]=\"overlay\" [theme]=\"theme\" [value]=\"value\" [margin]=\"margin\" [label]=\"label\"\r\n    [showValue]=\"showValue\" [mode]=\"mode\"></dxc-spinner>\r\n</div>\r\n",
                styles: [".spinner-wrapper{text-align:center;-webkit-box-pack:center;justify-content:center;position:absolute;z-index:99999;width:99.9%;height:99.9%;background:rgba(153,153,153,.6)}.spinner-wrapper-preview{position:absolute;z-index:999999;top:3%;left:40%}.spinner>div{width:11px;height:11px;background-color:#2462b9;border-radius:100%;display:inline-block;-webkit-animation:1.4s ease-in-out infinite both sk-bouncedelay;animation:1.4s ease-in-out infinite both sk-bouncedelay}.marginspinner{margin-top:40vh}"]
            }] }
];
/** @nocollapse */
AssurespinnerComponent.ctorParameters = () => [
    { type: LoaderService }
];
AssurespinnerComponent.propDecorators = {
    theme: [{ type: Input }],
    value: [{ type: Input }],
    label: [{ type: Input }],
    showValue: [{ type: Input }],
    overlay: [{ type: Input }],
    mode: [{ type: Input }],
    margin: [{ type: Input }]
};
if (false) {
    /** @type {?} */
    AssurespinnerComponent.prototype.show;
    /** @type {?} */
    AssurespinnerComponent.prototype.type;
    /** @type {?} */
    AssurespinnerComponent.prototype.theme;
    /** @type {?} */
    AssurespinnerComponent.prototype.value;
    /** @type {?} */
    AssurespinnerComponent.prototype.label;
    /** @type {?} */
    AssurespinnerComponent.prototype.showValue;
    /** @type {?} */
    AssurespinnerComponent.prototype.overlay;
    /** @type {?} */
    AssurespinnerComponent.prototype.mode;
    /** @type {?} */
    AssurespinnerComponent.prototype.margin;
    /**
     * @type {?}
     * @private
     */
    AssurespinnerComponent.prototype.subscription;
    /**
     * @type {?}
     * @private
     */
    AssurespinnerComponent.prototype.loaderService;
}

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/assurespinner/assurespinner.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class AssurespinnerModule {
    /**
     * @return {?}
     */
    static forRoot() {
        return {
            ngModule: AssurespinnerModule,
        };
    }
}
AssurespinnerModule.decorators = [
    { type: NgModule, args: [{
                declarations: [AssurespinnerComponent],
                imports: [
                    CommonModule,
                    DxcSpinnerModule
                ],
                exports: [AssurespinnerComponent]
            },] }
];

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/size-detector/size-detector.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class SizeDetectorComponent {
    /**
     * @param {?} elementRef
     * @param {?} resizeSvc
     */
    constructor(elementRef, resizeSvc) {
        this.elementRef = elementRef;
        this.resizeSvc = resizeSvc;
        this.prefix = 'is-';
        this.sizes = [
            {
                id: SCREEN_SIZE.XS, name: 'xs',
                css: `d-block d-sm-none`
            },
            {
                id: SCREEN_SIZE.SM, name: 'sm',
                css: `d-none d-sm-block d-md-none`
            },
            {
                id: SCREEN_SIZE.MD, name: 'md',
                css: `d-none d-md-block d-lg-none`
            },
            {
                id: SCREEN_SIZE.LG, name: 'lg',
                css: `d-none d-lg-block d-xl-none`
            },
            {
                id: SCREEN_SIZE.XL, name: 'xl',
                css: `d-none d-xl-block`
            },
        ];
    }
    /**
     * @return {?}
     */
    onResize() {
        this.detectScreenSize();
    }
    /**
     * @return {?}
     */
    ngAfterViewInit() {
        this.detectScreenSize();
    }
    /**
     * @private
     * @return {?}
     */
    detectScreenSize() {
        /** @type {?} */
        const currentSize = this.sizes.find((/**
         * @param {?} x
         * @return {?}
         */
        x => {
            /** @type {?} */
            const el = this.elementRef.nativeElement.querySelector(`.${this.prefix}${x.id}`);
            /** @type {?} */
            const isVisible = window.getComputedStyle(el).display != 'none';
            return isVisible;
        }));
        this.resizeSvc.onResize(currentSize.id);
    }
}
SizeDetectorComponent.decorators = [
    { type: Component, args: [{
                selector: 'app-size-detector',
                template: "<div style=\"display: none;\" *ngFor=\"let s of sizes\" class=\"{{s.css + ' ' + (prefix + s.id) }}\">{{s.name}}</div>\r\n",
                styles: [""]
            }] }
];
/** @nocollapse */
SizeDetectorComponent.ctorParameters = () => [
    { type: ElementRef },
    { type: ResizeService }
];
SizeDetectorComponent.propDecorators = {
    onResize: [{ type: HostListener, args: ["window:resize", [],] }]
};
if (false) {
    /** @type {?} */
    SizeDetectorComponent.prototype.prefix;
    /** @type {?} */
    SizeDetectorComponent.prototype.sizes;
    /**
     * @type {?}
     * @private
     */
    SizeDetectorComponent.prototype.elementRef;
    /**
     * @type {?}
     * @private
     */
    SizeDetectorComponent.prototype.resizeSvc;
}

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/size-detector/size-detector.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class SizeDetectorModule {
    /**
     * @return {?}
     */
    static forRoot() {
        return {
            ngModule: SizeDetectorModule,
            providers: [ResizeService, SCREEN_SIZE]
        };
    }
}
SizeDetectorModule.decorators = [
    { type: NgModule, args: [{
                declarations: [SizeDetectorComponent],
                imports: [
                    CommonModule
                ],
                exports: [SizeDetectorComponent]
            },] }
];

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/toolbar/toolbar.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class ToolbarComponent {
    /**
     * @param {?} configService
     */
    constructor(configService) {
        this.configService = configService;
        this.allowSearch = true;
        // ngOnChanges(changes: SimpleChanges){
        //   if (changes.toolBarList && (!changes.toolBarList.isFirstChange &&
        //     (changes.toolBarList.currentValue !==)
        // }
        this.onClick = (/**
         * @param {?} event
         * @return {?}
         */
        (event) => {
            this.onclick.emit(event);
        });
        this.onclick = new EventEmitter();
        this.searchClick = new EventEmitter();
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        // this.buttonMapping = this.configService.configservice.ButtonIcon;
        // this.resources = this.configService.configservice.Resource;
    }
    /**
     * @param {?} event
     * @return {?}
     */
    onInput(event) {
        this.searchClick.emit(event.target.value);
    }
}
ToolbarComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-claims-toolbar',
                template: "<div class=\"toolbarcontainer\">\r\n  <div id=\"search-1\" matTooltip=\"Search\" class=\"searchcontainer mr-1\" *ngIf=\"allowSearch\">\r\n    <input type=\"search\" autocomplete=\"off\" placeholder=\"Search\" (input)=\"onInput($event)\">\r\n  </div>\r\n  <ng-container *ngFor=\"let btn of toolBarList; index as i; first as isFirst; last as isLast;\">\r\n    <dxc-claims-button\r\n      *ngIf=\"\r\n    configService.configservice.ButtonIcon[btn.rel.toLowerCase()] !== undefined &&\r\n    configService.configservice.ButtonIcon[btn.rel] !=='' && !btn.hidden\"\r\n      [style.border-top-left-radius]=\"isFirst? '.40rem': '0rem'\"\r\n      [style.border-bottom-left-radius]=\"isFirst ? '.40rem': '0rem'\"\r\n      [style.border-top-right-radius]=\"isLast ? '.40rem': '0rem'\"\r\n      [style.border-bottom-right-radius]=\"isLast ? '.40rem': '0rem'\" [name]=\"btn.rel\"\r\n      [title]=\"configService.configservice.Resource[btn.rel.toLowerCase()]\"\r\n      [iconname]=\"configService.configservice.ButtonIcon[btn.rel]\" (onclick)=\"onClick(btn)\">\r\n    </dxc-claims-button>\r\n  </ng-container>\r\n</div>\r\n",
                styles: [".toolbarcontainer{float:right;display:-webkit-box;display:flex;padding:.2em}.searchcontainer{border:1px solid rgba(34,36,38,.15);border-radius:.4rem;background:#fff;line-height:30px;min-width:0;min-width:17px;height:37px;flex-shrink:0}@media only screen and (max-width:600px){#search-1 input[type=search]:focus{width:200px}}"]
            }] }
];
/** @nocollapse */
ToolbarComponent.ctorParameters = () => [
    { type: ConfigurationsetupService }
];
ToolbarComponent.propDecorators = {
    toolBarList: [{ type: Input }],
    allowSearch: [{ type: Input }],
    onclick: [{ type: Output }],
    searchClick: [{ type: Output }]
};
if (false) {
    /** @type {?} */
    ToolbarComponent.prototype.toolBarList;
    /** @type {?} */
    ToolbarComponent.prototype.allowSearch;
    /** @type {?} */
    ToolbarComponent.prototype.onclick;
    /** @type {?} */
    ToolbarComponent.prototype.searchClick;
    /** @type {?} */
    ToolbarComponent.prototype.buttonMapping;
    /** @type {?} */
    ToolbarComponent.prototype.resources;
    /** @type {?} */
    ToolbarComponent.prototype.onClick;
    /** @type {?} */
    ToolbarComponent.prototype.configService;
}

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/toolbar/toolbar.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class ToolbarModule {
    /**
     * @return {?}
     */
    static forRoot() {
        return {
            ngModule: ToolbarModule
        };
    }
}
ToolbarModule.decorators = [
    { type: NgModule, args: [{
                declarations: [ToolbarComponent],
                imports: [
                    CommonModule,
                    ButtonModule,
                    MatTooltipModule
                ],
                exports: [ToolbarComponent]
            },] }
];

/**
 * @fileoverview added by tsickle
 * Generated from: lib/directives/pipes/search/search.pipe.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class SearchPipe {
    /**
     * @param {?} items
     * @param {?} searchelement
     * @param {?} term
     * @param {?=} searchelementstring
     * @return {?}
     */
    transform(items, searchelement, term, searchelementstring) {
        /** @type {?} */
        let valueArray;
        if (List.isList(items)) {
            valueArray = items.toJS();
        }
        else {
            valueArray = items;
        }
        if (searchelementstring != undefined && searchelementstring != '' && valueArray && valueArray.length > 0) {
            return valueArray.filter((/**
             * @param {?} item
             * @return {?}
             */
            item => (item[searchelement].toLowerCase().indexOf(term.toLowerCase()) !== -1) || (item[searchelementstring].toLowerCase().indexOf(term.toLowerCase()) !== -1)));
        }
        else {
            if (valueArray && valueArray.length > 0)
                return valueArray.filter((/**
                 * @param {?} item
                 * @return {?}
                 */
                item => (item[searchelement].toLowerCase().indexOf(term.toLowerCase()) !== -1)));
        }
    }
}
SearchPipe.decorators = [
    { type: Pipe, args: [{
                name: 'searchBy'
            },] }
];

/**
 * @fileoverview added by tsickle
 * Generated from: lib/directives/pipes/search/search.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class SearchModule {
    /**
     * @return {?}
     */
    static forRoot() {
        return {
            ngModule: SearchModule
        };
    }
}
SearchModule.decorators = [
    { type: NgModule, args: [{
                imports: [
                    CommonModule
                ],
                declarations: [SearchPipe],
                exports: [SearchPipe]
            },] }
];

/**
 * @fileoverview added by tsickle
 * Generated from: lib/directives/pipes/sort/sort.pipe.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class SortByPipe {
    /**
     * @param {?} value
     * @param {?=} order
     * @param {?=} column
     * @return {?}
     */
    transform(value, order = '', column = '') {
        if (value === undefined || !value || order === '' || order === 'none' || !order) {
            return value;
        } // no array
        // no array
        /** @type {?} */
        let valueArray;
        if (List.isList(value)) {
            valueArray = value.toArray();
        }
        else {
            valueArray = value;
        }
        if (valueArray.length <= 1) {
            return value;
        }
        if (!column || column === '') {
            if (order === 'asc') {
                return value.sort();
            }
            else {
                return value.sort().reverse();
            }
        }
        return orderBy(valueArray, [column], [order]);
    }
}
SortByPipe.decorators = [
    { type: Pipe, args: [{ name: 'sortBy' },] }
];

/**
 * @fileoverview added by tsickle
 * Generated from: lib/directives/pipes/sort/sort.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class SortModule {
    /**
     * @return {?}
     */
    static forRoot() {
        return {
            ngModule: SortModule
        };
    }
}
SortModule.decorators = [
    { type: NgModule, args: [{
                imports: [
                    CommonModule
                ],
                declarations: [SortByPipe],
                exports: [SortByPipe]
            },] }
];

/**
 * @fileoverview added by tsickle
 * Generated from: lib/directives/pipes/resource/resource.pipe.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class ResourcePipe {
    /**
     * @param {?} value
     * @param {...?} key
     * @return {?}
     */
    transform(value, ...key) {
        if (value !== undefined && value !== null) {
            if (key.length === 1) {
                if (value[key[0]]) {
                    return value[key[0]].description;
                }
            }
            else {
                /** @type {?} */
                let result = '';
                key.forEach((/**
                 * @param {?} element
                 * @return {?}
                 */
                element => {
                    result += value[element].description + ' ';
                }));
                return result;
            }
        }
    }
}
ResourcePipe.decorators = [
    { type: Pipe, args: [{
                name: 'resource'
            },] }
];

/**
 * @fileoverview added by tsickle
 * Generated from: lib/directives/pipes/resource/resource.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class ResourceModule {
    /**
     * @return {?}
     */
    static forRoot() {
        return {
            ngModule: ResourceModule
        };
    }
}
ResourceModule.decorators = [
    { type: NgModule, args: [{
                imports: [
                    CommonModule
                ],
                declarations: [ResourcePipe],
                exports: [ResourcePipe]
            },] }
];

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/confirmation-dialog/confirmation-dialog.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class ConfirmationDialogModule {
    /**
     * @return {?}
     */
    static forRoot() {
        return {
            ngModule: ConfirmationDialogModule,
            providers: [ConfirmationDialogService]
        };
    }
}
ConfirmationDialogModule.decorators = [
    { type: NgModule, args: [{
                declarations: [ConfirmationDialogComponent],
                imports: [
                    CommonModule,
                    MatDialogModule,
                    MatTooltipModule,
                    MatButtonModule
                ],
                exports: [ConfirmationDialogComponent],
                entryComponents: [ConfirmationDialogComponent]
            },] }
];

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/text-editor/text-editor.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class TextEditorComponent {
    constructor() {
        this.id = '';
        this.result = '';
        this.disabled = false;
        this.resultChange = new EventEmitter();
        this.onChange = new EventEmitter();
        this.froalaOptions = {
            charCounterCount: true,
            autofocus: true,
            tabSpaces: false,
            attribution: false,
            height: '265',
            key: 'mPD4tE1C1E1G2I2B1sGXd1WWTDSGXYOUKh1KINLb1OG1g1H-8D1B3D3C1E6D1G2B4D4A3==',
            htmlAllowedTags: ['font', 'a', 'abbr', "address",
                "area", "article", "aside", "audio", "b", "base",
                "bdi", "bdo", "blockquote", "br", "button", "canvas",
                "caption", "cite", "code", "col", "colgroup", "datalist", "dd", "del", "details", "dfn", "dialog", "div", "dl", "dt", "em", "embed", "fieldset", "figcaption", "figure", "footer", "form", "h1", "h2", "h3", "h4", "h5", "h6", "header", "hgroup", "hr", "i", "iframe", "img", "input", "ins", "kbd", "keygen", "label", "legend", "li", "link", "main", "map", "mark", "menu", "menuitem", "meter", "nav", "noscript", "object", "ol", "optgroup", "option", "output", "p", "param", "pre", "progress", "queue", "rp", "rt", "ruby", "s", "samp", "script", "style", "section", "select", "small", "source", "span", "strike", "strong", "sub", "summary", "sup", "table", "tbody", "td", "textarea", "tfoot", "th", "thead", "time", "tr", "track", "u", "ul", "var", "video", "wbr"],
            htmlAllowedAttrs: ["face", "style", "class", "data", "dir", "accept", "accept-charset", "accesskey", "action", "align", "allowfullscreen", "allowtransparency", "alt", "async", "autocomplete", "autofocus", "autoplay", "autosave", "background", "bgcolor", "border", "charset", "cellpadding", "cellspacing", "checked", "cite", "color", "cols", "colspan", "content", "contenteditable", "contextmenu", "controls", "coords", "datetime", "default", "defer", "dirname", "disabled", "download", "draggable", "dropzone", "enctype", "for", "form", "formaction", "frameborder", "headers", "height", "hidden", "high", "href", "hreflang", "http-equiv", "icon", "id", "ismap", "itemprop", "keytype", "kind", "label", "lang", "language", "list", "loop", "low", "max", "maxlength", "media", "method", "min", "mozallowfullscreen", "multiple", "muted", "name", "novalidate", "open", "optimum", "pattern", "ping", "placeholder", "playsinline", "poster", "preload", "pubdate", "radiogroup", "readonly", "rel", "required", "reversed", "rows", "rowspan", "sandbox", "scope", "scoped", "scrolling", "seamless", "selected", "shape", "size", "sizes", "span", "src", "srcdoc", "srclang", "srcset", "start", "step", "summary", "spellcheck", "tabindex", "target", "title", "type", "translate", "usemap", "value", "valign", "webkitallowfullscreen", "width", "wrap"],
            pasteDeniedAttrs: ["id"],
            events: {
                contentChanged: (/**
                 * @param {?} e
                 * @param {?} editor
                 * @return {?}
                 */
                (e, editor) => {
                    setTimeout((/**
                     * @return {?}
                     */
                    () => {
                        this.onChanges(this.result);
                    }));
                }),
                'froalaEditor.html.set': (/**
                 * @return {?}
                 */
                function () { }),
                'froalaEditor.paste.after': (/**
                 * @return {?}
                 */
                function () { }),
                'froalaEditor.paste.beforeCleanup': (/**
                 * @param {?} e
                 * @param {?} editor
                 * @param {?} clipboard_html
                 * @return {?}
                 */
                function (e, editor, clipboard_html) {
                })
            },
        };
        this.onTouched = (/**
         * @return {?}
         */
        () => { });
        this.onChangeRegister = (/**
         * @param {?} val
         * @return {?}
         */
        (val) => { });
        this.onChanges = (/**
         * @param {?} value
         * @return {?}
         */
        (value) => {
            this.resultChange.emit(value);
            this.onChangeRegister(value);
            this.onChange.emit(value);
        });
    }
    /**
     * @return {?}
     */
    ngOnInit() {
    }
    /**
     * @param {?} val
     * @return {?}
     */
    writeValue(val) {
        this.result = val;
    }
    /**
     * @param {?} fn
     * @return {?}
     */
    registerOnChange(fn) {
        this.onChangeRegister = fn;
    }
    /**
     * @param {?} fn
     * @return {?}
     */
    registerOnTouched(fn) {
        this.onTouched = fn;
    }
    /**
     * @param {?} boolv
     * @return {?}
     */
    setDisabledState(boolv) {
        this.disabled = boolv;
    }
}
TextEditorComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-claims-text-editor',
                template: "    <div [attr.disabled]=\"disabled ? 'disabled' : null\" id=\"editor\" tabindex=\"0\" [froalaEditor]=\"froalaOptions\"\r\n      [(froalaModel)]=\"result\"></div>\r\n",
                providers: [CssUtils, {
                        provide: NG_VALUE_ACCESSOR,
                        useExisting: forwardRef((/**
                         * @return {?}
                         */
                        () => TextEditorComponent)),
                        multi: true
                    }],
                styles: ["div[disabled]{pointer-events:none;opacity:.7}"]
            }] }
];
/** @nocollapse */
TextEditorComponent.ctorParameters = () => [];
TextEditorComponent.propDecorators = {
    id: [{ type: Input }],
    result: [{ type: Input }],
    disabled: [{ type: Input }],
    resultChange: [{ type: Output }],
    onChange: [{ type: Output }]
};
if (false) {
    /** @type {?} */
    TextEditorComponent.prototype.id;
    /** @type {?} */
    TextEditorComponent.prototype.result;
    /** @type {?} */
    TextEditorComponent.prototype.disabled;
    /** @type {?} */
    TextEditorComponent.prototype.resultChange;
    /** @type {?} */
    TextEditorComponent.prototype.onChange;
    /** @type {?} */
    TextEditorComponent.prototype.froalaOptions;
    /** @type {?} */
    TextEditorComponent.prototype.onTouched;
    /** @type {?} */
    TextEditorComponent.prototype.onChangeRegister;
    /** @type {?} */
    TextEditorComponent.prototype.onChanges;
}

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/text-editor/text-editor.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class TextEditorModule {
    /**
     * @return {?}
     */
    static forRoot() {
        return {
            ngModule: TextEditorModule
        };
    }
}
TextEditorModule.decorators = [
    { type: NgModule, args: [{
                declarations: [TextEditorComponent],
                imports: [
                    CommonModule,
                    FroalaEditorModule.forRoot()
                ],
                exports: [TextEditorComponent]
            },] }
];

/**
 * @fileoverview added by tsickle
 * Generated from: lib/services/scroll.service.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class ScrollService {
    /**
     * @param {?} router
     */
    constructor(router) {
        this.router = router;
    }
    /**
     * @param {?} path
     * @return {?}
     */
    scrollTo(path) {
        const { url, elementId } = this.__getUrlAndElementId(path);
        console.log("url : ", url);
        console.log("element id : ", elementId);
        if (url) {
            this.router.navigate([url]);
            if (elementId) {
                this.scrollToElementById(elementId);
            }
        }
    }
    /**
     * @private
     * @param {?} path
     * @return {?}
     */
    __getUrlAndElementId(path) {
        /** @type {?} */
        const splits = path.split('#');
        return {
            url: splits[0],
            elementId: splits[1]
        };
    }
    /**
     * @param {?} id
     * @return {?}
     */
    scrollToElementById(id) {
        /** @type {?} */
        const element = this.__getElementById(id);
        if (element) {
            this.scrollToElement(element);
        }
    }
    /**
     * @private
     * @param {?} id
     * @return {?}
     */
    __getElementById(id) {
        console.log("element id : ", id);
        /** @type {?} */
        const element = (/** @type {?} */ (document.querySelector(`#${id}`)));
        return element;
    }
    /**
     * @param {?} element
     * @return {?}
     */
    scrollToElement(element) {
        element.scrollIntoView({ behavior: "smooth" });
    }
}
ScrollService.decorators = [
    { type: Injectable, args: [{
                providedIn: "root"
            },] }
];
/** @nocollapse */
ScrollService.ctorParameters = () => [
    { type: Router }
];
/** @nocollapse */ ScrollService.ngInjectableDef = ɵɵdefineInjectable({ factory: function ScrollService_Factory() { return new ScrollService(ɵɵinject(Router)); }, token: ScrollService, providedIn: "root" });
if (false) {
    /**
     * @type {?}
     * @private
     */
    ScrollService.prototype.router;
}

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/list/list.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class ListComponent {
    /**
     * @param {?} scrollService
     */
    constructor(scrollService) {
        this.scrollService = scrollService;
        this.sortOrder = 'asc';
        this.sortField = 'title';
        this.hrefContent = '';
        this.modeState = {};
        this.currentselectionChange = new EventEmitter();
        this.selectEvent = new EventEmitter();
        this.selected = (/**
         * @param {?} item
         * @return {?}
         */
        (item) => {
            this.currentselection = item;
            this.currentselectionChange.emit(item);
            this.selectEvent.emit(item);
            if (item.name) {
                this.scrollToId(item.name);
            }
        });
    }
    /**
     * @return {?}
     */
    ngOnInit() {
    }
    /**
     * @param {?} changes
     * @return {?}
     */
    ngOnChanges(changes) {
    }
    /**
     * @param {?} id
     * @return {?}
     */
    scrollToId(id) {
        this.scrollService.scrollToElementById('scroll_' + id);
    }
    /**
     * @param {?} element
     * @return {?}
     */
    scrollToElement(element) {
        this.scrollService.scrollToElement(element);
    }
}
ListComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-claims-list',
                template: "<div class=\"card-body list-card h-100 p-1\">\r\n  <ul class=\"list-unstyled mb-0\" role=\"tablist\">\r\n    <ng-container *ngFor=\"let item of list  | sortBy: sortOrder: sortField\">\r\n      <li id=\"{{item?.name || item?.id}}\" role=\"tab\" [attr.aria-label]=\"item?.title || item?.label\" class=\"leftMenuItem\"\r\n      [class.highlightsection]=\"currentselection?.name === item?.name\"\r\n      (click)=\"selected(item)\">\r\n      <mat-icon *ngIf=\"item?.iconname !== '' || item?.iconName !== ''\" class=\"material-icons left-material-icons-fdm\">{{item?.iconname || item?.iconName}}</mat-icon>\r\n      <a  href=\"javascript:void(0);\" target=\"_self\" class=\"btn-link-list\"\r\n        [class.highlightext]=\"currentselection?.name === item?.name\">{{item?.title || item?.label}}</a>\r\n    </li>\r\n    </ng-container>\r\n  </ul>\r\n</div>\r\n",
                styles: [".leftMenuItem{cursor:pointer;padding:5px 0 5px 5px;position:relative;border:1px solid #f3f3f3;margin-bottom:0}.highlightsection{font-size:13px;border-left:3px solid #499fea;padding:4px 6px;margin-bottom:10px}.highlightext{color:#499fea!important}.list-card{padding:.2em;height:84vh}"]
            }] }
];
/** @nocollapse */
ListComponent.ctorParameters = () => [
    { type: ScrollService }
];
ListComponent.propDecorators = {
    list: [{ type: Input }],
    sortOrder: [{ type: Input, args: ['sortorder',] }],
    sortField: [{ type: Input, args: ['sortfield',] }],
    hrefContent: [{ type: Input, args: ['hrefcontent',] }],
    modeState: [{ type: Input }],
    currentselectionChange: [{ type: Output }],
    selectEvent: [{ type: Output }],
    currentselection: [{ type: Input }]
};
if (false) {
    /** @type {?} */
    ListComponent.prototype.list;
    /** @type {?} */
    ListComponent.prototype.sortOrder;
    /** @type {?} */
    ListComponent.prototype.sortField;
    /** @type {?} */
    ListComponent.prototype.hrefContent;
    /** @type {?} */
    ListComponent.prototype.modeState;
    /** @type {?} */
    ListComponent.prototype.currentselectionChange;
    /** @type {?} */
    ListComponent.prototype.selectEvent;
    /** @type {?} */
    ListComponent.prototype.currentselection;
    /** @type {?} */
    ListComponent.prototype.selected;
    /**
     * @type {?}
     * @private
     */
    ListComponent.prototype.scrollService;
}

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/list/list.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class ListModule {
    /**
     * @return {?}
     */
    static forRoot() {
        return {
            ngModule: ListModule
        };
    }
}
ListModule.decorators = [
    { type: NgModule, args: [{
                declarations: [ListComponent],
                imports: [
                    CommonModule,
                    RouterModule,
                    MatIconModule,
                    SortModule
                ],
                providers: [ScrollService],
                exports: [ListComponent]
            },] }
];

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/code-editor/code-editor.service.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class CodeEditorService {
    /**
     * @param {?} callService
     */
    constructor(callService) {
        this.callService = callService;
    }
    /**
     * @param {?} url
     * @return {?}
     */
    getData(url) {
        return this.callService.get(url);
    }
}
CodeEditorService.decorators = [
    { type: Injectable, args: [{
                providedIn: 'root'
            },] }
];
/** @nocollapse */
CodeEditorService.ctorParameters = () => [
    { type: HttpcallService }
];
/** @nocollapse */ CodeEditorService.ngInjectableDef = ɵɵdefineInjectable({ factory: function CodeEditorService_Factory() { return new CodeEditorService(ɵɵinject(HttpcallService)); }, token: CodeEditorService, providedIn: "root" });
if (false) {
    /**
     * @type {?}
     * @private
     */
    CodeEditorService.prototype.callService;
}

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/code-editor/code-editor.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
/**
 * @record
 */
function CodeMirrorOption() { }
if (false) {
    /** @type {?} */
    CodeMirrorOption.prototype.lineNumbers;
    /** @type {?} */
    CodeMirrorOption.prototype.lineWrapping;
    /** @type {?} */
    CodeMirrorOption.prototype.theme;
    /** @type {?} */
    CodeMirrorOption.prototype.mode;
    /** @type {?} */
    CodeMirrorOption.prototype.extraKeys;
    /** @type {?} */
    CodeMirrorOption.prototype.autoCloseBrackets;
    /** @type {?} */
    CodeMirrorOption.prototype.matchBrackets;
    /** @type {?} */
    CodeMirrorOption.prototype.lint;
    /** @type {?} */
    CodeMirrorOption.prototype.dragDrop;
}
class CodeEditorComponent {
    /**
     * @param {?} codeEditorService
     * @param {?} httpClient
     */
    constructor(codeEditorService, httpClient) {
        this.codeEditorService = codeEditorService;
        this.httpClient = httpClient;
        this.content = '';
        this.disabled = false;
        this.isReadonly = false;
        this.contentChange = new EventEmitter();
        this.onTouched = (/**
         * @return {?}
         */
        () => { });
        this.onChangeRegister = (/**
         * @param {?} val
         * @return {?}
         */
        (val) => { });
        this.formatCode = (/**
         * @return {?}
         */
        () => {
            /** @type {?} */
            var totalLines = this.editor.lineCount();
            this.editor.autoFormatRange({ line: 0, ch: 0 }, { line: totalLines });
        });
        this.snippet = (/**
         * @param {?} option
         * @return {?}
         */
        function (option) {
            showHint(option, (/**
             * @return {?}
             */
            function () {
                /** @type {?} */
                const cursor = this.editor.getCursor();
                /** @type {?} */
                const token = this.editor.getTokenAt(cursor);
                /** @type {?} */
                const start = token.start;
                /** @type {?} */
                const end = cursor.ch;
                /** @type {?} */
                const line = cursor.line;
                /** @type {?} */
                const currentWord = token.string;
            }), { completeSingle: false });
        });
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        this.options = {
            lineNumbers: true,
            lineWrapping: true,
            readOnly: this.isReadonly,
            theme: 'base16-light',
            mode: { name: 'text/x-vb' },
            hintOptions: { hint: this.synonyms.bind(this) },
            extraKeys: {
                getCall: this.codeEditorService,
                modelRequest: this.modelRequest,
                'Tab': (/**
                 * @param {?} option
                 * @return {?}
                 */
                function (option) {
                    option.display.input.blur();
                }),
                'Shift-Tab': (/**
                 * @param {?} option
                 * @return {?}
                 */
                function (option) {
                    option.display.input.blur();
                }),
                'Ctrl-Space': 'autocomplete',
                'Cmd-E': (/**
                 * @param {?} option
                 * @return {?}
                 */
                function (option) {
                    // option.display.input.blur();
                }),
                'Ctrl-E': (/**
                 * @param {?} option
                 * @return {?}
                 */
                function (option) {
                    // option.display.input.blur();
                })
            },
            autoCloseBrackets: true,
            matchBrackets: true,
            lint: true,
            dragDrop: true,
        };
    }
    /**
     * @return {?}
     */
    ngAfterViewInit() {
        setTimeout((/**
         * @return {?}
         */
        () => {
            defineExtension("autoFormatRange", (/**
             * @param {?} from
             * @param {?} to
             * @return {?}
             */
            function (from, to) {
                /** @type {?} */
                var cm = this;
                /** @type {?} */
                var outer = cm.getMode();
                /** @type {?} */
                var text = cm.getRange(from, to).split("\n");
                /** @type {?} */
                var state = copyState(outer, cm.getTokenAt(from).state);
                /** @type {?} */
                var tabSize = cm.getOption("tabSize");
                /** @type {?} */
                var out = "";
                /** @type {?} */
                var lines = 0;
                /** @type {?} */
                var atSol = from.ch == 0;
                /**
                 * @return {?}
                 */
                function newline() {
                    out += "\n";
                    atSol = true;
                    ++lines;
                }
                for (var i = 0; i < text.length; ++i) {
                    /** @type {?} */
                    var stream = new StringStream(text[i], tabSize);
                    while (!stream.eol()) {
                        /** @type {?} */
                        var inner = innerMode(outer, state);
                        /** @type {?} */
                        var style = outer.token(stream, state);
                        /** @type {?} */
                        var cur = stream.current();
                        stream.start = stream.pos;
                        if (!atSol || /\S/.test(cur)) {
                            out += cur;
                            atSol = false;
                        }
                        if (!atSol && inner.mode.newlineAfterToken &&
                            inner.mode.newlineAfterToken(style, cur, stream.string.slice(stream.pos) || text[i + 1] || "", inner.state))
                            newline();
                    }
                    if (!stream.pos && outer.blankLine)
                        outer.blankLine(state);
                    if (!atSol)
                        newline();
                }
                cm.operation((/**
                 * @return {?}
                 */
                function () {
                    cm.replaceRange(out, from, to);
                    for (var cur = from.line + 1, end = from.line + lines; cur <= end; ++cur)
                        cm.indentLine(cur, "smart");
                }));
            }));
            // Applies automatic mode-aware indentation to the specified range
            defineExtension("autoIndentRange", (/**
             * @param {?} from
             * @param {?} to
             * @return {?}
             */
            function (from, to) {
                /** @type {?} */
                var cmInstance = this;
                this.operation((/**
                 * @return {?}
                 */
                function () {
                    for (var i = from.line; i <= to.line; i++) {
                        cmInstance.indentLine(i, "smart");
                    }
                }));
            }));
            this.editor = this.codeEditor.codeMirror;
            /** @type {?} */
            const doc = this.editor.getDoc();
            this.editor.on('change', (/**
             * @param {?} editor
             * @param {?} event
             * @return {?}
             */
            (editor, event) => {
                this.content = editor.getDoc().getValue();
                this.contentChange.emit(this.content);
                this.onChangeRegister(this.content);
            }));
            this.editor.on('dragstart', (/**
             * @param {?} editor
             * @param {?} event
             * @return {?}
             */
            (editor, event) => {
                editor.getDoc().getValue();
            }));
            this.editor.on('dragover', (/**
             * @param {?} editor
             * @param {?} event
             * @return {?}
             */
            (editor, event) => {
            }));
            this.editor.on('dragenter', (/**
             * @param {?} editor
             * @param {?} event
             * @return {?}
             */
            (editor, event) => {
            }));
            this.editor.on('dragleave', (/**
             * @param {?} editor
             * @param {?} event
             * @return {?}
             */
            (editor, event) => {
                editor.getDoc().getValue();
            }));
            this.editor.on('drop', (/**
             * @param {?} editor
             * @param {?} event
             * @return {?}
             */
            (editor, event) => {
                editor.getDoc().getValue();
            }));
        }));
    }
    /**
     * @param {?} event
     * @return {?}
     */
    setEditorContent(event) {
        this.contentChange.emit(event);
    }
    /**
     * @param {?} val
     * @return {?}
     */
    writeValue(val) {
        this.content = val;
    }
    /**
     * @param {?} fn
     * @return {?}
     */
    registerOnChange(fn) {
        this.onChangeRegister = fn;
    }
    /**
     * @param {?} fn
     * @return {?}
     */
    registerOnTouched(fn) {
        this.onTouched = fn;
    }
    /**
     * @param {?} boolv
     * @return {?}
     */
    setDisabledState(boolv) {
        this.disabled = boolv;
    }
    /**
     * @param {?} cm
     * @param {?} option
     * @return {?}
     */
    synonyms(cm, option) {
        // var vm = this;
        return new Promise((/**
         * @param {?} accept
         * @return {?}
         */
        function (accept) {
            /** @type {?} */
            const cursor = cm.getCursor();
            /** @type {?} */
            const token = cm.getTokenAt(cursor);
            /** @type {?} */
            const start = token.start;
            /** @type {?} */
            const end = cursor.ch;
            /** @type {?} */
            const line = cursor.line;
            /** @type {?} */
            let word = token.string;
            word = word.replace('.', '');
            word = word.toLowerCase().replace('obj', '');
            if (word.length == 0) {
                return;
            }
            /** @type {?} */
            let url = cm.options.extraKeys.modelRequest.url.replace('{word}', word);
            cm.options.extraKeys.getCall.getData(url).toPromise().then((/**
             * @param {?} res
             * @return {?}
             */
            (res) => {
                /** @type {?} */
                let autoList = [];
                if (res && res.length > 0) {
                    autoList = res;
                }
                /** @type {?} */
                const iStart = start + end;
                /** @type {?} */
                const iEnd = iStart + 1;
                return accept({
                    list: autoList,
                    from: Pos(line, iStart),
                    to: Pos(line, iEnd)
                });
                return accept(null);
            }));
        }));
    }
}
CodeEditorComponent.decorators = [
    { type: Component, args: [{
                selector: 'app-code-editor',
                template: "<ngx-codemirror #codeeditor [(ngModel)]=\"content\" [options]=\"options\" (ngModelChange)=\"setEditorContent($event)\">\r\n</ngx-codemirror>\r\n",
                providers: [{
                        provide: NG_VALUE_ACCESSOR,
                        useExisting: forwardRef((/**
                         * @return {?}
                         */
                        () => CodeEditorComponent)),
                        multi: true
                    }],
                styles: [""]
            }] }
];
/** @nocollapse */
CodeEditorComponent.ctorParameters = () => [
    { type: CodeEditorService },
    { type: HttpClient }
];
CodeEditorComponent.propDecorators = {
    codeEditor: [{ type: ViewChild, args: ['codeeditor', { static: false },] }],
    options: [{ type: Input }],
    content: [{ type: Input }],
    disabled: [{ type: Input }],
    modelRequest: [{ type: Input }],
    isReadonly: [{ type: Input }],
    contentChange: [{ type: Output }]
};
if (false) {
    /**
     * @type {?}
     * @private
     */
    CodeEditorComponent.prototype.codeEditor;
    /** @type {?} */
    CodeEditorComponent.prototype.editor;
    /** @type {?} */
    CodeEditorComponent.prototype.options;
    /** @type {?} */
    CodeEditorComponent.prototype.content;
    /** @type {?} */
    CodeEditorComponent.prototype.disabled;
    /** @type {?} */
    CodeEditorComponent.prototype.modelRequest;
    /** @type {?} */
    CodeEditorComponent.prototype.isReadonly;
    /** @type {?} */
    CodeEditorComponent.prototype.contentChange;
    /** @type {?} */
    CodeEditorComponent.prototype.onTouched;
    /** @type {?} */
    CodeEditorComponent.prototype.onChangeRegister;
    /** @type {?} */
    CodeEditorComponent.prototype.formatCode;
    /** @type {?} */
    CodeEditorComponent.prototype.snippet;
    /**
     * @type {?}
     * @private
     */
    CodeEditorComponent.prototype.codeEditorService;
    /**
     * @type {?}
     * @private
     */
    CodeEditorComponent.prototype.httpClient;
}

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/code-editor/code-editor.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class CodeEditorModule {
    /**
     * @return {?}
     */
    static forRoot() {
        return {
            ngModule: CodeEditorModule
        };
    }
}
CodeEditorModule.decorators = [
    { type: NgModule, args: [{
                imports: [
                    CommonModule,
                    FormsModule,
                    CodemirrorModule
                ],
                declarations: [CodeEditorComponent],
                exports: [CodeEditorComponent],
                providers: [CodeEditorService]
            },] }
];

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/modal-form/modal-form.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class ModalFormComponent {
    constructor() { }
    /**
     * @return {?}
     */
    ngOnInit() {
    }
}
ModalFormComponent.decorators = [
    { type: Component, args: [{
                selector: 'modal-form',
                template: `
   <form id="frmData" name="frmData" aria-describedby="header1"
  [formGroup]="claimsForm" style="height: 100%;"
    [attr.claimsFormDirty]="claimsForm.dirty">
    <ng-content></ng-content>
</form>
  `
            }] }
];
/** @nocollapse */
ModalFormComponent.ctorParameters = () => [];
ModalFormComponent.propDecorators = {
    claimsForm: [{ type: Input, args: ['formName',] }],
    formGroup: [{ type: ContentChild, args: [ControlContainer, { static: true },] }]
};
if (false) {
    /** @type {?} */
    ModalFormComponent.prototype.claimsForm;
    /** @type {?} */
    ModalFormComponent.prototype.formGroup;
}

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/modal-form/modal-form.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class ModalFormModule {
    /**
     * @return {?}
     */
    static forRoot() {
        return {
            ngModule: ModalFormModule
        };
    }
}
ModalFormModule.decorators = [
    { type: NgModule, args: [{
                imports: [
                    CommonModule,
                    ReactiveFormsModule
                ],
                declarations: [ModalFormComponent],
                exports: [ModalFormComponent]
            },] }
];

/**
 * @fileoverview added by tsickle
 * Generated from: lib/directives/pipes/safe/safe.pipe.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class SafePipe {
    /**
     * @param {?} sanitizer
     */
    constructor(sanitizer) {
        this.sanitizer = sanitizer;
    }
    /**
     * @param {?} value
     * @param {?} type
     * @return {?}
     */
    transform(value, type) {
        switch (type) {
            case 'html': return this.sanitizer.bypassSecurityTrustHtml(value);
            case 'style': return this.sanitizer.bypassSecurityTrustStyle(value);
            case 'script': return this.sanitizer.bypassSecurityTrustScript(value);
            case 'url': return this.sanitizer.bypassSecurityTrustUrl(value);
            case 'resourceUrl': return this.sanitizer.bypassSecurityTrustResourceUrl(value);
            default: throw new Error(`Invalid safe type specified: ${type}`);
        }
    }
}
SafePipe.decorators = [
    { type: Pipe, args: [{
                name: 'safe'
            },] }
];
/** @nocollapse */
SafePipe.ctorParameters = () => [
    { type: DomSanitizer }
];
if (false) {
    /**
     * @type {?}
     * @protected
     */
    SafePipe.prototype.sanitizer;
}

/**
 * @fileoverview added by tsickle
 * Generated from: lib/directives/pipes/safe/safe.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class SafeModule {
    /**
     * @return {?}
     */
    static forRoot() {
        return {
            ngModule: SafeModule
        };
    }
}
SafeModule.decorators = [
    { type: NgModule, args: [{
                imports: [
                    CommonModule
                ],
                declarations: [SafePipe],
                exports: [SafePipe]
            },] }
];

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/list-search/list-search.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class ListSearchComponent {
    constructor() {
        this.value = '';
        this.valueChange = new EventEmitter();
        this.onSearchChange = new EventEmitter();
        this.onChange = (/**
         * @param {?} event
         * @return {?}
         */
        (event) => {
            this.onSearchChange.emit(this.value);
            this.valueChange.emit(this.value);
        });
    }
    /**
     * @return {?}
     */
    ngOnInit() {
    }
}
ListSearchComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-claims-list-search',
                template: "<div class=\"home-content\">\r\n  <dxc-claims-textinput class=\"dropDownMenuInput\" [(value)]=\"value\" (onChange)=\"onChange($event)\"></dxc-claims-textinput>\r\n</div>\r\n",
                styles: ["dxc-claims-textinput::ng-deep .mat-form-field-underline{width:0%!important}dxc-claims-textinput::ng-deep .mat-input-element{height:16px!important}.home-content .dropDownMenuListItemFocus{background:#f6f6f6;padding:7.5px 15px}.home-content .dropDownMenuListItem{padding:7.5px 15px}.home-content .dropDownMenuListItemTitle{font-size:14px;color:#333}.home-content .dropDownMenuListItemContent{font-size:12px;color:#666}.home-content .dropDownMenuInput{width:100%;border-radius:5px;font-size:13px;padding:7px 10px;-webkit-transition:.25s;transition:.25s;outline:0;border:1px solid #ccc}.home-content .dropDownMenuInput::-webkit-input-placeholder{color:#ccc}.home-content .dropDownMenuInput:-ms-input-placeholder{color:#ccc}.home-content .dropDownMenuInput::-moz-placeholder{color:#ccc;opacity:1}.home-content .dropDownMenuInput:-moz-placeholder{color:#ccc;opacity:1}.home-content .dropDownMenuInput:focus{border:1px solid #38d;box-shadow:0 0 8px rgba(51,136,221,.5)}"]
            }] }
];
/** @nocollapse */
ListSearchComponent.ctorParameters = () => [];
ListSearchComponent.propDecorators = {
    value: [{ type: Input }],
    valueChange: [{ type: Output }],
    onSearchChange: [{ type: Output }]
};
if (false) {
    /** @type {?} */
    ListSearchComponent.prototype.value;
    /** @type {?} */
    ListSearchComponent.prototype.valueChange;
    /** @type {?} */
    ListSearchComponent.prototype.onSearchChange;
    /** @type {?} */
    ListSearchComponent.prototype.onChange;
}

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/list-search/list-search.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class ListSearchModule {
    /**
     * @return {?}
     */
    static forRoot() {
        return {
            ngModule: ListSearchModule
        };
    }
}
ListSearchModule.decorators = [
    { type: NgModule, args: [{
                imports: [
                    CommonModule,
                    TextinputModule
                ],
                declarations: [ListSearchComponent],
                exports: [ListSearchComponent]
            },] }
];

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/show-errors/show-errors.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class ShowErrorsComponent$1 {
    constructor() {
        this.errorMessages = (/**
         * @param {?} key
         * @param {?=} params
         * @return {?}
         */
        (key, params) => {
            /** @type {?} */
            let msg = '';
            switch (key) {
                case 'required':
                    msg = 'This field is required';
                    break;
                case 'minlength':
                    msg = 'The min number of characters is ' + params.requiredLength;
                    break;
                case 'maxlength':
                    msg = 'The max allowed number of characters is ' + params.requiredLength;
                    break;
                case 'pattern':
                    msg = 'The required pattern is: ' + params.requiredPattern;
                    break;
                case 'invalidNumber':
                    msg = 'Invalid Number';
                    break;
                case 'countryCity':
                    msg = params.message;
                    break;
                case 'uniqueName':
                    msg = params.message;
                    break;
                case 'telephoneNumbers':
                    msg = params.message;
                default:
                    break;
            }
            return msg;
        });
        this.listOfErrors = (/**
         * @return {?}
         */
        () => {
            return Object.keys(this.control.errors)
                .map((/**
             * @param {?} field
             * @return {?}
             */
            field => this.getMessage(field, this.control.errors[field])));
        });
    }
    /**
     * @return {?}
     */
    shouldShowErrors() {
        return this.control &&
            this.control.errors &&
            (this.control.dirty || this.control.touched);
    }
    /**
     * @private
     * @param {?} type
     * @param {?} params
     * @return {?}
     */
    getMessage(type, params) {
        return this.errorMessages(type, params);
    }
}
ShowErrorsComponent$1.decorators = [
    { type: Component, args: [{
                selector: 'show-errors',
                template: `
   <ul *ngIf="shouldShowErrors()">
     <li style="color: red" *ngFor="let error of listOfErrors()">{{error}}</li>
   </ul>
 `
            }] }
];
ShowErrorsComponent$1.propDecorators = {
    control: [{ type: Input }]
};
if (false) {
    /**
     * @type {?}
     * @private
     */
    ShowErrorsComponent$1.prototype.errorMessages;
    /**
     * @type {?}
     * @private
     */
    ShowErrorsComponent$1.prototype.control;
    /** @type {?} */
    ShowErrorsComponent$1.prototype.listOfErrors;
}

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/show-errors/show-errors.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class ShowErrorsModule {
    /**
     * @return {?}
     */
    static forRoot() {
        return {
            ngModule: ShowErrorsModule
        };
    }
}
ShowErrorsModule.decorators = [
    { type: NgModule, args: [{
                imports: [
                    CommonModule
                ],
                declarations: [ShowErrorsComponent$1],
                exports: [ShowErrorsComponent$1]
            },] }
];

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/activation-code/activationcode.service.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class ActivationcodeService {
    /**
     * @param {?} _reqResource
     */
    constructor(_reqResource) {
        this._reqResource = _reqResource;
    }
    /**
     * @param {?} activateCode
     * @return {?}
     */
    activateModuleLicence(activateCode) {
        /** @type {?} */
        const reqBody = activateCode;
        /** @type {?} */
        const request = {
            url: 'GeneralSystemParameter/authorization',
            methodtype: EMethod.POST,
            body: reqBody
        };
        return this._reqResource.utilityResource(request);
    }
}
ActivationcodeService.decorators = [
    { type: Injectable }
];
/** @nocollapse */
ActivationcodeService.ctorParameters = () => [
    { type: ResourceRequestService }
];
if (false) {
    /**
     * @type {?}
     * @private
     */
    ActivationcodeService.prototype._reqResource;
}

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/activation-code/activation-code.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
/**
 * @record
 */
function IActivateCode() { }
if (false) {
    /** @type {?} */
    IActivateCode.prototype.value;
    /** @type {?} */
    IActivateCode.prototype.activationCode;
    /** @type {?} */
    IActivateCode.prototype.moduleName;
}
class ActivationcodeComponent {
    /**
     * @param {?} helper
     * @param {?} fb
     */
    constructor(helper, fb) {
        this.helper = helper;
        this.fb = fb;
        this.noteText = '';
        this.isInvlaidCode = false;
        this.suffixIcon = '../assets/images/visibility-black-18dp.svg';
        this.activationCode = { value: true, activationCode: '', moduleName: '' };
        this.loadSpinner = false;
        this.closeActivationDialog = (/**
         * @return {?}
         */
        () => {
            this.suffixIcon = '../assets/images/visibility-black-18dp.svg';
            this.activationCode.activationCode = '';
            this.activationCode.value = false;
            this.onClose.emit(this.activationCode);
        });
        this.activationCodeBlurEvent = (/**
         * @param {?} value
         * @return {?}
         */
        (value) => {
            /** @type {?} */
            let el = this.field.nativeElement.querySelector('.suffixElement');
            if (this.licenceActivationForm.invalid || !this.licenceActivationForm.controls.activationCodeVal.valid) {
                return false;
            }
            if (this.licenceActivationForm.controls['activationCodeVal'].value !== undefined &&
                this.licenceActivationForm.controls['activationCodeVal'].value !== '') {
                this.loadSpinner = true;
                this.activationCode.activationCode = this.licenceActivationForm.controls['activationCodeVal'].value;
                this.helper.activateModuleLicence(this.activationCode).subscribe((/**
                 * @param {?} response
                 * @return {?}
                 */
                (response) => {
                    this.loadSpinner = false;
                    response.activationCode = this.activationCode.activationCode;
                    if (response !== undefined && response.isValidCode) {
                        this.onClose.emit(response);
                        this.isInvlaidCode = false;
                    }
                    else {
                        this.isInvlaidCode = true;
                    }
                }));
            }
            else {
                this.closeActivationDialog();
            }
        });
        this.onClose = new EventEmitter();
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        this.licenceActivationForm = this.fb.group({
            activationCodeVal: ['', Validators.required]
        });
        this.activationCode.moduleName = this.name;
        this.activationCode.value = this.value;
    }
    /**
     * @return {?}
     */
    get activationCodeCtrl() {
        return this.licenceActivationForm.get('activationCodeVal');
    }
}
ActivationcodeComponent.decorators = [
    { type: Component, args: [{
                selector: 'app-activationcode',
                template: "<dxc-claims-dialog #activationdialog arialabelledby=\"lblActivationCode\" [isCloseVisible]=\"isCloseVisible\" (onCloseClick)=\"closeActivationDialog()\">\r\n  <div class=\"modal-content\" style=\"position: inherit;\">\r\n    <div class=\"modal-header\">\r\n      <dxc-claims-label id=\"lblActivationCode\" [text]=\"'Activation Code -'+ label\"></dxc-claims-label>\r\n    </div>\r\n    <form [formGroup]=\"licenceActivationForm\">\r\n      <div class=\"modal-body\">\r\n        <div class=\"row\">\r\n          <div class=\"col-md-12 text-right mr-3\">\r\n            <dxc-claims-button iconname=\"check_circle_outline\" [title]=\"'Validate'\"\r\n              (click)=\"activationCodeBlurEvent($event)\"></dxc-claims-button>\r\n          </div>\r\n        </div>\r\n        <div class=\"row\">\r\n          <div class=\"col-md-12\">\r\n            <dxc-claims-label [text]=\"label\" required=\"true\" id=\"lbl_activationCodeVal\"></dxc-claims-label>\r\n          </div>\r\n        </div>\r\n        <div class=\"row\">\r\n          <div class=\"col-md-11\">\r\n            <div>\r\n              <dxc-claims-textinput id=\"activationCodeVal\" arialabelledby=\"lbl_activationCodeVal\" type=\"password\" formControlName=\"activationCodeVal\"\r\n               class=\"displayrow\" size=\"fillParent\"\r\n                [className]=\"activationCodeCtrl.errors?.required ? 'displayrow classinavlid' : 'displayrow classvalid'\">\r\n              </dxc-claims-textinput>\r\n              <show-errors [attr.tabindex]=\"licenceActivationForm.get('activationCodeVal').value != '' ? -1 : 0\" [control]=\"licenceActivationForm.controls.activationCodeVal\"></show-errors>\r\n            </div>\r\n          </div>\r\n          <div class=\"col-md-1\" style=\"text-align: center;\r\n        top: 14px;\">\r\n            <span class=\"material-icons\" style=\"color: red\" *ngIf=\"isInvlaidCode\">\r\n              error_outline\r\n            </span>\r\n            <!-- <mat-spinner strokeWidth=\"2\" value=\"100\" ProgressSpinnerMode=\"indeterminate\" diameter=\"20\">\r\n            </mat-spinner> -->\r\n          </div>\r\n        </div>\r\n        <div class=\"row alert alert-info\" tabindex=\"0\" *ngIf=\"noteText !== ''\">\r\n          <p>{{noteText}}</p>\r\n        </div>\r\n      </div>\r\n    </form>\r\n  </div>\r\n</dxc-claims-dialog>\r\n",
                providers: [ActivationcodeService],
                styles: [".btnValidate{font-size:32px;cursor:pointer}"]
            }] }
];
/** @nocollapse */
ActivationcodeComponent.ctorParameters = () => [
    { type: ActivationcodeService },
    { type: FormBuilder }
];
ActivationcodeComponent.propDecorators = {
    label: [{ type: Input }],
    name: [{ type: Input }],
    isCloseVisible: [{ type: Input }],
    value: [{ type: Input }],
    noteText: [{ type: Input, args: ['notetext',] }],
    onClose: [{ type: Output }],
    field: [{ type: ViewChild, args: ['activationdialog', { read: ElementRef, static: false },] }]
};
if (false) {
    /** @type {?} */
    ActivationcodeComponent.prototype.label;
    /** @type {?} */
    ActivationcodeComponent.prototype.name;
    /** @type {?} */
    ActivationcodeComponent.prototype.isCloseVisible;
    /** @type {?} */
    ActivationcodeComponent.prototype.value;
    /** @type {?} */
    ActivationcodeComponent.prototype.noteText;
    /** @type {?} */
    ActivationcodeComponent.prototype.onClose;
    /** @type {?} */
    ActivationcodeComponent.prototype.licenceActivationForm;
    /** @type {?} */
    ActivationcodeComponent.prototype.isInvlaidCode;
    /** @type {?} */
    ActivationcodeComponent.prototype.suffixIcon;
    /** @type {?} */
    ActivationcodeComponent.prototype.activationCode;
    /** @type {?} */
    ActivationcodeComponent.prototype.loadSpinner;
    /** @type {?} */
    ActivationcodeComponent.prototype.field;
    /** @type {?} */
    ActivationcodeComponent.prototype.closeActivationDialog;
    /** @type {?} */
    ActivationcodeComponent.prototype.activationCodeBlurEvent;
    /**
     * @type {?}
     * @private
     */
    ActivationcodeComponent.prototype.helper;
    /**
     * @type {?}
     * @private
     */
    ActivationcodeComponent.prototype.fb;
}

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/activation-code/activation-code.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class ActivationCodeModule {
    /**
     * @return {?}
     */
    static forRoot() {
        return {
            ngModule: ActivationCodeModule
        };
    }
}
ActivationCodeModule.decorators = [
    { type: NgModule, args: [{
                imports: [
                    CommonModule,
                    ReactiveFormsModule,
                    TextinputModule,
                    LabelModule, ButtonModule,
                    DialogModule, ShowErrorsModule
                ],
                declarations: [ActivationcodeComponent],
                exports: [ActivationcodeComponent]
            },] }
];

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/tree/tree.interface.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
/**
 * @record
 */
function TreeNode() { }
if (false) {
    /** @type {?} */
    TreeNode.prototype.name;
    /** @type {?} */
    TreeNode.prototype.text;
    /** @type {?} */
    TreeNode.prototype.lastName;
    /** @type {?} */
    TreeNode.prototype.ischild;
    /** @type {?} */
    TreeNode.prototype.child_name;
    /** @type {?} */
    TreeNode.prototype.code;
    /** @type {?} */
    TreeNode.prototype.id;
    /** @type {?} */
    TreeNode.prototype.level;
    /** @type {?} */
    TreeNode.prototype.abbreviation;
    /** @type {?} */
    TreeNode.prototype.children;
    /** @type {?} */
    TreeNode.prototype.icon;
    /** @type {?} */
    TreeNode.prototype.state;
}
/**
 * @record
 */
function NodeState() { }
if (false) {
    /** @type {?} */
    NodeState.prototype.opened;
    /** @type {?} */
    NodeState.prototype.disabled;
}
/**
 * @record
 */
function CheckboxProp() { }
if (false) {
    /**
     * three_state: to avoid that fact that checking a node also check others.
     * @type {?}
     */
    CheckboxProp.prototype.three_state;
    /**
     * whole_node: to avoid checking the box just clicking the node.
     * @type {?}
     */
    CheckboxProp.prototype.whole_node;
    /**
     * tie_selection: for checking without selecting and selecting without checking.
     * @type {?}
     */
    CheckboxProp.prototype.tie_selection;
}
/** @enum {number} */
const Action$1 = {
    SELECTED: 0,
    CHILDEXPAND: 1,
};
Action$1[Action$1.SELECTED] = 'SELECTED';
Action$1[Action$1.CHILDEXPAND] = 'CHILDEXPAND';

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/activation-code/activation-code.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
/** @type {?} */
const ActivationCode = 'ActivationCode';

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/accordion/accordion.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class AccordionComponent {
    constructor() {
        this.isExpanded = false;
        this.disabled = false;
        this.onClick = new EventEmitter();
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        // this.cdr.detectChanges();
    }
    /**
     * @return {?}
     */
    ngOnChanges() {
        // this.cdr.detectChanges();
    }
    /**
     * @param {?} event
     * @return {?}
     */
    onAccordionClick(event) {
        this.onClick.emit(event);
    }
}
AccordionComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-claims-accordion',
                template: "<dxc-accordion [iconSrc]=\"iconSrc\" [iconPosition]=\"iconPosition\" [assistiveText]=\"assistiveText\" [theme]=\"theme\"\r\n    [margin]=\"margin\" [padding]=\"padding\" [disabled]=\"disabled\" [isExpanded]=\"isExpanded\" [label]=\"label\"\r\n    id=\"{{accordionId}}\" (onClick)=\"onAccordionClick(this)\">\r\n    <ng-content></ng-content>\r\n</dxc-accordion>",
                styles: [""]
            }] }
];
/** @nocollapse */
AccordionComponent.ctorParameters = () => [];
AccordionComponent.propDecorators = {
    accordionId: [{ type: Input, args: ['id',] }],
    isExpanded: [{ type: Input, args: ['isexpanded',] }],
    label: [{ type: Input }],
    disabled: [{ type: Input }],
    margin: [{ type: Input }],
    padding: [{ type: Input }],
    theme: [{ type: Input }],
    iconSrc: [{ type: Input, args: ['iconsrc',] }],
    iconPosition: [{ type: Input, args: ['iconpostion',] }],
    assistiveText: [{ type: Input, args: ['assistivetext',] }],
    onClick: [{ type: Output }]
};
if (false) {
    /** @type {?} */
    AccordionComponent.prototype.accordionId;
    /** @type {?} */
    AccordionComponent.prototype.isExpanded;
    /** @type {?} */
    AccordionComponent.prototype.label;
    /** @type {?} */
    AccordionComponent.prototype.disabled;
    /** @type {?} */
    AccordionComponent.prototype.margin;
    /** @type {?} */
    AccordionComponent.prototype.padding;
    /** @type {?} */
    AccordionComponent.prototype.theme;
    /** @type {?} */
    AccordionComponent.prototype.iconSrc;
    /** @type {?} */
    AccordionComponent.prototype.iconPosition;
    /** @type {?} */
    AccordionComponent.prototype.assistiveText;
    /** @type {?} */
    AccordionComponent.prototype.onClick;
}

/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/accordion/accordion.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class AccordionModule {
    /**
     * @return {?}
     */
    static forRoot() {
        return {
            ngModule: AccordionModule
        };
    }
}
AccordionModule.decorators = [
    { type: NgModule, args: [{
                declarations: [AccordionComponent],
                imports: [
                    CommonModule,
                    DxcAccordionModule
                ],
                exports: [AccordionComponent]
            },] }
];

/**
 * @fileoverview added by tsickle
 * Generated from: public-api.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */

/**
 * @fileoverview added by tsickle
 * Generated from: dxc-claims-lib.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */

export { AccordionModule, ActivationCode, ActivationCodeModule, AssureclaimsCommonModule, AssurespinnerModule, ButtonModule, CheckboxModule, CodeEditorModule, ConfigurationsetupService, ConfirmationDialogComponent, ConfirmationDialogModule, ConfirmationDialogService, CrudTableModule, DatepickerModule, DefaultColumnSize, DialogModule, DropdownModule, EAction, EFieldsType, ELookupType, EMethod, EPaging, EUserLookupOptions, Environment, EventType, GridHelper, GridMode, GridModule, HttpcallService, InterceptorService, LabelModule, ListComponent, ListModule, ListSearchModule, LoaderService, Lookup, LookupModule, MessageService, MessageToast, ModalFormModule, Mode, NumberModule, PaginatorModule, PasswordModule, RadioModule, RequiredFormat, ResizeService, ResourceModule, ResourcePipe, ResourceRequestService, RowSelectionType, SCREEN_SIZE, SafeModule, SafePipe, SearchModule, SearchPipe, ServiceRequest, ShowErrorsModule, SizeDetectorModule, SortByPipe, SortModule, SubHeadingModule, TextEditorModule, TextareaModule, TextinputModule, TimepickerModule, ToolbarModule, TreeModule, ViewMode, baseCodesPath, baseGridStatePath, baseGroupsPath, baseResourcePath, baseUsersPath, deductibleMappingDeleteURL, deductibleMappingURL, fieldCreateUrl, fieldListUrl, financialKeySetingURL, financialkeyControlDataURL, financialkeyURL, financialkeydeleteURL, financiallistURL, indexCreateUrl, indexListUrl, scheduledateURL, scheduledatedeleteURL, scriptEditorRoute, scriptEditorTemplateRoute, scriptModelsRoute, scriptServiceRoute, supplementalfieldsURL, tpacodemappingURL, tpacodemappingdeleteURL, GridComponent as ɵa, BaseComponent as ɵb, LabelComponent as ɵba, TimepickerComponent as ɵbb, AssureCrudTableComponent as ɵbc, CrudTableService as ɵbd, CrudGridHelper as ɵbe, Helper as ɵbf, ShowErrorsComponent as ɵbg, DatepickerComponent as ɵbh, AppDateFormat as ɵbi, TextareaComponent as ɵbj, SubHeadingComponent as ɵbk, AssurespinnerComponent as ɵbl, SizeDetectorComponent as ɵbm, ToolbarComponent as ɵbn, TextEditorComponent as ɵbo, ScrollService as ɵbp, CodeEditorComponent as ɵbq, CodeEditorService as ɵbr, ModalFormComponent as ɵbs, ListSearchComponent as ɵbt, ShowErrorsComponent$1 as ɵbu, ActivationcodeComponent as ɵbv, ActivationcodeService as ɵbw, AccordionComponent as ɵbx, GridService as ɵc, CellrenderComponent as ɵd, SearchComponent as ɵe, SimplecellclickComponent as ɵf, PaginatorComponent as ɵg, ButtonComponent as ɵh, CheckboxComponent as ɵi, TextinputComponent as ɵj, PasswordComponent as ɵk, CssUtils as ɵl, NumberComponent as ɵm, RadioComponent as ɵn, CodeLookupComponent as ɵo, CrudLookupComponent as ɵp, BaselookupComponent as ɵq, LookupService as ɵr, OrghlookupComponent as ɵs, OrghlookupService as ɵt, OrghlookupSearchComponent as ɵu, UserLookupComponent as ɵv, TreeComponent as ɵw, OrgTreeService as ɵx, DialogComponent as ɵy, DropdownComponent as ɵz };
//# sourceMappingURL=dxc-claims-lib.js.map
