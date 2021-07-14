import { OnChanges, EventEmitter, ChangeDetectorRef } from "@angular/core";
import { MatTab } from "@angular/material/tabs";
import { DxcTabIconComponent } from "./dxc-tab-icon/dxc-tab-icon.component";
import { QueryList } from "@angular/core";
import { TabService } from "../services/tab.service";
export declare class DxcTabComponent implements OnChanges {
    private cdRef;
    private service;
    label: string;
    iconSrc: string;
    disabled: boolean;
    id: number;
    onTabClick: EventEmitter<any>;
    onTabHover: EventEmitter<any>;
    showDotIndicator: boolean;
    labelClass: string;
    matTab: MatTab;
    dxcTabIcon: QueryList<DxcTabIconComponent>;
    tabIcon: boolean;
    iconPosition: string;
    constructor(cdRef: ChangeDetectorRef, service: TabService);
    ngOnChanges(): void;
    ngAfterViewInit(): void;
    onClickHandler(): void;
    onHoverHandler(): void;
    getLabelClass(): void;
}
