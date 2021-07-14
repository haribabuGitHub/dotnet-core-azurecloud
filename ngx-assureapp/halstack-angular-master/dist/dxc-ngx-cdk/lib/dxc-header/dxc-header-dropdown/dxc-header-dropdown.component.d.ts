import { EventEmitter, OnChanges } from "@angular/core";
export declare class DxcHeaderDropdownComponent implements OnChanges {
    triggerStyles: any;
    options: {
        label?: string;
        value: any;
        iconSrc?: string;
    }[];
    name: string;
    iconPosition: string;
    optionsIconPosition: string;
    margin: any;
    size: any;
    expandOnHover: boolean;
    caretHidden: boolean;
    iconSrc: string;
    label: string;
    onSelectOption: EventEmitter<any>;
    constructor();
    ngOnInit(): void;
    ngOnChanges(): void;
    handleSelect($event: any): void;
    triggerButtonStyles(): string;
}
