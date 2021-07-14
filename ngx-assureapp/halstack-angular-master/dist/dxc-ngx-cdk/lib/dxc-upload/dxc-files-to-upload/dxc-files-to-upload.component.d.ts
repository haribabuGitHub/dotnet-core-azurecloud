import { EventEmitter } from "@angular/core";
export declare class DxcFilesToUploadComponent {
    filesToUpload: any;
    onAddFile: EventEmitter<any>;
    upload: EventEmitter<any>;
    summaryVisible: boolean;
    get tabIndexValue(): number;
    set tabIndexValue(value: number);
    private _tabIndexValue;
    reduced: boolean;
    overlay: boolean;
    ngOnChanges(): void;
    dragOver(event: any): void;
    dragLeave(event: any): void;
    addFiles(event: any): void;
    drop(event: any): void;
    showOverlay(): void;
    handleUploadEvent(): void;
}
