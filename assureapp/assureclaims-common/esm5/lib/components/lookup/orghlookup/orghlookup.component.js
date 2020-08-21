/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/lookup/orghlookup/orghlookup.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import * as tslib_1 from "tslib";
import { MessageService } from './../../../services/toaster/message.service';
import { OrghlookupService } from './orghlookup.service';
import { EventType } from './../../../models/grid/grid.model';
import { HttpParams } from '@angular/common/http';
import { NG_VALUE_ACCESSOR } from '@angular/forms';
import { BaseComponent } from './../../basecomponent';
import { EAction } from './../../../models/startup/configuration.model';
import { Component, Input, forwardRef, Output, EventEmitter, ViewChild } from '@angular/core';
import { ELookupType, Mode, GridMode } from '../../../models/lookup/lookup';
import { MatSidenav } from '@angular/material';
import { SEARCHEVENT } from './orghlookup-search/orghlookup-search.component';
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
    tslib_1.__extends(OrghlookupComponent, _super);
    function OrghlookupComponent(helper, messageService) {
        var _this = _super.call(this) || this;
        _this.helper = helper;
        _this.messageService = messageService;
        _this.topNode = new Array();
        _this.label = 'Orgh Lookup Text';
        _this.lookupType = ELookupType.SINGLE;
        _this.allowMultipleSelection = _this.lookupType === ELookupType.SINGLE ? false : true;
        _this.mode = Mode.GRID;
        _this.gridMode = GridMode.MODAl;
        _this.action = new EventEmitter();
        _this.resultChange = new EventEmitter();
        _this.treeresultChange = new EventEmitter();
        _this.searchSpecificBranchDisabled = false;
        _this.defaultOrghLevelDisabled = false;
        _this.reloadTree = false;
        _this.isPanelOpen1 = false;
        _this.ViewType = View;
        _this.currentView = View.TREE;
        _this.selectedIndex = 0;
        _this.params = new HttpParams();
        _this.orghLevel = orghLevel;
        _this.gridId = '';
        _this.defaultOrghLevel = 8;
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
                case EAction.AUTOCOMPLETEINIT:
                    break;
                case EAction.PANELOPEN:
                    _this.treeView();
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
        _this.search = (/**
         * @return {?}
         */
        function () {
            if (_this.sidenav.opened) {
                /** @type {?} */
                var params = new HttpParams();
                params = params.append('format', _this.currentView === View.TREE ? 'tree' : 'list');
                //Start Not required while search
                params = params.append('defaultlevel', 'DT');
                //End Not required while search
                params = params.append('searchlevel', getNodeLevelName(_this.orghLevel, _this.orghLevelSearch, 'level').shortCode);
                params = params.append('cityname', _this.orghCity);
                params = params.append('zipcode', _this.orghZipCode);
                params = params.append('searchlookup', _this.textSearch);
                params = params.append('stateid', (_this.state !== undefined && _this.state.id >= 0) ?
                    _this.state.id.toString() : '0');
                //Start Not required while search
                for (var i = 0; i < _this.orghLevel.length; i++) {
                    if (_this.defaultOrghLevel === _this.orghLevel[i].value) {
                        params = params.set('defaultlevel', _this.orghLevel[i].shortCode);
                        break;
                    }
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
                if (_this.currentSelectedNode) {
                    params = params.append('treenode', _this.currentSelectedNode.code);
                    params = params.append('nodeid', _this.currentSelectedNode.id.toString());
                }
                _this.treeRequest.params = params;
                _this.reloadTree = true;
                setTimeout((/**
                 * @return {?}
                 */
                function () {
                    _this.reloadTree = false;
                }));
                _this.sidenav.close();
            }
            else {
                _this.sidenav.open();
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
                        _this.result = _this.selectednodes;
                        if (_this.isfromlookup) {
                            _this.isPanelOpen1 = false;
                        }
                        if (_this.result && _this.result.id > 0) {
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
                    // tslint:disable-next-line: prefer-for-of
                    for (var i = 0; i < _this.orghLevel.length; i++) {
                        /** @type {?} */
                        var l = _this.orghLevel[i];
                        if (defaultlevelCode.toLowerCase() === l.shortCode.toLowerCase()) {
                            _this.defaultOrghLevel = l.value;
                            break;
                        }
                    }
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
            _this.orghLevelSearch = 1009;
            _this.defaultOrghLevel = 1009;
            _this.state = { id: 0, shortCode: '', desc: '' };
            _this.effdatefilter = false;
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
                            _this.treeRequest.params = _this.treeRequest.params.set('defaultlevel', _this.orghLevel[i].shortCode);
                            _this.reloadTree = true;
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
                            _this.messageService.Error(_this.resource.branchselection);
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
        });
        _this.treeView = (/**
         * @return {?}
         */
        function () {
            _this.currentView = View.TREE;
            _this.defaultOrghLevelDisabled = false;
            _this.searchSpecificBranchDisabled = false;
            /** @type {?} */
            var params = new HttpParams();
            params = params.append('format', 'ux');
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
        });
        _this.gridView = (/**
         * @return {?}
         */
        function () {
            _this.currentView = View.GRID;
            _this.defaultOrghLevelDisabled = true;
            _this.searchSpecificBranchDisabled = true;
            /** @type {?} */
            var params = new HttpParams();
            params = params.set('format', 'list');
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
            // params = params.append('effdatefilter', this.effdatefilter.toString());
            _this.treeRequest.params = params;
        });
        _this.gridEventResponse = (/**
         * @param {?} ev
         * @return {?}
         */
        function (ev) {
            switch (ev.eventtype) {
                case EventType.CLICK:
                    if (_this.defaultOrghLevel === _this.allowedlevel) {
                        switch (_this.lookupType) {
                            case ELookupType.SINGLE:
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
                this.treeResultValue = val;
                if (val !== undefined) {
                    this.currentLevel = getNodeLevelName(this.orghLevel, val.code, 'code').label;
                }
                switch (this.lookupType) {
                    case ELookupType.SINGLE:
                        /** @type {?} */
                        var targetValue = { shortCode: '', desc: '', id: -1, table: '' };
                        if (val !== undefined && val.id >= 0) {
                            targetValue.id = val.id;
                            targetValue.desc = val.lastName;
                            targetValue.shortCode = val.code;
                        }
                        this.currentSelectedNode = val;
                        this.showSelected(targetValue, true);
                        break;
                    default:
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
        this.initializeParams();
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
    OrghlookupComponent.prototype.initializeParams = /**
     * @return {?}
     */
    function () {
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
        { type: Component, args: [{
                    selector: 'assureclaims-common-orghlookup',
                    template: "<assureclaims-common-baselookup [id]=\"gridId\" [lookuptype]=\"lookupType\" (lookupEvent)=\"lookupEvent($event)\" [customtoolbar]=\"true\" [defaulttoolbar]=\"false\" [custompanel]=\"true\" [mode]=\"mode\" [label]=\"label\" [key]=\"key\" [required]=\"required\" [(result)]=\"result\"\r\n    [gridmode]=\"gridMode\" [sourcerequest]=\"lisRequest\" [overridemodal]=\"true\" [resourcerequest]=\"resourceRequest\" [displayfn]=\"displayFn\" node=\"orgHierarchy\" [disabled]=\"disabled\" #appFoo>\r\n</assureclaims-common-baselookup>\r\n<assureclaims-common-dialog #activationdialog *ngIf=\"isPanelOpen1\" isCloseVisible=\"true\" (onCloseClick)=\"isPanelOpen1 = !isPanelOpen1\">\r\n    <div class=\"modal-content\" style=\"position: inherit;\">\r\n        <div class=\"modal-header\">\r\n            <assureclaims-common-label [text]=\"label\"></assureclaims-common-label>\r\n        </div>\r\n    </div>\r\n    <div class=\"modal-body\">\r\n        <div class=\"mb-2 mt-2 btnhieght\">\r\n            <assureclaims-common-button iconname=\"search\" (onclick)=\"search()\">\r\n            </assureclaims-common-button>\r\n            <assureclaims-common-button *ngIf=\"sidenav?.opened\" iconname=\"restore\" (onclick)=\"resetSearch()\">\r\n            </assureclaims-common-button>\r\n            <div class=\"float-md-right\">\r\n                <span class=\"mr-3 mb-2 d-inline-block float-md-left bdrRight\">\r\n          <assureclaims-common-button iconname=\"account_tree\" (onclick)=\"treeView()\">\r\n          </assureclaims-common-button>\r\n          <assureclaims-common-button iconname=\"view_module\" (onclick)=\"gridView()\">\r\n          </assureclaims-common-button>\r\n        </span>\r\n            </div>\r\n        </div>\r\n        <div>\r\n            <mat-drawer-container class=\"example-container\" [hasBackdrop]=\"true\">\r\n                <mat-drawer #drawer class=\"example-sidenav sidenavwidth\" mode=\"over\" (openedChange)=\"openedChange($event)\">\r\n                    <div class=\"container-fluid\">\r\n                        <div class=\"row mb-4\">\r\n                            <div class=\"col-12 mb-4\">\r\n                                <div class=\"card\">\r\n                                    <div class=\"card-body\">\r\n                                        <assureclaims-common-orghlookup-search [orghLevel]=\"orghLevel\" [(defaultOrghLevel)]=\"defaultOrghLevel\" [(searchSpecificBranch)]=\"searchSpecificBranch\" [(sChkFilter)]=\"effdatefilter\" [(orghLevelSearch)]=\"orghLevelSearch\" [(textSearch)]=\"textSearch\" [(orghCity)]=\"orghCity\"\r\n                                            [(state)]=\"state\" [resource]=\"resource\" [(orghZipCode)]=\"orghZipCode\" (searchClick)=\"searchClickFn($event)\" [searchSpecificBranchDisabled]=\"searchSpecificBranchDisabled\" [defaultOrghLevelDisabled]=\"defaultOrghLevelDisabled\">\r\n                                        </assureclaims-common-orghlookup-search>\r\n                                    </div>\r\n                                </div>\r\n                            </div>\r\n                        </div>\r\n                    </div>\r\n                </mat-drawer>\r\n                <div class=\"example-sidenav-content\">\r\n                    <!-- <div class=\"togglePnlColps\">\r\n            <div class=\"toggleSliderBtn\"><span (click)=\"drawer.toggle()\" title=\"Collapse\" class=\"toggleBtnBox ng-binding\"\r\n                role=\"button\" tabindex=\"0\">&lt;</span></div>\r\n          </div> -->\r\n                    <div *ngIf=\"currentView === ViewType.TREE\">\r\n                        <label class=\"spanNode\">{{currentLevel}}</label>\r\n                        <label class=\"spanNode\" style=\"color: red; float:right;\">{{errorText}}</label>\r\n                    </div>\r\n                    <assureclaims-common-org-tree *ngIf=\"currentView === ViewType.TREE\" [treerequest]=\"treeRequest\" [allowmultipleselection]=\"allowMultipleSelection\" (action)=\"actionChange($event)\" [topnode]=\"topNode\" [(result)]=\"treeresult\" [reload]=\"reloadTree\" [(treeData)]=\"treeData\"></assureclaims-common-org-tree>\r\n                    <assureclaims-common-grid *ngIf=\"currentView === ViewType.GRID\" [gridid]=\"id\" [paging]=\"true\" [resource]=\"resourceRequest\" (gridEvent)=\"gridEventResponse($event)\" [allowrowselection]=\"false\" rowselection=\"0\" node=\"orgHierarchy\" [gridrequest]=\"treeRequest\"\r\n                        [gridstaterequest]=\"gridStateRequest\" serversidefilter=\"false\">\r\n                    </assureclaims-common-grid>\r\n                </div>\r\n            </mat-drawer-container>\r\n        </div>\r\n    </div>\r\n</assureclaims-common-dialog>",
                    providers: [{
                            provide: NG_VALUE_ACCESSOR,
                            useExisting: forwardRef((/**
                             * @return {?}
                             */
                            function () { return OrghlookupComponent; })),
                            multi: true
                        }],
                    styles: [".toggleSliderBtn{height:75px;width:15px;color:#000;box-shadow:0 1px 1px 1px #bebebe;margin-top:50%;background:#fff;background:-webkit-gradient(linear,left top,right top,from(white),to(#f2f2f2));background:linear-gradient(to right,#fff 0,#f2f2f2 100%);border:1px solid #bebebe;border-left:0;border-top-right-radius:30px;border-bottom-right-radius:30px}.toggleBtnBox{cursor:pointer;display:inline-block;height:100%;padding:22px 0;width:100%;text-align:center;font-weight:bolder;font-family:cursive;font-size:20px}.togglePnlColps{width:1.2%;float:left;padding-top:calc(50vh - 84px)}.sidenavwidth{width:100%!important;height:50vh}::ng-deep.dialogContainer{overflow:unset;max-width:100%;min-width:0!important;width:100%;min-height:72px;box-shadow:rgba(0,0,0,.2) 0 1px 3px;padding:0;display:-webkit-box;display:flex;max-height:calc(100% - 96px);-webkit-box-orient:vertical;-webkit-box-direction:normal;flex-direction:column;position:relative;overflow-y:auto;border-radius:4px;color:rgba(0,0,0,.87);-webkit-transition:box-shadow .3s cubic-bezier(.4,0,.2,1);transition:box-shadow .3s cubic-bezier(.4,0,.2,1);background-color:var(--white)}dxc-select ::ng-deep{width:unset!important}#org-container{font-family:Arial;height:420px;border:2px dashed #aaa;border-radius:5px;overflow:auto;text-align:center}.node1{position:relative;right:10px}.node2{position:relative;right:4px}.orgchart{box-sizing:border-box;display:inline-block;min-height:202px;min-width:202px;-webkit-touch-callout:none;-webkit-user-select:none;-moz-user-select:none;-ms-user-select:none;user-select:none;background:#fff;border:1px dashed transparent;padding:0 6%}.orgchart>table:first-child{margin:20px auto}.orgchart table{border-spacing:0;border-collapse:separate}.orgchart td{text-align:center;vertical-align:top;padding:0}.orgchart .lines .downLine{border:1px dotted #005488;margin:0 auto;height:20px;width:2px;float:none}.orgchart .lines .rightLine{border-right:1px dotted #005488;float:none;border-radius:0}.orgchart .lines:nth-child(3) td{box-sizing:border-box;height:20px}.orgchart .lines .leftLine{border-left:1px dotted #005488;float:none;border-radius:0}.orgchart .lines .topLine{border-top:2px dotted #005488}.bdrRight{border-right:1px solid #005488}.orgchart .node .edge{font-size:15px;position:absolute;color:#776d6d;cursor:default;-webkit-transition:.2s;transition:.2s}.orgchart .node .verticalEdge{width:calc(100% - 10px);width:-moz-calc(100% - 10px);left:5px}.orgchart .node .bottomEdge{bottom:-4px}.search-popup{color:#333;border-radius:0 0 .3rem .3rem;box-shadow:0 .2rem .4rem .2rem rgba(0,0,0,.19);width:100%;position:absolute;left:0;top:50px;background:#fff;z-index:999;display:none;padding-left:50px!important;padding-right:50px!important}.search-popup .search-wrapper{max-width:1100px;margin:auto;position:relative;height:90px}.search-popup .search-heading{font-family:HelveticaNeue,Helvetica Neue,Helvetica,Arial,Lucida Grande,sans-serif;font-weight:700;font-size:20px;color:#333}.search-popup .search-header{display:none;-webkit-box-pack:center;justify-content:center;position:relative}.ek-global-navigation *{margin:0;padding:0}.search-popup .search-container{width:100%;box-sizing:border-box;padding-left:120px;padding-top:15px;display:-webkit-box;display:flex;-webkit-box-orient:horizontal;-webkit-box-direction:normal;flex-direction:row;line-height:normal}.search-popup .search-box{-webkit-box-flex:8.3;flex:8.3;position:relative;margin-right:16px}.search-popup .search-box__input{background:#fff;border:1px solid #666;border-radius:3px;width:100%;box-sizing:border-box;font-size:20px;color:#333;outline:0;box-shadow:inset 4px 4px 0 0 #f2f2f2;padding:25px 30px 10px 20px}.search-popup .search-box__label{font-family:HelveticaNeue,Helvetica Neue,Helvetica,Arial,Lucida Grande,sans-serif;font-weight:200;font-size:16px;color:#333;position:absolute;top:20px;left:20px}.search-popup .search-button{-webkit-box-flex:1.5;flex:1.5}.search-popup .search-button-input{font-family:HelveticaNeue,Helvetica Neue,Helvetica,Arial,Lucida Grande,sans-serif;background:#015488;border-radius:3px;padding:22px;width:100%;box-sizing:border-box;border:0;font-weight:700;font-size:14px;color:#fff}.search-popup .search-close-btn{position:absolute;top:30px;text-align:center;box-sizing:border-box;cursor:pointer;right:10px}@media only screen and (min-width:1023px){.ek-global-navigation__secondarymenu>ul>li a.search-selector-list-item-link{padding-bottom:15px;margin:auto 3px}}.search-popup .search-close-btn a{font-size:10px;text-decoration:none;padding:10px;opacity:1;color:#000;cursor:pointer}.ek-global-navigation__secondarymenu ul li a{font-family:HelveticaNeue,Helvetica Neue,Helvetica,Arial,Lucida Grande,sans-serif;color:#fff;text-decoration:none;padding:20px 10px;font-weight:700;font-size:14px;text-transform:uppercase;text-align:center;display:-webkit-box;display:flex;line-height:normal;height:100%;box-sizing:border-box;-webkit-box-align:center;align-items:center;position:relative}.search-popup .search-close-btn a>span{font-family:HelveticaNeue-Light,Helvetica Neue Light,Helvetica Neue,Helvetica,Arial,Lucida Grande,sans-serif;font-weight:200}.ek-global-navigation .sr-only{position:absolute;width:1px;height:1px;padding:0;margin:-1px;overflow:hidden;clip:rect(0,0,0,0);border:0}.btnhieght{height:38px}"]
                }] }
    ];
    /** @nocollapse */
    OrghlookupComponent.ctorParameters = function () { return [
        { type: OrghlookupService },
        { type: MessageService }
    ]; };
    OrghlookupComponent.propDecorators = {
        treeRequest: [{ type: Input, args: ['treerequest',] }],
        topNode: [{ type: Input, args: ['topnode',] }],
        label: [{ type: Input }],
        sidenav: [{ type: ViewChild, args: ['drawer', { static: false },] }],
        id: [{ type: Input, args: ['id',] }],
        lookupType: [{ type: Input, args: ['lookuptype',] }],
        allowMultipleSelection: [{ type: Input, args: ['allowmultipleselection',] }],
        mode: [{ type: Input, args: ['mode',] }],
        gridMode: [{ type: Input, args: ['gridmode',] }],
        key: [{ type: Input, args: ['key',] }],
        required: [{ type: Input, args: ['isrequired',] }],
        gridStateRequest: [{ type: Input }],
        resourceRequest: [{ type: Input, args: ['resourcerequest',] }],
        action: [{ type: Output }],
        disabled: [{ type: Input, args: ['disabled',] }],
        resultChange: [{ type: Output }],
        treeresultChange: [{ type: Output }],
        treeresult: [{ type: Input }],
        result: [{ type: Input }]
    };
    return OrghlookupComponent;
}(BaseComponent));
export { OrghlookupComponent };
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
    OrghlookupComponent.prototype.mode;
    /** @type {?} */
    OrghlookupComponent.prototype.gridMode;
    /** @type {?} */
    OrghlookupComponent.prototype.key;
    /** @type {?} */
    OrghlookupComponent.prototype.required;
    /** @type {?} */
    OrghlookupComponent.prototype.gridStateRequest;
    /** @type {?} */
    OrghlookupComponent.prototype.resourceRequest;
    /** @type {?} */
    OrghlookupComponent.prototype.action;
    /** @type {?} */
    OrghlookupComponent.prototype.disabled;
    /** @type {?} */
    OrghlookupComponent.prototype.resultChange;
    /** @type {?} */
    OrghlookupComponent.prototype.treeresultChange;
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoib3JnaGxvb2t1cC5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9hc3N1cmVjbGFpbXMtY29tbW9uLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvbG9va3VwL29yZ2hsb29rdXAvb3JnaGxvb2t1cC5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7O0FBQUEsT0FBTyxFQUFFLGNBQWMsRUFBRSxNQUFNLDZDQUE2QyxDQUFDO0FBQzdFLE9BQU8sRUFBRSxpQkFBaUIsRUFBRSxNQUFNLHNCQUFzQixDQUFDO0FBQ3pELE9BQU8sRUFBRSxTQUFTLEVBQUUsTUFBTSxtQ0FBbUMsQ0FBQztBQUc5RCxPQUFPLEVBQUUsVUFBVSxFQUFFLE1BQU0sc0JBQXNCLENBQUM7QUFFbEQsT0FBTyxFQUF3QixpQkFBaUIsRUFBRSxNQUFNLGdCQUFnQixDQUFDO0FBQ3pFLE9BQU8sRUFBRSxhQUFhLEVBQUUsTUFBTSx1QkFBdUIsQ0FBQztBQUN0RCxPQUFPLEVBQVksT0FBTyxFQUF1QixNQUFNLCtDQUErQyxDQUFDO0FBRXZHLE9BQU8sRUFBRSxTQUFTLEVBQVUsS0FBSyxFQUFFLFVBQVUsRUFBRSxNQUFNLEVBQUUsWUFBWSxFQUFFLFNBQVMsRUFBNEIsTUFBTSxlQUFlLENBQUM7QUFDaEksT0FBTyxFQUFFLFdBQVcsRUFBRSxJQUFJLEVBQUUsUUFBUSxFQUE0QixNQUFNLCtCQUErQixDQUFDO0FBQ3RHLE9BQU8sRUFBRSxVQUFVLEVBQUUsTUFBTSxtQkFBbUIsQ0FBQztBQUMvQyxPQUFPLEVBQUUsV0FBVyxFQUFFLE1BQU0saURBQWlELENBQUM7O0FBRTlFLElBQUssSUFBSTtJQUNQLElBQUksR0FBQTtJQUNKLElBQUksR0FBQTtFQUNMOzs7O0lBRUssU0FBUyxHQUFzQjtJQUNuQztRQUNFLFNBQVMsRUFBRSxHQUFHO1FBQ2QsS0FBSyxFQUFFLFFBQVE7UUFDZixLQUFLLEVBQUUsSUFBSTtLQUNaO0lBQ0Q7UUFDRSxTQUFTLEVBQUUsSUFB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S0FBSyxPQUFPO1lBRVYsMENBQTBDO1lBQzFDLEtBQUssSUFBSSxDQUFDLEdBQUcsQ0FBQyxFQUFFLENBQUMsR0FBRyxPQUFPLENBQUMsTUFBTSxFQUFFLENBQUMsRUFBRSxFQUFFOztvQkFDakMsR0FBRyxHQUFHLE9BQU8sQ0FBQyxDQUFDLENBQUM7Z0JBQ3RCLElBQUksR0FBRyxDQUFDLEtBQUssS0FBSyxLQUFLLEVBQUU7b0JBQ3ZCLEtBQUssR0FBRyxHQUFHLENBQUM7b0JBQ1osTUFBTTtpQkFDUDthQUNGO1FBQ0g7WUFDRSxNQUFNO0tBQ1Q7SUFDRCxPQUFPLEtBQUssQ0FBQztBQUNmLENBQUMiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBNZXNzYWdlU2VydmljZSB9IGZyb20gJy4vLi4vLi4vLi4vc2VydmljZXMvdG9hc3Rlci9tZXNzYWdlLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBPcmdobG9va3VwU2VydmljZSB9IGZyb20gJy4vb3JnaGxvb2t1cC5zZXJ2aWNlJztcclxuaW1wb3J0IHsgRXZlbnRUeXBlIH0gZnJvbSAnLi8uLi8uLi8uLi9tb2RlbHMvZ3JpZC9ncmlkLm1vZGVsJztcclxuaW1wb3J0IHsgQ29uZmlndXJhdGlvbnNldHVwU2VydmljZSB9IGZyb20gJy4vLi4vLi4vLi4vc2VydmljZXMvc3RhcnR1cC9jb25maWd1cmF0aW9uc2V0dXAuc2VydmljZSc7XHJcbmltcG9ydCB7IGJhc2VDb2Rlc1BhdGgsIFNlcnZpY2VSZXF1ZXN0IH0gZnJvbSAnLi8uLi8uLi8uLi9zZXJ2aWNlLXJlc291cmNlLmNvbnN0YW50JztcclxuaW1wb3J0IHsgSHR0cFBhcmFtcyB9IGZyb20gJ0Bhbmd1bGFyL2NvbW1vbi9odHRwJztcclxuaW1wb3J0IHsgSUNvZGVzIH0gZnJvbSAnLi8uLi8uLi8uLi9tb2RlbHMvbG9va3VwL2xvb2t1cC5tb2RlbCc7XHJcbmltcG9ydCB7IENvbnRyb2xWYWx1ZUFjY2Vzc29yLCBOR19WQUxVRV9BQ0NFU1NPUiB9IGZyb20gJ0Bhbmd1bGFyL2Zvcm1zJztcclxuaW1wb3J0IHsgQmFzZUNvbXBvbmVudCB9IGZyb20gJy4vLi4vLi4vYmFzZWNvbXBvbmVudCc7XHJcbmltcG9ydCB7IElSZXF1ZXN0LCBFQWN0aW9uLCBFTWV0aG9kLCBPcmdoRW50aXR5IH0gZnJvbSAnLi8uLi8uLi8uLi9tb2RlbHMvc3RhcnR1cC9jb25maWd1cmF0aW9uLm1vZGVsJztcclxuaW1wb3J0IHsgVHJlZU5vZGUgfSBmcm9tICcuLy4uLy4uL3RyZWUvdHJlZS5pbnRlcmZhY2UnO1xyXG5pbXBvcnQgeyBDb21wb25lbnQsIE9uSW5pdCwgSW5wdXQsIGZvcndhcmRSZWYsIE91dHB1dCwgRXZlbnRFbWl0dGVyLCBWaWV3Q2hpbGQsIE9uQ2hhbmdlcywgU2ltcGxlQ2hhbmdlcyB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBFTG9va3VwVHlwZSwgTW9kZSwgR3JpZE1vZGUsIEVVc2VyTG9va3VwT3B0aW9ucywgQ29kZSB9IGZyb20gJy4uLy4uLy4uL21vZGVscy9sb29rdXAvbG9va3VwJztcclxuaW1wb3J0IHsgTWF0U2lkZW5hdiB9IGZyb20gJ0Bhbmd1bGFyL21hdGVyaWFsJztcclxuaW1wb3J0IHsgU0VBUkNIRVZFTlQgfSBmcm9tICcuL29yZ2hsb29rdXAtc2VhcmNoL29yZ2hsb29rdXAtc2VhcmNoLmNvbXBvbmVudCc7XHJcblxyXG5lbnVtIFZpZXcge1xyXG4gIEdSSUQsXHJcbiAgVFJFRVxyXG59XHJcblxyXG5jb25zdCBvcmdoTGV2ZWw6IEFycmF5PE9yZ2hFbnRpdHk+ID0gW1xyXG4gIHtcclxuICAgIHNob3J0Q29kZTogJ0MnLFxyXG4gICAgbGFiZWw6ICdDbGllbnQnLFxyXG4gICAgdmFsdWU6IDEwMDVcclxuICB9LFxyXG4gIHtcclxuICAgIHNob3J0Q29kZTogJ0NPJyxcclxuICAgIGxhYmVsOiAnQ29tcGFueScsXHJcbiAgICB2YWx1ZTogMTAwNlxyXG4gIH0sXHJcbiAge1xyXG4gICAgc2hvcnRDb2RlOiAnTycsXHJcbiAgICBsYWJlbDogJ09wZXJhdGlvbicsXHJcbiAgICB2YWx1ZTogMTAwN1xyXG4gIH0sXHJcbiAge1xyXG4gICAgc2hvcnRDb2RlOiAnUicsXHJcbiAgICBsYWJlbDogJ1JlZ2lvbicsXHJcbiAgICB2YWx1ZTogMTAwOFxyXG4gIH0sXHJcbiAge1xyXG4gICAgc2hvcnRDb2RlOiAnRCcsXHJcbiAgICBsYWJlbDogJ0RpdmlzaW9uJyxcclxuICAgIHZhbHVlOiAxMDA5XHJcbiAgfSxcclxuICB7XHJcbiAgICBzaG9ydENvZGU6ICdMJyxcclxuICAgIGxhYmVsOiAnTG9jYXRpb24nLFxyXG4gICAgdmFsdWU6IDEwMTBcclxuICB9LFxyXG4gIHtcclxuICAgIHNob3J0Q29kZTogJ0YnLFxyXG4gICAgbGFiZWw6ICdGYWNpbGl0eScsXHJcbiAgICB2YWx1ZTogMTAxMVxyXG4gIH0sXHJcbiAge1xyXG4gICAgc2hvcnRDb2RlOiAnRFQnLFxyXG4gICAgbGFiZWw6ICdEZXBhcnRtZW50JyxcclxuICAgIHZhbHVlOiAxMDEyXHJcbiAgfVxyXG5dO1xyXG5cclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiAnYXNzdXJlY2xhaW1zLWNvbW1vbi1vcmdobG9va3VwJyxcclxuICB0ZW1wbGF0ZVVybDogJy4vb3JnaGxvb2t1cC5jb21wb25lbnQuaHRtbCcsXHJcbiAgc3R5bGVVcmxzOiBbJy4vb3JnaGxvb2t1cC5jb21wb25lbnQuc2NzcyddLFxyXG4gIHByb3ZpZGVyczogW3tcclxuICAgIHByb3ZpZGU6IE5HX1ZBTFVFX0FDQ0VTU09SLFxyXG4gICAgdXNlRXhpc3Rpbmc6IGZvcndhcmRSZWYoKCkgPT4gT3JnaGxvb2t1cENvbXBvbmVudCksXHJcbiAgICBtdWx0aTogdHJ1ZVxyXG4gIH1dXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBPcmdobG9va3VwQ29tcG9uZW50IGV4dGVuZHMgQmFzZUNvbXBvbmVudFxyXG4gIGltcGxlbWVudHMgQ29udHJvbFZhbHVlQWNjZXNzb3IsIE9uSW5pdCwgT25DaGFuZ2VzIHtcclxuXHJcblxyXG4gIEBJbnB1dCgndHJlZXJlcXVlc3QnKSB0cmVlUmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgQElucHV0KCd0b3Bub2RlJykgdG9wTm9kZSA9IG5ldyBBcnJheTxUcmVlTm9kZT4oKTtcclxuICBASW5wdXQoKSBsYWJlbCA9ICdPcmdoIExvb2t1cCBUZXh0JztcclxuICBAVmlld0NoaWxkKCdkcmF3ZXInLCB7IHN0YXRpYzogZmFsc2UgfSkgc2lkZW5hdjogTWF0U2lkZW5hdjtcclxuICBASW5wdXQoJ2lkJykgaWQ6IHN0cmluZztcclxuICBASW5wdXQoJ2xvb2t1cHR5cGUnKSBsb29rdXBUeXBlOiBFTG9va3VwVHlwZSA9IEVMb29rdXBUeXBlLlNJTkdMRTtcclxuICBASW5wdXQoJ2FsbG93bXVsdGlwbGVzZWxlY3Rpb24nKSBhbGxvd011bHRpcGxlU2VsZWN0aW9uID0gdGhpcy5sb29rdXBUeXBlID09PSBFTG9va3VwVHlwZS5TSU5HTEUgPyBmYWxzZSA6IHRydWU7XHJcblxyXG4gIEBJbnB1dCgnbW9kZScpIG1vZGU6IE1vZGUgPSBNb2RlLkdSSUQ7XHJcbiAgQElucHV0KCdncmlkbW9kZScpIGdyaWRNb2RlOiBHcmlkTW9kZSA9IEdyaWRNb2RlLk1PREFsO1xyXG4gIEBJbnB1dCgna2V5Jykga2V5OiBzdHJpbmc7XHJcbiAgQElucHV0KCdpc3JlcXVpcmVkJykgcmVxdWlyZWQ6IGJvb2xlYW47XHJcbiAgQElucHV0KCkgZ3JpZFN0YXRlUmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgQElucHV0KCdyZXNvdXJjZXJlcXVlc3QnKSByZXNvdXJjZVJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIEBPdXRwdXQoKSBhY3Rpb24gPSBuZXcgRXZlbnRFbWl0dGVyPEVBY3Rpb24+KCk7XHJcbiAgQElucHV0KCdkaXNhYmxlZCcpIGRpc2FibGVkOiBmYWxzZTtcclxuICBAT3V0cHV0KClcclxuICByZXN1bHRDaGFuZ2U6IEV2ZW50RW1pdHRlcjxDb2RlIHwgQXJyYXk8Q29kZT4+ID0gbmV3IEV2ZW50RW1pdHRlcjxDb2RlIHwgQXJyYXk8Q29kZT4+KCk7XHJcblxyXG4gIEBPdXRwdXQoKVxyXG4gIHRyZWVyZXN1bHRDaGFuZ2U6IEV2ZW50RW1pdHRlcjxUcmVlTm9kZSB8IEFycmF5PFRyZWVOb2RlPj4gPSBuZXcgRXZlbnRFbWl0dGVyPFRyZWVOb2RlIHwgQXJyYXk8VHJlZU5vZGU+PigpO1xyXG5cclxuXHJcbiAgQElucHV0KClcclxuICBnZXQgdHJlZXJlc3VsdCgpIHtcclxuICAgIHJldHVybiB0aGlzLnRyZWVSZXN1bHRWYWx1ZTtcclxuICB9XHJcblxyXG4gIHNldCB0cmVlcmVzdWx0KHZhbDogVHJlZU5vZGUpIHtcclxuICAgIGlmICh2YWwgIT09IHVuZGVmaW5lZCkge1xyXG4gICAgICB0aGlzLnRyZWVSZXN1bHRWYWx1ZSA9IHZhbDtcclxuICAgICAgaWYgKHZhbCAhPT0gdW5kZWZpbmVkKSB7XHJcbiAgICAgICAgdGhpcy5jdXJyZW50TGV2ZWwgPSBnZXROb2RlTGV2ZWxOYW1lKHRoaXMub3JnaExldmVsLCB2YWwuY29kZSwgJ2NvZGUnKS5sYWJlbDtcclxuICAgICAgfVxyXG4gICAgICBzd2l0Y2ggKHRoaXMubG9va3VwVHlwZSkge1xyXG4gICAgICAgIGNhc2UgRUxvb2t1cFR5cGUuU0lOR0xFOlxyXG4gICAgICAgICAgbGV0IHRhcmdldFZhbHVlOiBDb2RlID0geyBzaG9ydENvZGU6ICcnLCBkZXNjOiAnJywgaWQ6IC0xLCB0YWJsZTogJycgfTtcclxuICAgICAgICAgIGlmICh2YWwgIT09IHVuZGVmaW5lZCAmJiB2YWwuaWQgPj0gMCkge1xyXG4gICAgICAgICAgICB0YXJnZXRWYWx1ZS5pZCA9IHZhbC5pZDtcclxuICAgICAgICAgICAgdGFyZ2V0VmFsdWUuZGVzYyA9IHZhbC5sYXN0TmFtZTtcclxuICAgICAgICAgICAgdGFyZ2V0VmFsdWUuc2hvcnRDb2RlID0gdmFsLmNvZGU7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICB0aGlzLmN1cnJlbnRTZWxlY3RlZE5vZGUgPSB2YWw7XHJcbiAgICAgICAgICB0aGlzLnNob3dTZWxlY3RlZCh0YXJnZXRWYWx1ZSwgdHJ1ZSk7XHJcbiAgICAgICAgICBicmVhaztcclxuICAgICAgICBkZWZhdWx0OlxyXG4gICAgICAgICAgYnJlYWs7XHJcbiAgICAgIH1cclxuICAgIH1cclxuICB9XHJcblxyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IHJlc3VsdCgpIHtcclxuICAgIHJldHVybiB0aGlzLnJlc3VsdFZhbHVlO1xyXG4gIH1cclxuXHJcbiAgc2V0IHJlc3VsdCh2YWwpIHtcclxuICAgIHRoaXMucmVzdWx0VmFsdWUgPSB2YWw7XHJcbiAgICB0aGlzLnJlc3VsdENoYW5nZS5lbWl0KHRoaXMucmVzdWx0VmFsdWUpO1xyXG4gICAgLy8gdGhpcy5yZWdpc3Rlck9uQ2hhbmdlRm4odGhpcy5yZXN1bHRWYWx1ZSk7XHJcbiAgfVxyXG5cclxuICBzZWFyY2hTcGVjaWZpY0JyYW5jaERpc2FibGVkID0gZmFsc2U7XHJcbiAgZGVmYXVsdE9yZ2hMZXZlbERpc2FibGVkID0gZmFsc2U7XHJcbiAgc2VsZWN0ZWRub2RlczogQXJyYXk8Q29kZT4gfCBDb2RlO1xyXG4gIGN1cnJlbnRTZWxlY3RlZE5vZGU6IFRyZWVOb2RlO1xyXG4gIGN1cnJlbnRMZXZlbDogc3RyaW5nO1xyXG4gIHJlbG9hZFRyZWUgPSBmYWxzZTtcclxuICBpc1BhbmVsT3BlbjEgPSBmYWxzZTtcclxuICByZXNvdXJjZTogeyBba2V5OiBzdHJpbmddOiBzdHJpbmcgfTtcclxuICBWaWV3VHlwZSA9IFZpZXc7XHJcbiAgY3VycmVudFZpZXcgPSBWaWV3LlRSRUU7XHJcbiAgcmVzdWx0VmFsdWU7XHJcbiAgdHJlZVJlc3VsdFZhbHVlO1xyXG4gIHNlbGVjdGVkSW5kZXg6IG51bWJlciA9IDA7XHJcbiAgbGlzUmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgcGFyYW1zID0gbmV3IEh0dHBQYXJhbXMoKTtcclxuICBvcmdoTGV2ZWwgPSBvcmdoTGV2ZWw7XHJcbiAgZ3JpZElkID0gJyc7XHJcbiAgZGVmYXVsdE9yZ2hMZXZlbCA9IDg7XHJcbiAgaXNmcm9tbG9va3VwID0gdHJ1ZTtcclxuICBzZWFyY2hTcGVjaWZpY0JyYW5jaCA9IGZhbHNlO1xyXG4gIGVmZmRhdGVmaWx0ZXIgPSBmYWxzZTtcclxuICBvcmdoTGV2ZWxTZWFyY2ggPSAxMDA1O1xyXG4gIHRleHRTZWFyY2ggPSAnJztcclxuICBvcmdoQ2l0eSA9ICcnO1xyXG4gIHN0YXRlOiBJQ29kZXM7XHJcbiAgb3JnaFppcENvZGUgPSAnJztcclxuICBhbGxvd2VkbGV2ZWwgPSA4O1xyXG4gIHJlZ2lzdGVyT25DaGFuZ2VGbiA9ICh2YWx1ZSkgPT4geyB0aGlzLnJlc3VsdCA9IHZhbHVlOyB9O1xyXG4gIHJlZ2lzdGVyT25Ub3VjaEZuID0gKCkgPT4geyB9O1xyXG4gIHRyZWVEYXRhOiBhbnk7XHJcbiAgZXJyb3JUZXh0ID0gJyc7XHJcblxyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgaGVscGVyOiBPcmdobG9va3VwU2VydmljZSwgcHJpdmF0ZSBtZXNzYWdlU2VydmljZTogTWVzc2FnZVNlcnZpY2UpIHtcclxuICAgIHN1cGVyKCk7XHJcbiAgfVxyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICAgIHRoaXMuaW5pdGlhbGl6ZVBhcmFtcygpO1xyXG4gIH1cclxuXHJcbiAgbmdPbkNoYW5nZXMoY2hhbmdlczogU2ltcGxlQ2hhbmdlcykge1xyXG5cclxuICB9XHJcblxyXG4gIGluaXRpYWxpemVQYXJhbXMoKSB7XHJcbiAgICBjb25zdCBkZWZhdWx0bGV2ZWxDb2RlID0gdGhpcy50cmVlUmVxdWVzdC5wYXJhbXMuZ2V0KCdkZWZhdWx0bGV2ZWwnKSAhPT0gbnVsbCA/XHJcbiAgICAgIHRoaXMudHJlZVJlcXVlc3QucGFyYW1zLmdldCgnZGVmYXVsdGxldmVsJykgOiAnJztcclxuXHJcbiAgICAvLyB0c2xpbnQ6ZGlzYWJsZS1uZXh0LWxpbmU6IHByZWZlci1mb3Itb2ZcclxuICAgIGZvciAobGV0IGkgPSAwOyBpIDwgdGhpcy5vcmdoTGV2ZWwubGVuZ3RoOyBpKyspIHtcclxuICAgICAgY29uc3QgbCA9IHRoaXMub3JnaExldmVsW2ldO1xyXG4gICAgICBpZiAoZGVmYXVsdGxldmVsQ29kZS50b0xvd2VyQ2FzZSgpID09PSBsLnNob3J0Q29kZS50b0xvd2VyQ2FzZSgpKSB7XHJcbiAgICAgICAgdGhpcy5kZWZhdWx0T3JnaExldmVsID0gbC52YWx1ZTtcclxuICAgICAgICBicmVhaztcclxuICAgICAgfVxyXG4gICAgfVxyXG5cclxuXHJcbiAgICBjb25zdCBhbGxvd2VkbGV2ZWxDb2RlID0gdGhpcy50cmVlUmVxdWVzdC5wYXJhbXMuZ2V0KCdhbGxvd2VkbGV2ZWwnKSAhPT0gbnVsbCA/XHJcbiAgICAgIHRoaXMudHJlZVJlcXVlc3QucGFyYW1zLmdldCgnYWxsb3dlZGxldmVsJykgOiAnRFQnO1xyXG4gICAgLy8gdHNsaW50OmRpc2FibGUtbmV4dC1saW5lOiBwcmVmZXItZm9yLW9mXHJcbiAgICBmb3IgKGxldCBpID0gMDsgaSA8IHRoaXMub3JnaExldmVsLmxlbmd0aDsgaSsrKSB7XHJcbiAgICAgIGNvbnN0IGwgPSB0aGlzLm9yZ2hMZXZlbFtpXTtcclxuICAgICAgaWYgKGFsbG93ZWRsZXZlbENvZGUudG9Mb3dlckNhc2UoKSA9PT0gbC5zaG9ydENvZGUudG9Mb3dlckNhc2UoKSkge1xyXG4gICAgICAgIHRoaXMuYWxsb3dlZGxldmVsID0gbC52YWx1ZTtcclxuICAgICAgfVxyXG4gICAgfVxyXG5cclxuICAgIHRoaXMuaXNmcm9tbG9va3VwID0gdGhpcy50cmVlUmVxdWVzdC5wYXJhbXMuZ2V0KCdpc2Zyb21sb29rdXAnKSAhPT0gbnVsbCA/XHJcbiAgICAgIHRoaXMudHJlZVJlcXVlc3QucGFyYW1zLmdldCgnaXNmcm9tbG9va3VwJykgYXMgdW5rbm93biBhcyBib29sZWFuIDogdHJ1ZTtcclxuXHJcbiAgICB0aGlzLmVmZmRhdGVmaWx0ZXIgPSB0aGlzLnRyZWVSZXF1ZXN0LnBhcmFtcy5nZXQoJ2VmZmRhdGVmaWx0ZXInKSAhPT0gbnVsbCA/XHJcbiAgICAgIHRoaXMudHJlZVJlcXVlc3QucGFyYW1zLmdldCgnZWZmZGF0ZWZpbHRlcicpIGFzIHVua25vd24gYXMgYm9vbGVhbiA6IGZhbHNlO1xyXG4gICAgdGhpcy5saXNSZXF1ZXN0ID0gT2JqZWN0LmFzc2lnbih7fSwgdGhpcy50cmVlUmVxdWVzdCk7XHJcbiAgICB0aGlzLmxpc1JlcXVlc3QucGFyYW1zID0gdGhpcy5saXNSZXF1ZXN0LnBhcmFtcy5zZXQoJ2Zvcm1hdCcsICdsaXN0Jyk7XHJcbiAgfVxyXG5cclxuICByZXNldCA9ICgpID0+IHtcclxuXHJcbiAgfVxyXG5cclxuICBsb29rdXBFdmVudCA9ICh2YWx1ZSkgPT4ge1xyXG4gICAgc3dpdGNoICh2YWx1ZSkge1xyXG4gICAgICBjYXNlIEVBY3Rpb24uQVVUT0NPTVBMRVRFSU5JVDpcclxuICAgICAgICBicmVhaztcclxuICAgICAgY2FzZSBFQWN0aW9uLlBBTkVMT1BFTjpcclxuICAgICAgICB0aGlzLnRyZWVWaWV3KCk7XHJcbiAgICAgICAgdGhpcy5yZXNldFNlYXJjaCgpO1xyXG4gICAgICAgIHRoaXMuaGVscGVyLm11bHRpTGluZ3VhbFJlc291cmNlKHRoaXMucmVzb3VyY2VSZXF1ZXN0KS5zdWJzY3JpYmUoKHJlc3BvbnNlKSA9PiB7XHJcbiAgICAgICAgICB0aGlzLnJlc291cmNlID0gcmVzcG9uc2UuX2VtYmVkZGVkLnBhZ2VSZXNvdXJjZXM7XHJcbiAgICAgICAgfSk7XHJcbiAgICAgICAgdGhpcy5pc1BhbmVsT3BlbjEgPSB0cnVlO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBjYXNlIEVBY3Rpb24uUkVNT1ZFOlxyXG4gICAgICAgIGlmICh0aGlzLmxvb2t1cFR5cGUgPT09IEVMb29rdXBUeXBlLlNJTkdMRSkge1xyXG4gICAgICAgICAgdGhpcy5yZXN1bHQgPSB7IHNob3J0Q29kZTogJycsIGlkOiAwLCBkZXNjOiAnJyB9IGFzIENvZGU7XHJcbiAgICAgICAgICB0aGlzLnJlZ2lzdGVyT25DaGFuZ2VGbih0aGlzLnJlc3VsdCk7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBkZWZhdWx0OlxyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgb3BlbmVkQ2hhbmdlID0gKGV2ZW50KSA9PiB7XHJcbiAgfVxyXG5cclxuICB3cml0ZVZhbHVlKHZhbDogYW55KTogdm9pZCB7XHJcbiAgICBpZiAodmFsKSB7XHJcbiAgICAgIHRoaXMucmVzdWx0VmFsdWUgPSB2YWw7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLnJlc3VsdFZhbHVlID0gdGhpcy5sb29rdXBUeXBlID09PSBFTG9va3VwVHlwZS5NVUxUSSA/IFtdIDoge307XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICByZWdpc3Rlck9uQ2hhbmdlKGZuOiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMucmVnaXN0ZXJPbkNoYW5nZUZuID0gZm47XHJcbiAgfVxyXG5cclxuICByZWdpc3Rlck9uVG91Y2hlZChmbjogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLnJlZ2lzdGVyT25Ub3VjaEZuID0gZm47XHJcbiAgfVxyXG5cclxuICBkaXNwbGF5Rm4gPSAoY29kZTogYW55KSA9PiB7XHJcbiAgICBpZiAoY29kZSAmJiAoY29kZS5zaG9ydENvZGUgfHwgY29kZS5kZXNjKSkge1xyXG4gICAgICByZXR1cm4gY29kZS5zaG9ydENvZGUgKyAnICcgKyBjb2RlLmRlc2M7XHJcbiAgICB9IGVsc2UgaWYgKGNvZGUgJiYgY29kZS5uYW1lKSB7XHJcbiAgICAgIHJldHVybiBjb2RlLm5hbWU7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICByZXR1cm4gJyc7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBzZWFyY2ggPSAoKSA9PiB7XHJcbiAgICBpZiAodGhpcy5zaWRlbmF2Lm9wZW5lZCkge1xyXG4gICAgICBsZXQgcGFyYW1zID0gbmV3IEh0dHBQYXJhbXMoKTtcclxuICAgICAgcGFyYW1zID0gcGFyYW1zLmFwcGVuZCgnZm9ybWF0JywgdGhpcy5jdXJyZW50VmlldyA9PT0gVmlldy5UUkVFID8gJ3RyZWUnIDogJ2xpc3QnKTtcclxuICAgICAgLy9TdGFydCBOb3QgcmVxdWlyZWQgd2hpbGUgc2VhcmNoXHJcbiAgICAgIHBhcmFtcyA9IHBhcmFtcy5hcHBlbmQoJ2RlZmF1bHRsZXZlbCcsICdEVCcpO1xyXG4gICAgICAvL0VuZCBOb3QgcmVxdWlyZWQgd2hpbGUgc2VhcmNoXHJcbiAgICAgIHBhcmFtcyA9IHBhcmFtcy5hcHBlbmQoJ3NlYXJjaGxldmVsJywgZ2V0Tm9kZUxldmVsTmFtZSh0aGlzLm9yZ2hMZXZlbCwgdGhpcy5vcmdoTGV2ZWxTZWFyY2gsICdsZXZlbCcpLnNob3J0Q29kZSk7XHJcbiAgICAgIHBhcmFtcyA9IHBhcmFtcy5hcHBlbmQoJ2NpdHluYW1lJywgdGhpcy5vcmdoQ2l0eSk7XHJcbiAgICAgIHBhcmFtcyA9IHBhcmFtcy5hcHBlbmQoJ3ppcGNvZGUnLCB0aGlzLm9yZ2haaXBDb2RlKTtcclxuICAgICAgcGFyYW1zID0gcGFyYW1zLmFwcGVuZCgnc2VhcmNobG9va3VwJywgdGhpcy50ZXh0U2VhcmNoKTtcclxuICAgICAgcGFyYW1zID0gcGFyYW1zLmFwcGVuZCgnc3RhdGVpZCcsICh0aGlzLnN0YXRlICE9PSB1bmRlZmluZWQgJiYgdGhpcy5zdGF0ZS5pZCA+PSAwKSA/XHJcbiAgICAgICAgdGhpcy5zdGF0ZS5pZC50b1N0cmluZygpIDogJzAnKTtcclxuICAgICAgLy9TdGFydCBOb3QgcmVxdWlyZWQgd2hpbGUgc2VhcmNoXHJcbiAgICAgIGZvciAobGV0IGkgPSAwOyBpIDwgdGhpcy5vcmdoTGV2ZWwubGVuZ3RoOyBpKyspIHtcclxuICAgICAgICBpZiAodGhpcy5kZWZhdWx0T3JnaExldmVsID09PSB0aGlzLm9yZ2hMZXZlbFtpXS52YWx1ZSkge1xyXG4gICAgICAgICAgcGFyYW1zID0gcGFyYW1zLnNldCgnZGVmYXVsdGxldmVsJywgdGhpcy5vcmdoTGV2ZWxbaV0uc2hvcnRDb2RlKTtcclxuICAgICAgICAgIGJyZWFrO1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgICBwYXJhbXMgPSBwYXJhbXMuYXBwZW5kKCdhbGxvd2VkbGV2ZWwnLCAnRFQnKTtcclxuICAgICAgZm9yIChsZXQgaSA9IDA7IGkgPCB0aGlzLm9yZ2hMZXZlbC5sZW5ndGg7IGkrKykge1xyXG4gICAgICAgIGlmICh0aGlzLmFsbG93ZWRsZXZlbCA9PT0gdGhpcy5vcmdoTGV2ZWxbaV0udmFsdWUpIHtcclxuICAgICAgICAgIHBhcmFtcyA9IHBhcmFtcy5zZXQoJ2FsbG93ZWRsZXZlbCcsIHRoaXMub3JnaExldmVsW2ldLnNob3J0Q29kZSk7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICAgIC8vRW5kIE5vdCByZXF1aXJlZCB3aGlsZSBzZWFyY2hcclxuICAgICAgcGFyYW1zID0gcGFyYW1zLmFwcGVuZCgnaXNmcm9tbG9va3VwJywgdGhpcy5pc2Zyb21sb29rdXAudG9TdHJpbmcoKSk7XHJcbiAgICAgIHBhcmFtcyA9IHBhcmFtcy5hcHBlbmQoJ2VmZmRhdGVmaWx0ZXInLCB0aGlzLmVmZmRhdGVmaWx0ZXIudG9TdHJpbmcoKSk7XHJcbiAgICAgIGlmICh0aGlzLmN1cnJlbnRTZWxlY3RlZE5vZGUpIHtcclxuICAgICAgICBwYXJhbXMgPSBwYXJhbXMuYXBwZW5kKCd0cmVlbm9kZScsIHRoaXMuY3VycmVudFNlbGVjdGVkTm9kZS5jb2RlKTtcclxuICAgICAgICBwYXJhbXMgPSBwYXJhbXMuYXBwZW5kKCdub2RlaWQnLCB0aGlzLmN1cnJlbnRTZWxlY3RlZE5vZGUuaWQudG9TdHJpbmcoKSk7XHJcbiAgICAgIH1cclxuICAgICAgdGhpcy50cmVlUmVxdWVzdC5wYXJhbXMgPSBwYXJhbXM7XHJcbiAgICAgIHRoaXMucmVsb2FkVHJlZSA9IHRydWU7XHJcbiAgICAgIHNldFRpbWVvdXQoKCkgPT4ge1xyXG4gICAgICAgIHRoaXMucmVsb2FkVHJlZSA9IGZhbHNlO1xyXG4gICAgICB9KTtcclxuICAgICAgdGhpcy5zaWRlbmF2LmNsb3NlKCk7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLnNpZGVuYXYub3BlbigpO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgYWN0aW9uQ2hhbmdlID0gKGV2ZW50OiBFQWN0aW9uKSA9PiB7XHJcbiAgICBzd2l0Y2ggKGV2ZW50KSB7XHJcbiAgICAgIGNhc2UgRUFjdGlvbi5TRUxFQ1Q6XHJcblxyXG4gICAgICAgIGlmIChnZXROb2RlTGV2ZWxOYW1lKHRoaXMub3JnaExldmVsLCB0aGlzLmN1cnJlbnRTZWxlY3RlZE5vZGUuY29kZSwgJ2NvZGUnKS52YWx1ZSA9PT0gdGhpcy5hbGxvd2VkbGV2ZWwpIHtcclxuICAgICAgICAgIHRoaXMucmVzdWx0ID0gdGhpcy5zZWxlY3RlZG5vZGVzO1xyXG4gICAgICAgICAgaWYgKHRoaXMuaXNmcm9tbG9va3VwKSB7IHRoaXMuaXNQYW5lbE9wZW4xID0gZmFsc2U7IH1cclxuXHJcbiAgICAgICAgICBpZiAodGhpcy5yZXN1bHQgJiYgdGhpcy5yZXN1bHQuaWQgPiAwKSB7XHJcbiAgICAgICAgICAgIHRoaXMucmVnaXN0ZXJPbkNoYW5nZUZuKHRoaXMucmVzdWx0KTtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGNhc2UgRUFjdGlvbi5SRU1PVkU6XHJcbiAgICAgICAgdGhpcy5yZWdpc3Rlck9uQ2hhbmdlRm4odGhpcy5yZXN1bHQpO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBjYXNlIEVBY3Rpb24uT05SRUFEWTpcclxuICAgICAgICBjb25zdCB0cmVlUmVzcG9uc2UgPSB0aGlzLnRyZWVEYXRhO1xyXG4gICAgICAgIGNvbnN0IGRlZmF1bHRsZXZlbENvZGUgPSB0cmVlUmVzcG9uc2VbJ3NlbGVjdGVkbGV2ZWwnXTtcclxuICAgICAgICB0aGlzLmVycm9yVGV4dCA9IHRyZWVSZXNwb25zZVsnZXJyb3JUZXh0J107XHJcblxyXG4gICAgICAgIC8vIHRzbGludDpkaXNhYmxlLW5leHQtbGluZTogcHJlZmVyLWZvci1vZlxyXG4gICAgICAgIGZvciAobGV0IGkgPSAwOyBpIDwgdGhpcy5vcmdoTGV2ZWwubGVuZ3RoOyBpKyspIHtcclxuICAgICAgICAgIGNvbnN0IGwgPSB0aGlzLm9yZ2hMZXZlbFtpXTtcclxuICAgICAgICAgIGlmIChkZWZhdWx0bGV2ZWxDb2RlLnRvTG93ZXJDYXNlKCkgPT09IGwuc2hvcnRDb2RlLnRvTG93ZXJDYXNlKCkpIHtcclxuICAgICAgICAgICAgdGhpcy5kZWZhdWx0T3JnaExldmVsID0gbC52YWx1ZTtcclxuICAgICAgICAgICAgYnJlYWs7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBkZWZhdWx0OlxyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgfVxyXG4gICAgdGhpcy5hY3Rpb24uZW1pdChldmVudCk7XHJcbiAgfVxyXG5cclxuICByZXNldFNlYXJjaCA9ICgpID0+IHtcclxuICAgIHRoaXMub3JnaENpdHkgPSAnJztcclxuICAgIHRoaXMub3JnaFppcENvZGUgPSAnJztcclxuICAgIHRoaXMudGV4dFNlYXJjaCA9ICcnO1xyXG4gICAgdGhpcy5vcmdoTGV2ZWxTZWFyY2ggPSAxMDA5O1xyXG4gICAgdGhpcy5kZWZhdWx0T3JnaExldmVsID0gMTAwOTtcclxuICAgIHRoaXMuc3RhdGUgPSB7IGlkOiAwLCBzaG9ydENvZGU6ICcnLCBkZXNjOiAnJyB9O1xyXG4gICAgdGhpcy5lZmZkYXRlZmlsdGVyID0gZmFsc2U7XHJcbiAgfVxyXG4gIHNlYXJjaENsaWNrRm4gPSAoZXZlbnQpID0+IHtcclxuICAgIHN3aXRjaCAoZXZlbnQpIHtcclxuICAgICAgY2FzZSBTRUFSQ0hFVkVOVC5ERUZBVUxUTEVWRWw6XHJcbiAgICAgICAgLy8gdHNsaW50OmRpc2FibGUtbmV4dC1saW5lOiBwcmVmZXItZm9yLW9mXHJcbiAgICAgICAgZm9yIChsZXQgaSA9IDA7IGkgPCB0aGlzLm9yZ2hMZXZlbC5sZW5ndGg7IGkrKykge1xyXG4gICAgICAgICAgY29uc3QgY3VycmVudExldmVsID0gdGhpcy5vcmdoTGV2ZWxbaV0udmFsdWU7XHJcbiAgICAgICAgICBpZiAoY3VycmVudExldmVsID09PSB0aGlzLmRlZmF1bHRPcmdoTGV2ZWwpIHtcclxuICAgICAgICAgICAgdGhpcy50cmVlUmVxdWVzdC5wYXJhbXMgPSB0aGlzLnRyZWVSZXF1ZXN0LnBhcmFtcy5zZXQoJ2RlZmF1bHRsZXZlbCcsIHRoaXMub3JnaExldmVsW2ldLnNob3J0Q29kZSk7XHJcbiAgICAgICAgICAgIHRoaXMucmVsb2FkVHJlZSA9IHRydWU7XHJcbiAgICAgICAgICAgIHNldFRpbWVvdXQoKCkgPT4ge1xyXG4gICAgICAgICAgICAgIHRoaXMucmVsb2FkVHJlZSA9IGZhbHNlO1xyXG4gICAgICAgICAgICB9KTtcclxuICAgICAgICAgICAgdGhpcy5zaWRlbmF2LmNsb3NlKCk7XHJcbiAgICAgICAgICAgIGJyZWFrO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuICAgICAgICBicmVhaztcclxuICAgICAgY2FzZSBTRUFSQ0hFVkVOVC5TUEVDSUZJQ0JSQU5DSDpcclxuICAgICAgICBpZiAodGhpcy5zZWFyY2hTcGVjaWZpY0JyYW5jaCkge1xyXG4gICAgICAgICAgaWYgKHRoaXMuY3VycmVudFNlbGVjdGVkTm9kZSAhPT0gdW5kZWZpbmVkICYmIHRoaXMuY3VycmVudFNlbGVjdGVkTm9kZS5pZCA+IDApIHtcclxuICAgICAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgICAgIHRoaXMubWVzc2FnZVNlcnZpY2UuRXJyb3IodGhpcy5yZXNvdXJjZS5icmFuY2hzZWxlY3Rpb24pO1xyXG4gICAgICAgICAgICBzZXRUaW1lb3V0KCgpID0+IHtcclxuICAgICAgICAgICAgICB0aGlzLnNlYXJjaFNwZWNpZmljQnJhbmNoID0gZmFsc2U7XHJcbiAgICAgICAgICAgIH0sIDApO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuICAgICAgICBicmVhaztcclxuICAgICAgZGVmYXVsdDpcclxuICAgICAgICBicmVhaztcclxuICAgIH1cclxuICB9XHJcblxyXG4gIHRyZWVWaWV3ID0gKCkgPT4ge1xyXG4gICAgdGhpcy5jdXJyZW50VmlldyA9IFZpZXcuVFJFRTtcclxuICAgIHRoaXMuZGVmYXVsdE9yZ2hMZXZlbERpc2FibGVkID0gZmFsc2U7XHJcbiAgICB0aGlzLnNlYXJjaFNwZWNpZmljQnJhbmNoRGlzYWJsZWQgPSBmYWxzZTtcclxuICAgIGxldCBwYXJhbXMgPSBuZXcgSHR0cFBhcmFtcygpO1xyXG4gICAgcGFyYW1zID0gcGFyYW1zLmFwcGVuZCgnZm9ybWF0JywgJ3V4Jyk7XHJcblxyXG4gICAgLy8gdHNsaW50OmRpc2FibGUtbmV4dC1saW5lOiBwcmVmZXItZm9yLW9mXHJcbiAgICBmb3IgKGxldCBpID0gMDsgaSA8IHRoaXMub3JnaExldmVsLmxlbmd0aDsgaSsrKSB7XHJcbiAgICAgIGlmICh0aGlzLmRlZmF1bHRPcmdoTGV2ZWwgPT09IHRoaXMub3JnaExldmVsW2ldLnZhbHVlKSB7XHJcbiAgICAgICAgcGFyYW1zID0gcGFyYW1zLnNldCgnZGVmYXVsdGxldmVsJywgdGhpcy5vcmdoTGV2ZWxbaV0uc2hvcnRDb2RlKTtcclxuICAgICAgICBicmVhaztcclxuICAgICAgfVxyXG4gICAgfVxyXG5cclxuICAgIC8vIHRzbGludDpkaXNhYmxlLW5leHQtbGluZTogcHJlZmVyLWZvci1vZlxyXG4gICAgZm9yIChsZXQgaSA9IDA7IGkgPCB0aGlzLm9yZ2hMZXZlbC5sZW5ndGg7IGkrKykge1xyXG4gICAgICBpZiAodGhpcy5hbGxvd2VkbGV2ZWwgPT09IHRoaXMub3JnaExldmVsW2ldLnZhbHVlKSB7XHJcbiAgICAgICAgcGFyYW1zID0gcGFyYW1zLnNldCgnYWxsb3dlZGxldmVsJywgdGhpcy5vcmdoTGV2ZWxbaV0uc2hvcnRDb2RlKTtcclxuICAgICAgICBicmVhaztcclxuICAgICAgfVxyXG4gICAgfVxyXG5cclxuICAgIHBhcmFtcyA9IHBhcmFtcy5hcHBlbmQoJ2lzZnJvbWxvb2t1cCcsIHRoaXMuaXNmcm9tbG9va3VwLnRvU3RyaW5nKCkpO1xyXG4gICAgcGFyYW1zID0gcGFyYW1zLmFwcGVuZCgnZWZmZGF0ZWZpbHRlcicsIHRoaXMuZWZmZGF0ZWZpbHRlci50b1N0cmluZygpKTtcclxuXHJcbiAgICB0aGlzLnRyZWVSZXF1ZXN0LnBhcmFtcyA9IHBhcmFtcztcclxuICB9XHJcblxyXG4gIGdyaWRWaWV3ID0gKCkgPT4ge1xyXG4gICAgdGhpcy5jdXJyZW50VmlldyA9IFZpZXcuR1JJRDtcclxuICAgIHRoaXMuZGVmYXVsdE9yZ2hMZXZlbERpc2FibGVkID0gdHJ1ZTtcclxuICAgIHRoaXMuc2VhcmNoU3BlY2lmaWNCcmFuY2hEaXNhYmxlZCA9IHRydWU7XHJcbiAgICBsZXQgcGFyYW1zID0gbmV3IEh0dHBQYXJhbXMoKTtcclxuICAgIHBhcmFtcyA9IHBhcmFtcy5zZXQoJ2Zvcm1hdCcsICdsaXN0Jyk7XHJcbiAgICAvLyB0c2xpbnQ6ZGlzYWJsZS1uZXh0LWxpbmU6IHByZWZlci1mb3Itb2ZcclxuICAgIGZvciAobGV0IGkgPSAwOyBpIDwgdGhpcy5vcmdoTGV2ZWwubGVuZ3RoOyBpKyspIHtcclxuICAgICAgaWYgKHRoaXMuZGVmYXVsdE9yZ2hMZXZlbCA9PT0gdGhpcy5vcmdoTGV2ZWxbaV0udmFsdWUpIHtcclxuICAgICAgICBwYXJhbXMgPSBwYXJhbXMuc2V0KCdkZWZhdWx0bGV2ZWwnLCB0aGlzLm9yZ2hMZXZlbFtpXS5zaG9ydENvZGUpO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICB9XHJcbiAgICB9XHJcblxyXG4gICAgLy8gdHNsaW50OmRpc2FibGUtbmV4dC1saW5lOiBwcmVmZXItZm9yLW9mXHJcbiAgICBmb3IgKGxldCBpID0gMDsgaSA8IHRoaXMub3JnaExldmVsLmxlbmd0aDsgaSsrKSB7XHJcbiAgICAgIGlmICh0aGlzLmFsbG93ZWRsZXZlbCA9PT0gdGhpcy5vcmdoTGV2ZWxbaV0udmFsdWUpIHtcclxuICAgICAgICBwYXJhbXMgPSBwYXJhbXMuc2V0KCdhbGxvd2VkbGV2ZWwnLCB0aGlzLm9yZ2hMZXZlbFtpXS5zaG9ydENvZGUpO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICB9XHJcbiAgICB9XHJcblxyXG4gICAgcGFyYW1zID0gcGFyYW1zLmFwcGVuZCgnaXNmcm9tbG9va3VwJywgdGhpcy5pc2Zyb21sb29rdXAudG9TdHJpbmcoKSk7XHJcbiAgICAvLyBwYXJhbXMgPSBwYXJhbXMuYXBwZW5kKCdlZmZkYXRlZmlsdGVyJywgdGhpcy5lZmZkYXRlZmlsdGVyLnRvU3RyaW5nKCkpO1xyXG4gICAgdGhpcy50cmVlUmVxdWVzdC5wYXJhbXMgPSBwYXJhbXM7XHJcbiAgfVxyXG5cclxuICBncmlkRXZlbnRSZXNwb25zZSA9IChldikgPT4ge1xyXG4gICAgc3dpdGNoIChldi5ldmVudHR5cGUpIHtcclxuICAgICAgY2FzZSBFdmVudFR5cGUuQ0xJQ0s6XHJcblxyXG4gICAgICAgIGlmICh0aGlzLmRlZmF1bHRPcmdoTGV2ZWwgPT09IHRoaXMuYWxsb3dlZGxldmVsKSB7XHJcbiAgICAgICAgICBzd2l0Y2ggKHRoaXMubG9va3VwVHlwZSkge1xyXG4gICAgICAgICAgICBjYXNlIEVMb29rdXBUeXBlLlNJTkdMRTpcclxuICAgICAgICAgICAgICBjb25zdCB0YXJnZXRWYWx1ZTogQ29kZSA9IHsgc2hvcnRDb2RlOiAnJywgZGVzYzogJycsIGlkOiAtMSwgdGFibGU6ICcnIH07XHJcbiAgICAgICAgICAgICAgaWYgKGV2LmRhdGEgIT09IHVuZGVmaW5lZCAmJiBldi5kYXRhLmVudGl0eWlkID49IDApIHtcclxuICAgICAgICAgICAgICAgIHRhcmdldFZhbHVlLmlkID0gZXYuZGF0YS5lbnRpdHlpZCBhcyBudW1iZXI7XHJcbiAgICAgICAgICAgICAgICB0YXJnZXRWYWx1ZS5kZXNjID0gZXYuZGF0YS5uYW1lO1xyXG4gICAgICAgICAgICAgICAgdGFyZ2V0VmFsdWUuc2hvcnRDb2RlID0gJyc7XHJcbiAgICAgICAgICAgICAgfVxyXG4gICAgICAgICAgICAgIHRoaXMucmVzdWx0ID0gdGFyZ2V0VmFsdWU7XHJcbiAgICAgICAgICAgICAgdGhpcy5jdXJyZW50U2VsZWN0ZWROb2RlID0gbnVsbDtcclxuICAgICAgICAgICAgICB0aGlzLnNob3dTZWxlY3RlZCh0YXJnZXRWYWx1ZSwgdHJ1ZSk7XHJcbiAgICAgICAgICAgICAgaWYgKHRoaXMucmVzdWx0ICYmIHRoaXMucmVzdWx0LmlkID4gMCkge1xyXG4gICAgICAgICAgICAgICAgdGhpcy5yZWdpc3Rlck9uQ2hhbmdlRm4odGhpcy5yZXN1bHQpO1xyXG4gICAgICAgICAgICAgIH1cclxuICAgICAgICAgICAgICBicmVhaztcclxuICAgICAgICAgICAgZGVmYXVsdDpcclxuICAgICAgICAgICAgICBicmVhaztcclxuICAgICAgICAgIH1cclxuXHJcbiAgICAgICAgICBpZiAodGhpcy5pc2Zyb21sb29rdXApIHsgdGhpcy5pc1BhbmVsT3BlbjEgPSBmYWxzZTsgfVxyXG4gICAgICAgIH0gLy8gdGhpcy5zZXRSZXN1bHQoZXYuZGF0YSk7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGRlZmF1bHQ6XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBzZXREaXNhYmxlZFN0YXRlKGJvb2xWKTogdm9pZCB7XHJcbiAgICB0aGlzLmRpc2FibGVkID0gYm9vbFY7XHJcbiAgfVxyXG5cclxuICBzaG93U2VsZWN0ZWQgPSAobm9kZSwgc2VsZWN0ZWQpID0+IHtcclxuICAgIGlmICgobm9kZS5uYW1lICE9PSAnT3JnYW5pemF0aW9uIEhpZXJhcmNoeScpIHx8IChub2RlLmxhc3RuYW1lICE9PSAnMzEwMjAxNl9QVDIxJykpIHtcclxuICAgICAgaWYgKHRoaXMuaXNmcm9tbG9va3VwKSB7XHJcbiAgICAgICAgaWYgKHRoaXMuYWxsb3dNdWx0aXBsZVNlbGVjdGlvbikge1xyXG4gICAgICAgICAgaWYgKHNlbGVjdGVkKSB7XHJcbiAgICAgICAgICAgIHRoaXMuc2VsZWN0ZWRub2RlcyA9ICh0aGlzLnNlbGVjdGVkbm9kZXMgPT09IHVuZGVmaW5lZCkgPyBbXSA6IHRoaXMuc2VsZWN0ZWRub2RlcztcclxuICAgICAgICAgICAgKHRoaXMuc2VsZWN0ZWRub2RlcyBhcyBBcnJheTxDb2RlPikucHVzaChub2RlKTtcclxuICAgICAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgICAgIGlmICh0aGlzLnNlbGVjdGVkbm9kZXMgIT09IHVuZGVmaW5lZCkge1xyXG4gICAgICAgICAgICAgIGNvbnN0IGluZGV4ID0gKHRoaXMuc2VsZWN0ZWRub2RlcyBhcyBBcnJheTxDb2RlPikuaW5kZXhPZihub2RlKTtcclxuICAgICAgICAgICAgICAodGhpcy5zZWxlY3RlZG5vZGVzIGFzIEFycmF5PENvZGU+KS5zcGxpY2UoaW5kZXgsIDEpO1xyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfSBlbHNlIHtcclxuICAgICAgICAgICh0aGlzLnNlbGVjdGVkbm9kZXMgYXMgQ29kZSkgPSBub2RlO1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG5cclxuICAgIH1cclxuICB9XHJcbn1cclxuXHJcbmZ1bmN0aW9uIGdldE5vZGVMZXZlbE5hbWUob3B0aW9ucywgdmFsdWUsIGtleSA9ICdsZXZlbCcpIHtcclxuICBsZXQgbGV2ZWw6IE9yZ2hFbnRpdHk7XHJcblxyXG4gIHN3aXRjaCAoa2V5KSB7XHJcbiAgICBjYXNlICdjb2RlJzpcclxuICAgICAgLy8gdHNsaW50OmRpc2FibGUtbmV4dC1saW5lOiBwcmVmZXItZm9yLW9mXHJcbiAgICAgIGZvciAobGV0IGkgPSAwOyBpIDwgb3B0aW9ucy5sZW5ndGg7IGkrKykge1xyXG4gICAgICAgIGNvbnN0IG9wdCA9IG9wdGlvbnNbaV07XHJcbiAgICAgICAgaWYgKG9wdC5zaG9ydENvZGUgPT09IHZhbHVlKSB7XHJcbiAgICAgICAgICBsZXZlbCA9IG9wdDtcclxuICAgICAgICAgIGJyZWFrO1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgICBicmVhaztcclxuICAgIGNhc2UgJ2xldmVsJzpcclxuXHJcbiAgICAgIC8vIHRzbGludDpkaXNhYmxlLW5leHQtbGluZTogcHJlZmVyLWZvci1vZlxyXG4gICAgICBmb3IgKGxldCBpID0gMDsgaSA8IG9wdGlvbnMubGVuZ3RoOyBpKyspIHtcclxuICAgICAgICBjb25zdCBvcHQgPSBvcHRpb25zW2ldO1xyXG4gICAgICAgIGlmIChvcHQudmFsdWUgPT09IHZhbHVlKSB7XHJcbiAgICAgICAgICBsZXZlbCA9IG9wdDtcclxuICAgICAgICAgIGJyZWFrO1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgZGVmYXVsdDpcclxuICAgICAgYnJlYWs7XHJcbiAgfVxyXG4gIHJldHVybiBsZXZlbDtcclxufVxyXG4iXX0=