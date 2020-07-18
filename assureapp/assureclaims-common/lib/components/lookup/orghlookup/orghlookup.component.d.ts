import { HttpParams } from '@angular/common/http';
import { ICodes } from './../../../models/lookup/lookup.model';
import { ControlValueAccessor } from '@angular/forms';
import { BaseComponent } from './../../basecomponent';
import { IRequest, EAction } from './../../../models/startup/configuration.model';
import { TreeNode } from './../../tree/tree.interface';
import { EventEmitter } from '@angular/core';
import { ELookupType, Mode, GridMode, Code } from '../../../models/lookup/lookup';
import { MatSidenav } from '@angular/material';
declare enum View {
    GRID = 0,
    TREE = 1
}
export declare class OrghlookupComponent extends BaseComponent implements ControlValueAccessor {
    treeRequest: IRequest;
    topNode: TreeNode[];
    label: string;
    allowMultipleSelection: boolean;
    sidenav: MatSidenav;
    id: string;
    lookupType: ELookupType;
    mode: Mode;
    gridMode: GridMode;
    key: string;
    required: boolean;
    gridStateRequest: IRequest;
    resourceRequest: IRequest;
    action: EventEmitter<EAction>;
    disabled: false;
    resultChange: EventEmitter<Code | Array<Code>>;
    treeresultChange: EventEmitter<TreeNode | Array<TreeNode>>;
    treeresult: TreeNode;
    result: any;
    reloadTree: boolean;
    isPanelOpen: boolean;
    ViewType: typeof View;
    currentView: View;
    resultValue: any;
    treeResultValue: any;
    selectedIndex: number;
    gridRequest: IRequest;
    params: HttpParams;
    orghLevel: {
        shortCode: string;
        label: string;
        value: number;
    }[];
    gridId: string;
    defaultOrghLevel: number;
    isfromlookup: boolean;
    searchSpecificBranch: boolean;
    effdatefilter: boolean;
    orghLevelSearch: number;
    textSearch: string;
    orghCity: string;
    state: ICodes;
    orghZipCode: string;
    allowedlevel: number;
    registerOnChangeFn: (value: any) => void;
    registerOnTouchFn: () => void;
    constructor();
    ngOnInit(): void;
    reset: () => void;
    lookupEvent: (value: any) => void;
    openedChange: (event: any) => void;
    writeValue(val: any): void;
    registerOnChange(fn: any): void;
    registerOnTouched(fn: any): void;
    displayFn: (code: ICodes) => string;
    search: () => void;
    actionChange: (event: EAction) => void;
    searchClickFn: (event: any) => void;
    treeView: () => void;
    gridView: () => void;
    gridEventResponse: (ev: any) => void;
}
export {};
