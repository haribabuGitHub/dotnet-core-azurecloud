import { OnChanges, EventEmitter } from "@angular/core";
export declare class DxcUploadButtonsComponent implements OnChanges {
    onAddFile: EventEmitter<any>;
    upload: EventEmitter<any>;
    showOverlay: EventEmitter<any>;
    ngOnInit(): void;
    ngOnChanges(): void;
    margins: {
        right: string;
    };
    onFileInput(event: any): void;
    onUploadHandler(): void;
    dragEnter(event: any): void;
}
