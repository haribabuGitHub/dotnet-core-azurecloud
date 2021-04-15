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
        _this.disableDefaultLevel = false;
        _this.orghLevelSearchDisabled = false;
        _this.allowTreeView = true;
        _this.action = new EventEmitter();
        _this.resultChange = new EventEmitter();
        _this.treeresultChange = new EventEmitter();
        _this.isSearch = false;
        _this.searchSpecificBranchDisabled = false;
        _this.defaultOrghLevelDisabled = false;
        _this.reloadTree = false;
        _this.isPanelOpen1 = false;
        _this.ViewType = View;
        _this.currentView = View.TREE;
        _this.selectedIndex = 0;
        _this.defaultParamsConfiguration = new HttpParams();
        _this.params = new HttpParams();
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
                    var lstParams = new HttpParams();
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
                        var levelParams = new HttpParams();
                        levelParams = _this.treeRequest.params;
                        if (levelParams.has('allowedlevel')) {
                            levelParams = levelParams.delete('allowedlevel');
                        }
                        _this.treeRequest.params = levelParams.append('allowedlevel', _this.level);
                    }
                    /** @type {?} */
                    var keys = _this.treeRequest.params.keys();
                    /** @type {?} */
                    var parmasConfig = new HttpParams();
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
            _this.defaultOrghLevelDisabled = _this.disableDefaultLevel;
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
        var parmasConfig = new HttpParams();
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
        { type: Component, args: [{
                    selector: 'dxc-claims-orghlookup',
                    template: "<dxc-claims-baselookup [id]=\"id\" [lookuptype]=\"lookupType\" (lookupEvent)=\"lookupEvent($event)\"\r\n  [customtoolbar]=\"true\" [defaulttoolbar]=\"false\" [custompanel]=\"true\" [mode]=\"mode\" [label]=\"label\" [key]=\"key\"\r\n  [required]=\"required\" [(result)]=\"result\" [gridmode]=\"gridMode\" [sourcerequest]=\"lisRequest\" [overridemodal]=\"true\"\r\n  [resourcerequest]=\"resourceRequest\" [displayfn]=\"displayFn\" [removeiconarialabel]=\"removeiconarialabel\"\r\n  [resultformatfn]=\"resultFormatfn\" node=\"orgHierarchy\" [disabled]=\"disabled\" #appFoo>\r\n</dxc-claims-baselookup>\r\n<dxc-claims-dialog #activationdialog arialabelledby=\"lblOrgDialogHeader\" *ngIf=\"isPanelOpen1\" isCloseVisible=\"true\"\r\n  (onCloseClick)=\"closePopup()\">\r\n  \r\n   <div>\r\n    <div class=\"modal-header pb-2 pt-2\">\r\n      <h6 class=\"modal-title ml-2\">\r\n       <dxc-claims-label id=\"lblOrgDialogHeader\" [text]=\"label\"></dxc-claims-label>\r\n      </h6>\r\n    </div>\r\n  </div>\r\n  <div class=\"modal-body\">\r\n    <div [ngClass]=\"isSearch === true ? 'mb-2 mt-2 btnhieghthdn float-right mr-1 ml-1':'mb-2 mt-2 btnhieght float-right mr-1 ml-1'\">\r\n      <dxc-claims-button id=\"search\" iconname=\"search\" [title]=\"resource?.ttsearch.description\" (onclick)=\"search()\">\r\n      </dxc-claims-button>\r\n      <div class=\"float-md-right\">\r\n        <span class=\"mr-3 mb-2 d-inline-block float-md-left\">\r\n          <dxc-claims-button id=\"treeview\" *ngIf=\"allowTreeView\" iconname=\"account_tree\" [title]=\"resource?.tttreeview.description\"\r\n            (onclick)=\"treeView(true)\">\r\n          </dxc-claims-button>\r\n          <dxc-claims-button id=\"gridview\" *ngIf=\"allowTreeView\" iconname=\"view_module\" [title]=\"resource?.ttgridview.description\"\r\n            (onclick)=\"gridView(true)\">\r\n          </dxc-claims-button>\r\n        </span>\r\n      </div>\r\n    </div>\r\n    <div>\r\n      <mat-drawer-container class=\"example-container org-search-model clear-both\" [hasBackdrop]=\"true\">\r\n        <mat-drawer #drawer class=\"example-sidenav sidenavwidth\" mode=\"over\" (openedChange)=\"openedChange($event)\">\r\n          <div class=\"container-fluid\">\r\n            <div class=\"row mb-4\">\r\n              <div class=\"col-12 mb-4\">\r\n                <div class=\"card\">\r\n                  <div class=\"card-body\">\r\n                    <dxc-claims-orghlookup-search [orghLevel]=\"orghLevel\" [(defaultOrghLevel)]=\"defaultOrghLevel\"\r\n                      [(searchSpecificBranch)]=\"searchSpecificBranch\" [(sChkFilter)]=\"effdatefilter\"\r\n                      [(orghLevelSearch)]=\"orghLevelSearch\" [(textSearch)]=\"textSearch\" [(orghCity)]=\"orghCity\"\r\n                      [(state)]=\"state\" [resource]=\"resource\" [(orghZipCode)]=\"orghZipCode\"\r\n                      (searchClick)=\"searchClickFn($event)\" (searchMainClick) =\"search()\" (escapeClose) =\"escapefromChild()\"\r\n                      [searchSpecificBranchDisabled]=\"searchSpecificBranchDisabled\"\r\n                      [defaultOrghLevelDisabled]=\"defaultOrghLevelDisabled\" [orghLevelSearchDisabled]=\"orghLevelSearchDisabled\">\r\n                    </dxc-claims-orghlookup-search>\r\n                  </div>\r\n                </div>\r\n              </div>\r\n            </div>\r\n          </div>\r\n        </mat-drawer>\r\n        <div class=\"example-sidenav-content\">\r\n          <!-- <div class=\"togglePnlColps\">\r\n            <div class=\"toggleSliderBtn\"><span (click)=\"drawer.toggle()\" title=\"Collapse\" class=\"toggleBtnBox ng-binding\"\r\n                role=\"button\" tabindex=\"0\">&lt;</span></div>\r\n          </div> -->\r\n          <div *ngIf=\"currentView === ViewType.TREE\">\r\n            <label class=\"spanNode\">{{currentLevel}}</label>\r\n            <label class=\"spanNode\" style=\"color: red; float:right;\">{{errorText}}</label>\r\n          </div>\r\n          <dxc-claims-org-tree *ngIf=\"currentView != null && currentView === ViewType.TREE\" [treerequest]=\"treeRequest\"\r\n            [allowmultipleselection]=\"allowMultipleSelection\" (action)=\"actionChange($event)\" [topnode]=\"topNode\"\r\n            [(result)]=\"treeresult\" [reload]=\"reloadTree\" [(treeData)]=\"treeData\"></dxc-claims-org-tree>\r\n          <dxc-claims-grid *ngIf=\"currentView != null && currentView === ViewType.GRID\" [gridid]=\"id\" [paging]=\"true\"\r\n            [resource]=\"resourceRequest\" (gridEvent)=\"gridEventResponse($event)\" [allowrowselection]=\"false\"\r\n            rowselection=\"0\" node=\"orgHierarchy\" [gridrequest]=\"treeRequest\" [gridstaterequest]=\"gridStateRequest\"\r\n            serversidefilter=\"false\">\r\n          </dxc-claims-grid>\r\n        </div>\r\n      </mat-drawer-container>\r\n    </div>\r\n  </div>\r\n</dxc-claims-dialog>\r\n",
                    providers: [{
                            provide: NG_VALUE_ACCESSOR,
                            useExisting: forwardRef((/**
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoib3JnaGxvb2t1cC5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL2xvb2t1cC9vcmdobG9va3VwL29yZ2hsb29rdXAuY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7OztBQUFBLE9BQU8sRUFBRSxjQUFjLEVBQUUsTUFBTSw2Q0FBNkMsQ0FBQztBQUM3RSxPQUFPLEVBQUUsaUJBQWlCLEVBQUUsTUFBTSxzQkFBc0IsQ0FBQztBQUN6RCxPQUFPLEVBQUUsU0FBUyxFQUFFLE1BQU0sbUNBQW1DLENBQUM7QUFDOUQsT0FBTyxFQUFFLFVBQVUsRUFBRSxNQUFNLHNCQUFzQixDQUFDO0FBRWxELE9BQU8sRUFBd0IsaUJBQWlCLEVBQUUsTUFBTSxnQkFBZ0IsQ0FBQztBQUN6RSxPQUFPLEVBQUUsYUFBYSxFQUFFLE1BQU0sdUJBQXVCLENBQUM7QUFDdEQsT0FBTyxFQUFZLE9BQU8sRUFBdUIsTUFBTSwrQ0FBK0MsQ0FBQztBQUV2RyxPQUFPLEVBQUUsU0FBUyxFQUFVLEtBQUssRUFBRSxVQUFVLEVBQUUsTUFBTSxFQUFFLFlBQVksRUFBRSxTQUFTLEVBQTRCLE1BQU0sZUFBZSxDQUFDO0FBQ2hJLE9BQU8sRUFBRSxXQUFXLEVBQUUsSUFBSSxFQUFFLFFBQVEsRUFBNEIsTUFBTSwrQkFBK0IsQ0FBQztBQUN0RyxPQUFPLEVBQUUsVUFBVSxFQUFFLE1BQU0sbUJBQW1CLENBQUM7QUFDL0MsT0FBTyxFQUFFLFdBQVcsRUFBRSxNQUFNLGlEQUFpRCxDQUFDOztBQUU5RSxJQUFLLElBQUk7SUFDUCxJQUFJLEdBQUE7SUFDSixJQUFJLEdBQUE7RUFDTDs7OztJQUVLLFNBQVMsR0FBc0I7SUFDbkM7UUFDRSxTQUFTLEVBQUUsR0FBRztRQUNkLEtBQUssRUFBRSxRQUFRO1FBQ2YsS0FBSyxFQUFFLElBQUk7S0FDWjtJQUNEO1FBQ0UsU0FBUyxFQUFFLElBQUk7UUFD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WUFDVCwwQ0FBMEM7WUFDMUMsS0FBSyxJQUFJLENBQUMsR0FBRyxDQUFDLEVBQUUsQ0FBQyxHQUFHLE9BQU8sQ0FBQyxNQUFNLEVBQUUsQ0FBQyxFQUFFLEVBQUU7O29CQUNqQyxHQUFHLEdBQUcsT0FBTyxDQUFDLENBQUMsQ0FBQztnQkFDdEIsSUFBSSxHQUFHLENBQUMsU0FBUyxLQUFLLEtBQUssRUFBRTtvQkFDM0IsS0FBSyxHQUFHLEdBQUcsQ0FBQztvQkFDWixNQUFNO2lCQUNQO2FBQ0Y7WUFDRCxNQUFNO1FBQ1IsS0FBSyxPQUFPO1lBRVYsMENBQTBDO1lBQzFDLEtBQUssSUFBSSxDQUFDLEdBQUcsQ0FBQyxFQUFFLENBQUMsR0FBRyxPQUFPLENBQUMsTUFBTSxFQUFFLENBQUMsRUFBRSxFQUFFOztvQkFDakMsR0FBRyxHQUFHLE9BQU8sQ0FBQyxDQUFDLENBQUM7Z0JBQ3RCLElBQUksR0FBRyxDQUFDLEtBQUssS0FBSyxLQUFLLEVBQUU7b0JBQ3ZCLEtBQUssR0FBRyxHQUFHLENBQUM7b0JBQ1osTUFBTTtpQkFDUDthQUNGO1FBQ0g7WUFDRSxNQUFNO0tBQ1Q7SUFDRCxPQUFPLEtBQUssQ0FBQztBQUNmLENBQUMiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBNZXNzYWdlU2VydmljZSB9IGZyb20gJy4vLi4vLi4vLi4vc2VydmljZXMvdG9hc3Rlci9tZXNzYWdlLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBPcmdobG9va3VwU2VydmljZSB9IGZyb20gJy4vb3JnaGxvb2t1cC5zZXJ2aWNlJztcclxuaW1wb3J0IHsgRXZlbnRUeXBlIH0gZnJvbSAnLi8uLi8uLi8uLi9tb2RlbHMvZ3JpZC9ncmlkLm1vZGVsJztcclxuaW1wb3J0IHsgSHR0cFBhcmFtcyB9IGZyb20gJ0Bhbmd1bGFyL2NvbW1vbi9odHRwJztcclxuaW1wb3J0IHsgSUNvZGVzIH0gZnJvbSAnLi8uLi8uLi8uLi9tb2RlbHMvbG9va3VwL2xvb2t1cC5tb2RlbCc7XHJcbmltcG9ydCB7IENvbnRyb2xWYWx1ZUFjY2Vzc29yLCBOR19WQUxVRV9BQ0NFU1NPUiB9IGZyb20gJ0Bhbmd1bGFyL2Zvcm1zJztcclxuaW1wb3J0IHsgQmFzZUNvbXBvbmVudCB9IGZyb20gJy4vLi4vLi4vYmFzZWNvbXBvbmVudCc7XHJcbmltcG9ydCB7IElSZXF1ZXN0LCBFQWN0aW9uLCBFTWV0aG9kLCBPcmdoRW50aXR5IH0gZnJvbSAnLi8uLi8uLi8uLi9tb2RlbHMvc3RhcnR1cC9jb25maWd1cmF0aW9uLm1vZGVsJztcclxuaW1wb3J0IHsgVHJlZU5vZGUgfSBmcm9tICcuLy4uLy4uL3RyZWUvdHJlZS5pbnRlcmZhY2UnO1xyXG5pbXBvcnQgeyBDb21wb25lbnQsIE9uSW5pdCwgSW5wdXQsIGZvcndhcmRSZWYsIE91dHB1dCwgRXZlbnRFbWl0dGVyLCBWaWV3Q2hpbGQsIE9uQ2hhbmdlcywgU2ltcGxlQ2hhbmdlcyB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBFTG9va3VwVHlwZSwgTW9kZSwgR3JpZE1vZGUsIEVVc2VyTG9va3VwT3B0aW9ucywgQ29kZSB9IGZyb20gJy4uLy4uLy4uL21vZGVscy9sb29rdXAvbG9va3VwJztcclxuaW1wb3J0IHsgTWF0U2lkZW5hdiB9IGZyb20gJ0Bhbmd1bGFyL21hdGVyaWFsJztcclxuaW1wb3J0IHsgU0VBUkNIRVZFTlQgfSBmcm9tICcuL29yZ2hsb29rdXAtc2VhcmNoL29yZ2hsb29rdXAtc2VhcmNoLmNvbXBvbmVudCc7XHJcblxyXG5lbnVtIFZpZXcge1xyXG4gIEdSSUQsXHJcbiAgVFJFRVxyXG59XHJcblxyXG5jb25zdCBvcmdoTGV2ZWw6IEFycmF5PE9yZ2hFbnRpdHk+ID0gW1xyXG4gIHtcclxuICAgIHNob3J0Q29kZTogJ0MnLFxyXG4gICAgbGFiZWw6ICdDbGllbnQnLFxyXG4gICAgdmFsdWU6IDEwMDVcclxuICB9LFxyXG4gIHtcclxuICAgIHNob3J0Q29kZTogJ0NPJyxcclxuICAgIGxhYmVsOiAnQ29tcGFueScsXHJcbiAgICB2YWx1ZTogMTAwNlxyXG4gIH0sXHJcbiAge1xyXG4gICAgc2hvcnRDb2RlOiAnTycsXHJcbiAgICBsYWJlbDogJ09wZXJhdGlvbicsXHJcbiAgICB2YWx1ZTogMTAwN1xyXG4gIH0sXHJcbiAge1xyXG4gICAgc2hvcnRDb2RlOiAnUicsXHJcbiAgICBsYWJlbDogJ1JlZ2lvbicsXHJcbiAgICB2YWx1ZTogMTAwOFxyXG4gIH0sXHJcbiAge1xyXG4gICAgc2hvcnRDb2RlOiAnRCcsXHJcbiAgICBsYWJlbDogJ0RpdmlzaW9uJyxcclxuICAgIHZhbHVlOiAxMDA5XHJcbiAgfSxcclxuICB7XHJcbiAgICBzaG9ydENvZGU6ICdMJyxcclxuICAgIGxhYmVsOiAnTG9jYXRpb24nLFxyXG4gICAgdmFsdWU6IDEwMTBcclxuICB9LFxyXG4gIHtcclxuICAgIHNob3J0Q29kZTogJ0YnLFxyXG4gICAgbGFiZWw6ICdGYWNpbGl0eScsXHJcbiAgICB2YWx1ZTogMTAxMVxyXG4gIH0sXHJcbiAge1xyXG4gICAgc2hvcnRDb2RlOiAnRFQnLFxyXG4gICAgbGFiZWw6ICdEZXBhcnRtZW50JyxcclxuICAgIHZhbHVlOiAxMDEyXHJcbiAgfVxyXG5dO1xyXG5cclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiAnZHhjLWNsYWltcy1vcmdobG9va3VwJyxcclxuICB0ZW1wbGF0ZVVybDogJy4vb3JnaGxvb2t1cC5jb21wb25lbnQuaHRtbCcsXHJcbiAgc3R5bGVVcmxzOiBbJy4vb3JnaGxvb2t1cC5jb21wb25lbnQuc2NzcyddLFxyXG4gIHByb3ZpZGVyczogW3tcclxuICAgIHByb3ZpZGU6IE5HX1ZBTFVFX0FDQ0VTU09SLFxyXG4gICAgdXNlRXhpc3Rpbmc6IGZvcndhcmRSZWYoKCkgPT4gT3JnaGxvb2t1cENvbXBvbmVudCksXHJcbiAgICBtdWx0aTogdHJ1ZVxyXG4gIH1dXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBPcmdobG9va3VwQ29tcG9uZW50IGV4dGVuZHMgQmFzZUNvbXBvbmVudFxyXG4gIGltcGxlbWVudHMgQ29udHJvbFZhbHVlQWNjZXNzb3IsIE9uSW5pdCwgT25DaGFuZ2VzIHtcclxuXHJcblxyXG4gIEBJbnB1dCgndHJlZXJlcXVlc3QnKSB0cmVlUmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgQElucHV0KCd0b3Bub2RlJykgdG9wTm9kZSA9IG5ldyBBcnJheTxUcmVlTm9kZT4oKTtcclxuICBASW5wdXQoKSBsYWJlbCA9ICdPcmdoIExvb2t1cCc7XHJcbiAgQFZpZXdDaGlsZCgnZHJhd2VyJywgeyBzdGF0aWM6IGZhbHNlIH0pIHNpZGVuYXY6IE1hdFNpZGVuYXY7XHJcbiAgQElucHV0KCdpZCcpIGlkOiBzdHJpbmc7XHJcbiAgQElucHV0KCdsb29rdXB0eXBlJykgbG9va3VwVHlwZTogRUxvb2t1cFR5cGUgPSBFTG9va3VwVHlwZS5TSU5HTEU7XHJcbiAgQElucHV0KCdhbGxvd211bHRpcGxlc2VsZWN0aW9uJykgYWxsb3dNdWx0aXBsZVNlbGVjdGlvbiA9IHRoaXMubG9va3VwVHlwZSA9PT0gRUxvb2t1cFR5cGUuU0lOR0xFID8gZmFsc2UgOiB0cnVlO1xyXG4gIEBJbnB1dCgncmVtb3ZlaWNvbmFyaWFsYWJlbCcpIHJlbW92ZWljb25hcmlhbGFiZWw6IHN0cmluZztcclxuICBASW5wdXQoJ21vZGUnKSBtb2RlOiBNb2RlID0gTW9kZS5HUklEO1xyXG4gIEBJbnB1dCgnZ3JpZG1vZGUnKSBncmlkTW9kZTogR3JpZE1vZGUgPSBHcmlkTW9kZS5NT0RBbDtcclxuICBASW5wdXQoJ2tleScpIGtleTogc3RyaW5nO1xyXG4gIEBJbnB1dCgnaXNyZXF1aXJlZCcpIHJlcXVpcmVkOiBib29sZWFuO1xyXG4gIEBJbnB1dCgpIGRpc2FibGVEZWZhdWx0TGV2ZWwgPSBmYWxzZTtcclxuICBASW5wdXQoKSBvcmdoTGV2ZWxTZWFyY2hEaXNhYmxlZCA9IGZhbHNlO1xyXG4gIEBJbnB1dCgpIGFsbG93VHJlZVZpZXcgPSB0cnVlO1xyXG4gIEBJbnB1dCgpIGdyaWRTdGF0ZVJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIEBJbnB1dCgncmVzb3VyY2VyZXF1ZXN0JykgcmVzb3VyY2VSZXF1ZXN0OiBJUmVxdWVzdDtcclxuICAgIEBJbnB1dCgnbGV2ZWwnKSBsZXZlbDogc3RyaW5nO1xyXG4gIEBPdXRwdXQoKSBhY3Rpb24gPSBuZXcgRXZlbnRFbWl0dGVyPEVBY3Rpb24+KCk7XHJcbiAgQElucHV0KCdkaXNhYmxlZCcpIGRpc2FibGVkOiBmYWxzZTtcclxuICBAT3V0cHV0KClcclxuICByZXN1bHRDaGFuZ2U6IEV2ZW50RW1pdHRlcjxDb2RlIHwgQXJyYXk8Q29kZT4+ID0gbmV3IEV2ZW50RW1pdHRlcjxDb2RlIHwgQXJyYXk8Q29kZT4+KCk7XHJcblxyXG4gIEBPdXRwdXQoKVxyXG4gIHRyZWVyZXN1bHRDaGFuZ2U6IEV2ZW50RW1pdHRlcjxUcmVlTm9kZSB8IEFycmF5PFRyZWVOb2RlPj4gPSBuZXcgRXZlbnRFbWl0dGVyPFRyZWVOb2RlIHwgQXJyYXk8VHJlZU5vZGU+PigpO1xyXG4gIGlzU2VhcmNoIDogYm9vbGVhbiA9IGZhbHNlO1xyXG5cclxuICBASW5wdXQoKVxyXG4gIGdldCB0cmVlcmVzdWx0KCkge1xyXG4gICAgcmV0dXJuIHRoaXMudHJlZVJlc3VsdFZhbHVlO1xyXG4gIH1cclxuXHJcbiAgc2V0IHRyZWVyZXN1bHQodmFsOiBUcmVlTm9kZSkge1xyXG4gICAgaWYgKHZhbCAhPT0gdW5kZWZpbmVkKSB7XHJcblx0XHRpZih0aGlzLmxvb2t1cFR5cGUgPT09IEVMb29rdXBUeXBlLk1VTFRJKVxyXG5cdFx0e1xyXG5cdFx0XHRpZih0aGlzLnRyZWVSZXN1bHRWYWx1ZSA9PSB1bmRlZmluZWQpXHJcblx0XHRcdFx0XHR7XHJcblx0XHRcdFx0XHRcdHRoaXMudHJlZVJlc3VsdFZhbHVlID1bXTtcclxuXHRcdFx0XHRcdH1cclxuXHRcdFx0XHRcdFxyXG5cdFx0XHRcdFx0XHJcblx0XHRcclxuXHRcdH1cclxuXHRlbHNlXHJcblx0e1xyXG5cdFx0dGhpcy50cmVlUmVzdWx0VmFsdWUgPSB2YWw7XHJcblx0fVxyXG4gICAgICBpZiAodmFsICE9PSB1bmRlZmluZWQpIHtcclxuXHJcbiAgICAgICAgaWYgKHZhbC5uYW1lICE9PSAnT3JnYW5pemF0aW9uIEhpZXJhcmNoeScpIHtcclxuICAgICAgICAgIHRoaXMuY3VycmVudExldmVsID0gZ2V0Tm9kZUxldmVsTmFtZSh0aGlzLm9yZ2hMZXZlbCwgdmFsLmNvZGUsICdjb2RlJykgP1xyXG4gICAgICAgICAgICBnZXROb2RlTGV2ZWxOYW1lKHRoaXMub3JnaExldmVsLCB2YWwuY29kZSwgJ2NvZGUnKS5sYWJlbCA6ICcnO1xyXG4gICAgICAgIH1cclxuICAgICAgICBlbHNlIHtcclxuICAgICAgICAgIHRoaXMuY3VycmVudExldmVsID0gdGhpcy5yZXNvdXJjZS5ub25vZGVzZWxlY3QuZGVzY3JpcHRpb247XHJcbiAgICAgICAgfVxyXG5cclxuICAgICAgfVxyXG4gICAgICBzd2l0Y2ggKHRoaXMubG9va3VwVHlwZSkge1xyXG4gICAgICAgIGNhc2UgRUxvb2t1cFR5cGUuU0lOR0xFOlxyXG5cdFx0IGNvbnN0IHRhcmdldFZhbHVlOiBDb2RlID0geyBzaG9ydENvZGU6ICcnLCBkZXNjOiAnJywgaWQ6IC0xLCB0YWJsZTogJycgfTtcclxuICAgICAgICAgIGlmICh2YWwgIT09IHVuZGVmaW5lZCAmJiB2YWwuaWQgPj0gMCkge1xyXG4gICAgICAgICAgICB0YXJnZXRWYWx1ZS5pZCA9IHZhbC5pZDtcclxuICAgICAgICAgICAgdGFyZ2V0VmFsdWUuZGVzYyA9IHZhbC5sYXN0TmFtZTtcclxuICAgICAgICAgICAgdGFyZ2V0VmFsdWUuc2hvcnRDb2RlID0gdmFsLmFiYnJldmlhdGlvbjtcclxuICAgICAgICAgIH1cclxuICAgICAgICAgIHRoaXMuY3VycmVudFNlbGVjdGVkTm9kZSA9IHZhbC5pZCA8PSAwID8gdW5kZWZpbmVkIDogdmFsO1xyXG4gICAgICAgICAgdGhpcy5zaG93U2VsZWN0ZWQodGFyZ2V0VmFsdWUsIHRydWUpO1xyXG4gICAgICAgICAgYnJlYWs7XHJcbiAgICAgICAgICBjYXNlIEVMb29rdXBUeXBlLk1VTFRJOlxyXG4gICAgICAgICAgXHJcbiAgICAgICAgICBjb25zdCBmaWx0ZXJlZFZhbHVlID0gdGhpcy50cmVlUmVzdWx0VmFsdWUuZmlsdGVyKCh4KSA9PiAoeC5pZCA9PT0gdmFsLmlkKSk7XHJcbiAgICAgICAgICBpZiAoIWZpbHRlcmVkVmFsdWUgJiYgdmFsLmlkID4gMCkge1xyXG4gICAgICAgICAgICB0aGlzLnRyZWVSZXN1bHRWYWx1ZS5wdXNoKHZhbCk7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgXHJcblx0XHRcclxuXHRcdGNvbnN0IHRhcmdldFZhbHVlczogQ29kZSA9IHsgc2hvcnRDb2RlOiAnJywgZGVzYzogJycsIGlkOiAtMSwgdGFibGU6ICcnIH07XHJcbiAgICAgICAgICBpZiAodmFsICE9PSB1bmRlZmluZWQgJiYgdmFsLmlkID49IDApIHtcclxuICAgICAgICAgIHRhcmdldFZhbHVlcy5pZCA9IHZhbC5pZDtcclxuICAgICAgICAgICB0YXJnZXRWYWx1ZXMuZGVzYyA9IHZhbC5sYXN0TmFtZTtcclxuICAgICAgICAgICB0YXJnZXRWYWx1ZXMuc2hvcnRDb2RlID0gdmFsLmFiYnJldmlhdGlvbjtcclxuICAgICAgIH1cclxuICAgICAgICAgIHRoaXMuY3VycmVudFNlbGVjdGVkTm9kZSA9IHZhbC5pZCA8PSAwID8gdW5kZWZpbmVkIDogdmFsO1xyXG4gICAgICAgICAgIGlmIChnZXROb2RlTGV2ZWxOYW1lKHRoaXMub3JnaExldmVsLCB0aGlzLmN1cnJlbnRTZWxlY3RlZE5vZGUuY29kZSwgJ2NvZGUnKS52YWx1ZSA9PT0gdGhpcy5hbGxvd2VkbGV2ZWwpIHtcclxuXHRcdCAgaWYodGFyZ2V0VmFsdWVzLmlkID4gMClcclxuXHRcdCAge1xyXG5cdFx0XHQgdGhpcy5zaG93U2VsZWN0ZWQodGFyZ2V0VmFsdWVzLCB0cnVlKTsgXHJcblx0XHQgIH1cclxuICAgIH1cclxuICAgICAgICAgXHJcblx0XHQgIFxyXG5cdFx0XHJcbiAgICAgICAgICBicmVhaztcclxuICAgICAgICBkZWZhdWx0OlxyXG4gICAgICAgICAgYnJlYWs7XHJcbiAgICAgIH1cclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHN3aXRjaCAodGhpcy5sb29rdXBUeXBlKSB7XHJcbiAgICAgICAgY2FzZSBFTG9va3VwVHlwZS5TSU5HTEU6XHJcbiAgICAgICAgIFxyXG4gICAgICAgICAgY29uc3QgdGFyZ2V0VmFsdWU6IENvZGUgPSB7IHNob3J0Q29kZTogJycsIGRlc2M6ICcnLCBpZDogLTEsIHRhYmxlOiAnJyB9O1xyXG4gICAgICAgICAgdGhpcy5jdXJyZW50TGV2ZWwgPSAnJztcclxuICAgICAgICAgIHRoaXMudHJlZVJlc3VsdFZhbHVlID0gdGFyZ2V0VmFsdWU7XHJcbiAgICAgICAgICB0aGlzLmN1cnJlbnRTZWxlY3RlZE5vZGUgPSBudWxsO1xyXG4gICAgICAgICAgdGhpcy5zZWFyY2hTcGVjaWZpY0JyYW5jaCA9IGZhbHNlO1xyXG4gICAgICAgICAgdGhpcy5zaG93U2VsZWN0ZWQodGFyZ2V0VmFsdWUsIHRydWUpO1xyXG4gICAgICAgICAgYnJlYWs7XHJcbiAgICAgIH1cclxuXHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBASW5wdXQoKVxyXG4gIGdldCByZXN1bHQoKSB7XHJcbiAgICByZXR1cm4gdGhpcy5yZXN1bHRWYWx1ZTtcclxuICB9XHJcblxyXG4gIHNldCByZXN1bHQodmFsKSB7XHJcbiAgICB0aGlzLnJlc3VsdFZhbHVlID0gdmFsO1xyXG4gICAgdGhpcy5yZXN1bHRDaGFuZ2UuZW1pdCh0aGlzLnJlc3VsdFZhbHVlKTtcclxuICAgIC8vIHRoaXMucmVnaXN0ZXJPbkNoYW5nZUZuKHRoaXMucmVzdWx0VmFsdWUpO1xyXG4gIH1cclxuXHJcbiAgc2VhcmNoU3BlY2lmaWNCcmFuY2hEaXNhYmxlZCA9IGZhbHNlO1xyXG4gIGRlZmF1bHRPcmdoTGV2ZWxEaXNhYmxlZCA9IGZhbHNlO1xyXG4gIHNlbGVjdGVkbm9kZXM6IEFycmF5PENvZGU+IHwgQ29kZTtcclxuICBjdXJyZW50U2VsZWN0ZWROb2RlOiBUcmVlTm9kZTtcclxuICBjdXJyZW50TGV2ZWw6IHN0cmluZztcclxuICByZWxvYWRUcmVlID0gZmFsc2U7XHJcbiAgaXNQYW5lbE9wZW4xID0gZmFsc2U7XHJcbiAgcmVzb3VyY2U6IGFueTtcclxuICBWaWV3VHlwZSA9IFZpZXc7XHJcbiAgY3VycmVudFZpZXcgPSBWaWV3LlRSRUU7XHJcbiAgcmVzdWx0VmFsdWU7XHJcbiAgdHJlZVJlc3VsdFZhbHVlO1xyXG4gIHNlbGVjdGVkSW5kZXg6IG51bWJlciA9IDA7XHJcbiAgbGlzUmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgZGVmYXVsdFBhcmFtc0NvbmZpZ3VyYXRpb24gPSBuZXcgSHR0cFBhcmFtcygpO1xyXG4gIHBhcmFtcyA9IG5ldyBIdHRwUGFyYW1zKCk7XHJcbiAgb3JnaExldmVsID0gb3JnaExldmVsO1xyXG4gIGdyaWRJZCA9ICcnO1xyXG4gIGRlZmF1bHRPcmdoTGV2ZWw7XHJcbiAgaXNmcm9tbG9va3VwID0gdHJ1ZTtcclxuICBzZWFyY2hTcGVjaWZpY0JyYW5jaCA9IGZhbHNlO1xyXG4gIGVmZmRhdGVmaWx0ZXIgPSBmYWxzZTtcclxuICBvcmdoTGV2ZWxTZWFyY2ggPSAxMDA1O1xyXG4gIHRleHRTZWFyY2ggPSAnJztcclxuICBvcmdoQ2l0eSA9ICcnO1xyXG4gIHN0YXRlOiBJQ29kZXM7XHJcbiAgb3JnaFppcENvZGUgPSAnJztcclxuICBhbGxvd2VkbGV2ZWwgPSA4O1xyXG4gIHJlZ2lzdGVyT25DaGFuZ2VGbiA9ICh2YWx1ZSkgPT4geyB0aGlzLnJlc3VsdCA9IHZhbHVlOyB9O1xyXG4gIHJlZ2lzdGVyT25Ub3VjaEZuID0gKCkgPT4geyB9O1xyXG4gIHRyZWVEYXRhOiBhbnk7XHJcbiAgZXJyb3JUZXh0ID0gJyc7XHJcblxyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgaGVscGVyOiBPcmdobG9va3VwU2VydmljZSwgcHJpdmF0ZSBtZXNzYWdlU2VydmljZTogTWVzc2FnZVNlcnZpY2UpIHtcclxuICAgIHN1cGVyKCk7XHJcbiAgfVxyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICAgIHRoaXMudG9wTm9kZSA9IFt7XHJcbiAgICAgIGFiYnJldmlhdGlvbjogJycsXHJcbiAgICAgIG5hbWU6ICdPcmdhbml6YXRpb24gSGllcmFyY2h5JyxcclxuICAgICAgdGV4dDogJ09yZ2FuaXphdGlvbiBIaWVyYXJjaHknLFxyXG4gICAgICBsYXN0TmFtZTogJzMxMDIwMTZfUFQyMScsXHJcbiAgICAgIGlzY2hpbGQ6ICcxJyxcclxuICAgICAgY2hpbGRfbmFtZTogJ2NvbXBhbnknLFxyXG4gICAgICBjb2RlOiAnQycsXHJcbiAgICAgIGlkOiAtMjAwMDAsXHJcbiAgICAgIGxldmVsOiAnMScsXHJcbiAgICAgIGNoaWxkcmVuOiBbXSxcclxuICAgICAgaWNvbjogJ21hdGVyaWFsLWljb25zIG1kaSBtZGktZmlsZS10cmVlIGljb250cmVlJyxcclxuICAgICAgc3RhdGU6IHsgb3BlbmVkOiB0cnVlLCBkaXNhYmxlZDogdHJ1ZSB9XHJcbiAgICB9XTtcclxuICAgIGxldCBrZXlzID0gdGhpcy50cmVlUmVxdWVzdC5wYXJhbXMua2V5cygpO1xyXG4gICAgbGV0IHBhcm1hc0NvbmZpZyA9IG5ldyBIdHRwUGFyYW1zKCk7XHJcbiAgICBmb3IgKGxldCBpID0gMDsgaSA8IGtleXMubGVuZ3RoOyBpKyspIHtcclxuICAgICAgdGhpcy5kZWZhdWx0UGFyYW1zQ29uZmlndXJhdGlvbiA9IHRoaXMuZGVmYXVsdFBhcmFtc0NvbmZpZ3VyYXRpb24uc2V0KGtleXNbaV0sIHRoaXMudHJlZVJlcXVlc3QucGFyYW1zLmdldChrZXlzW2ldKSk7XHJcbiAgICB9XHJcbiAgICB0aGlzLmluaXRpYWxpemVQYXJhbXMoKTtcclxuXHRcclxuXHRpZiAodGhpcy5sb29rdXBUeXBlID09PSBFTG9va3VwVHlwZS5TSU5HTEUpIHtcclxuICAgICAgdGhpcy5hbGxvd011bHRpcGxlU2VsZWN0aW9uID0gZmFsc2U7XHJcbiAgICB9XHJcblx0ZWxzZVxyXG5cdHtcclxuXHRcdHRoaXMuYWxsb3dNdWx0aXBsZVNlbGVjdGlvbiA9IHRydWU7XHJcblx0fVxyXG5cclxuICB9XHJcblxyXG4gIG5nT25DaGFuZ2VzKGNoYW5nZXM6IFNpbXBsZUNoYW5nZXMpIHtcclxuICB9XHJcblxyXG4gIGNsb3NlUG9wdXAoKXtcclxuICAgIHRoaXMuaXNQYW5lbE9wZW4xID0gIXRoaXMuaXNQYW5lbE9wZW4xO1xyXG4gICAgdGhpcy5pc1NlYXJjaCA9IGZhbHNlO1xyXG4gIH1cclxuXHJcbiAgaW5pdGlhbGl6ZVBhcmFtcygpIHtcclxuICAgIGlmICh0aGlzLmFsbG93VHJlZVZpZXcpIHtcclxuICAgICAgdGhpcy5jdXJyZW50VmlldyA9IFZpZXcuVFJFRTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMuY3VycmVudFZpZXcgPSBWaWV3LkdSSUQ7XHJcbiAgICB9XHJcblxyXG4gICAgdGhpcy5kZWZhdWx0T3JnaExldmVsRGlzYWJsZWQgPSB0aGlzLmRpc2FibGVEZWZhdWx0TGV2ZWw7XHJcbiAgICBjb25zdCBkZWZhdWx0bGV2ZWxDb2RlID0gdGhpcy50cmVlUmVxdWVzdC5wYXJhbXMuZ2V0KCdkZWZhdWx0bGV2ZWwnKSAhPT0gbnVsbCA/XHJcbiAgICAgIHRoaXMudHJlZVJlcXVlc3QucGFyYW1zLmdldCgnZGVmYXVsdGxldmVsJykgOiAnJztcclxuXHJcbiAgICAvLyB0c2xpbnQ6ZGlzYWJsZS1uZXh0LWxpbmU6IHByZWZlci1mb3Itb2ZcclxuICAgIGZvciAobGV0IGkgPSAwOyBpIDwgdGhpcy5vcmdoTGV2ZWwubGVuZ3RoOyBpKyspIHtcclxuICAgICAgY29uc3QgbCA9IHRoaXMub3JnaExldmVsW2ldO1xyXG4gICAgICBpZiAoZGVmYXVsdGxldmVsQ29kZS50b0xvd2VyQ2FzZSgpID09PSBsLnNob3J0Q29kZS50b0xvd2VyQ2FzZSgpKSB7XHJcbiAgICAgICAgdGhpcy5kZWZhdWx0T3JnaExldmVsID0gbC52YWx1ZTtcclxuICAgICAgICBicmVhaztcclxuICAgICAgfVxyXG4gICAgfVxyXG5cclxuXHJcbiAgICBjb25zdCBhbGxvd2VkbGV2ZWxDb2RlID0gdGhpcy50cmVlUmVxdWVzdC5wYXJhbXMuZ2V0KCdhbGxvd2VkbGV2ZWwnKSAhPT0gbnVsbCA/XHJcbiAgICAgIHRoaXMudHJlZVJlcXVlc3QucGFyYW1zLmdldCgnYWxsb3dlZGxldmVsJykgOiAnRFQnO1xyXG4gICAgLy8gdHNsaW50OmRpc2FibGUtbmV4dC1saW5lOiBwcmVmZXItZm9yLW9mXHJcbiAgICBmb3IgKGxldCBpID0gMDsgaSA8IHRoaXMub3JnaExldmVsLmxlbmd0aDsgaSsrKSB7XHJcbiAgICAgIGNvbnN0IGwgPSB0aGlzLm9yZ2hMZXZlbFtpXTtcclxuICAgICAgaWYgKGFsbG93ZWRsZXZlbENvZGUudG9Mb3dlckNhc2UoKSA9PT0gbC5zaG9ydENvZGUudG9Mb3dlckNhc2UoKSkge1xyXG4gICAgICAgIHRoaXMuYWxsb3dlZGxldmVsID0gbC52YWx1ZTtcclxuICAgICAgfVxyXG4gICAgfVxyXG5cclxuICAgIHRoaXMuaXNmcm9tbG9va3VwID0gdGhpcy50cmVlUmVxdWVzdC5wYXJhbXMuZ2V0KCdpc2Zyb21sb29rdXAnKSAhPT0gbnVsbCA/XHJcbiAgICAgIHRoaXMudHJlZVJlcXVlc3QucGFyYW1zLmdldCgnaXNmcm9tbG9va3VwJykgYXMgdW5rbm93biBhcyBib29sZWFuIDogdHJ1ZTtcclxuXHJcbiAgICB0aGlzLmVmZmRhdGVmaWx0ZXIgPSB0aGlzLnRyZWVSZXF1ZXN0LnBhcmFtcy5nZXQoJ2VmZmRhdGVmaWx0ZXInKSAhPT0gbnVsbCA/XHJcbiAgICAgIHRoaXMudHJlZVJlcXVlc3QucGFyYW1zLmdldCgnZWZmZGF0ZWZpbHRlcicpIGFzIHVua25vd24gYXMgYm9vbGVhbiA6IGZhbHNlO1xyXG4gICAgdGhpcy5saXNSZXF1ZXN0ID0gT2JqZWN0LmFzc2lnbih7fSwgdGhpcy50cmVlUmVxdWVzdCk7XHJcbiAgICB0aGlzLmxpc1JlcXVlc3QucGFyYW1zID0gdGhpcy5saXNSZXF1ZXN0LnBhcmFtcy5zZXQoJ2Zvcm1hdCcsICdsaXN0Jyk7XHJcbiAgfVxyXG5cclxuICByZXNldCA9ICgpID0+IHtcclxuXHJcbiAgfVxyXG5cclxuICBsb29rdXBFdmVudCA9ICh2YWx1ZSkgPT4ge1xyXG4gICAgc3dpdGNoICh2YWx1ZSkge1xyXG4gICAgICBjYXNlIEVBY3Rpb24uQUREOlxyXG4gICAgICAgIGlmICh0aGlzLmFsbG93TXVsdGlwbGVTZWxlY3Rpb24pIHtcclxuICAgICAgICAgIHRoaXMuc2VsZWN0ZWRub2RlcyA9ICh0aGlzLnNlbGVjdGVkbm9kZXMgPT09IHVuZGVmaW5lZCkgPyBbXSA6IHRoaXMuc2VsZWN0ZWRub2RlcztcclxuICAgICAgICAgICh0aGlzLnNlbGVjdGVkbm9kZXMgYXMgQXJyYXk8Q29kZT4pLnB1c2godGhpcy5yZXN1bHQpO1xyXG4gICAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgICAodGhpcy5zZWxlY3RlZG5vZGVzIGFzIENvZGUpID0gdGhpcy5yZXN1bHQ7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIHRoaXMucmVnaXN0ZXJPbkNoYW5nZUZuKHRoaXMucmVzdWx0KTtcclxuICAgICAgICBicmVhaztcclxuICAgICAgY2FzZSBFQWN0aW9uLkFVVE9DT01QTEVURUlOSVQ6XHJcbiAgICAgICAgbGV0IGxzdFBhcmFtcyA9IG5ldyBIdHRwUGFyYW1zKCk7XHJcbiAgICAgICAgbHN0UGFyYW1zID0gdGhpcy5saXNSZXF1ZXN0LnBhcmFtcztcclxuICAgICAgICBpZiAobHN0UGFyYW1zLmhhcygnZGVmYXVsdGxldmVsJykpXHJcbiAgICAgICAgICBsc3RQYXJhbXMgPSBsc3RQYXJhbXMuZGVsZXRlKCdkZWZhdWx0bGV2ZWwnKTtcclxuICAgICAgICAvL3RoaXMubGlzUmVxdWVzdC5wYXJhbXMgPSBsc3RQYXJhbXMuYXBwZW5kKCdkZWZhdWx0bGV2ZWwnLCAnRFQnKTtcclxuICAgICAgICBmb3IgKGxldCBpID0gMDsgaSA8IHRoaXMub3JnaExldmVsLmxlbmd0aDsgaSsrKSB7XHJcbiAgICAgICAgICBpZiAodGhpcy5hbGxvd2VkbGV2ZWwgPT09IHRoaXMub3JnaExldmVsW2ldLnZhbHVlKSB7XHJcbiAgICAgICAgICAgIHRoaXMubGlzUmVxdWVzdC5wYXJhbXMgPSBsc3RQYXJhbXMuYXBwZW5kKCdkZWZhdWx0bGV2ZWwnLCB0aGlzLm9yZ2hMZXZlbFtpXS5zaG9ydENvZGUpO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuICAgICAgICBicmVhaztcclxuICAgICAgY2FzZSBFQWN0aW9uLlBBTkVMT1BFTjpcclxuICAgICAgICBpZiAodGhpcy5hbGxvd1RyZWVWaWV3KSB7XHJcbiAgICAgICAgICB0aGlzLnRyZWVWaWV3KCk7XHJcbiAgICAgICAgfSBlbHNlIHtcclxuICAgICAgICAgIHRoaXMuZ3JpZFZpZXcoKTtcclxuICAgICAgICB9XHJcblxyXG5cdFx0aWYodGhpcy5sZXZlbCAhPSB1bmRlZmluZWQpXHJcblx0XHR7XHJcblx0XHRcdGxldCBsZXZlbFBhcmFtcyA9IG5ldyBIdHRwUGFyYW1zKCk7XHJcbiAgICAgICAgbGV2ZWxQYXJhbXMgPSB0aGlzLnRyZWVSZXF1ZXN0LnBhcmFtcztcclxuICAgICAgICBpZiAobGV2ZWxQYXJhbXMuaGFzKCdhbGxvd2VkbGV2ZWwnKSlcclxuXHRcdHtcclxuICAgICAgICAgIGxldmVsUGFyYW1zID0gbGV2ZWxQYXJhbXMuZGVsZXRlKCdhbGxvd2VkbGV2ZWwnKTtcclxuXHRcdH1cclxuXHQgIHRoaXMudHJlZVJlcXVlc3QucGFyYW1zID0gbGV2ZWxQYXJhbXMuYXBwZW5kKCdhbGxvd2VkbGV2ZWwnLCB0aGlzLmxldmVsKTtcclxuXHRcdH1cclxuXHRcdGxldCBrZXlzID0gdGhpcy50cmVlUmVxdWVzdC5wYXJhbXMua2V5cygpO1xyXG4gICAgbGV0IHBhcm1hc0NvbmZpZyA9IG5ldyBIdHRwUGFyYW1zKCk7XHJcbiAgICBmb3IgKGxldCBpID0gMDsgaSA8IGtleXMubGVuZ3RoOyBpKyspIHtcclxuICAgICAgdGhpcy5kZWZhdWx0UGFyYW1zQ29uZmlndXJhdGlvbiA9IHRoaXMuZGVmYXVsdFBhcmFtc0NvbmZpZ3VyYXRpb24uc2V0KGtleXNbaV0sIHRoaXMudHJlZVJlcXVlc3QucGFyYW1zLmdldChrZXlzW2ldKSk7XHJcbiAgICB9XHJcblx0XHRcclxuICAgICAgICB0aGlzLnJlc2V0U2VhcmNoKCk7XHJcbiAgICAgICAgdGhpcy5oZWxwZXIubXVsdGlMaW5ndWFsUmVzb3VyY2UodGhpcy5yZXNvdXJjZVJlcXVlc3QpLnN1YnNjcmliZSgocmVzcG9uc2UpID0+IHtcclxuICAgICAgICAgIHRoaXMucmVzb3VyY2UgPSByZXNwb25zZS5fZW1iZWRkZWQucGFnZVJlc291cmNlcztcclxuICAgICAgICB9KTtcclxuICAgICAgICB0aGlzLmlzUGFuZWxPcGVuMSA9IHRydWU7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGNhc2UgRUFjdGlvbi5SRU1PVkU6XHJcbiAgICAgICAgaWYgKHRoaXMubG9va3VwVHlwZSA9PT0gRUxvb2t1cFR5cGUuU0lOR0xFKSB7XHJcbiAgICAgICAgICB0aGlzLnJlc3VsdCA9IHsgc2hvcnRDb2RlOiAnJywgaWQ6IDAsIGRlc2M6ICcnIH0gYXMgQ29kZTtcclxuICAgICAgICAgIHRoaXMucmVnaXN0ZXJPbkNoYW5nZUZuKHRoaXMucmVzdWx0KTtcclxuICAgICAgICB9XHJcblx0aWYgKHRoaXMubG9va3VwVHlwZSAgPT09IEVMb29rdXBUeXBlLk1VTFRJKSB7XHJcbiAgICAgICAgICAvL3RoaXMucmVzdWx0ID0geyBzaG9ydENvZGU6ICcnLCBpZDogMCwgZGVzYzogJycgfSBhcyBDb2RlO1xyXG5cdCAgY29uc3QgaW5kZXggPSB0aGlzLnJlc3VsdC5pbmRleE9mKHZhbHVlKTtcclxuICAgICAgICBpZiAoaW5kZXggPj0gMCkge1xyXG4gICAgICAgICAgdGhpcy5yZXN1bHQuc3BsaWNlKGluZGV4LCAxKTtcclxuICAgICAgICB9XHJcbiAgICAgICAgICB0aGlzLnJlZ2lzdGVyT25DaGFuZ2VGbih0aGlzLnJlc3VsdCk7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBkZWZhdWx0OlxyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgb3BlbmVkQ2hhbmdlID0gKGV2ZW50KSA9PiB7XHJcbiAgfVxyXG5cclxuICB3cml0ZVZhbHVlKHZhbDogYW55KTogdm9pZCB7XHJcbiAgICBpZiAodmFsKSB7XHJcbiAgICAgIHRoaXMucmVzdWx0VmFsdWUgPSB2YWw7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLnJlc3VsdFZhbHVlID0gdGhpcy5sb29rdXBUeXBlID09PSBFTG9va3VwVHlwZS5NVUxUSSA/IFtdIDoge307XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICByZWdpc3Rlck9uQ2hhbmdlKGZuOiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMucmVnaXN0ZXJPbkNoYW5nZUZuID0gZm47XHJcbiAgfVxyXG5cclxuICByZWdpc3Rlck9uVG91Y2hlZChmbjogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLnJlZ2lzdGVyT25Ub3VjaEZuID0gZm47XHJcbiAgfVxyXG5cclxuICBkaXNwbGF5Rm4gPSAoY29kZTogYW55KSA9PiB7XHJcbiAgICBpZiAoY29kZSAmJiAoY29kZS5zaG9ydENvZGUgfHwgY29kZS5kZXNjKSkge1xyXG4gICAgICByZXR1cm4gY29kZS5zaG9ydENvZGUgKyAnICcgKyBjb2RlLmRlc2M7XHJcbiAgICB9IGVsc2UgaWYgKGNvZGUgJiYgY29kZS5uYW1lKSB7XHJcbiAgICAgIHJldHVybiBjb2RlLm5hbWU7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICByZXR1cm4gJyc7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICByZXN1bHRGb3JtYXRmbiA9IChjb2RlOiBhbnkpID0+IHtcclxuICAgIGxldCByZXN1bHQ6IElDb2RlcyA9IHsgaWQ6IDAsIHNob3J0Q29kZTogJycsIGRlc2M6ICcnIH07XHJcblx0ICAgc3dpdGNoICh0aGlzLmxvb2t1cFR5cGUpIHtcclxuICAgICAgICBjYXNlIEVMb29rdXBUeXBlLlNJTkdMRTpcclxuXHQgIFxyXG4gICAgXHJcbiAgICBpZiAoY29kZSAmJiAoY29kZS5zaG9ydENvZGUgfHwgY29kZS5kZXNjKSkge1xyXG4gICAgICByZXN1bHQuaWQgPSBjb2RlLmlkO1xyXG4gICAgICByZXN1bHQuc2hvcnRDb2RlID0gY29kZS5zaG9ydENvZGU7XHJcbiAgICAgIHJlc3VsdC5kZXNjID0gY29kZS5kZXNjO1xyXG4gICAgfSBlbHNlIGlmIChjb2RlICYmIGNvZGUubGFzdE5hbWUpIHtcclxuICAgICAgcmVzdWx0LmlkID0gcGFyc2VJbnQoY29kZS5lbnRpdHlpZCk7XHJcbiAgICAgIHJlc3VsdC5zaG9ydENvZGUgPSBjb2RlLmFiYnJldmlhdGlvbjtcclxuICAgICAgcmVzdWx0LmRlc2MgPSBjb2RlLmxhc3ROYW1lO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgcmVzdWx0ID0gY29kZTtcclxuICAgIH1cclxuXHRicmVhaztcclxuXHRjYXNlIEVMb29rdXBUeXBlLk1VTFRJOlxyXG5cdCAgY29kZSA9IGNvZGVbMF07XHJcbiAgIGlmIChjb2RlICYmIChjb2RlLnNob3J0Q29kZSB8fCBjb2RlLmRlc2MpKSB7XHJcbiAgICAgIHJlc3VsdC5pZCA9IGNvZGUuaWQ7XHJcbiAgICAgIHJlc3VsdC5zaG9ydENvZGUgPSBjb2RlLnNob3J0Q29kZTtcclxuICAgICAgcmVzdWx0LmRlc2MgPSBjb2RlLmRlc2M7XHJcbiAgICB9IGVsc2UgaWYgKGNvZGUgJiYgY29kZS5sYXN0TmFtZSkge1xyXG4gICAgICByZXN1bHQuaWQgPSBwYXJzZUludChjb2RlLmVudGl0eWlkKTtcclxuICAgICAgcmVzdWx0LnNob3J0Q29kZSA9IGNvZGUuYWJicmV2aWF0aW9uO1xyXG4gICAgICByZXN1bHQuZGVzYyA9IGNvZGUubGFzdE5hbWU7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICByZXN1bHQgPSBjb2RlO1xyXG4gICAgfVxyXG5cdGJyZWFrO1xyXG5cdCAgIH1cclxuICAgIHJldHVybiByZXN1bHQ7XHJcbiAgfVxyXG5lc2NhcGVmcm9tQ2hpbGQoKXtcclxuICAgIHRoaXMuc2lkZW5hdi5vcGVuZWQgPSB0cnVlO1xyXG4gICAgdGhpcy5zZWFyY2goKTtcclxuICB9XHJcblxyXG4gIHNlYXJjaCA9ICgpID0+IHtcclxuICAgIGlmICh0aGlzLnNpZGVuYXYub3BlbmVkKSB7XHJcbiAgICAgIHRoaXMuaXNTZWFyY2ggPSB0cnVlO1xyXG4gICAgICBsZXQgcGFyYW1zID0gbmV3IEh0dHBQYXJhbXMoKTtcclxuICAgICAgcGFyYW1zID0gcGFyYW1zLmFwcGVuZCgnZm9ybWF0JywgdGhpcy5jdXJyZW50VmlldyA9PT0gVmlldy5UUkVFID8gJ3V4JyA6ICdsaXN0Jyk7XHJcbiAgICAgIC8vU3RhcnQgTm90IHJlcXVpcmVkIHdoaWxlIHNlYXJjaFxyXG4gICAgICBwYXJhbXMgPSBwYXJhbXMuYXBwZW5kKCdkZWZhdWx0bGV2ZWwnLCAnRFQnKTtcclxuICAgICAgLy9FbmQgTm90IHJlcXVpcmVkIHdoaWxlIHNlYXJjaFxyXG4gICAgICBwYXJhbXMgPSBwYXJhbXMuYXBwZW5kKCdzZWFyY2hsZXZlbCcsIGdldE5vZGVMZXZlbE5hbWUodGhpcy5vcmdoTGV2ZWwsIHRoaXMub3JnaExldmVsU2VhcmNoLCAnbGV2ZWwnKS5zaG9ydENvZGUpO1xyXG4gICAgICBwYXJhbXMgPSBwYXJhbXMuYXBwZW5kKCdjaXR5bmFtZScsIHRoaXMub3JnaENpdHkpO1xyXG4gICAgICBwYXJhbXMgPSBwYXJhbXMuYXBwZW5kKCd6aXBjb2RlJywgdGhpcy5vcmdoWmlwQ29kZSk7XHJcbiAgICAgIHBhcmFtcyA9IHBhcmFtcy5hcHBlbmQoJ2xvb2t1cHN0cmluZycsIHRoaXMudGV4dFNlYXJjaCk7XHJcbiAgICAgIHBhcmFtcyA9IHBhcmFtcy5hcHBlbmQoJ3N0YXRlaWQnLCAodGhpcy5zdGF0ZSAhPT0gdW5kZWZpbmVkICYmIHRoaXMuc3RhdGUuaWQgPj0gMCkgP1xyXG4gICAgICAgIHRoaXMuc3RhdGUuaWQudG9TdHJpbmcoKSA6ICcwJyk7XHJcbiAgICAgIC8vU3RhcnQgTm90IHJlcXVpcmVkIHdoaWxlIHNlYXJjaFxyXG4gICAgICBpZiAodGhpcy5jdXJyZW50VmlldyA9PT0gVmlldy5UUkVFKSB7XHJcbiAgICAgICAgZm9yIChsZXQgaSA9IDA7IGkgPCB0aGlzLm9yZ2hMZXZlbC5sZW5ndGg7IGkrKykge1xyXG4gICAgICAgICAgaWYgKHRoaXMuZGVmYXVsdE9yZ2hMZXZlbCA9PT0gdGhpcy5vcmdoTGV2ZWxbaV0udmFsdWUpIHtcclxuICAgICAgICAgICAgcGFyYW1zID0gcGFyYW1zLnNldCgnZGVmYXVsdGxldmVsJywgdGhpcy5vcmdoTGV2ZWxbaV0uc2hvcnRDb2RlKTtcclxuICAgICAgICAgICAgYnJlYWs7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG4gICAgICB9IGVsc2Uge1xyXG4gICAgICAgIGlmIChwYXJhbXMuaGFzKCdkZWZhdWx0bGV2ZWwnKSlcclxuICAgICAgICAgIHBhcmFtcyA9IHBhcmFtcy5kZWxldGUoJ2RlZmF1bHRsZXZlbCcpO1xyXG4gICAgICAgIHBhcmFtcyA9IHBhcmFtcy5hcHBlbmQoJ2RlZmF1bHRsZXZlbCcsIGdldE5vZGVMZXZlbE5hbWUodGhpcy5vcmdoTGV2ZWwsIHRoaXMub3JnaExldmVsU2VhcmNoLCAnbGV2ZWwnKS5zaG9ydENvZGUpO1xyXG4gICAgICB9XHJcbiAgICAgIHBhcmFtcyA9IHBhcmFtcy5hcHBlbmQoJ2FsbG93ZWRsZXZlbCcsICdEVCcpO1xyXG4gICAgICBmb3IgKGxldCBpID0gMDsgaSA8IHRoaXMub3JnaExldmVsLmxlbmd0aDsgaSsrKSB7XHJcbiAgICAgICAgaWYgKHRoaXMuYWxsb3dlZGxldmVsID09PSB0aGlzLm9yZ2hMZXZlbFtpXS52YWx1ZSkge1xyXG4gICAgICAgICAgcGFyYW1zID0gcGFyYW1zLnNldCgnYWxsb3dlZGxldmVsJywgdGhpcy5vcmdoTGV2ZWxbaV0uc2hvcnRDb2RlKTtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgICAgLy9FbmQgTm90IHJlcXVpcmVkIHdoaWxlIHNlYXJjaFxyXG4gICAgICBwYXJhbXMgPSBwYXJhbXMuYXBwZW5kKCdpc2Zyb21sb29rdXAnLCB0aGlzLmlzZnJvbWxvb2t1cC50b1N0cmluZygpKTtcclxuICAgICAgcGFyYW1zID0gcGFyYW1zLmFwcGVuZCgnZWZmZGF0ZWZpbHRlcicsIHRoaXMuZWZmZGF0ZWZpbHRlci50b1N0cmluZygpKTtcclxuICAgICAgaWYgKHRoaXMuY3VycmVudFNlbGVjdGVkTm9kZSAmJiB0aGlzLmN1cnJlbnRTZWxlY3RlZE5vZGUuaWQgPiAwKSB7XHJcbiAgICAgICAgcGFyYW1zID0gcGFyYW1zLmFwcGVuZCgndHJlZW5vZGUnLCB0aGlzLmN1cnJlbnRTZWxlY3RlZE5vZGUuY29kZSk7XHJcbiAgICAgICAgcGFyYW1zID0gcGFyYW1zLmFwcGVuZCgnbm9kZWlkJywgdGhpcy5jdXJyZW50U2VsZWN0ZWROb2RlLmlkLnRvU3RyaW5nKCkpO1xyXG4gICAgICB9XHJcbiAgICAgIHRoaXMudHJlZVJlcXVlc3QucGFyYW1zID0gcGFyYW1zO1xyXG4gICAgICBpZiAodGhpcy5jdXJyZW50VmlldyA9PT0gVmlldy5UUkVFKSB7XHJcbiAgICAgICAgdGhpcy5yZWxvYWRUcmVlID0gdHJ1ZTtcclxuICAgICAgICBzZXRUaW1lb3V0KCgpID0+IHtcclxuICAgICAgICAgIHRoaXMucmVsb2FkVHJlZSA9IGZhbHNlO1xyXG4gICAgICAgIH0pO1xyXG4gICAgICAgIHRoaXMudHJlZXJlc3VsdCA9IHVuZGVmaW5lZDtcclxuICAgICAgfVxyXG4gICAgICBlbHNlIHtcclxuICAgICAgICB0aGlzLmN1cnJlbnRWaWV3ID0gdW5kZWZpbmVkO1xyXG4gICAgICAgIHNldFRpbWVvdXQoKCkgPT4ge1xyXG4gICAgICAgICAgdGhpcy5jdXJyZW50VmlldyA9IFZpZXcuR1JJRDtcclxuICAgICAgICB9KTtcclxuICAgICAgfVxyXG4gICAgICB0aGlzLnNpZGVuYXYuY2xvc2UoKTtcclxuICAgICAgdGhpcy5pc1NlYXJjaCA9IGZhbHNlO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy5zaWRlbmF2Lm9wZW4oKTtcclxuICAgICAgdGhpcy5pc1NlYXJjaCA9IHRydWU7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBhY3Rpb25DaGFuZ2UgPSAoZXZlbnQ6IEVBY3Rpb24pID0+IHtcclxuICAgIHN3aXRjaCAoZXZlbnQpIHtcclxuICAgICAgY2FzZSBFQWN0aW9uLlNFTEVDVDpcclxuXHJcbiAgICAgICAgaWYgKGdldE5vZGVMZXZlbE5hbWUodGhpcy5vcmdoTGV2ZWwsIHRoaXMuY3VycmVudFNlbGVjdGVkTm9kZS5jb2RlLCAnY29kZScpLnZhbHVlID09PSB0aGlzLmFsbG93ZWRsZXZlbCkge1xyXG4gICAgICAgICAgXHJcblx0XHQgIGlmICh0aGlzLmFsbG93TXVsdGlwbGVTZWxlY3Rpb24gJiYgdGhpcy5yZXN1bHQubGVuZ3RoID4gMCkge1xyXG4gICAgICAgIGxldCBsaXN0OiBhbnkgPSBbXTtcclxuICAgICAgICBsaXN0ID0gdGhpcy5zZWxlY3RlZG5vZGVzO1xyXG5cdFx0XHRsZXQgc2VsZWN0ZWRWYWx1ZSA9IGxpc3RbbGlzdC5sZW5ndGggLTFdO1x0XHRcdCBcclxuICAgICAgICAgIGNvbnN0IGZpbHRlcmVkVmFsdWUgPSB0aGlzLnJlc3VsdC5maWx0ZXIoKHgpID0+ICh4LmlkID09PSBzZWxlY3RlZFZhbHVlLmlkKSk7XHJcbiAgICAgICAgICBpZiAoZmlsdGVyZWRWYWx1ZS5sZW5ndGggPT09IDApIHtcclxuICAgICAgICAgICAgXHJcblx0XHRcdHRoaXMucmVzdWx0LnB1c2goc2VsZWN0ZWRWYWx1ZSk7IFxyXG4gICAgICAgICAgfVxyXG5cdFx0IFxyXG4gICAgfVxyXG4gICAgZWxzZVxyXG4gICAge1xyXG4gICAgICB0aGlzLnJlc3VsdCA9IHRoaXMuc2VsZWN0ZWRub2RlcztcclxuICAgIH1cclxuICAgICAgICAgIGlmICh0aGlzLmlzZnJvbWxvb2t1cCkgeyB0aGlzLmlzUGFuZWxPcGVuMSA9IGZhbHNlOyB9XHJcblxyXG4gICAgICAgICAgaWYgKHRoaXMucmVzdWx0ICYmIHRoaXMucmVzdWx0LmlkID4gMCkge1xyXG4gICAgICAgICAgICB0aGlzLnJlZ2lzdGVyT25DaGFuZ2VGbih0aGlzLnJlc3VsdCk7XHJcbiAgICAgICAgICB9XHJcblx0XHQgIGVsc2UgaWYodGhpcy5hbGxvd011bHRpcGxlU2VsZWN0aW9uICYmIHRoaXMucmVzdWx0Lmxlbmd0aCA+IDApXHJcblx0XHRcdHtcclxuXHRcdFx0dGhpcy5yZWdpc3Rlck9uQ2hhbmdlRm4odGhpcy5yZXN1bHQpO1xyXG5cdFx0XHR9XHJcbiAgICAgICAgfVxyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBjYXNlIEVBY3Rpb24uUkVNT1ZFOlxyXG4gICAgICAgIHRoaXMucmVnaXN0ZXJPbkNoYW5nZUZuKHRoaXMucmVzdWx0KTtcclxuICAgICAgICBicmVhaztcclxuICAgICAgY2FzZSBFQWN0aW9uLk9OUkVBRFk6XHJcbiAgICAgICAgY29uc3QgdHJlZVJlc3BvbnNlID0gdGhpcy50cmVlRGF0YTtcclxuICAgICAgICBjb25zdCBkZWZhdWx0bGV2ZWxDb2RlID0gdHJlZVJlc3BvbnNlWydzZWxlY3RlZGxldmVsJ107XHJcbiAgICAgICAgdGhpcy5lcnJvclRleHQgPSB0cmVlUmVzcG9uc2VbJ2Vycm9yVGV4dCddO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBkZWZhdWx0OlxyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgfVxyXG4gICAgdGhpcy5hY3Rpb24uZW1pdChldmVudCk7XHJcbiAgfVxyXG5cclxuICByZXNldFNlYXJjaCA9ICgpID0+IHtcclxuICAgIHRoaXMub3JnaENpdHkgPSAnJztcclxuICAgIHRoaXMub3JnaFppcENvZGUgPSAnJztcclxuICAgIHRoaXMudGV4dFNlYXJjaCA9ICcnO1xyXG4gICAgLy8gdGhpcy5vcmdoTGV2ZWxTZWFyY2ggPSAxMDEyO1xyXG4gICAgLy8gdGhpcy5kZWZhdWx0T3JnaExldmVsID0gMTAxMjtcclxuICAgIGNvbnN0IGRlZmF1bHRsZXZlbENvZGUgPSB0aGlzLmRlZmF1bHRQYXJhbXNDb25maWd1cmF0aW9uLmdldCgnZGVmYXVsdGxldmVsJykgIT09IG51bGwgP1xyXG4gICAgICB0aGlzLmRlZmF1bHRQYXJhbXNDb25maWd1cmF0aW9uLmdldCgnZGVmYXVsdGxldmVsJykgOiAnJztcclxuXHJcbiAgICAvLyB0c2xpbnQ6ZGlzYWJsZS1uZXh0LWxpbmU6IHByZWZlci1mb3Itb2ZcclxuICAgIGZvciAobGV0IGkgPSAwOyBpIDwgdGhpcy5vcmdoTGV2ZWwubGVuZ3RoOyBpKyspIHtcclxuICAgICAgY29uc3QgbCA9IHRoaXMub3JnaExldmVsW2ldO1xyXG4gICAgICBpZiAoZGVmYXVsdGxldmVsQ29kZS50b0xvd2VyQ2FzZSgpID09PSBsLnNob3J0Q29kZS50b0xvd2VyQ2FzZSgpKSB7XHJcbiAgICAgICAgdGhpcy5kZWZhdWx0T3JnaExldmVsID0gbC52YWx1ZTtcclxuICAgICAgICBicmVhaztcclxuICAgICAgfVxyXG4gICAgfVxyXG5cclxuXHJcbiAgICBjb25zdCBhbGxvd2VkbGV2ZWxDb2RlID0gdGhpcy5kZWZhdWx0UGFyYW1zQ29uZmlndXJhdGlvbi5nZXQoJ2FsbG93ZWRsZXZlbCcpICE9PSBudWxsID9cclxuICAgICAgdGhpcy5kZWZhdWx0UGFyYW1zQ29uZmlndXJhdGlvbi5nZXQoJ2FsbG93ZWRsZXZlbCcpIDogJ0RUJztcclxuICAgIC8vIHRzbGludDpkaXNhYmxlLW5leHQtbGluZTogcHJlZmVyLWZvci1vZlxyXG4gICAgZm9yIChsZXQgaSA9IDA7IGkgPCB0aGlzLm9yZ2hMZXZlbC5sZW5ndGg7IGkrKykge1xyXG4gICAgICBjb25zdCBsID0gdGhpcy5vcmdoTGV2ZWxbaV07XHJcbiAgICAgIGlmIChhbGxvd2VkbGV2ZWxDb2RlLnRvTG93ZXJDYXNlKCkgPT09IGwuc2hvcnRDb2RlLnRvTG93ZXJDYXNlKCkpIHtcclxuICAgICAgICB0aGlzLmFsbG93ZWRsZXZlbCA9IGwudmFsdWU7XHJcbiAgICAgIH1cclxuICAgIH1cclxuICAgIHRoaXMuc3RhdGUgPSB7IGlkOiAwLCBzaG9ydENvZGU6ICcnLCBkZXNjOiAnJyB9O1xyXG4gICAgLy8gdGhpcy5lZmZkYXRlZmlsdGVyID0gZmFsc2U7XHJcbiAgICB0aGlzLnNlYXJjaFNwZWNpZmljQnJhbmNoID0gZmFsc2U7XHJcbiAgfVxyXG4gIHNlYXJjaENsaWNrRm4gPSAoZXZlbnQpID0+IHtcclxuICAgIHN3aXRjaCAoZXZlbnQpIHtcclxuICAgICAgY2FzZSBTRUFSQ0hFVkVOVC5ERUZBVUxUTEVWRWw6XHJcbiAgICAgICAgLy8gdHNsaW50OmRpc2FibGUtbmV4dC1saW5lOiBwcmVmZXItZm9yLW9mXHJcbiAgICAgICAgZm9yIChsZXQgaSA9IDA7IGkgPCB0aGlzLm9yZ2hMZXZlbC5sZW5ndGg7IGkrKykge1xyXG4gICAgICAgICAgY29uc3QgY3VycmVudExldmVsID0gdGhpcy5vcmdoTGV2ZWxbaV0udmFsdWU7XHJcbiAgICAgICAgICBpZiAoY3VycmVudExldmVsID09PSB0aGlzLmRlZmF1bHRPcmdoTGV2ZWwpIHtcclxuICAgICAgICAgICAgbGV0IGFsbG93ZWRMZXZlbFZhbHVlID0gdGhpcy50cmVlUmVxdWVzdC5wYXJhbXMuaGFzKCdhbGxvd2VkbGV2ZWwnKSA/IHRoaXMudHJlZVJlcXVlc3QucGFyYW1zLmdldCgnYWxsb3dlZGxldmVsJykgOiAnRFQnO1xyXG4gICAgICAgICAgICB0aGlzLnRyZWVSZXF1ZXN0LnBhcmFtcyA9IG5ldyBIdHRwUGFyYW1zKClcclxuICAgICAgICAgICAgICAuc2V0KCdkZWZhdWx0bGV2ZWwnLCB0aGlzLm9yZ2hMZXZlbFtpXS5zaG9ydENvZGUpXHJcbiAgICAgICAgICAgICAgLnNldCgnZm9ybWF0JywgdGhpcy5jdXJyZW50VmlldyA9PT0gVmlldy5UUkVFID8gJ3V4JyA6ICdsaXN0JylcclxuICAgICAgICAgICAgICAuc2V0KCdhbGxvd2VkbGV2ZWwnLCBhbGxvd2VkTGV2ZWxWYWx1ZSlcclxuICAgICAgICAgICAgICAuc2V0KCdpc2Zyb21sb29rdXAnLCAndHJ1ZScpXHJcbiAgICAgICAgICAgICAgLnNldCgnZWZmZGF0ZWZpbHRlcicsICdmYWxzZScpO1xyXG4gICAgICAgICAgICB0aGlzLnJlbG9hZFRyZWUgPSB0cnVlO1xyXG4gICAgICAgICAgICB0aGlzLm9yZ2hDaXR5ID0gJyc7XHJcbiAgICAgICAgICAgIHRoaXMub3JnaFppcENvZGUgPSAnJztcclxuICAgICAgICAgICAgdGhpcy50ZXh0U2VhcmNoID0gJyc7XHJcbiAgICAgICAgICAgIHRoaXMuc3RhdGUgPSB7IGlkOiAwLCBzaG9ydENvZGU6ICcnLCBkZXNjOiAnJyB9O1xyXG4gICAgICAgICAgICBzZXRUaW1lb3V0KCgpID0+IHtcclxuICAgICAgICAgICAgICB0aGlzLnJlbG9hZFRyZWUgPSBmYWxzZTtcclxuICAgICAgICAgICAgfSk7XHJcbiAgICAgICAgICAgIHRoaXMuc2lkZW5hdi5jbG9zZSgpO1xyXG4gICAgICAgICAgICBicmVhaztcclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGNhc2UgU0VBUkNIRVZFTlQuU1BFQ0lGSUNCUkFOQ0g6XHJcbiAgICAgICAgaWYgKHRoaXMuc2VhcmNoU3BlY2lmaWNCcmFuY2gpIHtcclxuICAgICAgICAgIGlmICh0aGlzLmN1cnJlbnRTZWxlY3RlZE5vZGUgIT09IHVuZGVmaW5lZCAmJiB0aGlzLmN1cnJlbnRTZWxlY3RlZE5vZGUuaWQgPiAwKSB7XHJcbiAgICAgICAgICB9IGVsc2Uge1xyXG4gICAgICAgICAgICB0aGlzLm1lc3NhZ2VTZXJ2aWNlLkVycm9yKHRoaXMucmVzb3VyY2UuYnJhbmNoc2VsZWN0aW9uLmRlc2NyaXB0aW9uKTtcclxuICAgICAgICAgICAgc2V0VGltZW91dCgoKSA9PiB7XHJcbiAgICAgICAgICAgICAgdGhpcy5zZWFyY2hTcGVjaWZpY0JyYW5jaCA9IGZhbHNlO1xyXG4gICAgICAgICAgICB9LCAwKTtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGRlZmF1bHQ6XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICB9XHJcbiAgICB0aGlzLnRyZWVyZXN1bHQgPSB1bmRlZmluZWQ7XHJcbiAgfVxyXG5cclxuICB0cmVlVmlldyA9IChpc1N3aXRjaDogYm9vbGVhbiA9IGZhbHNlKSA9PiB7XHJcbiAgICB0aGlzLmN1cnJlbnRWaWV3ID0gVmlldy5UUkVFO1xyXG4gICAgdGhpcy5kZWZhdWx0T3JnaExldmVsRGlzYWJsZWQgPSB0aGlzLmRpc2FibGVEZWZhdWx0TGV2ZWw7XHJcbiAgICB0aGlzLnNlYXJjaFNwZWNpZmljQnJhbmNoRGlzYWJsZWQgPSBmYWxzZTtcclxuICAgIGxldCBwYXJhbXMgPSBuZXcgSHR0cFBhcmFtcygpO1xyXG4gICAgcGFyYW1zID0gcGFyYW1zLmFwcGVuZCgnZm9ybWF0JywgJ3V4Jyk7XHJcblxyXG4gICAgaWYgKGlzU3dpdGNoKSB7XHJcbiAgICAgIHRoaXMuZ2V0Vmlld1N3aXRjaFNlYXJjaFBhcmFtcyhwYXJhbXMpO1xyXG4gICAgfVxyXG5cclxuICAgIC8vIHRzbGludDpkaXNhYmxlLW5leHQtbGluZTogcHJlZmVyLWZvci1vZlxyXG4gICAgZm9yIChsZXQgaSA9IDA7IGkgPCB0aGlzLm9yZ2hMZXZlbC5sZW5ndGg7IGkrKykge1xyXG4gICAgICBpZiAodGhpcy5kZWZhdWx0T3JnaExldmVsID09PSB0aGlzLm9yZ2hMZXZlbFtpXS52YWx1ZSkge1xyXG4gICAgICAgIHBhcmFtcyA9IHBhcmFtcy5zZXQoJ2RlZmF1bHRsZXZlbCcsIHRoaXMub3JnaExldmVsW2ldLnNob3J0Q29kZSk7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIH1cclxuICAgIH1cclxuXHJcbiAgICAvLyB0c2xpbnQ6ZGlzYWJsZS1uZXh0LWxpbmU6IHByZWZlci1mb3Itb2ZcclxuICAgIGZvciAobGV0IGkgPSAwOyBpIDwgdGhpcy5vcmdoTGV2ZWwubGVuZ3RoOyBpKyspIHtcclxuICAgICAgaWYgKHRoaXMuYWxsb3dlZGxldmVsID09PSB0aGlzLm9yZ2hMZXZlbFtpXS52YWx1ZSkge1xyXG4gICAgICAgIHBhcmFtcyA9IHBhcmFtcy5zZXQoJ2FsbG93ZWRsZXZlbCcsIHRoaXMub3JnaExldmVsW2ldLnNob3J0Q29kZSk7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIH1cclxuICAgIH1cclxuXHJcbiAgICBwYXJhbXMgPSBwYXJhbXMuYXBwZW5kKCdpc2Zyb21sb29rdXAnLCB0aGlzLmlzZnJvbWxvb2t1cC50b1N0cmluZygpKTtcclxuICAgIHBhcmFtcyA9IHBhcmFtcy5hcHBlbmQoJ2VmZmRhdGVmaWx0ZXInLCB0aGlzLmVmZmRhdGVmaWx0ZXIudG9TdHJpbmcoKSk7XHJcblxyXG4gICAgdGhpcy50cmVlUmVxdWVzdC5wYXJhbXMgPSBwYXJhbXM7XHJcbiAgICB0aGlzLnRyZWVyZXN1bHQgPSB1bmRlZmluZWQ7XHJcbiAgfVxyXG5cclxuICBncmlkVmlldyA9IChpc1N3aXRjaDogYm9vbGVhbiA9IGZhbHNlKSA9PiB7XHJcbiAgICB0aGlzLmN1cnJlbnRWaWV3ID0gVmlldy5HUklEO1xyXG4gICAgdGhpcy5kZWZhdWx0T3JnaExldmVsRGlzYWJsZWQgPSB0cnVlO1xyXG4gICAgdGhpcy5zZWFyY2hTcGVjaWZpY0JyYW5jaERpc2FibGVkID0gdHJ1ZTtcclxuICAgIGxldCBwYXJhbXMgPSBuZXcgSHR0cFBhcmFtcygpO1xyXG4gICAgcGFyYW1zID0gcGFyYW1zLnNldCgnZm9ybWF0JywgJ2xpc3QnKTtcclxuXHJcbiAgICBpZiAoaXNTd2l0Y2gpIHtcclxuICAgICAgdGhpcy5nZXRWaWV3U3dpdGNoU2VhcmNoUGFyYW1zKHBhcmFtcyk7XHJcbiAgICB9XHJcbiAgICBpZiAocGFyYW1zLmhhcygnZGVmYXVsdGxldmVsJykpXHJcbiAgICAgIHBhcmFtcyA9IHBhcmFtcy5kZWxldGUoJ2RlZmF1bHRsZXZlbCcpO1xyXG4gICAgcGFyYW1zID0gcGFyYW1zLmFwcGVuZCgnZGVmYXVsdGxldmVsJywgZ2V0Tm9kZUxldmVsTmFtZSh0aGlzLm9yZ2hMZXZlbCwgdGhpcy5vcmdoTGV2ZWxTZWFyY2gsICdsZXZlbCcpLnNob3J0Q29kZSk7XHJcblxyXG4gICAgLy8gdHNsaW50OmRpc2FibGUtbmV4dC1saW5lOiBwcmVmZXItZm9yLW9mXHJcbiAgICBmb3IgKGxldCBpID0gMDsgaSA8IHRoaXMub3JnaExldmVsLmxlbmd0aDsgaSsrKSB7XHJcbiAgICAgIGlmICh0aGlzLmFsbG93ZWRsZXZlbCA9PT0gdGhpcy5vcmdoTGV2ZWxbaV0udmFsdWUpIHtcclxuICAgICAgICBwYXJhbXMgPSBwYXJhbXMuc2V0KCdhbGxvd2VkbGV2ZWwnLCB0aGlzLm9yZ2hMZXZlbFtpXS5zaG9ydENvZGUpO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICB9XHJcbiAgICB9XHJcblxyXG4gICAgcGFyYW1zID0gcGFyYW1zLmFwcGVuZCgnaXNmcm9tbG9va3VwJywgdGhpcy5pc2Zyb21sb29rdXAudG9TdHJpbmcoKSk7XHJcbiAgICAvLyBwYXJhbXMgPSBwYXJhbXMuYXBwZW5kKCdlZmZkYXRlZmlsdGVyJywgdGhpcy5lZmZkYXRlZmlsdGVyLnRvU3RyaW5nKCkpO1xyXG4gICAgdGhpcy50cmVlUmVxdWVzdC5wYXJhbXMgPSBwYXJhbXM7XHJcbiAgICB0aGlzLmxpc1JlcXVlc3QucGFyYW1zID0gcGFyYW1zO1xyXG4gIH1cclxuXHJcbiAgZ3JpZEV2ZW50UmVzcG9uc2UgPSAoZXYpID0+IHtcclxuICAgIHN3aXRjaCAoZXYuZXZlbnR0eXBlKSB7XHJcbiAgICAgIGNhc2UgRXZlbnRUeXBlLkNMSUNLOlxyXG5cclxuICAgICAgICBpZiAodGhpcy5kZWZhdWx0T3JnaExldmVsID09PSB0aGlzLmFsbG93ZWRsZXZlbCAmJiAoZ2V0Tm9kZUxldmVsTmFtZSh0aGlzLm9yZ2hMZXZlbCwgdGhpcy5vcmdoTGV2ZWxTZWFyY2gsICdsZXZlbCcpLnZhbHVlID09PSB0aGlzLmFsbG93ZWRsZXZlbCAmJiB0aGlzLmN1cnJlbnRWaWV3ID09PSBWaWV3LkdSSUQpKSB7XHJcbiAgICAgICAgICBzd2l0Y2ggKHRoaXMubG9va3VwVHlwZSkge1xyXG4gICAgICAgICAgICBjYXNlIEVMb29rdXBUeXBlLlNJTkdMRTpcclxuXHQgICAgY2FzZSBFTG9va3VwVHlwZS5NVUxUSTpcclxuICAgICAgICAgICAgICBjb25zdCB0YXJnZXRWYWx1ZTogQ29kZSA9IHsgc2hvcnRDb2RlOiAnJywgZGVzYzogJycsIGlkOiAtMSwgdGFibGU6ICcnIH07XHJcbiAgICAgICAgICAgICAgaWYgKGV2LmRhdGEgIT09IHVuZGVmaW5lZCAmJiBldi5kYXRhLmVudGl0eWlkID49IDApIHtcclxuICAgICAgICAgICAgICAgIHRhcmdldFZhbHVlLmlkID0gZXYuZGF0YS5lbnRpdHlpZCBhcyBudW1iZXI7XHJcbiAgICAgICAgICAgICAgICB0YXJnZXRWYWx1ZS5kZXNjID0gZXYuZGF0YS5uYW1lO1xyXG4gICAgICAgICAgICAgICAgdGFyZ2V0VmFsdWUuc2hvcnRDb2RlID0gJyc7XHJcbiAgICAgICAgICAgICAgfVxyXG4gICAgICAgICAgICAgIHRoaXMucmVzdWx0ID0gdGFyZ2V0VmFsdWU7XHJcbiAgICAgICAgICAgICAgdGhpcy5jdXJyZW50U2VsZWN0ZWROb2RlID0gbnVsbDtcclxuICAgICAgICAgICAgICB0aGlzLnNob3dTZWxlY3RlZCh0YXJnZXRWYWx1ZSwgdHJ1ZSk7XHJcbiAgICAgICAgICAgICAgaWYgKHRoaXMucmVzdWx0ICYmIHRoaXMucmVzdWx0LmlkID4gMCkge1xyXG4gICAgICAgICAgICAgICAgdGhpcy5yZWdpc3Rlck9uQ2hhbmdlRm4odGhpcy5yZXN1bHQpO1xyXG4gICAgICAgICAgICAgIH1cclxuICAgICAgICAgICAgICBicmVhaztcclxuICAgICAgICAgICAgZGVmYXVsdDpcclxuICAgICAgICAgICAgICBicmVhaztcclxuICAgICAgICAgIH1cclxuXHJcbiAgICAgICAgICBpZiAodGhpcy5pc2Zyb21sb29rdXApIHsgdGhpcy5pc1BhbmVsT3BlbjEgPSBmYWxzZTsgfVxyXG4gICAgICAgIH0gLy8gdGhpcy5zZXRSZXN1bHQoZXYuZGF0YSk7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGRlZmF1bHQ6XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBzZXREaXNhYmxlZFN0YXRlKGJvb2xWKTogdm9pZCB7XHJcbiAgICB0aGlzLmRpc2FibGVkID0gYm9vbFY7XHJcbiAgfVxyXG5cclxuICBzaG93U2VsZWN0ZWQgPSAobm9kZSwgc2VsZWN0ZWQpID0+IHtcclxuICAgIGlmICgobm9kZS5uYW1lICE9PSAnT3JnYW5pemF0aW9uIEhpZXJhcmNoeScpIHx8IChub2RlLmxhc3RuYW1lICE9PSAnMzEwMjAxNl9QVDIxJykpIHtcclxuICAgICAgaWYgKHRoaXMuaXNmcm9tbG9va3VwKSB7XHJcbiAgICAgICAgaWYgKHRoaXMuYWxsb3dNdWx0aXBsZVNlbGVjdGlvbikge1xyXG4gICAgICAgICAgaWYgKHNlbGVjdGVkKSB7XHJcbiAgICAgICAgICAgIHRoaXMuc2VsZWN0ZWRub2RlcyA9ICh0aGlzLnNlbGVjdGVkbm9kZXMgPT09IHVuZGVmaW5lZCkgPyBbXSA6IHRoaXMuc2VsZWN0ZWRub2RlcztcclxuICAgICAgICAgICAgKHRoaXMuc2VsZWN0ZWRub2RlcyBhcyBBcnJheTxDb2RlPikucHVzaChub2RlKTtcclxuICAgICAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgICAgIGlmICh0aGlzLnNlbGVjdGVkbm9kZXMgIT09IHVuZGVmaW5lZCkge1xyXG4gICAgICAgICAgICAgIGNvbnN0IGluZGV4ID0gKHRoaXMuc2VsZWN0ZWRub2RlcyBhcyBBcnJheTxDb2RlPikuaW5kZXhPZihub2RlKTtcclxuICAgICAgICAgICAgICAodGhpcy5zZWxlY3RlZG5vZGVzIGFzIEFycmF5PENvZGU+KS5zcGxpY2UoaW5kZXgsIDEpO1xyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfSBlbHNlIHtcclxuICAgICAgICAgICh0aGlzLnNlbGVjdGVkbm9kZXMgYXMgQ29kZSkgPSBub2RlO1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG5cclxuICAgIH1cclxuICB9XHJcblxyXG4gIGdldFZpZXdTd2l0Y2hTZWFyY2hQYXJhbXMgPSAocGFyYW1zKSA9PiB7XHJcbiAgICBwYXJhbXMgPSBwYXJhbXMuYXBwZW5kKCdzZWFyY2hsZXZlbCcsIGdldE5vZGVMZXZlbE5hbWUodGhpcy5vcmdoTGV2ZWwsIHRoaXMub3JnaExldmVsU2VhcmNoLCAnbGV2ZWwnKS5zaG9ydENvZGUpO1xyXG4gICAgcGFyYW1zID0gcGFyYW1zLmFwcGVuZCgnY2l0eW5hbWUnLCB0aGlzLm9yZ2hDaXR5KTtcclxuICAgIHBhcmFtcyA9IHBhcmFtcy5hcHBlbmQoJ3ppcGNvZGUnLCB0aGlzLm9yZ2haaXBDb2RlKTtcclxuICAgIHBhcmFtcyA9IHBhcmFtcy5hcHBlbmQoJ2xvb2t1cHN0cmluZycsIHRoaXMudGV4dFNlYXJjaCk7XHJcbiAgICBwYXJhbXMgPSBwYXJhbXMuYXBwZW5kKCdzdGF0ZWlkJywgKHRoaXMuc3RhdGUgIT09IHVuZGVmaW5lZCAmJiB0aGlzLnN0YXRlLmlkID49IDApID9cclxuICAgICAgdGhpcy5zdGF0ZS5pZC50b1N0cmluZygpIDogJzAnKTtcclxuICAgIGlmICh0aGlzLmN1cnJlbnRTZWxlY3RlZE5vZGUgJiYgdGhpcy5jdXJyZW50VmlldyA9PT0gVmlldy5UUkVFKSB7XHJcbiAgICAgIHBhcmFtcyA9IHBhcmFtcy5hcHBlbmQoJ3RyZWVub2RlJywgdGhpcy5jdXJyZW50U2VsZWN0ZWROb2RlLmNvZGUpO1xyXG4gICAgICBwYXJhbXMgPSBwYXJhbXMuYXBwZW5kKCdub2RlaWQnLCB0aGlzLmN1cnJlbnRTZWxlY3RlZE5vZGUuaWQudG9TdHJpbmcoKSk7XHJcbiAgICB9XHJcbiAgfVxyXG59XHJcblxyXG5mdW5jdGlvbiBnZXROb2RlTGV2ZWxOYW1lKG9wdGlvbnMsIHZhbHVlLCBrZXkgPSAnbGV2ZWwnKSB7XHJcbiAgbGV0IGxldmVsOiBPcmdoRW50aXR5O1xyXG5cclxuICBzd2l0Y2ggKGtleSkge1xyXG4gICAgY2FzZSAnY29kZSc6XHJcbiAgICAgIC8vIHRzbGludDpkaXNhYmxlLW5leHQtbGluZTogcHJlZmVyLWZvci1vZlxyXG4gICAgICBmb3IgKGxldCBpID0gMDsgaSA8IG9wdGlvbnMubGVuZ3RoOyBpKyspIHtcclxuICAgICAgICBjb25zdCBvcHQgPSBvcHRpb25zW2ldO1xyXG4gICAgICAgIGlmIChvcHQuc2hvcnRDb2RlID09PSB2YWx1ZSkge1xyXG4gICAgICAgICAgbGV2ZWwgPSBvcHQ7XHJcbiAgICAgICAgICBicmVhaztcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgICAgYnJlYWs7XHJcbiAgICBjYXNlICdsZXZlbCc6XHJcblxyXG4gICAgICAvLyB0c2xpbnQ6ZGlzYWJsZS1uZXh0LWxpbmU6IHByZWZlci1mb3Itb2ZcclxuICAgICAgZm9yIChsZXQgaSA9IDA7IGkgPCBvcHRpb25zLmxlbmd0aDsgaSsrKSB7XHJcbiAgICAgICAgY29uc3Qgb3B0ID0gb3B0aW9uc1tpXTtcclxuICAgICAgICBpZiAob3B0LnZhbHVlID09PSB2YWx1ZSkge1xyXG4gICAgICAgICAgbGV2ZWwgPSBvcHQ7XHJcbiAgICAgICAgICBicmVhaztcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgIGRlZmF1bHQ6XHJcbiAgICAgIGJyZWFrO1xyXG4gIH1cclxuICByZXR1cm4gbGV2ZWw7XHJcbn1cclxuIl19