import { OnChanges, EventEmitter, ChangeDetectorRef } from "@angular/core";
import { MatTab } from "@angular/material";
export declare class DxcTabComponent implements OnChanges {
    private cdRef;
    label: string;
    theme: string;
    iconSrc: string;
    disabled: boolean;
    id: number;
    onClick: EventEmitter<any>;
    showDotIndicator: boolean;
    labelClass: string;
    matTab: MatTab;
    constructor(cdRef: ChangeDetectorRef);
    ngOnChanges(): void;
    ngAfterViewInit(): void;
    onClickHandler(): void;
    getLabelClass(): void;
}
