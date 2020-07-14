/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/lookup/orghlookup/orghlookup.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import * as tslib_1 from "tslib";
import { NG_VALUE_ACCESSOR } from '@angular/forms';
import { BaseComponent } from './../../basecomponent';
import { EAction } from './../../../models/startup/configuration.model';
import { Component, Input, forwardRef, Output, EventEmitter, ViewChild } from '@angular/core';
import { ELookupType, Mode, GridMode } from '../../../models/lookup/lookup';
import { MatSidenav } from '@angular/material';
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
    function OrghlookupComponent() {
        var _this = _super.call(this) || this;
        _this.topNode = new Array();
        _this.label = 'Orgh Lookup Text';
        _this.allowMultipleSelection = false;
        _this.lookupType = ELookupType.SINGLE;
        _this.mode = Mode.GRID;
        _this.gridMode = GridMode.MODAl;
        _this.action = new EventEmitter();
        _this.resultChange = new EventEmitter();
        _this.treeresultChange = new EventEmitter();
        _this.orghLevel = orghLevel;
        _this.isPanelOpen = false;
        _this.ViewType = View;
        _this.currentView = View.TREE;
        _this.selectedIndex = 0;
        _this.allowMyUsers = false;
        _this.allowUsers = false;
        _this.allowGroups = false;
        _this.gridId = '';
        _this.rowIdentity = '';
        _this.defaultOrghLevel = 8;
        _this.searchSpecificBranch = false;
        _this.sChkFilter = false;
        _this.orghLevelSearch = 1;
        _this.textSearch = '';
        _this.orghCity = '';
        _this.orghZipCode = '';
        _this.registerOnChangeFn = (/**
         * @param {?} value
         * @return {?}
         */
        function (value) { _this.result = value; });
        _this.registerOnTouchFn = (/**
         * @return {?}
         */
        function () { });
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
            console.log('lookup event');
            console.log(value);
            if (value === EAction.PANELOPEN) {
                _this.isPanelOpen = true;
            }
        });
        _this.openedChange = (/**
         * @param {?} event
         * @return {?}
         */
        function (event) {
            debugger;
        });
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
        _this.search = (/**
         * @return {?}
         */
        function () {
            if (_this.sidenav.opened) {
                console.log(_this.defaultOrghLevel);
                console.log(_this.searchSpecificBranch);
                console.log(_this.sChkFilter);
                console.log(_this.orghLevelSearch);
                console.log(_this.textSearch);
                console.log(_this.orghCity);
                console.log(_this.state);
                console.log(_this.orghZipCode);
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
                    if (_this.result && _this.result.id > 0) {
                        _this.isPanelOpen = false;
                        _this.registerOnChangeFn(_this.result);
                    }
                    break;
                case EAction.REMOVE:
                    _this.registerOnChangeFn(_this.result);
                    break;
                default:
                    break;
            }
            _this.action.emit(event);
        });
        _this.treeView = (/**
         * @return {?}
         */
        function () {
            _this.currentView = View.TREE;
        });
        _this.gridView = (/**
         * @return {?}
         */
        function () {
            _this.currentView = View.GRID;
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
            this.treeResultValue = val;
            switch (this.lookupType) {
                case ELookupType.SINGLE:
                    /** @type {?} */
                    var targetValue = { shortCode: '', desc: '', id: -1, table: '' };
                    targetValue.id = val.id;
                    targetValue.desc = val.lastName;
                    targetValue.shortCode = val.code;
                    this.result = targetValue;
                    break;
                default:
                    break;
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
            console.log('call user lookup');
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
    OrghlookupComponent.prototype.ngOnInit = /**
     * @return {?}
     */
    function () {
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
    OrghlookupComponent.decorators = [
        { type: Component, args: [{
                    selector: 'assureclaims-common-orghlookup',
                    template: "<assureclaims-common-baselookup [id]=\"gridId\" [lookuptype]=\"lookupType\"\r\n(lookupEvent)=\"lookupEvent($event)\"\r\n  [customtoolbar]=\"true\" [defaulttoolbar]=\"false\" [custompanel]=\"true\"\r\n   [mode]=\"mode\" [label]=\"label\" [key]=\"key\"\r\n  [required]=\"required\" [(result)]=\"result\" [gridmode]=\"gridMode\"\r\n  [sourcerequest]=\"treeRequest\" [overridemodal]=\"true\"\r\n  [resourcerequest]=\"resourceRequest\" [displayfn]=\"displayFn\" #appFoo>\r\n</assureclaims-common-baselookup>\r\n\r\n\r\n<dxc-dialog *ngIf=\"isPanelOpen\" isCloseVisible=\"true\" (onCloseClick)=\"isPanelOpen = !isPanelOpen\">\r\n  <div style=\"padding: 15px;\">\r\n    <div style=\"    color: #ffffff;\r\n    background-color: #175782 !important;\r\n    border-color: #175782 !important;\r\n    display: flex;\r\n    padding: 0% 1.2% 0% 1.2% !important;\">\r\n      <h4 class=\"modal-title\">{{label}}</h4>\r\n    </div>\r\n    <div class=\"mb-2\">\r\n      <assureclaims-common-button style=\"padding-right: .5rem;\" iconname=\"search\" (onclick)=\"search()\">\r\n      </assureclaims-common-button>\r\n      <assureclaims-common-button iconname=\"restore\" (onclick)=\"reset()\"></assureclaims-common-button>\r\n      <div class=\"float-md-right\">\r\n        <span class=\"mr-3 mb-2 d-inline-block float-md-left bdrRight\">\r\n          <assureclaims-common-button style=\"padding-right: .5rem;\" iconname=\"account_tree\" (onclick)=\"treeView()\">\r\n          </assureclaims-common-button>\r\n          <assureclaims-common-button style=\"padding-right: .5rem;\" iconname=\"view_module\" (onclick)=\"gridView()\">\r\n          </assureclaims-common-button>\r\n\r\n        </span>\r\n        <!-- <span class=\"mr-3 mb-2 d-inline-block float-md-left\"><a href=\"#\" class=\"mr-2 view-icon\"><span\r\n              class=\"icon-dxc-wrapper\">\r\n              <i class=\"mat-icon material-icons\" aria-hidden=\"true\"></i>\r\n            </span>\r\n          </a></span> -->\r\n      </div>\r\n    </div>\r\n    <mat-drawer-container class=\"example-container\" [hasBackdrop]=\"true\">\r\n      <mat-drawer #drawer class=\"example-sidenav sidenavwidth\" mode=\"over\" (openedChange)=\"openedChange($event)\">\r\n        <div class=\"container-fluid\">\r\n          <div class=\"row mb-4\">\r\n            <div class=\"col-12 mb-4\">\r\n              <div class=\"card\">\r\n                <div class=\"card-body\">\r\n                  <assureclaims-common-orghlookup-search *ngIf=\"currentView === ViewType.TREE\" [orghLevel]=\"orghLevel\" [(defaultOrghLevel)]=\"defaultOrghLevel\"\r\n                    [(searchSpecificBranch)]=\"searchSpecificBranch\" [(sChkFilter)]=\"sChkFilter\"\r\n                    [(orghLevelSearch)]=\"orghLevelSearch\" [(textSearch)]=\"textSearch\" [(orghCity)]=\"orghCity\"\r\n                    [(state)]=\"state\" [(orghZipCode)]=\"orghZipCode\">\r\n                  </assureclaims-common-orghlookup-search>\r\n                </div>\r\n              </div>\r\n            </div>\r\n          </div>\r\n        </div>\r\n      </mat-drawer>\r\n      <div class=\"example-sidenav-content\">\r\n        <!-- <div class=\"togglePnlColps\">\r\n          <div class=\"toggleSliderBtn\"><span (click)=\"drawer.toggle()\" title=\"Collapse\" class=\"toggleBtnBox ng-binding\"\r\n              role=\"button\" tabindex=\"0\">&lt;</span></div>\r\n        </div> -->\r\n        <assureclaims-common-org-tree [treerequest]=\"treeRequest\" [allowmultipleselection]=\"allowMultipleSelection\"\r\n          (action)=\"actionChange($event)\" [topnode]=\"topNode\" [(result)]=\"treeresult\"></assureclaims-common-org-tree>\r\n      </div>\r\n    </mat-drawer-container>\r\n\r\n  </div>\r\n\r\n</dxc-dialog>\r\n",
                    providers: [{
                            provide: NG_VALUE_ACCESSOR,
                            useExisting: forwardRef((/**
                             * @return {?}
                             */
                            function () { return OrghlookupComponent; })),
                            multi: true
                        }],
                    styles: [".toggleSliderBtn{height:75px;width:15px;color:#000;box-shadow:0 1px 1px 1px #bebebe;margin-top:50%;background:#fff;background:-webkit-gradient(linear,left top,right top,from(white),to(#f2f2f2));background:linear-gradient(to right,#fff 0,#f2f2f2 100%);border:1px solid #bebebe;border-left:0;border-top-right-radius:30px;border-bottom-right-radius:30px}.toggleBtnBox{cursor:pointer;display:inline-block;height:100%;padding:22px 0;width:100%;text-align:center;font-weight:bolder;font-family:cursive;font-size:20px}.togglePnlColps{width:1.2%;float:left;padding-top:calc(50vh - 84px)}.sidenavwidth{width:100%!important;height:45vh}::ng-deep.dialogContainer{overflow:unset;max-width:100%;min-width:1200px!important;min-height:72px;box-shadow:rgba(0,0,0,.2) 0 1px 3px;padding:0;display:-webkit-box;display:flex;max-height:calc(100% - 96px);-webkit-box-orient:vertical;-webkit-box-direction:normal;flex-direction:column;position:relative;overflow-y:auto;border-radius:4px;color:rgba(0,0,0,.87);-webkit-transition:box-shadow .3s cubic-bezier(.4,0,.2,1);transition:box-shadow .3s cubic-bezier(.4,0,.2,1);background-color:var(--white)}dxc-select ::ng-deep{width:unset!important}#org-container{font-family:Arial;height:420px;border:2px dashed #aaa;border-radius:5px;overflow:auto;text-align:center}.node1{position:relative;right:10px}.node2{position:relative;right:4px}.orgchart{box-sizing:border-box;display:inline-block;min-height:202px;min-width:202px;-webkit-touch-callout:none;-webkit-user-select:none;-moz-user-select:none;-ms-user-select:none;user-select:none;background:#fff;border:1px dashed transparent;padding:0 6%}.orgchart>table:first-child{margin:20px auto}.orgchart table{border-spacing:0;border-collapse:separate}.orgchart td{text-align:center;vertical-align:top;padding:0}.orgchart .lines .downLine{border:1px dotted #005488;margin:0 auto;height:20px;width:2px;float:none}.orgchart .lines .rightLine{border-right:1px dotted #005488;float:none;border-radius:0}.orgchart .lines:nth-child(3) td{box-sizing:border-box;height:20px}.orgchart .lines .leftLine{border-left:1px dotted #005488;float:none;border-radius:0}.orgchart .lines .topLine{border-top:2px dotted #005488}.bdrRight{border-right:1px solid #005488}.orgchart .node .edge{font-size:15px;position:absolute;color:#776d6d;cursor:default;-webkit-transition:.2s;transition:.2s}.orgchart .node .verticalEdge{width:calc(100% - 10px);width:-moz-calc(100% - 10px);left:5px}.orgchart .node .bottomEdge{bottom:-4px}.search-popup{color:#333;border-radius:0 0 .3rem .3rem;box-shadow:0 .2rem .4rem .2rem rgba(0,0,0,.19);width:100%;position:absolute;left:0;top:50px;background:#fff;z-index:999;display:none;padding-left:50px!important;padding-right:50px!important}.search-popup .search-wrapper{max-width:1100px;margin:auto;position:relative;height:90px}.search-popup .search-heading{font-family:HelveticaNeue,Helvetica Neue,Helvetica,Arial,Lucida Grande,sans-serif;font-weight:700;font-size:20px;color:#333}.search-popup .search-header{display:none;-webkit-box-pack:center;justify-content:center;position:relative}.ek-global-navigation *{margin:0;padding:0}.search-popup .search-container{width:100%;box-sizing:border-box;padding-left:120px;padding-top:15px;display:-webkit-box;display:flex;-webkit-box-orient:horizontal;-webkit-box-direction:normal;flex-direction:row;line-height:normal}.search-popup .search-box{-webkit-box-flex:8.3;flex:8.3;position:relative;margin-right:16px}.search-popup .search-box__input{background:#fff;border:1px solid #666;border-radius:3px;width:100%;box-sizing:border-box;font-size:20px;color:#333;outline:0;box-shadow:inset 4px 4px 0 0 #f2f2f2;padding:25px 30px 10px 20px}.search-popup .search-box__label{font-family:HelveticaNeue,Helvetica Neue,Helvetica,Arial,Lucida Grande,sans-serif;font-weight:200;font-size:16px;color:#333;position:absolute;top:20px;left:20px}.search-popup .search-button{-webkit-box-flex:1.5;flex:1.5}.search-popup .search-button-input{font-family:HelveticaNeue,Helvetica Neue,Helvetica,Arial,Lucida Grande,sans-serif;background:#015488;border-radius:3px;padding:22px;width:100%;box-sizing:border-box;border:0;font-weight:700;font-size:14px;color:#fff}.search-popup .search-close-btn{position:absolute;top:30px;text-align:center;box-sizing:border-box;cursor:pointer;right:10px}@media only screen and (min-width:1023px){.ek-global-navigation__secondarymenu>ul>li a.search-selector-list-item-link{padding-bottom:15px;margin:auto 3px}}.search-popup .search-close-btn a{font-size:10px;text-decoration:none;padding:10px;opacity:1;color:#000;cursor:pointer}.ek-global-navigation__secondarymenu ul li a{font-family:HelveticaNeue,Helvetica Neue,Helvetica,Arial,Lucida Grande,sans-serif;color:#fff;text-decoration:none;padding:20px 10px;font-weight:700;font-size:14px;text-transform:uppercase;text-align:center;display:-webkit-box;display:flex;line-height:normal;height:100%;box-sizing:border-box;-webkit-box-align:center;align-items:center;position:relative}.search-popup .search-close-btn a>span{font-family:HelveticaNeue-Light,Helvetica Neue Light,Helvetica Neue,Helvetica,Arial,Lucida Grande,sans-serif;font-weight:200}.ek-global-navigation .sr-only{position:absolute;width:1px;height:1px;padding:0;margin:-1px;overflow:hidden;clip:rect(0,0,0,0);border:0}"]
                }] }
    ];
    /** @nocollapse */
    OrghlookupComponent.ctorParameters = function () { return []; };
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
    OrghlookupComponent.prototype.treeView;
    /** @type {?} */
    OrghlookupComponent.prototype.gridView;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoib3JnaGxvb2t1cC5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9hc3N1cmVjbGFpbXMtY29tbW9uLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvbG9va3VwL29yZ2hsb29rdXAvb3JnaGxvb2t1cC5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7O0FBSUEsT0FBTyxFQUF3QixpQkFBaUIsRUFBRSxNQUFNLGdCQUFnQixDQUFDO0FBQ3pFLE9BQU8sRUFBRSxhQUFhLEVBQUUsTUFBTSx1QkFBdUIsQ0FBQztBQUN0RCxPQUFPLEVBQVksT0FBTyxFQUFXLE1BQU0sK0NBQStDLENBQUM7QUFFM0YsT0FBTyxFQUFFLFNBQVMsRUFBVSxLQUFLLEVBQUUsVUFBVSxFQUFFLE1BQU0sRUFBRSxZQUFZLEVBQUUsU0FBUyxFQUFpQixNQUFNLGVBQWUsQ0FBQztBQUNySCxPQUFPLEVBQUUsV0FBVyxFQUFFLElBQUksRUFBRSxRQUFRLEVBQTRCLE1BQU0sK0JBQStCLENBQUM7QUFDdEcsT0FBTyxFQUFFLFVBQVUsRUFBRSxNQUFNLG1CQUFtQixDQUFDOztBQUUvQyxJQUFLLElBQUk7SUFDUCxJQUFJLEdBQUE7SUFDSixJQUFJLEdBQUE7RUFDTDs7OztJQUVLLFNBQVMsR0FBRztJQUNoQjtRQUNFLFNBQVMsRUFBRSxHQUFHO1FBQ2QsS0FBSyxFQUFFLFFBQVE7UUFDZixLQUFLLEVBQUUsSUFBSTtLQUNaO0lBQ0Q7UUFDRSxTQUFTLEVBQUUsSUFBSTtRQUNmLEtBQUssRUFBRSxTQUFTO1FBQ2hCLEtBQUssRUFBRSxJQUFJO0tBQ1o7SUFDRDtRQUNFLFNBQVMsRUFBRSxHQUFHO1FBQ2QsS0FBSyxFQUFFLFdBQVc7UUFDbEIsS0FBSyxFQUFFLElBQUk7S0FDWjtJQUNEO1FBQ0UsU0FBUyxFQUFFLEdBQUc7UUFDZCxLQUFLLEVBQUUsUUFBUTtRQUNmLEtBQUssRUFBRSxJQUFJO0tBQ1o7SUFDRDtRQUNFLFNBQVMsRUFBRSxHQUFHO1FBQ2Qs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Y2VzQ29udGVudCI6WyJpbXBvcnQgeyBDb25maWd1cmF0aW9uc2V0dXBTZXJ2aWNlIH0gZnJvbSAnLi8uLi8uLi8uLi9zZXJ2aWNlcy9zdGFydHVwL2NvbmZpZ3VyYXRpb25zZXR1cC5zZXJ2aWNlJztcclxuaW1wb3J0IHsgYmFzZUNvZGVzUGF0aCwgU2VydmljZVJlcXVlc3QgfSBmcm9tICcuLy4uLy4uLy4uL3NlcnZpY2UtcmVzb3VyY2UuY29uc3RhbnQnO1xyXG5pbXBvcnQgeyBIdHRwUGFyYW1zIH0gZnJvbSAnQGFuZ3VsYXIvY29tbW9uL2h0dHAnO1xyXG5pbXBvcnQgeyBJQ29kZXMgfSBmcm9tICcuLy4uLy4uLy4uL21vZGVscy9sb29rdXAvbG9va3VwLm1vZGVsJztcclxuaW1wb3J0IHsgQ29udHJvbFZhbHVlQWNjZXNzb3IsIE5HX1ZBTFVFX0FDQ0VTU09SIH0gZnJvbSAnQGFuZ3VsYXIvZm9ybXMnO1xyXG5pbXBvcnQgeyBCYXNlQ29tcG9uZW50IH0gZnJvbSAnLi8uLi8uLi9iYXNlY29tcG9uZW50JztcclxuaW1wb3J0IHsgSVJlcXVlc3QsIEVBY3Rpb24sIEVNZXRob2QgfSBmcm9tICcuLy4uLy4uLy4uL21vZGVscy9zdGFydHVwL2NvbmZpZ3VyYXRpb24ubW9kZWwnO1xyXG5pbXBvcnQgeyBUcmVlTm9kZSB9IGZyb20gJy4vLi4vLi4vdHJlZS90cmVlLmludGVyZmFjZSc7XHJcbmltcG9ydCB7IENvbXBvbmVudCwgT25Jbml0LCBJbnB1dCwgZm9yd2FyZFJlZiwgT3V0cHV0LCBFdmVudEVtaXR0ZXIsIFZpZXdDaGlsZCwgQWZ0ZXJWaWV3SW5pdCB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBFTG9va3VwVHlwZSwgTW9kZSwgR3JpZE1vZGUsIEVVc2VyTG9va3VwT3B0aW9ucywgQ29kZSB9IGZyb20gJy4uLy4uLy4uL21vZGVscy9sb29rdXAvbG9va3VwJztcclxuaW1wb3J0IHsgTWF0U2lkZW5hdiB9IGZyb20gJ0Bhbmd1bGFyL21hdGVyaWFsJztcclxuXHJcbmVudW0gVmlldyB7XHJcbiAgR1JJRCxcclxuICBUUkVFXHJcbn1cclxuXHJcbmNvbnN0IG9yZ2hMZXZlbCA9IFtcclxuICB7XHJcbiAgICBzaG9ydENvZGU6ICdDJyxcclxuICAgIGxhYmVsOiAnQ2xpZW50JyxcclxuICAgIHZhbHVlOiAxMDA1XHJcbiAgfSxcclxuICB7XHJcbiAgICBzaG9ydENvZGU6ICdDTycsXHJcbiAgICBsYWJlbDogJ0NvbXBhbnknLFxyXG4gICAgdmFsdWU6IDEwMDZcclxuICB9LFxyXG4gIHtcclxuICAgIHNob3J0Q29kZTogJ08nLFxyXG4gICAgbGFiZWw6ICdPcGVyYXRpb24nLFxyXG4gICAgdmFsdWU6IDEwMDdcclxuICB9LFxyXG4gIHtcclxuICAgIHNob3J0Q29kZTogJ1InLFxyXG4gICAgbGFiZWw6ICdSZWdpb24nLFxyXG4gICAgdmFsdWU6IDEwMDhcclxuICB9LFxyXG4gIHtcclxuICAgIHNob3J0Q29kZTogJ0QnLFxyXG4gICAgbGFiZWw6ICdEaXZpc2lvbicsXHJcbiAgICB2YWx1ZTogMTAwOVxyXG4gIH0sXHJcbiAge1xyXG4gICAgc2hvcnRDb2RlOiAnTCcsXHJcbiAgICBsYWJlbDogJ0xvY2F0aW9uJyxcclxuICAgIHZhbHVlOiAxMDEwXHJcbiAgfSxcclxuICB7XHJcbiAgICBzaG9ydENvZGU6ICdGJyxcclxuICAgIGxhYmVsOiAnRmFjaWxpdHknLFxyXG4gICAgdmFsdWU6IDEwMTFcclxuICB9LFxyXG4gIHtcclxuICAgIHNob3J0Q29kZTogJ0RUJyxcclxuICAgIGxhYmVsOiAnRGVwYXJ0bWVudCcsXHJcbiAgICB2YWx1ZTogMTAxMlxyXG4gIH1cclxuXTtcclxuXHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogJ2Fzc3VyZWNsYWltcy1jb21tb24tb3JnaGxvb2t1cCcsXHJcbiAgdGVtcGxhdGVVcmw6ICcuL29yZ2hsb29rdXAuY29tcG9uZW50Lmh0bWwnLFxyXG4gIHN0eWxlVXJsczogWycuL29yZ2hsb29rdXAuY29tcG9uZW50LnNjc3MnXSxcclxuICBwcm92aWRlcnM6IFt7XHJcbiAgICBwcm92aWRlOiBOR19WQUxVRV9BQ0NFU1NPUixcclxuICAgIHVzZUV4aXN0aW5nOiBmb3J3YXJkUmVmKCgpID0+IE9yZ2hsb29rdXBDb21wb25lbnQpLFxyXG4gICAgbXVsdGk6IHRydWVcclxuICB9XVxyXG59KVxyXG5leHBvcnQgY2xhc3MgT3JnaGxvb2t1cENvbXBvbmVudCBleHRlbmRzIEJhc2VDb21wb25lbnQgaW1wbGVtZW50cyBDb250cm9sVmFsdWVBY2Nlc3NvciB7XHJcblxyXG5cclxuICBASW5wdXQoJ3RyZWVyZXF1ZXN0JykgdHJlZVJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIEBJbnB1dCgndG9wbm9kZScpIHRvcE5vZGUgPSBuZXcgQXJyYXk8VHJlZU5vZGU+KCk7XHJcbiAgQElucHV0KCkgbGFiZWwgPSAnT3JnaCBMb29rdXAgVGV4dCc7XHJcbiAgQElucHV0KCdhbGxvd211bHRpcGxlc2VsZWN0aW9uJykgYWxsb3dNdWx0aXBsZVNlbGVjdGlvbiA9IGZhbHNlO1xyXG4gIEBWaWV3Q2hpbGQoJ2RyYXdlcicsIHsgc3RhdGljOiBmYWxzZSB9KSBzaWRlbmF2OiBNYXRTaWRlbmF2O1xyXG4gIEBJbnB1dCgnaWQnKSBpZDogc3RyaW5nO1xyXG4gIEBJbnB1dCgnbG9va3VwdHlwZScpIGxvb2t1cFR5cGU6IEVMb29rdXBUeXBlID0gRUxvb2t1cFR5cGUuU0lOR0xFO1xyXG4gIEBJbnB1dCgnbW9kZScpIG1vZGU6IE1vZGUgPSBNb2RlLkdSSUQ7XHJcbiAgQElucHV0KCdncmlkbW9kZScpIGdyaWRNb2RlOiBHcmlkTW9kZSA9IEdyaWRNb2RlLk1PREFsO1xyXG4gIEBJbnB1dCgna2V5Jykga2V5OiBzdHJpbmc7XHJcbiAgQElucHV0KCdpc3JlcXVpcmVkJykgcmVxdWlyZWQ6IGJvb2xlYW47XHJcbiAgQElucHV0KCdyZXNvdXJjZXJlcXVlc3QnKSByZXNvdXJjZVJlcXVlc3Q6IElSZXF1ZXN0O1xyXG5cclxuICBAT3V0cHV0KCkgYWN0aW9uID0gbmV3IEV2ZW50RW1pdHRlcjxFQWN0aW9uPigpO1xyXG5cclxuICBASW5wdXQoJ2Rpc2FibGVkJykgZGlzYWJsZWQ6IGZhbHNlO1xyXG5cclxuICBAT3V0cHV0KClcclxuICByZXN1bHRDaGFuZ2U6IEV2ZW50RW1pdHRlcjxDb2RlIHwgQXJyYXk8Q29kZT4+ID0gbmV3IEV2ZW50RW1pdHRlcjxDb2RlIHwgQXJyYXk8Q29kZT4+KCk7XHJcblxyXG4gIEBPdXRwdXQoKVxyXG4gIHRyZWVyZXN1bHRDaGFuZ2U6IEV2ZW50RW1pdHRlcjxUcmVlTm9kZSB8IEFycmF5PFRyZWVOb2RlPj4gPSBuZXcgRXZlbnRFbWl0dGVyPFRyZWVOb2RlIHwgQXJyYXk8VHJlZU5vZGU+PigpO1xyXG5cclxuXHJcbiAgQElucHV0KClcclxuICBnZXQgdHJlZXJlc3VsdCgpIHtcclxuICAgIHJldHVybiB0aGlzLnRyZWVSZXN1bHRWYWx1ZTtcclxuICB9XHJcblxyXG4gIHNldCB0cmVlcmVzdWx0KHZhbDogVHJlZU5vZGUpIHtcclxuICAgIHRoaXMudHJlZVJlc3VsdFZhbHVlID0gdmFsO1xyXG4gICAgc3dpdGNoICh0aGlzLmxvb2t1cFR5cGUpIHtcclxuICAgICAgY2FzZSBFTG9va3VwVHlwZS5TSU5HTEU6XHJcbiAgICAgICAgbGV0IHRhcmdldFZhbHVlOiBDb2RlID0geyBzaG9ydENvZGU6ICcnLCBkZXNjOiAnJywgaWQ6IC0xLCB0YWJsZTogJycgfTtcclxuICAgICAgICB0YXJnZXRWYWx1ZS5pZCA9IHZhbC5pZDtcclxuICAgICAgICB0YXJnZXRWYWx1ZS5kZXNjID0gdmFsLmxhc3ROYW1lO1xyXG4gICAgICAgIHRhcmdldFZhbHVlLnNob3J0Q29kZSA9IHZhbC5jb2RlO1xyXG4gICAgICAgIHRoaXMucmVzdWx0ID0gdGFyZ2V0VmFsdWU7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGRlZmF1bHQ6XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBASW5wdXQoKVxyXG4gIGdldCByZXN1bHQoKSB7XHJcbiAgICByZXR1cm4gdGhpcy5yZXN1bHRWYWx1ZTtcclxuICB9XHJcblxyXG4gIHNldCByZXN1bHQodmFsKSB7XHJcbiAgICBjb25zb2xlLmxvZygnY2FsbCB1c2VyIGxvb2t1cCcpO1xyXG4gICAgdGhpcy5yZXN1bHRWYWx1ZSA9IHZhbDtcclxuICAgIHRoaXMucmVzdWx0Q2hhbmdlLmVtaXQodGhpcy5yZXN1bHRWYWx1ZSk7XHJcbiAgICB0aGlzLnJlZ2lzdGVyT25DaGFuZ2VGbih0aGlzLnJlc3VsdFZhbHVlKTtcclxuICB9XHJcblxyXG5cclxuICBvcmdoTGV2ZWwgPSBvcmdoTGV2ZWw7XHJcbiAgaXNQYW5lbE9wZW4gPSBmYWxzZTtcclxuICBWaWV3VHlwZSA9IFZpZXc7XHJcbiAgY3VycmVudFZpZXcgPSBWaWV3LlRSRUU7XHJcbiAgcmVzdWx0VmFsdWU7XHJcbiAgdHJlZVJlc3VsdFZhbHVlO1xyXG4gIHNlbGVjdGVkSW5kZXg6IG51bWJlciA9IDA7XHJcbiAgYWxsb3dNeVVzZXJzOiBib29sZWFuID0gZmFsc2U7XHJcbiAgYWxsb3dVc2VyczogYm9vbGVhbiA9IGZhbHNlO1xyXG4gIGFsbG93R3JvdXBzOiBib29sZWFuID0gZmFsc2U7XHJcbiAgZ3JpZFJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIGdyaWRTdGF0ZVJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIGdyaWRJZDogc3RyaW5nID0gJyc7XHJcbiAgcm93SWRlbnRpdHk6IHN0cmluZyA9ICcnO1xyXG4gIGRlZmF1bHRPcmdoTGV2ZWwgPSA4O1xyXG4gIHNlYXJjaFNwZWNpZmljQnJhbmNoID0gZmFsc2U7XHJcbiAgc0Noa0ZpbHRlciA9IGZhbHNlO1xyXG4gIG9yZ2hMZXZlbFNlYXJjaCA9IDE7XHJcbiAgdGV4dFNlYXJjaCA9ICcnO1xyXG4gIG9yZ2hDaXR5ID0gJyc7XHJcbiAgc3RhdGU6IElDb2RlcztcclxuICBvcmdoWmlwQ29kZSA9ICcnO1xyXG5cclxuICByZWdpc3Rlck9uQ2hhbmdlRm4gPSAodmFsdWUpID0+IHsgdGhpcy5yZXN1bHQgPSB2YWx1ZTsgfTtcclxuICByZWdpc3Rlck9uVG91Y2hGbiA9ICgpID0+IHsgfTtcclxuXHJcblxyXG4gIGNvbnN0cnVjdG9yKCkge1xyXG4gICAgc3VwZXIoKTtcclxuXHJcbiAgfVxyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICB9XHJcbiAgcmVzZXQgPSAoKSA9PiB7XHJcblxyXG4gIH1cclxuXHJcbiAgbG9va3VwRXZlbnQgPSAodmFsdWUpID0+IHtcclxuICAgIGNvbnNvbGUubG9nKCdsb29rdXAgZXZlbnQnKTtcclxuICAgIGNvbnNvbGUubG9nKHZhbHVlKTtcclxuICAgIGlmICh2YWx1ZSA9PT0gRUFjdGlvbi5QQU5FTE9QRU4pIHtcclxuICAgICAgdGhpcy5pc1BhbmVsT3BlbiA9IHRydWU7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBvcGVuZWRDaGFuZ2UgPSAoZXZlbnQpID0+IHtcclxuICAgIGRlYnVnZ2VyO1xyXG5cclxuICB9XHJcblxyXG4gIHdyaXRlVmFsdWUodmFsOiBhbnkpOiB2b2lkIHtcclxuICAgIGlmICh2YWwpIHtcclxuICAgICAgdGhpcy5yZXN1bHRWYWx1ZSA9IHZhbDtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMucmVzdWx0VmFsdWUgPSB0aGlzLmxvb2t1cFR5cGUgPT09IEVMb29rdXBUeXBlLk1VTFRJID8gW10gOiB7fTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIHJlZ2lzdGVyT25DaGFuZ2UoZm46IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5yZWdpc3Rlck9uQ2hhbmdlRm4gPSBmbjtcclxuICB9XHJcblxyXG4gIHJlZ2lzdGVyT25Ub3VjaGVkKGZuOiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMucmVnaXN0ZXJPblRvdWNoRm4gPSBmbjtcclxuICB9XHJcblxyXG4gIGRpc3BsYXlGbiA9IChjb2RlOiBJQ29kZXMpID0+IHtcclxuICAgIGlmIChjb2RlICYmIChjb2RlLnNob3J0Q29kZSB8fCBjb2RlLmRlc2MpKSB7XHJcbiAgICAgIHJldHVybiBjb2RlLnNob3J0Q29kZSArICcgJyArIGNvZGUuZGVzYztcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHJldHVybiAnJztcclxuICAgIH1cclxuICB9XHJcblxyXG4gIHNlYXJjaCA9ICgpID0+IHtcclxuICAgIGlmICh0aGlzLnNpZGVuYXYub3BlbmVkKSB7XHJcbiAgICAgIGNvbnNvbGUubG9nKHRoaXMuZGVmYXVsdE9yZ2hMZXZlbCk7XHJcbiAgICAgIGNvbnNvbGUubG9nKHRoaXMuc2VhcmNoU3BlY2lmaWNCcmFuY2gpO1xyXG4gICAgICBjb25zb2xlLmxvZyh0aGlzLnNDaGtGaWx0ZXIpO1xyXG4gICAgICBjb25zb2xlLmxvZyh0aGlzLm9yZ2hMZXZlbFNlYXJjaCk7XHJcbiAgICAgIGNvbnNvbGUubG9nKHRoaXMudGV4dFNlYXJjaCk7XHJcbiAgICAgIGNvbnNvbGUubG9nKHRoaXMub3JnaENpdHkpO1xyXG4gICAgICBjb25zb2xlLmxvZyh0aGlzLnN0YXRlKTtcclxuICAgICAgY29uc29sZS5sb2codGhpcy5vcmdoWmlwQ29kZSk7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLnNpZGVuYXYub3BlbigpO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgYWN0aW9uQ2hhbmdlID0gKGV2ZW50OiBFQWN0aW9uKSA9PiB7XHJcbiAgICBzd2l0Y2ggKGV2ZW50KSB7XHJcbiAgICAgIGNhc2UgRUFjdGlvbi5TRUxFQ1Q6XHJcbiAgICAgICAgaWYgKHRoaXMucmVzdWx0ICYmIHRoaXMucmVzdWx0LmlkID4gMCkge1xyXG4gICAgICAgICAgdGhpcy5pc1BhbmVsT3BlbiA9IGZhbHNlO1xyXG4gICAgICAgICAgdGhpcy5yZWdpc3Rlck9uQ2hhbmdlRm4odGhpcy5yZXN1bHQpO1xyXG4gICAgICAgIH1cclxuICAgICAgICBicmVhaztcclxuICAgICAgY2FzZSBFQWN0aW9uLlJFTU9WRTpcclxuICAgICAgICB0aGlzLnJlZ2lzdGVyT25DaGFuZ2VGbih0aGlzLnJlc3VsdCk7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGRlZmF1bHQ6XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICB9XHJcbiAgICB0aGlzLmFjdGlvbi5lbWl0KGV2ZW50KTtcclxuICB9XHJcbiAgdHJlZVZpZXcgPSAoKSA9PiB7XHJcbiAgICB0aGlzLmN1cnJlbnRWaWV3ID0gVmlldy5UUkVFO1xyXG4gIH1cclxuICBncmlkVmlldyA9ICgpID0+IHtcclxuICAgIHRoaXMuY3VycmVudFZpZXcgPSBWaWV3LkdSSUQ7XHJcbiAgfVxyXG59XHJcbiJdfQ==