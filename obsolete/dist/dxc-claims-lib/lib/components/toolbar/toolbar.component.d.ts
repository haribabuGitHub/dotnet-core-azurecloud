import { ConfigurationsetupService } from './../../services/startup/configurationsetup.service';
import { List } from 'immutable';
import { OnInit, EventEmitter } from '@angular/core';
import { Button } from '../../models/startup/configuration.model';
export declare class ToolbarComponent implements OnInit {
    configService: ConfigurationsetupService;
    toolBarList: List<Button>;
    allowSearch: boolean;
    onclick: EventEmitter<Button>;
    searchClick: EventEmitter<string>;
    buttonMapping: {
        [key: string]: string;
    };
    resources: {
        [key: string]: string;
    };
    constructor(configService: ConfigurationsetupService);
    ngOnInit(): void;
    onClick: (event: Button) => void;
    onInput(event: any): void;
}
