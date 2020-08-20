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
        this.label = 'Orgh Lookup Text';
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
        this.search = (/**
         * @return {?}
         */
        () => {
            if (this.sidenav.opened) {
                /** @type {?} */
                let params = new HttpParams();
                params = params.append('format', this.currentView === View.TREE ? 'tree' : 'list');
                //Start Not required while search
                params = params.append('defaultlevel', 'DT');
                //End Not required while search
                params = params.append('searchlevel', getNodeLevelName(this.orghLevel, this.orghLevelSearch, 'level').shortCode);
                params = params.append('cityname', this.orghCity);
                params = params.append('zipcode', this.orghZipCode);
                params = params.append('searchlookup', this.textSearch);
                params = params.append('stateid', (this.state !== undefined && this.state.id >= 0) ?
                    this.state.id.toString() : '0');
                //Start Not required while search
                for (let i = 0; i < this.orghLevel.length; i++) {
                    if (this.defaultOrghLevel === this.orghLevel[i].value) {
                        params = params.set('defaultlevel', this.orghLevel[i].shortCode);
                        break;
                    }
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
                this.reloadTree = true;
                setTimeout((/**
                 * @return {?}
                 */
                () => {
                    this.reloadTree = false;
                }));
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
                    // tslint:disable-next-line: prefer-for-of
                    for (let i = 0; i < this.orghLevel.length; i++) {
                        /** @type {?} */
                        const l = this.orghLevel[i];
                        if (defaultlevelCode.toLowerCase() === l.shortCode.toLowerCase()) {
                            this.defaultOrghLevel = l.value;
                            break;
                        }
                    }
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
                            this.treeRequest.params = this.treeRequest.params.set('defaultlevel', this.orghLevel[i].shortCode);
                            this.reloadTree = true;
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
        });
        this.treeView = (/**
         * @return {?}
         */
        () => {
            this.currentView = View.TREE;
            this.defaultOrghLevelDisabled = false;
            this.searchSpecificBranchDisabled = false;
            /** @type {?} */
            let params = new HttpParams();
            params = params.append('format', 'ux');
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
        });
        this.gridView = (/**
         * @return {?}
         */
        () => {
            this.currentView = View.GRID;
            this.defaultOrghLevelDisabled = true;
            this.searchSpecificBranchDisabled = true;
            /** @type {?} */
            let params = new HttpParams();
            params = params.set('format', 'list');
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
            // params = params.append('effdatefilter', this.effdatefilter.toString());
            this.treeRequest.params = params;
        });
        this.gridEventResponse = (/**
         * @param {?} ev
         * @return {?}
         */
        (ev) => {
            switch (ev.eventtype) {
                case EventType.CLICK:
                    if (this.defaultOrghLevel === this.allowedlevel) {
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
                this.currentLevel = getNodeLevelName(this.orghLevel, val.code, 'code').label;
            }
            switch (this.lookupType) {
                case ELookupType.SINGLE:
                    /** @type {?} */
                    let targetValue = { shortCode: '', desc: '', id: -1, table: '' };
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
                selector: 'assureclaims-common-orghlookup',
                template: "<assureclaims-common-baselookup [id]=\"gridId\" [lookuptype]=\"lookupType\" (lookupEvent)=\"lookupEvent($event)\" [customtoolbar]=\"true\" [defaulttoolbar]=\"false\" [custompanel]=\"true\" [mode]=\"mode\" [label]=\"label\" [key]=\"key\" [required]=\"required\" [(result)]=\"result\"\r\n    [gridmode]=\"gridMode\" [sourcerequest]=\"lisRequest\" [overridemodal]=\"true\" [resourcerequest]=\"resourceRequest\" [displayfn]=\"displayFn\" node=\"orgHierarchy\" [disabled]=\"disabled\" #appFoo>\r\n</assureclaims-common-baselookup>\r\n<assureclaims-common-dialog #activationdialog *ngIf=\"isPanelOpen1\" isCloseVisible=\"true\" (onCloseClick)=\"isPanelOpen1 = !isPanelOpen1\">\r\n    <div class=\"modal-content\" style=\"position: inherit;\">\r\n        <div class=\"modal-header\">\r\n            <assureclaims-common-label [text]=\"label\"></assureclaims-common-label>\r\n        </div>\r\n    </div>\r\n    <div class=\"modal-body\">\r\n        <div class=\"mb-2 mt-2 btnhieght\">\r\n            <assureclaims-common-button iconname=\"search\" (onclick)=\"search()\">\r\n            </assureclaims-common-button>\r\n            <assureclaims-common-button *ngIf=\"sidenav?.opened\" iconname=\"restore\" (onclick)=\"resetSearch()\">\r\n            </assureclaims-common-button>\r\n            <div class=\"float-md-right\">\r\n                <span class=\"mr-3 mb-2 d-inline-block float-md-left bdrRight\">\r\n          <assureclaims-common-button iconname=\"account_tree\" (onclick)=\"treeView()\">\r\n          </assureclaims-common-button>\r\n          <assureclaims-common-button iconname=\"view_module\" (onclick)=\"gridView()\">\r\n          </assureclaims-common-button>\r\n        </span>\r\n            </div>\r\n        </div>\r\n        <div>\r\n            <mat-drawer-container class=\"example-container\" [hasBackdrop]=\"true\">\r\n                <mat-drawer #drawer class=\"example-sidenav sidenavwidth\" mode=\"over\" (openedChange)=\"openedChange($event)\">\r\n                    <div class=\"container-fluid\">\r\n                        <div class=\"row mb-4\">\r\n                            <div class=\"col-12 mb-4\">\r\n                                <div class=\"card\">\r\n                                    <div class=\"card-body\">\r\n                                        <assureclaims-common-orghlookup-search [orghLevel]=\"orghLevel\" [(defaultOrghLevel)]=\"defaultOrghLevel\" [(searchSpecificBranch)]=\"searchSpecificBranch\" [(sChkFilter)]=\"effdatefilter\" [(orghLevelSearch)]=\"orghLevelSearch\" [(textSearch)]=\"textSearch\" [(orghCity)]=\"orghCity\"\r\n                                            [(state)]=\"state\" [resource]=\"resource\" [(orghZipCode)]=\"orghZipCode\" (searchClick)=\"searchClickFn($event)\" [searchSpecificBranchDisabled]=\"searchSpecificBranchDisabled\" [defaultOrghLevelDisabled]=\"defaultOrghLevelDisabled\">\r\n                                        </assureclaims-common-orghlookup-search>\r\n                                    </div>\r\n                                </div>\r\n                            </div>\r\n                        </div>\r\n                    </div>\r\n                </mat-drawer>\r\n                <div class=\"example-sidenav-content\">\r\n                    <!-- <div class=\"togglePnlColps\">\r\n            <div class=\"toggleSliderBtn\"><span (click)=\"drawer.toggle()\" title=\"Collapse\" class=\"toggleBtnBox ng-binding\"\r\n                role=\"button\" tabindex=\"0\">&lt;</span></div>\r\n          </div> -->\r\n                    <div *ngIf=\"currentView === ViewType.TREE\">\r\n                        <label class=\"spanNode\">{{currentLevel}}</label>\r\n                        <label class=\"spanNode\" style=\"color: red; float:right;\">{{errorText}}</label>\r\n                    </div>\r\n                    <assureclaims-common-org-tree *ngIf=\"currentView === ViewType.TREE\" [treerequest]=\"treeRequest\" [allowmultipleselection]=\"allowMultipleSelection\" (action)=\"actionChange($event)\" [topnode]=\"topNode\" [(result)]=\"treeresult\" [reload]=\"reloadTree\" [(treeData)]=\"treeData\"></assureclaims-common-org-tree>\r\n                    <assureclaims-common-grid *ngIf=\"currentView === ViewType.GRID\" [gridid]=\"id\" [paging]=\"true\" [resource]=\"resourceRequest\" (gridEvent)=\"gridEventResponse($event)\" [allowrowselection]=\"false\" rowselection=\"0\" node=\"orgHierarchy\" [gridrequest]=\"treeRequest\"\r\n                        [gridstaterequest]=\"gridStateRequest\" serversidefilter=\"false\">\r\n                    </assureclaims-common-grid>\r\n                </div>\r\n            </mat-drawer-container>\r\n        </div>\r\n    </div>\r\n</assureclaims-common-dialog>",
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoib3JnaGxvb2t1cC5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9hc3N1cmVjbGFpbXMtY29tbW9uLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvbG9va3VwL29yZ2hsb29rdXAvb3JnaGxvb2t1cC5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUsY0FBYyxFQUFFLE1BQU0sNkNBQTZDLENBQUM7QUFDN0UsT0FBTyxFQUFFLGlCQUFpQixFQUFFLE1BQU0sc0JBQXNCLENBQUM7QUFDekQsT0FBTyxFQUFFLFNBQVMsRUFBRSxNQUFNLG1DQUFtQyxDQUFDO0FBRzlELE9BQU8sRUFBRSxVQUFVLEVBQUUsTUFBTSxzQkFBc0IsQ0FBQztBQUVsRCxPQUFPLEVBQXdCLGlCQUFpQixFQUFFLE1BQU0sZ0JBQWdCLENBQUM7QUFDekUsT0FBTyxFQUFFLGFBQWEsRUFBRSxNQUFNLHVCQUF1QixDQUFDO0FBQ3RELE9BQU8sRUFBWSxPQUFPLEVBQXVCLE1BQU0sK0NBQStDLENBQUM7QUFFdkcsT0FBTyxFQUFFLFNBQVMsRUFBVSxLQUFLLEVBQUUsVUFBVSxFQUFFLE1BQU0sRUFBRSxZQUFZLEVBQUUsU0FBUyxFQUE0QixNQUFNLGVBQWUsQ0FBQztBQUNoSSxPQUFPLEVBQUUsV0FBVyxFQUFFLElBQUksRUFBRSxRQUFRLEVBQTRCLE1BQU0sK0JBQStCLENBQUM7QUFDdEcsT0FBTyxFQUFFLFVBQVUsRUFBRSxNQUFNLG1CQUFtQixDQUFDO0FBQy9DLE9BQU8sRUFBRSxXQUFXLEVBQUUsTUFBTSxpREFBaUQsQ0FBQzs7QUFFOUUsTUFBSyxJQUFJO0lBQ1AsSUFBSSxHQUFBO0lBQ0osSUFBSSxHQUFBO0VBQ0w7Ozs7TUFFSyxTQUFTLEdBQXNCO0lBQ25DO1FBQ0UsU0FBUyxFQUFFLEdBQUc7UUFDZCxLQUFLLEVBQUUsUUFBUTtRQUNmLEtBQUssRUFBRSxJQUFJO0tBQ1o7SUFDRDtRQUNFLFNBQVMsRUFBRSxJQUFJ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O29CQUNaLE1BQU07aUJBQ1A7YUFDRjtZQUNELE1BQU07UUFDUixLQUFLLE9BQU87WUFFViwwQ0FBMEM7WUFDMUMsS0FBSyxJQUFJLENBQUMsR0FBRyxDQUFDLEVBQUUsQ0FBQyxHQUFHLE9BQU8sQ0FBQyxNQUFNLEVBQUUsQ0FBQyxFQUFFLEVBQUU7O3NCQUNqQyxHQUFHLEdBQUcsT0FBTyxDQUFDLENBQUMsQ0FBQztnQkFDdEIsSUFBSSxHQUFHLENBQUMsS0FBSyxLQUFLLEtBQUssRUFBRTtvQkFDdkIsS0FBSyxHQUFHLEdBQUcsQ0FBQztvQkFDWixNQUFNO2lCQUNQO2FBQ0Y7UUFDSDtZQUNFLE1BQU07S0FDVDtJQUNELE9BQU8sS0FBSyxDQUFDO0FBQ2YsQ0FBQyIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IE1lc3NhZ2VTZXJ2aWNlIH0gZnJvbSAnLi8uLi8uLi8uLi9zZXJ2aWNlcy90b2FzdGVyL21lc3NhZ2Uuc2VydmljZSc7XHJcbmltcG9ydCB7IE9yZ2hsb29rdXBTZXJ2aWNlIH0gZnJvbSAnLi9vcmdobG9va3VwLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBFdmVudFR5cGUgfSBmcm9tICcuLy4uLy4uLy4uL21vZGVscy9ncmlkL2dyaWQubW9kZWwnO1xyXG5pbXBvcnQgeyBDb25maWd1cmF0aW9uc2V0dXBTZXJ2aWNlIH0gZnJvbSAnLi8uLi8uLi8uLi9zZXJ2aWNlcy9zdGFydHVwL2NvbmZpZ3VyYXRpb25zZXR1cC5zZXJ2aWNlJztcclxuaW1wb3J0IHsgYmFzZUNvZGVzUGF0aCwgU2VydmljZVJlcXVlc3QgfSBmcm9tICcuLy4uLy4uLy4uL3NlcnZpY2UtcmVzb3VyY2UuY29uc3RhbnQnO1xyXG5pbXBvcnQgeyBIdHRwUGFyYW1zIH0gZnJvbSAnQGFuZ3VsYXIvY29tbW9uL2h0dHAnO1xyXG5pbXBvcnQgeyBJQ29kZXMgfSBmcm9tICcuLy4uLy4uLy4uL21vZGVscy9sb29rdXAvbG9va3VwLm1vZGVsJztcclxuaW1wb3J0IHsgQ29udHJvbFZhbHVlQWNjZXNzb3IsIE5HX1ZBTFVFX0FDQ0VTU09SIH0gZnJvbSAnQGFuZ3VsYXIvZm9ybXMnO1xyXG5pbXBvcnQgeyBCYXNlQ29tcG9uZW50IH0gZnJvbSAnLi8uLi8uLi9iYXNlY29tcG9uZW50JztcclxuaW1wb3J0IHsgSVJlcXVlc3QsIEVBY3Rpb24sIEVNZXRob2QsIE9yZ2hFbnRpdHkgfSBmcm9tICcuLy4uLy4uLy4uL21vZGVscy9zdGFydHVwL2NvbmZpZ3VyYXRpb24ubW9kZWwnO1xyXG5pbXBvcnQgeyBUcmVlTm9kZSB9IGZyb20gJy4vLi4vLi4vdHJlZS90cmVlLmludGVyZmFjZSc7XHJcbmltcG9ydCB7IENvbXBvbmVudCwgT25Jbml0LCBJbnB1dCwgZm9yd2FyZFJlZiwgT3V0cHV0LCBFdmVudEVtaXR0ZXIsIFZpZXdDaGlsZCwgT25DaGFuZ2VzLCBTaW1wbGVDaGFuZ2VzIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IEVMb29rdXBUeXBlLCBNb2RlLCBHcmlkTW9kZSwgRVVzZXJMb29rdXBPcHRpb25zLCBDb2RlIH0gZnJvbSAnLi4vLi4vLi4vbW9kZWxzL2xvb2t1cC9sb29rdXAnO1xyXG5pbXBvcnQgeyBNYXRTaWRlbmF2IH0gZnJvbSAnQGFuZ3VsYXIvbWF0ZXJpYWwnO1xyXG5pbXBvcnQgeyBTRUFSQ0hFVkVOVCB9IGZyb20gJy4vb3JnaGxvb2t1cC1zZWFyY2gvb3JnaGxvb2t1cC1zZWFyY2guY29tcG9uZW50JztcclxuXHJcbmVudW0gVmlldyB7XHJcbiAgR1JJRCxcclxuICBUUkVFXHJcbn1cclxuXHJcbmNvbnN0IG9yZ2hMZXZlbDogQXJyYXk8T3JnaEVudGl0eT4gPSBbXHJcbiAge1xyXG4gICAgc2hvcnRDb2RlOiAnQycsXHJcbiAgICBsYWJlbDogJ0NsaWVudCcsXHJcbiAgICB2YWx1ZTogMTAwNVxyXG4gIH0sXHJcbiAge1xyXG4gICAgc2hvcnRDb2RlOiAnQ08nLFxyXG4gICAgbGFiZWw6ICdDb21wYW55JyxcclxuICAgIHZhbHVlOiAxMDA2XHJcbiAgfSxcclxuICB7XHJcbiAgICBzaG9ydENvZGU6ICdPJyxcclxuICAgIGxhYmVsOiAnT3BlcmF0aW9uJyxcclxuICAgIHZhbHVlOiAxMDA3XHJcbiAgfSxcclxuICB7XHJcbiAgICBzaG9ydENvZGU6ICdSJyxcclxuICAgIGxhYmVsOiAnUmVnaW9uJyxcclxuICAgIHZhbHVlOiAxMDA4XHJcbiAgfSxcclxuICB7XHJcbiAgICBzaG9ydENvZGU6ICdEJyxcclxuICAgIGxhYmVsOiAnRGl2aXNpb24nLFxyXG4gICAgdmFsdWU6IDEwMDlcclxuICB9LFxyXG4gIHtcclxuICAgIHNob3J0Q29kZTogJ0wnLFxyXG4gICAgbGFiZWw6ICdMb2NhdGlvbicsXHJcbiAgICB2YWx1ZTogMTAxMFxyXG4gIH0sXHJcbiAge1xyXG4gICAgc2hvcnRDb2RlOiAnRicsXHJcbiAgICBsYWJlbDogJ0ZhY2lsaXR5JyxcclxuICAgIHZhbHVlOiAxMDExXHJcbiAgfSxcclxuICB7XHJcbiAgICBzaG9ydENvZGU6ICdEVCcsXHJcbiAgICBsYWJlbDogJ0RlcGFydG1lbnQnLFxyXG4gICAgdmFsdWU6IDEwMTJcclxuICB9XHJcbl07XHJcblxyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6ICdhc3N1cmVjbGFpbXMtY29tbW9uLW9yZ2hsb29rdXAnLFxyXG4gIHRlbXBsYXRlVXJsOiAnLi9vcmdobG9va3VwLmNvbXBvbmVudC5odG1sJyxcclxuICBzdHlsZVVybHM6IFsnLi9vcmdobG9va3VwLmNvbXBvbmVudC5zY3NzJ10sXHJcbiAgcHJvdmlkZXJzOiBbe1xyXG4gICAgcHJvdmlkZTogTkdfVkFMVUVfQUNDRVNTT1IsXHJcbiAgICB1c2VFeGlzdGluZzogZm9yd2FyZFJlZigoKSA9PiBPcmdobG9va3VwQ29tcG9uZW50KSxcclxuICAgIG11bHRpOiB0cnVlXHJcbiAgfV1cclxufSlcclxuZXhwb3J0IGNsYXNzIE9yZ2hsb29rdXBDb21wb25lbnQgZXh0ZW5kcyBCYXNlQ29tcG9uZW50XHJcbiAgaW1wbGVtZW50cyBDb250cm9sVmFsdWVBY2Nlc3NvciwgT25Jbml0LCBPbkNoYW5nZXMge1xyXG5cclxuXHJcbiAgQElucHV0KCd0cmVlcmVxdWVzdCcpIHRyZWVSZXF1ZXN0OiBJUmVxdWVzdDtcclxuICBASW5wdXQoJ3RvcG5vZGUnKSB0b3BOb2RlID0gbmV3IEFycmF5PFRyZWVOb2RlPigpO1xyXG4gIEBJbnB1dCgpIGxhYmVsID0gJ09yZ2ggTG9va3VwIFRleHQnO1xyXG4gIEBWaWV3Q2hpbGQoJ2RyYXdlcicsIHsgc3RhdGljOiBmYWxzZSB9KSBzaWRlbmF2OiBNYXRTaWRlbmF2O1xyXG4gIEBJbnB1dCgnaWQnKSBpZDogc3RyaW5nO1xyXG4gIEBJbnB1dCgnbG9va3VwdHlwZScpIGxvb2t1cFR5cGU6IEVMb29rdXBUeXBlID0gRUxvb2t1cFR5cGUuU0lOR0xFO1xyXG4gIEBJbnB1dCgnYWxsb3dtdWx0aXBsZXNlbGVjdGlvbicpIGFsbG93TXVsdGlwbGVTZWxlY3Rpb24gPSB0aGlzLmxvb2t1cFR5cGUgPT09IEVMb29rdXBUeXBlLlNJTkdMRSA/IGZhbHNlIDogdHJ1ZTtcclxuXHJcbiAgQElucHV0KCdtb2RlJykgbW9kZTogTW9kZSA9IE1vZGUuR1JJRDtcclxuICBASW5wdXQoJ2dyaWRtb2RlJykgZ3JpZE1vZGU6IEdyaWRNb2RlID0gR3JpZE1vZGUuTU9EQWw7XHJcbiAgQElucHV0KCdrZXknKSBrZXk6IHN0cmluZztcclxuICBASW5wdXQoJ2lzcmVxdWlyZWQnKSByZXF1aXJlZDogYm9vbGVhbjtcclxuICBASW5wdXQoKSBncmlkU3RhdGVSZXF1ZXN0OiBJUmVxdWVzdDtcclxuICBASW5wdXQoJ3Jlc291cmNlcmVxdWVzdCcpIHJlc291cmNlUmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgQE91dHB1dCgpIGFjdGlvbiA9IG5ldyBFdmVudEVtaXR0ZXI8RUFjdGlvbj4oKTtcclxuICBASW5wdXQoJ2Rpc2FibGVkJykgZGlzYWJsZWQ6IGZhbHNlO1xyXG4gIEBPdXRwdXQoKVxyXG4gIHJlc3VsdENoYW5nZTogRXZlbnRFbWl0dGVyPENvZGUgfCBBcnJheTxDb2RlPj4gPSBuZXcgRXZlbnRFbWl0dGVyPENvZGUgfCBBcnJheTxDb2RlPj4oKTtcclxuXHJcbiAgQE91dHB1dCgpXHJcbiAgdHJlZXJlc3VsdENoYW5nZTogRXZlbnRFbWl0dGVyPFRyZWVOb2RlIHwgQXJyYXk8VHJlZU5vZGU+PiA9IG5ldyBFdmVudEVtaXR0ZXI8VHJlZU5vZGUgfCBBcnJheTxUcmVlTm9kZT4+KCk7XHJcblxyXG5cclxuICBASW5wdXQoKVxyXG4gIGdldCB0cmVlcmVzdWx0KCkge1xyXG4gICAgcmV0dXJuIHRoaXMudHJlZVJlc3VsdFZhbHVlO1xyXG4gIH1cclxuXHJcbiAgc2V0IHRyZWVyZXN1bHQodmFsOiBUcmVlTm9kZSkge1xyXG4gICAgaWYgKHZhbCAhPT0gdW5kZWZpbmVkKSB7XHJcbiAgICAgIHRoaXMudHJlZVJlc3VsdFZhbHVlID0gdmFsO1xyXG4gICAgICBpZiAodmFsICE9PSB1bmRlZmluZWQpIHtcclxuICAgICAgICB0aGlzLmN1cnJlbnRMZXZlbCA9IGdldE5vZGVMZXZlbE5hbWUodGhpcy5vcmdoTGV2ZWwsIHZhbC5jb2RlLCAnY29kZScpLmxhYmVsO1xyXG4gICAgICB9XHJcbiAgICAgIHN3aXRjaCAodGhpcy5sb29rdXBUeXBlKSB7XHJcbiAgICAgICAgY2FzZSBFTG9va3VwVHlwZS5TSU5HTEU6XHJcbiAgICAgICAgICBsZXQgdGFyZ2V0VmFsdWU6IENvZGUgPSB7IHNob3J0Q29kZTogJycsIGRlc2M6ICcnLCBpZDogLTEsIHRhYmxlOiAnJyB9O1xyXG4gICAgICAgICAgaWYgKHZhbCAhPT0gdW5kZWZpbmVkICYmIHZhbC5pZCA+PSAwKSB7XHJcbiAgICAgICAgICAgIHRhcmdldFZhbHVlLmlkID0gdmFsLmlkO1xyXG4gICAgICAgICAgICB0YXJnZXRWYWx1ZS5kZXNjID0gdmFsLmxhc3ROYW1lO1xyXG4gICAgICAgICAgICB0YXJnZXRWYWx1ZS5zaG9ydENvZGUgPSB2YWwuY29kZTtcclxuICAgICAgICAgIH1cclxuICAgICAgICAgIHRoaXMuY3VycmVudFNlbGVjdGVkTm9kZSA9IHZhbDtcclxuICAgICAgICAgIHRoaXMuc2hvd1NlbGVjdGVkKHRhcmdldFZhbHVlLCB0cnVlKTtcclxuICAgICAgICAgIGJyZWFrO1xyXG4gICAgICAgIGRlZmF1bHQ6XHJcbiAgICAgICAgICBicmVhaztcclxuICAgICAgfVxyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgQElucHV0KClcclxuICBnZXQgcmVzdWx0KCkge1xyXG4gICAgcmV0dXJuIHRoaXMucmVzdWx0VmFsdWU7XHJcbiAgfVxyXG5cclxuICBzZXQgcmVzdWx0KHZhbCkge1xyXG4gICAgdGhpcy5yZXN1bHRWYWx1ZSA9IHZhbDtcclxuICAgIHRoaXMucmVzdWx0Q2hhbmdlLmVtaXQodGhpcy5yZXN1bHRWYWx1ZSk7XHJcbiAgICAvLyB0aGlzLnJlZ2lzdGVyT25DaGFuZ2VGbih0aGlzLnJlc3VsdFZhbHVlKTtcclxuICB9XHJcblxyXG4gIHNlYXJjaFNwZWNpZmljQnJhbmNoRGlzYWJsZWQgPSBmYWxzZTtcclxuICBkZWZhdWx0T3JnaExldmVsRGlzYWJsZWQgPSBmYWxzZTtcclxuICBzZWxlY3RlZG5vZGVzOiBBcnJheTxDb2RlPiB8IENvZGU7XHJcbiAgY3VycmVudFNlbGVjdGVkTm9kZTogVHJlZU5vZGU7XHJcbiAgY3VycmVudExldmVsOiBzdHJpbmc7XHJcbiAgcmVsb2FkVHJlZSA9IGZhbHNlO1xyXG4gIGlzUGFuZWxPcGVuMSA9IGZhbHNlO1xyXG4gIHJlc291cmNlOiB7IFtrZXk6IHN0cmluZ106IHN0cmluZyB9O1xyXG4gIFZpZXdUeXBlID0gVmlldztcclxuICBjdXJyZW50VmlldyA9IFZpZXcuVFJFRTtcclxuICByZXN1bHRWYWx1ZTtcclxuICB0cmVlUmVzdWx0VmFsdWU7XHJcbiAgc2VsZWN0ZWRJbmRleDogbnVtYmVyID0gMDtcclxuICBsaXNSZXF1ZXN0OiBJUmVxdWVzdDtcclxuICBwYXJhbXMgPSBuZXcgSHR0cFBhcmFtcygpO1xyXG4gIG9yZ2hMZXZlbCA9IG9yZ2hMZXZlbDtcclxuICBncmlkSWQgPSAnJztcclxuICBkZWZhdWx0T3JnaExldmVsID0gODtcclxuICBpc2Zyb21sb29rdXAgPSB0cnVlO1xyXG4gIHNlYXJjaFNwZWNpZmljQnJhbmNoID0gZmFsc2U7XHJcbiAgZWZmZGF0ZWZpbHRlciA9IGZhbHNlO1xyXG4gIG9yZ2hMZXZlbFNlYXJjaCA9IDEwMDU7XHJcbiAgdGV4dFNlYXJjaCA9ICcnO1xyXG4gIG9yZ2hDaXR5ID0gJyc7XHJcbiAgc3RhdGU6IElDb2RlcztcclxuICBvcmdoWmlwQ29kZSA9ICcnO1xyXG4gIGFsbG93ZWRsZXZlbCA9IDg7XHJcbiAgcmVnaXN0ZXJPbkNoYW5nZUZuID0gKHZhbHVlKSA9PiB7IHRoaXMucmVzdWx0ID0gdmFsdWU7IH07XHJcbiAgcmVnaXN0ZXJPblRvdWNoRm4gPSAoKSA9PiB7IH07XHJcbiAgdHJlZURhdGE6IGFueTtcclxuICBlcnJvclRleHQgPSAnJztcclxuXHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSBoZWxwZXI6IE9yZ2hsb29rdXBTZXJ2aWNlLCBwcml2YXRlIG1lc3NhZ2VTZXJ2aWNlOiBNZXNzYWdlU2VydmljZSkge1xyXG4gICAgc3VwZXIoKTtcclxuICB9XHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gICAgdGhpcy5pbml0aWFsaXplUGFyYW1zKCk7XHJcbiAgfVxyXG5cclxuICBuZ09uQ2hhbmdlcyhjaGFuZ2VzOiBTaW1wbGVDaGFuZ2VzKSB7XHJcblxyXG4gIH1cclxuXHJcbiAgaW5pdGlhbGl6ZVBhcmFtcygpIHtcclxuICAgIGNvbnN0IGRlZmF1bHRsZXZlbENvZGUgPSB0aGlzLnRyZWVSZXF1ZXN0LnBhcmFtcy5nZXQoJ2RlZmF1bHRsZXZlbCcpICE9PSBudWxsID9cclxuICAgICAgdGhpcy50cmVlUmVxdWVzdC5wYXJhbXMuZ2V0KCdkZWZhdWx0bGV2ZWwnKSA6ICcnO1xyXG5cclxuICAgIC8vIHRzbGludDpkaXNhYmxlLW5leHQtbGluZTogcHJlZmVyLWZvci1vZlxyXG4gICAgZm9yIChsZXQgaSA9IDA7IGkgPCB0aGlzLm9yZ2hMZXZlbC5sZW5ndGg7IGkrKykge1xyXG4gICAgICBjb25zdCBsID0gdGhpcy5vcmdoTGV2ZWxbaV07XHJcbiAgICAgIGlmIChkZWZhdWx0bGV2ZWxDb2RlLnRvTG93ZXJDYXNlKCkgPT09IGwuc2hvcnRDb2RlLnRvTG93ZXJDYXNlKCkpIHtcclxuICAgICAgICB0aGlzLmRlZmF1bHRPcmdoTGV2ZWwgPSBsLnZhbHVlO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICB9XHJcbiAgICB9XHJcblxyXG5cclxuICAgIGNvbnN0IGFsbG93ZWRsZXZlbENvZGUgPSB0aGlzLnRyZWVSZXF1ZXN0LnBhcmFtcy5nZXQoJ2FsbG93ZWRsZXZlbCcpICE9PSBudWxsID9cclxuICAgICAgdGhpcy50cmVlUmVxdWVzdC5wYXJhbXMuZ2V0KCdhbGxvd2VkbGV2ZWwnKSA6ICdEVCc7XHJcbiAgICAvLyB0c2xpbnQ6ZGlzYWJsZS1uZXh0LWxpbmU6IHByZWZlci1mb3Itb2ZcclxuICAgIGZvciAobGV0IGkgPSAwOyBpIDwgdGhpcy5vcmdoTGV2ZWwubGVuZ3RoOyBpKyspIHtcclxuICAgICAgY29uc3QgbCA9IHRoaXMub3JnaExldmVsW2ldO1xyXG4gICAgICBpZiAoYWxsb3dlZGxldmVsQ29kZS50b0xvd2VyQ2FzZSgpID09PSBsLnNob3J0Q29kZS50b0xvd2VyQ2FzZSgpKSB7XHJcbiAgICAgICAgdGhpcy5hbGxvd2VkbGV2ZWwgPSBsLnZhbHVlO1xyXG4gICAgICB9XHJcbiAgICB9XHJcblxyXG4gICAgdGhpcy5pc2Zyb21sb29rdXAgPSB0aGlzLnRyZWVSZXF1ZXN0LnBhcmFtcy5nZXQoJ2lzZnJvbWxvb2t1cCcpICE9PSBudWxsID9cclxuICAgICAgdGhpcy50cmVlUmVxdWVzdC5wYXJhbXMuZ2V0KCdpc2Zyb21sb29rdXAnKSBhcyB1bmtub3duIGFzIGJvb2xlYW4gOiB0cnVlO1xyXG5cclxuICAgIHRoaXMuZWZmZGF0ZWZpbHRlciA9IHRoaXMudHJlZVJlcXVlc3QucGFyYW1zLmdldCgnZWZmZGF0ZWZpbHRlcicpICE9PSBudWxsID9cclxuICAgICAgdGhpcy50cmVlUmVxdWVzdC5wYXJhbXMuZ2V0KCdlZmZkYXRlZmlsdGVyJykgYXMgdW5rbm93biBhcyBib29sZWFuIDogZmFsc2U7XHJcbiAgICB0aGlzLmxpc1JlcXVlc3QgPSBPYmplY3QuYXNzaWduKHt9LCB0aGlzLnRyZWVSZXF1ZXN0KTtcclxuICAgIHRoaXMubGlzUmVxdWVzdC5wYXJhbXMgPSB0aGlzLmxpc1JlcXVlc3QucGFyYW1zLnNldCgnZm9ybWF0JywgJ2xpc3QnKTtcclxuICB9XHJcblxyXG4gIHJlc2V0ID0gKCkgPT4ge1xyXG5cclxuICB9XHJcblxyXG4gIGxvb2t1cEV2ZW50ID0gKHZhbHVlKSA9PiB7XHJcbiAgICBzd2l0Y2ggKHZhbHVlKSB7XHJcbiAgICAgIGNhc2UgRUFjdGlvbi5BVVRPQ09NUExFVEVJTklUOlxyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBjYXNlIEVBY3Rpb24uUEFORUxPUEVOOlxyXG4gICAgICAgIHRoaXMudHJlZVZpZXcoKTtcclxuICAgICAgICB0aGlzLnJlc2V0U2VhcmNoKCk7XHJcbiAgICAgICAgdGhpcy5oZWxwZXIubXVsdGlMaW5ndWFsUmVzb3VyY2UodGhpcy5yZXNvdXJjZVJlcXVlc3QpLnN1YnNjcmliZSgocmVzcG9uc2UpID0+IHtcclxuICAgICAgICAgIHRoaXMucmVzb3VyY2UgPSByZXNwb25zZS5fZW1iZWRkZWQucGFnZVJlc291cmNlcztcclxuICAgICAgICB9KTtcclxuICAgICAgICB0aGlzLmlzUGFuZWxPcGVuMSA9IHRydWU7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGNhc2UgRUFjdGlvbi5SRU1PVkU6XHJcbiAgICAgICAgaWYgKHRoaXMubG9va3VwVHlwZSA9PT0gRUxvb2t1cFR5cGUuU0lOR0xFKSB7XHJcbiAgICAgICAgICB0aGlzLnJlc3VsdCA9IHsgc2hvcnRDb2RlOiAnJywgaWQ6IDAsIGRlc2M6ICcnIH0gYXMgQ29kZTtcclxuICAgICAgICAgIHRoaXMucmVnaXN0ZXJPbkNoYW5nZUZuKHRoaXMucmVzdWx0KTtcclxuICAgICAgICB9XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGRlZmF1bHQ6XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBvcGVuZWRDaGFuZ2UgPSAoZXZlbnQpID0+IHtcclxuICB9XHJcblxyXG4gIHdyaXRlVmFsdWUodmFsOiBhbnkpOiB2b2lkIHtcclxuICAgIGlmICh2YWwpIHtcclxuICAgICAgdGhpcy5yZXN1bHRWYWx1ZSA9IHZhbDtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMucmVzdWx0VmFsdWUgPSB0aGlzLmxvb2t1cFR5cGUgPT09IEVMb29rdXBUeXBlLk1VTFRJID8gW10gOiB7fTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIHJlZ2lzdGVyT25DaGFuZ2UoZm46IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5yZWdpc3Rlck9uQ2hhbmdlRm4gPSBmbjtcclxuICB9XHJcblxyXG4gIHJlZ2lzdGVyT25Ub3VjaGVkKGZuOiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMucmVnaXN0ZXJPblRvdWNoRm4gPSBmbjtcclxuICB9XHJcblxyXG4gIGRpc3BsYXlGbiA9IChjb2RlOiBhbnkpID0+IHtcclxuICAgIGlmIChjb2RlICYmIChjb2RlLnNob3J0Q29kZSB8fCBjb2RlLmRlc2MpKSB7XHJcbiAgICAgIHJldHVybiBjb2RlLnNob3J0Q29kZSArICcgJyArIGNvZGUuZGVzYztcclxuICAgIH0gZWxzZSBpZiAoY29kZSAmJiBjb2RlLm5hbWUpIHtcclxuICAgICAgcmV0dXJuIGNvZGUubmFtZTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHJldHVybiAnJztcclxuICAgIH1cclxuICB9XHJcblxyXG4gIHNlYXJjaCA9ICgpID0+IHtcclxuICAgIGlmICh0aGlzLnNpZGVuYXYub3BlbmVkKSB7XHJcbiAgICAgIGxldCBwYXJhbXMgPSBuZXcgSHR0cFBhcmFtcygpO1xyXG4gICAgICBwYXJhbXMgPSBwYXJhbXMuYXBwZW5kKCdmb3JtYXQnLCB0aGlzLmN1cnJlbnRWaWV3ID09PSBWaWV3LlRSRUUgPyAndHJlZScgOiAnbGlzdCcpO1xyXG4gICAgICAvL1N0YXJ0IE5vdCByZXF1aXJlZCB3aGlsZSBzZWFyY2hcclxuICAgICAgcGFyYW1zID0gcGFyYW1zLmFwcGVuZCgnZGVmYXVsdGxldmVsJywgJ0RUJyk7XHJcbiAgICAgIC8vRW5kIE5vdCByZXF1aXJlZCB3aGlsZSBzZWFyY2hcclxuICAgICAgcGFyYW1zID0gcGFyYW1zLmFwcGVuZCgnc2VhcmNobGV2ZWwnLCBnZXROb2RlTGV2ZWxOYW1lKHRoaXMub3JnaExldmVsLCB0aGlzLm9yZ2hMZXZlbFNlYXJjaCwgJ2xldmVsJykuc2hvcnRDb2RlKTtcclxuICAgICAgcGFyYW1zID0gcGFyYW1zLmFwcGVuZCgnY2l0eW5hbWUnLCB0aGlzLm9yZ2hDaXR5KTtcclxuICAgICAgcGFyYW1zID0gcGFyYW1zLmFwcGVuZCgnemlwY29kZScsIHRoaXMub3JnaFppcENvZGUpO1xyXG4gICAgICBwYXJhbXMgPSBwYXJhbXMuYXBwZW5kKCdzZWFyY2hsb29rdXAnLCB0aGlzLnRleHRTZWFyY2gpO1xyXG4gICAgICBwYXJhbXMgPSBwYXJhbXMuYXBwZW5kKCdzdGF0ZWlkJywgKHRoaXMuc3RhdGUgIT09IHVuZGVmaW5lZCAmJiB0aGlzLnN0YXRlLmlkID49IDApID9cclxuICAgICAgICB0aGlzLnN0YXRlLmlkLnRvU3RyaW5nKCkgOiAnMCcpO1xyXG4gICAgICAvL1N0YXJ0IE5vdCByZXF1aXJlZCB3aGlsZSBzZWFyY2hcclxuICAgICAgZm9yIChsZXQgaSA9IDA7IGkgPCB0aGlzLm9yZ2hMZXZlbC5sZW5ndGg7IGkrKykge1xyXG4gICAgICAgIGlmICh0aGlzLmRlZmF1bHRPcmdoTGV2ZWwgPT09IHRoaXMub3JnaExldmVsW2ldLnZhbHVlKSB7XHJcbiAgICAgICAgICBwYXJhbXMgPSBwYXJhbXMuc2V0KCdkZWZhdWx0bGV2ZWwnLCB0aGlzLm9yZ2hMZXZlbFtpXS5zaG9ydENvZGUpO1xyXG4gICAgICAgICAgYnJlYWs7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICAgIHBhcmFtcyA9IHBhcmFtcy5hcHBlbmQoJ2FsbG93ZWRsZXZlbCcsICdEVCcpO1xyXG4gICAgICBmb3IgKGxldCBpID0gMDsgaSA8IHRoaXMub3JnaExldmVsLmxlbmd0aDsgaSsrKSB7XHJcbiAgICAgICAgaWYgKHRoaXMuYWxsb3dlZGxldmVsID09PSB0aGlzLm9yZ2hMZXZlbFtpXS52YWx1ZSkge1xyXG4gICAgICAgICAgcGFyYW1zID0gcGFyYW1zLnNldCgnYWxsb3dlZGxldmVsJywgdGhpcy5vcmdoTGV2ZWxbaV0uc2hvcnRDb2RlKTtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgICAgLy9FbmQgTm90IHJlcXVpcmVkIHdoaWxlIHNlYXJjaFxyXG4gICAgICBwYXJhbXMgPSBwYXJhbXMuYXBwZW5kKCdpc2Zyb21sb29rdXAnLCB0aGlzLmlzZnJvbWxvb2t1cC50b1N0cmluZygpKTtcclxuICAgICAgcGFyYW1zID0gcGFyYW1zLmFwcGVuZCgnZWZmZGF0ZWZpbHRlcicsIHRoaXMuZWZmZGF0ZWZpbHRlci50b1N0cmluZygpKTtcclxuICAgICAgaWYgKHRoaXMuY3VycmVudFNlbGVjdGVkTm9kZSkge1xyXG4gICAgICAgIHBhcmFtcyA9IHBhcmFtcy5hcHBlbmQoJ3RyZWVub2RlJywgdGhpcy5jdXJyZW50U2VsZWN0ZWROb2RlLmNvZGUpO1xyXG4gICAgICAgIHBhcmFtcyA9IHBhcmFtcy5hcHBlbmQoJ25vZGVpZCcsIHRoaXMuY3VycmVudFNlbGVjdGVkTm9kZS5pZC50b1N0cmluZygpKTtcclxuICAgICAgfVxyXG4gICAgICB0aGlzLnRyZWVSZXF1ZXN0LnBhcmFtcyA9IHBhcmFtcztcclxuICAgICAgdGhpcy5yZWxvYWRUcmVlID0gdHJ1ZTtcclxuICAgICAgc2V0VGltZW91dCgoKSA9PiB7XHJcbiAgICAgICAgdGhpcy5yZWxvYWRUcmVlID0gZmFsc2U7XHJcbiAgICAgIH0pO1xyXG4gICAgICB0aGlzLnNpZGVuYXYuY2xvc2UoKTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMuc2lkZW5hdi5vcGVuKCk7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBhY3Rpb25DaGFuZ2UgPSAoZXZlbnQ6IEVBY3Rpb24pID0+IHtcclxuICAgIHN3aXRjaCAoZXZlbnQpIHtcclxuICAgICAgY2FzZSBFQWN0aW9uLlNFTEVDVDpcclxuXHJcbiAgICAgICAgaWYgKGdldE5vZGVMZXZlbE5hbWUodGhpcy5vcmdoTGV2ZWwsIHRoaXMuY3VycmVudFNlbGVjdGVkTm9kZS5jb2RlLCAnY29kZScpLnZhbHVlID09PSB0aGlzLmFsbG93ZWRsZXZlbCkge1xyXG4gICAgICAgICAgdGhpcy5yZXN1bHQgPSB0aGlzLnNlbGVjdGVkbm9kZXM7XHJcbiAgICAgICAgICBpZiAodGhpcy5pc2Zyb21sb29rdXApIHsgdGhpcy5pc1BhbmVsT3BlbjEgPSBmYWxzZTsgfVxyXG5cclxuICAgICAgICAgIGlmICh0aGlzLnJlc3VsdCAmJiB0aGlzLnJlc3VsdC5pZCA+IDApIHtcclxuICAgICAgICAgICAgdGhpcy5yZWdpc3Rlck9uQ2hhbmdlRm4odGhpcy5yZXN1bHQpO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuICAgICAgICBicmVhaztcclxuICAgICAgY2FzZSBFQWN0aW9uLlJFTU9WRTpcclxuICAgICAgICB0aGlzLnJlZ2lzdGVyT25DaGFuZ2VGbih0aGlzLnJlc3VsdCk7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGNhc2UgRUFjdGlvbi5PTlJFQURZOlxyXG4gICAgICAgIGNvbnN0IHRyZWVSZXNwb25zZSA9IHRoaXMudHJlZURhdGE7XHJcbiAgICAgICAgY29uc3QgZGVmYXVsdGxldmVsQ29kZSA9IHRyZWVSZXNwb25zZVsnc2VsZWN0ZWRsZXZlbCddO1xyXG4gICAgICAgIHRoaXMuZXJyb3JUZXh0ID0gdHJlZVJlc3BvbnNlWydlcnJvclRleHQnXTtcclxuXHJcbiAgICAgICAgLy8gdHNsaW50OmRpc2FibGUtbmV4dC1saW5lOiBwcmVmZXItZm9yLW9mXHJcbiAgICAgICAgZm9yIChsZXQgaSA9IDA7IGkgPCB0aGlzLm9yZ2hMZXZlbC5sZW5ndGg7IGkrKykge1xyXG4gICAgICAgICAgY29uc3QgbCA9IHRoaXMub3JnaExldmVsW2ldO1xyXG4gICAgICAgICAgaWYgKGRlZmF1bHRsZXZlbENvZGUudG9Mb3dlckNhc2UoKSA9PT0gbC5zaG9ydENvZGUudG9Mb3dlckNhc2UoKSkge1xyXG4gICAgICAgICAgICB0aGlzLmRlZmF1bHRPcmdoTGV2ZWwgPSBsLnZhbHVlO1xyXG4gICAgICAgICAgICBicmVhaztcclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGRlZmF1bHQ6XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICB9XHJcbiAgICB0aGlzLmFjdGlvbi5lbWl0KGV2ZW50KTtcclxuICB9XHJcblxyXG4gIHJlc2V0U2VhcmNoID0gKCkgPT4ge1xyXG4gICAgdGhpcy5vcmdoQ2l0eSA9ICcnO1xyXG4gICAgdGhpcy5vcmdoWmlwQ29kZSA9ICcnO1xyXG4gICAgdGhpcy50ZXh0U2VhcmNoID0gJyc7XHJcbiAgICB0aGlzLm9yZ2hMZXZlbFNlYXJjaCA9IDEwMDk7XHJcbiAgICB0aGlzLmRlZmF1bHRPcmdoTGV2ZWwgPSAxMDA5O1xyXG4gICAgdGhpcy5zdGF0ZSA9IHsgaWQ6IDAsIHNob3J0Q29kZTogJycsIGRlc2M6ICcnIH07XHJcbiAgICB0aGlzLmVmZmRhdGVmaWx0ZXIgPSBmYWxzZTtcclxuICB9XHJcbiAgc2VhcmNoQ2xpY2tGbiA9IChldmVudCkgPT4ge1xyXG4gICAgc3dpdGNoIChldmVudCkge1xyXG4gICAgICBjYXNlIFNFQVJDSEVWRU5ULkRFRkFVTFRMRVZFbDpcclxuICAgICAgICAvLyB0c2xpbnQ6ZGlzYWJsZS1uZXh0LWxpbmU6IHByZWZlci1mb3Itb2ZcclxuICAgICAgICBmb3IgKGxldCBpID0gMDsgaSA8IHRoaXMub3JnaExldmVsLmxlbmd0aDsgaSsrKSB7XHJcbiAgICAgICAgICBjb25zdCBjdXJyZW50TGV2ZWwgPSB0aGlzLm9yZ2hMZXZlbFtpXS52YWx1ZTtcclxuICAgICAgICAgIGlmIChjdXJyZW50TGV2ZWwgPT09IHRoaXMuZGVmYXVsdE9yZ2hMZXZlbCkge1xyXG4gICAgICAgICAgICB0aGlzLnRyZWVSZXF1ZXN0LnBhcmFtcyA9IHRoaXMudHJlZVJlcXVlc3QucGFyYW1zLnNldCgnZGVmYXVsdGxldmVsJywgdGhpcy5vcmdoTGV2ZWxbaV0uc2hvcnRDb2RlKTtcclxuICAgICAgICAgICAgdGhpcy5yZWxvYWRUcmVlID0gdHJ1ZTtcclxuICAgICAgICAgICAgc2V0VGltZW91dCgoKSA9PiB7XHJcbiAgICAgICAgICAgICAgdGhpcy5yZWxvYWRUcmVlID0gZmFsc2U7XHJcbiAgICAgICAgICAgIH0pO1xyXG4gICAgICAgICAgICB0aGlzLnNpZGVuYXYuY2xvc2UoKTtcclxuICAgICAgICAgICAgYnJlYWs7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBjYXNlIFNFQVJDSEVWRU5ULlNQRUNJRklDQlJBTkNIOlxyXG4gICAgICAgIGlmICh0aGlzLnNlYXJjaFNwZWNpZmljQnJhbmNoKSB7XHJcbiAgICAgICAgICBpZiAodGhpcy5jdXJyZW50U2VsZWN0ZWROb2RlICE9PSB1bmRlZmluZWQgJiYgdGhpcy5jdXJyZW50U2VsZWN0ZWROb2RlLmlkID4gMCkge1xyXG4gICAgICAgICAgfSBlbHNlIHtcclxuICAgICAgICAgICAgdGhpcy5tZXNzYWdlU2VydmljZS5FcnJvcih0aGlzLnJlc291cmNlLmJyYW5jaHNlbGVjdGlvbik7XHJcbiAgICAgICAgICAgIHNldFRpbWVvdXQoKCkgPT4ge1xyXG4gICAgICAgICAgICAgIHRoaXMuc2VhcmNoU3BlY2lmaWNCcmFuY2ggPSBmYWxzZTtcclxuICAgICAgICAgICAgfSwgMCk7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBkZWZhdWx0OlxyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgdHJlZVZpZXcgPSAoKSA9PiB7XHJcbiAgICB0aGlzLmN1cnJlbnRWaWV3ID0gVmlldy5UUkVFO1xyXG4gICAgdGhpcy5kZWZhdWx0T3JnaExldmVsRGlzYWJsZWQgPSBmYWxzZTtcclxuICAgIHRoaXMuc2VhcmNoU3BlY2lmaWNCcmFuY2hEaXNhYmxlZCA9IGZhbHNlO1xyXG4gICAgbGV0IHBhcmFtcyA9IG5ldyBIdHRwUGFyYW1zKCk7XHJcbiAgICBwYXJhbXMgPSBwYXJhbXMuYXBwZW5kKCdmb3JtYXQnLCAndXgnKTtcclxuXHJcbiAgICAvLyB0c2xpbnQ6ZGlzYWJsZS1uZXh0LWxpbmU6IHByZWZlci1mb3Itb2ZcclxuICAgIGZvciAobGV0IGkgPSAwOyBpIDwgdGhpcy5vcmdoTGV2ZWwubGVuZ3RoOyBpKyspIHtcclxuICAgICAgaWYgKHRoaXMuZGVmYXVsdE9yZ2hMZXZlbCA9PT0gdGhpcy5vcmdoTGV2ZWxbaV0udmFsdWUpIHtcclxuICAgICAgICBwYXJhbXMgPSBwYXJhbXMuc2V0KCdkZWZhdWx0bGV2ZWwnLCB0aGlzLm9yZ2hMZXZlbFtpXS5zaG9ydENvZGUpO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICB9XHJcbiAgICB9XHJcblxyXG4gICAgLy8gdHNsaW50OmRpc2FibGUtbmV4dC1saW5lOiBwcmVmZXItZm9yLW9mXHJcbiAgICBmb3IgKGxldCBpID0gMDsgaSA8IHRoaXMub3JnaExldmVsLmxlbmd0aDsgaSsrKSB7XHJcbiAgICAgIGlmICh0aGlzLmFsbG93ZWRsZXZlbCA9PT0gdGhpcy5vcmdoTGV2ZWxbaV0udmFsdWUpIHtcclxuICAgICAgICBwYXJhbXMgPSBwYXJhbXMuc2V0KCdhbGxvd2VkbGV2ZWwnLCB0aGlzLm9yZ2hMZXZlbFtpXS5zaG9ydENvZGUpO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICB9XHJcbiAgICB9XHJcblxyXG4gICAgcGFyYW1zID0gcGFyYW1zLmFwcGVuZCgnaXNmcm9tbG9va3VwJywgdGhpcy5pc2Zyb21sb29rdXAudG9TdHJpbmcoKSk7XHJcbiAgICBwYXJhbXMgPSBwYXJhbXMuYXBwZW5kKCdlZmZkYXRlZmlsdGVyJywgdGhpcy5lZmZkYXRlZmlsdGVyLnRvU3RyaW5nKCkpO1xyXG5cclxuICAgIHRoaXMudHJlZVJlcXVlc3QucGFyYW1zID0gcGFyYW1zO1xyXG4gIH1cclxuXHJcbiAgZ3JpZFZpZXcgPSAoKSA9PiB7XHJcbiAgICB0aGlzLmN1cnJlbnRWaWV3ID0gVmlldy5HUklEO1xyXG4gICAgdGhpcy5kZWZhdWx0T3JnaExldmVsRGlzYWJsZWQgPSB0cnVlO1xyXG4gICAgdGhpcy5zZWFyY2hTcGVjaWZpY0JyYW5jaERpc2FibGVkID0gdHJ1ZTtcclxuICAgIGxldCBwYXJhbXMgPSBuZXcgSHR0cFBhcmFtcygpO1xyXG4gICAgcGFyYW1zID0gcGFyYW1zLnNldCgnZm9ybWF0JywgJ2xpc3QnKTtcclxuICAgIC8vIHRzbGludDpkaXNhYmxlLW5leHQtbGluZTogcHJlZmVyLWZvci1vZlxyXG4gICAgZm9yIChsZXQgaSA9IDA7IGkgPCB0aGlzLm9yZ2hMZXZlbC5sZW5ndGg7IGkrKykge1xyXG4gICAgICBpZiAodGhpcy5kZWZhdWx0T3JnaExldmVsID09PSB0aGlzLm9yZ2hMZXZlbFtpXS52YWx1ZSkge1xyXG4gICAgICAgIHBhcmFtcyA9IHBhcmFtcy5zZXQoJ2RlZmF1bHRsZXZlbCcsIHRoaXMub3JnaExldmVsW2ldLnNob3J0Q29kZSk7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIH1cclxuICAgIH1cclxuXHJcbiAgICAvLyB0c2xpbnQ6ZGlzYWJsZS1uZXh0LWxpbmU6IHByZWZlci1mb3Itb2ZcclxuICAgIGZvciAobGV0IGkgPSAwOyBpIDwgdGhpcy5vcmdoTGV2ZWwubGVuZ3RoOyBpKyspIHtcclxuICAgICAgaWYgKHRoaXMuYWxsb3dlZGxldmVsID09PSB0aGlzLm9yZ2hMZXZlbFtpXS52YWx1ZSkge1xyXG4gICAgICAgIHBhcmFtcyA9IHBhcmFtcy5zZXQoJ2FsbG93ZWRsZXZlbCcsIHRoaXMub3JnaExldmVsW2ldLnNob3J0Q29kZSk7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIH1cclxuICAgIH1cclxuXHJcbiAgICBwYXJhbXMgPSBwYXJhbXMuYXBwZW5kKCdpc2Zyb21sb29rdXAnLCB0aGlzLmlzZnJvbWxvb2t1cC50b1N0cmluZygpKTtcclxuICAgIC8vIHBhcmFtcyA9IHBhcmFtcy5hcHBlbmQoJ2VmZmRhdGVmaWx0ZXInLCB0aGlzLmVmZmRhdGVmaWx0ZXIudG9TdHJpbmcoKSk7XHJcbiAgICB0aGlzLnRyZWVSZXF1ZXN0LnBhcmFtcyA9IHBhcmFtcztcclxuICB9XHJcblxyXG4gIGdyaWRFdmVudFJlc3BvbnNlID0gKGV2KSA9PiB7XHJcbiAgICBzd2l0Y2ggKGV2LmV2ZW50dHlwZSkge1xyXG4gICAgICBjYXNlIEV2ZW50VHlwZS5DTElDSzpcclxuXHJcbiAgICAgICAgaWYgKHRoaXMuZGVmYXVsdE9yZ2hMZXZlbCA9PT0gdGhpcy5hbGxvd2VkbGV2ZWwpIHtcclxuICAgICAgICAgIHN3aXRjaCAodGhpcy5sb29rdXBUeXBlKSB7XHJcbiAgICAgICAgICAgIGNhc2UgRUxvb2t1cFR5cGUuU0lOR0xFOlxyXG4gICAgICAgICAgICAgIGNvbnN0IHRhcmdldFZhbHVlOiBDb2RlID0geyBzaG9ydENvZGU6ICcnLCBkZXNjOiAnJywgaWQ6IC0xLCB0YWJsZTogJycgfTtcclxuICAgICAgICAgICAgICBpZiAoZXYuZGF0YSAhPT0gdW5kZWZpbmVkICYmIGV2LmRhdGEuZW50aXR5aWQgPj0gMCkge1xyXG4gICAgICAgICAgICAgICAgdGFyZ2V0VmFsdWUuaWQgPSBldi5kYXRhLmVudGl0eWlkIGFzIG51bWJlcjtcclxuICAgICAgICAgICAgICAgIHRhcmdldFZhbHVlLmRlc2MgPSBldi5kYXRhLm5hbWU7XHJcbiAgICAgICAgICAgICAgICB0YXJnZXRWYWx1ZS5zaG9ydENvZGUgPSAnJztcclxuICAgICAgICAgICAgICB9XHJcbiAgICAgICAgICAgICAgdGhpcy5yZXN1bHQgPSB0YXJnZXRWYWx1ZTtcclxuICAgICAgICAgICAgICB0aGlzLmN1cnJlbnRTZWxlY3RlZE5vZGUgPSBudWxsO1xyXG4gICAgICAgICAgICAgIHRoaXMuc2hvd1NlbGVjdGVkKHRhcmdldFZhbHVlLCB0cnVlKTtcclxuICAgICAgICAgICAgICBpZiAodGhpcy5yZXN1bHQgJiYgdGhpcy5yZXN1bHQuaWQgPiAwKSB7XHJcbiAgICAgICAgICAgICAgICB0aGlzLnJlZ2lzdGVyT25DaGFuZ2VGbih0aGlzLnJlc3VsdCk7XHJcbiAgICAgICAgICAgICAgfVxyXG4gICAgICAgICAgICAgIGJyZWFrO1xyXG4gICAgICAgICAgICBkZWZhdWx0OlxyXG4gICAgICAgICAgICAgIGJyZWFrO1xyXG4gICAgICAgICAgfVxyXG5cclxuICAgICAgICAgIGlmICh0aGlzLmlzZnJvbWxvb2t1cCkgeyB0aGlzLmlzUGFuZWxPcGVuMSA9IGZhbHNlOyB9XHJcbiAgICAgICAgfSAvLyB0aGlzLnNldFJlc3VsdChldi5kYXRhKTtcclxuICAgICAgICBicmVhaztcclxuICAgICAgZGVmYXVsdDpcclxuICAgICAgICBicmVhaztcclxuICAgIH1cclxuICB9XHJcblxyXG4gIHNldERpc2FibGVkU3RhdGUoYm9vbFYpOiB2b2lkIHtcclxuICAgIHRoaXMuZGlzYWJsZWQgPSBib29sVjtcclxuICB9XHJcblxyXG4gIHNob3dTZWxlY3RlZCA9IChub2RlLCBzZWxlY3RlZCkgPT4ge1xyXG4gICAgaWYgKChub2RlLm5hbWUgIT09ICdPcmdhbml6YXRpb24gSGllcmFyY2h5JykgfHwgKG5vZGUubGFzdG5hbWUgIT09ICczMTAyMDE2X1BUMjEnKSkge1xyXG4gICAgICBpZiAodGhpcy5pc2Zyb21sb29rdXApIHtcclxuICAgICAgICBpZiAodGhpcy5hbGxvd011bHRpcGxlU2VsZWN0aW9uKSB7XHJcbiAgICAgICAgICBpZiAoc2VsZWN0ZWQpIHtcclxuICAgICAgICAgICAgdGhpcy5zZWxlY3RlZG5vZGVzID0gKHRoaXMuc2VsZWN0ZWRub2RlcyA9PT0gdW5kZWZpbmVkKSA/IFtdIDogdGhpcy5zZWxlY3RlZG5vZGVzO1xyXG4gICAgICAgICAgICAodGhpcy5zZWxlY3RlZG5vZGVzIGFzIEFycmF5PENvZGU+KS5wdXNoKG5vZGUpO1xyXG4gICAgICAgICAgfSBlbHNlIHtcclxuICAgICAgICAgICAgaWYgKHRoaXMuc2VsZWN0ZWRub2RlcyAhPT0gdW5kZWZpbmVkKSB7XHJcbiAgICAgICAgICAgICAgY29uc3QgaW5kZXggPSAodGhpcy5zZWxlY3RlZG5vZGVzIGFzIEFycmF5PENvZGU+KS5pbmRleE9mKG5vZGUpO1xyXG4gICAgICAgICAgICAgICh0aGlzLnNlbGVjdGVkbm9kZXMgYXMgQXJyYXk8Q29kZT4pLnNwbGljZShpbmRleCwgMSk7XHJcbiAgICAgICAgICAgIH1cclxuICAgICAgICAgIH1cclxuICAgICAgICB9IGVsc2Uge1xyXG4gICAgICAgICAgKHRoaXMuc2VsZWN0ZWRub2RlcyBhcyBDb2RlKSA9IG5vZGU7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcblxyXG4gICAgfVxyXG4gIH1cclxufVxyXG5cclxuZnVuY3Rpb24gZ2V0Tm9kZUxldmVsTmFtZShvcHRpb25zLCB2YWx1ZSwga2V5ID0gJ2xldmVsJykge1xyXG4gIGxldCBsZXZlbDogT3JnaEVudGl0eTtcclxuXHJcbiAgc3dpdGNoIChrZXkpIHtcclxuICAgIGNhc2UgJ2NvZGUnOlxyXG4gICAgICAvLyB0c2xpbnQ6ZGlzYWJsZS1uZXh0LWxpbmU6IHByZWZlci1mb3Itb2ZcclxuICAgICAgZm9yIChsZXQgaSA9IDA7IGkgPCBvcHRpb25zLmxlbmd0aDsgaSsrKSB7XHJcbiAgICAgICAgY29uc3Qgb3B0ID0gb3B0aW9uc1tpXTtcclxuICAgICAgICBpZiAob3B0LnNob3J0Q29kZSA9PT0gdmFsdWUpIHtcclxuICAgICAgICAgIGxldmVsID0gb3B0O1xyXG4gICAgICAgICAgYnJlYWs7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICAgIGJyZWFrO1xyXG4gICAgY2FzZSAnbGV2ZWwnOlxyXG5cclxuICAgICAgLy8gdHNsaW50OmRpc2FibGUtbmV4dC1saW5lOiBwcmVmZXItZm9yLW9mXHJcbiAgICAgIGZvciAobGV0IGkgPSAwOyBpIDwgb3B0aW9ucy5sZW5ndGg7IGkrKykge1xyXG4gICAgICAgIGNvbnN0IG9wdCA9IG9wdGlvbnNbaV07XHJcbiAgICAgICAgaWYgKG9wdC52YWx1ZSA9PT0gdmFsdWUpIHtcclxuICAgICAgICAgIGxldmVsID0gb3B0O1xyXG4gICAgICAgICAgYnJlYWs7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICBkZWZhdWx0OlxyXG4gICAgICBicmVhaztcclxuICB9XHJcbiAgcmV0dXJuIGxldmVsO1xyXG59XHJcbiJdfQ==