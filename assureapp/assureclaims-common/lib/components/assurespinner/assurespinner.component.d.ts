import { OnInit } from '@angular/core';
import { LoaderService } from '../../services/spinner/loader.service';
export declare class AssurespinnerComponent implements OnInit {
    private loaderService;
    show: boolean;
    type: string;
    theme: string;
    value: number;
    label: string;
    showValue: boolean;
    overlay: boolean;
    mode: string;
    margin: any;
    private subscription;
    constructor(loaderService: LoaderService);
    ngOnInit(): void;
}
