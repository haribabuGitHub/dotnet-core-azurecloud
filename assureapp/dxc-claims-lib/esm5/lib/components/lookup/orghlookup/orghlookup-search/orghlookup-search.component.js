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
var ResourceRequest = {
    url: '',
    methodtype: EMethod.GET
};
/** @type {?} */
var GridStateRequest = {
    url: baseCodesPath.replace('{codetable}', 'DOCUMENT_TYPE'),
    methodtype: EMethod.GET,
    params: new HttpParams()
        .set('gridId', 'codelookuptext1')
        .set('start', '0')
};
/** @type {?} */
var stateCodeRequest = {
    url: '',
    methodtype: EMethod.GET,
};
/** @enum {number} */
var SEARCHEVENT = {
    DEFAULTLEVEl: 0,
    SPECIFICBRANCH: 1,
};
export { SEARCHEVENT };
SEARCHEVENT[SEARCHEVENT.DEFAULTLEVEl] = 'DEFAULTLEVEl';
SEARCHEVENT[SEARCHEVENT.SPECIFICBRANCH] = 'SPECIFICBRANCH';
var OrghlookupSearchComponent = /** @class */ (function () {
    function OrghlookupSearchComponent(config) {
        var _this = this;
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
        function () {
        });
        this.controlEvent = (/**
         * @param {?} controlName
         * @param {?} value
         * @return {?}
         */
        function (controlName, value) {
            switch (controlName.toLowerCase()) {
                case 'searchspecificbranch':
                    _this.searchClick.emit(SEARCHEVENT.SPECIFICBRANCH);
                    break;
                case 'defaultorghlevel':
                    _this.defaultOrghLevel = value;
                    _this.orghLevelSearch = value;
                    _this.searchClick.emit(SEARCHEVENT.DEFAULTLEVEl);
                    break;
                default:
                    break;
            }
        });
        this.orghLevelSearchFn = (/**
         * @param {?} value
         * @return {?}
         */
        function (value) {
            _this.orghLevelSearch = value;
        });
        this.cloneThroughLevel = (/**
         * @return {?}
         */
        function () {
        });
        /** @type {?} */
        var url = '';
        /** @type {?} */
        var server = '';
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
    Object.defineProperty(OrghlookupSearchComponent.prototype, "searchSpecificBranch", {
        get: /**
         * @return {?}
         */
        function () {
            return this.searchSpecificBranchValue;
        },
        set: /**
         * @param {?} value
         * @return {?}
         */
        function (value) {
            this.searchSpecificBranchValue = value;
            this.searchSpecificBranchChange.emit(value);
        },
        enumerable: true,
        configurable: true
    });
    Object.defineProperty(OrghlookupSearchComponent.prototype, "sChkFilter", {
        get: /**
         * @return {?}
         */
        function () {
            return this.sChkFilterValue;
        },
        set: /**
         * @param {?} value
         * @return {?}
         */
        function (value) {
            this.sChkFilterValue = value;
            this.sChkFilterChange.emit(value);
        },
        enumerable: true,
        configurable: true
    });
    Object.defineProperty(OrghlookupSearchComponent.prototype, "orghLevelSearch", {
        get: /**
         * @return {?}
         */
        function () {
            return this.orghLevelSearchValue;
        },
        set: /**
         * @param {?} value
         * @return {?}
         */
        function (value) {
            this.orghLevelSearchValue = value;
            this.orghLevelSearchChange.emit(value);
        },
        enumerable: true,
        configurable: true
    });
    Object.defineProperty(OrghlookupSearchComponent.prototype, "textSearch", {
        get: /**
         * @return {?}
         */
        function () {
            return this.textSearchValue;
        },
        set: /**
         * @param {?} value
         * @return {?}
         */
        function (value) {
            this.textSearchValue = value;
            this.textSearchChange.emit(value);
        },
        enumerable: true,
        configurable: true
    });
    Object.defineProperty(OrghlookupSearchComponent.prototype, "orghCity", {
        get: /**
         * @return {?}
         */
        function () {
            return this.orghCityValue;
        },
        set: /**
         * @param {?} value
         * @return {?}
         */
        function (value) {
            this.orghCityValue = value;
            this.orghCityChange.emit(value);
        },
        enumerable: true,
        configurable: true
    });
    Object.defineProperty(OrghlookupSearchComponent.prototype, "state", {
        get: /**
         * @return {?}
         */
        function () {
            return this.stateValue;
        },
        set: /**
         * @param {?} value
         * @return {?}
         */
        function (value) {
            this.stateValue = value;
            this.stateChange.emit(value);
        },
        enumerable: true,
        configurable: true
    });
    Object.defineProperty(OrghlookupSearchComponent.prototype, "orghZipCode", {
        get: /**
         * @return {?}
         */
        function () {
            return this.orghZipCodeValue;
        },
        set: /**
         * @param {?} value
         * @return {?}
         */
        function (value) {
            this.orghZipCodeValue = value;
            this.orghZipCodeChange.emit(value);
        },
        enumerable: true,
        configurable: true
    });
    Object.defineProperty(OrghlookupSearchComponent.prototype, "defaultOrghLevel", {
        get: /**
         * @return {?}
         */
        function () {
            return this.defaultOrghLevelValue;
        },
        set: /**
         * @param {?} value
         * @return {?}
         */
        function (value) {
            this.defaultOrghLevelValue = value;
            this.defaultOrghLevelChange.emit(value);
        },
        enumerable: true,
        configurable: true
    });
    /**
     * @return {?}
     */
    OrghlookupSearchComponent.prototype.ngOnInit = /**
     * @return {?}
     */
    function () {
    };
    OrghlookupSearchComponent.decorators = [
        { type: Component, args: [{
                    selector: 'dxc-claims-orghlookup-search',
                    template: "<div class=\"panel panel-info\" panel-class=\"panel-info\" is-open=\"isAccordianOpen\">\r\n  <div>\r\n    <div class=\"row panel-heading active\" tabindex=\"0\">\r\n      <label>{{resource?.lblorganizationhierarchy}}\r\n      </label>\r\n    </div>\r\n    <div class=\"row\">\r\n      <div class=\"col-md-12 ng-binding\" style=\"font-size:12px;float:left;font-weight:700;\r\n        color:#1f74ad;background-color:#f0f8ff;\">\r\n        {{resource?.lblfilterOrgHierarchy}}</div>\r\n    </div>\r\n    <div class=\"row\">\r\n      <div class=\"form-group col-md-3\">\r\n        <dxc-claims-label [text]=\"resource?.lblDefaultExpansion\"></dxc-claims-label>\r\n        <div>\r\n          <dxc-claims-dropdown labelPosition=\"after\" [value]=\"defaultOrghLevel\" [options]=\"orghLevel\"\r\n            (onChange)=\"controlEvent('defaultorghlevel', $event)\" [disabled]=\"defaultOrghLevelDisabled\">\r\n          </dxc-claims-dropdown>\r\n        </div>\r\n      </div>\r\n    </div>\r\n    <div class=\"row\">\r\n      <div class=\"col-md-12 ng-binding\" style=\"font-size:12px;float:left;font-weight:700;\r\n        color:#1f74ad;background-color:#f0f8ff;\">\r\n        {{resource?.lblSearchOrgHierarchy}}</div>\r\n    </div>\r\n    <div class=\"row\">\r\n      <div class=\"form-group col-md-3\">\r\n        <dxc-claims-label [text]=\"resource?.lblSearchSelectedBranch\"></dxc-claims-label>\r\n        <div>\r\n          <dxc-claims-checkbox labelPosition=\"after\" [(checked)]=\"searchSpecificBranch\"\r\n            (OnChange)=\"controlEvent('searchSpecificBranch', $event)\" [disabled]=\"searchSpecificBranchDisabled\">\r\n          </dxc-claims-checkbox>\r\n        </div>\r\n      </div>\r\n      <div class=\"form-group col-md-3\">\r\n        <dxc-claims-label [text]=\"resource?.lblFilterEffectiveDate\"></dxc-claims-label>\r\n        <div>\r\n          <dxc-claims-checkbox labelPosition=\"after\" [(checked)]=\"sChkFilter\">\r\n          </dxc-claims-checkbox>\r\n        </div>\r\n      </div>\r\n      <div class=\"form-group col-md-3\">\r\n        <dxc-claims-label [text]=\"resource?.lblSearchSpecific\"></dxc-claims-label>\r\n        <div>\r\n          <dxc-claims-dropdown labelPosition=\"after\" [value]=\"orghLevelSearch\"\r\n            (onChange)=\"orghLevelSearchFn($event)\" [options]=\"orghLevel\">\r\n          </dxc-claims-dropdown>\r\n        </div>\r\n      </div>\r\n    </div>\r\n    <div class=\"row\">\r\n      <div class=\"form-group col-md-3\">\r\n        <dxc-claims-label [text]=\"resource?.lblSearchString\"></dxc-claims-label>\r\n        <div>\r\n          <dxc-claims-textinput size=\"fillParent\" [(value)]=\"textSearch\"></dxc-claims-textinput>\r\n        </div>\r\n      </div>\r\n      <div class=\"form-group col-md-3\">\r\n        <dxc-claims-label [text]=\"resource?.lblCity\"></dxc-claims-label>\r\n        <div>\r\n          <dxc-claims-textinput size=\"fillParent\" [(value)]=\"orghCity\"></dxc-claims-textinput>\r\n        </div>\r\n      </div>\r\n      <div class=\"form-group col-md-3\">\r\n        <dxc-claims-label [text]=\"resource?.lblState\"></dxc-claims-label>\r\n        <div>\r\n          <dxc-claims-code-lookup [mode]=\"lookupModeType.GRID\" [label]=\"resource?.lblState\" [gridmode]=\"GridModeValues.MODAl\"\r\n            [lookuptype]=\"lookupType.SINGLE\" [(result)]=\"state\" [gridstaterequest]=\"gridStateRequest\"\r\n            [sourcerequest]=\"stateCodeRequest\" [resourcerequest]=\"resourceRequest\"></dxc-claims-code-lookup>\r\n        </div>\r\n      </div>\r\n      <div class=\"form-group col-md-3\">\r\n        <dxc-claims-label [text]=\"resource?.lblZipCode\"></dxc-claims-label>\r\n        <div>\r\n          <dxc-claims-textinput [(value)]=\"orghZipCode\"></dxc-claims-textinput>\r\n        </div>\r\n      </div>\r\n    </div>\r\n  </div>\r\n</div>\r\n",
                    styles: [""]
                }] }
    ];
    /** @nocollapse */
    OrghlookupSearchComponent.ctorParameters = function () { return [
        { type: ConfigurationsetupService }
    ]; };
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
    return OrghlookupSearchComponent;
}());
export { OrghlookupSearchComponent };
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoib3JnaGxvb2t1cC1zZWFyY2guY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLWNsYWltcy1saWIvIiwic291cmNlcyI6WyJsaWIvY29tcG9uZW50cy9sb29rdXAvb3JnaGxvb2t1cC9vcmdobG9va3VwLXNlYXJjaC9vcmdobG9va3VwLXNlYXJjaC5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUseUJBQXlCLEVBQUUsTUFBTSwyREFBMkQsQ0FBQztBQUN0RyxPQUFPLEVBQUUsVUFBVSxFQUFFLE1BQU0sc0JBQXNCLENBQUM7QUFDbEQsT0FBTyxFQUFFLGFBQWEsRUFBRSxjQUFjLEVBQUUsaUJBQWlCLEVBQUUsZ0JBQWdCLEVBQUUsTUFBTSx5Q0FBeUMsQ0FBQztBQUM3SCxPQUFPLEVBQVksT0FBTyxFQUFFLE1BQU0sa0RBQWtELENBQUM7QUFDckYsT0FBTyxFQUFFLFdBQVcsRUFBRSxJQUFJLEVBQUUsUUFBUSxFQUFRLE1BQU0sb0NBQW9DLENBQUM7QUFDdkYsT0FBTyxFQUFFLFNBQVMsRUFBVSxLQUFLLEVBQUUsTUFBTSxFQUFFLFlBQVksRUFBRSxNQUFNLGVBQWUsQ0FBQzs7SUFHekUsZUFBZSxHQUFhO0lBQ2hDLEdBQUcsRUFBRSxFQUFFO0lBQ1AsVUFBVSxFQUFFLE9BQU8sQ0FBQyxHQUFHO0NBQ3hCOztJQUdLLGdCQUFnQixHQUFhO0lBQ2pDLEdBQUcsRUFBRSxhQUFhLENBQUMsT0FBTyxDQUFDLGFBQWEsRUFBRSxlQUFlLENBQUM7SUFDMUQsVUFBVSxFQUFFLE9BQU8sQ0FBQyxHQUFHO0lBQ3ZCLE1BQU0sRUFBRSxJQUFJLFVBQVUsRUFBRTtTQUNyQixHQUFHLENBQUMsUUFBUSxFQUFFLGlCQUFpQixDQUFDO1NBQ2hDLEdBQUcsQ0FBQyxPQUFPLEVBQUUsR0FBRyxDQUFDO0NBQ3JCOztJQUVLLGdCQUFnQixHQUFhO0lBQ2pDLEdBQUcsRUFBRSxFQUFFO0lBQ1AsVUFBVSxFQUFFLE9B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O0lBQ3pCLG1EQUFzQjs7SUFDdEIsbURBQTBCOztJQUMxQix1REFBMEI7O0lBQzFCLDBEQUE2Qjs7SUFDN0Isd0RBQTJCOztJQUMzQixxREFBOEM7O0lBQzlDLHFEQUE4Qzs7SUFDOUMsb0RBQTRDOztJQUU1QyxnREFBcUI7O0lBQ3JCLDZDQUE2Qzs7SUFDN0MsaUVBQThDOztJQUM5Qyw2REFBMEM7O0lBQzFDLGdEQUFnRDs7SUFFaEQsOENBQW1COztJQUVuQiwrREFBbUU7O0lBV25FLHFEQUF5RDs7SUFVekQsMERBQXNFOztJQVV0RSxxREFBd0Q7O0lBVXhELG1EQUFzRDs7SUFVdEQsZ0RBQWlEOztJQVVqRCxzREFBeUQ7O0lBV3pELDJEQUF1RTs7SUF5Q3ZFLGdEQUVDOztJQUVELGlEQWFDOztJQUVELHNEQUVDOztJQUVELHNEQUVDOzs7OztJQXREVywyQ0FBeUMiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBDb25maWd1cmF0aW9uc2V0dXBTZXJ2aWNlIH0gZnJvbSAnLi8uLi8uLi8uLi8uLi9zZXJ2aWNlcy9zdGFydHVwL2NvbmZpZ3VyYXRpb25zZXR1cC5zZXJ2aWNlJztcclxuaW1wb3J0IHsgSHR0cFBhcmFtcyB9IGZyb20gJ0Bhbmd1bGFyL2NvbW1vbi9odHRwJztcclxuaW1wb3J0IHsgYmFzZUNvZGVzUGF0aCwgU2VydmljZVJlcXVlc3QsIGJhc2VHcmlkU3RhdGVQYXRoLCBiYXNlUmVzb3VyY2VQYXRoIH0gZnJvbSAnLi8uLi8uLi8uLi8uLi9zZXJ2aWNlLXJlc291cmNlLmNvbnN0YW50JztcclxuaW1wb3J0IHsgSVJlcXVlc3QsIEVNZXRob2QgfSBmcm9tICcuLy4uLy4uLy4uLy4uL21vZGVscy9zdGFydHVwL2NvbmZpZ3VyYXRpb24ubW9kZWwnO1xyXG5pbXBvcnQgeyBFTG9va3VwVHlwZSwgTW9kZSwgR3JpZE1vZGUsIENvZGUgfSBmcm9tICcuLy4uLy4uLy4uLy4uL21vZGVscy9sb29rdXAvbG9va3VwJztcclxuaW1wb3J0IHsgQ29tcG9uZW50LCBPbkluaXQsIElucHV0LCBPdXRwdXQsIEV2ZW50RW1pdHRlciB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5cclxuXHJcbmNvbnN0IFJlc291cmNlUmVxdWVzdDogSVJlcXVlc3QgPSB7XHJcbiAgdXJsOiAnJyxcclxuICBtZXRob2R0eXBlOiBFTWV0aG9kLkdFVFxyXG59O1xyXG5cclxuXHJcbmNvbnN0IEdyaWRTdGF0ZVJlcXVlc3Q6IElSZXF1ZXN0ID0ge1xyXG4gIHVybDogYmFzZUNvZGVzUGF0aC5yZXBsYWNlKCd7Y29kZXRhYmxlfScsICdET0NVTUVOVF9UWVBFJyksXHJcbiAgbWV0aG9kdHlwZTogRU1ldGhvZC5HRVQsXHJcbiAgcGFyYW1zOiBuZXcgSHR0cFBhcmFtcygpXHJcbiAgICAuc2V0KCdncmlkSWQnLCAnY29kZWxvb2t1cHRleHQxJylcclxuICAgIC5zZXQoJ3N0YXJ0JywgJzAnKVxyXG59O1xyXG5cclxuY29uc3Qgc3RhdGVDb2RlUmVxdWVzdDogSVJlcXVlc3QgPSB7XHJcbiAgdXJsOiAnJyxcclxuICBtZXRob2R0eXBlOiBFTWV0aG9kLkdFVCxcclxufTtcclxuXHJcblxyXG5leHBvcnQgZW51bSBTRUFSQ0hFVkVOVCB7XHJcbiAgREVGQVVMVExFVkVsLFxyXG4gIFNQRUNJRklDQlJBTkNIXHJcbn1cclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiAnZHhjLWNsYWltcy1vcmdobG9va3VwLXNlYXJjaCcsXHJcbiAgdGVtcGxhdGVVcmw6ICcuL29yZ2hsb29rdXAtc2VhcmNoLmNvbXBvbmVudC5odG1sJyxcclxuICBzdHlsZVVybHM6IFsnLi9vcmdobG9va3VwLXNlYXJjaC5jb21wb25lbnQuc2NzcyddXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBPcmdobG9va3VwU2VhcmNoQ29tcG9uZW50IGltcGxlbWVudHMgT25Jbml0IHtcclxuICB0ZXh0U2VhcmNoVmFsdWUgPSAnJztcclxuICBzZWFyY2hTcGVjaWZpY0JyYW5jaFZhbHVlID0gZmFsc2U7XHJcbiAgc0Noa0ZpbHRlclZhbHVlID0gZmFsc2U7XHJcbiAgb3JnaExldmVsU2VhcmNoVmFsdWUgPSAwO1xyXG4gIG9yZ2hDaXR5VmFsdWUgPSAnJztcclxuICBzdGF0ZVZhbHVlOiBDb2RlID0geyBpZDogMCwgZGVzYzogJycsIHNob3J0Q29kZTogJycsIHRhYmxlOiAnJyB9O1xyXG4gIG9yZ2haaXBDb2RlVmFsdWUgPSAnJztcclxuICBkZWZhdWx0T3JnaExldmVsVmFsdWUgPSA3O1xyXG4gIGxvb2t1cFR5cGUgPSBFTG9va3VwVHlwZTtcclxuICBsb29rdXBNb2RlVHlwZSA9IE1vZGU7XHJcbiAgR3JpZE1vZGVWYWx1ZXMgPSBHcmlkTW9kZTtcclxuICBjbG9uZWROZXh0RGlzYWJsZWQgPSB0cnVlO1xyXG4gIGNsb25lZFRocm91Z2hEaXNhYmxlZCA9IHRydWU7XHJcbiAgZGlzYWJsZUNsb25lVGhyb3VnaCA9IHRydWU7XHJcbiAgZ3JpZFN0YXRlUmVxdWVzdDogSVJlcXVlc3QgPSBHcmlkU3RhdGVSZXF1ZXN0O1xyXG4gIHN0YXRlQ29kZVJlcXVlc3Q6IElSZXF1ZXN0ID0gc3RhdGVDb2RlUmVxdWVzdDtcclxuICByZXNvdXJjZVJlcXVlc3Q6IElSZXF1ZXN0ID0gUmVzb3VyY2VSZXF1ZXN0O1xyXG5cclxuICBASW5wdXQoKSBhcGlSZXNvdXJjZTtcclxuICBASW5wdXQoKSByZXNvdXJjZTogeyBba2V5OiBzdHJpbmddOiBzdHJpbmcgfTtcclxuICBASW5wdXQoKSBzZWFyY2hTcGVjaWZpY0JyYW5jaERpc2FibGVkID0gZmFsc2U7XHJcbiAgQElucHV0KCkgZGVmYXVsdE9yZ2hMZXZlbERpc2FibGVkID0gZmFsc2U7XHJcbiAgQE91dHB1dCgpIHNlYXJjaENsaWNrID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcblxyXG4gIEBJbnB1dCgpIG9yZ2hMZXZlbDtcclxuXHJcbiAgQE91dHB1dCgpIHNlYXJjaFNwZWNpZmljQnJhbmNoQ2hhbmdlID0gbmV3IEV2ZW50RW1pdHRlcjxib29sZWFuPigpO1xyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IHNlYXJjaFNwZWNpZmljQnJhbmNoKCkge1xyXG4gICAgcmV0dXJuIHRoaXMuc2VhcmNoU3BlY2lmaWNCcmFuY2hWYWx1ZTtcclxuICB9XHJcbiAgc2V0IHNlYXJjaFNwZWNpZmljQnJhbmNoKHZhbHVlKSB7XHJcbiAgICB0aGlzLnNlYXJjaFNwZWNpZmljQnJhbmNoVmFsdWUgPSB2YWx1ZTtcclxuICAgIHRoaXMuc2VhcmNoU3BlY2lmaWNCcmFuY2hDaGFuZ2UuZW1pdCh2YWx1ZSk7XHJcbiAgfVxyXG5cclxuXHJcbiAgQE91dHB1dCgpIHNDaGtGaWx0ZXJDaGFuZ2UgPSBuZXcgRXZlbnRFbWl0dGVyPGJvb2xlYW4+KCk7XHJcbiAgQElucHV0KClcclxuICBnZXQgc0Noa0ZpbHRlcigpIHtcclxuICAgIHJldHVybiB0aGlzLnNDaGtGaWx0ZXJWYWx1ZTtcclxuICB9XHJcbiAgc2V0IHNDaGtGaWx0ZXIodmFsdWUpIHtcclxuICAgIHRoaXMuc0Noa0ZpbHRlclZhbHVlID0gdmFsdWU7XHJcbiAgICB0aGlzLnNDaGtGaWx0ZXJDaGFuZ2UuZW1pdCh2YWx1ZSk7XHJcbiAgfVxyXG5cclxuICBAT3V0cHV0KCkgb3JnaExldmVsU2VhcmNoQ2hhbmdlID0gbmV3IEV2ZW50RW1pdHRlcjxudW1iZXIgfCBzdHJpbmc+KCk7XHJcbiAgQElucHV0KClcclxuICBnZXQgb3JnaExldmVsU2VhcmNoKCkge1xyXG4gICAgcmV0dXJuIHRoaXMub3JnaExldmVsU2VhcmNoVmFsdWU7XHJcbiAgfVxyXG4gIHNldCBvcmdoTGV2ZWxTZWFyY2godmFsdWUpIHtcclxuICAgIHRoaXMub3JnaExldmVsU2VhcmNoVmFsdWUgPSB2YWx1ZTtcclxuICAgIHRoaXMub3JnaExldmVsU2VhcmNoQ2hhbmdlLmVtaXQodmFsdWUpO1xyXG4gIH1cclxuXHJcbiAgQE91dHB1dCgpIHRleHRTZWFyY2hDaGFuZ2UgPSBuZXcgRXZlbnRFbWl0dGVyPHN0cmluZz4oKTtcclxuICBASW5wdXQoKVxyXG4gIGdldCB0ZXh0U2VhcmNoKCkge1xyXG4gICAgcmV0dXJuIHRoaXMudGV4dFNlYXJjaFZhbHVlO1xyXG4gIH1cclxuICBzZXQgdGV4dFNlYXJjaCh2YWx1ZSkge1xyXG4gICAgdGhpcy50ZXh0U2VhcmNoVmFsdWUgPSB2YWx1ZTtcclxuICAgIHRoaXMudGV4dFNlYXJjaENoYW5nZS5lbWl0KHZhbHVlKTtcclxuICB9XHJcblxyXG4gIEBPdXRwdXQoKSBvcmdoQ2l0eUNoYW5nZSA9IG5ldyBFdmVudEVtaXR0ZXI8c3RyaW5nPigpO1xyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IG9yZ2hDaXR5KCkge1xyXG4gICAgcmV0dXJuIHRoaXMub3JnaENpdHlWYWx1ZTtcclxuICB9XHJcbiAgc2V0IG9yZ2hDaXR5KHZhbHVlKSB7XHJcbiAgICB0aGlzLm9yZ2hDaXR5VmFsdWUgPSB2YWx1ZTtcclxuICAgIHRoaXMub3JnaENpdHlDaGFuZ2UuZW1pdCh2YWx1ZSk7XHJcbiAgfVxyXG5cclxuICBAT3V0cHV0KCkgc3RhdGVDaGFuZ2UgPSBuZXcgRXZlbnRFbWl0dGVyPENvZGU+KCk7XHJcbiAgQElucHV0KClcclxuICBnZXQgc3RhdGUoKSB7XHJcbiAgICByZXR1cm4gdGhpcy5zdGF0ZVZhbHVlO1xyXG4gIH1cclxuICBzZXQgc3RhdGUodmFsdWUpIHtcclxuICAgIHRoaXMuc3RhdGVWYWx1ZSA9IHZhbHVlO1xyXG4gICAgdGhpcy5zdGF0ZUNoYW5nZS5lbWl0KHZhbHVlKTtcclxuICB9XHJcblxyXG4gIEBPdXRwdXQoKSBvcmdoWmlwQ29kZUNoYW5nZSA9IG5ldyBFdmVudEVtaXR0ZXI8c3RyaW5nPigpO1xyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IG9yZ2haaXBDb2RlKCkge1xyXG4gICAgcmV0dXJuIHRoaXMub3JnaFppcENvZGVWYWx1ZTtcclxuICB9XHJcbiAgc2V0IG9yZ2haaXBDb2RlKHZhbHVlKSB7XHJcbiAgICB0aGlzLm9yZ2haaXBDb2RlVmFsdWUgPSB2YWx1ZTtcclxuICAgIHRoaXMub3JnaFppcENvZGVDaGFuZ2UuZW1pdCh2YWx1ZSk7XHJcbiAgfVxyXG5cclxuXHJcbiAgQE91dHB1dCgpIGRlZmF1bHRPcmdoTGV2ZWxDaGFuZ2UgPSBuZXcgRXZlbnRFbWl0dGVyPG51bWJlciB8IHN0cmluZz4oKTtcclxuICBASW5wdXQoKVxyXG4gIGdldCBkZWZhdWx0T3JnaExldmVsKCkge1xyXG4gICAgcmV0dXJuIHRoaXMuZGVmYXVsdE9yZ2hMZXZlbFZhbHVlO1xyXG4gIH1cclxuICBzZXQgZGVmYXVsdE9yZ2hMZXZlbCh2YWx1ZSkge1xyXG4gICAgdGhpcy5kZWZhdWx0T3JnaExldmVsVmFsdWUgPSB2YWx1ZTtcclxuICAgIHRoaXMuZGVmYXVsdE9yZ2hMZXZlbENoYW5nZS5lbWl0KHZhbHVlKTtcclxuICB9XHJcblxyXG5cclxuXHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSBjb25maWc6IENvbmZpZ3VyYXRpb25zZXR1cFNlcnZpY2UpIHtcclxuICAgIGxldCB1cmwgPSAnJztcclxuICAgIGxldCBzZXJ2ZXIgPSAnJztcclxuXHJcbiAgICBzZXJ2ZXIgPSB0aGlzLmNvbmZpZy5nZXRTZXJ2ZXJcclxuICAgICAgKFNlcnZpY2VSZXF1ZXN0LkNPREVTRVJWRVIsIHRoaXMuY29uZmlnLmNvbmZpZ3NlcnZpY2UpO1xyXG4gICAgdXJsID0gc2VydmVyICsgJy8nICsgYmFzZUNvZGVzUGF0aC5yZXBsYWNlKCd7Y29kZXRhYmxlfScsICdzdGF0ZXMnKTtcclxuICAgIHRoaXMuc3RhdGVDb2RlUmVxdWVzdC51cmwgPSB1cmw7XHJcblxyXG4gICAgdXJsID0gJyc7XHJcbiAgICBzZXJ2ZXIgPSB0aGlzLmNvbmZpZy5nZXRTZXJ2ZXJcclxuICAgICAgKFNlcnZpY2VSZXF1ZXN0LlJFU09VUkNFU0VSVkVSLCB0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlKTtcclxuXHJcbiAgICB1cmwgPSBzZXJ2ZXJcclxuICAgICAgKyAnLycgKyBiYXNlR3JpZFN0YXRlUGF0aC5yZXBsYWNlKCd7Z3JpZGlkfScsICdjb2RlbG9va3VwdGV4dG5ldycpO1xyXG4gICAgdGhpcy5ncmlkU3RhdGVSZXF1ZXN0LnVybCA9IHVybDtcclxuXHJcbiAgICB1cmwgPSAnJztcclxuICAgIHNlcnZlciA9IHRoaXMuY29uZmlnLmdldFNlcnZlclxyXG4gICAgICAoU2VydmljZVJlcXVlc3QuUkVTT1VSQ0VTRVJWRVIsIHRoaXMuY29uZmlnLmNvbmZpZ3NlcnZpY2UpO1xyXG5cclxuICAgIHVybCA9IHNlcnZlclxyXG4gICAgICArICcvJyArIGJhc2VSZXNvdXJjZVBhdGgucmVwbGFjZSgne3BhZ2VpZH0nLCAnOTExMicpO1xyXG4gICAgdGhpcy5yZXNvdXJjZVJlcXVlc3QudXJsID0gdXJsO1xyXG4gIH1cclxuXHJcbiAgbmdPbkluaXQoKSB7XHJcbiAgfVxyXG5cclxuICBjbG9uZXRvTmV4dCA9ICgpID0+IHtcclxuXHJcbiAgfVxyXG5cclxuICBjb250cm9sRXZlbnQgPSAoY29udHJvbE5hbWU6IHN0cmluZywgdmFsdWU6IGFueSkgPT4ge1xyXG4gICAgc3dpdGNoIChjb250cm9sTmFtZS50b0xvd2VyQ2FzZSgpKSB7XHJcbiAgICAgIGNhc2UgJ3NlYXJjaHNwZWNpZmljYnJhbmNoJzpcclxuICAgICAgICB0aGlzLnNlYXJjaENsaWNrLmVtaXQoU0VBUkNIRVZFTlQuU1BFQ0lGSUNCUkFOQ0gpO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBjYXNlICdkZWZhdWx0b3JnaGxldmVsJzpcclxuICAgICAgICB0aGlzLmRlZmF1bHRPcmdoTGV2ZWwgPSB2YWx1ZTtcclxuICAgICAgICB0aGlzLm9yZ2hMZXZlbFNlYXJjaCA9IHZhbHVlO1xyXG4gICAgICAgIHRoaXMuc2VhcmNoQ2xpY2suZW1pdChTRUFSQ0hFVkVOVC5ERUZBVUxUTEVWRWwpO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBkZWZhdWx0OlxyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgb3JnaExldmVsU2VhcmNoRm4gPSAodmFsdWUpID0+IHtcclxuICAgIHRoaXMub3JnaExldmVsU2VhcmNoID0gdmFsdWU7XHJcbiAgfVxyXG5cclxuICBjbG9uZVRocm91Z2hMZXZlbCA9ICgpID0+IHtcclxuXHJcbiAgfVxyXG5cclxufVxyXG4iXX0=