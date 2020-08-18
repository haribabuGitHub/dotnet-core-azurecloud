/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/lookup/userlookup/userlookup.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import * as tslib_1 from "tslib";
import { Component, ViewChild, Input, Output, EventEmitter, forwardRef, ViewEncapsulation } from '@angular/core';
import { EMethod } from '../../../models/startup/configuration.model';
import { ELookupType, Mode, GridMode, EUserLookupOptions } from '../../../models/lookup/lookup';
import { BaselookupComponent } from '../baselookup/baselookup.component';
import { BaseComponent } from '../../basecomponent';
import { NG_VALUE_ACCESSOR } from '@angular/forms';
import { Helper } from '../../../helpers/grid/helper';
import { EventType } from '../../../models/grid/grid.model';
import { LookupService } from '../../../services/lookup/lookup.service';
var UserLookupComponent = /** @class */ (function (_super) {
    tslib_1.__extends(UserLookupComponent, _super);
    function UserLookupComponent(commonServiceEvent, lookupService) {
        var _this = _super.call(this) || this;
        _this.commonServiceEvent = commonServiceEvent;
        _this.lookupService = lookupService;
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
        });
        _this.getMyUsersList = (/**
         * @return {?}
         */
        function () {
            _this.gridStateRequest = _this.userGridStateRequest;
            _this.gridId = "myusersgrid";
            _this.rowIdentity = "users";
            _this.gridRequest = _this.myUserGridRequest;
        });
        _this.getUsersList = (/**
         * @return {?}
         */
        function () {
            _this.gridStateRequest = _this.userGridStateRequest;
            _this.gridId = "usersgrid";
            _this.rowIdentity = "users";
            _this.gridRequest = _this.userGridRequest;
        });
        _this.getGroupsList = (/**
         * @return {?}
         */
        function () {
            _this.gridStateRequest = _this.groupGridStateRequest;
            _this.gridId = "groupsgrid";
            _this.rowIdentity = "groups";
            _this.gridRequest = _this.groupGridRequest;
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
                                        IsFavorite: !row.isFavorite
                                    }
                                };
                                _this.lookupService.updateFavoriteUser(request).subscribe((/**
                                 * @param {?} response
                                 * @return {?}
                                 */
                                function (response) {
                                    _this.baseLookup.showGrid = false;
                                    if (response == true) {
                                        returnValue = false;
                                    }
                                    setTimeout((/**
                                     * @return {?}
                                     */
                                    function () { _this.baseLookup.showGrid = true; }), 100);
                                }));
                            }
                        }
                    }
                    break;
                default:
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
                            function (x) { return (x.id === element.id && x.type === element.type); }));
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
                    template: "<assureclaims-common-baselookup [id]=\"gridId\" [lookuptype]=\"lookupType\" (lookupEvent)=\"lookupEvent($event)\" [customtoolbar]=\"true\" [mode]=\"mode\" [label]=\"label\" [key]=\"key\" [required]=\"required\" [(result)]=\"result\" [gridmode]=\"gridMode\" [sourcerequest]=\"gridRequest\"\r\n    [gridstaterequest]=\"gridStateRequest\" [setSelectionResult]=\"setResult\" [disabled]=\"disabled\" [node]=\"rowIdentity\" [lookupGridEvent]=\"gridEventResponse\" [resourcerequest]=\"resourceRequest\" [displayfn]=\"displayFn\" #baseLookup>\r\n    <ng-container content=\"toolbar\">\r\n        <mat-tab-group animationDuration=\"900ms\" class=\"hidden-tab-content\" [(selectedIndex)]=\"selectedIndex\" (selectedTabChange)=\"tabSelection($event)\">\r\n            <mat-tab *ngFor=\"let userlookupoption of userlookupoptions;\" [label]=\"userlookupoption\">\r\n                <ng-template *ngIf=\"userlookupoption == 0\" mat-tab-label>\r\n                    <mat-icon style=\"margin-right: 10px;\">emoji_people</mat-icon>\r\n                    <span>{{resources?.lblMyUsers}}</span>\r\n                </ng-template>\r\n                <ng-template *ngIf=\"userlookupoption == 1\" mat-tab-label>\r\n                    <mat-icon style=\"margin-right: 10px;\">person</mat-icon>\r\n                    <span>{{resources?.lblUsers}}</span>\r\n                </ng-template>\r\n                <ng-template *ngIf=\"userlookupoption == 2\" mat-tab-label>\r\n                    <mat-icon style=\"margin-right: 10px;\">group</mat-icon>\r\n                    <span>{{resources?.lblGroups}}</span>\r\n                </ng-template>\r\n            </mat-tab>\r\n        </mat-tab-group>\r\n    </ng-container>\r\n</assureclaims-common-baselookup>",
                    encapsulation: ViewEncapsulation.None,
                    providers: [{
                            provide: NG_VALUE_ACCESSOR,
                            useExisting: forwardRef((/**
                             * @return {?}
                             */
                            function () { return UserLookupComponent; })),
                            multi: true,
                        }],
                    styles: [".hidden-tab-content .mat-tab-body{height:0!important;overflow:hidden!important;display:none!important;min-height:0!important}"]
                }] }
    ];
    /** @nocollapse */
    UserLookupComponent.ctorParameters = function () { return [
        { type: Helper },
        { type: LookupService }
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
    /* Skipping unhandled member: ;*/
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoidXNlcmxvb2t1cC5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9hc3N1cmVjbGFpbXMtY29tbW9uLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvbG9va3VwL3VzZXJsb29rdXAvdXNlcmxvb2t1cC5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7O0FBQUEsT0FBTyxFQUFFLFNBQVMsRUFBYyxTQUFTLEVBQVUsS0FBSyxFQUFFLE1BQU0sRUFBRSxZQUFZLEVBQUUsVUFBVSxFQUFFLGlCQUFpQixFQUFFLE1BQU0sZUFBZSxDQUFDO0FBQ3JJLE9BQU8sRUFBWSxPQUFPLEVBQUUsTUFBTSw2Q0FBNkMsQ0FBQztBQUVoRixPQUFPLEVBQUUsV0FBVyxFQUFFLElBQUksRUFBRSxRQUFRLEVBQUUsa0JBQWtCLEVBQUUsTUFBTSwrQkFBK0IsQ0FBQztBQUVoRyxPQUFPLEVBQUUsbUJBQW1CLEVBQUUsTUFBTSxvQ0FBb0MsQ0FBQztBQUN6RSxPQUFPLEVBQUUsYUFBYSxFQUFFLE1BQU0scUJBQXFCLENBQUM7QUFDcEQsT0FBTyxFQUF3QixpQkFBaUIsRUFBRSxNQUFNLGdCQUFnQixDQUFDO0FBQ3pFLE9BQU8sRUFBRSxNQUFNLEVBQUUsTUFBTSw4QkFBOEIsQ0FBQztBQUN0RCxPQUFPLEVBQUUsU0FBUyxFQUFFLE1BQU0saUNBQWlDLENBQUM7QUFDNUQsT0FBTyxFQUFFLGFBQWEsRUFBRSxNQUFNLHlDQUF5QyxDQUFDO0FBR3hFO0lBWXlDLCtDQUFhO0lBNkNwRCw2QkFBb0Isa0JBQTBCLEVBQVUsYUFBNEI7UUFBcEYsWUFDRSxpQkFBTyxTQUNSO1FBRm1CLHdCQUFrQixHQUFsQixrQkFBa0IsQ0FBUTtRQUFVLG1CQUFhLEdBQWIsYUFBYSxDQUFlO1FBeEMvRCxnQkFBVSxHQUFnQixXQUFXLENBQUMsS0FBSyxDQUFDO1FBQ2xELFVBQUksR0FBUyxJQUFJLENBQUMsSUFBSSxDQUFDO1FBQ25CLGNBQVEsR0FBYSxRQUFRLENBQUMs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d0NBMEJDOzs7OztJQTdIVyxpREFBa0M7Ozs7O0lBQUUsNENBQW9DIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgQ29tcG9uZW50LCBFbGVtZW50UmVmLCBWaWV3Q2hpbGQsIE9uSW5pdCwgSW5wdXQsIE91dHB1dCwgRXZlbnRFbWl0dGVyLCBmb3J3YXJkUmVmLCBWaWV3RW5jYXBzdWxhdGlvbiB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBJUmVxdWVzdCwgRU1ldGhvZCB9IGZyb20gJy4uLy4uLy4uL21vZGVscy9zdGFydHVwL2NvbmZpZ3VyYXRpb24ubW9kZWwnO1xyXG5pbXBvcnQgeyBIdHRwUGFyYW1zIH0gZnJvbSAnQGFuZ3VsYXIvY29tbW9uL2h0dHAnO1xyXG5pbXBvcnQgeyBFTG9va3VwVHlwZSwgTW9kZSwgR3JpZE1vZGUsIEVVc2VyTG9va3VwT3B0aW9ucyB9IGZyb20gJy4uLy4uLy4uL21vZGVscy9sb29rdXAvbG9va3VwJztcclxuaW1wb3J0IHsgSVVzZXJzIH0gZnJvbSAnLi4vLi4vLi4vbW9kZWxzL2xvb2t1cC9sb29rdXAubW9kZWwnO1xyXG5pbXBvcnQgeyBCYXNlbG9va3VwQ29tcG9uZW50IH0gZnJvbSAnLi4vYmFzZWxvb2t1cC9iYXNlbG9va3VwLmNvbXBvbmVudCc7XHJcbmltcG9ydCB7IEJhc2VDb21wb25lbnQgfSBmcm9tICcuLi8uLi9iYXNlY29tcG9uZW50JztcclxuaW1wb3J0IHsgQ29udHJvbFZhbHVlQWNjZXNzb3IsIE5HX1ZBTFVFX0FDQ0VTU09SIH0gZnJvbSAnQGFuZ3VsYXIvZm9ybXMnO1xyXG5pbXBvcnQgeyBIZWxwZXIgfSBmcm9tICcuLi8uLi8uLi9oZWxwZXJzL2dyaWQvaGVscGVyJztcclxuaW1wb3J0IHsgRXZlbnRUeXBlIH0gZnJvbSAnLi4vLi4vLi4vbW9kZWxzL2dyaWQvZ3JpZC5tb2RlbCc7XHJcbmltcG9ydCB7IExvb2t1cFNlcnZpY2UgfSBmcm9tICcuLi8uLi8uLi9zZXJ2aWNlcy9sb29rdXAvbG9va3VwLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBPYnNlcnZhYmxlIH0gZnJvbSAncnhqcyc7XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogJ2Fzc3VyZWNsYWltcy1jb21tb24tdXNlci1sb29rdXAnLFxyXG4gIHRlbXBsYXRlVXJsOiAnLi91c2VybG9va3VwLmNvbXBvbmVudC5odG1sJyxcclxuICBzdHlsZVVybHM6IFsnLi91c2VybG9va3VwLmNvbXBvbmVudC5zY3NzJ10sXHJcbiAgZW5jYXBzdWxhdGlvbjogVmlld0VuY2Fwc3VsYXRpb24uTm9uZSxcclxuICBwcm92aWRlcnM6IFt7XHJcbiAgICBwcm92aWRlOiBOR19WQUxVRV9BQ0NFU1NPUixcclxuICAgIHVzZUV4aXN0aW5nOiBmb3J3YXJkUmVmKCgpID0+IFVzZXJMb29rdXBDb21wb25lbnQpLFxyXG4gICAgbXVsdGk6IHRydWUsXHJcblxyXG4gIH1dXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBVc2VyTG9va3VwQ29tcG9uZW50IGV4dGVuZHMgQmFzZUNvbXBvbmVudCBpbXBsZW1lbnRzIENvbnRyb2xWYWx1ZUFjY2Vzc29yIHtcclxuXHJcbiAgQFZpZXdDaGlsZCgnYmFzZUxvb2t1cCcsIHsgc3RhdGljOiBmYWxzZSB9KSBiYXNlTG9va3VwOiBCYXNlbG9va3VwQ29tcG9uZW50PElVc2VycyB8IEFycmF5PElVc2Vycz4+OztcclxuXHJcbiAgQElucHV0KCdpZCcpIGlkOiBzdHJpbmc7XHJcbiAgQElucHV0KCdsb29rdXB0eXBlJykgbG9va3VwVHlwZTogRUxvb2t1cFR5cGUgPSBFTG9va3VwVHlwZS5NVUxUSTtcclxuICBASW5wdXQoJ21vZGUnKSBtb2RlOiBNb2RlID0gTW9kZS5HUklEO1xyXG4gIEBJbnB1dCgnZ3JpZG1vZGUnKSBncmlkTW9kZTogR3JpZE1vZGUgPSBHcmlkTW9kZS5NT0RBbDtcclxuICBASW5wdXQoJ2xhYmVsJykgbGFiZWw6IHN0cmluZztcclxuICBASW5wdXQoJ2tleScpIGtleTogc3RyaW5nO1xyXG4gIEBJbnB1dCgnaXNyZXF1aXJlZCcpIHJlcXVpcmVkOiBib29sZWFuO1xyXG4gIEBJbnB1dCgnbXl1c2VyZ3JpZHJlcXVlc3QnKSBteVVzZXJHcmlkUmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgQElucHV0KCd1c2VyZ3JpZHJlcXVlc3QnKSB1c2VyR3JpZFJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIEBJbnB1dCgnZ3JvdXBncmlkcmVxdWVzdCcpIGdyb3VwR3JpZFJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIEBJbnB1dCgndXNlcmdyaWRzdGF0ZXJlcXVlc3QnKSB1c2VyR3JpZFN0YXRlUmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgQElucHV0KCdncm91cGdyaWRzdGF0ZXJlcXVlc3QnKSBncm91cEdyaWRTdGF0ZVJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIEBJbnB1dCgncmVzb3VyY2VyZXF1ZXN0JykgcmVzb3VyY2VSZXF1ZXN0OiBJUmVxdWVzdDtcclxuICBASW5wdXQoJ2xvb2t1cHJlc291cmNlcmVxdWVzdCcpIGxvb2t1cFJlc291cmNlUmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgQElucHV0KCdkaXNhYmxlZCcpIGRpc2FibGVkOiBmYWxzZTtcclxuICBASW5wdXQoJ3VzZXJsb29rdXBvcHRpb25zJykgdXNlcmxvb2t1cG9wdGlvbnM6IEFycmF5PEVVc2VyTG9va3VwT3B0aW9ucz4gPSBbRVVzZXJMb29rdXBPcHRpb25zLk15VXNlcnMsIEVVc2VyTG9va3VwT3B0aW9ucy5Vc2VycywgRVVzZXJMb29rdXBPcHRpb25zLkdyb3Vwc107XHJcbiAgQE91dHB1dCgpXHJcbiAgcmVzdWx0Q2hhbmdlOiBFdmVudEVtaXR0ZXI8SVVzZXJzIHwgQXJyYXk8SVVzZXJzPj4gPSBuZXcgRXZlbnRFbWl0dGVyPElVc2VycyB8IEFycmF5PElVc2Vycz4+KCk7XHJcblxyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IHJlc3VsdCgpIHtcclxuICAgIHJldHVybiB0aGlzLnJlc3VsdFZhbHVlO1xyXG4gIH1cclxuXHJcbiAgc2V0IHJlc3VsdCh2YWwpIHtcclxuICAgIGNvbnNvbGUubG9nKCdjYWxsIHVzZXIgbG9va3VwJyk7XHJcbiAgICB0aGlzLnJlc3VsdFZhbHVlID0gdmFsO1xyXG4gICAgdGhpcy5yZXN1bHRDaGFuZ2UuZW1pdCh0aGlzLnJlc3VsdFZhbHVlKTtcclxuICAgIHRoaXMucmVnaXN0ZXJPbkNoYW5nZUZuKHRoaXMucmVzdWx0VmFsdWUpO1xyXG4gIH1cclxuXHJcbiAgcmVzdWx0VmFsdWU7XHJcbiAgc2VsZWN0ZWRJbmRleDogbnVtYmVyID0gMDtcclxuICBhbGxvd015VXNlcnM6IGJvb2xlYW4gPSBmYWxzZTtcclxuICBhbGxvd1VzZXJzOiBib29sZWFuID0gZmFsc2U7XHJcbiAgYWxsb3dHcm91cHM6IGJvb2xlYW4gPSBmYWxzZTtcclxuICBncmlkUmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgZ3JpZFN0YXRlUmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgZ3JpZElkOiBzdHJpbmcgPSAnJztcclxuICByb3dJZGVudGl0eTogc3RyaW5nID0gJyc7XHJcbiAgcmVzb3VyY2VzOiBhbnk7XHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSBjb21tb25TZXJ2aWNlRXZlbnQ6IEhlbHBlciwgcHJpdmF0ZSBsb29rdXBTZXJ2aWNlOiBMb29rdXBTZXJ2aWNlLCkge1xyXG4gICAgc3VwZXIoKTtcclxuICB9XHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gICAgdGhpcy5VcGRhdGVMb29rdXBPcHRpb25zKCk7XHJcbiAgICB0aGlzLkdldExvb2t1cFJlc291cmNlcygpO1xyXG4gIH1cclxuXHJcbiAgcmVnaXN0ZXJPbkNoYW5nZUZuID0gKHZhbHVlKSA9PiB7IH07XHJcbiAgcmVnaXN0ZXJPblRvdWNoRm4gPSAoKSA9PiB7IH07XHJcblxyXG4gIGxvb2t1cEV2ZW50ID0gKHZhbHVlKSA9PiB7XHJcbiAgfTtcclxuXHJcbiAgZ2V0TXlVc2Vyc0xpc3QgPSAoKSA9PiB7XHJcbiAgICB0aGlzLmdyaWRTdGF0ZVJlcXVlc3QgPSB0aGlzLnVzZXJHcmlkU3RhdGVSZXF1ZXN0O1xyXG4gICAgdGhpcy5ncmlkSWQgPSBcIm15dXNlcnNncmlkXCI7XHJcbiAgICB0aGlzLnJvd0lkZW50aXR5ID0gXCJ1c2Vyc1wiO1xyXG4gICAgdGhpcy5ncmlkUmVxdWVzdCA9IHRoaXMubXlVc2VyR3JpZFJlcXVlc3Q7XHJcbiAgfVxyXG5cclxuICBnZXRVc2Vyc0xpc3QgPSAoKSA9PiB7XHJcbiAgICB0aGlzLmdyaWRTdGF0ZVJlcXVlc3QgPSB0aGlzLnVzZXJHcmlkU3RhdGVSZXF1ZXN0O1xyXG4gICAgdGhpcy5ncmlkSWQgPSBcInVzZXJzZ3JpZFwiO1xyXG4gICAgdGhpcy5yb3dJZGVudGl0eSA9IFwidXNlcnNcIjtcclxuICAgIHRoaXMuZ3JpZFJlcXVlc3QgPSB0aGlzLnVzZXJHcmlkUmVxdWVzdDtcclxuICB9XHJcblxyXG4gIGdldEdyb3Vwc0xpc3QgPSAoKSA9PiB7XHJcbiAgICB0aGlzLmdyaWRTdGF0ZVJlcXVlc3QgPSB0aGlzLmdyb3VwR3JpZFN0YXRlUmVxdWVzdDtcclxuICAgIHRoaXMuZ3JpZElkID0gXCJncm91cHNncmlkXCI7XHJcbiAgICB0aGlzLnJvd0lkZW50aXR5ID0gXCJncm91cHNcIjtcclxuICAgIHRoaXMuZ3JpZFJlcXVlc3QgPSB0aGlzLmdyb3VwR3JpZFJlcXVlc3Q7XHJcbiAgfVxyXG5cclxuICB0YWJTZWxlY3Rpb24gPSAodGFiSW5mbykgPT4ge1xyXG4gICAgaWYgKHRhYkluZm8gJiYgdGFiSW5mby50YWIpIHtcclxuICAgICAgbGV0IHRhYkxhYmVsID0gdGFiSW5mby50YWIudGV4dExhYmVsO1xyXG4gICAgICB0aGlzLmJhc2VMb29rdXAuc2hvd0dyaWQgPSBmYWxzZTtcclxuICAgICAgc3dpdGNoICh0YWJMYWJlbCkge1xyXG4gICAgICAgIGNhc2UgRVVzZXJMb29rdXBPcHRpb25zLk15VXNlcnM6XHJcbiAgICAgICAgICB0aGlzLmdldE15VXNlcnNMaXN0KCk7XHJcbiAgICAgICAgICBicmVhaztcclxuICAgICAgICBjYXNlIEVVc2VyTG9va3VwT3B0aW9ucy5Vc2VyczpcclxuICAgICAgICAgIHRoaXMuZ2V0VXNlcnNMaXN0KCk7XHJcbiAgICAgICAgICBicmVhaztcclxuICAgICAgICBjYXNlIEVVc2VyTG9va3VwT3B0aW9ucy5Hcm91cHM6XHJcbiAgICAgICAgICB0aGlzLmdldEdyb3Vwc0xpc3QoKTtcclxuICAgICAgICAgIGJyZWFrO1xyXG4gICAgICB9XHJcbiAgICAgIHRoaXMuc2VsZWN0ZWRJbmRleCA9IHRhYkluZm8uaW5kZXg7ICAgICAgXHJcbiAgICAgIHNldFRpbWVvdXQoKCkgPT4ge3RoaXMuYmFzZUxvb2t1cC5zaG93R3JpZCA9IHRydWUgfSk7XHJcbiAgICAgIC8vdGhpcy5iYXNlTG9va3VwLnJlbG9hZExvb2t1cEdyaWQoKTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIGdyaWRFdmVudFJlc3BvbnNlID0gKGV2KTogYm9vbGVhbiA9PiB7XHJcbiAgICBsZXQgcmV0dXJuVmFsdWUgPSBmYWxzZTtcclxuICAgIHN3aXRjaCAoZXYuZXZlbnR0eXBlKSB7XHJcbiAgICAgIGNhc2UgRXZlbnRUeXBlLkNMSUNLOlxyXG4gICAgICAgIGlmIChldi5jZWxsICYmIGV2LmNlbGwuY29sSWQgPT0gJ2lzRmF2b3JpdGUnKSB7ICAgIFxyXG4gICAgICAgICAgY29uc3Qgcm93ID0gZXYuZGF0YTtcclxuICAgICAgICAgIGlmIChyb3cgJiYgcm93Ll9vcHRpb25zICYmIHJvdy5fb3B0aW9ucy5saW5rcykge1xyXG4gICAgICAgICAgICBsZXQgbGluayA9IHJvdy5fb3B0aW9ucy5saW5rcy5maWx0ZXIoKHgpID0+ICh4LnJlbCAmJiAgeC5yZWwudG9Mb3dlckNhc2UoKSA9PT0gJ3VwZGF0ZScgJiYgeC5tZXRob2QgJiYgeC5tZXRob2QudG9Mb3dlckNhc2UoKSA9PT0gJ3BhdGNoJykpO1xyXG4gICAgICAgICAgICBpZihsaW5rLmxlbmd0aCA+IDApXHJcbiAgICAgICAgICAgIHtcclxuICAgICAgICAgICAgICBsZXQgcmVxdWVzdDpJUmVxdWVzdCA9IHtcclxuICAgICAgICAgICAgICAgIHVybDogbGlua1swXS5ocmVmLFxyXG4gICAgICAgICAgICAgICAgbWV0aG9kdHlwZTogRU1ldGhvZC5QQVRDSCxcclxuICAgICAgICAgICAgICAgIGJvZHk6IHtcclxuICAgICAgICAgICAgICAgICAgSXNGYXZvcml0ZTogIXJvdy5pc0Zhdm9yaXRlXHJcbiAgICAgICAgICAgICAgICB9IFxyXG4gICAgICAgICAgICAgIH07XHJcbiAgICAgICAgICAgICAgdGhpcy5sb29rdXBTZXJ2aWNlLnVwZGF0ZUZhdm9yaXRlVXNlcihyZXF1ZXN0KS5zdWJzY3JpYmUoKHJlc3BvbnNlKSA9PiB7XHJcbiAgICAgICAgICAgICAgICB0aGlzLmJhc2VMb29rdXAuc2hvd0dyaWQgPSBmYWxzZTtcclxuICAgICAgICAgICAgICAgIGlmIChyZXNwb25zZSA9PSB0cnVlKSB7ICAgICAgICAgICAgICAgIFxyXG4gICAgICAgICAgICAgICAgICByZXR1cm5WYWx1ZSA9IGZhbHNlO1xyXG4gICAgICAgICAgICAgICAgfVxyXG4gICAgICAgICAgICAgICAgc2V0VGltZW91dCgoKSA9PiB7dGhpcy5iYXNlTG9va3VwLnNob3dHcmlkID0gdHJ1ZSB9LCAxMDApO1xyXG4gICAgICAgICAgICAgIH0pO1xyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBkZWZhdWx0OlxyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgfVxyXG4gICAgcmV0dXJuIHJldHVyblZhbHVlO1xyXG4gIH1cclxuXHJcbiAgZGlzcGxheUZuID0gKHVzZXI6IElVc2VycykgPT4ge1xyXG4gICAgaWYgKHVzZXIgJiYgdXNlci5uYW1lKSB7XHJcbiAgICAgIHJldHVybiB1c2VyLm5hbWU7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICByZXR1cm4gJyc7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBzZXRSZXN1bHQgPSAodmFsLCBiYXNlUmVzdWx0KSA9PiB7XHJcbiAgICB2YXIgcmVzdWx0VmFsdWVzID0gW107XHJcbiAgICBzd2l0Y2ggKHRoaXMubG9va3VwVHlwZSkge1xyXG4gICAgICBjYXNlIEVMb29rdXBUeXBlLk1VTFRJOlxyXG4gICAgICAgIGlmICghdGhpcy5yZXN1bHRWYWx1ZSB8fCAoYmFzZVJlc3VsdCA9PSBudWxsIHx8IGJhc2VSZXN1bHQubGVuZ3RoID09IDApKSB7XHJcbiAgICAgICAgICB0aGlzLnJlc3VsdFZhbHVlID0gW107XHJcbiAgICAgICAgfVxyXG4gICAgICAgIGlmICh2YWwuY29uc3RydWN0b3IgPT09IEFycmF5KSB7XHJcbiAgICAgICAgICB2YWwuZm9yRWFjaChlbGVtZW50ID0+IHtcclxuICAgICAgICAgICAgY29uc3QgZmlsdGVyZWRWYWx1ZSA9IHRoaXMucmVzdWx0VmFsdWUuZmlsdGVyKCh4KSA9PiAoeC5pZCA9PT0gZWxlbWVudC5pZCAmJiB4LnR5cGUgPT09IGVsZW1lbnQudHlwZSkpO1xyXG4gICAgICAgICAgICBpZiAoZmlsdGVyZWRWYWx1ZSA9PSBudWxsIHx8IChmaWx0ZXJlZFZhbHVlICE9IG51bGwgJiYgZmlsdGVyZWRWYWx1ZS5sZW5ndGggPT09IDApICYmIGVsZW1lbnQgIT0gbnVsbCAmJiBlbGVtZW50LmlkID4gMCkge1xyXG4gICAgICAgICAgICAgIHJlc3VsdFZhbHVlcy5wdXNoKGVsZW1lbnQpO1xyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICB9KTtcclxuICAgICAgICB9IGVsc2Uge1xyXG4gICAgICAgICAgY29uc3QgZmlsdGVyZWRWYWx1ZSA9IHRoaXMucmVzdWx0VmFsdWUuZmlsdGVyKCh4KSA9PiAoeC5pZCA9PT0gdmFsLmlkICYmIHgudHlwZSA9PT0gdmFsLnR5cGUpKTtcclxuICAgICAgICAgIGlmICghZmlsdGVyZWRWYWx1ZSAmJiB2YWwuaWQgPiAwKSB7XHJcbiAgICAgICAgICAgIHJlc3VsdFZhbHVlcy5wdXNoKHZhbCk7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBkZWZhdWx0OlxyXG4gICAgICAgIHJlc3VsdFZhbHVlcyA9IHZhbCAhPSBudWxsICYmIHZhbC5pZCA+IDAgPyB2YWwgOiByZXN1bHRWYWx1ZXM7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICB9XHJcbiAgICByZXR1cm4gcmVzdWx0VmFsdWVzO1xyXG4gIH1cclxuXHJcbiAgd3JpdGVWYWx1ZSh2YWw6IGFueSk6IHZvaWQge1xyXG4gICAgaWYgKHZhbClcclxuICAgICAgdGhpcy5yZXN1bHRWYWx1ZSA9IHZhbDtcclxuICAgIGVsc2VcclxuICAgICAgdGhpcy5yZXN1bHRWYWx1ZSA9IHRoaXMubG9va3VwVHlwZSA9PT0gRUxvb2t1cFR5cGUuTVVMVEkgPyBbXSA6IHt9O1xyXG4gIH1cclxuXHJcbiAgcmVnaXN0ZXJPbkNoYW5nZShmbjogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLnJlZ2lzdGVyT25DaGFuZ2VGbiA9IGZuO1xyXG4gIH1cclxuXHJcbiAgcmVnaXN0ZXJPblRvdWNoZWQoZm46IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5yZWdpc3Rlck9uVG91Y2hGbiA9IGZuO1xyXG4gIH1cclxuXHJcbiAgc2V0RGlzYWJsZWRTdGF0ZSh2YWx1ZSk6IHZvaWQge1xyXG4gICAgdGhpcy5kaXNhYmxlZCA9IHZhbHVlO1xyXG4gIH1cclxuXHJcbiAgcHJpdmF0ZSBVcGRhdGVMb29rdXBPcHRpb25zKCk6IHZvaWQge1xyXG4gICAgdGhpcy51c2VybG9va3Vwb3B0aW9ucy5mb3JFYWNoKG9wdGlvbiA9PiB7XHJcbiAgICAgIHN3aXRjaCAob3B0aW9uKSB7XHJcbiAgICAgICAgY2FzZSBFVXNlckxvb2t1cE9wdGlvbnMuTXlVc2VyczpcclxuICAgICAgICAgIHRoaXMuYWxsb3dNeVVzZXJzID0gdHJ1ZTtcclxuICAgICAgICAgIGJyZWFrO1xyXG4gICAgICAgIGNhc2UgRVVzZXJMb29rdXBPcHRpb25zLlVzZXJzOlxyXG4gICAgICAgICAgdGhpcy5hbGxvd1VzZXJzID0gdHJ1ZTtcclxuICAgICAgICAgIGJyZWFrO1xyXG4gICAgICAgIGNhc2UgRVVzZXJMb29rdXBPcHRpb25zLkdyb3VwczpcclxuICAgICAgICAgIHRoaXMuYWxsb3dHcm91cHMgPSB0cnVlO1xyXG4gICAgICAgICAgYnJlYWs7XHJcbiAgICAgIH1cclxuICAgIH0pO1xyXG4gICAgaWYgKHRoaXMudXNlcmxvb2t1cG9wdGlvbnMuaW5kZXhPZihFVXNlckxvb2t1cE9wdGlvbnMuTXlVc2VycykgPj0gMClcclxuICAgICAgdGhpcy5nZXRNeVVzZXJzTGlzdCgpO1xyXG4gICAgZWxzZSBpZiAodGhpcy51c2VybG9va3Vwb3B0aW9ucy5pbmRleE9mKEVVc2VyTG9va3VwT3B0aW9ucy5Vc2VycykgPj0gMClcclxuICAgICAgdGhpcy5nZXRVc2Vyc0xpc3QoKTtcclxuICAgIGVsc2UgaWYgKHRoaXMudXNlcmxvb2t1cG9wdGlvbnMuaW5kZXhPZihFVXNlckxvb2t1cE9wdGlvbnMuR3JvdXBzKSA+PSAwKVxyXG4gICAgICB0aGlzLmdldEdyb3Vwc0xpc3QoKTtcclxuICB9XHJcblxyXG4gIHByaXZhdGUgR2V0TG9va3VwUmVzb3VyY2VzKCk6IHZvaWR7XHJcbiAgICB0aGlzLmxvb2t1cFNlcnZpY2UuZ2V0UmVzb3VyY2UodGhpcy5sb29rdXBSZXNvdXJjZVJlcXVlc3QpLnN1YnNjcmliZSgocmVzb3VyY2U6IGFueSkgPT4ge1xyXG4gICAgICBpZihyZXNvdXJjZSAmJiByZXNvdXJjZS5fZW1iZWRkZWQgJiYgcmVzb3VyY2UuX2VtYmVkZGVkLnBhZ2VSZXNvdXJjZXMpXHJcblx0XHRcdFx0dGhpcy5yZXNvdXJjZXMgPSByZXNvdXJjZS5fZW1iZWRkZWQucGFnZVJlc291cmNlcztcclxuICAgIH0pO1xyXG4gIH1cclxufVxyXG4iXX0=