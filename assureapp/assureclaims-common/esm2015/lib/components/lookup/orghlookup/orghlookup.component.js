/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/lookup/orghlookup/orghlookup.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { EventType } from './../../../models/grid/grid.model';
import { NG_VALUE_ACCESSOR } from '@angular/forms';
import { BaseComponent } from './../../basecomponent';
import { EAction } from './../../../models/startup/configuration.model';
import { Component, Input, forwardRef, Output, EventEmitter, ViewChild } from '@angular/core';
import { ELookupType, Mode, GridMode } from '../../../models/lookup/lookup';
import { MatSidenav } from '@angular/material';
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
    constructor() {
        super();
        this.topNode = new Array();
        this.label = 'Orgh Lookup Text';
        this.allowMultipleSelection = false;
        this.lookupType = ELookupType.SINGLE;
        this.mode = Mode.GRID;
        this.gridMode = GridMode.MODAl;
        this.action = new EventEmitter();
        this.resultChange = new EventEmitter();
        this.treeresultChange = new EventEmitter();
        this.reloadTree = false;
        this.orghLevel = orghLevel;
        this.isPanelOpen = false;
        this.ViewType = View;
        this.currentView = View.TREE;
        this.selectedIndex = 0;
        this.allowMyUsers = false;
        this.allowUsers = false;
        this.allowGroups = false;
        this.gridId = '';
        this.rowIdentity = '';
        this.defaultOrghLevel = 8;
        this.searchSpecificBranch = false;
        this.sChkFilter = false;
        this.orghLevelSearch = 1;
        this.textSearch = '';
        this.orghCity = '';
        this.orghZipCode = '';
        this.registerOnChangeFn = (/**
         * @param {?} value
         * @return {?}
         */
        (value) => { this.result = value; });
        this.registerOnTouchFn = (/**
         * @return {?}
         */
        () => { });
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
            console.log('lookup event');
            console.log(value);
            if (value === EAction.PANELOPEN) {
                this.isPanelOpen = true;
            }
        });
        this.openedChange = (/**
         * @param {?} event
         * @return {?}
         */
        (event) => {
            debugger;
        });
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
        this.search = (/**
         * @return {?}
         */
        () => {
            if (this.sidenav.opened) {
                this.treeRequest.params.append('defaultlevel', this.searchSpecificBranch.toString());
                this.treeRequest.params.append('format', 'tree');
                this.treeRequest.params.append('effdatefilter', this.sChkFilter.toString());
                this.treeRequest.params.append('level', this.orghLevelSearch.toString());
                this.treeRequest.params.append('city', this.orghCity);
                this.treeRequest.params.append('zip', this.orghZipCode);
                this.treeRequest.params.append('searchlookup', this.textSearch);
                this.treeRequest.params.append('state', this.state.id.toString());
                this.reloadTree = true;
                console.log(this.searchSpecificBranch);
                // console.log(this.sChkFilter);
                // console.log(this.orghLevelSearch);
                // console.log(this.textSearch);
                // console.log(this.orghCity);
                // console.log(this.state);
                // console.log(this.orghZipCode);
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
                    if (this.result && this.result.id > 0) {
                        this.isPanelOpen = false;
                        this.registerOnChangeFn(this.result);
                    }
                    break;
                case EAction.REMOVE:
                    this.registerOnChangeFn(this.result);
                    break;
                default:
                    break;
            }
            this.action.emit(event);
        });
        this.searchClickFn = (/**
         * @param {?} event
         * @return {?}
         */
        (event) => {
            switch (event) {
                case 0:
                    this.orghLevel.forEach((/**
                     * @param {?} level
                     * @return {?}
                     */
                    (level) => {
                        if (level.value === this.defaultOrghLevel) {
                            this.treeRequest.params.append('defaultlevel', level.shortCode);
                            this.reloadTree = true;
                        }
                    }));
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
            this.treeRequest.params.append('format', 'tree');
        });
        this.gridView = (/**
         * @return {?}
         */
        () => {
            this.currentView = View.GRID;
            this.treeRequest.params.append('format', 'grid');
        });
        this.gridEventResponse = (/**
         * @param {?} ev
         * @return {?}
         */
        (ev) => {
            switch (ev.eventtype) {
                case EventType.CLICK:
                    // this.setResult(ev.data);
                    break;
                default:
                    break;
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
        this.treeResultValue = val;
        switch (this.lookupType) {
            case ELookupType.SINGLE:
                /** @type {?} */
                let targetValue = { shortCode: '', desc: '', id: -1, table: '' };
                targetValue.id = val.id;
                targetValue.desc = val.lastName;
                targetValue.shortCode = val.code;
                this.result = targetValue;
                break;
            default:
                break;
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
        console.log('call user lookup');
        this.resultValue = val;
        this.resultChange.emit(this.resultValue);
        // this.registerOnChangeFn(this.resultValue);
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
}
OrghlookupComponent.decorators = [
    { type: Component, args: [{
                selector: 'assureclaims-common-orghlookup',
                template: "<assureclaims-common-baselookup [id]=\"gridId\" [lookuptype]=\"lookupType\" (lookupEvent)=\"lookupEvent($event)\"\r\n  [customtoolbar]=\"true\" [defaulttoolbar]=\"false\" [custompanel]=\"true\" [mode]=\"mode\" [label]=\"label\" [key]=\"key\"\r\n  [required]=\"required\" [(result)]=\"result\" [gridmode]=\"gridMode\" [sourcerequest]=\"treeRequest\" [overridemodal]=\"true\"\r\n  [resourcerequest]=\"resourceRequest\" [displayfn]=\"displayFn\" #appFoo>\r\n</assureclaims-common-baselookup>\r\n\r\n\r\n<dxc-dialog *ngIf=\"isPanelOpen\" isCloseVisible=\"true\" (onCloseClick)=\"isPanelOpen = !isPanelOpen\">\r\n  <div style=\"padding: 15px;\">\r\n    <div style=\"    color: #ffffff;\r\n    background-color: #175782 !important;\r\n    border-color: #175782 !important;\r\n    display: flex;\r\n    padding: 0% 1.2% 0% 1.2% !important;\">\r\n      <h4 class=\"modal-title\">{{label}}</h4>\r\n    </div>\r\n    <div class=\"mb-2\">\r\n      <assureclaims-common-button style=\"padding-right: .5rem;\" iconname=\"search\" (onclick)=\"search()\">\r\n      </assureclaims-common-button>\r\n      <assureclaims-common-button iconname=\"restore\" (onclick)=\"reset()\"></assureclaims-common-button>\r\n      <div class=\"float-md-right\">\r\n        <span class=\"mr-3 mb-2 d-inline-block float-md-left bdrRight\">\r\n          <assureclaims-common-button style=\"padding-right: .5rem;\" iconname=\"account_tree\" (onclick)=\"treeView()\">\r\n          </assureclaims-common-button>\r\n          <assureclaims-common-button style=\"padding-right: .5rem;\" iconname=\"view_module\" (onclick)=\"gridView()\">\r\n          </assureclaims-common-button>\r\n\r\n        </span>\r\n        <!-- <span class=\"mr-3 mb-2 d-inline-block float-md-left\"><a href=\"#\" class=\"mr-2 view-icon\"><span\r\n              class=\"icon-dxc-wrapper\">\r\n              <i class=\"mat-icon material-icons\" aria-hidden=\"true\"></i>\r\n            </span>\r\n          </a></span> -->\r\n      </div>\r\n    </div>\r\n    <mat-drawer-container class=\"example-container\" [hasBackdrop]=\"true\">\r\n      <mat-drawer #drawer class=\"example-sidenav sidenavwidth\" mode=\"over\" (openedChange)=\"openedChange($event)\">\r\n        <div class=\"container-fluid\">\r\n          <div class=\"row mb-4\">\r\n            <div class=\"col-12 mb-4\">\r\n              <div class=\"card\">\r\n                <div class=\"card-body\">\r\n                  <assureclaims-common-orghlookup-search [orghLevel]=\"orghLevel\" [(defaultOrghLevel)]=\"defaultOrghLevel\"\r\n                    [(searchSpecificBranch)]=\"searchSpecificBranch\" [(sChkFilter)]=\"sChkFilter\"\r\n                    [(orghLevelSearch)]=\"orghLevelSearch\" [(textSearch)]=\"textSearch\" [(orghCity)]=\"orghCity\"\r\n                    [(state)]=\"state\" [(orghZipCode)]=\"orghZipCode\" (searchClick)=\"searchClickFn($event)\">\r\n                  </assureclaims-common-orghlookup-search>\r\n                </div>\r\n              </div>\r\n            </div>\r\n          </div>\r\n        </div>\r\n      </mat-drawer>\r\n      <div class=\"example-sidenav-content\">\r\n        <!-- <div class=\"togglePnlColps\">\r\n          <div class=\"toggleSliderBtn\"><span (click)=\"drawer.toggle()\" title=\"Collapse\" class=\"toggleBtnBox ng-binding\"\r\n              role=\"button\" tabindex=\"0\">&lt;</span></div>\r\n        </div> -->\r\n        <assureclaims-common-org-tree *ngIf=\"currentView === ViewType.TREE\" [treerequest]=\"treeRequest\"\r\n          [allowmultipleselection]=\"allowMultipleSelection\" (action)=\"actionChange($event)\" [topnode]=\"topNode\"\r\n          [(result)]=\"treeresult\" [reload]=\"reloadTree\"></assureclaims-common-org-tree>\r\n        <assureclaims-common-grid *ngIf=\"currentView === ViewType.GRID\" [gridid]=\"id\" [paging]=\"true\"\r\n          [resource]=\"resourceRequest\" (gridEvent)=\"gridEventResponse($event)\"\r\n          allowrowselection=\"false\"\r\n          rowselection=\"0\"\r\n          [gridrequest]=\"treeRequest\" [gridstaterequest]=\"gridStateRequest\" serversidefilter=\"false\">\r\n        </assureclaims-common-grid>\r\n      </div>\r\n    </mat-drawer-container>\r\n\r\n  </div>\r\n\r\n</dxc-dialog>\r\n",
                providers: [{
                        provide: NG_VALUE_ACCESSOR,
                        useExisting: forwardRef((/**
                         * @return {?}
                         */
                        () => OrghlookupComponent)),
                        multi: true
                    }],
                styles: [".toggleSliderBtn{height:75px;width:15px;color:#000;box-shadow:0 1px 1px 1px #bebebe;margin-top:50%;background:#fff;background:-webkit-gradient(linear,left top,right top,from(white),to(#f2f2f2));background:linear-gradient(to right,#fff 0,#f2f2f2 100%);border:1px solid #bebebe;border-left:0;border-top-right-radius:30px;border-bottom-right-radius:30px}.toggleBtnBox{cursor:pointer;display:inline-block;height:100%;padding:22px 0;width:100%;text-align:center;font-weight:bolder;font-family:cursive;font-size:20px}.togglePnlColps{width:1.2%;float:left;padding-top:calc(50vh - 84px)}.sidenavwidth{width:100%!important;height:45vh}::ng-deep.dialogContainer{overflow:unset;max-width:100%;min-width:1200px!important;min-height:72px;box-shadow:rgba(0,0,0,.2) 0 1px 3px;padding:0;display:-webkit-box;display:flex;max-height:calc(100% - 96px);-webkit-box-orient:vertical;-webkit-box-direction:normal;flex-direction:column;position:relative;overflow-y:auto;border-radius:4px;color:rgba(0,0,0,.87);-webkit-transition:box-shadow .3s cubic-bezier(.4,0,.2,1);transition:box-shadow .3s cubic-bezier(.4,0,.2,1);background-color:var(--white)}dxc-select ::ng-deep{width:unset!important}#org-container{font-family:Arial;height:420px;border:2px dashed #aaa;border-radius:5px;overflow:auto;text-align:center}.node1{position:relative;right:10px}.node2{position:relative;right:4px}.orgchart{box-sizing:border-box;display:inline-block;min-height:202px;min-width:202px;-webkit-touch-callout:none;-webkit-user-select:none;-moz-user-select:none;-ms-user-select:none;user-select:none;background:#fff;border:1px dashed transparent;padding:0 6%}.orgchart>table:first-child{margin:20px auto}.orgchart table{border-spacing:0;border-collapse:separate}.orgchart td{text-align:center;vertical-align:top;padding:0}.orgchart .lines .downLine{border:1px dotted #005488;margin:0 auto;height:20px;width:2px;float:none}.orgchart .lines .rightLine{border-right:1px dotted #005488;float:none;border-radius:0}.orgchart .lines:nth-child(3) td{box-sizing:border-box;height:20px}.orgchart .lines .leftLine{border-left:1px dotted #005488;float:none;border-radius:0}.orgchart .lines .topLine{border-top:2px dotted #005488}.bdrRight{border-right:1px solid #005488}.orgchart .node .edge{font-size:15px;position:absolute;color:#776d6d;cursor:default;-webkit-transition:.2s;transition:.2s}.orgchart .node .verticalEdge{width:calc(100% - 10px);width:-moz-calc(100% - 10px);left:5px}.orgchart .node .bottomEdge{bottom:-4px}.search-popup{color:#333;border-radius:0 0 .3rem .3rem;box-shadow:0 .2rem .4rem .2rem rgba(0,0,0,.19);width:100%;position:absolute;left:0;top:50px;background:#fff;z-index:999;display:none;padding-left:50px!important;padding-right:50px!important}.search-popup .search-wrapper{max-width:1100px;margin:auto;position:relative;height:90px}.search-popup .search-heading{font-family:HelveticaNeue,Helvetica Neue,Helvetica,Arial,Lucida Grande,sans-serif;font-weight:700;font-size:20px;color:#333}.search-popup .search-header{display:none;-webkit-box-pack:center;justify-content:center;position:relative}.ek-global-navigation *{margin:0;padding:0}.search-popup .search-container{width:100%;box-sizing:border-box;padding-left:120px;padding-top:15px;display:-webkit-box;display:flex;-webkit-box-orient:horizontal;-webkit-box-direction:normal;flex-direction:row;line-height:normal}.search-popup .search-box{-webkit-box-flex:8.3;flex:8.3;position:relative;margin-right:16px}.search-popup .search-box__input{background:#fff;border:1px solid #666;border-radius:3px;width:100%;box-sizing:border-box;font-size:20px;color:#333;outline:0;box-shadow:inset 4px 4px 0 0 #f2f2f2;padding:25px 30px 10px 20px}.search-popup .search-box__label{font-family:HelveticaNeue,Helvetica Neue,Helvetica,Arial,Lucida Grande,sans-serif;font-weight:200;font-size:16px;color:#333;position:absolute;top:20px;left:20px}.search-popup .search-button{-webkit-box-flex:1.5;flex:1.5}.search-popup .search-button-input{font-family:HelveticaNeue,Helvetica Neue,Helvetica,Arial,Lucida Grande,sans-serif;background:#015488;border-radius:3px;padding:22px;width:100%;box-sizing:border-box;border:0;font-weight:700;font-size:14px;color:#fff}.search-popup .search-close-btn{position:absolute;top:30px;text-align:center;box-sizing:border-box;cursor:pointer;right:10px}@media only screen and (min-width:1023px){.ek-global-navigation__secondarymenu>ul>li a.search-selector-list-item-link{padding-bottom:15px;margin:auto 3px}}.search-popup .search-close-btn a{font-size:10px;text-decoration:none;padding:10px;opacity:1;color:#000;cursor:pointer}.ek-global-navigation__secondarymenu ul li a{font-family:HelveticaNeue,Helvetica Neue,Helvetica,Arial,Lucida Grande,sans-serif;color:#fff;text-decoration:none;padding:20px 10px;font-weight:700;font-size:14px;text-transform:uppercase;text-align:center;display:-webkit-box;display:flex;line-height:normal;height:100%;box-sizing:border-box;-webkit-box-align:center;align-items:center;position:relative}.search-popup .search-close-btn a>span{font-family:HelveticaNeue-Light,Helvetica Neue Light,Helvetica Neue,Helvetica,Arial,Lucida Grande,sans-serif;font-weight:200}.ek-global-navigation .sr-only{position:absolute;width:1px;height:1px;padding:0;margin:-1px;overflow:hidden;clip:rect(0,0,0,0);border:0}"]
            }] }
];
/** @nocollapse */
OrghlookupComponent.ctorParameters = () => [];
OrghlookupComponent.propDecorators = {
    treeRequest: [{ type: Input, args: ['treerequest',] }],
    topNode: [{ type: Input, args: ['topnode',] }],
    label: [{ type: Input }],
    allowMultipleSelection: [{ type: Input, args: ['allowmultipleselection',] }],
    sidenav: [{ type: ViewChild, args: ['drawer', { static: false },] }],
    id: [{ type: Input, args: ['id',] }],
    lookupType: [{ type: Input, args: ['lookuptype',] }],
    mode: [{ type: Input, args: ['mode',] }],
    gridMode: [{ type: Input, args: ['gridmode',] }],
    key: [{ type: Input, args: ['key',] }],
    required: [{ type: Input, args: ['isrequired',] }],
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
    OrghlookupComponent.prototype.allowMultipleSelection;
    /** @type {?} */
    OrghlookupComponent.prototype.sidenav;
    /** @type {?} */
    OrghlookupComponent.prototype.id;
    /** @type {?} */
    OrghlookupComponent.prototype.lookupType;
    /** @type {?} */
    OrghlookupComponent.prototype.mode;
    /** @type {?} */
    OrghlookupComponent.prototype.gridMode;
    /** @type {?} */
    OrghlookupComponent.prototype.key;
    /** @type {?} */
    OrghlookupComponent.prototype.required;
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
    OrghlookupComponent.prototype.reloadTree;
    /** @type {?} */
    OrghlookupComponent.prototype.orghLevel;
    /** @type {?} */
    OrghlookupComponent.prototype.isPanelOpen;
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
    OrghlookupComponent.prototype.allowMyUsers;
    /** @type {?} */
    OrghlookupComponent.prototype.allowUsers;
    /** @type {?} */
    OrghlookupComponent.prototype.allowGroups;
    /** @type {?} */
    OrghlookupComponent.prototype.gridRequest;
    /** @type {?} */
    OrghlookupComponent.prototype.gridStateRequest;
    /** @type {?} */
    OrghlookupComponent.prototype.gridId;
    /** @type {?} */
    OrghlookupComponent.prototype.rowIdentity;
    /** @type {?} */
    OrghlookupComponent.prototype.defaultOrghLevel;
    /** @type {?} */
    OrghlookupComponent.prototype.searchSpecificBranch;
    /** @type {?} */
    OrghlookupComponent.prototype.sChkFilter;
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
    OrghlookupComponent.prototype.registerOnChangeFn;
    /** @type {?} */
    OrghlookupComponent.prototype.registerOnTouchFn;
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
    OrghlookupComponent.prototype.searchClickFn;
    /** @type {?} */
    OrghlookupComponent.prototype.treeView;
    /** @type {?} */
    OrghlookupComponent.prototype.gridView;
    /** @type {?} */
    OrghlookupComponent.prototype.gridEventResponse;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoib3JnaGxvb2t1cC5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9hc3N1cmVjbGFpbXMtY29tbW9uLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvbG9va3VwL29yZ2hsb29rdXAvb3JnaGxvb2t1cC5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUsU0FBUyxFQUFFLE1BQU0sbUNBQW1DLENBQUM7QUFLOUQsT0FBTyxFQUF3QixpQkFBaUIsRUFBRSxNQUFNLGdCQUFnQixDQUFDO0FBQ3pFLE9BQU8sRUFBRSxhQUFhLEVBQUUsTUFBTSx1QkFBdUIsQ0FBQztBQUN0RCxPQUFPLEVBQVksT0FBTyxFQUFXLE1BQU0sK0NBQStDLENBQUM7QUFFM0YsT0FBTyxFQUFFLFNBQVMsRUFBVSxLQUFLLEVBQUUsVUFBVSxFQUFFLE1BQU0sRUFBRSxZQUFZLEVBQUUsU0FBUyxFQUFpQixNQUFNLGVBQWUsQ0FBQztBQUNySCxPQUFPLEVBQUUsV0FBVyxFQUFFLElBQUksRUFBRSxRQUFRLEVBQTRCLE1BQU0sK0JBQStCLENBQUM7QUFDdEcsT0FBTyxFQUFFLFVBQVUsRUFBRSxNQUFNLG1CQUFtQixDQUFDOztBQUUvQyxNQUFLLElBQUk7SUFDUCxJQUFJLEdBQUE7SUFDSixJQUFJLEdBQUE7RUFDTDs7OztNQUVLLFNBQVMsR0FBRztJQUNoQjtRQUNFLFNBQVMsRUFBRSxHQUFHO1FBQ2QsS0FBSyxFQUFFLFFBQVE7UUFDZixLQUFLLEVBQUUsSUFBSTtLQUNaO0lBQ0Q7UUFDRSxTQUFTLEVBQUUsSUFBSTtRQUNmLEtBQUssRUFBRSxTQUFTO1FBQ2hCLEtBQUssRUFBRSxJQUFJO0tBQ1o7SUFDRDtRQUNFLFNBQVMsRUFBRSxHQUFHO1FBQ2QsS0FBSyxFQUFFLFdBQVc7UUFDbEIsS0FBSyxFQUFFLElBQUk7S0FDWjtJQUNEO1FBQ0UsU0FBUyxFQUFFLEdBQUc7UUFDZCxLQUFLLEVBQUUsUUFBUTtRQUNmLEtBQUssRUFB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QUE2Qjs7SUFDN0IsMENBQXNCOztJQUN0QiwrQ0FBMkI7O0lBQzNCLHFDQUFvQjs7SUFDcEIsMENBQXlCOztJQUN6QiwrQ0FBcUI7O0lBQ3JCLG1EQUE2Qjs7SUFDN0IseUNBQW1COztJQUNuQiw4Q0FBb0I7O0lBQ3BCLHlDQUFnQjs7SUFDaEIsdUNBQWM7O0lBQ2Qsb0NBQWM7O0lBQ2QsMENBQWlCOztJQUVqQixpREFBeUQ7O0lBQ3pELGdEQUE4Qjs7SUFVOUIsb0NBRUM7O0lBRUQsMENBTUM7O0lBRUQsMkNBR0M7O0lBa0JELHdDQU1DOztJQUVELHFDQXNCQzs7SUFFRCwyQ0FlQzs7SUFFRCw0Q0FjQzs7SUFDRCx1Q0FHQzs7SUFDRCx1Q0FHQzs7SUFFRCxnREFRQyIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IEV2ZW50VHlwZSB9IGZyb20gJy4vLi4vLi4vLi4vbW9kZWxzL2dyaWQvZ3JpZC5tb2RlbCc7XHJcbmltcG9ydCB7IENvbmZpZ3VyYXRpb25zZXR1cFNlcnZpY2UgfSBmcm9tICcuLy4uLy4uLy4uL3NlcnZpY2VzL3N0YXJ0dXAvY29uZmlndXJhdGlvbnNldHVwLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBiYXNlQ29kZXNQYXRoLCBTZXJ2aWNlUmVxdWVzdCB9IGZyb20gJy4vLi4vLi4vLi4vc2VydmljZS1yZXNvdXJjZS5jb25zdGFudCc7XHJcbmltcG9ydCB7IEh0dHBQYXJhbXMgfSBmcm9tICdAYW5ndWxhci9jb21tb24vaHR0cCc7XHJcbmltcG9ydCB7IElDb2RlcyB9IGZyb20gJy4vLi4vLi4vLi4vbW9kZWxzL2xvb2t1cC9sb29rdXAubW9kZWwnO1xyXG5pbXBvcnQgeyBDb250cm9sVmFsdWVBY2Nlc3NvciwgTkdfVkFMVUVfQUNDRVNTT1IgfSBmcm9tICdAYW5ndWxhci9mb3Jtcyc7XHJcbmltcG9ydCB7IEJhc2VDb21wb25lbnQgfSBmcm9tICcuLy4uLy4uL2Jhc2Vjb21wb25lbnQnO1xyXG5pbXBvcnQgeyBJUmVxdWVzdCwgRUFjdGlvbiwgRU1ldGhvZCB9IGZyb20gJy4vLi4vLi4vLi4vbW9kZWxzL3N0YXJ0dXAvY29uZmlndXJhdGlvbi5tb2RlbCc7XHJcbmltcG9ydCB7IFRyZWVOb2RlIH0gZnJvbSAnLi8uLi8uLi90cmVlL3RyZWUuaW50ZXJmYWNlJztcclxuaW1wb3J0IHsgQ29tcG9uZW50LCBPbkluaXQsIElucHV0LCBmb3J3YXJkUmVmLCBPdXRwdXQsIEV2ZW50RW1pdHRlciwgVmlld0NoaWxkLCBBZnRlclZpZXdJbml0IH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IEVMb29rdXBUeXBlLCBNb2RlLCBHcmlkTW9kZSwgRVVzZXJMb29rdXBPcHRpb25zLCBDb2RlIH0gZnJvbSAnLi4vLi4vLi4vbW9kZWxzL2xvb2t1cC9sb29rdXAnO1xyXG5pbXBvcnQgeyBNYXRTaWRlbmF2IH0gZnJvbSAnQGFuZ3VsYXIvbWF0ZXJpYWwnO1xyXG5cclxuZW51bSBWaWV3IHtcclxuICBHUklELFxyXG4gIFRSRUVcclxufVxyXG5cclxuY29uc3Qgb3JnaExldmVsID0gW1xyXG4gIHtcclxuICAgIHNob3J0Q29kZTogJ0MnLFxyXG4gICAgbGFiZWw6ICdDbGllbnQnLFxyXG4gICAgdmFsdWU6IDEwMDVcclxuICB9LFxyXG4gIHtcclxuICAgIHNob3J0Q29kZTogJ0NPJyxcclxuICAgIGxhYmVsOiAnQ29tcGFueScsXHJcbiAgICB2YWx1ZTogMTAwNlxyXG4gIH0sXHJcbiAge1xyXG4gICAgc2hvcnRDb2RlOiAnTycsXHJcbiAgICBsYWJlbDogJ09wZXJhdGlvbicsXHJcbiAgICB2YWx1ZTogMTAwN1xyXG4gIH0sXHJcbiAge1xyXG4gICAgc2hvcnRDb2RlOiAnUicsXHJcbiAgICBsYWJlbDogJ1JlZ2lvbicsXHJcbiAgICB2YWx1ZTogMTAwOFxyXG4gIH0sXHJcbiAge1xyXG4gICAgc2hvcnRDb2RlOiAnRCcsXHJcbiAgICBsYWJlbDogJ0RpdmlzaW9uJyxcclxuICAgIHZhbHVlOiAxMDA5XHJcbiAgfSxcclxuICB7XHJcbiAgICBzaG9ydENvZGU6ICdMJyxcclxuICAgIGxhYmVsOiAnTG9jYXRpb24nLFxyXG4gICAgdmFsdWU6IDEwMTBcclxuICB9LFxyXG4gIHtcclxuICAgIHNob3J0Q29kZTogJ0YnLFxyXG4gICAgbGFiZWw6ICdGYWNpbGl0eScsXHJcbiAgICB2YWx1ZTogMTAxMVxyXG4gIH0sXHJcbiAge1xyXG4gICAgc2hvcnRDb2RlOiAnRFQnLFxyXG4gICAgbGFiZWw6ICdEZXBhcnRtZW50JyxcclxuICAgIHZhbHVlOiAxMDEyXHJcbiAgfVxyXG5dO1xyXG5cclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiAnYXNzdXJlY2xhaW1zLWNvbW1vbi1vcmdobG9va3VwJyxcclxuICB0ZW1wbGF0ZVVybDogJy4vb3JnaGxvb2t1cC5jb21wb25lbnQuaHRtbCcsXHJcbiAgc3R5bGVVcmxzOiBbJy4vb3JnaGxvb2t1cC5jb21wb25lbnQuc2NzcyddLFxyXG4gIHByb3ZpZGVyczogW3tcclxuICAgIHByb3ZpZGU6IE5HX1ZBTFVFX0FDQ0VTU09SLFxyXG4gICAgdXNlRXhpc3Rpbmc6IGZvcndhcmRSZWYoKCkgPT4gT3JnaGxvb2t1cENvbXBvbmVudCksXHJcbiAgICBtdWx0aTogdHJ1ZVxyXG4gIH1dXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBPcmdobG9va3VwQ29tcG9uZW50IGV4dGVuZHMgQmFzZUNvbXBvbmVudCBpbXBsZW1lbnRzIENvbnRyb2xWYWx1ZUFjY2Vzc29yIHtcclxuXHJcblxyXG4gIEBJbnB1dCgndHJlZXJlcXVlc3QnKSB0cmVlUmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgQElucHV0KCd0b3Bub2RlJykgdG9wTm9kZSA9IG5ldyBBcnJheTxUcmVlTm9kZT4oKTtcclxuICBASW5wdXQoKSBsYWJlbCA9ICdPcmdoIExvb2t1cCBUZXh0JztcclxuICBASW5wdXQoJ2FsbG93bXVsdGlwbGVzZWxlY3Rpb24nKSBhbGxvd011bHRpcGxlU2VsZWN0aW9uID0gZmFsc2U7XHJcbiAgQFZpZXdDaGlsZCgnZHJhd2VyJywgeyBzdGF0aWM6IGZhbHNlIH0pIHNpZGVuYXY6IE1hdFNpZGVuYXY7XHJcbiAgQElucHV0KCdpZCcpIGlkOiBzdHJpbmc7XHJcbiAgQElucHV0KCdsb29rdXB0eXBlJykgbG9va3VwVHlwZTogRUxvb2t1cFR5cGUgPSBFTG9va3VwVHlwZS5TSU5HTEU7XHJcbiAgQElucHV0KCdtb2RlJykgbW9kZTogTW9kZSA9IE1vZGUuR1JJRDtcclxuICBASW5wdXQoJ2dyaWRtb2RlJykgZ3JpZE1vZGU6IEdyaWRNb2RlID0gR3JpZE1vZGUuTU9EQWw7XHJcbiAgQElucHV0KCdrZXknKSBrZXk6IHN0cmluZztcclxuICBASW5wdXQoJ2lzcmVxdWlyZWQnKSByZXF1aXJlZDogYm9vbGVhbjtcclxuICBASW5wdXQoJ3Jlc291cmNlcmVxdWVzdCcpIHJlc291cmNlUmVxdWVzdDogSVJlcXVlc3Q7XHJcblxyXG4gIEBPdXRwdXQoKSBhY3Rpb24gPSBuZXcgRXZlbnRFbWl0dGVyPEVBY3Rpb24+KCk7XHJcblxyXG4gIEBJbnB1dCgnZGlzYWJsZWQnKSBkaXNhYmxlZDogZmFsc2U7XHJcblxyXG4gIEBPdXRwdXQoKVxyXG4gIHJlc3VsdENoYW5nZTogRXZlbnRFbWl0dGVyPENvZGUgfCBBcnJheTxDb2RlPj4gPSBuZXcgRXZlbnRFbWl0dGVyPENvZGUgfCBBcnJheTxDb2RlPj4oKTtcclxuXHJcbiAgQE91dHB1dCgpXHJcbiAgdHJlZXJlc3VsdENoYW5nZTogRXZlbnRFbWl0dGVyPFRyZWVOb2RlIHwgQXJyYXk8VHJlZU5vZGU+PiA9IG5ldyBFdmVudEVtaXR0ZXI8VHJlZU5vZGUgfCBBcnJheTxUcmVlTm9kZT4+KCk7XHJcblxyXG5cclxuICBASW5wdXQoKVxyXG4gIGdldCB0cmVlcmVzdWx0KCkge1xyXG4gICAgcmV0dXJuIHRoaXMudHJlZVJlc3VsdFZhbHVlO1xyXG4gIH1cclxuXHJcbiAgc2V0IHRyZWVyZXN1bHQodmFsOiBUcmVlTm9kZSkge1xyXG4gICAgdGhpcy50cmVlUmVzdWx0VmFsdWUgPSB2YWw7XHJcbiAgICBzd2l0Y2ggKHRoaXMubG9va3VwVHlwZSkge1xyXG4gICAgICBjYXNlIEVMb29rdXBUeXBlLlNJTkdMRTpcclxuICAgICAgICBsZXQgdGFyZ2V0VmFsdWU6IENvZGUgPSB7IHNob3J0Q29kZTogJycsIGRlc2M6ICcnLCBpZDogLTEsIHRhYmxlOiAnJyB9O1xyXG4gICAgICAgIHRhcmdldFZhbHVlLmlkID0gdmFsLmlkO1xyXG4gICAgICAgIHRhcmdldFZhbHVlLmRlc2MgPSB2YWwubGFzdE5hbWU7XHJcbiAgICAgICAgdGFyZ2V0VmFsdWUuc2hvcnRDb2RlID0gdmFsLmNvZGU7XHJcbiAgICAgICAgdGhpcy5yZXN1bHQgPSB0YXJnZXRWYWx1ZTtcclxuICAgICAgICBicmVhaztcclxuICAgICAgZGVmYXVsdDpcclxuICAgICAgICBicmVhaztcclxuICAgIH1cclxuICB9XHJcblxyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IHJlc3VsdCgpIHtcclxuICAgIHJldHVybiB0aGlzLnJlc3VsdFZhbHVlO1xyXG4gIH1cclxuXHJcbiAgc2V0IHJlc3VsdCh2YWwpIHtcclxuICAgIGNvbnNvbGUubG9nKCdjYWxsIHVzZXIgbG9va3VwJyk7XHJcbiAgICB0aGlzLnJlc3VsdFZhbHVlID0gdmFsO1xyXG4gICAgdGhpcy5yZXN1bHRDaGFuZ2UuZW1pdCh0aGlzLnJlc3VsdFZhbHVlKTtcclxuICAgIC8vIHRoaXMucmVnaXN0ZXJPbkNoYW5nZUZuKHRoaXMucmVzdWx0VmFsdWUpO1xyXG4gIH1cclxuXHJcbiAgcmVsb2FkVHJlZSA9IGZhbHNlO1xyXG4gIG9yZ2hMZXZlbCA9IG9yZ2hMZXZlbDtcclxuICBpc1BhbmVsT3BlbiA9IGZhbHNlO1xyXG4gIFZpZXdUeXBlID0gVmlldztcclxuICBjdXJyZW50VmlldyA9IFZpZXcuVFJFRTtcclxuICByZXN1bHRWYWx1ZTtcclxuICB0cmVlUmVzdWx0VmFsdWU7XHJcbiAgc2VsZWN0ZWRJbmRleDogbnVtYmVyID0gMDtcclxuICBhbGxvd015VXNlcnM6IGJvb2xlYW4gPSBmYWxzZTtcclxuICBhbGxvd1VzZXJzOiBib29sZWFuID0gZmFsc2U7XHJcbiAgYWxsb3dHcm91cHM6IGJvb2xlYW4gPSBmYWxzZTtcclxuICBncmlkUmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgZ3JpZFN0YXRlUmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgZ3JpZElkOiBzdHJpbmcgPSAnJztcclxuICByb3dJZGVudGl0eTogc3RyaW5nID0gJyc7XHJcbiAgZGVmYXVsdE9yZ2hMZXZlbCA9IDg7XHJcbiAgc2VhcmNoU3BlY2lmaWNCcmFuY2ggPSBmYWxzZTtcclxuICBzQ2hrRmlsdGVyID0gZmFsc2U7XHJcbiAgb3JnaExldmVsU2VhcmNoID0gMTtcclxuICB0ZXh0U2VhcmNoID0gJyc7XHJcbiAgb3JnaENpdHkgPSAnJztcclxuICBzdGF0ZTogSUNvZGVzO1xyXG4gIG9yZ2haaXBDb2RlID0gJyc7XHJcblxyXG4gIHJlZ2lzdGVyT25DaGFuZ2VGbiA9ICh2YWx1ZSkgPT4geyB0aGlzLnJlc3VsdCA9IHZhbHVlOyB9O1xyXG4gIHJlZ2lzdGVyT25Ub3VjaEZuID0gKCkgPT4geyB9O1xyXG5cclxuXHJcbiAgY29uc3RydWN0b3IoKSB7XHJcbiAgICBzdXBlcigpO1xyXG5cclxuICB9XHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gIH1cclxuICByZXNldCA9ICgpID0+IHtcclxuXHJcbiAgfVxyXG5cclxuICBsb29rdXBFdmVudCA9ICh2YWx1ZSkgPT4ge1xyXG4gICAgY29uc29sZS5sb2coJ2xvb2t1cCBldmVudCcpO1xyXG4gICAgY29uc29sZS5sb2codmFsdWUpO1xyXG4gICAgaWYgKHZhbHVlID09PSBFQWN0aW9uLlBBTkVMT1BFTikge1xyXG4gICAgICB0aGlzLmlzUGFuZWxPcGVuID0gdHJ1ZTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIG9wZW5lZENoYW5nZSA9IChldmVudCkgPT4ge1xyXG4gICAgZGVidWdnZXI7XHJcblxyXG4gIH1cclxuXHJcbiAgd3JpdGVWYWx1ZSh2YWw6IGFueSk6IHZvaWQge1xyXG4gICAgaWYgKHZhbCkge1xyXG4gICAgICB0aGlzLnJlc3VsdFZhbHVlID0gdmFsO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy5yZXN1bHRWYWx1ZSA9IHRoaXMubG9va3VwVHlwZSA9PT0gRUxvb2t1cFR5cGUuTVVMVEkgPyBbXSA6IHt9O1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgcmVnaXN0ZXJPbkNoYW5nZShmbjogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLnJlZ2lzdGVyT25DaGFuZ2VGbiA9IGZuO1xyXG4gIH1cclxuXHJcbiAgcmVnaXN0ZXJPblRvdWNoZWQoZm46IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5yZWdpc3Rlck9uVG91Y2hGbiA9IGZuO1xyXG4gIH1cclxuXHJcbiAgZGlzcGxheUZuID0gKGNvZGU6IElDb2RlcykgPT4ge1xyXG4gICAgaWYgKGNvZGUgJiYgKGNvZGUuc2hvcnRDb2RlIHx8IGNvZGUuZGVzYykpIHtcclxuICAgICAgcmV0dXJuIGNvZGUuc2hvcnRDb2RlICsgJyAnICsgY29kZS5kZXNjO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgcmV0dXJuICcnO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgc2VhcmNoID0gKCkgPT4ge1xyXG4gICAgaWYgKHRoaXMuc2lkZW5hdi5vcGVuZWQpIHtcclxuICAgICAgdGhpcy50cmVlUmVxdWVzdC5wYXJhbXMuYXBwZW5kKCdkZWZhdWx0bGV2ZWwnLCAgdGhpcy5zZWFyY2hTcGVjaWZpY0JyYW5jaC50b1N0cmluZygpKTtcclxuICAgICAgdGhpcy50cmVlUmVxdWVzdC5wYXJhbXMuYXBwZW5kKCdmb3JtYXQnLCAndHJlZScpO1xyXG4gICAgICB0aGlzLnRyZWVSZXF1ZXN0LnBhcmFtcy5hcHBlbmQoJ2VmZmRhdGVmaWx0ZXInLCB0aGlzLnNDaGtGaWx0ZXIudG9TdHJpbmcoKSk7XHJcbiAgICAgIHRoaXMudHJlZVJlcXVlc3QucGFyYW1zLmFwcGVuZCgnbGV2ZWwnLCB0aGlzLm9yZ2hMZXZlbFNlYXJjaC50b1N0cmluZygpKTtcclxuICAgICAgdGhpcy50cmVlUmVxdWVzdC5wYXJhbXMuYXBwZW5kKCdjaXR5JywgdGhpcy5vcmdoQ2l0eSk7XHJcbiAgICAgIHRoaXMudHJlZVJlcXVlc3QucGFyYW1zLmFwcGVuZCgnemlwJywgdGhpcy5vcmdoWmlwQ29kZSk7XHJcblxyXG4gICAgICB0aGlzLnRyZWVSZXF1ZXN0LnBhcmFtcy5hcHBlbmQoJ3NlYXJjaGxvb2t1cCcsIHRoaXMudGV4dFNlYXJjaCk7XHJcbiAgICAgIHRoaXMudHJlZVJlcXVlc3QucGFyYW1zLmFwcGVuZCgnc3RhdGUnLCB0aGlzLnN0YXRlLmlkLnRvU3RyaW5nKCkpO1xyXG4gICAgICB0aGlzLnJlbG9hZFRyZWUgPSB0cnVlO1xyXG4gICAgICBjb25zb2xlLmxvZyh0aGlzLnNlYXJjaFNwZWNpZmljQnJhbmNoKTtcclxuICAgICAgLy8gY29uc29sZS5sb2codGhpcy5zQ2hrRmlsdGVyKTtcclxuICAgICAgLy8gY29uc29sZS5sb2codGhpcy5vcmdoTGV2ZWxTZWFyY2gpO1xyXG4gICAgICAvLyBjb25zb2xlLmxvZyh0aGlzLnRleHRTZWFyY2gpO1xyXG4gICAgICAvLyBjb25zb2xlLmxvZyh0aGlzLm9yZ2hDaXR5KTtcclxuICAgICAgLy8gY29uc29sZS5sb2codGhpcy5zdGF0ZSk7XHJcbiAgICAgIC8vIGNvbnNvbGUubG9nKHRoaXMub3JnaFppcENvZGUpO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy5zaWRlbmF2Lm9wZW4oKTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIGFjdGlvbkNoYW5nZSA9IChldmVudDogRUFjdGlvbikgPT4ge1xyXG4gICAgc3dpdGNoIChldmVudCkge1xyXG4gICAgICBjYXNlIEVBY3Rpb24uU0VMRUNUOlxyXG4gICAgICAgIGlmICh0aGlzLnJlc3VsdCAmJiB0aGlzLnJlc3VsdC5pZCA+IDApIHtcclxuICAgICAgICAgIHRoaXMuaXNQYW5lbE9wZW4gPSBmYWxzZTtcclxuICAgICAgICAgIHRoaXMucmVnaXN0ZXJPbkNoYW5nZUZuKHRoaXMucmVzdWx0KTtcclxuICAgICAgICB9XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGNhc2UgRUFjdGlvbi5SRU1PVkU6XHJcbiAgICAgICAgdGhpcy5yZWdpc3Rlck9uQ2hhbmdlRm4odGhpcy5yZXN1bHQpO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBkZWZhdWx0OlxyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgfVxyXG4gICAgdGhpcy5hY3Rpb24uZW1pdChldmVudCk7XHJcbiAgfVxyXG5cclxuICBzZWFyY2hDbGlja0ZuID0gKGV2ZW50KSA9PiB7XHJcbiAgICBzd2l0Y2ggKGV2ZW50KSB7XHJcbiAgICAgIGNhc2UgMDpcclxuICAgICAgICB0aGlzLm9yZ2hMZXZlbC5mb3JFYWNoKChsZXZlbCkgPT4ge1xyXG4gICAgICAgICAgaWYgKGxldmVsLnZhbHVlID09PSB0aGlzLmRlZmF1bHRPcmdoTGV2ZWwpIHtcclxuICAgICAgICAgICAgdGhpcy50cmVlUmVxdWVzdC5wYXJhbXMuYXBwZW5kKCdkZWZhdWx0bGV2ZWwnLCBsZXZlbC5zaG9ydENvZGUpO1xyXG4gICAgICAgICAgICB0aGlzLnJlbG9hZFRyZWUgPSB0cnVlO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH0pO1xyXG4gICAgICAgIGJyZWFrO1xyXG5cclxuICAgICAgZGVmYXVsdDpcclxuICAgICAgICBicmVhaztcclxuICAgIH1cclxuICB9XHJcbiAgdHJlZVZpZXcgPSAoKSA9PiB7XHJcbiAgICB0aGlzLmN1cnJlbnRWaWV3ID0gVmlldy5UUkVFO1xyXG4gICAgdGhpcy50cmVlUmVxdWVzdC5wYXJhbXMuYXBwZW5kKCdmb3JtYXQnLCAndHJlZScpO1xyXG4gIH1cclxuICBncmlkVmlldyA9ICgpID0+IHtcclxuICAgIHRoaXMuY3VycmVudFZpZXcgPSBWaWV3LkdSSUQ7XHJcbiAgICB0aGlzLnRyZWVSZXF1ZXN0LnBhcmFtcy5hcHBlbmQoJ2Zvcm1hdCcsICdncmlkJyk7XHJcbiAgfVxyXG5cclxuICBncmlkRXZlbnRSZXNwb25zZSA9IChldikgPT4ge1xyXG4gICAgc3dpdGNoIChldi5ldmVudHR5cGUpIHtcclxuICAgICAgY2FzZSBFdmVudFR5cGUuQ0xJQ0s6XHJcbiAgICAgICAgLy8gdGhpcy5zZXRSZXN1bHQoZXYuZGF0YSk7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGRlZmF1bHQ6XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICB9XHJcbiAgfVxyXG59XHJcbiJdfQ==