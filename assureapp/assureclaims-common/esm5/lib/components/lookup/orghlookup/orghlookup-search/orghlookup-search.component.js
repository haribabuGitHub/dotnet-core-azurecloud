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
        url = this.config.configservice.SERVER[ServiceRequest.CODESERVER] + '/' + baseCodesPath.replace('{codetable}', 'states');
        this.stateCodeRequest.url = url;
        url = '';
        url = this.config.configservice.SERVER[ServiceRequest.RESOURCESERVER]
            + '/' + baseGridStatePath.replace('{gridid}', 'codelookuptextnew');
        this.gridStateRequest.url = url;
        url = '';
        url = this.config.configservice.SERVER[ServiceRequest.RESOURCESERVER]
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
                    selector: 'assureclaims-common-orghlookup-search',
                    template: "<div class=\"panel panel-info\" panel-class=\"panel-info\" is-open=\"isAccordianOpen\">\r\n  <div>\r\n    <div class=\"row panel-heading active\" tabindex=\"0\">\r\n      <label>{{resource?.lblorganizationhierarchy}}\r\n      </label>\r\n    </div>\r\n    <div class=\"row\">\r\n      <div class=\"col-md-12 ng-binding\" style=\"font-size:12px;float:left;font-weight:700;\r\n        color:#1f74ad;background-color:#f0f8ff;\">\r\n        {{resource?.lblfilterOrgHierarchy}}</div>\r\n    </div>\r\n    <div class=\"row\">\r\n      <div class=\"form-group col-md-3\">\r\n        <assureclaims-common-label [text]=\"resource?.lblDefaultExpansion\"></assureclaims-common-label>\r\n        <div>\r\n          <assureclaims-common-dropdown labelPosition=\"after\" [value]=\"defaultOrghLevel\" [options]=\"orghLevel\"\r\n            (onChange)=\"controlEvent('defaultorghlevel', $event)\" [disabled]=\"defaultOrghLevelDisabled\">\r\n          </assureclaims-common-dropdown>\r\n        </div>\r\n      </div>\r\n    </div>\r\n    <div class=\"row\">\r\n      <div class=\"col-md-12 ng-binding\" style=\"font-size:12px;float:left;font-weight:700;\r\n        color:#1f74ad;background-color:#f0f8ff;\">\r\n        {{resource?.lblSearchOrgHierarchy}}</div>\r\n    </div>\r\n    <div class=\"row\">\r\n      <div class=\"form-group col-md-3\">\r\n        <assureclaims-common-label [text]=\"resource?.lblSearchSelectedBranch\"></assureclaims-common-label>\r\n        <div>\r\n          <assureclaims-common-checkbox labelPosition=\"after\" [(checked)]=\"searchSpecificBranch\"\r\n            (OnChange)=\"controlEvent('searchSpecificBranch', $event)\" [disabled]=\"searchSpecificBranchDisabled\">\r\n          </assureclaims-common-checkbox>\r\n        </div>\r\n      </div>\r\n      <div class=\"form-group col-md-3\">\r\n        <assureclaims-common-label [text]=\"resource?.lblFilterEffectiveDate\"></assureclaims-common-label>\r\n        <div>\r\n          <assureclaims-common-checkbox labelPosition=\"after\" [(checked)]=\"sChkFilter\">\r\n          </assureclaims-common-checkbox>\r\n        </div>\r\n      </div>\r\n      <div class=\"form-group col-md-3\">\r\n        <assureclaims-common-label [text]=\"resource?.lblSearchSpecific\"></assureclaims-common-label>\r\n        <div>\r\n          <assureclaims-common-dropdown labelPosition=\"after\" [value]=\"orghLevelSearch\"\r\n            (onChange)=\"orghLevelSearchFn($event)\" [options]=\"orghLevel\">\r\n          </assureclaims-common-dropdown>\r\n        </div>\r\n      </div>\r\n    </div>\r\n    <div class=\"row\">\r\n      <div class=\"form-group col-md-3\">\r\n        <assureclaims-common-label [text]=\"resource?.lblSearchString\"></assureclaims-common-label>\r\n        <div>\r\n          <assureclaims-common-textinput size=\"fillParent\" [(value)]=\"textSearch\"></assureclaims-common-textinput>\r\n        </div>\r\n      </div>\r\n      <div class=\"form-group col-md-3\">\r\n        <assureclaims-common-label [text]=\"resource?.lblCity\"></assureclaims-common-label>\r\n        <div>\r\n          <assureclaims-common-textinput size=\"fillParent\" [(value)]=\"orghCity\"></assureclaims-common-textinput>\r\n        </div>\r\n      </div>\r\n      <div class=\"form-group col-md-3\">\r\n        <assureclaims-common-label [text]=\"resource?.lblStatebtn\"></assureclaims-common-label>\r\n        <div>\r\n          <assureclaims-common-code-lookup [mode]=\"lookupModeType.GRID\" [gridmode]=\"GridModeValues.MODAl\"\r\n            [lookuptype]=\"lookupType.SINGLE\" [(result)]=\"state\" [gridstaterequest]=\"gridStateRequest\"\r\n            [sourcerequest]=\"stateCodeRequest\" [resourcerequest]=\"resourceRequest\"></assureclaims-common-code-lookup>\r\n        </div>\r\n      </div>\r\n      <div class=\"form-group col-md-3\">\r\n        <assureclaims-common-label [text]=\"resource?.lblZipCode\"></assureclaims-common-label>\r\n        <div>\r\n          <assureclaims-common-textinput [(value)]=\"orghZipCode\"></assureclaims-common-textinput>\r\n        </div>\r\n      </div>\r\n    </div>\r\n  </div>\r\n</div>\r\n",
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoib3JnaGxvb2t1cC1zZWFyY2guY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vYXNzdXJlY2xhaW1zLWNvbW1vbi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL2xvb2t1cC9vcmdobG9va3VwL29yZ2hsb29rdXAtc2VhcmNoL29yZ2hsb29rdXAtc2VhcmNoLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSx5QkFBeUIsRUFBRSxNQUFNLDJEQUEyRCxDQUFDO0FBQ3RHLE9BQU8sRUFBRSxVQUFVLEVBQUUsTUFBTSxzQkFBc0IsQ0FBQztBQUNsRCxPQUFPLEVBQUUsYUFBYSxFQUFFLGNBQWMsRUFBRSxpQkFBaUIsRUFBRSxnQkFBZ0IsRUFBRSxNQUFNLHlDQUF5QyxDQUFDO0FBQzdILE9BQU8sRUFBWSxPQUFPLEVBQUUsTUFBTSxrREFBa0QsQ0FBQztBQUNyRixPQUFPLEVBQUUsV0FBVyxFQUFFLElBQUksRUFBRSxRQUFRLEVBQVEsTUFBTSxvQ0FBb0MsQ0FBQztBQUN2RixPQUFPLEVBQUUsU0FBUyxFQUFVLEtBQUssRUFBRSxNQUFNLEVBQUUsWUFBWSxFQUFFLE1BQU0sZUFBZSxDQUFDOztJQUd6RSxlQUFlLEdBQWE7SUFDaEMsR0FBRyxFQUFFLEVBQUU7SUFDUCxVQUFVLEVBQUUsT0FBTyxDQUFDLEdBQUc7Q0FDeEI7O0lBR0ssZ0JBQWdCLEdBQWE7SUFDakMsR0FBRyxFQUFFLGFBQWEsQ0FBQyxPQUFPLENBQUMsYUFBYSxFQUFFLGVBQWUsQ0FBQztJQUMxRCxVQUFVLEVBQUUsT0FBTyxDQUFDLEdBQUc7SUFDdkIsTUFBTSxFQUFFLElBQUksVUFBVSxFQUFFO1NBQ3JCLEdBQUcsQ0FBQyxRQUFRLEVBQUUsaUJBQWlCLENBQUM7U0FDaEMsR0FBRyxDQUFDLE9BQU8sRUFBRSxHQUFHLENBQUM7Q0FDckI7O0lBRUssZ0JBQWdCLEdBQWE7SUFDakMsR0FBRyxFQUFFLEVBQUU7SUFDUCxVQUFVLEVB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Qjs7SUFFbkIsK0RBQW1FOztJQVduRSxxREFBeUQ7O0lBVXpELDBEQUFzRTs7SUFVdEUscURBQXdEOztJQVV4RCxtREFBc0Q7O0lBVXRELGdEQUFpRDs7SUFVakQsc0RBQXlEOztJQVd6RCwyREFBdUU7O0lBK0J2RSxnREFFQzs7SUFFRCxpREFZQzs7SUFFRCxzREFFQzs7SUFFRCxzREFFQzs7Ozs7SUEzQ1csMkNBQXlDIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgQ29uZmlndXJhdGlvbnNldHVwU2VydmljZSB9IGZyb20gJy4vLi4vLi4vLi4vLi4vc2VydmljZXMvc3RhcnR1cC9jb25maWd1cmF0aW9uc2V0dXAuc2VydmljZSc7XHJcbmltcG9ydCB7IEh0dHBQYXJhbXMgfSBmcm9tICdAYW5ndWxhci9jb21tb24vaHR0cCc7XHJcbmltcG9ydCB7IGJhc2VDb2Rlc1BhdGgsIFNlcnZpY2VSZXF1ZXN0LCBiYXNlR3JpZFN0YXRlUGF0aCwgYmFzZVJlc291cmNlUGF0aCB9IGZyb20gJy4vLi4vLi4vLi4vLi4vc2VydmljZS1yZXNvdXJjZS5jb25zdGFudCc7XHJcbmltcG9ydCB7IElSZXF1ZXN0LCBFTWV0aG9kIH0gZnJvbSAnLi8uLi8uLi8uLi8uLi9tb2RlbHMvc3RhcnR1cC9jb25maWd1cmF0aW9uLm1vZGVsJztcclxuaW1wb3J0IHsgRUxvb2t1cFR5cGUsIE1vZGUsIEdyaWRNb2RlLCBDb2RlIH0gZnJvbSAnLi8uLi8uLi8uLi8uLi9tb2RlbHMvbG9va3VwL2xvb2t1cCc7XHJcbmltcG9ydCB7IENvbXBvbmVudCwgT25Jbml0LCBJbnB1dCwgT3V0cHV0LCBFdmVudEVtaXR0ZXIgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuXHJcblxyXG5jb25zdCBSZXNvdXJjZVJlcXVlc3Q6IElSZXF1ZXN0ID0ge1xyXG4gIHVybDogJycsXHJcbiAgbWV0aG9kdHlwZTogRU1ldGhvZC5HRVRcclxufTtcclxuXHJcblxyXG5jb25zdCBHcmlkU3RhdGVSZXF1ZXN0OiBJUmVxdWVzdCA9IHtcclxuICB1cmw6IGJhc2VDb2Rlc1BhdGgucmVwbGFjZSgne2NvZGV0YWJsZX0nLCAnRE9DVU1FTlRfVFlQRScpLFxyXG4gIG1ldGhvZHR5cGU6IEVNZXRob2QuR0VULFxyXG4gIHBhcmFtczogbmV3IEh0dHBQYXJhbXMoKVxyXG4gICAgLnNldCgnZ3JpZElkJywgJ2NvZGVsb29rdXB0ZXh0MScpXHJcbiAgICAuc2V0KCdzdGFydCcsICcwJylcclxufTtcclxuXHJcbmNvbnN0IHN0YXRlQ29kZVJlcXVlc3Q6IElSZXF1ZXN0ID0ge1xyXG4gIHVybDogJycsXHJcbiAgbWV0aG9kdHlwZTogRU1ldGhvZC5HRVQsXHJcbn07XHJcblxyXG5cclxuZXhwb3J0IGVudW0gU0VBUkNIRVZFTlQge1xyXG4gIERFRkFVTFRMRVZFbCxcclxuICBTUEVDSUZJQ0JSQU5DSFxyXG59XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogJ2Fzc3VyZWNsYWltcy1jb21tb24tb3JnaGxvb2t1cC1zZWFyY2gnLFxyXG4gIHRlbXBsYXRlVXJsOiAnLi9vcmdobG9va3VwLXNlYXJjaC5jb21wb25lbnQuaHRtbCcsXHJcbiAgc3R5bGVVcmxzOiBbJy4vb3JnaGxvb2t1cC1zZWFyY2guY29tcG9uZW50LnNjc3MnXVxyXG59KVxyXG5leHBvcnQgY2xhc3MgT3JnaGxvb2t1cFNlYXJjaENvbXBvbmVudCBpbXBsZW1lbnRzIE9uSW5pdCB7XHJcbiAgdGV4dFNlYXJjaFZhbHVlID0gJyc7XHJcbiAgc2VhcmNoU3BlY2lmaWNCcmFuY2hWYWx1ZSA9IGZhbHNlO1xyXG4gIHNDaGtGaWx0ZXJWYWx1ZSA9IGZhbHNlO1xyXG4gIG9yZ2hMZXZlbFNlYXJjaFZhbHVlID0gMDtcclxuICBvcmdoQ2l0eVZhbHVlID0gJyc7XHJcbiAgc3RhdGVWYWx1ZTogQ29kZSA9IHsgaWQ6IDAsIGRlc2M6ICcnLCBzaG9ydENvZGU6ICcnLCB0YWJsZTogJycgfTtcclxuICBvcmdoWmlwQ29kZVZhbHVlID0gJyc7XHJcbiAgZGVmYXVsdE9yZ2hMZXZlbFZhbHVlID0gNztcclxuICBsb29rdXBUeXBlID0gRUxvb2t1cFR5cGU7XHJcbiAgbG9va3VwTW9kZVR5cGUgPSBNb2RlO1xyXG4gIEdyaWRNb2RlVmFsdWVzID0gR3JpZE1vZGU7XHJcbiAgY2xvbmVkTmV4dERpc2FibGVkID0gdHJ1ZTtcclxuICBjbG9uZWRUaHJvdWdoRGlzYWJsZWQgPSB0cnVlO1xyXG4gIGRpc2FibGVDbG9uZVRocm91Z2ggPSB0cnVlO1xyXG4gIGdyaWRTdGF0ZVJlcXVlc3Q6IElSZXF1ZXN0ID0gR3JpZFN0YXRlUmVxdWVzdDtcclxuICBzdGF0ZUNvZGVSZXF1ZXN0OiBJUmVxdWVzdCA9IHN0YXRlQ29kZVJlcXVlc3Q7XHJcbiAgcmVzb3VyY2VSZXF1ZXN0OiBJUmVxdWVzdCA9IFJlc291cmNlUmVxdWVzdDtcclxuXHJcbiAgQElucHV0KCkgYXBpUmVzb3VyY2U7XHJcbiAgQElucHV0KCkgcmVzb3VyY2U6IHsgW2tleTogc3RyaW5nXTogc3RyaW5nIH07XHJcbiAgQElucHV0KCkgc2VhcmNoU3BlY2lmaWNCcmFuY2hEaXNhYmxlZCA9IGZhbHNlO1xyXG4gIEBJbnB1dCgpIGRlZmF1bHRPcmdoTGV2ZWxEaXNhYmxlZCA9IGZhbHNlO1xyXG4gIEBPdXRwdXQoKSBzZWFyY2hDbGljayA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG5cclxuICBASW5wdXQoKSBvcmdoTGV2ZWw7XHJcblxyXG4gIEBPdXRwdXQoKSBzZWFyY2hTcGVjaWZpY0JyYW5jaENoYW5nZSA9IG5ldyBFdmVudEVtaXR0ZXI8Ym9vbGVhbj4oKTtcclxuICBASW5wdXQoKVxyXG4gIGdldCBzZWFyY2hTcGVjaWZpY0JyYW5jaCgpIHtcclxuICAgIHJldHVybiB0aGlzLnNlYXJjaFNwZWNpZmljQnJhbmNoVmFsdWU7XHJcbiAgfVxyXG4gIHNldCBzZWFyY2hTcGVjaWZpY0JyYW5jaCh2YWx1ZSkge1xyXG4gICAgdGhpcy5zZWFyY2hTcGVjaWZpY0JyYW5jaFZhbHVlID0gdmFsdWU7XHJcbiAgICB0aGlzLnNlYXJjaFNwZWNpZmljQnJhbmNoQ2hhbmdlLmVtaXQodmFsdWUpO1xyXG4gIH1cclxuXHJcblxyXG4gIEBPdXRwdXQoKSBzQ2hrRmlsdGVyQ2hhbmdlID0gbmV3IEV2ZW50RW1pdHRlcjxib29sZWFuPigpO1xyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IHNDaGtGaWx0ZXIoKSB7XHJcbiAgICByZXR1cm4gdGhpcy5zQ2hrRmlsdGVyVmFsdWU7XHJcbiAgfVxyXG4gIHNldCBzQ2hrRmlsdGVyKHZhbHVlKSB7XHJcbiAgICB0aGlzLnNDaGtGaWx0ZXJWYWx1ZSA9IHZhbHVlO1xyXG4gICAgdGhpcy5zQ2hrRmlsdGVyQ2hhbmdlLmVtaXQodmFsdWUpO1xyXG4gIH1cclxuXHJcbiAgQE91dHB1dCgpIG9yZ2hMZXZlbFNlYXJjaENoYW5nZSA9IG5ldyBFdmVudEVtaXR0ZXI8bnVtYmVyIHwgc3RyaW5nPigpO1xyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IG9yZ2hMZXZlbFNlYXJjaCgpIHtcclxuICAgIHJldHVybiB0aGlzLm9yZ2hMZXZlbFNlYXJjaFZhbHVlO1xyXG4gIH1cclxuICBzZXQgb3JnaExldmVsU2VhcmNoKHZhbHVlKSB7XHJcbiAgICB0aGlzLm9yZ2hMZXZlbFNlYXJjaFZhbHVlID0gdmFsdWU7XHJcbiAgICB0aGlzLm9yZ2hMZXZlbFNlYXJjaENoYW5nZS5lbWl0KHZhbHVlKTtcclxuICB9XHJcblxyXG4gIEBPdXRwdXQoKSB0ZXh0U2VhcmNoQ2hhbmdlID0gbmV3IEV2ZW50RW1pdHRlcjxzdHJpbmc+KCk7XHJcbiAgQElucHV0KClcclxuICBnZXQgdGV4dFNlYXJjaCgpIHtcclxuICAgIHJldHVybiB0aGlzLnRleHRTZWFyY2hWYWx1ZTtcclxuICB9XHJcbiAgc2V0IHRleHRTZWFyY2godmFsdWUpIHtcclxuICAgIHRoaXMudGV4dFNlYXJjaFZhbHVlID0gdmFsdWU7XHJcbiAgICB0aGlzLnRleHRTZWFyY2hDaGFuZ2UuZW1pdCh2YWx1ZSk7XHJcbiAgfVxyXG5cclxuICBAT3V0cHV0KCkgb3JnaENpdHlDaGFuZ2UgPSBuZXcgRXZlbnRFbWl0dGVyPHN0cmluZz4oKTtcclxuICBASW5wdXQoKVxyXG4gIGdldCBvcmdoQ2l0eSgpIHtcclxuICAgIHJldHVybiB0aGlzLm9yZ2hDaXR5VmFsdWU7XHJcbiAgfVxyXG4gIHNldCBvcmdoQ2l0eSh2YWx1ZSkge1xyXG4gICAgdGhpcy5vcmdoQ2l0eVZhbHVlID0gdmFsdWU7XHJcbiAgICB0aGlzLm9yZ2hDaXR5Q2hhbmdlLmVtaXQodmFsdWUpO1xyXG4gIH1cclxuXHJcbiAgQE91dHB1dCgpIHN0YXRlQ2hhbmdlID0gbmV3IEV2ZW50RW1pdHRlcjxDb2RlPigpO1xyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IHN0YXRlKCkge1xyXG4gICAgcmV0dXJuIHRoaXMuc3RhdGVWYWx1ZTtcclxuICB9XHJcbiAgc2V0IHN0YXRlKHZhbHVlKSB7XHJcbiAgICB0aGlzLnN0YXRlVmFsdWUgPSB2YWx1ZTtcclxuICAgIHRoaXMuc3RhdGVDaGFuZ2UuZW1pdCh2YWx1ZSk7XHJcbiAgfVxyXG5cclxuICBAT3V0cHV0KCkgb3JnaFppcENvZGVDaGFuZ2UgPSBuZXcgRXZlbnRFbWl0dGVyPHN0cmluZz4oKTtcclxuICBASW5wdXQoKVxyXG4gIGdldCBvcmdoWmlwQ29kZSgpIHtcclxuICAgIHJldHVybiB0aGlzLm9yZ2haaXBDb2RlVmFsdWU7XHJcbiAgfVxyXG4gIHNldCBvcmdoWmlwQ29kZSh2YWx1ZSkge1xyXG4gICAgdGhpcy5vcmdoWmlwQ29kZVZhbHVlID0gdmFsdWU7XHJcbiAgICB0aGlzLm9yZ2haaXBDb2RlQ2hhbmdlLmVtaXQodmFsdWUpO1xyXG4gIH1cclxuXHJcblxyXG4gIEBPdXRwdXQoKSBkZWZhdWx0T3JnaExldmVsQ2hhbmdlID0gbmV3IEV2ZW50RW1pdHRlcjxudW1iZXIgfCBzdHJpbmc+KCk7XHJcbiAgQElucHV0KClcclxuICBnZXQgZGVmYXVsdE9yZ2hMZXZlbCgpIHtcclxuICAgIHJldHVybiB0aGlzLmRlZmF1bHRPcmdoTGV2ZWxWYWx1ZTtcclxuICB9XHJcbiAgc2V0IGRlZmF1bHRPcmdoTGV2ZWwodmFsdWUpIHtcclxuICAgIHRoaXMuZGVmYXVsdE9yZ2hMZXZlbFZhbHVlID0gdmFsdWU7XHJcbiAgICB0aGlzLmRlZmF1bHRPcmdoTGV2ZWxDaGFuZ2UuZW1pdCh2YWx1ZSk7XHJcbiAgfVxyXG5cclxuXHJcblxyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgY29uZmlnOiBDb25maWd1cmF0aW9uc2V0dXBTZXJ2aWNlKSB7XHJcbiAgICBsZXQgdXJsID0gJyc7XHJcbiAgICB1cmwgPSB0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlLlNFUlZFUltTZXJ2aWNlUmVxdWVzdC5DT0RFU0VSVkVSXSArICcvJyArIGJhc2VDb2Rlc1BhdGgucmVwbGFjZSgne2NvZGV0YWJsZX0nLCAnc3RhdGVzJyk7XHJcbiAgICB0aGlzLnN0YXRlQ29kZVJlcXVlc3QudXJsID0gdXJsO1xyXG5cclxuICAgIHVybCA9ICcnO1xyXG4gICAgdXJsID0gdGhpcy5jb25maWcuY29uZmlnc2VydmljZS5TRVJWRVJbU2VydmljZVJlcXVlc3QuUkVTT1VSQ0VTRVJWRVJdXHJcbiAgICAgICsgJy8nICsgYmFzZUdyaWRTdGF0ZVBhdGgucmVwbGFjZSgne2dyaWRpZH0nLCAnY29kZWxvb2t1cHRleHRuZXcnKTtcclxuICAgIHRoaXMuZ3JpZFN0YXRlUmVxdWVzdC51cmwgPSB1cmw7XHJcblxyXG4gICAgdXJsID0gJyc7XHJcbiAgICB1cmwgPSB0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlLlNFUlZFUltTZXJ2aWNlUmVxdWVzdC5SRVNPVVJDRVNFUlZFUl1cclxuICAgICAgKyAnLycgKyBiYXNlUmVzb3VyY2VQYXRoLnJlcGxhY2UoJ3twYWdlaWR9JywgJzkxMTInKTtcclxuICAgIHRoaXMucmVzb3VyY2VSZXF1ZXN0LnVybCA9IHVybDtcclxuICB9XHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gIH1cclxuXHJcbiAgY2xvbmV0b05leHQgPSAoKSA9PiB7XHJcblxyXG4gIH1cclxuXHJcbiAgY29udHJvbEV2ZW50ID0gKGNvbnRyb2xOYW1lOiBzdHJpbmcsIHZhbHVlOiBhbnkpID0+IHtcclxuICAgIHN3aXRjaCAoY29udHJvbE5hbWUudG9Mb3dlckNhc2UoKSkge1xyXG4gICAgICBjYXNlICdzZWFyY2hzcGVjaWZpY2JyYW5jaCc6XHJcbiAgICAgICAgdGhpcy5zZWFyY2hDbGljay5lbWl0KFNFQVJDSEVWRU5ULlNQRUNJRklDQlJBTkNIKTtcclxuICAgICAgICBicmVhaztcclxuICAgICAgY2FzZSAnZGVmYXVsdG9yZ2hsZXZlbCc6XHJcbiAgICAgICAgdGhpcy5kZWZhdWx0T3JnaExldmVsID0gdmFsdWU7XHJcbiAgICAgICAgdGhpcy5zZWFyY2hDbGljay5lbWl0KFNFQVJDSEVWRU5ULkRFRkFVTFRMRVZFbCk7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGRlZmF1bHQ6XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBvcmdoTGV2ZWxTZWFyY2hGbiA9ICh2YWx1ZSkgPT4ge1xyXG4gICAgdGhpcy5vcmdoTGV2ZWxTZWFyY2ggPSB2YWx1ZTtcclxuICB9XHJcblxyXG4gIGNsb25lVGhyb3VnaExldmVsID0gKCkgPT4ge1xyXG5cclxuICB9XHJcblxyXG59XHJcbiJdfQ==