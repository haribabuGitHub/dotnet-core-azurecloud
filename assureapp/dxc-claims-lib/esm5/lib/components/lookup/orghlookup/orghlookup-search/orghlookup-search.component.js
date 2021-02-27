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
import { Component, Input, Output, EventEmitter, HostListener } from '@angular/core';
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
        this.lookupType = ELookupType;
        this.lookupModeType = Mode;
        this.GridModeValues = GridMode;
        this.clonedNextDisabled = true;
        this.clonedThroughDisabled = true;
        this.disableCloneThrough = true;
        this.gridStateRequest = GridStateRequest;
        this.stateCodeRequest = stateCodeRequest;
        this.resourceRequest = ResourceRequest;
        this.defaultParamsConfiguration = new HttpParams();
        this.searchSpecificBranchDisabled = false;
        this.defaultOrghLevelDisabled = false;
        this.orghLevelSearchDisabled = false;
        this.searchClick = new EventEmitter();
        this.searchMainClick = new EventEmitter();
        this.escapeClose = new EventEmitter();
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
        this.resetSearch = (/**
         * @return {?}
         */
        function () {
            _this.orghCity = '';
            _this.orghZipCode = '';
            _this.textSearch = '';
            /** @type {?} */
            var defaultlevelCode = _this.defaultParamsConfiguration.get('defaultlevel') !== null ?
                _this.defaultParamsConfiguration.get('defaultlevel') : '';
            for (var i = 0; i < _this.orghLevel.length; i++) {
                /** @type {?} */
                var l = _this.orghLevel[i];
                if (defaultlevelCode.toLowerCase() === l.shortCode.toLowerCase()) {
                    _this.defaultOrghLevel = l.value;
                    break;
                }
            }
            /** @type {?} */
            var allowedlevelCode = _this.defaultParamsConfiguration.get('allowedlevel') !== null ?
                _this.defaultParamsConfiguration.get('allowedlevel') : 'DT';
            // tslint:disable-next-line: prefer-for-of
            for (var i = 0; i < _this.orghLevel.length; i++) {
                /** @type {?} */
                var l = _this.orghLevel[i];
                if (allowedlevelCode.toLowerCase() === l.shortCode.toLowerCase()) {
                    //this.allowedlevel = l.value;
                }
            }
            _this.stateValue = { id: 0, desc: '', shortCode: '', table: '' };
            // this.effdatefilter = false;
            //this.searchSpecificBranch = false;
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
    /**
     * @return {?}
     */
    OrghlookupSearchComponent.prototype.SearchMain = /**
     * @return {?}
     */
    function () {
        this.searchMainClick.emit();
    };
    /**
     * @return {?}
     */
    OrghlookupSearchComponent.prototype.onkeyup = /**
     * @return {?}
     */
    function () {
        this.escapeClose.emit();
    };
    OrghlookupSearchComponent.decorators = [
        { type: Component, args: [{
                    selector: 'dxc-claims-orghlookup-search',
                    template: "<div class=\"panel panel-info\" panel-class=\"panel-info\" is-open=\"isAccordianOpen\">\r\n\r\n  <div class=\"mb-2 mt-2 btnhieght\">\r\n    <dxc-claims-button id=\"search\" iconname=\"search\" [title]=\"resource?.ttsearch.description\" (onclick)=\"SearchMain()\">\r\n    </dxc-claims-button>\r\n    <dxc-claims-button id=\"resetsearch\"  [title]=\"resource?.ttreset.description\" iconname=\"restore\"\r\n      (onclick)=\"resetSearch()\"> \r\n    </dxc-claims-button>\r\n  </div>\r\n  <div>\r\n    <div class=\"row panel-heading active\" tabindex=\"0\">\r\n      <label>{{resource?.lblorganizationhierarchy.description}}\r\n      </label>\r\n    </div>\r\n    <div class=\"row\">\r\n      <div class=\"col-md-12 ng-binding\" style=\"font-size:12px;float:left;font-weight:700;\r\n        color:#1f74ad;background-color:#f0f8ff;\">\r\n        {{resource?.lblfilterOrgHierarchy.description}}</div>\r\n    </div>\r\n    <div class=\"row\">\r\n      <div class=\"form-group col-md-3\">\r\n        <dxc-claims-label id=\"lbl_lblDefaultExpansion\" [text]=\"resource?.lblDefaultExpansion.description\"></dxc-claims-label>\r\n        <div>\r\n          <dxc-claims-dropdown arialabelledby=\"lbl_lblDefaultExpansion\" labelPosition=\"after\" [value]=\"defaultOrghLevel\" [options]=\"orghLevel\"\r\n            (onChange)=\"controlEvent('defaultorghlevel', $event)\" [disabled]=\"defaultOrghLevelDisabled\">\r\n          </dxc-claims-dropdown>\r\n        </div>\r\n      </div>\r\n    </div>\r\n    <div class=\"row\">\r\n      <div class=\"col-md-12 ng-binding\" style=\"font-size:12px;float:left;font-weight:700;\r\n        color:#1f74ad;background-color:#f0f8ff;\">\r\n        {{resource?.lblSearchOrgHierarchy.description}}</div>\r\n    </div>\r\n    <div class=\"row\">\r\n      <div class=\"form-group col-md-3\">\r\n        <dxc-claims-label id=\"lbl_lblSearchSelectedBranch\" [text]=\"resource?.lblSearchSelectedBranch.description\"></dxc-claims-label>\r\n        <div>\r\n          <dxc-claims-checkbox arialabelledby=\"lbl_lblSearchSelectedBranch\"  labelPosition=\"after\" [(checked)]=\"searchSpecificBranch\"\r\n            (OnChange)=\"controlEvent('searchSpecificBranch', $event)\" [disabled]=\"searchSpecificBranchDisabled\">\r\n          </dxc-claims-checkbox>\r\n        </div>\r\n      </div>\r\n      <div class=\"form-group col-md-3\">\r\n        <dxc-claims-label id=\"lbl_lblFilterEffectiveDate\" [text]=\"resource?.lblFilterEffectiveDate.description\"></dxc-claims-label>\r\n        <div>\r\n          <dxc-claims-checkbox arialabelledby=\"lbl_lblFilterEffectiveDate\" labelPosition=\"after\" [(checked)]=\"sChkFilter\">\r\n          </dxc-claims-checkbox>\r\n        </div>\r\n      </div>\r\n      <div class=\"form-group col-md-3\">\r\n        <dxc-claims-label id=\"lbl_lblSearchSpecific\" [text]=\"resource?.lblSearchSpecific.description\"></dxc-claims-label>\r\n        <div>\r\n          <dxc-claims-dropdown arialabelledby=\"lbl_lblSearchSpecific\" labelPosition=\"after\" [value]=\"orghLevelSearch\" (onChange)=\"orghLevelSearchFn($event)\"\r\n            [options]=\"orghLevel\" [disabled]=\"orghLevelSearchDisabled\">\r\n          </dxc-claims-dropdown>\r\n        </div>\r\n      </div>\r\n    </div>\r\n    <div class=\"row\">\r\n      <div class=\"form-group col-md-3\">\r\n        <dxc-claims-label id=\"lbl_lblSearchString\" [text]=\"resource?.lblSearchString.description\"></dxc-claims-label>\r\n        <div>\r\n          <dxc-claims-textinput arialabelledby=\"lbl_lblSearchString\" size=\"fillParent\" [(value)]=\"textSearch\"></dxc-claims-textinput>\r\n        </div>\r\n      </div>\r\n      <div class=\"form-group col-md-3\">\r\n        <dxc-claims-label id=\"lbl_lblCity\" [text]=\"resource?.lblCity.description\"></dxc-claims-label>\r\n        <div>\r\n          <dxc-claims-textinput arialabelledby=\"lbl_lblCity\" size=\"fillParent\" [(value)]=\"orghCity\"></dxc-claims-textinput>\r\n        </div>\r\n      </div>\r\n      <div class=\"form-group col-md-3\">\r\n        <dxc-claims-label [text]=\"resource?.lblState.description\"></dxc-claims-label>\r\n        <div>\r\n          <dxc-claims-code-lookup [mode]=\"lookupModeType.GRID\" [label]=\"resource?.lblState.description\"\r\n            [gridmode]=\"GridModeValues.MODAl\" [lookuptype]=\"lookupType.SINGLE\" [(result)]=\"state\"\r\n            [gridstaterequest]=\"gridStateRequest\" [sourcerequest]=\"stateCodeRequest\"\r\n            [resourcerequest]=\"resourceRequest\"></dxc-claims-code-lookup>\r\n        </div>\r\n      </div>\r\n      <div class=\"form-group col-md-3\">\r\n        <dxc-claims-label id=\"lbl_lblZipCode\" [text]=\"resource?.lblZipCode.description\"></dxc-claims-label>\r\n        <div>\r\n          <dxc-claims-textinput arialabelledby=\"lbl_lblZipCode\" [(value)]=\"orghZipCode\"></dxc-claims-textinput>\r\n        </div>\r\n      </div>\r\n    </div>\r\n  </div>\r\n</div>\r\n",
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
        orghLevelSearchDisabled: [{ type: Input }],
        searchClick: [{ type: Output }],
        searchMainClick: [{ type: Output }],
        escapeClose: [{ type: Output }],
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
        defaultOrghLevel: [{ type: Input }],
        onkeyup: [{ type: HostListener, args: ["document:keyup.esc",] }]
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
    OrghlookupSearchComponent.prototype.defaultParamsConfiguration;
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
    OrghlookupSearchComponent.prototype.searchMainClick;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.escapeClose;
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
    /** @type {?} */
    OrghlookupSearchComponent.prototype.resetSearch;
    /**
     * @type {?}
     * @private
     */
    OrghlookupSearchComponent.prototype.config;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoib3JnaGxvb2t1cC1zZWFyY2guY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLWNsYWltcy1saWIvIiwic291cmNlcyI6WyJsaWIvY29tcG9uZW50cy9sb29rdXAvb3JnaGxvb2t1cC9vcmdobG9va3VwLXNlYXJjaC9vcmdobG9va3VwLXNlYXJjaC5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUseUJBQXlCLEVBQUUsTUFBTSwyREFBMkQsQ0FBQztBQUN0RyxPQUFPLEVBQUUsVUFBVSxFQUFFLE1BQU0sc0JBQXNCLENBQUM7QUFDbEQsT0FBTyxFQUFFLGFBQWEsRUFBRSxjQUFjLEVBQUUsaUJBQWlCLEVBQUUsZ0JBQWdCLEVBQUUsTUFBTSx5Q0FBeUMsQ0FBQztBQUM3SCxPQUFPLEVBQVksT0FBTyxFQUFFLE1BQU0sa0RBQWtELENBQUM7QUFDckYsT0FBTyxFQUFFLFdBQVcsRUFBRSxJQUFJLEVBQUUsUUFBUSxFQUFRLE1BQU0sb0NBQW9DLENBQUM7QUFDdkYsT0FBTyxFQUFFLFNBQVMsRUFBVSxLQUFLLEVBQUUsTUFBTSxFQUFFLFlBQVksRUFBRSxZQUFZLEVBQUUsTUFBTSxlQUFlLENBQUM7O0lBR3ZGLGVBQWUsR0FBYTtJQUNoQyxHQUFHLEVBQUUsRUFBRTtJQUNQLFVBQVUsRUFBRSxPQUFPLENBQUMsR0FBRztDQUN4Qjs7SUFHSyxnQkFBZ0IsR0FBYTtJQUNqQyxHQUFHLEVBQUUsYUFBYSxDQUFDLE9BQU8sQ0FBQyxhQUFhLEVBQUUsZUFBZSxDQUFDO0lBQzFELFVBQVUsRUFBRSxPQUFPLENBQUMsR0FBRztJQUN2QixNQUFNLEVBQUUsSUFBSSxVQUFVLEVBQUU7U0FDckIsR0FBRyxDQUFDLFFBQVEsRUFBRSxpQkFBaUIsQ0FBQztTQUNoQyxHQUFHLENBQUMsT0FBTyxFQUFFLEdBQUcsQ0FBQztDQUNyQjs7SUFFSyxnQkFBZ0IsR0FBYTtJQUNqQyxHQUFHLEVBQUUsRUFBRTtJQUNQLFVBQVUsRUFBRSxPQUFPLENBQUMsR0FBRztDQUN4Qjs7QUFHRCxJQUFZLFdBQVc7SUFDckIsWUFBWSxHQUFBO0lBQ1osY0FBYyxHQUFBO0VBQ2Y7Ozs7QUFFRDtJQXVIRSxtQ0FBb0IsTUFBaUM7UUFBckQsaUJBd0JDO1FBeEJtQixXQUFNLEdBQU4sTUFBTSxDQUEyQjtRQWpIckQsb0JBQWUsR0FBRyxFQUFFLENBQUM7UUFDckIsOEJBQXlCLEdBQUcsS0FBSyxDQUFDO1FBQ2xDLG9CQUFlLEdBQUcsS0FBSyxDQUFDO1FBQ3hCLHlCQUFvQixHQUFHLENBQUMsQ0FBQztRQUN6QixrQkFBYSxHQUFHLEVBQUUsQ0FBQztRQUNuQixlQUFVLEdBQVMsRUFBRSxFQUFFLEVBQUUsQ0FBQyxFQUFFLElBQUksRUFBRSxFQUFFLEVBQUUsU0FBUyxFQUFFLEVBQUUsRUFBRSxLQUFLLEVBQUUsRUFBRSxFQUFFLENBQUM7UUFDakUscUJBQWdCLEdBQUcsRUFBRSxDQUFDO1FBRXRCLGVBQVUsR0FBRyxXQUFXLENBQUM7UUFDekIsbUJBQWMsR0FBRyxJQUFJLENBQUM7UUFDdEIsbUJBQWMsR0FBRyxRQUFRLENBQUM7UUFDMUIsdUJBQWtCLEdBQUcsSUFBSSxDQUFDO1FBQzFCLDBCQUFxQixHQUFHLElBQUksQ0FBQztRQUM3Qix3QkFBbUIsR0FBRyxJQUFJLENBQUM7UUFDM0IscUJBQWdCLEdBQWEsZ0JBQWdCLENBQUM7UUFDOUMscUJBQWdCLEdBQWEsZ0JBQWdCLENBQUM7UUFDOUMsb0JBQWUsR0FBYSxlQUFlLENBQUM7UUFDNUMsK0JBQTBCLEdBQUcsSUFBSSxVQUFVLEVBQUUsQ0FBQztRQUdyQyxpQ0FBNEIsR0FBRyxLQUFLLENBQUM7UUFDckMsNkJBQXdCLEdBQUcsS0FBSyxDQUFDO1FBQ2pDLDRCQUF1QixHQUFHLEtBQUssQ0FBQztRQUMvQixnQkFBVyxHQUFHLElBQUksWUFBWSxFQUFPLENBQUM7UUFDdEMsb0JBQWUsR0FBRyxJQUFJLFlBQVksRUFBTyxDQUFDO1FBQzFDLGdCQUFXLEdBQUcsSUFBSSxZQUFZLEVBQU8sQ0FBQztRQUl0QywrQkFBMEIsR0FBRyxJQUFJLFlBQVksRUFBVyxDQUFDO1FBV3pELHFCQUFnQixHQUFHLElBQUksWUFBWSxFQUFXLENBQUM7UUFVL0MsMEJBQXFCLEdBQUcsSUFBSSxZQUFZLEVBQW1CLENBQUM7UUFVNUQscUJBQWdCLEdBQUcsSUFBSSxZQUFZLEVBQVUsQ0FBQztRQVU5QyxtQkFBYyxHQUFHLElBQUksWUFBWSxFQUFVLENBQUM7UUFVNUMsZ0JBQVcsR0FBRyxJQUFJLFlBQVksRUFBUSxDQUFDO1FBVXZDLHNCQUFpQixHQUFHLElBQUksWUFBWSxFQUFVLENBQUM7UUFXL0MsMkJBQXNCLEdBQUcsSUFBSSxZQUFZLEVBQW1CLENBQUM7UUF5Q3ZFLGdCQUFXOzs7UUFBRztRQUVkLENBQUMsRUFBQTtRQUVELGlCQUFZOzs7OztRQUFHLFVBQUMsV0FBbUIsRUFBRSxLQUFVO1lBQzdDLFFBQVEsV0FBVyxDQUFDLFdBQVcsRUFBRSxFQUFFO2dCQUNqQyxLQUFLLHNCQUFzQjtvQkFDekIsS0FBSSxDQUFDLFdBQVcsQ0FBQyxJQUFJLENBQUMsV0FBVyxDQUFDLGNBQWMsQ0FBQyxDQUFDO29CQUNsRCxNQUFNO2dCQUNSLEtBQUssa0JBQWtCO29CQUNyQixLQUFJLENBQUMsZ0JBQWdCLEdBQUcsS0FBSyxDQUFDO29CQUM5QixLQUFJLENBQUMsZUFBZSxHQUFHLEtBQUssQ0FBQztvQkFDN0IsS0FBSSxDQUFDLFdBQVcsQ0FBQyxJQUFJLENBQUMsV0FBVyxDQUFDLFlBQVksQ0FBQyxDQUFDO29CQUNoRCxNQUFNO2dCQUNSO29CQUNFLE1BQU07YUFDVDtRQUNILENBQUMsRUFBQTtRQUtELHNCQUFpQjs7OztRQUFHLFVBQUMsS0FBSztZQUN4QixLQUFJLENBQUMsZUFBZSxHQUFHLEtBQUssQ0FBQztRQUMvQixDQUFDLEVBQUE7UUFFRCxzQkFBaUI7OztRQUFHO1FBRXBCLENBQUMsRUFBQTtRQUVELGdCQUFXOzs7UUFBRztZQUNaLEtBQUksQ0FBQyxRQUFRLEdBQUcsRUFBRSxDQUFDO1lBQ25CLEtBQUksQ0FBQyxXQUFXLEdBQUcsRUFBRSxDQUFDO1lBQ3RCLEtBQUksQ0FBQyxVQUFVLEdBQUcsRUFBRSxDQUFDOztnQkFDZixnQkFBZ0IsR0FBRyxLQUFJLENBQUMsMEJBQTBCLENBQUMsR0FBRyxDQUFDLGNBQWMsQ0FBQyxLQUFLLElBQUksQ0FBQyxDQUFDO2dCQUNyRixLQUFJLENBQUMsMEJBQTBCLENBQUMsR0FBRyxDQUFDLGNBQWMsQ0FBQyxDQUFDLENBQUMsQ0FBQyxFQUFFO1lBRTFELEtBQUssSUFBSSxDQUFDLEdBQUcsQ0FBQyxFQUFFLENBQUMsR0FBRyxLQUFJLENBQUMsU0FBUyxDQUFDLE1BQU0sRUFBRSxDQUFDLEVBQUUsRUFBRTs7b0JBQ3hDLENBQUMsR0FBRyxLQUFJLENBQUMsU0FBUyxDQUFDLENBQUMsQ0FBQztnQkFDM0IsSUFBSSxnQkFBZ0IsQ0FBQyxXQUFXLEVBQUUsS0FBSyxDQUFDLENBQUMsU0FBUyxDQUFDLFdBQVcsRUFBRSxFQUFFO29CQUNoRSxLQUFJLENBQUMsZ0JBQWdCLEdBQUcsQ0FBQyxDQUFDLEtBQUssQ0FBQztvQkFDaEMsTUFBTTtpQkFDUDthQUNGOztnQkFFSyxnQkFBZ0IsR0FBRyxLQUFJLENBQUMsMEJBQTBCLENBQUMsR0FBRyxDQUFDLGNBQWMsQ0FBQyxLQUFLLElBQUksQ0FBQyxDQUFDO2dCQUNyRixLQUFJLENBQUMsMEJBQTBCLENBQUMsR0FBRyxDQUFDLGNBQWMsQ0FBQyxDQUFDLENBQUMsQ0FBQyxJQUFJO1lBQzVELDBDQUEwQztZQUMxQyxLQUFLLElBQUksQ0FBQyxHQUFHLENBQUMsRUFBRSxDQUFDLEdBQUcsS0FBSSxDQUFDLFNBQVMsQ0FBQyxNQUFNLEVBQUUsQ0FBQyxFQUFFLEVBQUU7O29CQUN4QyxDQUFDLEdBQUcsS0FBSSxDQUFDLFNBQVMsQ0FBQyxDQUFDLENBQUM7Z0JBQzNCLElBQUksZ0JBQWdCLENBQUMsV0FBVyxFQUFFLEtBQUssQ0FBQyxDQUFDLFNBQVMsQ0FBQyxXQUFXLEVBQUUsRUFBRTtvQkFDaEUsOEJBQThCO2lCQUMvQjthQUNGO1lBQ0QsS0FBSSxDQUFDLFVBQVUsR0FBRyxFQUFFLEVBQUUsRUFBRSxDQUFDLEVBQUUsSUFBSSxFQUFFLEVBQUUsRUFBRSxTQUFTLEVBQUUsRUFBRSxFQUFFLEtBQUssRUFBRSxFQUFFLEVBQUUsQ0FBQztZQUNoRSw4QkFBOEI7WUFDOUIsb0NBQW9DO1FBQ3RDLENBQUMsRUFBQTs7WUFyRkssR0FBRyxHQUFHLEVBQUU7O1lBQ1IsTUFBTSxHQUFHLEVBQUU7UUFFZixNQUFNLEdBQUcsSUFBSSxDQUFDLE1BQU0sQ0FBQyxTQUFTLENBQzNCLGNBQWMsQ0FBQyxVQUFVLEVBQUUsSUFBSSxDQUFDLE1BQU0sQ0FBQyxhQUFhLENBQUMsQ0FBQztRQUN6RCxHQUFHLEdBQUcsTUFBTSxHQUFHLEdBQUcsR0FBRyxhQUFhLENBQUMsT0FBTyxDQUFDLGFBQWEsRUFBRSxRQUFRLENBQUMsQ0FBQztRQUNwRSxJQUFJLENBQUMsZ0JBQWdCLENBQUMsR0FBRyxHQUFHLEdBQUcsQ0FBQztRQUVoQyxHQUFHLEdBQUcsRUFBRSxDQUFDO1FBQ1QsTUFBTSxHQUFHLElBQUksQ0FBQyxNQUFNLENBQUMsU0FBUyxDQUMzQixjQUFjLENBQUMsY0FBYyxFQUFFLElBQUksQ0FBQyxNQUFNLENBQUMsYUFBYSxDQUFDLENBQUM7UUFFN0QsR0FBRyxHQUFHLE1BQU07Y0FDUixHQUFHLEdBQUcsaUJBQWlCLENBQUMsT0FBTyxDQUFDLFVBQVUsRUFBRSxtQkFBbUIsQ0FBQyxDQUFDO1FBQ3JFLElBQUksQ0FBQyxnQkFBZ0IsQ0FBQyxHQUFHLEdBQUcsR0FBRyxDQUFDO1FBRWhDLEdBQUcsR0FBRyxFQUFFLENBQUM7UUFDVCxNQUFNLEdBQUcsSUFBSSxDQUFDLE1BQU0sQ0FBQyxTQUFTLENBQzNCLGNBQWMsQ0FBQyxjQUFjLEVBQUUsSUFBSSxDQUFDLE1BQU0sQ0FBQyxhQUFhLENBQUMsQ0FBQztRQUU3RCxHQUFHLEdBQUcsTUFBTTtjQUNSLEdBQUcsR0FBRyxnQkFBZ0IsQ0FBQyxPQUFPLENBQUMsVUFBVSxFQUFFLE1BQU0sQ0FBQyxDQUFDO1FBQ3ZELElBQUksQ0FBQyxlQUFlLENBQUMsR0FBRyxHQUFHLEdBQUcsQ0FBQztJQUNqQyxDQUFDO0lBM0dELHNCQUNJLDJEQUFvQjs7OztRQUR4QjtZQUVFLE9BQU8sSUFBSSxDQUFDLHlCQUF5QixDQUFDO1FBQ3hDLENBQUM7Ozs7O1FBQ0QsVUFBeUIsS0FBSztZQUM1QixJQUFJLENBQUMseUJBQXlCLEdBQUcsS0FBSyxDQUFDO1lBQ3ZDLElBQUksQ0FBQywwQkFBMEIsQ0FBQyxJQUFJLENBQUMsS0FBSyxDQUFDLENBQUM7UUFDOUMsQ0FBQzs7O09BSkE7SUFRRCxzQkFDSSxpREFBVTs7OztRQURkO1lBRUUsT0FBTyxJQUFJLENBQUMsZUFBZSxDQUFDO1FBQzlCLENBQUM7Ozs7O1FBQ0QsVUFBZSxLQUFLO1lBQ2xCLElBQUksQ0FBQyxlQUFlLEdBQUcsS0FBSyxDQUFDO1lBQzdCLElBQUksQ0FBQyxnQkFBZ0IsQ0FBQyxJQUFJLENBQUMsS0FBSyxDQUFDLENBQUM7UUFDcEMsQ0FBQzs7O09BSkE7SUFPRCxzQkFDSSxzREFBZTs7OztRQURuQjtZQUVFLE9BQU8sSUFBSSxDQUFDLG9CQUFvQixDQUFDO1FBQ25DLENBQUM7Ozs7O1FBQ0QsVUFBb0IsS0FBSztZQUN2QixJQUFJLENBQUMsb0JBQW9CLEdBQUcsS0FBSyxDQUFDO1lBQ2xDLElBQUksQ0FBQyxxQkFBcUIsQ0FBQyxJQUFJLENBQUMsS0FBSyxDQUFDLENBQUM7UUFDekMsQ0FBQzs7O09BSkE7SUFPRCxzQkFDSSxpREFBVTs7OztRQURkO1lBRUUsT0FBTyxJQUFJLENBQUMsZUFBZSxDQUFDO1FBQzlCLENBQUM7Ozs7O1FBQ0QsVUFBZSxLQUFLO1lBQ2xCLElBQUksQ0FBQyxlQUFlLEdBQUcsS0FBSyxDQUFDO1lBQzdCLElBQUksQ0FBQyxnQkFBZ0IsQ0FBQyxJQUFJLENBQUMsS0FBSyxDQUFDLENBQUM7UUFDcEMsQ0FBQzs7O09BSkE7SUFPRCxzQkFDSSwrQ0FBUTs7OztRQURaO1lBRUUsT0FBTyxJQUFJLENBQUMsYUFBYSxDQUFDO1FBQzVCLENBQUM7Ozs7O1FBQ0QsVUFBYSxLQUFLO1lBQ2hCLElBQUksQ0FBQyxhQUFhLEdBQUcsS0FBSyxDQUFDO1lBQzNCLElBQUksQ0FBQyxjQUFjLENBQUMsSUFBSSxDQUFDLEtBQUssQ0FBQyxDQUFDO1FBQ2xDLENBQUM7OztPQUpBO0lBT0Qsc0JBQ0ksNENBQUs7Ozs7UUFEVDtZQUVFLE9BQU8sSUFBSSxDQUFDLFVBQVUsQ0FBQztRQUN6QixDQUFDOzs7OztRQUNELFVBQVUsS0FBSztZQUNiLElBQUksQ0FBQyxVQUFVLEdBQUcsS0FBSyxDQUFDO1lBQ3hCLElBQUksQ0FBQyxXQUFXLENBQUMsSUFBSSxDQUFDLEtBQUssQ0FBQyxDQUFDO1FBQy9CLENBQUM7OztPQUpBO0lBT0Qsc0JBQ0ksa0RBQVc7Ozs7UUFEZjtZQUVFLE9BQU8sSUFBSSxDQUFDLGdCQUFnQixDQUFDO1FBQy9CLENBQUM7Ozs7O1FBQ0QsVUFBZ0IsS0FBSztZQUNuQixJQUFJLENBQUMsZ0JBQWdCLEdBQUcsS0FBSyxDQUFDO1lBQzlCLElBQUksQ0FBQyxpQkFBaUIsQ0FBQyxJQUFJLENBQUMsS0FBSyxDQUFDLENBQUM7UUFDckMsQ0FBQzs7O09BSkE7SUFRRCxzQkFDSSx1REFBZ0I7Ozs7UUFEcEI7WUFFRSxPQUFPLElBQUksQ0FBQyxxQkFBcUIsQ0FBQztRQUNwQyxDQUFDOzs7OztRQUNELFVBQXFCLEtBQUs7WUFDeEIsSUFBSSxDQUFDLHFCQUFxQixHQUFHLEtBQUssQ0FBQztZQUNuQyxJQUFJLENBQUMsc0JBQXNCLENBQUMsSUFBSSxDQUFDLEtBQUssQ0FBQyxDQUFDO1FBQzFDLENBQUM7OztPQUpBOzs7O0lBa0NELDRDQUFROzs7SUFBUjtJQUNBLENBQUM7Ozs7SUFvQkQsOENBQVU7OztJQUFWO1FBQ0UsSUFBSSxDQUFDLGVBQWUsQ0FBQyxJQUFJLEVBQUUsQ0FBQztJQUM5QixDQUFDOzs7O0lBdUNELDJDQUFPOzs7SUFEUDtRQUVFLElBQUksQ0FBQyxXQUFXLENBQUMsSUFBSSxFQUFFLENBQUM7SUFDMUIsQ0FBQzs7Z0JBak5GLFNBQVMsU0FBQztvQkFDVCxRQUFRLEVBQUUsOEJBQThCO29CQUN4QywreUpBQWlEOztpQkFFbEQ7Ozs7Z0JBckNRLHlCQUF5Qjs7OzhCQXlEL0IsS0FBSzsyQkFDTCxLQUFLOytDQUNMLEtBQUs7MkNBQ0wsS0FBSzswQ0FDTCxLQUFLOzhCQUNMLE1BQU07a0NBQ04sTUFBTTs4QkFDTixNQUFNOzRCQUVOLEtBQUs7NkNBRUwsTUFBTTt1Q0FDTixLQUFLO21DQVVMLE1BQU07NkJBQ04sS0FBSzt3Q0FTTCxNQUFNO2tDQUNOLEtBQUs7bUNBU0wsTUFBTTs2QkFDTixLQUFLO2lDQVNMLE1BQU07MkJBQ04sS0FBSzs4QkFTTCxNQUFNO3dCQUNOLEtBQUs7b0NBU0wsTUFBTTs4QkFDTixLQUFLO3lDQVVMLE1BQU07bUNBQ04sS0FBSzswQkFrR0wsWUFBWSxTQUFDLG9CQUFvQjs7SUFJcEMsZ0NBQUM7Q0FBQSxBQWxORCxJQWtOQztTQTdNWSx5QkFBeUI7OztJQUNwQyxvREFBcUI7O0lBQ3JCLDhEQUFrQzs7SUFDbEMsb0RBQXdCOztJQUN4Qix5REFBeUI7O0lBQ3pCLGtEQUFtQjs7SUFDbkIsK0NBQWlFOztJQUNqRSxxREFBc0I7O0lBQ3RCLDBEQUFzQjs7SUFDdEIsK0NBQXlCOztJQUN6QixtREFBc0I7O0lBQ3RCLG1EQUEwQjs7SUFDMUIsdURBQTBCOztJQUMxQiwwREFBNkI7O0lBQzdCLHdEQUEyQjs7SUFDM0IscURBQThDOztJQUM5QyxxREFBOEM7O0lBQzlDLG9EQUE0Qzs7SUFDNUMsK0RBQThDOztJQUM5QyxnREFBcUI7O0lBQ3JCLDZDQUF1Qjs7SUFDdkIsaUVBQThDOztJQUM5Qyw2REFBMEM7O0lBQzFDLDREQUF5Qzs7SUFDekMsZ0RBQWdEOztJQUNoRCxvREFBb0Q7O0lBQ3BELGdEQUFnRDs7SUFFaEQsOENBQW1COztJQUVuQiwrREFBbUU7O0lBV25FLHFEQUF5RDs7SUFVekQsMERBQXNFOztJQVV0RSxxREFBd0Q7O0lBVXhELG1EQUFzRDs7SUFVdEQsZ0RBQWlEOztJQVVqRCxzREFBeUQ7O0lBV3pELDJEQUF1RTs7SUF5Q3ZFLGdEQUVDOztJQUVELGlEQWFDOztJQUtELHNEQUVDOztJQUVELHNEQUVDOztJQUVELGdEQTJCQzs7Ozs7SUF0RlcsMkNBQXlDIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgQ29uZmlndXJhdGlvbnNldHVwU2VydmljZSB9IGZyb20gJy4vLi4vLi4vLi4vLi4vc2VydmljZXMvc3RhcnR1cC9jb25maWd1cmF0aW9uc2V0dXAuc2VydmljZSc7XHJcbmltcG9ydCB7IEh0dHBQYXJhbXMgfSBmcm9tICdAYW5ndWxhci9jb21tb24vaHR0cCc7XHJcbmltcG9ydCB7IGJhc2VDb2Rlc1BhdGgsIFNlcnZpY2VSZXF1ZXN0LCBiYXNlR3JpZFN0YXRlUGF0aCwgYmFzZVJlc291cmNlUGF0aCB9IGZyb20gJy4vLi4vLi4vLi4vLi4vc2VydmljZS1yZXNvdXJjZS5jb25zdGFudCc7XHJcbmltcG9ydCB7IElSZXF1ZXN0LCBFTWV0aG9kIH0gZnJvbSAnLi8uLi8uLi8uLi8uLi9tb2RlbHMvc3RhcnR1cC9jb25maWd1cmF0aW9uLm1vZGVsJztcclxuaW1wb3J0IHsgRUxvb2t1cFR5cGUsIE1vZGUsIEdyaWRNb2RlLCBDb2RlIH0gZnJvbSAnLi8uLi8uLi8uLi8uLi9tb2RlbHMvbG9va3VwL2xvb2t1cCc7XHJcbmltcG9ydCB7IENvbXBvbmVudCwgT25Jbml0LCBJbnB1dCwgT3V0cHV0LCBFdmVudEVtaXR0ZXIsIEhvc3RMaXN0ZW5lciB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBPYnNlcnZhYmxlIH0gZnJvbSAncnhqcyc7XHJcblxyXG5jb25zdCBSZXNvdXJjZVJlcXVlc3Q6IElSZXF1ZXN0ID0ge1xyXG4gIHVybDogJycsXHJcbiAgbWV0aG9kdHlwZTogRU1ldGhvZC5HRVRcclxufTtcclxuXHJcblxyXG5jb25zdCBHcmlkU3RhdGVSZXF1ZXN0OiBJUmVxdWVzdCA9IHtcclxuICB1cmw6IGJhc2VDb2Rlc1BhdGgucmVwbGFjZSgne2NvZGV0YWJsZX0nLCAnRE9DVU1FTlRfVFlQRScpLFxyXG4gIG1ldGhvZHR5cGU6IEVNZXRob2QuR0VULFxyXG4gIHBhcmFtczogbmV3IEh0dHBQYXJhbXMoKVxyXG4gICAgLnNldCgnZ3JpZElkJywgJ2NvZGVsb29rdXB0ZXh0MScpXHJcbiAgICAuc2V0KCdzdGFydCcsICcwJylcclxufTtcclxuXHJcbmNvbnN0IHN0YXRlQ29kZVJlcXVlc3Q6IElSZXF1ZXN0ID0ge1xyXG4gIHVybDogJycsXHJcbiAgbWV0aG9kdHlwZTogRU1ldGhvZC5HRVQsXHJcbn07XHJcblxyXG5cclxuZXhwb3J0IGVudW0gU0VBUkNIRVZFTlQge1xyXG4gIERFRkFVTFRMRVZFbCxcclxuICBTUEVDSUZJQ0JSQU5DSFxyXG59XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogJ2R4Yy1jbGFpbXMtb3JnaGxvb2t1cC1zZWFyY2gnLFxyXG4gIHRlbXBsYXRlVXJsOiAnLi9vcmdobG9va3VwLXNlYXJjaC5jb21wb25lbnQuaHRtbCcsXHJcbiAgc3R5bGVVcmxzOiBbJy4vb3JnaGxvb2t1cC1zZWFyY2guY29tcG9uZW50LnNjc3MnXVxyXG59KVxyXG5leHBvcnQgY2xhc3MgT3JnaGxvb2t1cFNlYXJjaENvbXBvbmVudCBpbXBsZW1lbnRzIE9uSW5pdCB7XHJcbiAgdGV4dFNlYXJjaFZhbHVlID0gJyc7XHJcbiAgc2VhcmNoU3BlY2lmaWNCcmFuY2hWYWx1ZSA9IGZhbHNlO1xyXG4gIHNDaGtGaWx0ZXJWYWx1ZSA9IGZhbHNlO1xyXG4gIG9yZ2hMZXZlbFNlYXJjaFZhbHVlID0gMDtcclxuICBvcmdoQ2l0eVZhbHVlID0gJyc7XHJcbiAgc3RhdGVWYWx1ZTogQ29kZSA9IHsgaWQ6IDAsIGRlc2M6ICcnLCBzaG9ydENvZGU6ICcnLCB0YWJsZTogJycgfTtcclxuICBvcmdoWmlwQ29kZVZhbHVlID0gJyc7XHJcbiAgZGVmYXVsdE9yZ2hMZXZlbFZhbHVlO1xyXG4gIGxvb2t1cFR5cGUgPSBFTG9va3VwVHlwZTtcclxuICBsb29rdXBNb2RlVHlwZSA9IE1vZGU7XHJcbiAgR3JpZE1vZGVWYWx1ZXMgPSBHcmlkTW9kZTtcclxuICBjbG9uZWROZXh0RGlzYWJsZWQgPSB0cnVlO1xyXG4gIGNsb25lZFRocm91Z2hEaXNhYmxlZCA9IHRydWU7XHJcbiAgZGlzYWJsZUNsb25lVGhyb3VnaCA9IHRydWU7XHJcbiAgZ3JpZFN0YXRlUmVxdWVzdDogSVJlcXVlc3QgPSBHcmlkU3RhdGVSZXF1ZXN0O1xyXG4gIHN0YXRlQ29kZVJlcXVlc3Q6IElSZXF1ZXN0ID0gc3RhdGVDb2RlUmVxdWVzdDtcclxuICByZXNvdXJjZVJlcXVlc3Q6IElSZXF1ZXN0ID0gUmVzb3VyY2VSZXF1ZXN0O1xyXG4gIGRlZmF1bHRQYXJhbXNDb25maWd1cmF0aW9uID0gbmV3IEh0dHBQYXJhbXMoKTtcclxuICBASW5wdXQoKSBhcGlSZXNvdXJjZTtcclxuICBASW5wdXQoKSByZXNvdXJjZTogYW55O1xyXG4gIEBJbnB1dCgpIHNlYXJjaFNwZWNpZmljQnJhbmNoRGlzYWJsZWQgPSBmYWxzZTtcclxuICBASW5wdXQoKSBkZWZhdWx0T3JnaExldmVsRGlzYWJsZWQgPSBmYWxzZTtcclxuICBASW5wdXQoKSBvcmdoTGV2ZWxTZWFyY2hEaXNhYmxlZCA9IGZhbHNlO1xyXG4gIEBPdXRwdXQoKSBzZWFyY2hDbGljayA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG4gIEBPdXRwdXQoKSBzZWFyY2hNYWluQ2xpY2sgPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuICBAT3V0cHV0KCkgZXNjYXBlQ2xvc2UgPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuXHJcbiAgQElucHV0KCkgb3JnaExldmVsO1xyXG5cclxuICBAT3V0cHV0KCkgc2VhcmNoU3BlY2lmaWNCcmFuY2hDaGFuZ2UgPSBuZXcgRXZlbnRFbWl0dGVyPGJvb2xlYW4+KCk7XHJcbiAgQElucHV0KClcclxuICBnZXQgc2VhcmNoU3BlY2lmaWNCcmFuY2goKSB7XHJcbiAgICByZXR1cm4gdGhpcy5zZWFyY2hTcGVjaWZpY0JyYW5jaFZhbHVlO1xyXG4gIH1cclxuICBzZXQgc2VhcmNoU3BlY2lmaWNCcmFuY2godmFsdWUpIHtcclxuICAgIHRoaXMuc2VhcmNoU3BlY2lmaWNCcmFuY2hWYWx1ZSA9IHZhbHVlO1xyXG4gICAgdGhpcy5zZWFyY2hTcGVjaWZpY0JyYW5jaENoYW5nZS5lbWl0KHZhbHVlKTtcclxuICB9XHJcblxyXG5cclxuICBAT3V0cHV0KCkgc0Noa0ZpbHRlckNoYW5nZSA9IG5ldyBFdmVudEVtaXR0ZXI8Ym9vbGVhbj4oKTtcclxuICBASW5wdXQoKVxyXG4gIGdldCBzQ2hrRmlsdGVyKCkge1xyXG4gICAgcmV0dXJuIHRoaXMuc0Noa0ZpbHRlclZhbHVlO1xyXG4gIH1cclxuICBzZXQgc0Noa0ZpbHRlcih2YWx1ZSkge1xyXG4gICAgdGhpcy5zQ2hrRmlsdGVyVmFsdWUgPSB2YWx1ZTtcclxuICAgIHRoaXMuc0Noa0ZpbHRlckNoYW5nZS5lbWl0KHZhbHVlKTtcclxuICB9XHJcblxyXG4gIEBPdXRwdXQoKSBvcmdoTGV2ZWxTZWFyY2hDaGFuZ2UgPSBuZXcgRXZlbnRFbWl0dGVyPG51bWJlciB8IHN0cmluZz4oKTtcclxuICBASW5wdXQoKVxyXG4gIGdldCBvcmdoTGV2ZWxTZWFyY2goKSB7XHJcbiAgICByZXR1cm4gdGhpcy5vcmdoTGV2ZWxTZWFyY2hWYWx1ZTtcclxuICB9XHJcbiAgc2V0IG9yZ2hMZXZlbFNlYXJjaCh2YWx1ZSkge1xyXG4gICAgdGhpcy5vcmdoTGV2ZWxTZWFyY2hWYWx1ZSA9IHZhbHVlO1xyXG4gICAgdGhpcy5vcmdoTGV2ZWxTZWFyY2hDaGFuZ2UuZW1pdCh2YWx1ZSk7XHJcbiAgfVxyXG5cclxuICBAT3V0cHV0KCkgdGV4dFNlYXJjaENoYW5nZSA9IG5ldyBFdmVudEVtaXR0ZXI8c3RyaW5nPigpO1xyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IHRleHRTZWFyY2goKSB7XHJcbiAgICByZXR1cm4gdGhpcy50ZXh0U2VhcmNoVmFsdWU7XHJcbiAgfVxyXG4gIHNldCB0ZXh0U2VhcmNoKHZhbHVlKSB7XHJcbiAgICB0aGlzLnRleHRTZWFyY2hWYWx1ZSA9IHZhbHVlO1xyXG4gICAgdGhpcy50ZXh0U2VhcmNoQ2hhbmdlLmVtaXQodmFsdWUpO1xyXG4gIH1cclxuXHJcbiAgQE91dHB1dCgpIG9yZ2hDaXR5Q2hhbmdlID0gbmV3IEV2ZW50RW1pdHRlcjxzdHJpbmc+KCk7XHJcbiAgQElucHV0KClcclxuICBnZXQgb3JnaENpdHkoKSB7XHJcbiAgICByZXR1cm4gdGhpcy5vcmdoQ2l0eVZhbHVlO1xyXG4gIH1cclxuICBzZXQgb3JnaENpdHkodmFsdWUpIHtcclxuICAgIHRoaXMub3JnaENpdHlWYWx1ZSA9IHZhbHVlO1xyXG4gICAgdGhpcy5vcmdoQ2l0eUNoYW5nZS5lbWl0KHZhbHVlKTtcclxuICB9XHJcblxyXG4gIEBPdXRwdXQoKSBzdGF0ZUNoYW5nZSA9IG5ldyBFdmVudEVtaXR0ZXI8Q29kZT4oKTtcclxuICBASW5wdXQoKVxyXG4gIGdldCBzdGF0ZSgpIHtcclxuICAgIHJldHVybiB0aGlzLnN0YXRlVmFsdWU7XHJcbiAgfVxyXG4gIHNldCBzdGF0ZSh2YWx1ZSkge1xyXG4gICAgdGhpcy5zdGF0ZVZhbHVlID0gdmFsdWU7XHJcbiAgICB0aGlzLnN0YXRlQ2hhbmdlLmVtaXQodmFsdWUpO1xyXG4gIH1cclxuXHJcbiAgQE91dHB1dCgpIG9yZ2haaXBDb2RlQ2hhbmdlID0gbmV3IEV2ZW50RW1pdHRlcjxzdHJpbmc+KCk7XHJcbiAgQElucHV0KClcclxuICBnZXQgb3JnaFppcENvZGUoKSB7XHJcbiAgICByZXR1cm4gdGhpcy5vcmdoWmlwQ29kZVZhbHVlO1xyXG4gIH1cclxuICBzZXQgb3JnaFppcENvZGUodmFsdWUpIHtcclxuICAgIHRoaXMub3JnaFppcENvZGVWYWx1ZSA9IHZhbHVlO1xyXG4gICAgdGhpcy5vcmdoWmlwQ29kZUNoYW5nZS5lbWl0KHZhbHVlKTtcclxuICB9XHJcblxyXG5cclxuICBAT3V0cHV0KCkgZGVmYXVsdE9yZ2hMZXZlbENoYW5nZSA9IG5ldyBFdmVudEVtaXR0ZXI8bnVtYmVyIHwgc3RyaW5nPigpO1xyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IGRlZmF1bHRPcmdoTGV2ZWwoKSB7XHJcbiAgICByZXR1cm4gdGhpcy5kZWZhdWx0T3JnaExldmVsVmFsdWU7XHJcbiAgfVxyXG4gIHNldCBkZWZhdWx0T3JnaExldmVsKHZhbHVlKSB7XHJcbiAgICB0aGlzLmRlZmF1bHRPcmdoTGV2ZWxWYWx1ZSA9IHZhbHVlO1xyXG4gICAgdGhpcy5kZWZhdWx0T3JnaExldmVsQ2hhbmdlLmVtaXQodmFsdWUpO1xyXG4gIH1cclxuXHJcblxyXG5cclxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIGNvbmZpZzogQ29uZmlndXJhdGlvbnNldHVwU2VydmljZSkge1xyXG4gICAgbGV0IHVybCA9ICcnO1xyXG4gICAgbGV0IHNlcnZlciA9ICcnO1xyXG5cclxuICAgIHNlcnZlciA9IHRoaXMuY29uZmlnLmdldFNlcnZlclxyXG4gICAgICAoU2VydmljZVJlcXVlc3QuQ09ERVNFUlZFUiwgdGhpcy5jb25maWcuY29uZmlnc2VydmljZSk7XHJcbiAgICB1cmwgPSBzZXJ2ZXIgKyAnLycgKyBiYXNlQ29kZXNQYXRoLnJlcGxhY2UoJ3tjb2RldGFibGV9JywgJ3N0YXRlcycpO1xyXG4gICAgdGhpcy5zdGF0ZUNvZGVSZXF1ZXN0LnVybCA9IHVybDtcclxuXHJcbiAgICB1cmwgPSAnJztcclxuICAgIHNlcnZlciA9IHRoaXMuY29uZmlnLmdldFNlcnZlclxyXG4gICAgICAoU2VydmljZVJlcXVlc3QuUkVTT1VSQ0VTRVJWRVIsIHRoaXMuY29uZmlnLmNvbmZpZ3NlcnZpY2UpO1xyXG5cclxuICAgIHVybCA9IHNlcnZlclxyXG4gICAgICArICcvJyArIGJhc2VHcmlkU3RhdGVQYXRoLnJlcGxhY2UoJ3tncmlkaWR9JywgJ2NvZGVsb29rdXB0ZXh0bmV3Jyk7XHJcbiAgICB0aGlzLmdyaWRTdGF0ZVJlcXVlc3QudXJsID0gdXJsO1xyXG5cclxuICAgIHVybCA9ICcnO1xyXG4gICAgc2VydmVyID0gdGhpcy5jb25maWcuZ2V0U2VydmVyXHJcbiAgICAgIChTZXJ2aWNlUmVxdWVzdC5SRVNPVVJDRVNFUlZFUiwgdGhpcy5jb25maWcuY29uZmlnc2VydmljZSk7XHJcblxyXG4gICAgdXJsID0gc2VydmVyXHJcbiAgICAgICsgJy8nICsgYmFzZVJlc291cmNlUGF0aC5yZXBsYWNlKCd7cGFnZWlkfScsICc5MTEyJyk7XHJcbiAgICB0aGlzLnJlc291cmNlUmVxdWVzdC51cmwgPSB1cmw7XHJcbiAgfVxyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICB9XHJcblxyXG4gIGNsb25ldG9OZXh0ID0gKCkgPT4ge1xyXG5cclxuICB9XHJcblxyXG4gIGNvbnRyb2xFdmVudCA9IChjb250cm9sTmFtZTogc3RyaW5nLCB2YWx1ZTogYW55KSA9PiB7XHJcbiAgICBzd2l0Y2ggKGNvbnRyb2xOYW1lLnRvTG93ZXJDYXNlKCkpIHtcclxuICAgICAgY2FzZSAnc2VhcmNoc3BlY2lmaWNicmFuY2gnOlxyXG4gICAgICAgIHRoaXMuc2VhcmNoQ2xpY2suZW1pdChTRUFSQ0hFVkVOVC5TUEVDSUZJQ0JSQU5DSCk7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGNhc2UgJ2RlZmF1bHRvcmdobGV2ZWwnOlxyXG4gICAgICAgIHRoaXMuZGVmYXVsdE9yZ2hMZXZlbCA9IHZhbHVlO1xyXG4gICAgICAgIHRoaXMub3JnaExldmVsU2VhcmNoID0gdmFsdWU7XHJcbiAgICAgICAgdGhpcy5zZWFyY2hDbGljay5lbWl0KFNFQVJDSEVWRU5ULkRFRkFVTFRMRVZFbCk7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGRlZmF1bHQ6XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICB9XHJcbiAgfVxyXG4gIFNlYXJjaE1haW4oKSB7XHJcbiAgICB0aGlzLnNlYXJjaE1haW5DbGljay5lbWl0KCk7XHJcbiAgfVxyXG4gXHJcbiAgb3JnaExldmVsU2VhcmNoRm4gPSAodmFsdWUpID0+IHtcclxuICAgIHRoaXMub3JnaExldmVsU2VhcmNoID0gdmFsdWU7XHJcbiAgfVxyXG5cclxuICBjbG9uZVRocm91Z2hMZXZlbCA9ICgpID0+IHtcclxuXHJcbiAgfVxyXG5cclxuICByZXNldFNlYXJjaCA9ICgpID0+IHtcclxuICAgIHRoaXMub3JnaENpdHkgPSAnJztcclxuICAgIHRoaXMub3JnaFppcENvZGUgPSAnJztcclxuICAgIHRoaXMudGV4dFNlYXJjaCA9ICcnO1xyXG4gICAgY29uc3QgZGVmYXVsdGxldmVsQ29kZSA9IHRoaXMuZGVmYXVsdFBhcmFtc0NvbmZpZ3VyYXRpb24uZ2V0KCdkZWZhdWx0bGV2ZWwnKSAhPT0gbnVsbCA/XHJcbiAgICAgIHRoaXMuZGVmYXVsdFBhcmFtc0NvbmZpZ3VyYXRpb24uZ2V0KCdkZWZhdWx0bGV2ZWwnKSA6ICcnO1xyXG5cclxuICAgIGZvciAobGV0IGkgPSAwOyBpIDwgdGhpcy5vcmdoTGV2ZWwubGVuZ3RoOyBpKyspIHtcclxuICAgICAgY29uc3QgbCA9IHRoaXMub3JnaExldmVsW2ldO1xyXG4gICAgICBpZiAoZGVmYXVsdGxldmVsQ29kZS50b0xvd2VyQ2FzZSgpID09PSBsLnNob3J0Q29kZS50b0xvd2VyQ2FzZSgpKSB7XHJcbiAgICAgICAgdGhpcy5kZWZhdWx0T3JnaExldmVsID0gbC52YWx1ZTtcclxuICAgICAgICBicmVhaztcclxuICAgICAgfVxyXG4gICAgfVxyXG5cclxuICAgIGNvbnN0IGFsbG93ZWRsZXZlbENvZGUgPSB0aGlzLmRlZmF1bHRQYXJhbXNDb25maWd1cmF0aW9uLmdldCgnYWxsb3dlZGxldmVsJykgIT09IG51bGwgP1xyXG4gICAgICB0aGlzLmRlZmF1bHRQYXJhbXNDb25maWd1cmF0aW9uLmdldCgnYWxsb3dlZGxldmVsJykgOiAnRFQnO1xyXG4gICAgLy8gdHNsaW50OmRpc2FibGUtbmV4dC1saW5lOiBwcmVmZXItZm9yLW9mXHJcbiAgICBmb3IgKGxldCBpID0gMDsgaSA8IHRoaXMub3JnaExldmVsLmxlbmd0aDsgaSsrKSB7XHJcbiAgICAgIGNvbnN0IGwgPSB0aGlzLm9yZ2hMZXZlbFtpXTtcclxuICAgICAgaWYgKGFsbG93ZWRsZXZlbENvZGUudG9Mb3dlckNhc2UoKSA9PT0gbC5zaG9ydENvZGUudG9Mb3dlckNhc2UoKSkge1xyXG4gICAgICAgIC8vdGhpcy5hbGxvd2VkbGV2ZWwgPSBsLnZhbHVlO1xyXG4gICAgICB9XHJcbiAgICB9XHJcbiAgICB0aGlzLnN0YXRlVmFsdWUgPSB7IGlkOiAwLCBkZXNjOiAnJywgc2hvcnRDb2RlOiAnJywgdGFibGU6ICcnIH07XHJcbiAgICAvLyB0aGlzLmVmZmRhdGVmaWx0ZXIgPSBmYWxzZTtcclxuICAgIC8vdGhpcy5zZWFyY2hTcGVjaWZpY0JyYW5jaCA9IGZhbHNlO1xyXG4gIH1cclxuICBASG9zdExpc3RlbmVyKFwiZG9jdW1lbnQ6a2V5dXAuZXNjXCIpXHJcbiAgb25rZXl1cCgpIHtcclxuICAgIHRoaXMuZXNjYXBlQ2xvc2UuZW1pdCgpO1xyXG4gIH1cclxufVxyXG4iXX0=