import { OnInit, OnChanges, SimpleChanges, ChangeDetectorRef } from '@angular/core';
export declare class LabelComponent implements OnInit, OnChanges {
    private changeDetecorRef;
    text: string;
    constructor(changeDetecorRef: ChangeDetectorRef);
    ngOnInit(): void;
    ngOnChanges(change: SimpleChanges): void;
}
