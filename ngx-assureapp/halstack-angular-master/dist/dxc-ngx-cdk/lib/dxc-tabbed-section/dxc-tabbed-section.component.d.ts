import { OnInit, SimpleChanges } from "@angular/core";
import { DxcTabsComponent } from "../dxc-tabs/dxc-tabs.component";
import { BehaviorSubject } from "rxjs";
export declare class DxcTabbedSectionComponent implements OnInit {
    get stickAtPx(): number;
    set stickAtPx(value: number);
    private _stickAtPx;
    get sections(): Array<any>;
    set sections(value: Array<any>);
    private _sections;
    sectionTabGroup: DxcTabsComponent;
    tabChange: any;
    selectecTab: number;
    styledDxcSectionTabbedGroup: string;
    tabId: number;
    private TABS_HEIGHT;
    offset: number;
    defaultInputs: BehaviorSubject<any>;
    constructor();
    ngOnInit(): void;
    ngOnChanges(changes: SimpleChanges): void;
    scroll(section: any): void;
    onSectionChange(sectionId: string): void;
    calculateOffset(stickAtPx: number): void;
    setStyledDxcSectionTabbedGroup(input: any): string;
}
