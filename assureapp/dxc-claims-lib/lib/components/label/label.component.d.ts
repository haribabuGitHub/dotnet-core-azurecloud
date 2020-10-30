import { RequiredFormat } from './../../models/startup/configuration.model';
import { ConfigurationsetupService } from './../../services/startup/configurationsetup.service';
import { OnInit, OnChanges, SimpleChanges, ChangeDetectorRef } from '@angular/core';
export declare class LabelComponent implements OnInit, OnChanges {
    private changeDetecorRef;
    private configService;
    text: string;
    id: string;
    required: boolean;
    infoToolTip: boolean;
    infoToolTipText: string;
    infoToolTipPos: string;
    showInfoToolTip: boolean;
    matTooltip: any;
    requiredFormat: RequiredFormat;
    requiredFormatList: typeof RequiredFormat;
    constructor(changeDetecorRef: ChangeDetectorRef, configService: ConfigurationsetupService);
    ngOnInit(): void;
    ngOnChanges(change: SimpleChanges): void;
    infoHide: () => void;
    infoShow: () => void;
}
