import { OnChanges, SimpleChanges } from "@angular/core";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
export declare class DxcFooterComponent implements OnChanges {
    private utils;
    className: any;
    socialLinks: {
        href?: string;
        logoSrc?: string;
    }[];
    bottomLinks: {
        href?: string;
        text?: string;
    }[];
    copyright: string;
    margin: any;
    padding: any;
    logoSrc: string;
    get tabIndexValue(): number;
    set tabIndexValue(value: number);
    private _tabIndexValue;
    defaultImglogo: string;
    innerWidth: any;
    isResponsive: any;
    bottomLinksLength: any;
    defaultInputs: BehaviorSubject<any>;
    onResize(event: any): void;
    footerContainerStyle: string;
    footerHeaderStyle: string;
    socialIconsStyle: string;
    socialIconStyle: string;
    socialIconImageStyle: string;
    childComponentsStyle: string;
    footerFooterStyle: string;
    socialLinksStyle: string;
    bottomLinkStyle: string;
    constructor(utils: CssUtils);
    ngOnInit(): void;
    ngOnChanges(changes: SimpleChanges): void;
    getLogoDxc(): string;
    setFooterContainerStyle(input: any, responsive: any): string;
    setChildComponentsStyle(inputs: any): string;
    setFooterFooterStyle(responsive: any): string;
}
