/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/lookup/userlookup/userlookup.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import * as tslib_1 from "tslib";
import { Component, ViewChild, Input, Output, EventEmitter, forwardRef, ViewEncapsulation } from '@angular/core';
import { EMethod, EAction } from '../../../models/startup/configuration.model';
import { ELookupType, Mode, GridMode, EUserLookupOptions } from '../../../models/lookup/lookup';
import { BaselookupComponent } from '../baselookup/baselookup.component';
import { BaseComponent } from '../../basecomponent';
import { NG_VALUE_ACCESSOR } from '@angular/forms';
import { Helper } from '../../../helpers/grid/helper';
import { EventType } from '../../../models/grid/grid.model';
import { LookupService } from '../../../services/lookup/lookup.service';
import { MessageService } from './../../../services/toaster/message.service';
var UserLookupComponent = /** @class */ (function (_super) {
    tslib_1.__extends(UserLookupComponent, _super);
    function UserLookupComponent(commonServiceEvent, lookupService, messageService) {
        var _this = _super.call(this) || this;
        _this.commonServiceEvent = commonServiceEvent;
        _this.lookupService = lookupService;
        _this.messageService = messageService;
        _this.lookupType = ELookupType.MULTI;
        _this.mode = Mode.GRID;
        _this.gridMode = GridMode.MODAl;
        _this.userlookupoptions = [EUserLookupOptions.MyUsers, EUserLookupOptions.Users, EUserLookupOptions.Groups];
        _this.resultChange = new EventEmitter();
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
                    resultValues = val != null && val.id > 0 ? val : resultValues;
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
        { type: Component, args: [{
                    selector: 'dxc-claims-user-lookup',
                    template: "<dxc-claims-baselookup [id]=\"gridId\" [lookuptype]=\"lookupType\" (lookupEvent)=\"lookupEvent($event)\"\r\n  [customtoolbar]=\"true\" [mode]=\"mode\" [label]=\"label\" [key]=\"key\" [required]=\"required\" [(result)]=\"result\"\r\n  [gridmode]=\"gridMode\" [removeiconarialabel]=\"removeiconarialabel\" [sourcerequest]=\"gridRequest\" [gridstaterequest]=\"gridStateRequest\"\r\n  [defaulttoolbar]=\"lookupType === lookupTypeValues.SINGLE ? false : true\" [enablequicklookup]=\"enableQuickLookup\"\r\n  [quicklookuprequest]=\"quickLookupRequest\" [setSelectionResult]=\"setResult\" [disabled]=\"disabled\" [node]=\"rowIdentity\"\r\n  [lookupGridEvent]=\"gridEventResponse\" [resourcerequest]=\"resourceRequest\" [displayfn]=\"displayFn\" #baseLookup>\r\n  <ng-container content=\"toolbar\">\r\n    <mat-tab-group animationDuration=\"900ms\" class=\"hidden-tab-content tabs-holder\" [(selectedIndex)]=\"selectedIndex\"\r\n      (selectedTabChange)=\"tabSelection($event)\">\r\n      <mat-tab *ngFor=\"let userlookupoption of userlookupoptions;\" [label]=\"userlookupoption\">\r\n        <ng-template *ngIf=\"userlookupoption == 0\" mat-tab-label>\r\n          <mat-icon style=\"margin-right: 10px;\">emoji_people</mat-icon>\r\n          <span>{{resources?.lblMyUsers.description}}</span>\r\n        </ng-template>\r\n        <ng-template *ngIf=\"userlookupoption == 1\" mat-tab-label>\r\n          <mat-icon style=\"margin-right: 10px;\">person</mat-icon>\r\n          <span>{{resources?.lblUsers.description}}</span>\r\n        </ng-template>\r\n        <ng-template *ngIf=\"userlookupoption == 2\" mat-tab-label>\r\n          <mat-icon style=\"margin-right: 10px;\">group</mat-icon>\r\n          <span>{{resources?.lblGroups.description}}</span>\r\n        </ng-template>\r\n      </mat-tab>\r\n    </mat-tab-group>\r\n  </ng-container>\r\n</dxc-claims-baselookup>\r\n",
                    encapsulation: ViewEncapsulation.None,
                    providers: [{
                            provide: NG_VALUE_ACCESSOR,
                            useExisting: forwardRef((/**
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
        { type: Helper },
        { type: LookupService },
        { type: MessageService }
    ]; };
    UserLookupComponent.propDecorators = {
        baseLookup: [{ type: ViewChild, args: ['baseLookup', { static: false },] }],
        id: [{ type: Input, args: ['id',] }],
        lookupType: [{ type: Input, args: ['lookuptype',] }],
        mode: [{ type: Input, args: ['mode',] }],
        gridMode: [{ type: Input, args: ['gridmode',] }],
        label: [{ type: Input, args: ['label',] }],
        removeiconarialabel: [{ type: Input, args: ['removeiconarialabel',] }],
        key: [{ type: Input, args: ['key',] }],
        required: [{ type: Input, args: ['isrequired',] }],
        myUserGridRequest: [{ type: Input, args: ['myusergridrequest',] }],
        userGridRequest: [{ type: Input, args: ['usergridrequest',] }],
        groupGridRequest: [{ type: Input, args: ['groupgridrequest',] }],
        userGridStateRequest: [{ type: Input, args: ['usergridstaterequest',] }],
        groupGridStateRequest: [{ type: Input, args: ['groupgridstaterequest',] }],
        resourceRequest: [{ type: Input, args: ['resourcerequest',] }],
        lookupResourceRequest: [{ type: Input, args: ['lookupresourcerequest',] }],
        disabled: [{ type: Input, args: ['disabled',] }],
        userlookupoptions: [{ type: Input, args: ['userlookupoptions',] }],
        resultChange: [{ type: Output }],
        result: [{ type: Input }]
    };
    return UserLookupComponent;
}(BaseComponent));
export { UserLookupComponent };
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoidXNlcmxvb2t1cC5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL2xvb2t1cC91c2VybG9va3VwL3VzZXJsb29rdXAuY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7OztBQUFBLE9BQU8sRUFBRSxTQUFTLEVBQWMsU0FBUyxFQUFVLEtBQUssRUFBRSxNQUFNLEVBQUUsWUFBWSxFQUFFLFVBQVUsRUFBRSxpQkFBaUIsRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUNySSxPQUFPLEVBQVksT0FBTyxFQUFFLE9BQU8sRUFBRSxNQUFNLDZDQUE2QyxDQUFDO0FBRXpGLE9BQU8sRUFBRSxXQUFXLEVBQUUsSUFBSSxFQUFFLFFBQVEsRUFBRSxrQkFBa0IsRUFBRSxNQUFNLCtCQUErQixDQUFDO0FBRWhHLE9BQU8sRUFBRSxtQkFBbUIsRUFBRSxNQUFNLG9DQUFvQyxDQUFDO0FBQ3pFLE9BQU8sRUFBRSxhQUFhLEVBQUUsTUFBTSxxQkFBcUIsQ0FBQztBQUNwRCxPQUFPLEVBQXdCLGlCQUFpQixFQUFFLE1BQU0sZ0JBQWdCLENBQUM7QUFDekUsT0FBTyxFQUFFLE1BQU0sRUFBRSxNQUFNLDhCQUE4QixDQUFDO0FBQ3RELE9BQU8sRUFBRSxTQUFTLEVBQUUsTUFBTSxpQ0FBaUMsQ0FBQztBQUM1RCxPQUFPLEVBQUUsYUFBYSxFQUFFLE1BQU0seUNBQXlDLENBQUM7QUFFeEUsT0FBTyxFQUFFLGNBQWMsRUFBRSxNQUFNLDZDQUE2QyxDQUFDO0FBRzdFO0lBWXlDLCtDQUFhO0lBZ0RwRCw2QkFBb0Isa0JBQTBCLEVBQVUsYUFBNEIsRUFBVSxjQUE4QjtRQUE1SCxZQUNFLGlCQUFPLFNBQ1I7UUFGbUIsd0JBQWtCLEdBQWxCLGtCQUFrQixDQUFRO1FBQVUsbUJBQWEsR0FBYixhQUFhLENBQWU7UUFBVSxvQkFBYyxHQUFkLGNBQWMsQ0FBZ0I7UUEzQ3ZHLGdCQUFVLEdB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OENBQW9EOztJQUNwRCxvREFBZ0U7O0lBQ2hFLHVDQUFtQzs7SUFDbkMsZ0RBQTZKOztJQUM3SiwyQ0FDZ0c7O0lBWWhHLDBDQUFZOztJQUNaLCtDQUErQjs7SUFDL0IsNENBQTBCOztJQUMxQiwwQ0FBZ0M7O0lBQ2hDLDJDQUE4Qjs7SUFDOUIseUNBQTRCOztJQUM1QiwwQ0FBNkI7O0lBQzdCLDBDQUFzQjs7SUFDdEIsK0NBQTJCOztJQUMzQixxQ0FBb0I7O0lBQ3BCLDBDQUF5Qjs7SUFDekIsd0NBQWU7O0lBQ2YsaURBQTZCOztJQUM3QixnREFBbUM7O0lBVW5DLGlEQUFvQzs7SUFDcEMsZ0RBQThCOztJQUU5QiwwQ0F1QkU7O0lBRUYsNkNBTUM7O0lBRUQsMkNBTUM7O0lBRUQsNENBTUM7O0lBRUQsMkNBbUJDOztJQUVELGdEQW1DQzs7SUFFRCx3Q0FNQzs7SUFFRCx3Q0EwQkM7Ozs7O0lBekpXLGlEQUFrQzs7Ozs7SUFBRSw0Q0FBb0M7Ozs7O0lBQUUsNkNBQXNDIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgQ29tcG9uZW50LCBFbGVtZW50UmVmLCBWaWV3Q2hpbGQsIE9uSW5pdCwgSW5wdXQsIE91dHB1dCwgRXZlbnRFbWl0dGVyLCBmb3J3YXJkUmVmLCBWaWV3RW5jYXBzdWxhdGlvbiB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBJUmVxdWVzdCwgRU1ldGhvZCwgRUFjdGlvbiB9IGZyb20gJy4uLy4uLy4uL21vZGVscy9zdGFydHVwL2NvbmZpZ3VyYXRpb24ubW9kZWwnO1xyXG5pbXBvcnQgeyBIdHRwUGFyYW1zIH0gZnJvbSAnQGFuZ3VsYXIvY29tbW9uL2h0dHAnO1xyXG5pbXBvcnQgeyBFTG9va3VwVHlwZSwgTW9kZSwgR3JpZE1vZGUsIEVVc2VyTG9va3VwT3B0aW9ucyB9IGZyb20gJy4uLy4uLy4uL21vZGVscy9sb29rdXAvbG9va3VwJztcclxuaW1wb3J0IHsgSVVzZXJzIH0gZnJvbSAnLi4vLi4vLi4vbW9kZWxzL2xvb2t1cC9sb29rdXAubW9kZWwnO1xyXG5pbXBvcnQgeyBCYXNlbG9va3VwQ29tcG9uZW50IH0gZnJvbSAnLi4vYmFzZWxvb2t1cC9iYXNlbG9va3VwLmNvbXBvbmVudCc7XHJcbmltcG9ydCB7IEJhc2VDb21wb25lbnQgfSBmcm9tICcuLi8uLi9iYXNlY29tcG9uZW50JztcclxuaW1wb3J0IHsgQ29udHJvbFZhbHVlQWNjZXNzb3IsIE5HX1ZBTFVFX0FDQ0VTU09SIH0gZnJvbSAnQGFuZ3VsYXIvZm9ybXMnO1xyXG5pbXBvcnQgeyBIZWxwZXIgfSBmcm9tICcuLi8uLi8uLi9oZWxwZXJzL2dyaWQvaGVscGVyJztcclxuaW1wb3J0IHsgRXZlbnRUeXBlIH0gZnJvbSAnLi4vLi4vLi4vbW9kZWxzL2dyaWQvZ3JpZC5tb2RlbCc7XHJcbmltcG9ydCB7IExvb2t1cFNlcnZpY2UgfSBmcm9tICcuLi8uLi8uLi9zZXJ2aWNlcy9sb29rdXAvbG9va3VwLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBPYnNlcnZhYmxlIH0gZnJvbSAncnhqcyc7XHJcbmltcG9ydCB7IE1lc3NhZ2VTZXJ2aWNlIH0gZnJvbSAnLi8uLi8uLi8uLi9zZXJ2aWNlcy90b2FzdGVyL21lc3NhZ2Uuc2VydmljZSc7XHJcbmltcG9ydCB7IEFjdGlvbiB9IGZyb20gJ3J4anMvaW50ZXJuYWwvc2NoZWR1bGVyL0FjdGlvbic7XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogJ2R4Yy1jbGFpbXMtdXNlci1sb29rdXAnLFxyXG4gIHRlbXBsYXRlVXJsOiAnLi91c2VybG9va3VwLmNvbXBvbmVudC5odG1sJyxcclxuICBzdHlsZVVybHM6IFsnLi91c2VybG9va3VwLmNvbXBvbmVudC5zY3NzJ10sXHJcbiAgZW5jYXBzdWxhdGlvbjogVmlld0VuY2Fwc3VsYXRpb24uTm9uZSxcclxuICBwcm92aWRlcnM6IFt7XHJcbiAgICBwcm92aWRlOiBOR19WQUxVRV9BQ0NFU1NPUixcclxuICAgIHVzZUV4aXN0aW5nOiBmb3J3YXJkUmVmKCgpID0+IFVzZXJMb29rdXBDb21wb25lbnQpLFxyXG4gICAgbXVsdGk6IHRydWUsXHJcblxyXG4gIH1dXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBVc2VyTG9va3VwQ29tcG9uZW50IGV4dGVuZHMgQmFzZUNvbXBvbmVudCBpbXBsZW1lbnRzIENvbnRyb2xWYWx1ZUFjY2Vzc29yIHtcclxuXHJcbiAgQFZpZXdDaGlsZCgnYmFzZUxvb2t1cCcsIHsgc3RhdGljOiBmYWxzZSB9KSBiYXNlTG9va3VwOiBCYXNlbG9va3VwQ29tcG9uZW50PElVc2VycyB8IEFycmF5PElVc2Vycz4+OztcclxuXHJcbiAgQElucHV0KCdpZCcpIGlkOiBzdHJpbmc7XHJcbiAgQElucHV0KCdsb29rdXB0eXBlJykgbG9va3VwVHlwZTogRUxvb2t1cFR5cGUgPSBFTG9va3VwVHlwZS5NVUxUSTtcclxuICBASW5wdXQoJ21vZGUnKSBtb2RlOiBNb2RlID0gTW9kZS5HUklEO1xyXG4gIEBJbnB1dCgnZ3JpZG1vZGUnKSBncmlkTW9kZTogR3JpZE1vZGUgPSBHcmlkTW9kZS5NT0RBbDtcclxuICBASW5wdXQoJ2xhYmVsJykgbGFiZWw6IHN0cmluZztcclxuICBASW5wdXQoJ3JlbW92ZWljb25hcmlhbGFiZWwnKSByZW1vdmVpY29uYXJpYWxhYmVsOiBzdHJpbmc7XHJcbiAgQElucHV0KCdrZXknKSBrZXk6IHN0cmluZztcclxuICBASW5wdXQoJ2lzcmVxdWlyZWQnKSByZXF1aXJlZDogYm9vbGVhbjtcclxuICBASW5wdXQoJ215dXNlcmdyaWRyZXF1ZXN0JykgbXlVc2VyR3JpZFJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIEBJbnB1dCgndXNlcmdyaWRyZXF1ZXN0JykgdXNlckdyaWRSZXF1ZXN0OiBJUmVxdWVzdDtcclxuICBASW5wdXQoJ2dyb3VwZ3JpZHJlcXVlc3QnKSBncm91cEdyaWRSZXF1ZXN0OiBJUmVxdWVzdDtcclxuICBASW5wdXQoJ3VzZXJncmlkc3RhdGVyZXF1ZXN0JykgdXNlckdyaWRTdGF0ZVJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIEBJbnB1dCgnZ3JvdXBncmlkc3RhdGVyZXF1ZXN0JykgZ3JvdXBHcmlkU3RhdGVSZXF1ZXN0OiBJUmVxdWVzdDtcclxuICBASW5wdXQoJ3Jlc291cmNlcmVxdWVzdCcpIHJlc291cmNlUmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgQElucHV0KCdsb29rdXByZXNvdXJjZXJlcXVlc3QnKSBsb29rdXBSZXNvdXJjZVJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIEBJbnB1dCgnZGlzYWJsZWQnKSBkaXNhYmxlZDogZmFsc2U7XHJcbiAgQElucHV0KCd1c2VybG9va3Vwb3B0aW9ucycpIHVzZXJsb29rdXBvcHRpb25zOiBBcnJheTxFVXNlckxvb2t1cE9wdGlvbnM+ID0gW0VVc2VyTG9va3VwT3B0aW9ucy5NeVVzZXJzLCBFVXNlckxvb2t1cE9wdGlvbnMuVXNlcnMsIEVVc2VyTG9va3VwT3B0aW9ucy5Hcm91cHNdO1xyXG4gIEBPdXRwdXQoKVxyXG4gIHJlc3VsdENoYW5nZTogRXZlbnRFbWl0dGVyPElVc2VycyB8IEFycmF5PElVc2Vycz4+ID0gbmV3IEV2ZW50RW1pdHRlcjxJVXNlcnMgfCBBcnJheTxJVXNlcnM+PigpO1xyXG5cclxuICBASW5wdXQoKVxyXG4gIGdldCByZXN1bHQoKSB7XHJcbiAgICByZXR1cm4gdGhpcy5yZXN1bHRWYWx1ZTtcclxuICB9XHJcblxyXG4gIHNldCByZXN1bHQodmFsKSB7XHJcbiAgICB0aGlzLnJlc3VsdFZhbHVlID0gdmFsO1xyXG4gICAgdGhpcy5yZXN1bHRDaGFuZ2UuZW1pdCh0aGlzLnJlc3VsdFZhbHVlKTtcclxuICB9XHJcblxyXG4gIHJlc3VsdFZhbHVlO1xyXG4gIGxvb2t1cFR5cGVWYWx1ZXMgPSBFTG9va3VwVHlwZTtcclxuICBzZWxlY3RlZEluZGV4OiBudW1iZXIgPSAwO1xyXG4gIHNlbGVjdGVkVGFiOiBFVXNlckxvb2t1cE9wdGlvbnM7XHJcbiAgYWxsb3dNeVVzZXJzOiBib29sZWFuID0gZmFsc2U7XHJcbiAgYWxsb3dVc2VyczogYm9vbGVhbiA9IGZhbHNlO1xyXG4gIGFsbG93R3JvdXBzOiBib29sZWFuID0gZmFsc2U7XHJcbiAgZ3JpZFJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIGdyaWRTdGF0ZVJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIGdyaWRJZDogc3RyaW5nID0gJyc7XHJcbiAgcm93SWRlbnRpdHk6IHN0cmluZyA9ICcnO1xyXG4gIHJlc291cmNlczogYW55O1xyXG4gIHF1aWNrTG9va3VwUmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgZW5hYmxlUXVpY2tMb29rdXA6IGJvb2xlYW4gPSBmYWxzZTtcclxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIGNvbW1vblNlcnZpY2VFdmVudDogSGVscGVyLCBwcml2YXRlIGxvb2t1cFNlcnZpY2U6IExvb2t1cFNlcnZpY2UsIHByaXZhdGUgbWVzc2FnZVNlcnZpY2U6IE1lc3NhZ2VTZXJ2aWNlKSB7XHJcbiAgICBzdXBlcigpO1xyXG4gIH1cclxuXHJcbiAgbmdPbkluaXQoKSB7XHJcbiAgICB0aGlzLlVwZGF0ZUxvb2t1cE9wdGlvbnMoKTtcclxuICAgIHRoaXMuR2V0TG9va3VwUmVzb3VyY2VzKCk7XHJcbiAgfVxyXG5cclxuICByZWdpc3Rlck9uQ2hhbmdlRm4gPSAodmFsdWUpID0+IHsgfTtcclxuICByZWdpc3Rlck9uVG91Y2hGbiA9ICgpID0+IHsgfTtcclxuXHJcbiAgbG9va3VwRXZlbnQgPSAodmFsdWUpID0+IHtcclxuICAgIHN3aXRjaCAodmFsdWUpIHtcclxuICAgICAgY2FzZSBFQWN0aW9uLkFERDpcclxuICAgICAgICB0aGlzLnJlZ2lzdGVyT25DaGFuZ2VGbih0aGlzLnJlc3VsdCk7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGNhc2UgRUFjdGlvbi5SRU1PVkU6XHJcbiAgICAgICAgdGhpcy5yZWdpc3Rlck9uQ2hhbmdlRm4odGhpcy5yZXN1bHQpO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBjYXNlIEVBY3Rpb24uTk9TRUxFQ1RFRFJPVzpcclxuICAgICAgICBzd2l0Y2ggKHRoaXMuc2VsZWN0ZWRUYWIpIHtcclxuICAgICAgICAgIGNhc2UgRVVzZXJMb29rdXBPcHRpb25zLk15VXNlcnM6XHJcbiAgICAgICAgICBjYXNlIEVVc2VyTG9va3VwT3B0aW9ucy5Vc2VyczpcclxuICAgICAgICAgICAgdGhpcy5tZXNzYWdlU2VydmljZS5FcnJvcih0aGlzLnJlc291cmNlcy51c2Vyc3NlbGVjdGlvbmVycm9yLmRlc2NyaXB0aW9uKTtcclxuICAgICAgICAgICAgYnJlYWs7XHJcbiAgICAgICAgICBjYXNlIEVVc2VyTG9va3VwT3B0aW9ucy5Hcm91cHM6XHJcbiAgICAgICAgICAgIHRoaXMubWVzc2FnZVNlcnZpY2UuRXJyb3IodGhpcy5yZXNvdXJjZXMuZ3JvdXBzc2VsZWN0aW9uZXJyb3IuZGVzY3JpcHRpb24pO1xyXG4gICAgICAgICAgICBicmVhaztcclxuICAgICAgICB9XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGNhc2UgRUFjdGlvbi5QQU5FTE9QRU46XHJcbiAgICAgICAgdGhpcy5zZWxlY3RlZEluZGV4ID0gMDtcclxuICAgICAgICBicmVhaztcclxuICAgIH1cclxuICB9O1xyXG5cclxuICBnZXRNeVVzZXJzTGlzdCA9ICgpID0+IHtcclxuICAgIHRoaXMuZ3JpZFN0YXRlUmVxdWVzdCA9IHRoaXMudXNlckdyaWRTdGF0ZVJlcXVlc3Q7XHJcbiAgICB0aGlzLmdyaWRJZCA9IFwibXl1c2Vyc2dyaWRcIjtcclxuICAgIHRoaXMucm93SWRlbnRpdHkgPSBcInVzZXJzXCI7XHJcbiAgICB0aGlzLmdyaWRSZXF1ZXN0ID0gdGhpcy5teVVzZXJHcmlkUmVxdWVzdDtcclxuICAgIHRoaXMuc2VsZWN0ZWRUYWIgPSBFVXNlckxvb2t1cE9wdGlvbnMuTXlVc2VycztcclxuICB9XHJcblxyXG4gIGdldFVzZXJzTGlzdCA9ICgpID0+IHtcclxuICAgIHRoaXMuZ3JpZFN0YXRlUmVxdWVzdCA9IHRoaXMudXNlckdyaWRTdGF0ZVJlcXVlc3Q7XHJcbiAgICB0aGlzLmdyaWRJZCA9IFwidXNlcnNncmlkXCI7XHJcbiAgICB0aGlzLnJvd0lkZW50aXR5ID0gXCJ1c2Vyc1wiO1xyXG4gICAgdGhpcy5ncmlkUmVxdWVzdCA9IHRoaXMudXNlckdyaWRSZXF1ZXN0O1xyXG4gICAgdGhpcy5zZWxlY3RlZFRhYiA9IEVVc2VyTG9va3VwT3B0aW9ucy5Vc2VycztcclxuICB9XHJcblxyXG4gIGdldEdyb3Vwc0xpc3QgPSAoKSA9PiB7XHJcbiAgICB0aGlzLmdyaWRTdGF0ZVJlcXVlc3QgPSB0aGlzLmdyb3VwR3JpZFN0YXRlUmVxdWVzdDtcclxuICAgIHRoaXMuZ3JpZElkID0gXCJncm91cHNncmlkXCI7XHJcbiAgICB0aGlzLnJvd0lkZW50aXR5ID0gXCJncm91cHNcIjtcclxuICAgIHRoaXMuZ3JpZFJlcXVlc3QgPSB0aGlzLmdyb3VwR3JpZFJlcXVlc3Q7XHJcbiAgICB0aGlzLnNlbGVjdGVkVGFiID0gRVVzZXJMb29rdXBPcHRpb25zLkdyb3VwcztcclxuICB9XHJcblxyXG4gIHRhYlNlbGVjdGlvbiA9ICh0YWJJbmZvKSA9PiB7XHJcbiAgICBpZiAodGFiSW5mbyAmJiB0YWJJbmZvLnRhYikge1xyXG4gICAgICBsZXQgdGFiTGFiZWwgPSB0YWJJbmZvLnRhYi50ZXh0TGFiZWw7XHJcbiAgICAgIHRoaXMuYmFzZUxvb2t1cC5zaG93R3JpZCA9IGZhbHNlO1xyXG4gICAgICBzd2l0Y2ggKHRhYkxhYmVsKSB7XHJcbiAgICAgICAgY2FzZSBFVXNlckxvb2t1cE9wdGlvbnMuTXlVc2VyczpcclxuICAgICAgICAgIHRoaXMuZ2V0TXlVc2Vyc0xpc3QoKTtcclxuICAgICAgICAgIGJyZWFrO1xyXG4gICAgICAgIGNhc2UgRVVzZXJMb29rdXBPcHRpb25zLlVzZXJzOlxyXG4gICAgICAgICAgdGhpcy5nZXRVc2Vyc0xpc3QoKTtcclxuICAgICAgICAgIGJyZWFrO1xyXG4gICAgICAgIGNhc2UgRVVzZXJMb29rdXBPcHRpb25zLkdyb3VwczpcclxuICAgICAgICAgIHRoaXMuZ2V0R3JvdXBzTGlzdCgpO1xyXG4gICAgICAgICAgYnJlYWs7XHJcbiAgICAgIH1cclxuICAgICAgdGhpcy5zZWxlY3RlZEluZGV4ID0gdGFiSW5mby5pbmRleDtcclxuICAgICAgc2V0VGltZW91dCgoKSA9PiB7IHRoaXMuYmFzZUxvb2t1cC5zaG93R3JpZCA9IHRydWUgfSk7XHJcbiAgICAgIC8vdGhpcy5iYXNlTG9va3VwLnJlbG9hZExvb2t1cEdyaWQoKTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIGdyaWRFdmVudFJlc3BvbnNlID0gKGV2KTogYm9vbGVhbiA9PiB7XHJcbiAgICBsZXQgcmV0dXJuVmFsdWUgPSBmYWxzZTtcclxuICAgIHN3aXRjaCAoZXYuZXZlbnR0eXBlKSB7XHJcbiAgICAgIGNhc2UgRXZlbnRUeXBlLkNMSUNLOlxyXG4gICAgICAgIGlmIChldi5jZWxsICYmIGV2LmNlbGwuY29sSWQgPT0gJ2lzRmF2b3JpdGUnKSB7XHJcbiAgICAgICAgICBjb25zdCByb3cgPSBldi5kYXRhO1xyXG4gICAgICAgICAgaWYgKHJvdyAmJiByb3cuX29wdGlvbnMgJiYgcm93Ll9vcHRpb25zLmxpbmtzKSB7XHJcbiAgICAgICAgICAgIGxldCBsaW5rID0gcm93Ll9vcHRpb25zLmxpbmtzLmZpbHRlcigoeCkgPT4gKHgucmVsICYmIHgucmVsLnRvTG93ZXJDYXNlKCkgPT09ICd1cGRhdGUnICYmIHgubWV0aG9kICYmIHgubWV0aG9kLnRvTG93ZXJDYXNlKCkgPT09ICdwYXRjaCcpKTtcclxuICAgICAgICAgICAgaWYgKGxpbmsubGVuZ3RoID4gMCkge1xyXG4gICAgICAgICAgICAgIGxldCByZXF1ZXN0OiBJUmVxdWVzdCA9IHtcclxuICAgICAgICAgICAgICAgIHVybDogbGlua1swXS5ocmVmLFxyXG4gICAgICAgICAgICAgICAgbWV0aG9kdHlwZTogRU1ldGhvZC5QQVRDSCxcclxuICAgICAgICAgICAgICAgIGJvZHk6IHtcclxuICAgICAgICAgICAgICAgICAgSXNGYXZvcml0ZTogcm93LmlzRmF2b3JpdGVcclxuICAgICAgICAgICAgICAgIH1cclxuICAgICAgICAgICAgICB9O1xyXG4gICAgICAgICAgICAgIHRoaXMubG9va3VwU2VydmljZS51cGRhdGVGYXZvcml0ZVVzZXIocmVxdWVzdCkuc3Vic2NyaWJlKChyZXNwb25zZSkgPT4ge1xyXG4gICAgICAgICAgICAgICAgaWYgKHRoaXMuc2VsZWN0ZWRUYWIgPT0gRVVzZXJMb29rdXBPcHRpb25zLk15VXNlcnMpIHtcclxuICAgICAgICAgICAgICAgICAgdGhpcy5iYXNlTG9va3VwLnNob3dHcmlkID0gZmFsc2U7XHJcbiAgICAgICAgICAgICAgICAgIHJldHVyblZhbHVlID0gZmFsc2U7XHJcbiAgICAgICAgICAgICAgICAgIHNldFRpbWVvdXQoKCkgPT4geyB0aGlzLmJhc2VMb29rdXAuc2hvd0dyaWQgPSB0cnVlIH0sIDEwMCk7XHJcbiAgICAgICAgICAgICAgICB9XHJcbiAgICAgICAgICAgICAgfSk7XHJcbiAgICAgICAgICAgIH1cclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcbiAgICAgICAgZWxzZSB7XHJcbiAgICAgICAgICByZXR1cm5WYWx1ZSA9IHRydWU7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBkZWZhdWx0OlxyXG4gICAgICAgIHJldHVyblZhbHVlID0gdHJ1ZTtcclxuICAgICAgICBicmVhaztcclxuICAgIH1cclxuICAgIHJldHVybiByZXR1cm5WYWx1ZTtcclxuICB9XHJcblxyXG4gIGRpc3BsYXlGbiA9ICh1c2VyOiBJVXNlcnMpID0+IHtcclxuICAgIGlmICh1c2VyICYmIHVzZXIubmFtZSkge1xyXG4gICAgICByZXR1cm4gdXNlci5uYW1lO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgcmV0dXJuICcnO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgc2V0UmVzdWx0ID0gKHZhbCwgYmFzZVJlc3VsdCkgPT4ge1xyXG4gICAgdmFyIHJlc3VsdFZhbHVlcyA9IFtdO1xyXG4gICAgc3dpdGNoICh0aGlzLmxvb2t1cFR5cGUpIHtcclxuICAgICAgY2FzZSBFTG9va3VwVHlwZS5NVUxUSTpcclxuICAgICAgICBpZiAoIXRoaXMucmVzdWx0VmFsdWUgfHwgKGJhc2VSZXN1bHQgPT0gbnVsbCB8fCBiYXNlUmVzdWx0Lmxlbmd0aCA9PSAwKSkge1xyXG4gICAgICAgICAgdGhpcy5yZXN1bHRWYWx1ZSA9IFtdO1xyXG4gICAgICAgIH1cclxuICAgICAgICBpZiAodmFsLmNvbnN0cnVjdG9yID09PSBBcnJheSkge1xyXG4gICAgICAgICAgdmFsLmZvckVhY2goZWxlbWVudCA9PiB7XHJcbiAgICAgICAgICAgIGNvbnN0IGZpbHRlcmVkVmFsdWUgPSB0aGlzLnJlc3VsdFZhbHVlLmZpbHRlcigoeCkgPT4gKHguaWQgPT09IGVsZW1lbnQuaWQgJiYgKHgudHlwZSAhPSBudWxsICYmIGVsZW1lbnQudHlwZSAhPSBudWxsICYmIHgudHlwZS50b0xvd2VyQ2FzZSgpID09PSBlbGVtZW50LnR5cGUudG9Mb3dlckNhc2UoKSkpKTtcclxuICAgICAgICAgICAgaWYgKGZpbHRlcmVkVmFsdWUgPT0gbnVsbCB8fCAoZmlsdGVyZWRWYWx1ZSAhPSBudWxsICYmIGZpbHRlcmVkVmFsdWUubGVuZ3RoID09PSAwKSAmJiBlbGVtZW50ICE9IG51bGwgJiYgZWxlbWVudC5pZCA+IDApIHtcclxuICAgICAgICAgICAgICByZXN1bHRWYWx1ZXMucHVzaChlbGVtZW50KTtcclxuICAgICAgICAgICAgfVxyXG4gICAgICAgICAgfSk7XHJcbiAgICAgICAgfSBlbHNlIHtcclxuICAgICAgICAgIGNvbnN0IGZpbHRlcmVkVmFsdWUgPSB0aGlzLnJlc3VsdFZhbHVlLmZpbHRlcigoeCkgPT4gKHguaWQgPT09IHZhbC5pZCAmJiB4LnR5cGUgPT09IHZhbC50eXBlKSk7XHJcbiAgICAgICAgICBpZiAoIWZpbHRlcmVkVmFsdWUgJiYgdmFsLmlkID4gMCkge1xyXG4gICAgICAgICAgICByZXN1bHRWYWx1ZXMucHVzaCh2YWwpO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuICAgICAgICBicmVhaztcclxuICAgICAgZGVmYXVsdDpcclxuICAgICAgICByZXN1bHRWYWx1ZXMgPSB2YWwgIT0gbnVsbCAmJiB2YWwuaWQgPiAwID8gdmFsIDogcmVzdWx0VmFsdWVzO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgfVxyXG4gICAgcmV0dXJuIHJlc3VsdFZhbHVlcztcclxuICB9XHJcblxyXG4gIHdyaXRlVmFsdWUodmFsOiBhbnkpOiB2b2lkIHtcclxuICAgIGlmICh2YWwpXHJcbiAgICAgIHRoaXMucmVzdWx0VmFsdWUgPSB2YWw7XHJcbiAgICBlbHNlXHJcbiAgICAgIHRoaXMucmVzdWx0VmFsdWUgPSB0aGlzLmxvb2t1cFR5cGUgPT09IEVMb29rdXBUeXBlLk1VTFRJID8gW10gOiB7fTtcclxuICB9XHJcblxyXG4gIHJlZ2lzdGVyT25DaGFuZ2UoZm46IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5yZWdpc3Rlck9uQ2hhbmdlRm4gPSBmbjtcclxuICB9XHJcblxyXG4gIHJlZ2lzdGVyT25Ub3VjaGVkKGZuOiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMucmVnaXN0ZXJPblRvdWNoRm4gPSBmbjtcclxuICB9XHJcblxyXG4gIHNldERpc2FibGVkU3RhdGUodmFsdWUpOiB2b2lkIHtcclxuICAgIHRoaXMuZGlzYWJsZWQgPSB2YWx1ZTtcclxuICB9XHJcblxyXG4gIHByaXZhdGUgVXBkYXRlTG9va3VwT3B0aW9ucygpOiB2b2lkIHtcclxuICAgIHRoaXMudXNlcmxvb2t1cG9wdGlvbnMuZm9yRWFjaChvcHRpb24gPT4ge1xyXG4gICAgICBzd2l0Y2ggKG9wdGlvbikge1xyXG4gICAgICAgIGNhc2UgRVVzZXJMb29rdXBPcHRpb25zLk15VXNlcnM6XHJcbiAgICAgICAgICB0aGlzLmFsbG93TXlVc2VycyA9IHRydWU7XHJcbiAgICAgICAgICBicmVhaztcclxuICAgICAgICBjYXNlIEVVc2VyTG9va3VwT3B0aW9ucy5Vc2VyczpcclxuICAgICAgICAgIHRoaXMuYWxsb3dVc2VycyA9IHRydWU7XHJcbiAgICAgICAgICBicmVhaztcclxuICAgICAgICBjYXNlIEVVc2VyTG9va3VwT3B0aW9ucy5Hcm91cHM6XHJcbiAgICAgICAgICB0aGlzLmFsbG93R3JvdXBzID0gdHJ1ZTtcclxuICAgICAgICAgIGJyZWFrO1xyXG4gICAgICB9XHJcbiAgICB9KTtcclxuICAgIGlmICh0aGlzLnVzZXJsb29rdXBvcHRpb25zLmluZGV4T2YoRVVzZXJMb29rdXBPcHRpb25zLk15VXNlcnMpID49IDApXHJcbiAgICAgIHRoaXMuZ2V0TXlVc2Vyc0xpc3QoKTtcclxuICAgIGVsc2UgaWYgKHRoaXMudXNlcmxvb2t1cG9wdGlvbnMuaW5kZXhPZihFVXNlckxvb2t1cE9wdGlvbnMuVXNlcnMpID49IDApXHJcbiAgICAgIHRoaXMuZ2V0VXNlcnNMaXN0KCk7XHJcbiAgICBlbHNlIGlmICh0aGlzLnVzZXJsb29rdXBvcHRpb25zLmluZGV4T2YoRVVzZXJMb29rdXBPcHRpb25zLkdyb3VwcykgPj0gMClcclxuICAgICAgdGhpcy5nZXRHcm91cHNMaXN0KCk7XHJcbiAgICB0aGlzLnNlbGVjdGVkSW5kZXggPSAwO1xyXG4gICAgaWYgKHRoaXMudXNlckdyaWRSZXF1ZXN0KSB7XHJcbiAgICAgIHRoaXMuZW5hYmxlUXVpY2tMb29rdXAgPSB0cnVlO1xyXG4gICAgICB0aGlzLnF1aWNrTG9va3VwUmVxdWVzdCA9IHRoaXMudXNlckdyaWRSZXF1ZXN0O1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgcHJpdmF0ZSBHZXRMb29rdXBSZXNvdXJjZXMoKTogdm9pZCB7XHJcbiAgICB0aGlzLmxvb2t1cFNlcnZpY2UuZ2V0UmVzb3VyY2UodGhpcy5sb29rdXBSZXNvdXJjZVJlcXVlc3QpLnN1YnNjcmliZSgocmVzb3VyY2U6IGFueSkgPT4ge1xyXG4gICAgICBpZiAocmVzb3VyY2UgJiYgcmVzb3VyY2UuX2VtYmVkZGVkICYmIHJlc291cmNlLl9lbWJlZGRlZC5wYWdlUmVzb3VyY2VzKVxyXG4gICAgICAgIHRoaXMucmVzb3VyY2VzID0gcmVzb3VyY2UuX2VtYmVkZGVkLnBhZ2VSZXNvdXJjZXM7XHJcbiAgICB9KTtcclxuICB9XHJcbn1cclxuIl19