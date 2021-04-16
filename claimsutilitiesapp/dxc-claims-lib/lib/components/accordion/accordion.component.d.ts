import { EventEmitter, OnChanges, OnInit } from '@angular/core';
export declare class AccordionComponent implements OnInit, OnChanges {
    constructor();
    accordionId: string;
    isExpanded: boolean;
    label: string;
    disabled: boolean;
    margin: string;
    padding: string;
    theme: string;
    iconSrc: string;
    iconPosition: string;
    assistiveText: string;
    onClick: EventEmitter<any>;
    ngOnInit(): void;
    ngOnChanges(): void;
    onAccordionClick(event: any): void;
}
