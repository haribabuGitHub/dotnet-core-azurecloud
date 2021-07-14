import { EventEmitter } from "@angular/core";
export declare class DxcFilesPreviewComponent {
    showOverlay: EventEmitter<any>;
    filesList: any;
    get tabIndexValue(): number;
    set tabIndexValue(value: number);
    private _tabIndexValue;
    ngOnInit(): void;
    dragEnter(event: any): void;
}
