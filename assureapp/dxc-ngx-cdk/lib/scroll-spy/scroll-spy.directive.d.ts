import { EventEmitter, ElementRef } from '@angular/core';
export declare class ScrollSpyDirective {
    private _el;
    spiedTags: any[];
    offset: number;
    sectionChange: EventEmitter<string>;
    private currentSection;
    constructor(_el: ElementRef);
    track(event: any): void;
}
