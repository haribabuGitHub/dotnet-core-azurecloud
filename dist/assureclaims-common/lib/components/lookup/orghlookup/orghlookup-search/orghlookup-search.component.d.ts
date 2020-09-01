import { ConfigurationsetupService } from './../../../../services/startup/configurationsetup.service';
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
    defaultOrghLevelValue: number;
    lookupType: typeof ELookupType;
    lookupModeType: typeof Mode;
    GridModeValues: typeof GridMode;
    clonedNextDisabled: boolean;
    clonedThroughDisabled: boolean;
    disableCloneThrough: boolean;
    gridStateRequest: IRequest;
    stateCodeRequest: IRequest;
    resourceRequest: IRequest;
    apiResource: any;
    resource: {
        [key: string]: string;
    };
    searchSpecificBranchDisabled: boolean;
    defaultOrghLevelDisabled: boolean;
    searchClick: EventEmitter<any>;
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
    defaultOrghLevel: number;
    constructor(config: ConfigurationsetupService);
    ngOnInit(): void;
    clonetoNext: () => void;
    controlEvent: (controlName: string, value: any) => void;
    orghLevelSearchFn: (value: any) => void;
    cloneThroughLevel: () => void;
}
