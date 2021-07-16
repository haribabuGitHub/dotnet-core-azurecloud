import { ConfigurationsetupService } from './../../services/startup/configurationsetup.service';
import { List } from 'immutable';
import { OnInit, EventEmitter } from '@angular/core';
import { Button } from '../../models/startup/configuration.model';
export declare class ToolbarComponent implements OnInit {
    private configService;
    toolBarList: List<Button>;
    onclick: EventEmitter<Button>;
    buttonMapping: {
        [key: string]: string;
    };
    resources: {
        [key: string]: string;
    };
    constructor(configService: ConfigurationsetupService);
    ngOnInit(): void;
    onClick: (event: Button) => void;
}
