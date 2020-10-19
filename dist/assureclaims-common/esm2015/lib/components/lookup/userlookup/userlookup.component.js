/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/lookup/userlookup/userlookup.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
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
export class UserLookupComponent extends BaseComponent {
    /**
     * @param {?} commonServiceEvent
     * @param {?} lookupService
     * @param {?} messageService
     */
    constructor(commonServiceEvent, lookupService, messageService) {
        super();
        this.commonServiceEvent = commonServiceEvent;
        this.lookupService = lookupService;
        this.messageService = messageService;
        this.lookupType = ELookupType.MULTI;
        this.mode = Mode.GRID;
        this.gridMode = GridMode.MODAl;
        this.userlookupoptions = [EUserLookupOptions.MyUsers, EUserLookupOptions.Users, EUserLookupOptions.Groups];
        this.resultChange = new EventEmitter();
        this.lookupTypeValues = ELookupType;
        this.selectedIndex = 0;
        this.allowMyUsers = false;
        this.allowUsers = false;
        this.allowGroups = false;
        this.gridId = '';
        this.rowIdentity = '';
        this.enableQuickLookup = false;
        this.registerOnChangeFn = (/**
         * @param {?} value
         * @return {?}
         */
        (value) => { });
        this.registerOnTouchFn = (/**
         * @return {?}
         */
        () => { });
        this.lookupEvent = (/**
         * @param {?} value
         * @return {?}
         */
        (value) => {
            switch (value) {
                case EAction.ADD:
                    this.registerOnChangeFn(this.result);
                    break;
                case EAction.REMOVE:
                    this.registerOnChangeFn(this.result);
                    break;
                case EAction.NOSELECTEDROW:
                    switch (this.selectedTab) {
                        case EUserLookupOptions.MyUsers:
                        case EUserLookupOptions.Users:
                            this.messageService.Error(this.resources.usersselectionerror);
                            break;
                        case EUserLookupOptions.Groups:
                            this.messageService.Error(this.resources.groupsselectionerror);
                            break;
                    }
                    break;
                case EAction.PANELOPEN:
                    this.selectedIndex = 0;
                    break;
            }
        });
        this.getMyUsersList = (/**
         * @return {?}
         */
        () => {
            this.gridStateRequest = this.userGridStateRequest;
            this.gridId = "myusersgrid";
            this.rowIdentity = "users";
            this.gridRequest = this.myUserGridRequest;
            this.selectedTab = EUserLookupOptions.MyUsers;
        });
        this.getUsersList = (/**
         * @return {?}
         */
        () => {
            this.gridStateRequest = this.userGridStateRequest;
            this.gridId = "usersgrid";
            this.rowIdentity = "users";
            this.gridRequest = this.userGridRequest;
            this.selectedTab = EUserLookupOptions.Users;
        });
        this.getGroupsList = (/**
         * @return {?}
         */
        () => {
            this.gridStateRequest = this.groupGridStateRequest;
            this.gridId = "groupsgrid";
            this.rowIdentity = "groups";
            this.gridRequest = this.groupGridRequest;
            this.selectedTab = EUserLookupOptions.Groups;
        });
        this.tabSelection = (/**
         * @param {?} tabInfo
         * @return {?}
         */
        (tabInfo) => {
            if (tabInfo && tabInfo.tab) {
                /** @type {?} */
                let tabLabel = tabInfo.tab.textLabel;
                this.baseLookup.showGrid = false;
                switch (tabLabel) {
                    case EUserLookupOptions.MyUsers:
                        this.getMyUsersList();
                        break;
                    case EUserLookupOptions.Users:
                        this.getUsersList();
                        break;
                    case EUserLookupOptions.Groups:
                        this.getGroupsList();
                        break;
                }
                this.selectedIndex = tabInfo.index;
                setTimeout((/**
                 * @return {?}
                 */
                () => { this.baseLookup.showGrid = true; }));
                //this.baseLookup.reloadLookupGrid();
            }
        });
        this.gridEventResponse = (/**
         * @param {?} ev
         * @return {?}
         */
        (ev) => {
            /** @type {?} */
            let returnValue = false;
            switch (ev.eventtype) {
                case EventType.CLICK:
                    if (ev.cell && ev.cell.colId == 'isFavorite') {
                        /** @type {?} */
                        const row = ev.data;
                        if (row && row._options && row._options.links) {
                            /** @type {?} */
                            let link = row._options.links.filter((/**
                             * @param {?} x
                             * @return {?}
                             */
                            (x) => (x.rel && x.rel.toLowerCase() === 'update' && x.method && x.method.toLowerCase() === 'patch')));
                            if (link.length > 0) {
                                /** @type {?} */
                                let request = {
                                    url: link[0].href,
                                    methodtype: EMethod.PATCH,
                                    body: {
                                        IsFavorite: row.isFavorite
                                    }
                                };
                                this.lookupService.updateFavoriteUser(request).subscribe((/**
                                 * @param {?} response
                                 * @return {?}
                                 */
                                (response) => {
                                    if (this.selectedTab == EUserLookupOptions.MyUsers) {
                                        this.baseLookup.showGrid = false;
                                        if (response == true) {
                                            returnValue = false;
                                        }
                                        setTimeout((/**
                                         * @return {?}
                                         */
                                        () => { this.baseLookup.showGrid = true; }), 100);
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
        this.displayFn = (/**
         * @param {?} user
         * @return {?}
         */
        (user) => {
            if (user && user.name) {
                return user.name;
            }
            else {
                return '';
            }
        });
        this.setResult = (/**
         * @param {?} val
         * @param {?} baseResult
         * @return {?}
         */
        (val, baseResult) => {
            /** @type {?} */
            var resultValues = [];
            switch (this.lookupType) {
                case ELookupType.MULTI:
                    if (!this.resultValue || (baseResult == null || baseResult.length == 0)) {
                        this.resultValue = [];
                    }
                    if (val.constructor === Array) {
                        val.forEach((/**
                         * @param {?} element
                         * @return {?}
                         */
                        element => {
                            /** @type {?} */
                            const filteredValue = this.resultValue.filter((/**
                             * @param {?} x
                             * @return {?}
                             */
                            (x) => (x.id === element.id && (x.type != null && element.type != null && x.type.toLowerCase() === element.type.toLowerCase()))));
                            if (filteredValue == null || (filteredValue != null && filteredValue.length === 0) && element != null && element.id > 0) {
                                resultValues.push(element);
                            }
                        }));
                    }
                    else {
                        /** @type {?} */
                        const filteredValue = this.resultValue.filter((/**
                         * @param {?} x
                         * @return {?}
                         */
                        (x) => (x.id === val.id && x.type === val.type)));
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
    }
    ;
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
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        this.UpdateLookupOptions();
        this.GetLookupResources();
    }
    /**
     * @param {?} val
     * @return {?}
     */
    writeValue(val) {
        if (val)
            this.resultValue = val;
        else
            this.resultValue = this.lookupType === ELookupType.MULTI ? [] : {};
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
     * @param {?} value
     * @return {?}
     */
    setDisabledState(value) {
        this.disabled = value;
    }
    /**
     * @private
     * @return {?}
     */
    UpdateLookupOptions() {
        this.userlookupoptions.forEach((/**
         * @param {?} option
         * @return {?}
         */
        option => {
            switch (option) {
                case EUserLookupOptions.MyUsers:
                    this.allowMyUsers = true;
                    break;
                case EUserLookupOptions.Users:
                    this.allowUsers = true;
                    break;
                case EUserLookupOptions.Groups:
                    this.allowGroups = true;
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
    }
    /**
     * @private
     * @return {?}
     */
    GetLookupResources() {
        this.lookupService.getResource(this.lookupResourceRequest).subscribe((/**
         * @param {?} resource
         * @return {?}
         */
        (resource) => {
            if (resource && resource._embedded && resource._embedded.pageResources)
                this.resources = resource._embedded.pageResources;
        }));
    }
}
UserLookupComponent.decorators = [
    { type: Component, args: [{
                selector: 'assureclaims-common-user-lookup',
                template: "<assureclaims-common-baselookup [id]=\"gridId\" [lookuptype]=\"lookupType\" (lookupEvent)=\"lookupEvent($event)\"\r\n  [customtoolbar]=\"true\" [mode]=\"mode\" [label]=\"label\" [key]=\"key\" [required]=\"required\" [(result)]=\"result\"\r\n  [gridmode]=\"gridMode\" [sourcerequest]=\"gridRequest\" [gridstaterequest]=\"gridStateRequest\"\r\n  [defaulttoolbar]=\"lookupType === lookupTypeValues.SINGLE ? false : true\" [enablequicklookup]=\"enableQuickLookup\"\r\n  [quicklookuprequest]=\"quickLookupRequest\" [setSelectionResult]=\"setResult\" [disabled]=\"disabled\" [node]=\"rowIdentity\"\r\n  [lookupGridEvent]=\"gridEventResponse\" [resourcerequest]=\"resourceRequest\" [displayfn]=\"displayFn\" #baseLookup>\r\n  <ng-container content=\"toolbar\">\r\n    <mat-tab-group animationDuration=\"900ms\" class=\"hidden-tab-content tabs-holder\" [(selectedIndex)]=\"selectedIndex\"\r\n      (selectedTabChange)=\"tabSelection($event)\">\r\n      <mat-tab *ngFor=\"let userlookupoption of userlookupoptions;\" [label]=\"userlookupoption\">\r\n        <ng-template *ngIf=\"userlookupoption == 0\" mat-tab-label>\r\n          <mat-icon style=\"margin-right: 10px;\">emoji_people</mat-icon>\r\n          <span>{{resources?.lblMyUsers}}</span>\r\n        </ng-template>\r\n        <ng-template *ngIf=\"userlookupoption == 1\" mat-tab-label>\r\n          <mat-icon style=\"margin-right: 10px;\">person</mat-icon>\r\n          <span>{{resources?.lblUsers}}</span>\r\n        </ng-template>\r\n        <ng-template *ngIf=\"userlookupoption == 2\" mat-tab-label>\r\n          <mat-icon style=\"margin-right: 10px;\">group</mat-icon>\r\n          <span>{{resources?.lblGroups}}</span>\r\n        </ng-template>\r\n      </mat-tab>\r\n    </mat-tab-group>\r\n  </ng-container>\r\n</assureclaims-common-baselookup>\r\n",
                encapsulation: ViewEncapsulation.None,
                providers: [{
                        provide: NG_VALUE_ACCESSOR,
                        useExisting: forwardRef((/**
                         * @return {?}
                         */
                        () => UserLookupComponent)),
                        multi: true,
                    }],
                styles: [".hidden-tab-content .mat-tab-body{height:0!important;overflow:hidden!important;display:none!important;min-height:0!important}.tabs-holder .mat-ink-bar{min-width:160px}"]
            }] }
];
/** @nocollapse */
UserLookupComponent.ctorParameters = () => [
    { type: Helper },
    { type: LookupService },
    { type: MessageService }
];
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoidXNlcmxvb2t1cC5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9hc3N1cmVjbGFpbXMtY29tbW9uLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvbG9va3VwL3VzZXJsb29rdXAvdXNlcmxvb2t1cC5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUsU0FBUyxFQUFjLFNBQVMsRUFBVSxLQUFLLEVBQUUsTUFBTSxFQUFFLFlBQVksRUFBRSxVQUFVLEVBQUUsaUJBQWlCLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFDckksT0FBTyxFQUFZLE9BQU8sRUFBRSxPQUFPLEVBQUUsTUFBTSw2Q0FBNkMsQ0FBQztBQUV6RixPQUFPLEVBQUUsV0FBVyxFQUFFLElBQUksRUFBRSxRQUFRLEVBQUUsa0JBQWtCLEVBQUUsTUFBTSwrQkFBK0IsQ0FBQztBQUVoRyxPQUFPLEVBQUUsbUJBQW1CLEVBQUUsTUFBTSxvQ0FBb0MsQ0FBQztBQUN6RSxPQUFPLEVBQUUsYUFBYSxFQUFFLE1BQU0scUJBQXFCLENBQUM7QUFDcEQsT0FBTyxFQUF3QixpQkFBaUIsRUFBRSxNQUFNLGdCQUFnQixDQUFDO0FBQ3pFLE9BQU8sRUFBRSxNQUFNLEVBQUUsTUFBTSw4QkFBOEIsQ0FBQztBQUN0RCxPQUFPLEVBQUUsU0FBUyxFQUFFLE1BQU0saUNBQWlDLENBQUM7QUFDNUQsT0FBTyxFQUFFLGFBQWEsRUFBRSxNQUFNLHlDQUF5QyxDQUFDO0FBRXhFLE9BQU8sRUFBRSxjQUFjLEVBQUUsTUFBTSw2Q0FBNkMsQ0FBQztBQWU3RSxNQUFNLE9BQU8sbUJBQW9CLFNBQVEsYUFBYTs7Ozs7O0lBK0NwRCxZQUFvQixrQkFBMEIsRUFBVSxhQUE0QixFQUFVLGNBQThCO1FBQzFILEtBQUssRUFBRSxDQUFDO1FBRFUsdUJBQWtCLEdBQWxCLGtCQUFrQixDQUFRO1FBQVUsa0JBQWEsR0FBYixhQUFhLENBQWU7UUFBVSxtQkFBYyxHQUFkLGNBQWMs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RSx1Q0FBbUM7O0lBQ25DLGdEQUE2Sjs7SUFDN0osMkNBQ2dHOztJQVloRywwQ0FBWTs7SUFDWiwrQ0FBK0I7O0lBQy9CLDRDQUEwQjs7SUFDMUIsMENBQWdDOztJQUNoQywyQ0FBOEI7O0lBQzlCLHlDQUE0Qjs7SUFDNUIsMENBQTZCOztJQUM3QiwwQ0FBc0I7O0lBQ3RCLCtDQUEyQjs7SUFDM0IscUNBQW9COztJQUNwQiwwQ0FBeUI7O0lBQ3pCLHdDQUFlOztJQUNmLGlEQUE2Qjs7SUFDN0IsZ0RBQW1DOztJQVVuQyxpREFBb0M7O0lBQ3BDLGdEQUE4Qjs7SUFFOUIsMENBdUJFOztJQUVGLDZDQU1DOztJQUVELDJDQU1DOztJQUVELDRDQU1DOztJQUVELDJDQW1CQzs7SUFFRCxnREFxQ0M7O0lBRUQsd0NBTUM7O0lBRUQsd0NBMEJDOzs7OztJQTNKVyxpREFBa0M7Ozs7O0lBQUUsNENBQW9DOzs7OztJQUFFLDZDQUFzQyIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IENvbXBvbmVudCwgRWxlbWVudFJlZiwgVmlld0NoaWxkLCBPbkluaXQsIElucHV0LCBPdXRwdXQsIEV2ZW50RW1pdHRlciwgZm9yd2FyZFJlZiwgVmlld0VuY2Fwc3VsYXRpb24gfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgSVJlcXVlc3QsIEVNZXRob2QsIEVBY3Rpb24gfSBmcm9tICcuLi8uLi8uLi9tb2RlbHMvc3RhcnR1cC9jb25maWd1cmF0aW9uLm1vZGVsJztcclxuaW1wb3J0IHsgSHR0cFBhcmFtcyB9IGZyb20gJ0Bhbmd1bGFyL2NvbW1vbi9odHRwJztcclxuaW1wb3J0IHsgRUxvb2t1cFR5cGUsIE1vZGUsIEdyaWRNb2RlLCBFVXNlckxvb2t1cE9wdGlvbnMgfSBmcm9tICcuLi8uLi8uLi9tb2RlbHMvbG9va3VwL2xvb2t1cCc7XHJcbmltcG9ydCB7IElVc2VycyB9IGZyb20gJy4uLy4uLy4uL21vZGVscy9sb29rdXAvbG9va3VwLm1vZGVsJztcclxuaW1wb3J0IHsgQmFzZWxvb2t1cENvbXBvbmVudCB9IGZyb20gJy4uL2Jhc2Vsb29rdXAvYmFzZWxvb2t1cC5jb21wb25lbnQnO1xyXG5pbXBvcnQgeyBCYXNlQ29tcG9uZW50IH0gZnJvbSAnLi4vLi4vYmFzZWNvbXBvbmVudCc7XHJcbmltcG9ydCB7IENvbnRyb2xWYWx1ZUFjY2Vzc29yLCBOR19WQUxVRV9BQ0NFU1NPUiB9IGZyb20gJ0Bhbmd1bGFyL2Zvcm1zJztcclxuaW1wb3J0IHsgSGVscGVyIH0gZnJvbSAnLi4vLi4vLi4vaGVscGVycy9ncmlkL2hlbHBlcic7XHJcbmltcG9ydCB7IEV2ZW50VHlwZSB9IGZyb20gJy4uLy4uLy4uL21vZGVscy9ncmlkL2dyaWQubW9kZWwnO1xyXG5pbXBvcnQgeyBMb29rdXBTZXJ2aWNlIH0gZnJvbSAnLi4vLi4vLi4vc2VydmljZXMvbG9va3VwL2xvb2t1cC5zZXJ2aWNlJztcclxuaW1wb3J0IHsgT2JzZXJ2YWJsZSB9IGZyb20gJ3J4anMnO1xyXG5pbXBvcnQgeyBNZXNzYWdlU2VydmljZSB9IGZyb20gJy4vLi4vLi4vLi4vc2VydmljZXMvdG9hc3Rlci9tZXNzYWdlLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBBY3Rpb24gfSBmcm9tICdyeGpzL2ludGVybmFsL3NjaGVkdWxlci9BY3Rpb24nO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6ICdhc3N1cmVjbGFpbXMtY29tbW9uLXVzZXItbG9va3VwJyxcclxuICB0ZW1wbGF0ZVVybDogJy4vdXNlcmxvb2t1cC5jb21wb25lbnQuaHRtbCcsXHJcbiAgc3R5bGVVcmxzOiBbJy4vdXNlcmxvb2t1cC5jb21wb25lbnQuc2NzcyddLFxyXG4gIGVuY2Fwc3VsYXRpb246IFZpZXdFbmNhcHN1bGF0aW9uLk5vbmUsXHJcbiAgcHJvdmlkZXJzOiBbe1xyXG4gICAgcHJvdmlkZTogTkdfVkFMVUVfQUNDRVNTT1IsXHJcbiAgICB1c2VFeGlzdGluZzogZm9yd2FyZFJlZigoKSA9PiBVc2VyTG9va3VwQ29tcG9uZW50KSxcclxuICAgIG11bHRpOiB0cnVlLFxyXG5cclxuICB9XVxyXG59KVxyXG5leHBvcnQgY2xhc3MgVXNlckxvb2t1cENvbXBvbmVudCBleHRlbmRzIEJhc2VDb21wb25lbnQgaW1wbGVtZW50cyBDb250cm9sVmFsdWVBY2Nlc3NvciB7XHJcblxyXG4gIEBWaWV3Q2hpbGQoJ2Jhc2VMb29rdXAnLCB7IHN0YXRpYzogZmFsc2UgfSkgYmFzZUxvb2t1cDogQmFzZWxvb2t1cENvbXBvbmVudDxJVXNlcnMgfCBBcnJheTxJVXNlcnM+Pjs7XHJcblxyXG4gIEBJbnB1dCgnaWQnKSBpZDogc3RyaW5nO1xyXG4gIEBJbnB1dCgnbG9va3VwdHlwZScpIGxvb2t1cFR5cGU6IEVMb29rdXBUeXBlID0gRUxvb2t1cFR5cGUuTVVMVEk7XHJcbiAgQElucHV0KCdtb2RlJykgbW9kZTogTW9kZSA9IE1vZGUuR1JJRDtcclxuICBASW5wdXQoJ2dyaWRtb2RlJykgZ3JpZE1vZGU6IEdyaWRNb2RlID0gR3JpZE1vZGUuTU9EQWw7XHJcbiAgQElucHV0KCdsYWJlbCcpIGxhYmVsOiBzdHJpbmc7XHJcbiAgQElucHV0KCdrZXknKSBrZXk6IHN0cmluZztcclxuICBASW5wdXQoJ2lzcmVxdWlyZWQnKSByZXF1aXJlZDogYm9vbGVhbjtcclxuICBASW5wdXQoJ215dXNlcmdyaWRyZXF1ZXN0JykgbXlVc2VyR3JpZFJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIEBJbnB1dCgndXNlcmdyaWRyZXF1ZXN0JykgdXNlckdyaWRSZXF1ZXN0OiBJUmVxdWVzdDtcclxuICBASW5wdXQoJ2dyb3VwZ3JpZHJlcXVlc3QnKSBncm91cEdyaWRSZXF1ZXN0OiBJUmVxdWVzdDtcclxuICBASW5wdXQoJ3VzZXJncmlkc3RhdGVyZXF1ZXN0JykgdXNlckdyaWRTdGF0ZVJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIEBJbnB1dCgnZ3JvdXBncmlkc3RhdGVyZXF1ZXN0JykgZ3JvdXBHcmlkU3RhdGVSZXF1ZXN0OiBJUmVxdWVzdDtcclxuICBASW5wdXQoJ3Jlc291cmNlcmVxdWVzdCcpIHJlc291cmNlUmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgQElucHV0KCdsb29rdXByZXNvdXJjZXJlcXVlc3QnKSBsb29rdXBSZXNvdXJjZVJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIEBJbnB1dCgnZGlzYWJsZWQnKSBkaXNhYmxlZDogZmFsc2U7XHJcbiAgQElucHV0KCd1c2VybG9va3Vwb3B0aW9ucycpIHVzZXJsb29rdXBvcHRpb25zOiBBcnJheTxFVXNlckxvb2t1cE9wdGlvbnM+ID0gW0VVc2VyTG9va3VwT3B0aW9ucy5NeVVzZXJzLCBFVXNlckxvb2t1cE9wdGlvbnMuVXNlcnMsIEVVc2VyTG9va3VwT3B0aW9ucy5Hcm91cHNdO1xyXG4gIEBPdXRwdXQoKVxyXG4gIHJlc3VsdENoYW5nZTogRXZlbnRFbWl0dGVyPElVc2VycyB8IEFycmF5PElVc2Vycz4+ID0gbmV3IEV2ZW50RW1pdHRlcjxJVXNlcnMgfCBBcnJheTxJVXNlcnM+PigpO1xyXG5cclxuICBASW5wdXQoKVxyXG4gIGdldCByZXN1bHQoKSB7XHJcbiAgICByZXR1cm4gdGhpcy5yZXN1bHRWYWx1ZTtcclxuICB9XHJcblxyXG4gIHNldCByZXN1bHQodmFsKSB7XHJcbiAgICB0aGlzLnJlc3VsdFZhbHVlID0gdmFsO1xyXG4gICAgdGhpcy5yZXN1bHRDaGFuZ2UuZW1pdCh0aGlzLnJlc3VsdFZhbHVlKTtcclxuICB9XHJcblxyXG4gIHJlc3VsdFZhbHVlO1xyXG4gIGxvb2t1cFR5cGVWYWx1ZXMgPSBFTG9va3VwVHlwZTtcclxuICBzZWxlY3RlZEluZGV4OiBudW1iZXIgPSAwO1xyXG4gIHNlbGVjdGVkVGFiOiBFVXNlckxvb2t1cE9wdGlvbnM7XHJcbiAgYWxsb3dNeVVzZXJzOiBib29sZWFuID0gZmFsc2U7XHJcbiAgYWxsb3dVc2VyczogYm9vbGVhbiA9IGZhbHNlO1xyXG4gIGFsbG93R3JvdXBzOiBib29sZWFuID0gZmFsc2U7XHJcbiAgZ3JpZFJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIGdyaWRTdGF0ZVJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIGdyaWRJZDogc3RyaW5nID0gJyc7XHJcbiAgcm93SWRlbnRpdHk6IHN0cmluZyA9ICcnO1xyXG4gIHJlc291cmNlczogYW55O1xyXG4gIHF1aWNrTG9va3VwUmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgZW5hYmxlUXVpY2tMb29rdXA6IGJvb2xlYW4gPSBmYWxzZTtcclxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIGNvbW1vblNlcnZpY2VFdmVudDogSGVscGVyLCBwcml2YXRlIGxvb2t1cFNlcnZpY2U6IExvb2t1cFNlcnZpY2UsIHByaXZhdGUgbWVzc2FnZVNlcnZpY2U6IE1lc3NhZ2VTZXJ2aWNlKSB7XHJcbiAgICBzdXBlcigpO1xyXG4gIH1cclxuXHJcbiAgbmdPbkluaXQoKSB7XHJcbiAgICB0aGlzLlVwZGF0ZUxvb2t1cE9wdGlvbnMoKTtcclxuICAgIHRoaXMuR2V0TG9va3VwUmVzb3VyY2VzKCk7XHJcbiAgfVxyXG5cclxuICByZWdpc3Rlck9uQ2hhbmdlRm4gPSAodmFsdWUpID0+IHsgfTtcclxuICByZWdpc3Rlck9uVG91Y2hGbiA9ICgpID0+IHsgfTtcclxuXHJcbiAgbG9va3VwRXZlbnQgPSAodmFsdWUpID0+IHtcclxuICAgIHN3aXRjaCAodmFsdWUpIHtcclxuICAgICAgY2FzZSBFQWN0aW9uLkFERDpcclxuICAgICAgICB0aGlzLnJlZ2lzdGVyT25DaGFuZ2VGbih0aGlzLnJlc3VsdCk7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGNhc2UgRUFjdGlvbi5SRU1PVkU6XHJcbiAgICAgICAgdGhpcy5yZWdpc3Rlck9uQ2hhbmdlRm4odGhpcy5yZXN1bHQpO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBjYXNlIEVBY3Rpb24uTk9TRUxFQ1RFRFJPVzpcclxuICAgICAgICBzd2l0Y2ggKHRoaXMuc2VsZWN0ZWRUYWIpIHtcclxuICAgICAgICAgIGNhc2UgRVVzZXJMb29rdXBPcHRpb25zLk15VXNlcnM6XHJcbiAgICAgICAgICBjYXNlIEVVc2VyTG9va3VwT3B0aW9ucy5Vc2VyczpcclxuICAgICAgICAgICAgdGhpcy5tZXNzYWdlU2VydmljZS5FcnJvcih0aGlzLnJlc291cmNlcy51c2Vyc3NlbGVjdGlvbmVycm9yKTtcclxuICAgICAgICAgICAgYnJlYWs7XHJcbiAgICAgICAgICBjYXNlIEVVc2VyTG9va3VwT3B0aW9ucy5Hcm91cHM6XHJcbiAgICAgICAgICAgIHRoaXMubWVzc2FnZVNlcnZpY2UuRXJyb3IodGhpcy5yZXNvdXJjZXMuZ3JvdXBzc2VsZWN0aW9uZXJyb3IpO1xyXG4gICAgICAgICAgICBicmVhaztcclxuICAgICAgICB9XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGNhc2UgRUFjdGlvbi5QQU5FTE9QRU46XHJcbiAgICAgICAgdGhpcy5zZWxlY3RlZEluZGV4ID0gMDtcclxuICAgICAgICBicmVhaztcclxuICAgIH1cclxuICB9O1xyXG5cclxuICBnZXRNeVVzZXJzTGlzdCA9ICgpID0+IHtcclxuICAgIHRoaXMuZ3JpZFN0YXRlUmVxdWVzdCA9IHRoaXMudXNlckdyaWRTdGF0ZVJlcXVlc3Q7XHJcbiAgICB0aGlzLmdyaWRJZCA9IFwibXl1c2Vyc2dyaWRcIjtcclxuICAgIHRoaXMucm93SWRlbnRpdHkgPSBcInVzZXJzXCI7XHJcbiAgICB0aGlzLmdyaWRSZXF1ZXN0ID0gdGhpcy5teVVzZXJHcmlkUmVxdWVzdDtcclxuICAgIHRoaXMuc2VsZWN0ZWRUYWIgPSBFVXNlckxvb2t1cE9wdGlvbnMuTXlVc2VycztcclxuICB9XHJcblxyXG4gIGdldFVzZXJzTGlzdCA9ICgpID0+IHtcclxuICAgIHRoaXMuZ3JpZFN0YXRlUmVxdWVzdCA9IHRoaXMudXNlckdyaWRTdGF0ZVJlcXVlc3Q7XHJcbiAgICB0aGlzLmdyaWRJZCA9IFwidXNlcnNncmlkXCI7XHJcbiAgICB0aGlzLnJvd0lkZW50aXR5ID0gXCJ1c2Vyc1wiO1xyXG4gICAgdGhpcy5ncmlkUmVxdWVzdCA9IHRoaXMudXNlckdyaWRSZXF1ZXN0O1xyXG4gICAgdGhpcy5zZWxlY3RlZFRhYiA9IEVVc2VyTG9va3VwT3B0aW9ucy5Vc2VycztcclxuICB9XHJcblxyXG4gIGdldEdyb3Vwc0xpc3QgPSAoKSA9PiB7XHJcbiAgICB0aGlzLmdyaWRTdGF0ZVJlcXVlc3QgPSB0aGlzLmdyb3VwR3JpZFN0YXRlUmVxdWVzdDtcclxuICAgIHRoaXMuZ3JpZElkID0gXCJncm91cHNncmlkXCI7XHJcbiAgICB0aGlzLnJvd0lkZW50aXR5ID0gXCJncm91cHNcIjtcclxuICAgIHRoaXMuZ3JpZFJlcXVlc3QgPSB0aGlzLmdyb3VwR3JpZFJlcXVlc3Q7XHJcbiAgICB0aGlzLnNlbGVjdGVkVGFiID0gRVVzZXJMb29rdXBPcHRpb25zLkdyb3VwcztcclxuICB9XHJcblxyXG4gIHRhYlNlbGVjdGlvbiA9ICh0YWJJbmZvKSA9PiB7XHJcbiAgICBpZiAodGFiSW5mbyAmJiB0YWJJbmZvLnRhYikge1xyXG4gICAgICBsZXQgdGFiTGFiZWwgPSB0YWJJbmZvLnRhYi50ZXh0TGFiZWw7XHJcbiAgICAgIHRoaXMuYmFzZUxvb2t1cC5zaG93R3JpZCA9IGZhbHNlO1xyXG4gICAgICBzd2l0Y2ggKHRhYkxhYmVsKSB7XHJcbiAgICAgICAgY2FzZSBFVXNlckxvb2t1cE9wdGlvbnMuTXlVc2VyczpcclxuICAgICAgICAgIHRoaXMuZ2V0TXlVc2Vyc0xpc3QoKTtcclxuICAgICAgICAgIGJyZWFrO1xyXG4gICAgICAgIGNhc2UgRVVzZXJMb29rdXBPcHRpb25zLlVzZXJzOlxyXG4gICAgICAgICAgdGhpcy5nZXRVc2Vyc0xpc3QoKTtcclxuICAgICAgICAgIGJyZWFrO1xyXG4gICAgICAgIGNhc2UgRVVzZXJMb29rdXBPcHRpb25zLkdyb3VwczpcclxuICAgICAgICAgIHRoaXMuZ2V0R3JvdXBzTGlzdCgpO1xyXG4gICAgICAgICAgYnJlYWs7XHJcbiAgICAgIH1cclxuICAgICAgdGhpcy5zZWxlY3RlZEluZGV4ID0gdGFiSW5mby5pbmRleDtcclxuICAgICAgc2V0VGltZW91dCgoKSA9PiB7IHRoaXMuYmFzZUxvb2t1cC5zaG93R3JpZCA9IHRydWUgfSk7XHJcbiAgICAgIC8vdGhpcy5iYXNlTG9va3VwLnJlbG9hZExvb2t1cEdyaWQoKTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIGdyaWRFdmVudFJlc3BvbnNlID0gKGV2KTogYm9vbGVhbiA9PiB7XHJcbiAgICBsZXQgcmV0dXJuVmFsdWUgPSBmYWxzZTtcclxuICAgIHN3aXRjaCAoZXYuZXZlbnR0eXBlKSB7XHJcbiAgICAgIGNhc2UgRXZlbnRUeXBlLkNMSUNLOlxyXG4gICAgICAgIGlmIChldi5jZWxsICYmIGV2LmNlbGwuY29sSWQgPT0gJ2lzRmF2b3JpdGUnKSB7XHJcbiAgICAgICAgICBjb25zdCByb3cgPSBldi5kYXRhO1xyXG4gICAgICAgICAgaWYgKHJvdyAmJiByb3cuX29wdGlvbnMgJiYgcm93Ll9vcHRpb25zLmxpbmtzKSB7XHJcbiAgICAgICAgICAgIGxldCBsaW5rID0gcm93Ll9vcHRpb25zLmxpbmtzLmZpbHRlcigoeCkgPT4gKHgucmVsICYmIHgucmVsLnRvTG93ZXJDYXNlKCkgPT09ICd1cGRhdGUnICYmIHgubWV0aG9kICYmIHgubWV0aG9kLnRvTG93ZXJDYXNlKCkgPT09ICdwYXRjaCcpKTtcclxuICAgICAgICAgICAgaWYgKGxpbmsubGVuZ3RoID4gMCkge1xyXG4gICAgICAgICAgICAgIGxldCByZXF1ZXN0OiBJUmVxdWVzdCA9IHtcclxuICAgICAgICAgICAgICAgIHVybDogbGlua1swXS5ocmVmLFxyXG4gICAgICAgICAgICAgICAgbWV0aG9kdHlwZTogRU1ldGhvZC5QQVRDSCxcclxuICAgICAgICAgICAgICAgIGJvZHk6IHtcclxuICAgICAgICAgICAgICAgICAgSXNGYXZvcml0ZTogcm93LmlzRmF2b3JpdGVcclxuICAgICAgICAgICAgICAgIH1cclxuICAgICAgICAgICAgICB9O1xyXG4gICAgICAgICAgICAgIHRoaXMubG9va3VwU2VydmljZS51cGRhdGVGYXZvcml0ZVVzZXIocmVxdWVzdCkuc3Vic2NyaWJlKChyZXNwb25zZSkgPT4ge1xyXG4gICAgICAgICAgICAgICAgaWYgKHRoaXMuc2VsZWN0ZWRUYWIgPT0gRVVzZXJMb29rdXBPcHRpb25zLk15VXNlcnMpIHtcclxuICAgICAgICAgICAgICAgICAgdGhpcy5iYXNlTG9va3VwLnNob3dHcmlkID0gZmFsc2U7XHJcbiAgICAgICAgICAgICAgICAgIGlmIChyZXNwb25zZSA9PSB0cnVlKSB7XHJcbiAgICAgICAgICAgICAgICAgICAgcmV0dXJuVmFsdWUgPSBmYWxzZTtcclxuICAgICAgICAgICAgICAgICAgfVxyXG4gICAgICAgICAgICAgICAgICBzZXRUaW1lb3V0KCgpID0+IHsgdGhpcy5iYXNlTG9va3VwLnNob3dHcmlkID0gdHJ1ZSB9LCAxMDApO1xyXG4gICAgICAgICAgICAgICAgfVxyXG4gICAgICAgICAgICAgIH0pO1xyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG4gICAgICAgIGVsc2Uge1xyXG4gICAgICAgICAgcmV0dXJuVmFsdWUgPSB0cnVlO1xyXG4gICAgICAgIH1cclxuICAgICAgICBicmVhaztcclxuICAgICAgZGVmYXVsdDpcclxuICAgICAgICByZXR1cm5WYWx1ZSA9IHRydWU7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICB9XHJcbiAgICByZXR1cm4gcmV0dXJuVmFsdWU7XHJcbiAgfVxyXG5cclxuICBkaXNwbGF5Rm4gPSAodXNlcjogSVVzZXJzKSA9PiB7XHJcbiAgICBpZiAodXNlciAmJiB1c2VyLm5hbWUpIHtcclxuICAgICAgcmV0dXJuIHVzZXIubmFtZTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHJldHVybiAnJztcclxuICAgIH1cclxuICB9XHJcblxyXG4gIHNldFJlc3VsdCA9ICh2YWwsIGJhc2VSZXN1bHQpID0+IHtcclxuICAgIHZhciByZXN1bHRWYWx1ZXMgPSBbXTtcclxuICAgIHN3aXRjaCAodGhpcy5sb29rdXBUeXBlKSB7XHJcbiAgICAgIGNhc2UgRUxvb2t1cFR5cGUuTVVMVEk6XHJcbiAgICAgICAgaWYgKCF0aGlzLnJlc3VsdFZhbHVlIHx8IChiYXNlUmVzdWx0ID09IG51bGwgfHwgYmFzZVJlc3VsdC5sZW5ndGggPT0gMCkpIHtcclxuICAgICAgICAgIHRoaXMucmVzdWx0VmFsdWUgPSBbXTtcclxuICAgICAgICB9XHJcbiAgICAgICAgaWYgKHZhbC5jb25zdHJ1Y3RvciA9PT0gQXJyYXkpIHtcclxuICAgICAgICAgIHZhbC5mb3JFYWNoKGVsZW1lbnQgPT4ge1xyXG4gICAgICAgICAgICBjb25zdCBmaWx0ZXJlZFZhbHVlID0gdGhpcy5yZXN1bHRWYWx1ZS5maWx0ZXIoKHgpID0+ICh4LmlkID09PSBlbGVtZW50LmlkICYmICh4LnR5cGUgIT0gbnVsbCAmJiBlbGVtZW50LnR5cGUgIT0gbnVsbCAmJiB4LnR5cGUudG9Mb3dlckNhc2UoKSA9PT0gZWxlbWVudC50eXBlLnRvTG93ZXJDYXNlKCkpKSk7XHJcbiAgICAgICAgICAgIGlmIChmaWx0ZXJlZFZhbHVlID09IG51bGwgfHwgKGZpbHRlcmVkVmFsdWUgIT0gbnVsbCAmJiBmaWx0ZXJlZFZhbHVlLmxlbmd0aCA9PT0gMCkgJiYgZWxlbWVudCAhPSBudWxsICYmIGVsZW1lbnQuaWQgPiAwKSB7XHJcbiAgICAgICAgICAgICAgcmVzdWx0VmFsdWVzLnB1c2goZWxlbWVudCk7XHJcbiAgICAgICAgICAgIH1cclxuICAgICAgICAgIH0pO1xyXG4gICAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgICBjb25zdCBmaWx0ZXJlZFZhbHVlID0gdGhpcy5yZXN1bHRWYWx1ZS5maWx0ZXIoKHgpID0+ICh4LmlkID09PSB2YWwuaWQgJiYgeC50eXBlID09PSB2YWwudHlwZSkpO1xyXG4gICAgICAgICAgaWYgKCFmaWx0ZXJlZFZhbHVlICYmIHZhbC5pZCA+IDApIHtcclxuICAgICAgICAgICAgcmVzdWx0VmFsdWVzLnB1c2godmFsKTtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGRlZmF1bHQ6XHJcbiAgICAgICAgcmVzdWx0VmFsdWVzID0gdmFsICE9IG51bGwgJiYgdmFsLmlkID4gMCA/IHZhbCA6IHJlc3VsdFZhbHVlcztcclxuICAgICAgICBicmVhaztcclxuICAgIH1cclxuICAgIHJldHVybiByZXN1bHRWYWx1ZXM7XHJcbiAgfVxyXG5cclxuICB3cml0ZVZhbHVlKHZhbDogYW55KTogdm9pZCB7XHJcbiAgICBpZiAodmFsKVxyXG4gICAgICB0aGlzLnJlc3VsdFZhbHVlID0gdmFsO1xyXG4gICAgZWxzZVxyXG4gICAgICB0aGlzLnJlc3VsdFZhbHVlID0gdGhpcy5sb29rdXBUeXBlID09PSBFTG9va3VwVHlwZS5NVUxUSSA/IFtdIDoge307XHJcbiAgfVxyXG5cclxuICByZWdpc3Rlck9uQ2hhbmdlKGZuOiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMucmVnaXN0ZXJPbkNoYW5nZUZuID0gZm47XHJcbiAgfVxyXG5cclxuICByZWdpc3Rlck9uVG91Y2hlZChmbjogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLnJlZ2lzdGVyT25Ub3VjaEZuID0gZm47XHJcbiAgfVxyXG5cclxuICBzZXREaXNhYmxlZFN0YXRlKHZhbHVlKTogdm9pZCB7XHJcbiAgICB0aGlzLmRpc2FibGVkID0gdmFsdWU7XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIFVwZGF0ZUxvb2t1cE9wdGlvbnMoKTogdm9pZCB7XHJcbiAgICB0aGlzLnVzZXJsb29rdXBvcHRpb25zLmZvckVhY2gob3B0aW9uID0+IHtcclxuICAgICAgc3dpdGNoIChvcHRpb24pIHtcclxuICAgICAgICBjYXNlIEVVc2VyTG9va3VwT3B0aW9ucy5NeVVzZXJzOlxyXG4gICAgICAgICAgdGhpcy5hbGxvd015VXNlcnMgPSB0cnVlO1xyXG4gICAgICAgICAgYnJlYWs7XHJcbiAgICAgICAgY2FzZSBFVXNlckxvb2t1cE9wdGlvbnMuVXNlcnM6XHJcbiAgICAgICAgICB0aGlzLmFsbG93VXNlcnMgPSB0cnVlO1xyXG4gICAgICAgICAgYnJlYWs7XHJcbiAgICAgICAgY2FzZSBFVXNlckxvb2t1cE9wdGlvbnMuR3JvdXBzOlxyXG4gICAgICAgICAgdGhpcy5hbGxvd0dyb3VwcyA9IHRydWU7XHJcbiAgICAgICAgICBicmVhaztcclxuICAgICAgfVxyXG4gICAgfSk7XHJcbiAgICBpZiAodGhpcy51c2VybG9va3Vwb3B0aW9ucy5pbmRleE9mKEVVc2VyTG9va3VwT3B0aW9ucy5NeVVzZXJzKSA+PSAwKVxyXG4gICAgICB0aGlzLmdldE15VXNlcnNMaXN0KCk7XHJcbiAgICBlbHNlIGlmICh0aGlzLnVzZXJsb29rdXBvcHRpb25zLmluZGV4T2YoRVVzZXJMb29rdXBPcHRpb25zLlVzZXJzKSA+PSAwKVxyXG4gICAgICB0aGlzLmdldFVzZXJzTGlzdCgpO1xyXG4gICAgZWxzZSBpZiAodGhpcy51c2VybG9va3Vwb3B0aW9ucy5pbmRleE9mKEVVc2VyTG9va3VwT3B0aW9ucy5Hcm91cHMpID49IDApXHJcbiAgICAgIHRoaXMuZ2V0R3JvdXBzTGlzdCgpO1xyXG4gICAgdGhpcy5zZWxlY3RlZEluZGV4ID0gMDtcclxuICAgIGlmICh0aGlzLnVzZXJHcmlkUmVxdWVzdCkge1xyXG4gICAgICB0aGlzLmVuYWJsZVF1aWNrTG9va3VwID0gdHJ1ZTtcclxuICAgICAgdGhpcy5xdWlja0xvb2t1cFJlcXVlc3QgPSB0aGlzLnVzZXJHcmlkUmVxdWVzdDtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIHByaXZhdGUgR2V0TG9va3VwUmVzb3VyY2VzKCk6IHZvaWQge1xyXG4gICAgdGhpcy5sb29rdXBTZXJ2aWNlLmdldFJlc291cmNlKHRoaXMubG9va3VwUmVzb3VyY2VSZXF1ZXN0KS5zdWJzY3JpYmUoKHJlc291cmNlOiBhbnkpID0+IHtcclxuICAgICAgaWYgKHJlc291cmNlICYmIHJlc291cmNlLl9lbWJlZGRlZCAmJiByZXNvdXJjZS5fZW1iZWRkZWQucGFnZVJlc291cmNlcylcclxuICAgICAgICB0aGlzLnJlc291cmNlcyA9IHJlc291cmNlLl9lbWJlZGRlZC5wYWdlUmVzb3VyY2VzO1xyXG4gICAgfSk7XHJcbiAgfVxyXG59XHJcbiJdfQ==