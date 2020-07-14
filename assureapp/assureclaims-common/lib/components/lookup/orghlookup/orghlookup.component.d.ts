import { ICodes } from './../../../models/lookup/lookup.model';
import { ControlValueAccessor } from '@angular/forms';
import { BaseComponent } from './../../basecomponent';
import { IRequest, EAction } from './../../../models/startup/configuration.model';
import { TreeNode } from './../../tree/tree.interface';
import { EventEmitter } from '@angular/core';
import { ELookupType, Mode, GridMode } from '../../../models/lookup/lookup';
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
    orghLevel: {
        shortCode: string;
        label: string;
        value: number;
    }[];
    isPanelOpen: boolean;
    ViewType: typeof View;
    currentView: View;
    id: string;
    lookupType: ELookupType;
    mode: Mode;
    gridMode: GridMode;
    key: string;
    required: boolean;
    resourceRequest: IRequest;
    action: EventEmitter<EAction>;
    disabled: false;
    resultChange: EventEmitter<TreeNode | Array<TreeNode>>;
    result: any;
    resultValue: any;
    selectedIndex: number;
    allowMyUsers: boolean;
    allowUsers: boolean;
    allowGroups: boolean;
    gridRequest: IRequest;
    gridStateRequest: IRequest;
    gridId: string;
    rowIdentity: string;
    defaultOrghLevel: number;
    searchSpecificBranch: boolean;
    sChkFilter: boolean;
    orghLevelSearch: number;
    textSearch: string;
    orghCity: string;
    state: ICodes;
    orghZipCode: string;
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
    displayFn: (code: TreeNode) => string;
    search: () => void;
    actionChange: (event: EAction) => void;
    treeView: () => void;
    gridView: () => void;
}
export {};
