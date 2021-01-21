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
        this.orghLevelSearchDisabled = false;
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
                    this.orghLevelSearch = value;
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
                selector: 'dxc-claims-orghlookup-search',
                template: "<div class=\"panel panel-info\" panel-class=\"panel-info\" is-open=\"isAccordianOpen\">\r\n  <div>\r\n    <div class=\"row panel-heading active\" tabindex=\"0\">\r\n      <label>{{resource?.lblorganizationhierarchy.description}}\r\n      </label>\r\n    </div>\r\n    <div class=\"row\">\r\n      <div class=\"col-md-12 ng-binding\" style=\"font-size:12px;float:left;font-weight:700;\r\n        color:#1f74ad;background-color:#f0f8ff;\">\r\n        {{resource?.lblfilterOrgHierarchy.description}}</div>\r\n    </div>\r\n    <div class=\"row\">\r\n      <div class=\"form-group col-md-3\">\r\n        <dxc-claims-label id=\"lbl_lblDefaultExpansion\" [text]=\"resource?.lblDefaultExpansion.description\"></dxc-claims-label>\r\n        <div>\r\n          <dxc-claims-dropdown arialabelledby=\"lbl_lblDefaultExpansion\" labelPosition=\"after\" [value]=\"defaultOrghLevel\" [options]=\"orghLevel\"\r\n            (onChange)=\"controlEvent('defaultorghlevel', $event)\" [disabled]=\"defaultOrghLevelDisabled\">\r\n          </dxc-claims-dropdown>\r\n        </div>\r\n      </div>\r\n    </div>\r\n    <div class=\"row\">\r\n      <div class=\"col-md-12 ng-binding\" style=\"font-size:12px;float:left;font-weight:700;\r\n        color:#1f74ad;background-color:#f0f8ff;\">\r\n        {{resource?.lblSearchOrgHierarchy.description}}</div>\r\n    </div>\r\n    <div class=\"row\">\r\n      <div class=\"form-group col-md-3\">\r\n        <dxc-claims-label id=\"lbl_lblSearchSelectedBranch\" [text]=\"resource?.lblSearchSelectedBranch.description\"></dxc-claims-label>\r\n        <div>\r\n          <dxc-claims-checkbox arialabelledby=\"lbl_lblSearchSelectedBranch\"  labelPosition=\"after\" [(checked)]=\"searchSpecificBranch\"\r\n            (OnChange)=\"controlEvent('searchSpecificBranch', $event)\" [disabled]=\"searchSpecificBranchDisabled\">\r\n          </dxc-claims-checkbox>\r\n        </div>\r\n      </div>\r\n      <div class=\"form-group col-md-3\">\r\n        <dxc-claims-label id=\"lbl_lblFilterEffectiveDate\" [text]=\"resource?.lblFilterEffectiveDate.description\"></dxc-claims-label>\r\n        <div>\r\n          <dxc-claims-checkbox arialabelledby=\"lbl_lblFilterEffectiveDate\" labelPosition=\"after\" [(checked)]=\"sChkFilter\">\r\n          </dxc-claims-checkbox>\r\n        </div>\r\n      </div>\r\n      <div class=\"form-group col-md-3\">\r\n        <dxc-claims-label id=\"lbl_lblSearchSpecific\" [text]=\"resource?.lblSearchSpecific.description\"></dxc-claims-label>\r\n        <div>\r\n          <dxc-claims-dropdown arialabelledby=\"lbl_lblSearchSpecific\" labelPosition=\"after\" [value]=\"orghLevelSearch\" (onChange)=\"orghLevelSearchFn($event)\"\r\n            [options]=\"orghLevel\" [disabled]=\"orghLevelSearchDisabled\">\r\n          </dxc-claims-dropdown>\r\n        </div>\r\n      </div>\r\n    </div>\r\n    <div class=\"row\">\r\n      <div class=\"form-group col-md-3\">\r\n        <dxc-claims-label id=\"lbl_lblSearchString\" [text]=\"resource?.lblSearchString.description\"></dxc-claims-label>\r\n        <div>\r\n          <dxc-claims-textinput arialabelledby=\"lbl_lblSearchString\" size=\"fillParent\" [(value)]=\"textSearch\"></dxc-claims-textinput>\r\n        </div>\r\n      </div>\r\n      <div class=\"form-group col-md-3\">\r\n        <dxc-claims-label id=\"lbl_lblCity\" [text]=\"resource?.lblCity.description\"></dxc-claims-label>\r\n        <div>\r\n          <dxc-claims-textinput arialabelledby=\"lbl_lblCity\" size=\"fillParent\" [(value)]=\"orghCity\"></dxc-claims-textinput>\r\n        </div>\r\n      </div>\r\n      <div class=\"form-group col-md-3\">\r\n        <dxc-claims-label [text]=\"resource?.lblState.description\"></dxc-claims-label>\r\n        <div>\r\n          <dxc-claims-code-lookup [mode]=\"lookupModeType.GRID\" [label]=\"resource?.lblState.description\"\r\n            [gridmode]=\"GridModeValues.MODAl\" [lookuptype]=\"lookupType.SINGLE\" [(result)]=\"state\"\r\n            [gridstaterequest]=\"gridStateRequest\" [sourcerequest]=\"stateCodeRequest\"\r\n            [resourcerequest]=\"resourceRequest\"></dxc-claims-code-lookup>\r\n        </div>\r\n      </div>\r\n      <div class=\"form-group col-md-3\">\r\n        <dxc-claims-label id=\"lbl_lblZipCode\" [text]=\"resource?.lblZipCode.description\"></dxc-claims-label>\r\n        <div>\r\n          <dxc-claims-textinput arialabelledby=\"lbl_lblZipCode\" [(value)]=\"orghZipCode\"></dxc-claims-textinput>\r\n        </div>\r\n      </div>\r\n    </div>\r\n  </div>\r\n</div>\r\n",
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
    orghLevelSearchDisabled: [{ type: Input }],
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
    OrghlookupSearchComponent.prototype.orghLevelSearchDisabled;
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoib3JnaGxvb2t1cC1zZWFyY2guY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLWNsYWltcy1saWIvIiwic291cmNlcyI6WyJsaWIvY29tcG9uZW50cy9sb29rdXAvb3JnaGxvb2t1cC9vcmdobG9va3VwLXNlYXJjaC9vcmdobG9va3VwLXNlYXJjaC5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUseUJBQXlCLEVBQUUsTUFBTSwyREFBMkQsQ0FBQztBQUN0RyxPQUFPLEVBQUUsVUFBVSxFQUFFLE1BQU0sc0JBQXNCLENBQUM7QUFDbEQsT0FBTyxFQUFFLGFBQWEsRUFBRSxjQUFjLEVBQUUsaUJBQWlCLEVBQUUsZ0JBQWdCLEVBQUUsTUFBTSx5Q0FBeUMsQ0FBQztBQUM3SCxPQUFPLEVBQVksT0FBTyxFQUFFLE1BQU0sa0RBQWtELENBQUM7QUFDckYsT0FBTyxFQUFFLFdBQVcsRUFBRSxJQUFJLEVBQUUsUUFBUSxFQUFRLE1BQU0sb0NBQW9DLENBQUM7QUFDdkYsT0FBTyxFQUFFLFNBQVMsRUFBVSxLQUFLLEVBQUUsTUFBTSxFQUFFLFlBQVksRUFBRSxNQUFNLGVBQWUsQ0FBQzs7TUFHekUsZUFBZSxHQUFhO0lBQ2hDLEdBQUcsRUFBRSxFQUFFO0lBQ1AsVUFBVSxFQUFFLE9BQU8sQ0FBQyxHQUFHO0NBQ3hCOztNQUdLLGdCQUFnQixHQUFhO0lBQ2pDLEdBQUcsRUFBRSxhQUFhLENBQUMsT0FBTyxDQUFDLGFBQWEsRUFBRSxlQUFlLENBQUM7SUFDMUQsVUFBVSxFQUFFLE9BQU8sQ0FBQyxHQUFHO0lBQ3ZCLE1BQU0sRUFBRSxJQUFJLFVBQVUsRUFBRTtTQUNyQixHQUFHLENBQUMsUUFBUSxFQUFFLGlCQUFpQixDQUFDO1NBQ2hDLEdBQUcsQ0FBQyxPQUFPLEVBQUUsR0FBRyxDQUFDO0NBQ3JCOztNQUVLLGdCQUFnQixHQUFhO0lBQ2pDLEdBQUcsRUFBRSxFQUFFO0lBQ1AsVUFBVSxFQUFFLE9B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QTBCOztJQUMxQix1REFBMEI7O0lBQzFCLDBEQUE2Qjs7SUFDN0Isd0RBQTJCOztJQUMzQixxREFBOEM7O0lBQzlDLHFEQUE4Qzs7SUFDOUMsb0RBQTRDOztJQUU1QyxnREFBcUI7O0lBQ3JCLDZDQUF1Qjs7SUFDdkIsaUVBQThDOztJQUM5Qyw2REFBMEM7O0lBQzFDLDREQUF5Qzs7SUFDekMsZ0RBQWdEOztJQUVoRCw4Q0FBbUI7O0lBRW5CLCtEQUFtRTs7SUFXbkUscURBQXlEOztJQVV6RCwwREFBc0U7O0lBVXRFLHFEQUF3RDs7SUFVeEQsbURBQXNEOztJQVV0RCxnREFBaUQ7O0lBVWpELHNEQUF5RDs7SUFXekQsMkRBQXVFOztJQXlDdkUsZ0RBRUM7O0lBRUQsaURBYUM7O0lBRUQsc0RBRUM7O0lBRUQsc0RBRUM7Ozs7O0lBdERXLDJDQUF5QyIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IENvbmZpZ3VyYXRpb25zZXR1cFNlcnZpY2UgfSBmcm9tICcuLy4uLy4uLy4uLy4uL3NlcnZpY2VzL3N0YXJ0dXAvY29uZmlndXJhdGlvbnNldHVwLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBIdHRwUGFyYW1zIH0gZnJvbSAnQGFuZ3VsYXIvY29tbW9uL2h0dHAnO1xyXG5pbXBvcnQgeyBiYXNlQ29kZXNQYXRoLCBTZXJ2aWNlUmVxdWVzdCwgYmFzZUdyaWRTdGF0ZVBhdGgsIGJhc2VSZXNvdXJjZVBhdGggfSBmcm9tICcuLy4uLy4uLy4uLy4uL3NlcnZpY2UtcmVzb3VyY2UuY29uc3RhbnQnO1xyXG5pbXBvcnQgeyBJUmVxdWVzdCwgRU1ldGhvZCB9IGZyb20gJy4vLi4vLi4vLi4vLi4vbW9kZWxzL3N0YXJ0dXAvY29uZmlndXJhdGlvbi5tb2RlbCc7XHJcbmltcG9ydCB7IEVMb29rdXBUeXBlLCBNb2RlLCBHcmlkTW9kZSwgQ29kZSB9IGZyb20gJy4vLi4vLi4vLi4vLi4vbW9kZWxzL2xvb2t1cC9sb29rdXAnO1xyXG5pbXBvcnQgeyBDb21wb25lbnQsIE9uSW5pdCwgSW5wdXQsIE91dHB1dCwgRXZlbnRFbWl0dGVyIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcblxyXG5cclxuY29uc3QgUmVzb3VyY2VSZXF1ZXN0OiBJUmVxdWVzdCA9IHtcclxuICB1cmw6ICcnLFxyXG4gIG1ldGhvZHR5cGU6IEVNZXRob2QuR0VUXHJcbn07XHJcblxyXG5cclxuY29uc3QgR3JpZFN0YXRlUmVxdWVzdDogSVJlcXVlc3QgPSB7XHJcbiAgdXJsOiBiYXNlQ29kZXNQYXRoLnJlcGxhY2UoJ3tjb2RldGFibGV9JywgJ0RPQ1VNRU5UX1RZUEUnKSxcclxuICBtZXRob2R0eXBlOiBFTWV0aG9kLkdFVCxcclxuICBwYXJhbXM6IG5ldyBIdHRwUGFyYW1zKClcclxuICAgIC5zZXQoJ2dyaWRJZCcsICdjb2RlbG9va3VwdGV4dDEnKVxyXG4gICAgLnNldCgnc3RhcnQnLCAnMCcpXHJcbn07XHJcblxyXG5jb25zdCBzdGF0ZUNvZGVSZXF1ZXN0OiBJUmVxdWVzdCA9IHtcclxuICB1cmw6ICcnLFxyXG4gIG1ldGhvZHR5cGU6IEVNZXRob2QuR0VULFxyXG59O1xyXG5cclxuXHJcbmV4cG9ydCBlbnVtIFNFQVJDSEVWRU5UIHtcclxuICBERUZBVUxUTEVWRWwsXHJcbiAgU1BFQ0lGSUNCUkFOQ0hcclxufVxyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6ICdkeGMtY2xhaW1zLW9yZ2hsb29rdXAtc2VhcmNoJyxcclxuICB0ZW1wbGF0ZVVybDogJy4vb3JnaGxvb2t1cC1zZWFyY2guY29tcG9uZW50Lmh0bWwnLFxyXG4gIHN0eWxlVXJsczogWycuL29yZ2hsb29rdXAtc2VhcmNoLmNvbXBvbmVudC5zY3NzJ11cclxufSlcclxuZXhwb3J0IGNsYXNzIE9yZ2hsb29rdXBTZWFyY2hDb21wb25lbnQgaW1wbGVtZW50cyBPbkluaXQge1xyXG4gIHRleHRTZWFyY2hWYWx1ZSA9ICcnO1xyXG4gIHNlYXJjaFNwZWNpZmljQnJhbmNoVmFsdWUgPSBmYWxzZTtcclxuICBzQ2hrRmlsdGVyVmFsdWUgPSBmYWxzZTtcclxuICBvcmdoTGV2ZWxTZWFyY2hWYWx1ZSA9IDA7XHJcbiAgb3JnaENpdHlWYWx1ZSA9ICcnO1xyXG4gIHN0YXRlVmFsdWU6IENvZGUgPSB7IGlkOiAwLCBkZXNjOiAnJywgc2hvcnRDb2RlOiAnJywgdGFibGU6ICcnIH07XHJcbiAgb3JnaFppcENvZGVWYWx1ZSA9ICcnO1xyXG4gIGRlZmF1bHRPcmdoTGV2ZWxWYWx1ZTtcclxuICBsb29rdXBUeXBlID0gRUxvb2t1cFR5cGU7XHJcbiAgbG9va3VwTW9kZVR5cGUgPSBNb2RlO1xyXG4gIEdyaWRNb2RlVmFsdWVzID0gR3JpZE1vZGU7XHJcbiAgY2xvbmVkTmV4dERpc2FibGVkID0gdHJ1ZTtcclxuICBjbG9uZWRUaHJvdWdoRGlzYWJsZWQgPSB0cnVlO1xyXG4gIGRpc2FibGVDbG9uZVRocm91Z2ggPSB0cnVlO1xyXG4gIGdyaWRTdGF0ZVJlcXVlc3Q6IElSZXF1ZXN0ID0gR3JpZFN0YXRlUmVxdWVzdDtcclxuICBzdGF0ZUNvZGVSZXF1ZXN0OiBJUmVxdWVzdCA9IHN0YXRlQ29kZVJlcXVlc3Q7XHJcbiAgcmVzb3VyY2VSZXF1ZXN0OiBJUmVxdWVzdCA9IFJlc291cmNlUmVxdWVzdDtcclxuXHJcbiAgQElucHV0KCkgYXBpUmVzb3VyY2U7XHJcbiAgQElucHV0KCkgcmVzb3VyY2U6IGFueTtcclxuICBASW5wdXQoKSBzZWFyY2hTcGVjaWZpY0JyYW5jaERpc2FibGVkID0gZmFsc2U7XHJcbiAgQElucHV0KCkgZGVmYXVsdE9yZ2hMZXZlbERpc2FibGVkID0gZmFsc2U7XHJcbiAgQElucHV0KCkgb3JnaExldmVsU2VhcmNoRGlzYWJsZWQgPSBmYWxzZTtcclxuICBAT3V0cHV0KCkgc2VhcmNoQ2xpY2sgPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuXHJcbiAgQElucHV0KCkgb3JnaExldmVsO1xyXG5cclxuICBAT3V0cHV0KCkgc2VhcmNoU3BlY2lmaWNCcmFuY2hDaGFuZ2UgPSBuZXcgRXZlbnRFbWl0dGVyPGJvb2xlYW4+KCk7XHJcbiAgQElucHV0KClcclxuICBnZXQgc2VhcmNoU3BlY2lmaWNCcmFuY2goKSB7XHJcbiAgICByZXR1cm4gdGhpcy5zZWFyY2hTcGVjaWZpY0JyYW5jaFZhbHVlO1xyXG4gIH1cclxuICBzZXQgc2VhcmNoU3BlY2lmaWNCcmFuY2godmFsdWUpIHtcclxuICAgIHRoaXMuc2VhcmNoU3BlY2lmaWNCcmFuY2hWYWx1ZSA9IHZhbHVlO1xyXG4gICAgdGhpcy5zZWFyY2hTcGVjaWZpY0JyYW5jaENoYW5nZS5lbWl0KHZhbHVlKTtcclxuICB9XHJcblxyXG5cclxuICBAT3V0cHV0KCkgc0Noa0ZpbHRlckNoYW5nZSA9IG5ldyBFdmVudEVtaXR0ZXI8Ym9vbGVhbj4oKTtcclxuICBASW5wdXQoKVxyXG4gIGdldCBzQ2hrRmlsdGVyKCkge1xyXG4gICAgcmV0dXJuIHRoaXMuc0Noa0ZpbHRlclZhbHVlO1xyXG4gIH1cclxuICBzZXQgc0Noa0ZpbHRlcih2YWx1ZSkge1xyXG4gICAgdGhpcy5zQ2hrRmlsdGVyVmFsdWUgPSB2YWx1ZTtcclxuICAgIHRoaXMuc0Noa0ZpbHRlckNoYW5nZS5lbWl0KHZhbHVlKTtcclxuICB9XHJcblxyXG4gIEBPdXRwdXQoKSBvcmdoTGV2ZWxTZWFyY2hDaGFuZ2UgPSBuZXcgRXZlbnRFbWl0dGVyPG51bWJlciB8IHN0cmluZz4oKTtcclxuICBASW5wdXQoKVxyXG4gIGdldCBvcmdoTGV2ZWxTZWFyY2goKSB7XHJcbiAgICByZXR1cm4gdGhpcy5vcmdoTGV2ZWxTZWFyY2hWYWx1ZTtcclxuICB9XHJcbiAgc2V0IG9yZ2hMZXZlbFNlYXJjaCh2YWx1ZSkge1xyXG4gICAgdGhpcy5vcmdoTGV2ZWxTZWFyY2hWYWx1ZSA9IHZhbHVlO1xyXG4gICAgdGhpcy5vcmdoTGV2ZWxTZWFyY2hDaGFuZ2UuZW1pdCh2YWx1ZSk7XHJcbiAgfVxyXG5cclxuICBAT3V0cHV0KCkgdGV4dFNlYXJjaENoYW5nZSA9IG5ldyBFdmVudEVtaXR0ZXI8c3RyaW5nPigpO1xyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IHRleHRTZWFyY2goKSB7XHJcbiAgICByZXR1cm4gdGhpcy50ZXh0U2VhcmNoVmFsdWU7XHJcbiAgfVxyXG4gIHNldCB0ZXh0U2VhcmNoKHZhbHVlKSB7XHJcbiAgICB0aGlzLnRleHRTZWFyY2hWYWx1ZSA9IHZhbHVlO1xyXG4gICAgdGhpcy50ZXh0U2VhcmNoQ2hhbmdlLmVtaXQodmFsdWUpO1xyXG4gIH1cclxuXHJcbiAgQE91dHB1dCgpIG9yZ2hDaXR5Q2hhbmdlID0gbmV3IEV2ZW50RW1pdHRlcjxzdHJpbmc+KCk7XHJcbiAgQElucHV0KClcclxuICBnZXQgb3JnaENpdHkoKSB7XHJcbiAgICByZXR1cm4gdGhpcy5vcmdoQ2l0eVZhbHVlO1xyXG4gIH1cclxuICBzZXQgb3JnaENpdHkodmFsdWUpIHtcclxuICAgIHRoaXMub3JnaENpdHlWYWx1ZSA9IHZhbHVlO1xyXG4gICAgdGhpcy5vcmdoQ2l0eUNoYW5nZS5lbWl0KHZhbHVlKTtcclxuICB9XHJcblxyXG4gIEBPdXRwdXQoKSBzdGF0ZUNoYW5nZSA9IG5ldyBFdmVudEVtaXR0ZXI8Q29kZT4oKTtcclxuICBASW5wdXQoKVxyXG4gIGdldCBzdGF0ZSgpIHtcclxuICAgIHJldHVybiB0aGlzLnN0YXRlVmFsdWU7XHJcbiAgfVxyXG4gIHNldCBzdGF0ZSh2YWx1ZSkge1xyXG4gICAgdGhpcy5zdGF0ZVZhbHVlID0gdmFsdWU7XHJcbiAgICB0aGlzLnN0YXRlQ2hhbmdlLmVtaXQodmFsdWUpO1xyXG4gIH1cclxuXHJcbiAgQE91dHB1dCgpIG9yZ2haaXBDb2RlQ2hhbmdlID0gbmV3IEV2ZW50RW1pdHRlcjxzdHJpbmc+KCk7XHJcbiAgQElucHV0KClcclxuICBnZXQgb3JnaFppcENvZGUoKSB7XHJcbiAgICByZXR1cm4gdGhpcy5vcmdoWmlwQ29kZVZhbHVlO1xyXG4gIH1cclxuICBzZXQgb3JnaFppcENvZGUodmFsdWUpIHtcclxuICAgIHRoaXMub3JnaFppcENvZGVWYWx1ZSA9IHZhbHVlO1xyXG4gICAgdGhpcy5vcmdoWmlwQ29kZUNoYW5nZS5lbWl0KHZhbHVlKTtcclxuICB9XHJcblxyXG5cclxuICBAT3V0cHV0KCkgZGVmYXVsdE9yZ2hMZXZlbENoYW5nZSA9IG5ldyBFdmVudEVtaXR0ZXI8bnVtYmVyIHwgc3RyaW5nPigpO1xyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IGRlZmF1bHRPcmdoTGV2ZWwoKSB7XHJcbiAgICByZXR1cm4gdGhpcy5kZWZhdWx0T3JnaExldmVsVmFsdWU7XHJcbiAgfVxyXG4gIHNldCBkZWZhdWx0T3JnaExldmVsKHZhbHVlKSB7XHJcbiAgICB0aGlzLmRlZmF1bHRPcmdoTGV2ZWxWYWx1ZSA9IHZhbHVlO1xyXG4gICAgdGhpcy5kZWZhdWx0T3JnaExldmVsQ2hhbmdlLmVtaXQodmFsdWUpO1xyXG4gIH1cclxuXHJcblxyXG5cclxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIGNvbmZpZzogQ29uZmlndXJhdGlvbnNldHVwU2VydmljZSkge1xyXG4gICAgbGV0IHVybCA9ICcnO1xyXG4gICAgbGV0IHNlcnZlciA9ICcnO1xyXG5cclxuICAgIHNlcnZlciA9IHRoaXMuY29uZmlnLmdldFNlcnZlclxyXG4gICAgICAoU2VydmljZVJlcXVlc3QuQ09ERVNFUlZFUiwgdGhpcy5jb25maWcuY29uZmlnc2VydmljZSk7XHJcbiAgICB1cmwgPSBzZXJ2ZXIgKyAnLycgKyBiYXNlQ29kZXNQYXRoLnJlcGxhY2UoJ3tjb2RldGFibGV9JywgJ3N0YXRlcycpO1xyXG4gICAgdGhpcy5zdGF0ZUNvZGVSZXF1ZXN0LnVybCA9IHVybDtcclxuXHJcbiAgICB1cmwgPSAnJztcclxuICAgIHNlcnZlciA9IHRoaXMuY29uZmlnLmdldFNlcnZlclxyXG4gICAgICAoU2VydmljZVJlcXVlc3QuUkVTT1VSQ0VTRVJWRVIsIHRoaXMuY29uZmlnLmNvbmZpZ3NlcnZpY2UpO1xyXG5cclxuICAgIHVybCA9IHNlcnZlclxyXG4gICAgICArICcvJyArIGJhc2VHcmlkU3RhdGVQYXRoLnJlcGxhY2UoJ3tncmlkaWR9JywgJ2NvZGVsb29rdXB0ZXh0bmV3Jyk7XHJcbiAgICB0aGlzLmdyaWRTdGF0ZVJlcXVlc3QudXJsID0gdXJsO1xyXG5cclxuICAgIHVybCA9ICcnO1xyXG4gICAgc2VydmVyID0gdGhpcy5jb25maWcuZ2V0U2VydmVyXHJcbiAgICAgIChTZXJ2aWNlUmVxdWVzdC5SRVNPVVJDRVNFUlZFUiwgdGhpcy5jb25maWcuY29uZmlnc2VydmljZSk7XHJcblxyXG4gICAgdXJsID0gc2VydmVyXHJcbiAgICAgICsgJy8nICsgYmFzZVJlc291cmNlUGF0aC5yZXBsYWNlKCd7cGFnZWlkfScsICc5MTEyJyk7XHJcbiAgICB0aGlzLnJlc291cmNlUmVxdWVzdC51cmwgPSB1cmw7XHJcbiAgfVxyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICB9XHJcblxyXG4gIGNsb25ldG9OZXh0ID0gKCkgPT4ge1xyXG5cclxuICB9XHJcblxyXG4gIGNvbnRyb2xFdmVudCA9IChjb250cm9sTmFtZTogc3RyaW5nLCB2YWx1ZTogYW55KSA9PiB7XHJcbiAgICBzd2l0Y2ggKGNvbnRyb2xOYW1lLnRvTG93ZXJDYXNlKCkpIHtcclxuICAgICAgY2FzZSAnc2VhcmNoc3BlY2lmaWNicmFuY2gnOlxyXG4gICAgICAgIHRoaXMuc2VhcmNoQ2xpY2suZW1pdChTRUFSQ0hFVkVOVC5TUEVDSUZJQ0JSQU5DSCk7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGNhc2UgJ2RlZmF1bHRvcmdobGV2ZWwnOlxyXG4gICAgICAgIHRoaXMuZGVmYXVsdE9yZ2hMZXZlbCA9IHZhbHVlO1xyXG4gICAgICAgIHRoaXMub3JnaExldmVsU2VhcmNoID0gdmFsdWU7XHJcbiAgICAgICAgdGhpcy5zZWFyY2hDbGljay5lbWl0KFNFQVJDSEVWRU5ULkRFRkFVTFRMRVZFbCk7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGRlZmF1bHQ6XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBvcmdoTGV2ZWxTZWFyY2hGbiA9ICh2YWx1ZSkgPT4ge1xyXG4gICAgdGhpcy5vcmdoTGV2ZWxTZWFyY2ggPSB2YWx1ZTtcclxuICB9XHJcblxyXG4gIGNsb25lVGhyb3VnaExldmVsID0gKCkgPT4ge1xyXG5cclxuICB9XHJcblxyXG59XHJcbiJdfQ==