import { DxcActivationcodeService } from './dxc-activationcode.service';
import { FormGroup, FormBuilder } from '@angular/forms';
import { OnInit, EventEmitter, ElementRef } from '@angular/core';
interface IActivateCode {
    value: boolean;
    activationCode: string;
    moduleName: string;
}
export declare class DxcActivationcodeComponent implements OnInit {
    private helper;
    private fb;
    label: string;
    name: string;
    isCloseVisible: true;
    value: false;
    noteText: string;
    onClose: EventEmitter<IActivateCode>;
    licenceActivationForm: FormGroup;
    isInvlaidCode: boolean;
    suffixIcon: string;
    activationCode: IActivateCode;
    loadSpinner: boolean;
    field: ElementRef;
    constructor(helper: DxcActivationcodeService, fb: FormBuilder);
    ngOnInit(): void;
    closeActivationDialog: () => void;
    activationCodeBlurEvent: (value: any) => boolean;
    get activationCodeCtrl(): import("@angular/forms").AbstractControl;
}
export {};
