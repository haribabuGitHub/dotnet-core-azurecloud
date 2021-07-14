import { ConfigurationsetupService } from './../services/startup/configurationsetup.service';
import { List } from 'immutable';
import { OnInit, EventEmitter } from '@angular/core';
import { Button } from './../models/startup/configuration.model';
export declare class DxcToolbarComponent implements OnInit {
    configService: ConfigurationsetupService;
    toolBarList: List<Button>;
    allowSearch: boolean;
    toolTipPos: string;
    onClick: EventEmitter<Button>;
    searchClick: EventEmitter<string>;
    buttonMapping: {
        [key: string]: string;
    };
    resources: {
        [key: string]: string;
    };
    constructor(configService: ConfigurationsetupService);
    ngOnInit(): void;
    onclick: (event: Button) => void;
    onInput(event: any): void;
}
