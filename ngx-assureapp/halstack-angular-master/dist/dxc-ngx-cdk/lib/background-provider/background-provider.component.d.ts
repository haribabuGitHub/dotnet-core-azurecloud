import { OnInit } from "@angular/core";
import { BackgroundProviderService } from "./service/background-provider.service";
export declare class BackgroundProvider implements OnInit {
    bgProviderService: BackgroundProviderService;
    color: string;
    constructor(bgProviderService: BackgroundProviderService);
    ngOnInit(): void;
    private setType;
    private checkColorType;
}
