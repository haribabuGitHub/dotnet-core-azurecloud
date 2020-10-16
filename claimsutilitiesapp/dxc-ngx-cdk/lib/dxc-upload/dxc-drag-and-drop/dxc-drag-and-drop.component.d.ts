import { OnChanges, EventEmitter } from "@angular/core";
export declare class DxcDragAndDropComponent implements OnChanges {
    hoveringWithFile: boolean;
    onAddFile: EventEmitter<any>;
    summaryVisible: boolean;
    reduced: boolean;
    ngOnInit(): void;
    ngOnChanges(): void;
    dragOver(event: any): void;
    dragLeave(event: any): void;
    drop(event: any): void;
    onFileInput(event: any): void;
}
