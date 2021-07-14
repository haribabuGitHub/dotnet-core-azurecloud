import { OnChanges, EventEmitter } from "@angular/core";
export declare class DxcDragAndDropComponent implements OnChanges {
    hoveringWithFile: boolean;
    onAddFile: EventEmitter<any>;
    summaryVisible: boolean;
    get tabIndexValue(): number;
    set tabIndexValue(value: number);
    private _tabIndexValue;
    reduced: boolean;
    ngOnInit(): void;
    ngOnChanges(): void;
    dragOver(event: any): void;
    dragLeave(event: any): void;
    drop(event: any): void;
    onFileInput(event: any): void;
}
