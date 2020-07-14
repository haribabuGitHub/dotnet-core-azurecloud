/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/lookup/orghlookup/orghlookup.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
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
        this.orghLevel = orghLevel;
        this.isPanelOpen = false;
        this.ViewType = View;
        this.currentView = View.TREE;
        this.lookupType = ELookupType.MULTI;
        this.mode = Mode.GRID;
        this.gridMode = GridMode.MODAl;
        this.action = new EventEmitter();
        this.resultChange = new EventEmitter();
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
        (value) => { });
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
            if (code && code.text) {
                return code.text;
            }
            else if (code && code.lastName) {
                return code.lastName;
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
                console.log(this.defaultOrghLevel);
                console.log(this.searchSpecificBranch);
                console.log(this.sChkFilter);
                console.log(this.orghLevelSearch);
                console.log(this.textSearch);
                console.log(this.orghCity);
                console.log(this.state);
                console.log(this.orghZipCode);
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
        this.treeView = (/**
         * @return {?}
         */
        () => {
            this.currentView = View.TREE;
        });
        this.gridView = (/**
         * @return {?}
         */
        () => {
            this.currentView = View.GRID;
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
        console.log('call user lookup');
        this.resultValue = val;
        this.resultChange.emit(this.resultValue);
        this.registerOnChangeFn(this.resultValue);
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
                template: "<assureclaims-common-baselookup [id]=\"gridId\" [lookuptype]=\"lookupType\" (lookupEvent)=\"lookupEvent($event)\"\r\n  [customtoolbar]=\"true\" [defaulttoolbar]=\"false\" [custompanel]=\"true\" [mode]=\"mode\" [label]=\"label\" [key]=\"key\"\r\n  [required]=\"required\" [(result)]=\"result\" [gridmode]=\"gridMode\" [sourcerequest]=\"treeRequest\" [overridemodal]=\"true\"\r\n  [resourcerequest]=\"resourceRequest\" [displayfn]=\"displayFn\" #appFoo>\r\n</assureclaims-common-baselookup>\r\n\r\n\r\n<dxc-dialog *ngIf=\"isPanelOpen\" isCloseVisible=\"true\" (onCloseClick)=\"isPanelOpen = !isPanelOpen\">\r\n  <div style=\"padding: 15px;\">\r\n    <div style=\"    color: #ffffff;\r\n    background-color: #175782 !important;\r\n    border-color: #175782 !important;\r\n    display: flex;\r\n    padding: 0% 1.2% 0% 1.2% !important;\">\r\n      <h4 class=\"modal-title\">{{label}}</h4>\r\n    </div>\r\n    <div class=\"mb-2\">\r\n      <assureclaims-common-button style=\"padding-right: .5rem;\" iconname=\"search\" (onclick)=\"search()\">\r\n      </assureclaims-common-button>\r\n      <assureclaims-common-button iconname=\"restore\" (onclick)=\"reset()\"></assureclaims-common-button>\r\n      <div class=\"float-md-right\">\r\n        <span class=\"mr-3 mb-2 d-inline-block float-md-left bdrRight\">\r\n          <assureclaims-common-button style=\"padding-right: .5rem;\" iconname=\"account_tree\" (onclick)=\"treeView()\">\r\n          </assureclaims-common-button>\r\n          <assureclaims-common-button style=\"padding-right: .5rem;\" iconname=\"view_module\" (onclick)=\"gridView()\">\r\n          </assureclaims-common-button>\r\n\r\n        </span>\r\n        <!-- <span class=\"mr-3 mb-2 d-inline-block float-md-left\"><a href=\"#\" class=\"mr-2 view-icon\"><span\r\n              class=\"icon-dxc-wrapper\">\r\n              <i class=\"mat-icon material-icons\" aria-hidden=\"true\"></i>\r\n            </span>\r\n          </a></span> -->\r\n      </div>\r\n    </div>\r\n    <mat-drawer-container class=\"example-container\" [hasBackdrop]=\"true\">\r\n      <mat-drawer #drawer class=\"example-sidenav sidenavwidth\" mode=\"over\" (openedChange)=\"openedChange($event)\">\r\n        <div class=\"container-fluid\">\r\n          <div class=\"row mb-4\">\r\n            <div class=\"col-12 mb-4\">\r\n              <div class=\"card\">\r\n                <div class=\"card-body\">\r\n                  <assureclaims-common-orghlookup-search *ngIf=\"currentView === ViewType.TREE\" [orghLevel]=\"orghLevel\" [(defaultOrghLevel)]=\"defaultOrghLevel\"\r\n                    [(searchSpecificBranch)]=\"searchSpecificBranch\" [(sChkFilter)]=\"sChkFilter\"\r\n                    [(orghLevelSearch)]=\"orghLevelSearch\" [(textSearch)]=\"textSearch\" [(orghCity)]=\"orghCity\"\r\n                    [(state)]=\"state\" [(orghZipCode)]=\"orghZipCode\">\r\n                  </assureclaims-common-orghlookup-search>\r\n                </div>\r\n              </div>\r\n            </div>\r\n          </div>\r\n        </div>\r\n      </mat-drawer>\r\n      <div class=\"example-sidenav-content\">\r\n        <!-- <div class=\"togglePnlColps\">\r\n          <div class=\"toggleSliderBtn\"><span (click)=\"drawer.toggle()\" title=\"Collapse\" class=\"toggleBtnBox ng-binding\"\r\n              role=\"button\" tabindex=\"0\">&lt;</span></div>\r\n        </div> -->\r\n        <assureclaims-common-org-tree [treerequest]=\"treeRequest\" [allowmultipleselection]=\"allowMultipleSelection\"\r\n          (action)=\"actionChange($event)\" [topnode]=\"topNode\" [(result)]=\"result\"></assureclaims-common-org-tree>\r\n      </div>\r\n    </mat-drawer-container>\r\n\r\n  </div>\r\n\r\n</dxc-dialog>\r\n",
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
    OrghlookupComponent.prototype.orghLevel;
    /** @type {?} */
    OrghlookupComponent.prototype.isPanelOpen;
    /** @type {?} */
    OrghlookupComponent.prototype.ViewType;
    /** @type {?} */
    OrghlookupComponent.prototype.currentView;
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
    OrghlookupComponent.prototype.resultValue;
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
    OrghlookupComponent.prototype.treeView;
    /** @type {?} */
    OrghlookupComponent.prototype.gridView;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoib3JnaGxvb2t1cC5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9hc3N1cmVjbGFpbXMtY29tbW9uLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvbG9va3VwL29yZ2hsb29rdXAvb3JnaGxvb2t1cC5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFJQSxPQUFPLEVBQXdCLGlCQUFpQixFQUFFLE1BQU0sZ0JBQWdCLENBQUM7QUFDekUsT0FBTyxFQUFFLGFBQWEsRUFBRSxNQUFNLHVCQUF1QixDQUFDO0FBQ3RELE9BQU8sRUFBWSxPQUFPLEVBQVcsTUFBTSwrQ0FBK0MsQ0FBQztBQUUzRixPQUFPLEVBQUUsU0FBUyxFQUFVLEtBQUssRUFBRSxVQUFVLEVBQUUsTUFBTSxFQUFFLFlBQVksRUFBRSxTQUFTLEVBQWlCLE1BQU0sZUFBZSxDQUFDO0FBQ3JILE9BQU8sRUFBRSxXQUFXLEVBQUUsSUFBSSxFQUFFLFFBQVEsRUFBc0IsTUFBTSwrQkFBK0IsQ0FBQztBQUNoRyxPQUFPLEVBQUUsVUFBVSxFQUFFLE1BQU0sbUJBQW1CLENBQUM7O0FBRS9DLE1BQUssSUFBSTtJQUNQLElBQUksR0FBQTtJQUNKLElBQUksR0FBQTtFQUNMOzs7O01BRUssU0FBUyxHQUFHO0lBQ2hCO1FBQ0UsU0FBUyxFQUFFLEdBQUc7UUFDZCxLQUFLLEVBQUUsUUFBUTtRQUNmLEtBQUssRUFBRSxJQUFJO0tBQ1o7SUFDRDtRQUNFLFNBQVMsRUFBRSxJQUFJO1FBQ2YsS0FBSyxFQUFFLFNBQVM7UUFDaEIsS0FBSyxFQUFFLElBQUk7S0FDWjtJQUNEO1FBQ0UsU0FBUyxFQUFFLEdBQUc7UUFDZCxLQUFLLEVBQUUsV0FBVztRQUNsQixLQUFLLEVBQUUsSUFBSTtLQUNaO0lBQ0Q7UUFDRSxTQUFTLEVBQUUsR0FBRztRQUNkLEtBQUssRUFBRSxRQUFRO1FBQ2YsS0FBSyxFQUFFLElBQUk7S0FDWjtJQUNEO1FBQ0UsU0FBUyxFQUFFLEdBQUc7UUFDZCxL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Q3RCLCtDQUEyQjs7SUFDM0IscUNBQW9COztJQUNwQiwwQ0FBeUI7O0lBQ3pCLCtDQUFxQjs7SUFDckIsbURBQTZCOztJQUM3Qix5Q0FBbUI7O0lBQ25CLDhDQUFvQjs7SUFDcEIseUNBQWdCOztJQUNoQix1Q0FBYzs7SUFDZCxvQ0FBYzs7SUFDZCwwQ0FBaUI7O0lBRWpCLGlEQUFvQzs7SUFDcEMsZ0RBQThCOztJQVU5QixvQ0FFQzs7SUFFRCwwQ0FNQzs7SUFFRCwyQ0FHQzs7SUFrQkQsd0NBUUM7O0lBRUQscUNBYUM7O0lBRUQsMkNBZUM7O0lBQ0QsdUNBRUM7O0lBQ0QsdUNBRUMiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBDb25maWd1cmF0aW9uc2V0dXBTZXJ2aWNlIH0gZnJvbSAnLi8uLi8uLi8uLi9zZXJ2aWNlcy9zdGFydHVwL2NvbmZpZ3VyYXRpb25zZXR1cC5zZXJ2aWNlJztcclxuaW1wb3J0IHsgYmFzZUNvZGVzUGF0aCwgU2VydmljZVJlcXVlc3QgfSBmcm9tICcuLy4uLy4uLy4uL3NlcnZpY2UtcmVzb3VyY2UuY29uc3RhbnQnO1xyXG5pbXBvcnQgeyBIdHRwUGFyYW1zIH0gZnJvbSAnQGFuZ3VsYXIvY29tbW9uL2h0dHAnO1xyXG5pbXBvcnQgeyBJQ29kZXMgfSBmcm9tICcuLy4uLy4uLy4uL21vZGVscy9sb29rdXAvbG9va3VwLm1vZGVsJztcclxuaW1wb3J0IHsgQ29udHJvbFZhbHVlQWNjZXNzb3IsIE5HX1ZBTFVFX0FDQ0VTU09SIH0gZnJvbSAnQGFuZ3VsYXIvZm9ybXMnO1xyXG5pbXBvcnQgeyBCYXNlQ29tcG9uZW50IH0gZnJvbSAnLi8uLi8uLi9iYXNlY29tcG9uZW50JztcclxuaW1wb3J0IHsgSVJlcXVlc3QsIEVBY3Rpb24sIEVNZXRob2QgfSBmcm9tICcuLy4uLy4uLy4uL21vZGVscy9zdGFydHVwL2NvbmZpZ3VyYXRpb24ubW9kZWwnO1xyXG5pbXBvcnQgeyBUcmVlTm9kZSB9IGZyb20gJy4vLi4vLi4vdHJlZS90cmVlLmludGVyZmFjZSc7XHJcbmltcG9ydCB7IENvbXBvbmVudCwgT25Jbml0LCBJbnB1dCwgZm9yd2FyZFJlZiwgT3V0cHV0LCBFdmVudEVtaXR0ZXIsIFZpZXdDaGlsZCwgQWZ0ZXJWaWV3SW5pdCB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBFTG9va3VwVHlwZSwgTW9kZSwgR3JpZE1vZGUsIEVVc2VyTG9va3VwT3B0aW9ucyB9IGZyb20gJy4uLy4uLy4uL21vZGVscy9sb29rdXAvbG9va3VwJztcclxuaW1wb3J0IHsgTWF0U2lkZW5hdiB9IGZyb20gJ0Bhbmd1bGFyL21hdGVyaWFsJztcclxuXHJcbmVudW0gVmlldyB7XHJcbiAgR1JJRCxcclxuICBUUkVFXHJcbn1cclxuXHJcbmNvbnN0IG9yZ2hMZXZlbCA9IFtcclxuICB7XHJcbiAgICBzaG9ydENvZGU6ICdDJyxcclxuICAgIGxhYmVsOiAnQ2xpZW50JyxcclxuICAgIHZhbHVlOiAxMDA1XHJcbiAgfSxcclxuICB7XHJcbiAgICBzaG9ydENvZGU6ICdDTycsXHJcbiAgICBsYWJlbDogJ0NvbXBhbnknLFxyXG4gICAgdmFsdWU6IDEwMDZcclxuICB9LFxyXG4gIHtcclxuICAgIHNob3J0Q29kZTogJ08nLFxyXG4gICAgbGFiZWw6ICdPcGVyYXRpb24nLFxyXG4gICAgdmFsdWU6IDEwMDdcclxuICB9LFxyXG4gIHtcclxuICAgIHNob3J0Q29kZTogJ1InLFxyXG4gICAgbGFiZWw6ICdSZWdpb24nLFxyXG4gICAgdmFsdWU6IDEwMDhcclxuICB9LFxyXG4gIHtcclxuICAgIHNob3J0Q29kZTogJ0QnLFxyXG4gICAgbGFiZWw6ICdEaXZpc2lvbicsXHJcbiAgICB2YWx1ZTogMTAwOVxyXG4gIH0sXHJcbiAge1xyXG4gICAgc2hvcnRDb2RlOiAnTCcsXHJcbiAgICBsYWJlbDogJ0xvY2F0aW9uJyxcclxuICAgIHZhbHVlOiAxMDEwXHJcbiAgfSxcclxuICB7XHJcbiAgICBzaG9ydENvZGU6ICdGJyxcclxuICAgIGxhYmVsOiAnRmFjaWxpdHknLFxyXG4gICAgdmFsdWU6IDEwMTFcclxuICB9LFxyXG4gIHtcclxuICAgIHNob3J0Q29kZTogJ0RUJyxcclxuICAgIGxhYmVsOiAnRGVwYXJ0bWVudCcsXHJcbiAgICB2YWx1ZTogMTAxMlxyXG4gIH1cclxuXTtcclxuXHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogJ2Fzc3VyZWNsYWltcy1jb21tb24tb3JnaGxvb2t1cCcsXHJcbiAgdGVtcGxhdGVVcmw6ICcuL29yZ2hsb29rdXAuY29tcG9uZW50Lmh0bWwnLFxyXG4gIHN0eWxlVXJsczogWycuL29yZ2hsb29rdXAuY29tcG9uZW50LnNjc3MnXSxcclxuICBwcm92aWRlcnM6IFt7XHJcbiAgICBwcm92aWRlOiBOR19WQUxVRV9BQ0NFU1NPUixcclxuICAgIHVzZUV4aXN0aW5nOiBmb3J3YXJkUmVmKCgpID0+IE9yZ2hsb29rdXBDb21wb25lbnQpLFxyXG4gICAgbXVsdGk6IHRydWVcclxuICB9XVxyXG59KVxyXG5leHBvcnQgY2xhc3MgT3JnaGxvb2t1cENvbXBvbmVudCBleHRlbmRzIEJhc2VDb21wb25lbnQgaW1wbGVtZW50cyBDb250cm9sVmFsdWVBY2Nlc3NvciB7XHJcbiAgQElucHV0KCd0cmVlcmVxdWVzdCcpIHRyZWVSZXF1ZXN0OiBJUmVxdWVzdDtcclxuICBASW5wdXQoJ3RvcG5vZGUnKSB0b3BOb2RlID0gbmV3IEFycmF5PFRyZWVOb2RlPigpO1xyXG4gIEBJbnB1dCgpIGxhYmVsID0gJ09yZ2ggTG9va3VwIFRleHQnO1xyXG4gIEBJbnB1dCgnYWxsb3dtdWx0aXBsZXNlbGVjdGlvbicpIGFsbG93TXVsdGlwbGVTZWxlY3Rpb24gPSBmYWxzZTtcclxuICBAVmlld0NoaWxkKCdkcmF3ZXInLCB7IHN0YXRpYzogZmFsc2UgfSkgc2lkZW5hdjogTWF0U2lkZW5hdjtcclxuICBvcmdoTGV2ZWwgPSBvcmdoTGV2ZWw7XHJcbiAgaXNQYW5lbE9wZW4gPSBmYWxzZTtcclxuICBWaWV3VHlwZSA9IFZpZXc7XHJcbiAgY3VycmVudFZpZXcgPSBWaWV3LlRSRUU7XHJcbiAgQElucHV0KCdpZCcpIGlkOiBzdHJpbmc7XHJcbiAgQElucHV0KCdsb29rdXB0eXBlJykgbG9va3VwVHlwZTogRUxvb2t1cFR5cGUgPSBFTG9va3VwVHlwZS5NVUxUSTtcclxuICBASW5wdXQoJ21vZGUnKSBtb2RlOiBNb2RlID0gTW9kZS5HUklEO1xyXG4gIEBJbnB1dCgnZ3JpZG1vZGUnKSBncmlkTW9kZTogR3JpZE1vZGUgPSBHcmlkTW9kZS5NT0RBbDtcclxuICBASW5wdXQoJ2tleScpIGtleTogc3RyaW5nO1xyXG4gIEBJbnB1dCgnaXNyZXF1aXJlZCcpIHJlcXVpcmVkOiBib29sZWFuO1xyXG4gIEBJbnB1dCgncmVzb3VyY2VyZXF1ZXN0JykgcmVzb3VyY2VSZXF1ZXN0OiBJUmVxdWVzdDtcclxuXHJcbiAgQE91dHB1dCgpIGFjdGlvbiA9IG5ldyBFdmVudEVtaXR0ZXI8RUFjdGlvbj4oKTtcclxuXHJcbiAgQElucHV0KCdkaXNhYmxlZCcpIGRpc2FibGVkOiBmYWxzZTtcclxuXHJcbiAgQE91dHB1dCgpXHJcbiAgcmVzdWx0Q2hhbmdlOiBFdmVudEVtaXR0ZXI8VHJlZU5vZGUgfCBBcnJheTxUcmVlTm9kZT4+ID0gbmV3IEV2ZW50RW1pdHRlcjxUcmVlTm9kZSB8IEFycmF5PFRyZWVOb2RlPj4oKTtcclxuXHJcblxyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IHJlc3VsdCgpIHtcclxuICAgIHJldHVybiB0aGlzLnJlc3VsdFZhbHVlO1xyXG4gIH1cclxuXHJcbiAgc2V0IHJlc3VsdCh2YWwpIHtcclxuICAgIGNvbnNvbGUubG9nKCdjYWxsIHVzZXIgbG9va3VwJyk7XHJcbiAgICB0aGlzLnJlc3VsdFZhbHVlID0gdmFsO1xyXG4gICAgdGhpcy5yZXN1bHRDaGFuZ2UuZW1pdCh0aGlzLnJlc3VsdFZhbHVlKTtcclxuICAgIHRoaXMucmVnaXN0ZXJPbkNoYW5nZUZuKHRoaXMucmVzdWx0VmFsdWUpO1xyXG4gIH1cclxuXHJcblxyXG5cclxuICByZXN1bHRWYWx1ZTtcclxuICBzZWxlY3RlZEluZGV4OiBudW1iZXIgPSAwO1xyXG4gIGFsbG93TXlVc2VyczogYm9vbGVhbiA9IGZhbHNlO1xyXG4gIGFsbG93VXNlcnM6IGJvb2xlYW4gPSBmYWxzZTtcclxuICBhbGxvd0dyb3VwczogYm9vbGVhbiA9IGZhbHNlO1xyXG4gIGdyaWRSZXF1ZXN0OiBJUmVxdWVzdDtcclxuICBncmlkU3RhdGVSZXF1ZXN0OiBJUmVxdWVzdDtcclxuICBncmlkSWQ6IHN0cmluZyA9ICcnO1xyXG4gIHJvd0lkZW50aXR5OiBzdHJpbmcgPSAnJztcclxuICBkZWZhdWx0T3JnaExldmVsID0gODtcclxuICBzZWFyY2hTcGVjaWZpY0JyYW5jaCA9IGZhbHNlO1xyXG4gIHNDaGtGaWx0ZXIgPSBmYWxzZTtcclxuICBvcmdoTGV2ZWxTZWFyY2ggPSAxO1xyXG4gIHRleHRTZWFyY2ggPSAnJztcclxuICBvcmdoQ2l0eSA9ICcnO1xyXG4gIHN0YXRlOiBJQ29kZXM7XHJcbiAgb3JnaFppcENvZGUgPSAnJztcclxuXHJcbiAgcmVnaXN0ZXJPbkNoYW5nZUZuID0gKHZhbHVlKSA9PiB7IH07XHJcbiAgcmVnaXN0ZXJPblRvdWNoRm4gPSAoKSA9PiB7IH07XHJcblxyXG5cclxuICBjb25zdHJ1Y3RvcigpIHtcclxuICAgIHN1cGVyKCk7XHJcblxyXG4gIH1cclxuXHJcbiAgbmdPbkluaXQoKSB7XHJcbiAgfVxyXG4gIHJlc2V0ID0gKCkgPT4ge1xyXG5cclxuICB9XHJcblxyXG4gIGxvb2t1cEV2ZW50ID0gKHZhbHVlKSA9PiB7XHJcbiAgICBjb25zb2xlLmxvZygnbG9va3VwIGV2ZW50Jyk7XHJcbiAgICBjb25zb2xlLmxvZyh2YWx1ZSk7XHJcbiAgICBpZiAodmFsdWUgPT09IEVBY3Rpb24uUEFORUxPUEVOKSB7XHJcbiAgICAgIHRoaXMuaXNQYW5lbE9wZW4gPSB0cnVlO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgb3BlbmVkQ2hhbmdlID0gKGV2ZW50KSA9PiB7XHJcbiAgICBkZWJ1Z2dlcjtcclxuXHJcbiAgfVxyXG5cclxuICB3cml0ZVZhbHVlKHZhbDogYW55KTogdm9pZCB7XHJcbiAgICBpZiAodmFsKSB7XHJcbiAgICAgIHRoaXMucmVzdWx0VmFsdWUgPSB2YWw7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLnJlc3VsdFZhbHVlID0gdGhpcy5sb29rdXBUeXBlID09PSBFTG9va3VwVHlwZS5NVUxUSSA/IFtdIDoge307XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICByZWdpc3Rlck9uQ2hhbmdlKGZuOiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMucmVnaXN0ZXJPbkNoYW5nZUZuID0gZm47XHJcbiAgfVxyXG5cclxuICByZWdpc3Rlck9uVG91Y2hlZChmbjogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLnJlZ2lzdGVyT25Ub3VjaEZuID0gZm47XHJcbiAgfVxyXG5cclxuICBkaXNwbGF5Rm4gPSAoY29kZTogVHJlZU5vZGUpID0+IHtcclxuICAgIGlmIChjb2RlICYmIGNvZGUudGV4dCkge1xyXG4gICAgICByZXR1cm4gY29kZS50ZXh0O1xyXG4gICAgfSBlbHNlIGlmIChjb2RlICYmIGNvZGUubGFzdE5hbWUpIHtcclxuICAgICAgcmV0dXJuIGNvZGUubGFzdE5hbWU7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICByZXR1cm4gJyc7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBzZWFyY2ggPSAoKSA9PiB7XHJcbiAgICBpZiAodGhpcy5zaWRlbmF2Lm9wZW5lZCkge1xyXG4gICAgICBjb25zb2xlLmxvZyh0aGlzLmRlZmF1bHRPcmdoTGV2ZWwpO1xyXG4gICAgICBjb25zb2xlLmxvZyh0aGlzLnNlYXJjaFNwZWNpZmljQnJhbmNoKTtcclxuICAgICAgY29uc29sZS5sb2codGhpcy5zQ2hrRmlsdGVyKTtcclxuICAgICAgY29uc29sZS5sb2codGhpcy5vcmdoTGV2ZWxTZWFyY2gpO1xyXG4gICAgICBjb25zb2xlLmxvZyh0aGlzLnRleHRTZWFyY2gpO1xyXG4gICAgICBjb25zb2xlLmxvZyh0aGlzLm9yZ2hDaXR5KTtcclxuICAgICAgY29uc29sZS5sb2codGhpcy5zdGF0ZSk7XHJcbiAgICAgIGNvbnNvbGUubG9nKHRoaXMub3JnaFppcENvZGUpO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy5zaWRlbmF2Lm9wZW4oKTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIGFjdGlvbkNoYW5nZSA9IChldmVudDogRUFjdGlvbikgPT4ge1xyXG4gICAgc3dpdGNoIChldmVudCkge1xyXG4gICAgICBjYXNlIEVBY3Rpb24uU0VMRUNUOlxyXG4gICAgICAgIGlmICh0aGlzLnJlc3VsdCAmJiB0aGlzLnJlc3VsdC5pZCA+IDApIHtcclxuICAgICAgICAgIHRoaXMuaXNQYW5lbE9wZW4gPSBmYWxzZTtcclxuICAgICAgICAgIHRoaXMucmVnaXN0ZXJPbkNoYW5nZUZuKHRoaXMucmVzdWx0KTtcclxuICAgICAgICB9XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGNhc2UgRUFjdGlvbi5SRU1PVkU6XHJcbiAgICAgICAgdGhpcy5yZWdpc3Rlck9uQ2hhbmdlRm4odGhpcy5yZXN1bHQpO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBkZWZhdWx0OlxyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgfVxyXG4gICAgdGhpcy5hY3Rpb24uZW1pdChldmVudCk7XHJcbiAgfVxyXG4gIHRyZWVWaWV3ID0gKCkgPT4ge1xyXG4gICAgdGhpcy5jdXJyZW50VmlldyA9IFZpZXcuVFJFRTtcclxuICB9XHJcbiAgZ3JpZFZpZXcgPSAoKSA9PiB7XHJcbiAgICB0aGlzLmN1cnJlbnRWaWV3ID0gVmlldy5HUklEO1xyXG4gIH1cclxufVxyXG4iXX0=