import { OnInit, EventEmitter, SimpleChanges, OnChanges } from '@angular/core';
import { CssUtils } from '../utils';
import { BehaviorSubject } from 'rxjs';
export declare class DxcAccordionComponent implements OnInit, OnChanges {
    private cssUtils;
    mode: string;
    label: string;
    iconSrc: string;
    iconPosition: string;
    assistiveText: string;
    disabled: boolean;
    onClick: EventEmitter<any>;
    theme: string;
    margin: any;
    padding: any;
    isExpanded: boolean;
    private _isExpanded;
    className: any;
    isLight: boolean;
    isDark: boolean;
    _matExpansionPanel: any;
    renderedIsExpanded: boolean;
    defaultInputs: BehaviorSubject<any>;
    constructor(cssUtils: CssUtils);
    ngOnInit(): void;
    ngOnChanges(changes: SimpleChanges): void;
    onClickHandler($event: any): void;
    getDynamicStyle(inputs: any): string;
}
