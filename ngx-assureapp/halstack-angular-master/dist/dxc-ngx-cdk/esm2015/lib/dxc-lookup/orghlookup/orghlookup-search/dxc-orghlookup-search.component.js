import { ConfigurationsetupService } from './../../../services/startup/configurationsetup.service';
import { HttpParams } from '@angular/common/http';
import { baseCodesPath, ServiceRequest, baseGridStatePath, baseResourcePath } from './../../../service-resource.constant';
import { EMethod } from './../../../models/startup/configuration.model';
import { ELookupType, Mode, GridMode } from './../../../models/lookup/lookup';
import { Component, Input, Output, EventEmitter, HostListener } from '@angular/core';
const ResourceRequest = {
    url: '',
    methodtype: EMethod.GET
};
const GridStateRequest = {
    url: baseCodesPath.replace('{codetable}', 'DOCUMENT_TYPE'),
    methodtype: EMethod.GET,
    params: new HttpParams()
        .set('gridId', 'codelookuptext1')
        .set('start', '0')
};
const stateCodeRequest = {
    url: '',
    methodtype: EMethod.GET,
};
export var SEARCHEVENT;
(function (SEARCHEVENT) {
    SEARCHEVENT[SEARCHEVENT["DEFAULTLEVEl"] = 0] = "DEFAULTLEVEl";
    SEARCHEVENT[SEARCHEVENT["SPECIFICBRANCH"] = 1] = "SPECIFICBRANCH";
})(SEARCHEVENT || (SEARCHEVENT = {}));
export class DxcOrghlookupSearchComponent {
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
        this.clonetoNext = () => {
        };
        this.controlEvent = (controlName, value) => {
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
        };
        this.orghLevelSearchFn = (value) => {
            this.orghLevelSearch = value;
        };
        this.cloneThroughLevel = () => {
        };
        this.resetSearch = () => {
            this.orghCity = '';
            this.orghZipCode = '';
            this.textSearch = '';
            const defaultlevelCode = this.defaultParamsConfiguration.get('defaultlevel') !== null ?
                this.defaultParamsConfiguration.get('defaultlevel') : '';
            for (let i = 0; i < this.orghLevel.length; i++) {
                const l = this.orghLevel[i];
                if (defaultlevelCode.toLowerCase() === l.shortCode.toLowerCase()) {
                    this.defaultOrghLevel = l.value;
                    break;
                }
            }
            const allowedlevelCode = this.defaultParamsConfiguration.get('allowedlevel') !== null ?
                this.defaultParamsConfiguration.get('allowedlevel') : 'DT';
            // tslint:disable-next-line: prefer-for-of
            for (let i = 0; i < this.orghLevel.length; i++) {
                const l = this.orghLevel[i];
                if (allowedlevelCode.toLowerCase() === l.shortCode.toLowerCase()) {
                    //this.allowedlevel = l.value;
                }
            }
            this.stateValue = { id: 0, desc: '', shortCode: '', table: '' };
            // this.effdatefilter = false;
            //this.searchSpecificBranch = false;
        };
        let url = '';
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
    get searchSpecificBranch() {
        return this.searchSpecificBranchValue;
    }
    set searchSpecificBranch(value) {
        this.searchSpecificBranchValue = value;
        this.searchSpecificBranchChange.emit(value);
    }
    get sChkFilter() {
        return this.sChkFilterValue;
    }
    set sChkFilter(value) {
        this.sChkFilterValue = value;
        this.sChkFilterChange.emit(value);
    }
    get orghLevelSearch() {
        return this.orghLevelSearchValue;
    }
    set orghLevelSearch(value) {
        this.orghLevelSearchValue = value;
        this.orghLevelSearchChange.emit(value);
    }
    get textSearch() {
        return this.textSearchValue;
    }
    set textSearch(value) {
        this.textSearchValue = value;
        this.textSearchChange.emit(value);
    }
    get orghCity() {
        return this.orghCityValue;
    }
    set orghCity(value) {
        this.orghCityValue = value;
        this.orghCityChange.emit(value);
    }
    get state() {
        return this.stateValue;
    }
    set state(value) {
        this.stateValue = value;
        this.stateChange.emit(value);
    }
    get orghZipCode() {
        return this.orghZipCodeValue;
    }
    set orghZipCode(value) {
        this.orghZipCodeValue = value;
        this.orghZipCodeChange.emit(value);
    }
    get defaultOrghLevel() {
        return this.defaultOrghLevelValue;
    }
    set defaultOrghLevel(value) {
        this.defaultOrghLevelValue = value;
        this.defaultOrghLevelChange.emit(value);
    }
    ngOnInit() {
    }
    SearchMain() {
        this.searchMainClick.emit();
    }
    onkeyup() {
        this.escapeClose.emit();
    }
}
DxcOrghlookupSearchComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-orghlookup-search',
                template: "<div class=\"panel panel-info\" panel-class=\"panel-info\" is-open=\"isAccordianOpen\">\r\n\r\n  <div class=\"mb-2 mt-2 btnhieght\">\r\n    <dxc-button  size=\"small\" mode=\"secondary\" id=\"search\" [title]=\"resource?.ttsearch.description\" (onClick)=\"SearchMain()\">\r\n      <dxc-button-icon>\r\n        <span class=\"icon-dxc-wrapper\">\r\n          <mat-icon class=\"mat-icon material-icons\">search</mat-icon>\r\n        </span>\r\n      </dxc-button-icon>\r\n    </dxc-button>\r\n    <dxc-button  size=\"small\" mode=\"secondary\" id=\"resetsearch\" [title]=\"resource?.ttreset.description\" (onClick)=\"resetSearch()\">\r\n      <dxc-button-icon>\r\n        <span class=\"icon-dxc-wrapper\">\r\n          <mat-icon class=\"mat-icon material-icons\">restore</mat-icon>\r\n        </span>\r\n      </dxc-button-icon>\r\n    </dxc-button>\r\n  </div>\r\n  <div>\r\n    <div class=\"row panel-heading active\" tabindex=\"0\">\r\n      <label>{{resource?.lblorganizationhierarchy.description}}\r\n      </label>\r\n    </div>\r\n    <div class=\"row\">\r\n      <div class=\"col-md-12 ng-binding\" style=\"font-size:12px;float:left;font-weight:700;\r\n        color:#1f74ad;background-color:#f0f8ff;\">\r\n        {{resource?.lblfilterOrgHierarchy.description}}</div>\r\n    </div>\r\n    <div class=\"row\">\r\n      <div class=\"form-group col-md-3\">\r\n        <dxc-label id=\"lbl_lblDefaultExpansion\" [text]=\"resource?.lblDefaultExpansion.description\"></dxc-label>\r\n        <div>\r\n          <!-- arialabelledby=\"lbl_lblDefaultExpansion\"-->\r\n          <dxc-select [customHandler]=\"false\" labelPosition=\"after\" [value]=\"defaultOrghLevel\"\r\n            (onChange)=\"controlEvent('defaultorghlevel', $event)\" [disabled]=\"defaultOrghLevelDisabled\">\r\n            <dxc-select-option *ngFor=\"let level of orghLevel\" value=\"{{level.value}}\" label=\"{{level.label}}\">\r\n            </dxc-select-option>\r\n          </dxc-select>\r\n        </div>\r\n      </div>\r\n    </div>\r\n    <div class=\"row\">\r\n      <div class=\"col-md-12 ng-binding\" style=\"font-size:12px;float:left;font-weight:700;\r\n        color:#1f74ad;background-color:#f0f8ff;\">\r\n        {{resource?.lblSearchOrgHierarchy.description}}</div>\r\n    </div>\r\n    <div class=\"row\">\r\n      <div class=\"form-group col-md-3\">\r\n        <dxc-label id=\"lbl_lblSearchSelectedBranch\" [text]=\"resource?.lblSearchSelectedBranch.description\"></dxc-label>\r\n        <div>\r\n          <!-- arialabelledby=\"lbl_lblSearchSelectedBranch\" -->\r\n          <dxc-checkbox labelPosition=\"after\" [(checked)]=\"searchSpecificBranch\"\r\n            (OnChange)=\"controlEvent('searchSpecificBranch', $event)\" [disabled]=\"searchSpecificBranchDisabled\">\r\n          </dxc-checkbox>\r\n        </div>\r\n      </div>\r\n      <div class=\"form-group col-md-3\">\r\n        <dxc-label id=\"lbl_lblFilterEffectiveDate\" [text]=\"resource?.lblFilterEffectiveDate.description\"></dxc-label>\r\n        <div>\r\n          <!--arialabelledby=\"lbl_lblFilterEffectiveDate\"-->\r\n          <dxc-checkbox labelPosition=\"after\" [(checked)]=\"sChkFilter\">\r\n          </dxc-checkbox>\r\n        </div>\r\n      </div>\r\n      <div class=\"form-group col-md-3\">\r\n        <dxc-label id=\"lbl_lblSearchSpecific\" [text]=\"resource?.lblSearchSpecific.description\"></dxc-label>\r\n        <div>\r\n          <!-- arialabelledby=\"lbl_lblSearchSpecific\" [options]=\"orghLevel\" -->\r\n          <dxc-select [customHandler]=\"false\" labelPosition=\"after\" [value]=\"orghLevelSearch\"\r\n            (onChange)=\"orghLevelSearchFn($event)\" [disabled]=\"orghLevelSearchDisabled\">\r\n            <dxc-select-option *ngFor=\"let level of orghLevel\" value=\"{{level.value}}\" label=\"{{level.label}}\">\r\n            </dxc-select-option>\r\n          </dxc-select>\r\n        </div>\r\n      </div>\r\n    </div>\r\n    <div class=\"row\">\r\n      <div class=\"form-group col-md-3\">\r\n        <dxc-label id=\"lbl_lblSearchString\" [text]=\"resource?.lblSearchString.description\"></dxc-label>\r\n        <div>\r\n          <!-- arialabelledby=\"lbl_lblSearchString\" -->\r\n          <dxc-input-text size=\"fillParent\" [(value)]=\"textSearch\"></dxc-input-text>\r\n        </div>\r\n      </div>\r\n      <div class=\"form-group col-md-3\">\r\n        <dxc-label id=\"lbl_lblCity\" [text]=\"resource?.lblCity.description\"></dxc-label>\r\n        <div>\r\n          <!-- arialabelledby=\"lbl_lblCity\" -->\r\n          <dxc-input-text size=\"fillParent\" [(value)]=\"orghCity\"></dxc-input-text>\r\n        </div>\r\n      </div>\r\n      <div class=\"form-group col-md-3\">\r\n        <dxc-label [text]=\"resource?.lblState.description\"></dxc-label>\r\n        <div>\r\n          <dxc-code-lookup [mode]=\"lookupModeType.GRID\" [label]=\"resource?.lblState.description\"\r\n            [gridmode]=\"GridModeValues.MODAl\" [lookuptype]=\"lookupType.SINGLE\" [(result)]=\"state\"\r\n            [gridstaterequest]=\"gridStateRequest\" [sourcerequest]=\"stateCodeRequest\"\r\n            [resourcerequest]=\"resourceRequest\"></dxc-code-lookup>\r\n        </div>\r\n      </div>\r\n      <div class=\"form-group col-md-3\">\r\n        <dxc-label id=\"lbl_lblZipCode\" [text]=\"resource?.lblZipCode.description\"></dxc-label>\r\n        <div>\r\n          <!-- arialabelledby=\"lbl_lblZipCode\"  -->\r\n          <dxc-input-text [(value)]=\"orghZipCode\"></dxc-input-text>\r\n        </div>\r\n      </div>\r\n    </div>\r\n  </div>\r\n</div>\r\n",
                styles: [""]
            },] }
];
DxcOrghlookupSearchComponent.ctorParameters = () => [
    { type: ConfigurationsetupService }
];
DxcOrghlookupSearchComponent.propDecorators = {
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLW9yZ2hsb29rdXAtc2VhcmNoLmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJDOi9Qcm9qZWN0L0Fzc3VyZUNsYWltc0Rldi9Bc3N1cmVDbGFpbXNEZXYvbmd4LWFzc3VyZWFwcC9oYWxzdGFjay1hbmd1bGFyLW1hc3Rlci9wcm9qZWN0cy9keGMtbmd4LWNkay9zcmMvIiwic291cmNlcyI6WyJsaWIvZHhjLWxvb2t1cC9vcmdobG9va3VwL29yZ2hsb29rdXAtc2VhcmNoL2R4Yy1vcmdobG9va3VwLXNlYXJjaC5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUEsT0FBTyxFQUFFLHlCQUF5QixFQUFFLE1BQU0sd0RBQXdELENBQUM7QUFDbkcsT0FBTyxFQUFFLFVBQVUsRUFBRSxNQUFNLHNCQUFzQixDQUFDO0FBQ2xELE9BQU8sRUFBRSxhQUFhLEVBQUUsY0FBYyxFQUFFLGlCQUFpQixFQUFFLGdCQUFnQixFQUFFLE1BQU0sc0NBQXNDLENBQUM7QUFDMUgsT0FBTyxFQUFZLE9BQU8sRUFBRSxNQUFNLCtDQUErQyxDQUFDO0FBQ2xGLE9BQU8sRUFBRSxXQUFXLEVBQUUsSUFBSSxFQUFFLFFBQVEsRUFBUSxNQUFNLGlDQUFpQyxDQUFDO0FBQ3BGLE9BQU8sRUFBRSxTQUFTLEVBQVUsS0FBSyxFQUFFLE1BQU0sRUFBRSxZQUFZLEVBQUUsWUFBWSxFQUFFLE1BQU0sZUFBZSxDQUFDO0FBRzdGLE1BQU0sZUFBZSxHQUFhO0lBQ2hDLEdBQUcsRUFBRSxFQUFFO0lBQ1AsVUFBVSxFQUFFLE9BQU8sQ0FBQyxHQUFHO0NBQ3hCLENBQUM7QUFHRixNQUFNLGdCQUFnQixHQUFhO0lBQ2pDLEdBQUcsRUFBRSxhQUFhLENBQUMsT0FBTyxDQUFDLGFBQWEsRUFBRSxlQUFlLENBQUM7SUFDMUQsVUFBVSxFQUFFLE9BQU8sQ0FBQyxHQUFHO0lBQ3ZCLE1BQU0sRUFBRSxJQUFJLFVBQVUsRUFBRTtTQUNyQixHQUFHLENBQUMsUUFBUSxFQUFFLGlCQUFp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UixDQUFDO0lBb0JELFVBQVU7UUFDUixJQUFJLENBQUMsZUFBZSxDQUFDLElBQUksRUFBRSxDQUFDO0lBQzlCLENBQUM7SUF1Q0QsT0FBTztRQUNMLElBQUksQ0FBQyxXQUFXLENBQUMsSUFBSSxFQUFFLENBQUM7SUFDMUIsQ0FBQzs7O1lBak5GLFNBQVMsU0FBQztnQkFDVCxRQUFRLEVBQUUsdUJBQXVCO2dCQUNqQyxxN0tBQXFEOzthQUV0RDs7O1lBckNRLHlCQUF5Qjs7OzBCQXlEL0IsS0FBSzt1QkFDTCxLQUFLOzJDQUNMLEtBQUs7dUNBQ0wsS0FBSztzQ0FDTCxLQUFLOzBCQUNMLE1BQU07OEJBQ04sTUFBTTswQkFDTixNQUFNO3dCQUVOLEtBQUs7eUNBRUwsTUFBTTttQ0FDTixLQUFLOytCQVVMLE1BQU07eUJBQ04sS0FBSztvQ0FTTCxNQUFNOzhCQUNOLEtBQUs7K0JBU0wsTUFBTTt5QkFDTixLQUFLOzZCQVNMLE1BQU07dUJBQ04sS0FBSzswQkFTTCxNQUFNO29CQUNOLEtBQUs7Z0NBU0wsTUFBTTswQkFDTixLQUFLO3FDQVVMLE1BQU07K0JBQ04sS0FBSztzQkFrR0wsWUFBWSxTQUFDLG9CQUFvQiIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IENvbmZpZ3VyYXRpb25zZXR1cFNlcnZpY2UgfSBmcm9tICcuLy4uLy4uLy4uL3NlcnZpY2VzL3N0YXJ0dXAvY29uZmlndXJhdGlvbnNldHVwLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBIdHRwUGFyYW1zIH0gZnJvbSAnQGFuZ3VsYXIvY29tbW9uL2h0dHAnO1xyXG5pbXBvcnQgeyBiYXNlQ29kZXNQYXRoLCBTZXJ2aWNlUmVxdWVzdCwgYmFzZUdyaWRTdGF0ZVBhdGgsIGJhc2VSZXNvdXJjZVBhdGggfSBmcm9tICcuLy4uLy4uLy4uL3NlcnZpY2UtcmVzb3VyY2UuY29uc3RhbnQnO1xyXG5pbXBvcnQgeyBJUmVxdWVzdCwgRU1ldGhvZCB9IGZyb20gJy4vLi4vLi4vLi4vbW9kZWxzL3N0YXJ0dXAvY29uZmlndXJhdGlvbi5tb2RlbCc7XHJcbmltcG9ydCB7IEVMb29rdXBUeXBlLCBNb2RlLCBHcmlkTW9kZSwgQ29kZSB9IGZyb20gJy4vLi4vLi4vLi4vbW9kZWxzL2xvb2t1cC9sb29rdXAnO1xyXG5pbXBvcnQgeyBDb21wb25lbnQsIE9uSW5pdCwgSW5wdXQsIE91dHB1dCwgRXZlbnRFbWl0dGVyLCBIb3N0TGlzdGVuZXIgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgT2JzZXJ2YWJsZSB9IGZyb20gJ3J4anMnO1xyXG5cclxuY29uc3QgUmVzb3VyY2VSZXF1ZXN0OiBJUmVxdWVzdCA9IHtcclxuICB1cmw6ICcnLFxyXG4gIG1ldGhvZHR5cGU6IEVNZXRob2QuR0VUXHJcbn07XHJcblxyXG5cclxuY29uc3QgR3JpZFN0YXRlUmVxdWVzdDogSVJlcXVlc3QgPSB7XHJcbiAgdXJsOiBiYXNlQ29kZXNQYXRoLnJlcGxhY2UoJ3tjb2RldGFibGV9JywgJ0RPQ1VNRU5UX1RZUEUnKSxcclxuICBtZXRob2R0eXBlOiBFTWV0aG9kLkdFVCxcclxuICBwYXJhbXM6IG5ldyBIdHRwUGFyYW1zKClcclxuICAgIC5zZXQoJ2dyaWRJZCcsICdjb2RlbG9va3VwdGV4dDEnKVxyXG4gICAgLnNldCgnc3RhcnQnLCAnMCcpXHJcbn07XHJcblxyXG5jb25zdCBzdGF0ZUNvZGVSZXF1ZXN0OiBJUmVxdWVzdCA9IHtcclxuICB1cmw6ICcnLFxyXG4gIG1ldGhvZHR5cGU6IEVNZXRob2QuR0VULFxyXG59O1xyXG5cclxuXHJcbmV4cG9ydCBlbnVtIFNFQVJDSEVWRU5UIHtcclxuICBERUZBVUxUTEVWRWwsXHJcbiAgU1BFQ0lGSUNCUkFOQ0hcclxufVxyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6ICdkeGMtb3JnaGxvb2t1cC1zZWFyY2gnLFxyXG4gIHRlbXBsYXRlVXJsOiAnLi9keGMtb3JnaGxvb2t1cC1zZWFyY2guY29tcG9uZW50Lmh0bWwnLFxyXG4gIHN0eWxlVXJsczogWycuL2R4Yy1vcmdobG9va3VwLXNlYXJjaC5jb21wb25lbnQuc2NzcyddXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEeGNPcmdobG9va3VwU2VhcmNoQ29tcG9uZW50IGltcGxlbWVudHMgT25Jbml0IHtcclxuICB0ZXh0U2VhcmNoVmFsdWUgPSAnJztcclxuICBzZWFyY2hTcGVjaWZpY0JyYW5jaFZhbHVlID0gZmFsc2U7XHJcbiAgc0Noa0ZpbHRlclZhbHVlID0gZmFsc2U7XHJcbiAgb3JnaExldmVsU2VhcmNoVmFsdWUgPSAwO1xyXG4gIG9yZ2hDaXR5VmFsdWUgPSAnJztcclxuICBzdGF0ZVZhbHVlOiBDb2RlID0geyBpZDogMCwgZGVzYzogJycsIHNob3J0Q29kZTogJycsIHRhYmxlOiAnJyB9O1xyXG4gIG9yZ2haaXBDb2RlVmFsdWUgPSAnJztcclxuICBkZWZhdWx0T3JnaExldmVsVmFsdWU7XHJcbiAgbG9va3VwVHlwZSA9IEVMb29rdXBUeXBlO1xyXG4gIGxvb2t1cE1vZGVUeXBlID0gTW9kZTtcclxuICBHcmlkTW9kZVZhbHVlcyA9IEdyaWRNb2RlO1xyXG4gIGNsb25lZE5leHREaXNhYmxlZCA9IHRydWU7XHJcbiAgY2xvbmVkVGhyb3VnaERpc2FibGVkID0gdHJ1ZTtcclxuICBkaXNhYmxlQ2xvbmVUaHJvdWdoID0gdHJ1ZTtcclxuICBncmlkU3RhdGVSZXF1ZXN0OiBJUmVxdWVzdCA9IEdyaWRTdGF0ZVJlcXVlc3Q7XHJcbiAgc3RhdGVDb2RlUmVxdWVzdDogSVJlcXVlc3QgPSBzdGF0ZUNvZGVSZXF1ZXN0O1xyXG4gIHJlc291cmNlUmVxdWVzdDogSVJlcXVlc3QgPSBSZXNvdXJjZVJlcXVlc3Q7XHJcbiAgZGVmYXVsdFBhcmFtc0NvbmZpZ3VyYXRpb24gPSBuZXcgSHR0cFBhcmFtcygpO1xyXG4gIEBJbnB1dCgpIGFwaVJlc291cmNlO1xyXG4gIEBJbnB1dCgpIHJlc291cmNlOiBhbnk7XHJcbiAgQElucHV0KCkgc2VhcmNoU3BlY2lmaWNCcmFuY2hEaXNhYmxlZCA9IGZhbHNlO1xyXG4gIEBJbnB1dCgpIGRlZmF1bHRPcmdoTGV2ZWxEaXNhYmxlZCA9IGZhbHNlO1xyXG4gIEBJbnB1dCgpIG9yZ2hMZXZlbFNlYXJjaERpc2FibGVkID0gZmFsc2U7XHJcbiAgQE91dHB1dCgpIHNlYXJjaENsaWNrID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcbiAgQE91dHB1dCgpIHNlYXJjaE1haW5DbGljayA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG4gIEBPdXRwdXQoKSBlc2NhcGVDbG9zZSA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG5cclxuICBASW5wdXQoKSBvcmdoTGV2ZWw7XHJcblxyXG4gIEBPdXRwdXQoKSBzZWFyY2hTcGVjaWZpY0JyYW5jaENoYW5nZSA9IG5ldyBFdmVudEVtaXR0ZXI8Ym9vbGVhbj4oKTtcclxuICBASW5wdXQoKVxyXG4gIGdldCBzZWFyY2hTcGVjaWZpY0JyYW5jaCgpIHtcclxuICAgIHJldHVybiB0aGlzLnNlYXJjaFNwZWNpZmljQnJhbmNoVmFsdWU7XHJcbiAgfVxyXG4gIHNldCBzZWFyY2hTcGVjaWZpY0JyYW5jaCh2YWx1ZSkge1xyXG4gICAgdGhpcy5zZWFyY2hTcGVjaWZpY0JyYW5jaFZhbHVlID0gdmFsdWU7XHJcbiAgICB0aGlzLnNlYXJjaFNwZWNpZmljQnJhbmNoQ2hhbmdlLmVtaXQodmFsdWUpO1xyXG4gIH1cclxuXHJcblxyXG4gIEBPdXRwdXQoKSBzQ2hrRmlsdGVyQ2hhbmdlID0gbmV3IEV2ZW50RW1pdHRlcjxib29sZWFuPigpO1xyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IHNDaGtGaWx0ZXIoKSB7XHJcbiAgICByZXR1cm4gdGhpcy5zQ2hrRmlsdGVyVmFsdWU7XHJcbiAgfVxyXG4gIHNldCBzQ2hrRmlsdGVyKHZhbHVlKSB7XHJcbiAgICB0aGlzLnNDaGtGaWx0ZXJWYWx1ZSA9IHZhbHVlO1xyXG4gICAgdGhpcy5zQ2hrRmlsdGVyQ2hhbmdlLmVtaXQodmFsdWUpO1xyXG4gIH1cclxuXHJcbiAgQE91dHB1dCgpIG9yZ2hMZXZlbFNlYXJjaENoYW5nZSA9IG5ldyBFdmVudEVtaXR0ZXI8bnVtYmVyIHwgc3RyaW5nPigpO1xyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IG9yZ2hMZXZlbFNlYXJjaCgpIHtcclxuICAgIHJldHVybiB0aGlzLm9yZ2hMZXZlbFNlYXJjaFZhbHVlO1xyXG4gIH1cclxuICBzZXQgb3JnaExldmVsU2VhcmNoKHZhbHVlKSB7XHJcbiAgICB0aGlzLm9yZ2hMZXZlbFNlYXJjaFZhbHVlID0gdmFsdWU7XHJcbiAgICB0aGlzLm9yZ2hMZXZlbFNlYXJjaENoYW5nZS5lbWl0KHZhbHVlKTtcclxuICB9XHJcblxyXG4gIEBPdXRwdXQoKSB0ZXh0U2VhcmNoQ2hhbmdlID0gbmV3IEV2ZW50RW1pdHRlcjxzdHJpbmc+KCk7XHJcbiAgQElucHV0KClcclxuICBnZXQgdGV4dFNlYXJjaCgpIHtcclxuICAgIHJldHVybiB0aGlzLnRleHRTZWFyY2hWYWx1ZTtcclxuICB9XHJcbiAgc2V0IHRleHRTZWFyY2godmFsdWUpIHtcclxuICAgIHRoaXMudGV4dFNlYXJjaFZhbHVlID0gdmFsdWU7XHJcbiAgICB0aGlzLnRleHRTZWFyY2hDaGFuZ2UuZW1pdCh2YWx1ZSk7XHJcbiAgfVxyXG5cclxuICBAT3V0cHV0KCkgb3JnaENpdHlDaGFuZ2UgPSBuZXcgRXZlbnRFbWl0dGVyPHN0cmluZz4oKTtcclxuICBASW5wdXQoKVxyXG4gIGdldCBvcmdoQ2l0eSgpIHtcclxuICAgIHJldHVybiB0aGlzLm9yZ2hDaXR5VmFsdWU7XHJcbiAgfVxyXG4gIHNldCBvcmdoQ2l0eSh2YWx1ZSkge1xyXG4gICAgdGhpcy5vcmdoQ2l0eVZhbHVlID0gdmFsdWU7XHJcbiAgICB0aGlzLm9yZ2hDaXR5Q2hhbmdlLmVtaXQodmFsdWUpO1xyXG4gIH1cclxuXHJcbiAgQE91dHB1dCgpIHN0YXRlQ2hhbmdlID0gbmV3IEV2ZW50RW1pdHRlcjxDb2RlPigpO1xyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IHN0YXRlKCkge1xyXG4gICAgcmV0dXJuIHRoaXMuc3RhdGVWYWx1ZTtcclxuICB9XHJcbiAgc2V0IHN0YXRlKHZhbHVlKSB7XHJcbiAgICB0aGlzLnN0YXRlVmFsdWUgPSB2YWx1ZTtcclxuICAgIHRoaXMuc3RhdGVDaGFuZ2UuZW1pdCh2YWx1ZSk7XHJcbiAgfVxyXG5cclxuICBAT3V0cHV0KCkgb3JnaFppcENvZGVDaGFuZ2UgPSBuZXcgRXZlbnRFbWl0dGVyPHN0cmluZz4oKTtcclxuICBASW5wdXQoKVxyXG4gIGdldCBvcmdoWmlwQ29kZSgpIHtcclxuICAgIHJldHVybiB0aGlzLm9yZ2haaXBDb2RlVmFsdWU7XHJcbiAgfVxyXG4gIHNldCBvcmdoWmlwQ29kZSh2YWx1ZSkge1xyXG4gICAgdGhpcy5vcmdoWmlwQ29kZVZhbHVlID0gdmFsdWU7XHJcbiAgICB0aGlzLm9yZ2haaXBDb2RlQ2hhbmdlLmVtaXQodmFsdWUpO1xyXG4gIH1cclxuXHJcblxyXG4gIEBPdXRwdXQoKSBkZWZhdWx0T3JnaExldmVsQ2hhbmdlID0gbmV3IEV2ZW50RW1pdHRlcjxudW1iZXIgfCBzdHJpbmc+KCk7XHJcbiAgQElucHV0KClcclxuICBnZXQgZGVmYXVsdE9yZ2hMZXZlbCgpIHtcclxuICAgIHJldHVybiB0aGlzLmRlZmF1bHRPcmdoTGV2ZWxWYWx1ZTtcclxuICB9XHJcbiAgc2V0IGRlZmF1bHRPcmdoTGV2ZWwodmFsdWUpIHtcclxuICAgIHRoaXMuZGVmYXVsdE9yZ2hMZXZlbFZhbHVlID0gdmFsdWU7XHJcbiAgICB0aGlzLmRlZmF1bHRPcmdoTGV2ZWxDaGFuZ2UuZW1pdCh2YWx1ZSk7XHJcbiAgfVxyXG5cclxuXHJcblxyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgY29uZmlnOiBDb25maWd1cmF0aW9uc2V0dXBTZXJ2aWNlKSB7XHJcbiAgICBsZXQgdXJsID0gJyc7XHJcbiAgICBsZXQgc2VydmVyID0gJyc7XHJcblxyXG4gICAgc2VydmVyID0gdGhpcy5jb25maWcuZ2V0U2VydmVyXHJcbiAgICAgIChTZXJ2aWNlUmVxdWVzdC5DT0RFU0VSVkVSLCB0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlKTtcclxuICAgIHVybCA9IHNlcnZlciArICcvJyArIGJhc2VDb2Rlc1BhdGgucmVwbGFjZSgne2NvZGV0YWJsZX0nLCAnc3RhdGVzJyk7XHJcbiAgICB0aGlzLnN0YXRlQ29kZVJlcXVlc3QudXJsID0gdXJsO1xyXG5cclxuICAgIHVybCA9ICcnO1xyXG4gICAgc2VydmVyID0gdGhpcy5jb25maWcuZ2V0U2VydmVyXHJcbiAgICAgIChTZXJ2aWNlUmVxdWVzdC5SRVNPVVJDRVNFUlZFUiwgdGhpcy5jb25maWcuY29uZmlnc2VydmljZSk7XHJcblxyXG4gICAgdXJsID0gc2VydmVyXHJcbiAgICAgICsgJy8nICsgYmFzZUdyaWRTdGF0ZVBhdGgucmVwbGFjZSgne2dyaWRpZH0nLCAnY29kZWxvb2t1cHRleHRuZXcnKTtcclxuICAgIHRoaXMuZ3JpZFN0YXRlUmVxdWVzdC51cmwgPSB1cmw7XHJcblxyXG4gICAgdXJsID0gJyc7XHJcbiAgICBzZXJ2ZXIgPSB0aGlzLmNvbmZpZy5nZXRTZXJ2ZXJcclxuICAgICAgKFNlcnZpY2VSZXF1ZXN0LlJFU09VUkNFU0VSVkVSLCB0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlKTtcclxuXHJcbiAgICB1cmwgPSBzZXJ2ZXJcclxuICAgICAgKyAnLycgKyBiYXNlUmVzb3VyY2VQYXRoLnJlcGxhY2UoJ3twYWdlaWR9JywgJzkxMTInKTtcclxuICAgIHRoaXMucmVzb3VyY2VSZXF1ZXN0LnVybCA9IHVybDtcclxuICB9XHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gIH1cclxuXHJcbiAgY2xvbmV0b05leHQgPSAoKSA9PiB7XHJcblxyXG4gIH1cclxuXHJcbiAgY29udHJvbEV2ZW50ID0gKGNvbnRyb2xOYW1lOiBzdHJpbmcsIHZhbHVlOiBhbnkpID0+IHtcclxuICAgIHN3aXRjaCAoY29udHJvbE5hbWUudG9Mb3dlckNhc2UoKSkge1xyXG4gICAgICBjYXNlICdzZWFyY2hzcGVjaWZpY2JyYW5jaCc6XHJcbiAgICAgICAgdGhpcy5zZWFyY2hDbGljay5lbWl0KFNFQVJDSEVWRU5ULlNQRUNJRklDQlJBTkNIKTtcclxuICAgICAgICBicmVhaztcclxuICAgICAgY2FzZSAnZGVmYXVsdG9yZ2hsZXZlbCc6XHJcbiAgICAgICAgdGhpcy5kZWZhdWx0T3JnaExldmVsID0gdmFsdWU7XHJcbiAgICAgICAgdGhpcy5vcmdoTGV2ZWxTZWFyY2ggPSB2YWx1ZTtcclxuICAgICAgICB0aGlzLnNlYXJjaENsaWNrLmVtaXQoU0VBUkNIRVZFTlQuREVGQVVMVExFVkVsKTtcclxuICAgICAgICBicmVhaztcclxuICAgICAgZGVmYXVsdDpcclxuICAgICAgICBicmVhaztcclxuICAgIH1cclxuICB9XHJcbiAgU2VhcmNoTWFpbigpIHtcclxuICAgIHRoaXMuc2VhcmNoTWFpbkNsaWNrLmVtaXQoKTtcclxuICB9XHJcbiBcclxuICBvcmdoTGV2ZWxTZWFyY2hGbiA9ICh2YWx1ZSkgPT4ge1xyXG4gICAgdGhpcy5vcmdoTGV2ZWxTZWFyY2ggPSB2YWx1ZTtcclxuICB9XHJcblxyXG4gIGNsb25lVGhyb3VnaExldmVsID0gKCkgPT4ge1xyXG5cclxuICB9XHJcblxyXG4gIHJlc2V0U2VhcmNoID0gKCkgPT4ge1xyXG4gICAgdGhpcy5vcmdoQ2l0eSA9ICcnO1xyXG4gICAgdGhpcy5vcmdoWmlwQ29kZSA9ICcnO1xyXG4gICAgdGhpcy50ZXh0U2VhcmNoID0gJyc7XHJcbiAgICBjb25zdCBkZWZhdWx0bGV2ZWxDb2RlID0gdGhpcy5kZWZhdWx0UGFyYW1zQ29uZmlndXJhdGlvbi5nZXQoJ2RlZmF1bHRsZXZlbCcpICE9PSBudWxsID9cclxuICAgICAgdGhpcy5kZWZhdWx0UGFyYW1zQ29uZmlndXJhdGlvbi5nZXQoJ2RlZmF1bHRsZXZlbCcpIDogJyc7XHJcblxyXG4gICAgZm9yIChsZXQgaSA9IDA7IGkgPCB0aGlzLm9yZ2hMZXZlbC5sZW5ndGg7IGkrKykge1xyXG4gICAgICBjb25zdCBsID0gdGhpcy5vcmdoTGV2ZWxbaV07XHJcbiAgICAgIGlmIChkZWZhdWx0bGV2ZWxDb2RlLnRvTG93ZXJDYXNlKCkgPT09IGwuc2hvcnRDb2RlLnRvTG93ZXJDYXNlKCkpIHtcclxuICAgICAgICB0aGlzLmRlZmF1bHRPcmdoTGV2ZWwgPSBsLnZhbHVlO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICB9XHJcbiAgICB9XHJcblxyXG4gICAgY29uc3QgYWxsb3dlZGxldmVsQ29kZSA9IHRoaXMuZGVmYXVsdFBhcmFtc0NvbmZpZ3VyYXRpb24uZ2V0KCdhbGxvd2VkbGV2ZWwnKSAhPT0gbnVsbCA/XHJcbiAgICAgIHRoaXMuZGVmYXVsdFBhcmFtc0NvbmZpZ3VyYXRpb24uZ2V0KCdhbGxvd2VkbGV2ZWwnKSA6ICdEVCc7XHJcbiAgICAvLyB0c2xpbnQ6ZGlzYWJsZS1uZXh0LWxpbmU6IHByZWZlci1mb3Itb2ZcclxuICAgIGZvciAobGV0IGkgPSAwOyBpIDwgdGhpcy5vcmdoTGV2ZWwubGVuZ3RoOyBpKyspIHtcclxuICAgICAgY29uc3QgbCA9IHRoaXMub3JnaExldmVsW2ldO1xyXG4gICAgICBpZiAoYWxsb3dlZGxldmVsQ29kZS50b0xvd2VyQ2FzZSgpID09PSBsLnNob3J0Q29kZS50b0xvd2VyQ2FzZSgpKSB7XHJcbiAgICAgICAgLy90aGlzLmFsbG93ZWRsZXZlbCA9IGwudmFsdWU7XHJcbiAgICAgIH1cclxuICAgIH1cclxuICAgIHRoaXMuc3RhdGVWYWx1ZSA9IHsgaWQ6IDAsIGRlc2M6ICcnLCBzaG9ydENvZGU6ICcnLCB0YWJsZTogJycgfTtcclxuICAgIC8vIHRoaXMuZWZmZGF0ZWZpbHRlciA9IGZhbHNlO1xyXG4gICAgLy90aGlzLnNlYXJjaFNwZWNpZmljQnJhbmNoID0gZmFsc2U7XHJcbiAgfVxyXG4gIEBIb3N0TGlzdGVuZXIoXCJkb2N1bWVudDprZXl1cC5lc2NcIilcclxuICBvbmtleXVwKCkge1xyXG4gICAgdGhpcy5lc2NhcGVDbG9zZS5lbWl0KCk7XHJcbiAgfVxyXG59XHJcbiJdfQ==