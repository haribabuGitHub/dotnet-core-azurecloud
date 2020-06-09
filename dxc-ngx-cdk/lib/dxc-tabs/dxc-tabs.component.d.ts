import { EventEmitter, OnChanges, QueryList, SimpleChanges } from "@angular/core";
import { DxcTabComponent } from "./dxc-tab/dxc-tab.component";
import { MatTabGroup } from "@angular/material";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
export declare class DxcTabsComponent implements OnChanges {
    private utils;
    className: any;
    isLight: boolean;
    isDark: boolean;
    allTabWithLabelAndIcon: boolean;
    mode: string;
    theme: string;
    disableRipple: boolean;
    margin: any;
    selectedIndex: number;
    activeTabIndexChange: EventEmitter<any>;
    tabGroup: MatTabGroup;
    protected tabs: QueryList<DxcTabComponent>;
    defaultInputs: BehaviorSubject<any>;
    constructor(utils: CssUtils);
    ngOnChanges(changes: SimpleChanges): void;
    ngOnInit(): void;
    activeTabIndexChanged($event: any): void;
    ngAfterViewInit(): void;
    private generateTabs;
    getDynamicStyle(inputs: any): string;
}
