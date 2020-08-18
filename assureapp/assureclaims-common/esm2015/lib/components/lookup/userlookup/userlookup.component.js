/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/lookup/userlookup/userlookup.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, ViewChild, Input, Output, EventEmitter, forwardRef, ViewEncapsulation } from '@angular/core';
import { EMethod } from '../../../models/startup/configuration.model';
import { ELookupType, Mode, GridMode, EUserLookupOptions } from '../../../models/lookup/lookup';
import { BaselookupComponent } from '../baselookup/baselookup.component';
import { BaseComponent } from '../../basecomponent';
import { NG_VALUE_ACCESSOR } from '@angular/forms';
import { Helper } from '../../../helpers/grid/helper';
import { EventType } from '../../../models/grid/grid.model';
import { LookupService } from '../../../services/lookup/lookup.service';
export class UserLookupComponent extends BaseComponent {
    /**
     * @param {?} commonServiceEvent
     * @param {?} lookupService
     */
    constructor(commonServiceEvent, lookupService) {
        super();
        this.commonServiceEvent = commonServiceEvent;
        this.lookupService = lookupService;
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
        });
        this.getMyUsersList = (/**
         * @return {?}
         */
        () => {
            this.gridStateRequest = this.userGridStateRequest;
            this.gridId = "myusersgrid";
            this.rowIdentity = "users";
            this.gridRequest = this.myUserGridRequest;
        });
        this.getUsersList = (/**
         * @return {?}
         */
        () => {
            this.gridStateRequest = this.userGridStateRequest;
            this.gridId = "usersgrid";
            this.rowIdentity = "users";
            this.gridRequest = this.userGridRequest;
        });
        this.getGroupsList = (/**
         * @return {?}
         */
        () => {
            this.gridStateRequest = this.groupGridStateRequest;
            this.gridId = "groupsgrid";
            this.rowIdentity = "groups";
            this.gridRequest = this.groupGridRequest;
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
                                        IsFavorite: !row.isFavorite
                                    }
                                };
                                this.lookupService.updateFavoriteUser(request).subscribe((/**
                                 * @param {?} response
                                 * @return {?}
                                 */
                                (response) => {
                                    this.baseLookup.showGrid = false;
                                    if (response == true) {
                                        returnValue = false;
                                    }
                                    setTimeout((/**
                                     * @return {?}
                                     */
                                    () => { this.baseLookup.showGrid = true; }), 100);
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
                            (x) => (x.id === element.id && x.type === element.type)));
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
        console.log('call user lookup');
        this.resultValue = val;
        this.resultChange.emit(this.resultValue);
        this.registerOnChangeFn(this.resultValue);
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
                template: "<assureclaims-common-baselookup [id]=\"gridId\" [lookuptype]=\"lookupType\" (lookupEvent)=\"lookupEvent($event)\" [customtoolbar]=\"true\" [mode]=\"mode\" [label]=\"label\" [key]=\"key\" [required]=\"required\" [(result)]=\"result\" [gridmode]=\"gridMode\" [sourcerequest]=\"gridRequest\"\r\n    [gridstaterequest]=\"gridStateRequest\" [setSelectionResult]=\"setResult\" [disabled]=\"disabled\" [node]=\"rowIdentity\" [lookupGridEvent]=\"gridEventResponse\" [resourcerequest]=\"resourceRequest\" [displayfn]=\"displayFn\" #baseLookup>\r\n    <ng-container content=\"toolbar\">\r\n        <mat-tab-group animationDuration=\"900ms\" class=\"hidden-tab-content\" [(selectedIndex)]=\"selectedIndex\" (selectedTabChange)=\"tabSelection($event)\">\r\n            <mat-tab *ngFor=\"let userlookupoption of userlookupoptions;\" [label]=\"userlookupoption\">\r\n                <ng-template *ngIf=\"userlookupoption == 0\" mat-tab-label>\r\n                    <mat-icon style=\"margin-right: 10px;\">emoji_people</mat-icon>\r\n                    <span>{{resources?.lblMyUsers}}</span>\r\n                </ng-template>\r\n                <ng-template *ngIf=\"userlookupoption == 1\" mat-tab-label>\r\n                    <mat-icon style=\"margin-right: 10px;\">person</mat-icon>\r\n                    <span>{{resources?.lblUsers}}</span>\r\n                </ng-template>\r\n                <ng-template *ngIf=\"userlookupoption == 2\" mat-tab-label>\r\n                    <mat-icon style=\"margin-right: 10px;\">group</mat-icon>\r\n                    <span>{{resources?.lblGroups}}</span>\r\n                </ng-template>\r\n            </mat-tab>\r\n        </mat-tab-group>\r\n    </ng-container>\r\n</assureclaims-common-baselookup>",
                encapsulation: ViewEncapsulation.None,
                providers: [{
                        provide: NG_VALUE_ACCESSOR,
                        useExisting: forwardRef((/**
                         * @return {?}
                         */
                        () => UserLookupComponent)),
                        multi: true,
                    }],
                styles: [".hidden-tab-content .mat-tab-body{height:0!important;overflow:hidden!important;display:none!important;min-height:0!important}"]
            }] }
];
/** @nocollapse */
UserLookupComponent.ctorParameters = () => [
    { type: Helper },
    { type: LookupService }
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoidXNlcmxvb2t1cC5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9hc3N1cmVjbGFpbXMtY29tbW9uLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvbG9va3VwL3VzZXJsb29rdXAvdXNlcmxvb2t1cC5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUsU0FBUyxFQUFjLFNBQVMsRUFBVSxLQUFLLEVBQUUsTUFBTSxFQUFFLFlBQVksRUFBRSxVQUFVLEVBQUUsaUJBQWlCLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFDckksT0FBTyxFQUFZLE9BQU8sRUFBRSxNQUFNLDZDQUE2QyxDQUFDO0FBRWhGLE9BQU8sRUFBRSxXQUFXLEVBQUUsSUFBSSxFQUFFLFFBQVEsRUFBRSxrQkFBa0IsRUFBRSxNQUFNLCtCQUErQixDQUFDO0FBRWhHLE9BQU8sRUFBRSxtQkFBbUIsRUFBRSxNQUFNLG9DQUFvQyxDQUFDO0FBQ3pFLE9BQU8sRUFBRSxhQUFhLEVBQUUsTUFBTSxxQkFBcUIsQ0FBQztBQUNwRCxPQUFPLEVBQXdCLGlCQUFpQixFQUFFLE1BQU0sZ0JBQWdCLENBQUM7QUFDekUsT0FBTyxFQUFFLE1BQU0sRUFBRSxNQUFNLDhCQUE4QixDQUFDO0FBQ3RELE9BQU8sRUFBRSxTQUFTLEVBQUUsTUFBTSxpQ0FBaUMsQ0FBQztBQUM1RCxPQUFPLEVBQUUsYUFBYSxFQUFFLE1BQU0seUNBQXlDLENBQUM7QUFleEUsTUFBTSxPQUFPLG1CQUFvQixTQUFRLGFBQWE7Ozs7O0lBNkNwRCxZQUFvQixrQkFBMEIsRUFBVSxhQUE0QjtRQUNsRixLQUFLLEVBQUUsQ0FBQztRQURVLHVCQUFrQixHQUFsQixrQkFBa0IsQ0FBUTtRQUFVLGtCQUFhLEdBQWIsYUFBYSxDQUFlO1FBeEMvRCxlQUFVLEdBQWdCLFdBQVcsQ0FBQyxLQUFLLENBQUM7UUFDbEQsU0FBSSxHQUFTLElBQUksQ0FBQyxJQUFJLENBQUM7UUFDbkIsYUFBUSxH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SUE3SFcsaURBQWtDOzs7OztJQUFFLDRDQUFvQyIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IENvbXBvbmVudCwgRWxlbWVudFJlZiwgVmlld0NoaWxkLCBPbkluaXQsIElucHV0LCBPdXRwdXQsIEV2ZW50RW1pdHRlciwgZm9yd2FyZFJlZiwgVmlld0VuY2Fwc3VsYXRpb24gfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgSVJlcXVlc3QsIEVNZXRob2QgfSBmcm9tICcuLi8uLi8uLi9tb2RlbHMvc3RhcnR1cC9jb25maWd1cmF0aW9uLm1vZGVsJztcclxuaW1wb3J0IHsgSHR0cFBhcmFtcyB9IGZyb20gJ0Bhbmd1bGFyL2NvbW1vbi9odHRwJztcclxuaW1wb3J0IHsgRUxvb2t1cFR5cGUsIE1vZGUsIEdyaWRNb2RlLCBFVXNlckxvb2t1cE9wdGlvbnMgfSBmcm9tICcuLi8uLi8uLi9tb2RlbHMvbG9va3VwL2xvb2t1cCc7XHJcbmltcG9ydCB7IElVc2VycyB9IGZyb20gJy4uLy4uLy4uL21vZGVscy9sb29rdXAvbG9va3VwLm1vZGVsJztcclxuaW1wb3J0IHsgQmFzZWxvb2t1cENvbXBvbmVudCB9IGZyb20gJy4uL2Jhc2Vsb29rdXAvYmFzZWxvb2t1cC5jb21wb25lbnQnO1xyXG5pbXBvcnQgeyBCYXNlQ29tcG9uZW50IH0gZnJvbSAnLi4vLi4vYmFzZWNvbXBvbmVudCc7XHJcbmltcG9ydCB7IENvbnRyb2xWYWx1ZUFjY2Vzc29yLCBOR19WQUxVRV9BQ0NFU1NPUiB9IGZyb20gJ0Bhbmd1bGFyL2Zvcm1zJztcclxuaW1wb3J0IHsgSGVscGVyIH0gZnJvbSAnLi4vLi4vLi4vaGVscGVycy9ncmlkL2hlbHBlcic7XHJcbmltcG9ydCB7IEV2ZW50VHlwZSB9IGZyb20gJy4uLy4uLy4uL21vZGVscy9ncmlkL2dyaWQubW9kZWwnO1xyXG5pbXBvcnQgeyBMb29rdXBTZXJ2aWNlIH0gZnJvbSAnLi4vLi4vLi4vc2VydmljZXMvbG9va3VwL2xvb2t1cC5zZXJ2aWNlJztcclxuaW1wb3J0IHsgT2JzZXJ2YWJsZSB9IGZyb20gJ3J4anMnO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6ICdhc3N1cmVjbGFpbXMtY29tbW9uLXVzZXItbG9va3VwJyxcclxuICB0ZW1wbGF0ZVVybDogJy4vdXNlcmxvb2t1cC5jb21wb25lbnQuaHRtbCcsXHJcbiAgc3R5bGVVcmxzOiBbJy4vdXNlcmxvb2t1cC5jb21wb25lbnQuc2NzcyddLFxyXG4gIGVuY2Fwc3VsYXRpb246IFZpZXdFbmNhcHN1bGF0aW9uLk5vbmUsXHJcbiAgcHJvdmlkZXJzOiBbe1xyXG4gICAgcHJvdmlkZTogTkdfVkFMVUVfQUNDRVNTT1IsXHJcbiAgICB1c2VFeGlzdGluZzogZm9yd2FyZFJlZigoKSA9PiBVc2VyTG9va3VwQ29tcG9uZW50KSxcclxuICAgIG11bHRpOiB0cnVlLFxyXG5cclxuICB9XVxyXG59KVxyXG5leHBvcnQgY2xhc3MgVXNlckxvb2t1cENvbXBvbmVudCBleHRlbmRzIEJhc2VDb21wb25lbnQgaW1wbGVtZW50cyBDb250cm9sVmFsdWVBY2Nlc3NvciB7XHJcblxyXG4gIEBWaWV3Q2hpbGQoJ2Jhc2VMb29rdXAnLCB7IHN0YXRpYzogZmFsc2UgfSkgYmFzZUxvb2t1cDogQmFzZWxvb2t1cENvbXBvbmVudDxJVXNlcnMgfCBBcnJheTxJVXNlcnM+Pjs7XHJcblxyXG4gIEBJbnB1dCgnaWQnKSBpZDogc3RyaW5nO1xyXG4gIEBJbnB1dCgnbG9va3VwdHlwZScpIGxvb2t1cFR5cGU6IEVMb29rdXBUeXBlID0gRUxvb2t1cFR5cGUuTVVMVEk7XHJcbiAgQElucHV0KCdtb2RlJykgbW9kZTogTW9kZSA9IE1vZGUuR1JJRDtcclxuICBASW5wdXQoJ2dyaWRtb2RlJykgZ3JpZE1vZGU6IEdyaWRNb2RlID0gR3JpZE1vZGUuTU9EQWw7XHJcbiAgQElucHV0KCdsYWJlbCcpIGxhYmVsOiBzdHJpbmc7XHJcbiAgQElucHV0KCdrZXknKSBrZXk6IHN0cmluZztcclxuICBASW5wdXQoJ2lzcmVxdWlyZWQnKSByZXF1aXJlZDogYm9vbGVhbjtcclxuICBASW5wdXQoJ215dXNlcmdyaWRyZXF1ZXN0JykgbXlVc2VyR3JpZFJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIEBJbnB1dCgndXNlcmdyaWRyZXF1ZXN0JykgdXNlckdyaWRSZXF1ZXN0OiBJUmVxdWVzdDtcclxuICBASW5wdXQoJ2dyb3VwZ3JpZHJlcXVlc3QnKSBncm91cEdyaWRSZXF1ZXN0OiBJUmVxdWVzdDtcclxuICBASW5wdXQoJ3VzZXJncmlkc3RhdGVyZXF1ZXN0JykgdXNlckdyaWRTdGF0ZVJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIEBJbnB1dCgnZ3JvdXBncmlkc3RhdGVyZXF1ZXN0JykgZ3JvdXBHcmlkU3RhdGVSZXF1ZXN0OiBJUmVxdWVzdDtcclxuICBASW5wdXQoJ3Jlc291cmNlcmVxdWVzdCcpIHJlc291cmNlUmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgQElucHV0KCdsb29rdXByZXNvdXJjZXJlcXVlc3QnKSBsb29rdXBSZXNvdXJjZVJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIEBJbnB1dCgnZGlzYWJsZWQnKSBkaXNhYmxlZDogZmFsc2U7XHJcbiAgQElucHV0KCd1c2VybG9va3Vwb3B0aW9ucycpIHVzZXJsb29rdXBvcHRpb25zOiBBcnJheTxFVXNlckxvb2t1cE9wdGlvbnM+ID0gW0VVc2VyTG9va3VwT3B0aW9ucy5NeVVzZXJzLCBFVXNlckxvb2t1cE9wdGlvbnMuVXNlcnMsIEVVc2VyTG9va3VwT3B0aW9ucy5Hcm91cHNdO1xyXG4gIEBPdXRwdXQoKVxyXG4gIHJlc3VsdENoYW5nZTogRXZlbnRFbWl0dGVyPElVc2VycyB8IEFycmF5PElVc2Vycz4+ID0gbmV3IEV2ZW50RW1pdHRlcjxJVXNlcnMgfCBBcnJheTxJVXNlcnM+PigpO1xyXG5cclxuICBASW5wdXQoKVxyXG4gIGdldCByZXN1bHQoKSB7XHJcbiAgICByZXR1cm4gdGhpcy5yZXN1bHRWYWx1ZTtcclxuICB9XHJcblxyXG4gIHNldCByZXN1bHQodmFsKSB7XHJcbiAgICBjb25zb2xlLmxvZygnY2FsbCB1c2VyIGxvb2t1cCcpO1xyXG4gICAgdGhpcy5yZXN1bHRWYWx1ZSA9IHZhbDtcclxuICAgIHRoaXMucmVzdWx0Q2hhbmdlLmVtaXQodGhpcy5yZXN1bHRWYWx1ZSk7XHJcbiAgICB0aGlzLnJlZ2lzdGVyT25DaGFuZ2VGbih0aGlzLnJlc3VsdFZhbHVlKTtcclxuICB9XHJcblxyXG4gIHJlc3VsdFZhbHVlO1xyXG4gIHNlbGVjdGVkSW5kZXg6IG51bWJlciA9IDA7XHJcbiAgYWxsb3dNeVVzZXJzOiBib29sZWFuID0gZmFsc2U7XHJcbiAgYWxsb3dVc2VyczogYm9vbGVhbiA9IGZhbHNlO1xyXG4gIGFsbG93R3JvdXBzOiBib29sZWFuID0gZmFsc2U7XHJcbiAgZ3JpZFJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIGdyaWRTdGF0ZVJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIGdyaWRJZDogc3RyaW5nID0gJyc7XHJcbiAgcm93SWRlbnRpdHk6IHN0cmluZyA9ICcnO1xyXG4gIHJlc291cmNlczogYW55O1xyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgY29tbW9uU2VydmljZUV2ZW50OiBIZWxwZXIsIHByaXZhdGUgbG9va3VwU2VydmljZTogTG9va3VwU2VydmljZSwpIHtcclxuICAgIHN1cGVyKCk7XHJcbiAgfVxyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICAgIHRoaXMuVXBkYXRlTG9va3VwT3B0aW9ucygpO1xyXG4gICAgdGhpcy5HZXRMb29rdXBSZXNvdXJjZXMoKTtcclxuICB9XHJcblxyXG4gIHJlZ2lzdGVyT25DaGFuZ2VGbiA9ICh2YWx1ZSkgPT4geyB9O1xyXG4gIHJlZ2lzdGVyT25Ub3VjaEZuID0gKCkgPT4geyB9O1xyXG5cclxuICBsb29rdXBFdmVudCA9ICh2YWx1ZSkgPT4ge1xyXG4gIH07XHJcblxyXG4gIGdldE15VXNlcnNMaXN0ID0gKCkgPT4ge1xyXG4gICAgdGhpcy5ncmlkU3RhdGVSZXF1ZXN0ID0gdGhpcy51c2VyR3JpZFN0YXRlUmVxdWVzdDtcclxuICAgIHRoaXMuZ3JpZElkID0gXCJteXVzZXJzZ3JpZFwiO1xyXG4gICAgdGhpcy5yb3dJZGVudGl0eSA9IFwidXNlcnNcIjtcclxuICAgIHRoaXMuZ3JpZFJlcXVlc3QgPSB0aGlzLm15VXNlckdyaWRSZXF1ZXN0O1xyXG4gIH1cclxuXHJcbiAgZ2V0VXNlcnNMaXN0ID0gKCkgPT4ge1xyXG4gICAgdGhpcy5ncmlkU3RhdGVSZXF1ZXN0ID0gdGhpcy51c2VyR3JpZFN0YXRlUmVxdWVzdDtcclxuICAgIHRoaXMuZ3JpZElkID0gXCJ1c2Vyc2dyaWRcIjtcclxuICAgIHRoaXMucm93SWRlbnRpdHkgPSBcInVzZXJzXCI7XHJcbiAgICB0aGlzLmdyaWRSZXF1ZXN0ID0gdGhpcy51c2VyR3JpZFJlcXVlc3Q7XHJcbiAgfVxyXG5cclxuICBnZXRHcm91cHNMaXN0ID0gKCkgPT4ge1xyXG4gICAgdGhpcy5ncmlkU3RhdGVSZXF1ZXN0ID0gdGhpcy5ncm91cEdyaWRTdGF0ZVJlcXVlc3Q7XHJcbiAgICB0aGlzLmdyaWRJZCA9IFwiZ3JvdXBzZ3JpZFwiO1xyXG4gICAgdGhpcy5yb3dJZGVudGl0eSA9IFwiZ3JvdXBzXCI7XHJcbiAgICB0aGlzLmdyaWRSZXF1ZXN0ID0gdGhpcy5ncm91cEdyaWRSZXF1ZXN0O1xyXG4gIH1cclxuXHJcbiAgdGFiU2VsZWN0aW9uID0gKHRhYkluZm8pID0+IHtcclxuICAgIGlmICh0YWJJbmZvICYmIHRhYkluZm8udGFiKSB7XHJcbiAgICAgIGxldCB0YWJMYWJlbCA9IHRhYkluZm8udGFiLnRleHRMYWJlbDtcclxuICAgICAgdGhpcy5iYXNlTG9va3VwLnNob3dHcmlkID0gZmFsc2U7XHJcbiAgICAgIHN3aXRjaCAodGFiTGFiZWwpIHtcclxuICAgICAgICBjYXNlIEVVc2VyTG9va3VwT3B0aW9ucy5NeVVzZXJzOlxyXG4gICAgICAgICAgdGhpcy5nZXRNeVVzZXJzTGlzdCgpO1xyXG4gICAgICAgICAgYnJlYWs7XHJcbiAgICAgICAgY2FzZSBFVXNlckxvb2t1cE9wdGlvbnMuVXNlcnM6XHJcbiAgICAgICAgICB0aGlzLmdldFVzZXJzTGlzdCgpO1xyXG4gICAgICAgICAgYnJlYWs7XHJcbiAgICAgICAgY2FzZSBFVXNlckxvb2t1cE9wdGlvbnMuR3JvdXBzOlxyXG4gICAgICAgICAgdGhpcy5nZXRHcm91cHNMaXN0KCk7XHJcbiAgICAgICAgICBicmVhaztcclxuICAgICAgfVxyXG4gICAgICB0aGlzLnNlbGVjdGVkSW5kZXggPSB0YWJJbmZvLmluZGV4OyAgICAgIFxyXG4gICAgICBzZXRUaW1lb3V0KCgpID0+IHt0aGlzLmJhc2VMb29rdXAuc2hvd0dyaWQgPSB0cnVlIH0pO1xyXG4gICAgICAvL3RoaXMuYmFzZUxvb2t1cC5yZWxvYWRMb29rdXBHcmlkKCk7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBncmlkRXZlbnRSZXNwb25zZSA9IChldik6IGJvb2xlYW4gPT4ge1xyXG4gICAgbGV0IHJldHVyblZhbHVlID0gZmFsc2U7XHJcbiAgICBzd2l0Y2ggKGV2LmV2ZW50dHlwZSkge1xyXG4gICAgICBjYXNlIEV2ZW50VHlwZS5DTElDSzpcclxuICAgICAgICBpZiAoZXYuY2VsbCAmJiBldi5jZWxsLmNvbElkID09ICdpc0Zhdm9yaXRlJykgeyAgICBcclxuICAgICAgICAgIGNvbnN0IHJvdyA9IGV2LmRhdGE7XHJcbiAgICAgICAgICBpZiAocm93ICYmIHJvdy5fb3B0aW9ucyAmJiByb3cuX29wdGlvbnMubGlua3MpIHtcclxuICAgICAgICAgICAgbGV0IGxpbmsgPSByb3cuX29wdGlvbnMubGlua3MuZmlsdGVyKCh4KSA9PiAoeC5yZWwgJiYgIHgucmVsLnRvTG93ZXJDYXNlKCkgPT09ICd1cGRhdGUnICYmIHgubWV0aG9kICYmIHgubWV0aG9kLnRvTG93ZXJDYXNlKCkgPT09ICdwYXRjaCcpKTtcclxuICAgICAgICAgICAgaWYobGluay5sZW5ndGggPiAwKVxyXG4gICAgICAgICAgICB7XHJcbiAgICAgICAgICAgICAgbGV0IHJlcXVlc3Q6SVJlcXVlc3QgPSB7XHJcbiAgICAgICAgICAgICAgICB1cmw6IGxpbmtbMF0uaHJlZixcclxuICAgICAgICAgICAgICAgIG1ldGhvZHR5cGU6IEVNZXRob2QuUEFUQ0gsXHJcbiAgICAgICAgICAgICAgICBib2R5OiB7XHJcbiAgICAgICAgICAgICAgICAgIElzRmF2b3JpdGU6ICFyb3cuaXNGYXZvcml0ZVxyXG4gICAgICAgICAgICAgICAgfSBcclxuICAgICAgICAgICAgICB9O1xyXG4gICAgICAgICAgICAgIHRoaXMubG9va3VwU2VydmljZS51cGRhdGVGYXZvcml0ZVVzZXIocmVxdWVzdCkuc3Vic2NyaWJlKChyZXNwb25zZSkgPT4ge1xyXG4gICAgICAgICAgICAgICAgdGhpcy5iYXNlTG9va3VwLnNob3dHcmlkID0gZmFsc2U7XHJcbiAgICAgICAgICAgICAgICBpZiAocmVzcG9uc2UgPT0gdHJ1ZSkgeyAgICAgICAgICAgICAgICBcclxuICAgICAgICAgICAgICAgICAgcmV0dXJuVmFsdWUgPSBmYWxzZTtcclxuICAgICAgICAgICAgICAgIH1cclxuICAgICAgICAgICAgICAgIHNldFRpbWVvdXQoKCkgPT4ge3RoaXMuYmFzZUxvb2t1cC5zaG93R3JpZCA9IHRydWUgfSwgMTAwKTtcclxuICAgICAgICAgICAgICB9KTtcclxuICAgICAgICAgICAgfVxyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuICAgICAgICBicmVhaztcclxuICAgICAgZGVmYXVsdDpcclxuICAgICAgICBicmVhaztcclxuICAgIH1cclxuICAgIHJldHVybiByZXR1cm5WYWx1ZTtcclxuICB9XHJcblxyXG4gIGRpc3BsYXlGbiA9ICh1c2VyOiBJVXNlcnMpID0+IHtcclxuICAgIGlmICh1c2VyICYmIHVzZXIubmFtZSkge1xyXG4gICAgICByZXR1cm4gdXNlci5uYW1lO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgcmV0dXJuICcnO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgc2V0UmVzdWx0ID0gKHZhbCwgYmFzZVJlc3VsdCkgPT4ge1xyXG4gICAgdmFyIHJlc3VsdFZhbHVlcyA9IFtdO1xyXG4gICAgc3dpdGNoICh0aGlzLmxvb2t1cFR5cGUpIHtcclxuICAgICAgY2FzZSBFTG9va3VwVHlwZS5NVUxUSTpcclxuICAgICAgICBpZiAoIXRoaXMucmVzdWx0VmFsdWUgfHwgKGJhc2VSZXN1bHQgPT0gbnVsbCB8fCBiYXNlUmVzdWx0Lmxlbmd0aCA9PSAwKSkge1xyXG4gICAgICAgICAgdGhpcy5yZXN1bHRWYWx1ZSA9IFtdO1xyXG4gICAgICAgIH1cclxuICAgICAgICBpZiAodmFsLmNvbnN0cnVjdG9yID09PSBBcnJheSkge1xyXG4gICAgICAgICAgdmFsLmZvckVhY2goZWxlbWVudCA9PiB7XHJcbiAgICAgICAgICAgIGNvbnN0IGZpbHRlcmVkVmFsdWUgPSB0aGlzLnJlc3VsdFZhbHVlLmZpbHRlcigoeCkgPT4gKHguaWQgPT09IGVsZW1lbnQuaWQgJiYgeC50eXBlID09PSBlbGVtZW50LnR5cGUpKTtcclxuICAgICAgICAgICAgaWYgKGZpbHRlcmVkVmFsdWUgPT0gbnVsbCB8fCAoZmlsdGVyZWRWYWx1ZSAhPSBudWxsICYmIGZpbHRlcmVkVmFsdWUubGVuZ3RoID09PSAwKSAmJiBlbGVtZW50ICE9IG51bGwgJiYgZWxlbWVudC5pZCA+IDApIHtcclxuICAgICAgICAgICAgICByZXN1bHRWYWx1ZXMucHVzaChlbGVtZW50KTtcclxuICAgICAgICAgICAgfVxyXG4gICAgICAgICAgfSk7XHJcbiAgICAgICAgfSBlbHNlIHtcclxuICAgICAgICAgIGNvbnN0IGZpbHRlcmVkVmFsdWUgPSB0aGlzLnJlc3VsdFZhbHVlLmZpbHRlcigoeCkgPT4gKHguaWQgPT09IHZhbC5pZCAmJiB4LnR5cGUgPT09IHZhbC50eXBlKSk7XHJcbiAgICAgICAgICBpZiAoIWZpbHRlcmVkVmFsdWUgJiYgdmFsLmlkID4gMCkge1xyXG4gICAgICAgICAgICByZXN1bHRWYWx1ZXMucHVzaCh2YWwpO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuICAgICAgICBicmVhaztcclxuICAgICAgZGVmYXVsdDpcclxuICAgICAgICByZXN1bHRWYWx1ZXMgPSB2YWwgIT0gbnVsbCAmJiB2YWwuaWQgPiAwID8gdmFsIDogcmVzdWx0VmFsdWVzO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgfVxyXG4gICAgcmV0dXJuIHJlc3VsdFZhbHVlcztcclxuICB9XHJcblxyXG4gIHdyaXRlVmFsdWUodmFsOiBhbnkpOiB2b2lkIHtcclxuICAgIGlmICh2YWwpXHJcbiAgICAgIHRoaXMucmVzdWx0VmFsdWUgPSB2YWw7XHJcbiAgICBlbHNlXHJcbiAgICAgIHRoaXMucmVzdWx0VmFsdWUgPSB0aGlzLmxvb2t1cFR5cGUgPT09IEVMb29rdXBUeXBlLk1VTFRJID8gW10gOiB7fTtcclxuICB9XHJcblxyXG4gIHJlZ2lzdGVyT25DaGFuZ2UoZm46IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5yZWdpc3Rlck9uQ2hhbmdlRm4gPSBmbjtcclxuICB9XHJcblxyXG4gIHJlZ2lzdGVyT25Ub3VjaGVkKGZuOiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMucmVnaXN0ZXJPblRvdWNoRm4gPSBmbjtcclxuICB9XHJcblxyXG4gIHNldERpc2FibGVkU3RhdGUodmFsdWUpOiB2b2lkIHtcclxuICAgIHRoaXMuZGlzYWJsZWQgPSB2YWx1ZTtcclxuICB9XHJcblxyXG4gIHByaXZhdGUgVXBkYXRlTG9va3VwT3B0aW9ucygpOiB2b2lkIHtcclxuICAgIHRoaXMudXNlcmxvb2t1cG9wdGlvbnMuZm9yRWFjaChvcHRpb24gPT4ge1xyXG4gICAgICBzd2l0Y2ggKG9wdGlvbikge1xyXG4gICAgICAgIGNhc2UgRVVzZXJMb29rdXBPcHRpb25zLk15VXNlcnM6XHJcbiAgICAgICAgICB0aGlzLmFsbG93TXlVc2VycyA9IHRydWU7XHJcbiAgICAgICAgICBicmVhaztcclxuICAgICAgICBjYXNlIEVVc2VyTG9va3VwT3B0aW9ucy5Vc2VyczpcclxuICAgICAgICAgIHRoaXMuYWxsb3dVc2VycyA9IHRydWU7XHJcbiAgICAgICAgICBicmVhaztcclxuICAgICAgICBjYXNlIEVVc2VyTG9va3VwT3B0aW9ucy5Hcm91cHM6XHJcbiAgICAgICAgICB0aGlzLmFsbG93R3JvdXBzID0gdHJ1ZTtcclxuICAgICAgICAgIGJyZWFrO1xyXG4gICAgICB9XHJcbiAgICB9KTtcclxuICAgIGlmICh0aGlzLnVzZXJsb29rdXBvcHRpb25zLmluZGV4T2YoRVVzZXJMb29rdXBPcHRpb25zLk15VXNlcnMpID49IDApXHJcbiAgICAgIHRoaXMuZ2V0TXlVc2Vyc0xpc3QoKTtcclxuICAgIGVsc2UgaWYgKHRoaXMudXNlcmxvb2t1cG9wdGlvbnMuaW5kZXhPZihFVXNlckxvb2t1cE9wdGlvbnMuVXNlcnMpID49IDApXHJcbiAgICAgIHRoaXMuZ2V0VXNlcnNMaXN0KCk7XHJcbiAgICBlbHNlIGlmICh0aGlzLnVzZXJsb29rdXBvcHRpb25zLmluZGV4T2YoRVVzZXJMb29rdXBPcHRpb25zLkdyb3VwcykgPj0gMClcclxuICAgICAgdGhpcy5nZXRHcm91cHNMaXN0KCk7XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIEdldExvb2t1cFJlc291cmNlcygpOiB2b2lke1xyXG4gICAgdGhpcy5sb29rdXBTZXJ2aWNlLmdldFJlc291cmNlKHRoaXMubG9va3VwUmVzb3VyY2VSZXF1ZXN0KS5zdWJzY3JpYmUoKHJlc291cmNlOiBhbnkpID0+IHtcclxuICAgICAgaWYocmVzb3VyY2UgJiYgcmVzb3VyY2UuX2VtYmVkZGVkICYmIHJlc291cmNlLl9lbWJlZGRlZC5wYWdlUmVzb3VyY2VzKVxyXG5cdFx0XHRcdHRoaXMucmVzb3VyY2VzID0gcmVzb3VyY2UuX2VtYmVkZGVkLnBhZ2VSZXNvdXJjZXM7XHJcbiAgICB9KTtcclxuICB9XHJcbn1cclxuIl19