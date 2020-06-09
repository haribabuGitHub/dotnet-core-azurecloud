import { EventEmitter, SimpleChanges } from '@angular/core';
import { CssUtils } from '../utils';
import { BehaviorSubject } from 'rxjs';
export declare class DxcAccordionComponent {
    private cssUtils;
    mode: string;
    label: string;
    iconSrc: string;
    iconPosition: string;
    assistiveText: string;
    disabled: boolean;
    isExpanded: boolean;
    onClick: EventEmitter<any>;
    theme: string;
    opened: boolean;
    margin: any;
    padding: any;
    className: any;
    isLight: boolean;
    isDark: boolean;
    defaultInputs: BehaviorSubject<any>;
    constructor(cssUtils: CssUtils);
    ngOnInit(): void;
    ngOnChanges(changes: SimpleChanges): void;
    onClickHandler($event: any): void;
    getDynamicStyle(inputs: any): string;
}
