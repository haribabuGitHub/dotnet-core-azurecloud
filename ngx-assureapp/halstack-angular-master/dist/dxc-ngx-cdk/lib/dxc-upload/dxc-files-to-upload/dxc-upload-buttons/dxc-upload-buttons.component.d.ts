import { OnChanges, EventEmitter } from '@angular/core';
export declare class DxcUploadButtonsComponent implements OnChanges {
    get tabIndexValue(): number;
    set tabIndexValue(value: number);
    private _tabIndexValue;
    onAddFile: EventEmitter<any>;
    upload: EventEmitter<any>;
    showOverlay: EventEmitter<any>;
    ngOnInit(): void;
    ngOnChanges(): void;
    margins: {
        right: string;
        left: string;
    };
    onFileInput(event: any): void;
    onUploadHandler(): void;
    dragEnter(event: any): void;
}
