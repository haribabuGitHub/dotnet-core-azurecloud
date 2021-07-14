(function (global, factory) {
    typeof exports === 'object' && typeof module !== 'undefined' ? factory(exports, require('@angular/core'), require('angular-2-local-storage'), require('@angular/common/http'), require('tslib'), require('@angular/animations'), require('ngx-toastr'), require('@angular/platform-browser/animations'), require('@angular/common'), require('@angular/forms'), require('rxjs/operators'), require('rxjs'), require('ngx-cookie-service'), require('@angular/router'), require('amazon-cognito-identity-js'), require('@material-extended/mde'), require('@angular/material'), require('@angular/cdk/keycodes'), require('@angular/material/autocomplete'), require('immutable'), require('file-saver'), require('pdfmake/build/pdfmake'), require('pdfmake/build/vfs_fonts'), require('xlsx'), require('ag-grid-angular'), require('dxc-ngx-cdk'), require('ngx-infinite-scroll'), require('emotion'), require('angular-autofocus-fix'), require('@angular/material/select'), require('ngx-material-timepicker'), require('@angular/material-moment-adapter'), require('@angular/material/form-field'), require('moment'), require('@angular/material/dialog'), require('lodash'), require('angular-froala-wysiwyg'), require('froala-editor/js/plugins/align.min.js'), require('froala-editor/js/plugins/char_counter.min.js'), require('froala-editor/js/plugins/code_beautifier.min.js'), require('froala-editor/js/plugins/code_view.min.js'), require('froala-editor/js/plugins/colors.min.js'), require('froala-editor/js/plugins/entities.min.js'), require('froala-editor/js/plugins/font_family.min.js'), require('froala-editor/js/plugins/font_size.min.js'), require('froala-editor/js/plugins/fullscreen.min.js'), require('froala-editor/js/plugins/inline_style.min.js'), require('froala-editor/js/plugins/line_breaker.min.js'), require('froala-editor/js/plugins/link.min.js'), require('froala-editor/js/plugins/lists.min.js'), require('froala-editor/js/plugins/paragraph_format.min.js'), require('froala-editor/js/plugins/quote.min.js'), require('froala-editor/js/plugins/save.min.js'), require('froala-editor/js/plugins/table.min.js'), require('froala-editor/js/plugins/url.min.js'), require('froala-editor/js/plugins/word_paste.min.js'), require('codemirror/lib/codemirror'), require('@ctrl/ngx-codemirror'), require('codemirror/mode/vb/vb'), require('codemirror/mode/clike/clike'), require('codemirror/addon/hint/show-hint'), require('codemirror/addon/hint/css-hint'), require('@angular/platform-browser')) :
    typeof define === 'function' && define.amd ? define('dxc-claims-lib', ['exports', '@angular/core', 'angular-2-local-storage', '@angular/common/http', 'tslib', '@angular/animations', 'ngx-toastr', '@angular/platform-browser/animations', '@angular/common', '@angular/forms', 'rxjs/operators', 'rxjs', 'ngx-cookie-service', '@angular/router', 'amazon-cognito-identity-js', '@material-extended/mde', '@angular/material', '@angular/cdk/keycodes', '@angular/material/autocomplete', 'immutable', 'file-saver', 'pdfmake/build/pdfmake', 'pdfmake/build/vfs_fonts', 'xlsx', 'ag-grid-angular', 'dxc-ngx-cdk', 'ngx-infinite-scroll', 'emotion', 'angular-autofocus-fix', '@angular/material/select', 'ngx-material-timepicker', '@angular/material-moment-adapter', '@angular/material/form-field', 'moment', '@angular/material/dialog', 'lodash', 'angular-froala-wysiwyg', 'froala-editor/js/plugins/align.min.js', 'froala-editor/js/plugins/char_counter.min.js', 'froala-editor/js/plugins/code_beautifier.min.js', 'froala-editor/js/plugins/code_view.min.js', 'froala-editor/js/plugins/colors.min.js', 'froala-editor/js/plugins/entities.min.js', 'froala-editor/js/plugins/font_family.min.js', 'froala-editor/js/plugins/font_size.min.js', 'froala-editor/js/plugins/fullscreen.min.js', 'froala-editor/js/plugins/inline_style.min.js', 'froala-editor/js/plugins/line_breaker.min.js', 'froala-editor/js/plugins/link.min.js', 'froala-editor/js/plugins/lists.min.js', 'froala-editor/js/plugins/paragraph_format.min.js', 'froala-editor/js/plugins/quote.min.js', 'froala-editor/js/plugins/save.min.js', 'froala-editor/js/plugins/table.min.js', 'froala-editor/js/plugins/url.min.js', 'froala-editor/js/plugins/word_paste.min.js', 'codemirror/lib/codemirror', '@ctrl/ngx-codemirror', 'codemirror/mode/vb/vb', 'codemirror/mode/clike/clike', 'codemirror/addon/hint/show-hint', 'codemirror/addon/hint/css-hint', '@angular/platform-browser'], factory) :
    (global = global || self, factory(global['dxc-claims-lib'] = {}, global.ng.core, global.angular2LocalStorage, global.ng.common.http, global.tslib, global.ng.animations, global.ngxToastr, global.ng.platformBrowser.animations, global.ng.common, global.ng.forms, global.rxjs.operators, global.rxjs, global.ngxCookieService, global.ng.router, global.amazonCognitoIdentityJs, global.mde, global.ng.material, global.ng.cdk.keycodes, global.ng.material.autocomplete, global.immutable, global.fileSaver, global.pdfMake, global.pdfFonts, global.xlsx, global.agGridAngular, global.dxcNgxCdk, global.ngxInfiniteScroll, global.emotion, global.angularAutofocusFix, global.ng.material.select, global.ngxMaterialTimepicker, global.ng['material-moment-adapter'], global.ng.material['form-field'], global.moment_, global.ng.material.dialog, global.lodash, global.angularFroalaWysiwyg, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, global.codemirror, global.ngxCodemirror, null, null, null, null, global.ng.platformBrowser));
}(this, (function (exports, core, angular2LocalStorage, http, tslib, animations, ngxToastr, animations$1, common, forms, operators, rxjs, ngxCookieService, router, amazonCognitoIdentityJs, mde, material, keycodes, autocomplete, immutable, fileSaver, pdfMake, pdfFonts, xlsx, agGridAngular, dxcNgxCdk, ngxInfiniteScroll, emotion, angularAutofocusFix, select, ngxMaterialTimepicker, materialMomentAdapter, formField, moment_, dialog, lodash, angularFroalaWysiwyg, align_min_js, char_counter_min_js, code_beautifier_min_js, code_view_min_js, colors_min_js, entities_min_js, font_family_min_js, font_size_min_js, fullscreen_min_js, inline_style_min_js, line_breaker_min_js, link_min_js, lists_min_js, paragraph_format_min_js, quote_min_js, save_min_js, table_min_js, url_min_js, word_paste_min_js, codemirror, ngxCodemirror, vb, clike, showHint, cssHint, platformBrowser) { 'use strict';

    pdfMake = pdfMake && pdfMake.hasOwnProperty('default') ? pdfMake['default'] : pdfMake;
    pdfFonts = pdfFonts && pdfFonts.hasOwnProperty('default') ? pdfFonts['default'] : pdfFonts;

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
    var RequiredFormat = {
        UNDERLINE: 0,
        STAR: 1,
        BORDER: 2,
    };
    RequiredFormat[RequiredFormat.UNDERLINE] = 'UNDERLINE';
    RequiredFormat[RequiredFormat.STAR] = 'STAR';
    RequiredFormat[RequiredFormat.BORDER] = 'BORDER';
    /** @enum {number} */
    var ViewMode = {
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
    var EAction = {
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
    var EMethod = {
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
    var EFieldsType = {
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
    var HttpcallService = /** @class */ (function () {
        function HttpcallService(http, _localStorageService) {
            var _this = this;
            this.http = http;
            this._localStorageService = _localStorageService;
            this.processExecution = (/**
             * @return {?}
             */
            function () {
                if (sessionStorage.getItem('session') != null &&
                    (_this._localStorageService.get('session') == null ||
                        _this._localStorageService.get('session') === '')) {
                    _this._localStorageService.set('session', sessionStorage.getItem('session'));
                }
                if (_this._localStorageService.get('session') != null &&
                    sessionStorage.getItem('session') == null) {
                    //Now we remove localStorage for session if sessionStorage does not have session
                    _this._localStorageService.remove('session');
                }
                if ((_this._localStorageService.get('session') != null && sessionStorage.getItem('session') != null) && (_this._localStorageService.get('session') != sessionStorage.getItem('session'))) {
                    sessionStorage.setItem('session', _this._localStorageService.get('session'));
                }
            });
        }
        /**
         * @template T
         * @param {?} url
         * @param {?=} paramsQ
         * @return {?}
         */
        HttpcallService.prototype.get = /**
         * @template T
         * @param {?} url
         * @param {?=} paramsQ
         * @return {?}
         */
        function (url, paramsQ) {
            this.processExecution();
            return this.http.get(url, { params: paramsQ });
        };
        /**
         * @template T
         * @param {?} url
         * @param {?} body
         * @param {?=} paramsQ
         * @return {?}
         */
        HttpcallService.prototype.post = /**
         * @template T
         * @param {?} url
         * @param {?} body
         * @param {?=} paramsQ
         * @return {?}
         */
        function (url, body, paramsQ) {
            this.processExecution();
            return this.http.post(url, body, { params: paramsQ });
        };
        /**
         * @template T
         * @param {?} url
         * @param {?} body
         * @return {?}
         */
        HttpcallService.prototype.put = /**
         * @template T
         * @param {?} url
         * @param {?} body
         * @return {?}
         */
        function (url, body) {
            this.processExecution();
            return this.http.put(url, body);
        };
        /**
         * @template T
         * @param {?} url
         * @return {?}
         */
        HttpcallService.prototype.delete = /**
         * @template T
         * @param {?} url
         * @return {?}
         */
        function (url) {
            this.processExecution();
            return this.http.delete(url);
        };
        /**
         * @template T
         * @param {?} url
         * @param {?} body
         * @return {?}
         */
        HttpcallService.prototype.patch = /**
         * @template T
         * @param {?} url
         * @param {?} body
         * @return {?}
         */
        function (url, body) {
            this.processExecution();
            return this.http.patch(url, body);
        };
        /**
         * @template T
         * @param {?} url
         * @param {?=} optionsData
         * @return {?}
         */
        HttpcallService.prototype.getWithHeaders = /**
         * @template T
         * @param {?} url
         * @param {?=} optionsData
         * @return {?}
         */
        function (url, optionsData) {
            return this.http.get(url, optionsData);
        };
        /**
         * @template T
         * @param {?} url
         * @param {?} body
         * @param {?=} optionsData
         * @return {?}
         */
        HttpcallService.prototype.postWithHeaders = /**
         * @template T
         * @param {?} url
         * @param {?} body
         * @param {?=} optionsData
         * @return {?}
         */
        function (url, body, optionsData) {
            return this.http.post(url, body, optionsData);
        };
        HttpcallService.decorators = [
            { type: core.Injectable, args: [{
                        providedIn: 'root'
                    },] }
        ];
        /** @nocollapse */
        HttpcallService.ctorParameters = function () { return [
            { type: http.HttpClient },
            { type: angular2LocalStorage.LocalStorageService }
        ]; };
        /** @nocollapse */ HttpcallService.ngInjectableDef = core.ɵɵdefineInjectable({ factory: function HttpcallService_Factory() { return new HttpcallService(core.ɵɵinject(http.HttpClient), core.ɵɵinject(angular2LocalStorage.LocalStorageService)); }, token: HttpcallService, providedIn: "root" });
        return HttpcallService;
    }());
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
    var baseCodesPath = 'codestable/{codetable}/codes';
    /** @type {?} */
    var baseResourcePath = 'pages/{pageid}/resources?format=all';
    /** @type {?} */
    var baseGridStatePath = 'grids/{gridid}/state';
    /** @type {?} */
    var baseUsersPath = 'users';
    /** @type {?} */
    var baseGroupsPath = 'groups';
    /** @type {?} */
    var tpacodemappingURL = 'generalsystemparameter/tpacodemappings';
    /** @type {?} */
    var tpacodemappingdeleteURL = 'generalsystemparameter/tpacodemappings/{tpaId}';
    /** @type {?} */
    var scheduledateURL = 'paymentparameter/scheduledates';
    /** @type {?} */
    var supplementalfieldsURL = 'supplementaltables/grids/{gridId}/fields';
    /** @type {?} */
    var scheduledatedeleteURL = 'paymentparameter/scheduledates/{scheduleId}';
    /** @type {?} */
    var financialkeyURL = 'paymentparameter/financialkeys/{keyId}';
    /** @type {?} */
    var financialkeyControlDataURL = 'paymentparameter/lineofbusiness/{lobId}/financialcriterias';
    /** @type {?} */
    var financialkeydeleteURL = 'paymentparameter/financialkeys/{rowId}';
    /** @type {?} */
    var financiallistURL = 'paymentparameter/financialkeys';
    /** @type {?} */
    var financialKeySetingURL = 'paymentparameter/financialkeytypes/{financialkeytypeId}';
    /** @type {?} */
    var deductibleMappingURL = 'lineofbusinesses/{lobCode}/deductibleReserveMappings';
    /** @type {?} */
    var deductibleMappingDeleteURL = 'lineofbusinesses/{lobCode}/deductibleReserveMappings/{mappingRowId}';
    /** @type {?} */
    var scriptEditorRoute = { base: 'scripts', delete: '{scriptId}', get: '{scriptId}' };
    /** @type {?} */
    var scriptEditorTemplateRoute = { base: 'scripttemplates' };
    /** @type {?} */
    var scriptModelsRoute = { base: 'scriptmodels' };
    /** @type {?} */
    var scriptServiceRoute = { base: 'scriptservice' };
    /** @type {?} */
    var indexListUrl = '{formname}/{tablename}/indexes';
    /** @type {?} */
    var indexCreateUrl = '{formname}/{tablename}/indexes';
    /** @type {?} */
    var fieldListUrl = '{formname}/{tablename}/controls';
    /** @type {?} */
    var fieldCreateUrl = '{formname}/{tablename}/controls/{controlId}';
    /** @enum {string} */
    var ServiceRequest = {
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
    var ConfigurationsetupService = /** @class */ (function () {
        function ConfigurationsetupService() {
            var _this = this;
            this.config = (/**
             * @param {?=} config
             * @return {?}
             */
            function (config) {
                _this.configservice = config;
                return _this.configservice;
            });
        }
        /**
         * @param {?} serviceRequest
         * @param {?} config
         * @return {?}
         */
        ConfigurationsetupService.prototype.getServer = /**
         * @param {?} serviceRequest
         * @param {?} config
         * @return {?}
         */
        function (serviceRequest, config) {
            /** @type {?} */
            var server = '';
            server = config.SERVER[serviceRequest];
            if (server === undefined || server === null) {
                server = config.SERVER[ServiceRequest.CLAIMSROOTURI];
            }
            return server;
        };
        ConfigurationsetupService.decorators = [
            { type: core.Injectable, args: [{
                        providedIn: 'root'
                    },] }
        ];
        /** @nocollapse */
        ConfigurationsetupService.ctorParameters = function () { return []; };
        /** @nocollapse */ ConfigurationsetupService.ngInjectableDef = core.ɵɵdefineInjectable({ factory: function ConfigurationsetupService_Factory() { return new ConfigurationsetupService(); }, token: ConfigurationsetupService, providedIn: "root" });
        return ConfigurationsetupService;
    }());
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
    var ResourceRequestService = /** @class */ (function () {
        function ResourceRequestService(config, serviceRequest) {
            this.config = config;
            this.serviceRequest = serviceRequest;
        }
        /**
         * @param {?} request
         * @return {?}
         */
        ResourceRequestService.prototype.claimResource = /**
         * @param {?} request
         * @return {?}
         */
        function (request) {
            /** @type {?} */
            var server = this.getServer(ServiceRequest.CLAIMSERVER, this.config.configservice);
            request.url = server + '/' + request.url;
            return this.resourceRequest(request);
        };
        /**
         * @param {?} request
         * @param {?=} allowOverideServer
         * @return {?}
         */
        ResourceRequestService.prototype.utilityResource = /**
         * @param {?} request
         * @param {?=} allowOverideServer
         * @return {?}
         */
        function (request, allowOverideServer) {
            if (allowOverideServer === void 0) { allowOverideServer = false; }
            if (!allowOverideServer) {
                /** @type {?} */
                var server = this.getServer(ServiceRequest.UTITILTYSERVER, this.config.configservice);
                request.url = server + '/' + request.url;
            }
            return this.resourceRequest(request);
        };
        /**
         * @param {?} request
         * @param {?=} allowOverideServer
         * @return {?}
         */
        ResourceRequestService.prototype.workFlowResource = /**
         * @param {?} request
         * @param {?=} allowOverideServer
         * @return {?}
         */
        function (request, allowOverideServer) {
            if (allowOverideServer === void 0) { allowOverideServer = false; }
            if (!allowOverideServer) {
                /** @type {?} */
                var server = this.getServer(ServiceRequest.WORKFLOW, this.config.configservice);
                request.url = server + '/' + request.url;
            }
            return this.resourceRequest(request);
        };
        /**
         * @param {?} request
         * @return {?}
         */
        ResourceRequestService.prototype.codesResource = /**
         * @param {?} request
         * @return {?}
         */
        function (request) {
            /** @type {?} */
            var server = this.getServer(ServiceRequest.CODESERVER, this.config.configservice);
            request.url = server + '/' + request.url;
            return this.resourceRequest(request);
        };
        /**
         * @param {?} request
         * @return {?}
         */
        ResourceRequestService.prototype.userResource = /**
         * @param {?} request
         * @return {?}
         */
        function (request) {
            /** @type {?} */
            var server = this.getServer(ServiceRequest.USERSERVER, this.config.configservice);
            request.url = server + '/' + request.url;
            return this.resourceRequest(request);
        };
        /**
         * @param {?} request
         * @return {?}
         */
        ResourceRequestService.prototype.multiLingualResource = /**
         * @param {?} request
         * @return {?}
         */
        function (request) {
            /** @type {?} */
            var server = this.getServer(ServiceRequest.RESOURCESERVER, this.config.configservice);
            request.url = server + '/' + request.url;
            return this.resourceRequest(request);
        };
        /**
         * @param {?} request
         * @return {?}
         */
        ResourceRequestService.prototype.claimAPIResource = /**
         * @param {?} request
         * @return {?}
         */
        function (request) {
            /** @type {?} */
            var server = this.getServer(ServiceRequest.RMASERVER, this.config.configservice);
            request.url = server + '/' + request.url;
            return this.resourceRequest(request);
        };
        /**
         * @param {?} href
         * @return {?}
         */
        ResourceRequestService.prototype.createClaimAPIPath = /**
         * @param {?} href
         * @return {?}
         */
        function (href) {
            return this.getServer(ServiceRequest.RMASERVER, this.config.configservice) + '/' + href;
        };
        /**
         * @param {?} href
         * @return {?}
         */
        ResourceRequestService.prototype.createClaimPath = /**
         * @param {?} href
         * @return {?}
         */
        function (href) {
            return this.getServer(ServiceRequest.CLAIMSERVER, this.config.configservice) + '/' + href;
        };
        /**
         * @param {?} href
         * @return {?}
         */
        ResourceRequestService.prototype.createUserPath = /**
         * @param {?} href
         * @return {?}
         */
        function (href) {
            return this.getServer(ServiceRequest.USERSERVER, this.config.configservice) + '/' + href;
        };
        /**
         * @param {?} href
         * @return {?}
         */
        ResourceRequestService.prototype.createCodePath = /**
         * @param {?} href
         * @return {?}
         */
        function (href) {
            return this.getServer(ServiceRequest.CODESERVER, this.config.configservice) + '/' + href;
        };
        /**
         * @param {?} href
         * @return {?}
         */
        ResourceRequestService.prototype.createUtiltyPath = /**
         * @param {?} href
         * @return {?}
         */
        function (href) {
            return this.getServer(ServiceRequest.UTITILTYSERVER, this.config.configservice) + '/' + href;
        };
        /**
         * @param {?} href
         * @return {?}
         */
        ResourceRequestService.prototype.createResourcePath = /**
         * @param {?} href
         * @return {?}
         */
        function (href) {
            return this.getServer(ServiceRequest.RESOURCESERVER, this.config.configservice) + '/' + href;
        };
        /**
         * @param {?} href
         * @return {?}
         */
        ResourceRequestService.prototype.createWorkFlowPath = /**
         * @param {?} href
         * @return {?}
         */
        function (href) {
            return this.getServer(ServiceRequest.WORKFLOW, this.config.configservice) + '/' + href;
        };
        /**
         * @param {?} href
         * @return {?}
         */
        ResourceRequestService.prototype.createEnitiyPath = /**
         * @param {?} href
         * @return {?}
         */
        function (href) {
            return this.getServer(ServiceRequest.ENTITYSERVER, this.config.configservice) + '/' + href;
        };
        /**
         * @private
         * @param {?} request
         * @return {?}
         */
        ResourceRequestService.prototype.resourceRequest = /**
         * @private
         * @param {?} request
         * @return {?}
         */
        function (request) {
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
        };
        /**
         * @private
         * @param {?} serviceRequest
         * @param {?} config
         * @return {?}
         */
        ResourceRequestService.prototype.getServer = /**
         * @private
         * @param {?} serviceRequest
         * @param {?} config
         * @return {?}
         */
        function (serviceRequest, config) {
            /** @type {?} */
            var server = '';
            server = config.SERVER[serviceRequest];
            if (server === undefined || server === null) {
                server = config.SERVER[ServiceRequest.CLAIMSROOTURI];
            }
            return server;
        };
        ResourceRequestService.decorators = [
            { type: core.Injectable, args: [{
                        providedIn: 'root'
                    },] }
        ];
        /** @nocollapse */
        ResourceRequestService.ctorParameters = function () { return [
            { type: ConfigurationsetupService },
            { type: HttpcallService }
        ]; };
        /** @nocollapse */ ResourceRequestService.ngInjectableDef = core.ɵɵdefineInjectable({ factory: function ResourceRequestService_Factory() { return new ResourceRequestService(core.ɵɵinject(ConfigurationsetupService), core.ɵɵinject(HttpcallService)); }, token: ResourceRequestService, providedIn: "root" });
        return ResourceRequestService;
    }());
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
    var MessageToast = /** @class */ (function (_super) {
        tslib.__extends(MessageToast, _super);
        // constructor is only necessary when not using AoT
        function MessageToast(toastrService, toastPackage) {
            var _this = _super.call(this, toastrService, toastPackage) || this;
            _this.toastrService = toastrService;
            _this.toastPackage = toastPackage;
            // used for demo purposes
            _this.undoString = 'undo';
            return _this;
        }
        /**
         * @param {?} event
         * @return {?}
         */
        MessageToast.prototype.action = /**
         * @param {?} event
         * @return {?}
         */
        function (event) {
            event.stopPropagation();
            this.undoString = 'undid';
            this.toastPackage.triggerAction();
            return false;
        };
        MessageToast.decorators = [
            { type: core.Component, args: [{
                        selector: '[pink-toast-component]',
                        template: "\n  <div class=\"row\" [style.display]=\"state.value === 'inactive' ? 'none' : ''\">\n    <div class=\"col-9\">\n      <div *ngIf=\"title\" [class]=\"options.titleClass\" [attr.aria-label]=\"title\">\n        {{ title }}\n      </div>\n      <div *ngIf=\"message && options.enableHtml\" role=\"alert\" aria-live=\"polite\"\n        [class]=\"options.messageClass\" [innerHTML]=\"message\">\n      </div>\n      <div *ngIf=\"message && !options.enableHtml\" role=\"alert\" aria-live=\"polite\"\n        [class]=\"options.messageClass\" [attr.aria-label]=\"message\">\n        {{ message }}\n      </div>\n    </div>\n    <div class=\"col-3 text-right\">\n      <!-- <a *ngIf=\"!options.closeButton\" class=\"btn btn-pink btn-sm\" (click)=\"action($event)\">\n        {{ undoString }}\n      </a> -->\n      <a *ngIf=\"options.closeButton\" (click)=\"remove()\" class=\"btn btn-pink btn-sm\">\n        close\n      </a>\n    </div>\n  </div>\n  <div *ngIf=\"options.progressBar\">\n    <div class=\"toast-progress\" [style.width]=\"width + '%'\"></div>\n  </div>\n  ",
                        animations: [
                            animations.trigger('flyInOut', [
                                animations.state('inactive', animations.style({
                                    opacity: 0,
                                })),
                                animations.transition('inactive => active', animations.animate('400ms ease-out', animations.keyframes([
                                    animations.style({
                                        transform: 'translate3d(100%, 0, 0) skewX(-30deg)',
                                        opacity: 0,
                                    }),
                                    animations.style({
                                        transform: 'skewX(20deg)',
                                        opacity: 1,
                                    }),
                                    animations.style({
                                        transform: 'skewX(-5deg)',
                                        opacity: 1,
                                    }),
                                    animations.style({
                                        transform: 'none',
                                        opacity: 1,
                                    }),
                                ]))),
                                animations.transition('active => removed', animations.animate('400ms ease-out', animations.keyframes([
                                    animations.style({
                                        opacity: 1,
                                    }),
                                    animations.style({
                                        transform: 'translate3d(100%, 0, 0) skewX(30deg)',
                                        opacity: 0,
                                    }),
                                ]))),
                            ]),
                        ],
                        preserveWhitespaces: false,
                        styles: ["\n    :host {\n      /* background-color: #cb2431; */\n      position: relative;\n      overflow: hidden;\n      margin: 0 0 6px;\n      padding: 10px 10px 10px 10px;\n      width: 300px;\n      border-radius: 3px 3px 3px 3px;\n      color: #FFFFFF;\n      pointer-events: all;\n      cursor: pointer;\n    }\n    .btn-pink {\n      -webkit-backface-visibility: hidden;\n      -webkit-transform: translateZ(0);\n    }\n  "]
                    }] }
        ];
        /** @nocollapse */
        MessageToast.ctorParameters = function () { return [
            { type: ngxToastr.ToastrService },
            { type: ngxToastr.ToastPackage }
        ]; };
        return MessageToast;
    }(ngxToastr.Toast));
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
    var MessageService = /** @class */ (function () {
        function MessageService(toastr, config) {
            this.toastr = toastr;
            this.config = config;
            this.toasterTime = 2000;
        }
        /**
         * @param {?} message
         * @param {?=} header
         * @return {?}
         */
        MessageService.prototype.Success = /**
         * @param {?} message
         * @param {?=} header
         * @return {?}
         */
        function (message, header) {
            this.toastr.success(message, header, {
                timeOut: parseInt(this.config.configservice.Settings.toasterDisplayTime, 0),
                positionClass: 'toast-bottom-right',
            });
        };
        /**
         * @param {?} message
         * @param {?=} header
         * @param {?=} source
         * @return {?}
         */
        MessageService.prototype.Error = /**
         * @param {?} message
         * @param {?=} header
         * @param {?=} source
         * @return {?}
         */
        function (message, header, source) {
            /** @type {?} */
            var toasterDisplayTime = "2000";
            /** @type {?} */
            var activeToast = this.toastr.error(message, header, {
                disableTimeOut: true,
                positionClass: 'toast-top-full-width',
            });
            activeToast.onHidden.subscribe((/**
             * @param {?} response
             * @return {?}
             */
            function (response) {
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
        };
        /**
         * @param {?} message
         * @param {?=} header
         * @return {?}
         */
        MessageService.prototype.Warning = /**
         * @param {?} message
         * @param {?=} header
         * @return {?}
         */
        function (message, header) {
            this.toastr.warning(message, header, {
                disableTimeOut: true,
                positionClass: 'toast-top-full',
            });
        };
        /**
         * @param {?} message
         * @param {?=} header
         * @return {?}
         */
        MessageService.prototype.Info = /**
         * @param {?} message
         * @param {?=} header
         * @return {?}
         */
        function (message, header) {
            this.toastr.info(message, header, {
                disableTimeOut: true,
                positionClass: 'toast-bottom-right',
            });
        };
        /**
         * @param {?=} toastId
         * @return {?}
         */
        MessageService.prototype.Clear = /**
         * @param {?=} toastId
         * @return {?}
         */
        function (toastId) {
            this.toastr.clear(toastId);
        };
        /**
         * @private
         * @param {?} message
         * @return {?}
         */
        MessageService.prototype.Custom = /**
         * @private
         * @param {?} message
         * @return {?}
         */
        function (message) {
        };
        MessageService.decorators = [
            { type: core.Injectable, args: [{
                        providedIn: 'root'
                    },] }
        ];
        /** @nocollapse */
        MessageService.ctorParameters = function () { return [
            { type: ngxToastr.ToastrService },
            { type: ConfigurationsetupService }
        ]; };
        /** @nocollapse */ MessageService.ngInjectableDef = core.ɵɵdefineInjectable({ factory: function MessageService_Factory() { return new MessageService(core.ɵɵinject(ngxToastr.ToastrService), core.ɵɵinject(ConfigurationsetupService)); }, token: MessageService, providedIn: "root" });
        return MessageService;
    }());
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
    var LoaderService = /** @class */ (function () {
        function LoaderService() {
            this.loaderSubject = new rxjs.Subject();
            this.loaderState = this.loaderSubject.asObservable();
        }
        /**
         * @return {?}
         */
        LoaderService.prototype.show = /**
         * @return {?}
         */
        function () {
            this.loaderSubject.next({ show: true });
        };
        /**
         * @return {?}
         */
        LoaderService.prototype.hide = /**
         * @return {?}
         */
        function () {
            this.loaderSubject.next({ show: false });
        };
        LoaderService.decorators = [
            { type: core.Injectable, args: [{
                        providedIn: 'root'
                    },] }
        ];
        /** @nocollapse */
        LoaderService.ctorParameters = function () { return []; };
        /** @nocollapse */ LoaderService.ngInjectableDef = core.ɵɵdefineInjectable({ factory: function LoaderService_Factory() { return new LoaderService(); }, token: LoaderService, providedIn: "root" });
        return LoaderService;
    }());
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
    var InterceptorService = /** @class */ (function () {
        function InterceptorService(http, injector, _localStorageService, config, cookieService, router) {
            var _this = this;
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
            function () {
                try {
                    _this._prefixChild = _this._localStorageService['prefixChild'] != null ? _this._localStorageService['prefixChild'] : '';
                    /** @type {?} */
                    var configData_1 = _this.config.configservice;
                    /** @type {?} */
                    var newDateTime = new Date().getTime() / 1000;
                    /** @type {?} */
                    var newTime = Math.trunc(newDateTime);
                    /** @type {?} */
                    var currentAccessToken = (/** @type {?} */ (_this._localStorageService.get(_this._prefixChild + "session")));
                    /** @type {?} */
                    var isCognitoAuthentication = _this._localStorageService.get('isCognitoAuthentication');
                    /** @type {?} */
                    var injector = _this.injector;
                    if (currentAccessToken != null && isCognitoAuthentication != null && isCognitoAuthentication == "true") {
                        /** @type {?} */
                        var splitToken = currentAccessToken.split('.');
                        /** @type {?} */
                        var decodeToken = atob(splitToken[1]);
                        /** @type {?} */
                        var tokenObj = JSON.parse(decodeToken);
                        /** @type {?} */
                        var newTimeMin = ((newTime) + (5 * 60));
                        /** @type {?} */
                        var refreshedAccessToken_1;
                        /** @type {?} */
                        var refreshedIdToken_1;
                        if (newTimeMin > tokenObj.exp && !(_this._localStorageService.get('refreshtokenstatus'))) {
                            _this._localStorageService.set('refreshtokenstatus', true);
                            /** @type {?} */
                            var userpooldata = {
                                UserPoolId: _this._localStorageService.get('cognito-UserPoolId'),
                                ClientId: _this._localStorageService.get('cognito-UserPoolClientId')
                            };
                            /** @type {?} */
                            var userPool = new amazonCognitoIdentityJs.CognitoUserPool(userpooldata);
                            /** @type {?} */
                            var userData = {
                                Username: tokenObj.username,
                                Pool: userPool
                            };
                            /** @type {?} */
                            var IdToken = new amazonCognitoIdentityJs.CognitoIdToken({ IdToken: _this._localStorageService.get('cognito-idToken') });
                            /** @type {?} */
                            var AccessToken = new amazonCognitoIdentityJs.CognitoAccessToken({ AccessToken: _this._localStorageService.get('cognito-accesstoken') });
                            /** @type {?} */
                            var tokenData = { IdToken: IdToken, AccessToken: AccessToken };
                            /** @type {?} */
                            var session = new amazonCognitoIdentityJs.CognitoUserSession(tokenData);
                            /** @type {?} */
                            var sessionData = {
                                IdToken: _this._localStorageService.get('cognito-idToken'),
                                AccessToken: _this._localStorageService.get('cognito-accesstoken'),
                                RefreshToken: _this._localStorageService.get('cognito-refreshToken')
                            };
                            /** @type {?} */
                            var cognitoUser = new amazonCognitoIdentityJs.CognitoUser(userData);
                            // cognitoUser.setSignInUserSession = sessionData;
                            // cognitoUser.setSignInUserSession = sessionData;
                            ((/** @type {?} */ (cognitoUser))).signInUserSession = session;
                            /** @type {?} */
                            var refresh_token = new amazonCognitoIdentityJs.CognitoRefreshToken({
                                RefreshToken: _this._localStorageService.get('cognito-refreshToken')
                            });
                            /** @type {?} */
                            var vm_1 = _this;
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
                                    var cognitoUserSession = session;
                                    refreshedIdToken_1 = cognitoUserSession.getIdToken().jwtToken;
                                    refreshedAccessToken_1 = cognitoUserSession.getAccessToken().jwtToken;
                                    /** @type {?} */
                                    var config = {
                                        headers: {
                                            'Content-Type': 'application/json',
                                            'Authorization': 'bearer ' + vm_1._localStorageService.get(this._prefixChild + "session"),
                                            'clientId': vm_1._localStorageService.get('clientId'),
                                            'IsFromUX': true,
                                            'ViewId': vm_1._localStorageService.get('currentViewId')
                                        }
                                    };
                                    vm_1.http.post(configData_1.SERVER.RMASERVER + '/refreshcognitotoken', {
                                        currentRefreshToken: vm_1._localStorageService.get('cognito-refreshToken'),
                                        newAccessToken: refreshedAccessToken_1,
                                        oldAccessToken: vm_1._localStorageService.get('cognito-accesstoken')
                                    }, {
                                        headers: {
                                            'Content-Type': 'application/json',
                                            'Authorization': 'bearer ' + vm_1._localStorageService.get(this._prefixChild + "session"),
                                            'clientId': vm_1.
                                                _localStorageService.get('clientId'),
                                            'IsFromUX': 'true',
                                            'ViewId': vm_1._localStorageService.get('currentViewId')
                                        }
                                    }).subscribe((/**
                                     * @param {?} response
                                     * @return {?}
                                     */
                                    function (response) {
                                        vm_1._localStorageService.set('session', refreshedAccessToken_1);
                                        vm_1._localStorageService.set('cognito-idToken', refreshedIdToken_1);
                                        vm_1._localStorageService.set('cognito-accesstoken', refreshedAccessToken_1);
                                        vm_1._localStorageService.set('refreshtokenstatus', false);
                                        vm_1._localStorageService.set('Cognito-RefreshActivity', new Date());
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
        InterceptorService.prototype.intercept = /**
         * @param {?} request
         * @param {?} next
         * @return {?}
         */
        function (request, next) {
            var _this = this;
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
                function (x) { return request.url.startsWith(x); }))), request.url) > -1) {
                /** @type {?} */
                var header = new http.HttpHeaders();
                /** @type {?} */
                var headerJson = {
                    'Content-Type': 'application/json',
                    Accept: 'application/json',
                    Authorization: (/** @type {?} */ ('bearer ' + this._localStorageService.get(this._prefixChild + "session"))),
                    clientId: (/** @type {?} */ (this._localStorageService.get('clientId')))
                };
                if (this._localStorageService.get('cognito-idToken')) {
                    headerJson['cognito-idToken'] = this._localStorageService.get('cognito-idToken');
                }
                /** @type {?} */
                var headersConfig = new http.HttpHeaders(headerJson);
                request = request.clone({
                    headers: headersConfig
                });
            }
            return next.handle(request).pipe(operators.tap((/**
             * @param {?} ev
             * @return {?}
             */
            function (ev) {
                if (ev.type !== 0 && !request.url.endsWith('.json')) {
                    _this._loaderService.hide();
                    if (ev.type === 4 && ev['body'] !== undefined && ev['body'] !== null
                        && ev['body'].errors !== undefined && ev['body'].errors !== null) {
                        ev['body'].errors.forEach((/**
                         * @param {?} err
                         * @return {?}
                         */
                        function (err) {
                            if (err.type === 2) {
                                _this._logService.Error(err.message, '');
                            }
                        }));
                    }
                }
                else if (ev.type === 2 && !request.url.endsWith('.json')) {
                    _this._logService.Error(ev);
                }
                if (!request.url.endsWith('.json')) {
                    try {
                        /** @type {?} */
                        var sessionTimeData = _this._localStorageService.get('TimeOutSettings');
                        /** @type {?} */
                        var timeout = (sessionTimeData !== undefined && sessionTimeData != null) ? sessionTimeData[0] :
                            _this.config.configservice.TIMEOUT;
                        /** @type {?} */
                        var cookieWarningMessage = _this.cookieService.get('cookieWarningMessage');
                        if (cookieWarningMessage !== undefined) {
                            if (parseInt(cookieWarningMessage) < timeout / 2) {
                                SetCookie('cookieWarningMessage', timeout - 1, 1);
                                _this.http.post(_this.config.configservice.SERVER.RMUISERVER + '/RMXPortal/AsyncrhonousCallBack.aspx/RenewAuthTicketFromUX', { message: 'Renew Auth Ticket' });
                            }
                        }
                    }
                    catch (ex) {
                    }
                }
                if (ev instanceof http.HttpResponse) {
                }
            }), (/**
             * @param {?} error
             * @return {?}
             */
            function (error) {
                if (error instanceof http.HttpErrorResponse) {
                    if (error.url.indexOf('config.json') < 0) {
                        // tslint:disable-next-line: no-shadowed-variable
                        // const header: string = error.status + ': ' + error.statusText;
                        try {
                            if (error.error != null && !error.error.hasOwnProperty('message')) {
                                /** @type {?} */
                                var message = error.error.Message === undefined ? error.error : error.error.Message;
                                _this._loaderService.hide();
                                _this._logService.Error(message, '');
                            }
                            else {
                                _this._loaderService.hide();
                            }
                        }
                        catch (ex) {
                        }
                    }
                    if (error.status === 401) {
                        _this.router.navigate(['/logout'], { queryParams: { status: error.status } });
                    }
                    else if (error.status === 403) {
                        _this.router.navigate(['/forbidden'], { queryParams: { status: error.status, message: error.error.Message } });
                    }
                }
            })));
        };
        InterceptorService.decorators = [
            { type: core.Injectable, args: [{
                        providedIn: 'root'
                    },] }
        ];
        /** @nocollapse */
        InterceptorService.ctorParameters = function () { return [
            { type: http.HttpClient },
            { type: core.Injector },
            { type: angular2LocalStorage.LocalStorageService },
            { type: ConfigurationsetupService },
            { type: ngxCookieService.CookieService },
            { type: router.Router }
        ]; };
        /** @nocollapse */ InterceptorService.ngInjectableDef = core.ɵɵdefineInjectable({ factory: function InterceptorService_Factory() { return new InterceptorService(core.ɵɵinject(http.HttpClient), core.ɵɵinject(core.INJECTOR), core.ɵɵinject(angular2LocalStorage.LocalStorageService), core.ɵɵinject(ConfigurationsetupService), core.ɵɵinject(ngxCookieService.CookieService), core.ɵɵinject(router.Router)); }, token: InterceptorService, providedIn: "root" });
        return InterceptorService;
    }());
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
    var AssureclaimsCommonModule = /** @class */ (function () {
        function AssureclaimsCommonModule() {
        }
        /**
         * @return {?}
         */
        AssureclaimsCommonModule.forRoot = /**
         * @return {?}
         */
        function () {
            return {
                ngModule: AssureclaimsCommonModule,
                providers: [HttpcallService, LoaderService, MessageService,
                    ConfigurationsetupService, InterceptorService,
                    ResourceRequestService]
            };
        };
        AssureclaimsCommonModule.decorators = [
            { type: core.NgModule, args: [{
                        declarations: [
                            MessageToast
                            // SortByPipe, ResourcePipe, SearchPipe
                        ],
                        entryComponents: [MessageToast],
                        imports: [
                            common.CommonModule,
                            animations$1.BrowserAnimationsModule,
                            forms.FormsModule,
                            forms.ReactiveFormsModule,
                            http.HttpClientModule,
                            mde.MdePopoverModule,
                            ngxToastr.ToastrModule.forRoot({ toastComponent: MessageToast }),
                            ngxToastr.ToastContainerModule
                        ],
                        providers: [HttpcallService,
                            InterceptorService,
                            {
                                provide: http.HTTP_INTERCEPTORS,
                                useClass: InterceptorService,
                                multi: true,
                            }],
                        exports: [http.HttpClientModule, MessageToast]
                    },] }
        ];
        return AssureclaimsCommonModule;
    }());

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/components/button/button.component.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var ButtonComponent = /** @class */ (function () {
        function ButtonComponent() {
            var _this = this;
            this.iconname = '';
            this.name = '';
            this.title = '';
            this.position = 'below';
            this.disabled = false;
            this.border = true;
            this.onclick = new core.EventEmitter();
            this.isBtnText = false;
            this.onClick = (/**
             * @return {?}
             */
            function () {
                _this.onclick.emit();
            });
        }
        /**
         * @return {?}
         */
        ButtonComponent.prototype.ngOnInit = /**
         * @return {?}
         */
        function () {
        };
        ButtonComponent.decorators = [
            { type: core.Component, args: [{
                        selector: 'dxc-claims-button',
                        template: "<button *ngIf=\"border\" type=\"button\" id=\"{{name}}\" [class.disabled]=\"disabled\" mat-mini-fab\r\n[class.icon-dxc]=\"!isBtnText\" [class.btn-dxc]=\"isBtnText\"\r\nclass=\"icon-dxc-border icon-primary mr-1 ml-1\"\r\n   attr.aria-label=\"{{title}}\" [matTooltip]=\"title\" [matTooltipPosition]=\"position\" (click)=\"onClick()\"\r\n  [disabled]=\"disabled\">\r\n  <span class=\"icon-dxc-wrapper\" *ngIf=\"iconname\">\r\n    <mat-icon class=\"mat-icon material-icons\">{{iconname}}</mat-icon>\r\n  </span>\r\n  <ng-container *ngIf=\"isBtnText\">\r\n    {{title}}\r\n  </ng-container>\r\n</button>\r\n<button *ngIf=\"!border\" type=\"button\" id=\"{{name}}\"\r\n[class.disabled]=\"disabled\" mat-mini-fab\r\nclass=\"icon-dxc icon-dxc-border icon-primary mr-1 ml-1\"\r\n   attr.aria-label=\"{{title}}\" [matTooltip]=\"title\" [matTooltipPosition]=\"position\" (click)=\"onClick()\"\r\n  [disabled]=\"disabled\" style=\"border: none !important;\">\r\n  <span class=\"icon-dxc-wrapper\">\r\n    <mat-icon class=\"mat-icon material-icons\">{{iconname}}</mat-icon>\r\n  </span>\r\n  <ng-container *ngIf=\"isBtnText\">\r\n    {{title}}\r\n  </ng-container>\r\n</button>\r\n",
                        styles: [".btnIcon{background-color:rgba(0,0,0,.18)!important}.icon-dxc{box-sizing:flex;position:relative;-webkit-user-select:none;-moz-user-select:none;-ms-user-select:none;user-select:none;cursor:pointer;outline:0;border:none;-webkit-tap-highlight-color:transparent;display:inline-block;white-space:nowrap;text-decoration:none;vertical-align:baseline;text-align:center;margin:0;min-width:64px;line-height:36px;padding:0;box-shadow:0 1px 2px 0 rgba(34,36,38,.15);min-height:2.85714286em;background:#fff;font-weight:400;overflow:visible;-webkit-transform:translate3d(0,0,0);transform:translate3d(0,0,0);-webkit-transition:background .4s cubic-bezier(.25,.8,.25,1),box-shadow 280ms cubic-bezier(.4,0,.2,1);transition:background .4s cubic-bezier(.25,.8,.25,1),box-shadow 280ms cubic-bezier(.4,0,.2,1);min-width:0;width:37px;height:37px;flex-shrink:0}.icon-dxc-border{border:1px solid rgba(34,36,38,.15);border-radius:.4rem}.btn-dxc{background-color:#6f2c91;border-color:#00558d!important;color:#fff!important;width:58px;height:37px;box-shadow:3px 3px 3px rgba(0,0,0,.5);display:inline-block;white-space:nowrap;text-decoration:none}.icon-dxc .icon-dxc-wrapper{padding:unset;display:inline-block}.mat-icon{background-repeat:no-repeat;display:inline-block;fill:currentColor;color:#776d6d!important;height:22px;width:24px;text-align:center;vertical-align:middle;font-weight:800}.mat-button-wrapper{padding:unset!important;display:inline-block!important;line-height:0!important}.disabled{cursor:not-allowed;pointer-events:none;opacity:.3;color:rgba(0,0,0,.26)}"]
                    }] }
        ];
        /** @nocollapse */
        ButtonComponent.ctorParameters = function () { return []; };
        ButtonComponent.propDecorators = {
            iconname: [{ type: core.Input }],
            name: [{ type: core.Input }],
            title: [{ type: core.Input }],
            position: [{ type: core.Input }],
            disabled: [{ type: core.Input }],
            border: [{ type: core.Input }],
            onclick: [{ type: core.Output }],
            isBtnText: [{ type: core.Input }]
        };
        return ButtonComponent;
    }());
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
    var ButtonModule = /** @class */ (function () {
        function ButtonModule() {
        }
        /**
         * @return {?}
         */
        ButtonModule.forRoot = /**
         * @return {?}
         */
        function () {
            return {
                ngModule: ButtonModule
            };
        };
        ButtonModule.decorators = [
            { type: core.NgModule, args: [{
                        declarations: [ButtonComponent],
                        imports: [
                            common.CommonModule,
                            material.MatTooltipModule,
                            material.MatIconModule
                        ],
                        exports: [ButtonComponent]
                    },] }
        ];
        return ButtonModule;
    }());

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
    var SearchComponent = /** @class */ (function () {
        function SearchComponent(el, renderer) {
            // // this.filteredCriteriaList = this.searchCtrl.valueChanges.pipe(
            // //   startWith(null),
            // //   map((filterCriteriaCol: IFilter | null) => filterCriteriaCol ?
            // //     this._filter(filterCriteriaCol) : this.allCriteriaList.slice()));
            var _this = this;
            this.el = el;
            this.renderer = renderer;
            this.filterList = new Array();
            this.opertaor = ':';
            this.widthcontent = 0;
            this.searchEvent = new core.EventEmitter();
            this.resultSet = new core.EventEmitter();
            this.visible = true;
            this.selectable = true;
            this.removable = true;
            this.separatorKeysCodes = [keycodes.ENTER, keycodes.COMMA];
            this.searchCtrl = new forms.FormControl();
            this.resultDisplay = [];
            this.result = new Array();
            this.allCriteriaList = new Array();
            this.chipCount = 0;
            this.onFocus = (/**
             * @param {?} event
             * @return {?}
             */
            function (event) {
                //// this.calcStyle();
                _this.searchEvent.emit(EAction.FOCUS);
            });
            this.onBlur = (/**
             * @param {?} event
             * @return {?}
             */
            function (event) {
                // const chipWrapper = (this.el.nativeElement)
                //   .querySelector('.mat-chip-list-wrapper');
                // if (chipWrapper) {
                //   chipWrapper.style.height = '40px';
                //   chipWrapper.style.overflow = 'hidden';
                // }
                _this.searchEvent.emit(EAction.BLUR);
            });
            this.onBlur1 = (/**
             * @param {?} event
             * @return {?}
             */
            function (event) {
                _this.searchEvent.emit(EAction.BLUR);
            });
            this.filteredCriteriaList = this.searchCtrl.valueChanges
                .pipe(operators.startWith(''), operators.map((/**
             * @param {?} value
             * @return {?}
             */
            function (value) { return ((typeof value === 'string') || value === null) ? value : value.headerName; })), operators.map((/**
             * @param {?} name
             * @return {?}
             */
            function (name) { return name ? _this._filter(name) : _this.allCriteriaList.slice(); })));
        }
        /**
         * @return {?}
         */
        SearchComponent.prototype.ngAfterViewInit = /**
         * @return {?}
         */
        function () {
            var _this = this;
            setTimeout((/**
             * @return {?}
             */
            function () {
                /** @type {?} */
                var el = _this.field.nativeElement.querySelector('.mat-form-field-infix');
                el.style.width = 'auto';
                el.style['margin-left'] = '2%';
                el = _this.field.nativeElement.querySelector('input.mat-chip-input');
                //// el.style.width = '800px';
                el = _this.field.nativeElement.querySelector('mat-form-field-flex');
                if (el) {
                    el.style['background-color'] = '#23608a';
                    el.style['border-bottom'] = '2px solid white';
                }
            }));
        };
        /**
         * @return {?}
         */
        SearchComponent.prototype.ngOnInit = /**
         * @return {?}
         */
        function () {
        };
        /**
         * @param {?} changes
         * @return {?}
         */
        SearchComponent.prototype.ngOnChanges = /**
         * @param {?} changes
         * @return {?}
         */
        function (changes) {
            if (changes.filterList && (!changes.filterList.firstChange && (changes.filterList.previousValue !== changes.filterList.currentValue))) {
                this.allCriteriaList = changes.filterList.currentValue;
                /** @type {?} */
                var filteredArray = this.allCriteriaList.filter((/**
                 * @param {?} filterCol
                 * @return {?}
                 */
                function (filterCol) {
                    return filterCol.allowfilter === true;
                }));
                this.allCriteriaList = filteredArray;
            }
        };
        /**
         * @param {?} event
         * @return {?}
         */
        SearchComponent.prototype.add = /**
         * @param {?} event
         * @return {?}
         */
        function (event) {
            var _this = this;
            /** @type {?} */
            var input = event.input;
            /** @type {?} */
            var value = event.value;
            if ((value || '').trim()) {
                /** @type {?} */
                var searchCriteria_1 = value.split(':');
                if (searchCriteria_1.length === 2) {
                    if (value.split(':')[1] === '') {
                        return;
                    }
                    /** @type {?} */
                    var valueFilter = this.allCriteriaList
                        .filter((/**
                     * @param {?} option
                     * @param {?} index
                     * @return {?}
                     */
                    function (option, index) { return option.headerName.toLowerCase()
                        .indexOf(searchCriteria_1[0].toLowerCase().trim()) === 0; }));
                    if (valueFilter && valueFilter.length === 1) {
                        valueFilter[0].hide = false;
                        /** @type {?} */
                        var resultSet = {
                            field: valueFilter[0].field,
                            chipText: value,
                            headerName: valueFilter[0].headerName,
                            value: searchCriteria_1[1].trim(),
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
            function () {
                _this.calcStyle();
            }), 0);
        };
        /**
         * @return {?}
         */
        SearchComponent.prototype.search = /**
         * @return {?}
         */
        function () {
            this.resultSet.emit(this.result);
        };
        /**
         * @param {?} filterCriteriaCol
         * @return {?}
         */
        SearchComponent.prototype.remove = /**
         * @param {?} filterCriteriaCol
         * @return {?}
         */
        function (filterCriteriaCol) {
            var _this = this;
            this.remoevFilterOption(filterCriteriaCol);
            this.search();
            setTimeout((/**
             * @return {?}
             */
            function () {
                _this.calcStyle();
            }), 0);
        };
        /**
         * @return {?}
         */
        SearchComponent.prototype.removeAll = /**
         * @return {?}
         */
        function () {
            /** @type {?} */
            var allfilter = tslib.__spread(this.resultDisplay);
            // tslint:disable-next-line: prefer-for-of
            for (var i = 0; i < allfilter.length; i++) {
                this.remove(allfilter[i]);
            }
        };
        /**
         * @param {?} event
         * @return {?}
         */
        SearchComponent.prototype.selected = /**
         * @param {?} event
         * @return {?}
         */
        function (event) {
            //// this.resultDisplay.push(event.option.viewValue);
            /** @type {?} */
            var val = event.option.viewValue;
            val = val.replace(':', '');
            val += ':';
            this.filterInput.nativeElement.value = val;
            this.searchEvent.emit(EAction.ADD);
            this.searchCtrl.setValue(null);
        };
        /**
         * @param {?} user
         * @return {?}
         */
        SearchComponent.prototype.displayFn = /**
         * @param {?} user
         * @return {?}
         */
        function (user) {
            return user && user.headerName ? user.headerName : '';
        };
        /**
         * @private
         * @param {?} name
         * @return {?}
         */
        SearchComponent.prototype._filter = /**
         * @private
         * @param {?} name
         * @return {?}
         */
        function (name) {
            /** @type {?} */
            var filterValue = name.toLowerCase();
            return this.allCriteriaList.filter((/**
             * @param {?} option
             * @return {?}
             */
            function (option) { return option.headerName.toLowerCase().indexOf(filterValue) === 0; }));
        };
        /**
         * @private
         * @param {?} filterCriteriaCol
         * @return {?}
         */
        SearchComponent.prototype.remoevFilterOption = /**
         * @private
         * @param {?} filterCriteriaCol
         * @return {?}
         */
        function (filterCriteriaCol) {
            /** @type {?} */
            var index = this.resultDisplay.indexOf(filterCriteriaCol);
            /** @type {?} */
            var resultIndex = this.result.indexOf(filterCriteriaCol);
            if (index >= 0) {
                // tslint:disable-next-line: prefer-for-of
                for (var i = 0; i < this.allCriteriaList.length; i++) {
                    if (this.allCriteriaList[i].field.toLowerCase() === filterCriteriaCol.field.toLowerCase()) {
                        this.allCriteriaList[i].hide = false;
                        break;
                    }
                }
                this.resultDisplay.splice(index, 1);
                this.result.splice(resultIndex, 1);
                this.searchEvent.emit(EAction.REMOVE);
            }
        };
        /**
         * @private
         * @return {?}
         */
        SearchComponent.prototype.calcStyle = /**
         * @private
         * @return {?}
         */
        function () {
            /** @type {?} */
            var chipElementList = ((/** @type {?} */ (this.el.nativeElement)))
                .querySelectorAll('.mat-chip');
            /** @type {?} */
            var calcWidth = 0;
            if (chipElementList) {
                this.chipCount = 0;
                // tslint:disable-next-line: prefer-for-of
                for (var i = 0; i < chipElementList.length; i++) {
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
                var chipWrapper = (this.el.nativeElement)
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
                var chipWrapper = (this.el.nativeElement)
                    .querySelector('.mat-chip-list-wrapper');
                removewrapper(chipWrapper);
            }
        };
        SearchComponent.decorators = [
            { type: core.Component, args: [{
                        selector: 'dxc-claims-search',
                        template: "<mat-form-field class=\"example-chip-list\" #field (blur)=\"onBlur1($event)\">\r\n  <mat-chip-list #chipList aria-label=\"Filter selection\">\r\n    <mat-chip *ngFor=\"let selectedFilter of resultDisplay\" class=\"chipfilter\" [selectable]=\"selectable\"\r\n      [removable]=\"removable\" (removed)=\"remove(selectedFilter)\">\r\n      {{selectedFilter.chipText}}\r\n      <mat-icon matChipRemove *ngIf=\"removable\">cancel</mat-icon>\r\n    </mat-chip>\r\n    <!-- <div *ngIf=\"chipCount > 0\" style=\"position: absolute;\r\n  top: 0;\r\n  bottom: 0;\r\n  right: 0;\r\n  line-height: 1; top: 12px;\">\r\n      <a target=\"_self\" id=\"gwt-debug-filterBox-Expand\" style=\"    color: #16b;\r\n      text-decoration: none;\">({{chipCount}})</a>\r\n    </div> -->\r\n    <!-- <div style=\"display: inline-flex;\">\r\n      <img matPrefix class=\"prefixElement\" src=\"../assets/images/search-white-18dp.svg\" (click)=\"search()\"\r\n        style=\"padding-left: 5px;\" />\r\n\r\n    </div> -->\r\n    <input class=\"searchcontainer\" (focus)=\"onFocus($event)\" (blur)=\"onBlur($event)\"\r\n      placeholder=\"{{resultDisplay.length > 0 ? 'Add more filter': 'Filter by column name....'}}\" #filterInput\r\n      [formControl]=\"searchCtrl\" [matAutocomplete]=\"auto\" [matChipInputFor]=\"chipList\"\r\n      [matChipInputSeparatorKeyCodes]=\"separatorKeysCodes\" (matChipInputTokenEnd)=\"add($event)\">\r\n  </mat-chip-list>\r\n  <mat-autocomplete #auto=\"matAutocomplete\" (optionSelected)=\"selected($event)\" [displayWith]=\"displayFn\">\r\n    <ng-container *ngFor=\"let filterCriteriaCol of filteredCriteriaList | async\">\r\n      <mat-option *ngIf=\"!filterCriteriaCol.hide\" [value]=\"filterCriteriaCol\">\r\n        {{filterCriteriaCol.headerName}}\r\n      </mat-option>\r\n    </ng-container>\r\n  </mat-autocomplete>\r\n</mat-form-field>\r\n",
                        styles: [".mat-form-field-infix{display:block;position:relative;-webkit-box-flex:1;flex:auto;min-width:0;width:100%}font{color:#fff}.searchcontainer{width:200px}@media (min-width:576px){.searchcontainer{width:200px}}@media (min-width:768px){.searchcontainer{width:400px}}@media (min-width:992px){.searchcontainer{width:700px}}mat-form-field::ng-deep .mat-form-field-infix{border-top:0!important}.chipfilter{margin-bottom:4%}.chipdxc{top:50%}"]
                    }] }
        ];
        /** @nocollapse */
        SearchComponent.ctorParameters = function () { return [
            { type: core.ElementRef },
            { type: core.Renderer2 }
        ]; };
        SearchComponent.propDecorators = {
            filterList: [{ type: core.Input }],
            opertaor: [{ type: core.Input }],
            widthcontent: [{ type: core.Input }],
            searchEvent: [{ type: core.Output }],
            resultSet: [{ type: core.Output }],
            filterInput: [{ type: core.ViewChild, args: ['filterInput', { static: false },] }],
            field: [{ type: core.ViewChild, args: ['field', { read: core.ElementRef, static: false },] }],
            matAutocomplete: [{ type: core.ViewChild, args: ['auto', { static: false },] }],
            chiplist: [{ type: core.ViewChild, args: ['chipList', { read: core.ElementRef, static: false },] }]
        };
        return SearchComponent;
    }());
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
    var SCREEN_SIZE = {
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
    var ResizeService = /** @class */ (function () {
        function ResizeService() {
            this.resizeSubject = new rxjs.BehaviorSubject(SCREEN_SIZE.MD);
        }
        Object.defineProperty(ResizeService.prototype, "onResize$", {
            get: /**
             * @return {?}
             */
            function () {
                return this.resizeSubject.asObservable().pipe(operators.distinctUntilChanged());
            },
            enumerable: true,
            configurable: true
        });
        /**
         * @param {?} size
         * @return {?}
         */
        ResizeService.prototype.onResize = /**
         * @param {?} size
         * @return {?}
         */
        function (size) {
            this.resizeSubject.next(size);
        };
        ResizeService.decorators = [
            { type: core.Injectable }
        ];
        /** @nocollapse */
        ResizeService.ctorParameters = function () { return []; };
        return ResizeService;
    }());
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
    var Action = {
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
    var gridaction = [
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
    var PagingAction = {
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
    var GridService = /** @class */ (function () {
        function GridService(uxapicall, configuration) {
            this.uxapicall = uxapicall;
            this.configuration = configuration;
            this.gridRequestEvent = new rxjs.Subject();
        }
        /**
         * @param {?} gridRequest
         * @return {?}
         */
        GridService.prototype.getState = /**
         * @param {?} gridRequest
         * @return {?}
         */
        function (gridRequest) {
            return this.uxapicall.get(gridRequest.url, gridRequest.params);
        };
        /**
         * @param {?} gridRequest
         * @param {?} params
         * @param {?=} headers
         * @return {?}
         */
        GridService.prototype.getData = /**
         * @param {?} gridRequest
         * @param {?} params
         * @param {?=} headers
         * @return {?}
         */
        function (gridRequest, params, headers) {
            /** @type {?} */
            var url = gridRequest.url;
            switch (gridRequest.methodtype) {
                case EMethod.GET:
                    if (headers != null) {
                        return this.uxapicall.getWithHeaders(url, { headers: headers, params: params });
                    }
                    else {
                        return this.uxapicall.get(url, params);
                    }
                    break;
                case EMethod.POST:
                    if (headers != null) {
                        return this.uxapicall.postWithHeaders(url, gridRequest.body, { headers: headers, params: params });
                    }
                    else {
                        return this.uxapicall.post(url, gridRequest.body, params);
                    }
                default:
                    return this.uxapicall.get(url, params);
                    break;
            }
        };
        /**
         * @param {?} gridRequest
         * @return {?}
         */
        GridService.prototype.getResource = /**
         * @param {?} gridRequest
         * @return {?}
         */
        function (gridRequest) {
            /** @type {?} */
            var url = gridRequest.url;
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
        };
        /**
         * @param {?} gridState
         * @param {?} gridId
         * @return {?}
         */
        GridService.prototype.saveState = /**
         * @param {?} gridState
         * @param {?} gridId
         * @return {?}
         */
        function (gridState, gridId) {
            /** @type {?} */
            var coldef = { columns: {} };
            coldef.columns = gridState;
            /** @type {?} */
            var url = '/commongrid/gridStates?global=false&gridId=' + gridId;
            return this.uxapicall.post(url, coldef);
        };
        /**
         * @param {?} gridId
         * @return {?}
         */
        GridService.prototype.restoreState = /**
         * @param {?} gridId
         * @return {?}
         */
        function (gridId) {
            /** @type {?} */
            var url = '/commongrid/gridStates/' + gridId + '/restore';
            return this.uxapicall.get(url);
        };
        GridService.decorators = [
            { type: core.Injectable, args: [{
                        providedIn: 'root'
                    },] }
        ];
        /** @nocollapse */
        GridService.ctorParameters = function () { return [
            { type: HttpcallService },
            { type: ConfigurationsetupService }
        ]; };
        /** @nocollapse */ GridService.ngInjectableDef = core.ɵɵdefineInjectable({ factory: function GridService_Factory() { return new GridService(core.ɵɵinject(HttpcallService), core.ɵɵinject(ConfigurationsetupService)); }, token: GridService, providedIn: "root" });
        return GridService;
    }());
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
    var Environment = /** @class */ (function () {
        function Environment() {
        }
        return Environment;
    }());
    /** @enum {number} */
    var EPaging = {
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
    var EventType = {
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
    var RowSelectionType = {
        SINGLE: "single",
        MULTI: "multiple",
    };
    /** @type {?} */
    var DefaultColumnSize = 3;

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/components/grid/cellrender/cellrender.component.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var CellrenderComponent = /** @class */ (function () {
        function CellrenderComponent() {
        }
        /**
         * @param {?} params
         * @return {?}
         */
        CellrenderComponent.prototype.agInit = /**
         * @param {?} params
         * @return {?}
         */
        function (params) {
            this.params = params;
            this.gridAPIRow = params.data;
        };
        /**
         * @return {?}
         */
        CellrenderComponent.prototype.invokeParentMethod = /**
         * @return {?}
         */
        function () {
            this.params.context.componentParent.gridEventCall(this.params.colDef, this.params.data, 'click');
        };
        /**
         * @return {?}
         */
        CellrenderComponent.prototype.refresh = /**
         * @return {?}
         */
        function () {
            return false;
        };
        CellrenderComponent.decorators = [
            { type: core.Component, args: [{
                        selector: 'dxc-claims-cellrender',
                        template: "<div class=\"cell-wrap-text\" *ngIf=\"params.colDef.field == 'entryNotes'\">\r\n  <div style=\"float:left;\">\r\n    <span [ngSwitch]=\"gridAPIRow.img\">\r\n      <span *ngSwitchCase=\"'IMG_USER'\"> <img src=\"assets/images/img_user.png\" title=\"Same user diary ,  not overdue\">\r\n      </span>\r\n      <span *ngSwitchCase=\"'IMG_USERS'\"> <img src=\"assets/images/img_users.png\" title=\"Other user diary ,  not overdue\">\r\n      </span>\r\n      <span *ngSwitchCase=\"'IMG_USERS_OVERDUE'\"> <img src=\"assets/images/user_task_overdue.png\"\r\n          title=\"Other user diary , Overdue\">\r\n      </span>\r\n      <span *ngSwitchCase=\"'IMG_USER_OVERDUE'\"> <img src=\"./assets/images/img_user_overdue.png\"\r\n          title=\"Same user diary ,  Overdue\">\r\n      </span>\r\n      <span *ngSwitchCase=\"'IMG_SYSTEM_OVERDUE'\"> <img src=\"assets/images/img_system_overdue.png\"\r\n          title=\"System diary ,  overdue\">\r\n      </span>\r\n      <span *ngSwitchCase=\"'IMG_SYSTEM'\"> <img src=\"assets/images/img_system_overdue.png\"\r\n          title=\"System diary ,  notoverdue\">\r\n      </span>\r\n    </span>\r\n    <span [ngSwitch]=\"gridAPIRow.grpflag\"> <span *ngSwitchCase=\"true\"> <img src=\"assets/images/diary-users.png\"\r\n          title=\"Group\"> </span> <span *ngSwitchCase=\"false\"> <img src=\"assets/images/diary-user.png\" title=\"User\">\r\n      </span> </span>\r\n  </div>\r\n  <div [ngSwitch]=\"gridAPIRow.priority\">\r\n    <div *ngSwitchCase=\"'Important'\">\r\n      <div\r\n        style=\"float: left;width: 23px;    background: #EC4242;border-radius: 19px;font-size: 15px;font-weight:bold;padding-left: 10px;padding-top: 1%;padding-right: 11px;\"\r\n        class=\"cRadius\" class=\"bw35\">I</div>\r\n      <div style=\" margin-left: 26px;\">{{gridAPIRow.priority }}</div>\r\n    </div>\r\n    <div *ngSwitchCase=\"'Required'\">\r\n      <div>\r\n        <div\r\n          style=\"float: left;width: 23px;background: #BADA55;border-radius: 157px;font-size: 14px;font-weight:bold;padding-left: 6px; padding-top: 1%;padding-right: 11px;\">\r\n          R</div>\r\n        <div style=\"     margin-left: 26px;\">{{gridAPIRow.priority }}</div>\r\n      </div>\r\n    </div>\r\n    <div *ngSwitchCase=\"'Optional'\">\r\n      <div>\r\n        <div\r\n          style=\"float: left;width: 23px;background: #73BBDC;border-radius: 19px;font-size: 16px;font-weight:bold;padding-left: 6px; padding-top: 1%;padding-right: 11px;\">\r\n          O</div>\r\n        <div style=\" margin-left: 26px;\">{{gridAPIRow.priority }}</div>\r\n      </div>\r\n    </div>\r\n  </div>\r\n</div>\r\n<div class=\"ui-grid-cell-contents\" *ngIf=\"params.colDef.field == 'tasksubject'\">\r\n  <a style=\"cursor:pointer\" title=\"{{gridAPIRow.tasksubject }}  {{gridAPIRow.entryNotes}} {{gridAPIRow.regarding}}\"\r\n    (click)=\"invokeParentMethod();\">\r\n    <span class=\"ng-cell-headerName \"><b>Entry Id{{gridAPIRow.entry_id }} - {{gridAPIRow.tasksubject }}</b>\r\n    </span>\r\n  </a>\r\n  <br>\r\n  <span class=\"ng-cell-text txt1\">{{gridAPIRow.entryNotes}}</span><br> <span\r\n    class=\"ng-cell-text txt1\">{{gridAPIRow.regarding}}</span>\r\n</div>\r\n<div *ngIf=\"params.colDef.field == 'action'\">\r\n  <span><i class=\"mdi mdi-content-copy\" (click)=\"invokeParentMethod();\"></i> </span>\r\n</div>\r\n\r\n<div *ngIf=\"params.colDef.field == 'errorLog' && gridAPIRow.errorLogList?.length\">\r\n  <span><i class=\"mdi mdi-alert-circle-outline\" style=\"color: #EC4242;\" (click)=\"invokeParentMethod();\"></i> </span>\r\n</div>\r\n\r\n<div *ngIf=\"params.colDef.field == 'noteMemoCareTech'\">\r\n  <span><i class=\"materialdesign-icons mdi mdi-magnify\" style=\"border:none\" (click)=\"invokeParentMethod();\"></i>\r\n    {{gridAPIRow.noteMemoCareTech}}</span>\r\n</div>\r\n<div *ngIf=\"params.colDef.field == 'colorcode'\" class=\"ui-grid-cell-contents\">\r\n  <div style=\"float:left;\">\r\n    <span [ngSwitch]=\"gridAPIRow.colorCode\">\r\n      <span *ngSwitchCase=\"'5d9cec'\">\r\n        <i class=\"materialdesign-icons mdi mdi-briefcase icon-blue\"></i>\r\n      </span>\r\n      <span *ngSwitchCase=\"'0a8a28'\">\r\n        <i class=\"materialdesign-icons mdi mdi-briefcase icon-green\"></i>\r\n      </span>\r\n      <span *ngSwitchCase=\"'f05050'\">\r\n        <i class=\"materialdesign-icons mdi mdi-briefcase icon-red\"></i>\r\n      </span>\r\n      <span *ngSwitchCase=\"'ff902b'\">\r\n        <i class=\"materialdesign-icons mdi mdi-briefcase icon-orange\"></i>\r\n      </span>\r\n      <span *ngSwitchCase=\"'8929ef'\">\r\n        <i class=\"materialdesign-icons mdi mdi-briefcase icon-purple\"></i>\r\n      </span>\r\n      <span *ngSwitchCase=\"'f5c962'\">\r\n        <i class=\"materialdesign-icons mdi mdi-briefcase icon-yellow\"></i>\r\n      </span>\r\n      <span *ngSwitchCase=\"'A52A2A'\">\r\n        <i class=\"materialdesign-icons mdi mdi-briefcase icon-brown\"></i>\r\n      </span>\r\n      <span *ngSwitchCase=\"'7266ba'\">\r\n        <i class=\"materialdesign-icons mdi mdi-briefcase icon-voilet\"></i></span>\r\n      <span *ngSwitchCase=\"'6fd487'\">\r\n        <i class=\"materialdesign-icons mdi mdi-briefcase icon-lightgreen\"></i>\r\n      </span>\r\n      <span *ngSwitchCase=\"'fb59ee'\">\r\n        <i class=\"material-icons icon-pink\"></i>\r\n      </span>\r\n    </span>\r\n  </div>\r\n</div>\r\n<div *ngIf=\"params.colDef.field == 'timestamp'\">\r\n  <span class=\"ng-cell-headerName \">{{gridAPIRow.timestampText }}\r\n  </span>\r\n</div>\r\n\r\n<div *ngIf=\"params.colDef.field == 'isFavorite'\">\r\n  <div [ngSwitch]=\"gridAPIRow.isFavorite\">\r\n    <a *ngSwitchCase=\"true\" class=\"row-icon-padding-top7\" href=\"javascript:void(0)\" tabindex=\"0\"\r\n      (click)=\"gridAPIRow.isFavorite = !gridAPIRow.isFavorite; invokeParentMethod();\" title=\"Mark Unfavorite\">\r\n      <span class=\"material-icons\">star</span>\r\n    </a>\r\n    <a *ngSwitchCase=\"false\" class=\"row-icon-padding-top7\" href=\"javascript:void(0)\" tabindex=\"0\"\r\n      (click)=\"gridAPIRow.isFavorite = !gridAPIRow.isFavorite; invokeParentMethod();\" title=\"Mark Favorite\">\r\n      <span class=\"material-icons\">star_border</span>\r\n    </a>\r\n  </div>\r\n</div>\r\n\r\n<div *ngIf=\"params.colDef.field == 'history'\">\r\n  <a class=\"row-icon-padding-top7\" href=\"javascript:void(0)\" tabindex=\"0\" (click)=\"invokeParentMethod();\"\r\n    title=\"History\">\r\n    <span class=\"material-icons\">history_edu</span>\r\n  </a>\r\n</div>\r\n\r\n\r\n<div *ngIf=\"params.colDef.field == 'proressstatus'\" class=\"progress bg-light\" style=\"width: 100px; border-bottom: none !important; height: 20px;\">\r\n  <div *ngIf=\"gridAPIRow.isFavorite == 0 || gridAPIRow.isFavorite == 1 || gridAPIRow.isFavorite == 2\" class=\"progress-bar progress-bar-striped progress-bar-animated\" style=\"width:33.3%\"></div>\r\n  <div *ngIf=\"gridAPIRow.isFavorite == 1 || gridAPIRow.isFavorite == 2\" class=\"progress-bar bg-success progress-bar-striped progress-bar-animated\" style=\"width:33.3%\"></div>\r\n  <div *ngIf=\"gridAPIRow.isFavorite == 2\" class=\"progress-bar bg-warning progress-bar-striped progress-bar-animated\" style=\"width:33.4%\"></div>\r\n  <div *ngIf=\"gridAPIRow.isFavorite == 3\" class=\"progress-bar bg-dark progress-bar-striped progress-bar-animated\" style=\"width:100%\">Rejected</div>\r\n</div>\r\n",
                        styles: [".row-icon-padding-top7{padding-top:\"7px\"}"]
                    }] }
        ];
        return CellrenderComponent;
    }());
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
    var SimplecellclickComponent = /** @class */ (function () {
        function SimplecellclickComponent() {
        }
        /**
         * @param {?} params
         * @return {?}
         */
        SimplecellclickComponent.prototype.agInit = /**
         * @param {?} params
         * @return {?}
         */
        function (params) {
            this.params = params;
            this.cellValue = params.value;
            this.params.context.componentParent.gridEventCall(this.params.colDef, this.params.data, 'click');
        };
        /**
         * @return {?}
         */
        SimplecellclickComponent.prototype.getValue = /**
         * @return {?}
         */
        function () {
            return this.cellValue;
        };
        /**
         * @return {?}
         */
        SimplecellclickComponent.prototype.getGui = /**
         * @return {?}
         */
        function () {
            return document.createElement('div');
        };
        /**
         * @return {?}
         */
        SimplecellclickComponent.prototype.destroy = /**
         * @return {?}
         */
        function () {
        };
        SimplecellclickComponent.decorators = [
            { type: core.Component, args: [{
                        selector: 'dxc-claims-simplecellclick',
                        template: "\r\n",
                        styles: [""]
                    }] }
        ];
        /** @nocollapse */
        SimplecellclickComponent.ctorParameters = function () { return []; };
        return SimplecellclickComponent;
    }());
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
    var GridHelper = /** @class */ (function () {
        function GridHelper() {
            this.gridEventCall = new rxjs.Subject();
            this.gridApi = null;
            this.gridColumnApi = null;
            this.gridEvent = this.gridEventCall.asObservable();
            this.gridMap = {};
            this.gridSelectedRows = immutable.List([]);
        }
        /**
         * @param {?} eventType
         * @param {?} gridRequest
         * @return {?}
         */
        GridHelper.prototype.gridEventRequest = /**
         * @param {?} eventType
         * @param {?} gridRequest
         * @return {?}
         */
        function (eventType, gridRequest) {
            /** @type {?} */
            var gridRequestEvent = {
                eventtype: EventType.RELOAD,
                gridConfiguration: gridRequest
            };
            this.gridEventCall.next(gridRequestEvent);
        };
        /**
         * @param {?=} rows
         * @return {?}
         */
        GridHelper.prototype.gridSelectedRow = /**
         * @param {?=} rows
         * @return {?}
         */
        function (rows) {
            if (rows) {
                this.gridSelectedRows = immutable.List([]);
                for (var i = 0; i < rows.length; i++) {
                    this.gridSelectedRows = this.gridSelectedRows.push(rows[i].data);
                }
            }
            return immutable.fromJS(this.gridSelectedRows);
        };
        /**
         * @return {?}
         */
        GridHelper.prototype.clearGridSelectedRow = /**
         * @return {?}
         */
        function () {
            this.gridSelectedRows = immutable.List([]);
        };
        /**
         * @param {?} gridId
         * @param {?=} additionalParams
         * @return {?}
         */
        GridHelper.prototype.gridAdditonalParams = /**
         * @param {?} gridId
         * @param {?=} additionalParams
         * @return {?}
         */
        function (gridId, additionalParams) {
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
        };
        /**
         * @param {?} option
         * @return {?}
         */
        GridHelper.prototype.loadGridOptions = /**
         * @param {?} option
         * @return {?}
         */
        function (option) {
            /** @type {?} */
            var options = {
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
        };
        /**
         * @param {?} params
         * @return {?}
         */
        GridHelper.prototype.onGridReady = /**
         * @param {?} params
         * @return {?}
         */
        function (params) {
            this.gridApi = params.api;
            this.gridColumnApi = params.columnApi;
        };
        GridHelper.decorators = [
            { type: core.Injectable, args: [{
                        providedIn: 'root'
                    },] }
        ];
        /** @nocollapse */ GridHelper.ngInjectableDef = core.ɵɵdefineInjectable({ factory: function GridHelper_Factory() { return new GridHelper(); }, token: GridHelper, providedIn: "root" });
        return GridHelper;
    }());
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
    var BaseComponent = /** @class */ (function () {
        function BaseComponent() {
        }
        return BaseComponent;
    }());

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/components/grid/grid.component.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    pdfMake.vfs = pdfFonts.pdfMake.vfs;
    var GridComponent = /** @class */ (function (_super) {
        tslib.__extends(GridComponent, _super);
        function GridComponent(gridService, commonServiceEvent, resizeService, config, changeDetecorRef) {
            var _this = _super.call(this) || this;
            _this.gridService = gridService;
            _this.commonServiceEvent = commonServiceEvent;
            _this.resizeService = resizeService;
            _this.config = config;
            _this.changeDetecorRef = changeDetecorRef;
            _this.page = 1;
            _this.frameworkComponents = { cellRenderer: CellrenderComponent, simplecellClickRenderer: SimplecellclickComponent };
            _this.components = { simpleCellRenderer: SimpleCellRenderer };
            _this.showmenu = false;
            _this.toggle = immutable.Map({});
            _this.additionalParams = { gridId: '', totalCount: -1, pageSize: 0 };
            _this.checked = true;
            _this.paginationActions = ['prev', 'next', 'first', 'last'];
            _this.visibilitySelected = [];
            _this.actionSelected = '';
            _this.gridActionOptions = gridaction;
            _this.gridColumnModalOpen = false;
            _this.gridColumnModalVisibilityOpen = false;
            _this.gridAction = Action;
            _this.pdfMake = pdfMake;
            _this.searchBoxWidth = 0;
            _this.paginatorWidth = 350;
            _this.displayPanel = true;
            _this.hideGridSection = false;
            _this.pagingAction = PagingAction;
            _this.searchCriteria = new Array();
            _this.gridReqURL = '';
            _this.allowPaging = false;
            _this.allowServerSideFilter = false;
            _this.allowCleintSideFilter = false;
            _this.allowServerSideSort = false;
            _this.allowClientSideSort = false;
            _this.allowRowSelection = false;
            _this.rowSelection = RowSelectionType.SINGLE;
            _this.width = 0;
            _this.label = '';
            _this.sharedParameter = '';
            _this.node = '';
            // tslint:disable-next-line: no-output-rename
            _this.gridEvent = new core.EventEmitter();
            _this.inputValue = '';
            _this.searchChange = (/**
             * @param {?} action
             * @return {?}
             */
            function (action) {
                switch (action) {
                    case EAction.FOCUS:
                        _this.calcStyle(false);
                        break;
                    default:
                        break;
                }
            });
            _this.openPanel = (/**
             * @return {?}
             */
            function () {
                _this.calcStyle(true);
            });
            _this.saveState = (/**
             * @return {?}
             */
            function () {
                /** @type {?} */
                var columnState = _this.gridColumnApi.getColumnState();
                /** @type {?} */
                var sortState = _this.gridApi.getSortModel();
                /** @type {?} */
                var originalColumnState = _this.gridOptions.columnDefs;
                /** @type {?} */
                var colDef = immutable.List([]);
                colDef = buildColumnState(originalColumnState, columnState, sortState);
                _this.gridService.saveState(colDef.toArray(), _this.gridId).subscribe((/**
                 * @param {?} response
                 * @return {?}
                 */
                function (response) {
                    console.log(response);
                }));
                _this.gridColumnApi.setColumnState(colDef);
                _this.gridColumnModalVisibilityOpen = false;
                _this.gridColumnModalOpen = false;
            });
            _this.restorestate = (/**
             * @return {?}
             */
            function () {
                _this.gridService.restoreState(_this.gridId).subscribe((/**
                 * @param {?} response
                 * @return {?}
                 */
                function (response) {
                    /** @type {?} */
                    var gridContextMenu = immutable.Map(JSON.parse(response));
                    _this.gridOptions.columnDefs = JSON.parse(response).columns;
                    _this.gridColumnApi.setColumnState(JSON.parse(response).columns);
                    _this.changeDetecorRef.markForCheck();
                }));
            });
            _this.onHeaderChange = (/**
             * @param {?} column
             * @return {?}
             */
            function (column) {
                /** @type {?} */
                var col = _this.gridOptions.columnApi.getColumn(column.colId);
                // obtain the column definition from the column
                /** @type {?} */
                var colDef = col.getColDef();
                // update the header name
                colDef.headerName = column.headerName;
                // the column is now updated. to reflect the header change, get the grid refresh the header
                _this.gridOptions.api.refreshHeader();
            });
            _this.pagingCall = (/**
             * @param {?} pageNumber
             * @param {?} action
             * @return {?}
             */
            function (pageNumber, action) {
                /** @type {?} */
                var recordFetchLink = {
                    url: '',
                    methodtype: EMethod.GET
                };
                switch (action) {
                    case _this.pagingAction.First:
                        recordFetchLink.url = _this.links.first.href;
                        break;
                    case _this.pagingAction.Next:
                        recordFetchLink.url = _this.links.next.href;
                        break;
                    case _this.pagingAction.Prev:
                        recordFetchLink.url = _this.links.prev.href;
                        break;
                    case _this.pagingAction.Last:
                        recordFetchLink.url = _this.links.last.href;
                        break;
                    default:
                        break;
                }
                if (recordFetchLink.url === null) {
                    return;
                }
                _this.page = pageNumber;
                _this.nextRecord(recordFetchLink, pageNumber);
            });
            _this.searchCall = (/**
             * @param {?} searchCriteria
             * @return {?}
             */
            function (searchCriteria) {
                if (_this.allowCleintSideFilter) {
                    _this.gridOptions.api.setFilterModel(null);
                    searchCriteria.forEach((/**
                     * @param {?} col
                     * @return {?}
                     */
                    function (col) {
                        /** @type {?} */
                        var filterInstance = _this.gridApi.getFilterInstance(col.field);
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
                    _this.gridApi.onFilterChanged();
                }
                else if (_this.allowServerSideFilter) {
                    _this.searchCriteria = tslib.__spread(searchCriteria);
                    /** @type {?} */
                    var parmsQueryReq_1 = new http.HttpParams();
                    /** @type {?} */
                    var initialQueryKeys = _this.gridRequest.params ? _this.gridRequest.params.keys() : [];
                    initialQueryKeys.forEach((/**
                     * @param {?} key
                     * @return {?}
                     */
                    function (key) {
                        if (key.indexOf('_sort') < 0) {
                            parmsQueryReq_1 = parmsQueryReq_1.append(key, _this.gridRequest.params.get(key));
                        }
                    }));
                    if (searchCriteria.length > 0) {
                        searchCriteria.forEach((/**
                         * @param {?} filter
                         * @return {?}
                         */
                        function (filter) {
                            if (parmsQueryReq_1.has(filter.field)) {
                                parmsQueryReq_1 = parmsQueryReq_1.delete(filter.field);
                            }
                            parmsQueryReq_1 = parmsQueryReq_1.set(filter.field, filter.value);
                        }));
                    }
                    /** @type {?} */
                    var sortinManager = _this.gridApi.getSortModel();
                    if (sortinManager !== null && sortinManager.length > 0) {
                        if (parmsQueryReq_1.has('_sort')) {
                            parmsQueryReq_1.delete('_sort');
                        }
                        parmsQueryReq_1 = parmsQueryReq_1.append('_sort', (sortinManager[0].sort === 'desc' ? '-' : '') + sortinManager[0].colId);
                    }
                    if (parmsQueryReq_1.has('_start')) {
                        parmsQueryReq_1.delete('_start');
                    }
                    parmsQueryReq_1 = parmsQueryReq_1.set('_start', '1');
                    _this.page = 1;
                    _this.gridRequest.url = _this.gridReqURL;
                    _this.gridUpdateRequestCall(_this.gridRequest, parmsQueryReq_1);
                    _this.searchCriteria = tslib.__spread(searchCriteria);
                }
            });
            _this.visibilityChange = (/**
             * @param {?} fields
             * @return {?}
             */
            function (fields) {
                _this.columnVisibiltyOptions.forEach((/**
                 * @param {?} field
                 * @return {?}
                 */
                function (field) {
                    _this.gridColumnApi.setColumnVisible(field.value, !(fields.indexOf(field.value) < 0));
                }));
            });
            _this.gridActionChange = (/**
             * @param {?} action
             * @return {?}
             */
            function (action) {
                // tslint:disable-next-line: radix
                switch (parseInt(action)) {
                    case Action.SAVE:
                        _this.saveState();
                        break;
                    case Action.REFRESH:
                        _this.gridApi.setSortModel(null);
                        _this.searchCriteria = new Array();
                        _this.searchComp.removeAll();
                        _this.filterQuery = new http.HttpParams();
                        /** @type {?} */
                        var queryKeys = _this.gridRequest.params ? _this.gridRequest.params.keys() : [];
                        if (queryKeys.length > 0) {
                            queryKeys.forEach((/**
                             * @param {?} key
                             * @return {?}
                             */
                            function (key) {
                                /** @type {?} */
                                var value = _this.gridRequest.params ? _this.gridRequest.params.get(key) : null;
                                _this.filterQuery = _this.filterQuery.set(key, value);
                            }));
                        }
                        _this.filterQuery = _this.filterQuery.set('_start', '1');
                        _this.page = 1;
                        _this.gridRequestCall(_this.gridRequest, _this.filterQuery);
                        /** @type {?} */
                        var arg = {
                            eventtype: EventType.RELOAD
                        };
                        _this.gridEvent.emit(arg);
                        break;
                    case Action.EXCEL:
                        // const params = { processCellCallback: exportToColumn };
                        // this.gridApi.exportDataAsCsv(params);
                        _this.exportXLSX();
                        break;
                    case Action.PDF:
                        ////this.generatePdf();
                        _this.pdfExport();
                        break;
                    case Action.RESTORE:
                        _this.restorestate();
                        break;
                    case Action.EDIT:
                        _this.gridColumnModalOpen = true;
                        break;
                    case Action.VISIBILTY:
                        _this.gridColumnModalVisibilityOpen = true;
                        break;
                    default:
                        break;
                }
                _this.actionSelected = '';
            });
            _this.exportXLSX = (/**
             * @return {?}
             */
            function () {
                /** @type {?} */
                var data = [
                    [] // header row
                ];
                /** @type {?} */
                var rows = _this.gridOptions.rowData;
                /** @type {?} */
                var sheet = {};
                /** @type {?} */
                var j = 0;
                /** @type {?} */
                var columns = _this.gridOptions.columnDefs;
                /** @type {?} */
                var leftCol = [];
                /** @type {?} */
                var midCol = [];
                /** @type {?} */
                var rightCol = [];
                columns.forEach((/**
                 * @param {?} col
                 * @return {?}
                 */
                function (col) {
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
                var fin = leftCol.concat(midCol).concat(rightCol);
                fin.forEach((/**
                 * @param {?} col
                 * @param {?} i
                 * @return {?}
                 */
                function (col, i) {
                    // hide column header in export
                    /** @type {?} */
                    var showColHeader = true;
                    if (col.exportToCol != null
                        && col.exportToCol !== '' && col.exportToCol === false) {
                        showColHeader = false;
                    }
                    if (col.headerName) {
                        if (!col.hide && col.headerName !== '') {
                            /** @type {?} */
                            var loc = xlsx.utils.encode_cell({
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
                var endLoc;
                rows.forEach((/**
                 * @param {?} row
                 * @param {?} ri
                 * @return {?}
                 */
                function (row, ri) {
                    ri += 1;
                    /** @type {?} */
                    var ci = 0;
                    fin.forEach((/**
                     * @param {?} col
                     * @return {?}
                     */
                    function (col) {
                        if (col.field !== 'selectionRowHeaderCol') {
                            // hide column from export to excel
                            /** @type {?} */
                            var showCol = true;
                            if (col.exportToCol != null &&
                                col.exportToCol !== ''
                                && col.exportToCol === false) {
                                showCol = false;
                            }
                            if (showCol && !col.hide) {
                                /** @type {?} */
                                var loc = xlsx.utils.encode_cell({
                                    r: ri,
                                    c: ci
                                });
                                if (col.exportToCol != null &&
                                    col.exportToCol !== '' &&
                                    col.exportToCol.length > 0) {
                                    /** @type {?} */
                                    var val_1 = '';
                                    col.exportToCol.forEach(col.exportToCol, (/**
                                     * @param {?} item
                                     * @return {?}
                                     */
                                    function (item) {
                                        // val += row.entity[item.col];
                                        val_1 += (row.entity[item.col]
                                            && row.entity[item.col] != null) ? row.entity[item.col] + ' ' : '';
                                    }));
                                    sheet[loc] = {
                                        v: val_1,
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
                var aaa = 'A1';
                sheet['!ref'] = xlsx.utils.encode_range({
                    s: aaa,
                    e: endLoc
                });
                /** @type {?} */
                var workbook = {
                    SheetNames: ['Sheet1'],
                    Sheets: {
                        Sheet1: sheet
                    }
                };
                /** @type {?} */
                var wopts = {};
                /** @type {?} */
                var wbout = xlsx.write(workbook, {
                    bookType: 'xlsx',
                    bookSST: false,
                    type: 'binary'
                });
                fileSaver.saveAs(new Blob([s2ab(wbout)], {
                    type: ''
                }), _this.gridId + '.xlsx');
                /**
                 * @param {?} s
                 * @return {?}
                 */
                function s2ab(s) {
                    /** @type {?} */
                    var buf = new ArrayBuffer(s.length);
                    /** @type {?} */
                    var view = new Uint8Array(buf);
                    for (var i = 0; i != s.length; ++i)
                        view[i] = s.charCodeAt(i) & 0xFF;
                    return buf;
                }
            });
            // gridColumnModalClose = () => {
            // }
            _this.gridColumnModalClose = (/**
             * @return {?}
             */
            function () {
                _this.gridColumnModalOpen = !_this.gridColumnModalOpen;
            });
            _this.gridColumnModalVisibilityClose = (/**
             * @return {?}
             */
            function () {
                _this.gridColumnModalVisibilityOpen = !_this.gridColumnModalVisibilityOpen;
            });
            _this.pdfExport = (/**
             * @return {?}
             */
            function () {
                /** @type {?} */
                var exportColumnHeaders = _this.getColumnHeaders();
                /** @type {?} */
                var exportData = _this.getData(exportColumnHeaders);
                /** @type {?} */
                var docDefinition = _this.prepareAsPdf(exportColumnHeaders, exportData);
                /** @type {?} */
                var isIEOrEdge = /msie\s|trident\/|edge\//i.test(window.navigator.userAgent);
                if (isIEOrEdge) {
                    _this.downloadPDF(_this.label, docDefinition);
                }
                else {
                    pdfMake.createPdf(docDefinition).open();
                }
            });
            _this.downloadPDF = (/**
             * @param {?} fileName
             * @param {?} docDefinition
             * @return {?}
             */
            function (fileName, docDefinition) {
                /** @type {?} */
                var D = document;
                /** @type {?} */
                var a = D.createElement('a');
                /** @type {?} */
                var strMimeType = 'application/octet-stream;charset=utf-8';
                /** @type {?} */
                var rawFile;
                /** @type {?} */
                var ieVersion;
                ieVersion = /*@cc_on!@*/ false || !!document['documentMode'];
                /** @type {?} */
                var doc = pdfMake.createPdf(docDefinition);
                /** @type {?} */
                var blob;
                doc.getBuffer((/**
                 * @param {?} buffer
                 * @return {?}
                 */
                function (buffer) {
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
                        var frame = D.createElement('iframe');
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
            _this.getColumnHeaders = (/**
             * @return {?}
             */
            function () {
                /** @type {?} */
                var headers = [];
                _this.gridOptions.columnDefs.forEach((/**
                 * @param {?} gridCol
                 * @param {?} index
                 * @return {?}
                 */
                function (gridCol, index) {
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
            _this.getData = (/**
             * @param {?} columnHeader
             * @return {?}
             */
            function (columnHeader) {
                /** @type {?} */
                var data = [];
                _this.gridOptions.rowData.forEach((/**
                 * @param {?} row
                 * @param {?} index
                 * @return {?}
                 */
                function (row, index) {
                    if (row.exporterEnableExporting !== false) {
                        /** @type {?} */
                        var extractedRow_1 = [];
                        columnHeader.forEach((/**
                         * @param {?} gridCol
                         * @param {?} index
                         * @return {?}
                         */
                        function (gridCol, index) {
                            /** @type {?} */
                            var cellValue = row[gridCol.name];
                            /** @type {?} */
                            var extractedField = {
                                value: _this.exporterFieldCallback(row, gridCol, cellValue)
                            };
                            extractedRow_1.push(extractedField);
                        }));
                        data.push(extractedRow_1);
                    }
                }));
                return data;
            });
            _this.formatRowAsPdf = (/**
             * @return {?}
             */
            function () {
                return (/**
                 * @param {?} row
                 * @return {?}
                 */
                function (row) {
                    return row.map(_this.formatFieldAsPdfString);
                });
            });
            _this.prepareAsPdf = (/**
             * @param {?} exportColumnHeaders
             * @param {?} exportData
             * @return {?}
             */
            function (exportColumnHeaders, exportData) {
                /** @type {?} */
                var headerWidths = _this.calculatePdfHeaderWidths(exportColumnHeaders);
                /** @type {?} */
                var headerColumns = exportColumnHeaders.map((/**
                 * @param {?} header
                 * @return {?}
                 */
                function (header) {
                    return { text: header.headerName === undefined ? header.displayName : header.headerName, style: 'tableHeader' };
                }));
                /** @type {?} */
                var stringData = exportData.map(_this.formatRowAsPdf());
                /** @type {?} */
                var allData = [headerColumns].concat(stringData);
                /** @type {?} */
                var docDefinition = {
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
                    text: _this.label,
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
            _this.calculatePdfHeaderWidths = (/**
             * @param {?} exportHeaders
             * @return {?}
             */
            function (exportHeaders) {
                /** @type {?} */
                var baseGridWidth = 0;
                exportHeaders.forEach((/**
                 * @param {?} value
                 * @return {?}
                 */
                function (value) {
                    if (typeof (value.width) === 'number') {
                        baseGridWidth += value.width;
                    }
                }));
                /** @type {?} */
                var extraColumns = 0;
                exportHeaders.forEach((/**
                 * @param {?} value
                 * @return {?}
                 */
                function (value) {
                    if (value.width === '*') {
                        extraColumns += 100;
                    }
                    if (typeof (value.width) === 'string' && value.width.match(/(\d)*%/)) {
                        // tslint:disable-next-line: radix
                        /** @type {?} */
                        var percent = parseInt(value.width.match(/(\d)*%/)[0]);
                        value.width = baseGridWidth * percent / 100;
                        extraColumns += value.width;
                    }
                }));
                /** @type {?} */
                var gridWidth = baseGridWidth + extraColumns;
                return exportHeaders.map((/**
                 * @param {?} header
                 * @return {?}
                 */
                function (header) {
                    return header.width === '*' ? header.width : header.width *
                        675 / gridWidth;
                }));
            });
            _this.exporterFieldCallback = (/**
             * @param {?} row
             * @param {?} col
             * @param {?} value
             * @return {?}
             */
            function (row, col, value) {
                if (col.exportToCol && col.exportToCol !== null
                    && col.exportToCol !== '') {
                    /** @type {?} */
                    var val_2 = '';
                    col.exportToCol.forEach((/**
                     * @param {?} item
                     * @return {?}
                     */
                    function (item) {
                        val_2 += row[item.col] ? row[item.col] + ' ' : '';
                    }));
                    value = val_2.trim();
                }
                return value;
            });
            _this.formatFieldAsPdfString = (/**
             * @param {?} field
             * @return {?}
             */
            function (field) {
                /** @type {?} */
                var returnVal;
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
            _this.gridUpdateRequestCall = (/**
             * @param {?} request
             * @param {?=} filterQuery
             * @return {?}
             */
            function (request, filterQuery) {
                _this.gridRequestCall(request, filterQuery);
            });
            _this.gridRequestCall = (/**
             * @param {?} gridRequest
             * @param {?} filterQuery
             * @return {?}
             */
            function (gridRequest, filterQuery) {
                _this.watcherSubscription = _this.gridService.getData(gridRequest, filterQuery, _this.gridRequest.headers).subscribe((/**
                 * @param {?} response
                 * @return {?}
                 */
                function (response) {
                    _this.gridOptions.rowData = response._embedded[_this.node];
                    ///this.gridId = response.additionalParams['gridId'];
                    if (response._links !== null &&
                        response._links !== undefined &&
                        response._links.self !== null &&
                        response._links.self !== undefined) {
                        /** @type {?} */
                        var parmValue = getURLParameter(response._links.self.href, '_num');
                        _this.additionalParams.pageSize = parseInt(parmValue);
                        /** @type {?} */
                        var parmValueTotal = getURLParameter(response._links.self.href, '_count');
                        _this.additionalParams.totalCount = parseInt(parmValueTotal);
                    }
                    else {
                        _this.additionalParams.pageSize = response.count;
                    }
                    _this.links = response._links;
                    _this.gridOptions.api.setRowData(_this.gridOptions.rowData);
                    /// this.additionalParams = response.additionalParams;
                    ///this.commonServiceEvent.gridAdditonalParams(this.gridId, response.additionalParams);
                    _this.changeDetecorRef.markForCheck();
                    if (_this.gridApi.api && _this.gridApi.api.sizeColumnsToFit) {
                        _this.gridApi.api.sizeColumnsToFit();
                    }
                    setTimeout((/**
                     * @return {?}
                     */
                    function () {
                        _this.gridApi.api.resetRowHeights();
                    }), 500);
                    _this.watcherSubscription.unsubscribe();
                }));
            });
            _this.nextRecord = (/**
             * @param {?} pageRequest
             * @param {?} pageNumber
             * @return {?}
             */
            function (pageRequest, pageNumber) {
                _this.gridUpdateRequestCall(pageRequest);
            });
            _this.calcStyle = (/**
             * @param {?=} displayPanelV
             * @return {?}
             */
            function (displayPanelV) {
                if (displayPanelV === void 0) { displayPanelV = true; }
                if (_this.width === 0) {
                    _this.width = _this.field.nativeElement.clientWidth;
                }
                /** @type {?} */
                var widthLeft = _this.width - _this.paginatorWidth;
                if (widthLeft < 400) {
                    if (!displayPanelV) {
                        _this.searchBoxWidth = _this.width - 100;
                    }
                    else {
                        _this.searchBoxWidth = 350;
                    }
                    _this.displayPanel = displayPanelV;
                }
                else {
                    _this.searchBoxWidth = widthLeft - 40;
                }
            });
            _this.gridEventCall = (/**
             * @param {?} colDef
             * @param {?} data
             * @param {?} eventType
             * @return {?}
             */
            function (colDef, data, eventType) {
                /** @type {?} */
                var arg = {
                    cell: colDef,
                    data: data,
                    eventtype: EventType.CLICK
                };
                _this.gridEvent.emit(arg);
            });
            return _this;
        }
        /**
         * @return {?}
         */
        GridComponent.prototype.ngOnInit = /**
         * @return {?}
         */
        function () {
            var _this = this;
            this.gridReqURL = this.gridRequest.url;
            // this.gridReqParams = this.gridRequest.params;
            this.globalResource = this.config.configservice.Resource;
            this.resizeService.onResize$
                .pipe(operators.delay(0))
                .subscribe((/**
             * @param {?} x
             * @return {?}
             */
            function (x) {
                if (x > 2) {
                    _this.hideGridSection = false;
                }
                else {
                    _this.hideGridSection = true;
                }
            }));
            this.gridOptions = this.commonServiceEvent.loadGridOptions(this);
            this.gridService.getState(this.gridStateRequest).subscribe((/**
             * @param {?} response
             * @return {?}
             */
            function (response) {
                _this.gridOptions.columnDefs = JSON.parse(response).columns;
                _this.columnVisibiltyOptions =
                    _this.processColumnVisibiltyState(_this.gridOptions.columnDefs);
                if (_this.gridOptions.rowData.length > 0) {
                    _this.gridOptions.api.setColumnDefs(_this.gridOptions.columnDefs);
                }
            }));
            this.gridService.getResource(this.respourceAPI).subscribe((/**
             * @param {?} resource
             * @return {?}
             */
            function (resource) {
                _this.resource = resource;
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
            function (gridRequestEvent) {
                switch (gridRequestEvent.eventtype) {
                    case EventType.RELOAD:
                        _this.gridRequestCall(gridRequestEvent.gridConfiguration, gridRequestEvent.gridConfiguration.params);
                        break;
                    default:
                        break;
                }
            }));
        };
        /**
         * @return {?}
         */
        GridComponent.prototype.ngOnDestroy = /**
         * @return {?}
         */
        function () {
            this.filterQuery = null;
            this.gridRequest = null;
        };
        /**
         * @return {?}
         */
        GridComponent.prototype.onScroll = /**
         * @return {?}
         */
        function () {
            console.log('scrolled!!');
        };
        /**
         * @return {?}
         */
        GridComponent.prototype.ngAfterViewInit = /**
         * @return {?}
         */
        function () {
            this.calcStyle();
            console.log(this.field);
        };
        /**
         * @param {?} params
         * @return {?}
         */
        GridComponent.prototype.onGridReady = /**
         * @param {?} params
         * @return {?}
         */
        function (params) {
            var _this = this;
            this.gridApi = params.api;
            this.gridColumnApi = params.columnApi;
            this.gridService.getData(this.gridRequest, this.gridRequest.params, this.gridRequest.headers).subscribe((/**
             * @param {?} response
             * @return {?}
             */
            function (response) {
                _this.commonServiceEvent.gridSelectedRows = immutable.List([]);
                _this.gridOptions.api.setColumnDefs(_this.gridOptions.columnDefs);
                _this.gridOptions.rowData = response._embedded[_this.node];
                _this.gridOptions.api.setRowData(_this.gridOptions.rowData);
                if (response._links !== null &&
                    response._links !== undefined &&
                    response._links.self !== null &&
                    response._links.self !== undefined) {
                    /** @type {?} */
                    var parmValue = getURLParameter(response._links.self.href, '_num');
                    _this.additionalParams.pageSize = parseInt(parmValue);
                    /** @type {?} */
                    var parmValueTotal = getURLParameter(response._links.self.href, '_count');
                    _this.additionalParams.totalCount = parseInt(parmValueTotal);
                }
                else {
                    _this.additionalParams.pageSize = response.count;
                }
                _this.links = response._links;
                //// this.commonServiceEvent.gridAdditonalParams(this.gridId, response.additionalParams);
                _this.changeDetecorRef.markForCheck();
                if (_this.sharedParameter && response[_this.sharedParameter]) {
                    _this.label = (response[_this.sharedParameter].label) ?
                        response[_this.sharedParameter].label : _this.label;
                }
                if (params.api && params.api.sizeColumnsToFit) {
                    params.api.sizeColumnsToFit();
                }
                setTimeout((/**
                 * @return {?}
                 */
                function () {
                    params.api.resetRowHeights();
                }), 500);
            }));
        };
        /**
         * @param {?} column
         * @return {?}
         */
        GridComponent.prototype.columnSelection = /**
         * @param {?} column
         * @return {?}
         */
        function (column) {
            this.gridColumnApi.setColumnVisible(column.field, column.hide);
            column.hide = !column.hide;
        };
        /**
         * @param {?} params
         * @return {?}
         */
        GridComponent.prototype.onFirstDataRendered = /**
         * @param {?} params
         * @return {?}
         */
        function (params) {
            if (params.api && params.api.sizeColumnsToFit) {
                params.api.sizeColumnsToFit();
            }
        };
        /**
         * @param {?} event
         * @return {?}
         */
        GridComponent.prototype.onSelectionChanged = /**
         * @param {?} event
         * @return {?}
         */
        function (event) {
            /** @type {?} */
            var row = event.api.getSelectedNodes();
            this.commonServiceEvent.gridSelectedRow(row);
            /** @type {?} */
            var arg = {
                eventtype: EventType.SELECTION
            };
            this.gridEvent.emit(arg);
        };
        /**
         * @param {?} column
         * @param {?} key
         * @return {?}
         */
        GridComponent.prototype.pinSelection = /**
         * @param {?} column
         * @param {?} key
         * @return {?}
         */
        function (column, key) {
            this.gridColumnApi.setColumnPinned(column.field, key);
            column.pinned = key;
        };
        /**
         * @param {?} parms
         * @return {?}
         */
        GridComponent.prototype.onFilterChanged = /**
         * @param {?} parms
         * @return {?}
         */
        function (parms) {
            var _this = this;
            if (!this.allowServerSideFilter) {
                return;
            }
            /** @type {?} */
            var filterManager = parms.api.filterManager.allFilters;
            /** @type {?} */
            var columns = Object.keys(filterManager);
            /** @type {?} */
            var filterQuery = new http.HttpParams();
            if (columns.length > 0) {
                // tslint:disable-next-line: prefer-for-of
                /** @type {?} */
                var queryKeys = this.gridRequest.params ? this.gridRequest.params.keys() : [];
                queryKeys.forEach((/**
                 * @param {?} key
                 * @return {?}
                 */
                function (key) {
                    /** @type {?} */
                    var value = _this.gridRequest.params ? _this.gridRequest.params.get(key) : null;
                    if (value === undefined || value == null) {
                        value = _this.filterQuery.get(key);
                    }
                    filterQuery = filterQuery.append(key, value);
                }));
                for (var i = 0; i < columns.length; i++) {
                    /** @type {?} */
                    var filterVal = filterManager[columns[i]].filterPromise.resolution.getModel();
                    if (filterVal && filterVal.filter && filterVal.filter !== '') {
                        filterQuery = filterQuery.append(columns[i], filterVal.filter);
                    }
                }
                this.gridUpdateRequestCall(this.gridRequest, this.gridRequest.params);
            }
        };
        /**
         * @param {?} parms
         * @return {?}
         */
        GridComponent.prototype.onFilterModified = /**
         * @param {?} parms
         * @return {?}
         */
        function (parms) {
        };
        /**
         * @param {?} event
         * @return {?}
         */
        GridComponent.prototype.onColumnResized = /**
         * @param {?} event
         * @return {?}
         */
        function (event) {
            if (event.finished) {
                this.gridApi.resetRowHeights();
            }
        };
        /**
         * @param {?} parms
         * @return {?}
         */
        GridComponent.prototype.onSortChanged = /**
         * @param {?} parms
         * @return {?}
         */
        function (parms) {
            var _this = this;
            if (!this.allowServerSideSort) {
                return;
            }
            /** @type {?} */
            var sortinManager = parms.api.getSortModel();
            if (sortinManager.length > 0) {
                /** @type {?} */
                var parmsQueryReq_2 = new http.HttpParams();
                parmsQueryReq_2 = parmsQueryReq_2.append('_sort', (sortinManager[0].sort === 'desc' ? '-' : '') + sortinManager[0].colId);
                /** @type {?} */
                var initialQueryKeys = this.gridRequest.params ? this.gridRequest.params.keys() : [];
                // // const filterQueryKeys = this.filterQuery ? this.filterQuery.keys() : [];
                initialQueryKeys.forEach((/**
                 * @param {?} key
                 * @return {?}
                 */
                function (key) {
                    if (key.indexOf('_sort') < 0) {
                        parmsQueryReq_2 = parmsQueryReq_2.append(key, _this.gridRequest.params.get(key));
                    }
                }));
                if (this.searchCriteria.length > 0) {
                    this.searchCriteria.forEach((/**
                     * @param {?} filter
                     * @return {?}
                     */
                    function (filter) {
                        if (parmsQueryReq_2.has(filter.field)) {
                            parmsQueryReq_2 = parmsQueryReq_2.delete(filter.field);
                        }
                        parmsQueryReq_2 = parmsQueryReq_2.set(filter.field, filter.value);
                    }));
                }
                if (parmsQueryReq_2.has('_start')) {
                    parmsQueryReq_2.delete('_start');
                }
                parmsQueryReq_2 = parmsQueryReq_2.set('_start', (((this.page - 1) * this.additionalParams.pageSize) + 1).toString());
                this.gridUpdateRequestCall(this.gridRequest, parmsQueryReq_2);
            }
        };
        /**
         * @param {?} colDef
         * @return {?}
         */
        GridComponent.prototype.processColumnVisibiltyState = /**
         * @param {?} colDef
         * @return {?}
         */
        function (colDef) {
            var _this = this;
            /** @type {?} */
            var options = [];
            colDef.forEach((/**
             * @param {?} col
             * @return {?}
             */
            function (col) {
                /** @type {?} */
                var option = { value: '' };
                option.value = col.field,
                    option.label = col.headerName;
                if (!col.hide) {
                    _this.visibilitySelected.push(col.field);
                }
                options.push(option);
            }));
            return options;
        };
        /**
         * @return {?}
         */
        GridComponent.prototype.generatePdf = /**
         * @return {?}
         */
        function () {
            /** @type {?} */
            var keysArray = [];
            this.gridOptions.columnDefs.forEach((/**
             * @param {?} column
             * @return {?}
             */
            function (column) {
                keysArray.push(column['field']);
            }));
            /** @type {?} */
            var documentDefinition = {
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
            for (var i = 0; i < this.gridOptions.rowData.length; i++) {
                /** @type {?} */
                var row = [];
                for (var j = 0; j < keysArray.length; j++) {
                    /** @type {?} */
                    var key = keysArray[j];
                    row.push(this.gridOptions.rowData[i][key]);
                }
                documentDefinition.content[0].table.body.push(row);
            }
            //const documentDefinition = { content: 'This is an sample PDF printed with pdfMake' };
            /** @type {?} */
            var tableLayouts = {
                exampleLayout: {
                    hLineWidth: (/**
                     * @param {?} i
                     * @param {?} node
                     * @return {?}
                     */
                    function (i, node) {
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
                    function (i, node) {
                        return (i === 0 || i === node.table.widths.length) ? 2 : 1;
                    }),
                    hLineColor: (/**
                     * @param {?} i
                     * @param {?} node
                     * @return {?}
                     */
                    function (i, node) {
                        return (i === 0 || i === node.table.body.length) ? 'black' : 'gray';
                    }),
                    paddingLeft: (/**
                     * @param {?} i
                     * @param {?} node
                     * @return {?}
                     */
                    function (i, node) {
                        return (i === 0 || i === node.table.widths.length) ? 'black' : 'gray';
                    }),
                    paddingRight: (/**
                     * @param {?} i
                     * @param {?} node
                     * @return {?}
                     */
                    function (i, node) {
                        return (i === node.table.widths.length - 1) ? 0 : 8;
                    })
                }
            };
            this.pdfMake.createPdf(documentDefinition, tableLayouts).open();
        };
        GridComponent.decorators = [
            { type: core.Component, args: [{
                        selector: 'dxc-claims-grid',
                        template: "<div class=\"row mb-4 grid-margin\">\r\n  <div class=\"col-12 mb-4\">\r\n    <div class=\"card\">\r\n      <div class=\"card-body grid-card-body\">\r\n        <div class=\"paginator-container\" #assuregrid>\r\n          <div className=\"test-case\" id=\"fillParent-size\" class=\"outer-div\">\r\n            <dxc-box size=\"fillParent\" margin=\"\" padding=\"\">\r\n              <div class=\"w-50 pt-1 pb-1 ml-1\">\r\n                <dxc-claims-search #searchcomp [widthcontent]=\"searchBoxWidth\" [filterList]=\"gridOptions?.columnDefs\"\r\n                  (resultSet)=\"searchCall($event)\" (searchEvent)=\"searchChange($event)\">\r\n                </dxc-claims-search>\r\n              </div>\r\n              <div class=\"w-50 pt-2 pb-2\">\r\n                <dxc-claims-paginator *ngIf=\"allowPaging && displayPanel\" [totalItems]=\"additionalParams.totalCount\"\r\n                  [itemsPerPage]=\"additionalParams.pageSize\" [currentPage]=\"page\"\r\n                  (nextFunction)=\"pagingCall($event,  pagingAction.Next)\"\r\n                  (prevFunction)=\"pagingCall($event, pagingAction.Prev)\"\r\n                  (firstFunction)=\"pagingCall($event,  pagingAction.First)\"\r\n                  (lastFunction)=\"pagingCall($event,  pagingAction.Last)\" [paginationActions]=\"paginationActions\" class=\"float-right pt-2\">\r\n                </dxc-claims-paginator>\r\n\r\n              </div>\r\n              <div [hidden]=\"!displayPanel\" role=\"refresh\" class=\"pt-3 pb-3\">\r\n                <dxc-claims-button id=\"gridrefresh\" [title]=\"globalResource.tltrefresh\" iconname=\"refresh\"\r\n                  [border]=\"false\" (onclick)=\"gridActionChange(gridAction.REFRESH)\"></dxc-claims-button>\r\n              </div>\r\n              <div [hidden]=\"!displayPanel\" role=\"setting\" class=\"pt-3 pb-3\">\r\n                <dxc-claims-button id=\"gridsetting\" [title]=\"globalResource['uxmdimenu.gridconfig']\"\r\n                  [matMenuTriggerFor]=\"gridaction\" iconname=\"settings\" [border]=\"false\"></dxc-claims-button>\r\n                <mat-menu #gridaction=\"matMenu\">\r\n                  <ng-container *ngFor=\"let action of gridActionOptions\">\r\n                    <ng-template *ngIf=\"action.triggerFor;then showBlock; else notShowBlock\">\r\n                    </ng-template>\r\n                    <ng-template #showBlock>\r\n                      <dxc-select (valueChange)=\"visibilityChange($event)\" [(value)]=\"visibilitySelected\"\r\n                        multiple=\"true\" size=\"small\" label=\"\" [options]=\"columnVisibiltyOptions\"></dxc-select>\r\n                    </ng-template>\r\n                    <ng-template #notShowBlock>\r\n                      <a href=\"javascript:void(0);\" target=\"_self\" mat-menu-item\r\n                        (click)=\"gridActionChange(action.value)\" *ngIf=\"!action.hide\" [attr.label]=\"globalResource[action.name]\r\n                      && globalResource[action.name] !== '' ?\r\n                      globalResource[action.name]: action.label\">\r\n                        <mat-icon aria-hidden=\"false\" aria-label=\"action.label\">{{action.iconName}}</mat-icon>\r\n                        <ng-container\r\n                          *ngIf=\"globalResource[action.name] && globalResource[action.name] !== ''; else noresource\">\r\n                          {{globalResource[action.name]}}\r\n                        </ng-container>\r\n                        <ng-template #noresource>\r\n                          {{action.label}}\r\n                        </ng-template>\r\n                      </a>\r\n                    </ng-template>\r\n                  </ng-container>\r\n                </mat-menu>\r\n              </div>\r\n              <div [hidden]=\"displayPanel\" class=\"btn-refresh-grid\">\r\n                <span (click)=\"openPanel()\">\r\n                  <a target=\"_self\">\r\n                    <span class=\"material-icons\">\r\n                      keyboard_backspace\r\n                    </span>\r\n                  </a>\r\n                </span>\r\n              </div>\r\n            </dxc-box>\r\n          </div>\r\n          <ag-grid-angular #agGrid style=\"max-height: calc(100vh - 370px); min-height: 200px; height: 240px;\"\r\n            id=\"myGrid\" class=\"ag-theme-balham ag-grid\" [gridOptions]=\"gridOptions\" (gridReady)=\"onGridReady($event)\"\r\n            (columnResized)=\"onColumnResized($event)\" (filterChanged)=\"onFilterChanged($event)\"\r\n            (sortChanged)=\"onSortChanged($event)\" (filterModified)=\"onFilterModified($event);\"\r\n            [frameworkComponents]=\"frameworkComponents\" [components]=\"components\"\r\n            (selectionChanged)=\"onSelectionChanged($event)\" [rowSelection]=\"rowSelection\"\r\n            [suppressRowClickSelection]=\"true\" [defaultColDef]=\"defaultColDef\"\r\n            (firstDataRendered)=\"onFirstDataRendered($event)\" [floatingFilter]=\"false\">\r\n          </ag-grid-angular>\r\n        </div>\r\n      </div>\r\n    </div>\r\n  </div>\r\n</div>\r\n\r\n<dxc-dialog *ngIf=\"gridColumnModalVisibilityOpen\" isCloseVisible=\"true\"\r\n  (onCloseClick)=\"gridColumnModalVisibilityClose()\">\r\n  <h3 matSubheader>{{resource?.columndisplaylabel}}</h3>\r\n  <mat-divider></mat-divider>\r\n  <span matTooltip=\"resource?.columndisplaysave\">\r\n    <a target=\"_self\" (click)=\"saveState()\">\r\n      <img matPrefix class=\"prefixElement image-icon\" src=\"../assets/images/save-black-36dp.svg\" />\r\n    </a>\r\n  </span>\r\n  <mat-list>\r\n    <mat-list-item *ngFor=\"let column of gridOptions.columnDefs\">\r\n      <mat-icon matListIcon>class</mat-icon>\r\n      <dxc-checkbox [(checked)]=\"!column.hide\" [label]=\"column.headerName\" labelPosition=\"after\"\r\n        (checkedChange)=\"columnSelection(column)\">\r\n      </dxc-checkbox>\r\n      <mat-label>{{column.headerName}}</mat-label>\r\n    </mat-list-item>\r\n  </mat-list>\r\n</dxc-dialog>\r\n\r\n<dxc-dialog *ngIf=\"gridColumnModalOpen\" isCloseVisible=\"true\" (onCloseClick)=\"gridColumnModalClose()\">\r\n  <h3 matSubheader>{{resource?.columneditlabel}}</h3>\r\n  <mat-divider></mat-divider>\r\n  <span matTooltip=\"resource?.columneditsave\">\r\n    <!-- <a target=\"_self\" (click)=\"saveState()\">\r\n      <img matPrefix class=\"prefixElement image-icon\" src=\"../assets/images/save-black-36dp.svg\" />\r\n    </a> -->\r\n    <dxc-claims-button iconname=\"save\" (onclick)=\"saveState()\"></dxc-claims-button>\r\n  </span>\r\n  <mat-list>\r\n    <mat-list-item *ngFor=\"let column of gridOptions.columnDefs\">\r\n      <mat-icon matListIcon>class</mat-icon>\r\n      <mat-form-field class=\"example-full-width\">\r\n        <mat-label>{{column.headerName}}</mat-label>\r\n        <input matInput placeholder=\"column.headerName\" [(ngModel)]=\"column.headerName\" (blur)=\"onHeaderChange(column)\">\r\n      </mat-form-field>\r\n    </mat-list-item>\r\n  </mat-list>\r\n</dxc-dialog>\r\n",
                        changeDetection: core.ChangeDetectionStrategy.OnPush,
                        styles: [".outer-div{background-color:#fff!important}.box-height{height:50px}.search-box{background-color:#617888!important;margin:2px}.paginator{float:right;position:absolute;right:4%}.bar-icon{display:-webkit-box;display:flex;float:right;height:50px;position:absolute;right:4%;top:3%}.bar-icon2{display:-webkit-box;display:flex;float:right;height:50px;position:absolute;right:2%;top:3%}.image-icon{display:block;margin-left:18px}dxc-paginator::ng-deep .paginator-container{display:-webkit-box;display:flex;height:50px;background-color:#d1d9e0!important}dxc-paginator::ng-deep .paginator-container button:disabled{background-color:transparent!important;opacity:.3!important}dxc-paginator::ng-deep .labels-container{display:-webkit-box;display:flex;width:100%;-webkit-box-pack:end;justify-content:flex-end;-webkit-box-align:center;align-items:center;margin:0 40px 0 20px;font-size:12px}dxc-paginator::ng-deep .mat-flat-button{padding:8px;min-width:calc(100% - 22px);border-radius:4px;width:100%;line-height:14px;font-size:8px;font-weight:500;white-space:normal;letter-spacing:1px}.search__container{padding-top:64px}.search__input{width:10%;padding:12px 24px;-webkit-transition:250ms ease-in-out;transition:transform 250ms ease-in-out;transition:250ms ease-in-out,_ 250ms ease-in-out;font-size:14px;line-height:18px;color:#575756;background-color:transparent;background-image:url(\"data:image/svg+xml;charset=utf8,%3Csvg xmlns='http://www.w3.org/2000/svg' width='24' height='24' viewBox='0 0 24 24'%3E%3Cpath d='M15.5 14h-.79l-.28-.27C15.41 12.59 16 11.11 16 9.5 16 5.91 13.09 3 9.5 3S3 5.91 3 9.5 5.91 16 9.5 16c1.61 0 3.09-.59 4.23-1.57l.27.28v.79l5 4.99L20.49 19l-4.99-5zm-6 0C7.01 14 5 11.99 5 9.5S7.01 5 9.5 5 14 7.01 14 9.5 11.99 14 9.5 14z'/%3E%3Cpath d='M0 0h24v24H0z' fill='none'/%3E%3C/svg%3E\");background-repeat:no-repeat;background-size:18px 18px;background-position:95% center;border:1px solid transparent;border-bottom:1px solid #575756;border-radius:0;-webkit-backface-visibility:hidden;backface-visibility:hidden;-webkit-transform-style:preserve-3d;transform-style:preserve-3d}.search__input:focus,.search__input:hover{width:90%;padding:12px 10px;border-radius:50px;border:1px solid #575756;border-bottom:1px solid #575756;background-position:100% center}.nameSearch{width:100%;font-size:13px;padding:7px 10px;-webkit-transition:.25s;transition:.25s;background:0 0;outline:initial!important;border-radius:15px;line-height:1;border:1px solid #8f8f8f;color:#3a3a3a;height:initial}.card{border:initial;background:#fff;border-radius:.75rem;box-shadow:0 1px 15px rgba(0,0,0,.04),0 1px 6px rgba(0,0,0,.04)}.buttonHover{background-color:rgba(60,64,67,.08);border-radius:50%;padding:8px;outline:0}.numbers{background-color:rgba(60,64,67,.08);border-radius:4px;height:36px;min-width:80px;outline:0}.grid-card-body{padding:0!important}.grid-margin{margin:0!important}.refreshicon{display:-webkit-box;display:flex;text-align:center;right:0;float:right;margin-top:10px;position:inherit}.settingicon{display:-webkit-box;display:flex;text-align:center;margin-right:15px;right:0;float:right;margin-top:10px;position:inherit}.btn-refresh-grid{display:-webkit-box;display:flex;text-align:center;margin-right:15px;margin-top:20px;position:inherit;z-index:999}"]
                    }] }
        ];
        /** @nocollapse */
        GridComponent.ctorParameters = function () { return [
            { type: GridService },
            { type: GridHelper },
            { type: ResizeService },
            { type: ConfigurationsetupService },
            { type: core.ChangeDetectorRef }
        ]; };
        GridComponent.propDecorators = {
            field: [{ type: core.ViewChild, args: ['assuregrid', { read: core.ElementRef, static: false },] }],
            searchComp: [{ type: core.ViewChild, args: ['searchcomp', { static: false },] }],
            gridId: [{ type: core.Input, args: ['gridid',] }],
            gridRequest: [{ type: core.Input, args: ['gridrequest',] }],
            respourceAPI: [{ type: core.Input, args: ['resource',] }],
            gridStateRequest: [{ type: core.Input, args: ['gridstaterequest',] }],
            allowPaging: [{ type: core.Input, args: ['paging',] }],
            allowServerSideFilter: [{ type: core.Input, args: ['serversidefilter',] }],
            allowCleintSideFilter: [{ type: core.Input, args: ['clientsidefilter',] }],
            allowServerSideSort: [{ type: core.Input, args: ['serversidesort',] }],
            allowClientSideSort: [{ type: core.Input, args: ['clientsidesort',] }],
            allowRowSelection: [{ type: core.Input, args: ['allowrowselection',] }],
            rowSelection: [{ type: core.Input, args: ['rowselection',] }],
            width: [{ type: core.Input, args: ['width',] }],
            label: [{ type: core.Input, args: ['label',] }],
            sharedParameter: [{ type: core.Input, args: ['sharedparameter',] }],
            node: [{ type: core.Input }],
            gridEvent: [{ type: core.Output, args: ['gridEvent',] }]
        };
        return GridComponent;
    }(BaseComponent));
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
        var eDiv = document.createElement('div');
        eDiv.innerHTML = '<span class="my-css-class"><b><a class="btn-simple">' + params.data[params.colDef.field] + '</a ></b></span>';
        /** @type {?} */
        var eButton = eDiv.querySelectorAll('.btn-simple')[0];
        eButton.addEventListener('click', (/**
         * @return {?}
         */
        function () {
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
        var colDef = immutable.List([]);
        var _loop_1 = function (i) {
            /** @type {?} */
            var column = originalColumnState.filter((/**
             * @param {?} x
             * @return {?}
             */
            function (x) { return x.field === columnState[i].colId; }))[0];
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
        };
        for (var i = 0; i < columnState.length; i++) {
            _loop_1(i);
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
            var val_3 = '';
            params.column.colDef.exportToCol.forEach((/**
             * @param {?} column
             * @return {?}
             */
            function (column) {
                val_3 += params.node.data[column.name] ? params.node.data[column.name] : '';
            }));
            return val_3;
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
        var displayedColumns = params.columnApi.getAllDisplayedColumns();
        /** @type {?} */
        var thisIsFirstColumn = displayedColumns[0] === params.column;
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
        var value = '';
        /** @type {?} */
        var urlparts = url.split('?');
        if (urlparts.length >= 2) {
            /** @type {?} */
            var prefix = encodeURIComponent(parameter) + '=';
            /** @type {?} */
            var pars = urlparts[1].split(/[&;]/g);
            for (var i = pars.length; i-- > 0;) {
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
    var PaginatorComponent = /** @class */ (function () {
        function PaginatorComponent(config) {
            this.config = config;
            this.firstFunction = new core.EventEmitter();
            this.nextFunction = new core.EventEmitter();
            this.prevFunction = new core.EventEmitter();
            this.lastFunction = new core.EventEmitter();
            this.buttonMargin = { left: 'xxsmall', right: 'xxsmall' };
            this.firstImgSrc = "../../assets/previousPage.svg";
            this.prevImgSrc = "../../assets/previous.svg";
            this.nextImgSrc = "../../assets/next.svg";
            this.lastImgSrc = "../../assets/nextPage.svg";
            this.showFirst = false;
            this.showLast = false;
            this.showNext = false;
            this.showPrev = false;
            this.defaultInputs = new rxjs.BehaviorSubject({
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
        PaginatorComponent.prototype.ngOnInit = /**
         * @return {?}
         */
        function () {
            this.globalResource = this.config.configservice.Resource;
            this.calculateInternalValues(this.defaultInputs.getValue());
            this.setButtonVisibility(this.paginationActions);
        };
        /**
         * @param {?} changes
         * @return {?}
         */
        PaginatorComponent.prototype.ngOnChanges = /**
         * @param {?} changes
         * @return {?}
         */
        function (changes) {
            /** @type {?} */
            var inputs = Object.keys(changes).reduce((/**
             * @param {?} result
             * @param {?} item
             * @return {?}
             */
            function (result, item) {
                result[item] = changes[item].currentValue;
                return result;
            }), {});
            this.defaultInputs.next(tslib.__assign({}, this.defaultInputs.getValue(), inputs));
            this.calculateInternalValues(this.defaultInputs.getValue());
        };
        /**
         * @param {?} $event
         * @return {?}
         */
        PaginatorComponent.prototype.onFirstHandler = /**
         * @param {?} $event
         * @return {?}
         */
        function ($event) {
            this.currentPage = 1;
            this.firstFunction.emit(this.currentPage);
        };
        /**
         * @param {?} $event
         * @return {?}
         */
        PaginatorComponent.prototype.onNextHandler = /**
         * @param {?} $event
         * @return {?}
         */
        function ($event) {
            this.currentPage = +this.currentPage + 1;
            this.nextFunction.emit(this.currentPage);
        };
        /**
         * @param {?} $event
         * @return {?}
         */
        PaginatorComponent.prototype.onPrevHandler = /**
         * @param {?} $event
         * @return {?}
         */
        function ($event) {
            this.currentPage = +this.currentPage - 1;
            this.prevFunction.emit(this.currentPage);
        };
        /**
         * @param {?} $event
         * @return {?}
         */
        PaginatorComponent.prototype.onLastHandler = /**
         * @param {?} $event
         * @return {?}
         */
        function ($event) {
            this.currentPage = this.totalPages;
            this.lastFunction.emit(this.currentPage);
        };
        /**
         * @private
         * @param {?} paginationActions
         * @return {?}
         */
        PaginatorComponent.prototype.setButtonVisibility = /**
         * @private
         * @param {?} paginationActions
         * @return {?}
         */
        function (paginationActions) {
            var _this = this;
            if (paginationActions) {
                paginationActions.forEach((/**
                 * @param {?} item
                 * @return {?}
                 */
                function (item) {
                    switch (item) {
                        case 'first':
                            _this.showFirst = true;
                            break;
                        case 'next':
                            _this.showNext = true;
                            break;
                        case 'prev':
                            _this.showPrev = true;
                            break;
                        case 'last':
                            _this.showLast = true;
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
        };
        /**
         * @private
         * @param {?} input
         * @return {?}
         */
        PaginatorComponent.prototype.calculateInternalValues = /**
         * @private
         * @param {?} input
         * @return {?}
         */
        function (input) {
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
        };
        PaginatorComponent.decorators = [
            { type: core.Component, args: [{
                        selector: 'dxc-claims-paginator',
                        template: "<div class=\"paginator-container\" style=\"display: flex;\">\r\n  <div class=\"labels-container\">\r\n    <dxc-claims-button id=\"firstpage\" class=\"pagesize\" [title]=\"globalResource.tltfirstPage\"\r\n      (onclick)=\"onFirstHandler($event)\" [disabled]=\"currentPageInternal === 1\" iconname=\"first_page\">\r\n    </dxc-claims-button>\r\n    <dxc-claims-button id=\"previouspage\" class=\"pagesize\" [title]=\"globalResource.tltPreviousPage\"\r\n      (onclick)=\"onPrevHandler($event)\" [disabled]=\"currentPageInternal === 1\" iconname=\"arrow_back_ios\">\r\n    </dxc-claims-button>\r\n    <span style=\"font-size: 12px;\">\r\n      {{minItemsPerPage}} to {{maxItemsPerPage}} of {{totalItems}}\r\n    </span>\r\n    <dxc-claims-button id=\"nextpage\" class=\"pagesize\" [title]=\"globalResource.tltnextPage\"\r\n      (onclick)=\"onNextHandler($event)\" [disabled]=\"currentPageInternal === totalPages\" iconname=\"navigate_next\">\r\n    </dxc-claims-button>\r\n    <dxc-claims-button id=\"lastpage\" class=\"pagesize\" [title]=\"globalResource.tltLastPage\"\r\n      (onclick)=\"onLastHandler($event)\" [disabled]=\"currentPageInternal === totalPages\" iconname=\"last_page\">\r\n    </dxc-claims-button>\r\n  </div>\r\n</div>\r\n",
                        styles: ["dxc-button::ng-deep .mat-flat-button{box-shadow:none!important;background:0 0!important;padding:0!important}.pagesize{margin-left:2px;margin-right:2px;width:22px}"]
                    }] }
        ];
        /** @nocollapse */
        PaginatorComponent.ctorParameters = function () { return [
            { type: ConfigurationsetupService }
        ]; };
        PaginatorComponent.propDecorators = {
            currentPage: [{ type: core.Input }],
            itemsPerPage: [{ type: core.Input }],
            totalItems: [{ type: core.Input }],
            paginationActions: [{ type: core.Input }],
            firstFunction: [{ type: core.Output }],
            nextFunction: [{ type: core.Output }],
            prevFunction: [{ type: core.Output }],
            lastFunction: [{ type: core.Output }]
        };
        return PaginatorComponent;
    }());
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
    var PaginatorModule = /** @class */ (function () {
        function PaginatorModule() {
        }
        /**
         * @return {?}
         */
        PaginatorModule.forRoot = /**
         * @return {?}
         */
        function () {
            return {
                ngModule: PaginatorModule
            };
        };
        PaginatorModule.decorators = [
            { type: core.NgModule, args: [{
                        declarations: [PaginatorComponent],
                        imports: [
                            common.CommonModule,
                            ButtonModule,
                            dxcNgxCdk.DxcPaginatorModule,
                            material.MatTooltipModule
                        ],
                        exports: [PaginatorComponent]
                    },] }
        ];
        return PaginatorModule;
    }());

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/components/grid/grid.module.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var GridModule = /** @class */ (function () {
        function GridModule() {
        }
        /**
         * @return {?}
         */
        GridModule.forRoot = /**
         * @return {?}
         */
        function () {
            return {
                ngModule: GridModule,
                providers: [GridService, GridHelper]
            };
        };
        GridModule.decorators = [
            { type: core.NgModule, args: [{
                        declarations: [GridComponent, CellrenderComponent, SearchComponent, SimplecellclickComponent],
                        imports: [
                            common.CommonModule,
                            common.CommonModule,
                            ngxInfiniteScroll.InfiniteScrollModule,
                            forms.FormsModule,
                            forms.ReactiveFormsModule,
                            http.HttpClientModule,
                            material.MatIconModule,
                            material.MatInputModule,
                            material.MatAutocompleteModule,
                            material.MatChipsModule,
                            material.MatSelectModule,
                            material.MatListModule,
                            material.MatMenuModule,
                            material.MatTooltipModule,
                            material.MatCardModule,
                            dxcNgxCdk.DxcCheckboxModule, dxcNgxCdk.DXCInputTextModule, dxcNgxCdk.DxcButtonModule,
                            dxcNgxCdk.DxcBoxModule,
                            dxcNgxCdk.DXCSelectModule,
                            dxcNgxCdk.DXCDialogModule,
                            PaginatorModule,
                            ButtonModule,
                            agGridAngular.AgGridModule.withComponents([]),
                        ],
                        exports: [GridComponent],
                        entryComponents: [
                            CellrenderComponent,
                            SimplecellclickComponent
                        ]
                    },] }
        ];
        return GridModule;
    }());

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/components/checkbox/checkbox.component.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var CheckboxComponent = /** @class */ (function () {
        function CheckboxComponent() {
            var _this = this;
            this.checkedChange = new core.EventEmitter();
            this.OnChange = new core.EventEmitter();
            this.onCheckedclk = (/**
             * @param {?} value
             * @return {?}
             */
            function (value) {
                _this.checked = value;
                _this.onChecked(_this.checked);
                _this.checkedChange.emit(_this.checked);
                _this.OnChange.emit(_this.checked);
            });
            this.onTouched = (/**
             * @return {?}
             */
            function () { });
            this.onChecked = (/**
             * @param {?} value
             * @return {?}
             */
            function (value) { _this.checked = value; });
        }
        /**
         * @return {?}
         */
        CheckboxComponent.prototype.ngOnInit = /**
         * @return {?}
         */
        function () {
        };
        /**
         * @param {?} val
         * @return {?}
         */
        CheckboxComponent.prototype.writeValue = /**
         * @param {?} val
         * @return {?}
         */
        function (val) {
            this.checked = val;
        };
        /**
         * @param {?} fn
         * @return {?}
         */
        CheckboxComponent.prototype.registerOnChange = /**
         * @param {?} fn
         * @return {?}
         */
        function (fn) {
            this.onChecked = fn;
        };
        /**
         * @param {?} fn
         * @return {?}
         */
        CheckboxComponent.prototype.registerOnTouched = /**
         * @param {?} fn
         * @return {?}
         */
        function (fn) {
            this.onTouched = fn;
        };
        /**
         * @param {?} boolV
         * @return {?}
         */
        CheckboxComponent.prototype.setDisabledState = /**
         * @param {?} boolV
         * @return {?}
         */
        function (boolV) {
            this.disabled = boolV;
        };
        CheckboxComponent.decorators = [
            { type: core.Component, args: [{
                        selector: 'dxc-claims-checkbox',
                        template: "<dxc-checkbox [arialabelledby]=\"arialabelledby\" [id]=\"id\" [checked]=\"checked\" [label]=\"label\" (onChange)=\"onCheckedclk($event)\"\r\n[labelPosition]=\"labelPosition\" [disabled]=\"disabled\"></dxc-checkbox>\r\n",
                        providers: [
                            {
                                provide: forms.NG_VALUE_ACCESSOR,
                                useExisting: core.forwardRef((/**
                                 * @return {?}
                                 */
                                function () { return CheckboxComponent; })),
                                multi: true
                            }
                        ],
                        styles: [""]
                    }] }
        ];
        /** @nocollapse */
        CheckboxComponent.ctorParameters = function () { return []; };
        CheckboxComponent.propDecorators = {
            id: [{ type: core.Input }],
            value: [{ type: core.Input }],
            theme: [{ type: core.Input }],
            checked: [{ type: core.Input }],
            arialabelledby: [{ type: core.Input }],
            disableRipple: [{ type: core.Input }],
            disabled: [{ type: core.Input }],
            required: [{ type: core.Input }],
            label: [{ type: core.Input }],
            name: [{ type: core.Input }],
            labelPosition: [{ type: core.Input }],
            margin: [{ type: core.Input }],
            size: [{ type: core.Input }],
            checkedChange: [{ type: core.Output }],
            OnChange: [{ type: core.Output }]
        };
        return CheckboxComponent;
    }());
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
    var CheckboxModule = /** @class */ (function () {
        function CheckboxModule() {
        }
        /**
         * @return {?}
         */
        CheckboxModule.forRoot = /**
         * @return {?}
         */
        function () {
            return {
                ngModule: CheckboxModule
            };
        };
        CheckboxModule.decorators = [
            { type: core.NgModule, args: [{
                        declarations: [CheckboxComponent],
                        imports: [
                            common.CommonModule,
                            dxcNgxCdk.DxcCheckboxModule
                        ],
                        exports: [CheckboxComponent]
                    },] }
        ];
        return CheckboxModule;
    }());

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/components/textinput/textinput.component.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var TextinputComponent = /** @class */ (function () {
        function TextinputComponent() {
            var _this = this;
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
            this.onClickSuffix = new core.EventEmitter();
            this.onClickPrefix = new core.EventEmitter();
            this.onChange = new core.EventEmitter();
            this.onBlur = new core.EventEmitter();
            this.valueChange = new core.EventEmitter();
            this.onTouched = (/**
             * @return {?}
             */
            function () { });
            this.onChangeRegister = (/**
             * @param {?} val
             * @return {?}
             */
            function (val) { });
            this.visibleIconName = 'visibility';
            this.onChanges = (/**
             * @param {?} value
             * @return {?}
             */
            function (value) {
                _this.value = value;
                _this.valueChange.emit(value);
                _this.onChangeRegister(value);
                _this.onChange.emit(value);
            });
            this.changeVisible = (/**
             * @return {?}
             */
            function () {
                if (_this.type === 'password') {
                    _this.type = 'text';
                    _this.visibleIconName = 'visibility_off';
                }
                else {
                    _this.type = 'password';
                    _this.visibleIconName = 'visibility';
                }
            });
            this.onClickPrefixs = (/**
             * @return {?}
             */
            function () {
                _this.onClickPrefix.emit();
            });
            this.onClickSuffixs = (/**
             * @return {?}
             */
            function () {
                _this.onClickSuffix.emit();
            });
            this.onBlurs = (/**
             * @param {?} value
             * @return {?}
             */
            function (value) {
                if (_this.type === 'number' && _this.allowDecimalValue && value) {
                    value = parseFloat(value);
                }
                _this.value = value;
                _this.valueChange.emit(value);
                _this.onChangeRegister(value);
                _this.onBlur.emit(value);
            });
        }
        /**
         * @return {?}
         */
        TextinputComponent.prototype.ngOnInit = /**
         * @return {?}
         */
        function () {
        };
        /**
         * @param {?} $event
         * @return {?}
         */
        TextinputComponent.prototype.onClickSuffixHandler = /**
         * @param {?} $event
         * @return {?}
         */
        function ($event) {
            this.onClickSuffix.emit($event);
        };
        /**
         * @param {?} $event
         * @return {?}
         */
        TextinputComponent.prototype.onClickPrefixHandler = /**
         * @param {?} $event
         * @return {?}
         */
        function ($event) {
            this.onClickPrefix.emit($event);
        };
        /**
         * @param {?} val
         * @return {?}
         */
        TextinputComponent.prototype.writeValue = /**
         * @param {?} val
         * @return {?}
         */
        function (val) {
            this.value = val;
        };
        /**
         * @param {?} fn
         * @return {?}
         */
        TextinputComponent.prototype.registerOnChange = /**
         * @param {?} fn
         * @return {?}
         */
        function (fn) {
            this.onChangeRegister = fn;
        };
        /**
         * @param {?} fn
         * @return {?}
         */
        TextinputComponent.prototype.registerOnTouched = /**
         * @param {?} fn
         * @return {?}
         */
        function (fn) {
            this.onTouched = fn;
        };
        /**
         * @param {?} boolv
         * @return {?}
         */
        TextinputComponent.prototype.setDisabledState = /**
         * @param {?} boolv
         * @return {?}
         */
        function (boolv) {
            this.disabled = boolv;
        };
        TextinputComponent.decorators = [
            { type: core.Component, args: [{
                        selector: 'dxc-claims-textinput',
                        template: "<dxc-input-text id=\"cl_{{id}}\" [name]=\"'cl_'+id\" [arialabelledby]=\"arialabelledby\" label=\"\"\r\n  [assistiveText]=\"assistiveText\" [suffixIconSrc]=\"suffixIconSrc\" [suffix]=\"suffix\" [prefix]=\"prefix\"\r\n  [prefixIconSrc]=\"prefixIconSrc\" [(value)]=\"value\" [size]=\"'fillParent'\" [type]=\"type\" (onChange)=\"onChanges($event)\"\r\n  (onBlur)=\"onBlurs($event)\" (onClickSuffix)=\"onClickSuffixs()\" (onClickPrefix)=\"onClickPrefixs()\" [size]=\"size\"\r\n  [required]=\"required\" [tooltip]=\"toolTip\" [tooltipposition]=\"toolTipPosition\" [disabled]=\"disabled\"\r\n  [maxLength]=\"maxLength\" [minLength]=\"minLength\" [min]=\"min\" [max]=\"max\" [allowDecimalValue]=\"allowDecimalValue\">\r\n</dxc-input-text>\r\n<dxc-claims-button *ngIf=\"allowVisibility\" [border]=\"false\" [iconname]=\"visibleIconName\"\r\n  (onclick)=\"changeVisible()\" [disabled]=\"disabled\">\r\n</dxc-claims-button>\r\n<!-- <mat-form-field [class.disabled]=\"disabled\" appearance=\"standard\">\r\n      <span\r\n        matPrefix\r\n        (click)=\"onClickPrefixHandler($event)\"\r\n        class=\"prefixElement\"\r\n        *ngIf=\"prefix && !prefixIconSrc\">\r\n        {{ prefix }}</span\r\n      >\r\n      <img\r\n        matPrefix\r\n        (click)=\"onClickPrefixHandler($event)\"\r\n        class=\"prefixElement\"\r\n        *ngIf=\"prefixIconSrc\"\r\n        src=\"{{ prefixIconSrc }}\"\r\n      />\r\n      <mat-label *ngIf=\"label\">{{ label }}</mat-label>\r\n      <input\r\n        *ngIf=\"!multiline\"\r\n        matInput\r\n        #dxcSingleInput\r\n        [value]=\"renderedValue\"\r\n        (input)=\"onChanged($event)\"\r\n        (blur)=\"onBlurHandle($event)\"\r\n        (click)=\"onClickHandle($event)\"\r\n        [required]=\"required\"\r\n        [name]=\"name\"\r\n        [type]=\"type\"\r\n        [placeholder]=\"placeholder\"\r\n        />\r\n      <textarea\r\n        *ngIf=\"multiline\"\r\n        matInput\r\n        #dxcMultiInput\r\n        [value]=\"renderedValue\"\r\n        [required]=\"required\"\r\n        [name]=\"name\"\r\n        [type]=\"'text'\"\r\n        [errorStateMatcher]=\"matcher\"\r\n        (blur)=\"onBlurHandle($event)\"\r\n        (input)=\"onChanged($event)\"\r\n        (click)=\"onClickHandle($event)\"\r\n        [placeholder]=\"placeholder\"\r\n        >\r\n      </textarea>\r\n      <span\r\n        matSuffix\r\n        (click)=\"onClickSuffixHandler($event)\"\r\n        class=\"suffixElement\"\r\n        *ngIf=\"suffix && !suffixIconSrc\"\r\n        >{{ suffix }}</span\r\n      >\r\n      <img\r\n        matSuffix\r\n        (click)=\"onClickSuffixHandler($event)\"\r\n        class=\"suffixElement\"\r\n        *ngIf=\"suffixIconSrc\"\r\n        src=\"{{ suffixIconSrc }}\"\r\n      />\r\n      <mat-hint *ngIf=\"assistiveText\">{{ assistiveText }}</mat-hint>\r\n    </mat-form-field> -->\r\n",
                        providers: [
                            {
                                provide: forms.NG_VALUE_ACCESSOR,
                                useExisting: core.forwardRef((/**
                                 * @return {?}
                                 */
                                function () { return TextinputComponent; })),
                                multi: true
                            }
                        ],
                        styles: ["dxc-input-text::ng-deep .mat-form-field-appearance-standard .mat-form-field-flex{padding-top:0!important}"]
                    }] }
        ];
        /** @nocollapse */
        TextinputComponent.ctorParameters = function () { return []; };
        TextinputComponent.propDecorators = {
            prefix: [{ type: core.Input }],
            suffix: [{ type: core.Input }],
            prefixIconSrc: [{ type: core.Input }],
            suffixIconSrc: [{ type: core.Input }],
            allowVisibility: [{ type: core.Input }],
            theme: [{ type: core.Input }],
            disabled: [{ type: core.Input }],
            required: [{ type: core.Input }],
            multiline: [{ type: core.Input }],
            invalid: [{ type: core.Input }],
            min: [{ type: core.Input }],
            maxLength: [{ type: core.Input }],
            minLength: [{ type: core.Input }],
            toolTip: [{ type: core.Input, args: ['tooltip',] }],
            toolTipPosition: [{ type: core.Input, args: ['tooltipposition',] }],
            max: [{ type: core.Input }],
            label: [{ type: core.Input }],
            assistiveText: [{ type: core.Input }],
            name: [{ type: core.Input }],
            value: [{ type: core.Input }],
            margin: [{ type: core.Input }],
            size: [{ type: core.Input }],
            type: [{ type: core.Input }],
            id: [{ type: core.Input }],
            arialabelledby: [{ type: core.Input }],
            allowDecimalValue: [{ type: core.Input }],
            onClickSuffix: [{ type: core.Output }],
            onClickPrefix: [{ type: core.Output }],
            onChange: [{ type: core.Output }],
            onBlur: [{ type: core.Output }],
            valueChange: [{ type: core.Output }]
        };
        return TextinputComponent;
    }());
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
    var TextinputModule = /** @class */ (function () {
        function TextinputModule() {
        }
        /**
         * @return {?}
         */
        TextinputModule.forRoot = /**
         * @return {?}
         */
        function () {
            return {
                ngModule: TextinputModule
            };
        };
        TextinputModule.decorators = [
            { type: core.NgModule, args: [{
                        declarations: [TextinputComponent],
                        imports: [
                            common.CommonModule,
                            forms.ReactiveFormsModule,
                            material.MatInputModule,
                            material.MatTooltipModule,
                            material.MatCheckboxModule,
                            dxcNgxCdk.DXCInputTextModule,
                            ButtonModule
                        ],
                        exports: [TextinputComponent]
                    },] }
        ];
        return TextinputModule;
    }());

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/scss/variables.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    /** @type {?} */
    var colors = {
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
    var spaces = {
        xxsmall: "6px",
        xsmall: "16px",
        small: "24px",
        medium: "36px",
        large: "48px",
        xlarge: "64px",
        xxlarge: "100px"
    };
    /** @type {?} */
    var responsiveSizes = {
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
    var CssUtils = /** @class */ (function () {
        function CssUtils() {
        }
        /**
         * @param {?} margin
         * @return {?}
         */
        CssUtils.prototype.getMargins = /**
         * @param {?} margin
         * @return {?}
         */
        function (margin) {
            return margin && typeof margin !== "object"
                ? emotion.css(templateObject_1 || (templateObject_1 = tslib.__makeTemplateObject(["\n          margin: ", ";\n        "], ["\n          margin: ", ";\n        "])), spaces[margin]) : margin && margin !== null
                ? emotion.css(templateObject_2 || (templateObject_2 = tslib.__makeTemplateObject(["\n          margin-left: ", ";\n          margin-top: ", ";\n          margin-right: ", ";\n          margin-bottom: ", ";\n        "], ["\n          margin-left: ", ";\n          margin-top: ", ";\n          margin-right: ", ";\n          margin-bottom: ", ";\n        "])), spaces[margin["left"]], spaces[margin["top"]], spaces[margin["right"]], spaces[margin["bottom"]]) : emotion.css(templateObject_3 || (templateObject_3 = tslib.__makeTemplateObject(["\n          margin: 0px;\n        "], ["\n          margin: 0px;\n        "])));
        };
        /**
         * @param {?} margin
         * @return {?}
         */
        CssUtils.prototype.getTopMargin = /**
         * @param {?} margin
         * @return {?}
         */
        function (margin) {
            return margin && typeof margin !== "object"
                ? emotion.css(templateObject_4 || (templateObject_4 = tslib.__makeTemplateObject(["\n          margin-top: ", ";\n        "], ["\n          margin-top: ", ";\n        "])), spaces[margin]) : margin && margin !== null
                ? emotion.css(templateObject_5 || (templateObject_5 = tslib.__makeTemplateObject(["\n          margin-top: ", ";\n        "], ["\n          margin-top: ", ";\n        "])), spaces[margin["top"]]) : emotion.css(templateObject_6 || (templateObject_6 = tslib.__makeTemplateObject(["\n          margin: 0px;\n        "], ["\n          margin: 0px;\n        "])));
        };
        /**
         * @param {?} padding
         * @return {?}
         */
        CssUtils.prototype.getPaddings = /**
         * @param {?} padding
         * @return {?}
         */
        function (padding) {
            return padding && typeof padding !== "object"
                ? emotion.css(templateObject_7 || (templateObject_7 = tslib.__makeTemplateObject(["\n          padding: ", ";\n        "], ["\n          padding: ", ";\n        "])), spaces[padding]) : padding && padding !== null
                ? emotion.css(templateObject_8 || (templateObject_8 = tslib.__makeTemplateObject(["\n          padding-left: ", ";\n          padding-top: ", ";\n          padding-right: ", ";\n          padding-bottom: ", ";\n        "], ["\n          padding-left: ", ";\n          padding-top: ", ";\n          padding-right: ", ";\n          padding-bottom: ", ";\n        "])), spaces[padding["left"]], spaces[padding["top"]], spaces[padding["right"]], spaces[padding["bottom"]]) : emotion.css(templateObject_9 || (templateObject_9 = tslib.__makeTemplateObject(["\n          padding: 0px;\n        "], ["\n          padding: 0px;\n        "])));
        };
        /**
         * @param {?} sizes
         * @param {?} inputs
         * @return {?}
         */
        CssUtils.prototype.calculateWidth = /**
         * @param {?} sizes
         * @param {?} inputs
         * @return {?}
         */
        function (sizes, inputs) {
            /** @type {?} */
            var width = sizes[inputs.size];
            /** @type {?} */
            var margins = "";
            if (inputs.size === "fillParent" && inputs.margin) {
                margins = this.getPaddingOrMargin(sizes, inputs.margin);
            }
            /** @type {?} */
            var paddings = "";
            if (inputs.padding) {
                paddings = this.getPaddingOrMargin(sizes, inputs.padding);
            }
            if (paddings || margins) {
                return emotion.css(templateObject_10 || (templateObject_10 = tslib.__makeTemplateObject(["\n        width: calc(", " ", " ", ");\n      "], ["\n        width: calc(", " ", " ", ");\n      "])), width, paddings, margins);
            }
            else {
                return emotion.css(templateObject_11 || (templateObject_11 = tslib.__makeTemplateObject(["\n        width: ", ";\n      "], ["\n        width: ", ";\n      "])), width);
            }
        };
        /**
         * @param {?} size
         * @param {?} paddingOrMargin
         * @return {?}
         */
        CssUtils.prototype.getPaddingOrMargin = /**
         * @param {?} size
         * @param {?} paddingOrMargin
         * @return {?}
         */
        function (size, paddingOrMargin) {
            /** @type {?} */
            var finalPaddingOrMargin = "";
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
        };
        /**
         * @param {?} size
         * @param {?} padding
         * @return {?}
         */
        CssUtils.prototype.calculateWidthWithSize = /**
         * @param {?} size
         * @param {?} padding
         * @return {?}
         */
        function (size, padding) {
            /** @type {?} */
            var paddings = "";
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
            return emotion.css(templateObject_12 || (templateObject_12 = tslib.__makeTemplateObject(["\n      width: calc(", " ", ");\n    "], ["\n      width: calc(", " ", ");\n    "])), size, paddings);
        };
        /**
         * @param {?} sizes
         * @param {?} margin
         * @return {?}
         */
        CssUtils.prototype.calculateMinWidth = /**
         * @param {?} sizes
         * @param {?} margin
         * @return {?}
         */
        function (sizes, margin) {
            /** @type {?} */
            var value = margin && typeof margin !== "object"
                ? emotion.css(templateObject_13 || (templateObject_13 = tslib.__makeTemplateObject(["\n            min-width: calc(\n              ", " - ", " - ", "\n            );\n          "], ["\n            min-width: calc(\n              ", " - ", " - ", "\n            );\n          "])), sizes["small"], spaces[margin], spaces[margin]) : margin
                ? margin["right"] === undefined && margin["left"]
                    ? emotion.css(templateObject_14 || (templateObject_14 = tslib.__makeTemplateObject(["\n              min-width: calc(", " - ", ");\n            "], ["\n              min-width: calc(", " - ", ");\n            "])), sizes["small"], spaces[margin["left"]]) : margin["left"] === undefined && margin["right"]
                    ? emotion.css(templateObject_15 || (templateObject_15 = tslib.__makeTemplateObject(["\n              min-width: calc(", " - ", ");\n            "], ["\n              min-width: calc(", " - ", ");\n            "])), sizes["small"], spaces[margin["right"]]) : margin["left"] && margin["right"]
                    ? emotion.css(templateObject_16 || (templateObject_16 = tslib.__makeTemplateObject(["\n              min-width: calc(\n                ", " - ", " -", "\n              );\n            "], ["\n              min-width: calc(\n                ", " - ", " -", "\n              );\n            "])), sizes["small"], spaces[margin["left"]], spaces[margin["right"]]) : emotion.css(templateObject_17 || (templateObject_17 = tslib.__makeTemplateObject(["\n              min-width: ", ";\n            "], ["\n              min-width: ", ";\n            "])), sizes["small"])
                : emotion.css(templateObject_18 || (templateObject_18 = tslib.__makeTemplateObject(["\n            min-width: ", ";\n          "], ["\n            min-width: ", ";\n          "])), sizes["small"]);
            return value;
        };
        /**
         * @param {?} shadowDepth
         * @return {?}
         */
        CssUtils.prototype.getBoxShadow = /**
         * @param {?} shadowDepth
         * @return {?}
         */
        function (shadowDepth) {
            switch (shadowDepth) {
                case "1":
                    return emotion.css(templateObject_19 || (templateObject_19 = tslib.__makeTemplateObject(["\n          box-shadow: 0px 2px 1px -1px rgba(0, 0, 0, 0.2),\n            0px 1px 1px 0px rgba(0, 0, 0, 0.14),\n            0px 1px 3px 0px rgba(0, 0, 0, 0.12);\n        "], ["\n          box-shadow: 0px 2px 1px -1px rgba(0, 0, 0, 0.2),\n            0px 1px 1px 0px rgba(0, 0, 0, 0.14),\n            0px 1px 3px 0px rgba(0, 0, 0, 0.12);\n        "])));
                case "2":
                    return emotion.css(templateObject_20 || (templateObject_20 = tslib.__makeTemplateObject(["\n          box-shadow: 0px 3px 3px -2px rgba(0, 0, 0, 0.2),\n            0px 3px 4px 0px rgba(0, 0, 0, 0.14),\n            0px 1px 8px 0px rgba(0, 0, 0, 0.12);\n        "], ["\n          box-shadow: 0px 3px 3px -2px rgba(0, 0, 0, 0.2),\n            0px 3px 4px 0px rgba(0, 0, 0, 0.14),\n            0px 1px 8px 0px rgba(0, 0, 0, 0.12);\n        "])));
                default:
                    return emotion.css(templateObject_21 || (templateObject_21 = tslib.__makeTemplateObject(["\n          box-shadow: none;\n        "], ["\n          box-shadow: none;\n        "])));
            }
        };
        return CssUtils;
    }());
    var templateObject_1, templateObject_2, templateObject_3, templateObject_4, templateObject_5, templateObject_6, templateObject_7, templateObject_8, templateObject_9, templateObject_10, templateObject_11, templateObject_12, templateObject_13, templateObject_14, templateObject_15, templateObject_16, templateObject_17, templateObject_18, templateObject_19, templateObject_20, templateObject_21;

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/components/password/password.component.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var PasswordComponent = /** @class */ (function () {
        function PasswordComponent(utils) {
            var _this = this;
            this.utils = utils;
            this.theme = "light";
            this.disabled = false;
            this.required = false;
            this.multiline = false;
            this.invalid = false;
            this.allowVisibility = false;
            this.onClickSuffix = new core.EventEmitter();
            this.onClickPrefix = new core.EventEmitter();
            this.onChange = new core.EventEmitter();
            this.onBlur = new core.EventEmitter();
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
            this.defaultInputs = new rxjs.BehaviorSubject({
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
            this.formControl = new forms.FormControl();
            this.matcher = new InvalidStateMatcher();
            this.onTouched = (/**
             * @return {?}
             */
            function () { });
            this.onChangeRegister = (/**
             * @param {?} val
             * @return {?}
             */
            function (val) { });
            this.changeVisible = (/**
             * @return {?}
             */
            function () {
                if (_this.type === 'password') {
                    _this.type = 'text';
                    _this.visibleIconName = 'visibility_off';
                }
                else {
                    _this.type = 'password';
                    _this.visibleIconName = 'visibility';
                }
            });
        }
        /**
         * @return {?}
         */
        PasswordComponent.prototype.ngOnInit = /**
         * @return {?}
         */
        function () {
            this.renderedValue = this.value || '';
            this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
        };
        /**
         * @return {?}
         */
        PasswordComponent.prototype.ngAfterViewChecked = /**
         * @return {?}
         */
        function () {
            if (this._valueChangeTrack) {
                this._valueChangeTrack = false;
                this.multiline ? this.setCursorSelection(this.multiInput) : this.setCursorSelection(this.singleInput);
            }
        };
        /**
         * @param {?} val
         * @return {?}
         */
        PasswordComponent.prototype.writeValue = /**
         * @param {?} val
         * @return {?}
         */
        function (val) {
            this.value = val;
        };
        /**
         * @param {?} fn
         * @return {?}
         */
        PasswordComponent.prototype.registerOnChange = /**
         * @param {?} fn
         * @return {?}
         */
        function (fn) {
            this.onChangeRegister = fn;
        };
        /**
         * @param {?} fn
         * @return {?}
         */
        PasswordComponent.prototype.registerOnTouched = /**
         * @param {?} fn
         * @return {?}
         */
        function (fn) {
            this.onTouched = fn;
        };
        /**
         * @param {?} changes
         * @return {?}
         */
        PasswordComponent.prototype.ngOnChanges = /**
         * @param {?} changes
         * @return {?}
         */
        function (changes) {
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
            var inputs = Object.keys(changes).reduce((/**
             * @param {?} result
             * @param {?} item
             * @return {?}
             */
            function (result, item) {
                result[item] = changes[item].currentValue;
                return result;
            }), {});
            this.defaultInputs.next(tslib.__assign({}, this.defaultInputs.getValue(), inputs));
            this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
            this._valueChangeTrack = true;
            this.onChangeRegister(this.renderedValue);
        };
        /**
         * @param {?} $event
         * @return {?}
         */
        PasswordComponent.prototype.onChanged = /**
         * @param {?} $event
         * @return {?}
         */
        function ($event) {
            this.clicked = false;
            // this.selectionStart = $event.target.selectionStart;
            // this.selectionEnd = $event.target.selectionEnd;
            this.onChange.emit($event.target.value);
            this.renderedValue = $event.target.value;
            this.onChangeRegister(this.renderedValue);
        };
        /**
         * internal click event handler
         *
         * @param $event
         */
        /**
         * internal click event handler
         *
         * @param {?} $event
         * @return {?}
         */
        PasswordComponent.prototype.onClickHandle = /**
         * internal click event handler
         *
         * @param {?} $event
         * @return {?}
         */
        function ($event) {
            this.clicked = true;
        };
        /**
         *Executed when input lost the focus
         */
        /**
         * Executed when input lost the focus
         * @param {?} $event
         * @return {?}
         */
        PasswordComponent.prototype.onBlurHandle = /**
         * Executed when input lost the focus
         * @param {?} $event
         * @return {?}
         */
        function ($event) {
            this.onBlur.emit(this.renderedValue);
            this.onChangeRegister(this.renderedValue);
        };
        /**
         * @param {?} $event
         * @return {?}
         */
        PasswordComponent.prototype.onClickSuffixHandler = /**
         * @param {?} $event
         * @return {?}
         */
        function ($event) {
            this.onClickSuffix.emit($event);
        };
        /**
         * @param {?} $event
         * @return {?}
         */
        PasswordComponent.prototype.onClickPrefixHandler = /**
         * @param {?} $event
         * @return {?}
         */
        function ($event) {
            this.onClickPrefix.emit($event);
        };
        /**
         * @private
         * @param {?} input
         * @return {?}
         */
        PasswordComponent.prototype.setCursorSelection = /**
         * @private
         * @param {?} input
         * @return {?}
         */
        function (input) {
            if (!this.clicked && input) {
                // input.nativeElement.selectionStart = this.selectionStart;
                // input.nativeElement.selectionEnd = this.selectionEnd;
            }
        };
        /**
         * @param {?} inputs
         * @return {?}
         */
        PasswordComponent.prototype.calculateWidth = /**
         * @param {?} inputs
         * @return {?}
         */
        function (inputs) {
            if (inputs.size === "fillParent") {
                return this.utils.calculateWidth(this.sizes, inputs);
            }
            // return css`
            //   width: ${this.sizes[inputs.size]};
            // `;
        };
        /**
         * @param {?} inputs
         * @return {?}
         */
        PasswordComponent.prototype.getDynamicStyle = /**
         * @param {?} inputs
         * @return {?}
         */
        function (inputs) {
            return emotion.css(templateObject_1$1 || (templateObject_1$1 = tslib.__makeTemplateObject(["\n      min-height: 34px;\n      max-height: 74px;\n      ", "\n      ", "\n      display: inline-flex;\n\n      .prefixElement {\n        margin-right: 12px;\n      }\n      .suffixElement {\n        margin-left: 8px;\n        margin-right: 8px;\n      }\n\n      textarea {\n        min-height: 76px;\n        max-height: 100px;\n        ", "\n        max-width: 726px;\n        &::-webkit-scrollbar {\n          width: 3px;\n        }\n        &::-webkit-scrollbar-track {\n          background-color: var(--lightGrey, #D9D9D9);\n          border-radius: 3px;\n        }\n        &::-webkit-scrollbar-thumb {\n          background-color: var(--darkGrey, #666666);\n          border-radius: 3px;\n        }\n      }\n\n      &.disabled {\n        cursor: not-allowed;\n      }\n      .mat-form-field {\n        line-height: unset;\n        width: 100%;\n        max-height: 74px;\n        input {\n          min-height: 22px;\n          text-overflow: ellipsis;\n        }\n        img {\n          width: 20px;\n          height: 20px;\n        }\n        &.disabled {\n          pointer-events: none;\n        }\n      }\n\n      .mat-form-field {\n        &.mat-form-field-should-float {\n          .mat-form-field-infix {\n            padding-bottom: 7px;\n          }\n          mat-label {\n            font-size: 15px;\n          }\n        }\n\n        .mat-form-field-label-wrapper {\n          display: flex;\n          .mat-form-field-label {\n            flex-direction: row-reverse;\n            justify-content: flex-end;\n            display: flex;\n          }\n        }\n        .mat-form-field-subscript-wrapper {\n          margin-top: 6px;\n        }\n\n        .mat-form-field-infix {\n          padding-top: 6px;\n        }\n      }\n\n      .mat-form-field-flex {\n        align-items: center;\n        .mat-form-field-infix {\n          border-top: unset;\n        }\n      }\n    "], ["\n      min-height: 34px;\n      max-height: 74px;\n      ", "\n      ", "\n      display: inline-flex;\n\n      .prefixElement {\n        margin-right: 12px;\n      }\n      .suffixElement {\n        margin-left: 8px;\n        margin-right: 8px;\n      }\n\n      textarea {\n        min-height: 76px;\n        max-height: 100px;\n        ", "\n        max-width: 726px;\n        &::-webkit-scrollbar {\n          width: 3px;\n        }\n        &::-webkit-scrollbar-track {\n          background-color: var(--lightGrey, #D9D9D9);\n          border-radius: 3px;\n        }\n        &::-webkit-scrollbar-thumb {\n          background-color: var(--darkGrey, #666666);\n          border-radius: 3px;\n        }\n      }\n\n      &.disabled {\n        cursor: not-allowed;\n      }\n      .mat-form-field {\n        line-height: unset;\n        width: 100%;\n        max-height: 74px;\n        input {\n          min-height: 22px;\n          text-overflow: ellipsis;\n        }\n        img {\n          width: 20px;\n          height: 20px;\n        }\n        &.disabled {\n          pointer-events: none;\n        }\n      }\n\n      .mat-form-field {\n        &.mat-form-field-should-float {\n          .mat-form-field-infix {\n            padding-bottom: 7px;\n          }\n          mat-label {\n            font-size: 15px;\n          }\n        }\n\n        .mat-form-field-label-wrapper {\n          display: flex;\n          .mat-form-field-label {\n            flex-direction: row-reverse;\n            justify-content: flex-end;\n            display: flex;\n          }\n        }\n        .mat-form-field-subscript-wrapper {\n          margin-top: 6px;\n        }\n\n        .mat-form-field-infix {\n          padding-top: 6px;\n        }\n      }\n\n      .mat-form-field-flex {\n        align-items: center;\n        .mat-form-field-infix {\n          border-top: unset;\n        }\n      }\n    "])), this.calculateWidth(inputs), this.utils.getMargins(inputs.margin), this.utils.calculateMinWidth(this.sizes, inputs.margin));
        };
        PasswordComponent.decorators = [
            { type: core.Component, args: [{
                        selector: 'dxc-claims-password',
                        template: "\r\n<mat-form-field [class.disabled]=\"disabled\" appearance=\"standard\">\r\n  <span\r\n    matPrefix\r\n    (click)=\"onClickPrefixHandler($event)\"\r\n    class=\"prefixElement\"\r\n    *ngIf=\"prefix && !prefixIconSrc\">\r\n    {{ prefix }}</span\r\n  >\r\n  <img\r\n    matPrefix\r\n    (click)=\"onClickPrefixHandler($event)\"\r\n    class=\"prefixElement\"\r\n    *ngIf=\"prefixIconSrc\"\r\n    src=\"{{ prefixIconSrc }}\"\r\n  />\r\n  <mat-label *ngIf=\"label\">{{ label }}</mat-label>\r\n  <input\r\n    *ngIf=\"!multiline\"\r\n    matInput\r\n    #dxcSingleInput\r\n    [value]=\"renderedValue\"\r\n    (input)=\"onChanged($event)\"\r\n    (blur)=\"onBlurHandle($event)\"\r\n    (click)=\"onClickHandle($event)\"\r\n    [required]=\"required\"\r\n    [name]=\"name\"\r\n    [type]=\"type\"\r\n    [errorStateMatcher]=\"matcher\"\r\n    [placeholder]=\"placeholder\"\r\n    />\r\n  <span\r\n    matSuffix\r\n    (click)=\"onClickSuffixHandler($event)\"\r\n    class=\"suffixElement\"\r\n    *ngIf=\"suffix && !suffixIconSrc\"\r\n    >{{ suffix }}</span\r\n  >\r\n  <img\r\n    matSuffix\r\n    (click)=\"onClickSuffixHandler($event)\"\r\n    class=\"suffixElement\"\r\n    *ngIf=\"suffixIconSrc\"\r\n    src=\"{{ suffixIconSrc }}\"\r\n  />\r\n  <dxc-claims-button *ngIf=\"allowVisibility\" [iconname]=\"visibleIconName\" (onclick)=\"changeVisible()\"></dxc-claims-button>\r\n  <mat-hint *ngIf=\"assistiveText\">{{ assistiveText }}</mat-hint>\r\n</mat-form-field>\r\n",
                        providers: [CssUtils, {
                                provide: forms.NG_VALUE_ACCESSOR,
                                useExisting: core.forwardRef((/**
                                 * @return {?}
                                 */
                                function () { return PasswordComponent; })),
                                multi: true
                            }],
                        styles: [""]
                    }] }
        ];
        /** @nocollapse */
        PasswordComponent.ctorParameters = function () { return [
            { type: CssUtils }
        ]; };
        PasswordComponent.propDecorators = {
            className: [{ type: core.HostBinding, args: ["class",] }],
            prefix: [{ type: core.Input }],
            suffix: [{ type: core.Input }],
            prefixIconSrc: [{ type: core.Input }],
            suffixIconSrc: [{ type: core.Input }],
            theme: [{ type: core.Input }],
            disabled: [{ type: core.Input }],
            required: [{ type: core.Input }],
            multiline: [{ type: core.Input }],
            invalid: [{ type: core.Input }],
            label: [{ type: core.Input }],
            assistiveText: [{ type: core.Input }],
            name: [{ type: core.Input }],
            value: [{ type: core.Input }],
            placeholder: [{ type: core.Input }],
            allowVisibility: [{ type: core.Input }],
            margin: [{ type: core.Input }],
            size: [{ type: core.Input }],
            onClickSuffix: [{ type: core.Output }],
            onClickPrefix: [{ type: core.Output }],
            onChange: [{ type: core.Output }],
            onBlur: [{ type: core.Output }],
            singleInput: [{ type: core.ViewChild, args: ['dxcSingleInput', { static: false },] }],
            multiInput: [{ type: core.ViewChild, args: ['dxcMultiInput', { static: false },] }]
        };
        return PasswordComponent;
    }());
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
    var /**
     * Error when invalid control is dirty, touched, or submitted.
     */
    InvalidStateMatcher = /** @class */ (function () {
        function InvalidStateMatcher() {
        }
        /**
         * @return {?}
         */
        InvalidStateMatcher.prototype.isErrorState = /**
         * @return {?}
         */
        function () {
            return this.invalid;
        };
        /**
         * @param {?} invalid
         * @return {?}
         */
        InvalidStateMatcher.prototype.setInvalid = /**
         * @param {?} invalid
         * @return {?}
         */
        function (invalid) {
            this.invalid = invalid;
        };
        return InvalidStateMatcher;
    }());
    if (false) {
        /**
         * @type {?}
         * @private
         */
        InvalidStateMatcher.prototype.invalid;
    }
    var templateObject_1$1;

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/components/password/password.module.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var PasswordModule = /** @class */ (function () {
        function PasswordModule() {
        }
        /**
         * @return {?}
         */
        PasswordModule.forRoot = /**
         * @return {?}
         */
        function () {
            return {
                ngModule: PasswordModule
            };
        };
        PasswordModule.decorators = [
            { type: core.NgModule, args: [{
                        declarations: [PasswordComponent],
                        imports: [
                            common.CommonModule,
                            material.MatInputModule,
                            material.MatCheckboxModule,
                            ButtonModule
                        ], exports: [PasswordComponent]
                    },] }
        ];
        return PasswordModule;
    }());

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/components/number/number.component.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var NumberComponent = /** @class */ (function () {
        function NumberComponent(utils) {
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
            this.onClickSuffix = new core.EventEmitter();
            this.onClickPrefix = new core.EventEmitter();
            this.onChange = new core.EventEmitter();
            this.onBlur = new core.EventEmitter();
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
            this.defaultInputs = new rxjs.BehaviorSubject({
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
            this.formControl = new forms.FormControl();
            this.matcher = new InvalidStateMatcher$1();
            this.onTouched = (/**
             * @return {?}
             */
            function () { });
            this.onChangeRegister = (/**
             * @param {?} val
             * @return {?}
             */
            function (val) { });
        }
        /**
         * @return {?}
         */
        NumberComponent.prototype.ngOnInit = /**
         * @return {?}
         */
        function () {
            this.renderedValue = formatNumber(this.minValue, this.maxValue, this.allowDecimal, this.decimalPlace, this.value || '');
            this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
        };
        /**
         * @return {?}
         */
        NumberComponent.prototype.ngAfterViewChecked = /**
         * @return {?}
         */
        function () {
            if (this._valueChangeTrack) {
                this._valueChangeTrack = false;
                this.multiline ? this.setCursorSelection(this.multiInput) : this.setCursorSelection(this.singleInput);
            }
        };
        /**
         * @param {?} val
         * @return {?}
         */
        NumberComponent.prototype.writeValue = /**
         * @param {?} val
         * @return {?}
         */
        function (val) {
            this.value = formatNumber(this.minValue, this.maxValue, this.allowDecimal, this.decimalPlace, val);
            this.renderedValue = this.value;
        };
        /**
         * @param {?} fn
         * @return {?}
         */
        NumberComponent.prototype.registerOnChange = /**
         * @param {?} fn
         * @return {?}
         */
        function (fn) {
            this.onChangeRegister = fn;
        };
        /**
         * @param {?} fn
         * @return {?}
         */
        NumberComponent.prototype.registerOnTouched = /**
         * @param {?} fn
         * @return {?}
         */
        function (fn) {
            this.onTouched = fn;
        };
        /**
         * @param {?} changes
         * @return {?}
         */
        NumberComponent.prototype.ngOnChanges = /**
         * @param {?} changes
         * @return {?}
         */
        function (changes) {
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
            var inputs = Object.keys(changes).reduce((/**
             * @param {?} result
             * @param {?} item
             * @return {?}
             */
            function (result, item) {
                result[item] = changes[item].currentValue;
                return result;
            }), {});
            this.defaultInputs.next(tslib.__assign({}, this.defaultInputs.getValue(), inputs));
            this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
            this._valueChangeTrack = true;
            this.onChangeRegister(this.renderedValue);
        };
        /**
         * @param {?} $event
         * @return {?}
         */
        NumberComponent.prototype.onChanged = /**
         * @param {?} $event
         * @return {?}
         */
        function ($event) {
            this.clicked = false;
            $event.target.value = formatNumber(this.minValue, this.maxValue, this.allowDecimal, this.decimalPlace, $event.target.value);
            this.onChange.emit($event.target.value);
            this.renderedValue = $event.target.value;
            this.onChangeRegister(this.renderedValue);
        };
        /**
         * internal click event handler
         *
         * @param $event
         */
        /**
         * internal click event handler
         *
         * @param {?} $event
         * @return {?}
         */
        NumberComponent.prototype.onClickHandle = /**
         * internal click event handler
         *
         * @param {?} $event
         * @return {?}
         */
        function ($event) {
            this.clicked = true;
        };
        /**
         *Executed when input lost the focus
         */
        /**
         * Executed when input lost the focus
         * @param {?} $event
         * @return {?}
         */
        NumberComponent.prototype.onBlurHandle = /**
         * Executed when input lost the focus
         * @param {?} $event
         * @return {?}
         */
        function ($event) {
            this.renderedValue = formatNumber(this.minValue, this.maxValue, this.allowDecimal, this.decimalPlace, this.renderedValue);
            this.onBlur.emit(this.renderedValue);
            this.onChangeRegister(this.renderedValue);
        };
        /**
         * @param {?} $event
         * @return {?}
         */
        NumberComponent.prototype.onClickSuffixHandler = /**
         * @param {?} $event
         * @return {?}
         */
        function ($event) {
            this.onClickSuffix.emit($event);
        };
        /**
         * @param {?} $event
         * @return {?}
         */
        NumberComponent.prototype.onClickPrefixHandler = /**
         * @param {?} $event
         * @return {?}
         */
        function ($event) {
            this.onClickPrefix.emit($event);
        };
        /**
         * @private
         * @param {?} input
         * @return {?}
         */
        NumberComponent.prototype.setCursorSelection = /**
         * @private
         * @param {?} input
         * @return {?}
         */
        function (input) {
            if (!this.clicked && input) {
                // input.nativeElement.selectionStart = this.selectionStart;
                // input.nativeElement.selectionEnd = this.selectionEnd;
            }
        };
        /**
         * @param {?} inputs
         * @return {?}
         */
        NumberComponent.prototype.calculateWidth = /**
         * @param {?} inputs
         * @return {?}
         */
        function (inputs) {
            if (inputs.size === "fillParent") {
                return this.utils.calculateWidth(this.sizes, inputs);
            }
            // return css`
            //   width: ${this.sizes[inputs.size]};
            // `;
        };
        /**
         * @param {?} inputs
         * @return {?}
         */
        NumberComponent.prototype.getDynamicStyle = /**
         * @param {?} inputs
         * @return {?}
         */
        function (inputs) {
            return emotion.css(templateObject_1$2 || (templateObject_1$2 = tslib.__makeTemplateObject(["\n      min-height: 34px;\n      max-height: 74px;\n      ", "\n      ", "\n      display: inline-flex;\n\n      .prefixElement {\n        margin-right: 12px;\n      }\n      .suffixElement {\n        margin-left: 8px;\n        margin-right: 8px;\n      }\n\n      textarea {\n        min-height: 76px;\n        max-height: 100px;\n        ", "\n        max-width: 726px;\n        &::-webkit-scrollbar {\n          width: 3px;\n        }\n        &::-webkit-scrollbar-track {\n          background-color: var(--lightGrey, #D9D9D9);\n          border-radius: 3px;\n        }\n        &::-webkit-scrollbar-thumb {\n          background-color: var(--darkGrey, #666666);\n          border-radius: 3px;\n        }\n      }\n\n      &.disabled {\n        cursor: not-allowed;\n      }\n      .mat-form-field {\n        line-height: unset;\n        width: 100%;\n        max-height: 74px;\n        input {\n          min-height: 22px;\n          text-overflow: ellipsis;\n        }\n        img {\n          width: 20px;\n          height: 20px;\n        }\n        &.disabled {\n          pointer-events: none;\n        }\n      }\n\n      .mat-form-field {\n        &.mat-form-field-should-float {\n          .mat-form-field-infix {\n            padding-bottom: 7px;\n          }\n          mat-label {\n            font-size: 15px;\n          }\n        }\n\n        .mat-form-field-label-wrapper {\n          display: flex;\n          .mat-form-field-label {\n            flex-direction: row-reverse;\n            justify-content: flex-end;\n            display: flex;\n          }\n        }\n        .mat-form-field-subscript-wrapper {\n          margin-top: 6px;\n        }\n\n        .mat-form-field-infix {\n          padding-top: 6px;\n        }\n      }\n\n      .mat-form-field-flex {\n        align-items: center;\n        .mat-form-field-infix {\n          border-top: unset;\n        }\n      }\n    "], ["\n      min-height: 34px;\n      max-height: 74px;\n      ", "\n      ", "\n      display: inline-flex;\n\n      .prefixElement {\n        margin-right: 12px;\n      }\n      .suffixElement {\n        margin-left: 8px;\n        margin-right: 8px;\n      }\n\n      textarea {\n        min-height: 76px;\n        max-height: 100px;\n        ", "\n        max-width: 726px;\n        &::-webkit-scrollbar {\n          width: 3px;\n        }\n        &::-webkit-scrollbar-track {\n          background-color: var(--lightGrey, #D9D9D9);\n          border-radius: 3px;\n        }\n        &::-webkit-scrollbar-thumb {\n          background-color: var(--darkGrey, #666666);\n          border-radius: 3px;\n        }\n      }\n\n      &.disabled {\n        cursor: not-allowed;\n      }\n      .mat-form-field {\n        line-height: unset;\n        width: 100%;\n        max-height: 74px;\n        input {\n          min-height: 22px;\n          text-overflow: ellipsis;\n        }\n        img {\n          width: 20px;\n          height: 20px;\n        }\n        &.disabled {\n          pointer-events: none;\n        }\n      }\n\n      .mat-form-field {\n        &.mat-form-field-should-float {\n          .mat-form-field-infix {\n            padding-bottom: 7px;\n          }\n          mat-label {\n            font-size: 15px;\n          }\n        }\n\n        .mat-form-field-label-wrapper {\n          display: flex;\n          .mat-form-field-label {\n            flex-direction: row-reverse;\n            justify-content: flex-end;\n            display: flex;\n          }\n        }\n        .mat-form-field-subscript-wrapper {\n          margin-top: 6px;\n        }\n\n        .mat-form-field-infix {\n          padding-top: 6px;\n        }\n      }\n\n      .mat-form-field-flex {\n        align-items: center;\n        .mat-form-field-infix {\n          border-top: unset;\n        }\n      }\n    "])), this.calculateWidth(inputs), this.utils.getMargins(inputs.margin), this.utils.calculateMinWidth(this.sizes, inputs.margin));
        };
        NumberComponent.decorators = [
            { type: core.Component, args: [{
                        selector: 'dxc-claims-number',
                        template: "\r\n<mat-form-field [class.disabled]=\"disabled\" appearance=\"standard\">\r\n  <span\r\n    matPrefix\r\n    (click)=\"onClickPrefixHandler($event)\"\r\n    class=\"prefixElement\"\r\n    *ngIf=\"prefix && !prefixIconSrc\">\r\n    {{ prefix }}</span\r\n  >\r\n  <img\r\n    matPrefix\r\n    (click)=\"onClickPrefixHandler($event)\"\r\n    class=\"prefixElement\"\r\n    *ngIf=\"prefixIconSrc\"\r\n    src=\"{{ prefixIconSrc }}\"\r\n  />\r\n  <mat-label *ngIf=\"label\">{{ label }}</mat-label>\r\n  <input\r\n    *ngIf=\"!multiline\"\r\n    matInput\r\n    #dxcSingleInput\r\n    [value]=\"renderedValue\"\r\n    (input)=\"onChanged($event)\"\r\n    (blur)=\"onBlurHandle($event)\"\r\n    (click)=\"onClickHandle($event)\"\r\n    [required]=\"required\"\r\n    [name]=\"name\"\r\n    [type]=\"type\"\r\n    [errorStateMatcher]=\"matcher\"\r\n    [placeholder]=\"placeholder\"\r\n    />\r\n  <span\r\n    matSuffix\r\n    (click)=\"onClickSuffixHandler($event)\"\r\n    class=\"suffixElement\"\r\n    *ngIf=\"suffix && !suffixIconSrc\"\r\n    >{{ suffix }}</span\r\n  >\r\n  <img\r\n    matSuffix\r\n    (click)=\"onClickSuffixHandler($event)\"\r\n    class=\"suffixElement\"\r\n    *ngIf=\"suffixIconSrc\"\r\n    src=\"{{ suffixIconSrc }}\"\r\n  />\r\n  <mat-hint *ngIf=\"assistiveText\">{{ assistiveText }}</mat-hint>\r\n</mat-form-field>\r\n",
                        providers: [CssUtils, {
                                provide: forms.NG_VALUE_ACCESSOR,
                                useExisting: core.forwardRef((/**
                                 * @return {?}
                                 */
                                function () { return NumberComponent; })),
                                multi: true
                            }],
                        styles: [""]
                    }] }
        ];
        /** @nocollapse */
        NumberComponent.ctorParameters = function () { return [
            { type: CssUtils }
        ]; };
        NumberComponent.propDecorators = {
            className: [{ type: core.HostBinding, args: ["class",] }],
            prefix: [{ type: core.Input }],
            suffix: [{ type: core.Input }],
            prefixIconSrc: [{ type: core.Input }],
            suffixIconSrc: [{ type: core.Input }],
            theme: [{ type: core.Input }],
            disabled: [{ type: core.Input }],
            required: [{ type: core.Input }],
            multiline: [{ type: core.Input }],
            invalid: [{ type: core.Input }],
            label: [{ type: core.Input }],
            assistiveText: [{ type: core.Input }],
            name: [{ type: core.Input }],
            value: [{ type: core.Input }],
            placeholder: [{ type: core.Input }],
            allowVisibility: [{ type: core.Input }],
            margin: [{ type: core.Input }],
            size: [{ type: core.Input }],
            minValue: [{ type: core.Input }],
            maxValue: [{ type: core.Input }],
            decimalPlace: [{ type: core.Input }],
            allowDecimal: [{ type: core.Input }],
            onClickSuffix: [{ type: core.Output }],
            onClickPrefix: [{ type: core.Output }],
            onChange: [{ type: core.Output }],
            onBlur: [{ type: core.Output }],
            singleInput: [{ type: core.ViewChild, args: ['dxcSingleInput', { static: false },] }],
            multiInput: [{ type: core.ViewChild, args: ['dxcMultiInput', { static: false },] }]
        };
        return NumberComponent;
    }());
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
    var /**
     * Error when invalid control is dirty, touched, or submitted.
     */
    InvalidStateMatcher$1 = /** @class */ (function () {
        function InvalidStateMatcher() {
        }
        /**
         * @return {?}
         */
        InvalidStateMatcher.prototype.isErrorState = /**
         * @return {?}
         */
        function () {
            return this.invalid;
        };
        /**
         * @param {?} invalid
         * @return {?}
         */
        InvalidStateMatcher.prototype.setInvalid = /**
         * @param {?} invalid
         * @return {?}
         */
        function (invalid) {
            this.invalid = invalid;
        };
        return InvalidStateMatcher;
    }());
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
        var transformedInput;
        if (value) {
            if (allowdecimalvalue) {
                /** @type {?} */
                var valString = value.toString();
                transformedInput = parseFloat(valString.replace(/[^0-9\.]/g, ''));
            }
            else {
                /** @type {?} */
                var valString = value.toString();
                transformedInput = parseFloat(valString.replace(/[^0-9]/g, ''));
            }
            if (maxValue && maxValue !== -1) {
                if (parseFloat(transformedInput) > parseFloat(maxValue)) {
                    transformedInput = 0;
                }
            }
            if (transformedInput !== 0) {
                /** @type {?} */
                var transformedInputV = transformedInput.toString();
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
    var templateObject_1$2;

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/components/number/number.module.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var NumberModule = /** @class */ (function () {
        function NumberModule() {
        }
        /**
         * @return {?}
         */
        NumberModule.forRoot = /**
         * @return {?}
         */
        function () {
            return {
                ngModule: NumberModule
            };
        };
        NumberModule.decorators = [
            { type: core.NgModule, args: [{
                        declarations: [NumberComponent],
                        imports: [
                            common.CommonModule,
                            material.MatInputModule,
                            material.MatCheckboxModule
                        ],
                        exports: [NumberComponent]
                    },] }
        ];
        return NumberModule;
    }());

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/components/radio/radio.component.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var RadioComponent = /** @class */ (function () {
        function RadioComponent() {
            var _this = this;
            this.registerOnChangeFn = (/**
             * @param {?} val
             * @return {?}
             */
            function (val) { });
            this.registerOnTouchFn = (/**
             * @return {?}
             */
            function () { });
            this.onCheckedChange = (/**
             * @param {?} value
             * @return {?}
             */
            function (value) {
                _this.registerOnChangeFn(value);
                _this.onChange.emit(value);
            });
            this.onChange = new core.EventEmitter();
        }
        /**
         * @return {?}
         */
        RadioComponent.prototype.ngOnInit = /**
         * @return {?}
         */
        function () {
            this.renderedChecked = this.checked;
        };
        /**
         * @param {?} $event
         * @return {?}
         */
        RadioComponent.prototype.onValueChange = /**
         * @param {?} $event
         * @return {?}
         */
        function ($event) {
            this.onChange.emit($event.source.checked);
            if (this.checked === undefined || this.checked === null) {
                this.renderedChecked = $event.source.checked;
            }
            else {
                $event.source.checked = this.renderedChecked;
                $event.source._inputElement.nativeElement.checked = this.renderedChecked;
            }
            this.onCheckedChange(this.renderedChecked);
        };
        /**
         * @param {?} changes
         * @return {?}
         */
        RadioComponent.prototype.ngOnChanges = /**
         * @param {?} changes
         * @return {?}
         */
        function (changes) {
            this.renderedChecked = this.checked;
        };
        /**
         * @param {?} val
         * @return {?}
         */
        RadioComponent.prototype.writeValue = /**
         * @param {?} val
         * @return {?}
         */
        function (val) {
            this.checked = val;
        };
        /**
         * @param {?} fn
         * @return {?}
         */
        RadioComponent.prototype.registerOnChange = /**
         * @param {?} fn
         * @return {?}
         */
        function (fn) {
            this.registerOnChangeFn = fn;
        };
        /**
         * @param {?} fn
         * @return {?}
         */
        RadioComponent.prototype.registerOnTouched = /**
         * @param {?} fn
         * @return {?}
         */
        function (fn) {
            this.registerOnTouchFn = fn;
        };
        /**
         * @param {?} boolV
         * @return {?}
         */
        RadioComponent.prototype.setDisabledState = /**
         * @param {?} boolV
         * @return {?}
         */
        function (boolV) {
            this.disabled = boolV;
        };
        RadioComponent.decorators = [
            { type: core.Component, args: [{
                        selector: 'dxc-claims-radio',
                        template: "<!-- <dxc-radio [label]=\"label\" [required]=\"required\" [(checked)]=\"checked\"\r\n(checkedChange)=\"onCheckedChange($event)\" [size]=\"size\">\r\n</dxc-radio> -->\r\n<mat-radio-button\r\n[labelPosition]=\"labelPosition ? labelPosition :  'after'\" [disabled]=\"disabled\" [name]=\"name\"\r\n  [required]=\"required\" (change)=\"onValueChange($event)\" [disableRipple]=\"disableRipple\"\r\n   [checked]=\"checked\"\r\n  [value]=\"value\">\r\n  <span *ngIf=\"label\" [ngClass]=\"labelPosition === 'before' ? 'label-before' : 'label-after'\">\r\n    <span *ngIf=\"required\" class=\"mat-radio-required\">*</span>\r\n    <span>{{label}}</span>\r\n  </span>\r\n</mat-radio-button>\r\n",
                        providers: [{
                                provide: forms.NG_VALUE_ACCESSOR,
                                useExisting: core.forwardRef((/**
                                 * @return {?}
                                 */
                                function () { return RadioComponent; })),
                                multi: true
                            }],
                        styles: [""]
                    }] }
        ];
        /** @nocollapse */
        RadioComponent.ctorParameters = function () { return []; };
        RadioComponent.propDecorators = {
            checked: [{ type: core.Input }],
            theme: [{ type: core.Input }],
            disableRipple: [{ type: core.Input }],
            disabled: [{ type: core.Input }],
            label: [{ type: core.Input }],
            name: [{ type: core.Input }],
            required: [{ type: core.Input }],
            labelPosition: [{ type: core.Input }],
            margin: [{ type: core.Input }],
            size: [{ type: core.Input }],
            value: [{ type: core.Input }],
            onChange: [{ type: core.Output }]
        };
        return RadioComponent;
    }());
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
    var RadioModule = /** @class */ (function () {
        function RadioModule() {
        }
        /**
         * @return {?}
         */
        RadioModule.forRoot = /**
         * @return {?}
         */
        function () {
            return {
                ngModule: RadioModule,
            };
        };
        RadioModule.decorators = [
            { type: core.NgModule, args: [{
                        declarations: [RadioComponent],
                        imports: [
                            common.CommonModule,
                            material.MatRadioModule
                        ],
                        exports: [RadioComponent]
                    },] }
        ];
        return RadioModule;
    }());

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/components/dialog/dialog.component.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var DialogComponent = /** @class */ (function () {
        function DialogComponent() {
            this.overlay = true;
            this.closeTitle = 'Close';
            this.onCloseClick = new core.EventEmitter();
            this.onBackgroundClick = new core.EventEmitter();
        }
        /**
         * @return {?}
         */
        DialogComponent.prototype.ngOnInit = /**
         * @return {?}
         */
        function () {
        };
        /**
         * @param {?} $event
         * @return {?}
         */
        DialogComponent.prototype.startKeyPress = /**
         * @param {?} $event
         * @return {?}
         */
        function ($event) {
            if ($event.shiftKey && $event.keyCode == 9 && $event.srcElement == this.dialogstart.nativeElement) {
                if (this.returntoend.nativeElement.focus) {
                    this.returntoend.nativeElement.tabindex = "0";
                    this.returntoend.nativeElement.focus();
                }
            }
            else if ($event.keyCode == 27) {
                this.onCloseClick.emit($event);
            }
        };
        /**
         * @param {?} $event
         * @return {?}
         */
        DialogComponent.prototype.endFocus = /**
         * @param {?} $event
         * @return {?}
         */
        function ($event) {
            if (this.dialogstart.nativeElement.focus)
                this.dialogstart.nativeElement.focus();
        };
        /**
         * @param {?} $event
         * @return {?}
         */
        DialogComponent.prototype.returnFocusOut = /**
         * @param {?} $event
         * @return {?}
         */
        function ($event) {
            this.returntoend.nativeElement.tabindex = "-1";
        };
        /**
         * @param {?} $event
         * @return {?}
         */
        DialogComponent.prototype.onCloseHandler = /**
         * @param {?} $event
         * @return {?}
         */
        function ($event) {
            this.onCloseClick.emit($event);
        };
        /**
         * @param {?} $event
         * @return {?}
         */
        DialogComponent.prototype.onBackgroundClickHandler = /**
         * @param {?} $event
         * @return {?}
         */
        function ($event) {
            this.onBackgroundClick.emit($event);
        };
        DialogComponent.decorators = [
            { type: core.Component, args: [{
                        selector: 'dxc-claims-dialog',
                        template: "<dxc-dialog mat-dialog-title cdkDrag cdkDragRootElement=\".cdk-overlay-pane\" cdkDragHandle [overlay]=\"overlay\" [padding]=\"padding\" [isCloseVisible]=\"false\" (onCloseClick)=\"onCloseHandler($event)\"\r\n  (onBackgroundClick)=\"onBackgroundClickHandler($event)\">\r\n  <div #dialogstart (keydown)=\"startKeyPress($event)\" tabindex=\"0\" role=\"dialog\"\r\n    attr.aria-labelledby=\"{{arialabelledby}}\" attr.aria-describedby=\"{{ariadescribedby}}\" attr.aria-modal='true'\r\n    autofocus=\"true\">\r\n    <dxc-claims-button id=\"close\" *ngIf=\"isCloseVisible\" iconname=\"close\" role=\"link\" [border]=\"false\" [title]=\"closeTitle\" (onclick)=\"onCloseHandler($event)\" class=\"closeIcon closeStyle\">\r\n    </dxc-claims-button>\r\n    <ng-content></ng-content>\r\n    <span #returntoend tabindex=\"-1\" (onblur)=\"returnFocusOut($event)\"></span>\r\n    <span #dialogend tabindex=\"0\" (focus)=\"endFocus($event)\"></span>\r\n  </div>\r\n</dxc-dialog>\r\n",
                        styles: ["::ng-deep .dialog .backOverlay{top:0;left:0;right:0;bottom:0;position:fixed;opacity:1;background-color:rgba(0,0,0,.37)!important;-webkit-transition:opacity 225ms cubic-bezier(.4,0,.2,1);transition:opacity 225ms cubic-bezier(.4,0,.2,1)}.closeStyle{z-index:999;top:9px!important;right:5px!important}::ng-deep .dialogContainer{max-height:calc(100% - 32px)!important}"]
                    }] }
        ];
        /** @nocollapse */
        DialogComponent.ctorParameters = function () { return []; };
        DialogComponent.propDecorators = {
            overlay: [{ type: core.Input }],
            isCloseVisible: [{ type: core.Input }],
            padding: [{ type: core.Input }],
            arialabelledby: [{ type: core.Input }],
            ariadescribedby: [{ type: core.Input }],
            closeTitle: [{ type: core.Input }],
            onCloseClick: [{ type: core.Output }],
            onBackgroundClick: [{ type: core.Output }],
            dialogstart: [{ type: core.ViewChild, args: ['dialogstart', { read: core.ElementRef, static: false },] }],
            returntoend: [{ type: core.ViewChild, args: ['returntoend', { read: core.ElementRef, static: false },] }],
            dialogend: [{ type: core.ViewChild, args: ['dialogend', { read: core.ElementRef, static: false },] }]
        };
        return DialogComponent;
    }());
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
    var DialogModule = /** @class */ (function () {
        function DialogModule() {
        }
        /**
         * @return {?}
         */
        DialogModule.forRoot = /**
         * @return {?}
         */
        function () {
            return {
                ngModule: DialogModule
            };
        };
        DialogModule.decorators = [
            { type: core.NgModule, args: [{
                        declarations: [DialogComponent],
                        imports: [
                            common.CommonModule,
                            material.MatTooltipModule,
                            material.MatIconModule,
                            dxcNgxCdk.DXCDialogModule,
                            angularAutofocusFix.AutofocusModule,
                            ButtonModule
                        ],
                        exports: [DialogComponent]
                    },] }
        ];
        return DialogModule;
    }());

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/components/label/label.component.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var LabelComponent = /** @class */ (function () {
        function LabelComponent(changeDetecorRef, configService) {
            var _this = this;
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
            function () {
                if (_this.matTooltip) {
                    _this.matTooltip.hide();
                }
            });
            this.infoShow = (/**
             * @return {?}
             */
            function () {
                if (_this.matTooltip) {
                    _this.matTooltip.show();
                }
            });
            this.requiredFormat = this.configService.configservice !== undefined ? this.configService.configservice.REQUIRED : 0;
        }
        /**
         * @return {?}
         */
        LabelComponent.prototype.ngOnInit = /**
         * @return {?}
         */
        function () {
        };
        /**
         * @param {?} change
         * @return {?}
         */
        LabelComponent.prototype.ngOnChanges = /**
         * @param {?} change
         * @return {?}
         */
        function (change) {
            if (change.text !== undefined
                && (change.text.currentValue !== change.text.previousValue)) {
                this.changeDetecorRef.markForCheck();
            }
        };
        LabelComponent.decorators = [
            { type: core.Component, args: [{
                        selector: 'dxc-claims-label',
                        template: "<div class=\"row ml-0 mr-0 mt-2\">\r\n  <span class=\"col-md col-sm padding-zero\">\r\n    <label id=\"cl_{{id}}\" for=\"{{text}}\" class=\"control-label text-decoration label-mx-width\" matTooltip=\"{{text}}\"\r\n      attr.aria-label=\"{{text}}\" [class.borderlineformat]=\"required && requiredFormat === requiredFormatList.BORDER\"\r\n      [class.underlineformat]=\"required && requiredFormat === requiredFormatList.UNDERLINE\">{{text}}</label>\r\n    <span class=\"col-md col-sm label-accociate padding-zero\">\r\n      <span class=\"required label-required-icon\" *ngIf=\"required && requiredFormat === requiredFormatList.STAR\">*</span>\r\n      <span class=\"label-help-container\">\r\n        <sup id=\"info_{{id}}\" class=\"icon-dxc-wrapper\" *ngIf=\"infoToolTip\" tabindex=\"0\"\r\n          [attr.aria-label]=\"infoToolTipText\" role=\"info\">\r\n          <mat-icon #tooltip1=\"matTooltip\" class=\"mat-icon material-icons infoicon label-icon\"\r\n            [matTooltip]=\"infoToolTipText\" [matTooltipPosition]=\"infoToolTipPos\">info</mat-icon>\r\n        </sup>\r\n      </span>\r\n    </span>\r\n  </span>\r\n\r\n</div>\r\n",
                        changeDetection: core.ChangeDetectionStrategy.OnPush,
                        styles: [".text-decoration{overflow:hidden;white-space:nowrap;text-overflow:ellipsis}.underlineformat{text-decoration:underline;font-weight:800}.borderlineformat{border-left:5px solid red}.required{vertical-align:top;color:red;font-size:100%;font-weight:700}.tooltip{vertical-align:top;font-size:100%;font-weight:700}.infoicon{font-size:17px!important;line-height:2.003}.label-mx-width{max-width:calc(100% - 30px)!important;float:left}.padding-zero{padding:0!important}.label-accociate{position:relative;float:left;margin:0!important;width:30px}.label-accociate .label-help-container,.label-accociate .label-required-icon{position:absolute!important}.label-accociate .label-required-icon{top:-4px!important;left:0!important}.label-accociate .label-help-container{left:10px!important;top:-1px!important}.label-accociate .label-icon{height:16px!important;width:16px!important}"]
                    }] }
        ];
        /** @nocollapse */
        LabelComponent.ctorParameters = function () { return [
            { type: core.ChangeDetectorRef },
            { type: ConfigurationsetupService }
        ]; };
        LabelComponent.propDecorators = {
            text: [{ type: core.Input }],
            id: [{ type: core.Input }],
            required: [{ type: core.Input }],
            infoToolTip: [{ type: core.Input, args: ['infotooltip',] }],
            infoToolTipText: [{ type: core.Input, args: ['infotooltiptext',] }],
            infoToolTipPos: [{ type: core.Input, args: ['infotooltippos',] }],
            showInfoToolTip: [{ type: core.Input, args: ['showinfotooltip',] }],
            matTooltip: [{ type: core.ViewChild, args: ['tooltip1', { static: false },] }]
        };
        return LabelComponent;
    }());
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
    var LabelModule = /** @class */ (function () {
        function LabelModule() {
        }
        /**
         * @return {?}
         */
        LabelModule.forRoot = /**
         * @return {?}
         */
        function () {
            return {
                ngModule: LabelModule
            };
        };
        LabelModule.decorators = [
            { type: core.NgModule, args: [{
                        declarations: [LabelComponent],
                        imports: [
                            common.CommonModule,
                            material.MatTooltipModule,
                            material.MatIconModule
                        ],
                        exports: [LabelComponent]
                    },] }
        ];
        return LabelModule;
    }());

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/components/dropdown/dropdown.component.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var DropdownComponent = /** @class */ (function () {
        function DropdownComponent() {
            var _this = this;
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
            this.onChange = new core.EventEmitter();
            this.onBlur = new core.EventEmitter();
            this.valueChange = new core.EventEmitter();
            this.onSelect = (/**
             * @param {?} val
             * @return {?}
             */
            function (val) { _this.value = val; });
            this.onTouched = (/**
             * @return {?}
             */
            function () { });
            this.iconsToShow = []; //Auxiliar property used to get iconSRC for several values
            //Auxiliar property used to get iconSRC for several values
            this.labeltoShow = []; //The value is not the correct valur to display. Use label instead
            this.defaultInputs = new rxjs.BehaviorSubject({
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
            function (val) { });
            this.onBlurs = (/**
             * @param {?} value
             * @return {?}
             */
            function (value) {
                _this.value = value;
                _this.valueChange.emit(value);
                _this.onChangeRegister(value);
                _this.onBlur.emit(value);
            });
        }
        /**
         * @return {?}
         */
        DropdownComponent.prototype.ngOnInit = /**
         * @return {?}
         */
        function () {
            if (this.multiple) {
                this.renderedValue = this.value || [];
            }
            else {
                this.renderedValue = this.value || '';
            }
        };
        /**
         * @param {?} changes
         * @return {?}
         */
        DropdownComponent.prototype.ngOnChanges = /**
         * @param {?} changes
         * @return {?}
         */
        function (changes) {
        };
        /**
         * @param {?} $event
         * @return {?}
         */
        DropdownComponent.prototype.valueChanged = /**
         * @param {?} $event
         * @return {?}
         */
        function ($event) {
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
        };
        /**
         * @param {?} val
         * @return {?}
         */
        DropdownComponent.prototype.writeValue = /**
         * @param {?} val
         * @return {?}
         */
        function (val) {
            this.value = val;
            this.renderedValue = this.value;
        };
        /**
         * @param {?} fn
         * @return {?}
         */
        DropdownComponent.prototype.registerOnChange = /**
         * @param {?} fn
         * @return {?}
         */
        function (fn) {
            this.onSelect = fn;
        };
        /**
         * @param {?} fn
         * @return {?}
         */
        DropdownComponent.prototype.registerOnTouched = /**
         * @param {?} fn
         * @return {?}
         */
        function (fn) {
            this.onTouched = fn;
        };
        /**
         * @param {?} boolV
         * @return {?}
         */
        DropdownComponent.prototype.setDisabledState = /**
         * @param {?} boolV
         * @return {?}
         */
        function (boolV) {
            this.disabled = boolV;
        };
        /**
         * @param {?} item1
         * @param {?} item2
         * @return {?}
         */
        DropdownComponent.prototype.compareWithFn = /**
         * @param {?} item1
         * @param {?} item2
         * @return {?}
         */
        function (item1, item2) {
            return item1 && item2 ? (item1.value === item2.value && item1.type === item2.type) : item1 === item2;
        };
        DropdownComponent.decorators = [
            { type: core.Component, args: [{
                        selector: 'dxc-claims-dropdown',
                        template: "<dxc-select *ngIf=\"!multiple\" role=\"combobox\" [options]=\"options\" [disabled]=\"disabled\" [value]=\"value\"\r\n  [arialabelledby]=\"arialabelledby\" [multiple]=\"multiple\" [required]=\"required\" [size]=\"size\"\r\n  (onChange)=\"valueChanged($event)\">\r\n</dxc-select>\r\n<mat-form-field appearance=\"fill\" *ngIf=\"multiple\">\r\n  <mat-select [disabled]=\"disabled\" (selectionChange)=\"valueChanged($event)\" disableOptionCentering=\"disableOptionCentering\" [aria-labelledby]=\"arialabelledby\"\r\n    [compareWith]=\"compareWithFn\" multiple [value]=\"value\">\r\n    <mat-option theme role=\"option\" *ngFor=\"let option of options; index as i\" [disabled]=\"disabled\" [value]=\"option\"\r\n      [ngClass]=\"iconPosition === 'after' ? 'icon-after' : 'icon-before'\">\r\n      <img *ngIf=\"option.iconSrc\" src=\"{{ option.iconSrc }}\" />\r\n      <span *ngIf=\"option.label\">{{ option.label }}</span>\r\n    </mat-option>\r\n  </mat-select>\r\n</mat-form-field>\r\n",
                        providers: [{
                                provide: forms.NG_VALUE_ACCESSOR,
                                useExisting: core.forwardRef((/**
                                 * @return {?}
                                 */
                                function () { return DropdownComponent; })),
                                multi: true
                            }],
                        styles: [":host.dxc-dark .menu-buttom-label-wrapper{color:var(--white,#fff);background:var(--black,#000)}:host.dxc-dark .menu-buttom-label-wrapper.menu-opened{background:var(--lightBlack,#212121)}:host.dxc-dark .menu-buttom-label{color:var(--white,#fff)}:host.dxc-dark .arrow-down{border-top:5px solid var(--white,#fff)}:host.dxc-dark .arrow-up{border-bottom:5px solid var(--white,#fff)}:host.dxc-dark button.mat-button.basic{background-color:var(--white,#fff);color:var(--black,#000);border:none}:host.dxc-dark button.mat-button.basic .menu-buttom-label{color:var(--black,#000)}:host.dxc-dark button.mat-button.basic .arrow-down{border-top:5px solid var(--black,#000)}:host.dxc-dark button.mat-button.basic .arrow-up{border-bottom:5px solid var(--black,#000)}::ng-deep .dxc-dropdown-menu.dxc-dark .mat-menu-content{background:var(--black,#000)}::ng-deep .dxc-dropdown-menu.dxc-dark .mat-menu-content .mat-menu-item:hover{color:var(--black,#000);background:var(--darkWhite,#eee)}::ng-deep .dxc-dropdown-menu.dxc-dark .mat-menu-content .mat-menu-item:active{color:var(--white,#fff);background:var(--darkGrey,#666)}::ng-deep .dxc-dropdown-menu.dxc-dark.basic{background-color:var(--white,#fff)}::ng-deep .dxc-dropdown-menu.dxc-dark.basic .mat-menu-content{background-color:var(--white,#fff)}::ng-deep .dxc-dropdown-menu.dxc-dark.basic .mat-menu-content .mat-menu-item{color:var(--black,#000)}"]
                    }] }
        ];
        /** @nocollapse */
        DropdownComponent.ctorParameters = function () { return []; };
        DropdownComponent.propDecorators = {
            className: [{ type: core.HostBinding, args: ["class",] }],
            isLight: [{ type: core.HostBinding, args: ["class.dxc-light",] }],
            isDark: [{ type: core.HostBinding, args: ["class.dxc-dark",] }],
            onlyHasIcons: [{ type: core.HostBinding, args: ["class.select-icons",] }],
            theme: [{ type: core.Input }],
            multiple: [{ type: core.Input }],
            value: [{ type: core.Input }],
            options: [{ type: core.Input }],
            disableRipple: [{ type: core.Input }],
            disabled: [{ type: core.Input }],
            required: [{ type: core.Input }],
            disableOptionCentering: [{ type: core.Input }],
            name: [{ type: core.Input }],
            iconPosition: [{ type: core.Input }],
            label: [{ type: core.Input }],
            margin: [{ type: core.Input }],
            size: [{ type: core.Input }],
            arialabelledby: [{ type: core.Input }],
            onChange: [{ type: core.Output }],
            onBlur: [{ type: core.Output }],
            valueChange: [{ type: core.Output }],
            _dxcSelect: [{ type: core.ViewChild, args: ['dxcSelect', { static: false },] }]
        };
        return DropdownComponent;
    }());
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
    var DropdownModule = /** @class */ (function () {
        function DropdownModule() {
        }
        /**
         * @return {?}
         */
        DropdownModule.forRoot = /**
         * @return {?}
         */
        function () {
            return {
                ngModule: DropdownModule
            };
        };
        DropdownModule.decorators = [
            { type: core.NgModule, args: [{
                        declarations: [DropdownComponent],
                        imports: [
                            common.CommonModule,
                            material.MatSelectModule,
                            material.MatFormFieldModule,
                            forms.FormsModule,
                            dxcNgxCdk.DXCSelectModule
                        ],
                        exports: [DropdownComponent]
                    },] }
        ];
        return DropdownModule;
    }());

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/services/org-tree.service.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var OrgTreeService = /** @class */ (function () {
        function OrgTreeService(uxapicall) {
            this.uxapicall = uxapicall;
        }
        /**
         * @param {?} request
         * @return {?}
         */
        OrgTreeService.prototype.getTreeList = /**
         * @param {?} request
         * @return {?}
         */
        function (request) {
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
        };
        /**
         * @param {?} request
         * @return {?}
         */
        OrgTreeService.prototype.childNodeList = /**
         * @param {?} request
         * @return {?}
         */
        function (request) {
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
        };
        OrgTreeService.decorators = [
            { type: core.Injectable, args: [{
                        providedIn: 'root'
                    },] }
        ];
        /** @nocollapse */
        OrgTreeService.ctorParameters = function () { return [
            { type: HttpcallService }
        ]; };
        /** @nocollapse */ OrgTreeService.ngInjectableDef = core.ɵɵdefineInjectable({ factory: function OrgTreeService_Factory() { return new OrgTreeService(core.ɵɵinject(HttpcallService)); }, token: OrgTreeService, providedIn: "root" });
        return OrgTreeService;
    }());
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
    var TreeComponent = /** @class */ (function () {
        function TreeComponent(helper) {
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
            this.treeDataChange = new core.EventEmitter();
            this.action = new core.EventEmitter();
            this.resultChange = new core.EventEmitter();
            this.registerOnChangeFn = (/**
             * @param {?} val
             * @return {?}
             */
            function (val) { });
            this.registerOnTouchFn = (/**
             * @return {?}
             */
            function () { });
        }
        Object.defineProperty(TreeComponent.prototype, "result", {
            get: /**
             * @return {?}
             */
            function () {
                return this.resultValue;
            },
            set: /**
             * @param {?} val
             * @return {?}
             */
            function (val) {
                this.resultValue = val;
                this.resultChange.emit(this.resultValue);
                this.registerOnChangeFn(this.resultValue);
            },
            enumerable: true,
            configurable: true
        });
        /**
         * @return {?}
         */
        TreeComponent.prototype.ngOnInit = /**
         * @return {?}
         */
        function () {
            this.populateTree();
        };
        /**
         * @param {?} changes
         * @return {?}
         */
        TreeComponent.prototype.ngOnChanges = /**
         * @param {?} changes
         * @return {?}
         */
        function (changes) {
            if (changes.reload !== undefined && (changes.reload.firstChange ||
                (changes.reload.currentValue !== changes.reload.previousValue))) {
                if (this.reload) {
                    if (this.allowCheckbox == true)
                        $('#treecontainer').jstree('destroy');
                    this.populateTree(null, null, { reload: true });
                    this.reload = false;
                }
            }
        };
        /**
         * @private
         * @param {?=} level
         * @param {?=} type
         * @param {?=} config
         * @return {?}
         */
        TreeComponent.prototype.populateTree = /**
         * @private
         * @param {?=} level
         * @param {?=} type
         * @param {?=} config
         * @return {?}
         */
        function (level, type, config) {
            var _this = this;
            this.helper.getTreeList(this.treeRequest).subscribe((/**
             * @param {?} response
             * @return {?}
             */
            function (response) {
                /** @type {?} */
                var topNode = _this.topNode;
                topNode[0].children = response.client;
                _this.errorText = response.errorText;
                _this.treeData = response;
                _this.treeDataChange.emit(response);
                _this.treeDOM(topNode, config);
                _this.action.emit(EAction.ONREADY);
            }));
        };
        /**
         * @param {?} data
         * @param {?} config
         * @return {?}
         */
        TreeComponent.prototype.treeDOM = /**
         * @param {?} data
         * @param {?} config
         * @return {?}
         */
        function (data, config) {
            if (config && config.reload) {
                if (!$('#treecontainer').jstree(true)) {
                    this.CreateTreeDOM(data);
                }
                else {
                    /** @type {?} */
                    var self_1 = this;
                    $('#treecontainer').jstree(true).settings.core.data = (/**
                     * @param {?} obj
                     * @param {?} cb
                     * @return {?}
                     */
                    function (obj, cb) {
                        var _this = this;
                        if (obj.id === '#') {
                            cb.call(this, data);
                            $('#treecontainer').jstree(true)._data.core.state.core.open = [];
                        }
                        else {
                            // this.rghChildNode.parentFuncId = obj.original.id;
                            /** @type {?} */
                            var requestI = {
                                url: obj.original._links.children.href,
                                methodtype: EMethod.GET
                            };
                            self_1.helper.childNodeList(requestI).subscribe((/**
                             * @param {?} childNode
                             * @return {?}
                             */
                            function (childNode) {
                                cb.call(_this, childNode);
                            }));
                        }
                    });
                    $('#treecontainer').jstree().refresh();
                }
            }
            else {
                this.CreateTreeDOM(data);
            }
        };
        /**
         * @param {?} data
         * @return {?}
         */
        TreeComponent.prototype.CreateTreeDOM = /**
         * @param {?} data
         * @return {?}
         */
        function (data) {
            var _this = this;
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
                        var _this = this;
                        if (obj.id === '#') {
                            cb.call(this, data);
                        }
                        else {
                            /** @type {?} */
                            var requestI = {
                                url: obj.original._links.children.href,
                                methodtype: EMethod.GET
                            };
                            self.helper.childNodeList(requestI).subscribe((/**
                             * @param {?} childNode
                             * @return {?}
                             */
                            function (childNode) {
                                cb.call(_this, childNode);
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
            function (e, node) {
                if (_this.allowCheckbox != true) {
                    if (node.action === 'select_node') {
                        _this.result = (/** @type {?} */ (node.node.original));
                        _this.action.emit(EAction.SELECT);
                    }
                }
            }));
            $('#treecontainer').on('click', '.jstree-disabled', (/**
             * @param {?} e
             * @param {?} data
             * @return {?}
             */
            function (e, data) {
                if (_this.allowCheckbox != true) {
                    /** @type {?} */
                    var nodeModel = new Object();
                    /** @type {?} */
                    var nodeId = e.currentTarget.id.split('_')[0];
                    if (nodeId) {
                        /** @type {?} */
                        var jstreeDomModel = $('#treecontainer').jstree(true)._model.data;
                        if (jstreeDomModel) {
                            nodeModel = jstreeDomModel[nodeId].original;
                        }
                    }
                    if (nodeModel['id']) {
                        _this.result = (/** @type {?} */ (nodeModel));
                        _this.action.emit(EAction.SELECT);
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
            function (e, data) {
                if (_this.allowMultipleSelection == true) {
                    _this.result = [];
                    /** @type {?} */
                    var selectedNodes = $('#treecontainer').jstree(true).get_checked();
                    selectedNodes.forEach((/**
                     * @param {?} element
                     * @return {?}
                     */
                    function (element) {
                        ((/** @type {?} */ (_this.result))).push((/** @type {?} */ ($('#treecontainer').jstree(true)._model.data[element].original)));
                    }));
                }
                else {
                    if (data.node.state.checked)
                        _this.result = (/** @type {?} */ (data.node.original));
                    else
                        _this.result = (/** @type {?} */ ({}));
                    _this.action.emit(EAction.CHECKED);
                }
            }));
        };
        /**
         * @return {?}
         */
        TreeComponent.prototype.getPlugins = /**
         * @return {?}
         */
        function () {
            /** @type {?} */
            var plugins = ['contextmenu', 'themes', 'json_data'];
            if (this.allowCheckbox == true) {
                plugins.push("checkbox");
            }
            return plugins;
        };
        /**
         * @return {?}
         */
        TreeComponent.prototype.getCheckboxProperties = /**
         * @return {?}
         */
        function () {
            /** @type {?} */
            var properties = {};
            if (this.allowCheckbox == true && this.checkboxProperty != null && Object.keys(this.checkboxProperty).length > 0) {
                Object.assign(properties, this.checkboxProperty);
            }
            return properties;
        };
        /**
         * @param {?} val
         * @return {?}
         */
        TreeComponent.prototype.writeValue = /**
         * @param {?} val
         * @return {?}
         */
        function (val) {
            this.resultValue = val;
        };
        /**
         * @param {?} fn
         * @return {?}
         */
        TreeComponent.prototype.registerOnChange = /**
         * @param {?} fn
         * @return {?}
         */
        function (fn) {
            this.registerOnChangeFn = fn;
        };
        /**
         * @param {?} fn
         * @return {?}
         */
        TreeComponent.prototype.registerOnTouched = /**
         * @param {?} fn
         * @return {?}
         */
        function (fn) {
            this.registerOnTouchFn = fn;
        };
        /**
         * @param {?} node
         * @return {?}
         */
        TreeComponent.prototype.reportMenu = /**
         * @param {?} node
         * @return {?}
         */
        function (node) {
            var _this = this;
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
                            function (node) { _this.expandTreeNode(node); }),
                            _class: 'class',
                            level: { value: 'CO', text: 'Company', id: 1006, level: 2 },
                            _disabled: (/**
                             * @param {?} node
                             * @return {?}
                             */
                            function (node) {
                                return _this.disableNodeLevel(node);
                            })
                        },
                        operation: {
                            label: 'Operation',
                            action: (/**
                             * @param {?} node
                             * @return {?}
                             */
                            function (node) { _this.expandTreeNode(node); }),
                            _class: 'class',
                            level: { value: 'O', text: 'Operation', id: 1007, level: 3 },
                            _disabled: (/**
                             * @param {?} node
                             * @return {?}
                             */
                            function (node) {
                                return _this.disableNodeLevel(node);
                            })
                        },
                        region: {
                            label: 'Region',
                            action: (/**
                             * @param {?} node
                             * @return {?}
                             */
                            function (node) { _this.expandTreeNode(node); }),
                            _class: 'class',
                            level: { value: 'R', text: 'Region', id: 1008, level: 4 },
                            _disabled: (/**
                             * @param {?} node
                             * @return {?}
                             */
                            function (node) {
                                return _this.disableNodeLevel(node);
                            })
                        },
                        division: {
                            label: 'Division',
                            action: (/**
                             * @param {?} node
                             * @return {?}
                             */
                            function (node) { _this.expandTreeNode(node); }),
                            _class: 'class',
                            level: { value: 'D', text: 'Division', id: 1009, level: 5 },
                            _disabled: (/**
                             * @param {?} node
                             * @return {?}
                             */
                            function (node) {
                                return _this.disableNodeLevel(node);
                            })
                        },
                        location: {
                            label: 'Location',
                            action: (/**
                             * @param {?} node
                             * @return {?}
                             */
                            function (node) { _this.expandTreeNode(node); }),
                            _class: 'class',
                            level: { value: 'L', text: 'Location', id: 1010, level: 6 },
                            _disabled: (/**
                             * @param {?} node
                             * @return {?}
                             */
                            function (node) {
                                return _this.disableNodeLevel(node);
                            })
                        },
                        facility: {
                            label: 'Facility',
                            action: (/**
                             * @param {?} node
                             * @return {?}
                             */
                            function (node) { _this.expandTreeNode(node); }),
                            _class: 'class',
                            level: { value: 'F', text: 'Facility', id: 1011, level: 7 },
                            _disabled: (/**
                             * @param {?} node
                             * @return {?}
                             */
                            function (node) {
                                return _this.disableNodeLevel(node);
                            })
                        },
                        department: {
                            label: 'Department',
                            action: (/**
                             * @param {?} node
                             * @return {?}
                             */
                            function (node) { _this.expandTreeNode(node); }),
                            _class: 'class',
                            level: { value: 'DT', text: 'Department', id: 1012, level: 8 },
                            _disabled: (/**
                             * @param {?} node
                             * @return {?}
                             */
                            function (node) {
                                return _this.disableNodeLevel(node);
                            })
                        }
                    }
                }
            };
        };
        /**
         * @param {?} node
         * @return {?}
         */
        TreeComponent.prototype.expandTreeNode = /**
         * @param {?} node
         * @return {?}
         */
        function (node) {
            /** @type {?} */
            var inst = $.jstree.reference(node.reference);
            /** @type {?} */
            var item = inst.get_node(node.reference);
            /** @type {?} */
            var level = node.item.level;
        };
        /**
         * @param {?} node
         * @return {?}
         */
        TreeComponent.prototype.disableNodeLevel = /**
         * @param {?} node
         * @return {?}
         */
        function (node) {
            /** @type {?} */
            var inst = $.jstree.reference(node.reference);
            /** @type {?} */
            var item = inst.get_node(node.reference);
            /** @type {?} */
            var level = node.item.level;
        };
        TreeComponent.decorators = [
            { type: core.Component, args: [{
                        selector: 'dxc-claims-org-tree',
                        template: "<div id=\"treecontainer\" style=\"max-height: calc(100vh - 320px); min-height: 315px; overflow-y: auto;\"></div>",
                        providers: [{
                                provide: forms.NG_VALUE_ACCESSOR,
                                useExisting: core.forwardRef((/**
                                 * @return {?}
                                 */
                                function () { return TreeComponent; })),
                                multi: true
                            }],
                        styles: [".jstree-node{display:block;margin:0;padding:0;list-style-type:none;list-style-image:none;white-space:nowrap}.jstree-children,.jstree-container-ul{display:block;margin:0;padding:0;list-style-type:none;list-style-image:none}.jstree-anchor{display:inline-block;color:#000;white-space:nowrap;padding:0 4px 0 1px;margin:0;vertical-align:top;text-decoration:none;color:inherit}.jstree-anchor:focus{outline:0}.jstree-anchor:active,.jstree-anchor:hover,.jstree-anchor:link,.jstree-anchor:visited{text-decoration:none;color:inherit}.jstree-anchor>.jstree-themeicon{margin-right:2px}.jstree-anchor>.jstree-themeicon-hidden{display:none}.jstree-icon,.jstree-icon:empty{display:inline-block;text-decoration:none;margin:0;padding:0;vertical-align:top;text-align:center}.jstree-ocl{cursor:pointer}.jstree-leaf>.jstree-ocl{cursor:default}.jstree .jstree-open>.jstree-children{display:block}.jstree .jstree-closed>.jstree-children,.jstree .jstree-leaf>.jstree-children,.jstree-hidden,.jstree-no-icons .jstree-themeicon,.jstree-node.jstree-hidden{display:none}.jstree-rtl .jstree-anchor{padding:0 1px 0 4px}.jstree-rtl .jstree-anchor>.jstree-themeicon{margin-left:2px;margin-right:0}.jstree-rtl .jstree-node{margin-left:0}.jstree-rtl .jstree-container-ul>.jstree-node{margin-right:0}.jstree-wholerow-ul{position:relative;display:inline-block;min-width:100%}.jstree-wholerow-ul .jstree-leaf>.jstree-ocl{cursor:pointer}.jstree-wholerow-ul .jstree-anchor,.jstree-wholerow-ul .jstree-icon{position:relative}.jstree-wholerow-ul .jstree-wholerow{width:100%;cursor:pointer;position:absolute;left:0;-webkit-user-select:none;-moz-user-select:none;-ms-user-select:none;user-select:none}.jstree-contextmenu .jstree-anchor{-webkit-user-select:none;-webkit-touch-callout:none}.vakata-context{display:none;margin:0;padding:2px;position:absolute;background:#f5f5f5;border:1px solid #979797;box-shadow:2px 2px 2px #999}.vakata-context ul{margin:-2.7em 0 0 -4px;padding:2px;position:absolute;background:#f5f5f5;border:1px solid #979797;box-shadow:2px 2px 2px #999;list-style:none;left:100%}.vakata-context .vakata-context-right ul{left:auto;right:100%;margin-left:auto;margin-right:-4px}.vakata-context li{list-style:none}.vakata-context li>a{display:block;padding:0 2em;text-decoration:none;width:auto;color:#000;white-space:nowrap;line-height:2.4em;text-shadow:1px 1px 0 #fff;border-radius:1px}.vakata-context li>a:hover{position:relative;background-color:#e8eff7;box-shadow:0 0 2px #0a6aa1}.vakata-context li>a:focus{outline:0}.vakata-context li>a>i{text-decoration:none;display:inline-block;width:2.4em;height:2.4em;background:0 0;margin:0 0 0 -2em;vertical-align:top;text-align:center;line-height:2.4em}.vakata-context li>a>i:empty{width:2.4em;line-height:2.4em}.vakata-context li>a .vakata-contextmenu-sep{display:inline-block;width:1px;height:2.4em;background:#fff;margin:0 .5em 0 0;border-left:1px solid #e2e3e3}.vakata-context li>a.vakata-context-parent{background-image:url(data:image/gif;base64,R0lGODlhCwAHAIAAACgoKP///yH5BAEAAAEALAAAAAALAAcAAAIORI4JlrqN1oMSnmmZDQUAOw==);background-position:right center;background-repeat:no-repeat}.vakata-context .vakata-context-hover>a{position:relative;background-color:#e8eff7;box-shadow:0 0 2px #0a6aa1}.vakata-context .vakata-context-separator>a,.vakata-context .vakata-context-separator>a:hover{background:#fff;border:0;border-top:1px solid #e2e3e3;height:1px;min-height:1px;max-height:1px;padding:0;margin:0 0 0 2.4em;border-left:1px solid #e0e0e0;text-shadow:0 0 0 transparent;box-shadow:0 0 0 transparent;border-radius:0}.vakata-context .vakata-contextmenu-disabled a,.vakata-context .vakata-contextmenu-disabled a:hover{color:silver;background-color:transparent;border:0;box-shadow:0 0 0}.vakata-context .vakata-contextmenu-disabled>a>i{-webkit-filter:grayscale(100%);filter:grayscale(100%)}.vakata-context .vakata-contextmenu-shortcut{font-size:.8em;color:silver;opacity:.5;display:none}.vakata-context-rtl ul{left:auto;right:100%;margin-left:auto;margin-right:-4px}.vakata-context-rtl li>a.vakata-context-parent{background-image:url(data:image/gif;base64,R0lGODlhCwAHAIAAACgoKP///yH5BAEAAAEALAAAAAALAAcAAAINjI+AC7rWHIsPtmoxLAA7);background-position:left center;background-repeat:no-repeat}.vakata-context-rtl li>a>i{margin:0 -2em 0 0}.vakata-context-rtl li>a .vakata-contextmenu-sep{margin:0 0 0 .5em;border-left-color:#fff;background:#e2e3e3}.vakata-context-rtl .vakata-context-separator>a{margin:0 2.4em 0 0;border-left:0;border-right:1px solid #e2e3e3}.vakata-context-rtl .vakata-context-left ul{right:auto;left:100%;margin-left:-4px;margin-right:auto}#jstree-marker{position:absolute;top:0;left:0;margin:-5px 0 0;padding:0;border-right:0;border-top:5px solid transparent;border-bottom:5px solid transparent;border-left:5px solid;width:0;height:0;font-size:0;line-height:0}#jstree-dnd{line-height:16px;margin:0;padding:4px}#jstree-dnd .jstree-icon{display:inline-block;text-decoration:none;margin:0 2px 0 0;padding:0;width:16px;height:16px}#jstree-dnd .jstree-copy{display:inline-block;text-decoration:none;margin:0 2px;padding:0;width:16px;height:16px}#jstree-dnd .jstree-ok{background:green}#jstree-dnd .jstree-er{background:red}.jstree-default .jstree-node{background-color:transparent;min-height:24px;line-height:24px;margin-left:24px;min-width:24px;background-image:url(32px.png);background-position:-292px -4px;background-repeat:repeat-y}.jstree-default .jstree-icon{background-repeat:no-repeat;background-color:transparent;width:24px;height:24px;line-height:24px;background-image:url(32px.png)}.jstree-default .jstree-icon:empty{width:24px;height:24px;line-height:24px}.jstree-default .jstree-anchor{-webkit-transition:background-color .15s,box-shadow .15s;transition:background-color .15s,box-shadow .15s;line-height:24px;height:24px}.jstree-default .jstree-anchor>.jstree-undetermined{background-position:-196px -4px}.jstree-default .jstree-anchor>.jstree-undetermined:hover{background-position:-196px -36px}.jstree-default .jstree-animated{-webkit-transition:background-color .15s,box-shadow .15s;transition:background-color .15s,box-shadow .15s}.jstree-default .jstree-wholerow{-webkit-transition:background-color .15s,box-shadow .15s;transition:background-color .15s,box-shadow .15s;box-sizing:border-box;height:24px}.jstree-default .jstree-context,.jstree-default .jstree-hovered{box-shadow:inset 0 0 1px #ccc}.jstree-default .jstree-clicked{background:#beebff;border-radius:2px;box-shadow:inset 0 0 1px #999}.jstree-default .jstree-no-icons .jstree-anchor>.jstree-themeicon{display:none}.jstree-default .jstree-disabled{background:0 0;color:#666}.jstree-default .jstree-disabled>.jstree-icon{opacity:.8;filter:url(\"data:image/svg+xml;utf8,<svg xmlns='http://www.w3.org/2000/svg'><filter id='jstree-grayscale'><feColorMatrix type='matrix' values='0.3333 0.3333 0.3333 0 0 0.3333 0.3333 0.3333 0 0 0.3333 0.3333 0.3333 0 0 0 0 0 1 0'/></filter></svg>#jstree-grayscale\");filter:gray;-webkit-filter:grayscale(100%)}.jstree-default .jstree-disabled.jstree-hovered{background:0 0;box-shadow:none}.jstree-default .jstree-disabled.jstree-clicked{background:#efefef}.jstree-default .jstree-search{font-style:italic;color:#8b0000;font-weight:700}.jstree-default .jstree-no-checkboxes .jstree-checkbox{display:none!important}.jstree-default>.jstree-striped{min-width:100%;display:inline-block;background:url(data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAAAEAAAAkCAMAAAB/qqA+AAAABlBMVEUAAAAAAAClZ7nPAAAAAnRSTlMNAMM9s3UAAAAXSURBVHjajcEBAQAAAIKg/H/aCQZ70AUBjAATb6YPDgAAAABJRU5ErkJggg==) left top/auto 48px}.jstree-default>.jstree-wholerow-ul .jstree-clicked,.jstree-default>.jstree-wholerow-ul .jstree-hovered{background:0 0;box-shadow:none;border-radius:0}.jstree-default .jstree-wholerow-hovered{background:#e7f4f9}.jstree-default .jstree-wholerow-clicked{background:#beebff;background:-webkit-gradient(linear,left top,left bottom,from(#beebff),to(#a8e4ff));background:linear-gradient(to bottom,#beebff 0,#a8e4ff 100%)}.jstree-default .jstree-last{background:0 0}.jstree-default .jstree-open>.jstree-ocl{background-position:-132px -4px}.jstree-default .jstree-closed>.jstree-ocl{background-position:-100px -4px}.jstree-default .jstree-leaf>.jstree-ocl{background-position:-68px -4px}.jstree-default .jstree-themeicon{background-position:-260px -4px}.jstree-default>.jstree-no-dots .jstree-leaf>.jstree-ocl,.jstree-default>.jstree-no-dots .jstree-node{background:0 0}.jstree-default>.jstree-no-dots .jstree-open>.jstree-ocl{background-position:-36px -4px}.jstree-default>.jstree-no-dots .jstree-closed>.jstree-ocl{background-position:-4px -4px}.jstree-default .jstree-checkbox{background-position:-164px -4px}.jstree-default .jstree-checkbox:hover{background-position:-164px -36px}.jstree-default .jstree-checked>.jstree-checkbox{background-position:-228px -4px}.jstree-default .jstree-checked>.jstree-checkbox:hover{background-position:-228px -36px}.jstree-default .jstree-checkbox-disabled{opacity:.8;filter:url(\"data:image/svg+xml;utf8,<svg xmlns='http://www.w3.org/2000/svg'><filter id='jstree-grayscale'><feColorMatrix type='matrix' values='0.3333 0.3333 0.3333 0 0 0.3333 0.3333 0.3333 0 0 0.3333 0.3333 0.3333 0 0 0 0 0 1 0'/></filter></svg>#jstree-grayscale\");filter:gray;-webkit-filter:grayscale(100%)}.jstree-default .jstree-themeicon-custom{background-color:transparent;background-image:none;background-position:0 0}.jstree-default>.jstree-container-ul .jstree-loading>.jstree-ocl{background:url(throbber.gif) center center no-repeat}.jstree-default>.jstree-container-ul>.jstree-node{margin-left:0;margin-right:0}.jstree-default .jstree-file{background:url(32px.png) -100px -68px no-repeat}.jstree-default .jstree-folder{background:url(32px.png) -260px -4px no-repeat}.jstree-default .jstree-ellipsis{overflow:hidden}.jstree-default .jstree-ellipsis .jstree-anchor{width:calc(100% - 29px);text-overflow:ellipsis;overflow:hidden}.jstree-default.jstree-checkbox-no-clicked .jstree-clicked{background:0 0;box-shadow:none}.jstree-default.jstree-checkbox-no-clicked .jstree-clicked.jstree-hovered{background:#e7f4f9}.jstree-default.jstree-checkbox-no-clicked>.jstree-wholerow-ul .jstree-wholerow-clicked{background:0 0}.jstree-default.jstree-checkbox-no-clicked>.jstree-wholerow-ul .jstree-wholerow-clicked.jstree-wholerow-hovered{background:#e7f4f9}.jstree-default.jstree-rtl .jstree-node{margin-right:24px;background-position:100% 1px;background-repeat:repeat-y;background-image:url(data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAABgAAAACAQMAAAB49I5GAAAABlBMVEUAAAAdHRvEkCwcAAAAAXRSTlMAQObYZgAAAAxJREFUCNdjAAMOBgAAGAAJMwQHdQAAAABJRU5ErkJggg==)}.jstree-default.jstree-rtl .jstree-last{background:0 0}.jstree-default.jstree-rtl .jstree-open>.jstree-ocl{background-position:-132px -36px}.jstree-default.jstree-rtl .jstree-closed>.jstree-ocl{background-position:-100px -36px}.jstree-default.jstree-rtl .jstree-leaf>.jstree-ocl{background-position:-68px -36px}.jstree-default.jstree-rtl>.jstree-no-dots .jstree-leaf>.jstree-ocl,.jstree-default.jstree-rtl>.jstree-no-dots .jstree-node{background:0 0}.jstree-default.jstree-rtl>.jstree-no-dots .jstree-open>.jstree-ocl{background-position:-36px -36px}.jstree-default.jstree-rtl>.jstree-no-dots .jstree-closed>.jstree-ocl{background-position:-4px -36px}.jstree-default.jstree-checkbox-selection .jstree-clicked>.jstree-checkbox{background-position:-228px -4px}.jstree-default.jstree-checkbox-selection .jstree-clicked>.jstree-checkbox:hover{background-position:-228px -36px}#jstree-dnd.jstree-default{line-height:24px;padding:0 4px}#jstree-dnd.jstree-default .jstree-ok{background-image:url(32px.png);background-repeat:no-repeat;background-color:transparent;background-position:-4px -68px}#jstree-dnd.jstree-default .jstree-er{background-image:url(32px.png);background-repeat:no-repeat;background-color:transparent;background-position:-36px -68px}#jstree-dnd.jstree-default i{background:0 0;width:24px;height:24px;line-height:24px}.jstree-default-small .jstree-node{min-height:18px;line-height:18px;margin-left:18px;min-width:18px;background-image:url(32px.png);background-position:-295px -7px;background-repeat:repeat-y}.jstree-default-small .jstree-anchor{line-height:18px;height:18px}.jstree-default-small .jstree-anchor>.jstree-undetermined{background-position:-199px -7px}.jstree-default-small .jstree-anchor>.jstree-undetermined:hover{background-position:-199px -39px}.jstree-default-small .jstree-icon{width:18px;height:18px;line-height:18px;background-image:url(32px.png)}.jstree-default-small .jstree-icon:empty{width:18px;height:18px;line-height:18px}.jstree-default-small .jstree-wholerow{height:18px}.jstree-default-small .jstree-last{background:0 0}.jstree-default-small .jstree-open>.jstree-ocl{background-position:-135px -7px}.jstree-default-small .jstree-closed>.jstree-ocl{background-position:-103px -7px}.jstree-default-small .jstree-leaf>.jstree-ocl{background-position:-71px -7px}.jstree-default-small .jstree-themeicon{background-position:-263px -7px}.jstree-default-small>.jstree-no-dots .jstree-leaf>.jstree-ocl,.jstree-default-small>.jstree-no-dots .jstree-node{background:0 0}.jstree-default-small>.jstree-no-dots .jstree-open>.jstree-ocl{background-position:-39px -7px}.jstree-default-small>.jstree-no-dots .jstree-closed>.jstree-ocl{background-position:-7px -7px}.jstree-default-small .jstree-disabled,.jstree-default-small .jstree-disabled.jstree-hovered{background:0 0}.jstree-default-small .jstree-disabled.jstree-clicked{background:#efefef}.jstree-default-small .jstree-checkbox{background-position:-167px -7px}.jstree-default-small .jstree-checkbox:hover{background-position:-167px -39px}.jstree-default-small .jstree-checked>.jstree-checkbox{background-position:-231px -7px}.jstree-default-small .jstree-checked>.jstree-checkbox:hover{background-position:-231px -39px}.jstree-default-small .jstree-checkbox-disabled{opacity:.8;filter:url(\"data:image/svg+xml;utf8,<svg xmlns='http://www.w3.org/2000/svg'><filter id='jstree-grayscale'><feColorMatrix type='matrix' values='0.3333 0.3333 0.3333 0 0 0.3333 0.3333 0.3333 0 0 0.3333 0.3333 0.3333 0 0 0 0 0 1 0'/></filter></svg>#jstree-grayscale\");filter:gray;-webkit-filter:grayscale(100%)}.jstree-default-small>.jstree-striped{background-size:auto 36px}.jstree-default-small .jstree-themeicon-custom{background-color:transparent;background-image:none;background-position:0 0}.jstree-default-small>.jstree-container-ul .jstree-loading>.jstree-ocl{background:url(throbber.gif) center center no-repeat}.jstree-default-small>.jstree-container-ul>.jstree-node{margin-left:0;margin-right:0}.jstree-default-small .jstree-file{background:url(32px.png) -103px -71px no-repeat}.jstree-default-small .jstree-folder{background:url(32px.png) -263px -7px no-repeat}.jstree-default-small .jstree-ellipsis{overflow:hidden}.jstree-default-small .jstree-ellipsis .jstree-anchor{width:calc(100% - 23px);text-overflow:ellipsis;overflow:hidden}.jstree-default-small.jstree-rtl .jstree-node{margin-right:18px;background-position:100% 1px;background-repeat:repeat-y;background-image:url(data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAABIAAAACAQMAAABv1h6PAAAABlBMVEUAAAAdHRvEkCwcAAAAAXRSTlMAQObYZgAAAAxJREFUCNdjAAMHBgAAiABBI4gz9AAAAABJRU5ErkJggg==)}.jstree-default-small.jstree-rtl .jstree-last{background:0 0}.jstree-default-small.jstree-rtl .jstree-open>.jstree-ocl{background-position:-135px -39px}.jstree-default-small.jstree-rtl .jstree-closed>.jstree-ocl{background-position:-103px -39px}.jstree-default-small.jstree-rtl .jstree-leaf>.jstree-ocl{background-position:-71px -39px}.jstree-default-small.jstree-rtl>.jstree-no-dots .jstree-leaf>.jstree-ocl,.jstree-default-small.jstree-rtl>.jstree-no-dots .jstree-node{background:0 0}.jstree-default-small.jstree-rtl>.jstree-no-dots .jstree-open>.jstree-ocl{background-position:-39px -39px}.jstree-default-small.jstree-rtl>.jstree-no-dots .jstree-closed>.jstree-ocl{background-position:-7px -39px}.jstree-default-small.jstree-checkbox-selection .jstree-clicked>.jstree-checkbox{background-position:-231px -7px}.jstree-default-small.jstree-checkbox-selection .jstree-clicked>.jstree-checkbox:hover{background-position:-231px -39px}#jstree-dnd.jstree-default-small{line-height:18px;padding:0 4px}#jstree-dnd.jstree-default-small .jstree-ok{background-image:url(32px.png);background-repeat:no-repeat;background-color:transparent;background-position:-7px -71px}#jstree-dnd.jstree-default-small .jstree-er{background-image:url(32px.png);background-repeat:no-repeat;background-color:transparent;background-position:-39px -71px}#jstree-dnd.jstree-default-small i{background:0 0;width:18px;height:18px;line-height:18px}.jstree-default-large .jstree-node{min-height:32px;line-height:32px;margin-left:32px;min-width:32px;background-image:url(32px.png);background-position:-288px 0;background-repeat:repeat-y}.jstree-default-large .jstree-anchor{line-height:32px;height:32px}.jstree-default-large .jstree-anchor>.jstree-undetermined{background-position:-192px 0}.jstree-default-large .jstree-anchor>.jstree-undetermined:hover{background-position:-192px -32px}.jstree-default-large .jstree-icon{width:32px;height:32px;line-height:32px;background-image:url(32px.png)}.jstree-default-large .jstree-icon:empty{width:32px;height:32px;line-height:32px}.jstree-default-large .jstree-wholerow{height:32px}.jstree-default-large .jstree-last{background:0 0}.jstree-default-large .jstree-open>.jstree-ocl{background-position:-128px 0}.jstree-default-large .jstree-closed>.jstree-ocl{background-position:-96px 0}.jstree-default-large .jstree-leaf>.jstree-ocl{background-position:-64px 0}.jstree-default-large .jstree-themeicon{background-position:-256px 0}.jstree-default-large>.jstree-no-dots .jstree-leaf>.jstree-ocl,.jstree-default-large>.jstree-no-dots .jstree-node{background:0 0}.jstree-default-large>.jstree-no-dots .jstree-open>.jstree-ocl{background-position:-32px 0}.jstree-default-large>.jstree-no-dots .jstree-closed>.jstree-ocl{background-position:0 0}.jstree-default-large .jstree-disabled,.jstree-default-large .jstree-disabled.jstree-hovered{background:0 0}.jstree-default-large .jstree-disabled.jstree-clicked{background:#efefef}.jstree-default-large .jstree-checkbox{background-position:-160px 0}.jstree-default-large .jstree-checkbox:hover{background-position:-160px -32px}.jstree-default-large .jstree-checked>.jstree-checkbox{background-position:-224px 0}.jstree-default-large .jstree-checked>.jstree-checkbox:hover{background-position:-224px -32px}.jstree-default-large .jstree-checkbox-disabled{opacity:.8;filter:url(\"data:image/svg+xml;utf8,<svg xmlns='http://www.w3.org/2000/svg'><filter id='jstree-grayscale'><feColorMatrix type='matrix' values='0.3333 0.3333 0.3333 0 0 0.3333 0.3333 0.3333 0 0 0.3333 0.3333 0.3333 0 0 0 0 0 1 0'/></filter></svg>#jstree-grayscale\");filter:gray;-webkit-filter:grayscale(100%)}.jstree-default-large>.jstree-striped{background-size:auto 64px}.jstree-default-large .jstree-themeicon-custom{background-color:transparent;background-image:none;background-position:0 0}.jstree-default-large>.jstree-container-ul .jstree-loading>.jstree-ocl{background:url(throbber.gif) center center no-repeat}.jstree-default-large>.jstree-container-ul>.jstree-node{margin-left:0;margin-right:0}.jstree-default-large .jstree-file{background:url(32px.png) -96px -64px no-repeat}.jstree-default-large .jstree-folder{background:url(32px.png) -256px 0 no-repeat}.jstree-default-large .jstree-ellipsis{overflow:hidden}.jstree-default-large .jstree-ellipsis .jstree-anchor{width:calc(100% - 37px);text-overflow:ellipsis;overflow:hidden}.jstree-default-large.jstree-rtl .jstree-node{margin-right:32px;background-position:100% 1px;background-repeat:repeat-y;background-image:url(data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAACAAAAACAQMAAAAD0EyKAAAABlBMVEUAAAAdHRvEkCwcAAAAAXRSTlMAQObYZgAAAAxJREFUCNdjgIIGBgABCgCBvVLXcAAAAABJRU5ErkJggg==)}.jstree-default-large.jstree-rtl .jstree-last{background:0 0}.jstree-default-large.jstree-rtl .jstree-open>.jstree-ocl{background-position:-128px -32px}.jstree-default-large.jstree-rtl .jstree-closed>.jstree-ocl{background-position:-96px -32px}.jstree-default-large.jstree-rtl .jstree-leaf>.jstree-ocl{background-position:-64px -32px}.jstree-default-large.jstree-rtl>.jstree-no-dots .jstree-leaf>.jstree-ocl,.jstree-default-large.jstree-rtl>.jstree-no-dots .jstree-node{background:0 0}.jstree-default-large.jstree-rtl>.jstree-no-dots .jstree-open>.jstree-ocl{background-position:-32px -32px}.jstree-default-large.jstree-rtl>.jstree-no-dots .jstree-closed>.jstree-ocl{background-position:0 -32px}.jstree-default-large.jstree-checkbox-selection .jstree-clicked>.jstree-checkbox{background-position:-224px 0}.jstree-default-large.jstree-checkbox-selection .jstree-clicked>.jstree-checkbox:hover{background-position:-224px -32px}#jstree-dnd.jstree-default-large{line-height:32px;padding:0 4px}#jstree-dnd.jstree-default-large .jstree-ok{background-image:url(32px.png);background-repeat:no-repeat;background-color:transparent;background-position:0 -64px}#jstree-dnd.jstree-default-large .jstree-er{background-image:url(32px.png);background-repeat:no-repeat;background-color:transparent;background-position:-32px -64px}#jstree-dnd.jstree-default-large i{background:0 0;width:32px;height:32px;line-height:32px}@media (max-width:768px){#jstree-dnd.jstree-dnd-responsive{line-height:40px;font-weight:700;font-size:1.1em;text-shadow:1px 1px #fff}#jstree-dnd.jstree-dnd-responsive>i{background:0 0;width:40px;height:40px}#jstree-dnd.jstree-dnd-responsive>.jstree-ok{background-image:url(40px.png);background-position:0 -200px;background-size:120px 240px}#jstree-dnd.jstree-dnd-responsive>.jstree-er{background-image:url(40px.png);background-position:-40px -200px;background-size:120px 240px}#jstree-marker.jstree-dnd-responsive{border-left-width:10px;border-top-width:10px;border-bottom-width:10px;margin-top:-10px}.jstree-default-responsive .jstree-icon{width:40px;height:40px;line-height:40px;background-image:url(40px.png);background-size:120px 240px}.jstree-default-responsive .jstree-icon:empty{width:40px;height:40px;line-height:40px}.jstree-default-responsive .jstree-node{background:url(40px.png) -80px 0/120px 240px repeat-y;min-height:40px;line-height:40px;margin-left:40px;min-width:40px;white-space:nowrap}.jstree-default-responsive .jstree-node>.jstree-ocl{background-image:url(40px.png);background-size:120px 240px}.jstree-default-responsive .jstree-leaf>.jstree-ocl{background:-40px -120px}.jstree-default-responsive .jstree-anchor{line-height:40px;height:40px;font-weight:700;font-size:1.1em;text-shadow:1px 1px #fff}.jstree-default-responsive .jstree-anchor>.jstree-undetermined,.jstree-default-responsive .jstree-anchor>.jstree-undetermined:hover{background-position:0 -120px}.jstree-default-responsive>.jstree-container-ul>.jstree-node{margin-left:0;margin-right:0}.jstree-default-responsive .jstree-ocl{background-size:120px 240px}.jstree-default-responsive .jstree-themeicon{background-position:-40px -40px;background-image:url(40px.png);background-size:120px 240px}.jstree-default-responsive .jstree-checkbox{background-position:-40px -80px;background-image:url(40px.png);background-size:120px 240px}.jstree-default-responsive .jstree-checkbox:hover{background-position:-40px -80px}.jstree-default-responsive .jstree-open>.jstree-ocl{background-position:0 0!important}.jstree-default-responsive .jstree-closed>.jstree-ocl{background-position:0 -40px!important}.jstree-default-responsive .jstree-checked>.jstree-checkbox,.jstree-default-responsive .jstree-checked>.jstree-checkbox:hover{background-position:0 -80px}.jstree-default-responsive>.jstree-striped{background:0 0}.jstree-default-responsive .jstree-wholerow{border-top:1px solid rgba(255,255,255,.7);border-bottom:1px solid rgba(64,64,64,.2);background:#ebebeb;height:40px}.jstree-default-responsive .jstree-wholerow-hovered{background:#e7f4f9}.jstree-default-responsive .jstree-wholerow-clicked{background:#beebff}.jstree-default-responsive .jstree-children .jstree-last>.jstree-wholerow{box-shadow:inset 0 -6px 3px -5px #666}.jstree-default-responsive .jstree-children .jstree-open>.jstree-wholerow{box-shadow:inset 0 6px 3px -5px #666;border-top:0}.jstree-default-responsive .jstree-children .jstree-open+.jstree-open{box-shadow:none}.jstree-default-responsive .jstree-last{background:0 0}.jstree-default-responsive .jstree-last>.jstree-ocl{background-position:-40px -160px}.jstree-default-responsive .jstree-themeicon-custom{background-color:transparent;background-image:none;background-position:0 0}.jstree-default-responsive .jstree-file{background:url(40px.png) 0 -160px/120px 240px no-repeat}.jstree-default-responsive .jstree-folder{background:url(40px.png) -40px -40px/120px 240px no-repeat}.jstree-default-responsive.jstree-rtl .jstree-node{margin-left:0;margin-right:40px;background:0 0}.jstree-default-responsive.jstree-rtl .jstree-container-ul>.jstree-node{margin-right:0}.jstree-default-responsive.jstree-rtl .jstree-leaf>.jstree-ocl{background:0 0}.jstree-default-responsive.jstree-rtl .jstree-closed>.jstree-ocl{background-position:-40px 0!important}.jstree-default-responsive.jstree-checkbox-selection .jstree-clicked>.jstree-checkbox,.jstree-default-responsive.jstree-checkbox-selection .jstree-clicked>.jstree-checkbox:hover{background-position:0 -80px}}.jstree-default .jstree-context,.jstree-default .jstree-hovered{background:#e7f4f9;border-radius:2px;box-shadow:inset 0 0 1px #ccc}"]
                    }] }
        ];
        /** @nocollapse */
        TreeComponent.ctorParameters = function () { return [
            { type: OrgTreeService }
        ]; };
        TreeComponent.propDecorators = {
            treeRequest: [{ type: core.Input, args: ['treerequest',] }],
            topNode: [{ type: core.Input, args: ['topnode',] }],
            allowMultipleSelection: [{ type: core.Input, args: ['allowmultipleselection',] }],
            reload: [{ type: core.Input }],
            allowCheckbox: [{ type: core.Input }],
            checkboxProperty: [{ type: core.Input }],
            treeData: [{ type: core.Input }],
            treeDataChange: [{ type: core.Output }],
            resource: [{ type: core.Input }],
            action: [{ type: core.Output }],
            resultChange: [{ type: core.Output }],
            result: [{ type: core.Input }]
        };
        return TreeComponent;
    }());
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
    var TreeModule = /** @class */ (function () {
        function TreeModule() {
        }
        /**
         * @return {?}
         */
        TreeModule.forRoot = /**
         * @return {?}
         */
        function () {
            return {
                ngModule: TreeModule
            };
        };
        TreeModule.decorators = [
            { type: core.NgModule, args: [{
                        declarations: [TreeComponent],
                        imports: [
                            common.CommonModule
                        ],
                        exports: [TreeComponent]
                    },] }
        ];
        return TreeModule;
    }());

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/services/lookup/lookup.service.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var LookupService = /** @class */ (function () {
        function LookupService(callService, configuration) {
            this.callService = callService;
            this.configuration = configuration;
        }
        /**
         * @param {?} request
         * @return {?}
         */
        LookupService.prototype.getData = /**
         * @param {?} request
         * @return {?}
         */
        function (request) {
            /** @type {?} */
            var url = request.url;
            switch (request.methodtype) {
                case EMethod.POST:
                    return this.callService.post(url, request.body, request.params);
                    break;
                default:
                    return this.callService.get(url, request.params);
                    break;
            }
        };
        /**
         * @param {?} request
         * @return {?}
         */
        LookupService.prototype.updateFavoriteUser = /**
         * @param {?} request
         * @return {?}
         */
        function (request) {
            /** @type {?} */
            var url = request.url;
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
        };
        /**
         * @param {?} gridRequest
         * @return {?}
         */
        LookupService.prototype.getResource = /**
         * @param {?} gridRequest
         * @return {?}
         */
        function (gridRequest) {
            /** @type {?} */
            var url = gridRequest.url;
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
        };
        LookupService.decorators = [
            { type: core.Injectable, args: [{
                        providedIn: 'root'
                    },] }
        ];
        /** @nocollapse */
        LookupService.ctorParameters = function () { return [
            { type: HttpcallService },
            { type: ConfigurationsetupService }
        ]; };
        /** @nocollapse */ LookupService.ngInjectableDef = core.ɵɵdefineInjectable({ factory: function LookupService_Factory() { return new LookupService(core.ɵɵinject(HttpcallService), core.ɵɵinject(ConfigurationsetupService)); }, token: LookupService, providedIn: "root" });
        return LookupService;
    }());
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
    var Lookup = /** @class */ (function () {
        function Lookup() {
        }
        return Lookup;
    }());
    /** @enum {number} */
    var ELookupType = {
        SINGLE: 0,
        MULTI: 1,
    };
    ELookupType[ELookupType.SINGLE] = 'SINGLE';
    ELookupType[ELookupType.MULTI] = 'MULTI';
    /** @enum {number} */
    var Mode = {
        SELECT: 0,
        GRID: 1,
    };
    Mode[Mode.SELECT] = 'SELECT';
    Mode[Mode.GRID] = 'GRID';
    /** @enum {number} */
    var GridMode = {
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
    var EUserLookupOptions = {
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
    var BaselookupComponent = /** @class */ (function () {
        function BaselookupComponent(config, lookupService, commonServiceEvent, messageService, gridService) {
            var _this = this;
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
            this.resultChange = new core.EventEmitter();
            this.lookupEvent = new core.EventEmitter();
            this.isPanelOpen = false;
            this.isPanelOpenChange = new core.EventEmitter();
            this.visible = true;
            this.selectable = true;
            this.removable = true;
            this.separatorKeysCodes = [keycodes.ENTER, keycodes.COMMA];
            this.lookupCtrl = new forms.FormControl();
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
            function (ev) {
                if (_this.lookupGridEvent) {
                    if (_this.lookupGridEvent(ev) == true) {
                        _this.gridResponse(ev);
                    }
                }
                else {
                    _this.gridResponse(ev);
                }
            });
            this.gridResponse = (/**
             * @param {?} ev
             * @return {?}
             */
            function (ev) {
                _this.calcWidth();
                switch (ev.eventtype) {
                    case EventType.CLICK:
                        // this.setResult(ev.data);
                        _this.result = ev.data;
                        _this.lookupDisplayFn(_this.result);
                        _this.lookupEvent.emit(EAction.ADD);
                        _this.isPanelOpen = !_this.isPanelOpen;
                        break;
                    default:
                        break;
                }
            });
            this.open = (/**
             * @param {?} event
             * @return {?}
             */
            function (event) {
                _this.hideTemplateBox = false;
                setTimeout((/**
                 * @return {?}
                 */
                function () {
                    _this.isPanelOpen = !_this.isPanelOpen;
                    _this.calcGridWidth();
                }), 0);
                _this.lookupEvent.emit(EAction.PANELOPEN);
            });
            this.addColumn = (/**
             * @param {?} event
             * @return {?}
             */
            function (event) {
                /** @type {?} */
                var filteredValue = _this.result.filter((/**
                 * @param {?} x
                 * @return {?}
                 */
                function (x) { return x.desc === _this.lookupCtrl.value; }));
                if ((!filteredValue || filteredValue.length === 0) && _this.lookupCtrl.value != '' && _this.lookupCtrl.value != null) {
                    if (_this.result.length < _this.maximumColumns) {
                        _this.result.push({ shortCode: '', desc: _this.lookupCtrl.value });
                    }
                    else {
                        _this.messageService.Error('You have reached the maximum allowable columns limit. No more columns can be added to the Grid');
                    }
                }
                _this.lookupCtrl.setValue(null);
                _this.lookupEvent.emit(EAction.ADD);
            });
            this.openPanelList = (/**
             * @param {?} event
             * @return {?}
             */
            function (event) {
                setTimeout((/**
                 * @return {?}
                 */
                function () {
                    _this.searchInput2.openPanel();
                }), 0);
            });
            this.calcWidth = (/**
             * @return {?}
             */
            function () {
                // tslint:disable-next-line: radix
                if (_this.lookupformfield && _this.lookupformfield.nativeElement && _this.lookupformfield.nativeElement.offsetWidth) {
                    _this.chipwidth = (_this.lookupformfield.nativeElement.offsetWidth - 42);
                }
            });
            this.chipmouseEnter = (/**
             * @return {?}
             */
            function () {
                _this.removable = true;
            });
            this.chipmouseLeave = (/**
             * @return {?}
             */
            function () {
                _this.removable = false;
            });
            this.lookupDisplayFn = (/**
             * @param {?} item
             * @return {?}
             */
            function (item) {
                if (_this.displayFn) {
                    _this.displayValue = _this.displayFn(item);
                    return _this.displayValue;
                }
            });
            this.resultLookupDisplayFn = (/**
             * @param {?} item
             * @return {?}
             */
            function (item) {
                if (_this.displayFn) {
                    return _this.displayFn(item);
                }
            });
            this.clearLookup = (/**
             * @return {?}
             */
            function () {
                switch (_this.lookupType) {
                    case ELookupType.SINGLE:
                        _this.resultValue = (/** @type {?} */ ({}));
                        break;
                    case ELookupType.MULTI:
                        _this.resultValue = [];
                        break;
                }
                _this.lookupEvent.emit(EAction.CLEAR);
            });
            this.rowSelection = (/**
             * @return {?}
             */
            function () {
                /** @type {?} */
                var selectedRows = _this.commonServiceEvent.gridSelectedRows.toJS();
                if (selectedRows == null || selectedRows.length <= 0) {
                    _this.lookupEvent.emit(EAction.NOSELECTEDROW);
                }
                else {
                    _this.result = selectedRows;
                    _this.isPanelOpen = false;
                    _this.lookupEvent.emit(EAction.ADD);
                    _this.commonServiceEvent.clearGridSelectedRow();
                }
            });
            this.calcGridWidth = (/**
             * @return {?}
             */
            function () {
                setTimeout((/**
                 * @return {?}
                 */
                function () {
                    if (_this.gridTemplate1 && _this.gridTemplate1.nativeElement && _this.gridTemplate1.nativeElement.offsetLeft) {
                        _this.calcRight = (window.innerWidth - _this.gridTemplate1.nativeElement.offsetLeft) < 850 ?
                            0 : _this.gridTemplate1.nativeElement.offsetLeft;
                    }
                    if (_this.gridTemplate1 && _this.gridTemplate1.nativeElement && _this.gridTemplate1.nativeElement.offsetTop) {
                        _this.calcBottom = (window.innerHeight) - (_this.gridTemplate1.nativeElement.offsetTop) < 250 ?
                            '150px' : _this.gridTemplate1.nativeElement.offsetTop + 'px';
                    }
                }), 0);
            });
            this.filterFn = this.lookupCtrl.valueChanges.pipe(operators.debounceTime(400), operators.distinctUntilChanged(), operators.switchMap((/**
             * @param {?} value
             * @return {?}
             */
            function (value) {
                if (value !== null && value !== '') {
                    if (value.length >= _this.typeAheadLength) {
                        return _this._filter(value);
                    }
                    else {
                        _this.filteredOptions = new rxjs.Observable();
                        setTimeout((/**
                         * @return {?}
                         */
                        function () {
                            _this.filteredOptions = _this.filterFn;
                        }));
                        return new rxjs.Observable();
                    }
                }
                else {
                    _this.filteredOptions = new rxjs.Observable();
                    setTimeout((/**
                     * @return {?}
                     */
                    function () {
                        _this.filteredOptions = _this.filterFn;
                    }));
                    return new rxjs.Observable();
                }
            })), operators.finalize((/**
             * @return {?}
             */
            function () { _this.lookupEvent.emit(EAction.ONREADY); })));
            console.log('this.type', this.lookupType);
        }
        Object.defineProperty(BaselookupComponent.prototype, "result", {
            get: /**
             * @return {?}
             */
            function () {
                return this.resultValue;
            },
            set: /**
             * @param {?} val
             * @return {?}
             */
            function (val) {
                this.setResult(val);
                this.resultChange.emit(this.resultValue);
            },
            enumerable: true,
            configurable: true
        });
        /**
         * @return {?}
         */
        BaselookupComponent.prototype.ngOnInit = /**
         * @return {?}
         */
        function () {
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
        };
        /**
         * @return {?}
         */
        BaselookupComponent.prototype.ngOnChanges = /**
         * @return {?}
         */
        function () {
            if (this.lookupCtrl !== null) {
                if (this.disabled) {
                    this.lookupCtrl.disable();
                }
                else {
                    this.lookupCtrl.enable();
                }
            }
        };
        /**
         * @return {?}
         */
        BaselookupComponent.prototype.ngOnDestroy = /**
         * @return {?}
         */
        function () {
            this.codeRequest = null;
        };
        /**
         * @return {?}
         */
        BaselookupComponent.prototype.ngAfterViewInit = /**
         * @return {?}
         */
        function () {
            var _this = this;
            if (this.lookupType === this.lookupTypeValues.SINGLE) {
                this.calcWidth();
            }
            if (this.searchInputAutoTrigger) {
                this.searchInputAutoTrigger.panelClosingActions.subscribe((/**
                 * @param {?} result
                 * @return {?}
                 */
                function (result) {
                    /** @type {?} */
                    var selectedOption = undefined;
                    if (_this.searchInputAutoTrigger.activeOption && _this.searchInputAutoTrigger.autocomplete) {
                        selectedOption = {};
                        selectedOption.option = _this.searchInputAutoTrigger.activeOption;
                        selectedOption.source = _this.searchInputAutoTrigger.autocomplete;
                    }
                    if (selectedOption) {
                        _this.selected(selectedOption);
                    }
                }));
            }
        };
        /**
         * @param {?} event
         * @return {?}
         */
        BaselookupComponent.prototype.add = /**
         * @param {?} event
         * @return {?}
         */
        function (event) {
            /** @type {?} */
            var input = event.input;
            /** @type {?} */
            var value = event.value;
            if ((value || '').trim()) {
                this.result.push(value.trim());
            }
            if (input) {
                input.value = '';
            }
            this.lookupCtrl.setValue(null);
            this.lookupEvent.emit(EAction.ADD);
        };
        /**
         * @param {?} code
         * @return {?}
         */
        BaselookupComponent.prototype.remove = /**
         * @param {?} code
         * @return {?}
         */
        function (code) {
            switch (this.lookupType) {
                case this.lookupTypeValues.MULTI:
                    /** @type {?} */
                    var index = this.result.indexOf(code);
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
        };
        /**
         * @param {?} event
         * @return {?}
         */
        BaselookupComponent.prototype.selected = /**
         * @param {?} event
         * @return {?}
         */
        function (event) {
            this.calcWidth();
            /** @type {?} */
            var selectedOption = [];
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
        };
        /**
         * @return {?}
         */
        BaselookupComponent.prototype.panelOpen = /**
         * @return {?}
         */
        function () {
            //// this.isPanelOpen = true;
            this.isPanelOpen = false;
        };
        /**
         * @return {?}
         */
        BaselookupComponent.prototype.panelClose = /**
         * @return {?}
         */
        function () {
            //// this.isPanelOpen = false;
        };
        /**
         * @private
         * @return {?}
         */
        BaselookupComponent.prototype._clearFilter = /**
         * @private
         * @return {?}
         */
        function () {
            var _this = this;
            /** @type {?} */
            var list = [];
            return list.filter((/**
             * @param {?} option
             * @return {?}
             */
            function (option) {
                return _this.displayFn(option);
            }));
        };
        /**
         * @private
         * @param {?} val
         * @return {?}
         */
        BaselookupComponent.prototype._filter = /**
         * @private
         * @param {?} val
         * @return {?}
         */
        function (val) {
            var _this = this;
            // Add Querystring parms for Auto-complete
            if (!this.enableQuickLookup) {
                return rxjs.of(undefined)
                    .pipe(operators.finalize((/**
                 * @return {?}
                 */
                function () { })));
            }
            /** @type {?} */
            var request;
            this.lookupEvent.emit(EAction.AUTOCOMPLETEINIT);
            if (this.quickLookupRequest) {
                request = Object.assign({}, this.quickLookupRequest);
            }
            else {
                request = Object.assign({}, this.codeRequest);
            }
            if (val) {
                request.params = (!request.params) ? new http.HttpParams().set("lookupstring", val) : request.params.append("lookupstring", val);
            }
            return this.lookupService.getData(request)
                .pipe(operators.map((/**
             * @param {?} response
             * @return {?}
             */
            function (response) { return response._embedded[_this.node].filter((/**
             * @param {?} option
             * @return {?}
             */
            function (option) {
                return _this.displayFn(option);
            })); })));
        };
        /**
         * @private
         * @param {?} val
         * @return {?}
         */
        BaselookupComponent.prototype.setResult = /**
         * @private
         * @param {?} val
         * @return {?}
         */
        function (val) {
            var _this = this;
            if (this.lookupType === ELookupType.MULTI) {
                if (!this.resultValue) {
                    this.resultValue = [];
                }
            }
            if (this.setSelectionResult) {
                /** @type {?} */
                var updatedElement = this.setSelectionResult(val, this.resultValue);
                if (this.lookupType === ELookupType.MULTI) {
                    if (updatedElement != null && Array.isArray(updatedElement)) {
                        updatedElement.forEach((/**
                         * @param {?} element
                         * @return {?}
                         */
                        function (element) {
                            _this.resultValue.push(element);
                            _this.lookupDisplayFn(element);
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
                            function (element) {
                                /** @type {?} */
                                var filteredValue = _this.resultValue.filter((/**
                                 * @param {?} x
                                 * @return {?}
                                 */
                                function (x) { return (x.id === element.id); }));
                                if (!filteredValue || filteredValue.length === 0) {
                                    _this.resultValue.push(element);
                                    _this.lookupDisplayFn(element);
                                }
                            }));
                            if (val.length === 0) {
                                this.resultValue = [];
                            }
                        }
                        else {
                            /** @type {?} */
                            var filteredValue = this.resultValue.filter((/**
                             * @param {?} x
                             * @return {?}
                             */
                            function (x) { return x.id === val.id; }));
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
        };
        /**
         * @private
         * @return {?}
         */
        BaselookupComponent.prototype.configureFilteredOptions = /**
         * @private
         * @return {?}
         */
        function () {
            if (this.mode === Mode.SELECT) {
                this.filteredOptions = this._filter('');
            }
            else {
                this.filteredOptions = this.filterFn;
            }
        };
        BaselookupComponent.decorators = [
            { type: core.Component, args: [{
                        selector: 'dxc-claims-baselookup',
                        template: "<!-- <button mat-raised-button color=\"primary\" (click)=\"open()\">Primary</button> -->\r\n<mat-form-field [attr.tabindex]=\"disabled ? -1 : 0\" class=\"example-chip-list\" [attr.aria-label]=\"label\" #lookupformfield\r\n  [class.disabled]=\"disabled\">\r\n  <ng-container *ngIf=\"lookupType === lookupTypeValues.MULTI\">\r\n    <div id=\"multichips\">\r\n      <mat-chip-list disabled=\"{{disabled ? true : false}}\" id=\"multichips\" #chipList [attr.aria-label]=\"label\">\r\n        <mat-chip *ngFor=\"let item of result\" [selectable]=\"selectable\" [removable]=\"removable\" (removed)=\"remove(item)\"\r\n          >\r\n          <span [attr.tabindex]=\"disabled ? -1 : 0\" role=\"\"\r\n            [attr.aria-label]=\"removeiconarialabel + ', ' + lookupDisplayFn(item)\">\r\n            {{lookupDisplayFn(item)}}</span>\r\n          <mat-icon matChipRemove *ngIf=\"removable\">cancel</mat-icon>\r\n        </mat-chip>\r\n      </mat-chip-list>\r\n    </div>\r\n  </ng-container>\r\n  <ng-container *ngIf=\"lookupType === lookupTypeValues.SINGLE\">\r\n    <mat-chip-list disabled=\"{{disabled ? true : false}}\" #chipList [attr.aria-label]=\"label\">\r\n      <mat-chip *ngIf=\"displayValue !==''\" [style.width.px]=\"chipwidth\" [style.display]=\"'block'\"\r\n        [style.background-color]=\"'#fafafa'\" [selectable]=\"selectable\" [removable]=\"removable\"\r\n        (removed)=\"remove(result)\" (mouseenter)=\"chipmouseEnter()\" (focus)=\"chipmouseEnter()\"\r\n        (mouseleave)=\"chipmouseLeave()\">\r\n        <span [attr.tabindex]=\"disabled ? -1 : 0\"\r\n          [attr.aria-label]=\"removeiconarialabel + ', ' + lookupDisplayFn(result)\" class=\"w-75 float-left\">\r\n          <label class=\"text-truncate\">\r\n            {{lookupDisplayFn(result)}}\r\n          </label>\r\n        </span>\r\n        <span *ngIf=\"removable\">\r\n          <mat-icon matChipRemove class=\"close-chip-icon\" [style.float]=\"'right'\">cancel</mat-icon>\r\n        </span>\r\n      </mat-chip>\r\n      <ng-container *ngTemplateOutlet=\"modeSingleTemplate\">\r\n      </ng-container>\r\n    </mat-chip-list>\r\n  </ng-container>\r\n</mat-form-field>\r\n\r\n<ng-container *ngIf=\"lookupType === lookupTypeValues.MULTI\">\r\n  <ng-container *ngTemplateOutlet=\"modeMultiTemplate\">\r\n  </ng-container>\r\n</ng-container>\r\n<ng-container [ngSwitch]=\"mode\">\r\n  <ng-container *ngSwitchCase=\"lookupModeValues.GRID\">\r\n    <ng-container *ngTemplateOutlet=\"gridoverlaytemplate;\">\r\n    </ng-container>\r\n  </ng-container>\r\n</ng-container>\r\n\r\n\r\n<ng-template #modeSingleTemplate>\r\n  <ng-container [ngSwitch]=\"mode\">\r\n    <ng-container *ngSwitchCase=\"lookupModeValues.SELECT\">\r\n      <ng-container *ngTemplateOutlet=\"estimateTemplate;\">\r\n      </ng-container>\r\n    </ng-container>\r\n    <ng-container *ngSwitchCase=\"lookupModeValues.GRID\">\r\n      <input [attr.id]=\"'lookupinput_'+id\" [name]=\"id\" [class.disabled]=\"disabled\" matInput *ngIf=\"displayValue ===''\" focus=\"true\"\r\n        placeholder=\"Search\" [attr.aria-label]=\"label\" #searchInput [formControl]=\"lookupCtrl\" class=\"mat-input-element\"\r\n        #input=\"matAutocompleteTrigger\" [matAutocomplete]=\"auto\" [disabled]=\"disabled\">\r\n      <!-- <span title=\"Search\" value=\"?\" type=\"submit\" class=\"button\" (click)=\"open($event)\" style=\"right: 0;\r\n        float: right;\r\n        position: absolute;\">\r\n        <span class=\"material-icons\" style=\"line-height: 1.5\">\r\n          expand_more\r\n        </span>\r\n      </span> -->\r\n      <div class=\"mat-select-arrow-wrapper\" [attr.tabindex]=\"disabled ? -1 : 0\" [class.disabled]=\"disabled\"\r\n        role=\"button\" aria-haspopup=\"true\" [attr.aria-label]=\"label\" (keyup.enter)=\"open($event)\" (click)=\"open($event)\"\r\n        style=\"width:4%; right: 32px;float: right;\r\n      position: absolute;\" [attr.disabled]=\"disabled\">\r\n        <div class=\"mat-select-arrow mat-select-padding\"></div>\r\n      </div>\r\n      <mat-autocomplete #auto=\"matAutocomplete\" (closed)=\"panelClose()\" (opened)=\"panelOpen()\"\r\n        (optionSelected)=\"selected($event)\">\r\n        <mat-option *ngFor=\"let code of filteredOptions | async\" [value]=\"code\">\r\n          {{resultLookupDisplayFn(code)}}\r\n        </mat-option>\r\n      </mat-autocomplete>\r\n    </ng-container>\r\n  </ng-container>\r\n</ng-template>\r\n\r\n<ng-template #estimateTemplate>\r\n  <input [attr.id]=\"'lookupinput_'+id\" [name]=\"id\" matInput [class.disabled]=\"disabled\" *ngIf=\"!hideTemplateBox\" focus=\"true\" placeholder=\"Search\"\r\n    [attr.aria-label]=\"label\" #searchInput [formControl]=\"lookupCtrl\" #input=\"matAutocompleteTrigger\"\r\n    [matAutocomplete]=\"auto\" class=\"mat-input-element\" [disabled]=\"disabled\" />\r\n  <!-- <span title=\"Search\" value=\"?\" type=\"submit\" class=\"button\" (click)=\"openPanelList($event)\" style=\"right: 0;\r\n      float: right;\r\n      position: absolute;\">\r\n    <input type=\"hidden\" #input=\"matAutocompleteTrigger\" [matAutocomplete]=\"auto\">\r\n    <span class=\"material-icons\" style=\"line-height: 1.5\">\r\n      expand_more\r\n    </span>\r\n  </span> -->\r\n  <div class=\"mat-select-arrow-wrapper\" [attr.tabindex]=\"disabled ? -1 : 0\" [class.disabled]=\"disabled\" role=\"button\"\r\n    aria-haspopup=\"true\" [attr.aria-label]=\"label\" (keyup.enter)=\"openPanelList($event)\" (click)=\"openPanelList($event)\"\r\n    style=\"right: 0; float: right;\r\n  position: absolute;\" [attr.disabled]=\"disabled\">\r\n    <input type=\"hidden\" #input=\"matAutocompleteTrigger\" [matAutocomplete]=\"auto\">\r\n    <div class=\"mat-select-arrow mat-select-padding\"></div>\r\n  </div>\r\n  <mat-autocomplete #auto=\"matAutocomplete\" (closed)=\"panelClose()\" (opened)=\"panelOpen()\"\r\n    (optionSelected)=\"selected($event)\">\r\n    <mat-option *ngFor=\"let code of filteredOptions | async\" [value]=\"code\">\r\n      {{code['desc']}}\r\n    </mat-option>\r\n  </mat-autocomplete>\r\n</ng-template>\r\n\r\n\r\n<ng-template #modeMultiTemplate>\r\n  <ng-container [ngSwitch]=\"mode\">\r\n    <ng-container *ngSwitchCase=\"lookupModeValues.SELECT\">\r\n      <ng-container *ngTemplateOutlet=\"estimateMultiTemplate;\">\r\n      </ng-container>\r\n    </ng-container>\r\n    <ng-container *ngSwitchCase=\"lookupModeValues.GRID\">\r\n      <div class=\"lookup-mode-container px-1\">\r\n        <input [attr.id]=\"'lookupinput_'+id\" [name]=\"id\" matInput focus=\"true\" [class.disabled]=\"disabled\" placeholder=\"Search\"\r\n          [attr.aria-label]=\"label\" #searchInput [formControl]=\"lookupCtrl\" #input=\"matAutocompleteTrigger\"\r\n          [matAutocomplete]=\"auto\" class=\"mat-input-element\" [disabled]=\"disabled\">\r\n        <div class=\"addcolumn-icon\" *ngIf=\"addrequired\" [attr.tabindex]=\"disabled ? -1 : 0\" [class.disabled]=\"disabled\"\r\n          role=\"button\" aria-haspopup=\"true\" [attr.aria-label]=\"label\" (keyup.enter)=\"addColumn($event)\"\r\n          (click)=\"addColumn($event)\" [attr.disabled]=\"disabled\">\r\n          <mat-icon>add</mat-icon>\r\n        </div>\r\n        <div class=\"mat-select-arrow-wrapper multi-arrow\" *ngIf=\"autosearchrequired\" [attr.tabindex]=\"disabled ? -1 : 0\"\r\n          [class.disabled]=\"disabled\" role=\"button\" aria-haspopup=\"true\" [attr.aria-label]=\"label\"\r\n          (keyup.enter)=\"open($event)\" (click)=\"open($event)\" [attr.disabled]=\"disabled\">\r\n          <div class=\"mat-select-arrow mat-select-padding\"></div>\r\n        </div>\r\n        <mat-autocomplete #auto=\"matAutocomplete\" (closed)=\"panelClose()\" (opened)=\"panelOpen()\"\r\n          (optionSelected)=\"selected($event)\">\r\n          <mat-option *ngFor=\"let code of filteredOptions | async\" [value]=\"code\">\r\n            {{resultLookupDisplayFn(code)}}\r\n          </mat-option>\r\n        </mat-autocomplete>\r\n      </div>\r\n    </ng-container>\r\n  </ng-container>\r\n</ng-template>\r\n\r\n<ng-template #estimateMultiTemplate>\r\n  <div style=\"display: flex; margin-top: -20px; border-bottom: .001em solid;\">\r\n    <input [attr.id]=\"'lookupinput_'+id\" [name]=\"id\" matInput focus=\"true\" [class.disabled]=\"disabled\" placeholder=\"Search\" [attr.aria-label]=\"label\"\r\n      #searchInput [formControl]=\"lookupCtrl\" #input=\"matAutocompleteTrigger\" [matAutocomplete]=\"auto\"\r\n      class=\"mat-input-element\" [disabled]=\"disabled\">\r\n    <!-- <span title=\"Search\" value=\"?\" type=\"submit\" class=\"button\" (click)=\"openPanelList($event)\" style=\"right: 0;\">\r\n      <span class=\"material-icons\" style=\"line-height: 1.5\">\r\n        expand_more\r\n      </span>\r\n    </span> -->\r\n    <div class=\"mat-select-arrow-wrapper\" [attr.tabindex]=\"disabled ? -1 : 0\" [class.disabled]=\"disabled\"\r\n      (click)=\"openPanelList($event)\" (keyup.enter)=\"openPanelList($event)\" role=\"button\" aria-haspopup=\"true\" style=\"width:4%; right: 0;float: right;\r\n    position: absolute; bottom: 10%;\" [attr.disabled]=\"disabled\">\r\n      <div class=\"mat-select-arrow mat-select-padding\"></div>\r\n    </div>\r\n  </div>\r\n  <mat-autocomplete #auto=\"matAutocomplete\" (closed)=\"panelClose()\" (opened)=\"panelOpen()\"\r\n    (optionSelected)=\"selected($event)\">\r\n    <mat-option *ngFor=\"let code of filteredOptions | async\" [value]=\"code\">\r\n      {{resultLookupDisplayFn(code)}}\r\n    </mat-option>\r\n  </mat-autocomplete>\r\n</ng-template>\r\n\r\n<ng-template #gridoverlaytemplate>\r\n  <div id=\"{{id}}_gridtemplate\" #gridTemplate1 class=\"cdk-overlay-pane-grid\" [style.right]=\"calcRight\"\r\n    [style.bottom]=\"calcBottom\" *ngIf=\"isPanelOpen && gridMode === gridModeValues.SELECT\">\r\n    <div class=\"mat-autocomplete-panel mat-autocomplete-visible\">\r\n      <ng-container *ngTemplateOutlet=\"gridTemplate; context:{width: 800, close: true}\"></ng-container>\r\n    </div>\r\n  </div>\r\n</ng-template>\r\n\r\n<ng-template #gridTemplate let-gridwidth=\"width\" let-gridclose=\"close\">\r\n  <div class=\"base-lookup-grid_height p-1\">\r\n    <div class=\"mb-2 mt-2 btnhieght text-right mr-3\" *ngIf=\"defaulttoolbar\">\r\n      <dxc-claims-button id=\"rowdone\" iconname=\"done\" [title]=\"globalResource.tltokButton\" (onclick)=\"rowSelection()\">\r\n      </dxc-claims-button>\r\n    </div>\r\n    <ng-content *ngIf=\"customtoolbar\" select=\"[content='toolbar']\"></ng-content>\r\n    <dxc-claims-grid *ngIf=\"showGrid\" [gridid]=\"'grid'+id\" [paging]=\"true\" [width]=\"gridwidth\"\r\n      [resource]=\"resourceRequest\" (gridEvent)=\"gridEventResponse($event)\"\r\n      [allowrowselection]=\"lookupType === lookupTypeValues.MULTI ? true: false\"\r\n      [rowselection]=\"lookupType === lookupTypeValues.MULTI ? RowSelectionTypeValues.MULTI : RowSelectionTypeValues.SINGLE\"\r\n      [gridrequest]=\"codeRequest\" [gridstaterequest]=\"gridStateRequest\" [node]=\"node\" [serversidefilter]=\"allowServerFilter\"\r\n\t  [clientsidefilter] = \"!allowServerFilter\"\r\n      [serversidesort]=\"true\">\r\n    </dxc-claims-grid>\r\n  </div>\r\n</ng-template>\r\n<dxc-claims-dialog #activationdialog arialabelledby=\"lblBaseLookupDialogHeader\"\r\n  *ngIf=\"!overrideModal && isPanelOpen && gridMode === gridModeValues.MODAl\" isCloseVisible=\"true\"\r\n  (onCloseClick)=\"isPanelOpen = !isPanelOpen\">\r\n  <div class=\"p-0\">\r\n    <div class=\"modal-header pb-2 pt-2\">\r\n      <h6 class=\"modal-title ml-2\">\r\n        <dxc-claims-label id=\"lblBaseLookupDialogHeader\" [text]=\"label\"></dxc-claims-label>\r\n      </h6>\r\n    </div>\r\n  </div>\r\n  <div class=\"modal-body baselookup-modal-body\">\r\n    <ng-container *ngTemplateOutlet=\"gridTemplate; context:{width: 800, close: false}\"></ng-container>\r\n  </div>\r\n</dxc-claims-dialog>\r\n",
                        encapsulation: core.ViewEncapsulation.None,
                        styles: [".example-chip-list{width:100%}.btnhieght{height:38px}.mat-input-element{-webkit-animation:0s 1ms cdk-text-field-autofill-end;animation:0s 1ms cdk-text-field-autofill-end;-webkit-appearance:none;font:inherit;background:0 0;color:currentColor;border:none;outline:0;padding:0;margin:0;height:36px;width:100%;max-width:100%;vertical-align:bottom;text-align:inherit}[hidden]:not([broken]){display:none!important}.button{outline:0;background:rgba(38,50,56,.8);float:left;height:42px;width:42px;text-align:center;border:0;color:#fff;font:16px/1 FontAwesome;text-rendering:auto;text-shadow:0 1px 1px rgba(0,0,0,.2);-webkit-transition:background-color .4s;transition:background-color .4s;border-radius:0 4px 4px 0}.button:hover{background-color:rgba(0,150,136,.8)}mat-form-field::ng-deep .mat-form-field-flex{background-color:rgba(246,246,246,.04);padding:0}mat-form-field::ng-deep .mat-form-field-infix{padding:.15em 0 .3em}::-webkit-scrollbar-track{-webkit-box-shadow:inset 0 0 6px rgba(0,0,0,.3);border-radius:10px}::-webkit-scrollbar-thumb{border-radius:10px;-webkit-box-shadow:inset 0 0 6px rgba(0,0,0,.5)}#multichips .mat-chip-list-wrapper{display:block!important;-webkit-box-orient:horizontal;-webkit-box-direction:normal;flex-direction:row;flex-wrap:wrap;-webkit-box-align:center;align-items:center;margin:0!important;width:100%;height:100px;overflow-y:scroll;background:#fff;border:1px solid #d7d7d7}#multichips .mat-chip-list-wrapper::-webkit-scrollbar{background:#54544136!important;width:10px}#multichips .mat-chip.mat-standard-chip{border:1px solid #d7d7d7;background-color:#fff;color:rgba(0,0,0,.87)}#multichips .mat-chip-list-wrapper:hover::-webkit-scrollbar{background:#ffffe0}.mat-chip-list-wrapper{display:-webkit-box;display:flex;-webkit-box-orient:horizontal;-webkit-box-direction:normal;flex-direction:row;flex-wrap:wrap;-webkit-box-align:center;align-items:center;margin:-4px -10px -10px!important}.matremove:hover{color:rgba(0,0,0,.87)!important}.matremove{color:#ffff!important}.mat-chip{font-size:12px!important;font-weight:400!important}.cdk-overlay-pane-grid{position:fixed;pointer-events:auto;box-sizing:border-box;z-index:1000;display:-webkit-box;display:flex;width:850px;max-height:100%}.search__container{padding-top:64px}.search__input{width:10%;padding:12px 24px;-webkit-transition:250ms ease-in-out;transition:transform 250ms ease-in-out;transition:250ms ease-in-out,_ 250ms ease-in-out;font-size:14px;line-height:18px;color:#575756;background-color:transparent;background-image:url(\"data:image/svg+xml;charset=utf8,%3Csvg xmlns='http://www.w3.org/2000/svg' width='24' height='24' viewBox='0 0 24 24'%3E%3Cpath d='M15.5 14h-.79l-.28-.27C15.41 12.59 16 11.11 16 9.5 16 5.91 13.09 3 9.5 3S3 5.91 3 9.5 5.91 16 9.5 16c1.61 0 3.09-.59 4.23-1.57l.27.28v.79l5 4.99L20.49 19l-4.99-5zm-6 0C7.01 14 5 11.99 5 9.5S7.01 5 9.5 5 14 7.01 14 9.5 11.99 14 9.5 14z'/%3E%3Cpath d='M0 0h24v24H0z' fill='none'/%3E%3C/svg%3E\");background-repeat:no-repeat;background-size:18px 18px;background-position:95% center;border:1px solid transparent;border-bottom:1px solid #575756;border-radius:0;-webkit-backface-visibility:hidden;backface-visibility:hidden;-webkit-transform-style:preserve-3d;transform-style:preserve-3d}.search__input:focus,.search__input:hover{width:90%;padding:12px 10px;border-radius:50px;border:1px solid #575756;border-bottom:1px solid #575756;background-position:100% center}dxc-claims-baselookup .mat-form-field-appearance-legacy .mat-form-field-wrapper{padding-bottom:1.05em!important}dxc-claims-baselookup .mat-form-field-type-mat-chip-list .mat-form-field-wrapper .mat-form-field-flex .mat-form-field-infix{border-top:.2rem;padding:0!important}.mat-form-field-appearance-legacy .mat-form-field-infix{padding:0}.mat-select-arrow{width:0;height:0;border-left:7px solid transparent!important;border-right:7px solid transparent!important;border-top:7px solid!important;margin:0 4px}.disabled{cursor:not-allowed;pointer-events:none}.disabled .mat-form-field-suffix{opacity:.3}.disabled .mat-form-field-underline{background-color:var(--lightGrey,#d9d9d9)}.disabled ::ng-deep .mat-form-field-label-wrapper label mat-label,.disabled ::ng-deep .mat-hint,.disabled ::ng-deep input{color:var(--darkGrey,#666)}.disabled ::ng-deep .mat-form-field-ripple,.disabled ::ng-deep .mat-form-field-underline{background-color:var(--lightGrey,#d9d9d9)}.dialog{position:fixed;z-index:3300;right:0;bottom:0;top:54px!important;left:0}.outermodalpadding{padding:15px}.base-lookup-grid_height .ag-height{height:calc(100vh - 370px)!important}.base-lookup-dialog{padding:10px 7px 3px;position:inherit}.base-lookup-dialog .modal-header,.baselookup-modal-body{padding:0!important}.lookup-mode-container{display:-webkit-box;display:flex;border:1px solid #d7d7d7;border-top-right-radius:25px;border-bottom-right-radius:25px}.multi-arrow{width:9%;right:22px;float:right;position:absolute;bottom:9%}dxc-claims-baselookup[ng-reflect-lookup-type=\"1\"] .mat-form-field-type-mat-chip-list .mat-form-field-wrapper{padding-bottom:0!important}dxc-claims-baselookup[ng-reflect-lookup-type=\"1\"] .mat-form-field-type-mat-chip-list .mat-form-field-wrapper .mat-form-field-underline{display:none}.addcolumn-icon{margin-top:6px;font-weight:900}"]
                    }] }
        ];
        /** @nocollapse */
        BaselookupComponent.ctorParameters = function () { return [
            { type: ConfigurationsetupService },
            { type: LookupService },
            { type: GridHelper },
            { type: MessageService },
            { type: GridService }
        ]; };
        BaselookupComponent.propDecorators = {
            searchInput: [{ type: core.ViewChild, args: ['searchInput', { read: core.ElementRef, static: false },] }],
            searchInputAutoTrigger: [{ type: core.ViewChild, args: ['searchInput', { read: autocomplete.MatAutocompleteTrigger, static: false },] }],
            searchInput2: [{ type: core.ViewChild, args: ['input', { static: false },] }],
            matAutocomplete: [{ type: core.ViewChild, args: ['auto', { static: false },] }],
            lookupformfield: [{ type: core.ViewChild, args: ['lookupformfield', { read: core.ElementRef, static: false },] }],
            gridTemplate1: [{ type: core.ViewChild, args: ['gridTemplate1', { read: core.ElementRef, static: false },] }],
            id: [{ type: core.Input, args: ['id',] }],
            lookupType: [{ type: core.Input, args: ['lookuptype',] }],
            mode: [{ type: core.Input, args: ['mode',] }],
            gridMode: [{ type: core.Input, args: ['gridmode',] }],
            label: [{ type: core.Input, args: ['label',] }],
            removeiconarialabel: [{ type: core.Input, args: ['removeiconarialabel',] }],
            addrequired: [{ type: core.Input, args: ['addrequired',] }],
            minimumColumns: [{ type: core.Input, args: ['minimumColumns',] }],
            maximumColumns: [{ type: core.Input, args: ['maximumColumns',] }],
            autosearchrequired: [{ type: core.Input, args: ['autosearchrequired',] }],
            key: [{ type: core.Input, args: ['key',] }],
            required: [{ type: core.Input, args: ['required',] }],
            codeRequest: [{ type: core.Input, args: ['sourcerequest',] }],
            resourceRequest: [{ type: core.Input, args: ['resourcerequest',] }],
            codeGridStateReq: [{ type: core.Input }],
            defaulttoolbar: [{ type: core.Input, args: ['defaulttoolbar',] }],
            customtoolbar: [{ type: core.Input, args: ['customtoolbar',] }],
            customPanel: [{ type: core.Input, args: ['custompanel',] }],
            overrideModal: [{ type: core.Input, args: ['overridemodal',] }],
            allowServerFilter: [{ type: core.Input, args: ['allowServerFilter',] }],
            disabled: [{ type: core.Input }],
            displayFn: [{ type: core.Input, args: ['displayfn',] }],
            resultFormatfn: [{ type: core.Input, args: ['resultformatfn',] }],
            node: [{ type: core.Input }],
            setSelectionResult: [{ type: core.Input, args: ['setSelectionResult',] }],
            lookupGridEvent: [{ type: core.Input, args: ['lookupGridEvent',] }],
            gridStateRequest: [{ type: core.Input, args: ['gridstaterequest',] }],
            enableQuickLookup: [{ type: core.Input, args: ['enablequicklookup',] }],
            quickLookupRequest: [{ type: core.Input, args: ['quicklookuprequest',] }],
            typeAheadLength: [{ type: core.Input, args: ['typeaheadlength',] }],
            resultChange: [{ type: core.Output }],
            lookupEvent: [{ type: core.Output }],
            result: [{ type: core.Input }],
            isPanelOpen: [{ type: core.Input }],
            isPanelOpenChange: [{ type: core.Output }],
            templateRef: [{ type: core.ContentChild, args: [core.TemplateRef, { static: true },] }]
        };
        return BaselookupComponent;
    }());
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
    var CodeLookupComponent = /** @class */ (function (_super) {
        tslib.__extends(CodeLookupComponent, _super);
        function CodeLookupComponent(config) {
            var _this = _super.call(this) || this;
            _this.config = config;
            _this.defaulttoolbar = true;
            _this.lookupType = ELookupType.SINGLE;
            _this.mode = Mode.SELECT;
            _this.gridMode = GridMode.MODAl;
            _this.typeAheadLength = 0;
            _this.lookupEventAction = new core.EventEmitter();
            _this.resultChange = new core.EventEmitter();
            _this.isPanelOpen = false;
            _this.registerOnChangeFn = (/**
             * @param {?} val
             * @return {?}
             */
            function (val) { _this.result = val; });
            _this.registerOnTouchFn = (/**
             * @return {?}
             */
            function () { });
            _this.displayFn = (/**
             * @param {?} code
             * @return {?}
             */
            function (code) {
                if (code && (code.shortCode || code.desc)) {
                    return code.shortCode + ' ' + code.desc;
                }
                else {
                    return '';
                }
            });
            _this.lookupEvent = (/**
             * @param {?} action
             * @return {?}
             */
            function (action) {
                switch (action) {
                    case EAction.ADD:
                        _this.registerOnChangeFn(_this.result);
                        break;
                    case EAction.REMOVE:
                        _this.registerOnChangeFn(_this.result);
                        break;
                    case EAction.NOSELECTEDROW:
                        _this.isPanelOpen = !_this.isPanelOpen;
                        setTimeout((/**
                         * @return {?}
                         */
                        function () { _this.isPanelOpen = false; }));
                        break;
                    default:
                        break;
                }
                _this.lookupEventAction.emit(action);
            });
            _this.clearLookup = (/**
             * @return {?}
             */
            function () {
                switch (_this.lookupType) {
                    case ELookupType.SINGLE:
                        _this.result = (/** @type {?} */ ({}));
                        break;
                    case ELookupType.MULTI:
                        _this.result = [];
                        break;
                }
                _this.codeLookRef.clearLookup();
                _this.lookupEventAction.emit(EAction.CLEAR);
            });
            return _this;
        }
        Object.defineProperty(CodeLookupComponent.prototype, "result", {
            get: /**
             * @return {?}
             */
            function () {
                return this.resultValue;
            },
            set: /**
             * @param {?} val
             * @return {?}
             */
            function (val) {
                this.resultValue = val;
                this.resultChange.emit(this.resultValue);
                // this.registerOnChangeFn(this.resultValue);
            },
            enumerable: true,
            configurable: true
        });
        /**
         * @return {?}
         */
        CodeLookupComponent.prototype.ngOnChange = /**
         * @return {?}
         */
        function () {
        };
        /**
         * @return {?}
         */
        CodeLookupComponent.prototype.ngOnInit = /**
         * @return {?}
         */
        function () {
            if (this.config.configservice.Settings && this.config.configservice.Settings.typeaheadOthers) {
                this.typeAheadLength = parseInt(this.config.configservice.Settings.typeaheadOthers);
            }
            if (this.lookupType === ELookupType.SINGLE) {
                this.defaulttoolbar = false;
            }
        };
        /**
         * @param {?} val
         * @return {?}
         */
        CodeLookupComponent.prototype.writeValue = /**
         * @param {?} val
         * @return {?}
         */
        function (val) {
            // this.resultValue = val;
            this.result = val;
        };
        /**
         * @return {?}
         */
        CodeLookupComponent.prototype.ngOnDestroy = /**
         * @return {?}
         */
        function () {
            this.codeRequest = null;
        };
        /**
         * @param {?} fn
         * @return {?}
         */
        CodeLookupComponent.prototype.registerOnChange = /**
         * @param {?} fn
         * @return {?}
         */
        function (fn) {
            this.registerOnChangeFn = fn;
        };
        /**
         * @param {?} fn
         * @return {?}
         */
        CodeLookupComponent.prototype.registerOnTouched = /**
         * @param {?} fn
         * @return {?}
         */
        function (fn) {
            this.registerOnTouchFn = fn;
        };
        /**
         * @param {?} boolV
         * @return {?}
         */
        CodeLookupComponent.prototype.setDisabledState = /**
         * @param {?} boolV
         * @return {?}
         */
        function (boolV) {
            this.disabled = boolV;
        };
        CodeLookupComponent.decorators = [
            { type: core.Component, args: [{
                        selector: 'dxc-claims-code-lookup',
                        template: "<dxc-claims-baselookup #coderef [id]=\"id\" [lookuptype]=\"lookupType\" [mode]=\"mode\" [label]=\"label\" [key]=\"key\"\r\n  [required]=\"required\" [(result)]=\"result\" [gridmode]=\"gridMode\" [sourcerequest]=\"codeRequest\"\r\n  [(isPanelOpen)]=\"isPanelOpen\" [resourcerequest]=\"resourceRequest\" (lookupEvent)=\"lookupEvent($event)\"\r\n  [typeaheadlength]=\"typeAheadLength\" [gridstaterequest]=\"gridStateRequest\" [removeiconarialabel]=\"removeiconarialabel\"\r\n   [allowServerFilter]=\"allowServerFilter\"\r\n  [displayfn]=\"displayFn\" node=\"codes\" [disabled]=\"disabled\" [defaulttoolbar]=\"defaulttoolbar\">\r\n</dxc-claims-baselookup>\r\n",
                        providers: [{
                                provide: forms.NG_VALUE_ACCESSOR,
                                useExisting: core.forwardRef((/**
                                 * @return {?}
                                 */
                                function () { return CodeLookupComponent; })),
                                multi: true
                            }],
                        styles: [""]
                    }] }
        ];
        /** @nocollapse */
        CodeLookupComponent.ctorParameters = function () { return [
            { type: ConfigurationsetupService }
        ]; };
        CodeLookupComponent.propDecorators = {
            codeLookRef: [{ type: core.ViewChild, args: ['coderef', { static: false },] }],
            id: [{ type: core.Input, args: ['id',] }],
            lookupType: [{ type: core.Input, args: ['lookuptype',] }],
            mode: [{ type: core.Input, args: ['mode',] }],
            gridMode: [{ type: core.Input, args: ['gridmode',] }],
            label: [{ type: core.Input, args: ['label',] }],
            removeiconarialabel: [{ type: core.Input, args: ['removeiconarialabel',] }],
            key: [{ type: core.Input, args: ['key',] }],
            required: [{ type: core.Input, args: ['isrequired',] }],
            allowServerFilter: [{ type: core.Input, args: ['allowServerFilter',] }],
            codeRequest: [{ type: core.Input, args: ['sourcerequest',] }],
            gridStateRequest: [{ type: core.Input, args: ['gridstaterequest',] }],
            resourceRequest: [{ type: core.Input, args: ['resourcerequest',] }],
            disabled: [{ type: core.Input, args: ['disabled',] }],
            typeAheadLength: [{ type: core.Input, args: ['typeaheadlength',] }],
            lookupEventAction: [{ type: core.Output, args: ['lookupeventaction',] }],
            resultChange: [{ type: core.Output }],
            result: [{ type: core.Input }]
        };
        return CodeLookupComponent;
    }(BaseComponent));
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
    var CrudLookupComponent = /** @class */ (function (_super) {
        tslib.__extends(CrudLookupComponent, _super);
        function CrudLookupComponent(config) {
            var _this = _super.call(this) || this;
            _this.config = config;
            _this.defaulttoolbar = true;
            _this.lookupType = ELookupType.SINGLE;
            _this.mode = Mode.SELECT;
            _this.gridMode = GridMode.MODAl;
            _this.resultChange = new core.EventEmitter();
            _this.isPanelOpen = false;
            _this.registerOnChangeFn = (/**
             * @param {?} val
             * @return {?}
             */
            function (val) { _this.result = val; });
            _this.registerOnTouchFn = (/**
             * @return {?}
             */
            function () { });
            _this.displayFn = (/**
             * @param {?} code
             * @return {?}
             */
            function (code) {
                if (code && (code.shortCode || code.desc)) {
                    return code.shortCode + ' ' + code.desc;
                }
                else {
                    return '';
                }
            });
            _this.lookupEvent = (/**
             * @param {?} action
             * @return {?}
             */
            function (action) {
                switch (action) {
                    case EAction.ADD:
                        _this.registerOnChangeFn(_this.result);
                        break;
                    case EAction.REMOVE:
                        _this.registerOnChangeFn(_this.result);
                        break;
                    case EAction.NOSELECTEDROW:
                        _this.isPanelOpen = !_this.isPanelOpen;
                        setTimeout((/**
                         * @return {?}
                         */
                        function () { _this.isPanelOpen = false; }));
                        break;
                    default:
                        break;
                }
            });
            return _this;
        }
        Object.defineProperty(CrudLookupComponent.prototype, "result", {
            get: /**
             * @return {?}
             */
            function () {
                return this.resultValue;
            },
            set: /**
             * @param {?} val
             * @return {?}
             */
            function (val) {
                this.resultValue = val;
                this.resultChange.emit(this.resultValue);
            },
            enumerable: true,
            configurable: true
        });
        /**
         * @return {?}
         */
        CrudLookupComponent.prototype.ngOnChange = /**
         * @return {?}
         */
        function () {
        };
        /**
         * @return {?}
         */
        CrudLookupComponent.prototype.ngOnInit = /**
         * @return {?}
         */
        function () {
        };
        /**
         * @param {?} val
         * @return {?}
         */
        CrudLookupComponent.prototype.writeValue = /**
         * @param {?} val
         * @return {?}
         */
        function (val) {
            this.resultValue = val;
        };
        /**
         * @return {?}
         */
        CrudLookupComponent.prototype.ngOnDestroy = /**
         * @return {?}
         */
        function () {
        };
        /**
         * @param {?} fn
         * @return {?}
         */
        CrudLookupComponent.prototype.registerOnChange = /**
         * @param {?} fn
         * @return {?}
         */
        function (fn) {
            this.registerOnChangeFn = fn;
        };
        /**
         * @param {?} fn
         * @return {?}
         */
        CrudLookupComponent.prototype.registerOnTouched = /**
         * @param {?} fn
         * @return {?}
         */
        function (fn) {
            this.registerOnTouchFn = fn;
        };
        /**
         * @param {?} boolV
         * @return {?}
         */
        CrudLookupComponent.prototype.setDisabledState = /**
         * @param {?} boolV
         * @return {?}
         */
        function (boolV) {
            this.disabled = boolV;
        };
        CrudLookupComponent.decorators = [
            { type: core.Component, args: [{
                        selector: 'dxc-claims-crud-lookup',
                        template: "<dxc-claims-baselookup  #coderef [id]=\"id\" [lookuptype]=\"lookupType\" [mode]=\"mode\" [label]=\"label\" [key]=\"key\"\r\n  [required]=\"required\" [(result)]=\"result\" [gridmode]=\"gridMode\" (lookupEvent)=\"lookupEvent($event)\"\r\n  [addrequired]=\"addrequired\" [minimumColumns]=\"minimumColumns\" [maximumColumns]=\"maximumColumns\"\r\n  [removeiconarialabel]=\"removeiconarialabel\" [autosearchrequired]=\"autosearchrequired\"\r\n  [displayfn]=\"displayFn\" [disabled]=\"disabled\">\r\n</dxc-claims-baselookup>\r\n",
                        providers: [{
                                provide: forms.NG_VALUE_ACCESSOR,
                                useExisting: core.forwardRef((/**
                                 * @return {?}
                                 */
                                function () { return CrudLookupComponent; })),
                                multi: true
                            }],
                        styles: [""]
                    }] }
        ];
        /** @nocollapse */
        CrudLookupComponent.ctorParameters = function () { return [
            { type: ConfigurationsetupService }
        ]; };
        CrudLookupComponent.propDecorators = {
            appFoo: [{ type: core.ViewChild, args: ['appFoo', { static: false },] }],
            id: [{ type: core.Input, args: ['id',] }],
            lookupType: [{ type: core.Input, args: ['lookuptype',] }],
            mode: [{ type: core.Input, args: ['mode',] }],
            gridMode: [{ type: core.Input, args: ['gridmode',] }],
            label: [{ type: core.Input, args: ['label',] }],
            removeiconarialabel: [{ type: core.Input, args: ['removeiconarialabel',] }],
            addrequired: [{ type: core.Input, args: ['addrequired',] }],
            autosearchrequired: [{ type: core.Input, args: ['autosearchrequired',] }],
            minimumColumns: [{ type: core.Input, args: ['minimumColumns',] }],
            maximumColumns: [{ type: core.Input, args: ['maximumColumns',] }],
            key: [{ type: core.Input, args: ['key',] }],
            required: [{ type: core.Input, args: ['isrequired',] }],
            disabled: [{ type: core.Input, args: ['disabled',] }],
            resultChange: [{ type: core.Output }],
            result: [{ type: core.Input }]
        };
        return CrudLookupComponent;
    }(BaseComponent));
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
    var UserLookupComponent = /** @class */ (function (_super) {
        tslib.__extends(UserLookupComponent, _super);
        function UserLookupComponent(commonServiceEvent, lookupService, messageService) {
            var _this = _super.call(this) || this;
            _this.commonServiceEvent = commonServiceEvent;
            _this.lookupService = lookupService;
            _this.messageService = messageService;
            _this.lookupType = ELookupType.MULTI;
            _this.mode = Mode.GRID;
            _this.gridMode = GridMode.MODAl;
            _this.userlookupoptions = [EUserLookupOptions.MyUsers, EUserLookupOptions.Users, EUserLookupOptions.Groups];
            _this.resultChange = new core.EventEmitter();
            _this.lookupTypeValues = ELookupType;
            _this.selectedIndex = 0;
            _this.allowMyUsers = false;
            _this.allowUsers = false;
            _this.allowGroups = false;
            _this.gridId = '';
            _this.rowIdentity = '';
            _this.enableQuickLookup = false;
            _this.registerOnChangeFn = (/**
             * @param {?} value
             * @return {?}
             */
            function (value) { });
            _this.registerOnTouchFn = (/**
             * @return {?}
             */
            function () { });
            _this.lookupEvent = (/**
             * @param {?} value
             * @return {?}
             */
            function (value) {
                switch (value) {
                    case EAction.ADD:
                        _this.registerOnChangeFn(_this.result);
                        break;
                    case EAction.REMOVE:
                        _this.registerOnChangeFn(_this.result);
                        break;
                    case EAction.NOSELECTEDROW:
                        switch (_this.selectedTab) {
                            case EUserLookupOptions.MyUsers:
                            case EUserLookupOptions.Users:
                                _this.messageService.Error(_this.resources.usersselectionerror.description);
                                break;
                            case EUserLookupOptions.Groups:
                                _this.messageService.Error(_this.resources.groupsselectionerror.description);
                                break;
                        }
                        break;
                    case EAction.PANELOPEN:
                        _this.selectedIndex = 0;
                        break;
                }
            });
            _this.getMyUsersList = (/**
             * @return {?}
             */
            function () {
                _this.gridStateRequest = _this.userGridStateRequest;
                _this.gridId = "myusersgrid";
                _this.rowIdentity = "users";
                _this.gridRequest = _this.myUserGridRequest;
                _this.selectedTab = EUserLookupOptions.MyUsers;
            });
            _this.getUsersList = (/**
             * @return {?}
             */
            function () {
                _this.gridStateRequest = _this.userGridStateRequest;
                _this.gridId = "usersgrid";
                _this.rowIdentity = "users";
                _this.gridRequest = _this.userGridRequest;
                _this.selectedTab = EUserLookupOptions.Users;
            });
            _this.getGroupsList = (/**
             * @return {?}
             */
            function () {
                _this.gridStateRequest = _this.groupGridStateRequest;
                _this.gridId = "groupsgrid";
                _this.rowIdentity = "groups";
                _this.gridRequest = _this.groupGridRequest;
                _this.selectedTab = EUserLookupOptions.Groups;
            });
            _this.tabSelection = (/**
             * @param {?} tabInfo
             * @return {?}
             */
            function (tabInfo) {
                if (tabInfo && tabInfo.tab) {
                    /** @type {?} */
                    var tabLabel = tabInfo.tab.textLabel;
                    _this.baseLookup.showGrid = false;
                    switch (tabLabel) {
                        case EUserLookupOptions.MyUsers:
                            _this.getMyUsersList();
                            break;
                        case EUserLookupOptions.Users:
                            _this.getUsersList();
                            break;
                        case EUserLookupOptions.Groups:
                            _this.getGroupsList();
                            break;
                    }
                    _this.selectedIndex = tabInfo.index;
                    setTimeout((/**
                     * @return {?}
                     */
                    function () { _this.baseLookup.showGrid = true; }));
                    //this.baseLookup.reloadLookupGrid();
                }
            });
            _this.gridEventResponse = (/**
             * @param {?} ev
             * @return {?}
             */
            function (ev) {
                /** @type {?} */
                var returnValue = false;
                switch (ev.eventtype) {
                    case EventType.CLICK:
                        if (ev.cell && ev.cell.colId == 'isFavorite') {
                            /** @type {?} */
                            var row = ev.data;
                            if (row && row._options && row._options.links) {
                                /** @type {?} */
                                var link = row._options.links.filter((/**
                                 * @param {?} x
                                 * @return {?}
                                 */
                                function (x) { return (x.rel && x.rel.toLowerCase() === 'update' && x.method && x.method.toLowerCase() === 'patch'); }));
                                if (link.length > 0) {
                                    /** @type {?} */
                                    var request = {
                                        url: link[0].href,
                                        methodtype: EMethod.PATCH,
                                        body: {
                                            IsFavorite: row.isFavorite
                                        }
                                    };
                                    _this.lookupService.updateFavoriteUser(request).subscribe((/**
                                     * @param {?} response
                                     * @return {?}
                                     */
                                    function (response) {
                                        if (_this.selectedTab == EUserLookupOptions.MyUsers) {
                                            _this.baseLookup.showGrid = false;
                                            returnValue = false;
                                            setTimeout((/**
                                             * @return {?}
                                             */
                                            function () { _this.baseLookup.showGrid = true; }), 100);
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
            _this.displayFn = (/**
             * @param {?} user
             * @return {?}
             */
            function (user) {
                if (user && user.name) {
                    return user.name;
                }
                else {
                    return '';
                }
            });
            _this.setResult = (/**
             * @param {?} val
             * @param {?} baseResult
             * @return {?}
             */
            function (val, baseResult) {
                /** @type {?} */
                var resultValues = [];
                switch (_this.lookupType) {
                    case ELookupType.MULTI:
                        if (!_this.resultValue || (baseResult == null || baseResult.length == 0)) {
                            _this.resultValue = [];
                        }
                        if (val.constructor === Array) {
                            val.forEach((/**
                             * @param {?} element
                             * @return {?}
                             */
                            function (element) {
                                /** @type {?} */
                                var filteredValue = _this.resultValue.filter((/**
                                 * @param {?} x
                                 * @return {?}
                                 */
                                function (x) { return (x.id === element.id && (x.type != null && element.type != null && x.type.toLowerCase() === element.type.toLowerCase())); }));
                                if (filteredValue == null || (filteredValue != null && filteredValue.length === 0) && element != null && element.id > 0) {
                                    resultValues.push(element);
                                }
                            }));
                        }
                        else {
                            /** @type {?} */
                            var filteredValue = _this.resultValue.filter((/**
                             * @param {?} x
                             * @return {?}
                             */
                            function (x) { return (x.id === val.id && x.type === val.type); }));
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
            return _this;
        }
        ;
        Object.defineProperty(UserLookupComponent.prototype, "result", {
            get: /**
             * @return {?}
             */
            function () {
                return this.resultValue;
            },
            set: /**
             * @param {?} val
             * @return {?}
             */
            function (val) {
                this.resultValue = val;
                this.resultChange.emit(this.resultValue);
            },
            enumerable: true,
            configurable: true
        });
        /**
         * @return {?}
         */
        UserLookupComponent.prototype.ngOnInit = /**
         * @return {?}
         */
        function () {
            this.UpdateLookupOptions();
            this.GetLookupResources();
        };
        /**
         * @param {?} val
         * @return {?}
         */
        UserLookupComponent.prototype.writeValue = /**
         * @param {?} val
         * @return {?}
         */
        function (val) {
            if (val)
                this.resultValue = val;
            else
                this.resultValue = this.lookupType === ELookupType.MULTI ? [] : {};
        };
        /**
         * @param {?} fn
         * @return {?}
         */
        UserLookupComponent.prototype.registerOnChange = /**
         * @param {?} fn
         * @return {?}
         */
        function (fn) {
            this.registerOnChangeFn = fn;
        };
        /**
         * @param {?} fn
         * @return {?}
         */
        UserLookupComponent.prototype.registerOnTouched = /**
         * @param {?} fn
         * @return {?}
         */
        function (fn) {
            this.registerOnTouchFn = fn;
        };
        /**
         * @param {?} value
         * @return {?}
         */
        UserLookupComponent.prototype.setDisabledState = /**
         * @param {?} value
         * @return {?}
         */
        function (value) {
            this.disabled = value;
        };
        /**
         * @private
         * @return {?}
         */
        UserLookupComponent.prototype.UpdateLookupOptions = /**
         * @private
         * @return {?}
         */
        function () {
            var _this = this;
            this.userlookupoptions.forEach((/**
             * @param {?} option
             * @return {?}
             */
            function (option) {
                switch (option) {
                    case EUserLookupOptions.MyUsers:
                        _this.allowMyUsers = true;
                        break;
                    case EUserLookupOptions.Users:
                        _this.allowUsers = true;
                        break;
                    case EUserLookupOptions.Groups:
                        _this.allowGroups = true;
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
        };
        /**
         * @private
         * @return {?}
         */
        UserLookupComponent.prototype.GetLookupResources = /**
         * @private
         * @return {?}
         */
        function () {
            var _this = this;
            this.lookupService.getResource(this.lookupResourceRequest).subscribe((/**
             * @param {?} resource
             * @return {?}
             */
            function (resource) {
                if (resource && resource._embedded && resource._embedded.pageResources)
                    _this.resources = resource._embedded.pageResources;
            }));
        };
        UserLookupComponent.decorators = [
            { type: core.Component, args: [{
                        selector: 'dxc-claims-user-lookup',
                        template: "<dxc-claims-baselookup [id]=\"gridId\" [lookuptype]=\"lookupType\" (lookupEvent)=\"lookupEvent($event)\"\r\n  [customtoolbar]=\"true\" [mode]=\"mode\" [label]=\"label\" [key]=\"key\" [required]=\"required\" [(result)]=\"result\"\r\n  [gridmode]=\"gridMode\" [removeiconarialabel]=\"removeiconarialabel\" [sourcerequest]=\"gridRequest\" [gridstaterequest]=\"gridStateRequest\"\r\n  [defaulttoolbar]=\"lookupType === lookupTypeValues.SINGLE ? false : true\" [enablequicklookup]=\"enableQuickLookup\"\r\n  [quicklookuprequest]=\"quickLookupRequest\" [setSelectionResult]=\"setResult\" [disabled]=\"disabled\" [node]=\"rowIdentity\"\r\n  [lookupGridEvent]=\"gridEventResponse\" [resourcerequest]=\"resourceRequest\" [displayfn]=\"displayFn\" #baseLookup>\r\n  <ng-container content=\"toolbar\">\r\n    <mat-tab-group animationDuration=\"900ms\" class=\"hidden-tab-content tabs-holder\" [(selectedIndex)]=\"selectedIndex\"\r\n      (selectedTabChange)=\"tabSelection($event)\">\r\n      <mat-tab *ngFor=\"let userlookupoption of userlookupoptions;\" [label]=\"userlookupoption\">\r\n        <ng-template *ngIf=\"userlookupoption == 0\" mat-tab-label>\r\n          <mat-icon style=\"margin-right: 10px;\">emoji_people</mat-icon>\r\n          <span>{{resources?.lblMyUsers.description}}</span>\r\n        </ng-template>\r\n        <ng-template *ngIf=\"userlookupoption == 1\" mat-tab-label>\r\n          <mat-icon style=\"margin-right: 10px;\">person</mat-icon>\r\n          <span>{{resources?.lblUsers.description}}</span>\r\n        </ng-template>\r\n        <ng-template *ngIf=\"userlookupoption == 2\" mat-tab-label>\r\n          <mat-icon style=\"margin-right: 10px;\">group</mat-icon>\r\n          <span>{{resources?.lblGroups.description}}</span>\r\n        </ng-template>\r\n      </mat-tab>\r\n    </mat-tab-group>\r\n  </ng-container>\r\n</dxc-claims-baselookup>\r\n",
                        encapsulation: core.ViewEncapsulation.None,
                        providers: [{
                                provide: forms.NG_VALUE_ACCESSOR,
                                useExisting: core.forwardRef((/**
                                 * @return {?}
                                 */
                                function () { return UserLookupComponent; })),
                                multi: true,
                            }],
                        styles: [".hidden-tab-content .mat-tab-body{height:0!important;overflow:hidden!important;display:none!important;min-height:0!important}.tabs-holder .mat-ink-bar{min-width:160px}"]
                    }] }
        ];
        /** @nocollapse */
        UserLookupComponent.ctorParameters = function () { return [
            { type: GridHelper },
            { type: LookupService },
            { type: MessageService }
        ]; };
        UserLookupComponent.propDecorators = {
            baseLookup: [{ type: core.ViewChild, args: ['baseLookup', { static: false },] }],
            id: [{ type: core.Input, args: ['id',] }],
            lookupType: [{ type: core.Input, args: ['lookuptype',] }],
            mode: [{ type: core.Input, args: ['mode',] }],
            gridMode: [{ type: core.Input, args: ['gridmode',] }],
            label: [{ type: core.Input, args: ['label',] }],
            removeiconarialabel: [{ type: core.Input, args: ['removeiconarialabel',] }],
            key: [{ type: core.Input, args: ['key',] }],
            required: [{ type: core.Input, args: ['isrequired',] }],
            myUserGridRequest: [{ type: core.Input, args: ['myusergridrequest',] }],
            userGridRequest: [{ type: core.Input, args: ['usergridrequest',] }],
            groupGridRequest: [{ type: core.Input, args: ['groupgridrequest',] }],
            userGridStateRequest: [{ type: core.Input, args: ['usergridstaterequest',] }],
            groupGridStateRequest: [{ type: core.Input, args: ['groupgridstaterequest',] }],
            resourceRequest: [{ type: core.Input, args: ['resourcerequest',] }],
            lookupResourceRequest: [{ type: core.Input, args: ['lookupresourcerequest',] }],
            disabled: [{ type: core.Input, args: ['disabled',] }],
            userlookupoptions: [{ type: core.Input, args: ['userlookupoptions',] }],
            resultChange: [{ type: core.Output }],
            result: [{ type: core.Input }]
        };
        return UserLookupComponent;
    }(BaseComponent));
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
    var OrghlookupService = /** @class */ (function () {
        function OrghlookupService(config, serviceRequest) {
            this.config = config;
            this.serviceRequest = serviceRequest;
        }
        /**
         * @param {?} request
         * @return {?}
         */
        OrghlookupService.prototype.multiLingualResource = /**
         * @param {?} request
         * @return {?}
         */
        function (request) {
            return this.serviceRequest.get(request.url, request.params);
        };
        OrghlookupService.decorators = [
            { type: core.Injectable, args: [{
                        providedIn: 'root'
                    },] }
        ];
        /** @nocollapse */
        OrghlookupService.ctorParameters = function () { return [
            { type: ConfigurationsetupService },
            { type: HttpcallService }
        ]; };
        /** @nocollapse */ OrghlookupService.ngInjectableDef = core.ɵɵdefineInjectable({ factory: function OrghlookupService_Factory() { return new OrghlookupService(core.ɵɵinject(ConfigurationsetupService), core.ɵɵinject(HttpcallService)); }, token: OrghlookupService, providedIn: "root" });
        return OrghlookupService;
    }());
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
    var ResourceRequest = {
        url: '',
        methodtype: EMethod.GET
    };
    /** @type {?} */
    var GridStateRequest = {
        url: baseCodesPath.replace('{codetable}', 'DOCUMENT_TYPE'),
        methodtype: EMethod.GET,
        params: new http.HttpParams()
            .set('gridId', 'codelookuptext1')
            .set('start', '0')
    };
    /** @type {?} */
    var stateCodeRequest = {
        url: '',
        methodtype: EMethod.GET,
    };
    /** @enum {number} */
    var SEARCHEVENT = {
        DEFAULTLEVEl: 0,
        SPECIFICBRANCH: 1,
    };
    SEARCHEVENT[SEARCHEVENT.DEFAULTLEVEl] = 'DEFAULTLEVEl';
    SEARCHEVENT[SEARCHEVENT.SPECIFICBRANCH] = 'SPECIFICBRANCH';
    var OrghlookupSearchComponent = /** @class */ (function () {
        function OrghlookupSearchComponent(config) {
            var _this = this;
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
            this.defaultParamsConfiguration = new http.HttpParams();
            this.searchSpecificBranchDisabled = false;
            this.defaultOrghLevelDisabled = false;
            this.orghLevelSearchDisabled = false;
            this.searchClick = new core.EventEmitter();
            this.searchMainClick = new core.EventEmitter();
            this.escapeClose = new core.EventEmitter();
            this.searchSpecificBranchChange = new core.EventEmitter();
            this.sChkFilterChange = new core.EventEmitter();
            this.orghLevelSearchChange = new core.EventEmitter();
            this.textSearchChange = new core.EventEmitter();
            this.orghCityChange = new core.EventEmitter();
            this.stateChange = new core.EventEmitter();
            this.orghZipCodeChange = new core.EventEmitter();
            this.defaultOrghLevelChange = new core.EventEmitter();
            this.clonetoNext = (/**
             * @return {?}
             */
            function () {
            });
            this.controlEvent = (/**
             * @param {?} controlName
             * @param {?} value
             * @return {?}
             */
            function (controlName, value) {
                switch (controlName.toLowerCase()) {
                    case 'searchspecificbranch':
                        _this.searchClick.emit(SEARCHEVENT.SPECIFICBRANCH);
                        break;
                    case 'defaultorghlevel':
                        _this.defaultOrghLevel = value;
                        _this.orghLevelSearch = value;
                        _this.searchClick.emit(SEARCHEVENT.DEFAULTLEVEl);
                        break;
                    default:
                        break;
                }
            });
            this.orghLevelSearchFn = (/**
             * @param {?} value
             * @return {?}
             */
            function (value) {
                _this.orghLevelSearch = value;
            });
            this.cloneThroughLevel = (/**
             * @return {?}
             */
            function () {
            });
            this.resetSearch = (/**
             * @return {?}
             */
            function () {
                _this.orghCity = '';
                _this.orghZipCode = '';
                _this.textSearch = '';
                /** @type {?} */
                var defaultlevelCode = _this.defaultParamsConfiguration.get('defaultlevel') !== null ?
                    _this.defaultParamsConfiguration.get('defaultlevel') : '';
                for (var i = 0; i < _this.orghLevel.length; i++) {
                    /** @type {?} */
                    var l = _this.orghLevel[i];
                    if (defaultlevelCode.toLowerCase() === l.shortCode.toLowerCase()) {
                        _this.defaultOrghLevel = l.value;
                        break;
                    }
                }
                /** @type {?} */
                var allowedlevelCode = _this.defaultParamsConfiguration.get('allowedlevel') !== null ?
                    _this.defaultParamsConfiguration.get('allowedlevel') : 'DT';
                // tslint:disable-next-line: prefer-for-of
                for (var i = 0; i < _this.orghLevel.length; i++) {
                    /** @type {?} */
                    var l = _this.orghLevel[i];
                    if (allowedlevelCode.toLowerCase() === l.shortCode.toLowerCase()) {
                        //this.allowedlevel = l.value;
                    }
                }
                _this.stateValue = { id: 0, desc: '', shortCode: '', table: '' };
                // this.effdatefilter = false;
                //this.searchSpecificBranch = false;
            });
            /** @type {?} */
            var url = '';
            /** @type {?} */
            var server = '';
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
        Object.defineProperty(OrghlookupSearchComponent.prototype, "searchSpecificBranch", {
            get: /**
             * @return {?}
             */
            function () {
                return this.searchSpecificBranchValue;
            },
            set: /**
             * @param {?} value
             * @return {?}
             */
            function (value) {
                this.searchSpecificBranchValue = value;
                this.searchSpecificBranchChange.emit(value);
            },
            enumerable: true,
            configurable: true
        });
        Object.defineProperty(OrghlookupSearchComponent.prototype, "sChkFilter", {
            get: /**
             * @return {?}
             */
            function () {
                return this.sChkFilterValue;
            },
            set: /**
             * @param {?} value
             * @return {?}
             */
            function (value) {
                this.sChkFilterValue = value;
                this.sChkFilterChange.emit(value);
            },
            enumerable: true,
            configurable: true
        });
        Object.defineProperty(OrghlookupSearchComponent.prototype, "orghLevelSearch", {
            get: /**
             * @return {?}
             */
            function () {
                return this.orghLevelSearchValue;
            },
            set: /**
             * @param {?} value
             * @return {?}
             */
            function (value) {
                this.orghLevelSearchValue = value;
                this.orghLevelSearchChange.emit(value);
            },
            enumerable: true,
            configurable: true
        });
        Object.defineProperty(OrghlookupSearchComponent.prototype, "textSearch", {
            get: /**
             * @return {?}
             */
            function () {
                return this.textSearchValue;
            },
            set: /**
             * @param {?} value
             * @return {?}
             */
            function (value) {
                this.textSearchValue = value;
                this.textSearchChange.emit(value);
            },
            enumerable: true,
            configurable: true
        });
        Object.defineProperty(OrghlookupSearchComponent.prototype, "orghCity", {
            get: /**
             * @return {?}
             */
            function () {
                return this.orghCityValue;
            },
            set: /**
             * @param {?} value
             * @return {?}
             */
            function (value) {
                this.orghCityValue = value;
                this.orghCityChange.emit(value);
            },
            enumerable: true,
            configurable: true
        });
        Object.defineProperty(OrghlookupSearchComponent.prototype, "state", {
            get: /**
             * @return {?}
             */
            function () {
                return this.stateValue;
            },
            set: /**
             * @param {?} value
             * @return {?}
             */
            function (value) {
                this.stateValue = value;
                this.stateChange.emit(value);
            },
            enumerable: true,
            configurable: true
        });
        Object.defineProperty(OrghlookupSearchComponent.prototype, "orghZipCode", {
            get: /**
             * @return {?}
             */
            function () {
                return this.orghZipCodeValue;
            },
            set: /**
             * @param {?} value
             * @return {?}
             */
            function (value) {
                this.orghZipCodeValue = value;
                this.orghZipCodeChange.emit(value);
            },
            enumerable: true,
            configurable: true
        });
        Object.defineProperty(OrghlookupSearchComponent.prototype, "defaultOrghLevel", {
            get: /**
             * @return {?}
             */
            function () {
                return this.defaultOrghLevelValue;
            },
            set: /**
             * @param {?} value
             * @return {?}
             */
            function (value) {
                this.defaultOrghLevelValue = value;
                this.defaultOrghLevelChange.emit(value);
            },
            enumerable: true,
            configurable: true
        });
        /**
         * @return {?}
         */
        OrghlookupSearchComponent.prototype.ngOnInit = /**
         * @return {?}
         */
        function () {
        };
        /**
         * @return {?}
         */
        OrghlookupSearchComponent.prototype.SearchMain = /**
         * @return {?}
         */
        function () {
            this.searchMainClick.emit();
        };
        /**
         * @return {?}
         */
        OrghlookupSearchComponent.prototype.onkeyup = /**
         * @return {?}
         */
        function () {
            this.escapeClose.emit();
        };
        OrghlookupSearchComponent.decorators = [
            { type: core.Component, args: [{
                        selector: 'dxc-claims-orghlookup-search',
                        template: "<div class=\"panel panel-info\" panel-class=\"panel-info\" is-open=\"isAccordianOpen\">\r\n\r\n  <div class=\"mb-2 mt-2 btnhieght\">\r\n    <dxc-claims-button id=\"search\" iconname=\"search\" [title]=\"resource?.ttsearch.description\" (onclick)=\"SearchMain()\">\r\n    </dxc-claims-button>\r\n    <dxc-claims-button id=\"resetsearch\"  [title]=\"resource?.ttreset.description\" iconname=\"restore\"\r\n      (onclick)=\"resetSearch()\"> \r\n    </dxc-claims-button>\r\n  </div>\r\n  <div>\r\n    <div class=\"row panel-heading active\" tabindex=\"0\">\r\n      <label>{{resource?.lblorganizationhierarchy.description}}\r\n      </label>\r\n    </div>\r\n    <div class=\"row\">\r\n      <div class=\"col-md-12 ng-binding\" style=\"font-size:12px;float:left;font-weight:700;\r\n        color:#1f74ad;background-color:#f0f8ff;\">\r\n        {{resource?.lblfilterOrgHierarchy.description}}</div>\r\n    </div>\r\n    <div class=\"row\">\r\n      <div class=\"form-group col-md-3\">\r\n        <dxc-claims-label id=\"lbl_lblDefaultExpansion\" [text]=\"resource?.lblDefaultExpansion.description\"></dxc-claims-label>\r\n        <div>\r\n          <dxc-claims-dropdown arialabelledby=\"lbl_lblDefaultExpansion\" labelPosition=\"after\" [value]=\"defaultOrghLevel\" [options]=\"orghLevel\"\r\n            (onChange)=\"controlEvent('defaultorghlevel', $event)\" [disabled]=\"defaultOrghLevelDisabled\">\r\n          </dxc-claims-dropdown>\r\n        </div>\r\n      </div>\r\n    </div>\r\n    <div class=\"row\">\r\n      <div class=\"col-md-12 ng-binding\" style=\"font-size:12px;float:left;font-weight:700;\r\n        color:#1f74ad;background-color:#f0f8ff;\">\r\n        {{resource?.lblSearchOrgHierarchy.description}}</div>\r\n    </div>\r\n    <div class=\"row\">\r\n      <div class=\"form-group col-md-3\">\r\n        <dxc-claims-label id=\"lbl_lblSearchSelectedBranch\" [text]=\"resource?.lblSearchSelectedBranch.description\"></dxc-claims-label>\r\n        <div>\r\n          <dxc-claims-checkbox arialabelledby=\"lbl_lblSearchSelectedBranch\"  labelPosition=\"after\" [(checked)]=\"searchSpecificBranch\"\r\n            (OnChange)=\"controlEvent('searchSpecificBranch', $event)\" [disabled]=\"searchSpecificBranchDisabled\">\r\n          </dxc-claims-checkbox>\r\n        </div>\r\n      </div>\r\n      <div class=\"form-group col-md-3\">\r\n        <dxc-claims-label id=\"lbl_lblFilterEffectiveDate\" [text]=\"resource?.lblFilterEffectiveDate.description\"></dxc-claims-label>\r\n        <div>\r\n          <dxc-claims-checkbox arialabelledby=\"lbl_lblFilterEffectiveDate\" labelPosition=\"after\" [(checked)]=\"sChkFilter\">\r\n          </dxc-claims-checkbox>\r\n        </div>\r\n      </div>\r\n      <div class=\"form-group col-md-3\">\r\n        <dxc-claims-label id=\"lbl_lblSearchSpecific\" [text]=\"resource?.lblSearchSpecific.description\"></dxc-claims-label>\r\n        <div>\r\n          <dxc-claims-dropdown arialabelledby=\"lbl_lblSearchSpecific\" labelPosition=\"after\" [value]=\"orghLevelSearch\" (onChange)=\"orghLevelSearchFn($event)\"\r\n            [options]=\"orghLevel\" [disabled]=\"orghLevelSearchDisabled\">\r\n          </dxc-claims-dropdown>\r\n        </div>\r\n      </div>\r\n    </div>\r\n    <div class=\"row\">\r\n      <div class=\"form-group col-md-3\">\r\n        <dxc-claims-label id=\"lbl_lblSearchString\" [text]=\"resource?.lblSearchString.description\"></dxc-claims-label>\r\n        <div>\r\n          <dxc-claims-textinput arialabelledby=\"lbl_lblSearchString\" size=\"fillParent\" [(value)]=\"textSearch\"></dxc-claims-textinput>\r\n        </div>\r\n      </div>\r\n      <div class=\"form-group col-md-3\">\r\n        <dxc-claims-label id=\"lbl_lblCity\" [text]=\"resource?.lblCity.description\"></dxc-claims-label>\r\n        <div>\r\n          <dxc-claims-textinput arialabelledby=\"lbl_lblCity\" size=\"fillParent\" [(value)]=\"orghCity\"></dxc-claims-textinput>\r\n        </div>\r\n      </div>\r\n      <div class=\"form-group col-md-3\">\r\n        <dxc-claims-label [text]=\"resource?.lblState.description\"></dxc-claims-label>\r\n        <div>\r\n          <dxc-claims-code-lookup [mode]=\"lookupModeType.GRID\" [label]=\"resource?.lblState.description\"\r\n            [gridmode]=\"GridModeValues.MODAl\" [lookuptype]=\"lookupType.SINGLE\" [(result)]=\"state\"\r\n            [gridstaterequest]=\"gridStateRequest\" [sourcerequest]=\"stateCodeRequest\"\r\n            [resourcerequest]=\"resourceRequest\"></dxc-claims-code-lookup>\r\n        </div>\r\n      </div>\r\n      <div class=\"form-group col-md-3\">\r\n        <dxc-claims-label id=\"lbl_lblZipCode\" [text]=\"resource?.lblZipCode.description\"></dxc-claims-label>\r\n        <div>\r\n          <dxc-claims-textinput arialabelledby=\"lbl_lblZipCode\" [(value)]=\"orghZipCode\"></dxc-claims-textinput>\r\n        </div>\r\n      </div>\r\n    </div>\r\n  </div>\r\n</div>\r\n",
                        styles: [""]
                    }] }
        ];
        /** @nocollapse */
        OrghlookupSearchComponent.ctorParameters = function () { return [
            { type: ConfigurationsetupService }
        ]; };
        OrghlookupSearchComponent.propDecorators = {
            apiResource: [{ type: core.Input }],
            resource: [{ type: core.Input }],
            searchSpecificBranchDisabled: [{ type: core.Input }],
            defaultOrghLevelDisabled: [{ type: core.Input }],
            orghLevelSearchDisabled: [{ type: core.Input }],
            searchClick: [{ type: core.Output }],
            searchMainClick: [{ type: core.Output }],
            escapeClose: [{ type: core.Output }],
            orghLevel: [{ type: core.Input }],
            searchSpecificBranchChange: [{ type: core.Output }],
            searchSpecificBranch: [{ type: core.Input }],
            sChkFilterChange: [{ type: core.Output }],
            sChkFilter: [{ type: core.Input }],
            orghLevelSearchChange: [{ type: core.Output }],
            orghLevelSearch: [{ type: core.Input }],
            textSearchChange: [{ type: core.Output }],
            textSearch: [{ type: core.Input }],
            orghCityChange: [{ type: core.Output }],
            orghCity: [{ type: core.Input }],
            stateChange: [{ type: core.Output }],
            state: [{ type: core.Input }],
            orghZipCodeChange: [{ type: core.Output }],
            orghZipCode: [{ type: core.Input }],
            defaultOrghLevelChange: [{ type: core.Output }],
            defaultOrghLevel: [{ type: core.Input }],
            onkeyup: [{ type: core.HostListener, args: ["document:keyup.esc",] }]
        };
        return OrghlookupSearchComponent;
    }());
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
    var View = {
        GRID: 0,
        TREE: 1,
    };
    View[View.GRID] = 'GRID';
    View[View.TREE] = 'TREE';
    /** @type {?} */
    var orghLevel = [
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
    var OrghlookupComponent = /** @class */ (function (_super) {
        tslib.__extends(OrghlookupComponent, _super);
        function OrghlookupComponent(helper, messageService) {
            var _this = _super.call(this) || this;
            _this.helper = helper;
            _this.messageService = messageService;
            _this.topNode = new Array();
            _this.label = 'Orgh Lookup';
            _this.lookupType = ELookupType.SINGLE;
            _this.allowMultipleSelection = _this.lookupType === ELookupType.SINGLE ? false : true;
            _this.mode = Mode.GRID;
            _this.gridMode = GridMode.MODAl;
            _this.disableDefaultLevel = false;
            _this.orghLevelSearchDisabled = false;
            _this.allowTreeView = true;
            _this.action = new core.EventEmitter();
            _this.resultChange = new core.EventEmitter();
            _this.treeresultChange = new core.EventEmitter();
            _this.isSearch = false;
            _this.searchSpecificBranchDisabled = false;
            _this.defaultOrghLevelDisabled = false;
            _this.reloadTree = false;
            _this.isPanelOpen1 = false;
            _this.ViewType = View;
            _this.currentView = View.TREE;
            _this.selectedIndex = 0;
            _this.defaultParamsConfiguration = new http.HttpParams();
            _this.params = new http.HttpParams();
            _this.orghLevel = orghLevel;
            _this.gridId = '';
            _this.isfromlookup = true;
            _this.searchSpecificBranch = false;
            _this.effdatefilter = false;
            _this.orghLevelSearch = 1005;
            _this.textSearch = '';
            _this.orghCity = '';
            _this.orghZipCode = '';
            _this.allowedlevel = 8;
            _this.registerOnChangeFn = (/**
             * @param {?} value
             * @return {?}
             */
            function (value) { _this.result = value; });
            _this.registerOnTouchFn = (/**
             * @return {?}
             */
            function () { });
            _this.errorText = '';
            _this.reset = (/**
             * @return {?}
             */
            function () {
            });
            _this.lookupEvent = (/**
             * @param {?} value
             * @return {?}
             */
            function (value) {
                switch (value) {
                    case EAction.ADD:
                        if (_this.allowMultipleSelection) {
                            _this.selectednodes = (_this.selectednodes === undefined) ? [] : _this.selectednodes;
                            ((/** @type {?} */ (_this.selectednodes))).push(_this.result);
                        }
                        else {
                            ((/** @type {?} */ (_this.selectednodes))) = _this.result;
                        }
                        _this.registerOnChangeFn(_this.result);
                        break;
                    case EAction.AUTOCOMPLETEINIT:
                        /** @type {?} */
                        var lstParams = new http.HttpParams();
                        lstParams = _this.lisRequest.params;
                        if (lstParams.has('defaultlevel'))
                            lstParams = lstParams.delete('defaultlevel');
                        //this.lisRequest.params = lstParams.append('defaultlevel', 'DT');
                        for (var i = 0; i < _this.orghLevel.length; i++) {
                            if (_this.allowedlevel === _this.orghLevel[i].value) {
                                _this.lisRequest.params = lstParams.append('defaultlevel', _this.orghLevel[i].shortCode);
                            }
                        }
                        break;
                    case EAction.PANELOPEN:
                        if (_this.allowTreeView) {
                            _this.treeView();
                        }
                        else {
                            _this.gridView();
                        }
                        if (_this.level != undefined) {
                            /** @type {?} */
                            var levelParams = new http.HttpParams();
                            levelParams = _this.treeRequest.params;
                            if (levelParams.has('allowedlevel')) {
                                levelParams = levelParams.delete('allowedlevel');
                            }
                            _this.treeRequest.params = levelParams.append('allowedlevel', _this.level);
                        }
                        /** @type {?} */
                        var keys = _this.treeRequest.params.keys();
                        /** @type {?} */
                        var parmasConfig = new http.HttpParams();
                        for (var i = 0; i < keys.length; i++) {
                            _this.defaultParamsConfiguration = _this.defaultParamsConfiguration.set(keys[i], _this.treeRequest.params.get(keys[i]));
                        }
                        _this.resetSearch();
                        _this.helper.multiLingualResource(_this.resourceRequest).subscribe((/**
                         * @param {?} response
                         * @return {?}
                         */
                        function (response) {
                            _this.resource = response._embedded.pageResources;
                        }));
                        _this.isPanelOpen1 = true;
                        break;
                    case EAction.REMOVE:
                        if (_this.lookupType === ELookupType.SINGLE) {
                            _this.result = (/** @type {?} */ ({ shortCode: '', id: 0, desc: '' }));
                            _this.registerOnChangeFn(_this.result);
                        }
                        if (_this.lookupType === ELookupType.MULTI) {
                            //this.result = { shortCode: '', id: 0, desc: '' } as Code;
                            /** @type {?} */
                            var index = _this.result.indexOf(value);
                            if (index >= 0) {
                                _this.result.splice(index, 1);
                            }
                            _this.registerOnChangeFn(_this.result);
                        }
                        break;
                    default:
                        break;
                }
            });
            _this.openedChange = (/**
             * @param {?} event
             * @return {?}
             */
            function (event) {
            });
            _this.displayFn = (/**
             * @param {?} code
             * @return {?}
             */
            function (code) {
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
            _this.resultFormatfn = (/**
             * @param {?} code
             * @return {?}
             */
            function (code) {
                /** @type {?} */
                var result = { id: 0, shortCode: '', desc: '' };
                switch (_this.lookupType) {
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
            _this.search = (/**
             * @return {?}
             */
            function () {
                if (_this.sidenav.opened) {
                    _this.isSearch = true;
                    /** @type {?} */
                    var params = new http.HttpParams();
                    params = params.append('format', _this.currentView === View.TREE ? 'ux' : 'list');
                    //Start Not required while search
                    params = params.append('defaultlevel', 'DT');
                    //End Not required while search
                    params = params.append('searchlevel', getNodeLevelName(_this.orghLevel, _this.orghLevelSearch, 'level').shortCode);
                    params = params.append('cityname', _this.orghCity);
                    params = params.append('zipcode', _this.orghZipCode);
                    params = params.append('lookupstring', _this.textSearch);
                    params = params.append('stateid', (_this.state !== undefined && _this.state.id >= 0) ?
                        _this.state.id.toString() : '0');
                    //Start Not required while search
                    if (_this.currentView === View.TREE) {
                        for (var i = 0; i < _this.orghLevel.length; i++) {
                            if (_this.defaultOrghLevel === _this.orghLevel[i].value) {
                                params = params.set('defaultlevel', _this.orghLevel[i].shortCode);
                                break;
                            }
                        }
                    }
                    else {
                        if (params.has('defaultlevel'))
                            params = params.delete('defaultlevel');
                        params = params.append('defaultlevel', getNodeLevelName(_this.orghLevel, _this.orghLevelSearch, 'level').shortCode);
                    }
                    params = params.append('allowedlevel', 'DT');
                    for (var i = 0; i < _this.orghLevel.length; i++) {
                        if (_this.allowedlevel === _this.orghLevel[i].value) {
                            params = params.set('allowedlevel', _this.orghLevel[i].shortCode);
                        }
                    }
                    //End Not required while search
                    params = params.append('isfromlookup', _this.isfromlookup.toString());
                    params = params.append('effdatefilter', _this.effdatefilter.toString());
                    if (_this.currentSelectedNode && _this.currentSelectedNode.id > 0) {
                        params = params.append('treenode', _this.currentSelectedNode.code);
                        params = params.append('nodeid', _this.currentSelectedNode.id.toString());
                    }
                    _this.treeRequest.params = params;
                    if (_this.currentView === View.TREE) {
                        _this.reloadTree = true;
                        setTimeout((/**
                         * @return {?}
                         */
                        function () {
                            _this.reloadTree = false;
                        }));
                        _this.treeresult = undefined;
                    }
                    else {
                        _this.currentView = undefined;
                        setTimeout((/**
                         * @return {?}
                         */
                        function () {
                            _this.currentView = View.GRID;
                        }));
                    }
                    _this.sidenav.close();
                    _this.isSearch = false;
                }
                else {
                    _this.sidenav.open();
                    _this.isSearch = true;
                }
            });
            _this.actionChange = (/**
             * @param {?} event
             * @return {?}
             */
            function (event) {
                switch (event) {
                    case EAction.SELECT:
                        if (getNodeLevelName(_this.orghLevel, _this.currentSelectedNode.code, 'code').value === _this.allowedlevel) {
                            if (_this.allowMultipleSelection && _this.result.length > 0) {
                                /** @type {?} */
                                var list = [];
                                list = _this.selectednodes;
                                /** @type {?} */
                                var selectedValue_1 = list[list.length - 1];
                                /** @type {?} */
                                var filteredValue = _this.result.filter((/**
                                 * @param {?} x
                                 * @return {?}
                                 */
                                function (x) { return (x.id === selectedValue_1.id); }));
                                if (filteredValue.length === 0) {
                                    _this.result.push(selectedValue_1);
                                }
                            }
                            else {
                                _this.result = _this.selectednodes;
                            }
                            if (_this.isfromlookup) {
                                _this.isPanelOpen1 = false;
                            }
                            if (_this.result && _this.result.id > 0) {
                                _this.registerOnChangeFn(_this.result);
                            }
                            else if (_this.allowMultipleSelection && _this.result.length > 0) {
                                _this.registerOnChangeFn(_this.result);
                            }
                        }
                        break;
                    case EAction.REMOVE:
                        _this.registerOnChangeFn(_this.result);
                        break;
                    case EAction.ONREADY:
                        /** @type {?} */
                        var treeResponse = _this.treeData;
                        /** @type {?} */
                        var defaultlevelCode = treeResponse['selectedlevel'];
                        _this.errorText = treeResponse['errorText'];
                        break;
                    default:
                        break;
                }
                _this.action.emit(event);
            });
            _this.resetSearch = (/**
             * @return {?}
             */
            function () {
                _this.orghCity = '';
                _this.orghZipCode = '';
                _this.textSearch = '';
                // this.orghLevelSearch = 1012;
                // this.defaultOrghLevel = 1012;
                /** @type {?} */
                var defaultlevelCode = _this.defaultParamsConfiguration.get('defaultlevel') !== null ?
                    _this.defaultParamsConfiguration.get('defaultlevel') : '';
                // tslint:disable-next-line: prefer-for-of
                for (var i = 0; i < _this.orghLevel.length; i++) {
                    /** @type {?} */
                    var l = _this.orghLevel[i];
                    if (defaultlevelCode.toLowerCase() === l.shortCode.toLowerCase()) {
                        _this.defaultOrghLevel = l.value;
                        break;
                    }
                }
                /** @type {?} */
                var allowedlevelCode = _this.defaultParamsConfiguration.get('allowedlevel') !== null ?
                    _this.defaultParamsConfiguration.get('allowedlevel') : 'DT';
                // tslint:disable-next-line: prefer-for-of
                for (var i = 0; i < _this.orghLevel.length; i++) {
                    /** @type {?} */
                    var l = _this.orghLevel[i];
                    if (allowedlevelCode.toLowerCase() === l.shortCode.toLowerCase()) {
                        _this.allowedlevel = l.value;
                    }
                }
                _this.state = { id: 0, shortCode: '', desc: '' };
                // this.effdatefilter = false;
                _this.searchSpecificBranch = false;
            });
            _this.searchClickFn = (/**
             * @param {?} event
             * @return {?}
             */
            function (event) {
                switch (event) {
                    case SEARCHEVENT.DEFAULTLEVEl:
                        // tslint:disable-next-line: prefer-for-of
                        for (var i = 0; i < _this.orghLevel.length; i++) {
                            /** @type {?} */
                            var currentLevel = _this.orghLevel[i].value;
                            if (currentLevel === _this.defaultOrghLevel) {
                                /** @type {?} */
                                var allowedLevelValue = _this.treeRequest.params.has('allowedlevel') ? _this.treeRequest.params.get('allowedlevel') : 'DT';
                                _this.treeRequest.params = new http.HttpParams()
                                    .set('defaultlevel', _this.orghLevel[i].shortCode)
                                    .set('format', _this.currentView === View.TREE ? 'ux' : 'list')
                                    .set('allowedlevel', allowedLevelValue)
                                    .set('isfromlookup', 'true')
                                    .set('effdatefilter', 'false');
                                _this.reloadTree = true;
                                _this.orghCity = '';
                                _this.orghZipCode = '';
                                _this.textSearch = '';
                                _this.state = { id: 0, shortCode: '', desc: '' };
                                setTimeout((/**
                                 * @return {?}
                                 */
                                function () {
                                    _this.reloadTree = false;
                                }));
                                _this.sidenav.close();
                                break;
                            }
                        }
                        break;
                    case SEARCHEVENT.SPECIFICBRANCH:
                        if (_this.searchSpecificBranch) {
                            if (_this.currentSelectedNode !== undefined && _this.currentSelectedNode.id > 0) {
                            }
                            else {
                                _this.messageService.Error(_this.resource.branchselection.description);
                                setTimeout((/**
                                 * @return {?}
                                 */
                                function () {
                                    _this.searchSpecificBranch = false;
                                }), 0);
                            }
                        }
                        break;
                    default:
                        break;
                }
                _this.treeresult = undefined;
            });
            _this.treeView = (/**
             * @param {?=} isSwitch
             * @return {?}
             */
            function (isSwitch) {
                if (isSwitch === void 0) { isSwitch = false; }
                _this.currentView = View.TREE;
                _this.defaultOrghLevelDisabled = _this.disableDefaultLevel;
                _this.searchSpecificBranchDisabled = false;
                /** @type {?} */
                var params = new http.HttpParams();
                params = params.append('format', 'ux');
                if (isSwitch) {
                    _this.getViewSwitchSearchParams(params);
                }
                // tslint:disable-next-line: prefer-for-of
                for (var i = 0; i < _this.orghLevel.length; i++) {
                    if (_this.defaultOrghLevel === _this.orghLevel[i].value) {
                        params = params.set('defaultlevel', _this.orghLevel[i].shortCode);
                        break;
                    }
                }
                // tslint:disable-next-line: prefer-for-of
                for (var i = 0; i < _this.orghLevel.length; i++) {
                    if (_this.allowedlevel === _this.orghLevel[i].value) {
                        params = params.set('allowedlevel', _this.orghLevel[i].shortCode);
                        break;
                    }
                }
                params = params.append('isfromlookup', _this.isfromlookup.toString());
                params = params.append('effdatefilter', _this.effdatefilter.toString());
                _this.treeRequest.params = params;
                _this.treeresult = undefined;
            });
            _this.gridView = (/**
             * @param {?=} isSwitch
             * @return {?}
             */
            function (isSwitch) {
                if (isSwitch === void 0) { isSwitch = false; }
                _this.currentView = View.GRID;
                _this.defaultOrghLevelDisabled = true;
                _this.searchSpecificBranchDisabled = true;
                /** @type {?} */
                var params = new http.HttpParams();
                params = params.set('format', 'list');
                if (isSwitch) {
                    _this.getViewSwitchSearchParams(params);
                }
                if (params.has('defaultlevel'))
                    params = params.delete('defaultlevel');
                params = params.append('defaultlevel', getNodeLevelName(_this.orghLevel, _this.orghLevelSearch, 'level').shortCode);
                // tslint:disable-next-line: prefer-for-of
                for (var i = 0; i < _this.orghLevel.length; i++) {
                    if (_this.allowedlevel === _this.orghLevel[i].value) {
                        params = params.set('allowedlevel', _this.orghLevel[i].shortCode);
                        break;
                    }
                }
                params = params.append('isfromlookup', _this.isfromlookup.toString());
                // params = params.append('effdatefilter', this.effdatefilter.toString());
                _this.treeRequest.params = params;
                _this.lisRequest.params = params;
            });
            _this.gridEventResponse = (/**
             * @param {?} ev
             * @return {?}
             */
            function (ev) {
                switch (ev.eventtype) {
                    case EventType.CLICK:
                        if (_this.defaultOrghLevel === _this.allowedlevel && (getNodeLevelName(_this.orghLevel, _this.orghLevelSearch, 'level').value === _this.allowedlevel && _this.currentView === View.GRID)) {
                            switch (_this.lookupType) {
                                case ELookupType.SINGLE:
                                case ELookupType.MULTI:
                                    /** @type {?} */
                                    var targetValue = { shortCode: '', desc: '', id: -1, table: '' };
                                    if (ev.data !== undefined && ev.data.entityid >= 0) {
                                        targetValue.id = (/** @type {?} */ (ev.data.entityid));
                                        targetValue.desc = ev.data.name;
                                        targetValue.shortCode = '';
                                    }
                                    _this.result = targetValue;
                                    _this.currentSelectedNode = null;
                                    _this.showSelected(targetValue, true);
                                    if (_this.result && _this.result.id > 0) {
                                        _this.registerOnChangeFn(_this.result);
                                    }
                                    break;
                                default:
                                    break;
                            }
                            if (_this.isfromlookup) {
                                _this.isPanelOpen1 = false;
                            }
                        } // this.setResult(ev.data);
                        break;
                    default:
                        break;
                }
            });
            _this.showSelected = (/**
             * @param {?} node
             * @param {?} selected
             * @return {?}
             */
            function (node, selected) {
                if ((node.name !== 'Organization Hierarchy') || (node.lastname !== '3102016_PT21')) {
                    if (_this.isfromlookup) {
                        if (_this.allowMultipleSelection) {
                            if (selected) {
                                _this.selectednodes = (_this.selectednodes === undefined) ? [] : _this.selectednodes;
                                ((/** @type {?} */ (_this.selectednodes))).push(node);
                            }
                            else {
                                if (_this.selectednodes !== undefined) {
                                    /** @type {?} */
                                    var index = ((/** @type {?} */ (_this.selectednodes))).indexOf(node);
                                    ((/** @type {?} */ (_this.selectednodes))).splice(index, 1);
                                }
                            }
                        }
                        else {
                            ((/** @type {?} */ (_this.selectednodes))) = node;
                        }
                    }
                }
            });
            _this.getViewSwitchSearchParams = (/**
             * @param {?} params
             * @return {?}
             */
            function (params) {
                params = params.append('searchlevel', getNodeLevelName(_this.orghLevel, _this.orghLevelSearch, 'level').shortCode);
                params = params.append('cityname', _this.orghCity);
                params = params.append('zipcode', _this.orghZipCode);
                params = params.append('lookupstring', _this.textSearch);
                params = params.append('stateid', (_this.state !== undefined && _this.state.id >= 0) ?
                    _this.state.id.toString() : '0');
                if (_this.currentSelectedNode && _this.currentView === View.TREE) {
                    params = params.append('treenode', _this.currentSelectedNode.code);
                    params = params.append('nodeid', _this.currentSelectedNode.id.toString());
                }
            });
            return _this;
        }
        Object.defineProperty(OrghlookupComponent.prototype, "treeresult", {
            get: /**
             * @return {?}
             */
            function () {
                return this.treeResultValue;
            },
            set: /**
             * @param {?} val
             * @return {?}
             */
            function (val) {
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
                            var targetValue = { shortCode: '', desc: '', id: -1, table: '' };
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
                            var filteredValue = this.treeResultValue.filter((/**
                             * @param {?} x
                             * @return {?}
                             */
                            function (x) { return (x.id === val.id); }));
                            if (!filteredValue && val.id > 0) {
                                this.treeResultValue.push(val);
                            }
                            /** @type {?} */
                            var targetValues = { shortCode: '', desc: '', id: -1, table: '' };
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
                            var targetValue = { shortCode: '', desc: '', id: -1, table: '' };
                            this.currentLevel = '';
                            this.treeResultValue = targetValue;
                            this.currentSelectedNode = null;
                            this.searchSpecificBranch = false;
                            this.showSelected(targetValue, true);
                            break;
                    }
                }
            },
            enumerable: true,
            configurable: true
        });
        Object.defineProperty(OrghlookupComponent.prototype, "result", {
            get: /**
             * @return {?}
             */
            function () {
                return this.resultValue;
            },
            set: /**
             * @param {?} val
             * @return {?}
             */
            function (val) {
                this.resultValue = val;
                this.resultChange.emit(this.resultValue);
                // this.registerOnChangeFn(this.resultValue);
            },
            enumerable: true,
            configurable: true
        });
        /**
         * @return {?}
         */
        OrghlookupComponent.prototype.ngOnInit = /**
         * @return {?}
         */
        function () {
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
            var keys = this.treeRequest.params.keys();
            /** @type {?} */
            var parmasConfig = new http.HttpParams();
            for (var i = 0; i < keys.length; i++) {
                this.defaultParamsConfiguration = this.defaultParamsConfiguration.set(keys[i], this.treeRequest.params.get(keys[i]));
            }
            this.initializeParams();
            if (this.lookupType === ELookupType.SINGLE) {
                this.allowMultipleSelection = false;
            }
            else {
                this.allowMultipleSelection = true;
            }
        };
        /**
         * @param {?} changes
         * @return {?}
         */
        OrghlookupComponent.prototype.ngOnChanges = /**
         * @param {?} changes
         * @return {?}
         */
        function (changes) {
        };
        /**
         * @return {?}
         */
        OrghlookupComponent.prototype.closePopup = /**
         * @return {?}
         */
        function () {
            this.isPanelOpen1 = !this.isPanelOpen1;
            this.isSearch = false;
        };
        /**
         * @return {?}
         */
        OrghlookupComponent.prototype.initializeParams = /**
         * @return {?}
         */
        function () {
            if (this.allowTreeView) {
                this.currentView = View.TREE;
            }
            else {
                this.currentView = View.GRID;
            }
            this.defaultOrghLevelDisabled = this.disableDefaultLevel;
            /** @type {?} */
            var defaultlevelCode = this.treeRequest.params.get('defaultlevel') !== null ?
                this.treeRequest.params.get('defaultlevel') : '';
            // tslint:disable-next-line: prefer-for-of
            for (var i = 0; i < this.orghLevel.length; i++) {
                /** @type {?} */
                var l = this.orghLevel[i];
                if (defaultlevelCode.toLowerCase() === l.shortCode.toLowerCase()) {
                    this.defaultOrghLevel = l.value;
                    break;
                }
            }
            /** @type {?} */
            var allowedlevelCode = this.treeRequest.params.get('allowedlevel') !== null ?
                this.treeRequest.params.get('allowedlevel') : 'DT';
            // tslint:disable-next-line: prefer-for-of
            for (var i = 0; i < this.orghLevel.length; i++) {
                /** @type {?} */
                var l = this.orghLevel[i];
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
        };
        /**
         * @param {?} val
         * @return {?}
         */
        OrghlookupComponent.prototype.writeValue = /**
         * @param {?} val
         * @return {?}
         */
        function (val) {
            if (val) {
                this.resultValue = val;
            }
            else {
                this.resultValue = this.lookupType === ELookupType.MULTI ? [] : {};
            }
        };
        /**
         * @param {?} fn
         * @return {?}
         */
        OrghlookupComponent.prototype.registerOnChange = /**
         * @param {?} fn
         * @return {?}
         */
        function (fn) {
            this.registerOnChangeFn = fn;
        };
        /**
         * @param {?} fn
         * @return {?}
         */
        OrghlookupComponent.prototype.registerOnTouched = /**
         * @param {?} fn
         * @return {?}
         */
        function (fn) {
            this.registerOnTouchFn = fn;
        };
        /**
         * @return {?}
         */
        OrghlookupComponent.prototype.escapefromChild = /**
         * @return {?}
         */
        function () {
            this.sidenav.opened = true;
            this.search();
        };
        /**
         * @param {?} boolV
         * @return {?}
         */
        OrghlookupComponent.prototype.setDisabledState = /**
         * @param {?} boolV
         * @return {?}
         */
        function (boolV) {
            this.disabled = boolV;
        };
        OrghlookupComponent.decorators = [
            { type: core.Component, args: [{
                        selector: 'dxc-claims-orghlookup',
                        template: "<dxc-claims-baselookup [id]=\"id\" [lookuptype]=\"lookupType\" (lookupEvent)=\"lookupEvent($event)\"\r\n  [customtoolbar]=\"true\" [defaulttoolbar]=\"false\" [custompanel]=\"true\" [mode]=\"mode\" [label]=\"label\" [key]=\"key\"\r\n  [required]=\"required\" [(result)]=\"result\" [gridmode]=\"gridMode\" [sourcerequest]=\"lisRequest\" [overridemodal]=\"true\"\r\n  [resourcerequest]=\"resourceRequest\" [displayfn]=\"displayFn\" [removeiconarialabel]=\"removeiconarialabel\"\r\n  [resultformatfn]=\"resultFormatfn\" node=\"orgHierarchy\" [disabled]=\"disabled\" #appFoo>\r\n</dxc-claims-baselookup>\r\n<dxc-claims-dialog #activationdialog arialabelledby=\"lblOrgDialogHeader\" *ngIf=\"isPanelOpen1\" isCloseVisible=\"true\"\r\n  (onCloseClick)=\"closePopup()\">\r\n  \r\n   <div>\r\n    <div class=\"modal-header pb-2 pt-2\">\r\n      <h6 class=\"modal-title ml-2\">\r\n       <dxc-claims-label id=\"lblOrgDialogHeader\" [text]=\"label\"></dxc-claims-label>\r\n      </h6>\r\n    </div>\r\n  </div>\r\n  <div class=\"modal-body\">\r\n    <div [ngClass]=\"isSearch === true ? 'mb-2 mt-2 btnhieghthdn float-right mr-1 ml-1':'mb-2 mt-2 btnhieght float-right mr-1 ml-1'\">\r\n      <dxc-claims-button id=\"search\" iconname=\"search\" [title]=\"resource?.ttsearch.description\" (onclick)=\"search()\">\r\n      </dxc-claims-button>\r\n      <div class=\"float-md-right\">\r\n        <span class=\"mr-3 mb-2 d-inline-block float-md-left\">\r\n          <dxc-claims-button id=\"treeview\" *ngIf=\"allowTreeView\" iconname=\"account_tree\" [title]=\"resource?.tttreeview.description\"\r\n            (onclick)=\"treeView(true)\">\r\n          </dxc-claims-button>\r\n          <dxc-claims-button id=\"gridview\" *ngIf=\"allowTreeView\" iconname=\"view_module\" [title]=\"resource?.ttgridview.description\"\r\n            (onclick)=\"gridView(true)\">\r\n          </dxc-claims-button>\r\n        </span>\r\n      </div>\r\n    </div>\r\n    <div>\r\n      <mat-drawer-container class=\"example-container org-search-model clear-both\" [hasBackdrop]=\"true\">\r\n        <mat-drawer #drawer class=\"example-sidenav sidenavwidth\" mode=\"over\" (openedChange)=\"openedChange($event)\">\r\n          <div class=\"container-fluid\">\r\n            <div class=\"row mb-4\">\r\n              <div class=\"col-12 mb-4\">\r\n                <div class=\"card\">\r\n                  <div class=\"card-body\">\r\n                    <dxc-claims-orghlookup-search [orghLevel]=\"orghLevel\" [(defaultOrghLevel)]=\"defaultOrghLevel\"\r\n                      [(searchSpecificBranch)]=\"searchSpecificBranch\" [(sChkFilter)]=\"effdatefilter\"\r\n                      [(orghLevelSearch)]=\"orghLevelSearch\" [(textSearch)]=\"textSearch\" [(orghCity)]=\"orghCity\"\r\n                      [(state)]=\"state\" [resource]=\"resource\" [(orghZipCode)]=\"orghZipCode\"\r\n                      (searchClick)=\"searchClickFn($event)\" (searchMainClick) =\"search()\" (escapeClose) =\"escapefromChild()\"\r\n                      [searchSpecificBranchDisabled]=\"searchSpecificBranchDisabled\"\r\n                      [defaultOrghLevelDisabled]=\"defaultOrghLevelDisabled\" [orghLevelSearchDisabled]=\"orghLevelSearchDisabled\">\r\n                    </dxc-claims-orghlookup-search>\r\n                  </div>\r\n                </div>\r\n              </div>\r\n            </div>\r\n          </div>\r\n        </mat-drawer>\r\n        <div class=\"example-sidenav-content\">\r\n          <!-- <div class=\"togglePnlColps\">\r\n            <div class=\"toggleSliderBtn\"><span (click)=\"drawer.toggle()\" title=\"Collapse\" class=\"toggleBtnBox ng-binding\"\r\n                role=\"button\" tabindex=\"0\">&lt;</span></div>\r\n          </div> -->\r\n          <div *ngIf=\"currentView === ViewType.TREE\">\r\n            <label class=\"spanNode\">{{currentLevel}}</label>\r\n            <label class=\"spanNode\" style=\"color: red; float:right;\">{{errorText}}</label>\r\n          </div>\r\n          <dxc-claims-org-tree *ngIf=\"currentView != null && currentView === ViewType.TREE\" [treerequest]=\"treeRequest\"\r\n            [allowmultipleselection]=\"allowMultipleSelection\" (action)=\"actionChange($event)\" [topnode]=\"topNode\"\r\n            [(result)]=\"treeresult\" [reload]=\"reloadTree\" [(treeData)]=\"treeData\"></dxc-claims-org-tree>\r\n          <dxc-claims-grid *ngIf=\"currentView != null && currentView === ViewType.GRID\" [gridid]=\"id\" [paging]=\"true\"\r\n            [resource]=\"resourceRequest\" (gridEvent)=\"gridEventResponse($event)\" [allowrowselection]=\"false\"\r\n            rowselection=\"0\" node=\"orgHierarchy\" [gridrequest]=\"treeRequest\" [gridstaterequest]=\"gridStateRequest\"\r\n            serversidefilter=\"false\">\r\n          </dxc-claims-grid>\r\n        </div>\r\n      </mat-drawer-container>\r\n    </div>\r\n  </div>\r\n</dxc-claims-dialog>\r\n",
                        providers: [{
                                provide: forms.NG_VALUE_ACCESSOR,
                                useExisting: core.forwardRef((/**
                                 * @return {?}
                                 */
                                function () { return OrghlookupComponent; })),
                                multi: true
                            }],
                        styles: [".toggleSliderBtn{height:75px;width:15px;color:#000;box-shadow:0 1px 1px 1px #bebebe;margin-top:50%;background:#fff;background:-webkit-gradient(linear,left top,right top,from(white),to(#f2f2f2));background:linear-gradient(to right,#fff 0,#f2f2f2 100%);border:1px solid #bebebe;border-left:0;border-top-right-radius:30px;border-bottom-right-radius:30px}.toggleBtnBox{cursor:pointer;display:inline-block;height:100%;padding:22px 0;width:100%;text-align:center;font-weight:bolder;font-family:cursive;font-size:20px}.togglePnlColps{width:1.2%;float:left;padding-top:calc(50vh - 84px)}.sidenavwidth{width:100%!important;height:50vh}::ng-deep.dialogContainer{overflow:unset;max-width:100%;min-width:0!important;width:100%;min-height:72px;box-shadow:rgba(0,0,0,.2) 0 1px 3px;padding:0;display:-webkit-box;display:flex;max-height:calc(100% - 96px);-webkit-box-orient:vertical;-webkit-box-direction:normal;flex-direction:column;position:relative;overflow-y:auto;border-radius:4px;color:rgba(0,0,0,.87);-webkit-transition:box-shadow .3s cubic-bezier(.4,0,.2,1);transition:box-shadow .3s cubic-bezier(.4,0,.2,1);background-color:var(--white)}dxc-select ::ng-deep{width:unset!important}#org-container{font-family:Arial;height:420px;border:2px dashed #aaa;border-radius:5px;overflow:auto;text-align:center}.node1{position:relative;right:10px}.node2{position:relative;right:4px}.orgchart{box-sizing:border-box;display:inline-block;min-height:202px;min-width:202px;-webkit-touch-callout:none;-webkit-user-select:none;-moz-user-select:none;-ms-user-select:none;user-select:none;background:#fff;border:1px dashed transparent;padding:0 6%}.orgchart>table:first-child{margin:20px auto}.orgchart table{border-spacing:0;border-collapse:separate}.orgchart td{text-align:center;vertical-align:top;padding:0}.orgchart .lines .downLine{border:1px dotted #005488;margin:0 auto;height:20px;width:2px;float:none}.orgchart .lines .rightLine{border-right:1px dotted #005488;float:none;border-radius:0}.orgchart .lines:nth-child(3) td{box-sizing:border-box;height:20px}.orgchart .lines .leftLine{border-left:1px dotted #005488;float:none;border-radius:0}.orgchart .lines .topLine{border-top:2px dotted #005488}.bdrRight{border-right:1px solid #005488}.orgchart .node .edge{font-size:15px;position:absolute;color:#776d6d;cursor:default;-webkit-transition:.2s;transition:.2s}.orgchart .node .verticalEdge{width:calc(100% - 10px);width:-moz-calc(100% - 10px);left:5px}.orgchart .node .bottomEdge{bottom:-4px}.search-popup{color:#333;border-radius:0 0 .3rem .3rem;box-shadow:0 .2rem .4rem .2rem rgba(0,0,0,.19);width:100%;position:absolute;left:0;top:50px;background:#fff;z-index:999;display:none;padding-left:50px!important;padding-right:50px!important}.search-popup .search-wrapper{max-width:1100px;margin:auto;position:relative;height:90px}.search-popup .search-heading{font-family:HelveticaNeue,Helvetica Neue,Helvetica,Arial,Lucida Grande,sans-serif;font-weight:700;font-size:20px;color:#333}.search-popup .search-header{display:none;-webkit-box-pack:center;justify-content:center;position:relative}.ek-global-navigation *{margin:0;padding:0}.search-popup .search-container{width:100%;box-sizing:border-box;padding-left:120px;padding-top:15px;display:-webkit-box;display:flex;-webkit-box-orient:horizontal;-webkit-box-direction:normal;flex-direction:row;line-height:normal}.search-popup .search-box{-webkit-box-flex:8.3;flex:8.3;position:relative;margin-right:16px}.search-popup .search-box__input{background:#fff;border:1px solid #666;border-radius:3px;width:100%;box-sizing:border-box;font-size:20px;color:#333;outline:0;box-shadow:inset 4px 4px 0 0 #f2f2f2;padding:25px 30px 10px 20px}.search-popup .search-box__label{font-family:HelveticaNeue,Helvetica Neue,Helvetica,Arial,Lucida Grande,sans-serif;font-weight:200;font-size:16px;color:#333;position:absolute;top:20px;left:20px}.search-popup .search-button{-webkit-box-flex:1.5;flex:1.5}.search-popup .search-button-input{font-family:HelveticaNeue,Helvetica Neue,Helvetica,Arial,Lucida Grande,sans-serif;background:#015488;border-radius:3px;padding:22px;width:100%;box-sizing:border-box;border:0;font-weight:700;font-size:14px;color:#fff}.search-popup .search-close-btn{position:absolute;top:30px;text-align:center;box-sizing:border-box;cursor:pointer;right:10px}@media only screen and (min-width:1023px){.ek-global-navigation__secondarymenu>ul>li a.search-selector-list-item-link{padding-bottom:15px;margin:auto 3px}}.search-popup .search-close-btn a{font-size:10px;text-decoration:none;padding:10px;opacity:1;color:#000;cursor:pointer}.ek-global-navigation__secondarymenu ul li a{font-family:HelveticaNeue,Helvetica Neue,Helvetica,Arial,Lucida Grande,sans-serif;color:#fff;text-decoration:none;padding:20px 10px;font-weight:700;font-size:14px;text-transform:uppercase;text-align:center;display:-webkit-box;display:flex;line-height:normal;height:100%;box-sizing:border-box;-webkit-box-align:center;align-items:center;position:relative}.search-popup .search-close-btn a>span{font-family:HelveticaNeue-Light,Helvetica Neue Light,Helvetica Neue,Helvetica,Arial,Lucida Grande,sans-serif;font-weight:200}.ek-global-navigation .sr-only{position:absolute;width:1px;height:1px;padding:0;margin:-1px;overflow:hidden;clip:rect(0,0,0,0);border:0}.btnhieght{height:38px}.clear-both{clear:both}"]
                    }] }
        ];
        /** @nocollapse */
        OrghlookupComponent.ctorParameters = function () { return [
            { type: OrghlookupService },
            { type: MessageService }
        ]; };
        OrghlookupComponent.propDecorators = {
            treeRequest: [{ type: core.Input, args: ['treerequest',] }],
            topNode: [{ type: core.Input, args: ['topnode',] }],
            label: [{ type: core.Input }],
            sidenav: [{ type: core.ViewChild, args: ['drawer', { static: false },] }],
            id: [{ type: core.Input, args: ['id',] }],
            lookupType: [{ type: core.Input, args: ['lookuptype',] }],
            allowMultipleSelection: [{ type: core.Input, args: ['allowmultipleselection',] }],
            removeiconarialabel: [{ type: core.Input, args: ['removeiconarialabel',] }],
            mode: [{ type: core.Input, args: ['mode',] }],
            gridMode: [{ type: core.Input, args: ['gridmode',] }],
            key: [{ type: core.Input, args: ['key',] }],
            required: [{ type: core.Input, args: ['isrequired',] }],
            disableDefaultLevel: [{ type: core.Input }],
            orghLevelSearchDisabled: [{ type: core.Input }],
            allowTreeView: [{ type: core.Input }],
            gridStateRequest: [{ type: core.Input }],
            resourceRequest: [{ type: core.Input, args: ['resourcerequest',] }],
            level: [{ type: core.Input, args: ['level',] }],
            action: [{ type: core.Output }],
            disabled: [{ type: core.Input, args: ['disabled',] }],
            resultChange: [{ type: core.Output }],
            treeresultChange: [{ type: core.Output }],
            treeresult: [{ type: core.Input }],
            result: [{ type: core.Input }]
        };
        return OrghlookupComponent;
    }(BaseComponent));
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
    function getNodeLevelName(options, value, key) {
        if (key === void 0) { key = 'level'; }
        /** @type {?} */
        var level;
        switch (key) {
            case 'code':
                // tslint:disable-next-line: prefer-for-of
                for (var i = 0; i < options.length; i++) {
                    /** @type {?} */
                    var opt = options[i];
                    if (opt.shortCode === value) {
                        level = opt;
                        break;
                    }
                }
                break;
            case 'level':
                // tslint:disable-next-line: prefer-for-of
                for (var i = 0; i < options.length; i++) {
                    /** @type {?} */
                    var opt = options[i];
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
    var LookupModule = /** @class */ (function () {
        function LookupModule() {
        }
        /**
         * @return {?}
         */
        LookupModule.forRoot = /**
         * @return {?}
         */
        function () {
            return {
                ngModule: LookupModule
            };
        };
        LookupModule.decorators = [
            { type: core.NgModule, args: [{
                        declarations: [CodeLookupComponent, CrudLookupComponent, BaselookupComponent, OrghlookupComponent, OrghlookupSearchComponent,
                            UserLookupComponent],
                        imports: [
                            common.CommonModule,
                            forms.FormsModule,
                            forms.ReactiveFormsModule,
                            material.MatAutocompleteModule,
                            material.MatOptionModule,
                            material.MatChipsModule,
                            material.MatIconModule,
                            material.MatFormFieldModule,
                            GridModule,
                            material.MatTabsModule,
                            dxcNgxCdk.DXCDialogModule,
                            ButtonModule,
                            TreeModule,
                            DialogModule,
                            CheckboxModule,
                            DropdownModule,
                            TextinputModule,
                            LabelModule,
                            material.MatTabsModule,
                            material.MatSidenavModule,
                            material.MatTooltipModule
                        ],
                        exports: [CodeLookupComponent, CrudLookupComponent, UserLookupComponent, OrghlookupComponent],
                        providers: [LookupService],
                        entryComponents: [
                            CellrenderComponent,
                            SimplecellclickComponent
                        ]
                    },] }
        ];
        return LookupModule;
    }());

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/components/timepicker/timepicker.component.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var TimepickerComponent = /** @class */ (function () {
        function TimepickerComponent() {
            var _this = this;
            this.disabled = false;
            this.defaultTimeChange = new core.EventEmitter();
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
            function () { });
            this.onChangeRegister = (/**
             * @param {?} val
             * @return {?}
             */
            function (val) {
            });
            this.timeChanged = (/**
             * @param {?} val
             * @return {?}
             */
            function (val) {
                _this.defaultTime = _this.convertTimeToUserFormat(val);
                _this.onChangeRegister(_this.defaultTime);
                _this.defaultTimeChange.emit(val);
            });
        }
        Object.defineProperty(TimepickerComponent.prototype, "format", {
            get: /**
             * @return {?}
             */
            function () {
                return this._format;
            },
            set: /**
             * @param {?} val
             * @return {?}
             */
            function (val) {
                if (val && parseInt(val.toString()) === parseInt(val.toString())) {
                    this._format = parseInt(val.toString());
                }
                else {
                    this._format = 24;
                }
            },
            enumerable: true,
            configurable: true
        });
        ;
        ;
        Object.defineProperty(TimepickerComponent.prototype, "defaultTime", {
            get: /**
             * @return {?}
             */
            function () {
                return this.userTime;
            },
            set: /**
             * @param {?} val
             * @return {?}
             */
            function (val) {
                this.userTime = (!val ? '' : val);
                this.value = this.convertTimeToControlFormat(val);
                this.defaultTimeChange.emit(this.defaultTime);
            },
            enumerable: true,
            configurable: true
        });
        /**
         * @return {?}
         */
        TimepickerComponent.prototype.ngOnInit = /**
         * @return {?}
         */
        function () {
        };
        /**
         * @param {?} val
         * @return {?}
         */
        TimepickerComponent.prototype.writeValue = /**
         * @param {?} val
         * @return {?}
         */
        function (val) {
            this.defaultTime = val;
        };
        /**
         * @param {?} fn
         * @return {?}
         */
        TimepickerComponent.prototype.registerOnChange = /**
         * @param {?} fn
         * @return {?}
         */
        function (fn) {
            this.onChangeRegister = fn;
        };
        /**
         * @param {?} fn
         * @return {?}
         */
        TimepickerComponent.prototype.registerOnTouched = /**
         * @param {?} fn
         * @return {?}
         */
        function (fn) {
            this.onTouched = fn;
        };
        /**
         * @param {?} value
         * @return {?}
         */
        TimepickerComponent.prototype.setDisabledState = /**
         * @param {?} value
         * @return {?}
         */
        function (value) {
            this.disabled = value;
        };
        /**
         * @private
         * @param {?} time
         * @return {?}
         */
        TimepickerComponent.prototype.convertTimeToControlFormat = /**
         * @private
         * @param {?} time
         * @return {?}
         */
        function (time) {
            /** @type {?} */
            var returnTime = '';
            if (time && time != '') {
                returnTime = (time.substr(0, 2) == '' ? '00:' : time.substr(0, 2).concat(':'));
                returnTime = returnTime.concat(time.substr(2, 2) == '' ? '00' : time.substr(2, 2));
                if (this.format == 12)
                    returnTime = returnTime.concat((time.substr(0, 2) == '' ? 0 : parseInt(time.substr(0, 2))) < 12 ? ' AM' : ' PM');
            }
            return returnTime;
        };
        /**
         * @private
         * @param {?} time
         * @return {?}
         */
        TimepickerComponent.prototype.convertTimeToUserFormat = /**
         * @private
         * @param {?} time
         * @return {?}
         */
        function (time) {
            /** @type {?} */
            var returnTime = '';
            if (time && time != '' && time.split(':').length > 1) {
                /** @type {?} */
                var hours = Number(time.match(/^(\d+)/)[1]);
                /** @type {?} */
                var minutes = Number(time.match(/:(\d+)/)[1]);
                if (this.format == 12) {
                    /** @type {?} */
                    var sufix = time.match(/\s(.*)$/)[1];
                    hours = (sufix == "PM" && hours < 12) ? (hours + 12) : (sufix == "AM" && hours == 12) ? (hours - 12) : hours;
                }
                /** @type {?} */
                var sHours = hours < 10 ? "0".concat(hours.toString()) : hours.toString();
                /** @type {?} */
                var sMinutes = minutes < 10 ? "0".concat(minutes.toString()) : minutes.toString();
                returnTime = (sHours.concat(sMinutes.concat('00')));
            }
            else {
                returnTime = time.concat('');
            }
            return returnTime;
        };
        TimepickerComponent.decorators = [
            { type: core.Component, args: [{
                        selector: 'dxc-claims-timepicker',
                        template: "<div class=\"mat-form-field-infix border-bottom-timepicker\">\r\n<div  tabindex=\"0\" class=\"time-picker-holder\" enableKeyboardInput=\"true\" [attr.aria-label]=\"arialabel + ' ' + value\">\r\n  <ngx-timepicker-field [format]=\"format\" [toggleIcon]=\"icon\"  [defaultTime]=\"value\" [disabled]=\"disabled\"\r\n  (timeChanged)=\"timeChanged($event)\"></ngx-timepicker-field>\r\n  <ng-template #icon>\r\n    <span class=\"material-icons\" [attr.aria-label]=\"iconarialabel\">query_builder</span>\r\n</ng-template>\r\n</div>\r\n</div>\r\n",
                        providers: [{
                                provide: forms.NG_VALUE_ACCESSOR,
                                useExisting: core.forwardRef((/**
                                 * @return {?}
                                 */
                                function () { return TimepickerComponent; })),
                                multi: true
                            }],
                        styles: [".table{width:unset!important;margin-bottom:1rem;color:#212529}.time-picker-holder:focus{outline:0!important}"]
                    }] }
        ];
        /** @nocollapse */
        TimepickerComponent.ctorParameters = function () { return []; };
        TimepickerComponent.propDecorators = {
            disabled: [{ type: core.Input }],
            defaultTimeChange: [{ type: core.Output }],
            arialabel: [{ type: core.Input }],
            iconarialabel: [{ type: core.Input }],
            format: [{ type: core.Input }],
            min: [{ type: core.Input }],
            max: [{ type: core.Input }],
            defaultTime: [{ type: core.Input }]
        };
        return TimepickerComponent;
    }());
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
    var TimepickerModule = /** @class */ (function () {
        function TimepickerModule() {
        }
        /**
         * @return {?}
         */
        TimepickerModule.forRoot = /**
         * @return {?}
         */
        function () {
            return {
                ngModule: TimepickerModule
            };
        };
        TimepickerModule.decorators = [
            { type: core.NgModule, args: [{
                        declarations: [TimepickerComponent],
                        imports: [
                            common.CommonModule,
                            forms.FormsModule,
                            ngxMaterialTimepicker.NgxMaterialTimepickerModule
                        ],
                        exports: [TimepickerComponent, ngxMaterialTimepicker.NgxMaterialTimepickerModule]
                    },] }
        ];
        return TimepickerModule;
    }());

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/components/datepicker/date.validator.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    /** @type {?} */
    var AppDateFormat = {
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
    var moment = moment_;
    var Helper = /** @class */ (function () {
        function Helper(config, messageService, datePipe, _localStorageService) {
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
        Helper.prototype.convertDateToControlFormat = /**
         * @param {?} date
         * @param {?} userFormat
         * @return {?}
         */
        function (date, userFormat) {
            /** @type {?} */
            var returnDate;
            if (date && date != '') {
                /** @type {?} */
                var year = date.substring(0, 4);
                /** @type {?} */
                var month = (parseInt(date.substring(4, 6)) - 1).toString();
                /** @type {?} */
                var day = date.substring(6, 8);
                /** @type {?} */
                var dateDbDate = new Date(parseInt(year), parseInt(month), parseInt(day));
                returnDate = this.datePipe.transform(dateDbDate, userFormat);
            }
            return returnDate;
        };
        /**
         * @param {?} dateValue
         * @return {?}
         */
        Helper.prototype.convertDateToUserFormat = /**
         * @param {?} dateValue
         * @return {?}
         */
        function (dateValue) {
            /** @type {?} */
            var returnDate = '';
            if (dateValue && dateValue != null) {
                /** @type {?} */
                var monthYear = dateValue.getMonth() + 1;
                /** @type {?} */
                var month = monthYear < 10 ? '0' + monthYear : monthYear;
                /** @type {?} */
                var day = dateValue.getDate() < 10 ? '0' + dateValue.getDate() : dateValue.getDate();
                /** @type {?} */
                var year = dateValue.getFullYear();
                returnDate = "" + year + month + day;
            }
            return returnDate;
        };
        /**
         * @param {?} dateValue
         * @return {?}
         */
        Helper.prototype.convertDateToUserFormatString = /**
         * @param {?} dateValue
         * @return {?}
         */
        function (dateValue) {
            /** @type {?} */
            var returnDate = '';
            if (dateValue && dateValue != null) {
                /** @type {?} */
                var year = dateValue.substring(6, 10);
                /** @type {?} */
                var month = dateValue.substring(3, 5);
                /** @type {?} */
                var day = dateValue.substring(0, 2);
                return "" + year + month + day;
            }
            return returnDate;
        };
        /**
         * @param {?} dateValue
         * @param {?} userFormat
         * @return {?}
         */
        Helper.prototype.dateLostFocus = /**
         * @param {?} dateValue
         * @param {?} userFormat
         * @return {?}
         */
        function (dateValue, userFormat) {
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
        };
        /**
         * @private
         * @param {?} sInputYear
         * @return {?}
         */
        Helper.prototype.Get4DigitYear = /**
         * @private
         * @param {?} sInputYear
         * @return {?}
         */
        function (sInputYear) {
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
        };
        /**
         * @return {?}
         */
        Helper.prototype.getSystemOverrideDate = /**
         * @return {?}
         */
        function () {
            /** @type {?} */
            var dCurrentDateTime = new Date();
            /** @type {?} */
            var sSystemDate = this._localStorageService.get('systemOverrideDate');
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
        };
        Helper.decorators = [
            { type: core.Injectable, args: [{
                        providedIn: 'root'
                    },] }
        ];
        /** @nocollapse */
        Helper.ctorParameters = function () { return [
            { type: ConfigurationsetupService },
            { type: MessageService },
            { type: common.DatePipe },
            { type: angular2LocalStorage.LocalStorageService }
        ]; };
        /** @nocollapse */ Helper.ngInjectableDef = core.ɵɵdefineInjectable({ factory: function Helper_Factory() { return new Helper(core.ɵɵinject(ConfigurationsetupService), core.ɵɵinject(MessageService), core.ɵɵinject(common.DatePipe), core.ɵɵinject(angular2LocalStorage.LocalStorageService)); }, token: Helper, providedIn: "root" });
        return Helper;
    }());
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
    var moment$1 = moment_;
    var DatepickerComponent = /** @class */ (function (_super) {
        tslib.__extends(DatepickerComponent, _super);
        function DatepickerComponent(config, messageService, datePipe, _localStorageService, helper) {
            var _this = _super.call(this) || this;
            _this.config = config;
            _this.messageService = messageService;
            _this.datePipe = datePipe;
            _this._localStorageService = _localStorageService;
            _this.helper = helper;
            _this.disabled = false;
            _this.view = 'month';
            _this.seletiondisabled = false;
            _this.startDate = new Date();
            _this.label = '';
            _this.iconSrc = '';
            _this.size = 'fillParent';
            _this.name = '';
            _this.disableRipple = false;
            _this.defaultDateChange = new core.EventEmitter();
            _this.dateOnBlur = new core.EventEmitter();
            _this.userDate = '';
            _this.onTouched = (/**
             * @return {?}
             */
            function () { });
            _this.onChangeRegister = (/**
             * @param {?} val
             * @return {?}
             */
            function (val) {
            });
            _this.formAtDateStrtoObj = (/**
             * @param {?} dateStr
             * @param {?} format
             * @return {?}
             */
            function (dateStr, format) {
                if (dateStr) {
                    if (dateStr.toString().length == 10) {
                        return ((/** @type {?} */ (moment$1(dateStr, format.toUpperCase()))))._d;
                    }
                }
            });
            /** @type {?} */
            var currentYear = new Date().getFullYear();
            _this.min = new Date(1900, 0, 1);
            _this.max = new Date(currentYear + 100, 11, 31);
            return _this;
        }
        Object.defineProperty(DatepickerComponent.prototype, "Date", {
            get: /**
             * @return {?}
             */
            function () {
                return this.userDate;
            },
            set: /**
             * @param {?} val
             * @return {?}
             */
            function (val) {
                if (val && val != '') {
                    this.value = this.helper.dateLostFocus(val, this.userFormat);
                    if (this.value == '') {
                        this.userDate = '';
                        this.value = null;
                    }
                    /** @type {?} */
                    var ustDate = '';
                    if (this.value && this.value != null) {
                        ustDate = this.helper.convertDateToUserFormat(this.formAtDateStrtoObj(this.value, this.userFormat));
                        this.userDate = this.value;
                    }
                }
                else {
                    this.value = null;
                    this.userDate = '';
                }
            },
            enumerable: true,
            configurable: true
        });
        Object.defineProperty(DatepickerComponent.prototype, "format", {
            get: /**
             * @return {?}
             */
            function () {
                return this._format;
            },
            set: /**
             * @param {?} val
             * @return {?}
             */
            function (val) {
                this._format = val;
            },
            enumerable: true,
            configurable: true
        });
        /**
         * @return {?}
         */
        DatepickerComponent.prototype.ngOnInit = /**
         * @return {?}
         */
        function () {
            this.userFormat = (this._format && this._format != '') ? this._format : 'MM/dd/yyyy';
            this._format = this.userFormat;
        };
        /**
         * @param {?} $event
         * @return {?}
         */
        DatepickerComponent.prototype.onKeyPress = /**
         * @param {?} $event
         * @return {?}
         */
        function ($event) {
            /** @type {?} */
            var keyCode = $event.keyCode || $event.charCode;
            /** @type {?} */
            var value = String.fromCharCode(keyCode);
            if (!$event.ctrlKey && !value.match(/^[0-9\/]+$/) && keyCode != 9 && keyCode != 37 &&
                keyCode != 39 && keyCode != 8 && keyCode != 46 && keyCode != 35 && keyCode != 36) {
                $event.preventDefault();
            }
        };
        /**
         * @param {?} event
         * @return {?}
         */
        DatepickerComponent.prototype.onBlurHandler = /**
         * @param {?} event
         * @return {?}
         */
        function (event) {
            if (event != '' && event != null) {
                this.Date = event;
            }
            else {
                this.Date = '';
            }
            this.onChangeRegister(this.Date);
        };
        /**
         * @param {?} event
         * @return {?}
         */
        DatepickerComponent.prototype.onChange = /**
         * @param {?} event
         * @return {?}
         */
        function (event) {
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
        };
        /**
         * @param {?} val
         * @return {?}
         */
        DatepickerComponent.prototype.writeValue = /**
         * @param {?} val
         * @return {?}
         */
        function (val) {
            if (val && val != '') {
                this.Date = val; ///this.helper.convertDateToControlFormat(val, this.userFormat);
            }
            else {
                this.Date = null;
            }
        };
        /**
         * @param {?} fn
         * @return {?}
         */
        DatepickerComponent.prototype.registerOnChange = /**
         * @param {?} fn
         * @return {?}
         */
        function (fn) {
            this.onChangeRegister = fn;
        };
        /**
         * @param {?} fn
         * @return {?}
         */
        DatepickerComponent.prototype.registerOnTouched = /**
         * @param {?} fn
         * @return {?}
         */
        function (fn) {
            this.onTouched = fn;
        };
        /**
         * @param {?} value
         * @return {?}
         */
        DatepickerComponent.prototype.setDisabledState = /**
         * @param {?} value
         * @return {?}
         */
        function (value) {
            this.disabled = value;
        };
        DatepickerComponent.decorators = [
            { type: core.Component, args: [{
                        selector: 'dxc-claims-datepicker',
                        template: "<dxc-date  [format]='_format' [iconSrc]=\"iconSrc\" [name]=\"name\"\r\n[disabled]=\"disabled\" [required]=\"required\" \u00A0[disableRipple]=\"disableRipple\"\r\n(keypress)=\"onKeyPress($event)\" [size]=\"size\" [value]='value'\r\n(onBlur)=\"onBlurHandler($event)\"\r\n(onInputChange)=\"onChange($event)\" [arialabelledby]=\"arialabelledby\">\r\n</dxc-date>\r\n",
                        providers: [{
                                provide: forms.NG_VALUE_ACCESSOR,
                                useExisting: core.forwardRef((/**
                                 * @return {?}
                                 */
                                function () { return DatepickerComponent; })),
                                multi: true
                            }, common.DatePipe, Helper],
                        styles: [""]
                    }] }
        ];
        /** @nocollapse */
        DatepickerComponent.ctorParameters = function () { return [
            { type: ConfigurationsetupService },
            { type: MessageService },
            { type: common.DatePipe },
            { type: angular2LocalStorage.LocalStorageService },
            { type: Helper }
        ]; };
        DatepickerComponent.propDecorators = {
            disabled: [{ type: core.Input }],
            view: [{ type: core.Input }],
            seletiondisabled: [{ type: core.Input }],
            startDate: [{ type: core.Input }],
            min: [{ type: core.Input }],
            max: [{ type: core.Input }],
            label: [{ type: core.Input }],
            iconSrc: [{ type: core.Input }],
            required: [{ type: core.Input }],
            size: [{ type: core.Input }],
            name: [{ type: core.Input }],
            disableRipple: [{ type: core.Input }],
            arialabelledby: [{ type: core.Input }],
            defaultDateChange: [{ type: core.Output }],
            dateOnBlur: [{ type: core.Output }],
            Date: [{ type: core.Input }],
            format: [{ type: core.Input }]
        };
        return DatepickerComponent;
    }(BaseComponent));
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
    var ɵ0 = { appearance: 'fill' }, ɵ1 = AppDateFormat;
    var DatepickerModule = /** @class */ (function () {
        function DatepickerModule() {
        }
        /**
         * @return {?}
         */
        DatepickerModule.forRoot = /**
         * @return {?}
         */
        function () {
            return {
                ngModule: DatepickerModule
            };
        };
        DatepickerModule.decorators = [
            { type: core.NgModule, args: [{
                        declarations: [DatepickerComponent],
                        imports: [
                            common.CommonModule,
                            forms.FormsModule,
                            dxcNgxCdk.DxcDateModule
                        ],
                        exports: [DatepickerComponent],
                        providers: [common.DatePipe,
                            { provide: formField.MAT_FORM_FIELD_DEFAULT_OPTIONS, useValue: ɵ0 },
                            { provide: material.MAT_DATE_LOCALE, useValue: "en-GB" },
                            {
                                provide: material.DateAdapter,
                                useClass: materialMomentAdapter.MomentDateAdapter,
                                deps: [material.MAT_DATE_LOCALE]
                            },
                            { provide: material.MAT_DATE_FORMATS, useValue: ɵ1 }
                        ]
                    },] }
        ];
        return DatepickerModule;
    }());

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/components/textarea/textarea.component.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var TextareaComponent = /** @class */ (function () {
        function TextareaComponent() {
            var _this = this;
            this.autosizeMaxRows = 5;
            this.autosizeMinRows = 2;
            this.textareaAutosize = true;
            this.value = '';
            this.valueChange = new core.EventEmitter();
            this.disabled = false;
            this.onTouched = (/**
             * @return {?}
             */
            function () { });
            this.onChangeRegister = (/**
             * @param {?} val
             * @return {?}
             */
            function (val) { });
            this.onChanges = (/**
             * @param {?} value
             * @return {?}
             */
            function (value) {
                _this.value = value;
                _this.valueChange.emit(value);
                _this.onChangeRegister(value);
            });
        }
        /**
         * @param {?} $event
         * @return {?}
         */
        TextareaComponent.prototype.onChanged = /**
         * @param {?} $event
         * @return {?}
         */
        function ($event) {
            this.value = $event.target.value;
            this.valueChange.emit(this.value);
            this.onChangeRegister(this.value);
        };
        /**
         * @param {?} val
         * @return {?}
         */
        TextareaComponent.prototype.writeValue = /**
         * @param {?} val
         * @return {?}
         */
        function (val) {
            this.value = val;
        };
        /**
         * @param {?} fn
         * @return {?}
         */
        TextareaComponent.prototype.registerOnChange = /**
         * @param {?} fn
         * @return {?}
         */
        function (fn) {
            this.onChangeRegister = fn;
        };
        /**
         * @param {?} fn
         * @return {?}
         */
        TextareaComponent.prototype.registerOnTouched = /**
         * @param {?} fn
         * @return {?}
         */
        function (fn) {
            this.onTouched = fn;
        };
        /**
         * @param {?} boolv
         * @return {?}
         */
        TextareaComponent.prototype.setDisabledState = /**
         * @param {?} boolv
         * @return {?}
         */
        function (boolv) {
            this.disabled = boolv;
        };
        TextareaComponent.decorators = [
            { type: core.Component, args: [{
                        selector: 'dxc-claims-textarea',
                        template: "<mat-form-field class=\"area-description\">\r\n  <textarea type=\"textarea\" class=\"mt-n4 pt-4 cdk-textarea-autosize-measuring\" matInput matTextareaAutosize [value]=\"value\" (input)=\"onChanged($event)\" [attr.id]=\"id\"\r\n    [matAutosizeMaxRows]=\"autosizeMaxRows\" [attr.maxlength]=\"maxLength\" [attr.aria-label]=\"label\" [attr.aria-labelledby]=\"arialabelledby\"\r\n    [disabled]=\"disabled\" [matAutosizeMinRows]=\"autosizeMinRows\" [matTextareaAutosize]=\"textareaAutosize\"></textarea>\r\n</mat-form-field>\r\n",
                        providers: [{
                                provide: forms.NG_VALUE_ACCESSOR,
                                useExisting: core.forwardRef((/**
                                 * @return {?}
                                 */
                                function () { return TextareaComponent; })),
                                multi: true
                            }],
                        styles: ["textarea.cdk-textarea-autosize{resize:auto!important;height:55px;min-height:52px!important}"]
                    }] }
        ];
        /** @nocollapse */
        TextareaComponent.ctorParameters = function () { return []; };
        TextareaComponent.propDecorators = {
            id: [{ type: core.Input }],
            autosizeMaxRows: [{ type: core.Input }],
            autosizeMinRows: [{ type: core.Input }],
            textareaAutosize: [{ type: core.Input }],
            value: [{ type: core.Input }],
            valueChange: [{ type: core.Output }],
            arialabelledby: [{ type: core.Input }],
            label: [{ type: core.Input }],
            disabled: [{ type: core.Input }],
            maxLength: [{ type: core.Input }]
        };
        return TextareaComponent;
    }());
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
    var TextareaModule = /** @class */ (function () {
        function TextareaModule() {
        }
        /**
         * @return {?}
         */
        TextareaModule.forRoot = /**
         * @return {?}
         */
        function () {
            return {
                ngModule: TextareaModule
            };
        };
        TextareaModule.decorators = [
            { type: core.NgModule, args: [{
                        declarations: [TextareaComponent],
                        imports: [
                            common.CommonModule,
                            material.MatInputModule
                        ],
                        exports: [TextareaComponent]
                    },] }
        ];
        return TextareaModule;
    }());

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/components/error-template.component.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var ShowErrorsComponent = /** @class */ (function () {
        function ShowErrorsComponent() {
        }
        /**
         * @return {?}
         */
        ShowErrorsComponent.prototype.shouldShowErrors = /**
         * @return {?}
         */
        function () {
            return this.control &&
                this.control.errors &&
                (this.control.dirty || this.control.touched);
        };
        /**
         * @return {?}
         */
        ShowErrorsComponent.prototype.listOfErrors = /**
         * @return {?}
         */
        function () {
            var _this = this;
            return Object.keys(this.control.errors)
                .map((/**
             * @param {?} field
             * @return {?}
             */
            function (field) { return _this.getMessage(field, _this.control.errors[field]); }));
        };
        /**
         * @private
         * @param {?} type
         * @param {?} params
         * @return {?}
         */
        ShowErrorsComponent.prototype.getMessage = /**
         * @private
         * @param {?} type
         * @param {?} params
         * @return {?}
         */
        function (type, params) {
            return ShowErrorsComponent.errorMessages[type];
        };
        ShowErrorsComponent.errorMessages = {
            required: 'This field is required'
        };
        ShowErrorsComponent.decorators = [
            { type: core.Component, args: [{
                        selector: 'show-errors',
                        template: "\n   <ul *ngIf=\"shouldShowErrors()\">\n     <li style=\"color: red\" *ngFor=\"let error of listOfErrors()\">{{error}}</li>\n   </ul>\n "
                    }] }
        ];
        ShowErrorsComponent.propDecorators = {
            control: [{ type: core.Input }]
        };
        return ShowErrorsComponent;
    }());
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
    var ConfirmationDialogComponent = /** @class */ (function () {
        function ConfirmationDialogComponent(data, mdDialogRef) {
            this.data = data;
            this.mdDialogRef = mdDialogRef;
        }
        /**
         * @return {?}
         */
        ConfirmationDialogComponent.prototype.cancel = /**
         * @return {?}
         */
        function () {
            this.close(false);
        };
        /**
         * @param {?} value
         * @return {?}
         */
        ConfirmationDialogComponent.prototype.close = /**
         * @param {?} value
         * @return {?}
         */
        function (value) {
            this.mdDialogRef.close(value);
        };
        /**
         * @return {?}
         */
        ConfirmationDialogComponent.prototype.confirm = /**
         * @return {?}
         */
        function () {
            this.close(true);
        };
        /**
         * @return {?}
         */
        ConfirmationDialogComponent.prototype.onEsc = /**
         * @return {?}
         */
        function () {
            this.close(false);
        };
        ConfirmationDialogComponent.decorators = [
            { type: core.Component, args: [{
                        selector: 'dxc-claims-confirmation-dialog',
                        template: "<div class=\"header\">\r\n  <h1 id=\"confirm-dialog-header\" class=\"border-bottom\" mat-dialog-title>{{ data.title }}</h1>\r\n</div>\r\n<div mat-dialog-content>\r\n  <p id=\"confirm-dialog-desc\" class=\"dialog-message\">{{ data.message }}</p>\r\n</div>\r\n<div mat-dialog-actions>\r\n  <button class=\"btn btn-cancel\" matTooltip=\"{{data.cancelText}}\" (click)=\"cancel()\">{{data.cancelText}}</button>\r\n  <button class=\"btn btn-confirm\" matTooltip=\"{{data.confirmText}}\" (click)=\"confirm()\">{{data.confirmText}}</button>\r\n</div>\r\n",
                        styles: [".btn-confirm{background-color:#145388;color:#fff}"]
                    }] }
        ];
        /** @nocollapse */
        ConfirmationDialogComponent.ctorParameters = function () { return [
            { type: undefined, decorators: [{ type: core.Inject, args: [material.MAT_DIALOG_DATA,] }] },
            { type: material.MatDialogRef }
        ]; };
        ConfirmationDialogComponent.propDecorators = {
            onEsc: [{ type: core.HostListener, args: ["keydown.esc",] }]
        };
        return ConfirmationDialogComponent;
    }());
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
    var ConfirmationDialogService = /** @class */ (function () {
        function ConfirmationDialogService(dialog) {
            this.dialog = dialog;
        }
        /**
         * @param {?} options
         * @return {?}
         */
        ConfirmationDialogService.prototype.confirm = /**
         * @param {?} options
         * @return {?}
         */
        function (options) {
            /** @type {?} */
            var dialogwidth = '40vw';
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
        };
        /**
         * @return {?}
         */
        ConfirmationDialogService.prototype.confirmed = /**
         * @return {?}
         */
        function () {
            return this.dialogRef.afterClosed().pipe(operators.take(1), operators.map((/**
             * @param {?} res
             * @return {?}
             */
            function (res) {
                return res;
            })));
        };
        ConfirmationDialogService.decorators = [
            { type: core.Injectable, args: [{
                        providedIn: 'root'
                    },] }
        ];
        /** @nocollapse */
        ConfirmationDialogService.ctorParameters = function () { return [
            { type: material.MatDialog }
        ]; };
        /** @nocollapse */ ConfirmationDialogService.ngInjectableDef = core.ɵɵdefineInjectable({ factory: function ConfirmationDialogService_Factory() { return new ConfirmationDialogService(core.ɵɵinject(dialog.MatDialog)); }, token: ConfirmationDialogService, providedIn: "root" });
        return ConfirmationDialogService;
    }());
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
    var CrudTableService = /** @class */ (function () {
        function CrudTableService(callService, configuration) {
            this.callService = callService;
            this.configuration = configuration;
        }
        /**
         * @param {?} request
         * @return {?}
         */
        CrudTableService.prototype.getData = /**
         * @param {?} request
         * @return {?}
         */
        function (request) {
            /** @type {?} */
            var url = request.url;
            switch (request.methodtype) {
                case EMethod.POST:
                    return this.callService.post(url, request.body, request.params);
                    break;
                default:
                    return this.callService.get(url, request.params);
                    break;
            }
        };
        /**
         * @param {?} request
         * @param {?} data
         * @return {?}
         */
        CrudTableService.prototype.saveData = /**
         * @param {?} request
         * @param {?} data
         * @return {?}
         */
        function (request, data) {
            /** @type {?} */
            var url = request.url;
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
        };
        /**
         * @param {?} request
         * @param {?} identifier
         * @param {?} row
         * @return {?}
         */
        CrudTableService.prototype.deleteData = /**
         * @param {?} request
         * @param {?} identifier
         * @param {?} row
         * @return {?}
         */
        function (request, identifier, row) {
            /** @type {?} */
            var url = request.url.replace('{' + identifier + '}', row[identifier]);
            return this.callService.delete(url);
        };
        CrudTableService.decorators = [
            { type: core.Injectable }
        ];
        /** @nocollapse */
        CrudTableService.ctorParameters = function () { return [
            { type: HttpcallService },
            { type: ConfigurationsetupService }
        ]; };
        return CrudTableService;
    }());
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
    var CrudGridHelper = /** @class */ (function () {
        function CrudGridHelper() {
            this.calculateTableHeight = (/**
             * @param {?} dataSource
             * @return {?}
             */
            function (dataSource) {
                /** @type {?} */
                var rowsCount = dataSource.length;
                /** @type {?} */
                var tableHeight = ((rowsCount * 48) + 65) + 'px';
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
            function (isExpand, tableHeight) {
                /** @type {?} */
                var height = parseInt(tableHeight.substring(0, tableHeight.length - 2));
                tableHeight = (isExpand ? (height + 290) : (height - 290)) + 'px';
                return tableHeight;
            });
        }
        CrudGridHelper.decorators = [
            { type: core.Injectable, args: [{
                        providedIn: 'root'
                    },] }
        ];
        /** @nocollapse */ CrudGridHelper.ngInjectableDef = core.ɵɵdefineInjectable({ factory: function CrudGridHelper_Factory() { return new CrudGridHelper(); }, token: CrudGridHelper, providedIn: "root" });
        return CrudGridHelper;
    }());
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
    var ResourceRequest$1 = {
        url: '',
        methodtype: EMethod.GET
    };
    /** @type {?} */
    var GridStateRequest$1 = {
        url: '',
        methodtype: EMethod.GET
    };
    /** @type {?} */
    var UserGridStateRequest = {
        url: '',
        methodtype: EMethod.GET
    };
    /** @type {?} */
    var UserGridRequest = {
        url: '',
        methodtype: EMethod.GET,
    };
    /** @type {?} */
    var OrghResourceRequest = {
        url: '',
        methodtype: EMethod.GET
    };
    /** @type {?} */
    var TreeSourceRequest = {
        url: '',
        methodtype: EMethod.GET,
        params: new http.HttpParams()
    };
    /** @type {?} */
    var OrghGridStateRequest = {
        url: '',
        methodtype: EMethod.GET
    };
    var AssureCrudTableComponent = /** @class */ (function () {
        function AssureCrudTableComponent(fb, dialog, helper, messageService, confirmationDialogService, config, crudHelper, elRef, dateHelper, _localStorageService) {
            var _this = this;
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
            this.action = new core.EventEmitter();
            this.customColumnRenderer = new core.EventEmitter();
            this.formControlUpdater = new core.EventEmitter();
            this.stateChange = new core.EventEmitter();
            this.displayedColumns = null;
            this.dateFields = [];
            this.paginationOptions = [];
            this.selectedRowIndex = -1;
            this.expandedElement = null;
            this.loaded = false;
            this.dataSource = new material.MatTableDataSource(null);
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
            function () {
                _this.bindOptions();
            });
            this.setDataSourceAttributes = (/**
             * @return {?}
             */
            function () {
                _this.dataSource.sort = _this.sort;
            });
            this.onChangeRegister = (/**
             * @param {?} val
             * @return {?}
             */
            function (val) { });
            this.onClosePopup = (/**
             * @return {?}
             */
            function () {
                _this.showPopup = !_this.showPopup;
                _this.expandedElement = null;
                _this.claimsForm = _this.fb.group({});
                _this.isEditForm = false;
                _this.suppgridForm = _this.fb.group({});
                _this.tableHeight = _this.crudHelper.calculateFormHeight(false, _this.tableHeight);
                _this.formControlUpdater.emit({ action: EAction.ONCLOSEPOPUP });
            });
            this.addRow = (/**
             * @return {?}
             */
            function () {
                if (_this.isPopupVisible) {
                    _this.showPopup = true;
                }
                if (_this.isAddRequired) {
                    if (Object.keys(_this.claimsForm.controls).length) {
                        return;
                    }
                    _this.isEditForm = false;
                    _this.selectedRowIndex = -1;
                    /** @type {?} */
                    var crudFormModel_1 = {};
                    crudFormModel_1[_this.uniqueIdentifier] = "";
                    _this.claimsForm = _this.fb.group({});
                    if (_this.editableColumns.viewmode != "TAB") {
                        _this.editableFields.forEach((/**
                         * @param {?} col
                         * @return {?}
                         */
                        function (col) {
                            _this.addRowFields(col, crudFormModel_1);
                        }));
                    }
                    else {
                        _this.editableFields.section.forEach((/**
                         * @param {?} col1
                         * @return {?}
                         */
                        function (col1) {
                            col1.fields.forEach((/**
                             * @param {?} col
                             * @return {?}
                             */
                            function (col) {
                                _this.addRowFields(col, crudFormModel_1);
                            }));
                        }));
                    }
                    _this.registerFormValueChange(_this.claimsForm);
                    /** @type {?} */
                    var data = tslib.__spread(_this.dataSource.data);
                    data.unshift(crudFormModel_1);
                    _this.expandedElement = crudFormModel_1;
                    _this.dataSource.data = tslib.__spread(data);
                    _this.tableHeight = _this.crudHelper.calculateFormHeight(true, _this.tableHeight);
                    /** @type {?} */
                    var dataToEmit = void 0;
                    _this.columnsarray = [];
                    if (_this.editableColumns.viewmode === "TAB") {
                        _this.editableFields.section.forEach((/**
                         * @param {?} col1
                         * @return {?}
                         */
                        function (col1) {
                            col1.fields.forEach((/**
                             * @param {?} col
                             * @return {?}
                             */
                            function (col) {
                                _this.columnsarray.push(col);
                            }));
                        }));
                        dataToEmit = {
                            action: EAction.ONLOAD,
                            columns: _this.columnsarray,
                            data: _this.dataSource.data,
                            error: { isError: false, msg: "" },
                            form: _this.claimsForm,
                            control: _this.columnsarray[0]
                        };
                    }
                    else {
                        dataToEmit = {
                            action: EAction.ONLOAD,
                            columns: _this.editableFields,
                            data: _this.dataSource.data,
                            error: { isError: false, msg: "" },
                            form: _this.claimsForm,
                            control: _this.editableFields.get(0)
                        };
                    }
                    _this.formControlUpdater.emit(dataToEmit);
                }
                _this.suppgridForm = _this.claimsForm;
                _this.setFocus();
            });
            this.onRowSelection = (/**
             * @param {?} row
             * @return {?}
             */
            function (row) {
                _this.action.emit(row);
            });
            this.deleteRow = (/**
             * @param {?} row
             * @return {?}
             */
            function (row) {
                /** @type {?} */
                var options = {
                    title: _this.config.configservice.Resource.confirmation,
                    message: (_this.parentForm.dirty && _this.deleteRequest) ? _this.config.configservice.Resource.crudGridDeleteSaveMsg : _this.config.configservice.Resource.confirmDeleteMsg,
                    cancelText: _this.config.configservice.Resource.cancelButtonText,
                    confirmText: _this.config.configservice.Resource.confirmTitle
                };
                _this.confirmationDialogService.confirm(options);
                _this.confirmationDialogService.confirmed().subscribe((/**
                 * @param {?} confirmed
                 * @return {?}
                 */
                function (confirmed) {
                    if (confirmed) {
                        if (_this.deleteRequest) {
                            _this.helper.deleteData(_this.deleteRequest, _this.uniqueIdentifier, row).subscribe((/**
                             * @param {?} response
                             * @return {?}
                             */
                            function (response) {
                                if (response == true) {
                                    _this.removeRowFromDataSource(row);
                                    _this.data = tslib.__spread(_this.dataSource.data);
                                    _this.tableHeight = _this.crudHelper.calculateTableHeight(_this.dataSource.data);
                                    if (_this.parentForm.dirty) {
                                        // After Delete Event Emitterv
                                        _this.formControlUpdater.emit({ action: EAction.DELETEANDSAVE, columns: _this.editableFields, data: row });
                                    }
                                    else {
                                        _this.messageService.Success(_this.resource.deleteSuccess);
                                        _this.formControlUpdater.emit({ action: EAction.DELETEANDSAVE, columns: _this.editableFields, data: row });
                                    }
                                    _this.setFocus('searchInput');
                                }
                                else {
                                    _this.messageService.Error(response);
                                }
                            }));
                        }
                        else {
                            _this.removeRowFromDataSource(row);
                            _this.tableHeight = _this.crudHelper.calculateTableHeight(_this.dataSource.data);
                            _this.onChangeRegister(_this.dataSource.data);
                            // After Delete Event Emitter
                            _this.formControlUpdater.emit({ action: EAction.DELETE, columns: _this.editableFields, data: row });
                            _this.setFocus('searchInput');
                        }
                    }
                }));
            });
            this.removeRowFromDataSource = (/**
             * @param {?} row
             * @return {?}
             */
            function (row) {
                /** @type {?} */
                var index = _this.dataSource.data.indexOf(row);
                _this.dataSource.data.splice(index, 1);
                /** @type {?} */
                var data = _this.dataSource.data;
                _this.dataSource.data = tslib.__spread(data);
            });
            this.rowsave = (/**
             * @param {?} row
             * @return {?}
             */
            function (row) {
                if (_this.claimsForm.invalid) {
                    Object.values(_this.claimsForm.controls).forEach((/**
                     * @param {?} control
                     * @return {?}
                     */
                    function (control) {
                        if (control.errors && control.errors.required)
                            control.markAsTouched();
                    }));
                    return false;
                }
                // Befor Save Event Emitter
                /** @type {?} */
                var objDataToEmit;
                _this.columnsarray = [];
                if (_this.editableColumns.viewmode === "TAB") {
                    _this.editableFields.section.forEach((/**
                     * @param {?} col1
                     * @return {?}
                     */
                    function (col1) {
                        col1.fields.forEach((/**
                         * @param {?} col
                         * @return {?}
                         */
                        function (col) {
                            _this.columnsarray.push(col);
                        }));
                    }));
                    objDataToEmit = {
                        action: EAction.BEFORESAVE,
                        columns: _this.columnsarray,
                        data: _this.claimsForm.getRawValue(),
                        error: { isError: false, msg: "" },
                        form: _this.claimsForm,
                        control: _this.columnsarray[0]
                    };
                }
                else {
                    objDataToEmit = {
                        action: EAction.BEFORESAVE,
                        columns: _this.editableFields,
                        data: _this.dataSource.data,
                        error: { isError: false, msg: "" },
                        form: _this.claimsForm,
                        control: _this.editableFields.get(0)
                    };
                }
                _this.formControlUpdater.emit(objDataToEmit);
                if (_this.claimsForm.invalid) {
                    return false;
                }
                if (!objDataToEmit.error.isError) {
                    if (!_this.isEditForm) {
                        /** @type {?} */
                        var minUniqueIdentifier = Math.min.apply(null, _this.dataSource.data.map((/**
                         * @param {?} data
                         * @return {?}
                         */
                        function (data) { return data[_this.uniqueIdentifier]; })));
                        if (minUniqueIdentifier < 0) {
                            _this.expandedElement[_this.uniqueIdentifier] = minUniqueIdentifier - 1;
                        }
                        else {
                            _this.expandedElement[_this.uniqueIdentifier] = -1;
                        }
                    }
                    if (_this.editableColumns.viewmode != "TAB") {
                        _this.editableFields.forEach((/**
                         * @param {?} col
                         * @return {?}
                         */
                        function (col) {
                            _this.rowSaveFields(col);
                        }));
                    }
                    else {
                        _this.editableFields.section.forEach((/**
                         * @param {?} col1
                         * @return {?}
                         */
                        function (col1) {
                            col1.fields.forEach((/**
                             * @param {?} col
                             * @return {?}
                             */
                            function (col) {
                                _this.rowSaveFields(col);
                            }));
                        }));
                    }
                    _this.customColumnRenderer.emit(_this.expandedElement);
                    /** @type {?} */
                    var serverRequest = undefined;
                    /** @type {?} */
                    var data_1 = _this.dataSource.data;
                    if (_this.selectedRowIndex > -1) {
                        serverRequest = _this.editRequest;
                        data_1[_this.selectedRowIndex] = _this.expandedElement;
                    }
                    else {
                        serverRequest = _this.createRequest;
                    }
                    if (_this.dataNodeName === 'fieldlist') {
                        _this.expandedElement = serverRequest.body;
                    }
                    if (serverRequest != null && _this.expandedElement) {
                        /** @type {?} */
                        var selectedRowIndex_1 = _this.selectedRowIndex;
                        _this.helper.saveData(serverRequest, _this.expandedElement).subscribe((/**
                         * @param {?} response
                         * @return {?}
                         */
                        function (response) {
                            if (response || response == true || response.msgStatus.msgStatusCd === 'Success') {
                                _this.claimsForm.markAsPristine();
                                _this.claimsForm.markAsUntouched();
                                if (selectedRowIndex_1 > -1)
                                    _this.dataSource.data = data_1;
                                else
                                    _this.getData();
                                selectedRowIndex_1 = -1;
                                // After save Event Emitter
                                _this.formControlUpdater.emit({ action: EAction.ADD, columns: _this.editableFields, data: _this.expandedElement });
                                _this.showPopup = false;
                                _this.setFocus('searchInput');
                            }
                            else {
                                _this.messageService.Error(response);
                            }
                        }), (/**
                         * @param {?} err
                         * @return {?}
                         */
                        function (err) {
                            _this.getData();
                        }));
                    }
                    else {
                        _this.onChangeRegister(data_1);
                        _this.dataSource.data = data_1;
                        // After save Event Emitter
                        _this.formControlUpdater.emit({ action: EAction.ADD, columns: _this.editableFields, data: _this.expandedElement });
                        _this.setFocus('searchInput');
                        // For save and continue future implementation
                        //this.addRow();
                    }
                    // for Save
                    _this.expandedElement = null;
                    _this.claimsForm = _this.fb.group({});
                }
                else {
                    _this.messageService.Error(objDataToEmit.error.msg);
                    return false;
                }
                _this.isEditForm = false;
            });
            this.closeExpandRow = (/**
             * @param {?} row
             * @return {?}
             */
            function (row) {
                _this.expandedElement = null;
                _this.claimsForm = _this.fb.group({});
                if (!_this.isEditForm) {
                    /** @type {?} */
                    var dataDef = tslib.__spread(_this.dataSource.data);
                    /** @type {?} */
                    var rowId = row[_this.uniqueIdentifier];
                    /** @type {?} */
                    var index = -1;
                    for (var i = 0; i < dataDef.length; i++) {
                        if (dataDef[i][_this.uniqueIdentifier] === rowId) {
                            index = i;
                            break;
                        }
                    }
                    dataDef.splice(index, 1);
                    _this.dataSource.data = tslib.__spread(dataDef);
                    _this.onChangeRegister(_this.dataSource.data);
                }
                else {
                    _this.isEditForm = false;
                }
                _this.tableHeight = _this.crudHelper.calculateFormHeight(false, _this.tableHeight);
            });
            this.expandRow = (/**
             * @param {?} index
             * @param {?} row
             * @return {?}
             */
            function (index, row) {
                if (_this.isPopupVisible) {
                    _this.showPopup = true;
                }
                if (Object.keys(_this.claimsForm.controls).length) {
                    /** @type {?} */
                    var dataDef = tslib.__spread(_this.dataSource.data);
                    dataDef.splice(0, 1);
                    _this.dataSource.data = tslib.__spread(dataDef);
                }
                _this.isEditForm = true;
                if (_this.dataNodeName === 'fieldlist') {
                    row.selectedfieldType = row.fieldType.value;
                    row.required = row.required == 'True' ? true : false;
                    row.delete = row.delete == 'True' ? true : false;
                    row.fasReportable = row.fasReportable == 'True' ? true : false;
                }
                _this.selectedRowIndex = _this.dataSource.filteredData.indexOf(row);
                _this.expandedElement = _this.expandedElement === row ? null : row;
                _this.claimsForm = _this.fb.group({});
                if (!(_this.expandedElement === null)) {
                    _this.claimsForm.addControl(_this.uniqueIdentifier, new forms.FormControl(row[_this.uniqueIdentifier]));
                    if (_this.editableColumns.viewmode != "TAB") {
                        _this.editableFields.forEach((/**
                         * @param {?} col
                         * @return {?}
                         */
                        function (col) {
                            _this.expandRowFields(col);
                        }));
                    }
                    else {
                        _this.editableFields.section.forEach((/**
                         * @param {?} col1
                         * @return {?}
                         */
                        function (col1) {
                            col1.fields.forEach((/**
                             * @param {?} col
                             * @return {?}
                             */
                            function (col) {
                                _this.expandRowFields(col);
                            }));
                        }));
                    }
                    _this.tableHeight = _this.crudHelper.calculateFormHeight(true, _this.tableHeight);
                }
                _this.registerFormValueChange(_this.claimsForm);
                // Edit Event dispatcher
                /** @type {?} */
                var objDataToEmit;
                _this.columnsarray = [];
                if (_this.editableColumns.viewmode === "TAB") {
                    _this.editableFields.section.forEach((/**
                     * @param {?} col1
                     * @return {?}
                     */
                    function (col1) {
                        col1.fields.forEach((/**
                         * @param {?} col
                         * @return {?}
                         */
                        function (col) {
                            _this.columnsarray.push(col);
                        }));
                    }));
                    objDataToEmit = {
                        action: EAction.EDIT,
                        columns: _this.columnsarray,
                        data: _this.expandedElement,
                        error: { isError: false, msg: "" },
                        form: _this.claimsForm,
                        control: _this.columnsarray[0]
                    };
                }
                else {
                    objDataToEmit = {
                        action: EAction.EDIT,
                        columns: _this.editableFields,
                        data: _this.expandedElement,
                        error: { isError: false, msg: "" },
                        form: _this.claimsForm,
                        control: _this.editableFields.get(0)
                    };
                }
                _this.formControlUpdater.emit(objDataToEmit);
                _this.suppgridForm = _this.claimsForm;
                _this.setFocus();
            });
            this.bindOptions = (/**
             * @return {?}
             */
            function () {
                _this.displayedColumns = _this.columns;
                if (_this.editableFields.viewmode != _this.viewMode) {
                    _this.editableFields = _this.fieldOptions.map((/**
                     * @param {?} obj
                     * @return {?}
                     */
                    function (obj) { return (tslib.__assign({}, obj)); }));
                    _this.editableColumns = _this.fieldOptions.map((/**
                     * @param {?} obj
                     * @return {?}
                     */
                    function (obj) { return (tslib.__assign({}, obj)); }));
                }
                _this.claimsForm = _this.fb.group({});
                if (_this.sourceRequest) {
                    _this.getData();
                }
                else {
                    _this.dataSource.data = tslib.__spread(_this.data);
                    _this.paginationOptions = _this.pageSizeOptions; // page size options
                    _this.dataSource.paginator = _this.paginator; // pagination
                    _this.loaded = true;
                    _this.tableHeight = _this.crudHelper.calculateTableHeight(_this.dataSource.data);
                    _this.onChangeRegister(_this.dataSource.data);
                }
                if (_this.displayedColumns.length === 0) {
                    //// future Implementation
                }
            });
            this.getData = (/**
             * @return {?}
             */
            function () {
                _this.helper.getData(_this.sourceRequest).subscribe((/**
                 * @param {?} response
                 * @return {?}
                 */
                function (response) {
                    if (_this.dataNodeName === 'fieldlist') {
                        _this.dataSource.data = response.fieldList._embedded.listrow;
                        _this.editablefieldsArray = response.fieldList._embedded.listrow;
                        _this.editablefieldsArray.forEach((/**
                         * @param {?} field
                         * @return {?}
                         */
                        function (field) {
                            field.selectedfieldType = field.fieldType.text;
                            field.SelectedfieldId = field.fieldType.value;
                        }));
                    }
                    else if (_this.dataNodeName === 'indexlist') {
                        _this.dataSource.data = response.indexList._embedded.listrow;
                    }
                    else {
                        _this.dataSource.data = response._embedded[_this.dataNodeName];
                    }
                    _this.tableHeight = _this.crudHelper.calculateTableHeight(_this.dataSource.data);
                    _this.formControlUpdater.emit({ action: EAction.ONRENDER, data: _this.dataSource.data });
                }));
            });
            this.onBlur = (/**
             * @param {?} data
             * @return {?}
             */
            function (data) { });
            this.isToShowRow = (/**
             * @param {?} index
             * @param {?} row
             * @return {?}
             */
            function (index, row) {
                if (!(row[_this.uniqueColumn])) {
                    return false;
                }
                return true;
            });
            this.setFocus = (/**
             * @param {?=} id
             * @return {?}
             */
            function (id) {
                if (id === void 0) { id = "saveBtn"; }
                setTimeout((/**
                 * @return {?}
                 */
                function () {
                    /** @type {?} */
                    var element = _this.elRef.nativeElement.querySelector('#' + id);
                    if (element)
                        _this.elRef.nativeElement.querySelector('#' + id).focus();
                }), 0);
            });
            this.userName = this._localStorageService.get('userName');
            /** @type {?} */
            var url = '';
            /** @type {?} */
            var server = '';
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
            var params = new http.HttpParams();
            params = params.append('format', 'ux');
            params = params.append('defaultlevel', 'DT');
            params = params.append('isfromlookup', 'true');
            this.treeSourceRequest.params = new http.HttpParams();
            this.treeSourceRequest.params = params;
            url = '';
            server = this.config.getServer(ServiceRequest.RESOURCESERVER, this.config.configservice);
            url = server + '/' + baseResourcePath.replace('{pageid}', '559');
            this.lookupResourceRequest.url = url;
            url = '';
            server = this.config.getServer(ServiceRequest.RESOURCESERVER, this.config.configservice);
            url = server + '/' + baseUsersPath;
            this.userGridRequest.url = url;
            this.userGridRequest.params = new http.HttpParams()
                .set('start', '0');
        }
        Object.defineProperty(AssureCrudTableComponent.prototype, "state", {
            get: /**
             * @return {?}
             */
            function () {
                return this.distributionValue;
            },
            set: /**
             * @param {?} value
             * @return {?}
             */
            function (value) {
                this.distributionValue = value;
                this.stateChange.emit(value);
            },
            enumerable: true,
            configurable: true
        });
        /**
         * @return {?}
         */
        AssureCrudTableComponent.prototype.ngOnInit = /**
         * @return {?}
         */
        function () {
            this.isSearchable = this.searchable; // search
            this.maxCharsInColumn = this.maxChar; // maximum charatcters in a column
            this.dataSource.data = [];
            this.globalResource = this.config.configservice.Resource;
            this.saveIconName = this.createRequest ? 'save' : 'done';
            this.uniqueColumn = this.uniqueIdentifier;
        };
        /**
         * @return {?}
         */
        AssureCrudTableComponent.prototype.ngAfterViewInit = /**
         * @return {?}
         */
        function () {
            this.dataSource.paginator = this.paginator;
            this.dataSource.sort = this.sort;
        };
        // Search
        // Search
        /**
         * @param {?} filterValue
         * @return {?}
         */
        AssureCrudTableComponent.prototype.applyFilter = 
        // Search
        /**
         * @param {?} filterValue
         * @return {?}
         */
        function (filterValue) {
            this.filterPredicate();
            this.dataSource.filter = filterValue.trim().toLowerCase();
        };
        /**
         * @param {?} rowData
         * @param {?} i
         * @return {?}
         */
        AssureCrudTableComponent.prototype.openEdit = /**
         * @param {?} rowData
         * @param {?} i
         * @return {?}
         */
        function (rowData, i) {
            this.k = i;
            this.highlight(rowData);
        };
        /**
         * @param {?} rowData
         * @return {?}
         */
        AssureCrudTableComponent.prototype.closeEdit = /**
         * @param {?} rowData
         * @return {?}
         */
        function (rowData) {
            this.k = -1;
            this.selectedRowIndex = -1;
        };
        /**
         * @param {?} date
         * @return {?}
         */
        AssureCrudTableComponent.prototype.formatDate = /**
         * @param {?} date
         * @return {?}
         */
        function (date) {
            /** @type {?} */
            var monthNames = ["January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"];
            /** @type {?} */
            var day = date.getDate();
            /** @type {?} */
            var monthIndex = date.getMonth();
            /** @type {?} */
            var year = date.getFullYear();
            return year + '-' + [monthIndex + 1] + '-' + day;
        };
        /**
         * @param {?} rowData
         * @return {?}
         */
        AssureCrudTableComponent.prototype.doneEdit = /**
         * @param {?} rowData
         * @return {?}
         */
        function (rowData) {
            for (var prop in rowData) {
                if (rowData[prop] instanceof Date) {
                    rowData[prop] = this.formatDate(rowData[prop]);
                }
            }
            rowData["operation"] = 'updated';
            this.action.emit(rowData);
        };
        /**
         * @param {?} rowData
         * @return {?}
         */
        AssureCrudTableComponent.prototype.openDialog = /**
         * @param {?} rowData
         * @return {?}
         */
        function (rowData) {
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
        };
        /**
         * @param {?} elementToBeDeleted
         * @return {?}
         */
        AssureCrudTableComponent.prototype.removeFromArray = /**
         * @param {?} elementToBeDeleted
         * @return {?}
         */
        function (elementToBeDeleted) {
            /** @type {?} */
            var index = this.data.indexOf(elementToBeDeleted);
            if (index !== -1) {
                this.data.splice(index, 1);
                this.dataSource.data = this.data;
            }
        };
        // Highlight row on edit click
        // Highlight row on edit click
        /**
         * @param {?} row
         * @return {?}
         */
        AssureCrudTableComponent.prototype.highlight = 
        // Highlight row on edit click
        /**
         * @param {?} row
         * @return {?}
         */
        function (row) {
            this.selectedRowIndex = row.id;
        };
        /**
         * @param {?} val
         * @return {?}
         */
        AssureCrudTableComponent.prototype.writeValue = /**
         * @param {?} val
         * @return {?}
         */
        function (val) {
            this.displayedColumns = this.columns;
            this.editableFields = this.editableColumns;
            this.claimsForm = this.fb.group({});
            this.suppgridForm = this.fb.group({});
            if (this.sourceRequest) {
                this.getData();
            }
            else {
                this.data = val;
                this.dataSource.data = tslib.__spread(this.data);
                this.paginationOptions = this.pageSizeOptions; // page size options
                this.loaded = true;
                this.tableHeight = this.crudHelper.calculateTableHeight(this.dataSource.data);
            }
            if (this.editableColumns.viewmode != "TAB") {
                this.fieldOptions = this.editableFields.map((/**
                 * @param {?} obj
                 * @return {?}
                 */
                function (obj) { return (tslib.__assign({}, obj)); }));
            }
            else {
                this.fieldOptions = this.editableFields.section.map((/**
                 * @param {?} obj
                 * @return {?}
                 */
                function (obj) { return (tslib.__assign({}, obj)); }));
            }
        };
        /**
         * @return {?}
         */
        AssureCrudTableComponent.prototype.filterPredicate = /**
         * @return {?}
         */
        function () {
            /** @type {?} */
            var columnNames = this.columns;
            this.dataSource.filterPredicate = (/**
             * @param {?} data
             * @param {?} filter
             * @return {?}
             */
            function (data, filter) {
                /** @type {?} */
                var filteredColumns = columnNames.reduce((/**
                 * @param {?} obj
                 * @param {?} key
                 * @return {?}
                 */
                function (obj, key) { obj[key] = data[key]; return obj; }), {});
                /** @type {?} */
                var dataList = (Object.values(filteredColumns)).filter((/**
                 * @param {?} item
                 * @return {?}
                 */
                function (item) { return (item && (item.toString().toLowerCase().indexOf(filter.toLowerCase()) > -1)); }));
                return dataList.length > 0 ? true : false;
            });
        };
        /**
         * @param {?} fn
         * @return {?}
         */
        AssureCrudTableComponent.prototype.registerOnChange = /**
         * @param {?} fn
         * @return {?}
         */
        function (fn) {
            this.onChangeRegister = fn;
        };
        /**
         * @param {?} fn
         * @return {?}
         */
        AssureCrudTableComponent.prototype.registerOnTouched = /**
         * @param {?} fn
         * @return {?}
         */
        function (fn) { };
        /**
         * @param {?} e
         * @param {?} value
         * @return {?}
         */
        AssureCrudTableComponent.prototype.onChange = /**
         * @param {?} e
         * @param {?} value
         * @return {?}
         */
        function (e, value) { };
        // UI toast notifications
        // UI toast notifications
        /**
         * @param {?} status
         * @param {?} message
         * @return {?}
         */
        AssureCrudTableComponent.prototype.UI_notifications = 
        // UI toast notifications
        /**
         * @param {?} status
         * @param {?} message
         * @return {?}
         */
        function (status, message) {
            this.closeEdit('UI_notifications');
        };
        /**
         * @param {?} formGroup
         * @return {?}
         */
        AssureCrudTableComponent.prototype.registerFormValueChange = /**
         * @param {?} formGroup
         * @return {?}
         */
        function (formGroup) {
            var _this = this;
            if (this.isPopupVisible && this.editableColumns.viewmode === "TAB") {
                this.columnsarray = [];
                this.editableFields.section.forEach((/**
                 * @param {?} col1
                 * @return {?}
                 */
                function (col1) {
                    col1.fields.forEach((/**
                     * @param {?} col
                     * @return {?}
                     */
                    function (col) {
                        _this.columnsarray.push(col);
                    }));
                }));
                formGroup.valueChanges.subscribe((/**
                 * @return {?}
                 */
                function () {
                    /** @type {?} */
                    var objDataToEmit = {
                        action: EAction.FORMDIRTY,
                        columns: _this.columnsarray,
                        data: _this.suppgridForm.getRawValue(),
                        error: { isError: false, msg: "" },
                        form: _this.suppgridForm,
                        control: _this.columnsarray[0]
                    };
                    _this.formControlUpdater.emit(objDataToEmit);
                    _this.parentForm.markAsDirty();
                }));
            }
            else {
                formGroup.valueChanges.subscribe((/**
                 * @return {?}
                 */
                function () {
                    /** @type {?} */
                    var objDataToEmit = {
                        action: EAction.FORMDIRTY,
                        columns: _this.editableFields,
                        data: _this.claimsForm.getRawValue(),
                        error: { isError: false, msg: "" },
                        form: _this.claimsForm,
                        control: _this.editableFields.get(0)
                    };
                    _this.formControlUpdater.emit(objDataToEmit);
                    _this.parentForm.markAsDirty();
                }));
            }
        };
        /**
         * @param {?} col
         * @return {?}
         */
        AssureCrudTableComponent.prototype.rowSaveFields = /**
         * @param {?} col
         * @return {?}
         */
        function (col) {
            var _this = this;
            if (col && col.name.toLowerCase() !== 'action' && col.name.toLowerCase() != this.uniqueIdentifier.toLowerCase()) {
                /** @type {?} */
                var row_1 = this.claimsForm.getRawValue();
                if (col.fieldType == EFieldsType.dropdown) {
                    /** @type {?} */
                    var dropdownFieldProp_1 = ((/** @type {?} */ (col)));
                    /** @type {?} */
                    var filteredRecord = ((/** @type {?} */ (dropdownFieldProp_1.options))).filter((/**
                     * @param {?} option
                     * @return {?}
                     */
                    function (option) { return option.value == row_1[dropdownFieldProp_1.name]; }));
                    this.expandedElement[col.name] = row_1[col.name];
                    this.expandedElement[dropdownFieldProp_1.viewValue] = filteredRecord.length > 0 ? filteredRecord[0].label : '';
                    this.expandedElement[dropdownFieldProp_1.valueProperty] = row_1[dropdownFieldProp_1.valueProperty];
                }
                else if (col.fieldType == EFieldsType.codeLookup || col.fieldType == EFieldsType.supplementalGrid) {
                    if (row_1 && Array.isArray(row_1[col.name])) {
                        this.expandedElement[col.name] = row_1[col.name];
                        this.expandedElement[col.label] = row_1[col.name].map((/**
                         * @param {?} a
                         * @return {?}
                         */
                        function (a) { return a.shortCode + " " + a.desc; })).join(',');
                        row_1[col.name].forEach((/**
                         * @param {?} element
                         * @return {?}
                         */
                        function (element) {
                            /** @type {?} */
                            var filteredValue = row_1[col.name].filter((/**
                             * @param {?} x
                             * @return {?}
                             */
                            function (x) { return (x.id === element.id); }));
                            if (!filteredValue || filteredValue.length === 0) {
                                _this.expandedElement[col.valueProperty].push(element);
                            }
                        }));
                    }
                    else {
                        this.expandedElement[col.name] = row_1[col.name];
                        this.expandedElement[col.label] = row_1[col.name].shortCode + " " + row_1[col.name].desc;
                        this.expandedElement[col.valueProperty] = row_1[col.name].id;
                    }
                }
                else if (col.fieldType == EFieldsType.orghLookup) {
                    this.expandedElement[col.name] = row_1[col.name];
                    this.expandedElement[col.label] = row_1[col.name].shortCode + " " + row_1[col.name].desc;
                    this.expandedElement[col.valueProperty] = row_1[col.name].id;
                }
                else if (col.fieldType == EFieldsType.crudLookup) {
                    this.expandedElement[col.name] = row_1[col.name];
                    this.expandedElement[col.label] = row_1[col.name].name;
                }
                else if (col.fieldType == EFieldsType.userLookup) {
                    this.expandedElement[col.name] = row_1[col.name];
                    this.expandedElement[col.label] = row_1[col.name].name;
                    this.expandedElement[col.valueProperty] = row_1[col.name].id;
                }
                else if (col.fieldType == EFieldsType.dxcDate) {
                    this.expandedElement[col.name] = row_1[col.name]; //// this.dateHelper.convertDateToControlFormat(row[col.name], (col as IDateProperties).format);
                }
                else {
                    this.expandedElement[col.name] = row_1[col.name];
                }
            }
        };
        /**
         * @param {?} col
         * @return {?}
         */
        AssureCrudTableComponent.prototype.expandRowFields = /**
         * @param {?} col
         * @return {?}
         */
        function (col) {
            var _this = this;
            if (col && col.name.toLowerCase() !== 'action') {
                if (col && col.name.toLowerCase() === this.uniqueIdentifier.toLowerCase()) {
                    this.expandedElement[col.valueProperty] = 0;
                    this.claimsForm.addControl(col.name, new forms.FormControl(this.expandedElement[col.name], (col.required && col.required == true) ? forms.Validators.required : null));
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
                        this.claimsForm.addControl(col.name, new forms.FormControl(this.expandedElement[col.name], (col.required && col.required == true) ? forms.Validators.required : null));
                        if (((/** @type {?} */ (col))).isApplyChangeEvent) {
                            /** @type {?} */
                            var control_1 = (/** @type {?} */ (col));
                            /** @type {?} */
                            var formControlUpdater_1 = this.formControlUpdater;
                            this.claimsForm.get(col.name).valueChanges.subscribe((/**
                             * @param {?} data
                             * @return {?}
                             */
                            function (data) {
                                _this.parentForm.markAsDirty();
                                formControlUpdater_1.emit({ action: EAction.CHANGE, columns: _this.editableFields, data: data, control: control_1, form: _this.claimsForm });
                            }));
                        }
                    }
                    if (col.fieldType == this.fieldsType.dxcDate) {
                        // // let date = this.dateHelper.convertDateToUserFormat(new Date(this.expandedElement[col.name]));
                        this.claimsForm.addControl(col.name, new forms.FormControl(this.expandedElement[col.name], (col.required && col.required == true) ? forms.Validators.required : null));
                    }
                    else {
                        this.claimsForm.addControl(col.name, new forms.FormControl(this.expandedElement[col.name], (col.required && col.required == true) ? forms.Validators.required : null));
                    }
                }
            }
        };
        /**
         * @param {?} col
         * @param {?} crudFormModel
         * @return {?}
         */
        AssureCrudTableComponent.prototype.addRowFields = /**
         * @param {?} col
         * @param {?} crudFormModel
         * @return {?}
         */
        function (col, crudFormModel) {
            var _this = this;
            if (col && col.name.toLowerCase() !== 'action') {
                if (col && col.name.toLowerCase() === this.uniqueIdentifier.toLowerCase()) {
                    crudFormModel[col.valueProperty] = 0;
                    this.claimsForm.addControl(col.name, new forms.FormControl(0, (col.required && col.required == true) ? forms.Validators.required : null));
                }
                else {
                    crudFormModel[col.name] = '';
                    if (col.fieldType == this.fieldsType.dropdown) {
                        crudFormModel[((/** @type {?} */ (col))).viewValue] = '';
                        this.claimsForm.addControl(col.name, new forms.FormControl(((/** @type {?} */ (col))).options.length < 1 ? '' : ((/** @type {?} */ (col))).options[0].value, (col.required && col.required == true) ? forms.Validators.required : null));
                        if (((/** @type {?} */ (col))).isApplyChangeEvent) {
                            /** @type {?} */
                            var control_2 = (/** @type {?} */ (col));
                            /** @type {?} */
                            var formControlUpdater_2 = this.formControlUpdater;
                            this.claimsForm.get(col.name).valueChanges.subscribe((/**
                             * @param {?} data
                             * @return {?}
                             */
                            function (data) {
                                _this.parentForm.markAsDirty();
                                formControlUpdater_2.emit({ action: EAction.CHANGE, columns: _this.editableFields, data: data, control: control_2, form: _this.claimsForm });
                            }));
                        }
                    }
                    else if (col.fieldType == this.fieldsType.checkbox) {
                        this.claimsForm.addControl(col.name, new forms.FormControl(((/** @type {?} */ (col))).checked, (col.required && col.required == true) ? forms.Validators.required : null));
                    }
                    else if (col.fieldType == this.fieldsType.crudLookup) {
                        crudFormModel[col.name] = {};
                        this.claimsForm.addControl(col.name, new forms.FormControl(crudFormModel[col.name], (col.required && col.required == true) ? forms.Validators.required : null));
                    }
                    else if (col.fieldType == this.fieldsType.codeLookup || col.fieldType == this.fieldsType.supplementalGrid || col.fieldType == this.fieldsType.userLookup) {
                        crudFormModel[col.name] = {};
                        this.claimsForm.addControl(col.name, new forms.FormControl(crudFormModel[col.name], (col.required && col.required == true) ? forms.Validators.required : null));
                        if (((/** @type {?} */ (col))).isApplyChangeEvent) {
                            /** @type {?} */
                            var control_3 = (/** @type {?} */ (col));
                            /** @type {?} */
                            var formControlUpdater_3 = this.formControlUpdater;
                            this.claimsForm.get(col.name).valueChanges.subscribe((/**
                             * @param {?} data
                             * @return {?}
                             */
                            function (data) {
                                _this.parentForm.markAsDirty();
                                formControlUpdater_3.emit({ action: EAction.CHANGE, columns: _this.editableFields, data: data, control: control_3, form: _this.claimsForm });
                            }));
                        }
                    }
                    else if (col.fieldType == this.fieldsType.orghLookup) {
                        crudFormModel[col.name] = {};
                        this.claimsForm.addControl(col.name, new forms.FormControl(crudFormModel[col.name], (col.required && col.required == true) ? forms.Validators.required : null));
                        if (((/** @type {?} */ (col))).isApplyChangeEvent) {
                            /** @type {?} */
                            var control_4 = (/** @type {?} */ (col));
                            /** @type {?} */
                            var formControlUpdater_4 = this.formControlUpdater;
                            this.claimsForm.get(col.name).valueChanges.subscribe((/**
                             * @param {?} data
                             * @return {?}
                             */
                            function (data) {
                                _this.parentForm.markAsDirty();
                                formControlUpdater_4.emit({ action: EAction.CHANGE, columns: _this.editableFields, data: data, control: control_4, form: _this.claimsForm });
                            }));
                        }
                    }
                    else {
                        this.claimsForm.addControl(col.name, new forms.FormControl('', (col.required && col.required == true) ? forms.Validators.required : null));
                    }
                }
            }
        };
        AssureCrudTableComponent.decorators = [
            { type: core.Component, args: [{
                        selector: 'dxc-claims-crud-table',
                        template: "<mat-form-field *ngIf=\"isSearchable\" class=\"col-md-12\">\r\n  <input *ngIf=\"isSearchable\" class=\"col-md-8\" matInput #search id=\"searchInput\" (keyup)=\"applyFilter($event.target.value)\" placeholder=\"Search here....\">\r\n  <div class=\"col-md-1 float-right\"> \r\n    <div id=\"addRowDv\" class=\"example-flex-container display-flex-d float-right\" *ngIf=\"isAddRequired\">\r\n      <div class=\"example-button-container mr-2\">\r\n        <dxc-claims-button iconname=\"add\" [title]=\"globalResource.add\" (onclick)=\"addRow()\">\r\n        </dxc-claims-button>\r\n      </div>\r\n      <div class=\"example-button-container\">\r\n        <dxc-claims-button iconname=\"restore\" [title]=\"globalResource.tltrefresh\" (onclick)=\"reload()\">\r\n        </dxc-claims-button>\r\n      </div>\r\n    </div>\r\n  </div>\r\n</mat-form-field>\r\n\r\n<!--  Add row -->\r\n\r\n<!-- Table -->\r\n<div class=\"crud-scroll\" [style.max-height]=\"tableHeight\">\r\n  <table mat-table [dataSource]=\"dataSource\" class=\"mat-elevation-z8\" multiTemplateDataRows>\r\n    <ng-container matColumnDef=\"{{column}}\" *ngFor=\"let column of columns;  let i = index; let last = last; let first = first;\">\r\n      <th tabindex=\"0\" mat-header-cell *matHeaderCellDef class=\"pr-3 px-2 gridHeaderClr\">\r\n        <p [ngClass]=\"{'cellContentPostion': first}\" *ngIf=\"(column && column.toLowerCase() !=='action')\">{{resource[column]}}</p>      \r\n      </th>\r\n      <td mat-cell *matCellDef=\"let element; let j = index\" class=\"cell-position cell-focus pr-3 px-2\"> \r\n        <button aria-label=\"true\" class=\"cellIcon\"\r\n          *ngIf=\"column && column.toLowerCase() !=='action' && element[column].toLowerCase() == 'true'\">\r\n          <mat-icon class=\"green-icon\">check</mat-icon>\r\n        </button>\r\n        <button tabindex=\"0\" aria-label=\"false\" class=\"cellIcon\"\r\n          *ngIf=\"column && column.toLowerCase() !=='action' && element[column].toLowerCase() == 'false'\">\r\n          <mat-icon class=\"red-icon\">close</mat-icon>\r\n        </button>\r\n        <div class=\"row gridBtnPostion\" *ngIf=\"first\" >\r\n            <span  class=\"iconPostion\">\r\n              <span class=\"material-icons iconProp\" *ngIf=\"isEditRequired && element[uniqueIdentifier] != '' && (!isEditForm || !showPopup)\" (click)=\"expandRow(j, element)\" >mode_edit</span>\r\n              <span class=\"material-icons iconProp\" *ngIf=\"isDeleteRequired && element[uniqueIdentifier] != '' && !isEditForm\"\r\n                 (click)=\"deleteRow(element)\"\r\n                >delete</span>\r\n            </span>\r\n          </div>\r\n          <p tabindex=\"0\" [ngClass]=\"{'cellContentPostion': first}\" *ngIf=\"(column && column.toLowerCase() !=='action' && element[column] && element[column].toLowerCase() != 'false' && element[column].toLowerCase() != 'true')\" (click)=\"onRowSelection(element)\">\r\n          {{element[column]}} {{j}}\r\n        </p>\r\n      </td>\r\n\r\n    </ng-container>\r\n\r\n    <ng-container matColumnDef=\"expandedDetail\">\r\n      <td mat-cell *matCellDef=\"let element\" [attr.colspan]=\"displayedColumns.length\" class=\"pr-3\">\r\n        <div class=\"example-element-detail\" *ngIf=\"element == expandedElement && !isPopupVisible\"\r\n          [@detailExpand]=\"element == expandedElement ? 'expanded' : 'collapsed'\">\r\n          <form [formGroup]=\"claimsForm\" #crudForm (ngSubmit)=\"rowsave(element)\"\r\n            class=\"form-width form-height crud-scroll\">\r\n            <div class=\"example-flex-container display-flex-d float-right mt-2\">\r\n              <div class=\"example-button-container mr-2\">\r\n                <dxc-claims-button name=\"saveBtn\" iconname=\"{{saveIconName}}\"\r\n                  [title]=\"saveIconName == 'save' ? globalResource.save : globalResource.okayButtonText\"\r\n                  (onclick)=\"rowsave(element)\" class=\"save-icon-align\">\r\n                </dxc-claims-button>\r\n              </div>\r\n              <div class=\"example-button-container\">\r\n                <dxc-claims-button iconname=\"cancel\" [title]=\"globalResource.closes\" (click)=\"closeExpandRow(element)\">\r\n                </dxc-claims-button>\r\n              </div>\r\n            </div>\r\n            <div *ngIf=\"this.editableFields.viewmode != viewMode\"  class=\"row col-md-12\">\r\n              <ng-container *ngFor=\"let editField of editableFields\">\r\n                <ng-container [ngSwitch]=\"editField.fieldType\" *ngIf=\"editField.visible == true\">\r\n                  <div class=\"col-md-{{editField.columnSize}} mb-4\" *ngSwitchCase=\"fieldsType.textInput\">\r\n                    <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                      [id]=\"editField.name\"></dxc-claims-label>\r\n                    <div>\r\n                      <dxc-claims-textinput id=\"{{editField.name}}\" arialabelledby=\"cl_{{editField.name}}\"\r\n                        formControlName=\"{{editField.name}}\" [type]=\"editField.type\" [attr.aria-disabled]=\"editField.disabled\"\r\n                        multiline=\"{{editField.multiline}}\" [maxLength]=\"editField.maxLength\" size=\"fillParent\"  [disabled]=\"editField.disabled\"\r\n                        [className]=\"claimsForm.get(editField.name).errors?.required ? 'classinavlid' : 'classvalid'\">\r\n                      </dxc-claims-textinput>\r\n                      <show-errors [control]=\"claimsForm.controls[editField.name]\"></show-errors>\r\n                    </div>\r\n                  </div>\r\n                  <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.dropdown\">\r\n                    <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                      [id]=\"editField.name\"></dxc-claims-label>\r\n                    <div>\r\n                      <dxc-claims-dropdown arialabelledby=\"cl_{{editField.name}}\" sizes=\"fitContent\" margin=\"small\"\r\n                        [attr.aria-disabled]=\"editField.disabled\" [options]=\"editField.options\"  [disabled]=\"editField.disabled\"\r\n                        formControlName=\"{{editField.name}}\" [multiple]=\"editField.multiple\"\r\n                        [className]=\"claimsForm.get(editField.name).errors?.required ? 'classinavlid' : 'classvalid'\">\r\n                      </dxc-claims-dropdown>\r\n                      <show-errors [control]=\"claimsForm.controls[editField.name]\"></show-errors>\r\n                    </div>\r\n                  </div>\r\n                  <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.dxcDate\">\r\n                    <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                      [id]=\"editField.name\"></dxc-claims-label>\r\n                    <div>\r\n                      <dxc-claims-datepicker arialabelledby=\"cl_{{editField.name}}\" [label]=\"resource[editField.label]\"\r\n                        [format]=\"editField.format\" id=\"{{editField.name}}\" [required]=\"editField.required\"\r\n                        disableRipple=\"true\" view=\"multi-year\" [iconSrc]=\"editField.iconSrc\"\r\n                        formControlName=\"{{editField.name}}\"></dxc-claims-datepicker>\r\n                      <show-errors [control]=\"claimsForm.controls[editField.name]\"></show-errors>\r\n                    </div>\r\n                  </div>\r\n                  <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.checkbox\">\r\n                    <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                      [id]=\"editField.name\"></dxc-claims-label>\r\n                    <div>\r\n                      <dxc-claims-checkbox id=\"{{editField.name}}\" arialabelledby=\"cl_{{editField.name}}\"\r\n                        [disabled]=\"editField.disabled\" [checked]=\"editField.checked\" labelPosition=\"after\"\r\n                        formControlName=\"{{editField.name}}\"></dxc-claims-checkbox>\r\n                      <show-errors [control]=\"claimsForm.controls[editField.name]\"></show-errors>\r\n                    </div>\r\n                  </div>\r\n                  <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.codeLookup\">\r\n                    <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                      [id]=\"editField.name\"></dxc-claims-label>\r\n                    <div>\r\n                      <dxc-claims-code-lookup [mode]=\"lookupMode.GRID\" [removeiconarialabel]=\"resource[editField.label]\"\r\n                        [label]=\"resource[editField.label]\" [gridmode]=\"GridModeValues.MODAl\"\r\n                        [lookuptype]=\"editField.lookupType\" [sourcerequest]=\"editField.codeRequest\"\r\n                        [resourcerequest]=\"resourceRequest\" [gridstaterequest]=\"gridStateRequest\"\r\n                        formControlName=\"{{editField.name}}\"></dxc-claims-code-lookup>\r\n                      <show-errors [control]=\"claimsForm.controls[editField.name]\"></show-errors>\r\n                    </div>\r\n                  </div>\r\n                 <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.supplementalGrid\">\r\n                    <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                      [id]=\"editField.name\"></dxc-claims-label>\r\n                    <div>\r\n                      <dxc-claims-code-lookup [mode]=\"lookupMode.GRID\" [removeiconarialabel]=\"resource[editField.label]\"\r\n                        [label]=\"resource[editField.label]\" [gridmode]=\"GridModeValues.MODAl\"\r\n                         [lookuptype]=\"editField.lookupType\" [sourcerequest]=\"editField.codeRequest\"\r\n                        [resourcerequest]=\"resourceRequest\" [gridstaterequest]=\"editField.supplementalgridstateRequest\"\r\n                        formControlName=\"{{editField.name}}\"></dxc-claims-code-lookup>\r\n                      <show-errors [control]=\"claimsForm.controls[editField.name]\"></show-errors>\r\n                    </div>\r\n                  </div>\r\n                  <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.orghLookup\">\r\n                    <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                      [id]=\"editField.name\"></dxc-claims-label>\r\n                    <div>\r\n                      <dxc-claims-orghlookup [removeiconarialabel]=\"resource[editField.label]\"\r\n                        [label]=\"resource[editField.label]\" [lookuptype]=\"editField.lookupType\" [level]=\"editField.level\"\r\n                        [resourcerequest]=\"orghresourceRequest\" [topnode]=\"topNode\" [treerequest]=\"treeSourceRequest\"\r\n                        [gridStateRequest]=\"orghgridStateRequest\" formControlName=\"{{editField.name}}\">\r\n                      </dxc-claims-orghlookup>\r\n                      <show-errors [control]=\"claimsForm.controls[editField.name]\"></show-errors>\r\n                    </div>\r\n                  </div>\r\n                  <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.crudLookup\">\r\n                    <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                      [id]=\"editField.name\"></dxc-claims-label>\r\n                    <div>\r\n                      <dxc-claims-crud-lookup [mode]=\"lookupMode.GRID\" [removeiconarialabel]=\"resource[editField.label]\"\r\n                        [addrequired]=\"editField.addrequired\" [autosearchrequired]=\"editField.autosearchrequired\"\r\n                        [minimumColumns]=\"editField.minimumColumns\" [maximumColumns]=\"editField.maximumColumns\"\r\n                        [label]=\"resource[editField.label]\" [gridmode]=\"GridModeValues.MODAl\"\r\n                        [lookuptype]=\"lookupType.MULTI\" formControlName=\"{{editField.name}}\"></dxc-claims-crud-lookup>\r\n                      <show-errors [control]=\"claimsForm.controls[editField.name]\"></show-errors>\r\n                    </div>\r\n                  </div>\r\n                  <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.userLookup\">\r\n                    <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                      id=\"lbl_{{editField.name}}\"></dxc-claims-label>\r\n                    <div>\r\n                      <dxc-claims-user-lookup [label]=\"resource[editField.label]\"\r\n                        [userlookupoptions]=\"editField.userLookupOptions\" id=\"{{editField.name}}\"\r\n                        [mode]=\"lookupMode.GRID\" [removeiconarialabel]=\"resource[editField.label]\"\r\n                        [gridmode]=\"GridModeValues.MODAl\" [lookuptype]=\"lookupType.SINGLE\"\r\n                        [usergridrequest]=\"userGridRequest\" [lookupresourcerequest]=\"lookupResourceRequest\"\r\n                        [usergridstaterequest]=\"userGridStateRequest\" [resourcerequest]=\"resourceRequest\"\r\n                        formControlName=\"{{editField.name}}\">\r\n                      </dxc-claims-user-lookup>\r\n                      <show-errors [control]=\"claimsForm.controls[editField.name]\"></show-errors>\r\n                    </div>\r\n                  </div>\r\n                  <div class=\"col-md-{{editField.columnSize}} mb-4\" *ngSwitchCase=\"fieldsType.textArea\">\r\n                    <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                      [id]=\"editField.name\"></dxc-claims-label>\r\n                    <div>\r\n                      <dxc-claims-textarea id=\"{{editField.id}}\" formControlName=\"{{editField.name}}\"\r\n                        [attr.aria-disabled]=\"editField.disabled\" autosizeMaxRows=\"{{editField.autosizeMaxRows}}\"\r\n                        maxLength={{editField.maxLength}} autosizeMinRows=\"{{editField.autosizeMinRows}}\"\r\n                        textareaAutosize=\"{{editField.textareaAutosize}}\">\r\n                      </dxc-claims-textarea>\r\n                      <show-errors [control]=\"claimsForm.controls[editField.name]\"></show-errors>\r\n                    </div>\r\n                  </div>\r\n                </ng-container>\r\n                <!-- <div class=\"col-md-4\">\r\n\t\t\t          <span *ngIf=\"this.requiredField.includes(editField)\" class=\"mandatory-Field\">*</span>\r\n                <dxc-claims-label [text]=\"resource[editField]\"></dxc-claims-label>\r\n                <dxc-claims-textinput formControlName=\"{{editField}}\" aria-disabled=\"true\" size=\"fillParent\"\r\n                  [className]=\"claimsForm.get(editField).errors?.required ? 'classinavlid' : 'classvalid'\">\r\n                </dxc-claims-textinput>\r\n                <show-errors [control]=\"claimsForm.controls[editField]\"></show-errors>\r\n              </div> -->\r\n              </ng-container>\r\n            </div>\r\n\t\t\r\n          </form>\r\n        </div>\r\n      </td>\r\n    </ng-container>\r\n\r\n    <!--  Columns -->\r\n    <!-- <ng-container *ngFor=\"let column of columns; let i = index\" matColumnDef=\"{{column}}\">\r\n\r\n    <td mat-cell *matCellDef=\"let data; let j = index\" (click)=\"openEdit(data, j)\">\r\n\r\n      <p *ngIf=\"j!==k\">{{data[column]}}</p>\r\n\r\n      <mat-icon *ngIf=\"(column && column.toLowerCase()==='actions' && j!==k )\" matTooltip=\"Delete row\"\r\n        class=\"material-icons\" color=\"primary\" (click)=\"openDialog(data)\">delete</mat-icon>\r\n      <mat-icon id='edit{{j}}' *ngIf=\"(column && column.toLowerCase()==='actions' && j!==k )\" matTooltip=\"Edit row\"\r\n        class=\"material-icons\" color=\"primary\" (click)=\"openEdit(data, j)\">editors</mat-icon>\r\n\r\n      <mat-icon *ngIf=\"(column && column.toLowerCase()==='actions' && j===k )\" matTooltip=\"Update row\"\r\n        class=\"material-icons\" color=\"primary\" (click)=\"doneEdit(data)\">done</mat-icon>\r\n      <mat-icon *ngIf=\"(column && column.toLowerCase()==='actions' && j===k )\" matTooltip=\"Cancel\"\r\n        class=\"material-icons\" color=\"primary\" (click)=\"closeEdit(data)\">clear</mat-icon>\r\n    </td>\r\n\r\n  </ng-container> -->\r\n\r\n\r\n    <tr mat-header-row *matHeaderRowDef=\"displayedColumns;sticky:true\"></tr>\r\n    <tr mat-row *matRowDef=\"let element; columns: displayedColumns; when:isToShowRow\"\r\n      class=\"container example-element-row\" [class.example-expanded-row]=\"expandedElement === element\">\r\n    </tr>\r\n    <tr mat-row *matRowDef=\"let row; columns: ['expandedDetail']\" class=\"example-detail-row\"></tr>\r\n\r\n    <!-- <tr mat-header-row *matHeaderRowDef=\"displayedColumns\"></tr>\r\n  <tr mat-row *matRowDef=\"let row; columns: displayedColumns;\" [ngClass]=\"{'highlight': selectedRowIndex == row.id}\">\r\n\r\n  </tr> -->\r\n\r\n  </table>\r\n</div>\r\n<mat-paginator [pageSizeOptions]=\"paginationOptions\" showFirstLastButtons *ngIf=\"allowpagination && loaded\">\r\n</mat-paginator>\r\n<dxc-claims-dialog #activationdialog arialabelledby=\"lblActivationCode\" *ngIf=\"showPopup\" isCloseVisible=\"true\"\r\n  (onCloseClick)=\"onClosePopup()\">\r\n  <div>\r\n    <div class=\"modal-header pb-2 pt-2\">\r\n\t<h6 class=\"modal-title ml-2\">\r\n      <dxc-claims-label id=\"lblActivationCode\" [text]=\"label\"></dxc-claims-label>\r\n    </h6>\r\n\t</div>\r\n  </div>\r\n  <form [formGroup]=\"suppgridForm\">\r\n    <div class=\"modal-body supp-grid-scroll\">\r\n      <div>\r\n        <div class=\"row float-right mr-1 mb-2\">\r\n\r\n\t\t   <dxc-claims-button id=\"rowsave\" iconname=\"save\" [title]=\"resource['saveButton']\" (onclick)=\"rowsave(suppgridForm)\">\r\n      </dxc-claims-button>\r\n        </div>\r\n      </div>\r\n      <div class=\"\">\r\n        <div  class=\"row float-left mx-2\">\r\n\t\t \r\n      <div *ngIf=\"this.editableFields.viewmode === viewMode\" class=\"row\">\r\n        <ng-container *ngFor=\"let editField1 of editableFields.section \">\r\n      \r\n\t\t\t\t\t  \r\n                    <dxc-claims-sub-heading class=\"col-md-12 px-0\" [heading]=\"editField1.title\">\r\n                    </dxc-claims-sub-heading>\r\n              <ng-container *ngFor=\"let editField of editField1.fields\">\r\n                <ng-container [ngSwitch]=\"editField.fieldType\" *ngIf=\"editField.visible == true\">\r\n                     <div class=\"col-md-4 mb-4\" *ngSwitchCase=\"fieldsType.textInput\">\r\n                      <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                        [id]=\"editField.name\"></dxc-claims-label>\r\n                      <div>\r\n                        <dxc-claims-textinput id=\"{{editField.name}}\" arialabelledby=\"cl_{{editField.name}}\"\r\n                          formControlName=\"{{editField.name}}\" [attr.aria-disabled]=\"editField.disabled\"\r\n                          multiline=\"{{editField.multiline}}\" size=\"fillParent\"  [disabled]=\"editField.disabled\"\r\n                          [className]=\"suppgridForm.get(editField.name).errors?.required ? 'classinavlid' : 'classvalid'\">\r\n                        </dxc-claims-textinput>\r\n                        <show-errors [control]=\"suppgridForm.controls[editField.name]\"></show-errors>\r\n                      </div>\r\n                    </div>\r\n                    <div class=\"col-md-2 mb-4\" *ngSwitchCase=\"fieldsType.dropdown\">\r\n                      <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                        [id]=\"editField.name\"></dxc-claims-label>\r\n                      <div>\r\n                        <dxc-claims-dropdown arialabelledby=\"cl_{{editField.name}}\" sizes=\"fitContent\" margin=\"small\"\r\n                          [attr.aria-disabled]=\"editField.disabled\" [options]=\"editField.options\"  [disabled]=\"editField.disabled\"\r\n                          formControlName=\"{{editField.name}}\" [multiple]=\"editField.multiple\"\r\n                          [className]=\"suppgridForm.get(editField.name).errors?.required ? 'classinavlid' : 'classvalid'\">\r\n                        </dxc-claims-dropdown>\r\n                        <show-errors [control]=\"suppgridForm.controls[editField.name]\"></show-errors>\r\n                      </div>\r\n                    </div>\r\n                    <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.dxcDate\">\r\n                      <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                        [id]=\"editField.name\"></dxc-claims-label>\r\n                      <div>\r\n                        <dxc-claims-datepicker arialabelledby=\"cl_{{editField.name}}\" [label]=\"resource[editField.label]\"\r\n                          [format]=\"editField.format\" id=\"{{editField.name}}\" [required]=\"editField.required\"\r\n                          disableRipple=\"true\" view=\"multi-year\" [iconSrc]=\"editField.iconSrc\"\r\n                          formControlName=\"{{editField.name}}\"></dxc-claims-datepicker>\r\n                        <show-errors [control]=\"suppgridForm.controls[editField.name]\"></show-errors>\r\n                      </div>\r\n                    </div>\r\n                    <div class=\"col-md-2 mb-4\" *ngSwitchCase=\"fieldsType.checkbox\">\r\n                      <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                        [id]=\"editField.name\"></dxc-claims-label>\r\n                      <div>\r\n                        <dxc-claims-checkbox id=\"{{editField.name}}\" arialabelledby=\"cl_{{editField.name}}\"\r\n                          [disabled]=\"editField.disabled\" [checked]=\"editField.checked\" labelPosition=\"after\"\r\n                          formControlName=\"{{editField.name}}\"></dxc-claims-checkbox>\r\n                        <show-errors [control]=\"suppgridForm.controls[editField.name]\"></show-errors>\r\n                      </div>\r\n                    </div>\r\n                    <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.codeLookup\">\r\n                      <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                        [id]=\"editField.name\"></dxc-claims-label>\r\n                      <div>\r\n                        <dxc-claims-code-lookup [mode]=\"lookupMode.GRID\" [removeiconarialabel]=\"resource[editField.label]\"\r\n                          [label]=\"resource[editField.label]\" [gridmode]=\"GridModeValues.MODAl\" [disabled]=\"editField.disabled\" \r\n                           [lookuptype]=\"editField.lookupType\" [sourcerequest]=\"editField.codeRequest\"\r\n                          [resourcerequest]=\"resourceRequest\" [gridstaterequest]=\"gridStateRequest\"\r\n                          formControlName=\"{{editField.name}}\"></dxc-claims-code-lookup>\r\n                        <show-errors [control]=\"suppgridForm.controls[editField.name]\"></show-errors>\r\n                      </div>\r\n                    </div>\r\n                   <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.supplementalGrid\">\r\n                      <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                        [id]=\"editField.name\"></dxc-claims-label>\r\n                      <div>\r\n                        <dxc-claims-code-lookup [mode]=\"lookupMode.GRID\" [removeiconarialabel]=\"resource[editField.label]\"\r\n                          [label]=\"resource[editField.label]\" [gridmode]=\"GridModeValues.MODAl\"\r\n                           [lookuptype]=\"editField.lookupType\" [sourcerequest]=\"editField.codeRequest\"\r\n\t\t\t\t\t\t    [allowServerFilter]=\"editField.allowServerFilter\"\r\n                          [resourcerequest]=\"resourceRequest\" [gridstaterequest]=\"editField.supplementalgridstateRequest\"\r\n                          formControlName=\"{{editField.name}}\"></dxc-claims-code-lookup>\r\n                        <show-errors [control]=\"suppgridForm.controls[editField.name]\"></show-errors>\r\n                      </div>\r\n                    </div>\r\n                    <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.orghLookup\">\r\n                      <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                        [id]=\"editField.name\"></dxc-claims-label>\r\n                      <div>\r\n                        <dxc-claims-orghlookup [removeiconarialabel]=\"resource[editField.label]\"\r\n                          [label]=\"resource[editField.label]\" [lookuptype]=\"editField.lookupType\" [disabled]=\"editField.disabled\"\r\n                          [resourcerequest]=\"orghresourceRequest\" [topnode]=\"topNode\" [level]=\"editField.level\" [treerequest]=\"treeSourceRequest\"\r\n                          [gridStateRequest]=\"orghgridStateRequest\" formControlName=\"{{editField.name}}\">\r\n                        </dxc-claims-orghlookup>\r\n                        <show-errors [control]=\"suppgridForm.controls[editField.name]\"></show-errors>\r\n                      </div>\r\n                    </div>\r\n                    <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.crudLookup\">\r\n                      <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                        [id]=\"editField.name\"></dxc-claims-label>\r\n                      <div>\r\n                        <dxc-claims-crud-lookup [mode]=\"lookupMode.GRID\" [removeiconarialabel]=\"resource[editField.label]\"\r\n                          [addrequired]=\"editField.addrequired\" [autosearchrequired]=\"editField.autosearchrequired\"\r\n\t                        [minimumColumns]=\"editField.minimumColumns\" [maximumColumns]=\"editField.maximumColumns\"\t\r\n                          [label]=\"resource[editField.label]\" [gridmode]=\"GridModeValues.MODAl\"\r\n                          [lookuptype]=\"lookupType.MULTI\" formControlName=\"{{editField.name}}\"></dxc-claims-crud-lookup>\r\n                        <show-errors [control]=\"suppgridForm.controls[editField.name]\"></show-errors>\r\n                      </div>\r\n                    </div>\r\n                    <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.userLookup\">\r\n                      <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                        id=\"lbl_{{editField.name}}\"></dxc-claims-label>\r\n                      <div>\r\n                        <dxc-claims-user-lookup [label]=\"resource[editField.label]\"\r\n                          [userlookupoptions]=\"editField.userLookupOptions\" id=\"{{editField.name}}\"\r\n                          [mode]=\"lookupMode.GRID\" [removeiconarialabel]=\"resource[editField.label]\"\r\n                          [gridmode]=\"GridModeValues.MODAl\" [lookuptype]=\"lookupType.SINGLE\"\r\n                          [usergridrequest]=\"userGridRequest\" [lookupresourcerequest]=\"lookupResourceRequest\"\r\n                          [usergridstaterequest]=\"userGridStateRequest\" [resourcerequest]=\"resourceRequest\"\r\n                          formControlName=\"{{editField.name}}\">\r\n                        </dxc-claims-user-lookup>\r\n                        <show-errors [control]=\"suppgridForm.controls[editField.name]\"></show-errors>\r\n                      </div>\r\n                    </div>\r\n                    <div class=\"col-md-{{editField.columnSize}} mb-4\" *ngSwitchCase=\"fieldsType.textArea\">\r\n                      <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                        [id]=\"editField.name\"></dxc-claims-label>\r\n                      <div>\r\n                        <dxc-claims-textarea id=\"{{editField.id}}\" formControlName=\"{{editField.name}}\"\r\n                          [attr.aria-disabled]=\"editField.disabled\" autosizeMaxRows=\"{{editField.autosizeMaxRows}}\"\r\n                          maxLength={{editField.maxLength}} autosizeMinRows=\"{{editField.autosizeMinRows}}\"\r\n                          textareaAutosize=\"{{editField.textareaAutosize}}\">\r\n                        </dxc-claims-textarea>\r\n                        <show-errors [control]=\"suppgridForm.controls[editField.name]\"></show-errors>\r\n                      </div>\r\n                    </div>\r\n                </ng-container>\r\n                 \r\n              </ng-container>\r\n        </ng-container>\r\n            </div>\r\n    </div>\r\n      </div>\r\n    </div>\r\n  </form>\r\n</dxc-claims-dialog>\r\n<!-- <mat-paginator [pageSizeOptions]=\"[5, 10, 25, 100]\"></mat-paginator> -->",
                        providers: [CrudTableService, {
                                provide: forms.NG_VALUE_ACCESSOR,
                                useExisting: core.forwardRef((/**
                                 * @return {?}
                                 */
                                function () { return AssureCrudTableComponent; })),
                                multi: true
                            }],
                        animations: [
                            animations.trigger('detailExpand', [
                                animations.state('collapsed', animations.style({ height: '0px', minHeight: '0' })),
                                animations.state('expanded', animations.style({ height: '*' })),
                                animations.transition('expanded <=> collapsed', animations.animate('225ms cubic-bezier(0.4, 0.0, 0.2, 1)')),
                            ]),
                        ],
                        styles: ["table{height:50%;width:100%}.material-icons{cursor:pointer}.highlight{background:#f5f5f5}tr.example-detail-row{height:0}tr.example-element-row:not(.example-expanded-row):hover{background:#f5f5f5}tr.example-element-row:not(.example-expanded-row):active{background:#efefef}.example-element-row td{border-bottom-width:0}.example-element-detail{overflow:hidden;display:-webkit-box;display:flex}.example-element-diagram{min-width:80px;border:2px solid #000;padding:8px;font-weight:lighter;margin:8px 0;height:104px}.example-element-symbol{font-weight:700;font-size:40px;line-height:normal}.example-element-description{padding:16px}.example-element-description-attribution{opacity:.5}button{margin:2px}.container{position:relative;width:300px}td{position:relative!important}.container>img{border:1px solid red}.container>td>div{display:block;visibility:hidden;top:0;position:absolute;text-align:center;background:#ffffff26}.cell-focus:focus>div,.container:focus-within>td>div,.container:hover>td>div{visibility:visible}.table-icons{margin-top:-8%}.row-create{float:right;right:1%;position:absolute}.expand-row-class{display:-webkit-box;display:flex;position:absolute;right:4%;float:right}.display-flex-d{display:-webkit-box;display:flex}.button-margin{margin-right:20%}.cell-position{position:relative!important}.form-width{width:100%}.form-height{max-height:400px}.group-button{display:-webkit-inline-box;display:inline-flex;float:right;width:10%}.close-icon{position:absolute;right:0;top:0}.mandatory-Field{color:red;float:left}.save-icon-align{margin-right:-1px}.crud-scroll{overflow:auto;box-shadow:0 5px 5px -3px rgba(0,0,0,.2),0 8px 10px 1px rgba(0,0,0,.14),0 3px 14px 2px rgba(0,0,0,.12)}::-webkit-scrollbar{width:8px;height:8px}.crud-scroll .mat-cell:focus,.crud-scroll .mat-header-cell:focus,.crud-scroll .mat-row:focus{outline:solid 2px;outline-color:#499fea!important}td.mat-cell:last-of-type,td.mat-footer-cell:last-of-type,th.mat-header-cell:last-of-type{padding-right:2%}.cellIcon{border:none;background:0 0}.green-icon{color:green}.red-icon{color:red}.subsection-heading{background:#d9d9d9;top:7px}.link--btn-next:before{top:3px!important;width:30px!important;height:30px!important;left:14px!important}.link--btn-next:after{margin:-1rem 1.3rem;top:27px!important;left:5px!important}.supp-grid-scroll{height:calc(100vh - 150px)!important;overflow-y:auto}.gridBtnPostion{text-align:center;overflow:hidden;width:80px;position:absolute;height:30px;background-color:#f8f8f8;border-left:0;left:-70px;float:left;margin-top:14px}.iconPostion{position:absolute;left:0;width:100%;white-space:nowrap}.cellContentPostion{padding-left:60px;padding-top:14px;float:left}.iconProp{font-size:20px;margin:0 5px;border:1px solid rgba(34,36,38,.15);border-radius:.2rem;color:#776d6d}.example-element-row:hover>td>div{left:9px}"]
                    }] }
        ];
        /** @nocollapse */
        AssureCrudTableComponent.ctorParameters = function () { return [
            { type: forms.FormBuilder },
            { type: material.MatDialog },
            { type: CrudTableService },
            { type: MessageService },
            { type: ConfirmationDialogService },
            { type: ConfigurationsetupService },
            { type: CrudGridHelper },
            { type: core.ElementRef },
            { type: Helper },
            { type: angular2LocalStorage.LocalStorageService }
        ]; };
        AssureCrudTableComponent.propDecorators = {
            data: [{ type: core.Input }],
            columns: [{ type: core.Input }],
            editableColumns: [{ type: core.Input }],
            dateColumns: [{ type: core.Input }],
            requiredField: [{ type: core.Input }],
            allowpagination: [{ type: core.Input }],
            pageSizeOptions: [{ type: core.Input }],
            notification: [{ type: core.Input }],
            searchable: [{ type: core.Input }],
            multiple: [{ type: core.Input }],
            maxChar: [{ type: core.Input }],
            sourceRequest: [{ type: core.Input }],
            deleteRequest: [{ type: core.Input }],
            editRequest: [{ type: core.Input }],
            createRequest: [{ type: core.Input }],
            allowserverSideRequest: [{ type: core.Input }],
            isAddRequired: [{ type: core.Input }],
            label: [{ type: core.Input }],
            isPopupVisible: [{ type: core.Input }],
            isEditRequired: [{ type: core.Input }],
            isDeleteRequired: [{ type: core.Input }],
            uniqueIdentifier: [{ type: core.Input }],
            resource: [{ type: core.Input }],
            dataNodeName: [{ type: core.Input }],
            parentForm: [{ type: core.Input }],
            action: [{ type: core.Output }],
            customColumnRenderer: [{ type: core.Output }],
            formControlUpdater: [{ type: core.Output }],
            stateChange: [{ type: core.Output }],
            state: [{ type: core.Input }],
            paginator: [{ type: core.ViewChild, args: [material.MatPaginator, { static: false },] }],
            sort: [{ type: core.ViewChild, args: [material.MatSort, { static: false },] }]
        };
        return AssureCrudTableComponent;
    }());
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
    var SubHeadingComponent = /** @class */ (function () {
        function SubHeadingComponent() {
        }
        /**
         * @return {?}
         */
        SubHeadingComponent.prototype.ngOnInit = /**
         * @return {?}
         */
        function () {
        };
        SubHeadingComponent.decorators = [
            { type: core.Component, args: [{
                        selector: 'dxc-claims-sub-heading',
                        template: "<div *ngIf=\"relationicon\" class=\"row ml-0 mr-0  pt-1 pb-1 codrelhdrbg\">\r\n    <mat-icon class=\"mat-icon material-icons mat-icon-no-color notranslate topBarIcons ml-2 mt-0 mb-1 mr-2 purple-text\"\r\n        role=\"img\">play_circle_filled</mat-icon>\r\n    <h6 id=\"lbl_scriptModel\" class=\"mb-0 font-weight-bold mt-2 mr-2 ml-2\" tabindex=\"0\" role=\"heading\">\r\n        {{heading}}\r\n        {{relation}}\r\n    </h6>\r\n    <span class=\"mt-2\">\r\n        <mat-icon class=\"mat-icon material-icons notranslate mat-icon-no-color\" role=\"img\" aria-hidden=\"true\">\r\n            {{relationicon}}</mat-icon>\r\n    </span>\r\n    <h6 class=\"mb-0 font-weight-bold mt-2 mr-2 ml-2\" tabindex=\"0\" role=\"heading\"> {{subheading}}</h6>\r\n</div>\r\n<div *ngIf=\"!relationicon\" class=\"row ml-0 mr-0 pt-1 pb-2 codrelhdrbg\">\r\n    <mat-icon class=\"mat-icon material-icons mat-icon-no-color notranslate topBarIcons ml-2 mt-0 mb-1 mr-2 purple-text\"\r\n        role=\"img\">play_circle_filled</mat-icon>\r\n    <h6 id=\"lbl_scriptModel\" class=\"mb-0 font-weight-bold mt-2 mr-2 ml-2\" tabindex=\"0\" role=\"heading\">\r\n        {{heading}} {{relation}}\r\n    </h6>\r\n</div>",
                        styles: [".purple-text{font-size:2rem;color:#6f2c91}.codrelhdrbg{background:#d9d9d9}.codeRelMaparrow .mat-icon{position:relative;top:.3rem}"]
                    }] }
        ];
        /** @nocollapse */
        SubHeadingComponent.ctorParameters = function () { return []; };
        SubHeadingComponent.propDecorators = {
            heading: [{ type: core.Input }],
            relation: [{ type: core.Input }],
            relationicon: [{ type: core.Input }],
            subheading: [{ type: core.Input }]
        };
        return SubHeadingComponent;
    }());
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
    var SubHeadingModule = /** @class */ (function () {
        function SubHeadingModule() {
        }
        /**
         * @return {?}
         */
        SubHeadingModule.forRoot = /**
         * @return {?}
         */
        function () {
            return {
                ngModule: SubHeadingModule
            };
        };
        SubHeadingModule.decorators = [
            { type: core.NgModule, args: [{
                        declarations: [SubHeadingComponent],
                        imports: [
                            common.CommonModule,
                            material.MatIconModule
                        ],
                        exports: [SubHeadingComponent]
                    },] }
        ];
        return SubHeadingModule;
    }());

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/components/crud-table/crud-table.module.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var CrudTableModule = /** @class */ (function () {
        function CrudTableModule() {
        }
        /**
         * @return {?}
         */
        CrudTableModule.forRoot = /**
         * @return {?}
         */
        function () {
            return {
                ngModule: CrudTableModule,
                providers: [CrudGridHelper]
            };
        };
        CrudTableModule.decorators = [
            { type: core.NgModule, args: [{
                        declarations: [AssureCrudTableComponent, ShowErrorsComponent],
                        imports: [
                            common.CommonModule, material.MatTableModule, material.MatPaginatorModule, material.MatFormFieldModule, material.MatInputModule, material.MatDialogModule,
                            material.MatButtonModule, material.MatIconModule,
                            material.MatGridListModule, material.MatSortModule, material.MatCardModule, material.MatTooltipModule, material.MatDatepickerModule, material.MatNativeDateModule,
                            forms.FormsModule,
                            forms.ReactiveFormsModule,
                            ButtonModule,
                            TextinputModule,
                            DropdownModule,
                            DatepickerModule,
                            TextareaModule,
                            LabelModule,
                            LookupModule,
                            CheckboxModule,
                            dxcNgxCdk.DXCDialogModule,
                            DialogModule,
                            SubHeadingModule
                        ],
                        exports: [AssureCrudTableComponent]
                    },] }
        ];
        return CrudTableModule;
    }());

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
    var AssurespinnerComponent = /** @class */ (function () {
        function AssurespinnerComponent(loaderService) {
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
        AssurespinnerComponent.prototype.ngOnInit = /**
         * @return {?}
         */
        function () {
            var _this = this;
            this.subscription = this.loaderService.loaderState
                .subscribe((/**
             * @param {?} state
             * @return {?}
             */
            function (state) {
                _this.show = state.show;
                //     this.changeDetectionRef.markForCheck();
            }));
        };
        AssurespinnerComponent.decorators = [
            { type: core.Component, args: [{
                        selector: 'dxc-claims-spinner',
                        template: "<div [hidden]=\"!show\" class=\"spinner-wrapper\">\r\n  <dxc-spinner class=\"marginspinner\" [overlay]=\"overlay\" [theme]=\"theme\" [value]=\"value\" [margin]=\"margin\" [label]=\"label\"\r\n    [showValue]=\"showValue\" [mode]=\"mode\"></dxc-spinner>\r\n</div>\r\n",
                        styles: [".spinner-wrapper{text-align:center;-webkit-box-pack:center;justify-content:center;position:absolute;z-index:99999;width:99.9%;height:99.9%;background:rgba(153,153,153,.6)}.spinner-wrapper-preview{position:absolute;z-index:999999;top:3%;left:40%}.spinner>div{width:11px;height:11px;background-color:#2462b9;border-radius:100%;display:inline-block;-webkit-animation:1.4s ease-in-out infinite both sk-bouncedelay;animation:1.4s ease-in-out infinite both sk-bouncedelay}.marginspinner{margin-top:40vh}"]
                    }] }
        ];
        /** @nocollapse */
        AssurespinnerComponent.ctorParameters = function () { return [
            { type: LoaderService }
        ]; };
        AssurespinnerComponent.propDecorators = {
            theme: [{ type: core.Input }],
            value: [{ type: core.Input }],
            label: [{ type: core.Input }],
            showValue: [{ type: core.Input }],
            overlay: [{ type: core.Input }],
            mode: [{ type: core.Input }],
            margin: [{ type: core.Input }]
        };
        return AssurespinnerComponent;
    }());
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
    var AssurespinnerModule = /** @class */ (function () {
        function AssurespinnerModule() {
        }
        /**
         * @return {?}
         */
        AssurespinnerModule.forRoot = /**
         * @return {?}
         */
        function () {
            return {
                ngModule: AssurespinnerModule,
            };
        };
        AssurespinnerModule.decorators = [
            { type: core.NgModule, args: [{
                        declarations: [AssurespinnerComponent],
                        imports: [
                            common.CommonModule,
                            dxcNgxCdk.DxcSpinnerModule
                        ],
                        exports: [AssurespinnerComponent]
                    },] }
        ];
        return AssurespinnerModule;
    }());

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/components/size-detector/size-detector.component.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var SizeDetectorComponent = /** @class */ (function () {
        function SizeDetectorComponent(elementRef, resizeSvc) {
            this.elementRef = elementRef;
            this.resizeSvc = resizeSvc;
            this.prefix = 'is-';
            this.sizes = [
                {
                    id: SCREEN_SIZE.XS, name: 'xs',
                    css: "d-block d-sm-none"
                },
                {
                    id: SCREEN_SIZE.SM, name: 'sm',
                    css: "d-none d-sm-block d-md-none"
                },
                {
                    id: SCREEN_SIZE.MD, name: 'md',
                    css: "d-none d-md-block d-lg-none"
                },
                {
                    id: SCREEN_SIZE.LG, name: 'lg',
                    css: "d-none d-lg-block d-xl-none"
                },
                {
                    id: SCREEN_SIZE.XL, name: 'xl',
                    css: "d-none d-xl-block"
                },
            ];
        }
        /**
         * @return {?}
         */
        SizeDetectorComponent.prototype.onResize = /**
         * @return {?}
         */
        function () {
            this.detectScreenSize();
        };
        /**
         * @return {?}
         */
        SizeDetectorComponent.prototype.ngAfterViewInit = /**
         * @return {?}
         */
        function () {
            this.detectScreenSize();
        };
        /**
         * @private
         * @return {?}
         */
        SizeDetectorComponent.prototype.detectScreenSize = /**
         * @private
         * @return {?}
         */
        function () {
            var _this = this;
            /** @type {?} */
            var currentSize = this.sizes.find((/**
             * @param {?} x
             * @return {?}
             */
            function (x) {
                /** @type {?} */
                var el = _this.elementRef.nativeElement.querySelector("." + _this.prefix + x.id);
                /** @type {?} */
                var isVisible = window.getComputedStyle(el).display != 'none';
                return isVisible;
            }));
            this.resizeSvc.onResize(currentSize.id);
        };
        SizeDetectorComponent.decorators = [
            { type: core.Component, args: [{
                        selector: 'app-size-detector',
                        template: "<div style=\"display: none;\" *ngFor=\"let s of sizes\" class=\"{{s.css + ' ' + (prefix + s.id) }}\">{{s.name}}</div>\r\n",
                        styles: [""]
                    }] }
        ];
        /** @nocollapse */
        SizeDetectorComponent.ctorParameters = function () { return [
            { type: core.ElementRef },
            { type: ResizeService }
        ]; };
        SizeDetectorComponent.propDecorators = {
            onResize: [{ type: core.HostListener, args: ["window:resize", [],] }]
        };
        return SizeDetectorComponent;
    }());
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
    var SizeDetectorModule = /** @class */ (function () {
        function SizeDetectorModule() {
        }
        /**
         * @return {?}
         */
        SizeDetectorModule.forRoot = /**
         * @return {?}
         */
        function () {
            return {
                ngModule: SizeDetectorModule,
                providers: [ResizeService, SCREEN_SIZE]
            };
        };
        SizeDetectorModule.decorators = [
            { type: core.NgModule, args: [{
                        declarations: [SizeDetectorComponent],
                        imports: [
                            common.CommonModule
                        ],
                        exports: [SizeDetectorComponent]
                    },] }
        ];
        return SizeDetectorModule;
    }());

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/components/toolbar/toolbar.component.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var ToolbarComponent = /** @class */ (function () {
        function ToolbarComponent(configService) {
            var _this = this;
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
            function (event) {
                _this.onclick.emit(event);
            });
            this.onclick = new core.EventEmitter();
            this.searchClick = new core.EventEmitter();
        }
        /**
         * @return {?}
         */
        ToolbarComponent.prototype.ngOnInit = /**
         * @return {?}
         */
        function () {
            // this.buttonMapping = this.configService.configservice.ButtonIcon;
            // this.resources = this.configService.configservice.Resource;
        };
        /**
         * @param {?} event
         * @return {?}
         */
        ToolbarComponent.prototype.onInput = /**
         * @param {?} event
         * @return {?}
         */
        function (event) {
            this.searchClick.emit(event.target.value);
        };
        ToolbarComponent.decorators = [
            { type: core.Component, args: [{
                        selector: 'dxc-claims-toolbar',
                        template: "<div class=\"toolbarcontainer\">\r\n  <div id=\"search-1\" matTooltip=\"Search\" class=\"searchcontainer mr-1\" *ngIf=\"allowSearch\">\r\n    <input type=\"search\" autocomplete=\"off\" placeholder=\"Search\" (input)=\"onInput($event)\">\r\n  </div>\r\n  <ng-container *ngFor=\"let btn of toolBarList; index as i; first as isFirst; last as isLast;\">\r\n    <dxc-claims-button\r\n      *ngIf=\"\r\n    configService.configservice.ButtonIcon[btn.rel.toLowerCase()] !== undefined &&\r\n    configService.configservice.ButtonIcon[btn.rel] !=='' && !btn.hidden\"\r\n      [style.border-top-left-radius]=\"isFirst? '.40rem': '0rem'\"\r\n      [style.border-bottom-left-radius]=\"isFirst ? '.40rem': '0rem'\"\r\n      [style.border-top-right-radius]=\"isLast ? '.40rem': '0rem'\"\r\n      [style.border-bottom-right-radius]=\"isLast ? '.40rem': '0rem'\" [name]=\"btn.rel\"\r\n      [title]=\"configService.configservice.Resource[btn.rel.toLowerCase()]\"\r\n      [iconname]=\"configService.configservice.ButtonIcon[btn.rel]\" (onclick)=\"onClick(btn)\">\r\n    </dxc-claims-button>\r\n  </ng-container>\r\n</div>\r\n",
                        styles: [".toolbarcontainer{float:right;display:-webkit-box;display:flex;padding:.2em}.searchcontainer{border:1px solid rgba(34,36,38,.15);border-radius:.4rem;background:#fff;line-height:30px;min-width:0;min-width:17px;height:37px;flex-shrink:0}@media only screen and (max-width:600px){#search-1 input[type=search]:focus{width:200px}}"]
                    }] }
        ];
        /** @nocollapse */
        ToolbarComponent.ctorParameters = function () { return [
            { type: ConfigurationsetupService }
        ]; };
        ToolbarComponent.propDecorators = {
            toolBarList: [{ type: core.Input }],
            allowSearch: [{ type: core.Input }],
            onclick: [{ type: core.Output }],
            searchClick: [{ type: core.Output }]
        };
        return ToolbarComponent;
    }());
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
    var ToolbarModule = /** @class */ (function () {
        function ToolbarModule() {
        }
        /**
         * @return {?}
         */
        ToolbarModule.forRoot = /**
         * @return {?}
         */
        function () {
            return {
                ngModule: ToolbarModule
            };
        };
        ToolbarModule.decorators = [
            { type: core.NgModule, args: [{
                        declarations: [ToolbarComponent],
                        imports: [
                            common.CommonModule,
                            ButtonModule,
                            material.MatTooltipModule
                        ],
                        exports: [ToolbarComponent]
                    },] }
        ];
        return ToolbarModule;
    }());

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/directives/pipes/search/search.pipe.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var SearchPipe = /** @class */ (function () {
        function SearchPipe() {
        }
        /**
         * @param {?} items
         * @param {?} searchelement
         * @param {?} term
         * @param {?=} searchelementstring
         * @return {?}
         */
        SearchPipe.prototype.transform = /**
         * @param {?} items
         * @param {?} searchelement
         * @param {?} term
         * @param {?=} searchelementstring
         * @return {?}
         */
        function (items, searchelement, term, searchelementstring) {
            /** @type {?} */
            var valueArray;
            if (immutable.List.isList(items)) {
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
                function (item) { return (item[searchelement].toLowerCase().indexOf(term.toLowerCase()) !== -1) || (item[searchelementstring].toLowerCase().indexOf(term.toLowerCase()) !== -1); }));
            }
            else {
                if (valueArray && valueArray.length > 0)
                    return valueArray.filter((/**
                     * @param {?} item
                     * @return {?}
                     */
                    function (item) { return (item[searchelement].toLowerCase().indexOf(term.toLowerCase()) !== -1); }));
            }
        };
        SearchPipe.decorators = [
            { type: core.Pipe, args: [{
                        name: 'searchBy'
                    },] }
        ];
        return SearchPipe;
    }());

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/directives/pipes/search/search.module.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var SearchModule = /** @class */ (function () {
        function SearchModule() {
        }
        /**
         * @return {?}
         */
        SearchModule.forRoot = /**
         * @return {?}
         */
        function () {
            return {
                ngModule: SearchModule
            };
        };
        SearchModule.decorators = [
            { type: core.NgModule, args: [{
                        imports: [
                            common.CommonModule
                        ],
                        declarations: [SearchPipe],
                        exports: [SearchPipe]
                    },] }
        ];
        return SearchModule;
    }());

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/directives/pipes/sort/sort.pipe.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var SortByPipe = /** @class */ (function () {
        function SortByPipe() {
        }
        /**
         * @param {?} value
         * @param {?=} order
         * @param {?=} column
         * @return {?}
         */
        SortByPipe.prototype.transform = /**
         * @param {?} value
         * @param {?=} order
         * @param {?=} column
         * @return {?}
         */
        function (value, order, column) {
            if (order === void 0) { order = ''; }
            if (column === void 0) { column = ''; }
            if (value === undefined || !value || order === '' || order === 'none' || !order) {
                return value;
            } // no array
            // no array
            /** @type {?} */
            var valueArray;
            if (immutable.List.isList(value)) {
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
            return lodash.orderBy(valueArray, [column], [order]);
        };
        SortByPipe.decorators = [
            { type: core.Pipe, args: [{ name: 'sortBy' },] }
        ];
        return SortByPipe;
    }());

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/directives/pipes/sort/sort.module.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var SortModule = /** @class */ (function () {
        function SortModule() {
        }
        /**
         * @return {?}
         */
        SortModule.forRoot = /**
         * @return {?}
         */
        function () {
            return {
                ngModule: SortModule
            };
        };
        SortModule.decorators = [
            { type: core.NgModule, args: [{
                        imports: [
                            common.CommonModule
                        ],
                        declarations: [SortByPipe],
                        exports: [SortByPipe]
                    },] }
        ];
        return SortModule;
    }());

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/directives/pipes/resource/resource.pipe.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var ResourcePipe = /** @class */ (function () {
        function ResourcePipe() {
        }
        /**
         * @param {?} value
         * @param {...?} key
         * @return {?}
         */
        ResourcePipe.prototype.transform = /**
         * @param {?} value
         * @param {...?} key
         * @return {?}
         */
        function (value) {
            var key = [];
            for (var _i = 1; _i < arguments.length; _i++) {
                key[_i - 1] = arguments[_i];
            }
            if (value !== undefined && value !== null) {
                if (key.length === 1) {
                    if (value[key[0]]) {
                        return value[key[0]].description;
                    }
                }
                else {
                    /** @type {?} */
                    var result_1 = '';
                    key.forEach((/**
                     * @param {?} element
                     * @return {?}
                     */
                    function (element) {
                        result_1 += value[element].description + ' ';
                    }));
                    return result_1;
                }
            }
        };
        ResourcePipe.decorators = [
            { type: core.Pipe, args: [{
                        name: 'resource'
                    },] }
        ];
        return ResourcePipe;
    }());

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/directives/pipes/resource/resource.module.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var ResourceModule = /** @class */ (function () {
        function ResourceModule() {
        }
        /**
         * @return {?}
         */
        ResourceModule.forRoot = /**
         * @return {?}
         */
        function () {
            return {
                ngModule: ResourceModule
            };
        };
        ResourceModule.decorators = [
            { type: core.NgModule, args: [{
                        imports: [
                            common.CommonModule
                        ],
                        declarations: [ResourcePipe],
                        exports: [ResourcePipe]
                    },] }
        ];
        return ResourceModule;
    }());

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/components/confirmation-dialog/confirmation-dialog.module.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var ConfirmationDialogModule = /** @class */ (function () {
        function ConfirmationDialogModule() {
        }
        /**
         * @return {?}
         */
        ConfirmationDialogModule.forRoot = /**
         * @return {?}
         */
        function () {
            return {
                ngModule: ConfirmationDialogModule,
                providers: [ConfirmationDialogService]
            };
        };
        ConfirmationDialogModule.decorators = [
            { type: core.NgModule, args: [{
                        declarations: [ConfirmationDialogComponent],
                        imports: [
                            common.CommonModule,
                            material.MatDialogModule,
                            material.MatTooltipModule,
                            material.MatButtonModule
                        ],
                        exports: [ConfirmationDialogComponent],
                        entryComponents: [ConfirmationDialogComponent]
                    },] }
        ];
        return ConfirmationDialogModule;
    }());

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/components/text-editor/text-editor.component.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var TextEditorComponent = /** @class */ (function () {
        function TextEditorComponent() {
            var _this = this;
            this.id = '';
            this.result = '';
            this.disabled = false;
            this.resultChange = new core.EventEmitter();
            this.onChange = new core.EventEmitter();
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
                    function (e, editor) {
                        setTimeout((/**
                         * @return {?}
                         */
                        function () {
                            _this.onChanges(_this.result);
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
            function () { });
            this.onChangeRegister = (/**
             * @param {?} val
             * @return {?}
             */
            function (val) { });
            this.onChanges = (/**
             * @param {?} value
             * @return {?}
             */
            function (value) {
                _this.resultChange.emit(value);
                _this.onChangeRegister(value);
                _this.onChange.emit(value);
            });
        }
        /**
         * @return {?}
         */
        TextEditorComponent.prototype.ngOnInit = /**
         * @return {?}
         */
        function () {
        };
        /**
         * @param {?} val
         * @return {?}
         */
        TextEditorComponent.prototype.writeValue = /**
         * @param {?} val
         * @return {?}
         */
        function (val) {
            this.result = val;
        };
        /**
         * @param {?} fn
         * @return {?}
         */
        TextEditorComponent.prototype.registerOnChange = /**
         * @param {?} fn
         * @return {?}
         */
        function (fn) {
            this.onChangeRegister = fn;
        };
        /**
         * @param {?} fn
         * @return {?}
         */
        TextEditorComponent.prototype.registerOnTouched = /**
         * @param {?} fn
         * @return {?}
         */
        function (fn) {
            this.onTouched = fn;
        };
        /**
         * @param {?} boolv
         * @return {?}
         */
        TextEditorComponent.prototype.setDisabledState = /**
         * @param {?} boolv
         * @return {?}
         */
        function (boolv) {
            this.disabled = boolv;
        };
        TextEditorComponent.decorators = [
            { type: core.Component, args: [{
                        selector: 'dxc-claims-text-editor',
                        template: "    <div [attr.disabled]=\"disabled ? 'disabled' : null\" id=\"editor\" tabindex=\"0\" [froalaEditor]=\"froalaOptions\"\r\n      [(froalaModel)]=\"result\"></div>\r\n",
                        providers: [CssUtils, {
                                provide: forms.NG_VALUE_ACCESSOR,
                                useExisting: core.forwardRef((/**
                                 * @return {?}
                                 */
                                function () { return TextEditorComponent; })),
                                multi: true
                            }],
                        styles: ["div[disabled]{pointer-events:none;opacity:.7}"]
                    }] }
        ];
        /** @nocollapse */
        TextEditorComponent.ctorParameters = function () { return []; };
        TextEditorComponent.propDecorators = {
            id: [{ type: core.Input }],
            result: [{ type: core.Input }],
            disabled: [{ type: core.Input }],
            resultChange: [{ type: core.Output }],
            onChange: [{ type: core.Output }]
        };
        return TextEditorComponent;
    }());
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
    var TextEditorModule = /** @class */ (function () {
        function TextEditorModule() {
        }
        /**
         * @return {?}
         */
        TextEditorModule.forRoot = /**
         * @return {?}
         */
        function () {
            return {
                ngModule: TextEditorModule
            };
        };
        TextEditorModule.decorators = [
            { type: core.NgModule, args: [{
                        declarations: [TextEditorComponent],
                        imports: [
                            common.CommonModule,
                            angularFroalaWysiwyg.FroalaEditorModule.forRoot()
                        ],
                        exports: [TextEditorComponent]
                    },] }
        ];
        return TextEditorModule;
    }());

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/services/scroll.service.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var ScrollService = /** @class */ (function () {
        function ScrollService(router) {
            this.router = router;
        }
        /**
         * @param {?} path
         * @return {?}
         */
        ScrollService.prototype.scrollTo = /**
         * @param {?} path
         * @return {?}
         */
        function (path) {
            var _a = this.__getUrlAndElementId(path), url = _a.url, elementId = _a.elementId;
            console.log("url : ", url);
            console.log("element id : ", elementId);
            if (url) {
                this.router.navigate([url]);
                if (elementId) {
                    this.scrollToElementById(elementId);
                }
            }
        };
        /**
         * @private
         * @param {?} path
         * @return {?}
         */
        ScrollService.prototype.__getUrlAndElementId = /**
         * @private
         * @param {?} path
         * @return {?}
         */
        function (path) {
            /** @type {?} */
            var splits = path.split('#');
            return {
                url: splits[0],
                elementId: splits[1]
            };
        };
        /**
         * @param {?} id
         * @return {?}
         */
        ScrollService.prototype.scrollToElementById = /**
         * @param {?} id
         * @return {?}
         */
        function (id) {
            /** @type {?} */
            var element = this.__getElementById(id);
            if (element) {
                this.scrollToElement(element);
            }
        };
        /**
         * @private
         * @param {?} id
         * @return {?}
         */
        ScrollService.prototype.__getElementById = /**
         * @private
         * @param {?} id
         * @return {?}
         */
        function (id) {
            console.log("element id : ", id);
            /** @type {?} */
            var element = (/** @type {?} */ (document.querySelector("#" + id)));
            return element;
        };
        /**
         * @param {?} element
         * @return {?}
         */
        ScrollService.prototype.scrollToElement = /**
         * @param {?} element
         * @return {?}
         */
        function (element) {
            element.scrollIntoView({ behavior: "smooth" });
        };
        ScrollService.decorators = [
            { type: core.Injectable, args: [{
                        providedIn: "root"
                    },] }
        ];
        /** @nocollapse */
        ScrollService.ctorParameters = function () { return [
            { type: router.Router }
        ]; };
        /** @nocollapse */ ScrollService.ngInjectableDef = core.ɵɵdefineInjectable({ factory: function ScrollService_Factory() { return new ScrollService(core.ɵɵinject(router.Router)); }, token: ScrollService, providedIn: "root" });
        return ScrollService;
    }());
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
    var ListComponent = /** @class */ (function () {
        function ListComponent(scrollService) {
            var _this = this;
            this.scrollService = scrollService;
            this.sortOrder = 'asc';
            this.sortField = 'title';
            this.hrefContent = '';
            this.modeState = {};
            this.currentselectionChange = new core.EventEmitter();
            this.selectEvent = new core.EventEmitter();
            this.selected = (/**
             * @param {?} item
             * @return {?}
             */
            function (item) {
                _this.currentselection = item;
                _this.currentselectionChange.emit(item);
                _this.selectEvent.emit(item);
                if (item.name) {
                    _this.scrollToId(item.name);
                }
            });
        }
        /**
         * @return {?}
         */
        ListComponent.prototype.ngOnInit = /**
         * @return {?}
         */
        function () {
        };
        /**
         * @param {?} changes
         * @return {?}
         */
        ListComponent.prototype.ngOnChanges = /**
         * @param {?} changes
         * @return {?}
         */
        function (changes) {
        };
        /**
         * @param {?} id
         * @return {?}
         */
        ListComponent.prototype.scrollToId = /**
         * @param {?} id
         * @return {?}
         */
        function (id) {
            this.scrollService.scrollToElementById('scroll_' + id);
        };
        /**
         * @param {?} element
         * @return {?}
         */
        ListComponent.prototype.scrollToElement = /**
         * @param {?} element
         * @return {?}
         */
        function (element) {
            this.scrollService.scrollToElement(element);
        };
        ListComponent.decorators = [
            { type: core.Component, args: [{
                        selector: 'dxc-claims-list',
                        template: "<div class=\"card-body list-card h-100 p-1\">\r\n  <ul class=\"list-unstyled mb-0\" role=\"tablist\">\r\n    <ng-container *ngFor=\"let item of list  | sortBy: sortOrder: sortField\">\r\n      <li id=\"{{item?.name || item?.id}}\" role=\"tab\" [attr.aria-label]=\"item?.title || item?.label\" class=\"leftMenuItem\"\r\n      [class.highlightsection]=\"currentselection?.name === item?.name\"\r\n      (click)=\"selected(item)\">\r\n      <mat-icon *ngIf=\"item?.iconname !== '' || item?.iconName !== ''\" class=\"material-icons left-material-icons-fdm\">{{item?.iconname || item?.iconName}}</mat-icon>\r\n      <a  href=\"javascript:void(0);\" target=\"_self\" class=\"btn-link-list\"\r\n        [class.highlightext]=\"currentselection?.name === item?.name\">{{item?.title || item?.label}}</a>\r\n    </li>\r\n    </ng-container>\r\n  </ul>\r\n</div>\r\n",
                        styles: [".leftMenuItem{cursor:pointer;padding:5px 0 5px 5px;position:relative;border:1px solid #f3f3f3;margin-bottom:0}.highlightsection{font-size:13px;border-left:3px solid #499fea;padding:4px 6px;margin-bottom:10px}.highlightext{color:#499fea!important}.list-card{padding:.2em;height:84vh}"]
                    }] }
        ];
        /** @nocollapse */
        ListComponent.ctorParameters = function () { return [
            { type: ScrollService }
        ]; };
        ListComponent.propDecorators = {
            list: [{ type: core.Input }],
            sortOrder: [{ type: core.Input, args: ['sortorder',] }],
            sortField: [{ type: core.Input, args: ['sortfield',] }],
            hrefContent: [{ type: core.Input, args: ['hrefcontent',] }],
            modeState: [{ type: core.Input }],
            currentselectionChange: [{ type: core.Output }],
            selectEvent: [{ type: core.Output }],
            currentselection: [{ type: core.Input }]
        };
        return ListComponent;
    }());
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
    var ListModule = /** @class */ (function () {
        function ListModule() {
        }
        /**
         * @return {?}
         */
        ListModule.forRoot = /**
         * @return {?}
         */
        function () {
            return {
                ngModule: ListModule
            };
        };
        ListModule.decorators = [
            { type: core.NgModule, args: [{
                        declarations: [ListComponent],
                        imports: [
                            common.CommonModule,
                            router.RouterModule,
                            material.MatIconModule,
                            SortModule
                        ],
                        providers: [ScrollService],
                        exports: [ListComponent]
                    },] }
        ];
        return ListModule;
    }());

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/components/code-editor/code-editor.service.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var CodeEditorService = /** @class */ (function () {
        function CodeEditorService(callService) {
            this.callService = callService;
        }
        /**
         * @param {?} url
         * @return {?}
         */
        CodeEditorService.prototype.getData = /**
         * @param {?} url
         * @return {?}
         */
        function (url) {
            return this.callService.get(url);
        };
        CodeEditorService.decorators = [
            { type: core.Injectable, args: [{
                        providedIn: 'root'
                    },] }
        ];
        /** @nocollapse */
        CodeEditorService.ctorParameters = function () { return [
            { type: HttpcallService }
        ]; };
        /** @nocollapse */ CodeEditorService.ngInjectableDef = core.ɵɵdefineInjectable({ factory: function CodeEditorService_Factory() { return new CodeEditorService(core.ɵɵinject(HttpcallService)); }, token: CodeEditorService, providedIn: "root" });
        return CodeEditorService;
    }());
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
    var CodeEditorComponent = /** @class */ (function () {
        function CodeEditorComponent(codeEditorService, httpClient) {
            var _this = this;
            this.codeEditorService = codeEditorService;
            this.httpClient = httpClient;
            this.content = '';
            this.disabled = false;
            this.isReadonly = false;
            this.contentChange = new core.EventEmitter();
            this.onTouched = (/**
             * @return {?}
             */
            function () { });
            this.onChangeRegister = (/**
             * @param {?} val
             * @return {?}
             */
            function (val) { });
            this.formatCode = (/**
             * @return {?}
             */
            function () {
                /** @type {?} */
                var totalLines = _this.editor.lineCount();
                _this.editor.autoFormatRange({ line: 0, ch: 0 }, { line: totalLines });
            });
            this.snippet = (/**
             * @param {?} option
             * @return {?}
             */
            function (option) {
                codemirror.showHint(option, (/**
                 * @return {?}
                 */
                function () {
                    /** @type {?} */
                    var cursor = this.editor.getCursor();
                    /** @type {?} */
                    var token = this.editor.getTokenAt(cursor);
                    /** @type {?} */
                    var start = token.start;
                    /** @type {?} */
                    var end = cursor.ch;
                    /** @type {?} */
                    var line = cursor.line;
                    /** @type {?} */
                    var currentWord = token.string;
                }), { completeSingle: false });
            });
        }
        /**
         * @return {?}
         */
        CodeEditorComponent.prototype.ngOnInit = /**
         * @return {?}
         */
        function () {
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
        };
        /**
         * @return {?}
         */
        CodeEditorComponent.prototype.ngAfterViewInit = /**
         * @return {?}
         */
        function () {
            var _this = this;
            setTimeout((/**
             * @return {?}
             */
            function () {
                codemirror.defineExtension("autoFormatRange", (/**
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
                    var state = codemirror.copyState(outer, cm.getTokenAt(from).state);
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
                        var stream = new codemirror.StringStream(text[i], tabSize);
                        while (!stream.eol()) {
                            /** @type {?} */
                            var inner = codemirror.innerMode(outer, state);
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
                codemirror.defineExtension("autoIndentRange", (/**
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
                _this.editor = _this.codeEditor.codeMirror;
                /** @type {?} */
                var doc = _this.editor.getDoc();
                _this.editor.on('change', (/**
                 * @param {?} editor
                 * @param {?} event
                 * @return {?}
                 */
                function (editor, event) {
                    _this.content = editor.getDoc().getValue();
                    _this.contentChange.emit(_this.content);
                    _this.onChangeRegister(_this.content);
                }));
                _this.editor.on('dragstart', (/**
                 * @param {?} editor
                 * @param {?} event
                 * @return {?}
                 */
                function (editor, event) {
                    editor.getDoc().getValue();
                }));
                _this.editor.on('dragover', (/**
                 * @param {?} editor
                 * @param {?} event
                 * @return {?}
                 */
                function (editor, event) {
                }));
                _this.editor.on('dragenter', (/**
                 * @param {?} editor
                 * @param {?} event
                 * @return {?}
                 */
                function (editor, event) {
                }));
                _this.editor.on('dragleave', (/**
                 * @param {?} editor
                 * @param {?} event
                 * @return {?}
                 */
                function (editor, event) {
                    editor.getDoc().getValue();
                }));
                _this.editor.on('drop', (/**
                 * @param {?} editor
                 * @param {?} event
                 * @return {?}
                 */
                function (editor, event) {
                    editor.getDoc().getValue();
                }));
            }));
        };
        /**
         * @param {?} event
         * @return {?}
         */
        CodeEditorComponent.prototype.setEditorContent = /**
         * @param {?} event
         * @return {?}
         */
        function (event) {
            this.contentChange.emit(event);
        };
        /**
         * @param {?} val
         * @return {?}
         */
        CodeEditorComponent.prototype.writeValue = /**
         * @param {?} val
         * @return {?}
         */
        function (val) {
            this.content = val;
        };
        /**
         * @param {?} fn
         * @return {?}
         */
        CodeEditorComponent.prototype.registerOnChange = /**
         * @param {?} fn
         * @return {?}
         */
        function (fn) {
            this.onChangeRegister = fn;
        };
        /**
         * @param {?} fn
         * @return {?}
         */
        CodeEditorComponent.prototype.registerOnTouched = /**
         * @param {?} fn
         * @return {?}
         */
        function (fn) {
            this.onTouched = fn;
        };
        /**
         * @param {?} boolv
         * @return {?}
         */
        CodeEditorComponent.prototype.setDisabledState = /**
         * @param {?} boolv
         * @return {?}
         */
        function (boolv) {
            this.disabled = boolv;
        };
        /**
         * @param {?} cm
         * @param {?} option
         * @return {?}
         */
        CodeEditorComponent.prototype.synonyms = /**
         * @param {?} cm
         * @param {?} option
         * @return {?}
         */
        function (cm, option) {
            // var vm = this;
            return new Promise((/**
             * @param {?} accept
             * @return {?}
             */
            function (accept) {
                /** @type {?} */
                var cursor = cm.getCursor();
                /** @type {?} */
                var token = cm.getTokenAt(cursor);
                /** @type {?} */
                var start = token.start;
                /** @type {?} */
                var end = cursor.ch;
                /** @type {?} */
                var line = cursor.line;
                /** @type {?} */
                var word = token.string;
                word = word.replace('.', '');
                word = word.toLowerCase().replace('obj', '');
                if (word.length == 0) {
                    return;
                }
                /** @type {?} */
                var url = cm.options.extraKeys.modelRequest.url.replace('{word}', word);
                cm.options.extraKeys.getCall.getData(url).toPromise().then((/**
                 * @param {?} res
                 * @return {?}
                 */
                function (res) {
                    /** @type {?} */
                    var autoList = [];
                    if (res && res.length > 0) {
                        autoList = res;
                    }
                    /** @type {?} */
                    var iStart = start + end;
                    /** @type {?} */
                    var iEnd = iStart + 1;
                    return accept({
                        list: autoList,
                        from: codemirror.Pos(line, iStart),
                        to: codemirror.Pos(line, iEnd)
                    });
                    return accept(null);
                }));
            }));
        };
        CodeEditorComponent.decorators = [
            { type: core.Component, args: [{
                        selector: 'app-code-editor',
                        template: "<ngx-codemirror #codeeditor [(ngModel)]=\"content\" [options]=\"options\" (ngModelChange)=\"setEditorContent($event)\">\r\n</ngx-codemirror>\r\n",
                        providers: [{
                                provide: forms.NG_VALUE_ACCESSOR,
                                useExisting: core.forwardRef((/**
                                 * @return {?}
                                 */
                                function () { return CodeEditorComponent; })),
                                multi: true
                            }],
                        styles: [""]
                    }] }
        ];
        /** @nocollapse */
        CodeEditorComponent.ctorParameters = function () { return [
            { type: CodeEditorService },
            { type: http.HttpClient }
        ]; };
        CodeEditorComponent.propDecorators = {
            codeEditor: [{ type: core.ViewChild, args: ['codeeditor', { static: false },] }],
            options: [{ type: core.Input }],
            content: [{ type: core.Input }],
            disabled: [{ type: core.Input }],
            modelRequest: [{ type: core.Input }],
            isReadonly: [{ type: core.Input }],
            contentChange: [{ type: core.Output }]
        };
        return CodeEditorComponent;
    }());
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
    var CodeEditorModule = /** @class */ (function () {
        function CodeEditorModule() {
        }
        /**
         * @return {?}
         */
        CodeEditorModule.forRoot = /**
         * @return {?}
         */
        function () {
            return {
                ngModule: CodeEditorModule
            };
        };
        CodeEditorModule.decorators = [
            { type: core.NgModule, args: [{
                        imports: [
                            common.CommonModule,
                            forms.FormsModule,
                            ngxCodemirror.CodemirrorModule
                        ],
                        declarations: [CodeEditorComponent],
                        exports: [CodeEditorComponent],
                        providers: [CodeEditorService]
                    },] }
        ];
        return CodeEditorModule;
    }());

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/components/modal-form/modal-form.component.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var ModalFormComponent = /** @class */ (function () {
        function ModalFormComponent() {
        }
        /**
         * @return {?}
         */
        ModalFormComponent.prototype.ngOnInit = /**
         * @return {?}
         */
        function () {
        };
        ModalFormComponent.decorators = [
            { type: core.Component, args: [{
                        selector: 'modal-form',
                        template: "\n   <form id=\"frmData\" name=\"frmData\" aria-describedby=\"header1\"\n  [formGroup]=\"claimsForm\" style=\"height: 100%;\"\n    [attr.claimsFormDirty]=\"claimsForm.dirty\">\n    <ng-content></ng-content>\n</form>\n  "
                    }] }
        ];
        /** @nocollapse */
        ModalFormComponent.ctorParameters = function () { return []; };
        ModalFormComponent.propDecorators = {
            claimsForm: [{ type: core.Input, args: ['formName',] }],
            formGroup: [{ type: core.ContentChild, args: [forms.ControlContainer, { static: true },] }]
        };
        return ModalFormComponent;
    }());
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
    var ModalFormModule = /** @class */ (function () {
        function ModalFormModule() {
        }
        /**
         * @return {?}
         */
        ModalFormModule.forRoot = /**
         * @return {?}
         */
        function () {
            return {
                ngModule: ModalFormModule
            };
        };
        ModalFormModule.decorators = [
            { type: core.NgModule, args: [{
                        imports: [
                            common.CommonModule,
                            forms.ReactiveFormsModule
                        ],
                        declarations: [ModalFormComponent],
                        exports: [ModalFormComponent]
                    },] }
        ];
        return ModalFormModule;
    }());

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/directives/pipes/safe/safe.pipe.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var SafePipe = /** @class */ (function () {
        function SafePipe(sanitizer) {
            this.sanitizer = sanitizer;
        }
        /**
         * @param {?} value
         * @param {?} type
         * @return {?}
         */
        SafePipe.prototype.transform = /**
         * @param {?} value
         * @param {?} type
         * @return {?}
         */
        function (value, type) {
            switch (type) {
                case 'html': return this.sanitizer.bypassSecurityTrustHtml(value);
                case 'style': return this.sanitizer.bypassSecurityTrustStyle(value);
                case 'script': return this.sanitizer.bypassSecurityTrustScript(value);
                case 'url': return this.sanitizer.bypassSecurityTrustUrl(value);
                case 'resourceUrl': return this.sanitizer.bypassSecurityTrustResourceUrl(value);
                default: throw new Error("Invalid safe type specified: " + type);
            }
        };
        SafePipe.decorators = [
            { type: core.Pipe, args: [{
                        name: 'safe'
                    },] }
        ];
        /** @nocollapse */
        SafePipe.ctorParameters = function () { return [
            { type: platformBrowser.DomSanitizer }
        ]; };
        return SafePipe;
    }());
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
    var SafeModule = /** @class */ (function () {
        function SafeModule() {
        }
        /**
         * @return {?}
         */
        SafeModule.forRoot = /**
         * @return {?}
         */
        function () {
            return {
                ngModule: SafeModule
            };
        };
        SafeModule.decorators = [
            { type: core.NgModule, args: [{
                        imports: [
                            common.CommonModule
                        ],
                        declarations: [SafePipe],
                        exports: [SafePipe]
                    },] }
        ];
        return SafeModule;
    }());

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/components/list-search/list-search.component.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var ListSearchComponent = /** @class */ (function () {
        function ListSearchComponent() {
            var _this = this;
            this.value = '';
            this.valueChange = new core.EventEmitter();
            this.onSearchChange = new core.EventEmitter();
            this.onChange = (/**
             * @param {?} event
             * @return {?}
             */
            function (event) {
                _this.onSearchChange.emit(_this.value);
                _this.valueChange.emit(_this.value);
            });
        }
        /**
         * @return {?}
         */
        ListSearchComponent.prototype.ngOnInit = /**
         * @return {?}
         */
        function () {
        };
        ListSearchComponent.decorators = [
            { type: core.Component, args: [{
                        selector: 'dxc-claims-list-search',
                        template: "<div class=\"home-content\">\r\n  <dxc-claims-textinput class=\"dropDownMenuInput\" [(value)]=\"value\" (onChange)=\"onChange($event)\"></dxc-claims-textinput>\r\n</div>\r\n",
                        styles: ["dxc-claims-textinput::ng-deep .mat-form-field-underline{width:0%!important}dxc-claims-textinput::ng-deep .mat-input-element{height:16px!important}.home-content .dropDownMenuListItemFocus{background:#f6f6f6;padding:7.5px 15px}.home-content .dropDownMenuListItem{padding:7.5px 15px}.home-content .dropDownMenuListItemTitle{font-size:14px;color:#333}.home-content .dropDownMenuListItemContent{font-size:12px;color:#666}.home-content .dropDownMenuInput{width:100%;border-radius:5px;font-size:13px;padding:7px 10px;-webkit-transition:.25s;transition:.25s;outline:0;border:1px solid #ccc}.home-content .dropDownMenuInput::-webkit-input-placeholder{color:#ccc}.home-content .dropDownMenuInput:-ms-input-placeholder{color:#ccc}.home-content .dropDownMenuInput::-moz-placeholder{color:#ccc;opacity:1}.home-content .dropDownMenuInput:-moz-placeholder{color:#ccc;opacity:1}.home-content .dropDownMenuInput:focus{border:1px solid #38d;box-shadow:0 0 8px rgba(51,136,221,.5)}"]
                    }] }
        ];
        /** @nocollapse */
        ListSearchComponent.ctorParameters = function () { return []; };
        ListSearchComponent.propDecorators = {
            value: [{ type: core.Input }],
            valueChange: [{ type: core.Output }],
            onSearchChange: [{ type: core.Output }]
        };
        return ListSearchComponent;
    }());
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
    var ListSearchModule = /** @class */ (function () {
        function ListSearchModule() {
        }
        /**
         * @return {?}
         */
        ListSearchModule.forRoot = /**
         * @return {?}
         */
        function () {
            return {
                ngModule: ListSearchModule
            };
        };
        ListSearchModule.decorators = [
            { type: core.NgModule, args: [{
                        imports: [
                            common.CommonModule,
                            TextinputModule
                        ],
                        declarations: [ListSearchComponent],
                        exports: [ListSearchComponent]
                    },] }
        ];
        return ListSearchModule;
    }());

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/components/show-errors/show-errors.component.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var ShowErrorsComponent$1 = /** @class */ (function () {
        function ShowErrorsComponent() {
            var _this = this;
            this.errorMessages = (/**
             * @param {?} key
             * @param {?=} params
             * @return {?}
             */
            function (key, params) {
                /** @type {?} */
                var msg = '';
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
            function () {
                return Object.keys(_this.control.errors)
                    .map((/**
                 * @param {?} field
                 * @return {?}
                 */
                function (field) { return _this.getMessage(field, _this.control.errors[field]); }));
            });
        }
        /**
         * @return {?}
         */
        ShowErrorsComponent.prototype.shouldShowErrors = /**
         * @return {?}
         */
        function () {
            return this.control &&
                this.control.errors &&
                (this.control.dirty || this.control.touched);
        };
        /**
         * @private
         * @param {?} type
         * @param {?} params
         * @return {?}
         */
        ShowErrorsComponent.prototype.getMessage = /**
         * @private
         * @param {?} type
         * @param {?} params
         * @return {?}
         */
        function (type, params) {
            return this.errorMessages(type, params);
        };
        ShowErrorsComponent.decorators = [
            { type: core.Component, args: [{
                        selector: 'show-errors',
                        template: "\n   <ul *ngIf=\"shouldShowErrors()\">\n     <li style=\"color: red\" *ngFor=\"let error of listOfErrors()\">{{error}}</li>\n   </ul>\n "
                    }] }
        ];
        ShowErrorsComponent.propDecorators = {
            control: [{ type: core.Input }]
        };
        return ShowErrorsComponent;
    }());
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
    var ShowErrorsModule = /** @class */ (function () {
        function ShowErrorsModule() {
        }
        /**
         * @return {?}
         */
        ShowErrorsModule.forRoot = /**
         * @return {?}
         */
        function () {
            return {
                ngModule: ShowErrorsModule
            };
        };
        ShowErrorsModule.decorators = [
            { type: core.NgModule, args: [{
                        imports: [
                            common.CommonModule
                        ],
                        declarations: [ShowErrorsComponent$1],
                        exports: [ShowErrorsComponent$1]
                    },] }
        ];
        return ShowErrorsModule;
    }());

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/components/activation-code/activationcode.service.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var ActivationcodeService = /** @class */ (function () {
        function ActivationcodeService(_reqResource) {
            this._reqResource = _reqResource;
        }
        /**
         * @param {?} activateCode
         * @return {?}
         */
        ActivationcodeService.prototype.activateModuleLicence = /**
         * @param {?} activateCode
         * @return {?}
         */
        function (activateCode) {
            /** @type {?} */
            var reqBody = activateCode;
            /** @type {?} */
            var request = {
                url: 'GeneralSystemParameter/authorization',
                methodtype: EMethod.POST,
                body: reqBody
            };
            return this._reqResource.utilityResource(request);
        };
        ActivationcodeService.decorators = [
            { type: core.Injectable }
        ];
        /** @nocollapse */
        ActivationcodeService.ctorParameters = function () { return [
            { type: ResourceRequestService }
        ]; };
        return ActivationcodeService;
    }());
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
    var ActivationcodeComponent = /** @class */ (function () {
        function ActivationcodeComponent(helper, fb) {
            var _this = this;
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
            function () {
                _this.suffixIcon = '../assets/images/visibility-black-18dp.svg';
                _this.activationCode.activationCode = '';
                _this.activationCode.value = false;
                _this.onClose.emit(_this.activationCode);
            });
            this.activationCodeBlurEvent = (/**
             * @param {?} value
             * @return {?}
             */
            function (value) {
                /** @type {?} */
                var el = _this.field.nativeElement.querySelector('.suffixElement');
                if (_this.licenceActivationForm.invalid || !_this.licenceActivationForm.controls.activationCodeVal.valid) {
                    return false;
                }
                if (_this.licenceActivationForm.controls['activationCodeVal'].value !== undefined &&
                    _this.licenceActivationForm.controls['activationCodeVal'].value !== '') {
                    _this.loadSpinner = true;
                    _this.activationCode.activationCode = _this.licenceActivationForm.controls['activationCodeVal'].value;
                    _this.helper.activateModuleLicence(_this.activationCode).subscribe((/**
                     * @param {?} response
                     * @return {?}
                     */
                    function (response) {
                        _this.loadSpinner = false;
                        response.activationCode = _this.activationCode.activationCode;
                        if (response !== undefined && response.isValidCode) {
                            _this.onClose.emit(response);
                            _this.isInvlaidCode = false;
                        }
                        else {
                            _this.isInvlaidCode = true;
                        }
                    }));
                }
                else {
                    _this.closeActivationDialog();
                }
            });
            this.onClose = new core.EventEmitter();
        }
        /**
         * @return {?}
         */
        ActivationcodeComponent.prototype.ngOnInit = /**
         * @return {?}
         */
        function () {
            this.licenceActivationForm = this.fb.group({
                activationCodeVal: ['', forms.Validators.required]
            });
            this.activationCode.moduleName = this.name;
            this.activationCode.value = this.value;
        };
        Object.defineProperty(ActivationcodeComponent.prototype, "activationCodeCtrl", {
            get: /**
             * @return {?}
             */
            function () {
                return this.licenceActivationForm.get('activationCodeVal');
            },
            enumerable: true,
            configurable: true
        });
        ActivationcodeComponent.decorators = [
            { type: core.Component, args: [{
                        selector: 'app-activationcode',
                        template: "<dxc-claims-dialog #activationdialog arialabelledby=\"lblActivationCode\" [isCloseVisible]=\"isCloseVisible\" (onCloseClick)=\"closeActivationDialog()\">\r\n  <div class=\"modal-content\" style=\"position: inherit;\">\r\n    <div class=\"modal-header\">\r\n      <dxc-claims-label id=\"lblActivationCode\" [text]=\"'Activation Code -'+ label\"></dxc-claims-label>\r\n    </div>\r\n    <form [formGroup]=\"licenceActivationForm\">\r\n      <div class=\"modal-body\">\r\n        <div class=\"row\">\r\n          <div class=\"col-md-12 text-right mr-3\">\r\n            <dxc-claims-button iconname=\"check_circle_outline\" [title]=\"'Validate'\"\r\n              (click)=\"activationCodeBlurEvent($event)\"></dxc-claims-button>\r\n          </div>\r\n        </div>\r\n        <div class=\"row\">\r\n          <div class=\"col-md-12\">\r\n            <dxc-claims-label [text]=\"label\" required=\"true\" id=\"lbl_activationCodeVal\"></dxc-claims-label>\r\n          </div>\r\n        </div>\r\n        <div class=\"row\">\r\n          <div class=\"col-md-11\">\r\n            <div>\r\n              <dxc-claims-textinput id=\"activationCodeVal\" arialabelledby=\"lbl_activationCodeVal\" type=\"password\" formControlName=\"activationCodeVal\"\r\n               class=\"displayrow\" size=\"fillParent\"\r\n                [className]=\"activationCodeCtrl.errors?.required ? 'displayrow classinavlid' : 'displayrow classvalid'\">\r\n              </dxc-claims-textinput>\r\n              <show-errors [attr.tabindex]=\"licenceActivationForm.get('activationCodeVal').value != '' ? -1 : 0\" [control]=\"licenceActivationForm.controls.activationCodeVal\"></show-errors>\r\n            </div>\r\n          </div>\r\n          <div class=\"col-md-1\" style=\"text-align: center;\r\n        top: 14px;\">\r\n            <span class=\"material-icons\" style=\"color: red\" *ngIf=\"isInvlaidCode\">\r\n              error_outline\r\n            </span>\r\n            <!-- <mat-spinner strokeWidth=\"2\" value=\"100\" ProgressSpinnerMode=\"indeterminate\" diameter=\"20\">\r\n            </mat-spinner> -->\r\n          </div>\r\n        </div>\r\n        <div class=\"row alert alert-info\" tabindex=\"0\" *ngIf=\"noteText !== ''\">\r\n          <p>{{noteText}}</p>\r\n        </div>\r\n      </div>\r\n    </form>\r\n  </div>\r\n</dxc-claims-dialog>\r\n",
                        providers: [ActivationcodeService],
                        styles: [".btnValidate{font-size:32px;cursor:pointer}"]
                    }] }
        ];
        /** @nocollapse */
        ActivationcodeComponent.ctorParameters = function () { return [
            { type: ActivationcodeService },
            { type: forms.FormBuilder }
        ]; };
        ActivationcodeComponent.propDecorators = {
            label: [{ type: core.Input }],
            name: [{ type: core.Input }],
            isCloseVisible: [{ type: core.Input }],
            value: [{ type: core.Input }],
            noteText: [{ type: core.Input, args: ['notetext',] }],
            onClose: [{ type: core.Output }],
            field: [{ type: core.ViewChild, args: ['activationdialog', { read: core.ElementRef, static: false },] }]
        };
        return ActivationcodeComponent;
    }());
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
    var ActivationCodeModule = /** @class */ (function () {
        function ActivationCodeModule() {
        }
        /**
         * @return {?}
         */
        ActivationCodeModule.forRoot = /**
         * @return {?}
         */
        function () {
            return {
                ngModule: ActivationCodeModule
            };
        };
        ActivationCodeModule.decorators = [
            { type: core.NgModule, args: [{
                        imports: [
                            common.CommonModule,
                            forms.ReactiveFormsModule,
                            TextinputModule,
                            LabelModule, ButtonModule,
                            DialogModule, ShowErrorsModule
                        ],
                        declarations: [ActivationcodeComponent],
                        exports: [ActivationcodeComponent]
                    },] }
        ];
        return ActivationCodeModule;
    }());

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
    var Action$1 = {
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
    var ActivationCode = 'ActivationCode';

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/components/accordion/accordion.component.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var AccordionComponent = /** @class */ (function () {
        function AccordionComponent() {
            this.isExpanded = false;
            this.disabled = false;
            this.onClick = new core.EventEmitter();
        }
        /**
         * @return {?}
         */
        AccordionComponent.prototype.ngOnInit = /**
         * @return {?}
         */
        function () {
            // this.cdr.detectChanges();
        };
        /**
         * @return {?}
         */
        AccordionComponent.prototype.ngOnChanges = /**
         * @return {?}
         */
        function () {
            // this.cdr.detectChanges();
        };
        /**
         * @param {?} event
         * @return {?}
         */
        AccordionComponent.prototype.onAccordionClick = /**
         * @param {?} event
         * @return {?}
         */
        function (event) {
            this.onClick.emit(event);
        };
        AccordionComponent.decorators = [
            { type: core.Component, args: [{
                        selector: 'dxc-claims-accordion',
                        template: "<dxc-accordion [iconSrc]=\"iconSrc\" [iconPosition]=\"iconPosition\" [assistiveText]=\"assistiveText\" [theme]=\"theme\"\r\n    [margin]=\"margin\" [padding]=\"padding\" [disabled]=\"disabled\" [isExpanded]=\"isExpanded\" [label]=\"label\"\r\n    id=\"{{accordionId}}\" (onClick)=\"onAccordionClick(this)\">\r\n    <ng-content></ng-content>\r\n</dxc-accordion>",
                        styles: [""]
                    }] }
        ];
        /** @nocollapse */
        AccordionComponent.ctorParameters = function () { return []; };
        AccordionComponent.propDecorators = {
            accordionId: [{ type: core.Input, args: ['id',] }],
            isExpanded: [{ type: core.Input, args: ['isexpanded',] }],
            label: [{ type: core.Input }],
            disabled: [{ type: core.Input }],
            margin: [{ type: core.Input }],
            padding: [{ type: core.Input }],
            theme: [{ type: core.Input }],
            iconSrc: [{ type: core.Input, args: ['iconsrc',] }],
            iconPosition: [{ type: core.Input, args: ['iconpostion',] }],
            assistiveText: [{ type: core.Input, args: ['assistivetext',] }],
            onClick: [{ type: core.Output }]
        };
        return AccordionComponent;
    }());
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
    var AccordionModule = /** @class */ (function () {
        function AccordionModule() {
        }
        /**
         * @return {?}
         */
        AccordionModule.forRoot = /**
         * @return {?}
         */
        function () {
            return {
                ngModule: AccordionModule
            };
        };
        AccordionModule.decorators = [
            { type: core.NgModule, args: [{
                        declarations: [AccordionComponent],
                        imports: [
                            common.CommonModule,
                            dxcNgxCdk.DxcAccordionModule
                        ],
                        exports: [AccordionComponent]
                    },] }
        ];
        return AccordionModule;
    }());

    exports.AccordionModule = AccordionModule;
    exports.ActivationCode = ActivationCode;
    exports.ActivationCodeModule = ActivationCodeModule;
    exports.AssureclaimsCommonModule = AssureclaimsCommonModule;
    exports.AssurespinnerModule = AssurespinnerModule;
    exports.ButtonModule = ButtonModule;
    exports.CheckboxModule = CheckboxModule;
    exports.CodeEditorModule = CodeEditorModule;
    exports.ConfigurationsetupService = ConfigurationsetupService;
    exports.ConfirmationDialogComponent = ConfirmationDialogComponent;
    exports.ConfirmationDialogModule = ConfirmationDialogModule;
    exports.ConfirmationDialogService = ConfirmationDialogService;
    exports.CrudTableModule = CrudTableModule;
    exports.DatepickerModule = DatepickerModule;
    exports.DefaultColumnSize = DefaultColumnSize;
    exports.DialogModule = DialogModule;
    exports.DropdownModule = DropdownModule;
    exports.EAction = EAction;
    exports.EFieldsType = EFieldsType;
    exports.ELookupType = ELookupType;
    exports.EMethod = EMethod;
    exports.EPaging = EPaging;
    exports.EUserLookupOptions = EUserLookupOptions;
    exports.Environment = Environment;
    exports.EventType = EventType;
    exports.GridHelper = GridHelper;
    exports.GridMode = GridMode;
    exports.GridModule = GridModule;
    exports.HttpcallService = HttpcallService;
    exports.InterceptorService = InterceptorService;
    exports.LabelModule = LabelModule;
    exports.ListComponent = ListComponent;
    exports.ListModule = ListModule;
    exports.ListSearchModule = ListSearchModule;
    exports.LoaderService = LoaderService;
    exports.Lookup = Lookup;
    exports.LookupModule = LookupModule;
    exports.MessageService = MessageService;
    exports.MessageToast = MessageToast;
    exports.ModalFormModule = ModalFormModule;
    exports.Mode = Mode;
    exports.NumberModule = NumberModule;
    exports.PaginatorModule = PaginatorModule;
    exports.PasswordModule = PasswordModule;
    exports.RadioModule = RadioModule;
    exports.RequiredFormat = RequiredFormat;
    exports.ResizeService = ResizeService;
    exports.ResourceModule = ResourceModule;
    exports.ResourcePipe = ResourcePipe;
    exports.ResourceRequestService = ResourceRequestService;
    exports.RowSelectionType = RowSelectionType;
    exports.SCREEN_SIZE = SCREEN_SIZE;
    exports.SafeModule = SafeModule;
    exports.SafePipe = SafePipe;
    exports.SearchModule = SearchModule;
    exports.SearchPipe = SearchPipe;
    exports.ServiceRequest = ServiceRequest;
    exports.ShowErrorsModule = ShowErrorsModule;
    exports.SizeDetectorModule = SizeDetectorModule;
    exports.SortByPipe = SortByPipe;
    exports.SortModule = SortModule;
    exports.SubHeadingModule = SubHeadingModule;
    exports.TextEditorModule = TextEditorModule;
    exports.TextareaModule = TextareaModule;
    exports.TextinputModule = TextinputModule;
    exports.TimepickerModule = TimepickerModule;
    exports.ToolbarModule = ToolbarModule;
    exports.TreeModule = TreeModule;
    exports.ViewMode = ViewMode;
    exports.baseCodesPath = baseCodesPath;
    exports.baseGridStatePath = baseGridStatePath;
    exports.baseGroupsPath = baseGroupsPath;
    exports.baseResourcePath = baseResourcePath;
    exports.baseUsersPath = baseUsersPath;
    exports.deductibleMappingDeleteURL = deductibleMappingDeleteURL;
    exports.deductibleMappingURL = deductibleMappingURL;
    exports.fieldCreateUrl = fieldCreateUrl;
    exports.fieldListUrl = fieldListUrl;
    exports.financialKeySetingURL = financialKeySetingURL;
    exports.financialkeyControlDataURL = financialkeyControlDataURL;
    exports.financialkeyURL = financialkeyURL;
    exports.financialkeydeleteURL = financialkeydeleteURL;
    exports.financiallistURL = financiallistURL;
    exports.indexCreateUrl = indexCreateUrl;
    exports.indexListUrl = indexListUrl;
    exports.scheduledateURL = scheduledateURL;
    exports.scheduledatedeleteURL = scheduledatedeleteURL;
    exports.scriptEditorRoute = scriptEditorRoute;
    exports.scriptEditorTemplateRoute = scriptEditorTemplateRoute;
    exports.scriptModelsRoute = scriptModelsRoute;
    exports.scriptServiceRoute = scriptServiceRoute;
    exports.supplementalfieldsURL = supplementalfieldsURL;
    exports.tpacodemappingURL = tpacodemappingURL;
    exports.tpacodemappingdeleteURL = tpacodemappingdeleteURL;
    exports.ɵa = GridComponent;
    exports.ɵb = BaseComponent;
    exports.ɵba = LabelComponent;
    exports.ɵbb = TimepickerComponent;
    exports.ɵbc = AssureCrudTableComponent;
    exports.ɵbd = CrudTableService;
    exports.ɵbe = CrudGridHelper;
    exports.ɵbf = Helper;
    exports.ɵbg = ShowErrorsComponent;
    exports.ɵbh = DatepickerComponent;
    exports.ɵbi = AppDateFormat;
    exports.ɵbj = TextareaComponent;
    exports.ɵbk = SubHeadingComponent;
    exports.ɵbl = AssurespinnerComponent;
    exports.ɵbm = SizeDetectorComponent;
    exports.ɵbn = ToolbarComponent;
    exports.ɵbo = TextEditorComponent;
    exports.ɵbp = ScrollService;
    exports.ɵbq = CodeEditorComponent;
    exports.ɵbr = CodeEditorService;
    exports.ɵbs = ModalFormComponent;
    exports.ɵbt = ListSearchComponent;
    exports.ɵbu = ShowErrorsComponent$1;
    exports.ɵbv = ActivationcodeComponent;
    exports.ɵbw = ActivationcodeService;
    exports.ɵbx = AccordionComponent;
    exports.ɵc = GridService;
    exports.ɵd = CellrenderComponent;
    exports.ɵe = SearchComponent;
    exports.ɵf = SimplecellclickComponent;
    exports.ɵg = PaginatorComponent;
    exports.ɵh = ButtonComponent;
    exports.ɵi = CheckboxComponent;
    exports.ɵj = TextinputComponent;
    exports.ɵk = PasswordComponent;
    exports.ɵl = CssUtils;
    exports.ɵm = NumberComponent;
    exports.ɵn = RadioComponent;
    exports.ɵo = CodeLookupComponent;
    exports.ɵp = CrudLookupComponent;
    exports.ɵq = BaselookupComponent;
    exports.ɵr = LookupService;
    exports.ɵs = OrghlookupComponent;
    exports.ɵt = OrghlookupService;
    exports.ɵu = OrghlookupSearchComponent;
    exports.ɵv = UserLookupComponent;
    exports.ɵw = TreeComponent;
    exports.ɵx = OrgTreeService;
    exports.ɵy = DialogComponent;
    exports.ɵz = DropdownComponent;

    Object.defineProperty(exports, '__esModule', { value: true });

})));
//# sourceMappingURL=dxc-claims-lib.umd.js.map
