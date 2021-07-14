import { ControlValueAccessor } from '@angular/forms';
import { IRequest, EAction } from './../models/startup/configuration.model';
import { OrgTreeService } from '../services/org-tree.service';
import { OnInit, EventEmitter, OnChanges, SimpleChanges } from '@angular/core';
import { TreeNode, CheckboxProp } from './dxc-tree.interface';
export declare class DxcTreeComponent implements OnInit, OnChanges, ControlValueAccessor {
    private helper;
    resultValue: TreeNode | Array<TreeNode>;
    errorText: string;
    treeRequest: IRequest;
    topNode: TreeNode[];
    allowMultipleSelection: boolean;
    reload: boolean;
    allowCheckbox: boolean;
    checkboxProperty: CheckboxProp;
    treeData: any;
    treeDataChange: EventEmitter<any>;
    resource: {
        [key: string]: string;
    };
    action: EventEmitter<EAction>;
    resultChange: EventEmitter<TreeNode | Array<TreeNode>>;
    get result(): TreeNode | TreeNode[];
    set result(val: TreeNode | TreeNode[]);
    registerOnChangeFn: (val: any) => void;
    registerOnTouchFn: () => void;
    constructor(helper: OrgTreeService);
    ngOnInit(): void;
    ngOnChanges(changes: SimpleChanges): void;
    private populateTree;
    treeDOM(data: any, config: any): void;
    CreateTreeDOM(data: any): void;
    getPlugins(): string[];
    getCheckboxProperties(): {};
    writeValue(val: any): void;
    registerOnChange(fn: any): void;
    registerOnTouched(fn: any): void;
    reportMenu(node: any): {
        createItem: {
            label: string;
            _class: string;
            submenu: {
                company: {
                    label: string;
                    action: (node: any) => void;
                    _class: string;
                    level: {
                        value: string;
                        text: string;
                        id: number;
                        level: number;
                    };
                    _disabled: (node: any) => void;
                };
                operation: {
                    label: string;
                    action: (node: any) => void;
                    _class: string;
                    level: {
                        value: string;
                        text: string;
                        id: number;
                        level: number;
                    };
                    _disabled: (node: any) => void;
                };
                region: {
                    label: string;
                    action: (node: any) => void;
                    _class: string;
                    level: {
                        value: string;
                        text: string;
                        id: number;
                        level: number;
                    };
                    _disabled: (node: any) => void;
                };
                division: {
                    label: string;
                    action: (node: any) => void;
                    _class: string;
                    level: {
                        value: string;
                        text: string;
                        id: number;
                        level: number;
                    };
                    _disabled: (node: any) => void;
                };
                location: {
                    label: string;
                    action: (node: any) => void;
                    _class: string;
                    level: {
                        value: string;
                        text: string;
                        id: number;
                        level: number;
                    };
                    _disabled: (node: any) => void;
                };
                facility: {
                    label: string;
                    action: (node: any) => void;
                    _class: string;
                    level: {
                        value: string;
                        text: string;
                        id: number;
                        level: number;
                    };
                    _disabled: (node: any) => void;
                };
                department: {
                    label: string;
                    action: (node: any) => void;
                    _class: string;
                    level: {
                        value: string;
                        text: string;
                        id: number;
                        level: number;
                    };
                    _disabled: (node: any) => void;
                };
            };
        };
    };
    expandTreeNode(node: any): void;
    disableNodeLevel(node: any): void;
}
