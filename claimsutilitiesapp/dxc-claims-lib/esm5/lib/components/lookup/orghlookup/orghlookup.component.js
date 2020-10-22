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
        _this.label = 'Orgh Lookup';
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
                    var lstParams = new HttpParams();
                    lstParams = _this.lisRequest.params;
                    if (lstParams.has('defaultlevel'))
                        lstParams = lstParams.delete('defaultlevel');
                    _this.lisRequest.params = lstParams.append('defaultlevel', 'DT');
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
        _this.resultFormatfn = (/**
         * @param {?} code
         * @return {?}
         */
        function (code) {
            /** @type {?} */
            var result = { id: 0, shortCode: '', desc: '' };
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
            return result;
        });
        _this.search = (/**
         * @return {?}
         */
        function () {
            if (_this.sidenav.opened) {
                /** @type {?} */
                var params = new HttpParams();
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
                if (_this.currentSelectedNode) {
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
                            _this.treeRequest.params = new HttpParams()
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
            _this.defaultOrghLevelDisabled = false;
            _this.searchSpecificBranchDisabled = false;
            /** @type {?} */
            var params = new HttpParams();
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
            var params = new HttpParams();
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
                    if (_this.defaultOrghLevel === _this.allowedlevel || (getNodeLevelName(_this.orghLevel, _this.orghLevelSearch, 'level').value === _this.allowedlevel && _this.currentView === View.GRID)) {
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
                this.treeResultValue = val;
                if (val !== undefined) {
                    if (val.name !== 'Organization Hierarchy') {
                        this.currentLevel = getNodeLevelName(this.orghLevel, val.code, 'code') ? getNodeLevelName(this.orghLevel, val.code, 'code').label : '';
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
                    selector: 'dxc-claims-orghlookup',
                    template: "<dxc-claims-baselookup [id]=\"gridId\" [lookuptype]=\"lookupType\" (lookupEvent)=\"lookupEvent($event)\"\r\n  [customtoolbar]=\"true\" [defaulttoolbar]=\"false\" [custompanel]=\"true\" [mode]=\"mode\" [label]=\"label\" [key]=\"key\"\r\n  [required]=\"required\" [(result)]=\"result\" [gridmode]=\"gridMode\" [sourcerequest]=\"lisRequest\" [overridemodal]=\"true\"\r\n  [resourcerequest]=\"resourceRequest\" [displayfn]=\"displayFn\" [removeiconarialabel]=\"removeiconarialabel\"\r\n  [resultformatfn]=\"resultFormatfn\" node=\"orgHierarchy\" [disabled]=\"disabled\" #appFoo>\r\n</dxc-claims-baselookup>\r\n<dxc-claims-dialog #activationdialog arialabelledby=\"lblOrgDialogHeader\" *ngIf=\"isPanelOpen1\" isCloseVisible=\"true\"\r\n  (onCloseClick)=\"isPanelOpen1 = !isPanelOpen1\">\r\n  <div class=\"modal-content\" style=\"position: inherit;\">\r\n    <div class=\"modal-header\">\r\n      <dxc-claims-label id=\"lblOrgDialogHeader\" [text]=\"label\"></dxc-claims-label>\r\n    </div>\r\n  </div>\r\n  <div class=\"modal-body\">\r\n    <div class=\"mb-2 mt-2 btnhieght\">\r\n      <dxc-claims-button id=\"search\" iconname=\"search\" [title]=\"resource?.ttsearch.description\" (onclick)=\"search()\">\r\n      </dxc-claims-button>\r\n      <dxc-claims-button id=\"resetsearch\" *ngIf=\"sidenav?.opened\" [title]=\"resource?.ttreset.description\" iconname=\"restore\"\r\n        (onclick)=\"resetSearch()\">\r\n      </dxc-claims-button>\r\n      <div class=\"float-md-right\">\r\n        <span class=\"mr-3 mb-2 d-inline-block float-md-left\">\r\n          <dxc-claims-button id=\"treeview\" iconname=\"account_tree\" [title]=\"resource?.tttreeview.description\"\r\n            (onclick)=\"treeView(true)\">\r\n          </dxc-claims-button>\r\n          <dxc-claims-button id=\"gridview\" iconname=\"view_module\" [title]=\"resource?.ttgridview.description\"\r\n            (onclick)=\"gridView(true)\">\r\n          </dxc-claims-button>\r\n        </span>\r\n      </div>\r\n    </div>\r\n    <div>\r\n      <mat-drawer-container class=\"example-container\" [hasBackdrop]=\"true\">\r\n        <mat-drawer #drawer class=\"example-sidenav sidenavwidth\" mode=\"over\" (openedChange)=\"openedChange($event)\">\r\n          <div class=\"container-fluid\">\r\n            <div class=\"row mb-4\">\r\n              <div class=\"col-12 mb-4\">\r\n                <div class=\"card\">\r\n                  <div class=\"card-body\">\r\n                    <dxc-claims-orghlookup-search [orghLevel]=\"orghLevel\" [(defaultOrghLevel)]=\"defaultOrghLevel\"\r\n                      [(searchSpecificBranch)]=\"searchSpecificBranch\" [(sChkFilter)]=\"effdatefilter\"\r\n                      [(orghLevelSearch)]=\"orghLevelSearch\" [(textSearch)]=\"textSearch\" [(orghCity)]=\"orghCity\"\r\n                      [(state)]=\"state\" [resource]=\"resource\" [(orghZipCode)]=\"orghZipCode\"\r\n                      (searchClick)=\"searchClickFn($event)\"\r\n                      [searchSpecificBranchDisabled]=\"searchSpecificBranchDisabled\"\r\n                      [defaultOrghLevelDisabled]=\"defaultOrghLevelDisabled\">\r\n                    </dxc-claims-orghlookup-search>\r\n                  </div>\r\n                </div>\r\n              </div>\r\n            </div>\r\n          </div>\r\n        </mat-drawer>\r\n        <div class=\"example-sidenav-content\">\r\n          <!-- <div class=\"togglePnlColps\">\r\n            <div class=\"toggleSliderBtn\"><span (click)=\"drawer.toggle()\" title=\"Collapse\" class=\"toggleBtnBox ng-binding\"\r\n                role=\"button\" tabindex=\"0\">&lt;</span></div>\r\n          </div> -->\r\n          <div *ngIf=\"currentView === ViewType.TREE\">\r\n            <label class=\"spanNode\">{{currentLevel}}</label>\r\n            <label class=\"spanNode\" style=\"color: red; float:right;\">{{errorText}}</label>\r\n          </div>\r\n          <dxc-claims-org-tree *ngIf=\"currentView != null && currentView === ViewType.TREE\" [treerequest]=\"treeRequest\"\r\n            [allowmultipleselection]=\"allowMultipleSelection\" (action)=\"actionChange($event)\" [topnode]=\"topNode\"\r\n            [(result)]=\"treeresult\" [reload]=\"reloadTree\" [(treeData)]=\"treeData\"></dxc-claims-org-tree>\r\n          <dxc-claims-grid *ngIf=\"currentView != null && currentView === ViewType.GRID\" [gridid]=\"id\" [paging]=\"true\"\r\n            [resource]=\"resourceRequest\" (gridEvent)=\"gridEventResponse($event)\" [allowrowselection]=\"false\"\r\n            rowselection=\"0\" node=\"orgHierarchy\" [gridrequest]=\"treeRequest\" [gridstaterequest]=\"gridStateRequest\"\r\n            serversidefilter=\"false\">\r\n          </dxc-claims-grid>\r\n        </div>\r\n      </mat-drawer-container>\r\n    </div>\r\n  </div>\r\n</dxc-claims-dialog>\r\n",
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
        removeiconarialabel: [{ type: Input, args: ['removeiconarialabel',] }],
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoib3JnaGxvb2t1cC5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL2xvb2t1cC9vcmdobG9va3VwL29yZ2hsb29rdXAuY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7OztBQUFBLE9BQU8sRUFBRSxjQUFjLEVBQUUsTUFBTSw2Q0FBNkMsQ0FBQztBQUM3RSxPQUFPLEVBQUUsaUJBQWlCLEVBQUUsTUFBTSxzQkFBc0IsQ0FBQztBQUN6RCxPQUFPLEVBQUUsU0FBUyxFQUFFLE1BQU0sbUNBQW1DLENBQUM7QUFHOUQsT0FBTyxFQUFFLFVBQVUsRUFBRSxNQUFNLHNCQUFzQixDQUFDO0FBRWxELE9BQU8sRUFBd0IsaUJBQWlCLEVBQUUsTUFBTSxnQkFBZ0IsQ0FBQztBQUN6RSxPQUFPLEVBQUUsYUFBYSxFQUFFLE1BQU0sdUJBQXVCLENBQUM7QUFDdEQsT0FBTyxFQUFZLE9BQU8sRUFBdUIsTUFBTSwrQ0FBK0MsQ0FBQztBQUV2RyxPQUFPLEVBQUUsU0FBUyxFQUFVLEtBQUssRUFBRSxVQUFVLEVBQUUsTUFBTSxFQUFFLFlBQVksRUFBRSxTQUFTLEVBQTRCLE1BQU0sZUFBZSxDQUFDO0FBQ2hJLE9BQU8sRUFBRSxXQUFXLEVBQUUsSUFBSSxFQUFFLFFBQVEsRUFBNEIsTUFBTSwrQkFBK0IsQ0FBQztBQUN0RyxPQUFPLEVBQUUsVUFBVSxFQUFFLE1BQU0sbUJBQW1CLENBQUM7QUFDL0MsT0FBTyxFQUFFLFdBQVcsRUFBRSxNQUFNLGlEQUFpRCxDQUFDOztBQUU5RSxJQUFLLElBQUk7SUFDUCxJQUFJLEdBQUE7SUFDSixJQUFJLEdBQUE7RUFDTDs7OztJQUVLLFNBQVMsR0FBc0I7SUFDbkM7UUFDRSxTQUFTLEVBQUUsR0FBRztRQUNkLEtBQUssRUFBRSxRQUFRO1FBQ2YsS0FBSyxFQUFFLElBQUk7S0FDWjtJQUNEO1FBQ0UsU0FBUyxFQUFFLElBQUk7UUFDZixLQUFLLEVBQUUsU0FBUztRQUNoQixLQUFLLEVBQUUsSUFBSTtLQUNaO0lBQ0Q7UUFDRSxTQUFTLEVBQUUsR0FBRztRQUNkLEtBQUssRUFBRSxXQUFXO1FBQ2xCLEtBQUssRUFBRSxJQUFJO0tBQ1o7SUFDRDtRQUNFLFNBQVMsRUFBRSxHQUFHO1FBQ2QsS0FBSyxFQUFFLFFBQVE7UUFDZixLQUFLLEVBQUUsSUFBSTtLQUNaO0lBQ0Q7UUFDRSxTQUFTLEVBQUUsR0FBRztRQUNkLEtBQUssRUFBRSxVQUFVO1FBQ2pCLEtBQUssRUFBRSxJQUFJO0tBQ1o7SUFDRDtRQUNFLFNBQVMsRUFBRSxHQUFHO1FBQ2QsS0FBSyxFQUFFLFVBQVU7UUFDakIsS0FBSyxFQUFFLElBQUk7S0FDWjtJQUNEO1FBQ0UsU0FBUyxFQUFFLEdBQUc7UUFDZCxLQUFLLEVBQUUsVUFBVTtRQUNqQixLQUFLLEVBQUUsSUFBSTtLQUNaO0lBQ0Q7UUFDRSxTQUFTLEVBQUUsSUFBSTtRQUNmLEtBQUssRUFBRSxZQUFZO1FBQ25CLEtBQUssRUFBRSxJQUFJO0tBQ1o7Q0FDRjtBQUdEO0lBVXlDLCtDQUFhO0lBdUhwRCw2QkFBb0IsTUFBeUIsRUFBVSxjQUE4QjtRQUFyRixZQUNFLGlCQUFPLFNBQ1I7UUFGbUIsWUFBTSxHQUFOLE1BQU0sQ0FBbUI7UUFBVSxvQkFBYyxHQUFkLGNBQWMsQ0FBZ0I7UUFsSG5FLGFBQU8sR0FBRyxJQUFJLEtBQUssRUFBWSxDQUFDO1FBQ3pDLFdBQUssR0FBRyxhQUFhLENBQUM7UUFHVixnQkFBVSxHQUFnQixXQUFXLENBQUMsTUFBTSxDQUFDO1FBQ2pDLDRCQUFzQixHQUFHLEtBQUksQ0FBQyxVQUFVLEtBQUssV0FBVyxDQUFDLE1BQU0sQ0FBQyxDQUFDLENBQUMsS0FBSyxDQUFDLENBQUMsQ0FBQyxJQUFJLENBQUM7UUFFakcsVUFBSSxHQUFTLElBQUksQ0FBQyxJQUFJLENBQUM7UUFDbkIsY0FBUSxHQUFhLFFBQVEsQ0FBQyxLQUFLLENBQUM7UUFLN0MsWUFBTSxHQUFHLElBQUksWUFBWSxFQUFXLENBQUM7UUFHL0Msa0JBQVksR0FBcUMsSUFBSSxZQUFZLEVBQXNCLENBQUM7UUFHeEYsc0JBQWdCLEdBQTZDLElBQUksWUFBWSxFQUE4QixDQUFDO1FBK0Q1RyxrQ0FBNEIsR0FBRyxLQUFLLENBQUM7UUFDckMsOEJBQXdCLEdBQUcsS0FBSyxDQUFDO1FBSWpDLGdCQUFVLEdBQUcsS0FBSyxDQUFDO1FBQ25CLGtCQUFZLEdBQUcsS0FBSyxDQUFDO1FBRXJCLGNBQVEsR0FBRyxJQUFJLENBQUM7UUFDaEIsaUJBQVcsR0FBRyxJQUFJLENBQUMsSUFBSSxDQUFDO1FBR3hCLG1CQUFhLEdBQVcsQ0FBQyxDQUFDO1FBRTFCLFlBQU0sR0FBRyxJQUFJLFVBQVUsRUFBRSxDQUFDO1FBQzFCLGVBQVMsR0FBRyxTQUFTLENBQUM7UUFDdEIsWUFBTSxHQUFHLEVBQUUsQ0FBQztRQUNaLHNCQUFnQixHQUFHLENBQUMsQ0FBQztRQUNyQixrQkFBWSxHQUFHLElBQUksQ0FBQztRQUNwQiwwQkFBb0IsR0FBRyxLQUFLLENBQUM7UUFDN0IsbUJBQWEsR0FBRyxLQUFLLENBQUM7UUFDdEIscUJBQWUsR0FBRyxJQUFJLENBQUM7UUFDdkIsZ0JBQVUsR0FBRyxFQUFFLENBQUM7UUFDaEIsY0FBUSxHQUFHLEVBQUUsQ0FBQztRQUVkLGlCQUFXLEdBQUcsRUFBRSxDQUFDO1FBQ2pCLGtCQUFZLEdBQUcsQ0FBQyxDQUFDO1FBQ2pCLHdCQUFrQjs7OztRQUFHLFVBQUMsS0FBSyxJQUFPLEtBQUksQ0FBQyxNQUFNLEdBQUcsS0FBSyxDQUFDLENBQUMsQ0FBQyxFQUFDO1FBQ3pELHVCQUFpQjs7O1FBQUcsY0FBUSxDQUFDLEVBQUM7UUFFOUIsZUFBUyxHQUFHLEVBQUUsQ0FBQztRQTZEZixXQUFLOzs7UUFBRztRQUVSLENBQUMsRUFBQTtRQUVELGlCQUFXOzs7O1FBQUcsVUFBQyxLQUFLO1lBQ2xCLFFBQVEsS0FBSyxFQUFFO2dCQUNiLEtBQUssT0FBTyxDQUFDLEdBQUc7b0JBQ2QsSUFBSSxLQUFJLENBQUMsc0JBQXNCLEVBQUU7d0JBQy9CLEtBQUksQ0FBQyxhQUFhLEdBQUcsQ0FBQyxLQUFJLENBQUMsYUFBYSxLQUFLLFNBQVMsQ0FBQyxDQUFDLENBQUMsQ0FBQyxFQUFFLENBQUMsQ0FBQyxDQUFDLEtBQUksQ0FBQyxhQUFhLENBQUM7d0JBQ2xGLENBQUMsbUJBQUEsS0FBSSxDQUFDLGFBQWEsRUFBZSxDQUFDLENBQUMsSUFBSSxDQUFDLEtBQUksQ0FBQyxNQUFNLENBQUMsQ0FBQztxQkFDdkQ7eUJBQU07d0JBQ0wsQ0FBQyxtQkFBQSxLQUFJLENBQUMsYUFBYSxFQUFRLENBQUMsR0FBRyxLQUFJLENBQUMsTUFBTSxDQUFDO3FCQUM1QztvQkFDRCxLQUFJLENBQUMsa0JBQWtCLENBQUMsS0FBSSxDQUFDLE1BQU0sQ0FBQyxDQUFDO29CQUNyQyxNQUFNO2dCQUNSLEtBQUssT0FBTyxDQUFDLGdCQUFnQjs7d0JBQ3ZCLFNBQVMsR0FBRyxJQUFJLFVBQVUsRUFBRTtvQkFDaEMsU0FBUyxHQUFHLEtBQUksQ0FBQyxVQUFVLENBQUMsTUFBTSxDQUFDO29CQUNuQyxJQUFJLFNBQVMsQ0FBQyxHQUFHLENBQUMsY0FBYyxDQUFDO3dCQUMvQixTQUFTLEdBQUcsU0FBUyxDQUFDLE1BQU0sQ0FBQyxjQUFjLENBQUMsQ0FBQztvQkFDL0MsS0FBSSxDQUFDLFVBQVUsQ0FBQyxNQUFNLEdBQUcsU0FBUyxDQUFDLE1BQU0sQ0FBQyxjQUFjLEVBQUUsSUFBSSxDQUFDLENBQUM7b0JBQ2hFLE1BQU07Z0JBQ1IsS0FBSyxPQUFPLENBQUMsU0FBUztvQkFDcEIsS0FBSSxDQUFDLFFBQVEsRUFBRSxDQUFDO29CQUNoQixLQUFJLENBQUMsV0FBVyxFQUFFLENBQUM7b0JBQ25CLEtBQUksQ0FBQyxNQUFNLENBQUMsb0JBQW9CLENBQUMsS0FBSSxDQUFDLGVBQWUsQ0FBQyxDQUFDLFNBQVM7Ozs7b0JBQUMsVUFBQyxRQUFRO3dCQUN4RSxLQUFJLENBQUMsUUFBUSxHQUFHLFFBQVEsQ0FBQyxTQUFTLENBQUMsYUFBYSxDQUFDO29CQUNuRCxDQUFDLEVBQUMsQ0FBQztvQkFDSCxLQUFJLENBQUMsWUFBWSxHQUFHLElBQUksQ0FBQztvQkFDekIsTUFBTTtnQkFDUixLQUFLLE9BQU8sQ0FBQyxNQUFNO29CQUNqQixJQUFJLEtBQUksQ0FBQyxVQUFVLEtBQUssV0FBVyxDQUFDLE1BQU0sRUFBRTt3QkFDMUMsS0FBSSxDQUFDLE1BQU0sR0FBRyxtQkFBQSxFQUFFLFNBQVMsRUFBRSxFQUFFLEVBQUUsRUFBRSxFQUFFLENBQUMsRUFBRSxJQUFJLEVBQUUsRUFBRSxFQUFFLEVBQVEsQ0FBQzt3QkFDekQsS0FBSSxDQUFDLGtCQUFrQixDQUFDLEtBQUksQ0FBQyxNQUFNLENBQUMsQ0FBQztxQkFDdEM7b0JBQ0QsTUFBTTtnQkFDUjtvQkFDRSxNQUFNO2FBQ1Q7UUFDSCxDQUFDLEVBQUE7UUFFRCxrQkFBWTs7OztRQUFHLFVBQUMsS0FBSztRQUNyQixDQUFDLEVBQUE7UUFrQkQsZUFBUzs7OztRQUFHLFVBQUMsSUFBUztZQUNwQixJQUFJLElBQUksSUFBSSxDQUFDLElBQUksQ0FBQyxTQUFTLElBQUksSUFBSSxDQUFDLElBQUksQ0FBQyxFQUFFO2dCQUN6QyxPQUFPLElBQUksQ0FBQyxTQUFTLEdBQUcsR0FBRyxHQUFHLElBQUksQ0FBQyxJQUFJLENBQUM7YUFDekM7aUJBQU0sSUFBSSxJQUFJLElBQUksSUFBSSxDQUFDLElBQUksRUFBRTtnQkFDNUIsT0FBTyxJQUFJLENBQUMsSUFBSSxDQUFDO2FBQ2xCO2lCQUFNO2dCQUNMLE9BQU8sRUFBRSxDQUFDO2FBQ1g7UUFDSCxDQUFDLEVBQUE7UUFFRCxvQkFBYzs7OztRQUFHLFVBQUMsSUFBUzs7Z0JBQ3JCLE1BQU0sR0FBVyxFQUFFLEVBQUUsRUFBRSxDQUFDLEVBQUUsU0FBUyxFQUFFLEVBQUUsRUFBRSxJQUFJLEVBQUUsRUFBRSxFQUFFO1lBQ3ZELElBQUksSUFBSSxJQUFJLENBQUMsSUFBSSxDQUFDLFNBQVMsSUFBSSxJQUFJLENBQUMsSUFBSSxDQUFDLEVBQUU7Z0JBQ3pDLE1BQU0sQ0FBQyxFQUFFLEdBQUcsSUFBSSxDQUFDLEVBQUUsQ0FBQztnQkFDcEIsTUFBTSxDQUFDLFNBQVMsR0FBRyxJQUFJLENBQUMsU0FBUyxDQUFDO2dCQUNsQyxNQUFNLENBQUMsSUFBSSxHQUFHLElBQUksQ0FBQyxJQUFJLENBQUM7YUFDekI7aUJBQU0sSUFBSSxJQUFJLElBQUksSUFBSSxDQUFDLFFBQVEsRUFBRTtnQkFDaEMsTUFBTSxDQUFDLEVBQUUsR0FBRyxRQUFRLENBQUMsSUFBSSxDQUFDLFFBQVEsQ0FBQyxDQUFDO2dCQUNwQyxNQUFNLENBQUMsU0FBUyxHQUFHLElBQUksQ0FBQyxZQUFZLENBQUM7Z0JBQ3JDLE1BQU0sQ0FBQyxJQUFJLEdBQUcsSUFBSSxDQUFDLFFBQVEsQ0FBQzthQUM3QjtpQkFBTTtnQkFDTCxNQUFNLEdBQUcsSUFBSSxDQUFDO2FBQ2Y7WUFDRCxPQUFPLE1BQU0sQ0FBQztRQUNoQixDQUFDLEVBQUE7UUFFRCxZQUFNOzs7UUFBRztZQUNQLElBQUksS0FBSSxDQUFDLE9BQU8sQ0FBQyxNQUFNLEVBQUU7O29CQUNuQixNQUFNLEdBQUcsSUFBSSxVQUFVLEVBQUU7Z0JBQzdCLE1BQU0sR0FBRyxNQUFNLENBQUMsTUFBTSxDQUFDLFFBQVEsRUFBRSxLQUFJLENBQUMsV0FBVyxLQUFLLElBQUksQ0FBQyxJQUFJLENBQUMsQ0FBQyxDQUFDLElBQUksQ0FBQyxDQUFDLENBQUMsTUFBTSxDQUFDLENBQUM7Z0JBQ2pGLGlDQUFpQztnQkFDakMsTUFBTSxHQUFHLE1BQU0sQ0FBQyxNQUFNLENBQUMsY0FBYyxFQUFFLElBQUksQ0FBQyxDQUFDO2dCQUM3QywrQkFBK0I7Z0JBQy9CLE1BQU0sR0FBRyxNQUFNLENBQUMsTUFBTSxDQUFDLGFBQWEsRUFBRSxnQkFBZ0IsQ0FBQyxLQUFJLENBQUMsU0FBUyxFQUFFLEtBQUksQ0FBQyxlQUFlLEVBQUUsT0FBTyxDQUFDLENBQUMsU0FBUyxDQUFDLENBQUM7Z0JBQ2pILE1BQU0sR0FBRyxNQUFNLENBQUMsTUFBTSxDQUFDLFVBQVUsRUFBRSxLQUFJLENBQUMsUUFBUSxDQUFDLENBQUM7Z0JBQ2xELE1BQU0sR0FBRyxNQUFNLENBQUMsTUFBTSxDQUFDLFNBQVMsRUFBRSxLQUFJLENBQUMsV0FBVyxDQUFDLENBQUM7Z0JBQ3BELE1BQU0sR0FBRyxNQUFNLENBQUMsTUFBTSxDQUFDLGNBQWMsRUFBRSxLQUFJLENBQUMsVUFBVSxDQUFDLENBQUM7Z0JBQ3hELE1BQU0sR0FBRyxNQUFNLENBQUMsTUFBTSxDQUFDLFNBQVMsRUFBRSxDQUFDLEtBQUksQ0FBQyxLQUFLLEtBQUssU0FBUyxJQUFJLEtBQUksQ0FBQyxLQUFLLENBQUMsRUFBRSxJQUFJLENBQUMsQ0FBQyxDQUFDLENBQUM7b0JBQ2xGLEtBQUksQ0FBQyxLQUFLLENBQUMsRUFBRSxDQUFDLFFBQVEsRUFBRSxDQUFDLENBQUMsQ0FBQyxHQUFHLENBQUMsQ0FBQztnQkFDbEMsaUNBQWlDO2dCQUNqQyxJQUFJLEtBQUksQ0FBQyxXQUFXLEtBQUssSUFBSSxDQUFDLElBQUksRUFBRTtvQkFDbEMsS0FBSyxJQUFJLENBQUMsR0FBRyxDQUFDLEVBQUUsQ0FBQyxHQUFHLEtBQUksQ0FBQyxTQUFTLENBQUMsTUFBTSxFQUFFLENBQUMsRUFBRSxFQUFFO3dCQUM5QyxJQUFJLEtBQUksQ0FBQyxnQkFBZ0IsS0FBSyxLQUFJLENBQUMsU0FBUyxDQUFDLENBQUMsQ0FBQyxDQUFDLEtBQUssRUFBRTs0QkFDckQsTUFBTSxHQUFHLE1BQU0sQ0FBQyxHQUFHLENBQUMsY0FBYyxFQUFFLEtBQUksQ0FBQyxTQUFTLENBQUMsQ0FBQyxDQUFDLENBQUMsU0FBUyxDQUFDLENBQUM7NEJBQ2pFLE1BQU07eUJBQ1A7cUJBQ0Y7aUJBQ0Y7cUJBQU07b0JBQ0wsSUFBSSxNQUFNLENBQUMsR0FBRyxDQUFDLGNBQWMsQ0FBQzt3QkFDNUIsTUFBTSxHQUFHLE1BQU0sQ0FBQyxNQUFNLENBQUMsY0FBYyxDQUFDLENBQUM7b0JBQ3pDLE1BQU0sR0FBRyxNQUFNLENBQUMsTUFBTSxDQUFDLGNBQWMsRUFBRSxnQkFBZ0IsQ0FBQyxLQUFJLENBQUMsU0FBUyxFQUFFLEtBQUksQ0FBQyxlQUFlLEVBQUUsT0FBTyxDQUFDLENBQUMsU0FBUyxDQUFDLENBQUM7aUJBQ25IO2dCQUNELE1BQU0sR0FBRyxNQUFNLENBQUMsTUFBTSxDQUFDLGNBQWMsRUFBRSxJQUFJLENBQUMsQ0FBQztnQkFDN0MsS0FBSyxJQUFJLENBQUMsR0FBRyxDQUFDLEVBQUUsQ0FBQyxHQUFHLEtBQUksQ0FBQyxTQUFTLENBQUMsTUFBTSxFQUFFLENBQUMsRUFBRSxFQUFFO29CQUM5QyxJQUFJLEtBQUksQ0FBQyxZQUFZLEtBQUssS0FBSSxDQUFDLFNBQVMsQ0FBQyxDQUFDLENBQUMsQ0FBQyxLQUFLLEVBQUU7d0JBQ2pELE1BQU0sR0FBRyxNQUFNLENBQUMsR0FBRyxDQUFDLGNBQWMsRUFBRSxLQUFJLENBQUMsU0FBUyxDQUFDLENBQUMsQ0FBQyxDQUFDLFNBQVMsQ0FBQyxDQUFDO3FCQUNsRTtpQkFDRjtnQkFDRCwrQkFBK0I7Z0JBQy9CLE1BQU0sR0FBRyxNQUFNLENBQUMsTUFBTSxDQUFDLGNBQWMsRUFBRSxLQUFJLENBQUMsWUFBWSxDQUFDLFFBQVEsRUFBRSxDQUFDLENBQUM7Z0JBQ3JFLE1BQU0sR0FBRyxNQUFNLENBQUMsTUFBTSxDQUFDLGVBQWUsRUFBRSxLQUFJLENBQUMsYUFBYSxDQUFDLFFBQVEsRUFBRSxDQUFDLENBQUM7Z0JBQ3ZFLElBQUksS0FBSSxDQUFDLG1CQUFtQixFQUFFO29CQUM1QixNQUFNLEdBQUcsTUFBTSxDQUFDLE1BQU0sQ0FBQyxVQUFVLEVBQUUsS0FBSSxDQUFDLG1CQUFtQixDQUFDLElBQUksQ0FBQyxDQUFDO29CQUNsRSxNQUFNLEdBQUcsTUFBTSxDQUFDLE1BQU0sQ0FBQyxRQUFRLEVBQUUsS0FBSSxDQUFDLG1CQUFtQixDQUFDLEVBQUUsQ0FBQyxRQUFRLEVBQUUsQ0FBQyxDQUFDO2lCQUMxRTtnQkFDRCxLQUFJLENBQUMsV0FBVyxDQUFDLE1BQU0sR0FBRyxNQUFNLENBQUM7Z0JBQ2pDLElBQUksS0FBSSxDQUFDLFdBQVcsS0FBSyxJQUFJLENBQUMsSUFBSSxFQUFFO29CQUNsQyxLQUFJLENBQUMsVUFBVSxHQUFHLElBQUksQ0FBQztvQkFDdkIsVUFBVTs7O29CQUFDO3dCQUNULEtBQUksQ0FBQyxVQUFVLEdBQUcsS0FBSyxDQUFDO29CQUMxQixDQUFDLEVBQUMsQ0FBQztvQkFDSCxLQUFJLENBQUMsVUFBVSxHQUFHLFNBQVMsQ0FBQztpQkFDN0I7cUJBQ0k7b0JBQ0gsS0FBSSxDQUFDLFdBQVcsR0FBRyxTQUFTLENBQUM7b0JBQzdCLFVBQVU7OztvQkFBQzt3QkFDVCxLQUFJLENBQUMsV0FBVyxHQUFHLElBQUksQ0FBQyxJQUFJLENBQUE7b0JBQzlCLENBQUMsRUFBQyxDQUFDO2lCQUNKO2dCQUNELEtBQUksQ0FBQyxPQUFPLENBQUMsS0FBSyxFQUFFLENBQUM7YUFDdEI7aUJBQU07Z0JBQ0wsS0FBSSxDQUFDLE9BQU8sQ0FBQyxJQUFJLEVBQUUsQ0FBQzthQUNyQjtRQUNILENBQUMsRUFBQTtRQUVELGtCQUFZOzs7O1FBQUcsVUFBQyxLQUFjO1lBQzVCLFFBQVEsS0FBSyxFQUFFO2dCQUNiLEtBQUssT0FBTyxDQUFDLE1BQU07b0JBRWpCLElBQUksZ0JBQWdCLENBQUMsS0FBSSxDQUFDLFNBQVMsRUFBRSxLQUFJLENBQUMsbUJBQW1CLENBQUMsSUFBSSxFQUFFLE1BQU0sQ0FBQyxDQUFDLEtBQUssS0FBSyxLQUFJLENBQUMsWUFBWSxFQUFFO3dCQUN2RyxLQUFJLENBQUMsTUFBTSxHQUFHLEtBQUksQ0FBQyxhQUFhLENBQUM7d0JBQ2pDLElBQUksS0FBSSxDQUFDLFlBQVksRUFBRTs0QkFBRSxLQUFJLENBQUMsWUFBWSxHQUFHLEtBQUssQ0FBQzt5QkFBRTt3QkFFckQsSUFBSSxLQUFJLENBQUMsTUFBTSxJQUFJLEtBQUksQ0FBQyxNQUFNLENBQUMsRUFBRSxHQUFHLENBQUMsRUFBRTs0QkFDckMsS0FBSSxDQUFDLGtCQUFrQixDQUFDLEtBQUksQ0FBQyxNQUFNLENBQUMsQ0FBQzt5QkFDdEM7cUJBQ0Y7b0JBQ0QsTUFBTTtnQkFDUixLQUFLLE9BQU8sQ0FBQyxNQUFNO29CQUNqQixLQUFJLENBQUMsa0JBQWtCLENBQUMsS0FBSSxDQUFDLE1BQU0sQ0FBQyxDQUFDO29CQUNyQyxNQUFNO2dCQUNSLEtBQUssT0FBTyxDQUFDLE9BQU87O3dCQUNaLFlBQVksR0FBRyxLQUFJLENBQUMsUUFBUTs7d0JBQzVCLGdCQUFnQixHQUFHLFlBQVksQ0FBQyxlQUFlLENBQUM7b0JBQ3RELEtBQUksQ0FBQyxTQUFTLEdBQUcsWUFBWSxDQUFDLFdBQVcsQ0FBQyxDQUFDO29CQUMzQyxNQUFNO2dCQUNSO29CQUNFLE1BQU07YUFDVDtZQUNELEtBQUksQ0FBQyxNQUFNLENBQUMsSUFBSSxDQUFDLEtBQUssQ0FBQyxDQUFDO1FBQzFCLENBQUMsRUFBQTtRQUVELGlCQUFXOzs7UUFBRztZQUNaLEtBQUksQ0FBQyxRQUFRLEdBQUcsRUFBRSxDQUFDO1lBQ25CLEtBQUksQ0FBQyxXQUFXLEdBQUcsRUFBRSxDQUFDO1lBQ3RCLEtBQUksQ0FBQyxVQUFVLEdBQUcsRUFBRSxDQUFDO1lBQ3JCLEtBQUksQ0FBQyxlQUFlLEdBQUcsSUFBSSxDQUFDO1lBQzVCLEtBQUksQ0FBQyxnQkFBZ0IsR0FBRyxJQUFJLENBQUM7WUFDN0IsS0FBSSxDQUFDLEtBQUssR0FBRyxFQUFFLEVBQUUsRUFBRSxDQUFDLEVBQUUsU0FBUyxFQUFFLEVBQUUsRUFBRSxJQUFJLEVBQUUsRUFBRSxFQUFFLENBQUM7WUFDaEQsS0FBSSxDQUFDLGFBQWEsR0FBRyxLQUFLLENBQUM7WUFDM0IsS0FBSSxDQUFDLG9CQUFvQixHQUFHLEtBQUssQ0FBQztRQUNwQyxDQUFDLEVBQUE7UUFDRCxtQkFBYTs7OztRQUFHLFVBQUMsS0FBSztZQUNwQixRQUFRLEtBQUssRUFBRTtnQkFDYixLQUFLLFdBQVcsQ0FBQyxZQUFZO29CQUMzQiwwQ0FBMEM7b0JBQzFDLEtBQUssSUFBSSxDQUFDLEdBQUcsQ0FBQyxFQUFFLENBQUMsR0FBRyxLQUFJLENBQUMsU0FBUyxDQUFDLE1BQU0sRUFBRSxDQUFDLEVBQUUsRUFBRTs7NEJBQ3hDLFlBQVksR0FBRyxLQUFJLENBQUMsU0FBUyxDQUFDLENBQUMsQ0FBQyxDQUFDLEtBQUs7d0JBQzVDLElBQUksWUFBWSxLQUFLLEtBQUksQ0FBQyxnQkFBZ0IsRUFBRTs7Z0NBQ3RDLGlCQUFpQixHQUFHLEtBQUksQ0FBQyxXQUFXLENBQUMsTUFBTSxDQUFDLEdBQUcsQ0FBQyxjQUFjLENBQUMsQ0FBQyxDQUFDLENBQUMsS0FBSSxDQUFDLFdBQVcsQ0FBQyxNQUFNLENBQUMsR0FBRyxDQUFDLGNBQWMsQ0FBQyxDQUFDLENBQUMsQ0FBQyxJQUFJOzRCQUN4SCxLQUFJLENBQUMsV0FBVyxDQUFDLE1BQU0sR0FBRyxJQUFJLFVBQVUsRUFBRTtpQ0FDdkMsR0FBRyxDQUFDLGNBQWMsRUFBRSxLQUFJLENBQUMsU0FBUyxDQUFDLENBQUMsQ0FBQyxDQUFDLFNBQVMsQ0FBQztpQ0FDaEQsR0FBRyxDQUFDLFFBQVEsRUFBRSxLQUFJLENBQUMsV0FBVyxLQUFLLElBQUksQ0FBQyxJQUFJLENBQUMsQ0FBQyxDQUFDLElBQUksQ0FBQyxDQUFDLENBQUMsTUFBTSxDQUFDO2lDQUM3RCxHQUFHLENBQUMsY0FBYyxFQUFFLGlCQUFpQixDQUFDO2lDQUN0QyxHQUFHLENBQUMsY0FBYyxFQUFFLE1BQU0sQ0FBQztpQ0FDM0IsR0FBRyxDQUFDLGVBQWUsRUFBRSxPQUFPLENBQUMsQ0FBQzs0QkFDakMsS0FBSSxDQUFDLFVBQVUsR0FBRyxJQUFJLENBQUM7NEJBQ3ZCLEtBQUksQ0FBQyxRQUFRLEdBQUcsRUFBRSxDQUFDOzRCQUNuQixLQUFJLENBQUMsV0FBVyxHQUFHLEVBQUUsQ0FBQzs0QkFDdEIsS0FBSSxDQUFDLFVBQVUsR0FBRyxFQUFFLENBQUM7NEJBQ3JCLEtBQUksQ0FBQyxLQUFLLEdBQUcsRUFBRSxFQUFFLEVBQUUsQ0FBQyxFQUFFLFNBQVMsRUFBRSxFQUFFLEVBQUUsSUFBSSxFQUFFLEVBQUUsRUFBRSxDQUFDOzRCQUNoRCxVQUFVOzs7NEJBQUM7Z0NBQ1QsS0FBSSxDQUFDLFVBQVUsR0FBRyxLQUFLLENBQUM7NEJBQzFCLENBQUMsRUFBQyxDQUFDOzRCQUNILEtBQUksQ0FBQyxPQUFPLENBQUMsS0FBSyxFQUFFLENBQUM7NEJBQ3JCLE1BQU07eUJBQ1A7cUJBQ0Y7b0JBQ0QsTUFBTTtnQkFDUixLQUFLLFdBQVcsQ0FBQyxjQUFjO29CQUM3QixJQUFJLEtBQUksQ0FBQyxvQkFBb0IsRUFBRTt3QkFDN0IsSUFBSSxLQUFJLENBQUMsbUJBQW1CLEtBQUssU0FBUyxJQUFJLEtBQUksQ0FBQyxtQkFBbUIsQ0FBQyxFQUFFLEdBQUcsQ0FBQyxFQUFFO3lCQUM5RTs2QkFBTTs0QkFDTCxLQUFJLENBQUMsY0FBYyxDQUFDLEtBQUssQ0FBQyxLQUFJLENBQUMsUUFBUSxDQUFDLGVBQWUsQ0FBQyxXQUFXLENBQUMsQ0FBQzs0QkFDckUsVUFBVTs7OzRCQUFDO2dDQUNULEtBQUksQ0FBQyxvQkFBb0IsR0FBRyxLQUFLLENBQUM7NEJBQ3BDLENBQUMsR0FBRSxDQUFDLENBQUMsQ0FBQzt5QkFDUDtxQkFDRjtvQkFDRCxNQUFNO2dCQUNSO29CQUNFLE1BQU07YUFDVDtZQUNELEtBQUksQ0FBQyxVQUFVLEdBQUcsU0FBUyxDQUFDO1FBQzlCLENBQUMsRUFBQTtRQUVELGNBQVE7Ozs7UUFBRyxVQUFDLFFBQXlCO1lBQXpCLHlCQUFBLEVBQUEsZ0JBQXlCO1lBQ25DLEtBQUksQ0FBQyxXQUFXLEdBQUcsSUFBSSxDQUFDLElBQUksQ0FBQztZQUM3QixLQUFJLENBQUMsd0JBQXdCLEdBQUcsS0FBSyxDQUFDO1lBQ3RDLEtBQUksQ0FBQyw0QkFBNEIsR0FBRyxLQUFLLENBQUM7O2dCQUN0QyxNQUFNLEdBQUcsSUFBSSxVQUFVLEVBQUU7WUFDN0IsTUFBTSxHQUFHLE1BQU0sQ0FBQyxNQUFNLENBQUMsUUFBUSxFQUFFLElBQUksQ0FBQyxDQUFDO1lBRXZDLElBQUksUUFBUSxFQUFFO2dCQUNaLEtBQUksQ0FBQyx5QkFBeUIsQ0FBQyxNQUFNLENBQUMsQ0FBQzthQUN4QztZQUVELDBDQUEwQztZQUMxQyxLQUFLLElBQUksQ0FBQyxHQUFHLENBQUMsRUFBRSxDQUFDLEdBQUcsS0FBSSxDQUFDLFNBQVMsQ0FBQyxNQUFNLEVBQUUsQ0FBQyxFQUFFLEVBQUU7Z0JBQzlDLElBQUksS0FBSSxDQUFDLGdCQUFnQixLQUFLLEtBQUksQ0FBQyxTQUFTLENBQUMsQ0FBQyxDQUFDLENBQUMsS0FBSyxFQUFFO29CQUNyRCxNQUFNLEdBQUcsTUFBTSxDQUFDLEdBQUcsQ0FBQyxjQUFjLEVBQUUsS0FBSSxDQUFDLFNBQVMsQ0FBQyxDQUFDLENBQUMsQ0FBQyxTQUFTLENBQUMsQ0FBQztvQkFDakUsTUFBTTtpQkFDUDthQUNGO1lBRUQsMENBQTBDO1lBQzFDLEtBQUssSUFBSSxDQUFDLEdBQUcsQ0FBQyxFQUFFLENBQUMsR0FBRyxLQUFJLENBQUMsU0FBUyxDQUFDLE1BQU0sRUFBRSxDQUFDLEVBQUUsRUFBRTtnQkFDOUMsSUFBSSxLQUFJLENBQUMsWUFBWSxLQUFLLEtBQUksQ0FBQyxTQUFTLENBQUMsQ0FBQyxDQUFDLENBQUMsS0FBSyxFQUFFO29CQUNqRCxNQUFNLEdBQUcsTUFBTSxDQUFDLEdBQUcsQ0FBQyxjQUFjLEVBQUUsS0FBSSxDQUFDLFNBQVMsQ0FBQyxDQUFDLENBQUMsQ0FBQyxTQUFTLENBQUMsQ0FBQztvQkFDakUsTUFBTTtpQkFDUDthQUNGO1lBRUQsTUFBTSxHQUFHLE1BQU0sQ0FBQyxNQUFNLENBQUMsY0FBYyxFQUFFLEtBQUksQ0FBQyxZQUFZLENBQUMsUUFBUSxFQUFFLENBQUMsQ0FBQztZQUNyRSxNQUFNLEdBQUcsTUFBTSxDQUFDLE1BQU0sQ0FBQyxlQUFlLEVBQUUsS0FBSSxDQUFDLGFBQWEsQ0FBQyxRQUFRLEVBQUUsQ0FBQyxDQUFDO1lBRXZFLEtBQUksQ0FBQyxXQUFXLENBQUMsTUFBTSxHQUFHLE1BQU0sQ0FBQztZQUNqQyxLQUFJLENBQUMsVUFBVSxHQUFHLFNBQVMsQ0FBQztRQUM5QixDQUFDLEVBQUE7UUFFRCxjQUFROzs7O1FBQUcsVUFBQyxRQUF5QjtZQUF6Qix5QkFBQSxFQUFBLGdCQUF5QjtZQUNuQyxLQUFJLENBQUMsV0FBVyxHQUFHLElBQUksQ0FBQyxJQUFJLENBQUM7WUFDN0IsS0FBSSxDQUFDLHdCQUF3QixHQUFHLElBQUksQ0FBQztZQUNyQyxLQUFJLENBQUMsNEJBQTRCLEdBQUcsSUFBSSxDQUFDOztnQkFDckMsTUFBTSxHQUFHLElBQUksVUFBVSxFQUFFO1lBQzdCLE1BQU0sR0FBRyxNQUFNLENBQUMsR0FBRyxDQUFDLFFBQVEsRUFBRSxNQUFNLENBQUMsQ0FBQztZQUV0QyxJQUFJLFFBQVEsRUFBRTtnQkFDWixLQUFJLENBQUMseUJBQXlCLENBQUMsTUFBTSxDQUFDLENBQUM7YUFDeEM7WUFDRCxJQUFJLE1BQU0sQ0FBQyxHQUFHLENBQUMsY0FBYyxDQUFDO2dCQUM1QixNQUFNLEdBQUcsTUFBTSxDQUFDLE1BQU0sQ0FBQyxjQUFjLENBQUMsQ0FBQztZQUN6QyxNQUFNLEdBQUcsTUFBTSxDQUFDLE1BQU0sQ0FBQyxjQUFjLEVBQUUsZ0JBQWdCLENBQUMsS0FBSSxDQUFDLFNBQVMsRUFBRSxLQUFJLENBQUMsZUFBZSxFQUFFLE9BQU8sQ0FBQyxDQUFDLFNBQVMsQ0FBQyxDQUFDO1lBRWxILDBDQUEwQztZQUMxQyxLQUFLLElBQUksQ0FBQyxHQUFHLENBQUMsRUFBRSxDQUFDLEdBQUcsS0FBSSxDQUFDLFNBQVMsQ0FBQyxNQUFNLEVBQUUsQ0FBQyxFQUFFLEVBQUU7Z0JBQzlDLElBQUksS0FBSSxDQUFDLFlBQVksS0FBSyxLQUFJLENBQUMsU0FBUyxDQUFDLENBQUMsQ0FBQyxDQUFDLEtBQUssRUFBRTtvQkFDakQsTUFBTSxHQUFHLE1BQU0sQ0FBQyxHQUFHLENBQUMsY0FBYyxFQUFFLEtBQUksQ0FBQyxTQUFTLENBQUMsQ0FBQyxDQUFDLENBQUMsU0FBUyxDQUFDLENBQUM7b0JBQ2pFLE1BQU07aUJBQ1A7YUFDRjtZQUVELE1BQU0sR0FBRyxNQUFNLENBQUMsTUFBTSxDQUFDLGNBQWMsRUFBRSxLQUFJLENBQUMsWUFBWSxDQUFDLFFBQVEsRUFBRSxDQUFDLENBQUM7WUFDckUsMEVBQTBFO1lBQzFFLEtBQUksQ0FBQyxXQUFXLENBQUMsTUFBTSxHQUFHLE1BQU0sQ0FBQztZQUNqQyxLQUFJLENBQUMsVUFBVSxDQUFDLE1BQU0sR0FBRyxNQUFNLENBQUM7UUFDbEMsQ0FBQyxFQUFBO1FBRUQsdUJBQWlCOzs7O1FBQUcsVUFBQyxFQUFFO1lBQ3JCLFFBQVEsRUFBRSxDQUFDLFNBQVMsRUFBRTtnQkFDcEIsS0FBSyxTQUFTLENBQUMsS0FBSztvQkFFbEIsSUFBSSxLQUFJLENBQUMsZ0JBQWdCLEtBQUssS0FBSSxDQUFDLFlBQVksSUFBSSxDQUFDLGdCQUFnQixDQUFDLEtBQUksQ0FBQyxTQUFTLEVBQUUsS0FBSSxDQUFDLGVBQWUsRUFBRSxPQUFPLENBQUMsQ0FBQyxLQUFLLEtBQUssS0FBSSxDQUFDLFlBQVksSUFBSSxLQUFJLENBQUMsV0FBVyxLQUFLLElBQUksQ0FBQyxJQUFJLENBQUMsRUFBRTt3QkFDbEwsUUFBUSxLQUFJLENBQUMsVUFBVSxFQUFFOzRCQUN2QixLQUFLLFdBQVcsQ0FBQyxNQUFNOztvQ0FDZixXQUFXLEdBQVMsRUFBRSxTQUFTLEVBQUUsRUFBRSxFQUFFLElBQUksRUFBRSxFQUFFLEVBQUUsRUFBRSxFQUFFLENBQUMsQ0FBQyxFQUFFLEtBQUssRUFBRSxFQUFFLEVBQUU7Z0NBQ3hFLElBQUksRUFBRSxDQUFDLElBQUksS0FBSyxTQUFTLElBQUksRUFBRSxDQUFDLElBQUksQ0FBQyxRQUFRLElBQUksQ0FBQyxFQUFFO29DQUNsRCxXQUFXLENBQUMsRUFBRSxHQUFHLG1CQUFBLEVBQUUsQ0FBQyxJQUFJLENBQUMsUUFBUSxFQUFVLENBQUM7b0NBQzVDLFdBQVcsQ0FBQyxJQUFJLEdBQUcsRUFBRSxDQUFDLElBQUksQ0FBQyxJQUFJLENBQUM7b0NBQ2hDLFdBQVcsQ0FBQyxTQUFTLEdBQUcsRUFBRSxDQUFDO2lDQUM1QjtnQ0FDRCxLQUFJLENBQUMsTUFBTSxHQUFHLFdBQVcsQ0FBQztnQ0FDMUIsS0FBSSxDQUFDLG1CQUFtQixHQUFHLElBQUksQ0FBQztnQ0FDaEMsS0FBSSxDQUFDLFlBQVksQ0FBQyxXQUFXLEVBQUUsSUFBSSxDQUFDLENBQUM7Z0NBQ3JDLElBQUksS0FBSSxDQUFDLE1BQU0sSUFBSSxLQUFJLENBQUMsTUFBTSxDQUFDLEVBQUUsR0FBRyxDQUFDLEVBQUU7b0NBQ3JDLEtBQUksQ0FBQyxrQkFBa0IsQ0FBQyxLQUFJLENBQUMsTUFBTSxDQUFDLENBQUM7aUNBQ3RDO2dDQUNELE1BQU07NEJBQ1I7Z0NBQ0UsTUFBTTt5QkFDVDt3QkFFRCxJQUFJLEtBQUksQ0FBQyxZQUFZLEVBQUU7NEJBQUUsS0FBSSxDQUFDLFlBQVksR0FBRyxLQUFLLENBQUM7eUJBQUU7cUJBQ3RELENBQUMsMkJBQTJCO29CQUM3QixNQUFNO2dCQUNSO29CQUNFLE1BQU07YUFDVDtRQUNILENBQUMsRUFBQTtRQU1ELGtCQUFZOzs7OztRQUFHLFVBQUMsSUFBSSxFQUFFLFFBQVE7WUFDNUIsSUFBSSxDQUFDLElBQUksQ0FBQyxJQUFJLEtBQUssd0JBQXdCLENBQUMsSUFBSSxDQUFDLElBQUksQ0FBQyxRQUFRLEtBQUssY0FBYyxDQUFDLEVBQUU7Z0JBQ2xGLElBQUksS0FBSSxDQUFDLFlBQVksRUFBRTtvQkFDckIsSUFBSSxLQUFJLENBQUMsc0JBQXNCLEVBQUU7d0JBQy9CLElBQUksUUFBUSxFQUFFOzRCQUNaLEtBQUksQ0FBQyxhQUFhLEdBQUcsQ0FBQyxLQUFJLENBQUMsYUFBYSxLQUFLLFNBQVMsQ0FBQyxDQUFDLENBQUMsQ0FBQyxFQUFFLENBQUMsQ0FBQyxDQUFDLEtBQUksQ0FBQyxhQUFhLENBQUM7NEJBQ2xGLENBQUMsbUJBQUEsS0FBSSxDQUFDLGFBQWEsRUFBZSxDQUFDLENBQUMsSUFBSSxDQUFDLElBQUksQ0FBQyxDQUFDO3lCQUNoRDs2QkFBTTs0QkFDTCxJQUFJLEtBQUksQ0FBQyxhQUFhLEtBQUssU0FBUyxFQUFFOztvQ0FDOUIsS0FBSyxHQUFHLENBQUMsbUJBQUEsS0FBSSxDQUFDLGFBQWEsRUFBZSxDQUFDLENBQUMsT0FBTyxDQUFDLElBQUksQ0FBQztnQ0FDL0QsQ0FBQyxtQkFBQSxLQUFJLENBQUMsYUFBYSxFQUFlLENBQUMsQ0FBQyxNQUFNLENBQUMsS0FBSyxFQUFFLENBQUMsQ0FBQyxDQUFDOzZCQUN0RDt5QkFDRjtxQkFDRjt5QkFBTTt3QkFDTCxDQUFDLG1CQUFBLEtBQUksQ0FBQyxhQUFhLEVBQVEsQ0FBQyxHQUFHLElBQUksQ0FBQztxQkFDckM7aUJBQ0Y7YUFFRjtRQUNILENBQUMsRUFBQTtRQUVELCtCQUF5Qjs7OztRQUFHLFVBQUMsTUFBTTtZQUNqQyxNQUFNLEdBQUcsTUFBTSxDQUFDLE1BQU0sQ0FBQyxhQUFhLEVBQUUsZ0JBQWdCLENBQUMsS0FBSSxDQUFDLFNBQVMsRUFBRSxLQUFJLENBQUMsZUFBZSxFQUFFLE9BQU8sQ0FBQyxDQUFDLFNBQVMsQ0FBQyxDQUFDO1lBQ2pILE1BQU0sR0FBRyxNQUFNLENBQUMsTUFBTSxDQUFDLFVBQVUsRUFBRSxLQUFJLENBQUMsUUFBUSxDQUFDLENBQUM7WUFDbEQsTUFBTSxHQUFHLE1BQU0sQ0FBQyxNQUFNLENBQUMsU0FBUyxFQUFFLEtBQUksQ0FBQyxXQUFXLENBQUMsQ0FBQztZQUNwRCxNQUFNLEdBQUcsTUFBTSxDQUFDLE1BQU0sQ0FBQyxjQUFjLEVBQUUsS0FBSSxDQUFDLFVBQVUsQ0FBQyxDQUFDO1lBQ3hELE1BQU0sR0FBRyxNQUFNLENBQUMsTUFBTSxDQUFDLFNBQVMsRUFBRSxDQUFDLEtBQUksQ0FBQyxLQUFLLEtBQUssU0FBUyxJQUFJLEtBQUksQ0FBQyxLQUFLLENBQUMsRUFBRSxJQUFJLENBQUMsQ0FBQyxDQUFDLENBQUM7Z0JBQ2xGLEtBQUksQ0FBQyxLQUFLLENBQUMsRUFBRSxDQUFDLFFBQVEsRUFBRSxDQUFDLENBQUMsQ0FBQyxHQUFHLENBQUMsQ0FBQztZQUNsQyxJQUFJLEtBQUksQ0FBQyxtQkFBbUIsSUFBSSxLQUFJLENBQUMsV0FBVyxLQUFLLElBQUksQ0FBQyxJQUFJLEVBQUU7Z0JBQzlELE1BQU0sR0FBRyxNQUFNLENBQUMsTUFBTSxDQUFDLFVBQVUsRUFBRSxLQUFJLENBQUMsbUJBQW1CLENBQUMsSUFBSSxDQUFDLENBQUM7Z0JBQ2xFLE1BQU0sR0FBRyxNQUFNLENBQUMsTUFBTSxDQUFDLFFBQVEsRUFBRSxLQUFJLENBQUMsbUJBQW1CLENBQUMsRUFBRSxDQUFDLFFBQVEsRUFBRSxDQUFDLENBQUM7YUFDMUU7UUFDSCxDQUFDLEVBQUE7O0lBN1pELENBQUM7SUE5RkQsc0JBQ0ksMkNBQVU7Ozs7UUFEZDtZQUVFLE9BQU8sSUFBSSxDQUFDLGVBQWUsQ0FBQztRQUM5QixDQUFDOzs7OztRQUVELFVBQWUsR0FBYTtZQUMxQixJQUFJLEdBQUcsS0FBSyxTQUFTLEVBQUU7Z0JBQ3JCLElBQUksQ0FBQyxlQUFlLEdBQUcsR0FBRyxDQUFDO2dCQUMzQixJQUFJLEdBQUcsS0FBSyxTQUFTLEVBQUU7b0JBRXJCLElBQUksR0FBRyxDQUFDLElBQUksS0FBSyx3QkFBd0IsRUFBRTt3QkFFekMsSUFBSSxDQUFDLFlBQVksR0FBRyxnQkFBZ0IsQ0FBQyxJQUFJLENBQUMsU0FBUyxFQUFFLEdBQUcsQ0FBQyxJQUFJLEVBQUUsTUFBTSxDQUFDLENBQUMsQ0FBQyxDQUFDLGdCQUFnQixDQUFDLElBQUksQ0FBQyxTQUFTLEVBQUUsR0FBRyxDQUFDLElBQUksRUFBRSxNQUFNLENBQUMsQ0FBQyxLQUFLLENBQUMsQ0FBQyxDQUFDLEVBQUUsQ0FBQztxQkFFeEk7eUJBQ0k7d0JBQ0gsSUFBSSxDQUFDLFlBQVksR0FBRyxJQUFJLENBQUMsUUFBUSxDQUFDLFlBQVksQ0FBQyxXQUFXLENBQUM7cUJBQzVEO2lCQUVGO2dCQUNELFFBQVEsSUFBSSxDQUFDLFVBQVUsRUFBRTtvQkFDdkIsS0FBSyxXQUFXLENBQUMsTUFBTTs7NEJBQ2pCLFdBQVcsR0FBUyxFQUFFLFNBQVMsRUFBRSxFQUFFLEVBQUUsSUFBSSxFQUFFLEVBQUUsRUFBRSxFQUFFLEVBQUUsQ0FBQyxDQUFDLEVBQUUsS0FBSyxFQUFFLEVBQUUsRUFBRTt3QkFDdEUsSUFBSSxHQUFHLEtBQUssU0FBUyxJQUFJLEdBQUcsQ0FBQyxFQUFFLElBQUksQ0FBQyxFQUFFOzRCQUNwQyxXQUFXLENBQUMsRUFBRSxHQUFHLEdBQUcsQ0FBQyxFQUFFLENBQUM7NEJBQ3hCLFdBQVcsQ0FBQyxJQUFJLEdBQUcsR0FBRyxDQUFDLFFBQVEsQ0FBQzs0QkFDaEMsV0FBVyxDQUFDLFNBQVMsR0FBRyxHQUFHLENBQUMsWUFBWSxDQUFDO3lCQUMxQzt3QkFDRCxJQUFJLENBQUMsbUJBQW1CLEdBQUcsR0FBRyxDQUFDLEVBQUUsSUFBSSxDQUFDLENBQUMsQ0FBQyxDQUFDLFNBQVMsQ0FBQyxDQUFDLENBQUMsR0FBRyxDQUFDO3dCQUN6RCxJQUFJLENBQUMsWUFBWSxDQUFDLFdBQVcsRUFBRSxJQUFJLENBQUMsQ0FBQzt3QkFDckMsTUFBTTtvQkFDUjt3QkFDRSxNQUFNO2lCQUNUO2FBQ0Y7aUJBQU07Z0JBQ0wsUUFBUSxJQUFJLENBQUMsVUFBVSxFQUFFO29CQUN2QixLQUFLLFdBQVcsQ0FBQyxNQUFNOzs0QkFDakIsV0FBVyxHQUFTLEVBQUUsU0FBUyxFQUFFLEVBQUUsRUFBRSxJQUFJLEVBQUUsRUFBRSxFQUFFLEVBQUUsRUFBRSxDQUFDLENBQUMsRUFBRSxLQUFLLEVBQUUsRUFBRSxFQUFFO3dCQUN0RSxJQUFJLENBQUMsWUFBWSxHQUFHLEVBQUUsQ0FBQzt3QkFDdkIsSUFBSSxDQUFDLGVBQWUsR0FBRyxXQUFXLENBQUM7d0JBQ25DLElBQUksQ0FBQyxtQkFBbUIsR0FBRyxJQUFJLENBQUM7d0JBQ2hDLElBQUksQ0FBQyxvQkFBb0IsR0FBRyxLQUFLLENBQUM7d0JBQ2xDLElBQUksQ0FBQyxZQUFZLENBQUMsV0FBVyxFQUFFLElBQUksQ0FBQyxDQUFDO3dCQUNyQyxNQUFNO2lCQUNUO2FBRUY7UUFDSCxDQUFDOzs7T0E1Q0E7SUE4Q0Qsc0JBQ0ksdUNBQU07Ozs7UUFEVjtZQUVFLE9BQU8sSUFBSSxDQUFDLFdBQVcsQ0FBQztRQUMxQixDQUFDOzs7OztRQUVELFVBQVcsR0FBRztZQUNaLElBQUksQ0FBQyxXQUFXLEdBQUcsR0FBRyxDQUFDO1lBQ3ZCLElBQUksQ0FBQyxZQUFZLENBQUMsSUFBSSxDQUFDLElBQUksQ0FBQyxXQUFXLENBQUMsQ0FBQztZQUN6Qyw2Q0FBNkM7UUFDL0MsQ0FBQzs7O09BTkE7Ozs7SUE0Q0Qsc0NBQVE7OztJQUFSO1FBQ0UsSUFBSSxDQUFDLE9BQU8sR0FBRyxDQUFDO2dCQUNkLFlBQVksRUFBRSxFQUFFO2dCQUNoQixJQUFJLEVBQUUsd0JBQXdCO2dCQUM5QixJQUFJLEVBQUUsd0JBQXdCO2dCQUM5QixRQUFRLEVBQUUsY0FBYztnQkFDeEIsT0FBTyxFQUFFLEdBQUc7Z0JBQ1osVUFBVSxFQUFFLFNBQVM7Z0JBQ3JCLElBQUksRUFBRSxHQUFHO2dCQUNULEVBQUUsRUFBRSxDQUFDLEtBQUs7Z0JBQ1YsS0FBSyxFQUFFLEdBQUc7Z0JBQ1YsUUFBUSxFQUFFLEVBQUU7Z0JBQ1osSUFBSSxFQUFFLDJDQUEyQztnQkFDakQsS0FBSyxFQUFFLEVBQUUsTUFBTSxFQUFFLElBQUksRUFBRSxRQUFRLEVBQUUsSUFBSSxFQUFFO2FBQ3hDLENBQUMsQ0FBQztRQUNILElBQUksQ0FBQyxnQkFBZ0IsRUFBRSxDQUFDO0lBQzFCLENBQUM7Ozs7O0lBRUQseUNBQVc7Ozs7SUFBWCxVQUFZLE9BQXNCO0lBRWxDLENBQUM7Ozs7SUFFRCw4Q0FBZ0I7OztJQUFoQjs7WUFDUSxnQkFBZ0IsR0FBRyxJQUFJLENBQUMsV0FBVyxDQUFDLE1BQU0sQ0FBQyxHQUFHLENBQUMsY0FBYyxDQUFDLEtBQUssSUFBSSxDQUFDLENBQUM7WUFDN0UsSUFBSSxDQUFDLFdBQVcsQ0FBQyxNQUFNLENBQUMsR0FBRyxDQUFDLGNBQWMsQ0FBQyxDQUFDLENBQUMsQ0FBQyxFQUFFO1FBRWxELDBDQUEwQztRQUMxQyxLQUFLLElBQUksQ0FBQyxHQUFHLENBQUMsRUFBRSxDQUFDLEdBQUcsSUFBSSxDQUFDLFNBQVMsQ0FBQyxNQUFNLEVBQUUsQ0FBQyxFQUFFLEVBQUU7O2dCQUN4QyxDQUFDLEdBQUcsSUFBSSxDQUFDLFNBQVMsQ0FBQyxDQUFDLENBQUM7WUFDM0IsSUFBSSxnQkFBZ0IsQ0FBQyxXQUFXLEVBQUUsS0FBSyxDQUFDLENBQUMsU0FBUyxDQUFDLFdBQVcsRUFBRSxFQUFFO2dCQUNoRSxJQUFJLENBQUMsZ0JBQWdCLEdBQUcsQ0FBQyxDQUFDLEtBQUssQ0FBQztnQkFDaEMsTUFBTTthQUNQO1NBQ0Y7O1lBR0ssZ0JBQWdCLEdBQUcsSUFBSSxDQUFDLFdBQVcsQ0FBQyxNQUFNLENBQUMsR0FBRyxDQUFDLGNBQWMsQ0FBQyxLQUFLLElBQUksQ0FBQyxDQUFDO1lBQzdFLElBQUksQ0FBQyxXQUFXLENBQUMsTUFBTSxDQUFDLEdBQUcsQ0FBQyxjQUFjLENBQUMsQ0FBQyxDQUFDLENBQUMsSUFBSTtRQUNwRCwwQ0FBMEM7UUFDMUMsS0FBSyxJQUFJLENBQUMsR0FBRyxDQUFDLEVBQUUsQ0FBQyxHQUFHLElBQUksQ0FBQyxTQUFTLENBQUMsTUFBTSxFQUFFLENBQUMsRUFBRSxFQUFFOztnQkFDeEMsQ0FBQyxHQUFHLElBQUksQ0FBQyxTQUFTLENBQUMsQ0FBQyxDQUFDO1lBQzNCLElBQUksZ0JBQWdCLENBQUMsV0FBVyxFQUFFLEtBQUssQ0FBQyxDQUFDLFNBQVMsQ0FBQyxXQUFXLEVBQUUsRUFBRTtnQkFDaEUsSUFBSSxDQUFDLFlBQVksR0FBRyxDQUFDLENBQUMsS0FBSyxDQUFDO2FBQzdCO1NBQ0Y7UUFFRCxJQUFJLENBQUMsWUFBWSxHQUFHLElBQUksQ0FBQyxXQUFXLENBQUMsTUFBTSxDQUFDLEdBQUcsQ0FBQyxjQUFjLENBQUMsS0FBSyxJQUFJLENBQUMsQ0FBQztZQUN4RSxtQkFBQSxtQkFBQSxJQUFJLENBQUMsV0FBVyxDQUFDLE1BQU0sQ0FBQyxHQUFHLENBQUMsY0FBYyxDQUFDLEVBQVcsRUFBVyxDQUFDLENBQUMsQ0FBQyxJQUFJLENBQUM7UUFFM0UsSUFBSSxDQUFDLGFBQWEsR0FBRyxJQUFJLENBQUMsV0FBVyxDQUFDLE1BQU0sQ0FBQyxHQUFHLENBQUMsZUFBZSxDQUFDLEtBQUssSUFBSSxDQUFDLENBQUM7WUFDMUUsbUJBQUEsbUJBQUEsSUFBSSxDQUFDLFdBQVcsQ0FBQyxNQUFNLENBQUMsR0FBRyxDQUFDLGVBQWUsQ0FBQyxFQUFXLEVBQVcsQ0FBQyxDQUFDLENBQUMsS0FBSyxDQUFDO1FBQzdFLElBQUksQ0FBQyxVQUFVLEdBQUcsTUFBTSxDQUFDLE1BQU0sQ0FBQyxFQUFFLEVBQUUsSUFBSSxDQUFDLFdBQVcsQ0FBQyxDQUFDO1FBQ3RELElBQUksQ0FBQyxVQUFVLENBQUMsTUFBTSxHQUFHLElBQUksQ0FBQyxVQUFVLENBQUMsTUFBTSxDQUFDLEdBQUcsQ0FBQyxRQUFRLEVBQUUsTUFBTSxDQUFDLENBQUM7SUFDeEUsQ0FBQzs7Ozs7SUE4Q0Qsd0NBQVU7Ozs7SUFBVixVQUFXLEdBQVE7UUFDakIsSUFBSSxHQUFHLEVBQUU7WUFDUCxJQUFJLENBQUMsV0FBVyxHQUFHLEdBQUcsQ0FBQztTQUN4QjthQUFNO1lBQ0wsSUFBSSxDQUFDLFdBQVcsR0FBRyxJQUFJLENBQUMsVUFBVSxLQUFLLFdBQVcsQ0FBQyxLQUFLLENBQUMsQ0FBQyxDQUFDLEVBQUUsQ0FBQyxDQUFDLENBQUMsRUFBRSxDQUFDO1NBQ3BFO0lBQ0gsQ0FBQzs7Ozs7SUFFRCw4Q0FBZ0I7Ozs7SUFBaEIsVUFBaUIsRUFBTztRQUN0QixJQUFJLENBQUMsa0JBQWtCLEdBQUcsRUFBRSxDQUFDO0lBQy9CLENBQUM7Ozs7O0lBRUQsK0NBQWlCOzs7O0lBQWpCLFVBQWtCLEVBQU87UUFDdkIsSUFBSSxDQUFDLGlCQUFpQixHQUFHLEVBQUUsQ0FBQztJQUM5QixDQUFDOzs7OztJQXNRRCw4Q0FBZ0I7Ozs7SUFBaEIsVUFBaUIsS0FBSztRQUNwQixJQUFJLENBQUMsUUFBUSxHQUFHLEtBQUssQ0FBQztJQUN4QixDQUFDOztnQkE5ZkYsU0FBUyxTQUFDO29CQUNULFFBQVEsRUFBRSx1QkFBdUI7b0JBQ2pDLHdzSkFBMEM7b0JBRTFDLFNBQVMsRUFBRSxDQUFDOzRCQUNWLE9BQU8sRUFBRSxpQkFBaUI7NEJBQzFCLFdBQVcsRUFBRSxVQUFVOzs7NEJBQUMsY0FBTSxPQUFBLG1CQUFtQixFQUFuQixDQUFtQixFQUFDOzRCQUNsRCxLQUFLLEVBQUUsSUFBSTt5QkFDWixDQUFDOztpQkFDSDs7OztnQkF6RVEsaUJBQWlCO2dCQURqQixjQUFjOzs7OEJBK0VwQixLQUFLLFNBQUMsYUFBYTswQkFDbkIsS0FBSyxTQUFDLFNBQVM7d0JBQ2YsS0FBSzswQkFDTCxTQUFTLFNBQUMsUUFBUSxFQUFFLEVBQUUsTUFBTSxFQUFFLEtBQUssRUFBRTtxQkFDckMsS0FBSyxTQUFDLElBQUk7NkJBQ1YsS0FBSyxTQUFDLFlBQVk7eUNBQ2xCLEtBQUssU0FBQyx3QkFBd0I7c0NBQzlCLEtBQUssU0FBQyxxQkFBcUI7dUJBQzNCLEtBQUssU0FBQyxNQUFNOzJCQUNaLEtBQUssU0FBQyxVQUFVO3NCQUNoQixLQUFLLFNBQUMsS0FBSzsyQkFDWCxLQUFLLFNBQUMsWUFBWTttQ0FDbEIsS0FBSztrQ0FDTCxLQUFLLFNBQUMsaUJBQWlCO3lCQUN2QixNQUFNOzJCQUNOLEtBQUssU0FBQyxVQUFVOytCQUNoQixNQUFNO21DQUdOLE1BQU07NkJBSU4sS0FBSzt5QkFpREwsS0FBSzs7SUEyY1IsMEJBQUM7Q0FBQSxBQWppQkQsQ0FVeUMsYUFBYSxHQXVoQnJEO1NBdmhCWSxtQkFBbUI7OztJQUk5QiwwQ0FBNEM7O0lBQzVDLHNDQUFrRDs7SUFDbEQsb0NBQStCOztJQUMvQixzQ0FBNEQ7O0lBQzVELGlDQUF3Qjs7SUFDeEIseUNBQWtFOztJQUNsRSxxREFBZ0g7O0lBQ2hILGtEQUEwRDs7SUFDMUQsbUNBQXNDOztJQUN0Qyx1Q0FBdUQ7O0lBQ3ZELGtDQUEwQjs7SUFDMUIsdUNBQXVDOztJQUN2QywrQ0FBb0M7O0lBQ3BDLDhDQUFvRDs7SUFDcEQscUNBQStDOztJQUMvQyx1Q0FBbUM7O0lBQ25DLDJDQUN3Rjs7SUFFeEYsK0NBQzRHOztJQStENUcsMkRBQXFDOztJQUNyQyx1REFBaUM7O0lBQ2pDLDRDQUFrQzs7SUFDbEMsa0RBQThCOztJQUM5QiwyQ0FBcUI7O0lBQ3JCLHlDQUFtQjs7SUFDbkIsMkNBQXFCOztJQUNyQix1Q0FBYzs7SUFDZCx1Q0FBZ0I7O0lBQ2hCLDBDQUF3Qjs7SUFDeEIsMENBQVk7O0lBQ1osOENBQWdCOztJQUNoQiw0Q0FBMEI7O0lBQzFCLHlDQUFxQjs7SUFDckIscUNBQTBCOztJQUMxQix3Q0FBc0I7O0lBQ3RCLHFDQUFZOztJQUNaLCtDQUFxQjs7SUFDckIsMkNBQW9COztJQUNwQixtREFBNkI7O0lBQzdCLDRDQUFzQjs7SUFDdEIsOENBQXVCOztJQUN2Qix5Q0FBZ0I7O0lBQ2hCLHVDQUFjOztJQUNkLG9DQUFjOztJQUNkLDBDQUFpQjs7SUFDakIsMkNBQWlCOztJQUNqQixpREFBeUQ7O0lBQ3pELGdEQUE4Qjs7SUFDOUIsdUNBQWM7O0lBQ2Qsd0NBQWU7O0lBNkRmLG9DQUVDOztJQUVELDBDQW1DQzs7SUFFRCwyQ0FDQzs7SUFrQkQsd0NBUUM7O0lBRUQsNkNBY0M7O0lBRUQscUNBeURDOztJQUVELDJDQXlCQzs7SUFFRCwwQ0FTQzs7SUFDRCw0Q0EwQ0M7O0lBRUQsdUNBZ0NDOztJQUVELHVDQTBCQzs7SUFFRCxnREE4QkM7O0lBTUQsMkNBbUJDOztJQUVELHdEQVdDOzs7OztJQS9aVyxxQ0FBaUM7Ozs7O0lBQUUsNkNBQXNDOzs7Ozs7OztBQWthdkYsU0FBUyxnQkFBZ0IsQ0FBQyxPQUFPLEVBQUUsS0FBSyxFQUFFLEdBQWE7SUFBYixvQkFBQSxFQUFBLGFBQWE7O1FBQ2pELEtBQWlCO0lBRXJCLFFBQVEsR0FBRyxFQUFFO1FBQ1gsS0FBSyxNQUFNO1lBQ1QsMENBQTBDO1lBQzFDLEtBQUssSUFBSSxDQUFDLEdBQUcsQ0FBQyxFQUFFLENBQUMsR0FBRyxPQUFPLENBQUMsTUFBTSxFQUFFLENBQUMsRUFBRSxFQUFFOztvQkFDakMsR0FBRyxHQUFHLE9BQU8sQ0FBQyxDQUFDLENBQUM7Z0JBQ3RCLElBQUksR0FBRyxDQUFDLFNBQVMsS0FBSyxLQUFLLEVBQUU7b0JBQzNCLEtBQUssR0FBRyxHQUFHLENBQUM7b0JBQ1osTUFBTTtpQkFDUDthQUNGO1lBQ0QsTUFBTTtRQUNSLEtBQUssT0FBTztZQUVWLDBDQUEwQztZQUMxQyxLQUFLLElBQUksQ0FBQyxHQUFHLENBQUMsRUFBRSxDQUFDLEdBQUcsT0FBTyxDQUFDLE1BQU0sRUFBRSxDQUFDLEVBQUUsRUFBRTs7b0JBQ2pDLEdBQUcsR0FBRyxPQUFPLENBQUMsQ0FBQyxDQUFDO2dCQUN0QixJQUFJLEdBQUcsQ0FBQyxLQUFLLEtBQUssS0FBSyxFQUFFO29CQUN2QixLQUFLLEdBQUcsR0FBRyxDQUFDO29CQUNaLE1BQU07aUJBQ1A7YUFDRjtRQUNIO1lBQ0UsTUFBTTtLQUNUO0lBQ0QsT0FBTyxLQUFLLENBQUM7QUFDZixDQUFDIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgTWVzc2FnZVNlcnZpY2UgfSBmcm9tICcuLy4uLy4uLy4uL3NlcnZpY2VzL3RvYXN0ZXIvbWVzc2FnZS5zZXJ2aWNlJztcclxuaW1wb3J0IHsgT3JnaGxvb2t1cFNlcnZpY2UgfSBmcm9tICcuL29yZ2hsb29rdXAuc2VydmljZSc7XHJcbmltcG9ydCB7IEV2ZW50VHlwZSB9IGZyb20gJy4vLi4vLi4vLi4vbW9kZWxzL2dyaWQvZ3JpZC5tb2RlbCc7XHJcbmltcG9ydCB7IENvbmZpZ3VyYXRpb25zZXR1cFNlcnZpY2UgfSBmcm9tICcuLy4uLy4uLy4uL3NlcnZpY2VzL3N0YXJ0dXAvY29uZmlndXJhdGlvbnNldHVwLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBiYXNlQ29kZXNQYXRoLCBTZXJ2aWNlUmVxdWVzdCB9IGZyb20gJy4vLi4vLi4vLi4vc2VydmljZS1yZXNvdXJjZS5jb25zdGFudCc7XHJcbmltcG9ydCB7IEh0dHBQYXJhbXMgfSBmcm9tICdAYW5ndWxhci9jb21tb24vaHR0cCc7XHJcbmltcG9ydCB7IElDb2RlcyB9IGZyb20gJy4vLi4vLi4vLi4vbW9kZWxzL2xvb2t1cC9sb29rdXAubW9kZWwnO1xyXG5pbXBvcnQgeyBDb250cm9sVmFsdWVBY2Nlc3NvciwgTkdfVkFMVUVfQUNDRVNTT1IgfSBmcm9tICdAYW5ndWxhci9mb3Jtcyc7XHJcbmltcG9ydCB7IEJhc2VDb21wb25lbnQgfSBmcm9tICcuLy4uLy4uL2Jhc2Vjb21wb25lbnQnO1xyXG5pbXBvcnQgeyBJUmVxdWVzdCwgRUFjdGlvbiwgRU1ldGhvZCwgT3JnaEVudGl0eSB9IGZyb20gJy4vLi4vLi4vLi4vbW9kZWxzL3N0YXJ0dXAvY29uZmlndXJhdGlvbi5tb2RlbCc7XHJcbmltcG9ydCB7IFRyZWVOb2RlIH0gZnJvbSAnLi8uLi8uLi90cmVlL3RyZWUuaW50ZXJmYWNlJztcclxuaW1wb3J0IHsgQ29tcG9uZW50LCBPbkluaXQsIElucHV0LCBmb3J3YXJkUmVmLCBPdXRwdXQsIEV2ZW50RW1pdHRlciwgVmlld0NoaWxkLCBPbkNoYW5nZXMsIFNpbXBsZUNoYW5nZXMgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgRUxvb2t1cFR5cGUsIE1vZGUsIEdyaWRNb2RlLCBFVXNlckxvb2t1cE9wdGlvbnMsIENvZGUgfSBmcm9tICcuLi8uLi8uLi9tb2RlbHMvbG9va3VwL2xvb2t1cCc7XHJcbmltcG9ydCB7IE1hdFNpZGVuYXYgfSBmcm9tICdAYW5ndWxhci9tYXRlcmlhbCc7XHJcbmltcG9ydCB7IFNFQVJDSEVWRU5UIH0gZnJvbSAnLi9vcmdobG9va3VwLXNlYXJjaC9vcmdobG9va3VwLXNlYXJjaC5jb21wb25lbnQnO1xyXG5cclxuZW51bSBWaWV3IHtcclxuICBHUklELFxyXG4gIFRSRUVcclxufVxyXG5cclxuY29uc3Qgb3JnaExldmVsOiBBcnJheTxPcmdoRW50aXR5PiA9IFtcclxuICB7XHJcbiAgICBzaG9ydENvZGU6ICdDJyxcclxuICAgIGxhYmVsOiAnQ2xpZW50JyxcclxuICAgIHZhbHVlOiAxMDA1XHJcbiAgfSxcclxuICB7XHJcbiAgICBzaG9ydENvZGU6ICdDTycsXHJcbiAgICBsYWJlbDogJ0NvbXBhbnknLFxyXG4gICAgdmFsdWU6IDEwMDZcclxuICB9LFxyXG4gIHtcclxuICAgIHNob3J0Q29kZTogJ08nLFxyXG4gICAgbGFiZWw6ICdPcGVyYXRpb24nLFxyXG4gICAgdmFsdWU6IDEwMDdcclxuICB9LFxyXG4gIHtcclxuICAgIHNob3J0Q29kZTogJ1InLFxyXG4gICAgbGFiZWw6ICdSZWdpb24nLFxyXG4gICAgdmFsdWU6IDEwMDhcclxuICB9LFxyXG4gIHtcclxuICAgIHNob3J0Q29kZTogJ0QnLFxyXG4gICAgbGFiZWw6ICdEaXZpc2lvbicsXHJcbiAgICB2YWx1ZTogMTAwOVxyXG4gIH0sXHJcbiAge1xyXG4gICAgc2hvcnRDb2RlOiAnTCcsXHJcbiAgICBsYWJlbDogJ0xvY2F0aW9uJyxcclxuICAgIHZhbHVlOiAxMDEwXHJcbiAgfSxcclxuICB7XHJcbiAgICBzaG9ydENvZGU6ICdGJyxcclxuICAgIGxhYmVsOiAnRmFjaWxpdHknLFxyXG4gICAgdmFsdWU6IDEwMTFcclxuICB9LFxyXG4gIHtcclxuICAgIHNob3J0Q29kZTogJ0RUJyxcclxuICAgIGxhYmVsOiAnRGVwYXJ0bWVudCcsXHJcbiAgICB2YWx1ZTogMTAxMlxyXG4gIH1cclxuXTtcclxuXHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogJ2R4Yy1jbGFpbXMtb3JnaGxvb2t1cCcsXHJcbiAgdGVtcGxhdGVVcmw6ICcuL29yZ2hsb29rdXAuY29tcG9uZW50Lmh0bWwnLFxyXG4gIHN0eWxlVXJsczogWycuL29yZ2hsb29rdXAuY29tcG9uZW50LnNjc3MnXSxcclxuICBwcm92aWRlcnM6IFt7XHJcbiAgICBwcm92aWRlOiBOR19WQUxVRV9BQ0NFU1NPUixcclxuICAgIHVzZUV4aXN0aW5nOiBmb3J3YXJkUmVmKCgpID0+IE9yZ2hsb29rdXBDb21wb25lbnQpLFxyXG4gICAgbXVsdGk6IHRydWVcclxuICB9XVxyXG59KVxyXG5leHBvcnQgY2xhc3MgT3JnaGxvb2t1cENvbXBvbmVudCBleHRlbmRzIEJhc2VDb21wb25lbnRcclxuICBpbXBsZW1lbnRzIENvbnRyb2xWYWx1ZUFjY2Vzc29yLCBPbkluaXQsIE9uQ2hhbmdlcyB7XHJcblxyXG5cclxuICBASW5wdXQoJ3RyZWVyZXF1ZXN0JykgdHJlZVJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIEBJbnB1dCgndG9wbm9kZScpIHRvcE5vZGUgPSBuZXcgQXJyYXk8VHJlZU5vZGU+KCk7XHJcbiAgQElucHV0KCkgbGFiZWwgPSAnT3JnaCBMb29rdXAnO1xyXG4gIEBWaWV3Q2hpbGQoJ2RyYXdlcicsIHsgc3RhdGljOiBmYWxzZSB9KSBzaWRlbmF2OiBNYXRTaWRlbmF2O1xyXG4gIEBJbnB1dCgnaWQnKSBpZDogc3RyaW5nO1xyXG4gIEBJbnB1dCgnbG9va3VwdHlwZScpIGxvb2t1cFR5cGU6IEVMb29rdXBUeXBlID0gRUxvb2t1cFR5cGUuU0lOR0xFO1xyXG4gIEBJbnB1dCgnYWxsb3dtdWx0aXBsZXNlbGVjdGlvbicpIGFsbG93TXVsdGlwbGVTZWxlY3Rpb24gPSB0aGlzLmxvb2t1cFR5cGUgPT09IEVMb29rdXBUeXBlLlNJTkdMRSA/IGZhbHNlIDogdHJ1ZTtcclxuICBASW5wdXQoJ3JlbW92ZWljb25hcmlhbGFiZWwnKSByZW1vdmVpY29uYXJpYWxhYmVsOiBzdHJpbmc7XHJcbiAgQElucHV0KCdtb2RlJykgbW9kZTogTW9kZSA9IE1vZGUuR1JJRDtcclxuICBASW5wdXQoJ2dyaWRtb2RlJykgZ3JpZE1vZGU6IEdyaWRNb2RlID0gR3JpZE1vZGUuTU9EQWw7XHJcbiAgQElucHV0KCdrZXknKSBrZXk6IHN0cmluZztcclxuICBASW5wdXQoJ2lzcmVxdWlyZWQnKSByZXF1aXJlZDogYm9vbGVhbjtcclxuICBASW5wdXQoKSBncmlkU3RhdGVSZXF1ZXN0OiBJUmVxdWVzdDtcclxuICBASW5wdXQoJ3Jlc291cmNlcmVxdWVzdCcpIHJlc291cmNlUmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgQE91dHB1dCgpIGFjdGlvbiA9IG5ldyBFdmVudEVtaXR0ZXI8RUFjdGlvbj4oKTtcclxuICBASW5wdXQoJ2Rpc2FibGVkJykgZGlzYWJsZWQ6IGZhbHNlO1xyXG4gIEBPdXRwdXQoKVxyXG4gIHJlc3VsdENoYW5nZTogRXZlbnRFbWl0dGVyPENvZGUgfCBBcnJheTxDb2RlPj4gPSBuZXcgRXZlbnRFbWl0dGVyPENvZGUgfCBBcnJheTxDb2RlPj4oKTtcclxuXHJcbiAgQE91dHB1dCgpXHJcbiAgdHJlZXJlc3VsdENoYW5nZTogRXZlbnRFbWl0dGVyPFRyZWVOb2RlIHwgQXJyYXk8VHJlZU5vZGU+PiA9IG5ldyBFdmVudEVtaXR0ZXI8VHJlZU5vZGUgfCBBcnJheTxUcmVlTm9kZT4+KCk7XHJcblxyXG5cclxuICBASW5wdXQoKVxyXG4gIGdldCB0cmVlcmVzdWx0KCkge1xyXG4gICAgcmV0dXJuIHRoaXMudHJlZVJlc3VsdFZhbHVlO1xyXG4gIH1cclxuXHJcbiAgc2V0IHRyZWVyZXN1bHQodmFsOiBUcmVlTm9kZSkge1xyXG4gICAgaWYgKHZhbCAhPT0gdW5kZWZpbmVkKSB7XHJcbiAgICAgIHRoaXMudHJlZVJlc3VsdFZhbHVlID0gdmFsO1xyXG4gICAgICBpZiAodmFsICE9PSB1bmRlZmluZWQpIHtcclxuXHJcbiAgICAgICAgaWYgKHZhbC5uYW1lICE9PSAnT3JnYW5pemF0aW9uIEhpZXJhcmNoeScpIHtcclxuXHJcbiAgICAgICAgICB0aGlzLmN1cnJlbnRMZXZlbCA9IGdldE5vZGVMZXZlbE5hbWUodGhpcy5vcmdoTGV2ZWwsIHZhbC5jb2RlLCAnY29kZScpID8gZ2V0Tm9kZUxldmVsTmFtZSh0aGlzLm9yZ2hMZXZlbCwgdmFsLmNvZGUsICdjb2RlJykubGFiZWwgOiAnJztcclxuXHJcbiAgICAgICAgfVxyXG4gICAgICAgIGVsc2Uge1xyXG4gICAgICAgICAgdGhpcy5jdXJyZW50TGV2ZWwgPSB0aGlzLnJlc291cmNlLm5vbm9kZXNlbGVjdC5kZXNjcmlwdGlvbjtcclxuICAgICAgICB9XHJcblxyXG4gICAgICB9XHJcbiAgICAgIHN3aXRjaCAodGhpcy5sb29rdXBUeXBlKSB7XHJcbiAgICAgICAgY2FzZSBFTG9va3VwVHlwZS5TSU5HTEU6XHJcbiAgICAgICAgICBsZXQgdGFyZ2V0VmFsdWU6IENvZGUgPSB7IHNob3J0Q29kZTogJycsIGRlc2M6ICcnLCBpZDogLTEsIHRhYmxlOiAnJyB9O1xyXG4gICAgICAgICAgaWYgKHZhbCAhPT0gdW5kZWZpbmVkICYmIHZhbC5pZCA+PSAwKSB7XHJcbiAgICAgICAgICAgIHRhcmdldFZhbHVlLmlkID0gdmFsLmlkO1xyXG4gICAgICAgICAgICB0YXJnZXRWYWx1ZS5kZXNjID0gdmFsLmxhc3ROYW1lO1xyXG4gICAgICAgICAgICB0YXJnZXRWYWx1ZS5zaG9ydENvZGUgPSB2YWwuYWJicmV2aWF0aW9uO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgICAgdGhpcy5jdXJyZW50U2VsZWN0ZWROb2RlID0gdmFsLmlkIDw9IDAgPyB1bmRlZmluZWQgOiB2YWw7XHJcbiAgICAgICAgICB0aGlzLnNob3dTZWxlY3RlZCh0YXJnZXRWYWx1ZSwgdHJ1ZSk7XHJcbiAgICAgICAgICBicmVhaztcclxuICAgICAgICBkZWZhdWx0OlxyXG4gICAgICAgICAgYnJlYWs7XHJcbiAgICAgIH1cclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHN3aXRjaCAodGhpcy5sb29rdXBUeXBlKSB7XHJcbiAgICAgICAgY2FzZSBFTG9va3VwVHlwZS5TSU5HTEU6XHJcbiAgICAgICAgICBsZXQgdGFyZ2V0VmFsdWU6IENvZGUgPSB7IHNob3J0Q29kZTogJycsIGRlc2M6ICcnLCBpZDogLTEsIHRhYmxlOiAnJyB9O1xyXG4gICAgICAgICAgdGhpcy5jdXJyZW50TGV2ZWwgPSAnJztcclxuICAgICAgICAgIHRoaXMudHJlZVJlc3VsdFZhbHVlID0gdGFyZ2V0VmFsdWU7XHJcbiAgICAgICAgICB0aGlzLmN1cnJlbnRTZWxlY3RlZE5vZGUgPSBudWxsO1xyXG4gICAgICAgICAgdGhpcy5zZWFyY2hTcGVjaWZpY0JyYW5jaCA9IGZhbHNlO1xyXG4gICAgICAgICAgdGhpcy5zaG93U2VsZWN0ZWQodGFyZ2V0VmFsdWUsIHRydWUpO1xyXG4gICAgICAgICAgYnJlYWs7XHJcbiAgICAgIH1cclxuXHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBASW5wdXQoKVxyXG4gIGdldCByZXN1bHQoKSB7XHJcbiAgICByZXR1cm4gdGhpcy5yZXN1bHRWYWx1ZTtcclxuICB9XHJcblxyXG4gIHNldCByZXN1bHQodmFsKSB7XHJcbiAgICB0aGlzLnJlc3VsdFZhbHVlID0gdmFsO1xyXG4gICAgdGhpcy5yZXN1bHRDaGFuZ2UuZW1pdCh0aGlzLnJlc3VsdFZhbHVlKTtcclxuICAgIC8vIHRoaXMucmVnaXN0ZXJPbkNoYW5nZUZuKHRoaXMucmVzdWx0VmFsdWUpO1xyXG4gIH1cclxuXHJcbiAgc2VhcmNoU3BlY2lmaWNCcmFuY2hEaXNhYmxlZCA9IGZhbHNlO1xyXG4gIGRlZmF1bHRPcmdoTGV2ZWxEaXNhYmxlZCA9IGZhbHNlO1xyXG4gIHNlbGVjdGVkbm9kZXM6IEFycmF5PENvZGU+IHwgQ29kZTtcclxuICBjdXJyZW50U2VsZWN0ZWROb2RlOiBUcmVlTm9kZTtcclxuICBjdXJyZW50TGV2ZWw6IHN0cmluZztcclxuICByZWxvYWRUcmVlID0gZmFsc2U7XHJcbiAgaXNQYW5lbE9wZW4xID0gZmFsc2U7XHJcbiAgcmVzb3VyY2U6IGFueTtcclxuICBWaWV3VHlwZSA9IFZpZXc7XHJcbiAgY3VycmVudFZpZXcgPSBWaWV3LlRSRUU7XHJcbiAgcmVzdWx0VmFsdWU7XHJcbiAgdHJlZVJlc3VsdFZhbHVlO1xyXG4gIHNlbGVjdGVkSW5kZXg6IG51bWJlciA9IDA7XHJcbiAgbGlzUmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgcGFyYW1zID0gbmV3IEh0dHBQYXJhbXMoKTtcclxuICBvcmdoTGV2ZWwgPSBvcmdoTGV2ZWw7XHJcbiAgZ3JpZElkID0gJyc7XHJcbiAgZGVmYXVsdE9yZ2hMZXZlbCA9IDg7XHJcbiAgaXNmcm9tbG9va3VwID0gdHJ1ZTtcclxuICBzZWFyY2hTcGVjaWZpY0JyYW5jaCA9IGZhbHNlO1xyXG4gIGVmZmRhdGVmaWx0ZXIgPSBmYWxzZTtcclxuICBvcmdoTGV2ZWxTZWFyY2ggPSAxMDA1O1xyXG4gIHRleHRTZWFyY2ggPSAnJztcclxuICBvcmdoQ2l0eSA9ICcnO1xyXG4gIHN0YXRlOiBJQ29kZXM7XHJcbiAgb3JnaFppcENvZGUgPSAnJztcclxuICBhbGxvd2VkbGV2ZWwgPSA4O1xyXG4gIHJlZ2lzdGVyT25DaGFuZ2VGbiA9ICh2YWx1ZSkgPT4geyB0aGlzLnJlc3VsdCA9IHZhbHVlOyB9O1xyXG4gIHJlZ2lzdGVyT25Ub3VjaEZuID0gKCkgPT4geyB9O1xyXG4gIHRyZWVEYXRhOiBhbnk7XHJcbiAgZXJyb3JUZXh0ID0gJyc7XHJcblxyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgaGVscGVyOiBPcmdobG9va3VwU2VydmljZSwgcHJpdmF0ZSBtZXNzYWdlU2VydmljZTogTWVzc2FnZVNlcnZpY2UpIHtcclxuICAgIHN1cGVyKCk7XHJcbiAgfVxyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICAgIHRoaXMudG9wTm9kZSA9IFt7XHJcbiAgICAgIGFiYnJldmlhdGlvbjogJycsXHJcbiAgICAgIG5hbWU6ICdPcmdhbml6YXRpb24gSGllcmFyY2h5JyxcclxuICAgICAgdGV4dDogJ09yZ2FuaXphdGlvbiBIaWVyYXJjaHknLFxyXG4gICAgICBsYXN0TmFtZTogJzMxMDIwMTZfUFQyMScsXHJcbiAgICAgIGlzY2hpbGQ6ICcxJyxcclxuICAgICAgY2hpbGRfbmFtZTogJ2NvbXBhbnknLFxyXG4gICAgICBjb2RlOiAnQycsXHJcbiAgICAgIGlkOiAtMjAwMDAsXHJcbiAgICAgIGxldmVsOiAnMScsXHJcbiAgICAgIGNoaWxkcmVuOiBbXSxcclxuICAgICAgaWNvbjogJ21hdGVyaWFsLWljb25zIG1kaSBtZGktZmlsZS10cmVlIGljb250cmVlJyxcclxuICAgICAgc3RhdGU6IHsgb3BlbmVkOiB0cnVlLCBkaXNhYmxlZDogdHJ1ZSB9XHJcbiAgICB9XTtcclxuICAgIHRoaXMuaW5pdGlhbGl6ZVBhcmFtcygpO1xyXG4gIH1cclxuXHJcbiAgbmdPbkNoYW5nZXMoY2hhbmdlczogU2ltcGxlQ2hhbmdlcykge1xyXG5cclxuICB9XHJcblxyXG4gIGluaXRpYWxpemVQYXJhbXMoKSB7XHJcbiAgICBjb25zdCBkZWZhdWx0bGV2ZWxDb2RlID0gdGhpcy50cmVlUmVxdWVzdC5wYXJhbXMuZ2V0KCdkZWZhdWx0bGV2ZWwnKSAhPT0gbnVsbCA/XHJcbiAgICAgIHRoaXMudHJlZVJlcXVlc3QucGFyYW1zLmdldCgnZGVmYXVsdGxldmVsJykgOiAnJztcclxuXHJcbiAgICAvLyB0c2xpbnQ6ZGlzYWJsZS1uZXh0LWxpbmU6IHByZWZlci1mb3Itb2ZcclxuICAgIGZvciAobGV0IGkgPSAwOyBpIDwgdGhpcy5vcmdoTGV2ZWwubGVuZ3RoOyBpKyspIHtcclxuICAgICAgY29uc3QgbCA9IHRoaXMub3JnaExldmVsW2ldO1xyXG4gICAgICBpZiAoZGVmYXVsdGxldmVsQ29kZS50b0xvd2VyQ2FzZSgpID09PSBsLnNob3J0Q29kZS50b0xvd2VyQ2FzZSgpKSB7XHJcbiAgICAgICAgdGhpcy5kZWZhdWx0T3JnaExldmVsID0gbC52YWx1ZTtcclxuICAgICAgICBicmVhaztcclxuICAgICAgfVxyXG4gICAgfVxyXG5cclxuXHJcbiAgICBjb25zdCBhbGxvd2VkbGV2ZWxDb2RlID0gdGhpcy50cmVlUmVxdWVzdC5wYXJhbXMuZ2V0KCdhbGxvd2VkbGV2ZWwnKSAhPT0gbnVsbCA/XHJcbiAgICAgIHRoaXMudHJlZVJlcXVlc3QucGFyYW1zLmdldCgnYWxsb3dlZGxldmVsJykgOiAnRFQnO1xyXG4gICAgLy8gdHNsaW50OmRpc2FibGUtbmV4dC1saW5lOiBwcmVmZXItZm9yLW9mXHJcbiAgICBmb3IgKGxldCBpID0gMDsgaSA8IHRoaXMub3JnaExldmVsLmxlbmd0aDsgaSsrKSB7XHJcbiAgICAgIGNvbnN0IGwgPSB0aGlzLm9yZ2hMZXZlbFtpXTtcclxuICAgICAgaWYgKGFsbG93ZWRsZXZlbENvZGUudG9Mb3dlckNhc2UoKSA9PT0gbC5zaG9ydENvZGUudG9Mb3dlckNhc2UoKSkge1xyXG4gICAgICAgIHRoaXMuYWxsb3dlZGxldmVsID0gbC52YWx1ZTtcclxuICAgICAgfVxyXG4gICAgfVxyXG5cclxuICAgIHRoaXMuaXNmcm9tbG9va3VwID0gdGhpcy50cmVlUmVxdWVzdC5wYXJhbXMuZ2V0KCdpc2Zyb21sb29rdXAnKSAhPT0gbnVsbCA/XHJcbiAgICAgIHRoaXMudHJlZVJlcXVlc3QucGFyYW1zLmdldCgnaXNmcm9tbG9va3VwJykgYXMgdW5rbm93biBhcyBib29sZWFuIDogdHJ1ZTtcclxuXHJcbiAgICB0aGlzLmVmZmRhdGVmaWx0ZXIgPSB0aGlzLnRyZWVSZXF1ZXN0LnBhcmFtcy5nZXQoJ2VmZmRhdGVmaWx0ZXInKSAhPT0gbnVsbCA/XHJcbiAgICAgIHRoaXMudHJlZVJlcXVlc3QucGFyYW1zLmdldCgnZWZmZGF0ZWZpbHRlcicpIGFzIHVua25vd24gYXMgYm9vbGVhbiA6IGZhbHNlO1xyXG4gICAgdGhpcy5saXNSZXF1ZXN0ID0gT2JqZWN0LmFzc2lnbih7fSwgdGhpcy50cmVlUmVxdWVzdCk7XHJcbiAgICB0aGlzLmxpc1JlcXVlc3QucGFyYW1zID0gdGhpcy5saXNSZXF1ZXN0LnBhcmFtcy5zZXQoJ2Zvcm1hdCcsICdsaXN0Jyk7XHJcbiAgfVxyXG5cclxuICByZXNldCA9ICgpID0+IHtcclxuXHJcbiAgfVxyXG5cclxuICBsb29rdXBFdmVudCA9ICh2YWx1ZSkgPT4ge1xyXG4gICAgc3dpdGNoICh2YWx1ZSkge1xyXG4gICAgICBjYXNlIEVBY3Rpb24uQUREOlxyXG4gICAgICAgIGlmICh0aGlzLmFsbG93TXVsdGlwbGVTZWxlY3Rpb24pIHtcclxuICAgICAgICAgIHRoaXMuc2VsZWN0ZWRub2RlcyA9ICh0aGlzLnNlbGVjdGVkbm9kZXMgPT09IHVuZGVmaW5lZCkgPyBbXSA6IHRoaXMuc2VsZWN0ZWRub2RlcztcclxuICAgICAgICAgICh0aGlzLnNlbGVjdGVkbm9kZXMgYXMgQXJyYXk8Q29kZT4pLnB1c2godGhpcy5yZXN1bHQpO1xyXG4gICAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgICAodGhpcy5zZWxlY3RlZG5vZGVzIGFzIENvZGUpID0gdGhpcy5yZXN1bHQ7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIHRoaXMucmVnaXN0ZXJPbkNoYW5nZUZuKHRoaXMucmVzdWx0KTtcclxuICAgICAgICBicmVhaztcclxuICAgICAgY2FzZSBFQWN0aW9uLkFVVE9DT01QTEVURUlOSVQ6XHJcbiAgICAgICAgbGV0IGxzdFBhcmFtcyA9IG5ldyBIdHRwUGFyYW1zKCk7XHJcbiAgICAgICAgbHN0UGFyYW1zID0gdGhpcy5saXNSZXF1ZXN0LnBhcmFtcztcclxuICAgICAgICBpZiAobHN0UGFyYW1zLmhhcygnZGVmYXVsdGxldmVsJykpXHJcbiAgICAgICAgICBsc3RQYXJhbXMgPSBsc3RQYXJhbXMuZGVsZXRlKCdkZWZhdWx0bGV2ZWwnKTtcclxuICAgICAgICB0aGlzLmxpc1JlcXVlc3QucGFyYW1zID0gbHN0UGFyYW1zLmFwcGVuZCgnZGVmYXVsdGxldmVsJywgJ0RUJyk7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGNhc2UgRUFjdGlvbi5QQU5FTE9QRU46XHJcbiAgICAgICAgdGhpcy50cmVlVmlldygpO1xyXG4gICAgICAgIHRoaXMucmVzZXRTZWFyY2goKTtcclxuICAgICAgICB0aGlzLmhlbHBlci5tdWx0aUxpbmd1YWxSZXNvdXJjZSh0aGlzLnJlc291cmNlUmVxdWVzdCkuc3Vic2NyaWJlKChyZXNwb25zZSkgPT4ge1xyXG4gICAgICAgICAgdGhpcy5yZXNvdXJjZSA9IHJlc3BvbnNlLl9lbWJlZGRlZC5wYWdlUmVzb3VyY2VzO1xyXG4gICAgICAgIH0pO1xyXG4gICAgICAgIHRoaXMuaXNQYW5lbE9wZW4xID0gdHJ1ZTtcclxuICAgICAgICBicmVhaztcclxuICAgICAgY2FzZSBFQWN0aW9uLlJFTU9WRTpcclxuICAgICAgICBpZiAodGhpcy5sb29rdXBUeXBlID09PSBFTG9va3VwVHlwZS5TSU5HTEUpIHtcclxuICAgICAgICAgIHRoaXMucmVzdWx0ID0geyBzaG9ydENvZGU6ICcnLCBpZDogMCwgZGVzYzogJycgfSBhcyBDb2RlO1xyXG4gICAgICAgICAgdGhpcy5yZWdpc3Rlck9uQ2hhbmdlRm4odGhpcy5yZXN1bHQpO1xyXG4gICAgICAgIH1cclxuICAgICAgICBicmVhaztcclxuICAgICAgZGVmYXVsdDpcclxuICAgICAgICBicmVhaztcclxuICAgIH1cclxuICB9XHJcblxyXG4gIG9wZW5lZENoYW5nZSA9IChldmVudCkgPT4ge1xyXG4gIH1cclxuXHJcbiAgd3JpdGVWYWx1ZSh2YWw6IGFueSk6IHZvaWQge1xyXG4gICAgaWYgKHZhbCkge1xyXG4gICAgICB0aGlzLnJlc3VsdFZhbHVlID0gdmFsO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy5yZXN1bHRWYWx1ZSA9IHRoaXMubG9va3VwVHlwZSA9PT0gRUxvb2t1cFR5cGUuTVVMVEkgPyBbXSA6IHt9O1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgcmVnaXN0ZXJPbkNoYW5nZShmbjogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLnJlZ2lzdGVyT25DaGFuZ2VGbiA9IGZuO1xyXG4gIH1cclxuXHJcbiAgcmVnaXN0ZXJPblRvdWNoZWQoZm46IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5yZWdpc3Rlck9uVG91Y2hGbiA9IGZuO1xyXG4gIH1cclxuXHJcbiAgZGlzcGxheUZuID0gKGNvZGU6IGFueSkgPT4ge1xyXG4gICAgaWYgKGNvZGUgJiYgKGNvZGUuc2hvcnRDb2RlIHx8IGNvZGUuZGVzYykpIHtcclxuICAgICAgcmV0dXJuIGNvZGUuc2hvcnRDb2RlICsgJyAnICsgY29kZS5kZXNjO1xyXG4gICAgfSBlbHNlIGlmIChjb2RlICYmIGNvZGUubmFtZSkge1xyXG4gICAgICByZXR1cm4gY29kZS5uYW1lO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgcmV0dXJuICcnO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgcmVzdWx0Rm9ybWF0Zm4gPSAoY29kZTogYW55KSA9PiB7XHJcbiAgICBsZXQgcmVzdWx0OiBJQ29kZXMgPSB7IGlkOiAwLCBzaG9ydENvZGU6ICcnLCBkZXNjOiAnJyB9O1xyXG4gICAgaWYgKGNvZGUgJiYgKGNvZGUuc2hvcnRDb2RlIHx8IGNvZGUuZGVzYykpIHtcclxuICAgICAgcmVzdWx0LmlkID0gY29kZS5pZDtcclxuICAgICAgcmVzdWx0LnNob3J0Q29kZSA9IGNvZGUuc2hvcnRDb2RlO1xyXG4gICAgICByZXN1bHQuZGVzYyA9IGNvZGUuZGVzYztcclxuICAgIH0gZWxzZSBpZiAoY29kZSAmJiBjb2RlLmxhc3ROYW1lKSB7XHJcbiAgICAgIHJlc3VsdC5pZCA9IHBhcnNlSW50KGNvZGUuZW50aXR5aWQpO1xyXG4gICAgICByZXN1bHQuc2hvcnRDb2RlID0gY29kZS5hYmJyZXZpYXRpb247XHJcbiAgICAgIHJlc3VsdC5kZXNjID0gY29kZS5sYXN0TmFtZTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHJlc3VsdCA9IGNvZGU7XHJcbiAgICB9XHJcbiAgICByZXR1cm4gcmVzdWx0O1xyXG4gIH1cclxuXHJcbiAgc2VhcmNoID0gKCkgPT4ge1xyXG4gICAgaWYgKHRoaXMuc2lkZW5hdi5vcGVuZWQpIHtcclxuICAgICAgbGV0IHBhcmFtcyA9IG5ldyBIdHRwUGFyYW1zKCk7XHJcbiAgICAgIHBhcmFtcyA9IHBhcmFtcy5hcHBlbmQoJ2Zvcm1hdCcsIHRoaXMuY3VycmVudFZpZXcgPT09IFZpZXcuVFJFRSA/ICd1eCcgOiAnbGlzdCcpO1xyXG4gICAgICAvL1N0YXJ0IE5vdCByZXF1aXJlZCB3aGlsZSBzZWFyY2hcclxuICAgICAgcGFyYW1zID0gcGFyYW1zLmFwcGVuZCgnZGVmYXVsdGxldmVsJywgJ0RUJyk7XHJcbiAgICAgIC8vRW5kIE5vdCByZXF1aXJlZCB3aGlsZSBzZWFyY2hcclxuICAgICAgcGFyYW1zID0gcGFyYW1zLmFwcGVuZCgnc2VhcmNobGV2ZWwnLCBnZXROb2RlTGV2ZWxOYW1lKHRoaXMub3JnaExldmVsLCB0aGlzLm9yZ2hMZXZlbFNlYXJjaCwgJ2xldmVsJykuc2hvcnRDb2RlKTtcclxuICAgICAgcGFyYW1zID0gcGFyYW1zLmFwcGVuZCgnY2l0eW5hbWUnLCB0aGlzLm9yZ2hDaXR5KTtcclxuICAgICAgcGFyYW1zID0gcGFyYW1zLmFwcGVuZCgnemlwY29kZScsIHRoaXMub3JnaFppcENvZGUpO1xyXG4gICAgICBwYXJhbXMgPSBwYXJhbXMuYXBwZW5kKCdsb29rdXBzdHJpbmcnLCB0aGlzLnRleHRTZWFyY2gpO1xyXG4gICAgICBwYXJhbXMgPSBwYXJhbXMuYXBwZW5kKCdzdGF0ZWlkJywgKHRoaXMuc3RhdGUgIT09IHVuZGVmaW5lZCAmJiB0aGlzLnN0YXRlLmlkID49IDApID9cclxuICAgICAgICB0aGlzLnN0YXRlLmlkLnRvU3RyaW5nKCkgOiAnMCcpO1xyXG4gICAgICAvL1N0YXJ0IE5vdCByZXF1aXJlZCB3aGlsZSBzZWFyY2hcclxuICAgICAgaWYgKHRoaXMuY3VycmVudFZpZXcgPT09IFZpZXcuVFJFRSkge1xyXG4gICAgICAgIGZvciAobGV0IGkgPSAwOyBpIDwgdGhpcy5vcmdoTGV2ZWwubGVuZ3RoOyBpKyspIHtcclxuICAgICAgICAgIGlmICh0aGlzLmRlZmF1bHRPcmdoTGV2ZWwgPT09IHRoaXMub3JnaExldmVsW2ldLnZhbHVlKSB7XHJcbiAgICAgICAgICAgIHBhcmFtcyA9IHBhcmFtcy5zZXQoJ2RlZmF1bHRsZXZlbCcsIHRoaXMub3JnaExldmVsW2ldLnNob3J0Q29kZSk7XHJcbiAgICAgICAgICAgIGJyZWFrO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuICAgICAgfSBlbHNlIHtcclxuICAgICAgICBpZiAocGFyYW1zLmhhcygnZGVmYXVsdGxldmVsJykpXHJcbiAgICAgICAgICBwYXJhbXMgPSBwYXJhbXMuZGVsZXRlKCdkZWZhdWx0bGV2ZWwnKTtcclxuICAgICAgICBwYXJhbXMgPSBwYXJhbXMuYXBwZW5kKCdkZWZhdWx0bGV2ZWwnLCBnZXROb2RlTGV2ZWxOYW1lKHRoaXMub3JnaExldmVsLCB0aGlzLm9yZ2hMZXZlbFNlYXJjaCwgJ2xldmVsJykuc2hvcnRDb2RlKTtcclxuICAgICAgfVxyXG4gICAgICBwYXJhbXMgPSBwYXJhbXMuYXBwZW5kKCdhbGxvd2VkbGV2ZWwnLCAnRFQnKTtcclxuICAgICAgZm9yIChsZXQgaSA9IDA7IGkgPCB0aGlzLm9yZ2hMZXZlbC5sZW5ndGg7IGkrKykge1xyXG4gICAgICAgIGlmICh0aGlzLmFsbG93ZWRsZXZlbCA9PT0gdGhpcy5vcmdoTGV2ZWxbaV0udmFsdWUpIHtcclxuICAgICAgICAgIHBhcmFtcyA9IHBhcmFtcy5zZXQoJ2FsbG93ZWRsZXZlbCcsIHRoaXMub3JnaExldmVsW2ldLnNob3J0Q29kZSk7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICAgIC8vRW5kIE5vdCByZXF1aXJlZCB3aGlsZSBzZWFyY2hcclxuICAgICAgcGFyYW1zID0gcGFyYW1zLmFwcGVuZCgnaXNmcm9tbG9va3VwJywgdGhpcy5pc2Zyb21sb29rdXAudG9TdHJpbmcoKSk7XHJcbiAgICAgIHBhcmFtcyA9IHBhcmFtcy5hcHBlbmQoJ2VmZmRhdGVmaWx0ZXInLCB0aGlzLmVmZmRhdGVmaWx0ZXIudG9TdHJpbmcoKSk7XHJcbiAgICAgIGlmICh0aGlzLmN1cnJlbnRTZWxlY3RlZE5vZGUpIHtcclxuICAgICAgICBwYXJhbXMgPSBwYXJhbXMuYXBwZW5kKCd0cmVlbm9kZScsIHRoaXMuY3VycmVudFNlbGVjdGVkTm9kZS5jb2RlKTtcclxuICAgICAgICBwYXJhbXMgPSBwYXJhbXMuYXBwZW5kKCdub2RlaWQnLCB0aGlzLmN1cnJlbnRTZWxlY3RlZE5vZGUuaWQudG9TdHJpbmcoKSk7XHJcbiAgICAgIH1cclxuICAgICAgdGhpcy50cmVlUmVxdWVzdC5wYXJhbXMgPSBwYXJhbXM7XHJcbiAgICAgIGlmICh0aGlzLmN1cnJlbnRWaWV3ID09PSBWaWV3LlRSRUUpIHtcclxuICAgICAgICB0aGlzLnJlbG9hZFRyZWUgPSB0cnVlO1xyXG4gICAgICAgIHNldFRpbWVvdXQoKCkgPT4ge1xyXG4gICAgICAgICAgdGhpcy5yZWxvYWRUcmVlID0gZmFsc2U7XHJcbiAgICAgICAgfSk7XHJcbiAgICAgICAgdGhpcy50cmVlcmVzdWx0ID0gdW5kZWZpbmVkO1xyXG4gICAgICB9XHJcbiAgICAgIGVsc2Uge1xyXG4gICAgICAgIHRoaXMuY3VycmVudFZpZXcgPSB1bmRlZmluZWQ7XHJcbiAgICAgICAgc2V0VGltZW91dCgoKSA9PiB7XHJcbiAgICAgICAgICB0aGlzLmN1cnJlbnRWaWV3ID0gVmlldy5HUklEXHJcbiAgICAgICAgfSk7XHJcbiAgICAgIH1cclxuICAgICAgdGhpcy5zaWRlbmF2LmNsb3NlKCk7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLnNpZGVuYXYub3BlbigpO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgYWN0aW9uQ2hhbmdlID0gKGV2ZW50OiBFQWN0aW9uKSA9PiB7XHJcbiAgICBzd2l0Y2ggKGV2ZW50KSB7XHJcbiAgICAgIGNhc2UgRUFjdGlvbi5TRUxFQ1Q6XHJcblxyXG4gICAgICAgIGlmIChnZXROb2RlTGV2ZWxOYW1lKHRoaXMub3JnaExldmVsLCB0aGlzLmN1cnJlbnRTZWxlY3RlZE5vZGUuY29kZSwgJ2NvZGUnKS52YWx1ZSA9PT0gdGhpcy5hbGxvd2VkbGV2ZWwpIHtcclxuICAgICAgICAgIHRoaXMucmVzdWx0ID0gdGhpcy5zZWxlY3RlZG5vZGVzO1xyXG4gICAgICAgICAgaWYgKHRoaXMuaXNmcm9tbG9va3VwKSB7IHRoaXMuaXNQYW5lbE9wZW4xID0gZmFsc2U7IH1cclxuXHJcbiAgICAgICAgICBpZiAodGhpcy5yZXN1bHQgJiYgdGhpcy5yZXN1bHQuaWQgPiAwKSB7XHJcbiAgICAgICAgICAgIHRoaXMucmVnaXN0ZXJPbkNoYW5nZUZuKHRoaXMucmVzdWx0KTtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGNhc2UgRUFjdGlvbi5SRU1PVkU6XHJcbiAgICAgICAgdGhpcy5yZWdpc3Rlck9uQ2hhbmdlRm4odGhpcy5yZXN1bHQpO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBjYXNlIEVBY3Rpb24uT05SRUFEWTpcclxuICAgICAgICBjb25zdCB0cmVlUmVzcG9uc2UgPSB0aGlzLnRyZWVEYXRhO1xyXG4gICAgICAgIGNvbnN0IGRlZmF1bHRsZXZlbENvZGUgPSB0cmVlUmVzcG9uc2VbJ3NlbGVjdGVkbGV2ZWwnXTtcclxuICAgICAgICB0aGlzLmVycm9yVGV4dCA9IHRyZWVSZXNwb25zZVsnZXJyb3JUZXh0J107XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGRlZmF1bHQ6XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICB9XHJcbiAgICB0aGlzLmFjdGlvbi5lbWl0KGV2ZW50KTtcclxuICB9XHJcblxyXG4gIHJlc2V0U2VhcmNoID0gKCkgPT4ge1xyXG4gICAgdGhpcy5vcmdoQ2l0eSA9ICcnO1xyXG4gICAgdGhpcy5vcmdoWmlwQ29kZSA9ICcnO1xyXG4gICAgdGhpcy50ZXh0U2VhcmNoID0gJyc7XHJcbiAgICB0aGlzLm9yZ2hMZXZlbFNlYXJjaCA9IDEwMDk7XHJcbiAgICB0aGlzLmRlZmF1bHRPcmdoTGV2ZWwgPSAxMDA5O1xyXG4gICAgdGhpcy5zdGF0ZSA9IHsgaWQ6IDAsIHNob3J0Q29kZTogJycsIGRlc2M6ICcnIH07XHJcbiAgICB0aGlzLmVmZmRhdGVmaWx0ZXIgPSBmYWxzZTtcclxuICAgIHRoaXMuc2VhcmNoU3BlY2lmaWNCcmFuY2ggPSBmYWxzZTtcclxuICB9XHJcbiAgc2VhcmNoQ2xpY2tGbiA9IChldmVudCkgPT4ge1xyXG4gICAgc3dpdGNoIChldmVudCkge1xyXG4gICAgICBjYXNlIFNFQVJDSEVWRU5ULkRFRkFVTFRMRVZFbDpcclxuICAgICAgICAvLyB0c2xpbnQ6ZGlzYWJsZS1uZXh0LWxpbmU6IHByZWZlci1mb3Itb2ZcclxuICAgICAgICBmb3IgKGxldCBpID0gMDsgaSA8IHRoaXMub3JnaExldmVsLmxlbmd0aDsgaSsrKSB7XHJcbiAgICAgICAgICBjb25zdCBjdXJyZW50TGV2ZWwgPSB0aGlzLm9yZ2hMZXZlbFtpXS52YWx1ZTtcclxuICAgICAgICAgIGlmIChjdXJyZW50TGV2ZWwgPT09IHRoaXMuZGVmYXVsdE9yZ2hMZXZlbCkge1xyXG4gICAgICAgICAgICBsZXQgYWxsb3dlZExldmVsVmFsdWUgPSB0aGlzLnRyZWVSZXF1ZXN0LnBhcmFtcy5oYXMoJ2FsbG93ZWRsZXZlbCcpID8gdGhpcy50cmVlUmVxdWVzdC5wYXJhbXMuZ2V0KCdhbGxvd2VkbGV2ZWwnKSA6ICdEVCc7XHJcbiAgICAgICAgICAgIHRoaXMudHJlZVJlcXVlc3QucGFyYW1zID0gbmV3IEh0dHBQYXJhbXMoKVxyXG4gICAgICAgICAgICAgIC5zZXQoJ2RlZmF1bHRsZXZlbCcsIHRoaXMub3JnaExldmVsW2ldLnNob3J0Q29kZSlcclxuICAgICAgICAgICAgICAuc2V0KCdmb3JtYXQnLCB0aGlzLmN1cnJlbnRWaWV3ID09PSBWaWV3LlRSRUUgPyAndXgnIDogJ2xpc3QnKVxyXG4gICAgICAgICAgICAgIC5zZXQoJ2FsbG93ZWRsZXZlbCcsIGFsbG93ZWRMZXZlbFZhbHVlKVxyXG4gICAgICAgICAgICAgIC5zZXQoJ2lzZnJvbWxvb2t1cCcsICd0cnVlJylcclxuICAgICAgICAgICAgICAuc2V0KCdlZmZkYXRlZmlsdGVyJywgJ2ZhbHNlJyk7XHJcbiAgICAgICAgICAgIHRoaXMucmVsb2FkVHJlZSA9IHRydWU7XHJcbiAgICAgICAgICAgIHRoaXMub3JnaENpdHkgPSAnJztcclxuICAgICAgICAgICAgdGhpcy5vcmdoWmlwQ29kZSA9ICcnO1xyXG4gICAgICAgICAgICB0aGlzLnRleHRTZWFyY2ggPSAnJztcclxuICAgICAgICAgICAgdGhpcy5zdGF0ZSA9IHsgaWQ6IDAsIHNob3J0Q29kZTogJycsIGRlc2M6ICcnIH07XHJcbiAgICAgICAgICAgIHNldFRpbWVvdXQoKCkgPT4ge1xyXG4gICAgICAgICAgICAgIHRoaXMucmVsb2FkVHJlZSA9IGZhbHNlO1xyXG4gICAgICAgICAgICB9KTtcclxuICAgICAgICAgICAgdGhpcy5zaWRlbmF2LmNsb3NlKCk7XHJcbiAgICAgICAgICAgIGJyZWFrO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuICAgICAgICBicmVhaztcclxuICAgICAgY2FzZSBTRUFSQ0hFVkVOVC5TUEVDSUZJQ0JSQU5DSDpcclxuICAgICAgICBpZiAodGhpcy5zZWFyY2hTcGVjaWZpY0JyYW5jaCkge1xyXG4gICAgICAgICAgaWYgKHRoaXMuY3VycmVudFNlbGVjdGVkTm9kZSAhPT0gdW5kZWZpbmVkICYmIHRoaXMuY3VycmVudFNlbGVjdGVkTm9kZS5pZCA+IDApIHtcclxuICAgICAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgICAgIHRoaXMubWVzc2FnZVNlcnZpY2UuRXJyb3IodGhpcy5yZXNvdXJjZS5icmFuY2hzZWxlY3Rpb24uZGVzY3JpcHRpb24pO1xyXG4gICAgICAgICAgICBzZXRUaW1lb3V0KCgpID0+IHtcclxuICAgICAgICAgICAgICB0aGlzLnNlYXJjaFNwZWNpZmljQnJhbmNoID0gZmFsc2U7XHJcbiAgICAgICAgICAgIH0sIDApO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuICAgICAgICBicmVhaztcclxuICAgICAgZGVmYXVsdDpcclxuICAgICAgICBicmVhaztcclxuICAgIH1cclxuICAgIHRoaXMudHJlZXJlc3VsdCA9IHVuZGVmaW5lZDtcclxuICB9XHJcblxyXG4gIHRyZWVWaWV3ID0gKGlzU3dpdGNoOiBib29sZWFuID0gZmFsc2UpID0+IHtcclxuICAgIHRoaXMuY3VycmVudFZpZXcgPSBWaWV3LlRSRUU7XHJcbiAgICB0aGlzLmRlZmF1bHRPcmdoTGV2ZWxEaXNhYmxlZCA9IGZhbHNlO1xyXG4gICAgdGhpcy5zZWFyY2hTcGVjaWZpY0JyYW5jaERpc2FibGVkID0gZmFsc2U7XHJcbiAgICBsZXQgcGFyYW1zID0gbmV3IEh0dHBQYXJhbXMoKTtcclxuICAgIHBhcmFtcyA9IHBhcmFtcy5hcHBlbmQoJ2Zvcm1hdCcsICd1eCcpO1xyXG5cclxuICAgIGlmIChpc1N3aXRjaCkge1xyXG4gICAgICB0aGlzLmdldFZpZXdTd2l0Y2hTZWFyY2hQYXJhbXMocGFyYW1zKTtcclxuICAgIH1cclxuXHJcbiAgICAvLyB0c2xpbnQ6ZGlzYWJsZS1uZXh0LWxpbmU6IHByZWZlci1mb3Itb2ZcclxuICAgIGZvciAobGV0IGkgPSAwOyBpIDwgdGhpcy5vcmdoTGV2ZWwubGVuZ3RoOyBpKyspIHtcclxuICAgICAgaWYgKHRoaXMuZGVmYXVsdE9yZ2hMZXZlbCA9PT0gdGhpcy5vcmdoTGV2ZWxbaV0udmFsdWUpIHtcclxuICAgICAgICBwYXJhbXMgPSBwYXJhbXMuc2V0KCdkZWZhdWx0bGV2ZWwnLCB0aGlzLm9yZ2hMZXZlbFtpXS5zaG9ydENvZGUpO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICB9XHJcbiAgICB9XHJcblxyXG4gICAgLy8gdHNsaW50OmRpc2FibGUtbmV4dC1saW5lOiBwcmVmZXItZm9yLW9mXHJcbiAgICBmb3IgKGxldCBpID0gMDsgaSA8IHRoaXMub3JnaExldmVsLmxlbmd0aDsgaSsrKSB7XHJcbiAgICAgIGlmICh0aGlzLmFsbG93ZWRsZXZlbCA9PT0gdGhpcy5vcmdoTGV2ZWxbaV0udmFsdWUpIHtcclxuICAgICAgICBwYXJhbXMgPSBwYXJhbXMuc2V0KCdhbGxvd2VkbGV2ZWwnLCB0aGlzLm9yZ2hMZXZlbFtpXS5zaG9ydENvZGUpO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICB9XHJcbiAgICB9XHJcblxyXG4gICAgcGFyYW1zID0gcGFyYW1zLmFwcGVuZCgnaXNmcm9tbG9va3VwJywgdGhpcy5pc2Zyb21sb29rdXAudG9TdHJpbmcoKSk7XHJcbiAgICBwYXJhbXMgPSBwYXJhbXMuYXBwZW5kKCdlZmZkYXRlZmlsdGVyJywgdGhpcy5lZmZkYXRlZmlsdGVyLnRvU3RyaW5nKCkpO1xyXG5cclxuICAgIHRoaXMudHJlZVJlcXVlc3QucGFyYW1zID0gcGFyYW1zO1xyXG4gICAgdGhpcy50cmVlcmVzdWx0ID0gdW5kZWZpbmVkO1xyXG4gIH1cclxuXHJcbiAgZ3JpZFZpZXcgPSAoaXNTd2l0Y2g6IGJvb2xlYW4gPSBmYWxzZSkgPT4ge1xyXG4gICAgdGhpcy5jdXJyZW50VmlldyA9IFZpZXcuR1JJRDtcclxuICAgIHRoaXMuZGVmYXVsdE9yZ2hMZXZlbERpc2FibGVkID0gdHJ1ZTtcclxuICAgIHRoaXMuc2VhcmNoU3BlY2lmaWNCcmFuY2hEaXNhYmxlZCA9IHRydWU7XHJcbiAgICBsZXQgcGFyYW1zID0gbmV3IEh0dHBQYXJhbXMoKTtcclxuICAgIHBhcmFtcyA9IHBhcmFtcy5zZXQoJ2Zvcm1hdCcsICdsaXN0Jyk7XHJcblxyXG4gICAgaWYgKGlzU3dpdGNoKSB7XHJcbiAgICAgIHRoaXMuZ2V0Vmlld1N3aXRjaFNlYXJjaFBhcmFtcyhwYXJhbXMpO1xyXG4gICAgfVxyXG4gICAgaWYgKHBhcmFtcy5oYXMoJ2RlZmF1bHRsZXZlbCcpKVxyXG4gICAgICBwYXJhbXMgPSBwYXJhbXMuZGVsZXRlKCdkZWZhdWx0bGV2ZWwnKTtcclxuICAgIHBhcmFtcyA9IHBhcmFtcy5hcHBlbmQoJ2RlZmF1bHRsZXZlbCcsIGdldE5vZGVMZXZlbE5hbWUodGhpcy5vcmdoTGV2ZWwsIHRoaXMub3JnaExldmVsU2VhcmNoLCAnbGV2ZWwnKS5zaG9ydENvZGUpO1xyXG5cclxuICAgIC8vIHRzbGludDpkaXNhYmxlLW5leHQtbGluZTogcHJlZmVyLWZvci1vZlxyXG4gICAgZm9yIChsZXQgaSA9IDA7IGkgPCB0aGlzLm9yZ2hMZXZlbC5sZW5ndGg7IGkrKykge1xyXG4gICAgICBpZiAodGhpcy5hbGxvd2VkbGV2ZWwgPT09IHRoaXMub3JnaExldmVsW2ldLnZhbHVlKSB7XHJcbiAgICAgICAgcGFyYW1zID0gcGFyYW1zLnNldCgnYWxsb3dlZGxldmVsJywgdGhpcy5vcmdoTGV2ZWxbaV0uc2hvcnRDb2RlKTtcclxuICAgICAgICBicmVhaztcclxuICAgICAgfVxyXG4gICAgfVxyXG5cclxuICAgIHBhcmFtcyA9IHBhcmFtcy5hcHBlbmQoJ2lzZnJvbWxvb2t1cCcsIHRoaXMuaXNmcm9tbG9va3VwLnRvU3RyaW5nKCkpO1xyXG4gICAgLy8gcGFyYW1zID0gcGFyYW1zLmFwcGVuZCgnZWZmZGF0ZWZpbHRlcicsIHRoaXMuZWZmZGF0ZWZpbHRlci50b1N0cmluZygpKTtcclxuICAgIHRoaXMudHJlZVJlcXVlc3QucGFyYW1zID0gcGFyYW1zO1xyXG4gICAgdGhpcy5saXNSZXF1ZXN0LnBhcmFtcyA9IHBhcmFtcztcclxuICB9XHJcblxyXG4gIGdyaWRFdmVudFJlc3BvbnNlID0gKGV2KSA9PiB7XHJcbiAgICBzd2l0Y2ggKGV2LmV2ZW50dHlwZSkge1xyXG4gICAgICBjYXNlIEV2ZW50VHlwZS5DTElDSzpcclxuXHJcbiAgICAgICAgaWYgKHRoaXMuZGVmYXVsdE9yZ2hMZXZlbCA9PT0gdGhpcy5hbGxvd2VkbGV2ZWwgfHwgKGdldE5vZGVMZXZlbE5hbWUodGhpcy5vcmdoTGV2ZWwsIHRoaXMub3JnaExldmVsU2VhcmNoLCAnbGV2ZWwnKS52YWx1ZSA9PT0gdGhpcy5hbGxvd2VkbGV2ZWwgJiYgdGhpcy5jdXJyZW50VmlldyA9PT0gVmlldy5HUklEKSkge1xyXG4gICAgICAgICAgc3dpdGNoICh0aGlzLmxvb2t1cFR5cGUpIHtcclxuICAgICAgICAgICAgY2FzZSBFTG9va3VwVHlwZS5TSU5HTEU6XHJcbiAgICAgICAgICAgICAgY29uc3QgdGFyZ2V0VmFsdWU6IENvZGUgPSB7IHNob3J0Q29kZTogJycsIGRlc2M6ICcnLCBpZDogLTEsIHRhYmxlOiAnJyB9O1xyXG4gICAgICAgICAgICAgIGlmIChldi5kYXRhICE9PSB1bmRlZmluZWQgJiYgZXYuZGF0YS5lbnRpdHlpZCA+PSAwKSB7XHJcbiAgICAgICAgICAgICAgICB0YXJnZXRWYWx1ZS5pZCA9IGV2LmRhdGEuZW50aXR5aWQgYXMgbnVtYmVyO1xyXG4gICAgICAgICAgICAgICAgdGFyZ2V0VmFsdWUuZGVzYyA9IGV2LmRhdGEubmFtZTtcclxuICAgICAgICAgICAgICAgIHRhcmdldFZhbHVlLnNob3J0Q29kZSA9ICcnO1xyXG4gICAgICAgICAgICAgIH1cclxuICAgICAgICAgICAgICB0aGlzLnJlc3VsdCA9IHRhcmdldFZhbHVlO1xyXG4gICAgICAgICAgICAgIHRoaXMuY3VycmVudFNlbGVjdGVkTm9kZSA9IG51bGw7XHJcbiAgICAgICAgICAgICAgdGhpcy5zaG93U2VsZWN0ZWQodGFyZ2V0VmFsdWUsIHRydWUpO1xyXG4gICAgICAgICAgICAgIGlmICh0aGlzLnJlc3VsdCAmJiB0aGlzLnJlc3VsdC5pZCA+IDApIHtcclxuICAgICAgICAgICAgICAgIHRoaXMucmVnaXN0ZXJPbkNoYW5nZUZuKHRoaXMucmVzdWx0KTtcclxuICAgICAgICAgICAgICB9XHJcbiAgICAgICAgICAgICAgYnJlYWs7XHJcbiAgICAgICAgICAgIGRlZmF1bHQ6XHJcbiAgICAgICAgICAgICAgYnJlYWs7XHJcbiAgICAgICAgICB9XHJcblxyXG4gICAgICAgICAgaWYgKHRoaXMuaXNmcm9tbG9va3VwKSB7IHRoaXMuaXNQYW5lbE9wZW4xID0gZmFsc2U7IH1cclxuICAgICAgICB9IC8vIHRoaXMuc2V0UmVzdWx0KGV2LmRhdGEpO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBkZWZhdWx0OlxyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgc2V0RGlzYWJsZWRTdGF0ZShib29sVik6IHZvaWQge1xyXG4gICAgdGhpcy5kaXNhYmxlZCA9IGJvb2xWO1xyXG4gIH1cclxuXHJcbiAgc2hvd1NlbGVjdGVkID0gKG5vZGUsIHNlbGVjdGVkKSA9PiB7XHJcbiAgICBpZiAoKG5vZGUubmFtZSAhPT0gJ09yZ2FuaXphdGlvbiBIaWVyYXJjaHknKSB8fCAobm9kZS5sYXN0bmFtZSAhPT0gJzMxMDIwMTZfUFQyMScpKSB7XHJcbiAgICAgIGlmICh0aGlzLmlzZnJvbWxvb2t1cCkge1xyXG4gICAgICAgIGlmICh0aGlzLmFsbG93TXVsdGlwbGVTZWxlY3Rpb24pIHtcclxuICAgICAgICAgIGlmIChzZWxlY3RlZCkge1xyXG4gICAgICAgICAgICB0aGlzLnNlbGVjdGVkbm9kZXMgPSAodGhpcy5zZWxlY3RlZG5vZGVzID09PSB1bmRlZmluZWQpID8gW10gOiB0aGlzLnNlbGVjdGVkbm9kZXM7XHJcbiAgICAgICAgICAgICh0aGlzLnNlbGVjdGVkbm9kZXMgYXMgQXJyYXk8Q29kZT4pLnB1c2gobm9kZSk7XHJcbiAgICAgICAgICB9IGVsc2Uge1xyXG4gICAgICAgICAgICBpZiAodGhpcy5zZWxlY3RlZG5vZGVzICE9PSB1bmRlZmluZWQpIHtcclxuICAgICAgICAgICAgICBjb25zdCBpbmRleCA9ICh0aGlzLnNlbGVjdGVkbm9kZXMgYXMgQXJyYXk8Q29kZT4pLmluZGV4T2Yobm9kZSk7XHJcbiAgICAgICAgICAgICAgKHRoaXMuc2VsZWN0ZWRub2RlcyBhcyBBcnJheTxDb2RlPikuc3BsaWNlKGluZGV4LCAxKTtcclxuICAgICAgICAgICAgfVxyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgICAodGhpcy5zZWxlY3RlZG5vZGVzIGFzIENvZGUpID0gbm9kZTtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuXHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBnZXRWaWV3U3dpdGNoU2VhcmNoUGFyYW1zID0gKHBhcmFtcykgPT4ge1xyXG4gICAgcGFyYW1zID0gcGFyYW1zLmFwcGVuZCgnc2VhcmNobGV2ZWwnLCBnZXROb2RlTGV2ZWxOYW1lKHRoaXMub3JnaExldmVsLCB0aGlzLm9yZ2hMZXZlbFNlYXJjaCwgJ2xldmVsJykuc2hvcnRDb2RlKTtcclxuICAgIHBhcmFtcyA9IHBhcmFtcy5hcHBlbmQoJ2NpdHluYW1lJywgdGhpcy5vcmdoQ2l0eSk7XHJcbiAgICBwYXJhbXMgPSBwYXJhbXMuYXBwZW5kKCd6aXBjb2RlJywgdGhpcy5vcmdoWmlwQ29kZSk7XHJcbiAgICBwYXJhbXMgPSBwYXJhbXMuYXBwZW5kKCdsb29rdXBzdHJpbmcnLCB0aGlzLnRleHRTZWFyY2gpO1xyXG4gICAgcGFyYW1zID0gcGFyYW1zLmFwcGVuZCgnc3RhdGVpZCcsICh0aGlzLnN0YXRlICE9PSB1bmRlZmluZWQgJiYgdGhpcy5zdGF0ZS5pZCA+PSAwKSA/XHJcbiAgICAgIHRoaXMuc3RhdGUuaWQudG9TdHJpbmcoKSA6ICcwJyk7XHJcbiAgICBpZiAodGhpcy5jdXJyZW50U2VsZWN0ZWROb2RlICYmIHRoaXMuY3VycmVudFZpZXcgPT09IFZpZXcuVFJFRSkge1xyXG4gICAgICBwYXJhbXMgPSBwYXJhbXMuYXBwZW5kKCd0cmVlbm9kZScsIHRoaXMuY3VycmVudFNlbGVjdGVkTm9kZS5jb2RlKTtcclxuICAgICAgcGFyYW1zID0gcGFyYW1zLmFwcGVuZCgnbm9kZWlkJywgdGhpcy5jdXJyZW50U2VsZWN0ZWROb2RlLmlkLnRvU3RyaW5nKCkpO1xyXG4gICAgfVxyXG4gIH1cclxufVxyXG5cclxuZnVuY3Rpb24gZ2V0Tm9kZUxldmVsTmFtZShvcHRpb25zLCB2YWx1ZSwga2V5ID0gJ2xldmVsJykge1xyXG4gIGxldCBsZXZlbDogT3JnaEVudGl0eTtcclxuXHJcbiAgc3dpdGNoIChrZXkpIHtcclxuICAgIGNhc2UgJ2NvZGUnOlxyXG4gICAgICAvLyB0c2xpbnQ6ZGlzYWJsZS1uZXh0LWxpbmU6IHByZWZlci1mb3Itb2ZcclxuICAgICAgZm9yIChsZXQgaSA9IDA7IGkgPCBvcHRpb25zLmxlbmd0aDsgaSsrKSB7XHJcbiAgICAgICAgY29uc3Qgb3B0ID0gb3B0aW9uc1tpXTtcclxuICAgICAgICBpZiAob3B0LnNob3J0Q29kZSA9PT0gdmFsdWUpIHtcclxuICAgICAgICAgIGxldmVsID0gb3B0O1xyXG4gICAgICAgICAgYnJlYWs7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICAgIGJyZWFrO1xyXG4gICAgY2FzZSAnbGV2ZWwnOlxyXG5cclxuICAgICAgLy8gdHNsaW50OmRpc2FibGUtbmV4dC1saW5lOiBwcmVmZXItZm9yLW9mXHJcbiAgICAgIGZvciAobGV0IGkgPSAwOyBpIDwgb3B0aW9ucy5sZW5ndGg7IGkrKykge1xyXG4gICAgICAgIGNvbnN0IG9wdCA9IG9wdGlvbnNbaV07XHJcbiAgICAgICAgaWYgKG9wdC52YWx1ZSA9PT0gdmFsdWUpIHtcclxuICAgICAgICAgIGxldmVsID0gb3B0O1xyXG4gICAgICAgICAgYnJlYWs7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICBkZWZhdWx0OlxyXG4gICAgICBicmVhaztcclxuICB9XHJcbiAgcmV0dXJuIGxldmVsO1xyXG59XHJcbiJdfQ==