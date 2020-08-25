/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/lookup/orghlookup/orghlookup-search/orghlookup-search.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { ConfigurationsetupService } from './../../../../services/startup/configurationsetup.service';
import { HttpParams } from '@angular/common/http';
import { baseCodesPath, ServiceRequest, baseGridStatePath, baseResourcePath } from './../../../../service-resource.constant';
import { EMethod } from './../../../../models/startup/configuration.model';
import { ELookupType, Mode, GridMode } from './../../../../models/lookup/lookup';
import { Component, Input, Output, EventEmitter } from '@angular/core';
/** @type {?} */
const ResourceRequest = {
    url: '',
    methodtype: EMethod.GET
};
/** @type {?} */
const GridStateRequest = {
    url: baseCodesPath.replace('{codetable}', 'DOCUMENT_TYPE'),
    methodtype: EMethod.GET,
    params: new HttpParams()
        .set('gridId', 'codelookuptext1')
        .set('start', '0')
};
/** @type {?} */
const stateCodeRequest = {
    url: '',
    methodtype: EMethod.GET,
};
/** @enum {number} */
const SEARCHEVENT = {
    DEFAULTLEVEl: 0,
    SPECIFICBRANCH: 1,
};
export { SEARCHEVENT };
SEARCHEVENT[SEARCHEVENT.DEFAULTLEVEl] = 'DEFAULTLEVEl';
SEARCHEVENT[SEARCHEVENT.SPECIFICBRANCH] = 'SPECIFICBRANCH';
export class OrghlookupSearchComponent {
    /**
     * @param {?} config
     */
    constructor(config) {
        this.config = config;
        this.textSearchValue = '';
        this.searchSpecificBranchValue = false;
        this.sChkFilterValue = false;
        this.orghLevelSearchValue = 0;
        this.orghCityValue = '';
        this.stateValue = { id: 0, desc: '', shortCode: '', table: '' };
        this.orghZipCodeValue = '';
        this.defaultOrghLevelValue = 7;
        this.lookupType = ELookupType;
        this.lookupModeType = Mode;
        this.GridModeValues = GridMode;
        this.clonedNextDisabled = true;
        this.clonedThroughDisabled = true;
        this.disableCloneThrough = true;
        this.gridStateRequest = GridStateRequest;
        this.stateCodeRequest = stateCodeRequest;
        this.resourceRequest = ResourceRequest;
        this.searchSpecificBranchDisabled = false;
        this.defaultOrghLevelDisabled = false;
        this.searchClick = new EventEmitter();
        this.searchSpecificBranchChange = new EventEmitter();
        this.sChkFilterChange = new EventEmitter();
        this.orghLevelSearchChange = new EventEmitter();
        this.textSearchChange = new EventEmitter();
        this.orghCityChange = new EventEmitter();
        this.stateChange = new EventEmitter();
        this.orghZipCodeChange = new EventEmitter();
        this.defaultOrghLevelChange = new EventEmitter();
        this.clonetoNext = (/**
         * @return {?}
         */
        () => {
        });
        this.controlEvent = (/**
         * @param {?} controlName
         * @param {?} value
         * @return {?}
         */
        (controlName, value) => {
            switch (controlName.toLowerCase()) {
                case 'searchspecificbranch':
                    this.searchClick.emit(SEARCHEVENT.SPECIFICBRANCH);
                    break;
                case 'defaultorghlevel':
                    this.defaultOrghLevel = value;
                    this.searchClick.emit(SEARCHEVENT.DEFAULTLEVEl);
                    break;
                default:
                    break;
            }
        });
        this.orghLevelSearchFn = (/**
         * @param {?} value
         * @return {?}
         */
        (value) => {
            this.orghLevelSearch = value;
        });
        this.cloneThroughLevel = (/**
         * @return {?}
         */
        () => {
        });
        /** @type {?} */
        let url = '';
        /** @type {?} */
        let server = '';
        server = this.config.getServer(ServiceRequest.CODESERVER, this.config.configservice);
        url = server + '/' + baseCodesPath.replace('{codetable}', 'states');
        this.stateCodeRequest.url = url;
        url = '';
        server = this.config.getServer(ServiceRequest.RESOURCESERVER, this.config.configservice);
        url = server
            + '/' + baseGridStatePath.replace('{gridid}', 'codelookuptextnew');
        this.gridStateRequest.url = url;
        url = '';
        server = this.config.getServer(ServiceRequest.RESOURCESERVER, this.config.configservice);
        url = server
            + '/' + baseResourcePath.replace('{pageid}', '9112');
        this.resourceRequest.url = url;
    }
    /**
     * @return {?}
     */
    get searchSpecificBranch() {
        return this.searchSpecificBranchValue;
    }
    /**
     * @param {?} value
     * @return {?}
     */
    set searchSpecificBranch(value) {
        this.searchSpecificBranchValue = value;
        this.searchSpecificBranchChange.emit(value);
    }
    /**
     * @return {?}
     */
    get sChkFilter() {
        return this.sChkFilterValue;
    }
    /**
     * @param {?} value
     * @return {?}
     */
    set sChkFilter(value) {
        this.sChkFilterValue = value;
        this.sChkFilterChange.emit(value);
    }
    /**
     * @return {?}
     */
    get orghLevelSearch() {
        return this.orghLevelSearchValue;
    }
    /**
     * @param {?} value
     * @return {?}
     */
    set orghLevelSearch(value) {
        this.orghLevelSearchValue = value;
        this.orghLevelSearchChange.emit(value);
    }
    /**
     * @return {?}
     */
    get textSearch() {
        return this.textSearchValue;
    }
    /**
     * @param {?} value
     * @return {?}
     */
    set textSearch(value) {
        this.textSearchValue = value;
        this.textSearchChange.emit(value);
    }
    /**
     * @return {?}
     */
    get orghCity() {
        return this.orghCityValue;
    }
    /**
     * @param {?} value
     * @return {?}
     */
    set orghCity(value) {
        this.orghCityValue = value;
        this.orghCityChange.emit(value);
    }
    /**
     * @return {?}
     */
    get state() {
        return this.stateValue;
    }
    /**
     * @param {?} value
     * @return {?}
     */
    set state(value) {
        this.stateValue = value;
        this.stateChange.emit(value);
    }
    /**
     * @return {?}
     */
    get orghZipCode() {
        return this.orghZipCodeValue;
    }
    /**
     * @param {?} value
     * @return {?}
     */
    set orghZipCode(value) {
        this.orghZipCodeValue = value;
        this.orghZipCodeChange.emit(value);
    }
    /**
     * @return {?}
     */
    get defaultOrghLevel() {
        return this.defaultOrghLevelValue;
    }
    /**
     * @param {?} value
     * @return {?}
     */
    set defaultOrghLevel(value) {
        this.defaultOrghLevelValue = value;
        this.defaultOrghLevelChange.emit(value);
    }
    /**
     * @return {?}
     */
    ngOnInit() {
    }
}
OrghlookupSearchComponent.decorators = [
    { type: Component, args: [{
                selector: 'assureclaims-common-orghlookup-search',
                template: "<div class=\"panel panel-info\" panel-class=\"panel-info\" is-open=\"isAccordianOpen\">\r\n  <div>\r\n    <div class=\"row panel-heading active\" tabindex=\"0\">\r\n      <label>{{resource?.lblorganizationhierarchy}}\r\n      </label>\r\n    </div>\r\n    <div class=\"row\">\r\n      <div class=\"col-md-12 ng-binding\" style=\"font-size:12px;float:left;font-weight:700;\r\n        color:#1f74ad;background-color:#f0f8ff;\">\r\n        {{resource?.lblfilterOrgHierarchy}}</div>\r\n    </div>\r\n    <div class=\"row\">\r\n      <div class=\"form-group col-md-3\">\r\n        <assureclaims-common-label [text]=\"resource?.lblDefaultExpansion\"></assureclaims-common-label>\r\n        <div>\r\n          <assureclaims-common-dropdown labelPosition=\"after\" [value]=\"defaultOrghLevel\" [options]=\"orghLevel\"\r\n            (onChange)=\"controlEvent('defaultorghlevel', $event)\" [disabled]=\"defaultOrghLevelDisabled\">\r\n          </assureclaims-common-dropdown>\r\n        </div>\r\n      </div>\r\n    </div>\r\n    <div class=\"row\">\r\n      <div class=\"col-md-12 ng-binding\" style=\"font-size:12px;float:left;font-weight:700;\r\n        color:#1f74ad;background-color:#f0f8ff;\">\r\n        {{resource?.lblSearchOrgHierarchy}}</div>\r\n    </div>\r\n    <div class=\"row\">\r\n      <div class=\"form-group col-md-3\">\r\n        <assureclaims-common-label [text]=\"resource?.lblSearchSelectedBranch\"></assureclaims-common-label>\r\n        <div>\r\n          <assureclaims-common-checkbox labelPosition=\"after\" [(checked)]=\"searchSpecificBranch\"\r\n            (OnChange)=\"controlEvent('searchSpecificBranch', $event)\" [disabled]=\"searchSpecificBranchDisabled\">\r\n          </assureclaims-common-checkbox>\r\n        </div>\r\n      </div>\r\n      <div class=\"form-group col-md-3\">\r\n        <assureclaims-common-label [text]=\"resource?.lblFilterEffectiveDate\"></assureclaims-common-label>\r\n        <div>\r\n          <assureclaims-common-checkbox labelPosition=\"after\" [(checked)]=\"sChkFilter\">\r\n          </assureclaims-common-checkbox>\r\n        </div>\r\n      </div>\r\n      <div class=\"form-group col-md-3\">\r\n        <assureclaims-common-label [text]=\"resource?.lblSearchSpecific\"></assureclaims-common-label>\r\n        <div>\r\n          <assureclaims-common-dropdown labelPosition=\"after\" [value]=\"orghLevelSearch\"\r\n            (onChange)=\"orghLevelSearchFn($event)\" [options]=\"orghLevel\">\r\n          </assureclaims-common-dropdown>\r\n        </div>\r\n      </div>\r\n    </div>\r\n    <div class=\"row\">\r\n      <div class=\"form-group col-md-3\">\r\n        <assureclaims-common-label [text]=\"resource?.lblSearchString\"></assureclaims-common-label>\r\n        <div>\r\n          <assureclaims-common-textinput size=\"fillParent\" [(value)]=\"textSearch\"></assureclaims-common-textinput>\r\n        </div>\r\n      </div>\r\n      <div class=\"form-group col-md-3\">\r\n        <assureclaims-common-label [text]=\"resource?.lblCity\"></assureclaims-common-label>\r\n        <div>\r\n          <assureclaims-common-textinput size=\"fillParent\" [(value)]=\"orghCity\"></assureclaims-common-textinput>\r\n        </div>\r\n      </div>\r\n      <div class=\"form-group col-md-3\">\r\n        <assureclaims-common-label [text]=\"resource?.lblStatebtn\"></assureclaims-common-label>\r\n        <div>\r\n          <assureclaims-common-code-lookup [mode]=\"lookupModeType.GRID\" [gridmode]=\"GridModeValues.MODAl\"\r\n            [lookuptype]=\"lookupType.SINGLE\" [(result)]=\"state\" [gridstaterequest]=\"gridStateRequest\"\r\n            [sourcerequest]=\"stateCodeRequest\" [resourcerequest]=\"resourceRequest\"></assureclaims-common-code-lookup>\r\n        </div>\r\n      </div>\r\n      <div class=\"form-group col-md-3\">\r\n        <assureclaims-common-label [text]=\"resource?.lblZipCode\"></assureclaims-common-label>\r\n        <div>\r\n          <assureclaims-common-textinput [(value)]=\"orghZipCode\"></assureclaims-common-textinput>\r\n        </div>\r\n      </div>\r\n    </div>\r\n  </div>\r\n</div>\r\n",
                styles: [""]
            }] }
];
/** @nocollapse */
OrghlookupSearchComponent.ctorParameters = () => [
    { type: ConfigurationsetupService }
];
OrghlookupSearchComponent.propDecorators = {
    apiResource: [{ type: Input }],
    resource: [{ type: Input }],
    searchSpecificBranchDisabled: [{ type: Input }],
    defaultOrghLevelDisabled: [{ type: Input }],
    searchClick: [{ type: Output }],
    orghLevel: [{ type: Input }],
    searchSpecificBranchChange: [{ type: Output }],
    searchSpecificBranch: [{ type: Input }],
    sChkFilterChange: [{ type: Output }],
    sChkFilter: [{ type: Input }],
    orghLevelSearchChange: [{ type: Output }],
    orghLevelSearch: [{ type: Input }],
    textSearchChange: [{ type: Output }],
    textSearch: [{ type: Input }],
    orghCityChange: [{ type: Output }],
    orghCity: [{ type: Input }],
    stateChange: [{ type: Output }],
    state: [{ type: Input }],
    orghZipCodeChange: [{ type: Output }],
    orghZipCode: [{ type: Input }],
    defaultOrghLevelChange: [{ type: Output }],
    defaultOrghLevel: [{ type: Input }]
};
if (false) {
    /** @type {?} */
    OrghlookupSearchComponent.prototype.textSearchValue;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.searchSpecificBranchValue;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.sChkFilterValue;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.orghLevelSearchValue;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.orghCityValue;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.stateValue;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.orghZipCodeValue;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.defaultOrghLevelValue;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.lookupType;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.lookupModeType;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.GridModeValues;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.clonedNextDisabled;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.clonedThroughDisabled;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.disableCloneThrough;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.gridStateRequest;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.stateCodeRequest;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.resourceRequest;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.apiResource;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.resource;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.searchSpecificBranchDisabled;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.defaultOrghLevelDisabled;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.searchClick;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.orghLevel;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.searchSpecificBranchChange;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.sChkFilterChange;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.orghLevelSearchChange;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.textSearchChange;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.orghCityChange;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.stateChange;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.orghZipCodeChange;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.defaultOrghLevelChange;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.clonetoNext;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.controlEvent;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.orghLevelSearchFn;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.cloneThroughLevel;
    /**
     * @type {?}
     * @private
     */
    OrghlookupSearchComponent.prototype.config;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoib3JnaGxvb2t1cC1zZWFyY2guY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vYXNzdXJlY2xhaW1zLWNvbW1vbi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL2xvb2t1cC9vcmdobG9va3VwL29yZ2hsb29rdXAtc2VhcmNoL29yZ2hsb29rdXAtc2VhcmNoLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSx5QkFBeUIsRUFBRSxNQUFNLDJEQUEyRCxDQUFDO0FBQ3RHLE9BQU8sRUFBRSxVQUFVLEVBQUUsTUFBTSxzQkFBc0IsQ0FBQztBQUNsRCxPQUFPLEVBQUUsYUFBYSxFQUFFLGNBQWMsRUFBRSxpQkFBaUIsRUFBRSxnQkFBZ0IsRUFBRSxNQUFNLHlDQUF5QyxDQUFDO0FBQzdILE9BQU8sRUFBWSxPQUFPLEVBQUUsTUFBTSxrREFBa0QsQ0FBQztBQUNyRixPQUFPLEVBQUUsV0FBVyxFQUFFLElBQUksRUFBRSxRQUFRLEVBQVEsTUFBTSxvQ0FBb0MsQ0FBQztBQUN2RixPQUFPLEVBQUUsU0FBUyxFQUFVLEtBQUssRUFBRSxNQUFNLEVBQUUsWUFBWSxFQUFFLE1BQU0sZUFBZSxDQUFDOztNQUd6RSxlQUFlLEdBQWE7SUFDaEMsR0FBRyxFQUFFLEVBQUU7SUFDUCxVQUFVLEVBQUUsT0FBTyxDQUFDLEdBQUc7Q0FDeEI7O01BR0ssZ0JBQWdCLEdBQWE7SUFDakMsR0FBRyxFQUFFLGFBQWEsQ0FBQyxPQUFPLENBQUMsYUFBYSxFQUFFLGVBQWUsQ0FBQztJQUMxRCxVQUFVLEVBQUUsT0FBTyxDQUFDLEdBQUc7SUFDdkIsTUFBTSxFQUFFLElBQUksVUFBVSxFQUFFO1NBQ3JCLEdBQUcsQ0FBQyxRQUFRLEVBQUUsaUJBQWlCLENBQUM7U0FDaEMsR0FBRyxDQUFDLE9BQU8sRUFBRSxHQUFHLENBQUM7Q0FDckI7O01BRUssZ0JBQWdCLEdBQWE7SUFDakMsR0FBRyxFQUFFLEVBQUU7SUFDUCxVQUFVLEVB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MkI7O0lBQzNCLHFEQUE4Qzs7SUFDOUMscURBQThDOztJQUM5QyxvREFBNEM7O0lBRTVDLGdEQUFxQjs7SUFDckIsNkNBQTZDOztJQUM3QyxpRUFBOEM7O0lBQzlDLDZEQUEwQzs7SUFDMUMsZ0RBQWdEOztJQUVoRCw4Q0FBbUI7O0lBRW5CLCtEQUFtRTs7SUFXbkUscURBQXlEOztJQVV6RCwwREFBc0U7O0lBVXRFLHFEQUF3RDs7SUFVeEQsbURBQXNEOztJQVV0RCxnREFBaUQ7O0lBVWpELHNEQUF5RDs7SUFXekQsMkRBQXVFOztJQXlDdkUsZ0RBRUM7O0lBRUQsaURBWUM7O0lBRUQsc0RBRUM7O0lBRUQsc0RBRUM7Ozs7O0lBckRXLDJDQUF5QyIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IENvbmZpZ3VyYXRpb25zZXR1cFNlcnZpY2UgfSBmcm9tICcuLy4uLy4uLy4uLy4uL3NlcnZpY2VzL3N0YXJ0dXAvY29uZmlndXJhdGlvbnNldHVwLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBIdHRwUGFyYW1zIH0gZnJvbSAnQGFuZ3VsYXIvY29tbW9uL2h0dHAnO1xyXG5pbXBvcnQgeyBiYXNlQ29kZXNQYXRoLCBTZXJ2aWNlUmVxdWVzdCwgYmFzZUdyaWRTdGF0ZVBhdGgsIGJhc2VSZXNvdXJjZVBhdGggfSBmcm9tICcuLy4uLy4uLy4uLy4uL3NlcnZpY2UtcmVzb3VyY2UuY29uc3RhbnQnO1xyXG5pbXBvcnQgeyBJUmVxdWVzdCwgRU1ldGhvZCB9IGZyb20gJy4vLi4vLi4vLi4vLi4vbW9kZWxzL3N0YXJ0dXAvY29uZmlndXJhdGlvbi5tb2RlbCc7XHJcbmltcG9ydCB7IEVMb29rdXBUeXBlLCBNb2RlLCBHcmlkTW9kZSwgQ29kZSB9IGZyb20gJy4vLi4vLi4vLi4vLi4vbW9kZWxzL2xvb2t1cC9sb29rdXAnO1xyXG5pbXBvcnQgeyBDb21wb25lbnQsIE9uSW5pdCwgSW5wdXQsIE91dHB1dCwgRXZlbnRFbWl0dGVyIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcblxyXG5cclxuY29uc3QgUmVzb3VyY2VSZXF1ZXN0OiBJUmVxdWVzdCA9IHtcclxuICB1cmw6ICcnLFxyXG4gIG1ldGhvZHR5cGU6IEVNZXRob2QuR0VUXHJcbn07XHJcblxyXG5cclxuY29uc3QgR3JpZFN0YXRlUmVxdWVzdDogSVJlcXVlc3QgPSB7XHJcbiAgdXJsOiBiYXNlQ29kZXNQYXRoLnJlcGxhY2UoJ3tjb2RldGFibGV9JywgJ0RPQ1VNRU5UX1RZUEUnKSxcclxuICBtZXRob2R0eXBlOiBFTWV0aG9kLkdFVCxcclxuICBwYXJhbXM6IG5ldyBIdHRwUGFyYW1zKClcclxuICAgIC5zZXQoJ2dyaWRJZCcsICdjb2RlbG9va3VwdGV4dDEnKVxyXG4gICAgLnNldCgnc3RhcnQnLCAnMCcpXHJcbn07XHJcblxyXG5jb25zdCBzdGF0ZUNvZGVSZXF1ZXN0OiBJUmVxdWVzdCA9IHtcclxuICB1cmw6ICcnLFxyXG4gIG1ldGhvZHR5cGU6IEVNZXRob2QuR0VULFxyXG59O1xyXG5cclxuXHJcbmV4cG9ydCBlbnVtIFNFQVJDSEVWRU5UIHtcclxuICBERUZBVUxUTEVWRWwsXHJcbiAgU1BFQ0lGSUNCUkFOQ0hcclxufVxyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6ICdhc3N1cmVjbGFpbXMtY29tbW9uLW9yZ2hsb29rdXAtc2VhcmNoJyxcclxuICB0ZW1wbGF0ZVVybDogJy4vb3JnaGxvb2t1cC1zZWFyY2guY29tcG9uZW50Lmh0bWwnLFxyXG4gIHN0eWxlVXJsczogWycuL29yZ2hsb29rdXAtc2VhcmNoLmNvbXBvbmVudC5zY3NzJ11cclxufSlcclxuZXhwb3J0IGNsYXNzIE9yZ2hsb29rdXBTZWFyY2hDb21wb25lbnQgaW1wbGVtZW50cyBPbkluaXQge1xyXG4gIHRleHRTZWFyY2hWYWx1ZSA9ICcnO1xyXG4gIHNlYXJjaFNwZWNpZmljQnJhbmNoVmFsdWUgPSBmYWxzZTtcclxuICBzQ2hrRmlsdGVyVmFsdWUgPSBmYWxzZTtcclxuICBvcmdoTGV2ZWxTZWFyY2hWYWx1ZSA9IDA7XHJcbiAgb3JnaENpdHlWYWx1ZSA9ICcnO1xyXG4gIHN0YXRlVmFsdWU6IENvZGUgPSB7IGlkOiAwLCBkZXNjOiAnJywgc2hvcnRDb2RlOiAnJywgdGFibGU6ICcnIH07XHJcbiAgb3JnaFppcENvZGVWYWx1ZSA9ICcnO1xyXG4gIGRlZmF1bHRPcmdoTGV2ZWxWYWx1ZSA9IDc7XHJcbiAgbG9va3VwVHlwZSA9IEVMb29rdXBUeXBlO1xyXG4gIGxvb2t1cE1vZGVUeXBlID0gTW9kZTtcclxuICBHcmlkTW9kZVZhbHVlcyA9IEdyaWRNb2RlO1xyXG4gIGNsb25lZE5leHREaXNhYmxlZCA9IHRydWU7XHJcbiAgY2xvbmVkVGhyb3VnaERpc2FibGVkID0gdHJ1ZTtcclxuICBkaXNhYmxlQ2xvbmVUaHJvdWdoID0gdHJ1ZTtcclxuICBncmlkU3RhdGVSZXF1ZXN0OiBJUmVxdWVzdCA9IEdyaWRTdGF0ZVJlcXVlc3Q7XHJcbiAgc3RhdGVDb2RlUmVxdWVzdDogSVJlcXVlc3QgPSBzdGF0ZUNvZGVSZXF1ZXN0O1xyXG4gIHJlc291cmNlUmVxdWVzdDogSVJlcXVlc3QgPSBSZXNvdXJjZVJlcXVlc3Q7XHJcblxyXG4gIEBJbnB1dCgpIGFwaVJlc291cmNlO1xyXG4gIEBJbnB1dCgpIHJlc291cmNlOiB7IFtrZXk6IHN0cmluZ106IHN0cmluZyB9O1xyXG4gIEBJbnB1dCgpIHNlYXJjaFNwZWNpZmljQnJhbmNoRGlzYWJsZWQgPSBmYWxzZTtcclxuICBASW5wdXQoKSBkZWZhdWx0T3JnaExldmVsRGlzYWJsZWQgPSBmYWxzZTtcclxuICBAT3V0cHV0KCkgc2VhcmNoQ2xpY2sgPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuXHJcbiAgQElucHV0KCkgb3JnaExldmVsO1xyXG5cclxuICBAT3V0cHV0KCkgc2VhcmNoU3BlY2lmaWNCcmFuY2hDaGFuZ2UgPSBuZXcgRXZlbnRFbWl0dGVyPGJvb2xlYW4+KCk7XHJcbiAgQElucHV0KClcclxuICBnZXQgc2VhcmNoU3BlY2lmaWNCcmFuY2goKSB7XHJcbiAgICByZXR1cm4gdGhpcy5zZWFyY2hTcGVjaWZpY0JyYW5jaFZhbHVlO1xyXG4gIH1cclxuICBzZXQgc2VhcmNoU3BlY2lmaWNCcmFuY2godmFsdWUpIHtcclxuICAgIHRoaXMuc2VhcmNoU3BlY2lmaWNCcmFuY2hWYWx1ZSA9IHZhbHVlO1xyXG4gICAgdGhpcy5zZWFyY2hTcGVjaWZpY0JyYW5jaENoYW5nZS5lbWl0KHZhbHVlKTtcclxuICB9XHJcblxyXG5cclxuICBAT3V0cHV0KCkgc0Noa0ZpbHRlckNoYW5nZSA9IG5ldyBFdmVudEVtaXR0ZXI8Ym9vbGVhbj4oKTtcclxuICBASW5wdXQoKVxyXG4gIGdldCBzQ2hrRmlsdGVyKCkge1xyXG4gICAgcmV0dXJuIHRoaXMuc0Noa0ZpbHRlclZhbHVlO1xyXG4gIH1cclxuICBzZXQgc0Noa0ZpbHRlcih2YWx1ZSkge1xyXG4gICAgdGhpcy5zQ2hrRmlsdGVyVmFsdWUgPSB2YWx1ZTtcclxuICAgIHRoaXMuc0Noa0ZpbHRlckNoYW5nZS5lbWl0KHZhbHVlKTtcclxuICB9XHJcblxyXG4gIEBPdXRwdXQoKSBvcmdoTGV2ZWxTZWFyY2hDaGFuZ2UgPSBuZXcgRXZlbnRFbWl0dGVyPG51bWJlciB8IHN0cmluZz4oKTtcclxuICBASW5wdXQoKVxyXG4gIGdldCBvcmdoTGV2ZWxTZWFyY2goKSB7XHJcbiAgICByZXR1cm4gdGhpcy5vcmdoTGV2ZWxTZWFyY2hWYWx1ZTtcclxuICB9XHJcbiAgc2V0IG9yZ2hMZXZlbFNlYXJjaCh2YWx1ZSkge1xyXG4gICAgdGhpcy5vcmdoTGV2ZWxTZWFyY2hWYWx1ZSA9IHZhbHVlO1xyXG4gICAgdGhpcy5vcmdoTGV2ZWxTZWFyY2hDaGFuZ2UuZW1pdCh2YWx1ZSk7XHJcbiAgfVxyXG5cclxuICBAT3V0cHV0KCkgdGV4dFNlYXJjaENoYW5nZSA9IG5ldyBFdmVudEVtaXR0ZXI8c3RyaW5nPigpO1xyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IHRleHRTZWFyY2goKSB7XHJcbiAgICByZXR1cm4gdGhpcy50ZXh0U2VhcmNoVmFsdWU7XHJcbiAgfVxyXG4gIHNldCB0ZXh0U2VhcmNoKHZhbHVlKSB7XHJcbiAgICB0aGlzLnRleHRTZWFyY2hWYWx1ZSA9IHZhbHVlO1xyXG4gICAgdGhpcy50ZXh0U2VhcmNoQ2hhbmdlLmVtaXQodmFsdWUpO1xyXG4gIH1cclxuXHJcbiAgQE91dHB1dCgpIG9yZ2hDaXR5Q2hhbmdlID0gbmV3IEV2ZW50RW1pdHRlcjxzdHJpbmc+KCk7XHJcbiAgQElucHV0KClcclxuICBnZXQgb3JnaENpdHkoKSB7XHJcbiAgICByZXR1cm4gdGhpcy5vcmdoQ2l0eVZhbHVlO1xyXG4gIH1cclxuICBzZXQgb3JnaENpdHkodmFsdWUpIHtcclxuICAgIHRoaXMub3JnaENpdHlWYWx1ZSA9IHZhbHVlO1xyXG4gICAgdGhpcy5vcmdoQ2l0eUNoYW5nZS5lbWl0KHZhbHVlKTtcclxuICB9XHJcblxyXG4gIEBPdXRwdXQoKSBzdGF0ZUNoYW5nZSA9IG5ldyBFdmVudEVtaXR0ZXI8Q29kZT4oKTtcclxuICBASW5wdXQoKVxyXG4gIGdldCBzdGF0ZSgpIHtcclxuICAgIHJldHVybiB0aGlzLnN0YXRlVmFsdWU7XHJcbiAgfVxyXG4gIHNldCBzdGF0ZSh2YWx1ZSkge1xyXG4gICAgdGhpcy5zdGF0ZVZhbHVlID0gdmFsdWU7XHJcbiAgICB0aGlzLnN0YXRlQ2hhbmdlLmVtaXQodmFsdWUpO1xyXG4gIH1cclxuXHJcbiAgQE91dHB1dCgpIG9yZ2haaXBDb2RlQ2hhbmdlID0gbmV3IEV2ZW50RW1pdHRlcjxzdHJpbmc+KCk7XHJcbiAgQElucHV0KClcclxuICBnZXQgb3JnaFppcENvZGUoKSB7XHJcbiAgICByZXR1cm4gdGhpcy5vcmdoWmlwQ29kZVZhbHVlO1xyXG4gIH1cclxuICBzZXQgb3JnaFppcENvZGUodmFsdWUpIHtcclxuICAgIHRoaXMub3JnaFppcENvZGVWYWx1ZSA9IHZhbHVlO1xyXG4gICAgdGhpcy5vcmdoWmlwQ29kZUNoYW5nZS5lbWl0KHZhbHVlKTtcclxuICB9XHJcblxyXG5cclxuICBAT3V0cHV0KCkgZGVmYXVsdE9yZ2hMZXZlbENoYW5nZSA9IG5ldyBFdmVudEVtaXR0ZXI8bnVtYmVyIHwgc3RyaW5nPigpO1xyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IGRlZmF1bHRPcmdoTGV2ZWwoKSB7XHJcbiAgICByZXR1cm4gdGhpcy5kZWZhdWx0T3JnaExldmVsVmFsdWU7XHJcbiAgfVxyXG4gIHNldCBkZWZhdWx0T3JnaExldmVsKHZhbHVlKSB7XHJcbiAgICB0aGlzLmRlZmF1bHRPcmdoTGV2ZWxWYWx1ZSA9IHZhbHVlO1xyXG4gICAgdGhpcy5kZWZhdWx0T3JnaExldmVsQ2hhbmdlLmVtaXQodmFsdWUpO1xyXG4gIH1cclxuXHJcblxyXG5cclxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIGNvbmZpZzogQ29uZmlndXJhdGlvbnNldHVwU2VydmljZSkge1xyXG4gICAgbGV0IHVybCA9ICcnO1xyXG4gICAgbGV0IHNlcnZlciA9ICcnO1xyXG5cclxuICAgIHNlcnZlciA9IHRoaXMuY29uZmlnLmdldFNlcnZlclxyXG4gICAgICAoU2VydmljZVJlcXVlc3QuQ09ERVNFUlZFUiwgdGhpcy5jb25maWcuY29uZmlnc2VydmljZSk7XHJcbiAgICB1cmwgPSBzZXJ2ZXIgKyAnLycgKyBiYXNlQ29kZXNQYXRoLnJlcGxhY2UoJ3tjb2RldGFibGV9JywgJ3N0YXRlcycpO1xyXG4gICAgdGhpcy5zdGF0ZUNvZGVSZXF1ZXN0LnVybCA9IHVybDtcclxuXHJcbiAgICB1cmwgPSAnJztcclxuICAgIHNlcnZlciA9IHRoaXMuY29uZmlnLmdldFNlcnZlclxyXG4gICAgICAoU2VydmljZVJlcXVlc3QuUkVTT1VSQ0VTRVJWRVIsIHRoaXMuY29uZmlnLmNvbmZpZ3NlcnZpY2UpO1xyXG5cclxuICAgIHVybCA9IHNlcnZlclxyXG4gICAgICArICcvJyArIGJhc2VHcmlkU3RhdGVQYXRoLnJlcGxhY2UoJ3tncmlkaWR9JywgJ2NvZGVsb29rdXB0ZXh0bmV3Jyk7XHJcbiAgICB0aGlzLmdyaWRTdGF0ZVJlcXVlc3QudXJsID0gdXJsO1xyXG5cclxuICAgIHVybCA9ICcnO1xyXG4gICAgc2VydmVyID0gdGhpcy5jb25maWcuZ2V0U2VydmVyXHJcbiAgICAgIChTZXJ2aWNlUmVxdWVzdC5SRVNPVVJDRVNFUlZFUiwgdGhpcy5jb25maWcuY29uZmlnc2VydmljZSk7XHJcblxyXG4gICAgdXJsID0gc2VydmVyXHJcbiAgICAgICsgJy8nICsgYmFzZVJlc291cmNlUGF0aC5yZXBsYWNlKCd7cGFnZWlkfScsICc5MTEyJyk7XHJcbiAgICB0aGlzLnJlc291cmNlUmVxdWVzdC51cmwgPSB1cmw7XHJcbiAgfVxyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICB9XHJcblxyXG4gIGNsb25ldG9OZXh0ID0gKCkgPT4ge1xyXG5cclxuICB9XHJcblxyXG4gIGNvbnRyb2xFdmVudCA9IChjb250cm9sTmFtZTogc3RyaW5nLCB2YWx1ZTogYW55KSA9PiB7XHJcbiAgICBzd2l0Y2ggKGNvbnRyb2xOYW1lLnRvTG93ZXJDYXNlKCkpIHtcclxuICAgICAgY2FzZSAnc2VhcmNoc3BlY2lmaWNicmFuY2gnOlxyXG4gICAgICAgIHRoaXMuc2VhcmNoQ2xpY2suZW1pdChTRUFSQ0hFVkVOVC5TUEVDSUZJQ0JSQU5DSCk7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGNhc2UgJ2RlZmF1bHRvcmdobGV2ZWwnOlxyXG4gICAgICAgIHRoaXMuZGVmYXVsdE9yZ2hMZXZlbCA9IHZhbHVlO1xyXG4gICAgICAgIHRoaXMuc2VhcmNoQ2xpY2suZW1pdChTRUFSQ0hFVkVOVC5ERUZBVUxUTEVWRWwpO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBkZWZhdWx0OlxyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgb3JnaExldmVsU2VhcmNoRm4gPSAodmFsdWUpID0+IHtcclxuICAgIHRoaXMub3JnaExldmVsU2VhcmNoID0gdmFsdWU7XHJcbiAgfVxyXG5cclxuICBjbG9uZVRocm91Z2hMZXZlbCA9ICgpID0+IHtcclxuXHJcbiAgfVxyXG5cclxufVxyXG4iXX0=