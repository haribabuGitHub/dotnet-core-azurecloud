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
                case EAction.NOSELECTEDROW:
                    switch (_this.selectedTab) {
                        case EUserLookupOptions.MyUsers:
                        case EUserLookupOptions.Users:
                            _this.messageService.Error(_this.resources.usersselectionerror);
                            break;
                        case EUserLookupOptions.Groups:
                            _this.messageService.Error(_this.resources.groupsselectionerror);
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
                                        if (response == true) {
                                            returnValue = false;
                                        }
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
            this.registerOnChangeFn(this.resultValue);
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
                    selector: 'assureclaims-common-user-lookup',
                    template: "<assureclaims-common-baselookup [id]=\"gridId\" [lookuptype]=\"lookupType\" (lookupEvent)=\"lookupEvent($event)\" [customtoolbar]=\"true\" [mode]=\"mode\" [label]=\"label\" [key]=\"key\" [required]=\"required\" [(result)]=\"result\" [gridmode]=\"gridMode\" [sourcerequest]=\"gridRequest\"\r\n    [gridstaterequest]=\"gridStateRequest\" [enablequicklookup]=\"enableQuickLookup\" [quicklookuprequest]=\"quickLookupRequest\" [setSelectionResult]=\"setResult\" [disabled]=\"disabled\" [node]=\"rowIdentity\" [lookupGridEvent]=\"gridEventResponse\" [resourcerequest]=\"resourceRequest\"\r\n    [displayfn]=\"displayFn\" #baseLookup>\r\n    <ng-container content=\"toolbar\">\r\n        <mat-tab-group animationDuration=\"900ms\" class=\"hidden-tab-content tabs-holder\" [(selectedIndex)]=\"selectedIndex\" (selectedTabChange)=\"tabSelection($event)\">\r\n            <mat-tab *ngFor=\"let userlookupoption of userlookupoptions;\" [label]=\"userlookupoption\">\r\n                <ng-template *ngIf=\"userlookupoption == 0\" mat-tab-label>\r\n                    <mat-icon style=\"margin-right: 10px;\">emoji_people</mat-icon>\r\n                    <span>{{resources?.lblMyUsers}}</span>\r\n                </ng-template>\r\n                <ng-template *ngIf=\"userlookupoption == 1\" mat-tab-label>\r\n                    <mat-icon style=\"margin-right: 10px;\">person</mat-icon>\r\n                    <span>{{resources?.lblUsers}}</span>\r\n                </ng-template>\r\n                <ng-template *ngIf=\"userlookupoption == 2\" mat-tab-label>\r\n                    <mat-icon style=\"margin-right: 10px;\">group</mat-icon>\r\n                    <span>{{resources?.lblGroups}}</span>\r\n                </ng-template>\r\n            </mat-tab>\r\n        </mat-tab-group>\r\n    </ng-container>\r\n</assureclaims-common-baselookup>",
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoidXNlcmxvb2t1cC5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9hc3N1cmVjbGFpbXMtY29tbW9uLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvbG9va3VwL3VzZXJsb29rdXAvdXNlcmxvb2t1cC5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7O0FBQUEsT0FBTyxFQUFFLFNBQVMsRUFBYyxTQUFTLEVBQVUsS0FBSyxFQUFFLE1BQU0sRUFBRSxZQUFZLEVBQUUsVUFBVSxFQUFFLGlCQUFpQixFQUFFLE1BQU0sZUFBZSxDQUFDO0FBQ3JJLE9BQU8sRUFBWSxPQUFPLEVBQUUsT0FBTyxFQUFFLE1BQU0sNkNBQTZDLENBQUM7QUFFekYsT0FBTyxFQUFFLFdBQVcsRUFBRSxJQUFJLEVBQUUsUUFBUSxFQUFFLGtCQUFrQixFQUFFLE1BQU0sK0JBQStCLENBQUM7QUFFaEcsT0FBTyxFQUFFLG1CQUFtQixFQUFFLE1BQU0sb0NBQW9DLENBQUM7QUFDekUsT0FBTyxFQUFFLGFBQWEsRUFBRSxNQUFNLHFCQUFxQixDQUFDO0FBQ3BELE9BQU8sRUFBd0IsaUJBQWlCLEVBQUUsTUFBTSxnQkFBZ0IsQ0FBQztBQUN6RSxPQUFPLEVBQUUsTUFBTSxFQUFFLE1BQU0sOEJBQThCLENBQUM7QUFDdEQsT0FBTyxFQUFFLFNBQVMsRUFBRSxNQUFNLGlDQUFpQyxDQUFDO0FBQzVELE9BQU8sRUFBRSxhQUFhLEVBQUUsTUFBTSx5Q0FBeUMsQ0FBQztBQUV4RSxPQUFPLEVBQUUsY0FBYyxFQUFFLE1BQU0sNkNBQTZDLENBQUM7QUFHN0U7SUFZeUMsK0NBQWE7SUErQ3BELDZCQUFvQixrQkFBMEIsRUFBVSxhQUE0QixFQUFVLGNBQThCO1FBQTVILFlBQ0UsaUJBQU8sU0FDUjtRQUZtQix3QkFBa0IsR0FBbEIsa0JBQWtCLENBQVE7UUFBVSxtQkFBYSxHQUFiLGFBQWEsQ0FBZTtRQUFVLG9CQUFjLEdBQWQsY0FBYyxDQUFnQjtRQTFDdkcsZ0JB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O0lBQzNCLHFDQUFvQjs7SUFDcEIsMENBQXlCOztJQUN6Qix3Q0FBZTs7SUFDZixpREFBNkI7O0lBQzdCLGdEQUFtQzs7SUFVbkMsaURBQW9DOztJQUNwQyxnREFBOEI7O0lBRTlCLDBDQWlCRTs7SUFFRiw2Q0FNQzs7SUFFRCwyQ0FNQzs7SUFFRCw0Q0FNQzs7SUFFRCwyQ0FtQkM7O0lBRUQsZ0RBcUNDOztJQUVELHdDQU1DOztJQUVELHdDQTBCQzs7Ozs7SUFySlcsaURBQWtDOzs7OztJQUFFLDRDQUFvQzs7Ozs7SUFBRSw2Q0FBc0MiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBDb21wb25lbnQsIEVsZW1lbnRSZWYsIFZpZXdDaGlsZCwgT25Jbml0LCBJbnB1dCwgT3V0cHV0LCBFdmVudEVtaXR0ZXIsIGZvcndhcmRSZWYsIFZpZXdFbmNhcHN1bGF0aW9uIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IElSZXF1ZXN0LCBFTWV0aG9kLCBFQWN0aW9uIH0gZnJvbSAnLi4vLi4vLi4vbW9kZWxzL3N0YXJ0dXAvY29uZmlndXJhdGlvbi5tb2RlbCc7XHJcbmltcG9ydCB7IEh0dHBQYXJhbXMgfSBmcm9tICdAYW5ndWxhci9jb21tb24vaHR0cCc7XHJcbmltcG9ydCB7IEVMb29rdXBUeXBlLCBNb2RlLCBHcmlkTW9kZSwgRVVzZXJMb29rdXBPcHRpb25zIH0gZnJvbSAnLi4vLi4vLi4vbW9kZWxzL2xvb2t1cC9sb29rdXAnO1xyXG5pbXBvcnQgeyBJVXNlcnMgfSBmcm9tICcuLi8uLi8uLi9tb2RlbHMvbG9va3VwL2xvb2t1cC5tb2RlbCc7XHJcbmltcG9ydCB7IEJhc2Vsb29rdXBDb21wb25lbnQgfSBmcm9tICcuLi9iYXNlbG9va3VwL2Jhc2Vsb29rdXAuY29tcG9uZW50JztcclxuaW1wb3J0IHsgQmFzZUNvbXBvbmVudCB9IGZyb20gJy4uLy4uL2Jhc2Vjb21wb25lbnQnO1xyXG5pbXBvcnQgeyBDb250cm9sVmFsdWVBY2Nlc3NvciwgTkdfVkFMVUVfQUNDRVNTT1IgfSBmcm9tICdAYW5ndWxhci9mb3Jtcyc7XHJcbmltcG9ydCB7IEhlbHBlciB9IGZyb20gJy4uLy4uLy4uL2hlbHBlcnMvZ3JpZC9oZWxwZXInO1xyXG5pbXBvcnQgeyBFdmVudFR5cGUgfSBmcm9tICcuLi8uLi8uLi9tb2RlbHMvZ3JpZC9ncmlkLm1vZGVsJztcclxuaW1wb3J0IHsgTG9va3VwU2VydmljZSB9IGZyb20gJy4uLy4uLy4uL3NlcnZpY2VzL2xvb2t1cC9sb29rdXAuc2VydmljZSc7XHJcbmltcG9ydCB7IE9ic2VydmFibGUgfSBmcm9tICdyeGpzJztcclxuaW1wb3J0IHsgTWVzc2FnZVNlcnZpY2UgfSBmcm9tICcuLy4uLy4uLy4uL3NlcnZpY2VzL3RvYXN0ZXIvbWVzc2FnZS5zZXJ2aWNlJztcclxuaW1wb3J0IHsgQWN0aW9uIH0gZnJvbSAncnhqcy9pbnRlcm5hbC9zY2hlZHVsZXIvQWN0aW9uJztcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiAnYXNzdXJlY2xhaW1zLWNvbW1vbi11c2VyLWxvb2t1cCcsXHJcbiAgdGVtcGxhdGVVcmw6ICcuL3VzZXJsb29rdXAuY29tcG9uZW50Lmh0bWwnLFxyXG4gIHN0eWxlVXJsczogWycuL3VzZXJsb29rdXAuY29tcG9uZW50LnNjc3MnXSxcclxuICBlbmNhcHN1bGF0aW9uOiBWaWV3RW5jYXBzdWxhdGlvbi5Ob25lLFxyXG4gIHByb3ZpZGVyczogW3tcclxuICAgIHByb3ZpZGU6IE5HX1ZBTFVFX0FDQ0VTU09SLFxyXG4gICAgdXNlRXhpc3Rpbmc6IGZvcndhcmRSZWYoKCkgPT4gVXNlckxvb2t1cENvbXBvbmVudCksXHJcbiAgICBtdWx0aTogdHJ1ZSxcclxuXHJcbiAgfV1cclxufSlcclxuZXhwb3J0IGNsYXNzIFVzZXJMb29rdXBDb21wb25lbnQgZXh0ZW5kcyBCYXNlQ29tcG9uZW50IGltcGxlbWVudHMgQ29udHJvbFZhbHVlQWNjZXNzb3Ige1xyXG5cclxuICBAVmlld0NoaWxkKCdiYXNlTG9va3VwJywgeyBzdGF0aWM6IGZhbHNlIH0pIGJhc2VMb29rdXA6IEJhc2Vsb29rdXBDb21wb25lbnQ8SVVzZXJzIHwgQXJyYXk8SVVzZXJzPj47O1xyXG5cclxuICBASW5wdXQoJ2lkJykgaWQ6IHN0cmluZztcclxuICBASW5wdXQoJ2xvb2t1cHR5cGUnKSBsb29rdXBUeXBlOiBFTG9va3VwVHlwZSA9IEVMb29rdXBUeXBlLk1VTFRJO1xyXG4gIEBJbnB1dCgnbW9kZScpIG1vZGU6IE1vZGUgPSBNb2RlLkdSSUQ7XHJcbiAgQElucHV0KCdncmlkbW9kZScpIGdyaWRNb2RlOiBHcmlkTW9kZSA9IEdyaWRNb2RlLk1PREFsO1xyXG4gIEBJbnB1dCgnbGFiZWwnKSBsYWJlbDogc3RyaW5nO1xyXG4gIEBJbnB1dCgna2V5Jykga2V5OiBzdHJpbmc7XHJcbiAgQElucHV0KCdpc3JlcXVpcmVkJykgcmVxdWlyZWQ6IGJvb2xlYW47XHJcbiAgQElucHV0KCdteXVzZXJncmlkcmVxdWVzdCcpIG15VXNlckdyaWRSZXF1ZXN0OiBJUmVxdWVzdDtcclxuICBASW5wdXQoJ3VzZXJncmlkcmVxdWVzdCcpIHVzZXJHcmlkUmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgQElucHV0KCdncm91cGdyaWRyZXF1ZXN0JykgZ3JvdXBHcmlkUmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgQElucHV0KCd1c2VyZ3JpZHN0YXRlcmVxdWVzdCcpIHVzZXJHcmlkU3RhdGVSZXF1ZXN0OiBJUmVxdWVzdDtcclxuICBASW5wdXQoJ2dyb3VwZ3JpZHN0YXRlcmVxdWVzdCcpIGdyb3VwR3JpZFN0YXRlUmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgQElucHV0KCdyZXNvdXJjZXJlcXVlc3QnKSByZXNvdXJjZVJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIEBJbnB1dCgnbG9va3VwcmVzb3VyY2VyZXF1ZXN0JykgbG9va3VwUmVzb3VyY2VSZXF1ZXN0OiBJUmVxdWVzdDtcclxuICBASW5wdXQoJ2Rpc2FibGVkJykgZGlzYWJsZWQ6IGZhbHNlO1xyXG4gIEBJbnB1dCgndXNlcmxvb2t1cG9wdGlvbnMnKSB1c2VybG9va3Vwb3B0aW9uczogQXJyYXk8RVVzZXJMb29rdXBPcHRpb25zPiA9IFtFVXNlckxvb2t1cE9wdGlvbnMuTXlVc2VycywgRVVzZXJMb29rdXBPcHRpb25zLlVzZXJzLCBFVXNlckxvb2t1cE9wdGlvbnMuR3JvdXBzXTtcclxuICBAT3V0cHV0KClcclxuICByZXN1bHRDaGFuZ2U6IEV2ZW50RW1pdHRlcjxJVXNlcnMgfCBBcnJheTxJVXNlcnM+PiA9IG5ldyBFdmVudEVtaXR0ZXI8SVVzZXJzIHwgQXJyYXk8SVVzZXJzPj4oKTtcclxuXHJcbiAgQElucHV0KClcclxuICBnZXQgcmVzdWx0KCkge1xyXG4gICAgcmV0dXJuIHRoaXMucmVzdWx0VmFsdWU7XHJcbiAgfVxyXG5cclxuICBzZXQgcmVzdWx0KHZhbCkge1xyXG4gICAgdGhpcy5yZXN1bHRWYWx1ZSA9IHZhbDtcclxuICAgIHRoaXMucmVzdWx0Q2hhbmdlLmVtaXQodGhpcy5yZXN1bHRWYWx1ZSk7XHJcbiAgICB0aGlzLnJlZ2lzdGVyT25DaGFuZ2VGbih0aGlzLnJlc3VsdFZhbHVlKTtcclxuICB9XHJcblxyXG4gIHJlc3VsdFZhbHVlO1xyXG4gIHNlbGVjdGVkSW5kZXg6IG51bWJlciA9IDA7XHJcbiAgc2VsZWN0ZWRUYWI6IEVVc2VyTG9va3VwT3B0aW9ucztcclxuICBhbGxvd015VXNlcnM6IGJvb2xlYW4gPSBmYWxzZTtcclxuICBhbGxvd1VzZXJzOiBib29sZWFuID0gZmFsc2U7XHJcbiAgYWxsb3dHcm91cHM6IGJvb2xlYW4gPSBmYWxzZTtcclxuICBncmlkUmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgZ3JpZFN0YXRlUmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgZ3JpZElkOiBzdHJpbmcgPSAnJztcclxuICByb3dJZGVudGl0eTogc3RyaW5nID0gJyc7XHJcbiAgcmVzb3VyY2VzOiBhbnk7XHJcbiAgcXVpY2tMb29rdXBSZXF1ZXN0OiBJUmVxdWVzdDtcclxuICBlbmFibGVRdWlja0xvb2t1cDogYm9vbGVhbiA9IGZhbHNlO1xyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgY29tbW9uU2VydmljZUV2ZW50OiBIZWxwZXIsIHByaXZhdGUgbG9va3VwU2VydmljZTogTG9va3VwU2VydmljZSwgcHJpdmF0ZSBtZXNzYWdlU2VydmljZTogTWVzc2FnZVNlcnZpY2UpIHtcclxuICAgIHN1cGVyKCk7XHJcbiAgfVxyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICAgIHRoaXMuVXBkYXRlTG9va3VwT3B0aW9ucygpO1xyXG4gICAgdGhpcy5HZXRMb29rdXBSZXNvdXJjZXMoKTtcclxuICB9XHJcblxyXG4gIHJlZ2lzdGVyT25DaGFuZ2VGbiA9ICh2YWx1ZSkgPT4geyB9O1xyXG4gIHJlZ2lzdGVyT25Ub3VjaEZuID0gKCkgPT4geyB9O1xyXG5cclxuICBsb29rdXBFdmVudCA9ICh2YWx1ZSkgPT4ge1xyXG4gICAgc3dpdGNoICh2YWx1ZSkge1xyXG4gICAgICBjYXNlIEVBY3Rpb24uTk9TRUxFQ1RFRFJPVzpcclxuICAgICAgICBzd2l0Y2ggKHRoaXMuc2VsZWN0ZWRUYWIpIHtcclxuICAgICAgICAgIGNhc2UgRVVzZXJMb29rdXBPcHRpb25zLk15VXNlcnM6XHJcbiAgICAgICAgICBjYXNlIEVVc2VyTG9va3VwT3B0aW9ucy5Vc2VyczpcclxuICAgICAgICAgICAgdGhpcy5tZXNzYWdlU2VydmljZS5FcnJvcih0aGlzLnJlc291cmNlcy51c2Vyc3NlbGVjdGlvbmVycm9yKTtcclxuICAgICAgICAgICAgYnJlYWs7XHJcbiAgICAgICAgICBjYXNlIEVVc2VyTG9va3VwT3B0aW9ucy5Hcm91cHM6XHJcbiAgICAgICAgICAgIHRoaXMubWVzc2FnZVNlcnZpY2UuRXJyb3IodGhpcy5yZXNvdXJjZXMuZ3JvdXBzc2VsZWN0aW9uZXJyb3IpO1xyXG4gICAgICAgICAgICBicmVhaztcclxuICAgICAgICB9XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGNhc2UgRUFjdGlvbi5QQU5FTE9QRU46XHJcbiAgICAgICAgdGhpcy5zZWxlY3RlZEluZGV4ID0gMDtcclxuICAgICAgICBicmVhaztcclxuICAgIH1cclxuICB9O1xyXG5cclxuICBnZXRNeVVzZXJzTGlzdCA9ICgpID0+IHtcclxuICAgIHRoaXMuZ3JpZFN0YXRlUmVxdWVzdCA9IHRoaXMudXNlckdyaWRTdGF0ZVJlcXVlc3Q7XHJcbiAgICB0aGlzLmdyaWRJZCA9IFwibXl1c2Vyc2dyaWRcIjtcclxuICAgIHRoaXMucm93SWRlbnRpdHkgPSBcInVzZXJzXCI7XHJcbiAgICB0aGlzLmdyaWRSZXF1ZXN0ID0gdGhpcy5teVVzZXJHcmlkUmVxdWVzdDtcclxuICAgIHRoaXMuc2VsZWN0ZWRUYWIgPSBFVXNlckxvb2t1cE9wdGlvbnMuTXlVc2VycztcclxuICB9XHJcblxyXG4gIGdldFVzZXJzTGlzdCA9ICgpID0+IHtcclxuICAgIHRoaXMuZ3JpZFN0YXRlUmVxdWVzdCA9IHRoaXMudXNlckdyaWRTdGF0ZVJlcXVlc3Q7XHJcbiAgICB0aGlzLmdyaWRJZCA9IFwidXNlcnNncmlkXCI7XHJcbiAgICB0aGlzLnJvd0lkZW50aXR5ID0gXCJ1c2Vyc1wiO1xyXG4gICAgdGhpcy5ncmlkUmVxdWVzdCA9IHRoaXMudXNlckdyaWRSZXF1ZXN0O1xyXG4gICAgdGhpcy5zZWxlY3RlZFRhYiA9IEVVc2VyTG9va3VwT3B0aW9ucy5Vc2VycztcclxuICB9XHJcblxyXG4gIGdldEdyb3Vwc0xpc3QgPSAoKSA9PiB7XHJcbiAgICB0aGlzLmdyaWRTdGF0ZVJlcXVlc3QgPSB0aGlzLmdyb3VwR3JpZFN0YXRlUmVxdWVzdDtcclxuICAgIHRoaXMuZ3JpZElkID0gXCJncm91cHNncmlkXCI7XHJcbiAgICB0aGlzLnJvd0lkZW50aXR5ID0gXCJncm91cHNcIjtcclxuICAgIHRoaXMuZ3JpZFJlcXVlc3QgPSB0aGlzLmdyb3VwR3JpZFJlcXVlc3Q7XHJcbiAgICB0aGlzLnNlbGVjdGVkVGFiID0gRVVzZXJMb29rdXBPcHRpb25zLkdyb3VwcztcclxuICB9XHJcblxyXG4gIHRhYlNlbGVjdGlvbiA9ICh0YWJJbmZvKSA9PiB7XHJcbiAgICBpZiAodGFiSW5mbyAmJiB0YWJJbmZvLnRhYikge1xyXG4gICAgICBsZXQgdGFiTGFiZWwgPSB0YWJJbmZvLnRhYi50ZXh0TGFiZWw7XHJcbiAgICAgIHRoaXMuYmFzZUxvb2t1cC5zaG93R3JpZCA9IGZhbHNlO1xyXG4gICAgICBzd2l0Y2ggKHRhYkxhYmVsKSB7XHJcbiAgICAgICAgY2FzZSBFVXNlckxvb2t1cE9wdGlvbnMuTXlVc2VyczpcclxuICAgICAgICAgIHRoaXMuZ2V0TXlVc2Vyc0xpc3QoKTtcclxuICAgICAgICAgIGJyZWFrO1xyXG4gICAgICAgIGNhc2UgRVVzZXJMb29rdXBPcHRpb25zLlVzZXJzOlxyXG4gICAgICAgICAgdGhpcy5nZXRVc2Vyc0xpc3QoKTtcclxuICAgICAgICAgIGJyZWFrO1xyXG4gICAgICAgIGNhc2UgRVVzZXJMb29rdXBPcHRpb25zLkdyb3VwczpcclxuICAgICAgICAgIHRoaXMuZ2V0R3JvdXBzTGlzdCgpO1xyXG4gICAgICAgICAgYnJlYWs7XHJcbiAgICAgIH1cclxuICAgICAgdGhpcy5zZWxlY3RlZEluZGV4ID0gdGFiSW5mby5pbmRleDtcclxuICAgICAgc2V0VGltZW91dCgoKSA9PiB7IHRoaXMuYmFzZUxvb2t1cC5zaG93R3JpZCA9IHRydWUgfSk7XHJcbiAgICAgIC8vdGhpcy5iYXNlTG9va3VwLnJlbG9hZExvb2t1cEdyaWQoKTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIGdyaWRFdmVudFJlc3BvbnNlID0gKGV2KTogYm9vbGVhbiA9PiB7XHJcbiAgICBsZXQgcmV0dXJuVmFsdWUgPSBmYWxzZTtcclxuICAgIHN3aXRjaCAoZXYuZXZlbnR0eXBlKSB7XHJcbiAgICAgIGNhc2UgRXZlbnRUeXBlLkNMSUNLOlxyXG4gICAgICAgIGlmIChldi5jZWxsICYmIGV2LmNlbGwuY29sSWQgPT0gJ2lzRmF2b3JpdGUnKSB7XHJcbiAgICAgICAgICBjb25zdCByb3cgPSBldi5kYXRhO1xyXG4gICAgICAgICAgaWYgKHJvdyAmJiByb3cuX29wdGlvbnMgJiYgcm93Ll9vcHRpb25zLmxpbmtzKSB7XHJcbiAgICAgICAgICAgIGxldCBsaW5rID0gcm93Ll9vcHRpb25zLmxpbmtzLmZpbHRlcigoeCkgPT4gKHgucmVsICYmIHgucmVsLnRvTG93ZXJDYXNlKCkgPT09ICd1cGRhdGUnICYmIHgubWV0aG9kICYmIHgubWV0aG9kLnRvTG93ZXJDYXNlKCkgPT09ICdwYXRjaCcpKTtcclxuICAgICAgICAgICAgaWYgKGxpbmsubGVuZ3RoID4gMCkge1xyXG4gICAgICAgICAgICAgIGxldCByZXF1ZXN0OiBJUmVxdWVzdCA9IHtcclxuICAgICAgICAgICAgICAgIHVybDogbGlua1swXS5ocmVmLFxyXG4gICAgICAgICAgICAgICAgbWV0aG9kdHlwZTogRU1ldGhvZC5QQVRDSCxcclxuICAgICAgICAgICAgICAgIGJvZHk6IHtcclxuICAgICAgICAgICAgICAgICAgSXNGYXZvcml0ZTogcm93LmlzRmF2b3JpdGVcclxuICAgICAgICAgICAgICAgIH1cclxuICAgICAgICAgICAgICB9O1xyXG4gICAgICAgICAgICAgIHRoaXMubG9va3VwU2VydmljZS51cGRhdGVGYXZvcml0ZVVzZXIocmVxdWVzdCkuc3Vic2NyaWJlKChyZXNwb25zZSkgPT4ge1xyXG4gICAgICAgICAgICAgICAgaWYgKHRoaXMuc2VsZWN0ZWRUYWIgPT0gRVVzZXJMb29rdXBPcHRpb25zLk15VXNlcnMpIHtcclxuICAgICAgICAgICAgICAgICAgdGhpcy5iYXNlTG9va3VwLnNob3dHcmlkID0gZmFsc2U7XHJcbiAgICAgICAgICAgICAgICAgIGlmIChyZXNwb25zZSA9PSB0cnVlKSB7XHJcbiAgICAgICAgICAgICAgICAgICAgcmV0dXJuVmFsdWUgPSBmYWxzZTtcclxuICAgICAgICAgICAgICAgICAgfVxyXG4gICAgICAgICAgICAgICAgICBzZXRUaW1lb3V0KCgpID0+IHsgdGhpcy5iYXNlTG9va3VwLnNob3dHcmlkID0gdHJ1ZSB9LCAxMDApO1xyXG4gICAgICAgICAgICAgICAgfVxyXG4gICAgICAgICAgICAgIH0pO1xyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG4gICAgICAgIGVsc2Uge1xyXG4gICAgICAgICAgcmV0dXJuVmFsdWUgPSB0cnVlO1xyXG4gICAgICAgIH1cclxuICAgICAgICBicmVhaztcclxuICAgICAgZGVmYXVsdDpcclxuICAgICAgICByZXR1cm5WYWx1ZSA9IHRydWU7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICB9XHJcbiAgICByZXR1cm4gcmV0dXJuVmFsdWU7XHJcbiAgfVxyXG5cclxuICBkaXNwbGF5Rm4gPSAodXNlcjogSVVzZXJzKSA9PiB7XHJcbiAgICBpZiAodXNlciAmJiB1c2VyLm5hbWUpIHtcclxuICAgICAgcmV0dXJuIHVzZXIubmFtZTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHJldHVybiAnJztcclxuICAgIH1cclxuICB9XHJcblxyXG4gIHNldFJlc3VsdCA9ICh2YWwsIGJhc2VSZXN1bHQpID0+IHtcclxuICAgIHZhciByZXN1bHRWYWx1ZXMgPSBbXTtcclxuICAgIHN3aXRjaCAodGhpcy5sb29rdXBUeXBlKSB7XHJcbiAgICAgIGNhc2UgRUxvb2t1cFR5cGUuTVVMVEk6XHJcbiAgICAgICAgaWYgKCF0aGlzLnJlc3VsdFZhbHVlIHx8IChiYXNlUmVzdWx0ID09IG51bGwgfHwgYmFzZVJlc3VsdC5sZW5ndGggPT0gMCkpIHtcclxuICAgICAgICAgIHRoaXMucmVzdWx0VmFsdWUgPSBbXTtcclxuICAgICAgICB9XHJcbiAgICAgICAgaWYgKHZhbC5jb25zdHJ1Y3RvciA9PT0gQXJyYXkpIHtcclxuICAgICAgICAgIHZhbC5mb3JFYWNoKGVsZW1lbnQgPT4ge1xyXG4gICAgICAgICAgICBjb25zdCBmaWx0ZXJlZFZhbHVlID0gdGhpcy5yZXN1bHRWYWx1ZS5maWx0ZXIoKHgpID0+ICh4LmlkID09PSBlbGVtZW50LmlkICYmICh4LnR5cGUgIT0gbnVsbCAmJiBlbGVtZW50LnR5cGUgIT0gbnVsbCAmJiB4LnR5cGUudG9Mb3dlckNhc2UoKSA9PT0gZWxlbWVudC50eXBlLnRvTG93ZXJDYXNlKCkpKSk7XHJcbiAgICAgICAgICAgIGlmIChmaWx0ZXJlZFZhbHVlID09IG51bGwgfHwgKGZpbHRlcmVkVmFsdWUgIT0gbnVsbCAmJiBmaWx0ZXJlZFZhbHVlLmxlbmd0aCA9PT0gMCkgJiYgZWxlbWVudCAhPSBudWxsICYmIGVsZW1lbnQuaWQgPiAwKSB7XHJcbiAgICAgICAgICAgICAgcmVzdWx0VmFsdWVzLnB1c2goZWxlbWVudCk7XHJcbiAgICAgICAgICAgIH1cclxuICAgICAgICAgIH0pO1xyXG4gICAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgICBjb25zdCBmaWx0ZXJlZFZhbHVlID0gdGhpcy5yZXN1bHRWYWx1ZS5maWx0ZXIoKHgpID0+ICh4LmlkID09PSB2YWwuaWQgJiYgeC50eXBlID09PSB2YWwudHlwZSkpO1xyXG4gICAgICAgICAgaWYgKCFmaWx0ZXJlZFZhbHVlICYmIHZhbC5pZCA+IDApIHtcclxuICAgICAgICAgICAgcmVzdWx0VmFsdWVzLnB1c2godmFsKTtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGRlZmF1bHQ6XHJcbiAgICAgICAgcmVzdWx0VmFsdWVzID0gdmFsICE9IG51bGwgJiYgdmFsLmlkID4gMCA/IHZhbCA6IHJlc3VsdFZhbHVlcztcclxuICAgICAgICBicmVhaztcclxuICAgIH1cclxuICAgIHJldHVybiByZXN1bHRWYWx1ZXM7XHJcbiAgfVxyXG5cclxuICB3cml0ZVZhbHVlKHZhbDogYW55KTogdm9pZCB7XHJcbiAgICBpZiAodmFsKVxyXG4gICAgICB0aGlzLnJlc3VsdFZhbHVlID0gdmFsO1xyXG4gICAgZWxzZVxyXG4gICAgICB0aGlzLnJlc3VsdFZhbHVlID0gdGhpcy5sb29rdXBUeXBlID09PSBFTG9va3VwVHlwZS5NVUxUSSA/IFtdIDoge307XHJcbiAgfVxyXG5cclxuICByZWdpc3Rlck9uQ2hhbmdlKGZuOiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMucmVnaXN0ZXJPbkNoYW5nZUZuID0gZm47XHJcbiAgfVxyXG5cclxuICByZWdpc3Rlck9uVG91Y2hlZChmbjogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLnJlZ2lzdGVyT25Ub3VjaEZuID0gZm47XHJcbiAgfVxyXG5cclxuICBzZXREaXNhYmxlZFN0YXRlKHZhbHVlKTogdm9pZCB7XHJcbiAgICB0aGlzLmRpc2FibGVkID0gdmFsdWU7XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIFVwZGF0ZUxvb2t1cE9wdGlvbnMoKTogdm9pZCB7XHJcbiAgICB0aGlzLnVzZXJsb29rdXBvcHRpb25zLmZvckVhY2gob3B0aW9uID0+IHtcclxuICAgICAgc3dpdGNoIChvcHRpb24pIHtcclxuICAgICAgICBjYXNlIEVVc2VyTG9va3VwT3B0aW9ucy5NeVVzZXJzOlxyXG4gICAgICAgICAgdGhpcy5hbGxvd015VXNlcnMgPSB0cnVlO1xyXG4gICAgICAgICAgYnJlYWs7XHJcbiAgICAgICAgY2FzZSBFVXNlckxvb2t1cE9wdGlvbnMuVXNlcnM6XHJcbiAgICAgICAgICB0aGlzLmFsbG93VXNlcnMgPSB0cnVlO1xyXG4gICAgICAgICAgYnJlYWs7XHJcbiAgICAgICAgY2FzZSBFVXNlckxvb2t1cE9wdGlvbnMuR3JvdXBzOlxyXG4gICAgICAgICAgdGhpcy5hbGxvd0dyb3VwcyA9IHRydWU7XHJcbiAgICAgICAgICBicmVhaztcclxuICAgICAgfVxyXG4gICAgfSk7XHJcbiAgICBpZiAodGhpcy51c2VybG9va3Vwb3B0aW9ucy5pbmRleE9mKEVVc2VyTG9va3VwT3B0aW9ucy5NeVVzZXJzKSA+PSAwKVxyXG4gICAgICB0aGlzLmdldE15VXNlcnNMaXN0KCk7XHJcbiAgICBlbHNlIGlmICh0aGlzLnVzZXJsb29rdXBvcHRpb25zLmluZGV4T2YoRVVzZXJMb29rdXBPcHRpb25zLlVzZXJzKSA+PSAwKVxyXG4gICAgICB0aGlzLmdldFVzZXJzTGlzdCgpO1xyXG4gICAgZWxzZSBpZiAodGhpcy51c2VybG9va3Vwb3B0aW9ucy5pbmRleE9mKEVVc2VyTG9va3VwT3B0aW9ucy5Hcm91cHMpID49IDApXHJcbiAgICAgIHRoaXMuZ2V0R3JvdXBzTGlzdCgpO1xyXG4gICAgdGhpcy5zZWxlY3RlZEluZGV4ID0gMDtcclxuICAgIGlmICh0aGlzLnVzZXJHcmlkUmVxdWVzdCkge1xyXG4gICAgICB0aGlzLmVuYWJsZVF1aWNrTG9va3VwID0gdHJ1ZTtcclxuICAgICAgdGhpcy5xdWlja0xvb2t1cFJlcXVlc3QgPSB0aGlzLnVzZXJHcmlkUmVxdWVzdDtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIHByaXZhdGUgR2V0TG9va3VwUmVzb3VyY2VzKCk6IHZvaWQge1xyXG4gICAgdGhpcy5sb29rdXBTZXJ2aWNlLmdldFJlc291cmNlKHRoaXMubG9va3VwUmVzb3VyY2VSZXF1ZXN0KS5zdWJzY3JpYmUoKHJlc291cmNlOiBhbnkpID0+IHtcclxuICAgICAgaWYgKHJlc291cmNlICYmIHJlc291cmNlLl9lbWJlZGRlZCAmJiByZXNvdXJjZS5fZW1iZWRkZWQucGFnZVJlc291cmNlcylcclxuICAgICAgICB0aGlzLnJlc291cmNlcyA9IHJlc291cmNlLl9lbWJlZGRlZC5wYWdlUmVzb3VyY2VzO1xyXG4gICAgfSk7XHJcbiAgfVxyXG59XHJcbiJdfQ==