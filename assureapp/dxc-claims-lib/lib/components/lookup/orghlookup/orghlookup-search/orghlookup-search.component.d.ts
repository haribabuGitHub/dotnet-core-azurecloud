import { ConfigurationsetupService } from './../../../../services/startup/configurationsetup.service';
import { HttpParams } from '@angular/common/http';
import { IRequest } from './../../../../models/startup/configuration.model';
import { ELookupType, Mode, GridMode, Code } from './../../../../models/lookup/lookup';
import { OnInit, EventEmitter } from '@angular/core';
export declare enum SEARCHEVENT {
    DEFAULTLEVEl = 0,
    SPECIFICBRANCH = 1
}
export declare class OrghlookupSearchComponent implements OnInit {
    private config;
    textSearchValue: string;
    searchSpecificBranchValue: boolean;
    sChkFilterValue: boolean;
    orghLevelSearchValue: number;
    orghCityValue: string;
    stateValue: Code;
    orghZipCodeValue: string;
    defaultOrghLevelValue: any;
    lookupType: typeof ELookupType;
    lookupModeType: typeof Mode;
    GridModeValues: typeof GridMode;
    clonedNextDisabled: boolean;
    clonedThroughDisabled: boolean;
    disableCloneThrough: boolean;
    gridStateRequest: IRequest;
    stateCodeRequest: IRequest;
    resourceRequest: IRequest;
    defaultParamsConfiguration: HttpParams;
    apiResource: any;
    resource: any;
    searchSpecificBranchDisabled: boolean;
    defaultOrghLevelDisabled: boolean;
    orghLevelSearchDisabled: boolean;
    searchClick: EventEmitter<any>;
    searchMainClick: EventEmitter<any>;
    escapeClose: EventEmitter<any>;
    orghLevel: any;
    searchSpecificBranchChange: EventEmitter<boolean>;
    searchSpecificBranch: boolean;
    sChkFilterChange: EventEmitter<boolean>;
    sChkFilter: boolean;
    orghLevelSearchChange: EventEmitter<string | number>;
    orghLevelSearch: number;
    textSearchChange: EventEmitter<string>;
    textSearch: string;
    orghCityChange: EventEmitter<string>;
    orghCity: string;
    stateChange: EventEmitter<Code>;
    state: Code;
    orghZipCodeChange: EventEmitter<string>;
    orghZipCode: string;
    defaultOrghLevelChange: EventEmitter<string | number>;
    defaultOrghLevel: any;
    constructor(config: ConfigurationsetupService);
    ngOnInit(): void;
    clonetoNext: () => void;
    controlEvent: (controlName: string, value: any) => void;
    SearchMain(): void;
    orghLevelSearchFn: (value: any) => void;
    cloneThroughLevel: () => void;
    resetSearch: () => void;
    onkeyup(): void;
}
