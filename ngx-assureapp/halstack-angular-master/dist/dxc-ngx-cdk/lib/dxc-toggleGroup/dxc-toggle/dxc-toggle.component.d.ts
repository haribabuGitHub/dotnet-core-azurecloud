import { OnInit, EventEmitter, QueryList, ChangeDetectorRef } from "@angular/core";
import { DxcToggleIconComponent } from "../dxc-toggle-icon/dxc-toggle-icon.component";
import { ToggleGroupService } from "../services/toggleGroup.service";
export declare class DxcToggleComponent implements OnInit {
    private service;
    private cdRef;
    label: string;
    value: any;
    onClick: EventEmitter<any>;
    get valid(): boolean;
    dxcToggleIcon: QueryList<DxcToggleIconComponent>;
    selected: boolean;
    tabIndexValue: number;
    constructor(service: ToggleGroupService, cdRef: ChangeDetectorRef);
    ngAfterViewInit(): void;
    ngOnInit(): void;
    onClickHandler(): void;
    ngOnChanges(): void;
}
