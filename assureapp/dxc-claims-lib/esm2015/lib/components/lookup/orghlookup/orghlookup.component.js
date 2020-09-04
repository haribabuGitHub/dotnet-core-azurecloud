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
        this.action = new EventEmitter();
        this.resultChange = new EventEmitter();
        this.treeresultChange = new EventEmitter();
        this.searchSpecificBranchDisabled = false;
        this.defaultOrghLevelDisabled = false;
        this.reloadTree = false;
        this.isPanelOpen1 = false;
        this.ViewType = View;
        this.currentView = View.TREE;
        this.selectedIndex = 0;
        this.params = new HttpParams();
        this.orghLevel = orghLevel;
        this.gridId = '';
        this.defaultOrghLevel = 8;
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
                    break;
                case EAction.PANELOPEN:
                    this.treeView();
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
        this.search = (/**
         * @return {?}
         */
        () => {
            if (this.sidenav.opened) {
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
                if (this.currentSelectedNode) {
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
            }
            else {
                this.sidenav.open();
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
                        this.result = this.selectednodes;
                        if (this.isfromlookup) {
                            this.isPanelOpen1 = false;
                        }
                        if (this.result && this.result.id > 0) {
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
            this.orghLevelSearch = 1009;
            this.defaultOrghLevel = 1009;
            this.state = { id: 0, shortCode: '', desc: '' };
            this.effdatefilter = false;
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
                            this.messageService.Error(this.resource.branchselection);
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
            this.defaultOrghLevelDisabled = false;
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
                    if (this.defaultOrghLevel === this.allowedlevel || (getNodeLevelName(this.orghLevel, this.orghLevelSearch, 'level').value === this.allowedlevel && this.currentView === View.GRID)) {
                        switch (this.lookupType) {
                            case ELookupType.SINGLE:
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
            this.treeResultValue = val;
            if (val !== undefined) {
                if (val.name !== 'Organization Hierarchy') {
                    this.currentLevel = getNodeLevelName(this.orghLevel, val.code, 'code') ? getNodeLevelName(this.orghLevel, val.code, 'code').label : '';
                }
                else {
                    this.currentLevel = this.resource.nonodeselect;
                }
            }
            switch (this.lookupType) {
                case ELookupType.SINGLE:
                    /** @type {?} */
                    let targetValue = { shortCode: '', desc: '', id: -1, table: '' };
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
                    let targetValue = { shortCode: '', desc: '', id: -1, table: '' };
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
        this.initializeParams();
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
    initializeParams() {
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
                template: "<dxc-claims-baselookup [id]=\"gridId\" [lookuptype]=\"lookupType\" (lookupEvent)=\"lookupEvent($event)\"\r\n  [customtoolbar]=\"true\" [defaulttoolbar]=\"false\" [custompanel]=\"true\" [mode]=\"mode\" [label]=\"label\" [key]=\"key\"\r\n  [required]=\"required\" [(result)]=\"result\" [gridmode]=\"gridMode\" [sourcerequest]=\"lisRequest\" [overridemodal]=\"true\"\r\n  [resourcerequest]=\"resourceRequest\" [displayfn]=\"displayFn\" [removeiconarialabel]=\"removeiconarialabel\" [resultformatfn]=\"resultFormatfn\" node=\"orgHierarchy\"\r\n  [disabled]=\"disabled\" #appFoo>\r\n</dxc-claims-baselookup>\r\n<dxc-claims-dialog #activationdialog *ngIf=\"isPanelOpen1\" isCloseVisible=\"true\"\r\n  (onCloseClick)=\"isPanelOpen1 = !isPanelOpen1\">\r\n  <div class=\"modal-content\" style=\"position: inherit;\">\r\n    <div class=\"modal-header\">\r\n      <dxc-claims-label [text]=\"label\"></dxc-claims-label>\r\n    </div>\r\n  </div>\r\n  <div class=\"modal-body\">\r\n    <div class=\"mb-2 mt-2 btnhieght\">\r\n      <dxc-claims-button iconname=\"search\" matTooltip=\"{{resource?.ttsearch}}\" (onclick)=\"search()\">\r\n      </dxc-claims-button>\r\n      <dxc-claims-button *ngIf=\"sidenav?.opened\" matTooltip=\"{{resource?.ttreset}}\" iconname=\"restore\"\r\n        (onclick)=\"resetSearch()\">\r\n      </dxc-claims-button>\r\n      <div class=\"float-md-right\">\r\n        <span class=\"mr-3 mb-2 d-inline-block float-md-left\">\r\n          <dxc-claims-button iconname=\"account_tree\" matTooltip=\"{{resource?.tttreeview}}\"\r\n            (onclick)=\"treeView(true)\">\r\n          </dxc-claims-button>\r\n          <dxc-claims-button iconname=\"view_module\" matTooltip=\"{{resource?.ttgridview}}\"\r\n            (onclick)=\"gridView(true)\">\r\n          </dxc-claims-button>\r\n        </span>\r\n      </div>\r\n    </div>\r\n    <div>\r\n      <mat-drawer-container class=\"example-container\" [hasBackdrop]=\"true\">\r\n        <mat-drawer #drawer class=\"example-sidenav sidenavwidth\" mode=\"over\" (openedChange)=\"openedChange($event)\">\r\n          <div class=\"container-fluid\">\r\n            <div class=\"row mb-4\">\r\n              <div class=\"col-12 mb-4\">\r\n                <div class=\"card\">\r\n                  <div class=\"card-body\">\r\n                    <dxc-claims-orghlookup-search [orghLevel]=\"orghLevel\"\r\n                      [(defaultOrghLevel)]=\"defaultOrghLevel\" [(searchSpecificBranch)]=\"searchSpecificBranch\"\r\n                      [(sChkFilter)]=\"effdatefilter\" [(orghLevelSearch)]=\"orghLevelSearch\" [(textSearch)]=\"textSearch\"\r\n                      [(orghCity)]=\"orghCity\" [(state)]=\"state\" [resource]=\"resource\" [(orghZipCode)]=\"orghZipCode\"\r\n                      (searchClick)=\"searchClickFn($event)\"\r\n                      [searchSpecificBranchDisabled]=\"searchSpecificBranchDisabled\"\r\n                      [defaultOrghLevelDisabled]=\"defaultOrghLevelDisabled\">\r\n                    </dxc-claims-orghlookup-search>\r\n                  </div>\r\n                </div>\r\n              </div>\r\n            </div>\r\n          </div>\r\n        </mat-drawer>\r\n        <div class=\"example-sidenav-content\">\r\n          <!-- <div class=\"togglePnlColps\">\r\n            <div class=\"toggleSliderBtn\"><span (click)=\"drawer.toggle()\" title=\"Collapse\" class=\"toggleBtnBox ng-binding\"\r\n                role=\"button\" tabindex=\"0\">&lt;</span></div>\r\n          </div> -->\r\n          <div *ngIf=\"currentView === ViewType.TREE\">\r\n            <label class=\"spanNode\">{{currentLevel}}</label>\r\n            <label class=\"spanNode\" style=\"color: red; float:right;\">{{errorText}}</label>\r\n          </div>\r\n          <dxc-claims-org-tree *ngIf=\"currentView != null && currentView === ViewType.TREE\" [treerequest]=\"treeRequest\"\r\n            [allowmultipleselection]=\"allowMultipleSelection\" (action)=\"actionChange($event)\" [topnode]=\"topNode\"\r\n            [(result)]=\"treeresult\" [reload]=\"reloadTree\" [(treeData)]=\"treeData\"></dxc-claims-org-tree>\r\n          <dxc-claims-grid *ngIf=\"currentView != null && currentView === ViewType.GRID\" [gridid]=\"id\" [paging]=\"true\"\r\n            [resource]=\"resourceRequest\" (gridEvent)=\"gridEventResponse($event)\" [allowrowselection]=\"false\"\r\n            rowselection=\"0\" node=\"orgHierarchy\" [gridrequest]=\"treeRequest\" [gridstaterequest]=\"gridStateRequest\"\r\n            serversidefilter=\"false\">\r\n          </dxc-claims-grid>\r\n        </div>\r\n      </mat-drawer-container>\r\n    </div>\r\n  </div>\r\n</dxc-claims-dialog>\r\n",
                providers: [{
                        provide: NG_VALUE_ACCESSOR,
                        useExisting: forwardRef((/**
                         * @return {?}
                         */
                        () => OrghlookupComponent)),
                        multi: true
                    }],
                styles: [".toggleSliderBtn{height:75px;width:15px;color:#000;box-shadow:0 1px 1px 1px #bebebe;margin-top:50%;background:#fff;background:-webkit-gradient(linear,left top,right top,from(white),to(#f2f2f2));background:linear-gradient(to right,#fff 0,#f2f2f2 100%);border:1px solid #bebebe;border-left:0;border-top-right-radius:30px;border-bottom-right-radius:30px}.toggleBtnBox{cursor:pointer;display:inline-block;height:100%;padding:22px 0;width:100%;text-align:center;font-weight:bolder;font-family:cursive;font-size:20px}.togglePnlColps{width:1.2%;float:left;padding-top:calc(50vh - 84px)}.sidenavwidth{width:100%!important;height:50vh}::ng-deep.dialogContainer{overflow:unset;max-width:100%;min-width:0!important;width:100%;min-height:72px;box-shadow:rgba(0,0,0,.2) 0 1px 3px;padding:0;display:-webkit-box;display:flex;max-height:calc(100% - 96px);-webkit-box-orient:vertical;-webkit-box-direction:normal;flex-direction:column;position:relative;overflow-y:auto;border-radius:4px;color:rgba(0,0,0,.87);-webkit-transition:box-shadow .3s cubic-bezier(.4,0,.2,1);transition:box-shadow .3s cubic-bezier(.4,0,.2,1);background-color:var(--white)}dxc-select ::ng-deep{width:unset!important}#org-container{font-family:Arial;height:420px;border:2px dashed #aaa;border-radius:5px;overflow:auto;text-align:center}.node1{position:relative;right:10px}.node2{position:relative;right:4px}.orgchart{box-sizing:border-box;display:inline-block;min-height:202px;min-width:202px;-webkit-touch-callout:none;-webkit-user-select:none;-moz-user-select:none;-ms-user-select:none;user-select:none;background:#fff;border:1px dashed transparent;padding:0 6%}.orgchart>table:first-child{margin:20px auto}.orgchart table{border-spacing:0;border-collapse:separate}.orgchart td{text-align:center;vertical-align:top;padding:0}.orgchart .lines .downLine{border:1px dotted #005488;margin:0 auto;height:20px;width:2px;float:none}.orgchart .lines .rightLine{border-right:1px dotted #005488;float:none;border-radius:0}.orgchart .lines:nth-child(3) td{box-sizing:border-box;height:20px}.orgchart .lines .leftLine{border-left:1px dotted #005488;float:none;border-radius:0}.orgchart .lines .topLine{border-top:2px dotted #005488}.bdrRight{border-right:1px solid #005488}.orgchart .node .edge{font-size:15px;position:absolute;color:#776d6d;cursor:default;-webkit-transition:.2s;transition:.2s}.orgchart .node .verticalEdge{width:calc(100% - 10px);width:-moz-calc(100% - 10px);left:5px}.orgchart .node .bottomEdge{bottom:-4px}.search-popup{color:#333;border-radius:0 0 .3rem .3rem;box-shadow:0 .2rem .4rem .2rem rgba(0,0,0,.19);width:100%;position:absolute;left:0;top:50px;background:#fff;z-index:999;display:none;padding-left:50px!important;padding-right:50px!important}.search-popup .search-wrapper{max-width:1100px;margin:auto;position:relative;height:90px}.search-popup .search-heading{font-family:HelveticaNeue,Helvetica Neue,Helvetica,Arial,Lucida Grande,sans-serif;font-weight:700;font-size:20px;color:#333}.search-popup .search-header{display:none;-webkit-box-pack:center;justify-content:center;position:relative}.ek-global-navigation *{margin:0;padding:0}.search-popup .search-container{width:100%;box-sizing:border-box;padding-left:120px;padding-top:15px;display:-webkit-box;display:flex;-webkit-box-orient:horizontal;-webkit-box-direction:normal;flex-direction:row;line-height:normal}.search-popup .search-box{-webkit-box-flex:8.3;flex:8.3;position:relative;margin-right:16px}.search-popup .search-box__input{background:#fff;border:1px solid #666;border-radius:3px;width:100%;box-sizing:border-box;font-size:20px;color:#333;outline:0;box-shadow:inset 4px 4px 0 0 #f2f2f2;padding:25px 30px 10px 20px}.search-popup .search-box__label{font-family:HelveticaNeue,Helvetica Neue,Helvetica,Arial,Lucida Grande,sans-serif;font-weight:200;font-size:16px;color:#333;position:absolute;top:20px;left:20px}.search-popup .search-button{-webkit-box-flex:1.5;flex:1.5}.search-popup .search-button-input{font-family:HelveticaNeue,Helvetica Neue,Helvetica,Arial,Lucida Grande,sans-serif;background:#015488;border-radius:3px;padding:22px;width:100%;box-sizing:border-box;border:0;font-weight:700;font-size:14px;color:#fff}.search-popup .search-close-btn{position:absolute;top:30px;text-align:center;box-sizing:border-box;cursor:pointer;right:10px}@media only screen and (min-width:1023px){.ek-global-navigation__secondarymenu>ul>li a.search-selector-list-item-link{padding-bottom:15px;margin:auto 3px}}.search-popup .search-close-btn a{font-size:10px;text-decoration:none;padding:10px;opacity:1;color:#000;cursor:pointer}.ek-global-navigation__secondarymenu ul li a{font-family:HelveticaNeue,Helvetica Neue,Helvetica,Arial,Lucida Grande,sans-serif;color:#fff;text-decoration:none;padding:20px 10px;font-weight:700;font-size:14px;text-transform:uppercase;text-align:center;display:-webkit-box;display:flex;line-height:normal;height:100%;box-sizing:border-box;-webkit-box-align:center;align-items:center;position:relative}.search-popup .search-close-btn a>span{font-family:HelveticaNeue-Light,Helvetica Neue Light,Helvetica Neue,Helvetica,Arial,Lucida Grande,sans-serif;font-weight:200}.ek-global-navigation .sr-only{position:absolute;width:1px;height:1px;padding:0;margin:-1px;overflow:hidden;clip:rect(0,0,0,0);border:0}.btnhieght{height:38px}"]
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
    gridStateRequest: [{ type: Input }],
    resourceRequest: [{ type: Input, args: ['resourcerequest',] }],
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoib3JnaGxvb2t1cC5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL2xvb2t1cC9vcmdobG9va3VwL29yZ2hsb29rdXAuY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7O0FBQUEsT0FBTyxFQUFFLGNBQWMsRUFBRSxNQUFNLDZDQUE2QyxDQUFDO0FBQzdFLE9BQU8sRUFBRSxpQkFBaUIsRUFBRSxNQUFNLHNCQUFzQixDQUFDO0FBQ3pELE9BQU8sRUFBRSxTQUFTLEVBQUUsTUFBTSxtQ0FBbUMsQ0FBQztBQUc5RCxPQUFPLEVBQUUsVUFBVSxFQUFFLE1BQU0sc0JBQXNCLENBQUM7QUFFbEQsT0FBTyxFQUF3QixpQkFBaUIsRUFBRSxNQUFNLGdCQUFnQixDQUFDO0FBQ3pFLE9BQU8sRUFBRSxhQUFhLEVBQUUsTUFBTSx1QkFBdUIsQ0FBQztBQUN0RCxPQUFPLEVBQVksT0FBTyxFQUF1QixNQUFNLCtDQUErQyxDQUFDO0FBRXZHLE9BQU8sRUFBRSxTQUFTLEVBQVUsS0FBSyxFQUFFLFVBQVUsRUFBRSxNQUFNLEVBQUUsWUFBWSxFQUFFLFNBQVMsRUFBNEIsTUFBTSxlQUFlLENBQUM7QUFDaEksT0FBTyxFQUFFLFdBQVcsRUFBRSxJQUFJLEVBQUUsUUFBUSxFQUE0QixNQUFNLCtCQUErQixDQUFDO0FBQ3RHLE9BQU8sRUFBRSxVQUFVLEVBQUUsTUFBTSxtQkFBbUIsQ0FBQztBQUMvQyxPQUFPLEVBQUUsV0FBVyxFQUFFLE1BQU0saURBQWlELENBQUM7O0FBRTlFLE1BQUssSUFBSTtJQUNQLElBQUksR0FBQTtJQUNKLElBQUksR0FBQTtFQUNMOzs7O01BRUssU0FBUyxHQUFzQjtJQUNuQztRQUNFLFNBQVMsRUFBRSxHQUFHO1FBQ2QsS0FBSyxFQUFFLFFBQVE7UUFDZixLQUFLLEVBQUUsSUFBSTtLQUNaO0lBQ0Q7UUFDRSxTQUFTLEVBQUUsSUFBSTtRQUNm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LEdBQUcsRUFBRTtRQUNYLEtBQUssTUFBTTtZQUNULDBDQUEwQztZQUMxQyxLQUFLLElBQUksQ0FBQyxHQUFHLENBQUMsRUFBRSxDQUFDLEdBQUcsT0FBTyxDQUFDLE1BQU0sRUFBRSxDQUFDLEVBQUUsRUFBRTs7c0JBQ2pDLEdBQUcsR0FBRyxPQUFPLENBQUMsQ0FBQyxDQUFDO2dCQUN0QixJQUFJLEdBQUcsQ0FBQyxTQUFTLEtBQUssS0FBSyxFQUFFO29CQUMzQixLQUFLLEdBQUcsR0FBRyxDQUFDO29CQUNaLE1BQU07aUJBQ1A7YUFDRjtZQUNELE1BQU07UUFDUixLQUFLLE9BQU87WUFFViwwQ0FBMEM7WUFDMUMsS0FBSyxJQUFJLENBQUMsR0FBRyxDQUFDLEVBQUUsQ0FBQyxHQUFHLE9BQU8sQ0FBQyxNQUFNLEVBQUUsQ0FBQyxFQUFFLEVBQUU7O3NCQUNqQyxHQUFHLEdBQUcsT0FBTyxDQUFDLENBQUMsQ0FBQztnQkFDdEIsSUFBSSxHQUFHLENBQUMsS0FBSyxLQUFLLEtBQUssRUFBRTtvQkFDdkIsS0FBSyxHQUFHLEdBQUcsQ0FBQztvQkFDWixNQUFNO2lCQUNQO2FBQ0Y7UUFDSDtZQUNFLE1BQU07S0FDVDtJQUNELE9BQU8sS0FBSyxDQUFDO0FBQ2YsQ0FBQyIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IE1lc3NhZ2VTZXJ2aWNlIH0gZnJvbSAnLi8uLi8uLi8uLi9zZXJ2aWNlcy90b2FzdGVyL21lc3NhZ2Uuc2VydmljZSc7XHJcbmltcG9ydCB7IE9yZ2hsb29rdXBTZXJ2aWNlIH0gZnJvbSAnLi9vcmdobG9va3VwLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBFdmVudFR5cGUgfSBmcm9tICcuLy4uLy4uLy4uL21vZGVscy9ncmlkL2dyaWQubW9kZWwnO1xyXG5pbXBvcnQgeyBDb25maWd1cmF0aW9uc2V0dXBTZXJ2aWNlIH0gZnJvbSAnLi8uLi8uLi8uLi9zZXJ2aWNlcy9zdGFydHVwL2NvbmZpZ3VyYXRpb25zZXR1cC5zZXJ2aWNlJztcclxuaW1wb3J0IHsgYmFzZUNvZGVzUGF0aCwgU2VydmljZVJlcXVlc3QgfSBmcm9tICcuLy4uLy4uLy4uL3NlcnZpY2UtcmVzb3VyY2UuY29uc3RhbnQnO1xyXG5pbXBvcnQgeyBIdHRwUGFyYW1zIH0gZnJvbSAnQGFuZ3VsYXIvY29tbW9uL2h0dHAnO1xyXG5pbXBvcnQgeyBJQ29kZXMgfSBmcm9tICcuLy4uLy4uLy4uL21vZGVscy9sb29rdXAvbG9va3VwLm1vZGVsJztcclxuaW1wb3J0IHsgQ29udHJvbFZhbHVlQWNjZXNzb3IsIE5HX1ZBTFVFX0FDQ0VTU09SIH0gZnJvbSAnQGFuZ3VsYXIvZm9ybXMnO1xyXG5pbXBvcnQgeyBCYXNlQ29tcG9uZW50IH0gZnJvbSAnLi8uLi8uLi9iYXNlY29tcG9uZW50JztcclxuaW1wb3J0IHsgSVJlcXVlc3QsIEVBY3Rpb24sIEVNZXRob2QsIE9yZ2hFbnRpdHkgfSBmcm9tICcuLy4uLy4uLy4uL21vZGVscy9zdGFydHVwL2NvbmZpZ3VyYXRpb24ubW9kZWwnO1xyXG5pbXBvcnQgeyBUcmVlTm9kZSB9IGZyb20gJy4vLi4vLi4vdHJlZS90cmVlLmludGVyZmFjZSc7XHJcbmltcG9ydCB7IENvbXBvbmVudCwgT25Jbml0LCBJbnB1dCwgZm9yd2FyZFJlZiwgT3V0cHV0LCBFdmVudEVtaXR0ZXIsIFZpZXdDaGlsZCwgT25DaGFuZ2VzLCBTaW1wbGVDaGFuZ2VzIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IEVMb29rdXBUeXBlLCBNb2RlLCBHcmlkTW9kZSwgRVVzZXJMb29rdXBPcHRpb25zLCBDb2RlIH0gZnJvbSAnLi4vLi4vLi4vbW9kZWxzL2xvb2t1cC9sb29rdXAnO1xyXG5pbXBvcnQgeyBNYXRTaWRlbmF2IH0gZnJvbSAnQGFuZ3VsYXIvbWF0ZXJpYWwnO1xyXG5pbXBvcnQgeyBTRUFSQ0hFVkVOVCB9IGZyb20gJy4vb3JnaGxvb2t1cC1zZWFyY2gvb3JnaGxvb2t1cC1zZWFyY2guY29tcG9uZW50JztcclxuXHJcbmVudW0gVmlldyB7XHJcbiAgR1JJRCxcclxuICBUUkVFXHJcbn1cclxuXHJcbmNvbnN0IG9yZ2hMZXZlbDogQXJyYXk8T3JnaEVudGl0eT4gPSBbXHJcbiAge1xyXG4gICAgc2hvcnRDb2RlOiAnQycsXHJcbiAgICBsYWJlbDogJ0NsaWVudCcsXHJcbiAgICB2YWx1ZTogMTAwNVxyXG4gIH0sXHJcbiAge1xyXG4gICAgc2hvcnRDb2RlOiAnQ08nLFxyXG4gICAgbGFiZWw6ICdDb21wYW55JyxcclxuICAgIHZhbHVlOiAxMDA2XHJcbiAgfSxcclxuICB7XHJcbiAgICBzaG9ydENvZGU6ICdPJyxcclxuICAgIGxhYmVsOiAnT3BlcmF0aW9uJyxcclxuICAgIHZhbHVlOiAxMDA3XHJcbiAgfSxcclxuICB7XHJcbiAgICBzaG9ydENvZGU6ICdSJyxcclxuICAgIGxhYmVsOiAnUmVnaW9uJyxcclxuICAgIHZhbHVlOiAxMDA4XHJcbiAgfSxcclxuICB7XHJcbiAgICBzaG9ydENvZGU6ICdEJyxcclxuICAgIGxhYmVsOiAnRGl2aXNpb24nLFxyXG4gICAgdmFsdWU6IDEwMDlcclxuICB9LFxyXG4gIHtcclxuICAgIHNob3J0Q29kZTogJ0wnLFxyXG4gICAgbGFiZWw6ICdMb2NhdGlvbicsXHJcbiAgICB2YWx1ZTogMTAxMFxyXG4gIH0sXHJcbiAge1xyXG4gICAgc2hvcnRDb2RlOiAnRicsXHJcbiAgICBsYWJlbDogJ0ZhY2lsaXR5JyxcclxuICAgIHZhbHVlOiAxMDExXHJcbiAgfSxcclxuICB7XHJcbiAgICBzaG9ydENvZGU6ICdEVCcsXHJcbiAgICBsYWJlbDogJ0RlcGFydG1lbnQnLFxyXG4gICAgdmFsdWU6IDEwMTJcclxuICB9XHJcbl07XHJcblxyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6ICdkeGMtY2xhaW1zLW9yZ2hsb29rdXAnLFxyXG4gIHRlbXBsYXRlVXJsOiAnLi9vcmdobG9va3VwLmNvbXBvbmVudC5odG1sJyxcclxuICBzdHlsZVVybHM6IFsnLi9vcmdobG9va3VwLmNvbXBvbmVudC5zY3NzJ10sXHJcbiAgcHJvdmlkZXJzOiBbe1xyXG4gICAgcHJvdmlkZTogTkdfVkFMVUVfQUNDRVNTT1IsXHJcbiAgICB1c2VFeGlzdGluZzogZm9yd2FyZFJlZigoKSA9PiBPcmdobG9va3VwQ29tcG9uZW50KSxcclxuICAgIG11bHRpOiB0cnVlXHJcbiAgfV1cclxufSlcclxuZXhwb3J0IGNsYXNzIE9yZ2hsb29rdXBDb21wb25lbnQgZXh0ZW5kcyBCYXNlQ29tcG9uZW50XHJcbiAgaW1wbGVtZW50cyBDb250cm9sVmFsdWVBY2Nlc3NvciwgT25Jbml0LCBPbkNoYW5nZXMge1xyXG5cclxuXHJcbiAgQElucHV0KCd0cmVlcmVxdWVzdCcpIHRyZWVSZXF1ZXN0OiBJUmVxdWVzdDtcclxuICBASW5wdXQoJ3RvcG5vZGUnKSB0b3BOb2RlID0gbmV3IEFycmF5PFRyZWVOb2RlPigpO1xyXG4gIEBJbnB1dCgpIGxhYmVsID0gJ09yZ2ggTG9va3VwJztcclxuICBAVmlld0NoaWxkKCdkcmF3ZXInLCB7IHN0YXRpYzogZmFsc2UgfSkgc2lkZW5hdjogTWF0U2lkZW5hdjtcclxuICBASW5wdXQoJ2lkJykgaWQ6IHN0cmluZztcclxuICBASW5wdXQoJ2xvb2t1cHR5cGUnKSBsb29rdXBUeXBlOiBFTG9va3VwVHlwZSA9IEVMb29rdXBUeXBlLlNJTkdMRTtcclxuICBASW5wdXQoJ2FsbG93bXVsdGlwbGVzZWxlY3Rpb24nKSBhbGxvd011bHRpcGxlU2VsZWN0aW9uID0gdGhpcy5sb29rdXBUeXBlID09PSBFTG9va3VwVHlwZS5TSU5HTEUgPyBmYWxzZSA6IHRydWU7XHJcbiAgQElucHV0KCdyZW1vdmVpY29uYXJpYWxhYmVsJykgcmVtb3ZlaWNvbmFyaWFsYWJlbDogc3RyaW5nO1xyXG4gIEBJbnB1dCgnbW9kZScpIG1vZGU6IE1vZGUgPSBNb2RlLkdSSUQ7XHJcbiAgQElucHV0KCdncmlkbW9kZScpIGdyaWRNb2RlOiBHcmlkTW9kZSA9IEdyaWRNb2RlLk1PREFsO1xyXG4gIEBJbnB1dCgna2V5Jykga2V5OiBzdHJpbmc7XHJcbiAgQElucHV0KCdpc3JlcXVpcmVkJykgcmVxdWlyZWQ6IGJvb2xlYW47XHJcbiAgQElucHV0KCkgZ3JpZFN0YXRlUmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgQElucHV0KCdyZXNvdXJjZXJlcXVlc3QnKSByZXNvdXJjZVJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIEBPdXRwdXQoKSBhY3Rpb24gPSBuZXcgRXZlbnRFbWl0dGVyPEVBY3Rpb24+KCk7XHJcbiAgQElucHV0KCdkaXNhYmxlZCcpIGRpc2FibGVkOiBmYWxzZTtcclxuICBAT3V0cHV0KClcclxuICByZXN1bHRDaGFuZ2U6IEV2ZW50RW1pdHRlcjxDb2RlIHwgQXJyYXk8Q29kZT4+ID0gbmV3IEV2ZW50RW1pdHRlcjxDb2RlIHwgQXJyYXk8Q29kZT4+KCk7XHJcblxyXG4gIEBPdXRwdXQoKVxyXG4gIHRyZWVyZXN1bHRDaGFuZ2U6IEV2ZW50RW1pdHRlcjxUcmVlTm9kZSB8IEFycmF5PFRyZWVOb2RlPj4gPSBuZXcgRXZlbnRFbWl0dGVyPFRyZWVOb2RlIHwgQXJyYXk8VHJlZU5vZGU+PigpO1xyXG5cclxuXHJcbiAgQElucHV0KClcclxuICBnZXQgdHJlZXJlc3VsdCgpIHtcclxuICAgIHJldHVybiB0aGlzLnRyZWVSZXN1bHRWYWx1ZTtcclxuICB9XHJcblxyXG4gIHNldCB0cmVlcmVzdWx0KHZhbDogVHJlZU5vZGUpIHtcclxuICAgIGlmICh2YWwgIT09IHVuZGVmaW5lZCkge1xyXG4gICAgICB0aGlzLnRyZWVSZXN1bHRWYWx1ZSA9IHZhbDtcclxuICAgICAgaWYgKHZhbCAhPT0gdW5kZWZpbmVkKSB7XHJcblx0XHRcdFx0XHJcblx0XHRcdGlmICh2YWwubmFtZSAhPT0gJ09yZ2FuaXphdGlvbiBIaWVyYXJjaHknKSB7XHJcblx0XHQgIFxyXG5cdFx0ICAgIHRoaXMuY3VycmVudExldmVsID0gZ2V0Tm9kZUxldmVsTmFtZSh0aGlzLm9yZ2hMZXZlbCwgdmFsLmNvZGUsICdjb2RlJykgPyBnZXROb2RlTGV2ZWxOYW1lKHRoaXMub3JnaExldmVsLCB2YWwuY29kZSwgJ2NvZGUnKS5sYWJlbCA6ICcnO1xyXG5cdFx0XHJcblx0XHRcdFx0fVxyXG4gICAgICAgICAgICBlbHNlXHJcbiAgICAgICAgICAgIHtcclxuXHRcdFx0IHRoaXMuY3VycmVudExldmVsID0gdGhpcy5yZXNvdXJjZS5ub25vZGVzZWxlY3Q7XHJcblx0XHQgICAgfVx0XHJcblx0XHQgXHJcblx0XHR9XHJcbiAgICAgIHN3aXRjaCAodGhpcy5sb29rdXBUeXBlKSB7XHJcbiAgICAgICAgY2FzZSBFTG9va3VwVHlwZS5TSU5HTEU6XHJcbiAgICAgICAgICBsZXQgdGFyZ2V0VmFsdWU6IENvZGUgPSB7IHNob3J0Q29kZTogJycsIGRlc2M6ICcnLCBpZDogLTEsIHRhYmxlOiAnJyB9O1xyXG4gICAgICAgICAgaWYgKHZhbCAhPT0gdW5kZWZpbmVkICYmIHZhbC5pZCA+PSAwKSB7XHJcbiAgICAgICAgICAgIHRhcmdldFZhbHVlLmlkID0gdmFsLmlkO1xyXG4gICAgICAgICAgICB0YXJnZXRWYWx1ZS5kZXNjID0gdmFsLmxhc3ROYW1lO1xyXG4gICAgICAgICAgICB0YXJnZXRWYWx1ZS5zaG9ydENvZGUgPSB2YWwuYWJicmV2aWF0aW9uO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgICAgdGhpcy5jdXJyZW50U2VsZWN0ZWROb2RlID0gdmFsLmlkIDw9IDAgPyB1bmRlZmluZWQgOiB2YWw7XHJcbiAgICAgICAgICB0aGlzLnNob3dTZWxlY3RlZCh0YXJnZXRWYWx1ZSwgdHJ1ZSk7XHJcbiAgICAgICAgICBicmVhaztcclxuICAgICAgICBkZWZhdWx0OlxyXG4gICAgICAgICAgYnJlYWs7XHJcbiAgICAgIH1cclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHN3aXRjaCAodGhpcy5sb29rdXBUeXBlKSB7XHJcbiAgICAgICAgY2FzZSBFTG9va3VwVHlwZS5TSU5HTEU6XHJcbiAgICAgICAgICBsZXQgdGFyZ2V0VmFsdWU6IENvZGUgPSB7IHNob3J0Q29kZTogJycsIGRlc2M6ICcnLCBpZDogLTEsIHRhYmxlOiAnJyB9O1xyXG4gICAgICAgICAgdGhpcy5jdXJyZW50TGV2ZWwgPSAnJztcclxuICAgICAgICAgIHRoaXMudHJlZVJlc3VsdFZhbHVlID0gdGFyZ2V0VmFsdWU7XHJcbiAgICAgICAgICB0aGlzLmN1cnJlbnRTZWxlY3RlZE5vZGUgPSBudWxsO1xyXG4gICAgICAgICAgdGhpcy5zZWFyY2hTcGVjaWZpY0JyYW5jaCA9IGZhbHNlO1xyXG4gICAgICAgICAgdGhpcy5zaG93U2VsZWN0ZWQodGFyZ2V0VmFsdWUsIHRydWUpO1xyXG4gICAgICAgICAgYnJlYWs7XHJcbiAgICAgIH1cclxuXHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBASW5wdXQoKVxyXG4gIGdldCByZXN1bHQoKSB7XHJcbiAgICByZXR1cm4gdGhpcy5yZXN1bHRWYWx1ZTtcclxuICB9XHJcblxyXG4gIHNldCByZXN1bHQodmFsKSB7XHJcbiAgICB0aGlzLnJlc3VsdFZhbHVlID0gdmFsO1xyXG4gICAgdGhpcy5yZXN1bHRDaGFuZ2UuZW1pdCh0aGlzLnJlc3VsdFZhbHVlKTtcclxuICAgIC8vIHRoaXMucmVnaXN0ZXJPbkNoYW5nZUZuKHRoaXMucmVzdWx0VmFsdWUpO1xyXG4gIH1cclxuXHJcbiAgc2VhcmNoU3BlY2lmaWNCcmFuY2hEaXNhYmxlZCA9IGZhbHNlO1xyXG4gIGRlZmF1bHRPcmdoTGV2ZWxEaXNhYmxlZCA9IGZhbHNlO1xyXG4gIHNlbGVjdGVkbm9kZXM6IEFycmF5PENvZGU+IHwgQ29kZTtcclxuICBjdXJyZW50U2VsZWN0ZWROb2RlOiBUcmVlTm9kZTtcclxuICBjdXJyZW50TGV2ZWw6IHN0cmluZztcclxuICByZWxvYWRUcmVlID0gZmFsc2U7XHJcbiAgaXNQYW5lbE9wZW4xID0gZmFsc2U7XHJcbiAgcmVzb3VyY2U6IHsgW2tleTogc3RyaW5nXTogc3RyaW5nIH07XHJcbiAgVmlld1R5cGUgPSBWaWV3O1xyXG4gIGN1cnJlbnRWaWV3ID0gVmlldy5UUkVFO1xyXG4gIHJlc3VsdFZhbHVlO1xyXG4gIHRyZWVSZXN1bHRWYWx1ZTtcclxuICBzZWxlY3RlZEluZGV4OiBudW1iZXIgPSAwO1xyXG4gIGxpc1JlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIHBhcmFtcyA9IG5ldyBIdHRwUGFyYW1zKCk7XHJcbiAgb3JnaExldmVsID0gb3JnaExldmVsO1xyXG4gIGdyaWRJZCA9ICcnO1xyXG4gIGRlZmF1bHRPcmdoTGV2ZWwgPSA4O1xyXG4gIGlzZnJvbWxvb2t1cCA9IHRydWU7XHJcbiAgc2VhcmNoU3BlY2lmaWNCcmFuY2ggPSBmYWxzZTtcclxuICBlZmZkYXRlZmlsdGVyID0gZmFsc2U7XHJcbiAgb3JnaExldmVsU2VhcmNoID0gMTAwNTtcclxuICB0ZXh0U2VhcmNoID0gJyc7XHJcbiAgb3JnaENpdHkgPSAnJztcclxuICBzdGF0ZTogSUNvZGVzO1xyXG4gIG9yZ2haaXBDb2RlID0gJyc7XHJcbiAgYWxsb3dlZGxldmVsID0gODtcclxuICByZWdpc3Rlck9uQ2hhbmdlRm4gPSAodmFsdWUpID0+IHsgdGhpcy5yZXN1bHQgPSB2YWx1ZTsgfTtcclxuICByZWdpc3Rlck9uVG91Y2hGbiA9ICgpID0+IHsgfTtcclxuICB0cmVlRGF0YTogYW55O1xyXG4gIGVycm9yVGV4dCA9ICcnO1xyXG5cclxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIGhlbHBlcjogT3JnaGxvb2t1cFNlcnZpY2UsIHByaXZhdGUgbWVzc2FnZVNlcnZpY2U6IE1lc3NhZ2VTZXJ2aWNlKSB7XHJcbiAgICBzdXBlcigpO1xyXG4gIH1cclxuXHJcbiAgbmdPbkluaXQoKSB7XHJcbiAgICB0aGlzLmluaXRpYWxpemVQYXJhbXMoKTtcclxuICB9XHJcblxyXG4gIG5nT25DaGFuZ2VzKGNoYW5nZXM6IFNpbXBsZUNoYW5nZXMpIHtcclxuXHJcbiAgfVxyXG5cclxuICBpbml0aWFsaXplUGFyYW1zKCkge1xyXG4gICAgY29uc3QgZGVmYXVsdGxldmVsQ29kZSA9IHRoaXMudHJlZVJlcXVlc3QucGFyYW1zLmdldCgnZGVmYXVsdGxldmVsJykgIT09IG51bGwgP1xyXG4gICAgICB0aGlzLnRyZWVSZXF1ZXN0LnBhcmFtcy5nZXQoJ2RlZmF1bHRsZXZlbCcpIDogJyc7XHJcblxyXG4gICAgLy8gdHNsaW50OmRpc2FibGUtbmV4dC1saW5lOiBwcmVmZXItZm9yLW9mXHJcbiAgICBmb3IgKGxldCBpID0gMDsgaSA8IHRoaXMub3JnaExldmVsLmxlbmd0aDsgaSsrKSB7XHJcbiAgICAgIGNvbnN0IGwgPSB0aGlzLm9yZ2hMZXZlbFtpXTtcclxuICAgICAgaWYgKGRlZmF1bHRsZXZlbENvZGUudG9Mb3dlckNhc2UoKSA9PT0gbC5zaG9ydENvZGUudG9Mb3dlckNhc2UoKSkge1xyXG4gICAgICAgIHRoaXMuZGVmYXVsdE9yZ2hMZXZlbCA9IGwudmFsdWU7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIH1cclxuICAgIH1cclxuXHJcblxyXG4gICAgY29uc3QgYWxsb3dlZGxldmVsQ29kZSA9IHRoaXMudHJlZVJlcXVlc3QucGFyYW1zLmdldCgnYWxsb3dlZGxldmVsJykgIT09IG51bGwgP1xyXG4gICAgICB0aGlzLnRyZWVSZXF1ZXN0LnBhcmFtcy5nZXQoJ2FsbG93ZWRsZXZlbCcpIDogJ0RUJztcclxuICAgIC8vIHRzbGludDpkaXNhYmxlLW5leHQtbGluZTogcHJlZmVyLWZvci1vZlxyXG4gICAgZm9yIChsZXQgaSA9IDA7IGkgPCB0aGlzLm9yZ2hMZXZlbC5sZW5ndGg7IGkrKykge1xyXG4gICAgICBjb25zdCBsID0gdGhpcy5vcmdoTGV2ZWxbaV07XHJcbiAgICAgIGlmIChhbGxvd2VkbGV2ZWxDb2RlLnRvTG93ZXJDYXNlKCkgPT09IGwuc2hvcnRDb2RlLnRvTG93ZXJDYXNlKCkpIHtcclxuICAgICAgICB0aGlzLmFsbG93ZWRsZXZlbCA9IGwudmFsdWU7XHJcbiAgICAgIH1cclxuICAgIH1cclxuXHJcbiAgICB0aGlzLmlzZnJvbWxvb2t1cCA9IHRoaXMudHJlZVJlcXVlc3QucGFyYW1zLmdldCgnaXNmcm9tbG9va3VwJykgIT09IG51bGwgP1xyXG4gICAgICB0aGlzLnRyZWVSZXF1ZXN0LnBhcmFtcy5nZXQoJ2lzZnJvbWxvb2t1cCcpIGFzIHVua25vd24gYXMgYm9vbGVhbiA6IHRydWU7XHJcblxyXG4gICAgdGhpcy5lZmZkYXRlZmlsdGVyID0gdGhpcy50cmVlUmVxdWVzdC5wYXJhbXMuZ2V0KCdlZmZkYXRlZmlsdGVyJykgIT09IG51bGwgP1xyXG4gICAgICB0aGlzLnRyZWVSZXF1ZXN0LnBhcmFtcy5nZXQoJ2VmZmRhdGVmaWx0ZXInKSBhcyB1bmtub3duIGFzIGJvb2xlYW4gOiBmYWxzZTtcclxuICAgIHRoaXMubGlzUmVxdWVzdCA9IE9iamVjdC5hc3NpZ24oe30sIHRoaXMudHJlZVJlcXVlc3QpO1xyXG4gICAgdGhpcy5saXNSZXF1ZXN0LnBhcmFtcyA9IHRoaXMubGlzUmVxdWVzdC5wYXJhbXMuc2V0KCdmb3JtYXQnLCAnbGlzdCcpO1xyXG4gIH1cclxuXHJcbiAgcmVzZXQgPSAoKSA9PiB7XHJcblxyXG4gIH1cclxuXHJcbiAgbG9va3VwRXZlbnQgPSAodmFsdWUpID0+IHtcclxuICAgIHN3aXRjaCAodmFsdWUpIHtcclxuICAgICAgY2FzZSBFQWN0aW9uLkFERDpcclxuICAgICAgICBpZiAodGhpcy5hbGxvd011bHRpcGxlU2VsZWN0aW9uKSB7XHJcbiAgICAgICAgICB0aGlzLnNlbGVjdGVkbm9kZXMgPSAodGhpcy5zZWxlY3RlZG5vZGVzID09PSB1bmRlZmluZWQpID8gW10gOiB0aGlzLnNlbGVjdGVkbm9kZXM7XHJcbiAgICAgICAgICAodGhpcy5zZWxlY3RlZG5vZGVzIGFzIEFycmF5PENvZGU+KS5wdXNoKHRoaXMucmVzdWx0KTtcclxuICAgICAgICB9IGVsc2Uge1xyXG4gICAgICAgICAgKHRoaXMuc2VsZWN0ZWRub2RlcyBhcyBDb2RlKSA9IHRoaXMucmVzdWx0O1xyXG4gICAgICAgIH1cclxuICAgICAgICB0aGlzLnJlZ2lzdGVyT25DaGFuZ2VGbih0aGlzLnJlc3VsdCk7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGNhc2UgRUFjdGlvbi5BVVRPQ09NUExFVEVJTklUOlxyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBjYXNlIEVBY3Rpb24uUEFORUxPUEVOOlxyXG4gICAgICAgIHRoaXMudHJlZVZpZXcoKTtcclxuICAgICAgICB0aGlzLnJlc2V0U2VhcmNoKCk7XHJcbiAgICAgICAgdGhpcy5oZWxwZXIubXVsdGlMaW5ndWFsUmVzb3VyY2UodGhpcy5yZXNvdXJjZVJlcXVlc3QpLnN1YnNjcmliZSgocmVzcG9uc2UpID0+IHtcclxuICAgICAgICAgIHRoaXMucmVzb3VyY2UgPSByZXNwb25zZS5fZW1iZWRkZWQucGFnZVJlc291cmNlcztcclxuICAgICAgICB9KTtcclxuICAgICAgICB0aGlzLmlzUGFuZWxPcGVuMSA9IHRydWU7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGNhc2UgRUFjdGlvbi5SRU1PVkU6XHJcbiAgICAgICAgaWYgKHRoaXMubG9va3VwVHlwZSA9PT0gRUxvb2t1cFR5cGUuU0lOR0xFKSB7XHJcbiAgICAgICAgICB0aGlzLnJlc3VsdCA9IHsgc2hvcnRDb2RlOiAnJywgaWQ6IDAsIGRlc2M6ICcnIH0gYXMgQ29kZTtcclxuICAgICAgICAgIHRoaXMucmVnaXN0ZXJPbkNoYW5nZUZuKHRoaXMucmVzdWx0KTtcclxuICAgICAgICB9XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGRlZmF1bHQ6XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBvcGVuZWRDaGFuZ2UgPSAoZXZlbnQpID0+IHtcclxuICB9XHJcblxyXG4gIHdyaXRlVmFsdWUodmFsOiBhbnkpOiB2b2lkIHtcclxuICAgIGlmICh2YWwpIHtcclxuICAgICAgdGhpcy5yZXN1bHRWYWx1ZSA9IHZhbDtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMucmVzdWx0VmFsdWUgPSB0aGlzLmxvb2t1cFR5cGUgPT09IEVMb29rdXBUeXBlLk1VTFRJID8gW10gOiB7fTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIHJlZ2lzdGVyT25DaGFuZ2UoZm46IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5yZWdpc3Rlck9uQ2hhbmdlRm4gPSBmbjtcclxuICB9XHJcblxyXG4gIHJlZ2lzdGVyT25Ub3VjaGVkKGZuOiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMucmVnaXN0ZXJPblRvdWNoRm4gPSBmbjtcclxuICB9XHJcblxyXG4gIGRpc3BsYXlGbiA9IChjb2RlOiBhbnkpID0+IHtcclxuICAgIGlmIChjb2RlICYmIChjb2RlLnNob3J0Q29kZSB8fCBjb2RlLmRlc2MpKSB7XHJcbiAgICAgIHJldHVybiBjb2RlLnNob3J0Q29kZSArICcgJyArIGNvZGUuZGVzYztcclxuICAgIH0gZWxzZSBpZiAoY29kZSAmJiBjb2RlLm5hbWUpIHtcclxuICAgICAgcmV0dXJuIGNvZGUubmFtZTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHJldHVybiAnJztcclxuICAgIH1cclxuICB9XHJcblxyXG4gIHJlc3VsdEZvcm1hdGZuID0gKGNvZGU6IGFueSkgPT4ge1xyXG4gICAgbGV0IHJlc3VsdDogSUNvZGVzID0geyBpZDogMCwgc2hvcnRDb2RlOiAnJywgZGVzYzogJycgfTtcclxuICAgIGlmIChjb2RlICYmIChjb2RlLnNob3J0Q29kZSB8fCBjb2RlLmRlc2MpKSB7XHJcbiAgICAgIHJlc3VsdC5pZCA9IGNvZGUuaWQ7XHJcbiAgICAgIHJlc3VsdC5zaG9ydENvZGUgPSBjb2RlLnNob3J0Q29kZTtcclxuICAgICAgcmVzdWx0LmRlc2MgPSBjb2RlLmRlc2M7XHJcbiAgICB9IGVsc2UgaWYgKGNvZGUgJiYgY29kZS5sYXN0TmFtZSkge1xyXG4gICAgICByZXN1bHQuaWQgPSBwYXJzZUludChjb2RlLmVudGl0eWlkKTtcclxuICAgICAgcmVzdWx0LnNob3J0Q29kZSA9IGNvZGUuYWJicmV2aWF0aW9uO1xyXG4gICAgICByZXN1bHQuZGVzYyA9IGNvZGUubGFzdE5hbWU7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICByZXN1bHQgPSBjb2RlO1xyXG4gICAgfVxyXG4gICAgcmV0dXJuIHJlc3VsdDtcclxuICB9XHJcblxyXG4gIHNlYXJjaCA9ICgpID0+IHtcclxuICAgIGlmICh0aGlzLnNpZGVuYXYub3BlbmVkKSB7XHJcbiAgICAgIGxldCBwYXJhbXMgPSBuZXcgSHR0cFBhcmFtcygpO1xyXG4gICAgICBwYXJhbXMgPSBwYXJhbXMuYXBwZW5kKCdmb3JtYXQnLCB0aGlzLmN1cnJlbnRWaWV3ID09PSBWaWV3LlRSRUUgPyAndXgnIDogJ2xpc3QnKTtcclxuICAgICAgLy9TdGFydCBOb3QgcmVxdWlyZWQgd2hpbGUgc2VhcmNoXHJcbiAgICAgIHBhcmFtcyA9IHBhcmFtcy5hcHBlbmQoJ2RlZmF1bHRsZXZlbCcsICdEVCcpO1xyXG4gICAgICAvL0VuZCBOb3QgcmVxdWlyZWQgd2hpbGUgc2VhcmNoXHJcbiAgICAgIHBhcmFtcyA9IHBhcmFtcy5hcHBlbmQoJ3NlYXJjaGxldmVsJywgZ2V0Tm9kZUxldmVsTmFtZSh0aGlzLm9yZ2hMZXZlbCwgdGhpcy5vcmdoTGV2ZWxTZWFyY2gsICdsZXZlbCcpLnNob3J0Q29kZSk7XHJcbiAgICAgIHBhcmFtcyA9IHBhcmFtcy5hcHBlbmQoJ2NpdHluYW1lJywgdGhpcy5vcmdoQ2l0eSk7XHJcbiAgICAgIHBhcmFtcyA9IHBhcmFtcy5hcHBlbmQoJ3ppcGNvZGUnLCB0aGlzLm9yZ2haaXBDb2RlKTtcclxuICAgICAgcGFyYW1zID0gcGFyYW1zLmFwcGVuZCgnbG9va3Vwc3RyaW5nJywgdGhpcy50ZXh0U2VhcmNoKTtcclxuICAgICAgcGFyYW1zID0gcGFyYW1zLmFwcGVuZCgnc3RhdGVpZCcsICh0aGlzLnN0YXRlICE9PSB1bmRlZmluZWQgJiYgdGhpcy5zdGF0ZS5pZCA+PSAwKSA/XHJcbiAgICAgICAgdGhpcy5zdGF0ZS5pZC50b1N0cmluZygpIDogJzAnKTtcclxuICAgICAgLy9TdGFydCBOb3QgcmVxdWlyZWQgd2hpbGUgc2VhcmNoXHJcbiAgICAgIGlmICh0aGlzLmN1cnJlbnRWaWV3ID09PSBWaWV3LlRSRUUpIHtcclxuICAgICAgICBmb3IgKGxldCBpID0gMDsgaSA8IHRoaXMub3JnaExldmVsLmxlbmd0aDsgaSsrKSB7XHJcbiAgICAgICAgICBpZiAodGhpcy5kZWZhdWx0T3JnaExldmVsID09PSB0aGlzLm9yZ2hMZXZlbFtpXS52YWx1ZSkge1xyXG4gICAgICAgICAgICBwYXJhbXMgPSBwYXJhbXMuc2V0KCdkZWZhdWx0bGV2ZWwnLCB0aGlzLm9yZ2hMZXZlbFtpXS5zaG9ydENvZGUpO1xyXG4gICAgICAgICAgICBicmVhaztcclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcbiAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgaWYgKHBhcmFtcy5oYXMoJ2RlZmF1bHRsZXZlbCcpKVxyXG4gICAgICAgICAgcGFyYW1zID0gcGFyYW1zLmRlbGV0ZSgnZGVmYXVsdGxldmVsJyk7XHJcbiAgICAgICAgcGFyYW1zID0gcGFyYW1zLmFwcGVuZCgnZGVmYXVsdGxldmVsJywgZ2V0Tm9kZUxldmVsTmFtZSh0aGlzLm9yZ2hMZXZlbCwgdGhpcy5vcmdoTGV2ZWxTZWFyY2gsICdsZXZlbCcpLnNob3J0Q29kZSk7XHJcbiAgICAgIH1cclxuICAgICAgcGFyYW1zID0gcGFyYW1zLmFwcGVuZCgnYWxsb3dlZGxldmVsJywgJ0RUJyk7XHJcbiAgICAgIGZvciAobGV0IGkgPSAwOyBpIDwgdGhpcy5vcmdoTGV2ZWwubGVuZ3RoOyBpKyspIHtcclxuICAgICAgICBpZiAodGhpcy5hbGxvd2VkbGV2ZWwgPT09IHRoaXMub3JnaExldmVsW2ldLnZhbHVlKSB7XHJcbiAgICAgICAgICBwYXJhbXMgPSBwYXJhbXMuc2V0KCdhbGxvd2VkbGV2ZWwnLCB0aGlzLm9yZ2hMZXZlbFtpXS5zaG9ydENvZGUpO1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgICAvL0VuZCBOb3QgcmVxdWlyZWQgd2hpbGUgc2VhcmNoXHJcbiAgICAgIHBhcmFtcyA9IHBhcmFtcy5hcHBlbmQoJ2lzZnJvbWxvb2t1cCcsIHRoaXMuaXNmcm9tbG9va3VwLnRvU3RyaW5nKCkpO1xyXG4gICAgICBwYXJhbXMgPSBwYXJhbXMuYXBwZW5kKCdlZmZkYXRlZmlsdGVyJywgdGhpcy5lZmZkYXRlZmlsdGVyLnRvU3RyaW5nKCkpO1xyXG4gICAgICBpZiAodGhpcy5jdXJyZW50U2VsZWN0ZWROb2RlKSB7XHJcbiAgICAgICAgcGFyYW1zID0gcGFyYW1zLmFwcGVuZCgndHJlZW5vZGUnLCB0aGlzLmN1cnJlbnRTZWxlY3RlZE5vZGUuY29kZSk7XHJcbiAgICAgICAgcGFyYW1zID0gcGFyYW1zLmFwcGVuZCgnbm9kZWlkJywgdGhpcy5jdXJyZW50U2VsZWN0ZWROb2RlLmlkLnRvU3RyaW5nKCkpO1xyXG4gICAgICB9XHJcbiAgICAgIHRoaXMudHJlZVJlcXVlc3QucGFyYW1zID0gcGFyYW1zO1xyXG4gICAgICBpZiAodGhpcy5jdXJyZW50VmlldyA9PT0gVmlldy5UUkVFKSB7XHJcbiAgICAgICAgdGhpcy5yZWxvYWRUcmVlID0gdHJ1ZTtcclxuICAgICAgICBzZXRUaW1lb3V0KCgpID0+IHtcclxuICAgICAgICAgIHRoaXMucmVsb2FkVHJlZSA9IGZhbHNlO1xyXG4gICAgICAgIH0pO1xyXG4gICAgICAgIHRoaXMudHJlZXJlc3VsdCA9IHVuZGVmaW5lZDtcclxuICAgICAgfVxyXG4gICAgICBlbHNlIHtcclxuICAgICAgICB0aGlzLmN1cnJlbnRWaWV3ID0gdW5kZWZpbmVkO1xyXG4gICAgICAgIHNldFRpbWVvdXQoKCkgPT4ge1xyXG4gICAgICAgICAgdGhpcy5jdXJyZW50VmlldyA9IFZpZXcuR1JJRFxyXG4gICAgICAgIH0pO1xyXG4gICAgICB9XHJcbiAgICAgIHRoaXMuc2lkZW5hdi5jbG9zZSgpO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy5zaWRlbmF2Lm9wZW4oKTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIGFjdGlvbkNoYW5nZSA9IChldmVudDogRUFjdGlvbikgPT4ge1xyXG4gICAgc3dpdGNoIChldmVudCkge1xyXG4gICAgICBjYXNlIEVBY3Rpb24uU0VMRUNUOlxyXG5cclxuICAgICAgICBpZiAoZ2V0Tm9kZUxldmVsTmFtZSh0aGlzLm9yZ2hMZXZlbCwgdGhpcy5jdXJyZW50U2VsZWN0ZWROb2RlLmNvZGUsICdjb2RlJykudmFsdWUgPT09IHRoaXMuYWxsb3dlZGxldmVsKSB7XHJcbiAgICAgICAgICB0aGlzLnJlc3VsdCA9IHRoaXMuc2VsZWN0ZWRub2RlcztcclxuICAgICAgICAgIGlmICh0aGlzLmlzZnJvbWxvb2t1cCkgeyB0aGlzLmlzUGFuZWxPcGVuMSA9IGZhbHNlOyB9XHJcblxyXG4gICAgICAgICAgaWYgKHRoaXMucmVzdWx0ICYmIHRoaXMucmVzdWx0LmlkID4gMCkge1xyXG4gICAgICAgICAgICB0aGlzLnJlZ2lzdGVyT25DaGFuZ2VGbih0aGlzLnJlc3VsdCk7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBjYXNlIEVBY3Rpb24uUkVNT1ZFOlxyXG4gICAgICAgIHRoaXMucmVnaXN0ZXJPbkNoYW5nZUZuKHRoaXMucmVzdWx0KTtcclxuICAgICAgICBicmVhaztcclxuICAgICAgY2FzZSBFQWN0aW9uLk9OUkVBRFk6XHJcbiAgICAgICAgY29uc3QgdHJlZVJlc3BvbnNlID0gdGhpcy50cmVlRGF0YTtcclxuICAgICAgICBjb25zdCBkZWZhdWx0bGV2ZWxDb2RlID0gdHJlZVJlc3BvbnNlWydzZWxlY3RlZGxldmVsJ107XHJcbiAgICAgICAgdGhpcy5lcnJvclRleHQgPSB0cmVlUmVzcG9uc2VbJ2Vycm9yVGV4dCddO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBkZWZhdWx0OlxyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgfVxyXG4gICAgdGhpcy5hY3Rpb24uZW1pdChldmVudCk7XHJcbiAgfVxyXG5cclxuICByZXNldFNlYXJjaCA9ICgpID0+IHtcclxuICAgIHRoaXMub3JnaENpdHkgPSAnJztcclxuICAgIHRoaXMub3JnaFppcENvZGUgPSAnJztcclxuICAgIHRoaXMudGV4dFNlYXJjaCA9ICcnO1xyXG4gICAgdGhpcy5vcmdoTGV2ZWxTZWFyY2ggPSAxMDA5O1xyXG4gICAgdGhpcy5kZWZhdWx0T3JnaExldmVsID0gMTAwOTtcclxuICAgIHRoaXMuc3RhdGUgPSB7IGlkOiAwLCBzaG9ydENvZGU6ICcnLCBkZXNjOiAnJyB9O1xyXG4gICAgdGhpcy5lZmZkYXRlZmlsdGVyID0gZmFsc2U7XHJcbiAgICB0aGlzLnNlYXJjaFNwZWNpZmljQnJhbmNoID0gZmFsc2U7XHJcbiAgfVxyXG4gIHNlYXJjaENsaWNrRm4gPSAoZXZlbnQpID0+IHtcclxuICAgIHN3aXRjaCAoZXZlbnQpIHtcclxuICAgICAgY2FzZSBTRUFSQ0hFVkVOVC5ERUZBVUxUTEVWRWw6XHJcbiAgICAgICAgLy8gdHNsaW50OmRpc2FibGUtbmV4dC1saW5lOiBwcmVmZXItZm9yLW9mXHJcbiAgICAgICAgZm9yIChsZXQgaSA9IDA7IGkgPCB0aGlzLm9yZ2hMZXZlbC5sZW5ndGg7IGkrKykge1xyXG4gICAgICAgICAgY29uc3QgY3VycmVudExldmVsID0gdGhpcy5vcmdoTGV2ZWxbaV0udmFsdWU7XHJcbiAgICAgICAgICBpZiAoY3VycmVudExldmVsID09PSB0aGlzLmRlZmF1bHRPcmdoTGV2ZWwpIHtcclxuICAgICAgICAgICAgbGV0IGFsbG93ZWRMZXZlbFZhbHVlID0gdGhpcy50cmVlUmVxdWVzdC5wYXJhbXMuaGFzKCdhbGxvd2VkbGV2ZWwnKSA/IHRoaXMudHJlZVJlcXVlc3QucGFyYW1zLmdldCgnYWxsb3dlZGxldmVsJykgOiAnRFQnO1xyXG4gICAgICAgICAgICB0aGlzLnRyZWVSZXF1ZXN0LnBhcmFtcyA9IG5ldyBIdHRwUGFyYW1zKClcclxuICAgICAgICAgICAgICAuc2V0KCdkZWZhdWx0bGV2ZWwnLCB0aGlzLm9yZ2hMZXZlbFtpXS5zaG9ydENvZGUpXHJcbiAgICAgICAgICAgICAgLnNldCgnZm9ybWF0JywgdGhpcy5jdXJyZW50VmlldyA9PT0gVmlldy5UUkVFID8gJ3V4JyA6ICdsaXN0JylcclxuICAgICAgICAgICAgICAuc2V0KCdhbGxvd2VkbGV2ZWwnLCBhbGxvd2VkTGV2ZWxWYWx1ZSlcclxuICAgICAgICAgICAgICAuc2V0KCdpc2Zyb21sb29rdXAnLCAndHJ1ZScpXHJcbiAgICAgICAgICAgICAgLnNldCgnZWZmZGF0ZWZpbHRlcicsICdmYWxzZScpO1xyXG4gICAgICAgICAgICB0aGlzLnJlbG9hZFRyZWUgPSB0cnVlO1xyXG4gICAgICAgICAgICB0aGlzLm9yZ2hDaXR5ID0gJyc7XHJcbiAgICAgICAgICAgIHRoaXMub3JnaFppcENvZGUgPSAnJztcclxuICAgICAgICAgICAgdGhpcy50ZXh0U2VhcmNoID0gJyc7XHJcbiAgICAgICAgICAgIHRoaXMuc3RhdGUgPSB7IGlkOiAwLCBzaG9ydENvZGU6ICcnLCBkZXNjOiAnJyB9O1xyXG4gICAgICAgICAgICBzZXRUaW1lb3V0KCgpID0+IHtcclxuICAgICAgICAgICAgICB0aGlzLnJlbG9hZFRyZWUgPSBmYWxzZTtcclxuICAgICAgICAgICAgfSk7XHJcbiAgICAgICAgICAgIHRoaXMuc2lkZW5hdi5jbG9zZSgpO1xyXG4gICAgICAgICAgICBicmVhaztcclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGNhc2UgU0VBUkNIRVZFTlQuU1BFQ0lGSUNCUkFOQ0g6XHJcbiAgICAgICAgaWYgKHRoaXMuc2VhcmNoU3BlY2lmaWNCcmFuY2gpIHtcclxuICAgICAgICAgIGlmICh0aGlzLmN1cnJlbnRTZWxlY3RlZE5vZGUgIT09IHVuZGVmaW5lZCAmJiB0aGlzLmN1cnJlbnRTZWxlY3RlZE5vZGUuaWQgPiAwKSB7XHJcbiAgICAgICAgICB9IGVsc2Uge1xyXG4gICAgICAgICAgICB0aGlzLm1lc3NhZ2VTZXJ2aWNlLkVycm9yKHRoaXMucmVzb3VyY2UuYnJhbmNoc2VsZWN0aW9uKTtcclxuICAgICAgICAgICAgc2V0VGltZW91dCgoKSA9PiB7XHJcbiAgICAgICAgICAgICAgdGhpcy5zZWFyY2hTcGVjaWZpY0JyYW5jaCA9IGZhbHNlO1xyXG4gICAgICAgICAgICB9LCAwKTtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGRlZmF1bHQ6XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICB9XHJcbiAgICB0aGlzLnRyZWVyZXN1bHQgPSB1bmRlZmluZWQ7XHJcbiAgfVxyXG5cclxuICB0cmVlVmlldyA9IChpc1N3aXRjaDogYm9vbGVhbiA9IGZhbHNlKSA9PiB7XHJcbiAgICB0aGlzLmN1cnJlbnRWaWV3ID0gVmlldy5UUkVFO1xyXG4gICAgdGhpcy5kZWZhdWx0T3JnaExldmVsRGlzYWJsZWQgPSBmYWxzZTtcclxuICAgIHRoaXMuc2VhcmNoU3BlY2lmaWNCcmFuY2hEaXNhYmxlZCA9IGZhbHNlO1xyXG4gICAgbGV0IHBhcmFtcyA9IG5ldyBIdHRwUGFyYW1zKCk7XHJcbiAgICBwYXJhbXMgPSBwYXJhbXMuYXBwZW5kKCdmb3JtYXQnLCAndXgnKTtcclxuXHJcbiAgICBpZiAoaXNTd2l0Y2gpIHtcclxuICAgICAgdGhpcy5nZXRWaWV3U3dpdGNoU2VhcmNoUGFyYW1zKHBhcmFtcyk7XHJcbiAgICB9XHJcblxyXG4gICAgLy8gdHNsaW50OmRpc2FibGUtbmV4dC1saW5lOiBwcmVmZXItZm9yLW9mXHJcbiAgICBmb3IgKGxldCBpID0gMDsgaSA8IHRoaXMub3JnaExldmVsLmxlbmd0aDsgaSsrKSB7XHJcbiAgICAgIGlmICh0aGlzLmRlZmF1bHRPcmdoTGV2ZWwgPT09IHRoaXMub3JnaExldmVsW2ldLnZhbHVlKSB7XHJcbiAgICAgICAgcGFyYW1zID0gcGFyYW1zLnNldCgnZGVmYXVsdGxldmVsJywgdGhpcy5vcmdoTGV2ZWxbaV0uc2hvcnRDb2RlKTtcclxuICAgICAgICBicmVhaztcclxuICAgICAgfVxyXG4gICAgfVxyXG5cclxuICAgIC8vIHRzbGludDpkaXNhYmxlLW5leHQtbGluZTogcHJlZmVyLWZvci1vZlxyXG4gICAgZm9yIChsZXQgaSA9IDA7IGkgPCB0aGlzLm9yZ2hMZXZlbC5sZW5ndGg7IGkrKykge1xyXG4gICAgICBpZiAodGhpcy5hbGxvd2VkbGV2ZWwgPT09IHRoaXMub3JnaExldmVsW2ldLnZhbHVlKSB7XHJcbiAgICAgICAgcGFyYW1zID0gcGFyYW1zLnNldCgnYWxsb3dlZGxldmVsJywgdGhpcy5vcmdoTGV2ZWxbaV0uc2hvcnRDb2RlKTtcclxuICAgICAgICBicmVhaztcclxuICAgICAgfVxyXG4gICAgfVxyXG5cclxuICAgIHBhcmFtcyA9IHBhcmFtcy5hcHBlbmQoJ2lzZnJvbWxvb2t1cCcsIHRoaXMuaXNmcm9tbG9va3VwLnRvU3RyaW5nKCkpO1xyXG4gICAgcGFyYW1zID0gcGFyYW1zLmFwcGVuZCgnZWZmZGF0ZWZpbHRlcicsIHRoaXMuZWZmZGF0ZWZpbHRlci50b1N0cmluZygpKTtcclxuXHJcbiAgICB0aGlzLnRyZWVSZXF1ZXN0LnBhcmFtcyA9IHBhcmFtcztcclxuICAgIHRoaXMudHJlZXJlc3VsdCA9IHVuZGVmaW5lZDtcclxuICB9XHJcblxyXG4gIGdyaWRWaWV3ID0gKGlzU3dpdGNoOiBib29sZWFuID0gZmFsc2UpID0+IHtcclxuICAgIHRoaXMuY3VycmVudFZpZXcgPSBWaWV3LkdSSUQ7XHJcbiAgICB0aGlzLmRlZmF1bHRPcmdoTGV2ZWxEaXNhYmxlZCA9IHRydWU7XHJcbiAgICB0aGlzLnNlYXJjaFNwZWNpZmljQnJhbmNoRGlzYWJsZWQgPSB0cnVlO1xyXG4gICAgbGV0IHBhcmFtcyA9IG5ldyBIdHRwUGFyYW1zKCk7XHJcbiAgICBwYXJhbXMgPSBwYXJhbXMuc2V0KCdmb3JtYXQnLCAnbGlzdCcpO1xyXG5cclxuICAgIGlmIChpc1N3aXRjaCkge1xyXG4gICAgICB0aGlzLmdldFZpZXdTd2l0Y2hTZWFyY2hQYXJhbXMocGFyYW1zKTtcclxuICAgIH1cclxuICAgIGlmIChwYXJhbXMuaGFzKCdkZWZhdWx0bGV2ZWwnKSlcclxuICAgICAgcGFyYW1zID0gcGFyYW1zLmRlbGV0ZSgnZGVmYXVsdGxldmVsJyk7XHJcbiAgICBwYXJhbXMgPSBwYXJhbXMuYXBwZW5kKCdkZWZhdWx0bGV2ZWwnLCBnZXROb2RlTGV2ZWxOYW1lKHRoaXMub3JnaExldmVsLCB0aGlzLm9yZ2hMZXZlbFNlYXJjaCwgJ2xldmVsJykuc2hvcnRDb2RlKTtcclxuXHJcbiAgICAvLyB0c2xpbnQ6ZGlzYWJsZS1uZXh0LWxpbmU6IHByZWZlci1mb3Itb2ZcclxuICAgIGZvciAobGV0IGkgPSAwOyBpIDwgdGhpcy5vcmdoTGV2ZWwubGVuZ3RoOyBpKyspIHtcclxuICAgICAgaWYgKHRoaXMuYWxsb3dlZGxldmVsID09PSB0aGlzLm9yZ2hMZXZlbFtpXS52YWx1ZSkge1xyXG4gICAgICAgIHBhcmFtcyA9IHBhcmFtcy5zZXQoJ2FsbG93ZWRsZXZlbCcsIHRoaXMub3JnaExldmVsW2ldLnNob3J0Q29kZSk7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIH1cclxuICAgIH1cclxuXHJcbiAgICBwYXJhbXMgPSBwYXJhbXMuYXBwZW5kKCdpc2Zyb21sb29rdXAnLCB0aGlzLmlzZnJvbWxvb2t1cC50b1N0cmluZygpKTtcclxuICAgIC8vIHBhcmFtcyA9IHBhcmFtcy5hcHBlbmQoJ2VmZmRhdGVmaWx0ZXInLCB0aGlzLmVmZmRhdGVmaWx0ZXIudG9TdHJpbmcoKSk7XHJcbiAgICB0aGlzLnRyZWVSZXF1ZXN0LnBhcmFtcyA9IHBhcmFtcztcclxuICAgIHRoaXMubGlzUmVxdWVzdC5wYXJhbXMgPSBwYXJhbXM7XHJcbiAgfVxyXG5cclxuICBncmlkRXZlbnRSZXNwb25zZSA9IChldikgPT4ge1xyXG4gICAgc3dpdGNoIChldi5ldmVudHR5cGUpIHtcclxuICAgICAgY2FzZSBFdmVudFR5cGUuQ0xJQ0s6XHJcblxyXG4gICAgICAgIGlmICh0aGlzLmRlZmF1bHRPcmdoTGV2ZWwgPT09IHRoaXMuYWxsb3dlZGxldmVsIHx8IChnZXROb2RlTGV2ZWxOYW1lKHRoaXMub3JnaExldmVsLCB0aGlzLm9yZ2hMZXZlbFNlYXJjaCwgJ2xldmVsJykudmFsdWUgPT09IHRoaXMuYWxsb3dlZGxldmVsICYmIHRoaXMuY3VycmVudFZpZXcgPT09IFZpZXcuR1JJRCkgKSB7XHJcbiAgICAgICAgICBzd2l0Y2ggKHRoaXMubG9va3VwVHlwZSkge1xyXG4gICAgICAgICAgICBjYXNlIEVMb29rdXBUeXBlLlNJTkdMRTpcclxuICAgICAgICAgICAgICBjb25zdCB0YXJnZXRWYWx1ZTogQ29kZSA9IHsgc2hvcnRDb2RlOiAnJywgZGVzYzogJycsIGlkOiAtMSwgdGFibGU6ICcnIH07XHJcbiAgICAgICAgICAgICAgaWYgKGV2LmRhdGEgIT09IHVuZGVmaW5lZCAmJiBldi5kYXRhLmVudGl0eWlkID49IDApIHtcclxuICAgICAgICAgICAgICAgIHRhcmdldFZhbHVlLmlkID0gZXYuZGF0YS5lbnRpdHlpZCBhcyBudW1iZXI7XHJcbiAgICAgICAgICAgICAgICB0YXJnZXRWYWx1ZS5kZXNjID0gZXYuZGF0YS5uYW1lO1xyXG4gICAgICAgICAgICAgICAgdGFyZ2V0VmFsdWUuc2hvcnRDb2RlID0gJyc7XHJcbiAgICAgICAgICAgICAgfVxyXG4gICAgICAgICAgICAgIHRoaXMucmVzdWx0ID0gdGFyZ2V0VmFsdWU7XHJcbiAgICAgICAgICAgICAgdGhpcy5jdXJyZW50U2VsZWN0ZWROb2RlID0gbnVsbDtcclxuICAgICAgICAgICAgICB0aGlzLnNob3dTZWxlY3RlZCh0YXJnZXRWYWx1ZSwgdHJ1ZSk7XHJcbiAgICAgICAgICAgICAgaWYgKHRoaXMucmVzdWx0ICYmIHRoaXMucmVzdWx0LmlkID4gMCkge1xyXG4gICAgICAgICAgICAgICAgdGhpcy5yZWdpc3Rlck9uQ2hhbmdlRm4odGhpcy5yZXN1bHQpO1xyXG4gICAgICAgICAgICAgIH1cclxuICAgICAgICAgICAgICBicmVhaztcclxuICAgICAgICAgICAgZGVmYXVsdDpcclxuICAgICAgICAgICAgICBicmVhaztcclxuICAgICAgICAgIH1cclxuXHJcbiAgICAgICAgICBpZiAodGhpcy5pc2Zyb21sb29rdXApIHsgdGhpcy5pc1BhbmVsT3BlbjEgPSBmYWxzZTsgfVxyXG4gICAgICAgIH0gLy8gdGhpcy5zZXRSZXN1bHQoZXYuZGF0YSk7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGRlZmF1bHQ6XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBzZXREaXNhYmxlZFN0YXRlKGJvb2xWKTogdm9pZCB7XHJcbiAgICB0aGlzLmRpc2FibGVkID0gYm9vbFY7XHJcbiAgfVxyXG5cclxuICBzaG93U2VsZWN0ZWQgPSAobm9kZSwgc2VsZWN0ZWQpID0+IHtcclxuICAgIGlmICgobm9kZS5uYW1lICE9PSAnT3JnYW5pemF0aW9uIEhpZXJhcmNoeScpIHx8IChub2RlLmxhc3RuYW1lICE9PSAnMzEwMjAxNl9QVDIxJykpIHtcclxuICAgICAgaWYgKHRoaXMuaXNmcm9tbG9va3VwKSB7XHJcbiAgICAgICAgaWYgKHRoaXMuYWxsb3dNdWx0aXBsZVNlbGVjdGlvbikge1xyXG4gICAgICAgICAgaWYgKHNlbGVjdGVkKSB7XHJcbiAgICAgICAgICAgIHRoaXMuc2VsZWN0ZWRub2RlcyA9ICh0aGlzLnNlbGVjdGVkbm9kZXMgPT09IHVuZGVmaW5lZCkgPyBbXSA6IHRoaXMuc2VsZWN0ZWRub2RlcztcclxuICAgICAgICAgICAgKHRoaXMuc2VsZWN0ZWRub2RlcyBhcyBBcnJheTxDb2RlPikucHVzaChub2RlKTtcclxuICAgICAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgICAgIGlmICh0aGlzLnNlbGVjdGVkbm9kZXMgIT09IHVuZGVmaW5lZCkge1xyXG4gICAgICAgICAgICAgIGNvbnN0IGluZGV4ID0gKHRoaXMuc2VsZWN0ZWRub2RlcyBhcyBBcnJheTxDb2RlPikuaW5kZXhPZihub2RlKTtcclxuICAgICAgICAgICAgICAodGhpcy5zZWxlY3RlZG5vZGVzIGFzIEFycmF5PENvZGU+KS5zcGxpY2UoaW5kZXgsIDEpO1xyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfSBlbHNlIHtcclxuICAgICAgICAgICh0aGlzLnNlbGVjdGVkbm9kZXMgYXMgQ29kZSkgPSBub2RlO1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG5cclxuICAgIH1cclxuICB9XHJcblxyXG4gIGdldFZpZXdTd2l0Y2hTZWFyY2hQYXJhbXMgPSAocGFyYW1zKSA9PiB7XHJcbiAgICBwYXJhbXMgPSBwYXJhbXMuYXBwZW5kKCdzZWFyY2hsZXZlbCcsIGdldE5vZGVMZXZlbE5hbWUodGhpcy5vcmdoTGV2ZWwsIHRoaXMub3JnaExldmVsU2VhcmNoLCAnbGV2ZWwnKS5zaG9ydENvZGUpO1xyXG4gICAgcGFyYW1zID0gcGFyYW1zLmFwcGVuZCgnY2l0eW5hbWUnLCB0aGlzLm9yZ2hDaXR5KTtcclxuICAgIHBhcmFtcyA9IHBhcmFtcy5hcHBlbmQoJ3ppcGNvZGUnLCB0aGlzLm9yZ2haaXBDb2RlKTtcclxuICAgIHBhcmFtcyA9IHBhcmFtcy5hcHBlbmQoJ2xvb2t1cHN0cmluZycsIHRoaXMudGV4dFNlYXJjaCk7XHJcbiAgICBwYXJhbXMgPSBwYXJhbXMuYXBwZW5kKCdzdGF0ZWlkJywgKHRoaXMuc3RhdGUgIT09IHVuZGVmaW5lZCAmJiB0aGlzLnN0YXRlLmlkID49IDApID9cclxuICAgICAgdGhpcy5zdGF0ZS5pZC50b1N0cmluZygpIDogJzAnKTtcclxuICAgIGlmICh0aGlzLmN1cnJlbnRTZWxlY3RlZE5vZGUgJiYgdGhpcy5jdXJyZW50VmlldyA9PT0gVmlldy5UUkVFKSB7XHJcbiAgICAgIHBhcmFtcyA9IHBhcmFtcy5hcHBlbmQoJ3RyZWVub2RlJywgdGhpcy5jdXJyZW50U2VsZWN0ZWROb2RlLmNvZGUpO1xyXG4gICAgICBwYXJhbXMgPSBwYXJhbXMuYXBwZW5kKCdub2RlaWQnLCB0aGlzLmN1cnJlbnRTZWxlY3RlZE5vZGUuaWQudG9TdHJpbmcoKSk7XHJcbiAgICB9XHJcbiAgfVxyXG59XHJcblxyXG5mdW5jdGlvbiBnZXROb2RlTGV2ZWxOYW1lKG9wdGlvbnMsIHZhbHVlLCBrZXkgPSAnbGV2ZWwnKSB7XHJcbiAgbGV0IGxldmVsOiBPcmdoRW50aXR5O1xyXG5cclxuICBzd2l0Y2ggKGtleSkge1xyXG4gICAgY2FzZSAnY29kZSc6XHJcbiAgICAgIC8vIHRzbGludDpkaXNhYmxlLW5leHQtbGluZTogcHJlZmVyLWZvci1vZlxyXG4gICAgICBmb3IgKGxldCBpID0gMDsgaSA8IG9wdGlvbnMubGVuZ3RoOyBpKyspIHtcclxuICAgICAgICBjb25zdCBvcHQgPSBvcHRpb25zW2ldO1xyXG4gICAgICAgIGlmIChvcHQuc2hvcnRDb2RlID09PSB2YWx1ZSkge1xyXG4gICAgICAgICAgbGV2ZWwgPSBvcHQ7XHJcbiAgICAgICAgICBicmVhaztcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgICAgYnJlYWs7XHJcbiAgICBjYXNlICdsZXZlbCc6XHJcblxyXG4gICAgICAvLyB0c2xpbnQ6ZGlzYWJsZS1uZXh0LWxpbmU6IHByZWZlci1mb3Itb2ZcclxuICAgICAgZm9yIChsZXQgaSA9IDA7IGkgPCBvcHRpb25zLmxlbmd0aDsgaSsrKSB7XHJcbiAgICAgICAgY29uc3Qgb3B0ID0gb3B0aW9uc1tpXTtcclxuICAgICAgICBpZiAob3B0LnZhbHVlID09PSB2YWx1ZSkge1xyXG4gICAgICAgICAgbGV2ZWwgPSBvcHQ7XHJcbiAgICAgICAgICBicmVhaztcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgIGRlZmF1bHQ6XHJcbiAgICAgIGJyZWFrO1xyXG4gIH1cclxuICByZXR1cm4gbGV2ZWw7XHJcbn1cclxuIl19