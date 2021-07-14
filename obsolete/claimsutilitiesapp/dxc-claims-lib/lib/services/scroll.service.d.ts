import { Router } from "@angular/router";
export declare class ScrollService {
    private router;
    constructor(router: Router);
    scrollTo(path: string): void;
    private __getUrlAndElementId;
    scrollToElementById(id: string): void;
    private __getElementById;
    scrollToElement(element: HTMLElement): void;
}
