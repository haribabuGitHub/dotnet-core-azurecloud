/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/lookup/orghlookup/orghlookup-search/orghlookup-search.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { ConfigurationsetupService } from './../../../../services/startup/configurationsetup.service';
import { HttpParams } from '@angular/common/http';
import { baseCodesPath, ServiceRequest } from './../../../../service-resource.constant';
import { EMethod } from './../../../../models/startup/configuration.model';
import { ELookupType, Mode, GridMode } from './../../../../models/lookup/lookup';
import { Component, Input, Output, EventEmitter } from '@angular/core';
/** @type {?} */
var GridStateRequest = {
    url: baseCodesPath.replace('{codetable}', 'DOCUMENT_TYPE'),
    methodtype: EMethod.GET,
    params: new HttpParams()
        .set('gridId', 'codelookuptext1')
        .set('start', '0')
};
var OrghlookupSearchComponent = /** @class */ (function () {
    function OrghlookupSearchComponent(config) {
        var _this = this;
        this.config = config;
        this.textSearchValue = '';
        this.searchSpecificBranchValue = false;
        this.sChkFilterValue = false;
        this.orghLevelSearchValue = 0;
        this.orghCityValue = '';
        this.stateValue = { Id: 0, Desc: '', ShortCode: '', Table: '' };
        this.orghZipCodeValue = '';
        this.defaultOrghLevelValue = 7;
        this.searchClick = new EventEmitter();
        this.searchSpecificBranchChange = new EventEmitter();
        this.sChkFilterChange = new EventEmitter();
        this.orghLevelSearchChange = new EventEmitter();
        this.textSearchChange = new EventEmitter();
        this.orghCityChange = new EventEmitter();
        this.stateChange = new EventEmitter();
        this.orghZipCodeChange = new EventEmitter();
        this.defaultOrghLevelChange = new EventEmitter();
        this.lookupType = ELookupType;
        this.lookupModeType = Mode;
        this.GridModeValues = GridMode;
        this.clonedNextDisabled = true;
        this.clonedThroughDisabled = true;
        this.disableCloneThrough = true;
        this.resource = {
            branchselection: 'Please select a Branch.',
            clonelevelselection: 'Please select a level for which cloning has to be performed.',
            clonesuccess: 'Cloning Done Successfully.',
            incorrectchildadd: 'No Child node can be added to the Department level.',
            incorrectnodeselect: "Proper Level need to be selected in Org Hierarchy\n      tree view for Cloning.",
            lblCity: 'City', lblCloneNxtLevel: 'Clone To Next Level',
            lblCloneThroughLevel: 'Clone Through Level',
            lblDefaultExpansion: 'Default Expansion Level for List',
            lblFilterEffectiveDate: 'Filter by Effective Date',
            lblfilterOrgHierarchy: 'Tree View filter',
            lblLoadlevel: 'Load To Level',
            lblorganizationhierarchy: 'Org Hierarchy Options',
            lblOrgHierarchyCloning: 'Cloning', lblSearchOrgHierarchy: 'Search',
            lblSearchSelectedBranch: 'Search Within Selected Branch',
            lblSearchSpecific: 'Search Specific Level',
            lblSearchString: 'String to Search', lblState: 'State',
            lblStatebtn: 'State', lblZipCode: 'Zip Code',
            nonodeselect: 'No Node Selected',
            selectnodeedit: 'Please select a node to edit.',
            ttadvancesearch: 'Advance Search', ttclone: 'Clone',
            ttcomplete: 'Complete', ttedit: 'Edit', ttgridview: 'Gridview',
            ttnew: 'New', ttprint: 'Print', ttreset: 'Reset', ttsearch: 'Search',
            tttreeview: 'Treeview'
        };
        this.clonetoNext = (/**
         * @return {?}
         */
        function () {
        });
        this.defaultOrghLevelChangeFn = (/**
         * @param {?} value
         * @return {?}
         */
        function (value) {
            _this.searchClick.emit(0);
            _this.defaultOrghLevel = value;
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
        var urlI = this.config.configservice.SERVER[ServiceRequest.RESOURCESERVER] + GridStateRequest.url;
        this.gridStateRequest = {
            url: urlI,
            methodtype: GridStateRequest.methodtype,
            params: GridStateRequest.params
        };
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
                    template: "<div class=\"panel panel-info\" panel-class=\"panel-info\" is-open=\"isAccordianOpen\" style=\"padding: 1.5%\">\r\n  <div>\r\n    <div class=\"row panel-heading active\" tabindex=\"0\" style=\"\">\r\n      <label style=\"color: #fff\">Org Hierarchy Options\r\n      </label>\r\n    </div>\r\n    <div class=\"row\">\r\n      <div class=\"col-md-12 ng-binding\" style=\"font-size:12px;float:left;font-weight:700;\r\n        color:#1f74ad;background-color:#f0f8ff;\">\r\n        {{resource.lblfilterOrgHierarchy}}</div>\r\n    </div>\r\n    <div class=\"row\">\r\n      <div class=\"form-group col-md-3\">\r\n        <assureclaims-common-label [text]=\"resource.lblDefaultExpansion\"></assureclaims-common-label>\r\n        <div>\r\n          <assureclaims-common-dropdown labelPosition=\"after\" [value]=\"defaultOrghLevel\" [options]=\"orghLevel\" (onChange)=\"defaultOrghLevelChangeFn($event)\">\r\n          </assureclaims-common-dropdown>\r\n        </div>\r\n      </div>\r\n      <div class=\"form-group col-md-3\">\r\n        <assureclaims-common-label [text]=\"resource.lblSearchSelectedBranch\"></assureclaims-common-label>\r\n        <div>\r\n          <assureclaims-common-checkbox labelPosition=\"after\" [(checked)]=\"searchSpecificBranch\">\r\n          </assureclaims-common-checkbox>\r\n        </div>\r\n      </div>\r\n      <div class=\"form-group col-md-3\">\r\n        <assureclaims-common-label [text]=\"resource.lblFilterEffectiveDate\"></assureclaims-common-label>\r\n        <div>\r\n          <assureclaims-common-checkbox labelPosition=\"after\" [(checked)]=\"sChkFilter\">\r\n          </assureclaims-common-checkbox>\r\n        </div>\r\n      </div>\r\n      <div class=\"form-group col-md-3\">\r\n        <assureclaims-common-label [text]=\"resource.lblSearchSpecific\"></assureclaims-common-label>\r\n        <div>\r\n          <assureclaims-common-dropdown labelPosition=\"after\" [value]=\"orghLevelSearch\"\r\n          (onChange)=\"orghLevelSearchFn($event)\"\r\n            [options]=\"orghLevel\">\r\n          </assureclaims-common-dropdown>\r\n        </div>\r\n      </div>\r\n    </div>\r\n    <div class=\"row\">\r\n      <div class=\"form-group col-md-3\">\r\n        <assureclaims-common-label [text]=\"'String to Search'\"></assureclaims-common-label>\r\n        <div>\r\n          <assureclaims-common-textinput size=\"fillParent\" [(value)]=\"textSearch\"></assureclaims-common-textinput>\r\n        </div>\r\n      </div>\r\n      <div class=\"form-group col-md-3\">\r\n        <assureclaims-common-label [text]=\"resource.lblSearchOrgHierarchy\"></assureclaims-common-label>\r\n        <div>\r\n          <assureclaims-common-textinput size=\"fillParent\" [(value)]=\"orghCity\"></assureclaims-common-textinput>\r\n        </div>\r\n      </div>\r\n      <div class=\"form-group col-md-3\">\r\n        <assureclaims-common-label [text]=\"resource.lblStatebtn\"></assureclaims-common-label>\r\n        <div>\r\n          <assureclaims-common-code-lookup [mode]=\"lookupModeType.GRID\" [gridmode]=\"GridModeValues.MODAl\"\r\n            [lookuptype]=\"lookupType.SINGLE\" [(result)]=\"state\" [sourcerequest]=\"gridStateRequest\"\r\n            [resourcerequest]=\"apiResource\"></assureclaims-common-code-lookup>\r\n        </div>\r\n      </div>\r\n      <div class=\"form-group col-md-3\">\r\n        <assureclaims-common-label [text]=\"resource.lblZipCode\"></assureclaims-common-label>\r\n        <div>\r\n          <assureclaims-common-textinput [(value)]=\"orghZipCode\"></assureclaims-common-textinput>\r\n        </div>\r\n      </div>\r\n    </div>\r\n  </div>\r\n</div>\r\n",
                    styles: [""]
                }] }
    ];
    /** @nocollapse */
    OrghlookupSearchComponent.ctorParameters = function () { return [
        { type: ConfigurationsetupService }
    ]; };
    OrghlookupSearchComponent.propDecorators = {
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
        defaultOrghLevel: [{ type: Input }],
        apiResource: [{ type: Input }]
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
    OrghlookupSearchComponent.prototype.apiResource;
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
    OrghlookupSearchComponent.prototype.resource;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.clonetoNext;
    /** @type {?} */
    OrghlookupSearchComponent.prototype.defaultOrghLevelChangeFn;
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoib3JnaGxvb2t1cC1zZWFyY2guY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vYXNzdXJlY2xhaW1zLWNvbW1vbi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL2xvb2t1cC9vcmdobG9va3VwL29yZ2hsb29rdXAtc2VhcmNoL29yZ2hsb29rdXAtc2VhcmNoLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSx5QkFBeUIsRUFBRSxNQUFNLDJEQUEyRCxDQUFDO0FBQ3RHLE9BQU8sRUFBRSxVQUFVLEVBQUUsTUFBTSxzQkFBc0IsQ0FBQztBQUNsRCxPQUFPLEVBQUUsYUFBYSxFQUFFLGNBQWMsRUFBRSxNQUFNLHlDQUF5QyxDQUFDO0FBQ3hGLE9BQU8sRUFBWSxPQUFPLEVBQUUsTUFBTSxrREFBa0QsQ0FBQztBQUNyRixPQUFPLEVBQUUsV0FBVyxFQUFFLElBQUksRUFBRSxRQUFRLEVBQVEsTUFBTSxvQ0FBb0MsQ0FBQztBQUN2RixPQUFPLEVBQUUsU0FBUyxFQUFVLEtBQUssRUFBRSxNQUFNLEVBQUUsWUFBWSxFQUFFLE1BQU0sZUFBZSxDQUFDOztJQUd6RSxnQkFBZ0IsR0FBYTtJQUNqQyxHQUFHLEVBQUUsYUFBYSxDQUFDLE9BQU8sQ0FBQyxhQUFhLEVBQUUsZUFBZSxDQUFDO0lBQzFELFVBQVUsRUFBRSxPQUFPLENBQUMsR0FBRztJQUN2QixNQUFNLEVBQUUsSUFBSSxVQUFVLEVBQUU7U0FDckIsR0FBRyxDQUFDLFFBQVEsRUFBRSxpQkFBaUIsQ0FBQztTQUNoQyxHQUFHLENBQUMsT0FBTyxFQUFFLEdBQUcsQ0FBQztDQUNyQjtBQUlEO0lBNElFLG1DQUFvQixNQUFpQztRQUFyRCxpQkFRQztRQVJtQixXQUFNLEdBQU4sTUFBTSxDQUEyQjtRQXRJckQsb0JBQWUsR0FBRyxFQUFFLENBQUM7UUFDckIsOEJBQXlCLEdBQUcsS0FBSyxDQUFDO1FBQ2xDLG9CQUFlLEdBQUcsS0FBSyxDQUFDO1FBQ3hCLHlCQUFvQixHQUFHLENBQUMsQ0FBQztRQUN6QixrQkFBYSxHQUFHLEVBQUUsQ0FBQztRQUNuQixlQUFVLEdBQVMsRUFBRSxFQUFFLEVBQUUsQ0FBQyxFQUFFLElBQUksRUFBRSxFQUFFLEVBQUUsU0FBUyxFQUFFLEVBQUUsRUFBRSxLQUFLLEVBQUUsRUFBRSxFQUFFLENBQUM7UUFDakUscUJBQWdCLEdBQUcsRUFBRSxDQUFDO1FBQ3RCLDBCQUFxQixHQUFHLENBQUMsQ0FBQztRQUVoQixnQkFBVyxHQUFHLElBQUksWUFBWSxFQUFPLENBQUM7UUFJdEMsK0JBQTBCLEdBQUcsSUFBSSxZQUFZLEVBQVcsQ0FBQztRQVd6RCxxQkFBZ0IsR0FBRyxJQUFJLFlBQVksRUFBVyxDQUFDO1FBVS9DLDBCQUFxQixHQUFHLElBQUksWUFBWSxFQUFtQixDQUFDO1FBVTVELHFCQUFnQixHQUFHLElBQUksWUFBWSxFQUFVLENBQUM7UUFVOUMsbUJBQWMsR0FBRyxJQUFJLFlBQVksRUFBVSxDQUFDO1FBVTVDLGdCQUFXLEdBQUcsSUFBSSxZQUFZLEVBQVEsQ0FBQztRQVV2QyxzQkFBaUIsR0FBRyxJQUFJLFlBQVksRUFBVSxDQUFDO1FBVy9DLDJCQUFzQixHQUFHLElBQUksWUFBWSxFQUFtQixDQUFDO1FBZXZFLGVBQVUsR0FBRyxXQUFXLENBQUM7UUFDekIsbUJBQWMsR0FBRyxJQUFJLENBQUM7UUFDdEIsbUJBQWMsR0FBRyxRQUFRLENBQUM7UUFDMUIsdUJBQWtCLEdBQUcsSUFBSSxDQUFDO1FBQzFCLDBCQUFxQixHQUFHLElBQUksQ0FBQztRQUM3Qix3QkFBbUIsR0FBRyxJQUFJLENBQUM7UUFHM0IsYUFBUSxHQUFHO1lBQ1QsZUFBZSxFQUFFLHlCQUF5QjtZQUMxQyxtQkFBbUIsRUFBRSw4REFBOEQ7WUFDbkYsWUFBWSxFQUFFLDRCQUE0QjtZQUMxQyxpQkFBaUIsRUFBRSxxREFBcUQ7WUFDeEUsbUJBQW1CLEVBQUUsaUZBQ0k7WUFDekIsT0FBTyxFQUFFLE1BQU0sRUFBRSxnQkFBZ0IsRUFBRSxxQkFBcUI7WUFDeEQsb0JBQW9CLEVBQUUscUJBQXFCO1lBQzNDLG1CQUFtQixFQUFFLGtDQUFrQztZQUN2RCxzQkFBc0IsRUFBRSwwQkFBMEI7WUFDbEQscUJBQXFCLEVBQUUsa0JBQWtCO1lBQ3pDLFlBQVksRUFBRSxlQUFlO1lBQzdCLHdCQUF3QixFQUFFLHVCQUF1QjtZQUNqRCxzQkFBc0IsRUFBRSxTQUFTLEVBQUUscUJBQXFCLEVBQUUsUUFBUTtZQUNsRSx1QkFBdUIsRUFBRSwrQkFBK0I7WUFDeEQsaUJBQWlCLEVBQUUsdUJBQXVCO1lBQzFDLGVBQWUsRUFBRSxrQkFBa0IsRUFBRSxRQUFRLEVBQUUsT0FBTztZQUN0RCxXQUFXLEVBQUUsT0FBTyxFQUFFLFVBQVUsRUFBRSxVQUFVO1lBQzVDLFlBQVksRUFBRSxrQkFBa0I7WUFDaEMsY0FBYyxFQUFFLCtCQUErQjtZQUMvQyxlQUFlLEVBQUUsZ0JBQWdCLEVBQUUsT0FBTyxFQUFFLE9BQU87WUFDbkQsVUFBVSxFQUFFLFVBQVUsRUFBRSxNQUFNLEVBQUUsTUFBTSxFQUFFLFVBQVUsRUFBRSxVQUFVO1lBQzlELEtBQUssRUFBRSxLQUFLLEVBQUUsT0FBTyxFQUFFLE9BQU8sRUFBRSxPQUFPLEVBQUUsT0FBTyxFQUFFLFFBQVEsRUFBRSxRQUFRO1lBQ3BFLFVBQVUsRUFBRSxVQUFVO1NBQ3ZCLENBQUM7UUFjRixnQkFBVzs7O1FBQUc7UUFFZCxDQUFDLEVBQUE7UUFFRCw2QkFBd0I7Ozs7UUFBRyxVQUFDLEtBQUs7WUFDL0IsS0FBSSxDQUFDLFdBQVcsQ0FBQyxJQUFJLENBQUMsQ0FBQyxDQUFDLENBQUM7WUFDekIsS0FBSSxDQUFDLGdCQUFnQixHQUFHLEtBQUssQ0FBQztRQUNoQyxDQUFDLEVBQUE7UUFFRCxzQkFBaUI7Ozs7UUFBRyxVQUFDLEtBQUs7WUFDeEIsS0FBSSxDQUFDLGVBQWUsR0FBRyxLQUFLLENBQUM7UUFDL0IsQ0FBQyxFQUFBO1FBRUQsc0JBQWlCOzs7UUFBRztRQUVwQixDQUFDLEVBQUE7O1lBM0JPLElBQUksR0FBRyxJQUFJLENBQUMsTUFBTSxDQUFDLGFBQWEsQ0FBQyxNQUFNLENBQUMsY0FBYyxDQUFDLGNBQWMsQ0FBQyxHQUFHLGdCQUFnQixDQUFDLEdBQUc7UUFFbkcsSUFBSSxDQUFDLGdCQUFnQixHQUFHO1lBQ3RCLEdBQUcsRUFBRSxJQUFJO1lBQ1QsVUFBVSxFQUFFLGdCQUFnQixDQUFDLFVBQVU7WUFDdkMsTUFBTSxFQUFFLGdCQUFnQixDQUFDLE1BQU07U0FDaEMsQ0FBQztJQUNKLENBQUM7SUFoSUQsc0JBQ0ksMkRBQW9COzs7O1FBRHhCO1lBRUUsT0FBTyxJQUFJLENBQUMseUJBQXlCLENBQUM7UUFDeEMsQ0FBQzs7Ozs7UUFDRCxVQUF5QixLQUFLO1lBQzVCLElBQUksQ0FBQyx5QkFBeUIsR0FBRyxLQUFLLENBQUM7WUFDdkMsSUFBSSxDQUFDLDBCQUEwQixDQUFDLElBQUksQ0FBQyxLQUFLLENBQUMsQ0FBQztRQUM5QyxDQUFDOzs7T0FKQTtJQVFELHNCQUNJLGlEQUFVOzs7O1FBRGQ7WUFFRSxPQUFPLElBQUksQ0FBQyxlQUFlLENBQUM7UUFDOUIsQ0FBQzs7Ozs7UUFDRCxVQUFlLEtBQUs7WUFDbEIsSUFBSSxDQUFDLGVBQWUsR0FBRyxLQUFLLENBQUM7WUFDN0IsSUFBSSxDQUFDLGdCQUFnQixDQUFDLElBQUksQ0FBQyxLQUFLLENBQUMsQ0FBQztRQUNwQyxDQUFDOzs7T0FKQTtJQU9ELHNCQUNJLHNEQUFlOzs7O1FBRG5CO1lBRUUsT0FBTyxJQUFJLENBQUMsb0JBQW9CLENBQUM7UUFDbkMsQ0FBQzs7Ozs7UUFDRCxVQUFvQixLQUFLO1lBQ3ZCLElBQUksQ0FBQyxvQkFBb0IsR0FBRyxLQUFLLENBQUM7WUFDbEMsSUFBSSxDQUFDLHFCQUFxQixDQUFDLElBQUksQ0FBQyxLQUFLLENBQUMsQ0FBQztRQUN6QyxDQUFDOzs7T0FKQTtJQU9ELHNCQUNJLGlEQUFVOzs7O1FBRGQ7WUFFRSxPQUFPLElBQUksQ0FBQyxlQUFlLENBQUM7UUFDOUIsQ0FBQzs7Ozs7UUFDRCxVQUFlLEtBQUs7WUFDbEIsSUFBSSxDQUFDLGVBQWUsR0FBRyxLQUFLLENBQUM7WUFDN0IsSUFBSSxDQUFDLGdCQUFnQixDQUFDLElBQUksQ0FBQyxLQUFLLENBQUMsQ0FBQztRQUNwQyxDQUFDOzs7T0FKQTtJQU9ELHNCQUNJLCtDQUFROzs7O1FBRFo7WUFFRSxPQUFPLElBQUksQ0FBQyxhQUFhLENBQUM7UUFDNUIsQ0FBQzs7Ozs7UUFDRCxVQUFhLEtBQUs7WUFDaEIsSUFBSSxDQUFDLGFBQWEsR0FBRyxLQUFLLENBQUM7WUFDM0IsSUFBSSxDQUFDLGNBQWMsQ0FBQyxJQUFJLENBQUMsS0FBSyxDQUFDLENBQUM7UUFDbEMsQ0FBQzs7O09BSkE7SUFPRCxzQkFDSSw0Q0FBSzs7OztRQURUO1lBRUUsT0FBTyxJQUFJLENBQUMsVUFBVSxDQUFDO1FBQ3pCLENBQUM7Ozs7O1FBQ0QsVUFBVSxLQUFLO1lBQ2IsSUFBSSxDQUFDLFVBQVUsR0FBRyxLQUFLLENBQUM7WUFDeEIsSUFBSSxDQUFDLFdBQVcsQ0FBQyxJQUFJLENBQUMsS0FBSyxDQUFDLENBQUM7UUFDL0IsQ0FBQzs7O09BSkE7SUFPRCxzQkFDSSxrREFBVzs7OztRQURmO1lBRUUsT0FBTyxJQUFJLENBQUMsZ0JBQWdCLENBQUM7UUFDL0IsQ0FBQzs7Ozs7UUFDRCxVQUFnQixLQUFLO1lBQ25CLElBQUksQ0FBQyxnQkFBZ0IsR0FBRyxLQUFLLENBQUM7WUFDOUIsSUFBSSxDQUFDLGlCQUFpQixDQUFDLElBQUksQ0FBQyxLQUFLLENBQUMsQ0FBQztRQUNyQyxDQUFDOzs7T0FKQTtJQVFELHNCQUNJLHVEQUFnQjs7OztRQURwQjtZQUVFLE9BQU8sSUFBSSxDQUFDLHFCQUFxQixDQUFDO1FBQ3BDLENBQUM7Ozs7O1FBQ0QsVUFBcUIsS0FBSztZQUN4QixJQUFJLENBQUMscUJBQXFCLEdBQUcsS0FBSyxDQUFDO1lBQ25DLElBQUksQ0FBQyxzQkFBc0IsQ0FBQyxJQUFJLENBQUMsS0FBSyxDQUFDLENBQUM7UUFDMUMsQ0FBQzs7O09BSkE7Ozs7SUF1REQsNENBQVE7OztJQUFSO0lBQ0EsQ0FBQzs7Z0JBdkpGLFNBQVMsU0FBQztvQkFDVCxRQUFRLEVBQUUsdUNBQXVDO29CQUNqRCwyakhBQWlEOztpQkFFbEQ7Ozs7Z0JBdEJRLHlCQUF5Qjs7OzhCQWlDL0IsTUFBTTs0QkFFTixLQUFLOzZDQUVMLE1BQU07dUNBQ04sS0FBSzttQ0FVTCxNQUFNOzZCQUNOLEtBQUs7d0NBU0wsTUFBTTtrQ0FDTixLQUFLO21DQVNMLE1BQU07NkJBQ04sS0FBSztpQ0FTTCxNQUFNOzJCQUNOLEtBQUs7OEJBU0wsTUFBTTt3QkFDTixLQUFLO29DQVNMLE1BQU07OEJBQ04sS0FBSzt5Q0FVTCxNQUFNO21DQUNOLEtBQUs7OEJBVUwsS0FBSzs7SUFvRVIsZ0NBQUM7Q0FBQSxBQTFLRCxJQTBLQztTQXJLWSx5QkFBeUI7OztJQUNwQyxvREFBcUI7O0lBQ3JCLDhEQUFrQzs7SUFDbEMsb0RBQXdCOztJQUN4Qix5REFBeUI7O0lBQ3pCLGtEQUFtQjs7SUFDbkIsK0NBQWlFOztJQUNqRSxxREFBc0I7O0lBQ3RCLDBEQUEwQjs7SUFFMUIsZ0RBQWdEOztJQUVoRCw4Q0FBbUI7O0lBRW5CLCtEQUFtRTs7SUFXbkUscURBQXlEOztJQVV6RCwwREFBc0U7O0lBVXRFLHFEQUF3RDs7SUFVeEQsbURBQXNEOztJQVV0RCxnREFBaUQ7O0lBVWpELHNEQUF5RDs7SUFXekQsMkRBQXVFOztJQVd2RSxnREFBcUI7O0lBSXJCLCtDQUF5Qjs7SUFDekIsbURBQXNCOztJQUN0QixtREFBMEI7O0lBQzFCLHVEQUEwQjs7SUFDMUIsMERBQTZCOztJQUM3Qix3REFBMkI7O0lBQzNCLHFEQUEyQjs7SUFFM0IsNkNBeUJFOztJQWNGLGdEQUVDOztJQUVELDZEQUdDOztJQUVELHNEQUVDOztJQUVELHNEQUVDOzs7OztJQTVCVywyQ0FBeUMiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBDb25maWd1cmF0aW9uc2V0dXBTZXJ2aWNlIH0gZnJvbSAnLi8uLi8uLi8uLi8uLi9zZXJ2aWNlcy9zdGFydHVwL2NvbmZpZ3VyYXRpb25zZXR1cC5zZXJ2aWNlJztcclxuaW1wb3J0IHsgSHR0cFBhcmFtcyB9IGZyb20gJ0Bhbmd1bGFyL2NvbW1vbi9odHRwJztcclxuaW1wb3J0IHsgYmFzZUNvZGVzUGF0aCwgU2VydmljZVJlcXVlc3QgfSBmcm9tICcuLy4uLy4uLy4uLy4uL3NlcnZpY2UtcmVzb3VyY2UuY29uc3RhbnQnO1xyXG5pbXBvcnQgeyBJUmVxdWVzdCwgRU1ldGhvZCB9IGZyb20gJy4vLi4vLi4vLi4vLi4vbW9kZWxzL3N0YXJ0dXAvY29uZmlndXJhdGlvbi5tb2RlbCc7XHJcbmltcG9ydCB7IEVMb29rdXBUeXBlLCBNb2RlLCBHcmlkTW9kZSwgQ29kZSB9IGZyb20gJy4vLi4vLi4vLi4vLi4vbW9kZWxzL2xvb2t1cC9sb29rdXAnO1xyXG5pbXBvcnQgeyBDb21wb25lbnQsIE9uSW5pdCwgSW5wdXQsIE91dHB1dCwgRXZlbnRFbWl0dGVyIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcblxyXG5cclxuY29uc3QgR3JpZFN0YXRlUmVxdWVzdDogSVJlcXVlc3QgPSB7XHJcbiAgdXJsOiBiYXNlQ29kZXNQYXRoLnJlcGxhY2UoJ3tjb2RldGFibGV9JywgJ0RPQ1VNRU5UX1RZUEUnKSxcclxuICBtZXRob2R0eXBlOiBFTWV0aG9kLkdFVCxcclxuICBwYXJhbXM6IG5ldyBIdHRwUGFyYW1zKClcclxuICAgIC5zZXQoJ2dyaWRJZCcsICdjb2RlbG9va3VwdGV4dDEnKVxyXG4gICAgLnNldCgnc3RhcnQnLCAnMCcpXHJcbn07XHJcblxyXG5cclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiAnYXNzdXJlY2xhaW1zLWNvbW1vbi1vcmdobG9va3VwLXNlYXJjaCcsXHJcbiAgdGVtcGxhdGVVcmw6ICcuL29yZ2hsb29rdXAtc2VhcmNoLmNvbXBvbmVudC5odG1sJyxcclxuICBzdHlsZVVybHM6IFsnLi9vcmdobG9va3VwLXNlYXJjaC5jb21wb25lbnQuc2NzcyddXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBPcmdobG9va3VwU2VhcmNoQ29tcG9uZW50IGltcGxlbWVudHMgT25Jbml0IHtcclxuICB0ZXh0U2VhcmNoVmFsdWUgPSAnJztcclxuICBzZWFyY2hTcGVjaWZpY0JyYW5jaFZhbHVlID0gZmFsc2U7XHJcbiAgc0Noa0ZpbHRlclZhbHVlID0gZmFsc2U7XHJcbiAgb3JnaExldmVsU2VhcmNoVmFsdWUgPSAwO1xyXG4gIG9yZ2hDaXR5VmFsdWUgPSAnJztcclxuICBzdGF0ZVZhbHVlOiBDb2RlID0geyBJZDogMCwgRGVzYzogJycsIFNob3J0Q29kZTogJycsIFRhYmxlOiAnJyB9O1xyXG4gIG9yZ2haaXBDb2RlVmFsdWUgPSAnJztcclxuICBkZWZhdWx0T3JnaExldmVsVmFsdWUgPSA3O1xyXG5cclxuICBAT3V0cHV0KCkgc2VhcmNoQ2xpY2sgPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuXHJcbiAgQElucHV0KCkgb3JnaExldmVsO1xyXG5cclxuICBAT3V0cHV0KCkgc2VhcmNoU3BlY2lmaWNCcmFuY2hDaGFuZ2UgPSBuZXcgRXZlbnRFbWl0dGVyPGJvb2xlYW4+KCk7XHJcbiAgQElucHV0KClcclxuICBnZXQgc2VhcmNoU3BlY2lmaWNCcmFuY2goKSB7XHJcbiAgICByZXR1cm4gdGhpcy5zZWFyY2hTcGVjaWZpY0JyYW5jaFZhbHVlO1xyXG4gIH1cclxuICBzZXQgc2VhcmNoU3BlY2lmaWNCcmFuY2godmFsdWUpIHtcclxuICAgIHRoaXMuc2VhcmNoU3BlY2lmaWNCcmFuY2hWYWx1ZSA9IHZhbHVlO1xyXG4gICAgdGhpcy5zZWFyY2hTcGVjaWZpY0JyYW5jaENoYW5nZS5lbWl0KHZhbHVlKTtcclxuICB9XHJcblxyXG5cclxuICBAT3V0cHV0KCkgc0Noa0ZpbHRlckNoYW5nZSA9IG5ldyBFdmVudEVtaXR0ZXI8Ym9vbGVhbj4oKTtcclxuICBASW5wdXQoKVxyXG4gIGdldCBzQ2hrRmlsdGVyKCkge1xyXG4gICAgcmV0dXJuIHRoaXMuc0Noa0ZpbHRlclZhbHVlO1xyXG4gIH1cclxuICBzZXQgc0Noa0ZpbHRlcih2YWx1ZSkge1xyXG4gICAgdGhpcy5zQ2hrRmlsdGVyVmFsdWUgPSB2YWx1ZTtcclxuICAgIHRoaXMuc0Noa0ZpbHRlckNoYW5nZS5lbWl0KHZhbHVlKTtcclxuICB9XHJcblxyXG4gIEBPdXRwdXQoKSBvcmdoTGV2ZWxTZWFyY2hDaGFuZ2UgPSBuZXcgRXZlbnRFbWl0dGVyPG51bWJlciB8IHN0cmluZz4oKTtcclxuICBASW5wdXQoKVxyXG4gIGdldCBvcmdoTGV2ZWxTZWFyY2goKSB7XHJcbiAgICByZXR1cm4gdGhpcy5vcmdoTGV2ZWxTZWFyY2hWYWx1ZTtcclxuICB9XHJcbiAgc2V0IG9yZ2hMZXZlbFNlYXJjaCh2YWx1ZSkge1xyXG4gICAgdGhpcy5vcmdoTGV2ZWxTZWFyY2hWYWx1ZSA9IHZhbHVlO1xyXG4gICAgdGhpcy5vcmdoTGV2ZWxTZWFyY2hDaGFuZ2UuZW1pdCh2YWx1ZSk7XHJcbiAgfVxyXG5cclxuICBAT3V0cHV0KCkgdGV4dFNlYXJjaENoYW5nZSA9IG5ldyBFdmVudEVtaXR0ZXI8c3RyaW5nPigpO1xyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IHRleHRTZWFyY2goKSB7XHJcbiAgICByZXR1cm4gdGhpcy50ZXh0U2VhcmNoVmFsdWU7XHJcbiAgfVxyXG4gIHNldCB0ZXh0U2VhcmNoKHZhbHVlKSB7XHJcbiAgICB0aGlzLnRleHRTZWFyY2hWYWx1ZSA9IHZhbHVlO1xyXG4gICAgdGhpcy50ZXh0U2VhcmNoQ2hhbmdlLmVtaXQodmFsdWUpO1xyXG4gIH1cclxuXHJcbiAgQE91dHB1dCgpIG9yZ2hDaXR5Q2hhbmdlID0gbmV3IEV2ZW50RW1pdHRlcjxzdHJpbmc+KCk7XHJcbiAgQElucHV0KClcclxuICBnZXQgb3JnaENpdHkoKSB7XHJcbiAgICByZXR1cm4gdGhpcy5vcmdoQ2l0eVZhbHVlO1xyXG4gIH1cclxuICBzZXQgb3JnaENpdHkodmFsdWUpIHtcclxuICAgIHRoaXMub3JnaENpdHlWYWx1ZSA9IHZhbHVlO1xyXG4gICAgdGhpcy5vcmdoQ2l0eUNoYW5nZS5lbWl0KHZhbHVlKTtcclxuICB9XHJcblxyXG4gIEBPdXRwdXQoKSBzdGF0ZUNoYW5nZSA9IG5ldyBFdmVudEVtaXR0ZXI8Q29kZT4oKTtcclxuICBASW5wdXQoKVxyXG4gIGdldCBzdGF0ZSgpIHtcclxuICAgIHJldHVybiB0aGlzLnN0YXRlVmFsdWU7XHJcbiAgfVxyXG4gIHNldCBzdGF0ZSh2YWx1ZSkge1xyXG4gICAgdGhpcy5zdGF0ZVZhbHVlID0gdmFsdWU7XHJcbiAgICB0aGlzLnN0YXRlQ2hhbmdlLmVtaXQodmFsdWUpO1xyXG4gIH1cclxuXHJcbiAgQE91dHB1dCgpIG9yZ2haaXBDb2RlQ2hhbmdlID0gbmV3IEV2ZW50RW1pdHRlcjxzdHJpbmc+KCk7XHJcbiAgQElucHV0KClcclxuICBnZXQgb3JnaFppcENvZGUoKSB7XHJcbiAgICByZXR1cm4gdGhpcy5vcmdoWmlwQ29kZVZhbHVlO1xyXG4gIH1cclxuICBzZXQgb3JnaFppcENvZGUodmFsdWUpIHtcclxuICAgIHRoaXMub3JnaFppcENvZGVWYWx1ZSA9IHZhbHVlO1xyXG4gICAgdGhpcy5vcmdoWmlwQ29kZUNoYW5nZS5lbWl0KHZhbHVlKTtcclxuICB9XHJcblxyXG5cclxuICBAT3V0cHV0KCkgZGVmYXVsdE9yZ2hMZXZlbENoYW5nZSA9IG5ldyBFdmVudEVtaXR0ZXI8bnVtYmVyIHwgc3RyaW5nPigpO1xyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IGRlZmF1bHRPcmdoTGV2ZWwoKSB7XHJcbiAgICByZXR1cm4gdGhpcy5kZWZhdWx0T3JnaExldmVsVmFsdWU7XHJcbiAgfVxyXG4gIHNldCBkZWZhdWx0T3JnaExldmVsKHZhbHVlKSB7XHJcbiAgICB0aGlzLmRlZmF1bHRPcmdoTGV2ZWxWYWx1ZSA9IHZhbHVlO1xyXG4gICAgdGhpcy5kZWZhdWx0T3JnaExldmVsQ2hhbmdlLmVtaXQodmFsdWUpO1xyXG4gIH1cclxuXHJcblxyXG4gIEBJbnB1dCgpIGFwaVJlc291cmNlO1xyXG5cclxuXHJcblxyXG4gIGxvb2t1cFR5cGUgPSBFTG9va3VwVHlwZTtcclxuICBsb29rdXBNb2RlVHlwZSA9IE1vZGU7XHJcbiAgR3JpZE1vZGVWYWx1ZXMgPSBHcmlkTW9kZTtcclxuICBjbG9uZWROZXh0RGlzYWJsZWQgPSB0cnVlO1xyXG4gIGNsb25lZFRocm91Z2hEaXNhYmxlZCA9IHRydWU7XHJcbiAgZGlzYWJsZUNsb25lVGhyb3VnaCA9IHRydWU7XHJcbiAgZ3JpZFN0YXRlUmVxdWVzdDogSVJlcXVlc3Q7XHJcblxyXG4gIHJlc291cmNlID0ge1xyXG4gICAgYnJhbmNoc2VsZWN0aW9uOiAnUGxlYXNlIHNlbGVjdCBhIEJyYW5jaC4nLFxyXG4gICAgY2xvbmVsZXZlbHNlbGVjdGlvbjogJ1BsZWFzZSBzZWxlY3QgYSBsZXZlbCBmb3Igd2hpY2ggY2xvbmluZyBoYXMgdG8gYmUgcGVyZm9ybWVkLicsXHJcbiAgICBjbG9uZXN1Y2Nlc3M6ICdDbG9uaW5nIERvbmUgU3VjY2Vzc2Z1bGx5LicsXHJcbiAgICBpbmNvcnJlY3RjaGlsZGFkZDogJ05vIENoaWxkIG5vZGUgY2FuIGJlIGFkZGVkIHRvIHRoZSBEZXBhcnRtZW50IGxldmVsLicsXHJcbiAgICBpbmNvcnJlY3Rub2Rlc2VsZWN0OiBgUHJvcGVyIExldmVsIG5lZWQgdG8gYmUgc2VsZWN0ZWQgaW4gT3JnIEhpZXJhcmNoeVxyXG4gICAgICB0cmVlIHZpZXcgZm9yIENsb25pbmcuYCxcclxuICAgIGxibENpdHk6ICdDaXR5JywgbGJsQ2xvbmVOeHRMZXZlbDogJ0Nsb25lIFRvIE5leHQgTGV2ZWwnLFxyXG4gICAgbGJsQ2xvbmVUaHJvdWdoTGV2ZWw6ICdDbG9uZSBUaHJvdWdoIExldmVsJyxcclxuICAgIGxibERlZmF1bHRFeHBhbnNpb246ICdEZWZhdWx0IEV4cGFuc2lvbiBMZXZlbCBmb3IgTGlzdCcsXHJcbiAgICBsYmxGaWx0ZXJFZmZlY3RpdmVEYXRlOiAnRmlsdGVyIGJ5IEVmZmVjdGl2ZSBEYXRlJyxcclxuICAgIGxibGZpbHRlck9yZ0hpZXJhcmNoeTogJ1RyZWUgVmlldyBmaWx0ZXInLFxyXG4gICAgbGJsTG9hZGxldmVsOiAnTG9hZCBUbyBMZXZlbCcsXHJcbiAgICBsYmxvcmdhbml6YXRpb25oaWVyYXJjaHk6ICdPcmcgSGllcmFyY2h5IE9wdGlvbnMnLFxyXG4gICAgbGJsT3JnSGllcmFyY2h5Q2xvbmluZzogJ0Nsb25pbmcnLCBsYmxTZWFyY2hPcmdIaWVyYXJjaHk6ICdTZWFyY2gnLFxyXG4gICAgbGJsU2VhcmNoU2VsZWN0ZWRCcmFuY2g6ICdTZWFyY2ggV2l0aGluIFNlbGVjdGVkIEJyYW5jaCcsXHJcbiAgICBsYmxTZWFyY2hTcGVjaWZpYzogJ1NlYXJjaCBTcGVjaWZpYyBMZXZlbCcsXHJcbiAgICBsYmxTZWFyY2hTdHJpbmc6ICdTdHJpbmcgdG8gU2VhcmNoJywgbGJsU3RhdGU6ICdTdGF0ZScsXHJcbiAgICBsYmxTdGF0ZWJ0bjogJ1N0YXRlJywgbGJsWmlwQ29kZTogJ1ppcCBDb2RlJyxcclxuICAgIG5vbm9kZXNlbGVjdDogJ05vIE5vZGUgU2VsZWN0ZWQnLFxyXG4gICAgc2VsZWN0bm9kZWVkaXQ6ICdQbGVhc2Ugc2VsZWN0IGEgbm9kZSB0byBlZGl0LicsXHJcbiAgICB0dGFkdmFuY2VzZWFyY2g6ICdBZHZhbmNlIFNlYXJjaCcsIHR0Y2xvbmU6ICdDbG9uZScsXHJcbiAgICB0dGNvbXBsZXRlOiAnQ29tcGxldGUnLCB0dGVkaXQ6ICdFZGl0JywgdHRncmlkdmlldzogJ0dyaWR2aWV3JyxcclxuICAgIHR0bmV3OiAnTmV3JywgdHRwcmludDogJ1ByaW50JywgdHRyZXNldDogJ1Jlc2V0JywgdHRzZWFyY2g6ICdTZWFyY2gnLFxyXG4gICAgdHR0cmVldmlldzogJ1RyZWV2aWV3J1xyXG4gIH07XHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSBjb25maWc6IENvbmZpZ3VyYXRpb25zZXR1cFNlcnZpY2UpIHtcclxuICAgIGNvbnN0IHVybEkgPSB0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlLlNFUlZFUltTZXJ2aWNlUmVxdWVzdC5SRVNPVVJDRVNFUlZFUl0gKyBHcmlkU3RhdGVSZXF1ZXN0LnVybDtcclxuXHJcbiAgICB0aGlzLmdyaWRTdGF0ZVJlcXVlc3QgPSB7XHJcbiAgICAgIHVybDogdXJsSSxcclxuICAgICAgbWV0aG9kdHlwZTogR3JpZFN0YXRlUmVxdWVzdC5tZXRob2R0eXBlLFxyXG4gICAgICBwYXJhbXM6IEdyaWRTdGF0ZVJlcXVlc3QucGFyYW1zXHJcbiAgICB9O1xyXG4gIH1cclxuXHJcbiAgbmdPbkluaXQoKSB7XHJcbiAgfVxyXG5cclxuICBjbG9uZXRvTmV4dCA9ICgpID0+IHtcclxuXHJcbiAgfVxyXG5cclxuICBkZWZhdWx0T3JnaExldmVsQ2hhbmdlRm4gPSAodmFsdWUpID0+IHtcclxuICAgIHRoaXMuc2VhcmNoQ2xpY2suZW1pdCgwKTtcclxuICAgIHRoaXMuZGVmYXVsdE9yZ2hMZXZlbCA9IHZhbHVlO1xyXG4gIH1cclxuXHJcbiAgb3JnaExldmVsU2VhcmNoRm4gPSAodmFsdWUpID0+IHtcclxuICAgIHRoaXMub3JnaExldmVsU2VhcmNoID0gdmFsdWU7XHJcbiAgfVxyXG5cclxuICBjbG9uZVRocm91Z2hMZXZlbCA9ICgpID0+IHtcclxuXHJcbiAgfVxyXG5cclxufVxyXG4iXX0=