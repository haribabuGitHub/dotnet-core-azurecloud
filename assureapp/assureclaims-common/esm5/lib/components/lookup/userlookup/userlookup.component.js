/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/lookup/userlookup/userlookup.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import * as tslib_1 from "tslib";
import { Component, ViewChild, Input, Output, EventEmitter, forwardRef } from '@angular/core';
import { HttpParams } from '@angular/common/http';
import { ELookupType, Mode, GridMode, EUserLookupOptions } from '../../../models/lookup/lookup';
import { BaselookupComponent } from '../baselookup/baselookup.component';
import { BaseComponent } from '../../basecomponent';
import { NG_VALUE_ACCESSOR } from '@angular/forms';
import { Helper } from '../../../helpers/grid/helper';
var UserLookupComponent = /** @class */ (function (_super) {
    tslib_1.__extends(UserLookupComponent, _super);
    function UserLookupComponent(commonServiceEvent) {
        var _this = _super.call(this) || this;
        _this.commonServiceEvent = commonServiceEvent;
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
            console.log('lookup event');
            console.log(value);
        });
        _this.getMyUsersList = (/**
         * @return {?}
         */
        function () {
            _this.gridStateRequest = _this.userGridStateRequest;
            _this.gridId = "myusersgrid";
            _this.rowIdentity = "users";
            _this.gridRequest = _this.userGridRequest;
            if (_this.gridRequest) {
                if (_this.gridRequest.params) {
                    _this.gridRequest.params = _this.gridRequest.params.append('view', 'myuser');
                }
                else {
                    _this.gridRequest.params = new HttpParams().set('view', 'myuser');
                }
            }
        });
        _this.getUsersList = (/**
         * @return {?}
         */
        function () {
            _this.gridStateRequest = _this.userGridStateRequest;
            _this.gridId = "usersgrid";
            _this.rowIdentity = "users";
            _this.gridRequest = _this.userGridRequest;
            if (_this.gridRequest) {
                if (_this.gridRequest.params && _this.gridRequest.params.has('view')) {
                    _this.gridRequest.params = _this.gridRequest.params.delete('view');
                }
            }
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
            }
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
         * @return {?}
         */
        function (val) {
            /** @type {?} */
            var resultValues = [];
            switch (_this.lookupType) {
                case ELookupType.MULTI:
                    if (!_this.resultValue) {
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
    UserLookupComponent.decorators = [
        { type: Component, args: [{
                    selector: 'assureclaims-common-user-lookup',
                    template: "<assureclaims-common-baselookup [id]=\"gridId\" [lookuptype]=\"lookupType\" (lookupEvent)=\"lookupEvent($event)\" [customtoolbar]=\"true\" [mode]=\"mode\" [label]=\"label\" [key]=\"key\" [required]=\"required\" [(result)]=\"result\" [gridmode]=\"gridMode\" [sourcerequest]=\"gridRequest\"\r\n    [gridstaterequest]=\"gridStateRequest\" [setSelectionResult]=\"setResult\" [node]=\"rowIdentity\" [resourcerequest]=\"resourceRequest\" [displayfn]=\"displayFn\" #appFoo>\r\n    <ng-container content=\"toolbar\">\r\n        <mat-tab-group animationDuration=\"900ms\" [(selectedIndex)]=\"selectedIndex\" (selectedTabChange)=\"tabSelection($event)\">\r\n            <mat-tab *ngFor=\"let userlookupoption of userlookupoptions;\" [label]=\"userlookupoption\">\r\n                <ng-template *ngIf=\"userlookupoption == 0\" mat-tab-label>\r\n                    <mat-icon style=\"margin-right: 10px;\">emoji_people</mat-icon>\r\n                    <span>My User's</span>\r\n                </ng-template>\r\n                <ng-template *ngIf=\"userlookupoption == 1\" mat-tab-label>\r\n                    <mat-icon style=\"margin-right: 10px;\">person</mat-icon>\r\n                    <span>User's</span>\r\n                </ng-template>\r\n                <ng-template *ngIf=\"userlookupoption == 2\" mat-tab-label>\r\n                    <mat-icon style=\"margin-right: 10px;\">group</mat-icon>\r\n                    <span>Group's</span>\r\n                </ng-template>\r\n            </mat-tab>\r\n        </mat-tab-group>\r\n    </ng-container>\r\n</assureclaims-common-baselookup>",
                    providers: [{
                            provide: NG_VALUE_ACCESSOR,
                            useExisting: forwardRef((/**
                             * @return {?}
                             */
                            function () { return UserLookupComponent; })),
                            multi: true
                        }],
                    styles: [""]
                }] }
    ];
    /** @nocollapse */
    UserLookupComponent.ctorParameters = function () { return [
        { type: Helper }
    ]; };
    UserLookupComponent.propDecorators = {
        appFoo: [{ type: ViewChild, args: ['appFoo', { static: false },] }],
        id: [{ type: Input, args: ['id',] }],
        lookupType: [{ type: Input, args: ['lookuptype',] }],
        mode: [{ type: Input, args: ['mode',] }],
        gridMode: [{ type: Input, args: ['gridmode',] }],
        label: [{ type: Input, args: ['label',] }],
        key: [{ type: Input, args: ['key',] }],
        required: [{ type: Input, args: ['isrequired',] }],
        userGridRequest: [{ type: Input, args: ['usergridrequest',] }],
        groupGridRequest: [{ type: Input, args: ['groupgridrequest',] }],
        userGridStateRequest: [{ type: Input, args: ['usergridstaterequest',] }],
        groupGridStateRequest: [{ type: Input, args: ['groupgridstaterequest',] }],
        resourceRequest: [{ type: Input, args: ['resourcerequest',] }],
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
    UserLookupComponent.prototype.appFoo;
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
    UserLookupComponent.prototype.displayFn;
    /** @type {?} */
    UserLookupComponent.prototype.setResult;
    /**
     * @type {?}
     * @private
     */
    UserLookupComponent.prototype.commonServiceEvent;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoidXNlcmxvb2t1cC5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9hc3N1cmVjbGFpbXMtY29tbW9uLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvbG9va3VwL3VzZXJsb29rdXAvdXNlcmxvb2t1cC5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7O0FBQUEsT0FBTyxFQUFFLFNBQVMsRUFBYyxTQUFTLEVBQVUsS0FBSyxFQUFFLE1BQU0sRUFBRSxZQUFZLEVBQUUsVUFBVSxFQUFFLE1BQU0sZUFBZSxDQUFDO0FBRWxILE9BQU8sRUFBRSxVQUFVLEVBQUUsTUFBTSxzQkFBc0IsQ0FBQztBQUNsRCxPQUFPLEVBQUUsV0FBVyxFQUFFLElBQUksRUFBRSxRQUFRLEVBQUUsa0JBQWtCLEVBQUUsTUFBTSwrQkFBK0IsQ0FBQztBQUVoRyxPQUFPLEVBQUUsbUJBQW1CLEVBQUUsTUFBTSxvQ0FBb0MsQ0FBQztBQUN6RSxPQUFPLEVBQUUsYUFBYSxFQUFFLE1BQU0scUJBQXFCLENBQUM7QUFDcEQsT0FBTyxFQUF3QixpQkFBaUIsRUFBRSxNQUFNLGdCQUFnQixDQUFDO0FBQ3pFLE9BQU8sRUFBRSxNQUFNLEVBQUUsTUFBTSw4QkFBOEIsQ0FBQztBQUV0RDtJQVV5QywrQ0FBYTtJQXlDcEQsNkJBQW9CLGtCQUEwQjtRQUE5QyxZQUNFLGlCQUFPLFNBQ1I7UUFGbUIsd0JBQWtCLEdBQWxCLGtCQUFrQixDQUFRO1FBcEN6QixnQkFBVSxHQUFnQixXQUFXLENBQUMsS0FBSyxDQUFDO1FBQ2xELFVBQUksR0FBUyxJQUFJLENBQUMsSUFBSSxDQUFDO1FBQ25CLGNBQVEsR0FBYSxRQUFRLENBQUMsS0FBSyxDQUFDO1FBVTNCLHVCQUFpQixHQUE4QixDQUFDLGtCQUFrQixDQUFDLE9BQU8sRUFBRSxrQkFBa0IsQ0FBQyxLQUFLLEVBQUUsa0JBQWtCLENBQUMsTUFBTSxDQUFDLENBQUM7UUFFN0osa0JBQVksR0FBeUMsSUFBSSxZQUFZLEVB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OEI7O0lBQzlCLGtDQUEwQjs7SUFDMUIsdUNBQXVDOztJQUN2Qyw4Q0FBb0Q7O0lBQ3BELCtDQUFzRDs7SUFDdEQsbURBQThEOztJQUM5RCxvREFBZ0U7O0lBQ2hFLDhDQUFvRDs7SUFDcEQsdUNBQW1DOztJQUNuQyxnREFBNko7O0lBQzdKLDJDQUNnRzs7SUFhaEcsMENBQVk7O0lBQ1osNENBQXlCOztJQUN6QiwyQ0FBOEI7O0lBQzlCLHlDQUE0Qjs7SUFDNUIsMENBQTZCOztJQUM3QiwwQ0FBc0I7O0lBQ3RCLCtDQUEyQjs7SUFDM0IscUNBQW9COztJQUNwQiwwQ0FBeUI7O0lBU3pCLGlEQUFvQzs7SUFDcEMsZ0RBQThCOztJQUU5QiwwQ0FHRTs7SUFFRiw2Q0FhQzs7SUFFRCwyQ0FVQzs7SUFFRCw0Q0FLQzs7SUFFRCwyQ0FnQkM7O0lBRUQsd0NBTUM7O0lBRUQsd0NBMEJDOzs7OztJQXRHVyxpREFBa0MiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBDb21wb25lbnQsIEVsZW1lbnRSZWYsIFZpZXdDaGlsZCwgT25Jbml0LCBJbnB1dCwgT3V0cHV0LCBFdmVudEVtaXR0ZXIsIGZvcndhcmRSZWYgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgSVJlcXVlc3QsIEVNZXRob2QgfSBmcm9tICcuLi8uLi8uLi9tb2RlbHMvc3RhcnR1cC9jb25maWd1cmF0aW9uLm1vZGVsJztcclxuaW1wb3J0IHsgSHR0cFBhcmFtcyB9IGZyb20gJ0Bhbmd1bGFyL2NvbW1vbi9odHRwJztcclxuaW1wb3J0IHsgRUxvb2t1cFR5cGUsIE1vZGUsIEdyaWRNb2RlLCBFVXNlckxvb2t1cE9wdGlvbnMgfSBmcm9tICcuLi8uLi8uLi9tb2RlbHMvbG9va3VwL2xvb2t1cCc7XHJcbmltcG9ydCB7IElVc2VycyB9IGZyb20gJy4uLy4uLy4uL21vZGVscy9sb29rdXAvbG9va3VwLm1vZGVsJztcclxuaW1wb3J0IHsgQmFzZWxvb2t1cENvbXBvbmVudCB9IGZyb20gJy4uL2Jhc2Vsb29rdXAvYmFzZWxvb2t1cC5jb21wb25lbnQnO1xyXG5pbXBvcnQgeyBCYXNlQ29tcG9uZW50IH0gZnJvbSAnLi4vLi4vYmFzZWNvbXBvbmVudCc7XHJcbmltcG9ydCB7IENvbnRyb2xWYWx1ZUFjY2Vzc29yLCBOR19WQUxVRV9BQ0NFU1NPUiB9IGZyb20gJ0Bhbmd1bGFyL2Zvcm1zJztcclxuaW1wb3J0IHsgSGVscGVyIH0gZnJvbSAnLi4vLi4vLi4vaGVscGVycy9ncmlkL2hlbHBlcic7XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogJ2Fzc3VyZWNsYWltcy1jb21tb24tdXNlci1sb29rdXAnLFxyXG4gIHRlbXBsYXRlVXJsOiAnLi91c2VybG9va3VwLmNvbXBvbmVudC5odG1sJyxcclxuICBzdHlsZVVybHM6IFsnLi91c2VybG9va3VwLmNvbXBvbmVudC5zY3NzJ10sXHJcbiAgcHJvdmlkZXJzOiBbe1xyXG4gICAgcHJvdmlkZTogTkdfVkFMVUVfQUNDRVNTT1IsXHJcbiAgICB1c2VFeGlzdGluZzogZm9yd2FyZFJlZigoKSA9PiBVc2VyTG9va3VwQ29tcG9uZW50KSxcclxuICAgIG11bHRpOiB0cnVlXHJcbiAgfV1cclxufSlcclxuZXhwb3J0IGNsYXNzIFVzZXJMb29rdXBDb21wb25lbnQgZXh0ZW5kcyBCYXNlQ29tcG9uZW50IGltcGxlbWVudHMgQ29udHJvbFZhbHVlQWNjZXNzb3Ige1xyXG5cclxuICBAVmlld0NoaWxkKCdhcHBGb28nLCB7IHN0YXRpYzogZmFsc2UgfSkgYXBwRm9vOiBCYXNlbG9va3VwQ29tcG9uZW50PElVc2VycyB8IEFycmF5PElVc2Vycz4+O1xyXG5cclxuICBASW5wdXQoJ2lkJykgaWQ6IHN0cmluZztcclxuICBASW5wdXQoJ2xvb2t1cHR5cGUnKSBsb29rdXBUeXBlOiBFTG9va3VwVHlwZSA9IEVMb29rdXBUeXBlLk1VTFRJO1xyXG4gIEBJbnB1dCgnbW9kZScpIG1vZGU6IE1vZGUgPSBNb2RlLkdSSUQ7XHJcbiAgQElucHV0KCdncmlkbW9kZScpIGdyaWRNb2RlOiBHcmlkTW9kZSA9IEdyaWRNb2RlLk1PREFsO1xyXG4gIEBJbnB1dCgnbGFiZWwnKSBsYWJlbDogc3RyaW5nO1xyXG4gIEBJbnB1dCgna2V5Jykga2V5OiBzdHJpbmc7XHJcbiAgQElucHV0KCdpc3JlcXVpcmVkJykgcmVxdWlyZWQ6IGJvb2xlYW47XHJcbiAgQElucHV0KCd1c2VyZ3JpZHJlcXVlc3QnKSB1c2VyR3JpZFJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIEBJbnB1dCgnZ3JvdXBncmlkcmVxdWVzdCcpIGdyb3VwR3JpZFJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIEBJbnB1dCgndXNlcmdyaWRzdGF0ZXJlcXVlc3QnKSB1c2VyR3JpZFN0YXRlUmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgQElucHV0KCdncm91cGdyaWRzdGF0ZXJlcXVlc3QnKSBncm91cEdyaWRTdGF0ZVJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIEBJbnB1dCgncmVzb3VyY2VyZXF1ZXN0JykgcmVzb3VyY2VSZXF1ZXN0OiBJUmVxdWVzdDtcclxuICBASW5wdXQoJ2Rpc2FibGVkJykgZGlzYWJsZWQ6IGZhbHNlO1xyXG4gIEBJbnB1dCgndXNlcmxvb2t1cG9wdGlvbnMnKSB1c2VybG9va3Vwb3B0aW9uczogQXJyYXk8RVVzZXJMb29rdXBPcHRpb25zPiA9IFtFVXNlckxvb2t1cE9wdGlvbnMuTXlVc2VycywgRVVzZXJMb29rdXBPcHRpb25zLlVzZXJzLCBFVXNlckxvb2t1cE9wdGlvbnMuR3JvdXBzXTtcclxuICBAT3V0cHV0KClcclxuICByZXN1bHRDaGFuZ2U6IEV2ZW50RW1pdHRlcjxJVXNlcnMgfCBBcnJheTxJVXNlcnM+PiA9IG5ldyBFdmVudEVtaXR0ZXI8SVVzZXJzIHwgQXJyYXk8SVVzZXJzPj4oKTtcclxuICBASW5wdXQoKVxyXG4gIGdldCByZXN1bHQoKSB7XHJcbiAgICByZXR1cm4gdGhpcy5yZXN1bHRWYWx1ZTtcclxuICB9XHJcblxyXG4gIHNldCByZXN1bHQodmFsKSB7XHJcbiAgICBjb25zb2xlLmxvZygnY2FsbCB1c2VyIGxvb2t1cCcpO1xyXG4gICAgdGhpcy5yZXN1bHRWYWx1ZSA9IHZhbDtcclxuICAgIHRoaXMucmVzdWx0Q2hhbmdlLmVtaXQodGhpcy5yZXN1bHRWYWx1ZSk7XHJcbiAgICB0aGlzLnJlZ2lzdGVyT25DaGFuZ2VGbih0aGlzLnJlc3VsdFZhbHVlKTtcclxuICB9XHJcblxyXG4gIHJlc3VsdFZhbHVlO1xyXG4gIHNlbGVjdGVkSW5kZXg6bnVtYmVyID0gMDtcclxuICBhbGxvd015VXNlcnM6IGJvb2xlYW4gPSBmYWxzZTtcclxuICBhbGxvd1VzZXJzOiBib29sZWFuID0gZmFsc2U7XHJcbiAgYWxsb3dHcm91cHM6IGJvb2xlYW4gPSBmYWxzZTtcclxuICBncmlkUmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgZ3JpZFN0YXRlUmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgZ3JpZElkOiBzdHJpbmcgPSAnJztcclxuICByb3dJZGVudGl0eTogc3RyaW5nID0gJyc7XHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSBjb21tb25TZXJ2aWNlRXZlbnQ6IEhlbHBlciwpIHtcclxuICAgIHN1cGVyKCk7XHJcbiAgfVxyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICAgIHRoaXMuVXBkYXRlTG9va3VwT3B0aW9ucygpO1xyXG4gIH1cclxuXHJcbiAgcmVnaXN0ZXJPbkNoYW5nZUZuID0gKHZhbHVlKSA9PiB7IH07XHJcbiAgcmVnaXN0ZXJPblRvdWNoRm4gPSAoKSA9PiB7IH07XHJcblxyXG4gIGxvb2t1cEV2ZW50ID0gKHZhbHVlKSA9PiB7XHJcbiAgICBjb25zb2xlLmxvZygnbG9va3VwIGV2ZW50Jyk7XHJcbiAgICBjb25zb2xlLmxvZyh2YWx1ZSk7XHJcbiAgfTtcclxuXHJcbiAgZ2V0TXlVc2Vyc0xpc3QgPSAoKSA9PiB7XHJcbiAgICB0aGlzLmdyaWRTdGF0ZVJlcXVlc3QgPSB0aGlzLnVzZXJHcmlkU3RhdGVSZXF1ZXN0O1xyXG4gICAgdGhpcy5ncmlkSWQgPSBcIm15dXNlcnNncmlkXCI7XHJcbiAgICB0aGlzLnJvd0lkZW50aXR5ID0gXCJ1c2Vyc1wiO1xyXG4gICAgdGhpcy5ncmlkUmVxdWVzdCA9IHRoaXMudXNlckdyaWRSZXF1ZXN0O1xyXG4gICAgaWYgKHRoaXMuZ3JpZFJlcXVlc3QpIHtcclxuICAgICAgaWYgKHRoaXMuZ3JpZFJlcXVlc3QucGFyYW1zKSB7XHJcbiAgICAgICAgdGhpcy5ncmlkUmVxdWVzdC5wYXJhbXMgPSB0aGlzLmdyaWRSZXF1ZXN0LnBhcmFtcy5hcHBlbmQoJ3ZpZXcnLCAnbXl1c2VyJyk7XHJcbiAgICAgIH1cclxuICAgICAgZWxzZSB7XHJcbiAgICAgICAgdGhpcy5ncmlkUmVxdWVzdC5wYXJhbXMgPSBuZXcgSHR0cFBhcmFtcygpLnNldCgndmlldycsICdteXVzZXInKTtcclxuICAgICAgfVxyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgZ2V0VXNlcnNMaXN0ID0gKCkgPT4ge1xyXG4gICAgdGhpcy5ncmlkU3RhdGVSZXF1ZXN0ID0gdGhpcy51c2VyR3JpZFN0YXRlUmVxdWVzdDtcclxuICAgIHRoaXMuZ3JpZElkID0gXCJ1c2Vyc2dyaWRcIjtcclxuICAgIHRoaXMucm93SWRlbnRpdHkgPSBcInVzZXJzXCI7XHJcbiAgICB0aGlzLmdyaWRSZXF1ZXN0ID0gdGhpcy51c2VyR3JpZFJlcXVlc3Q7XHJcbiAgICBpZiAodGhpcy5ncmlkUmVxdWVzdCkge1xyXG4gICAgICBpZiAodGhpcy5ncmlkUmVxdWVzdC5wYXJhbXMgJiYgdGhpcy5ncmlkUmVxdWVzdC5wYXJhbXMuaGFzKCd2aWV3JykpIHtcclxuICAgICAgICB0aGlzLmdyaWRSZXF1ZXN0LnBhcmFtcyA9IHRoaXMuZ3JpZFJlcXVlc3QucGFyYW1zLmRlbGV0ZSgndmlldycpO1xyXG4gICAgICB9XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBnZXRHcm91cHNMaXN0ID0gKCkgPT4ge1xyXG4gICAgdGhpcy5ncmlkU3RhdGVSZXF1ZXN0ID0gdGhpcy5ncm91cEdyaWRTdGF0ZVJlcXVlc3Q7XHJcbiAgICB0aGlzLmdyaWRJZCA9IFwiZ3JvdXBzZ3JpZFwiO1xyXG4gICAgdGhpcy5yb3dJZGVudGl0eSA9IFwiZ3JvdXBzXCI7XHJcbiAgICB0aGlzLmdyaWRSZXF1ZXN0ID0gdGhpcy5ncm91cEdyaWRSZXF1ZXN0O1xyXG4gIH1cclxuXHJcbiAgdGFiU2VsZWN0aW9uID0gKHRhYkluZm8pID0+IHtcclxuICAgIGlmICh0YWJJbmZvICYmIHRhYkluZm8udGFiKSB7XHJcbiAgICAgIGxldCB0YWJMYWJlbCA9IHRhYkluZm8udGFiLnRleHRMYWJlbDtcclxuICAgICAgc3dpdGNoICh0YWJMYWJlbCkge1xyXG4gICAgICAgIGNhc2UgRVVzZXJMb29rdXBPcHRpb25zLk15VXNlcnM6XHJcbiAgICAgICAgICB0aGlzLmdldE15VXNlcnNMaXN0KCk7XHJcbiAgICAgICAgICBicmVhaztcclxuICAgICAgICBjYXNlIEVVc2VyTG9va3VwT3B0aW9ucy5Vc2VyczpcclxuICAgICAgICAgIHRoaXMuZ2V0VXNlcnNMaXN0KCk7XHJcbiAgICAgICAgICBicmVhaztcclxuICAgICAgICBjYXNlIEVVc2VyTG9va3VwT3B0aW9ucy5Hcm91cHM6XHJcbiAgICAgICAgICB0aGlzLmdldEdyb3Vwc0xpc3QoKTtcclxuICAgICAgICAgIGJyZWFrO1xyXG4gICAgICB9XHJcbiAgICAgIHRoaXMuc2VsZWN0ZWRJbmRleCA9IHRhYkluZm8uaW5kZXg7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBkaXNwbGF5Rm4gPSAodXNlcjogSVVzZXJzKSA9PiB7XHJcbiAgICBpZiAodXNlciAmJiB1c2VyLm5hbWUpIHtcclxuICAgICAgcmV0dXJuIHVzZXIubmFtZTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHJldHVybiAnJztcclxuICAgIH1cclxuICB9XHJcblxyXG4gIHNldFJlc3VsdCA9ICh2YWwpID0+IHtcclxuICAgIHZhciByZXN1bHRWYWx1ZXMgPSBbXTtcclxuICAgIHN3aXRjaCAodGhpcy5sb29rdXBUeXBlKSB7XHJcbiAgICAgIGNhc2UgRUxvb2t1cFR5cGUuTVVMVEk6XHJcbiAgICAgICAgaWYgKCF0aGlzLnJlc3VsdFZhbHVlKSB7XHJcbiAgICAgICAgICB0aGlzLnJlc3VsdFZhbHVlID0gW107XHJcbiAgICAgICAgfVxyXG4gICAgICAgIGlmICh2YWwuY29uc3RydWN0b3IgPT09IEFycmF5KSB7XHJcbiAgICAgICAgICB2YWwuZm9yRWFjaChlbGVtZW50ID0+IHtcclxuICAgICAgICAgICAgY29uc3QgZmlsdGVyZWRWYWx1ZSA9IHRoaXMucmVzdWx0VmFsdWUuZmlsdGVyKCh4KSA9PiAoeC5pZCA9PT0gZWxlbWVudC5pZCAmJiB4LnR5cGUgPT09IGVsZW1lbnQudHlwZSkpO1xyXG4gICAgICAgICAgICBpZiAoZmlsdGVyZWRWYWx1ZSA9PSBudWxsIHx8IChmaWx0ZXJlZFZhbHVlICE9IG51bGwgJiYgZmlsdGVyZWRWYWx1ZS5sZW5ndGggPT09IDApICYmIGVsZW1lbnQgIT0gbnVsbCAmJiBlbGVtZW50LmlkID4gMCkge1xyXG4gICAgICAgICAgICAgIHJlc3VsdFZhbHVlcy5wdXNoKGVsZW1lbnQpO1xyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICB9KTtcclxuICAgICAgICB9IGVsc2Uge1xyXG4gICAgICAgICAgY29uc3QgZmlsdGVyZWRWYWx1ZSA9IHRoaXMucmVzdWx0VmFsdWUuZmlsdGVyKCh4KSA9PiAoeC5pZCA9PT0gdmFsLmlkICYmIHgudHlwZSA9PT0gdmFsLnR5cGUpKTtcclxuICAgICAgICAgIGlmICghZmlsdGVyZWRWYWx1ZSAmJiB2YWwuaWQgPiAwKSB7XHJcbiAgICAgICAgICAgIHJlc3VsdFZhbHVlcy5wdXNoKHZhbCk7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBkZWZhdWx0OlxyXG4gICAgICAgIHJlc3VsdFZhbHVlcyA9IHZhbCAhPSBudWxsICYmIHZhbC5pZCA+IDAgPyB2YWwgOiByZXN1bHRWYWx1ZXM7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICB9XHJcbiAgICByZXR1cm4gcmVzdWx0VmFsdWVzO1xyXG4gIH1cclxuXHJcblxyXG4gIHdyaXRlVmFsdWUodmFsOiBhbnkpOiB2b2lkIHtcclxuICAgIGlmICh2YWwpXHJcbiAgICAgIHRoaXMucmVzdWx0VmFsdWUgPSB2YWw7XHJcbiAgICBlbHNlXHJcbiAgICAgIHRoaXMucmVzdWx0VmFsdWUgPSB0aGlzLmxvb2t1cFR5cGUgPT09IEVMb29rdXBUeXBlLk1VTFRJID8gW10gOiB7fTtcclxuICB9XHJcblxyXG4gIHJlZ2lzdGVyT25DaGFuZ2UoZm46IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5yZWdpc3Rlck9uQ2hhbmdlRm4gPSBmbjtcclxuICB9XHJcblxyXG4gIHJlZ2lzdGVyT25Ub3VjaGVkKGZuOiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMucmVnaXN0ZXJPblRvdWNoRm4gPSBmbjtcclxuICB9XHJcblxyXG4gIHByaXZhdGUgVXBkYXRlTG9va3VwT3B0aW9ucygpOiB2b2lkIHtcclxuICAgIHRoaXMudXNlcmxvb2t1cG9wdGlvbnMuZm9yRWFjaChvcHRpb24gPT4ge1xyXG4gICAgICBzd2l0Y2ggKG9wdGlvbikge1xyXG4gICAgICAgIGNhc2UgRVVzZXJMb29rdXBPcHRpb25zLk15VXNlcnM6XHJcbiAgICAgICAgICB0aGlzLmFsbG93TXlVc2VycyA9IHRydWU7XHJcbiAgICAgICAgICBicmVhaztcclxuICAgICAgICBjYXNlIEVVc2VyTG9va3VwT3B0aW9ucy5Vc2VyczpcclxuICAgICAgICAgIHRoaXMuYWxsb3dVc2VycyA9IHRydWU7XHJcbiAgICAgICAgICBicmVhaztcclxuICAgICAgICBjYXNlIEVVc2VyTG9va3VwT3B0aW9ucy5Hcm91cHM6XHJcbiAgICAgICAgICB0aGlzLmFsbG93R3JvdXBzID0gdHJ1ZTtcclxuICAgICAgICAgIGJyZWFrO1xyXG4gICAgICB9XHJcbiAgICB9KTtcclxuICAgIGlmICh0aGlzLnVzZXJsb29rdXBvcHRpb25zLmluZGV4T2YoRVVzZXJMb29rdXBPcHRpb25zLk15VXNlcnMpID49IDApXHJcbiAgICAgIHRoaXMuZ2V0TXlVc2Vyc0xpc3QoKTtcclxuICAgIGVsc2UgaWYgKHRoaXMudXNlcmxvb2t1cG9wdGlvbnMuaW5kZXhPZihFVXNlckxvb2t1cE9wdGlvbnMuVXNlcnMpID49IDApXHJcbiAgICAgIHRoaXMuZ2V0VXNlcnNMaXN0KCk7XHJcbiAgICBlbHNlIGlmICh0aGlzLnVzZXJsb29rdXBvcHRpb25zLmluZGV4T2YoRVVzZXJMb29rdXBPcHRpb25zLkdyb3VwcykgPj0gMClcclxuICAgICAgdGhpcy5nZXRHcm91cHNMaXN0KCk7XHJcbiAgfVxyXG59XHJcbiJdfQ==