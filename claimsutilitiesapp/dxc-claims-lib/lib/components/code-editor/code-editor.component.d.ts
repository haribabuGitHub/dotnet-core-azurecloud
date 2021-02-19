import { HttpClient } from '@angular/common/http';
import { IRequest } from './../../models/startup/configuration.model';
import { CodeEditorService } from './code-editor.service';
import { ControlValueAccessor } from '@angular/forms';
import { OnInit, EventEmitter } from '@angular/core';
export declare class CodeEditorComponent implements OnInit, ControlValueAccessor {
    private codeEditorService;
    private httpClient;
    private codeEditor;
    editor: any;
    options: any;
    content: string;
    disabled: boolean;
    modelRequest: IRequest;
    contentChange: EventEmitter<string>;
    onTouched: () => void;
    onChangeRegister: (val: any) => void;
    constructor(codeEditorService: CodeEditorService, httpClient: HttpClient);
    ngOnInit(): void;
    ngAfterViewInit(): void;
    setEditorContent(event: any): void;
    formatCode: () => void;
    snippet: (option: any) => void;
    writeValue(val: any): void;
    registerOnChange(fn: any): void;
    registerOnTouched(fn: any): void;
    setDisabledState(boolv: boolean): void;
    synonyms(cm: any, option: any): Promise<unknown>;
}
