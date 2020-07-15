import { OnInit, SimpleChanges } from '@angular/core';
import { EventEmitter } from 'events';
import { DxcTabsComponent } from '../dxc-tabs/dxc-tabs.component';
import { BehaviorSubject } from 'rxjs';
export declare class DxcTabbedSectionComponent implements OnInit {
    tabsMode: string;
    tabsTheme: string;
    disableTabsRipple: boolean;
    private _disableTabsRipple;
    stickAtPx: number;
    private _stickAtPx;
    sections: Array<any>;
    private _sections;
    sectionTabGroup: DxcTabsComponent;
    tabChange: EventEmitter;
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
