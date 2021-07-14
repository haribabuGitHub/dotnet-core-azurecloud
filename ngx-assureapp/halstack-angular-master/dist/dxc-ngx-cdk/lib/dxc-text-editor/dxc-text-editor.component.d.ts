import { ControlValueAccessor } from '@angular/forms';
import { OnInit, EventEmitter } from '@angular/core';
export declare class DxcTextEditorComponent implements OnInit, ControlValueAccessor {
    id: string;
    result: string;
    disabled: boolean;
    resultChange: EventEmitter<string>;
    onChange: EventEmitter<string>;
    froalaOptions: {
        charCounterCount: boolean;
        autofocus: boolean;
        tabSpaces: boolean;
        attribution: boolean;
        height: string;
        key: string;
        htmlAllowedTags: string[];
        htmlAllowedAttrs: string[];
        pasteDeniedAttrs: string[];
        events: {
            contentChanged: (e: any, editor: any) => void;
            'froalaEditor.html.set': () => void;
            'froalaEditor.paste.after': () => void;
            'froalaEditor.paste.beforeCleanup': (e: any, editor: any, clipboard_html: any) => void;
        };
    };
    constructor();
    onTouched: () => void;
    onChangeRegister: (val: any) => void;
    ngOnInit(): void;
    onChanges: (value: any) => void;
    writeValue(val: any): void;
    registerOnChange(fn: any): void;
    registerOnTouched(fn: any): void;
    setDisabledState(boolv: boolean): void;
}
