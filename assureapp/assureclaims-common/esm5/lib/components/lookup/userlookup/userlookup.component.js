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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoidXNlcmxvb2t1cC5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9hc3N1cmVjbGFpbXMtY29tbW9uLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvbG9va3VwL3VzZXJsb29rdXAvdXNlcmxvb2t1cC5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7O0FBQUEsT0FBTyxFQUFFLFNBQVMsRUFBYyxTQUFTLEVBQVUsS0FBSyxFQUFFLE1BQU0sRUFBRSxZQUFZLEVBQUUsVUFBVSxFQUFFLGlCQUFpQixFQUFFLE1BQU0sZUFBZSxDQUFDO0FBQ3JJLE9BQU8sRUFBWSxPQUFPLEVBQUUsT0FBTyxFQUFFLE1BQU0sNkNBQTZDLENBQUM7QUFFekYsT0FBTyxFQUFFLFdBQVcsRUFBRSxJQUFJLEVBQUUsUUFBUSxFQUFFLGtCQUFrQixFQUFFLE1BQU0sK0JBQStCLENBQUM7QUFFaEcsT0FBTyxFQUFFLG1CQUFtQixFQUFFLE1BQU0sb0NBQW9DLENBQUM7QUFDekUsT0FBTyxFQUFFLGFBQWEsRUFBRSxNQUFNLHFCQUFxQixDQUFDO0FBQ3BELE9BQU8sRUFBd0IsaUJBQWlCLEVBQUUsTUFBTSxnQkFBZ0IsQ0FBQztBQUN6RSxPQUFPLEVBQUUsTUFBTSxFQUFFLE1BQU0sOEJBQThCLENBQUM7QUFDdEQsT0FBTyxFQUFFLFNBQVMsRUFBRSxNQUFNLGlDQUFpQyxDQUFDO0FBQzVELE9BQU8sRUFBRSxhQUFhLEVBQUUsTUFBTSx5Q0FBeUMsQ0FBQztBQUV4RSxPQUFPLEVBQUUsY0FBYyxFQUFFLE1BQU0sNkNBQTZDLENBQUM7QUFHN0U7SUFZeUMsK0NBQWE7SUFnRHBELDZCQUFvQixrQkFBMEIsRUFBVSxhQUE0QixFQUFVLGNBQThCO1FBQTVILFlBQ0UsaUJBQU8sU0FDUjtRQUZtQix3QkFBa0IsR0FBbEIsa0JBQWtCLENBQVE7UUFBVSxtQkFBYSxHQUFiLGFBQWEsQ0FBZTtRQUFVLG9CQUFjLEdBQWQsY0FBYyxDQUFnQjtRQTNDdkcsZ0JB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OztJQUM1QiwwQ0FBNkI7O0lBQzdCLDBDQUFzQjs7SUFDdEIsK0NBQTJCOztJQUMzQixxQ0FBb0I7O0lBQ3BCLDBDQUF5Qjs7SUFDekIsd0NBQWU7O0lBQ2YsaURBQTZCOztJQUM3QixnREFBbUM7O0lBVW5DLGlEQUFvQzs7SUFDcEMsZ0RBQThCOztJQUU5QiwwQ0FpQkU7O0lBRUYsNkNBTUM7O0lBRUQsMkNBTUM7O0lBRUQsNENBTUM7O0lBRUQsMkNBbUJDOztJQUVELGdEQXFDQzs7SUFFRCx3Q0FNQzs7SUFFRCx3Q0EwQkM7Ozs7O0lBckpXLGlEQUFrQzs7Ozs7SUFBRSw0Q0FBb0M7Ozs7O0lBQUUsNkNBQXNDIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgQ29tcG9uZW50LCBFbGVtZW50UmVmLCBWaWV3Q2hpbGQsIE9uSW5pdCwgSW5wdXQsIE91dHB1dCwgRXZlbnRFbWl0dGVyLCBmb3J3YXJkUmVmLCBWaWV3RW5jYXBzdWxhdGlvbiB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBJUmVxdWVzdCwgRU1ldGhvZCwgRUFjdGlvbiB9IGZyb20gJy4uLy4uLy4uL21vZGVscy9zdGFydHVwL2NvbmZpZ3VyYXRpb24ubW9kZWwnO1xyXG5pbXBvcnQgeyBIdHRwUGFyYW1zIH0gZnJvbSAnQGFuZ3VsYXIvY29tbW9uL2h0dHAnO1xyXG5pbXBvcnQgeyBFTG9va3VwVHlwZSwgTW9kZSwgR3JpZE1vZGUsIEVVc2VyTG9va3VwT3B0aW9ucyB9IGZyb20gJy4uLy4uLy4uL21vZGVscy9sb29rdXAvbG9va3VwJztcclxuaW1wb3J0IHsgSVVzZXJzIH0gZnJvbSAnLi4vLi4vLi4vbW9kZWxzL2xvb2t1cC9sb29rdXAubW9kZWwnO1xyXG5pbXBvcnQgeyBCYXNlbG9va3VwQ29tcG9uZW50IH0gZnJvbSAnLi4vYmFzZWxvb2t1cC9iYXNlbG9va3VwLmNvbXBvbmVudCc7XHJcbmltcG9ydCB7IEJhc2VDb21wb25lbnQgfSBmcm9tICcuLi8uLi9iYXNlY29tcG9uZW50JztcclxuaW1wb3J0IHsgQ29udHJvbFZhbHVlQWNjZXNzb3IsIE5HX1ZBTFVFX0FDQ0VTU09SIH0gZnJvbSAnQGFuZ3VsYXIvZm9ybXMnO1xyXG5pbXBvcnQgeyBIZWxwZXIgfSBmcm9tICcuLi8uLi8uLi9oZWxwZXJzL2dyaWQvaGVscGVyJztcclxuaW1wb3J0IHsgRXZlbnRUeXBlIH0gZnJvbSAnLi4vLi4vLi4vbW9kZWxzL2dyaWQvZ3JpZC5tb2RlbCc7XHJcbmltcG9ydCB7IExvb2t1cFNlcnZpY2UgfSBmcm9tICcuLi8uLi8uLi9zZXJ2aWNlcy9sb29rdXAvbG9va3VwLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBPYnNlcnZhYmxlIH0gZnJvbSAncnhqcyc7XHJcbmltcG9ydCB7IE1lc3NhZ2VTZXJ2aWNlIH0gZnJvbSAnLi8uLi8uLi8uLi9zZXJ2aWNlcy90b2FzdGVyL21lc3NhZ2Uuc2VydmljZSc7XHJcbmltcG9ydCB7IEFjdGlvbiB9IGZyb20gJ3J4anMvaW50ZXJuYWwvc2NoZWR1bGVyL0FjdGlvbic7XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogJ2Fzc3VyZWNsYWltcy1jb21tb24tdXNlci1sb29rdXAnLFxyXG4gIHRlbXBsYXRlVXJsOiAnLi91c2VybG9va3VwLmNvbXBvbmVudC5odG1sJyxcclxuICBzdHlsZVVybHM6IFsnLi91c2VybG9va3VwLmNvbXBvbmVudC5zY3NzJ10sXHJcbiAgZW5jYXBzdWxhdGlvbjogVmlld0VuY2Fwc3VsYXRpb24uTm9uZSxcclxuICBwcm92aWRlcnM6IFt7XHJcbiAgICBwcm92aWRlOiBOR19WQUxVRV9BQ0NFU1NPUixcclxuICAgIHVzZUV4aXN0aW5nOiBmb3J3YXJkUmVmKCgpID0+IFVzZXJMb29rdXBDb21wb25lbnQpLFxyXG4gICAgbXVsdGk6IHRydWUsXHJcblxyXG4gIH1dXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBVc2VyTG9va3VwQ29tcG9uZW50IGV4dGVuZHMgQmFzZUNvbXBvbmVudCBpbXBsZW1lbnRzIENvbnRyb2xWYWx1ZUFjY2Vzc29yIHtcclxuXHJcbiAgQFZpZXdDaGlsZCgnYmFzZUxvb2t1cCcsIHsgc3RhdGljOiBmYWxzZSB9KSBiYXNlTG9va3VwOiBCYXNlbG9va3VwQ29tcG9uZW50PElVc2VycyB8IEFycmF5PElVc2Vycz4+OztcclxuXHJcbiAgQElucHV0KCdpZCcpIGlkOiBzdHJpbmc7XHJcbiAgQElucHV0KCdsb29rdXB0eXBlJykgbG9va3VwVHlwZTogRUxvb2t1cFR5cGUgPSBFTG9va3VwVHlwZS5NVUxUSTtcclxuICBASW5wdXQoJ21vZGUnKSBtb2RlOiBNb2RlID0gTW9kZS5HUklEO1xyXG4gIEBJbnB1dCgnZ3JpZG1vZGUnKSBncmlkTW9kZTogR3JpZE1vZGUgPSBHcmlkTW9kZS5NT0RBbDtcclxuICBASW5wdXQoJ2xhYmVsJykgbGFiZWw6IHN0cmluZztcclxuICBASW5wdXQoJ2tleScpIGtleTogc3RyaW5nO1xyXG4gIEBJbnB1dCgnaXNyZXF1aXJlZCcpIHJlcXVpcmVkOiBib29sZWFuO1xyXG4gIEBJbnB1dCgnbXl1c2VyZ3JpZHJlcXVlc3QnKSBteVVzZXJHcmlkUmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgQElucHV0KCd1c2VyZ3JpZHJlcXVlc3QnKSB1c2VyR3JpZFJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIEBJbnB1dCgnZ3JvdXBncmlkcmVxdWVzdCcpIGdyb3VwR3JpZFJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIEBJbnB1dCgndXNlcmdyaWRzdGF0ZXJlcXVlc3QnKSB1c2VyR3JpZFN0YXRlUmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgQElucHV0KCdncm91cGdyaWRzdGF0ZXJlcXVlc3QnKSBncm91cEdyaWRTdGF0ZVJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIEBJbnB1dCgncmVzb3VyY2VyZXF1ZXN0JykgcmVzb3VyY2VSZXF1ZXN0OiBJUmVxdWVzdDtcclxuICBASW5wdXQoJ2xvb2t1cHJlc291cmNlcmVxdWVzdCcpIGxvb2t1cFJlc291cmNlUmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgQElucHV0KCdkaXNhYmxlZCcpIGRpc2FibGVkOiBmYWxzZTtcclxuICBASW5wdXQoJ3VzZXJsb29rdXBvcHRpb25zJykgdXNlcmxvb2t1cG9wdGlvbnM6IEFycmF5PEVVc2VyTG9va3VwT3B0aW9ucz4gPSBbRVVzZXJMb29rdXBPcHRpb25zLk15VXNlcnMsIEVVc2VyTG9va3VwT3B0aW9ucy5Vc2VycywgRVVzZXJMb29rdXBPcHRpb25zLkdyb3Vwc107XHJcbiAgQE91dHB1dCgpXHJcbiAgcmVzdWx0Q2hhbmdlOiBFdmVudEVtaXR0ZXI8SVVzZXJzIHwgQXJyYXk8SVVzZXJzPj4gPSBuZXcgRXZlbnRFbWl0dGVyPElVc2VycyB8IEFycmF5PElVc2Vycz4+KCk7XHJcblxyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IHJlc3VsdCgpIHtcclxuICAgIHJldHVybiB0aGlzLnJlc3VsdFZhbHVlO1xyXG4gIH1cclxuXHJcbiAgc2V0IHJlc3VsdCh2YWwpIHtcclxuICAgIGNvbnNvbGUubG9nKCdjYWxsIHVzZXIgbG9va3VwJyk7XHJcbiAgICB0aGlzLnJlc3VsdFZhbHVlID0gdmFsO1xyXG4gICAgdGhpcy5yZXN1bHRDaGFuZ2UuZW1pdCh0aGlzLnJlc3VsdFZhbHVlKTtcclxuICAgIHRoaXMucmVnaXN0ZXJPbkNoYW5nZUZuKHRoaXMucmVzdWx0VmFsdWUpO1xyXG4gIH1cclxuXHJcbiAgcmVzdWx0VmFsdWU7XHJcbiAgc2VsZWN0ZWRJbmRleDogbnVtYmVyID0gMDtcclxuICBzZWxlY3RlZFRhYjogRVVzZXJMb29rdXBPcHRpb25zO1xyXG4gIGFsbG93TXlVc2VyczogYm9vbGVhbiA9IGZhbHNlO1xyXG4gIGFsbG93VXNlcnM6IGJvb2xlYW4gPSBmYWxzZTtcclxuICBhbGxvd0dyb3VwczogYm9vbGVhbiA9IGZhbHNlO1xyXG4gIGdyaWRSZXF1ZXN0OiBJUmVxdWVzdDtcclxuICBncmlkU3RhdGVSZXF1ZXN0OiBJUmVxdWVzdDtcclxuICBncmlkSWQ6IHN0cmluZyA9ICcnO1xyXG4gIHJvd0lkZW50aXR5OiBzdHJpbmcgPSAnJztcclxuICByZXNvdXJjZXM6IGFueTtcclxuICBxdWlja0xvb2t1cFJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIGVuYWJsZVF1aWNrTG9va3VwOiBib29sZWFuID0gZmFsc2U7XHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSBjb21tb25TZXJ2aWNlRXZlbnQ6IEhlbHBlciwgcHJpdmF0ZSBsb29rdXBTZXJ2aWNlOiBMb29rdXBTZXJ2aWNlLCBwcml2YXRlIG1lc3NhZ2VTZXJ2aWNlOiBNZXNzYWdlU2VydmljZSkge1xyXG4gICAgc3VwZXIoKTtcclxuICB9XHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gICAgdGhpcy5VcGRhdGVMb29rdXBPcHRpb25zKCk7XHJcbiAgICB0aGlzLkdldExvb2t1cFJlc291cmNlcygpO1xyXG4gIH1cclxuXHJcbiAgcmVnaXN0ZXJPbkNoYW5nZUZuID0gKHZhbHVlKSA9PiB7IH07XHJcbiAgcmVnaXN0ZXJPblRvdWNoRm4gPSAoKSA9PiB7IH07XHJcblxyXG4gIGxvb2t1cEV2ZW50ID0gKHZhbHVlKSA9PiB7XHJcbiAgICBzd2l0Y2ggKHZhbHVlKSB7XHJcbiAgICAgIGNhc2UgRUFjdGlvbi5OT1NFTEVDVEVEUk9XOlxyXG4gICAgICAgIHN3aXRjaCAodGhpcy5zZWxlY3RlZFRhYikge1xyXG4gICAgICAgICAgY2FzZSBFVXNlckxvb2t1cE9wdGlvbnMuTXlVc2VyczpcclxuICAgICAgICAgIGNhc2UgRVVzZXJMb29rdXBPcHRpb25zLlVzZXJzOlxyXG4gICAgICAgICAgICB0aGlzLm1lc3NhZ2VTZXJ2aWNlLkVycm9yKHRoaXMucmVzb3VyY2VzLnVzZXJzc2VsZWN0aW9uZXJyb3IpO1xyXG4gICAgICAgICAgICBicmVhaztcclxuICAgICAgICAgIGNhc2UgRVVzZXJMb29rdXBPcHRpb25zLkdyb3VwczpcclxuICAgICAgICAgICAgdGhpcy5tZXNzYWdlU2VydmljZS5FcnJvcih0aGlzLnJlc291cmNlcy5ncm91cHNzZWxlY3Rpb25lcnJvcik7XHJcbiAgICAgICAgICAgIGJyZWFrO1xyXG4gICAgICAgIH1cclxuICAgICAgICBicmVhaztcclxuICAgICAgY2FzZSBFQWN0aW9uLlBBTkVMT1BFTjpcclxuICAgICAgICB0aGlzLnNlbGVjdGVkSW5kZXggPSAwO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgfVxyXG4gIH07XHJcblxyXG4gIGdldE15VXNlcnNMaXN0ID0gKCkgPT4ge1xyXG4gICAgdGhpcy5ncmlkU3RhdGVSZXF1ZXN0ID0gdGhpcy51c2VyR3JpZFN0YXRlUmVxdWVzdDtcclxuICAgIHRoaXMuZ3JpZElkID0gXCJteXVzZXJzZ3JpZFwiO1xyXG4gICAgdGhpcy5yb3dJZGVudGl0eSA9IFwidXNlcnNcIjtcclxuICAgIHRoaXMuZ3JpZFJlcXVlc3QgPSB0aGlzLm15VXNlckdyaWRSZXF1ZXN0O1xyXG4gICAgdGhpcy5zZWxlY3RlZFRhYiA9IEVVc2VyTG9va3VwT3B0aW9ucy5NeVVzZXJzO1xyXG4gIH1cclxuXHJcbiAgZ2V0VXNlcnNMaXN0ID0gKCkgPT4ge1xyXG4gICAgdGhpcy5ncmlkU3RhdGVSZXF1ZXN0ID0gdGhpcy51c2VyR3JpZFN0YXRlUmVxdWVzdDtcclxuICAgIHRoaXMuZ3JpZElkID0gXCJ1c2Vyc2dyaWRcIjtcclxuICAgIHRoaXMucm93SWRlbnRpdHkgPSBcInVzZXJzXCI7XHJcbiAgICB0aGlzLmdyaWRSZXF1ZXN0ID0gdGhpcy51c2VyR3JpZFJlcXVlc3Q7XHJcbiAgICB0aGlzLnNlbGVjdGVkVGFiID0gRVVzZXJMb29rdXBPcHRpb25zLlVzZXJzO1xyXG4gIH1cclxuXHJcbiAgZ2V0R3JvdXBzTGlzdCA9ICgpID0+IHtcclxuICAgIHRoaXMuZ3JpZFN0YXRlUmVxdWVzdCA9IHRoaXMuZ3JvdXBHcmlkU3RhdGVSZXF1ZXN0O1xyXG4gICAgdGhpcy5ncmlkSWQgPSBcImdyb3Vwc2dyaWRcIjtcclxuICAgIHRoaXMucm93SWRlbnRpdHkgPSBcImdyb3Vwc1wiO1xyXG4gICAgdGhpcy5ncmlkUmVxdWVzdCA9IHRoaXMuZ3JvdXBHcmlkUmVxdWVzdDtcclxuICAgIHRoaXMuc2VsZWN0ZWRUYWIgPSBFVXNlckxvb2t1cE9wdGlvbnMuR3JvdXBzO1xyXG4gIH1cclxuXHJcbiAgdGFiU2VsZWN0aW9uID0gKHRhYkluZm8pID0+IHtcclxuICAgIGlmICh0YWJJbmZvICYmIHRhYkluZm8udGFiKSB7XHJcbiAgICAgIGxldCB0YWJMYWJlbCA9IHRhYkluZm8udGFiLnRleHRMYWJlbDtcclxuICAgICAgdGhpcy5iYXNlTG9va3VwLnNob3dHcmlkID0gZmFsc2U7XHJcbiAgICAgIHN3aXRjaCAodGFiTGFiZWwpIHtcclxuICAgICAgICBjYXNlIEVVc2VyTG9va3VwT3B0aW9ucy5NeVVzZXJzOlxyXG4gICAgICAgICAgdGhpcy5nZXRNeVVzZXJzTGlzdCgpO1xyXG4gICAgICAgICAgYnJlYWs7XHJcbiAgICAgICAgY2FzZSBFVXNlckxvb2t1cE9wdGlvbnMuVXNlcnM6XHJcbiAgICAgICAgICB0aGlzLmdldFVzZXJzTGlzdCgpO1xyXG4gICAgICAgICAgYnJlYWs7XHJcbiAgICAgICAgY2FzZSBFVXNlckxvb2t1cE9wdGlvbnMuR3JvdXBzOlxyXG4gICAgICAgICAgdGhpcy5nZXRHcm91cHNMaXN0KCk7XHJcbiAgICAgICAgICBicmVhaztcclxuICAgICAgfVxyXG4gICAgICB0aGlzLnNlbGVjdGVkSW5kZXggPSB0YWJJbmZvLmluZGV4O1xyXG4gICAgICBzZXRUaW1lb3V0KCgpID0+IHsgdGhpcy5iYXNlTG9va3VwLnNob3dHcmlkID0gdHJ1ZSB9KTtcclxuICAgICAgLy90aGlzLmJhc2VMb29rdXAucmVsb2FkTG9va3VwR3JpZCgpO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgZ3JpZEV2ZW50UmVzcG9uc2UgPSAoZXYpOiBib29sZWFuID0+IHtcclxuICAgIGxldCByZXR1cm5WYWx1ZSA9IGZhbHNlO1xyXG4gICAgc3dpdGNoIChldi5ldmVudHR5cGUpIHtcclxuICAgICAgY2FzZSBFdmVudFR5cGUuQ0xJQ0s6XHJcbiAgICAgICAgaWYgKGV2LmNlbGwgJiYgZXYuY2VsbC5jb2xJZCA9PSAnaXNGYXZvcml0ZScpIHtcclxuICAgICAgICAgIGNvbnN0IHJvdyA9IGV2LmRhdGE7XHJcbiAgICAgICAgICBpZiAocm93ICYmIHJvdy5fb3B0aW9ucyAmJiByb3cuX29wdGlvbnMubGlua3MpIHtcclxuICAgICAgICAgICAgbGV0IGxpbmsgPSByb3cuX29wdGlvbnMubGlua3MuZmlsdGVyKCh4KSA9PiAoeC5yZWwgJiYgeC5yZWwudG9Mb3dlckNhc2UoKSA9PT0gJ3VwZGF0ZScgJiYgeC5tZXRob2QgJiYgeC5tZXRob2QudG9Mb3dlckNhc2UoKSA9PT0gJ3BhdGNoJykpO1xyXG4gICAgICAgICAgICBpZiAobGluay5sZW5ndGggPiAwKSB7XHJcbiAgICAgICAgICAgICAgbGV0IHJlcXVlc3Q6IElSZXF1ZXN0ID0ge1xyXG4gICAgICAgICAgICAgICAgdXJsOiBsaW5rWzBdLmhyZWYsXHJcbiAgICAgICAgICAgICAgICBtZXRob2R0eXBlOiBFTWV0aG9kLlBBVENILFxyXG4gICAgICAgICAgICAgICAgYm9keToge1xyXG4gICAgICAgICAgICAgICAgICBJc0Zhdm9yaXRlOiByb3cuaXNGYXZvcml0ZVxyXG4gICAgICAgICAgICAgICAgfVxyXG4gICAgICAgICAgICAgIH07XHJcbiAgICAgICAgICAgICAgdGhpcy5sb29rdXBTZXJ2aWNlLnVwZGF0ZUZhdm9yaXRlVXNlcihyZXF1ZXN0KS5zdWJzY3JpYmUoKHJlc3BvbnNlKSA9PiB7XHJcbiAgICAgICAgICAgICAgICBpZiAodGhpcy5zZWxlY3RlZFRhYiA9PSBFVXNlckxvb2t1cE9wdGlvbnMuTXlVc2Vycykge1xyXG4gICAgICAgICAgICAgICAgICB0aGlzLmJhc2VMb29rdXAuc2hvd0dyaWQgPSBmYWxzZTtcclxuICAgICAgICAgICAgICAgICAgaWYgKHJlc3BvbnNlID09IHRydWUpIHtcclxuICAgICAgICAgICAgICAgICAgICByZXR1cm5WYWx1ZSA9IGZhbHNlO1xyXG4gICAgICAgICAgICAgICAgICB9XHJcbiAgICAgICAgICAgICAgICAgIHNldFRpbWVvdXQoKCkgPT4geyB0aGlzLmJhc2VMb29rdXAuc2hvd0dyaWQgPSB0cnVlIH0sIDEwMCk7XHJcbiAgICAgICAgICAgICAgICB9XHJcbiAgICAgICAgICAgICAgfSk7XHJcbiAgICAgICAgICAgIH1cclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcbiAgICAgICAgZWxzZSB7XHJcbiAgICAgICAgICByZXR1cm5WYWx1ZSA9IHRydWU7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBkZWZhdWx0OlxyXG4gICAgICAgIHJldHVyblZhbHVlID0gdHJ1ZTtcclxuICAgICAgICBicmVhaztcclxuICAgIH1cclxuICAgIHJldHVybiByZXR1cm5WYWx1ZTtcclxuICB9XHJcblxyXG4gIGRpc3BsYXlGbiA9ICh1c2VyOiBJVXNlcnMpID0+IHtcclxuICAgIGlmICh1c2VyICYmIHVzZXIubmFtZSkge1xyXG4gICAgICByZXR1cm4gdXNlci5uYW1lO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgcmV0dXJuICcnO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgc2V0UmVzdWx0ID0gKHZhbCwgYmFzZVJlc3VsdCkgPT4ge1xyXG4gICAgdmFyIHJlc3VsdFZhbHVlcyA9IFtdO1xyXG4gICAgc3dpdGNoICh0aGlzLmxvb2t1cFR5cGUpIHtcclxuICAgICAgY2FzZSBFTG9va3VwVHlwZS5NVUxUSTpcclxuICAgICAgICBpZiAoIXRoaXMucmVzdWx0VmFsdWUgfHwgKGJhc2VSZXN1bHQgPT0gbnVsbCB8fCBiYXNlUmVzdWx0Lmxlbmd0aCA9PSAwKSkge1xyXG4gICAgICAgICAgdGhpcy5yZXN1bHRWYWx1ZSA9IFtdO1xyXG4gICAgICAgIH1cclxuICAgICAgICBpZiAodmFsLmNvbnN0cnVjdG9yID09PSBBcnJheSkge1xyXG4gICAgICAgICAgdmFsLmZvckVhY2goZWxlbWVudCA9PiB7XHJcbiAgICAgICAgICAgIGNvbnN0IGZpbHRlcmVkVmFsdWUgPSB0aGlzLnJlc3VsdFZhbHVlLmZpbHRlcigoeCkgPT4gKHguaWQgPT09IGVsZW1lbnQuaWQgJiYgKHgudHlwZSAhPSBudWxsICYmIGVsZW1lbnQudHlwZSAhPSBudWxsICYmIHgudHlwZS50b0xvd2VyQ2FzZSgpID09PSBlbGVtZW50LnR5cGUudG9Mb3dlckNhc2UoKSkpKTtcclxuICAgICAgICAgICAgaWYgKGZpbHRlcmVkVmFsdWUgPT0gbnVsbCB8fCAoZmlsdGVyZWRWYWx1ZSAhPSBudWxsICYmIGZpbHRlcmVkVmFsdWUubGVuZ3RoID09PSAwKSAmJiBlbGVtZW50ICE9IG51bGwgJiYgZWxlbWVudC5pZCA+IDApIHtcclxuICAgICAgICAgICAgICByZXN1bHRWYWx1ZXMucHVzaChlbGVtZW50KTtcclxuICAgICAgICAgICAgfVxyXG4gICAgICAgICAgfSk7XHJcbiAgICAgICAgfSBlbHNlIHtcclxuICAgICAgICAgIGNvbnN0IGZpbHRlcmVkVmFsdWUgPSB0aGlzLnJlc3VsdFZhbHVlLmZpbHRlcigoeCkgPT4gKHguaWQgPT09IHZhbC5pZCAmJiB4LnR5cGUgPT09IHZhbC50eXBlKSk7XHJcbiAgICAgICAgICBpZiAoIWZpbHRlcmVkVmFsdWUgJiYgdmFsLmlkID4gMCkge1xyXG4gICAgICAgICAgICByZXN1bHRWYWx1ZXMucHVzaCh2YWwpO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuICAgICAgICBicmVhaztcclxuICAgICAgZGVmYXVsdDpcclxuICAgICAgICByZXN1bHRWYWx1ZXMgPSB2YWwgIT0gbnVsbCAmJiB2YWwuaWQgPiAwID8gdmFsIDogcmVzdWx0VmFsdWVzO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgfVxyXG4gICAgcmV0dXJuIHJlc3VsdFZhbHVlcztcclxuICB9XHJcblxyXG4gIHdyaXRlVmFsdWUodmFsOiBhbnkpOiB2b2lkIHtcclxuICAgIGlmICh2YWwpXHJcbiAgICAgIHRoaXMucmVzdWx0VmFsdWUgPSB2YWw7XHJcbiAgICBlbHNlXHJcbiAgICAgIHRoaXMucmVzdWx0VmFsdWUgPSB0aGlzLmxvb2t1cFR5cGUgPT09IEVMb29rdXBUeXBlLk1VTFRJID8gW10gOiB7fTtcclxuICB9XHJcblxyXG4gIHJlZ2lzdGVyT25DaGFuZ2UoZm46IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5yZWdpc3Rlck9uQ2hhbmdlRm4gPSBmbjtcclxuICB9XHJcblxyXG4gIHJlZ2lzdGVyT25Ub3VjaGVkKGZuOiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMucmVnaXN0ZXJPblRvdWNoRm4gPSBmbjtcclxuICB9XHJcblxyXG4gIHNldERpc2FibGVkU3RhdGUodmFsdWUpOiB2b2lkIHtcclxuICAgIHRoaXMuZGlzYWJsZWQgPSB2YWx1ZTtcclxuICB9XHJcblxyXG4gIHByaXZhdGUgVXBkYXRlTG9va3VwT3B0aW9ucygpOiB2b2lkIHtcclxuICAgIHRoaXMudXNlcmxvb2t1cG9wdGlvbnMuZm9yRWFjaChvcHRpb24gPT4ge1xyXG4gICAgICBzd2l0Y2ggKG9wdGlvbikge1xyXG4gICAgICAgIGNhc2UgRVVzZXJMb29rdXBPcHRpb25zLk15VXNlcnM6XHJcbiAgICAgICAgICB0aGlzLmFsbG93TXlVc2VycyA9IHRydWU7XHJcbiAgICAgICAgICBicmVhaztcclxuICAgICAgICBjYXNlIEVVc2VyTG9va3VwT3B0aW9ucy5Vc2VyczpcclxuICAgICAgICAgIHRoaXMuYWxsb3dVc2VycyA9IHRydWU7XHJcbiAgICAgICAgICBicmVhaztcclxuICAgICAgICBjYXNlIEVVc2VyTG9va3VwT3B0aW9ucy5Hcm91cHM6XHJcbiAgICAgICAgICB0aGlzLmFsbG93R3JvdXBzID0gdHJ1ZTtcclxuICAgICAgICAgIGJyZWFrO1xyXG4gICAgICB9XHJcbiAgICB9KTtcclxuICAgIGlmICh0aGlzLnVzZXJsb29rdXBvcHRpb25zLmluZGV4T2YoRVVzZXJMb29rdXBPcHRpb25zLk15VXNlcnMpID49IDApXHJcbiAgICAgIHRoaXMuZ2V0TXlVc2Vyc0xpc3QoKTtcclxuICAgIGVsc2UgaWYgKHRoaXMudXNlcmxvb2t1cG9wdGlvbnMuaW5kZXhPZihFVXNlckxvb2t1cE9wdGlvbnMuVXNlcnMpID49IDApXHJcbiAgICAgIHRoaXMuZ2V0VXNlcnNMaXN0KCk7XHJcbiAgICBlbHNlIGlmICh0aGlzLnVzZXJsb29rdXBvcHRpb25zLmluZGV4T2YoRVVzZXJMb29rdXBPcHRpb25zLkdyb3VwcykgPj0gMClcclxuICAgICAgdGhpcy5nZXRHcm91cHNMaXN0KCk7XHJcbiAgICB0aGlzLnNlbGVjdGVkSW5kZXggPSAwO1xyXG4gICAgaWYgKHRoaXMudXNlckdyaWRSZXF1ZXN0KSB7XHJcbiAgICAgIHRoaXMuZW5hYmxlUXVpY2tMb29rdXAgPSB0cnVlO1xyXG4gICAgICB0aGlzLnF1aWNrTG9va3VwUmVxdWVzdCA9IHRoaXMudXNlckdyaWRSZXF1ZXN0O1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgcHJpdmF0ZSBHZXRMb29rdXBSZXNvdXJjZXMoKTogdm9pZCB7XHJcbiAgICB0aGlzLmxvb2t1cFNlcnZpY2UuZ2V0UmVzb3VyY2UodGhpcy5sb29rdXBSZXNvdXJjZVJlcXVlc3QpLnN1YnNjcmliZSgocmVzb3VyY2U6IGFueSkgPT4ge1xyXG4gICAgICBpZiAocmVzb3VyY2UgJiYgcmVzb3VyY2UuX2VtYmVkZGVkICYmIHJlc291cmNlLl9lbWJlZGRlZC5wYWdlUmVzb3VyY2VzKVxyXG4gICAgICAgIHRoaXMucmVzb3VyY2VzID0gcmVzb3VyY2UuX2VtYmVkZGVkLnBhZ2VSZXNvdXJjZXM7XHJcbiAgICB9KTtcclxuICB9XHJcbn1cclxuIl19