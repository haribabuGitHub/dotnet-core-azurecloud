/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/lookup/orghlookup/orghlookup.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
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
export class OrghlookupComponent extends BaseComponent {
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoib3JnaGxvb2t1cC5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL2xvb2t1cC9vcmdobG9va3VwL29yZ2hsb29rdXAuY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7O0FBQUEsT0FBTyxFQUFFLGNBQWMsRUFBRSxNQUFNLDZDQUE2QyxDQUFDO0FBQzdFLE9BQU8sRUFBRSxpQkFBaUIsRUFBRSxNQUFNLHNCQUFzQixDQUFDO0FBQ3pELE9BQU8sRUFBRSxTQUFTLEVBQUUsTUFBTSxtQ0FBbUMsQ0FBQztBQUM5RCxPQUFPLEVBQUUsVUFBVSxFQUFFLE1BQU0sc0JBQXNCLENBQUM7QUFFbEQsT0FBTyxFQUF3QixpQkFBaUIsRUFBRSxNQUFNLGdCQUFnQixDQUFDO0FBQ3pFLE9BQU8sRUFBRSxhQUFhLEVBQUUsTUFBTSx1QkFBdUIsQ0FBQztBQUN0RCxPQUFPLEVBQVksT0FBTyxFQUF1QixNQUFNLCtDQUErQyxDQUFDO0FBRXZHLE9BQU8sRUFBRSxTQUFTLEVBQVUsS0FBSyxFQUFFLFVBQVUsRUFBRSxNQUFNLEVBQUUsWUFBWSxFQUFFLFNBQVMsRUFBNEIsTUFBTSxlQUFlLENBQUM7QUFDaEksT0FBTyxFQUFFLFdBQVcsRUFBRSxJQUFJLEVBQUUsUUFBUSxFQUE0QixNQUFNLCtCQUErQixDQUFDO0FBQ3RHLE9BQU8sRUFBRSxVQUFVLEVBQUUsTUFBTSxtQkFBbUIsQ0FBQztBQUMvQyxPQUFPLEVBQUUsV0FBVyxFQUFFLE1BQU0saURBQWlELENBQUM7O0FBRTlFLE1BQUssSUFBSTtJQUNQLElBQUksR0FBQTtJQUNKLElBQUksR0FBQTtFQUNMOzs7O01BRUssU0FBUyxHQUFzQjtJQUNuQztRQUNFLFNBQVMsRUFBRSxHQUFHO1FBQ2QsS0FBSyxFQUFFLFFBQVE7UUFDZixLQUFLLEVBQUUsSUFBSTtLQUNaO0lBQ0Q7UUFDRSxTQUFTLEVBQUUsSUFBSTtRQUNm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MEM7WUFDMUMsS0FBSyxJQUFJLENBQUMsR0FBRyxDQUFDLEVBQUUsQ0FBQyxHQUFHLE9BQU8sQ0FBQyxNQUFNLEVBQUUsQ0FBQyxFQUFFLEVBQUU7O3NCQUNqQyxHQUFHLEdBQUcsT0FBTyxDQUFDLENBQUMsQ0FBQztnQkFDdEIsSUFBSSxHQUFHLENBQUMsU0FBUyxLQUFLLEtBQUssRUFBRTtvQkFDM0IsS0FBSyxHQUFHLEdBQUcsQ0FBQztvQkFDWixNQUFNO2lCQUNQO2FBQ0Y7WUFDRCxNQUFNO1FBQ1IsS0FBSyxPQUFPO1lBRVYsMENBQTBDO1lBQzFDLEtBQUssSUFBSSxDQUFDLEdBQUcsQ0FBQyxFQUFFLENBQUMsR0FBRyxPQUFPLENBQUMsTUFBTSxFQUFFLENBQUMsRUFBRSxFQUFFOztzQkFDakMsR0FBRyxHQUFHLE9BQU8sQ0FBQyxDQUFDLENBQUM7Z0JBQ3RCLElBQUksR0FBRyxDQUFDLEtBQUssS0FBSyxLQUFLLEVBQUU7b0JBQ3ZCLEtBQUssR0FBRyxHQUFHLENBQUM7b0JBQ1osTUFBTTtpQkFDUDthQUNGO1FBQ0g7WUFDRSxNQUFNO0tBQ1Q7SUFDRCxPQUFPLEtBQUssQ0FBQztBQUNmLENBQUMiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBNZXNzYWdlU2VydmljZSB9IGZyb20gJy4vLi4vLi4vLi4vc2VydmljZXMvdG9hc3Rlci9tZXNzYWdlLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBPcmdobG9va3VwU2VydmljZSB9IGZyb20gJy4vb3JnaGxvb2t1cC5zZXJ2aWNlJztcclxuaW1wb3J0IHsgRXZlbnRUeXBlIH0gZnJvbSAnLi8uLi8uLi8uLi9tb2RlbHMvZ3JpZC9ncmlkLm1vZGVsJztcclxuaW1wb3J0IHsgSHR0cFBhcmFtcyB9IGZyb20gJ0Bhbmd1bGFyL2NvbW1vbi9odHRwJztcclxuaW1wb3J0IHsgSUNvZGVzIH0gZnJvbSAnLi8uLi8uLi8uLi9tb2RlbHMvbG9va3VwL2xvb2t1cC5tb2RlbCc7XHJcbmltcG9ydCB7IENvbnRyb2xWYWx1ZUFjY2Vzc29yLCBOR19WQUxVRV9BQ0NFU1NPUiB9IGZyb20gJ0Bhbmd1bGFyL2Zvcm1zJztcclxuaW1wb3J0IHsgQmFzZUNvbXBvbmVudCB9IGZyb20gJy4vLi4vLi4vYmFzZWNvbXBvbmVudCc7XHJcbmltcG9ydCB7IElSZXF1ZXN0LCBFQWN0aW9uLCBFTWV0aG9kLCBPcmdoRW50aXR5IH0gZnJvbSAnLi8uLi8uLi8uLi9tb2RlbHMvc3RhcnR1cC9jb25maWd1cmF0aW9uLm1vZGVsJztcclxuaW1wb3J0IHsgVHJlZU5vZGUgfSBmcm9tICcuLy4uLy4uL3RyZWUvdHJlZS5pbnRlcmZhY2UnO1xyXG5pbXBvcnQgeyBDb21wb25lbnQsIE9uSW5pdCwgSW5wdXQsIGZvcndhcmRSZWYsIE91dHB1dCwgRXZlbnRFbWl0dGVyLCBWaWV3Q2hpbGQsIE9uQ2hhbmdlcywgU2ltcGxlQ2hhbmdlcyB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBFTG9va3VwVHlwZSwgTW9kZSwgR3JpZE1vZGUsIEVVc2VyTG9va3VwT3B0aW9ucywgQ29kZSB9IGZyb20gJy4uLy4uLy4uL21vZGVscy9sb29rdXAvbG9va3VwJztcclxuaW1wb3J0IHsgTWF0U2lkZW5hdiB9IGZyb20gJ0Bhbmd1bGFyL21hdGVyaWFsJztcclxuaW1wb3J0IHsgU0VBUkNIRVZFTlQgfSBmcm9tICcuL29yZ2hsb29rdXAtc2VhcmNoL29yZ2hsb29rdXAtc2VhcmNoLmNvbXBvbmVudCc7XHJcblxyXG5lbnVtIFZpZXcge1xyXG4gIEdSSUQsXHJcbiAgVFJFRVxyXG59XHJcblxyXG5jb25zdCBvcmdoTGV2ZWw6IEFycmF5PE9yZ2hFbnRpdHk+ID0gW1xyXG4gIHtcclxuICAgIHNob3J0Q29kZTogJ0MnLFxyXG4gICAgbGFiZWw6ICdDbGllbnQnLFxyXG4gICAgdmFsdWU6IDEwMDVcclxuICB9LFxyXG4gIHtcclxuICAgIHNob3J0Q29kZTogJ0NPJyxcclxuICAgIGxhYmVsOiAnQ29tcGFueScsXHJcbiAgICB2YWx1ZTogMTAwNlxyXG4gIH0sXHJcbiAge1xyXG4gICAgc2hvcnRDb2RlOiAnTycsXHJcbiAgICBsYWJlbDogJ09wZXJhdGlvbicsXHJcbiAgICB2YWx1ZTogMTAwN1xyXG4gIH0sXHJcbiAge1xyXG4gICAgc2hvcnRDb2RlOiAnUicsXHJcbiAgICBsYWJlbDogJ1JlZ2lvbicsXHJcbiAgICB2YWx1ZTogMTAwOFxyXG4gIH0sXHJcbiAge1xyXG4gICAgc2hvcnRDb2RlOiAnRCcsXHJcbiAgICBsYWJlbDogJ0RpdmlzaW9uJyxcclxuICAgIHZhbHVlOiAxMDA5XHJcbiAgfSxcclxuICB7XHJcbiAgICBzaG9ydENvZGU6ICdMJyxcclxuICAgIGxhYmVsOiAnTG9jYXRpb24nLFxyXG4gICAgdmFsdWU6IDEwMTBcclxuICB9LFxyXG4gIHtcclxuICAgIHNob3J0Q29kZTogJ0YnLFxyXG4gICAgbGFiZWw6ICdGYWNpbGl0eScsXHJcbiAgICB2YWx1ZTogMTAxMVxyXG4gIH0sXHJcbiAge1xyXG4gICAgc2hvcnRDb2RlOiAnRFQnLFxyXG4gICAgbGFiZWw6ICdEZXBhcnRtZW50JyxcclxuICAgIHZhbHVlOiAxMDEyXHJcbiAgfVxyXG5dO1xyXG5cclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiAnZHhjLWNsYWltcy1vcmdobG9va3VwJyxcclxuICB0ZW1wbGF0ZVVybDogJy4vb3JnaGxvb2t1cC5jb21wb25lbnQuaHRtbCcsXHJcbiAgc3R5bGVVcmxzOiBbJy4vb3JnaGxvb2t1cC5jb21wb25lbnQuc2NzcyddLFxyXG4gIHByb3ZpZGVyczogW3tcclxuICAgIHByb3ZpZGU6IE5HX1ZBTFVFX0FDQ0VTU09SLFxyXG4gICAgdXNlRXhpc3Rpbmc6IGZvcndhcmRSZWYoKCkgPT4gT3JnaGxvb2t1cENvbXBvbmVudCksXHJcbiAgICBtdWx0aTogdHJ1ZVxyXG4gIH1dXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBPcmdobG9va3VwQ29tcG9uZW50IGV4dGVuZHMgQmFzZUNvbXBvbmVudFxyXG4gIGltcGxlbWVudHMgQ29udHJvbFZhbHVlQWNjZXNzb3IsIE9uSW5pdCwgT25DaGFuZ2VzIHtcclxuXHJcblxyXG4gIEBJbnB1dCgndHJlZXJlcXVlc3QnKSB0cmVlUmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgQElucHV0KCd0b3Bub2RlJykgdG9wTm9kZSA9IG5ldyBBcnJheTxUcmVlTm9kZT4oKTtcclxuICBASW5wdXQoKSBsYWJlbCA9ICdPcmdoIExvb2t1cCc7XHJcbiAgQFZpZXdDaGlsZCgnZHJhd2VyJywgeyBzdGF0aWM6IGZhbHNlIH0pIHNpZGVuYXY6IE1hdFNpZGVuYXY7XHJcbiAgQElucHV0KCdpZCcpIGlkOiBzdHJpbmc7XHJcbiAgQElucHV0KCdsb29rdXB0eXBlJykgbG9va3VwVHlwZTogRUxvb2t1cFR5cGUgPSBFTG9va3VwVHlwZS5TSU5HTEU7XHJcbiAgQElucHV0KCdhbGxvd211bHRpcGxlc2VsZWN0aW9uJykgYWxsb3dNdWx0aXBsZVNlbGVjdGlvbiA9IHRoaXMubG9va3VwVHlwZSA9PT0gRUxvb2t1cFR5cGUuU0lOR0xFID8gZmFsc2UgOiB0cnVlO1xyXG4gIEBJbnB1dCgncmVtb3ZlaWNvbmFyaWFsYWJlbCcpIHJlbW92ZWljb25hcmlhbGFiZWw6IHN0cmluZztcclxuICBASW5wdXQoJ21vZGUnKSBtb2RlOiBNb2RlID0gTW9kZS5HUklEO1xyXG4gIEBJbnB1dCgnZ3JpZG1vZGUnKSBncmlkTW9kZTogR3JpZE1vZGUgPSBHcmlkTW9kZS5NT0RBbDtcclxuICBASW5wdXQoJ2tleScpIGtleTogc3RyaW5nO1xyXG4gIEBJbnB1dCgnaXNyZXF1aXJlZCcpIHJlcXVpcmVkOiBib29sZWFuO1xyXG4gIEBJbnB1dCgpIGRpc2FibGVEZWZhdWx0TGV2ZWwgPSBmYWxzZTtcclxuICBASW5wdXQoKSBvcmdoTGV2ZWxTZWFyY2hEaXNhYmxlZCA9IGZhbHNlO1xyXG4gIEBJbnB1dCgpIGFsbG93VHJlZVZpZXcgPSB0cnVlO1xyXG4gIEBJbnB1dCgpIGdyaWRTdGF0ZVJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIEBJbnB1dCgncmVzb3VyY2VyZXF1ZXN0JykgcmVzb3VyY2VSZXF1ZXN0OiBJUmVxdWVzdDtcclxuICAgIEBJbnB1dCgnbGV2ZWwnKSBsZXZlbDogc3RyaW5nO1xyXG4gIEBPdXRwdXQoKSBhY3Rpb24gPSBuZXcgRXZlbnRFbWl0dGVyPEVBY3Rpb24+KCk7XHJcbiAgQElucHV0KCdkaXNhYmxlZCcpIGRpc2FibGVkOiBmYWxzZTtcclxuICBAT3V0cHV0KClcclxuICByZXN1bHRDaGFuZ2U6IEV2ZW50RW1pdHRlcjxDb2RlIHwgQXJyYXk8Q29kZT4+ID0gbmV3IEV2ZW50RW1pdHRlcjxDb2RlIHwgQXJyYXk8Q29kZT4+KCk7XHJcblxyXG4gIEBPdXRwdXQoKVxyXG4gIHRyZWVyZXN1bHRDaGFuZ2U6IEV2ZW50RW1pdHRlcjxUcmVlTm9kZSB8IEFycmF5PFRyZWVOb2RlPj4gPSBuZXcgRXZlbnRFbWl0dGVyPFRyZWVOb2RlIHwgQXJyYXk8VHJlZU5vZGU+PigpO1xyXG4gIGlzU2VhcmNoIDogYm9vbGVhbiA9IGZhbHNlO1xyXG5cclxuICBASW5wdXQoKVxyXG4gIGdldCB0cmVlcmVzdWx0KCkge1xyXG4gICAgcmV0dXJuIHRoaXMudHJlZVJlc3VsdFZhbHVlO1xyXG4gIH1cclxuXHJcbiAgc2V0IHRyZWVyZXN1bHQodmFsOiBUcmVlTm9kZSkge1xyXG4gICAgaWYgKHZhbCAhPT0gdW5kZWZpbmVkKSB7XHJcblx0XHRpZih0aGlzLmxvb2t1cFR5cGUgPT09IEVMb29rdXBUeXBlLk1VTFRJKVxyXG5cdFx0e1xyXG5cdFx0XHRpZih0aGlzLnRyZWVSZXN1bHRWYWx1ZSA9PSB1bmRlZmluZWQpXHJcblx0XHRcdFx0XHR7XHJcblx0XHRcdFx0XHRcdHRoaXMudHJlZVJlc3VsdFZhbHVlID1bXTtcclxuXHRcdFx0XHRcdH1cclxuXHRcdFx0XHRcdFxyXG5cdFx0XHRcdFx0XHJcblx0XHRcclxuXHRcdH1cclxuXHRlbHNlXHJcblx0e1xyXG5cdFx0dGhpcy50cmVlUmVzdWx0VmFsdWUgPSB2YWw7XHJcblx0fVxyXG4gICAgICBpZiAodmFsICE9PSB1bmRlZmluZWQpIHtcclxuXHJcbiAgICAgICAgaWYgKHZhbC5uYW1lICE9PSAnT3JnYW5pemF0aW9uIEhpZXJhcmNoeScpIHtcclxuICAgICAgICAgIHRoaXMuY3VycmVudExldmVsID0gZ2V0Tm9kZUxldmVsTmFtZSh0aGlzLm9yZ2hMZXZlbCwgdmFsLmNvZGUsICdjb2RlJykgP1xyXG4gICAgICAgICAgICBnZXROb2RlTGV2ZWxOYW1lKHRoaXMub3JnaExldmVsLCB2YWwuY29kZSwgJ2NvZGUnKS5sYWJlbCA6ICcnO1xyXG4gICAgICAgIH1cclxuICAgICAgICBlbHNlIHtcclxuICAgICAgICAgIHRoaXMuY3VycmVudExldmVsID0gdGhpcy5yZXNvdXJjZS5ub25vZGVzZWxlY3QuZGVzY3JpcHRpb247XHJcbiAgICAgICAgfVxyXG5cclxuICAgICAgfVxyXG4gICAgICBzd2l0Y2ggKHRoaXMubG9va3VwVHlwZSkge1xyXG4gICAgICAgIGNhc2UgRUxvb2t1cFR5cGUuU0lOR0xFOlxyXG5cdFx0IGNvbnN0IHRhcmdldFZhbHVlOiBDb2RlID0geyBzaG9ydENvZGU6ICcnLCBkZXNjOiAnJywgaWQ6IC0xLCB0YWJsZTogJycgfTtcclxuICAgICAgICAgIGlmICh2YWwgIT09IHVuZGVmaW5lZCAmJiB2YWwuaWQgPj0gMCkge1xyXG4gICAgICAgICAgICB0YXJnZXRWYWx1ZS5pZCA9IHZhbC5pZDtcclxuICAgICAgICAgICAgdGFyZ2V0VmFsdWUuZGVzYyA9IHZhbC5sYXN0TmFtZTtcclxuICAgICAgICAgICAgdGFyZ2V0VmFsdWUuc2hvcnRDb2RlID0gdmFsLmFiYnJldmlhdGlvbjtcclxuICAgICAgICAgIH1cclxuICAgICAgICAgIHRoaXMuY3VycmVudFNlbGVjdGVkTm9kZSA9IHZhbC5pZCA8PSAwID8gdW5kZWZpbmVkIDogdmFsO1xyXG4gICAgICAgICAgdGhpcy5zaG93U2VsZWN0ZWQodGFyZ2V0VmFsdWUsIHRydWUpO1xyXG4gICAgICAgICAgYnJlYWs7XHJcbiAgICAgICAgICBjYXNlIEVMb29rdXBUeXBlLk1VTFRJOlxyXG4gICAgICAgICAgXHJcbiAgICAgICAgICBjb25zdCBmaWx0ZXJlZFZhbHVlID0gdGhpcy50cmVlUmVzdWx0VmFsdWUuZmlsdGVyKCh4KSA9PiAoeC5pZCA9PT0gdmFsLmlkKSk7XHJcbiAgICAgICAgICBpZiAoIWZpbHRlcmVkVmFsdWUgJiYgdmFsLmlkID4gMCkge1xyXG4gICAgICAgICAgICB0aGlzLnRyZWVSZXN1bHRWYWx1ZS5wdXNoKHZhbCk7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgXHJcblx0XHRcclxuXHRcdGNvbnN0IHRhcmdldFZhbHVlczogQ29kZSA9IHsgc2hvcnRDb2RlOiAnJywgZGVzYzogJycsIGlkOiAtMSwgdGFibGU6ICcnIH07XHJcbiAgICAgICAgICBpZiAodmFsICE9PSB1bmRlZmluZWQgJiYgdmFsLmlkID49IDApIHtcclxuICAgICAgICAgIHRhcmdldFZhbHVlcy5pZCA9IHZhbC5pZDtcclxuICAgICAgICAgICB0YXJnZXRWYWx1ZXMuZGVzYyA9IHZhbC5sYXN0TmFtZTtcclxuICAgICAgICAgICB0YXJnZXRWYWx1ZXMuc2hvcnRDb2RlID0gdmFsLmFiYnJldmlhdGlvbjtcclxuICAgICAgIH1cclxuICAgICAgICAgIHRoaXMuY3VycmVudFNlbGVjdGVkTm9kZSA9IHZhbC5pZCA8PSAwID8gdW5kZWZpbmVkIDogdmFsO1xyXG4gICAgICAgICAgIGlmIChnZXROb2RlTGV2ZWxOYW1lKHRoaXMub3JnaExldmVsLCB0aGlzLmN1cnJlbnRTZWxlY3RlZE5vZGUuY29kZSwgJ2NvZGUnKS52YWx1ZSA9PT0gdGhpcy5hbGxvd2VkbGV2ZWwpIHtcclxuXHRcdCAgaWYodGFyZ2V0VmFsdWVzLmlkID4gMClcclxuXHRcdCAge1xyXG5cdFx0XHQgdGhpcy5zaG93U2VsZWN0ZWQodGFyZ2V0VmFsdWVzLCB0cnVlKTsgXHJcblx0XHQgIH1cclxuICAgIH1cclxuICAgICAgICAgXHJcblx0XHQgIFxyXG5cdFx0XHJcbiAgICAgICAgICBicmVhaztcclxuICAgICAgICBkZWZhdWx0OlxyXG4gICAgICAgICAgYnJlYWs7XHJcbiAgICAgIH1cclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHN3aXRjaCAodGhpcy5sb29rdXBUeXBlKSB7XHJcbiAgICAgICAgY2FzZSBFTG9va3VwVHlwZS5TSU5HTEU6XHJcbiAgICAgICAgIFxyXG4gICAgICAgICAgY29uc3QgdGFyZ2V0VmFsdWU6IENvZGUgPSB7IHNob3J0Q29kZTogJycsIGRlc2M6ICcnLCBpZDogLTEsIHRhYmxlOiAnJyB9O1xyXG4gICAgICAgICAgdGhpcy5jdXJyZW50TGV2ZWwgPSAnJztcclxuICAgICAgICAgIHRoaXMudHJlZVJlc3VsdFZhbHVlID0gdGFyZ2V0VmFsdWU7XHJcbiAgICAgICAgICB0aGlzLmN1cnJlbnRTZWxlY3RlZE5vZGUgPSBudWxsO1xyXG4gICAgICAgICAgdGhpcy5zZWFyY2hTcGVjaWZpY0JyYW5jaCA9IGZhbHNlO1xyXG4gICAgICAgICAgdGhpcy5zaG93U2VsZWN0ZWQodGFyZ2V0VmFsdWUsIHRydWUpO1xyXG4gICAgICAgICAgYnJlYWs7XHJcbiAgICAgIH1cclxuXHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBASW5wdXQoKVxyXG4gIGdldCByZXN1bHQoKSB7XHJcbiAgICByZXR1cm4gdGhpcy5yZXN1bHRWYWx1ZTtcclxuICB9XHJcblxyXG4gIHNldCByZXN1bHQodmFsKSB7XHJcbiAgICB0aGlzLnJlc3VsdFZhbHVlID0gdmFsO1xyXG4gICAgdGhpcy5yZXN1bHRDaGFuZ2UuZW1pdCh0aGlzLnJlc3VsdFZhbHVlKTtcclxuICAgIC8vIHRoaXMucmVnaXN0ZXJPbkNoYW5nZUZuKHRoaXMucmVzdWx0VmFsdWUpO1xyXG4gIH1cclxuXHJcbiAgc2VhcmNoU3BlY2lmaWNCcmFuY2hEaXNhYmxlZCA9IGZhbHNlO1xyXG4gIGRlZmF1bHRPcmdoTGV2ZWxEaXNhYmxlZCA9IGZhbHNlO1xyXG4gIHNlbGVjdGVkbm9kZXM6IEFycmF5PENvZGU+IHwgQ29kZTtcclxuICBjdXJyZW50U2VsZWN0ZWROb2RlOiBUcmVlTm9kZTtcclxuICBjdXJyZW50TGV2ZWw6IHN0cmluZztcclxuICByZWxvYWRUcmVlID0gZmFsc2U7XHJcbiAgaXNQYW5lbE9wZW4xID0gZmFsc2U7XHJcbiAgcmVzb3VyY2U6IGFueTtcclxuICBWaWV3VHlwZSA9IFZpZXc7XHJcbiAgY3VycmVudFZpZXcgPSBWaWV3LlRSRUU7XHJcbiAgcmVzdWx0VmFsdWU7XHJcbiAgdHJlZVJlc3VsdFZhbHVlO1xyXG4gIHNlbGVjdGVkSW5kZXg6IG51bWJlciA9IDA7XHJcbiAgbGlzUmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgZGVmYXVsdFBhcmFtc0NvbmZpZ3VyYXRpb24gPSBuZXcgSHR0cFBhcmFtcygpO1xyXG4gIHBhcmFtcyA9IG5ldyBIdHRwUGFyYW1zKCk7XHJcbiAgb3JnaExldmVsID0gb3JnaExldmVsO1xyXG4gIGdyaWRJZCA9ICcnO1xyXG4gIGRlZmF1bHRPcmdoTGV2ZWw7XHJcbiAgaXNmcm9tbG9va3VwID0gdHJ1ZTtcclxuICBzZWFyY2hTcGVjaWZpY0JyYW5jaCA9IGZhbHNlO1xyXG4gIGVmZmRhdGVmaWx0ZXIgPSBmYWxzZTtcclxuICBvcmdoTGV2ZWxTZWFyY2ggPSAxMDA1O1xyXG4gIHRleHRTZWFyY2ggPSAnJztcclxuICBvcmdoQ2l0eSA9ICcnO1xyXG4gIHN0YXRlOiBJQ29kZXM7XHJcbiAgb3JnaFppcENvZGUgPSAnJztcclxuICBhbGxvd2VkbGV2ZWwgPSA4O1xyXG4gIHJlZ2lzdGVyT25DaGFuZ2VGbiA9ICh2YWx1ZSkgPT4geyB0aGlzLnJlc3VsdCA9IHZhbHVlOyB9O1xyXG4gIHJlZ2lzdGVyT25Ub3VjaEZuID0gKCkgPT4geyB9O1xyXG4gIHRyZWVEYXRhOiBhbnk7XHJcbiAgZXJyb3JUZXh0ID0gJyc7XHJcblxyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgaGVscGVyOiBPcmdobG9va3VwU2VydmljZSwgcHJpdmF0ZSBtZXNzYWdlU2VydmljZTogTWVzc2FnZVNlcnZpY2UpIHtcclxuICAgIHN1cGVyKCk7XHJcbiAgfVxyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICAgIHRoaXMudG9wTm9kZSA9IFt7XHJcbiAgICAgIGFiYnJldmlhdGlvbjogJycsXHJcbiAgICAgIG5hbWU6ICdPcmdhbml6YXRpb24gSGllcmFyY2h5JyxcclxuICAgICAgdGV4dDogJ09yZ2FuaXphdGlvbiBIaWVyYXJjaHknLFxyXG4gICAgICBsYXN0TmFtZTogJzMxMDIwMTZfUFQyMScsXHJcbiAgICAgIGlzY2hpbGQ6ICcxJyxcclxuICAgICAgY2hpbGRfbmFtZTogJ2NvbXBhbnknLFxyXG4gICAgICBjb2RlOiAnQycsXHJcbiAgICAgIGlkOiAtMjAwMDAsXHJcbiAgICAgIGxldmVsOiAnMScsXHJcbiAgICAgIGNoaWxkcmVuOiBbXSxcclxuICAgICAgaWNvbjogJ21hdGVyaWFsLWljb25zIG1kaSBtZGktZmlsZS10cmVlIGljb250cmVlJyxcclxuICAgICAgc3RhdGU6IHsgb3BlbmVkOiB0cnVlLCBkaXNhYmxlZDogdHJ1ZSB9XHJcbiAgICB9XTtcclxuICAgIGxldCBrZXlzID0gdGhpcy50cmVlUmVxdWVzdC5wYXJhbXMua2V5cygpO1xyXG4gICAgbGV0IHBhcm1hc0NvbmZpZyA9IG5ldyBIdHRwUGFyYW1zKCk7XHJcbiAgICBmb3IgKGxldCBpID0gMDsgaSA8IGtleXMubGVuZ3RoOyBpKyspIHtcclxuICAgICAgdGhpcy5kZWZhdWx0UGFyYW1zQ29uZmlndXJhdGlvbiA9IHRoaXMuZGVmYXVsdFBhcmFtc0NvbmZpZ3VyYXRpb24uc2V0KGtleXNbaV0sIHRoaXMudHJlZVJlcXVlc3QucGFyYW1zLmdldChrZXlzW2ldKSk7XHJcbiAgICB9XHJcbiAgICB0aGlzLmluaXRpYWxpemVQYXJhbXMoKTtcclxuXHRcclxuXHRpZiAodGhpcy5sb29rdXBUeXBlID09PSBFTG9va3VwVHlwZS5TSU5HTEUpIHtcclxuICAgICAgdGhpcy5hbGxvd011bHRpcGxlU2VsZWN0aW9uID0gZmFsc2U7XHJcbiAgICB9XHJcblx0ZWxzZVxyXG5cdHtcclxuXHRcdHRoaXMuYWxsb3dNdWx0aXBsZVNlbGVjdGlvbiA9IHRydWU7XHJcblx0fVxyXG5cclxuICB9XHJcblxyXG4gIG5nT25DaGFuZ2VzKGNoYW5nZXM6IFNpbXBsZUNoYW5nZXMpIHtcclxuICB9XHJcblxyXG4gIGNsb3NlUG9wdXAoKXtcclxuICAgIHRoaXMuaXNQYW5lbE9wZW4xID0gIXRoaXMuaXNQYW5lbE9wZW4xO1xyXG4gICAgdGhpcy5pc1NlYXJjaCA9IGZhbHNlO1xyXG4gIH1cclxuXHJcbiAgaW5pdGlhbGl6ZVBhcmFtcygpIHtcclxuICAgIGlmICh0aGlzLmFsbG93VHJlZVZpZXcpIHtcclxuICAgICAgdGhpcy5jdXJyZW50VmlldyA9IFZpZXcuVFJFRTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMuY3VycmVudFZpZXcgPSBWaWV3LkdSSUQ7XHJcbiAgICB9XHJcblxyXG4gICAgdGhpcy5kZWZhdWx0T3JnaExldmVsRGlzYWJsZWQgPSB0aGlzLmRpc2FibGVEZWZhdWx0TGV2ZWw7XHJcbiAgICBjb25zdCBkZWZhdWx0bGV2ZWxDb2RlID0gdGhpcy50cmVlUmVxdWVzdC5wYXJhbXMuZ2V0KCdkZWZhdWx0bGV2ZWwnKSAhPT0gbnVsbCA/XHJcbiAgICAgIHRoaXMudHJlZVJlcXVlc3QucGFyYW1zLmdldCgnZGVmYXVsdGxldmVsJykgOiAnJztcclxuXHJcbiAgICAvLyB0c2xpbnQ6ZGlzYWJsZS1uZXh0LWxpbmU6IHByZWZlci1mb3Itb2ZcclxuICAgIGZvciAobGV0IGkgPSAwOyBpIDwgdGhpcy5vcmdoTGV2ZWwubGVuZ3RoOyBpKyspIHtcclxuICAgICAgY29uc3QgbCA9IHRoaXMub3JnaExldmVsW2ldO1xyXG4gICAgICBpZiAoZGVmYXVsdGxldmVsQ29kZS50b0xvd2VyQ2FzZSgpID09PSBsLnNob3J0Q29kZS50b0xvd2VyQ2FzZSgpKSB7XHJcbiAgICAgICAgdGhpcy5kZWZhdWx0T3JnaExldmVsID0gbC52YWx1ZTtcclxuICAgICAgICBicmVhaztcclxuICAgICAgfVxyXG4gICAgfVxyXG5cclxuXHJcbiAgICBjb25zdCBhbGxvd2VkbGV2ZWxDb2RlID0gdGhpcy50cmVlUmVxdWVzdC5wYXJhbXMuZ2V0KCdhbGxvd2VkbGV2ZWwnKSAhPT0gbnVsbCA/XHJcbiAgICAgIHRoaXMudHJlZVJlcXVlc3QucGFyYW1zLmdldCgnYWxsb3dlZGxldmVsJykgOiAnRFQnO1xyXG4gICAgLy8gdHNsaW50OmRpc2FibGUtbmV4dC1saW5lOiBwcmVmZXItZm9yLW9mXHJcbiAgICBmb3IgKGxldCBpID0gMDsgaSA8IHRoaXMub3JnaExldmVsLmxlbmd0aDsgaSsrKSB7XHJcbiAgICAgIGNvbnN0IGwgPSB0aGlzLm9yZ2hMZXZlbFtpXTtcclxuICAgICAgaWYgKGFsbG93ZWRsZXZlbENvZGUudG9Mb3dlckNhc2UoKSA9PT0gbC5zaG9ydENvZGUudG9Mb3dlckNhc2UoKSkge1xyXG4gICAgICAgIHRoaXMuYWxsb3dlZGxldmVsID0gbC52YWx1ZTtcclxuICAgICAgfVxyXG4gICAgfVxyXG5cclxuICAgIHRoaXMuaXNmcm9tbG9va3VwID0gdGhpcy50cmVlUmVxdWVzdC5wYXJhbXMuZ2V0KCdpc2Zyb21sb29rdXAnKSAhPT0gbnVsbCA/XHJcbiAgICAgIHRoaXMudHJlZVJlcXVlc3QucGFyYW1zLmdldCgnaXNmcm9tbG9va3VwJykgYXMgdW5rbm93biBhcyBib29sZWFuIDogdHJ1ZTtcclxuXHJcbiAgICB0aGlzLmVmZmRhdGVmaWx0ZXIgPSB0aGlzLnRyZWVSZXF1ZXN0LnBhcmFtcy5nZXQoJ2VmZmRhdGVmaWx0ZXInKSAhPT0gbnVsbCA/XHJcbiAgICAgIHRoaXMudHJlZVJlcXVlc3QucGFyYW1zLmdldCgnZWZmZGF0ZWZpbHRlcicpIGFzIHVua25vd24gYXMgYm9vbGVhbiA6IGZhbHNlO1xyXG4gICAgdGhpcy5saXNSZXF1ZXN0ID0gT2JqZWN0LmFzc2lnbih7fSwgdGhpcy50cmVlUmVxdWVzdCk7XHJcbiAgICB0aGlzLmxpc1JlcXVlc3QucGFyYW1zID0gdGhpcy5saXNSZXF1ZXN0LnBhcmFtcy5zZXQoJ2Zvcm1hdCcsICdsaXN0Jyk7XHJcbiAgfVxyXG5cclxuICByZXNldCA9ICgpID0+IHtcclxuXHJcbiAgfVxyXG5cclxuICBsb29rdXBFdmVudCA9ICh2YWx1ZSkgPT4ge1xyXG4gICAgc3dpdGNoICh2YWx1ZSkge1xyXG4gICAgICBjYXNlIEVBY3Rpb24uQUREOlxyXG4gICAgICAgIGlmICh0aGlzLmFsbG93TXVsdGlwbGVTZWxlY3Rpb24pIHtcclxuICAgICAgICAgIHRoaXMuc2VsZWN0ZWRub2RlcyA9ICh0aGlzLnNlbGVjdGVkbm9kZXMgPT09IHVuZGVmaW5lZCkgPyBbXSA6IHRoaXMuc2VsZWN0ZWRub2RlcztcclxuICAgICAgICAgICh0aGlzLnNlbGVjdGVkbm9kZXMgYXMgQXJyYXk8Q29kZT4pLnB1c2godGhpcy5yZXN1bHQpO1xyXG4gICAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgICAodGhpcy5zZWxlY3RlZG5vZGVzIGFzIENvZGUpID0gdGhpcy5yZXN1bHQ7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIHRoaXMucmVnaXN0ZXJPbkNoYW5nZUZuKHRoaXMucmVzdWx0KTtcclxuICAgICAgICBicmVhaztcclxuICAgICAgY2FzZSBFQWN0aW9uLkFVVE9DT01QTEVURUlOSVQ6XHJcbiAgICAgICAgbGV0IGxzdFBhcmFtcyA9IG5ldyBIdHRwUGFyYW1zKCk7XHJcbiAgICAgICAgbHN0UGFyYW1zID0gdGhpcy5saXNSZXF1ZXN0LnBhcmFtcztcclxuICAgICAgICBpZiAobHN0UGFyYW1zLmhhcygnZGVmYXVsdGxldmVsJykpXHJcbiAgICAgICAgICBsc3RQYXJhbXMgPSBsc3RQYXJhbXMuZGVsZXRlKCdkZWZhdWx0bGV2ZWwnKTtcclxuICAgICAgICAvL3RoaXMubGlzUmVxdWVzdC5wYXJhbXMgPSBsc3RQYXJhbXMuYXBwZW5kKCdkZWZhdWx0bGV2ZWwnLCAnRFQnKTtcclxuICAgICAgICBmb3IgKGxldCBpID0gMDsgaSA8IHRoaXMub3JnaExldmVsLmxlbmd0aDsgaSsrKSB7XHJcbiAgICAgICAgICBpZiAodGhpcy5hbGxvd2VkbGV2ZWwgPT09IHRoaXMub3JnaExldmVsW2ldLnZhbHVlKSB7XHJcbiAgICAgICAgICAgIHRoaXMubGlzUmVxdWVzdC5wYXJhbXMgPSBsc3RQYXJhbXMuYXBwZW5kKCdkZWZhdWx0bGV2ZWwnLCB0aGlzLm9yZ2hMZXZlbFtpXS5zaG9ydENvZGUpO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuICAgICAgICBicmVhaztcclxuICAgICAgY2FzZSBFQWN0aW9uLlBBTkVMT1BFTjpcclxuICAgICAgICBpZiAodGhpcy5hbGxvd1RyZWVWaWV3KSB7XHJcbiAgICAgICAgICB0aGlzLnRyZWVWaWV3KCk7XHJcbiAgICAgICAgfSBlbHNlIHtcclxuICAgICAgICAgIHRoaXMuZ3JpZFZpZXcoKTtcclxuICAgICAgICB9XHJcblxyXG5cdFx0aWYodGhpcy5sZXZlbCAhPSB1bmRlZmluZWQpXHJcblx0XHR7XHJcblx0XHRcdGxldCBsZXZlbFBhcmFtcyA9IG5ldyBIdHRwUGFyYW1zKCk7XHJcbiAgICAgICAgbGV2ZWxQYXJhbXMgPSB0aGlzLnRyZWVSZXF1ZXN0LnBhcmFtcztcclxuICAgICAgICBpZiAobGV2ZWxQYXJhbXMuaGFzKCdhbGxvd2VkbGV2ZWwnKSlcclxuXHRcdHtcclxuICAgICAgICAgIGxldmVsUGFyYW1zID0gbGV2ZWxQYXJhbXMuZGVsZXRlKCdhbGxvd2VkbGV2ZWwnKTtcclxuXHRcdH1cclxuXHQgIHRoaXMudHJlZVJlcXVlc3QucGFyYW1zID0gbGV2ZWxQYXJhbXMuYXBwZW5kKCdhbGxvd2VkbGV2ZWwnLCB0aGlzLmxldmVsKTtcclxuXHRcdH1cclxuXHRcdGxldCBrZXlzID0gdGhpcy50cmVlUmVxdWVzdC5wYXJhbXMua2V5cygpO1xyXG4gICAgbGV0IHBhcm1hc0NvbmZpZyA9IG5ldyBIdHRwUGFyYW1zKCk7XHJcbiAgICBmb3IgKGxldCBpID0gMDsgaSA8IGtleXMubGVuZ3RoOyBpKyspIHtcclxuICAgICAgdGhpcy5kZWZhdWx0UGFyYW1zQ29uZmlndXJhdGlvbiA9IHRoaXMuZGVmYXVsdFBhcmFtc0NvbmZpZ3VyYXRpb24uc2V0KGtleXNbaV0sIHRoaXMudHJlZVJlcXVlc3QucGFyYW1zLmdldChrZXlzW2ldKSk7XHJcbiAgICB9XHJcblx0XHRcclxuICAgICAgICB0aGlzLnJlc2V0U2VhcmNoKCk7XHJcbiAgICAgICAgdGhpcy5oZWxwZXIubXVsdGlMaW5ndWFsUmVzb3VyY2UodGhpcy5yZXNvdXJjZVJlcXVlc3QpLnN1YnNjcmliZSgocmVzcG9uc2UpID0+IHtcclxuICAgICAgICAgIHRoaXMucmVzb3VyY2UgPSByZXNwb25zZS5fZW1iZWRkZWQucGFnZVJlc291cmNlcztcclxuICAgICAgICB9KTtcclxuICAgICAgICB0aGlzLmlzUGFuZWxPcGVuMSA9IHRydWU7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGNhc2UgRUFjdGlvbi5SRU1PVkU6XHJcbiAgICAgICAgaWYgKHRoaXMubG9va3VwVHlwZSA9PT0gRUxvb2t1cFR5cGUuU0lOR0xFKSB7XHJcbiAgICAgICAgICB0aGlzLnJlc3VsdCA9IHsgc2hvcnRDb2RlOiAnJywgaWQ6IDAsIGRlc2M6ICcnIH0gYXMgQ29kZTtcclxuICAgICAgICAgIHRoaXMucmVnaXN0ZXJPbkNoYW5nZUZuKHRoaXMucmVzdWx0KTtcclxuICAgICAgICB9XHJcblx0aWYgKHRoaXMubG9va3VwVHlwZSAgPT09IEVMb29rdXBUeXBlLk1VTFRJKSB7XHJcbiAgICAgICAgICAvL3RoaXMucmVzdWx0ID0geyBzaG9ydENvZGU6ICcnLCBpZDogMCwgZGVzYzogJycgfSBhcyBDb2RlO1xyXG5cdCAgY29uc3QgaW5kZXggPSB0aGlzLnJlc3VsdC5pbmRleE9mKHZhbHVlKTtcclxuICAgICAgICBpZiAoaW5kZXggPj0gMCkge1xyXG4gICAgICAgICAgdGhpcy5yZXN1bHQuc3BsaWNlKGluZGV4LCAxKTtcclxuICAgICAgICB9XHJcbiAgICAgICAgICB0aGlzLnJlZ2lzdGVyT25DaGFuZ2VGbih0aGlzLnJlc3VsdCk7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBkZWZhdWx0OlxyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgb3BlbmVkQ2hhbmdlID0gKGV2ZW50KSA9PiB7XHJcbiAgfVxyXG5cclxuICB3cml0ZVZhbHVlKHZhbDogYW55KTogdm9pZCB7XHJcbiAgICBpZiAodmFsKSB7XHJcbiAgICAgIHRoaXMucmVzdWx0VmFsdWUgPSB2YWw7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLnJlc3VsdFZhbHVlID0gdGhpcy5sb29rdXBUeXBlID09PSBFTG9va3VwVHlwZS5NVUxUSSA/IFtdIDoge307XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICByZWdpc3Rlck9uQ2hhbmdlKGZuOiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMucmVnaXN0ZXJPbkNoYW5nZUZuID0gZm47XHJcbiAgfVxyXG5cclxuICByZWdpc3Rlck9uVG91Y2hlZChmbjogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLnJlZ2lzdGVyT25Ub3VjaEZuID0gZm47XHJcbiAgfVxyXG5cclxuICBkaXNwbGF5Rm4gPSAoY29kZTogYW55KSA9PiB7XHJcbiAgICBpZiAoY29kZSAmJiAoY29kZS5zaG9ydENvZGUgfHwgY29kZS5kZXNjKSkge1xyXG4gICAgICByZXR1cm4gY29kZS5zaG9ydENvZGUgKyAnICcgKyBjb2RlLmRlc2M7XHJcbiAgICB9IGVsc2UgaWYgKGNvZGUgJiYgY29kZS5uYW1lKSB7XHJcbiAgICAgIHJldHVybiBjb2RlLm5hbWU7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICByZXR1cm4gJyc7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICByZXN1bHRGb3JtYXRmbiA9IChjb2RlOiBhbnkpID0+IHtcclxuICAgIGxldCByZXN1bHQ6IElDb2RlcyA9IHsgaWQ6IDAsIHNob3J0Q29kZTogJycsIGRlc2M6ICcnIH07XHJcblx0ICAgc3dpdGNoICh0aGlzLmxvb2t1cFR5cGUpIHtcclxuICAgICAgICBjYXNlIEVMb29rdXBUeXBlLlNJTkdMRTpcclxuXHQgIFxyXG4gICAgXHJcbiAgICBpZiAoY29kZSAmJiAoY29kZS5zaG9ydENvZGUgfHwgY29kZS5kZXNjKSkge1xyXG4gICAgICByZXN1bHQuaWQgPSBjb2RlLmlkO1xyXG4gICAgICByZXN1bHQuc2hvcnRDb2RlID0gY29kZS5zaG9ydENvZGU7XHJcbiAgICAgIHJlc3VsdC5kZXNjID0gY29kZS5kZXNjO1xyXG4gICAgfSBlbHNlIGlmIChjb2RlICYmIGNvZGUubGFzdE5hbWUpIHtcclxuICAgICAgcmVzdWx0LmlkID0gcGFyc2VJbnQoY29kZS5lbnRpdHlpZCk7XHJcbiAgICAgIHJlc3VsdC5zaG9ydENvZGUgPSBjb2RlLmFiYnJldmlhdGlvbjtcclxuICAgICAgcmVzdWx0LmRlc2MgPSBjb2RlLmxhc3ROYW1lO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgcmVzdWx0ID0gY29kZTtcclxuICAgIH1cclxuXHRicmVhaztcclxuXHRjYXNlIEVMb29rdXBUeXBlLk1VTFRJOlxyXG5cdCAgY29kZSA9IGNvZGVbMF07XHJcbiAgIGlmIChjb2RlICYmIChjb2RlLnNob3J0Q29kZSB8fCBjb2RlLmRlc2MpKSB7XHJcbiAgICAgIHJlc3VsdC5pZCA9IGNvZGUuaWQ7XHJcbiAgICAgIHJlc3VsdC5zaG9ydENvZGUgPSBjb2RlLnNob3J0Q29kZTtcclxuICAgICAgcmVzdWx0LmRlc2MgPSBjb2RlLmRlc2M7XHJcbiAgICB9IGVsc2UgaWYgKGNvZGUgJiYgY29kZS5sYXN0TmFtZSkge1xyXG4gICAgICByZXN1bHQuaWQgPSBwYXJzZUludChjb2RlLmVudGl0eWlkKTtcclxuICAgICAgcmVzdWx0LnNob3J0Q29kZSA9IGNvZGUuYWJicmV2aWF0aW9uO1xyXG4gICAgICByZXN1bHQuZGVzYyA9IGNvZGUubGFzdE5hbWU7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICByZXN1bHQgPSBjb2RlO1xyXG4gICAgfVxyXG5cdGJyZWFrO1xyXG5cdCAgIH1cclxuICAgIHJldHVybiByZXN1bHQ7XHJcbiAgfVxyXG5lc2NhcGVmcm9tQ2hpbGQoKXtcclxuICAgIHRoaXMuc2lkZW5hdi5vcGVuZWQgPSB0cnVlO1xyXG4gICAgdGhpcy5zZWFyY2goKTtcclxuICB9XHJcblxyXG4gIHNlYXJjaCA9ICgpID0+IHtcclxuICAgIGlmICh0aGlzLnNpZGVuYXYub3BlbmVkKSB7XHJcbiAgICAgIHRoaXMuaXNTZWFyY2ggPSB0cnVlO1xyXG4gICAgICBsZXQgcGFyYW1zID0gbmV3IEh0dHBQYXJhbXMoKTtcclxuICAgICAgcGFyYW1zID0gcGFyYW1zLmFwcGVuZCgnZm9ybWF0JywgdGhpcy5jdXJyZW50VmlldyA9PT0gVmlldy5UUkVFID8gJ3V4JyA6ICdsaXN0Jyk7XHJcbiAgICAgIC8vU3RhcnQgTm90IHJlcXVpcmVkIHdoaWxlIHNlYXJjaFxyXG4gICAgICBwYXJhbXMgPSBwYXJhbXMuYXBwZW5kKCdkZWZhdWx0bGV2ZWwnLCAnRFQnKTtcclxuICAgICAgLy9FbmQgTm90IHJlcXVpcmVkIHdoaWxlIHNlYXJjaFxyXG4gICAgICBwYXJhbXMgPSBwYXJhbXMuYXBwZW5kKCdzZWFyY2hsZXZlbCcsIGdldE5vZGVMZXZlbE5hbWUodGhpcy5vcmdoTGV2ZWwsIHRoaXMub3JnaExldmVsU2VhcmNoLCAnbGV2ZWwnKS5zaG9ydENvZGUpO1xyXG4gICAgICBwYXJhbXMgPSBwYXJhbXMuYXBwZW5kKCdjaXR5bmFtZScsIHRoaXMub3JnaENpdHkpO1xyXG4gICAgICBwYXJhbXMgPSBwYXJhbXMuYXBwZW5kKCd6aXBjb2RlJywgdGhpcy5vcmdoWmlwQ29kZSk7XHJcbiAgICAgIHBhcmFtcyA9IHBhcmFtcy5hcHBlbmQoJ2xvb2t1cHN0cmluZycsIHRoaXMudGV4dFNlYXJjaCk7XHJcbiAgICAgIHBhcmFtcyA9IHBhcmFtcy5hcHBlbmQoJ3N0YXRlaWQnLCAodGhpcy5zdGF0ZSAhPT0gdW5kZWZpbmVkICYmIHRoaXMuc3RhdGUuaWQgPj0gMCkgP1xyXG4gICAgICAgIHRoaXMuc3RhdGUuaWQudG9TdHJpbmcoKSA6ICcwJyk7XHJcbiAgICAgIC8vU3RhcnQgTm90IHJlcXVpcmVkIHdoaWxlIHNlYXJjaFxyXG4gICAgICBpZiAodGhpcy5jdXJyZW50VmlldyA9PT0gVmlldy5UUkVFKSB7XHJcbiAgICAgICAgZm9yIChsZXQgaSA9IDA7IGkgPCB0aGlzLm9yZ2hMZXZlbC5sZW5ndGg7IGkrKykge1xyXG4gICAgICAgICAgaWYgKHRoaXMuZGVmYXVsdE9yZ2hMZXZlbCA9PT0gdGhpcy5vcmdoTGV2ZWxbaV0udmFsdWUpIHtcclxuICAgICAgICAgICAgcGFyYW1zID0gcGFyYW1zLnNldCgnZGVmYXVsdGxldmVsJywgdGhpcy5vcmdoTGV2ZWxbaV0uc2hvcnRDb2RlKTtcclxuICAgICAgICAgICAgYnJlYWs7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG4gICAgICB9IGVsc2Uge1xyXG4gICAgICAgIGlmIChwYXJhbXMuaGFzKCdkZWZhdWx0bGV2ZWwnKSlcclxuICAgICAgICAgIHBhcmFtcyA9IHBhcmFtcy5kZWxldGUoJ2RlZmF1bHRsZXZlbCcpO1xyXG4gICAgICAgIHBhcmFtcyA9IHBhcmFtcy5hcHBlbmQoJ2RlZmF1bHRsZXZlbCcsIGdldE5vZGVMZXZlbE5hbWUodGhpcy5vcmdoTGV2ZWwsIHRoaXMub3JnaExldmVsU2VhcmNoLCAnbGV2ZWwnKS5zaG9ydENvZGUpO1xyXG4gICAgICB9XHJcbiAgICAgIHBhcmFtcyA9IHBhcmFtcy5hcHBlbmQoJ2FsbG93ZWRsZXZlbCcsICdEVCcpO1xyXG4gICAgICBmb3IgKGxldCBpID0gMDsgaSA8IHRoaXMub3JnaExldmVsLmxlbmd0aDsgaSsrKSB7XHJcbiAgICAgICAgaWYgKHRoaXMuYWxsb3dlZGxldmVsID09PSB0aGlzLm9yZ2hMZXZlbFtpXS52YWx1ZSkge1xyXG4gICAgICAgICAgcGFyYW1zID0gcGFyYW1zLnNldCgnYWxsb3dlZGxldmVsJywgdGhpcy5vcmdoTGV2ZWxbaV0uc2hvcnRDb2RlKTtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgICAgLy9FbmQgTm90IHJlcXVpcmVkIHdoaWxlIHNlYXJjaFxyXG4gICAgICBwYXJhbXMgPSBwYXJhbXMuYXBwZW5kKCdpc2Zyb21sb29rdXAnLCB0aGlzLmlzZnJvbWxvb2t1cC50b1N0cmluZygpKTtcclxuICAgICAgcGFyYW1zID0gcGFyYW1zLmFwcGVuZCgnZWZmZGF0ZWZpbHRlcicsIHRoaXMuZWZmZGF0ZWZpbHRlci50b1N0cmluZygpKTtcclxuICAgICAgaWYgKHRoaXMuY3VycmVudFNlbGVjdGVkTm9kZSAmJiB0aGlzLmN1cnJlbnRTZWxlY3RlZE5vZGUuaWQgPiAwKSB7XHJcbiAgICAgICAgcGFyYW1zID0gcGFyYW1zLmFwcGVuZCgndHJlZW5vZGUnLCB0aGlzLmN1cnJlbnRTZWxlY3RlZE5vZGUuY29kZSk7XHJcbiAgICAgICAgcGFyYW1zID0gcGFyYW1zLmFwcGVuZCgnbm9kZWlkJywgdGhpcy5jdXJyZW50U2VsZWN0ZWROb2RlLmlkLnRvU3RyaW5nKCkpO1xyXG4gICAgICB9XHJcbiAgICAgIHRoaXMudHJlZVJlcXVlc3QucGFyYW1zID0gcGFyYW1zO1xyXG4gICAgICBpZiAodGhpcy5jdXJyZW50VmlldyA9PT0gVmlldy5UUkVFKSB7XHJcbiAgICAgICAgdGhpcy5yZWxvYWRUcmVlID0gdHJ1ZTtcclxuICAgICAgICBzZXRUaW1lb3V0KCgpID0+IHtcclxuICAgICAgICAgIHRoaXMucmVsb2FkVHJlZSA9IGZhbHNlO1xyXG4gICAgICAgIH0pO1xyXG4gICAgICAgIHRoaXMudHJlZXJlc3VsdCA9IHVuZGVmaW5lZDtcclxuICAgICAgfVxyXG4gICAgICBlbHNlIHtcclxuICAgICAgICB0aGlzLmN1cnJlbnRWaWV3ID0gdW5kZWZpbmVkO1xyXG4gICAgICAgIHNldFRpbWVvdXQoKCkgPT4ge1xyXG4gICAgICAgICAgdGhpcy5jdXJyZW50VmlldyA9IFZpZXcuR1JJRDtcclxuICAgICAgICB9KTtcclxuICAgICAgfVxyXG4gICAgICB0aGlzLnNpZGVuYXYuY2xvc2UoKTtcclxuICAgICAgdGhpcy5pc1NlYXJjaCA9IGZhbHNlO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy5zaWRlbmF2Lm9wZW4oKTtcclxuICAgICAgdGhpcy5pc1NlYXJjaCA9IHRydWU7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBhY3Rpb25DaGFuZ2UgPSAoZXZlbnQ6IEVBY3Rpb24pID0+IHtcclxuICAgIHN3aXRjaCAoZXZlbnQpIHtcclxuICAgICAgY2FzZSBFQWN0aW9uLlNFTEVDVDpcclxuXHJcbiAgICAgICAgaWYgKGdldE5vZGVMZXZlbE5hbWUodGhpcy5vcmdoTGV2ZWwsIHRoaXMuY3VycmVudFNlbGVjdGVkTm9kZS5jb2RlLCAnY29kZScpLnZhbHVlID09PSB0aGlzLmFsbG93ZWRsZXZlbCkge1xyXG4gICAgICAgICAgXHJcblx0XHQgIGlmICh0aGlzLmFsbG93TXVsdGlwbGVTZWxlY3Rpb24gJiYgdGhpcy5yZXN1bHQubGVuZ3RoID4gMCkge1xyXG4gICAgICAgIGxldCBsaXN0OiBhbnkgPSBbXTtcclxuICAgICAgICBsaXN0ID0gdGhpcy5zZWxlY3RlZG5vZGVzO1xyXG5cdFx0XHRsZXQgc2VsZWN0ZWRWYWx1ZSA9IGxpc3RbbGlzdC5sZW5ndGggLTFdO1x0XHRcdCBcclxuICAgICAgICAgIGNvbnN0IGZpbHRlcmVkVmFsdWUgPSB0aGlzLnJlc3VsdC5maWx0ZXIoKHgpID0+ICh4LmlkID09PSBzZWxlY3RlZFZhbHVlLmlkKSk7XHJcbiAgICAgICAgICBpZiAoZmlsdGVyZWRWYWx1ZS5sZW5ndGggPT09IDApIHtcclxuICAgICAgICAgICAgXHJcblx0XHRcdHRoaXMucmVzdWx0LnB1c2goc2VsZWN0ZWRWYWx1ZSk7IFxyXG4gICAgICAgICAgfVxyXG5cdFx0IFxyXG4gICAgfVxyXG4gICAgZWxzZVxyXG4gICAge1xyXG4gICAgICB0aGlzLnJlc3VsdCA9IHRoaXMuc2VsZWN0ZWRub2RlcztcclxuICAgIH1cclxuICAgICAgICAgIGlmICh0aGlzLmlzZnJvbWxvb2t1cCkgeyB0aGlzLmlzUGFuZWxPcGVuMSA9IGZhbHNlOyB9XHJcblxyXG4gICAgICAgICAgaWYgKHRoaXMucmVzdWx0ICYmIHRoaXMucmVzdWx0LmlkID4gMCkge1xyXG4gICAgICAgICAgICB0aGlzLnJlZ2lzdGVyT25DaGFuZ2VGbih0aGlzLnJlc3VsdCk7XHJcbiAgICAgICAgICB9XHJcblx0XHQgIGVsc2UgaWYodGhpcy5hbGxvd011bHRpcGxlU2VsZWN0aW9uICYmIHRoaXMucmVzdWx0Lmxlbmd0aCA+IDApXHJcblx0XHRcdHtcclxuXHRcdFx0dGhpcy5yZWdpc3Rlck9uQ2hhbmdlRm4odGhpcy5yZXN1bHQpO1xyXG5cdFx0XHR9XHJcbiAgICAgICAgfVxyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBjYXNlIEVBY3Rpb24uUkVNT1ZFOlxyXG4gICAgICAgIHRoaXMucmVnaXN0ZXJPbkNoYW5nZUZuKHRoaXMucmVzdWx0KTtcclxuICAgICAgICBicmVhaztcclxuICAgICAgY2FzZSBFQWN0aW9uLk9OUkVBRFk6XHJcbiAgICAgICAgY29uc3QgdHJlZVJlc3BvbnNlID0gdGhpcy50cmVlRGF0YTtcclxuICAgICAgICBjb25zdCBkZWZhdWx0bGV2ZWxDb2RlID0gdHJlZVJlc3BvbnNlWydzZWxlY3RlZGxldmVsJ107XHJcbiAgICAgICAgdGhpcy5lcnJvclRleHQgPSB0cmVlUmVzcG9uc2VbJ2Vycm9yVGV4dCddO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBkZWZhdWx0OlxyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgfVxyXG4gICAgdGhpcy5hY3Rpb24uZW1pdChldmVudCk7XHJcbiAgfVxyXG5cclxuICByZXNldFNlYXJjaCA9ICgpID0+IHtcclxuICAgIHRoaXMub3JnaENpdHkgPSAnJztcclxuICAgIHRoaXMub3JnaFppcENvZGUgPSAnJztcclxuICAgIHRoaXMudGV4dFNlYXJjaCA9ICcnO1xyXG4gICAgLy8gdGhpcy5vcmdoTGV2ZWxTZWFyY2ggPSAxMDEyO1xyXG4gICAgLy8gdGhpcy5kZWZhdWx0T3JnaExldmVsID0gMTAxMjtcclxuICAgIGNvbnN0IGRlZmF1bHRsZXZlbENvZGUgPSB0aGlzLmRlZmF1bHRQYXJhbXNDb25maWd1cmF0aW9uLmdldCgnZGVmYXVsdGxldmVsJykgIT09IG51bGwgP1xyXG4gICAgICB0aGlzLmRlZmF1bHRQYXJhbXNDb25maWd1cmF0aW9uLmdldCgnZGVmYXVsdGxldmVsJykgOiAnJztcclxuXHJcbiAgICAvLyB0c2xpbnQ6ZGlzYWJsZS1uZXh0LWxpbmU6IHByZWZlci1mb3Itb2ZcclxuICAgIGZvciAobGV0IGkgPSAwOyBpIDwgdGhpcy5vcmdoTGV2ZWwubGVuZ3RoOyBpKyspIHtcclxuICAgICAgY29uc3QgbCA9IHRoaXMub3JnaExldmVsW2ldO1xyXG4gICAgICBpZiAoZGVmYXVsdGxldmVsQ29kZS50b0xvd2VyQ2FzZSgpID09PSBsLnNob3J0Q29kZS50b0xvd2VyQ2FzZSgpKSB7XHJcbiAgICAgICAgdGhpcy5kZWZhdWx0T3JnaExldmVsID0gbC52YWx1ZTtcclxuICAgICAgICBicmVhaztcclxuICAgICAgfVxyXG4gICAgfVxyXG5cclxuXHJcbiAgICBjb25zdCBhbGxvd2VkbGV2ZWxDb2RlID0gdGhpcy5kZWZhdWx0UGFyYW1zQ29uZmlndXJhdGlvbi5nZXQoJ2FsbG93ZWRsZXZlbCcpICE9PSBudWxsID9cclxuICAgICAgdGhpcy5kZWZhdWx0UGFyYW1zQ29uZmlndXJhdGlvbi5nZXQoJ2FsbG93ZWRsZXZlbCcpIDogJ0RUJztcclxuICAgIC8vIHRzbGludDpkaXNhYmxlLW5leHQtbGluZTogcHJlZmVyLWZvci1vZlxyXG4gICAgZm9yIChsZXQgaSA9IDA7IGkgPCB0aGlzLm9yZ2hMZXZlbC5sZW5ndGg7IGkrKykge1xyXG4gICAgICBjb25zdCBsID0gdGhpcy5vcmdoTGV2ZWxbaV07XHJcbiAgICAgIGlmIChhbGxvd2VkbGV2ZWxDb2RlLnRvTG93ZXJDYXNlKCkgPT09IGwuc2hvcnRDb2RlLnRvTG93ZXJDYXNlKCkpIHtcclxuICAgICAgICB0aGlzLmFsbG93ZWRsZXZlbCA9IGwudmFsdWU7XHJcbiAgICAgIH1cclxuICAgIH1cclxuICAgIHRoaXMuc3RhdGUgPSB7IGlkOiAwLCBzaG9ydENvZGU6ICcnLCBkZXNjOiAnJyB9O1xyXG4gICAgLy8gdGhpcy5lZmZkYXRlZmlsdGVyID0gZmFsc2U7XHJcbiAgICB0aGlzLnNlYXJjaFNwZWNpZmljQnJhbmNoID0gZmFsc2U7XHJcbiAgfVxyXG4gIHNlYXJjaENsaWNrRm4gPSAoZXZlbnQpID0+IHtcclxuICAgIHN3aXRjaCAoZXZlbnQpIHtcclxuICAgICAgY2FzZSBTRUFSQ0hFVkVOVC5ERUZBVUxUTEVWRWw6XHJcbiAgICAgICAgLy8gdHNsaW50OmRpc2FibGUtbmV4dC1saW5lOiBwcmVmZXItZm9yLW9mXHJcbiAgICAgICAgZm9yIChsZXQgaSA9IDA7IGkgPCB0aGlzLm9yZ2hMZXZlbC5sZW5ndGg7IGkrKykge1xyXG4gICAgICAgICAgY29uc3QgY3VycmVudExldmVsID0gdGhpcy5vcmdoTGV2ZWxbaV0udmFsdWU7XHJcbiAgICAgICAgICBpZiAoY3VycmVudExldmVsID09PSB0aGlzLmRlZmF1bHRPcmdoTGV2ZWwpIHtcclxuICAgICAgICAgICAgbGV0IGFsbG93ZWRMZXZlbFZhbHVlID0gdGhpcy50cmVlUmVxdWVzdC5wYXJhbXMuaGFzKCdhbGxvd2VkbGV2ZWwnKSA/IHRoaXMudHJlZVJlcXVlc3QucGFyYW1zLmdldCgnYWxsb3dlZGxldmVsJykgOiAnRFQnO1xyXG4gICAgICAgICAgICB0aGlzLnRyZWVSZXF1ZXN0LnBhcmFtcyA9IG5ldyBIdHRwUGFyYW1zKClcclxuICAgICAgICAgICAgICAuc2V0KCdkZWZhdWx0bGV2ZWwnLCB0aGlzLm9yZ2hMZXZlbFtpXS5zaG9ydENvZGUpXHJcbiAgICAgICAgICAgICAgLnNldCgnZm9ybWF0JywgdGhpcy5jdXJyZW50VmlldyA9PT0gVmlldy5UUkVFID8gJ3V4JyA6ICdsaXN0JylcclxuICAgICAgICAgICAgICAuc2V0KCdhbGxvd2VkbGV2ZWwnLCBhbGxvd2VkTGV2ZWxWYWx1ZSlcclxuICAgICAgICAgICAgICAuc2V0KCdpc2Zyb21sb29rdXAnLCAndHJ1ZScpXHJcbiAgICAgICAgICAgICAgLnNldCgnZWZmZGF0ZWZpbHRlcicsICdmYWxzZScpO1xyXG4gICAgICAgICAgICB0aGlzLnJlbG9hZFRyZWUgPSB0cnVlO1xyXG4gICAgICAgICAgICB0aGlzLm9yZ2hDaXR5ID0gJyc7XHJcbiAgICAgICAgICAgIHRoaXMub3JnaFppcENvZGUgPSAnJztcclxuICAgICAgICAgICAgdGhpcy50ZXh0U2VhcmNoID0gJyc7XHJcbiAgICAgICAgICAgIHRoaXMuc3RhdGUgPSB7IGlkOiAwLCBzaG9ydENvZGU6ICcnLCBkZXNjOiAnJyB9O1xyXG4gICAgICAgICAgICBzZXRUaW1lb3V0KCgpID0+IHtcclxuICAgICAgICAgICAgICB0aGlzLnJlbG9hZFRyZWUgPSBmYWxzZTtcclxuICAgICAgICAgICAgfSk7XHJcbiAgICAgICAgICAgIHRoaXMuc2lkZW5hdi5jbG9zZSgpO1xyXG4gICAgICAgICAgICBicmVhaztcclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGNhc2UgU0VBUkNIRVZFTlQuU1BFQ0lGSUNCUkFOQ0g6XHJcbiAgICAgICAgaWYgKHRoaXMuc2VhcmNoU3BlY2lmaWNCcmFuY2gpIHtcclxuICAgICAgICAgIGlmICh0aGlzLmN1cnJlbnRTZWxlY3RlZE5vZGUgIT09IHVuZGVmaW5lZCAmJiB0aGlzLmN1cnJlbnRTZWxlY3RlZE5vZGUuaWQgPiAwKSB7XHJcbiAgICAgICAgICB9IGVsc2Uge1xyXG4gICAgICAgICAgICB0aGlzLm1lc3NhZ2VTZXJ2aWNlLkVycm9yKHRoaXMucmVzb3VyY2UuYnJhbmNoc2VsZWN0aW9uLmRlc2NyaXB0aW9uKTtcclxuICAgICAgICAgICAgc2V0VGltZW91dCgoKSA9PiB7XHJcbiAgICAgICAgICAgICAgdGhpcy5zZWFyY2hTcGVjaWZpY0JyYW5jaCA9IGZhbHNlO1xyXG4gICAgICAgICAgICB9LCAwKTtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGRlZmF1bHQ6XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICB9XHJcbiAgICB0aGlzLnRyZWVyZXN1bHQgPSB1bmRlZmluZWQ7XHJcbiAgfVxyXG5cclxuICB0cmVlVmlldyA9IChpc1N3aXRjaDogYm9vbGVhbiA9IGZhbHNlKSA9PiB7XHJcbiAgICB0aGlzLmN1cnJlbnRWaWV3ID0gVmlldy5UUkVFO1xyXG4gICAgdGhpcy5kZWZhdWx0T3JnaExldmVsRGlzYWJsZWQgPSB0aGlzLmRpc2FibGVEZWZhdWx0TGV2ZWw7XHJcbiAgICB0aGlzLnNlYXJjaFNwZWNpZmljQnJhbmNoRGlzYWJsZWQgPSBmYWxzZTtcclxuICAgIGxldCBwYXJhbXMgPSBuZXcgSHR0cFBhcmFtcygpO1xyXG4gICAgcGFyYW1zID0gcGFyYW1zLmFwcGVuZCgnZm9ybWF0JywgJ3V4Jyk7XHJcblxyXG4gICAgaWYgKGlzU3dpdGNoKSB7XHJcbiAgICAgIHRoaXMuZ2V0Vmlld1N3aXRjaFNlYXJjaFBhcmFtcyhwYXJhbXMpO1xyXG4gICAgfVxyXG5cclxuICAgIC8vIHRzbGludDpkaXNhYmxlLW5leHQtbGluZTogcHJlZmVyLWZvci1vZlxyXG4gICAgZm9yIChsZXQgaSA9IDA7IGkgPCB0aGlzLm9yZ2hMZXZlbC5sZW5ndGg7IGkrKykge1xyXG4gICAgICBpZiAodGhpcy5kZWZhdWx0T3JnaExldmVsID09PSB0aGlzLm9yZ2hMZXZlbFtpXS52YWx1ZSkge1xyXG4gICAgICAgIHBhcmFtcyA9IHBhcmFtcy5zZXQoJ2RlZmF1bHRsZXZlbCcsIHRoaXMub3JnaExldmVsW2ldLnNob3J0Q29kZSk7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIH1cclxuICAgIH1cclxuXHJcbiAgICAvLyB0c2xpbnQ6ZGlzYWJsZS1uZXh0LWxpbmU6IHByZWZlci1mb3Itb2ZcclxuICAgIGZvciAobGV0IGkgPSAwOyBpIDwgdGhpcy5vcmdoTGV2ZWwubGVuZ3RoOyBpKyspIHtcclxuICAgICAgaWYgKHRoaXMuYWxsb3dlZGxldmVsID09PSB0aGlzLm9yZ2hMZXZlbFtpXS52YWx1ZSkge1xyXG4gICAgICAgIHBhcmFtcyA9IHBhcmFtcy5zZXQoJ2FsbG93ZWRsZXZlbCcsIHRoaXMub3JnaExldmVsW2ldLnNob3J0Q29kZSk7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIH1cclxuICAgIH1cclxuXHJcbiAgICBwYXJhbXMgPSBwYXJhbXMuYXBwZW5kKCdpc2Zyb21sb29rdXAnLCB0aGlzLmlzZnJvbWxvb2t1cC50b1N0cmluZygpKTtcclxuICAgIHBhcmFtcyA9IHBhcmFtcy5hcHBlbmQoJ2VmZmRhdGVmaWx0ZXInLCB0aGlzLmVmZmRhdGVmaWx0ZXIudG9TdHJpbmcoKSk7XHJcblxyXG4gICAgdGhpcy50cmVlUmVxdWVzdC5wYXJhbXMgPSBwYXJhbXM7XHJcbiAgICB0aGlzLnRyZWVyZXN1bHQgPSB1bmRlZmluZWQ7XHJcbiAgfVxyXG5cclxuICBncmlkVmlldyA9IChpc1N3aXRjaDogYm9vbGVhbiA9IGZhbHNlKSA9PiB7XHJcbiAgICB0aGlzLmN1cnJlbnRWaWV3ID0gVmlldy5HUklEO1xyXG4gICAgdGhpcy5kZWZhdWx0T3JnaExldmVsRGlzYWJsZWQgPSB0cnVlO1xyXG4gICAgdGhpcy5zZWFyY2hTcGVjaWZpY0JyYW5jaERpc2FibGVkID0gdHJ1ZTtcclxuICAgIGxldCBwYXJhbXMgPSBuZXcgSHR0cFBhcmFtcygpO1xyXG4gICAgcGFyYW1zID0gcGFyYW1zLnNldCgnZm9ybWF0JywgJ2xpc3QnKTtcclxuXHJcbiAgICBpZiAoaXNTd2l0Y2gpIHtcclxuICAgICAgdGhpcy5nZXRWaWV3U3dpdGNoU2VhcmNoUGFyYW1zKHBhcmFtcyk7XHJcbiAgICB9XHJcbiAgICBpZiAocGFyYW1zLmhhcygnZGVmYXVsdGxldmVsJykpXHJcbiAgICAgIHBhcmFtcyA9IHBhcmFtcy5kZWxldGUoJ2RlZmF1bHRsZXZlbCcpO1xyXG4gICAgcGFyYW1zID0gcGFyYW1zLmFwcGVuZCgnZGVmYXVsdGxldmVsJywgZ2V0Tm9kZUxldmVsTmFtZSh0aGlzLm9yZ2hMZXZlbCwgdGhpcy5vcmdoTGV2ZWxTZWFyY2gsICdsZXZlbCcpLnNob3J0Q29kZSk7XHJcblxyXG4gICAgLy8gdHNsaW50OmRpc2FibGUtbmV4dC1saW5lOiBwcmVmZXItZm9yLW9mXHJcbiAgICBmb3IgKGxldCBpID0gMDsgaSA8IHRoaXMub3JnaExldmVsLmxlbmd0aDsgaSsrKSB7XHJcbiAgICAgIGlmICh0aGlzLmFsbG93ZWRsZXZlbCA9PT0gdGhpcy5vcmdoTGV2ZWxbaV0udmFsdWUpIHtcclxuICAgICAgICBwYXJhbXMgPSBwYXJhbXMuc2V0KCdhbGxvd2VkbGV2ZWwnLCB0aGlzLm9yZ2hMZXZlbFtpXS5zaG9ydENvZGUpO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICB9XHJcbiAgICB9XHJcblxyXG4gICAgcGFyYW1zID0gcGFyYW1zLmFwcGVuZCgnaXNmcm9tbG9va3VwJywgdGhpcy5pc2Zyb21sb29rdXAudG9TdHJpbmcoKSk7XHJcbiAgICAvLyBwYXJhbXMgPSBwYXJhbXMuYXBwZW5kKCdlZmZkYXRlZmlsdGVyJywgdGhpcy5lZmZkYXRlZmlsdGVyLnRvU3RyaW5nKCkpO1xyXG4gICAgdGhpcy50cmVlUmVxdWVzdC5wYXJhbXMgPSBwYXJhbXM7XHJcbiAgICB0aGlzLmxpc1JlcXVlc3QucGFyYW1zID0gcGFyYW1zO1xyXG4gIH1cclxuXHJcbiAgZ3JpZEV2ZW50UmVzcG9uc2UgPSAoZXYpID0+IHtcclxuICAgIHN3aXRjaCAoZXYuZXZlbnR0eXBlKSB7XHJcbiAgICAgIGNhc2UgRXZlbnRUeXBlLkNMSUNLOlxyXG5cclxuICAgICAgICBpZiAodGhpcy5kZWZhdWx0T3JnaExldmVsID09PSB0aGlzLmFsbG93ZWRsZXZlbCAmJiAoZ2V0Tm9kZUxldmVsTmFtZSh0aGlzLm9yZ2hMZXZlbCwgdGhpcy5vcmdoTGV2ZWxTZWFyY2gsICdsZXZlbCcpLnZhbHVlID09PSB0aGlzLmFsbG93ZWRsZXZlbCAmJiB0aGlzLmN1cnJlbnRWaWV3ID09PSBWaWV3LkdSSUQpKSB7XHJcbiAgICAgICAgICBzd2l0Y2ggKHRoaXMubG9va3VwVHlwZSkge1xyXG4gICAgICAgICAgICBjYXNlIEVMb29rdXBUeXBlLlNJTkdMRTpcclxuXHQgICAgY2FzZSBFTG9va3VwVHlwZS5NVUxUSTpcclxuICAgICAgICAgICAgICBjb25zdCB0YXJnZXRWYWx1ZTogQ29kZSA9IHsgc2hvcnRDb2RlOiAnJywgZGVzYzogJycsIGlkOiAtMSwgdGFibGU6ICcnIH07XHJcbiAgICAgICAgICAgICAgaWYgKGV2LmRhdGEgIT09IHVuZGVmaW5lZCAmJiBldi5kYXRhLmVudGl0eWlkID49IDApIHtcclxuICAgICAgICAgICAgICAgIHRhcmdldFZhbHVlLmlkID0gZXYuZGF0YS5lbnRpdHlpZCBhcyBudW1iZXI7XHJcbiAgICAgICAgICAgICAgICB0YXJnZXRWYWx1ZS5kZXNjID0gZXYuZGF0YS5uYW1lO1xyXG4gICAgICAgICAgICAgICAgdGFyZ2V0VmFsdWUuc2hvcnRDb2RlID0gJyc7XHJcbiAgICAgICAgICAgICAgfVxyXG4gICAgICAgICAgICAgIHRoaXMucmVzdWx0ID0gdGFyZ2V0VmFsdWU7XHJcbiAgICAgICAgICAgICAgdGhpcy5jdXJyZW50U2VsZWN0ZWROb2RlID0gbnVsbDtcclxuICAgICAgICAgICAgICB0aGlzLnNob3dTZWxlY3RlZCh0YXJnZXRWYWx1ZSwgdHJ1ZSk7XHJcbiAgICAgICAgICAgICAgaWYgKHRoaXMucmVzdWx0ICYmIHRoaXMucmVzdWx0LmlkID4gMCkge1xyXG4gICAgICAgICAgICAgICAgdGhpcy5yZWdpc3Rlck9uQ2hhbmdlRm4odGhpcy5yZXN1bHQpO1xyXG4gICAgICAgICAgICAgIH1cclxuICAgICAgICAgICAgICBicmVhaztcclxuICAgICAgICAgICAgZGVmYXVsdDpcclxuICAgICAgICAgICAgICBicmVhaztcclxuICAgICAgICAgIH1cclxuXHJcbiAgICAgICAgICBpZiAodGhpcy5pc2Zyb21sb29rdXApIHsgdGhpcy5pc1BhbmVsT3BlbjEgPSBmYWxzZTsgfVxyXG4gICAgICAgIH0gLy8gdGhpcy5zZXRSZXN1bHQoZXYuZGF0YSk7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGRlZmF1bHQ6XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBzZXREaXNhYmxlZFN0YXRlKGJvb2xWKTogdm9pZCB7XHJcbiAgICB0aGlzLmRpc2FibGVkID0gYm9vbFY7XHJcbiAgfVxyXG5cclxuICBzaG93U2VsZWN0ZWQgPSAobm9kZSwgc2VsZWN0ZWQpID0+IHtcclxuICAgIGlmICgobm9kZS5uYW1lICE9PSAnT3JnYW5pemF0aW9uIEhpZXJhcmNoeScpIHx8IChub2RlLmxhc3RuYW1lICE9PSAnMzEwMjAxNl9QVDIxJykpIHtcclxuICAgICAgaWYgKHRoaXMuaXNmcm9tbG9va3VwKSB7XHJcbiAgICAgICAgaWYgKHRoaXMuYWxsb3dNdWx0aXBsZVNlbGVjdGlvbikge1xyXG4gICAgICAgICAgaWYgKHNlbGVjdGVkKSB7XHJcbiAgICAgICAgICAgIHRoaXMuc2VsZWN0ZWRub2RlcyA9ICh0aGlzLnNlbGVjdGVkbm9kZXMgPT09IHVuZGVmaW5lZCkgPyBbXSA6IHRoaXMuc2VsZWN0ZWRub2RlcztcclxuICAgICAgICAgICAgKHRoaXMuc2VsZWN0ZWRub2RlcyBhcyBBcnJheTxDb2RlPikucHVzaChub2RlKTtcclxuICAgICAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgICAgIGlmICh0aGlzLnNlbGVjdGVkbm9kZXMgIT09IHVuZGVmaW5lZCkge1xyXG4gICAgICAgICAgICAgIGNvbnN0IGluZGV4ID0gKHRoaXMuc2VsZWN0ZWRub2RlcyBhcyBBcnJheTxDb2RlPikuaW5kZXhPZihub2RlKTtcclxuICAgICAgICAgICAgICAodGhpcy5zZWxlY3RlZG5vZGVzIGFzIEFycmF5PENvZGU+KS5zcGxpY2UoaW5kZXgsIDEpO1xyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfSBlbHNlIHtcclxuICAgICAgICAgICh0aGlzLnNlbGVjdGVkbm9kZXMgYXMgQ29kZSkgPSBub2RlO1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG5cclxuICAgIH1cclxuICB9XHJcblxyXG4gIGdldFZpZXdTd2l0Y2hTZWFyY2hQYXJhbXMgPSAocGFyYW1zKSA9PiB7XHJcbiAgICBwYXJhbXMgPSBwYXJhbXMuYXBwZW5kKCdzZWFyY2hsZXZlbCcsIGdldE5vZGVMZXZlbE5hbWUodGhpcy5vcmdoTGV2ZWwsIHRoaXMub3JnaExldmVsU2VhcmNoLCAnbGV2ZWwnKS5zaG9ydENvZGUpO1xyXG4gICAgcGFyYW1zID0gcGFyYW1zLmFwcGVuZCgnY2l0eW5hbWUnLCB0aGlzLm9yZ2hDaXR5KTtcclxuICAgIHBhcmFtcyA9IHBhcmFtcy5hcHBlbmQoJ3ppcGNvZGUnLCB0aGlzLm9yZ2haaXBDb2RlKTtcclxuICAgIHBhcmFtcyA9IHBhcmFtcy5hcHBlbmQoJ2xvb2t1cHN0cmluZycsIHRoaXMudGV4dFNlYXJjaCk7XHJcbiAgICBwYXJhbXMgPSBwYXJhbXMuYXBwZW5kKCdzdGF0ZWlkJywgKHRoaXMuc3RhdGUgIT09IHVuZGVmaW5lZCAmJiB0aGlzLnN0YXRlLmlkID49IDApID9cclxuICAgICAgdGhpcy5zdGF0ZS5pZC50b1N0cmluZygpIDogJzAnKTtcclxuICAgIGlmICh0aGlzLmN1cnJlbnRTZWxlY3RlZE5vZGUgJiYgdGhpcy5jdXJyZW50VmlldyA9PT0gVmlldy5UUkVFKSB7XHJcbiAgICAgIHBhcmFtcyA9IHBhcmFtcy5hcHBlbmQoJ3RyZWVub2RlJywgdGhpcy5jdXJyZW50U2VsZWN0ZWROb2RlLmNvZGUpO1xyXG4gICAgICBwYXJhbXMgPSBwYXJhbXMuYXBwZW5kKCdub2RlaWQnLCB0aGlzLmN1cnJlbnRTZWxlY3RlZE5vZGUuaWQudG9TdHJpbmcoKSk7XHJcbiAgICB9XHJcbiAgfVxyXG59XHJcblxyXG5mdW5jdGlvbiBnZXROb2RlTGV2ZWxOYW1lKG9wdGlvbnMsIHZhbHVlLCBrZXkgPSAnbGV2ZWwnKSB7XHJcbiAgbGV0IGxldmVsOiBPcmdoRW50aXR5O1xyXG5cclxuICBzd2l0Y2ggKGtleSkge1xyXG4gICAgY2FzZSAnY29kZSc6XHJcbiAgICAgIC8vIHRzbGludDpkaXNhYmxlLW5leHQtbGluZTogcHJlZmVyLWZvci1vZlxyXG4gICAgICBmb3IgKGxldCBpID0gMDsgaSA8IG9wdGlvbnMubGVuZ3RoOyBpKyspIHtcclxuICAgICAgICBjb25zdCBvcHQgPSBvcHRpb25zW2ldO1xyXG4gICAgICAgIGlmIChvcHQuc2hvcnRDb2RlID09PSB2YWx1ZSkge1xyXG4gICAgICAgICAgbGV2ZWwgPSBvcHQ7XHJcbiAgICAgICAgICBicmVhaztcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgICAgYnJlYWs7XHJcbiAgICBjYXNlICdsZXZlbCc6XHJcblxyXG4gICAgICAvLyB0c2xpbnQ6ZGlzYWJsZS1uZXh0LWxpbmU6IHByZWZlci1mb3Itb2ZcclxuICAgICAgZm9yIChsZXQgaSA9IDA7IGkgPCBvcHRpb25zLmxlbmd0aDsgaSsrKSB7XHJcbiAgICAgICAgY29uc3Qgb3B0ID0gb3B0aW9uc1tpXTtcclxuICAgICAgICBpZiAob3B0LnZhbHVlID09PSB2YWx1ZSkge1xyXG4gICAgICAgICAgbGV2ZWwgPSBvcHQ7XHJcbiAgICAgICAgICBicmVhaztcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgIGRlZmF1bHQ6XHJcbiAgICAgIGJyZWFrO1xyXG4gIH1cclxuICByZXR1cm4gbGV2ZWw7XHJcbn1cclxuIl19