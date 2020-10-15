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
                template: "<div class=\"panel panel-info\" panel-class=\"panel-info\" is-open=\"isAccordianOpen\">\r\n  <div>\r\n    <div class=\"row panel-heading active\" tabindex=\"0\">\r\n      <label>{{resource?.lblorganizationhierarchy.description}}\r\n      </label>\r\n    </div>\r\n    <div class=\"row\">\r\n      <div class=\"col-md-12 ng-binding\" style=\"font-size:12px;float:left;font-weight:700;\r\n        color:#1f74ad;background-color:#f0f8ff;\">\r\n        {{resource?.lblfilterOrgHierarchy.description}}</div>\r\n    </div>\r\n    <div class=\"row\">\r\n      <div class=\"form-group col-md-3\">\r\n        <dxc-claims-label [text]=\"resource?.lblDefaultExpansion.description\"></dxc-claims-label>\r\n        <div>\r\n          <dxc-claims-dropdown labelPosition=\"after\" [value]=\"defaultOrghLevel\" [options]=\"orghLevel\"\r\n            (onChange)=\"controlEvent('defaultorghlevel', $event)\" [disabled]=\"defaultOrghLevelDisabled\">\r\n          </dxc-claims-dropdown>\r\n        </div>\r\n      </div>\r\n    </div>\r\n    <div class=\"row\">\r\n      <div class=\"col-md-12 ng-binding\" style=\"font-size:12px;float:left;font-weight:700;\r\n        color:#1f74ad;background-color:#f0f8ff;\">\r\n        {{resource?.lblSearchOrgHierarchy.description}}</div>\r\n    </div>\r\n    <div class=\"row\">\r\n      <div class=\"form-group col-md-3\">\r\n        <dxc-claims-label [text]=\"resource?.lblSearchSelectedBranch.description\"></dxc-claims-label>\r\n        <div>\r\n          <dxc-claims-checkbox labelPosition=\"after\" [(checked)]=\"searchSpecificBranch\"\r\n            (OnChange)=\"controlEvent('searchSpecificBranch', $event)\" [disabled]=\"searchSpecificBranchDisabled\">\r\n          </dxc-claims-checkbox>\r\n        </div>\r\n      </div>\r\n      <div class=\"form-group col-md-3\">\r\n        <dxc-claims-label [text]=\"resource?.lblFilterEffectiveDate.description\"></dxc-claims-label>\r\n        <div>\r\n          <dxc-claims-checkbox labelPosition=\"after\" [(checked)]=\"sChkFilter\">\r\n          </dxc-claims-checkbox>\r\n        </div>\r\n      </div>\r\n      <div class=\"form-group col-md-3\">\r\n        <dxc-claims-label [text]=\"resource?.lblSearchSpecific.description\"></dxc-claims-label>\r\n        <div>\r\n          <dxc-claims-dropdown labelPosition=\"after\" [value]=\"orghLevelSearch\"\r\n            (onChange)=\"orghLevelSearchFn($event)\" [options]=\"orghLevel\">\r\n          </dxc-claims-dropdown>\r\n        </div>\r\n      </div>\r\n    </div>\r\n    <div class=\"row\">\r\n      <div class=\"form-group col-md-3\">\r\n        <dxc-claims-label [text]=\"resource?.lblSearchString.description\"></dxc-claims-label>\r\n        <div>\r\n          <dxc-claims-textinput size=\"fillParent\" [(value)]=\"textSearch\"></dxc-claims-textinput>\r\n        </div>\r\n      </div>\r\n      <div class=\"form-group col-md-3\">\r\n        <dxc-claims-label [text]=\"resource?.lblCity.description\"></dxc-claims-label>\r\n        <div>\r\n          <dxc-claims-textinput size=\"fillParent\" [(value)]=\"orghCity\"></dxc-claims-textinput>\r\n        </div>\r\n      </div>\r\n      <div class=\"form-group col-md-3\">\r\n        <dxc-claims-label [text]=\"resource?.lblState.description\"></dxc-claims-label>\r\n        <div>\r\n          <dxc-claims-code-lookup [mode]=\"lookupModeType.GRID\" [label]=\"resource?.lblState.description\" [gridmode]=\"GridModeValues.MODAl\"\r\n            [lookuptype]=\"lookupType.SINGLE\" [(result)]=\"state\" [gridstaterequest]=\"gridStateRequest\"\r\n            [sourcerequest]=\"stateCodeRequest\" [resourcerequest]=\"resourceRequest\"></dxc-claims-code-lookup>\r\n        </div>\r\n      </div>\r\n      <div class=\"form-group col-md-3\">\r\n        <dxc-claims-label [text]=\"resource?.lblZipCode.description\"></dxc-claims-label>\r\n        <div>\r\n          <dxc-claims-textinput [(value)]=\"orghZipCode\"></dxc-claims-textinput>\r\n        </div>\r\n      </div>\r\n    </div>\r\n  </div>\r\n</div>\r\n",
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoib3JnaGxvb2t1cC1zZWFyY2guY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLWNsYWltcy1saWIvIiwic291cmNlcyI6WyJsaWIvY29tcG9uZW50cy9sb29rdXAvb3JnaGxvb2t1cC9vcmdobG9va3VwLXNlYXJjaC9vcmdobG9va3VwLXNlYXJjaC5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUseUJBQXlCLEVBQUUsTUFBTSwyREFBMkQsQ0FBQztBQUN0RyxPQUFPLEVBQUUsVUFBVSxFQUFFLE1BQU0sc0JBQXNCLENBQUM7QUFDbEQsT0FBTyxFQUFFLGFBQWEsRUFBRSxjQUFjLEVBQUUsaUJBQWlCLEVBQUUsZ0JBQWdCLEVBQUUsTUFBTSx5Q0FBeUMsQ0FBQztBQUM3SCxPQUFPLEVBQVksT0FBTyxFQUFFLE1BQU0sa0RBQWtELENBQUM7QUFDckYsT0FBTyxFQUFFLFdBQVcsRUFBRSxJQUFJLEVBQUUsUUFBUSxFQUFRLE1BQU0sb0NBQW9DLENBQUM7QUFDdkYsT0FBTyxFQUFFLFNBQVMsRUFBVSxLQUFLLEVBQUUsTUFBTSxFQUFFLFlBQVksRUFBRSxNQUFNLGVBQWUsQ0FBQzs7TUFHekUsZUFBZSxHQUFhO0lBQ2hDLEdBQUcsRUFBRSxFQUFFO0lBQ1AsVUFBVSxFQUFFLE9BQU8sQ0FBQyxHQUFHO0NBQ3hCOztNQUdLLGdCQUFnQixHQUFhO0lBQ2pDLEdBQUcsRUFBRSxhQUFhLENBQUMsT0FBTyxDQUFDLGFBQWEsRUFBRSxlQUFlLENBQUM7SUFDMUQsVUFBVSxFQUFFLE9BQU8sQ0FBQyxHQUFHO0lBQ3ZCLE1BQU0sRUFBRSxJQUFJLFVBQVUsRUFBRTtTQUNyQixHQUFHLENBQUMsUUFBUSxFQUFFLGlCQUFpQixDQUFDO1NBQ2hDLEdBQUcsQ0FBQyxPQUFPLEVBQUUsR0FBRyxDQUFDO0NBQ3JCOztNQUVLLGdCQUFnQixHQUFhO0lBQ2pDLEdBQUcsRUFBRSxFQUFFO0lBQ1AsVUFBVSxFQUFFLE9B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dURBQTBCOztJQUMxQiwwREFBNkI7O0lBQzdCLHdEQUEyQjs7SUFDM0IscURBQThDOztJQUM5QyxxREFBOEM7O0lBQzlDLG9EQUE0Qzs7SUFFNUMsZ0RBQXFCOztJQUNyQiw2Q0FBdUI7O0lBQ3ZCLGlFQUE4Qzs7SUFDOUMsNkRBQTBDOztJQUMxQyxnREFBZ0Q7O0lBRWhELDhDQUFtQjs7SUFFbkIsK0RBQW1FOztJQVduRSxxREFBeUQ7O0lBVXpELDBEQUFzRTs7SUFVdEUscURBQXdEOztJQVV4RCxtREFBc0Q7O0lBVXRELGdEQUFpRDs7SUFVakQsc0RBQXlEOztJQVd6RCwyREFBdUU7O0lBeUN2RSxnREFFQzs7SUFFRCxpREFhQzs7SUFFRCxzREFFQzs7SUFFRCxzREFFQzs7Ozs7SUF0RFcsMkNBQXlDIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgQ29uZmlndXJhdGlvbnNldHVwU2VydmljZSB9IGZyb20gJy4vLi4vLi4vLi4vLi4vc2VydmljZXMvc3RhcnR1cC9jb25maWd1cmF0aW9uc2V0dXAuc2VydmljZSc7XHJcbmltcG9ydCB7IEh0dHBQYXJhbXMgfSBmcm9tICdAYW5ndWxhci9jb21tb24vaHR0cCc7XHJcbmltcG9ydCB7IGJhc2VDb2Rlc1BhdGgsIFNlcnZpY2VSZXF1ZXN0LCBiYXNlR3JpZFN0YXRlUGF0aCwgYmFzZVJlc291cmNlUGF0aCB9IGZyb20gJy4vLi4vLi4vLi4vLi4vc2VydmljZS1yZXNvdXJjZS5jb25zdGFudCc7XHJcbmltcG9ydCB7IElSZXF1ZXN0LCBFTWV0aG9kIH0gZnJvbSAnLi8uLi8uLi8uLi8uLi9tb2RlbHMvc3RhcnR1cC9jb25maWd1cmF0aW9uLm1vZGVsJztcclxuaW1wb3J0IHsgRUxvb2t1cFR5cGUsIE1vZGUsIEdyaWRNb2RlLCBDb2RlIH0gZnJvbSAnLi8uLi8uLi8uLi8uLi9tb2RlbHMvbG9va3VwL2xvb2t1cCc7XHJcbmltcG9ydCB7IENvbXBvbmVudCwgT25Jbml0LCBJbnB1dCwgT3V0cHV0LCBFdmVudEVtaXR0ZXIgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuXHJcblxyXG5jb25zdCBSZXNvdXJjZVJlcXVlc3Q6IElSZXF1ZXN0ID0ge1xyXG4gIHVybDogJycsXHJcbiAgbWV0aG9kdHlwZTogRU1ldGhvZC5HRVRcclxufTtcclxuXHJcblxyXG5jb25zdCBHcmlkU3RhdGVSZXF1ZXN0OiBJUmVxdWVzdCA9IHtcclxuICB1cmw6IGJhc2VDb2Rlc1BhdGgucmVwbGFjZSgne2NvZGV0YWJsZX0nLCAnRE9DVU1FTlRfVFlQRScpLFxyXG4gIG1ldGhvZHR5cGU6IEVNZXRob2QuR0VULFxyXG4gIHBhcmFtczogbmV3IEh0dHBQYXJhbXMoKVxyXG4gICAgLnNldCgnZ3JpZElkJywgJ2NvZGVsb29rdXB0ZXh0MScpXHJcbiAgICAuc2V0KCdzdGFydCcsICcwJylcclxufTtcclxuXHJcbmNvbnN0IHN0YXRlQ29kZVJlcXVlc3Q6IElSZXF1ZXN0ID0ge1xyXG4gIHVybDogJycsXHJcbiAgbWV0aG9kdHlwZTogRU1ldGhvZC5HRVQsXHJcbn07XHJcblxyXG5cclxuZXhwb3J0IGVudW0gU0VBUkNIRVZFTlQge1xyXG4gIERFRkFVTFRMRVZFbCxcclxuICBTUEVDSUZJQ0JSQU5DSFxyXG59XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogJ2R4Yy1jbGFpbXMtb3JnaGxvb2t1cC1zZWFyY2gnLFxyXG4gIHRlbXBsYXRlVXJsOiAnLi9vcmdobG9va3VwLXNlYXJjaC5jb21wb25lbnQuaHRtbCcsXHJcbiAgc3R5bGVVcmxzOiBbJy4vb3JnaGxvb2t1cC1zZWFyY2guY29tcG9uZW50LnNjc3MnXVxyXG59KVxyXG5leHBvcnQgY2xhc3MgT3JnaGxvb2t1cFNlYXJjaENvbXBvbmVudCBpbXBsZW1lbnRzIE9uSW5pdCB7XHJcbiAgdGV4dFNlYXJjaFZhbHVlID0gJyc7XHJcbiAgc2VhcmNoU3BlY2lmaWNCcmFuY2hWYWx1ZSA9IGZhbHNlO1xyXG4gIHNDaGtGaWx0ZXJWYWx1ZSA9IGZhbHNlO1xyXG4gIG9yZ2hMZXZlbFNlYXJjaFZhbHVlID0gMDtcclxuICBvcmdoQ2l0eVZhbHVlID0gJyc7XHJcbiAgc3RhdGVWYWx1ZTogQ29kZSA9IHsgaWQ6IDAsIGRlc2M6ICcnLCBzaG9ydENvZGU6ICcnLCB0YWJsZTogJycgfTtcclxuICBvcmdoWmlwQ29kZVZhbHVlID0gJyc7XHJcbiAgZGVmYXVsdE9yZ2hMZXZlbFZhbHVlID0gNztcclxuICBsb29rdXBUeXBlID0gRUxvb2t1cFR5cGU7XHJcbiAgbG9va3VwTW9kZVR5cGUgPSBNb2RlO1xyXG4gIEdyaWRNb2RlVmFsdWVzID0gR3JpZE1vZGU7XHJcbiAgY2xvbmVkTmV4dERpc2FibGVkID0gdHJ1ZTtcclxuICBjbG9uZWRUaHJvdWdoRGlzYWJsZWQgPSB0cnVlO1xyXG4gIGRpc2FibGVDbG9uZVRocm91Z2ggPSB0cnVlO1xyXG4gIGdyaWRTdGF0ZVJlcXVlc3Q6IElSZXF1ZXN0ID0gR3JpZFN0YXRlUmVxdWVzdDtcclxuICBzdGF0ZUNvZGVSZXF1ZXN0OiBJUmVxdWVzdCA9IHN0YXRlQ29kZVJlcXVlc3Q7XHJcbiAgcmVzb3VyY2VSZXF1ZXN0OiBJUmVxdWVzdCA9IFJlc291cmNlUmVxdWVzdDtcclxuXHJcbiAgQElucHV0KCkgYXBpUmVzb3VyY2U7XHJcbiAgQElucHV0KCkgcmVzb3VyY2U6IGFueTtcclxuICBASW5wdXQoKSBzZWFyY2hTcGVjaWZpY0JyYW5jaERpc2FibGVkID0gZmFsc2U7XHJcbiAgQElucHV0KCkgZGVmYXVsdE9yZ2hMZXZlbERpc2FibGVkID0gZmFsc2U7XHJcbiAgQE91dHB1dCgpIHNlYXJjaENsaWNrID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcblxyXG4gIEBJbnB1dCgpIG9yZ2hMZXZlbDtcclxuXHJcbiAgQE91dHB1dCgpIHNlYXJjaFNwZWNpZmljQnJhbmNoQ2hhbmdlID0gbmV3IEV2ZW50RW1pdHRlcjxib29sZWFuPigpO1xyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IHNlYXJjaFNwZWNpZmljQnJhbmNoKCkge1xyXG4gICAgcmV0dXJuIHRoaXMuc2VhcmNoU3BlY2lmaWNCcmFuY2hWYWx1ZTtcclxuICB9XHJcbiAgc2V0IHNlYXJjaFNwZWNpZmljQnJhbmNoKHZhbHVlKSB7XHJcbiAgICB0aGlzLnNlYXJjaFNwZWNpZmljQnJhbmNoVmFsdWUgPSB2YWx1ZTtcclxuICAgIHRoaXMuc2VhcmNoU3BlY2lmaWNCcmFuY2hDaGFuZ2UuZW1pdCh2YWx1ZSk7XHJcbiAgfVxyXG5cclxuXHJcbiAgQE91dHB1dCgpIHNDaGtGaWx0ZXJDaGFuZ2UgPSBuZXcgRXZlbnRFbWl0dGVyPGJvb2xlYW4+KCk7XHJcbiAgQElucHV0KClcclxuICBnZXQgc0Noa0ZpbHRlcigpIHtcclxuICAgIHJldHVybiB0aGlzLnNDaGtGaWx0ZXJWYWx1ZTtcclxuICB9XHJcbiAgc2V0IHNDaGtGaWx0ZXIodmFsdWUpIHtcclxuICAgIHRoaXMuc0Noa0ZpbHRlclZhbHVlID0gdmFsdWU7XHJcbiAgICB0aGlzLnNDaGtGaWx0ZXJDaGFuZ2UuZW1pdCh2YWx1ZSk7XHJcbiAgfVxyXG5cclxuICBAT3V0cHV0KCkgb3JnaExldmVsU2VhcmNoQ2hhbmdlID0gbmV3IEV2ZW50RW1pdHRlcjxudW1iZXIgfCBzdHJpbmc+KCk7XHJcbiAgQElucHV0KClcclxuICBnZXQgb3JnaExldmVsU2VhcmNoKCkge1xyXG4gICAgcmV0dXJuIHRoaXMub3JnaExldmVsU2VhcmNoVmFsdWU7XHJcbiAgfVxyXG4gIHNldCBvcmdoTGV2ZWxTZWFyY2godmFsdWUpIHtcclxuICAgIHRoaXMub3JnaExldmVsU2VhcmNoVmFsdWUgPSB2YWx1ZTtcclxuICAgIHRoaXMub3JnaExldmVsU2VhcmNoQ2hhbmdlLmVtaXQodmFsdWUpO1xyXG4gIH1cclxuXHJcbiAgQE91dHB1dCgpIHRleHRTZWFyY2hDaGFuZ2UgPSBuZXcgRXZlbnRFbWl0dGVyPHN0cmluZz4oKTtcclxuICBASW5wdXQoKVxyXG4gIGdldCB0ZXh0U2VhcmNoKCkge1xyXG4gICAgcmV0dXJuIHRoaXMudGV4dFNlYXJjaFZhbHVlO1xyXG4gIH1cclxuICBzZXQgdGV4dFNlYXJjaCh2YWx1ZSkge1xyXG4gICAgdGhpcy50ZXh0U2VhcmNoVmFsdWUgPSB2YWx1ZTtcclxuICAgIHRoaXMudGV4dFNlYXJjaENoYW5nZS5lbWl0KHZhbHVlKTtcclxuICB9XHJcblxyXG4gIEBPdXRwdXQoKSBvcmdoQ2l0eUNoYW5nZSA9IG5ldyBFdmVudEVtaXR0ZXI8c3RyaW5nPigpO1xyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IG9yZ2hDaXR5KCkge1xyXG4gICAgcmV0dXJuIHRoaXMub3JnaENpdHlWYWx1ZTtcclxuICB9XHJcbiAgc2V0IG9yZ2hDaXR5KHZhbHVlKSB7XHJcbiAgICB0aGlzLm9yZ2hDaXR5VmFsdWUgPSB2YWx1ZTtcclxuICAgIHRoaXMub3JnaENpdHlDaGFuZ2UuZW1pdCh2YWx1ZSk7XHJcbiAgfVxyXG5cclxuICBAT3V0cHV0KCkgc3RhdGVDaGFuZ2UgPSBuZXcgRXZlbnRFbWl0dGVyPENvZGU+KCk7XHJcbiAgQElucHV0KClcclxuICBnZXQgc3RhdGUoKSB7XHJcbiAgICByZXR1cm4gdGhpcy5zdGF0ZVZhbHVlO1xyXG4gIH1cclxuICBzZXQgc3RhdGUodmFsdWUpIHtcclxuICAgIHRoaXMuc3RhdGVWYWx1ZSA9IHZhbHVlO1xyXG4gICAgdGhpcy5zdGF0ZUNoYW5nZS5lbWl0KHZhbHVlKTtcclxuICB9XHJcblxyXG4gIEBPdXRwdXQoKSBvcmdoWmlwQ29kZUNoYW5nZSA9IG5ldyBFdmVudEVtaXR0ZXI8c3RyaW5nPigpO1xyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IG9yZ2haaXBDb2RlKCkge1xyXG4gICAgcmV0dXJuIHRoaXMub3JnaFppcENvZGVWYWx1ZTtcclxuICB9XHJcbiAgc2V0IG9yZ2haaXBDb2RlKHZhbHVlKSB7XHJcbiAgICB0aGlzLm9yZ2haaXBDb2RlVmFsdWUgPSB2YWx1ZTtcclxuICAgIHRoaXMub3JnaFppcENvZGVDaGFuZ2UuZW1pdCh2YWx1ZSk7XHJcbiAgfVxyXG5cclxuXHJcbiAgQE91dHB1dCgpIGRlZmF1bHRPcmdoTGV2ZWxDaGFuZ2UgPSBuZXcgRXZlbnRFbWl0dGVyPG51bWJlciB8IHN0cmluZz4oKTtcclxuICBASW5wdXQoKVxyXG4gIGdldCBkZWZhdWx0T3JnaExldmVsKCkge1xyXG4gICAgcmV0dXJuIHRoaXMuZGVmYXVsdE9yZ2hMZXZlbFZhbHVlO1xyXG4gIH1cclxuICBzZXQgZGVmYXVsdE9yZ2hMZXZlbCh2YWx1ZSkge1xyXG4gICAgdGhpcy5kZWZhdWx0T3JnaExldmVsVmFsdWUgPSB2YWx1ZTtcclxuICAgIHRoaXMuZGVmYXVsdE9yZ2hMZXZlbENoYW5nZS5lbWl0KHZhbHVlKTtcclxuICB9XHJcblxyXG5cclxuXHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSBjb25maWc6IENvbmZpZ3VyYXRpb25zZXR1cFNlcnZpY2UpIHtcclxuICAgIGxldCB1cmwgPSAnJztcclxuICAgIGxldCBzZXJ2ZXIgPSAnJztcclxuXHJcbiAgICBzZXJ2ZXIgPSB0aGlzLmNvbmZpZy5nZXRTZXJ2ZXJcclxuICAgICAgKFNlcnZpY2VSZXF1ZXN0LkNPREVTRVJWRVIsIHRoaXMuY29uZmlnLmNvbmZpZ3NlcnZpY2UpO1xyXG4gICAgdXJsID0gc2VydmVyICsgJy8nICsgYmFzZUNvZGVzUGF0aC5yZXBsYWNlKCd7Y29kZXRhYmxlfScsICdzdGF0ZXMnKTtcclxuICAgIHRoaXMuc3RhdGVDb2RlUmVxdWVzdC51cmwgPSB1cmw7XHJcblxyXG4gICAgdXJsID0gJyc7XHJcbiAgICBzZXJ2ZXIgPSB0aGlzLmNvbmZpZy5nZXRTZXJ2ZXJcclxuICAgICAgKFNlcnZpY2VSZXF1ZXN0LlJFU09VUkNFU0VSVkVSLCB0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlKTtcclxuXHJcbiAgICB1cmwgPSBzZXJ2ZXJcclxuICAgICAgKyAnLycgKyBiYXNlR3JpZFN0YXRlUGF0aC5yZXBsYWNlKCd7Z3JpZGlkfScsICdjb2RlbG9va3VwdGV4dG5ldycpO1xyXG4gICAgdGhpcy5ncmlkU3RhdGVSZXF1ZXN0LnVybCA9IHVybDtcclxuXHJcbiAgICB1cmwgPSAnJztcclxuICAgIHNlcnZlciA9IHRoaXMuY29uZmlnLmdldFNlcnZlclxyXG4gICAgICAoU2VydmljZVJlcXVlc3QuUkVTT1VSQ0VTRVJWRVIsIHRoaXMuY29uZmlnLmNvbmZpZ3NlcnZpY2UpO1xyXG5cclxuICAgIHVybCA9IHNlcnZlclxyXG4gICAgICArICcvJyArIGJhc2VSZXNvdXJjZVBhdGgucmVwbGFjZSgne3BhZ2VpZH0nLCAnOTExMicpO1xyXG4gICAgdGhpcy5yZXNvdXJjZVJlcXVlc3QudXJsID0gdXJsO1xyXG4gIH1cclxuXHJcbiAgbmdPbkluaXQoKSB7XHJcbiAgfVxyXG5cclxuICBjbG9uZXRvTmV4dCA9ICgpID0+IHtcclxuXHJcbiAgfVxyXG5cclxuICBjb250cm9sRXZlbnQgPSAoY29udHJvbE5hbWU6IHN0cmluZywgdmFsdWU6IGFueSkgPT4ge1xyXG4gICAgc3dpdGNoIChjb250cm9sTmFtZS50b0xvd2VyQ2FzZSgpKSB7XHJcbiAgICAgIGNhc2UgJ3NlYXJjaHNwZWNpZmljYnJhbmNoJzpcclxuICAgICAgICB0aGlzLnNlYXJjaENsaWNrLmVtaXQoU0VBUkNIRVZFTlQuU1BFQ0lGSUNCUkFOQ0gpO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBjYXNlICdkZWZhdWx0b3JnaGxldmVsJzpcclxuICAgICAgICB0aGlzLmRlZmF1bHRPcmdoTGV2ZWwgPSB2YWx1ZTtcclxuICAgICAgICB0aGlzLm9yZ2hMZXZlbFNlYXJjaCA9IHZhbHVlO1xyXG4gICAgICAgIHRoaXMuc2VhcmNoQ2xpY2suZW1pdChTRUFSQ0hFVkVOVC5ERUZBVUxUTEVWRWwpO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBkZWZhdWx0OlxyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgb3JnaExldmVsU2VhcmNoRm4gPSAodmFsdWUpID0+IHtcclxuICAgIHRoaXMub3JnaExldmVsU2VhcmNoID0gdmFsdWU7XHJcbiAgfVxyXG5cclxuICBjbG9uZVRocm91Z2hMZXZlbCA9ICgpID0+IHtcclxuXHJcbiAgfVxyXG5cclxufVxyXG4iXX0=