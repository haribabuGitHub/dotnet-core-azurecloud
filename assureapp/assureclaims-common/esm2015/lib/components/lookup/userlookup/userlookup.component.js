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
                template: "<assureclaims-common-baselookup [id]=\"gridId\" [lookuptype]=\"lookupType\" (lookupEvent)=\"lookupEvent($event)\" [customtoolbar]=\"true\" [mode]=\"mode\" [label]=\"label\" [key]=\"key\" [required]=\"required\" [(result)]=\"result\" [gridmode]=\"gridMode\" [sourcerequest]=\"gridRequest\"\r\n    [gridstaterequest]=\"gridStateRequest\" [enablequicklookup]=\"enableQuickLookup\" [quicklookuprequest]=\"quickLookupRequest\" [setSelectionResult]=\"setResult\" [disabled]=\"disabled\" [node]=\"rowIdentity\" [lookupGridEvent]=\"gridEventResponse\" [resourcerequest]=\"resourceRequest\"\r\n    [displayfn]=\"displayFn\" #baseLookup>\r\n    <ng-container content=\"toolbar\">\r\n        <mat-tab-group animationDuration=\"900ms\" class=\"hidden-tab-content tabs-holder\" [(selectedIndex)]=\"selectedIndex\" (selectedTabChange)=\"tabSelection($event)\">\r\n            <mat-tab *ngFor=\"let userlookupoption of userlookupoptions;\" [label]=\"userlookupoption\">\r\n                <ng-template *ngIf=\"userlookupoption == 0\" mat-tab-label>\r\n                    <mat-icon style=\"margin-right: 10px;\">emoji_people</mat-icon>\r\n                    <span>{{resources?.lblMyUsers}}</span>\r\n                </ng-template>\r\n                <ng-template *ngIf=\"userlookupoption == 1\" mat-tab-label>\r\n                    <mat-icon style=\"margin-right: 10px;\">person</mat-icon>\r\n                    <span>{{resources?.lblUsers}}</span>\r\n                </ng-template>\r\n                <ng-template *ngIf=\"userlookupoption == 2\" mat-tab-label>\r\n                    <mat-icon style=\"margin-right: 10px;\">group</mat-icon>\r\n                    <span>{{resources?.lblGroups}}</span>\r\n                </ng-template>\r\n            </mat-tab>\r\n        </mat-tab-group>\r\n    </ng-container>\r\n</assureclaims-common-baselookup>",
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoidXNlcmxvb2t1cC5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9hc3N1cmVjbGFpbXMtY29tbW9uLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvbG9va3VwL3VzZXJsb29rdXAvdXNlcmxvb2t1cC5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUsU0FBUyxFQUFjLFNBQVMsRUFBVSxLQUFLLEVBQUUsTUFBTSxFQUFFLFlBQVksRUFBRSxVQUFVLEVBQUUsaUJBQWlCLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFDckksT0FBTyxFQUFZLE9BQU8sRUFBRSxPQUFPLEVBQUUsTUFBTSw2Q0FBNkMsQ0FBQztBQUV6RixPQUFPLEVBQUUsV0FBVyxFQUFFLElBQUksRUFBRSxRQUFRLEVBQUUsa0JBQWtCLEVBQUUsTUFBTSwrQkFBK0IsQ0FBQztBQUVoRyxPQUFPLEVBQUUsbUJBQW1CLEVBQUUsTUFBTSxvQ0FBb0MsQ0FBQztBQUN6RSxPQUFPLEVBQUUsYUFBYSxFQUFFLE1BQU0scUJBQXFCLENBQUM7QUFDcEQsT0FBTyxFQUF3QixpQkFBaUIsRUFBRSxNQUFNLGdCQUFnQixDQUFDO0FBQ3pFLE9BQU8sRUFBRSxNQUFNLEVBQUUsTUFBTSw4QkFBOEIsQ0FBQztBQUN0RCxPQUFPLEVBQUUsU0FBUyxFQUFFLE1BQU0saUNBQWlDLENBQUM7QUFDNUQsT0FBTyxFQUFFLGFBQWEsRUFBRSxNQUFNLHlDQUF5QyxDQUFDO0FBRXhFLE9BQU8sRUFBRSxjQUFjLEVBQUUsTUFBTSw2Q0FBNkMsQ0FBQztBQWU3RSxNQUFNLE9BQU8sbUJBQW9CLFNBQVEsYUFBYTs7Ozs7O0lBOENwRCxZQUFvQixrQkFBMEIsRUFBVSxhQUE0QixFQUFVLGNBQThCO1FBQzFILEtBQUssRUFBRSxDQUFDO1FBRFUsdUJBQWtCLEdBQWxCLGtCQUFrQixDQUFRO1FBQVUsa0JBQWEsR0FBYixhQUFhLENBQWU7UUFBVSxtQkFBYyxHQUFkLGNBQWMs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SiwyQ0FDZ0c7O0lBWWhHLDBDQUFZOztJQUNaLDRDQUEwQjs7SUFDMUIsMENBQWdDOztJQUNoQywyQ0FBOEI7O0lBQzlCLHlDQUE0Qjs7SUFDNUIsMENBQTZCOztJQUM3QiwwQ0FBc0I7O0lBQ3RCLCtDQUEyQjs7SUFDM0IscUNBQW9COztJQUNwQiwwQ0FBeUI7O0lBQ3pCLHdDQUFlOztJQUNmLGlEQUE2Qjs7SUFDN0IsZ0RBQW1DOztJQVVuQyxpREFBb0M7O0lBQ3BDLGdEQUE4Qjs7SUFFOUIsMENBdUJFOztJQUVGLDZDQU1DOztJQUVELDJDQU1DOztJQUVELDRDQU1DOztJQUVELDJDQW1CQzs7SUFFRCxnREFxQ0M7O0lBRUQsd0NBTUM7O0lBRUQsd0NBMEJDOzs7OztJQTNKVyxpREFBa0M7Ozs7O0lBQUUsNENBQW9DOzs7OztJQUFFLDZDQUFzQyIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IENvbXBvbmVudCwgRWxlbWVudFJlZiwgVmlld0NoaWxkLCBPbkluaXQsIElucHV0LCBPdXRwdXQsIEV2ZW50RW1pdHRlciwgZm9yd2FyZFJlZiwgVmlld0VuY2Fwc3VsYXRpb24gfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgSVJlcXVlc3QsIEVNZXRob2QsIEVBY3Rpb24gfSBmcm9tICcuLi8uLi8uLi9tb2RlbHMvc3RhcnR1cC9jb25maWd1cmF0aW9uLm1vZGVsJztcclxuaW1wb3J0IHsgSHR0cFBhcmFtcyB9IGZyb20gJ0Bhbmd1bGFyL2NvbW1vbi9odHRwJztcclxuaW1wb3J0IHsgRUxvb2t1cFR5cGUsIE1vZGUsIEdyaWRNb2RlLCBFVXNlckxvb2t1cE9wdGlvbnMgfSBmcm9tICcuLi8uLi8uLi9tb2RlbHMvbG9va3VwL2xvb2t1cCc7XHJcbmltcG9ydCB7IElVc2VycyB9IGZyb20gJy4uLy4uLy4uL21vZGVscy9sb29rdXAvbG9va3VwLm1vZGVsJztcclxuaW1wb3J0IHsgQmFzZWxvb2t1cENvbXBvbmVudCB9IGZyb20gJy4uL2Jhc2Vsb29rdXAvYmFzZWxvb2t1cC5jb21wb25lbnQnO1xyXG5pbXBvcnQgeyBCYXNlQ29tcG9uZW50IH0gZnJvbSAnLi4vLi4vYmFzZWNvbXBvbmVudCc7XHJcbmltcG9ydCB7IENvbnRyb2xWYWx1ZUFjY2Vzc29yLCBOR19WQUxVRV9BQ0NFU1NPUiB9IGZyb20gJ0Bhbmd1bGFyL2Zvcm1zJztcclxuaW1wb3J0IHsgSGVscGVyIH0gZnJvbSAnLi4vLi4vLi4vaGVscGVycy9ncmlkL2hlbHBlcic7XHJcbmltcG9ydCB7IEV2ZW50VHlwZSB9IGZyb20gJy4uLy4uLy4uL21vZGVscy9ncmlkL2dyaWQubW9kZWwnO1xyXG5pbXBvcnQgeyBMb29rdXBTZXJ2aWNlIH0gZnJvbSAnLi4vLi4vLi4vc2VydmljZXMvbG9va3VwL2xvb2t1cC5zZXJ2aWNlJztcclxuaW1wb3J0IHsgT2JzZXJ2YWJsZSB9IGZyb20gJ3J4anMnO1xyXG5pbXBvcnQgeyBNZXNzYWdlU2VydmljZSB9IGZyb20gJy4vLi4vLi4vLi4vc2VydmljZXMvdG9hc3Rlci9tZXNzYWdlLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBBY3Rpb24gfSBmcm9tICdyeGpzL2ludGVybmFsL3NjaGVkdWxlci9BY3Rpb24nO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6ICdhc3N1cmVjbGFpbXMtY29tbW9uLXVzZXItbG9va3VwJyxcclxuICB0ZW1wbGF0ZVVybDogJy4vdXNlcmxvb2t1cC5jb21wb25lbnQuaHRtbCcsXHJcbiAgc3R5bGVVcmxzOiBbJy4vdXNlcmxvb2t1cC5jb21wb25lbnQuc2NzcyddLFxyXG4gIGVuY2Fwc3VsYXRpb246IFZpZXdFbmNhcHN1bGF0aW9uLk5vbmUsXHJcbiAgcHJvdmlkZXJzOiBbe1xyXG4gICAgcHJvdmlkZTogTkdfVkFMVUVfQUNDRVNTT1IsXHJcbiAgICB1c2VFeGlzdGluZzogZm9yd2FyZFJlZigoKSA9PiBVc2VyTG9va3VwQ29tcG9uZW50KSxcclxuICAgIG11bHRpOiB0cnVlLFxyXG5cclxuICB9XVxyXG59KVxyXG5leHBvcnQgY2xhc3MgVXNlckxvb2t1cENvbXBvbmVudCBleHRlbmRzIEJhc2VDb21wb25lbnQgaW1wbGVtZW50cyBDb250cm9sVmFsdWVBY2Nlc3NvciB7XHJcblxyXG4gIEBWaWV3Q2hpbGQoJ2Jhc2VMb29rdXAnLCB7IHN0YXRpYzogZmFsc2UgfSkgYmFzZUxvb2t1cDogQmFzZWxvb2t1cENvbXBvbmVudDxJVXNlcnMgfCBBcnJheTxJVXNlcnM+Pjs7XHJcblxyXG4gIEBJbnB1dCgnaWQnKSBpZDogc3RyaW5nO1xyXG4gIEBJbnB1dCgnbG9va3VwdHlwZScpIGxvb2t1cFR5cGU6IEVMb29rdXBUeXBlID0gRUxvb2t1cFR5cGUuTVVMVEk7XHJcbiAgQElucHV0KCdtb2RlJykgbW9kZTogTW9kZSA9IE1vZGUuR1JJRDtcclxuICBASW5wdXQoJ2dyaWRtb2RlJykgZ3JpZE1vZGU6IEdyaWRNb2RlID0gR3JpZE1vZGUuTU9EQWw7XHJcbiAgQElucHV0KCdsYWJlbCcpIGxhYmVsOiBzdHJpbmc7XHJcbiAgQElucHV0KCdrZXknKSBrZXk6IHN0cmluZztcclxuICBASW5wdXQoJ2lzcmVxdWlyZWQnKSByZXF1aXJlZDogYm9vbGVhbjtcclxuICBASW5wdXQoJ215dXNlcmdyaWRyZXF1ZXN0JykgbXlVc2VyR3JpZFJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIEBJbnB1dCgndXNlcmdyaWRyZXF1ZXN0JykgdXNlckdyaWRSZXF1ZXN0OiBJUmVxdWVzdDtcclxuICBASW5wdXQoJ2dyb3VwZ3JpZHJlcXVlc3QnKSBncm91cEdyaWRSZXF1ZXN0OiBJUmVxdWVzdDtcclxuICBASW5wdXQoJ3VzZXJncmlkc3RhdGVyZXF1ZXN0JykgdXNlckdyaWRTdGF0ZVJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIEBJbnB1dCgnZ3JvdXBncmlkc3RhdGVyZXF1ZXN0JykgZ3JvdXBHcmlkU3RhdGVSZXF1ZXN0OiBJUmVxdWVzdDtcclxuICBASW5wdXQoJ3Jlc291cmNlcmVxdWVzdCcpIHJlc291cmNlUmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgQElucHV0KCdsb29rdXByZXNvdXJjZXJlcXVlc3QnKSBsb29rdXBSZXNvdXJjZVJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIEBJbnB1dCgnZGlzYWJsZWQnKSBkaXNhYmxlZDogZmFsc2U7XHJcbiAgQElucHV0KCd1c2VybG9va3Vwb3B0aW9ucycpIHVzZXJsb29rdXBvcHRpb25zOiBBcnJheTxFVXNlckxvb2t1cE9wdGlvbnM+ID0gW0VVc2VyTG9va3VwT3B0aW9ucy5NeVVzZXJzLCBFVXNlckxvb2t1cE9wdGlvbnMuVXNlcnMsIEVVc2VyTG9va3VwT3B0aW9ucy5Hcm91cHNdO1xyXG4gIEBPdXRwdXQoKVxyXG4gIHJlc3VsdENoYW5nZTogRXZlbnRFbWl0dGVyPElVc2VycyB8IEFycmF5PElVc2Vycz4+ID0gbmV3IEV2ZW50RW1pdHRlcjxJVXNlcnMgfCBBcnJheTxJVXNlcnM+PigpO1xyXG5cclxuICBASW5wdXQoKVxyXG4gIGdldCByZXN1bHQoKSB7XHJcbiAgICByZXR1cm4gdGhpcy5yZXN1bHRWYWx1ZTtcclxuICB9XHJcblxyXG4gIHNldCByZXN1bHQodmFsKSB7XHJcbiAgICB0aGlzLnJlc3VsdFZhbHVlID0gdmFsO1xyXG4gICAgdGhpcy5yZXN1bHRDaGFuZ2UuZW1pdCh0aGlzLnJlc3VsdFZhbHVlKTtcclxuICB9XHJcblxyXG4gIHJlc3VsdFZhbHVlO1xyXG4gIHNlbGVjdGVkSW5kZXg6IG51bWJlciA9IDA7XHJcbiAgc2VsZWN0ZWRUYWI6IEVVc2VyTG9va3VwT3B0aW9ucztcclxuICBhbGxvd015VXNlcnM6IGJvb2xlYW4gPSBmYWxzZTtcclxuICBhbGxvd1VzZXJzOiBib29sZWFuID0gZmFsc2U7XHJcbiAgYWxsb3dHcm91cHM6IGJvb2xlYW4gPSBmYWxzZTtcclxuICBncmlkUmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgZ3JpZFN0YXRlUmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgZ3JpZElkOiBzdHJpbmcgPSAnJztcclxuICByb3dJZGVudGl0eTogc3RyaW5nID0gJyc7XHJcbiAgcmVzb3VyY2VzOiBhbnk7XHJcbiAgcXVpY2tMb29rdXBSZXF1ZXN0OiBJUmVxdWVzdDtcclxuICBlbmFibGVRdWlja0xvb2t1cDogYm9vbGVhbiA9IGZhbHNlO1xyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgY29tbW9uU2VydmljZUV2ZW50OiBIZWxwZXIsIHByaXZhdGUgbG9va3VwU2VydmljZTogTG9va3VwU2VydmljZSwgcHJpdmF0ZSBtZXNzYWdlU2VydmljZTogTWVzc2FnZVNlcnZpY2UpIHtcclxuICAgIHN1cGVyKCk7XHJcbiAgfVxyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICAgIHRoaXMuVXBkYXRlTG9va3VwT3B0aW9ucygpO1xyXG4gICAgdGhpcy5HZXRMb29rdXBSZXNvdXJjZXMoKTtcclxuICB9XHJcblxyXG4gIHJlZ2lzdGVyT25DaGFuZ2VGbiA9ICh2YWx1ZSkgPT4geyB9O1xyXG4gIHJlZ2lzdGVyT25Ub3VjaEZuID0gKCkgPT4geyB9O1xyXG5cclxuICBsb29rdXBFdmVudCA9ICh2YWx1ZSkgPT4ge1xyXG4gICAgc3dpdGNoICh2YWx1ZSkge1xyXG4gICAgICBjYXNlIEVBY3Rpb24uQUREOlxyXG4gICAgICAgIHRoaXMucmVnaXN0ZXJPbkNoYW5nZUZuKHRoaXMucmVzdWx0KTtcclxuICAgICAgICBicmVhaztcclxuICAgICAgY2FzZSBFQWN0aW9uLlJFTU9WRTpcclxuICAgICAgICB0aGlzLnJlZ2lzdGVyT25DaGFuZ2VGbih0aGlzLnJlc3VsdCk7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGNhc2UgRUFjdGlvbi5OT1NFTEVDVEVEUk9XOlxyXG4gICAgICAgIHN3aXRjaCAodGhpcy5zZWxlY3RlZFRhYikge1xyXG4gICAgICAgICAgY2FzZSBFVXNlckxvb2t1cE9wdGlvbnMuTXlVc2VyczpcclxuICAgICAgICAgIGNhc2UgRVVzZXJMb29rdXBPcHRpb25zLlVzZXJzOlxyXG4gICAgICAgICAgICB0aGlzLm1lc3NhZ2VTZXJ2aWNlLkVycm9yKHRoaXMucmVzb3VyY2VzLnVzZXJzc2VsZWN0aW9uZXJyb3IpO1xyXG4gICAgICAgICAgICBicmVhaztcclxuICAgICAgICAgIGNhc2UgRVVzZXJMb29rdXBPcHRpb25zLkdyb3VwczpcclxuICAgICAgICAgICAgdGhpcy5tZXNzYWdlU2VydmljZS5FcnJvcih0aGlzLnJlc291cmNlcy5ncm91cHNzZWxlY3Rpb25lcnJvcik7XHJcbiAgICAgICAgICAgIGJyZWFrO1xyXG4gICAgICAgIH1cclxuICAgICAgICBicmVhaztcclxuICAgICAgY2FzZSBFQWN0aW9uLlBBTkVMT1BFTjpcclxuICAgICAgICB0aGlzLnNlbGVjdGVkSW5kZXggPSAwO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgfVxyXG4gIH07XHJcblxyXG4gIGdldE15VXNlcnNMaXN0ID0gKCkgPT4ge1xyXG4gICAgdGhpcy5ncmlkU3RhdGVSZXF1ZXN0ID0gdGhpcy51c2VyR3JpZFN0YXRlUmVxdWVzdDtcclxuICAgIHRoaXMuZ3JpZElkID0gXCJteXVzZXJzZ3JpZFwiO1xyXG4gICAgdGhpcy5yb3dJZGVudGl0eSA9IFwidXNlcnNcIjtcclxuICAgIHRoaXMuZ3JpZFJlcXVlc3QgPSB0aGlzLm15VXNlckdyaWRSZXF1ZXN0O1xyXG4gICAgdGhpcy5zZWxlY3RlZFRhYiA9IEVVc2VyTG9va3VwT3B0aW9ucy5NeVVzZXJzO1xyXG4gIH1cclxuXHJcbiAgZ2V0VXNlcnNMaXN0ID0gKCkgPT4ge1xyXG4gICAgdGhpcy5ncmlkU3RhdGVSZXF1ZXN0ID0gdGhpcy51c2VyR3JpZFN0YXRlUmVxdWVzdDtcclxuICAgIHRoaXMuZ3JpZElkID0gXCJ1c2Vyc2dyaWRcIjtcclxuICAgIHRoaXMucm93SWRlbnRpdHkgPSBcInVzZXJzXCI7XHJcbiAgICB0aGlzLmdyaWRSZXF1ZXN0ID0gdGhpcy51c2VyR3JpZFJlcXVlc3Q7XHJcbiAgICB0aGlzLnNlbGVjdGVkVGFiID0gRVVzZXJMb29rdXBPcHRpb25zLlVzZXJzO1xyXG4gIH1cclxuXHJcbiAgZ2V0R3JvdXBzTGlzdCA9ICgpID0+IHtcclxuICAgIHRoaXMuZ3JpZFN0YXRlUmVxdWVzdCA9IHRoaXMuZ3JvdXBHcmlkU3RhdGVSZXF1ZXN0O1xyXG4gICAgdGhpcy5ncmlkSWQgPSBcImdyb3Vwc2dyaWRcIjtcclxuICAgIHRoaXMucm93SWRlbnRpdHkgPSBcImdyb3Vwc1wiO1xyXG4gICAgdGhpcy5ncmlkUmVxdWVzdCA9IHRoaXMuZ3JvdXBHcmlkUmVxdWVzdDtcclxuICAgIHRoaXMuc2VsZWN0ZWRUYWIgPSBFVXNlckxvb2t1cE9wdGlvbnMuR3JvdXBzO1xyXG4gIH1cclxuXHJcbiAgdGFiU2VsZWN0aW9uID0gKHRhYkluZm8pID0+IHtcclxuICAgIGlmICh0YWJJbmZvICYmIHRhYkluZm8udGFiKSB7XHJcbiAgICAgIGxldCB0YWJMYWJlbCA9IHRhYkluZm8udGFiLnRleHRMYWJlbDtcclxuICAgICAgdGhpcy5iYXNlTG9va3VwLnNob3dHcmlkID0gZmFsc2U7XHJcbiAgICAgIHN3aXRjaCAodGFiTGFiZWwpIHtcclxuICAgICAgICBjYXNlIEVVc2VyTG9va3VwT3B0aW9ucy5NeVVzZXJzOlxyXG4gICAgICAgICAgdGhpcy5nZXRNeVVzZXJzTGlzdCgpO1xyXG4gICAgICAgICAgYnJlYWs7XHJcbiAgICAgICAgY2FzZSBFVXNlckxvb2t1cE9wdGlvbnMuVXNlcnM6XHJcbiAgICAgICAgICB0aGlzLmdldFVzZXJzTGlzdCgpO1xyXG4gICAgICAgICAgYnJlYWs7XHJcbiAgICAgICAgY2FzZSBFVXNlckxvb2t1cE9wdGlvbnMuR3JvdXBzOlxyXG4gICAgICAgICAgdGhpcy5nZXRHcm91cHNMaXN0KCk7XHJcbiAgICAgICAgICBicmVhaztcclxuICAgICAgfVxyXG4gICAgICB0aGlzLnNlbGVjdGVkSW5kZXggPSB0YWJJbmZvLmluZGV4O1xyXG4gICAgICBzZXRUaW1lb3V0KCgpID0+IHsgdGhpcy5iYXNlTG9va3VwLnNob3dHcmlkID0gdHJ1ZSB9KTtcclxuICAgICAgLy90aGlzLmJhc2VMb29rdXAucmVsb2FkTG9va3VwR3JpZCgpO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgZ3JpZEV2ZW50UmVzcG9uc2UgPSAoZXYpOiBib29sZWFuID0+IHtcclxuICAgIGxldCByZXR1cm5WYWx1ZSA9IGZhbHNlO1xyXG4gICAgc3dpdGNoIChldi5ldmVudHR5cGUpIHtcclxuICAgICAgY2FzZSBFdmVudFR5cGUuQ0xJQ0s6XHJcbiAgICAgICAgaWYgKGV2LmNlbGwgJiYgZXYuY2VsbC5jb2xJZCA9PSAnaXNGYXZvcml0ZScpIHtcclxuICAgICAgICAgIGNvbnN0IHJvdyA9IGV2LmRhdGE7XHJcbiAgICAgICAgICBpZiAocm93ICYmIHJvdy5fb3B0aW9ucyAmJiByb3cuX29wdGlvbnMubGlua3MpIHtcclxuICAgICAgICAgICAgbGV0IGxpbmsgPSByb3cuX29wdGlvbnMubGlua3MuZmlsdGVyKCh4KSA9PiAoeC5yZWwgJiYgeC5yZWwudG9Mb3dlckNhc2UoKSA9PT0gJ3VwZGF0ZScgJiYgeC5tZXRob2QgJiYgeC5tZXRob2QudG9Mb3dlckNhc2UoKSA9PT0gJ3BhdGNoJykpO1xyXG4gICAgICAgICAgICBpZiAobGluay5sZW5ndGggPiAwKSB7XHJcbiAgICAgICAgICAgICAgbGV0IHJlcXVlc3Q6IElSZXF1ZXN0ID0ge1xyXG4gICAgICAgICAgICAgICAgdXJsOiBsaW5rWzBdLmhyZWYsXHJcbiAgICAgICAgICAgICAgICBtZXRob2R0eXBlOiBFTWV0aG9kLlBBVENILFxyXG4gICAgICAgICAgICAgICAgYm9keToge1xyXG4gICAgICAgICAgICAgICAgICBJc0Zhdm9yaXRlOiByb3cuaXNGYXZvcml0ZVxyXG4gICAgICAgICAgICAgICAgfVxyXG4gICAgICAgICAgICAgIH07XHJcbiAgICAgICAgICAgICAgdGhpcy5sb29rdXBTZXJ2aWNlLnVwZGF0ZUZhdm9yaXRlVXNlcihyZXF1ZXN0KS5zdWJzY3JpYmUoKHJlc3BvbnNlKSA9PiB7XHJcbiAgICAgICAgICAgICAgICBpZiAodGhpcy5zZWxlY3RlZFRhYiA9PSBFVXNlckxvb2t1cE9wdGlvbnMuTXlVc2Vycykge1xyXG4gICAgICAgICAgICAgICAgICB0aGlzLmJhc2VMb29rdXAuc2hvd0dyaWQgPSBmYWxzZTtcclxuICAgICAgICAgICAgICAgICAgaWYgKHJlc3BvbnNlID09IHRydWUpIHtcclxuICAgICAgICAgICAgICAgICAgICByZXR1cm5WYWx1ZSA9IGZhbHNlO1xyXG4gICAgICAgICAgICAgICAgICB9XHJcbiAgICAgICAgICAgICAgICAgIHNldFRpbWVvdXQoKCkgPT4geyB0aGlzLmJhc2VMb29rdXAuc2hvd0dyaWQgPSB0cnVlIH0sIDEwMCk7XHJcbiAgICAgICAgICAgICAgICB9XHJcbiAgICAgICAgICAgICAgfSk7XHJcbiAgICAgICAgICAgIH1cclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcbiAgICAgICAgZWxzZSB7XHJcbiAgICAgICAgICByZXR1cm5WYWx1ZSA9IHRydWU7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBkZWZhdWx0OlxyXG4gICAgICAgIHJldHVyblZhbHVlID0gdHJ1ZTtcclxuICAgICAgICBicmVhaztcclxuICAgIH1cclxuICAgIHJldHVybiByZXR1cm5WYWx1ZTtcclxuICB9XHJcblxyXG4gIGRpc3BsYXlGbiA9ICh1c2VyOiBJVXNlcnMpID0+IHtcclxuICAgIGlmICh1c2VyICYmIHVzZXIubmFtZSkge1xyXG4gICAgICByZXR1cm4gdXNlci5uYW1lO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgcmV0dXJuICcnO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgc2V0UmVzdWx0ID0gKHZhbCwgYmFzZVJlc3VsdCkgPT4ge1xyXG4gICAgdmFyIHJlc3VsdFZhbHVlcyA9IFtdO1xyXG4gICAgc3dpdGNoICh0aGlzLmxvb2t1cFR5cGUpIHtcclxuICAgICAgY2FzZSBFTG9va3VwVHlwZS5NVUxUSTpcclxuICAgICAgICBpZiAoIXRoaXMucmVzdWx0VmFsdWUgfHwgKGJhc2VSZXN1bHQgPT0gbnVsbCB8fCBiYXNlUmVzdWx0Lmxlbmd0aCA9PSAwKSkge1xyXG4gICAgICAgICAgdGhpcy5yZXN1bHRWYWx1ZSA9IFtdO1xyXG4gICAgICAgIH1cclxuICAgICAgICBpZiAodmFsLmNvbnN0cnVjdG9yID09PSBBcnJheSkge1xyXG4gICAgICAgICAgdmFsLmZvckVhY2goZWxlbWVudCA9PiB7XHJcbiAgICAgICAgICAgIGNvbnN0IGZpbHRlcmVkVmFsdWUgPSB0aGlzLnJlc3VsdFZhbHVlLmZpbHRlcigoeCkgPT4gKHguaWQgPT09IGVsZW1lbnQuaWQgJiYgKHgudHlwZSAhPSBudWxsICYmIGVsZW1lbnQudHlwZSAhPSBudWxsICYmIHgudHlwZS50b0xvd2VyQ2FzZSgpID09PSBlbGVtZW50LnR5cGUudG9Mb3dlckNhc2UoKSkpKTtcclxuICAgICAgICAgICAgaWYgKGZpbHRlcmVkVmFsdWUgPT0gbnVsbCB8fCAoZmlsdGVyZWRWYWx1ZSAhPSBudWxsICYmIGZpbHRlcmVkVmFsdWUubGVuZ3RoID09PSAwKSAmJiBlbGVtZW50ICE9IG51bGwgJiYgZWxlbWVudC5pZCA+IDApIHtcclxuICAgICAgICAgICAgICByZXN1bHRWYWx1ZXMucHVzaChlbGVtZW50KTtcclxuICAgICAgICAgICAgfVxyXG4gICAgICAgICAgfSk7XHJcbiAgICAgICAgfSBlbHNlIHtcclxuICAgICAgICAgIGNvbnN0IGZpbHRlcmVkVmFsdWUgPSB0aGlzLnJlc3VsdFZhbHVlLmZpbHRlcigoeCkgPT4gKHguaWQgPT09IHZhbC5pZCAmJiB4LnR5cGUgPT09IHZhbC50eXBlKSk7XHJcbiAgICAgICAgICBpZiAoIWZpbHRlcmVkVmFsdWUgJiYgdmFsLmlkID4gMCkge1xyXG4gICAgICAgICAgICByZXN1bHRWYWx1ZXMucHVzaCh2YWwpO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuICAgICAgICBicmVhaztcclxuICAgICAgZGVmYXVsdDpcclxuICAgICAgICByZXN1bHRWYWx1ZXMgPSB2YWwgIT0gbnVsbCAmJiB2YWwuaWQgPiAwID8gdmFsIDogcmVzdWx0VmFsdWVzO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgfVxyXG4gICAgcmV0dXJuIHJlc3VsdFZhbHVlcztcclxuICB9XHJcblxyXG4gIHdyaXRlVmFsdWUodmFsOiBhbnkpOiB2b2lkIHtcclxuICAgIGlmICh2YWwpXHJcbiAgICAgIHRoaXMucmVzdWx0VmFsdWUgPSB2YWw7XHJcbiAgICBlbHNlXHJcbiAgICAgIHRoaXMucmVzdWx0VmFsdWUgPSB0aGlzLmxvb2t1cFR5cGUgPT09IEVMb29rdXBUeXBlLk1VTFRJID8gW10gOiB7fTtcclxuICB9XHJcblxyXG4gIHJlZ2lzdGVyT25DaGFuZ2UoZm46IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5yZWdpc3Rlck9uQ2hhbmdlRm4gPSBmbjtcclxuICB9XHJcblxyXG4gIHJlZ2lzdGVyT25Ub3VjaGVkKGZuOiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMucmVnaXN0ZXJPblRvdWNoRm4gPSBmbjtcclxuICB9XHJcblxyXG4gIHNldERpc2FibGVkU3RhdGUodmFsdWUpOiB2b2lkIHtcclxuICAgIHRoaXMuZGlzYWJsZWQgPSB2YWx1ZTtcclxuICB9XHJcblxyXG4gIHByaXZhdGUgVXBkYXRlTG9va3VwT3B0aW9ucygpOiB2b2lkIHtcclxuICAgIHRoaXMudXNlcmxvb2t1cG9wdGlvbnMuZm9yRWFjaChvcHRpb24gPT4ge1xyXG4gICAgICBzd2l0Y2ggKG9wdGlvbikge1xyXG4gICAgICAgIGNhc2UgRVVzZXJMb29rdXBPcHRpb25zLk15VXNlcnM6XHJcbiAgICAgICAgICB0aGlzLmFsbG93TXlVc2VycyA9IHRydWU7XHJcbiAgICAgICAgICBicmVhaztcclxuICAgICAgICBjYXNlIEVVc2VyTG9va3VwT3B0aW9ucy5Vc2VyczpcclxuICAgICAgICAgIHRoaXMuYWxsb3dVc2VycyA9IHRydWU7XHJcbiAgICAgICAgICBicmVhaztcclxuICAgICAgICBjYXNlIEVVc2VyTG9va3VwT3B0aW9ucy5Hcm91cHM6XHJcbiAgICAgICAgICB0aGlzLmFsbG93R3JvdXBzID0gdHJ1ZTtcclxuICAgICAgICAgIGJyZWFrO1xyXG4gICAgICB9XHJcbiAgICB9KTtcclxuICAgIGlmICh0aGlzLnVzZXJsb29rdXBvcHRpb25zLmluZGV4T2YoRVVzZXJMb29rdXBPcHRpb25zLk15VXNlcnMpID49IDApXHJcbiAgICAgIHRoaXMuZ2V0TXlVc2Vyc0xpc3QoKTtcclxuICAgIGVsc2UgaWYgKHRoaXMudXNlcmxvb2t1cG9wdGlvbnMuaW5kZXhPZihFVXNlckxvb2t1cE9wdGlvbnMuVXNlcnMpID49IDApXHJcbiAgICAgIHRoaXMuZ2V0VXNlcnNMaXN0KCk7XHJcbiAgICBlbHNlIGlmICh0aGlzLnVzZXJsb29rdXBvcHRpb25zLmluZGV4T2YoRVVzZXJMb29rdXBPcHRpb25zLkdyb3VwcykgPj0gMClcclxuICAgICAgdGhpcy5nZXRHcm91cHNMaXN0KCk7XHJcbiAgICB0aGlzLnNlbGVjdGVkSW5kZXggPSAwO1xyXG4gICAgaWYgKHRoaXMudXNlckdyaWRSZXF1ZXN0KSB7XHJcbiAgICAgIHRoaXMuZW5hYmxlUXVpY2tMb29rdXAgPSB0cnVlO1xyXG4gICAgICB0aGlzLnF1aWNrTG9va3VwUmVxdWVzdCA9IHRoaXMudXNlckdyaWRSZXF1ZXN0O1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgcHJpdmF0ZSBHZXRMb29rdXBSZXNvdXJjZXMoKTogdm9pZCB7XHJcbiAgICB0aGlzLmxvb2t1cFNlcnZpY2UuZ2V0UmVzb3VyY2UodGhpcy5sb29rdXBSZXNvdXJjZVJlcXVlc3QpLnN1YnNjcmliZSgocmVzb3VyY2U6IGFueSkgPT4ge1xyXG4gICAgICBpZiAocmVzb3VyY2UgJiYgcmVzb3VyY2UuX2VtYmVkZGVkICYmIHJlc291cmNlLl9lbWJlZGRlZC5wYWdlUmVzb3VyY2VzKVxyXG4gICAgICAgIHRoaXMucmVzb3VyY2VzID0gcmVzb3VyY2UuX2VtYmVkZGVkLnBhZ2VSZXNvdXJjZXM7XHJcbiAgICB9KTtcclxuICB9XHJcbn1cclxuIl19