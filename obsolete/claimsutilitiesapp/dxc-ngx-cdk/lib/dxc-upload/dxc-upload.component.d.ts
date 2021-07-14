import { OnChanges, EventEmitter } from "@angular/core";
export declare class DxcUploadComponent implements OnChanges {
    private files;
    uploadedFiles: any[];
    newFile: EventEmitter<any>;
    uploadCallback: Function;
    ngOnInit(): void;
    ngOnChanges(): void;
    addFiles($event: any): void;
    getPreview(file: any): void;
    getFilesToUpload(): {}[];
    getUploadedFiles(): void;
    getSuccessfullyUploadedFiles(): number;
    toUploadVisibility(): boolean;
    uploadedVisibility(): boolean;
    handleUpload(): void;
}
