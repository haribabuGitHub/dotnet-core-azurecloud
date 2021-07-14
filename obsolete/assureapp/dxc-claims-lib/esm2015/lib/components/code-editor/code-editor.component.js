/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/code-editor/code-editor.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { HttpClient } from '@angular/common/http';
import { CodeEditorService } from './code-editor.service';
import { NG_VALUE_ACCESSOR } from '@angular/forms';
import { Component, Input, Output, ViewChild, EventEmitter, forwardRef } from '@angular/core';
import * as CodeMirror from 'codemirror/lib/codemirror';
/**
 * @record
 */
function CodeMirrorOption() { }
if (false) {
    /** @type {?} */
    CodeMirrorOption.prototype.lineNumbers;
    /** @type {?} */
    CodeMirrorOption.prototype.lineWrapping;
    /** @type {?} */
    CodeMirrorOption.prototype.theme;
    /** @type {?} */
    CodeMirrorOption.prototype.mode;
    /** @type {?} */
    CodeMirrorOption.prototype.extraKeys;
    /** @type {?} */
    CodeMirrorOption.prototype.autoCloseBrackets;
    /** @type {?} */
    CodeMirrorOption.prototype.matchBrackets;
    /** @type {?} */
    CodeMirrorOption.prototype.lint;
    /** @type {?} */
    CodeMirrorOption.prototype.dragDrop;
}
export class CodeEditorComponent {
    /**
     * @param {?} codeEditorService
     * @param {?} httpClient
     */
    constructor(codeEditorService, httpClient) {
        this.codeEditorService = codeEditorService;
        this.httpClient = httpClient;
        this.content = '';
        this.disabled = false;
        this.isReadonly = false;
        this.contentChange = new EventEmitter();
        this.onTouched = (/**
         * @return {?}
         */
        () => { });
        this.onChangeRegister = (/**
         * @param {?} val
         * @return {?}
         */
        (val) => { });
        this.formatCode = (/**
         * @return {?}
         */
        () => {
            /** @type {?} */
            var totalLines = this.editor.lineCount();
            this.editor.autoFormatRange({ line: 0, ch: 0 }, { line: totalLines });
        });
        this.snippet = (/**
         * @param {?} option
         * @return {?}
         */
        function (option) {
            CodeMirror.showHint(option, (/**
             * @return {?}
             */
            function () {
                /** @type {?} */
                const cursor = this.editor.getCursor();
                /** @type {?} */
                const token = this.editor.getTokenAt(cursor);
                /** @type {?} */
                const start = token.start;
                /** @type {?} */
                const end = cursor.ch;
                /** @type {?} */
                const line = cursor.line;
                /** @type {?} */
                const currentWord = token.string;
            }), { completeSingle: false });
        });
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        this.options = {
            lineNumbers: true,
            lineWrapping: true,
            readOnly: this.isReadonly,
            theme: 'base16-light',
            mode: { name: 'text/x-vb' },
            hintOptions: { hint: this.synonyms.bind(this) },
            extraKeys: {
                getCall: this.codeEditorService,
                modelRequest: this.modelRequest,
                'Tab': (/**
                 * @param {?} option
                 * @return {?}
                 */
                function (option) {
                    option.display.input.blur();
                }),
                'Shift-Tab': (/**
                 * @param {?} option
                 * @return {?}
                 */
                function (option) {
                    option.display.input.blur();
                }),
                'Ctrl-Space': 'autocomplete',
                'Cmd-E': (/**
                 * @param {?} option
                 * @return {?}
                 */
                function (option) {
                    // option.display.input.blur();
                }),
                'Ctrl-E': (/**
                 * @param {?} option
                 * @return {?}
                 */
                function (option) {
                    // option.display.input.blur();
                })
            },
            autoCloseBrackets: true,
            matchBrackets: true,
            lint: true,
            dragDrop: true,
        };
    }
    /**
     * @return {?}
     */
    ngAfterViewInit() {
        setTimeout((/**
         * @return {?}
         */
        () => {
            CodeMirror.defineExtension("autoFormatRange", (/**
             * @param {?} from
             * @param {?} to
             * @return {?}
             */
            function (from, to) {
                /** @type {?} */
                var cm = this;
                /** @type {?} */
                var outer = cm.getMode();
                /** @type {?} */
                var text = cm.getRange(from, to).split("\n");
                /** @type {?} */
                var state = CodeMirror.copyState(outer, cm.getTokenAt(from).state);
                /** @type {?} */
                var tabSize = cm.getOption("tabSize");
                /** @type {?} */
                var out = "";
                /** @type {?} */
                var lines = 0;
                /** @type {?} */
                var atSol = from.ch == 0;
                /**
                 * @return {?}
                 */
                function newline() {
                    out += "\n";
                    atSol = true;
                    ++lines;
                }
                for (var i = 0; i < text.length; ++i) {
                    /** @type {?} */
                    var stream = new CodeMirror.StringStream(text[i], tabSize);
                    while (!stream.eol()) {
                        /** @type {?} */
                        var inner = CodeMirror.innerMode(outer, state);
                        /** @type {?} */
                        var style = outer.token(stream, state);
                        /** @type {?} */
                        var cur = stream.current();
                        stream.start = stream.pos;
                        if (!atSol || /\S/.test(cur)) {
                            out += cur;
                            atSol = false;
                        }
                        if (!atSol && inner.mode.newlineAfterToken &&
                            inner.mode.newlineAfterToken(style, cur, stream.string.slice(stream.pos) || text[i + 1] || "", inner.state))
                            newline();
                    }
                    if (!stream.pos && outer.blankLine)
                        outer.blankLine(state);
                    if (!atSol)
                        newline();
                }
                cm.operation((/**
                 * @return {?}
                 */
                function () {
                    cm.replaceRange(out, from, to);
                    for (var cur = from.line + 1, end = from.line + lines; cur <= end; ++cur)
                        cm.indentLine(cur, "smart");
                }));
            }));
            // Applies automatic mode-aware indentation to the specified range
            CodeMirror.defineExtension("autoIndentRange", (/**
             * @param {?} from
             * @param {?} to
             * @return {?}
             */
            function (from, to) {
                /** @type {?} */
                var cmInstance = this;
                this.operation((/**
                 * @return {?}
                 */
                function () {
                    for (var i = from.line; i <= to.line; i++) {
                        cmInstance.indentLine(i, "smart");
                    }
                }));
            }));
            this.editor = this.codeEditor.codeMirror;
            /** @type {?} */
            const doc = this.editor.getDoc();
            this.editor.on('change', (/**
             * @param {?} editor
             * @param {?} event
             * @return {?}
             */
            (editor, event) => {
                this.content = editor.getDoc().getValue();
                this.contentChange.emit(this.content);
                this.onChangeRegister(this.content);
            }));
            this.editor.on('dragstart', (/**
             * @param {?} editor
             * @param {?} event
             * @return {?}
             */
            (editor, event) => {
                editor.getDoc().getValue();
            }));
            this.editor.on('dragover', (/**
             * @param {?} editor
             * @param {?} event
             * @return {?}
             */
            (editor, event) => {
            }));
            this.editor.on('dragenter', (/**
             * @param {?} editor
             * @param {?} event
             * @return {?}
             */
            (editor, event) => {
            }));
            this.editor.on('dragleave', (/**
             * @param {?} editor
             * @param {?} event
             * @return {?}
             */
            (editor, event) => {
                editor.getDoc().getValue();
            }));
            this.editor.on('drop', (/**
             * @param {?} editor
             * @param {?} event
             * @return {?}
             */
            (editor, event) => {
                editor.getDoc().getValue();
            }));
        }));
    }
    /**
     * @param {?} event
     * @return {?}
     */
    setEditorContent(event) {
        this.contentChange.emit(event);
    }
    /**
     * @param {?} val
     * @return {?}
     */
    writeValue(val) {
        this.content = val;
    }
    /**
     * @param {?} fn
     * @return {?}
     */
    registerOnChange(fn) {
        this.onChangeRegister = fn;
    }
    /**
     * @param {?} fn
     * @return {?}
     */
    registerOnTouched(fn) {
        this.onTouched = fn;
    }
    /**
     * @param {?} boolv
     * @return {?}
     */
    setDisabledState(boolv) {
        this.disabled = boolv;
    }
    /**
     * @param {?} cm
     * @param {?} option
     * @return {?}
     */
    synonyms(cm, option) {
        // var vm = this;
        return new Promise((/**
         * @param {?} accept
         * @return {?}
         */
        function (accept) {
            /** @type {?} */
            const cursor = cm.getCursor();
            /** @type {?} */
            const token = cm.getTokenAt(cursor);
            /** @type {?} */
            const start = token.start;
            /** @type {?} */
            const end = cursor.ch;
            /** @type {?} */
            const line = cursor.line;
            /** @type {?} */
            let word = token.string;
            word = word.replace('.', '');
            word = word.toLowerCase().replace('obj', '');
            if (word.length == 0) {
                return;
            }
            /** @type {?} */
            let url = cm.options.extraKeys.modelRequest.url.replace('{word}', word);
            cm.options.extraKeys.getCall.getData(url).toPromise().then((/**
             * @param {?} res
             * @return {?}
             */
            (res) => {
                /** @type {?} */
                let autoList = [];
                if (res && res.length > 0) {
                    autoList = res;
                }
                /** @type {?} */
                const iStart = start + end;
                /** @type {?} */
                const iEnd = iStart + 1;
                return accept({
                    list: autoList,
                    from: CodeMirror.Pos(line, iStart),
                    to: CodeMirror.Pos(line, iEnd)
                });
                return accept(null);
            }));
        }));
    }
}
CodeEditorComponent.decorators = [
    { type: Component, args: [{
                selector: 'app-code-editor',
                template: "<ngx-codemirror #codeeditor [(ngModel)]=\"content\" [options]=\"options\" (ngModelChange)=\"setEditorContent($event)\">\r\n</ngx-codemirror>\r\n",
                providers: [{
                        provide: NG_VALUE_ACCESSOR,
                        useExisting: forwardRef((/**
                         * @return {?}
                         */
                        () => CodeEditorComponent)),
                        multi: true
                    }],
                styles: [""]
            }] }
];
/** @nocollapse */
CodeEditorComponent.ctorParameters = () => [
    { type: CodeEditorService },
    { type: HttpClient }
];
CodeEditorComponent.propDecorators = {
    codeEditor: [{ type: ViewChild, args: ['codeeditor', { static: false },] }],
    options: [{ type: Input }],
    content: [{ type: Input }],
    disabled: [{ type: Input }],
    modelRequest: [{ type: Input }],
    isReadonly: [{ type: Input }],
    contentChange: [{ type: Output }]
};
if (false) {
    /**
     * @type {?}
     * @private
     */
    CodeEditorComponent.prototype.codeEditor;
    /** @type {?} */
    CodeEditorComponent.prototype.editor;
    /** @type {?} */
    CodeEditorComponent.prototype.options;
    /** @type {?} */
    CodeEditorComponent.prototype.content;
    /** @type {?} */
    CodeEditorComponent.prototype.disabled;
    /** @type {?} */
    CodeEditorComponent.prototype.modelRequest;
    /** @type {?} */
    CodeEditorComponent.prototype.isReadonly;
    /** @type {?} */
    CodeEditorComponent.prototype.contentChange;
    /** @type {?} */
    CodeEditorComponent.prototype.onTouched;
    /** @type {?} */
    CodeEditorComponent.prototype.onChangeRegister;
    /** @type {?} */
    CodeEditorComponent.prototype.formatCode;
    /** @type {?} */
    CodeEditorComponent.prototype.snippet;
    /**
     * @type {?}
     * @private
     */
    CodeEditorComponent.prototype.codeEditorService;
    /**
     * @type {?}
     * @private
     */
    CodeEditorComponent.prototype.httpClient;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiY29kZS1lZGl0b3IuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLWNsYWltcy1saWIvIiwic291cmNlcyI6WyJsaWIvY29tcG9uZW50cy9jb2RlLWVkaXRvci9jb2RlLWVkaXRvci5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUsVUFBVSxFQUFFLE1BQU0sc0JBQXNCLENBQUM7QUFHbEQsT0FBTyxFQUFFLGlCQUFpQixFQUFFLE1BQU0sdUJBQXVCLENBQUM7QUFDMUQsT0FBTyxFQUF3QixpQkFBaUIsRUFBRSxNQUFNLGdCQUFnQixDQUFDO0FBQ3pFLE9BQU8sRUFBRSxTQUFTLEVBQUUsS0FBSyxFQUFVLE1BQU0sRUFBRSxTQUFTLEVBQUUsWUFBWSxFQUFFLFVBQVUsRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUN0RyxPQUFPLEtBQUssVUFBVSxNQUFNLDJCQUEyQixDQUFDOzs7O0FBR3hELCtCQVVDOzs7SUFUQyx1Q0FBcUI7O0lBQ3JCLHdDQUFzQjs7SUFDdEIsaUNBQWM7O0lBQ2QsZ0NBQWE7O0lBQ2IscUNBQWtCOztJQUNsQiw2Q0FBMkI7O0lBQzNCLHlDQUF1Qjs7SUFDdkIsZ0NBQWM7O0lBQ2Qsb0NBQWtCOztBQWFwQixNQUFNLE9BQU8sbUJBQW1COzs7OztJQWE5QixZQUFvQixpQkFBb0MsRUFBVSxVQUFzQjtRQUFwRSxzQkFBaUIsR0FBakIsaUJBQWlCLENBQW1CO1FBQVUsZUFBVSxHQUFWLFVBQVUsQ0FBWTtRQVIvRSxZQUFPLEdBQUcsRUFBRSxDQUFDO1FBQ04sYUFBUSxHQUFHLEtBQUssQ0FBQztRQUV4QixlQUFVLEdBQUcsS0FBSyxDQUFDO1FBQ2xCLGtCQUFhLEdBQUcsSUFBSSxZQUFZLEVBQVUsQ0FBQztRQUU5QyxjQUFTOzs7UUFBZSxHQUFHLEVBQUUsR0FBRyxDQUFDLEVBQUM7UUFDbEMscUJBQWdCOzs7O1FBQUcsQ0FBQyxHQUFHLEVBQUUsRUFBRSxHQUFHLENBQUMsRUFBQztRQWlIdkMsZUFBVTs7O1FBQUcsR0FBRyxFQUFFOztnQkFDWixVQUFVLEdBQUcsSUFBSSxDQUFDLE1BQU0sQ0FBQyxTQUFTLEVBQUU7WUFDeEMsSUFBSSxDQUFDLE1BQU0sQ0FBQyxlQUFlLENBQUMsRUFBRSxJQUFJLEVBQUUsQ0FBQyxFQUFFLEVBQUUsRUFBRSxDQUFDLEVBQUUsRUFBRSxFQUFFLElBQUksRUFBRSxVQUFVLEVBQUUsQ0FBQyxDQUFDO1FBQ3hFLENBQUMsRUFBQTtRQUVELFlBQU87Ozs7UUFBRyxVQUFVLE1BQU07WUFDeEIsVUFBVSxDQUFDLFFBQVEsQ0FBQyxNQUFNOzs7WUFBRTs7c0JBQ3BCLE1BQU0sR0FBRyxJQUFJLENBQUMsTUFBTSxDQUFDLFNBQVMsRUFBRTs7c0JBQ2hDLEtBQUssR0FBRyxJQUFJLENBQUMsTUFBTSxDQUFDLFVBQVUsQ0FBQyxNQUFNLENBQUM7O3NCQUN0QyxLQUFLLEdBQVcsS0FBSyxDQUFDLEtBQUs7O3NCQUMzQixHQUFHLEdBQVcsTUFBTSxDQUFDLEVBQUU7O3NCQUN2QixJQUFJLEdBQVcsTUFBTSxDQUFDLElBQUk7O3NCQUMxQixXQUFXLEdBQVcsS0FBSyxDQUFDLE1BQU07WUFDMUMsQ0FBQyxHQUFFLEVBQUUsY0FBYyxFQUFFLEtBQUssRUFBRSxDQUFDLENBQUE7UUFDL0IsQ0FBQyxFQUFBO0lBOUgyRixDQUFDOzs7O0lBRTdGLFFBQVE7UUFDTixJQUFJLENBQUMsT0FBTyxHQUFHO1lBQ2IsV0FBVyxFQUFFLElBQUk7WUFDakIsWUFBWSxFQUFFLElBQUk7WUFDbEIsUUFBUSxFQUFFLElBQUksQ0FBQyxVQUFVO1lBQ3pCLEtBQUssRUFBRSxjQUFjO1lBQ3JCLElBQUksRUFBRSxFQUFFLElBQUksRUFBRSxXQUFXLEVBQUU7WUFDM0IsV0FBVyxFQUFFLEVBQUUsSUFBSSxFQUFFLElBQUksQ0FBQyxRQUFRLENBQUMsSUFBSSxDQUFDLElBQUksQ0FBQyxFQUFFO1lBQy9DLFNBQVMsRUFBRTtnQkFDVCxPQUFPLEVBQUUsSUFBSSxDQUFDLGlCQUFpQjtnQkFDL0IsWUFBWSxFQUFFLElBQUksQ0FBQyxZQUFZO2dCQUMvQixLQUFLOzs7O2dCQUFHLFVBQVUsTUFBTTtvQkFDdEIsTUFBTSxDQUFDLE9BQU8sQ0FBQyxLQUFLLENBQUMsSUFBSSxFQUFFLENBQUM7Z0JBQzlCLENBQUMsQ0FBQTtnQkFDRCxXQUFXOzs7O2dCQUFHLFVBQVUsTUFBTTtvQkFDNUIsTUFBTSxDQUFDLE9BQU8sQ0FBQyxLQUFLLENBQUMsSUFBSSxFQUFFLENBQUM7Z0JBQzlCLENBQUMsQ0FBQTtnQkFDRCxZQUFZLEVBQUUsY0FBYztnQkFDNUIsT0FBTzs7OztnQkFBRSxVQUFVLE1BQU07b0JBQ3ZCLCtCQUErQjtnQkFDakMsQ0FBQyxDQUFBO2dCQUNELFFBQVE7Ozs7Z0JBQUUsVUFBVSxNQUFNO29CQUN4QiwrQkFBK0I7Z0JBQ2pDLENBQUMsQ0FBQTthQUNGO1lBQ0QsaUJBQWlCLEVBQUUsSUFBSTtZQUN2QixhQUFhLEVBQUUsSUFBSTtZQUNuQixJQUFJLEVBQUUsSUFBSTtZQUVWLFFBQVEsRUFBRSxJQUFJO1NBRWYsQ0FBQztJQUNKLENBQUM7Ozs7SUFFRCxlQUFlO1FBQ2IsVUFBVTs7O1FBQUMsR0FBRyxFQUFFO1lBQ2QsVUFBVSxDQUFDLGVBQWUsQ0FBQyxpQkFBaUI7Ozs7O1lBQUUsVUFBVSxJQUFJLEVBQUUsRUFBRTs7b0JBQzFELEVBQUUsR0FBRyxJQUFJOztvQkFDVCxLQUFLLEdBQUcsRUFBRSxDQUFDLE9BQU8sRUFBRTs7b0JBQUUsSUFBSSxHQUFHLEVBQUUsQ0FBQyxRQUFRLENBQUMsSUFBSSxFQUFFLEVBQUUsQ0FBQyxDQUFDLEtBQUssQ0FBQyxJQUFJLENBQUM7O29CQUM5RCxLQUFLLEdBQUcsVUFBVSxDQUFDLFNBQVMsQ0FBQyxLQUFLLEVBQUUsRUFBRSxDQUFDLFVBQVUsQ0FBQyxJQUFJLENBQUMsQ0FBQyxLQUFLLENBQUM7O29CQUM5RCxPQUFPLEdBQUcsRUFBRSxDQUFDLFNBQVMsQ0FBQyxTQUFTLENBQUM7O29CQUVqQyxHQUFHLEdBQUcsRUFBRTs7b0JBQUUsS0FBSyxHQUFHLENBQUM7O29CQUFFLEtBQUssR0FBRyxJQUFJLENBQUMsRUFBRSxJQUFJLENBQUM7Ozs7Z0JBQzdDLFNBQVMsT0FBTztvQkFDZCxHQUFHLElBQUksSUFBSSxDQUFDO29CQUNaLEtBQUssR0FBRyxJQUFJLENBQUM7b0JBQ2IsRUFBRSxLQUFLLENBQUM7Z0JBQ1YsQ0FBQztnQkFFRCxLQUFLLElBQUksQ0FBQyxHQUFHLENBQUMsRUFBRSxDQUFDLEdBQUcsSUFBSSxDQUFDLE1BQU0sRUFBRSxFQUFFLENBQUMsRUFBRTs7d0JBQ2hDLE1BQU0sR0FBRyxJQUFJLFVBQVUsQ0FBQyxZQUFZLENBQUMsSUFBSSxDQUFDLENBQUMsQ0FBQyxFQUFFLE9BQU8sQ0FBQztvQkFDMUQsT0FBTyxDQUFDLE1BQU0sQ0FBQyxHQUFHLEVBQUUsRUFBRTs7NEJBQ2hCLEtBQUssR0FBRyxVQUFVLENBQUMsU0FBUyxDQUFDLEtBQUssRUFBRSxLQUFLLENBQUM7OzRCQUMxQyxLQUFLLEdBQUcsS0FBSyxDQUFDLEtBQUssQ0FBQyxNQUFNLEVBQUUsS0FBSyxDQUFDOzs0QkFBRSxHQUFHLEdBQUcsTUFBTSxDQUFDLE9BQU8sRUFBRTt3QkFDOUQsTUFBTSxDQUFDLEtBQUssR0FBRyxNQUFNLENBQUMsR0FBRyxDQUFDO3dCQUMxQixJQUFJLENBQUMsS0FBSyxJQUFJLElBQUksQ0FBQyxJQUFJLENBQUMsR0FBRyxDQUFDLEVBQUU7NEJBQzVCLEdBQUcsSUFBSSxHQUFHLENBQUM7NEJBQ1gsS0FBSyxHQUFHLEtBQUssQ0FBQzt5QkFDZjt3QkFDRCxJQUFJLENBQUMsS0FBSyxJQUFJLEtBQUssQ0FBQyxJQUFJLENBQUMsaUJBQWlCOzRCQUN4QyxLQUFLLENBQUMsSUFBSSxDQUFDLGlCQUFpQixDQUFDLEtBQUssRUFBRSxHQUFHLEVBQUUsTUFBTSxDQUFDLE1BQU0sQ0FBQyxLQUFLLENBQUMsTUFBTSxDQUFDLEdBQUcsQ0FBQyxJQUFJLElBQUksQ0FBQyxDQUFDLEdBQUcsQ0FBQyxDQUFDLElBQUksRUFBRSxFQUFFLEtBQUssQ0FBQyxLQUFLLENBQUM7NEJBQzNHLE9BQU8sRUFBRSxDQUFDO3FCQUNiO29CQUNELElBQUksQ0FBQyxNQUFNLENBQUMsR0FBRyxJQUFJLEtBQUssQ0FBQyxTQUFTO3dCQUFFLEtBQUssQ0FBQyxTQUFTLENBQUMsS0FBSyxDQUFDLENBQUM7b0JBQzNELElBQUksQ0FBQyxLQUFLO3dCQUFFLE9BQU8sRUFBRSxDQUFDO2lCQUN2QjtnQkFFRCxFQUFFLENBQUMsU0FBUzs7O2dCQUFDO29CQUNYLEVBQUUsQ0FBQyxZQUFZLENBQUMsR0FBRyxFQUFFLElBQUksRUFBRSxFQUFFLENBQUMsQ0FBQztvQkFDL0IsS0FBSyxJQUFJLEdBQUcsR0FBRyxJQUFJLENBQUMsSUFBSSxHQUFHLENBQUMsRUFBRSxHQUFHLEdBQUcsSUFBSSxDQUFDLElBQUksR0FBRyxLQUFLLEVBQUUsR0FBRyxJQUFJLEdBQUcsRUFBRSxFQUFFLEdBQUc7d0JBQ3RFLEVBQUUsQ0FBQyxVQUFVLENBQUMsR0FBRyxFQUFFLE9BQU8sQ0FBQyxDQUFDO2dCQUNoQyxDQUFDLEVBQUMsQ0FBQztZQUNMLENBQUMsRUFBQyxDQUFDO1lBRUgsa0VBQWtFO1lBQ2xFLFVBQVUsQ0FBQyxlQUFlLENBQUMsaUJBQWlCOzs7OztZQUFFLFVBQVUsSUFBSSxFQUFFLEVBQUU7O29CQUMxRCxVQUFVLEdBQUcsSUFBSTtnQkFDckIsSUFBSSxDQUFDLFNBQVM7OztnQkFBQztvQkFDYixLQUFLLElBQUksQ0FBQyxHQUFHLElBQUksQ0FBQyxJQUFJLEVBQUUsQ0FBQyxJQUFJLEVBQUUsQ0FBQyxJQUFJLEVBQUUsQ0FBQyxFQUFFLEVBQUU7d0JBQ3pDLFVBQVUsQ0FBQyxVQUFVLENBQUMsQ0FBQyxFQUFFLE9BQU8sQ0FBQyxDQUFDO3FCQUNuQztnQkFDSCxDQUFDLEVBQUMsQ0FBQztZQUNMLENBQUMsRUFBQyxDQUFDO1lBQ0gsSUFBSSxDQUFDLE1BQU0sR0FBRyxJQUFJLENBQUMsVUFBVSxDQUFDLFVBQVUsQ0FBQzs7a0JBRW5DLEdBQUcsR0FBRyxJQUFJLENBQUMsTUFBTSxDQUFDLE1BQU0sRUFBRTtZQUNoQyxJQUFJLENBQUMsTUFBTSxDQUFDLEVBQUUsQ0FBQyxRQUFROzs7OztZQUFFLENBQUMsTUFBeUIsRUFBRSxLQUFZLEVBQUUsRUFBRTtnQkFDbkUsSUFBSSxDQUFDLE9BQU8sR0FBRyxNQUFNLENBQUMsTUFBTSxFQUFFLENBQUMsUUFBUSxFQUFFLENBQUM7Z0JBQzFDLElBQUksQ0FBQyxhQUFhLENBQUMsSUFBSSxDQUFDLElBQUksQ0FBQyxPQUFPLENBQUMsQ0FBQztnQkFDdEMsSUFBSSxDQUFDLGdCQUFnQixDQUFDLElBQUksQ0FBQyxPQUFPLENBQUMsQ0FBQztZQUN0QyxDQUFDLEVBQUMsQ0FBQztZQUNILElBQUksQ0FBQyxNQUFNLENBQUMsRUFBRSxDQUFDLFdBQVc7Ozs7O1lBQUUsQ0FBQyxNQUF5QixFQUFFLEtBQVksRUFBRSxFQUFFO2dCQUN0RSxNQUFNLENBQUMsTUFBTSxFQUFFLENBQUMsUUFBUSxFQUFFLENBQUM7WUFDN0IsQ0FBQyxFQUFDLENBQUM7WUFDSCxJQUFJLENBQUMsTUFBTSxDQUFDLEVBQUUsQ0FBQyxVQUFVOzs7OztZQUFFLENBQUMsTUFBeUIsRUFBRSxLQUFZLEVBQUUsRUFBRTtZQUN2RSxDQUFDLEVBQUMsQ0FBQztZQUNILElBQUksQ0FBQyxNQUFNLENBQUMsRUFBRSxDQUFDLFdBQVc7Ozs7O1lBQUUsQ0FBQyxNQUF5QixFQUFFLEtBQVksRUFBRSxFQUFFO1lBQ3hFLENBQUMsRUFBQyxDQUFDO1lBQ0gsSUFBSSxDQUFDLE1BQU0sQ0FBQyxFQUFFLENBQUMsV0FBVzs7Ozs7WUFBRSxDQUFDLE1BQXlCLEVBQUUsS0FBWSxFQUFFLEVBQUU7Z0JBQ3RFLE1BQU0sQ0FBQyxNQUFNLEVBQUUsQ0FBQyxRQUFRLEVBQUUsQ0FBQztZQUM3QixDQUFDLEVBQUMsQ0FBQztZQUNILElBQUksQ0FBQyxNQUFNLENBQUMsRUFBRSxDQUFDLE1BQU07Ozs7O1lBQUUsQ0FBQyxNQUF5QixFQUFFLEtBQVksRUFBRSxFQUFFO2dCQUNqRSxNQUFNLENBQUMsTUFBTSxFQUFFLENBQUMsUUFBUSxFQUFFLENBQUM7WUFDN0IsQ0FBQyxFQUFDLENBQUM7UUFDTCxDQUFDLEVBQUMsQ0FBQztJQUNMLENBQUM7Ozs7O0lBRUQsZ0JBQWdCLENBQUMsS0FBSztRQUNwQixJQUFJLENBQUMsYUFBYSxDQUFDLElBQUksQ0FBQyxLQUFLLENBQUMsQ0FBQztJQUNqQyxDQUFDOzs7OztJQW1CRCxVQUFVLENBQUMsR0FBUTtRQUNqQixJQUFJLENBQUMsT0FBTyxHQUFHLEdBQUcsQ0FBQztJQUNyQixDQUFDOzs7OztJQUVELGdCQUFnQixDQUFDLEVBQU87UUFDdEIsSUFBSSxDQUFDLGdCQUFnQixHQUFHLEVBQUUsQ0FBQztJQUM3QixDQUFDOzs7OztJQUVELGlCQUFpQixDQUFDLEVBQU87UUFDdkIsSUFBSSxDQUFDLFNBQVMsR0FBRyxFQUFFLENBQUM7SUFDdEIsQ0FBQzs7Ozs7SUFFRCxnQkFBZ0IsQ0FBQyxLQUFjO1FBQzdCLElBQUksQ0FBQyxRQUFRLEdBQUcsS0FBSyxDQUFDO0lBQ3hCLENBQUM7Ozs7OztJQUVELFFBQVEsQ0FBQyxFQUFFLEVBQUUsTUFBTTtRQUNqQixpQkFBaUI7UUFDakIsT0FBTyxJQUFJLE9BQU87Ozs7UUFDaEIsVUFBVSxNQUFNOztrQkFFUixNQUFNLEdBQUcsRUFBRSxDQUFDLFNBQVMsRUFBRTs7a0JBQ3ZCLEtBQUssR0FBRyxFQUFFLENBQUMsVUFBVSxDQUFDLE1BQU0sQ0FBQzs7a0JBQzdCLEtBQUssR0FBVyxLQUFLLENBQUMsS0FBSzs7a0JBQzNCLEdBQUcsR0FBVyxNQUFNLENBQUMsRUFBRTs7a0JBQ3ZCLElBQUksR0FBVyxNQUFNLENBQUMsSUFBSTs7Z0JBRTVCLElBQUksR0FBVyxLQUFLLENBQUMsTUFBTTtZQUMvQixJQUFJLEdBQUcsSUFBSSxDQUFDLE9BQU8sQ0FBQyxHQUFHLEVBQUUsRUFBRSxDQUFDLENBQUE7WUFDNUIsSUFBSSxHQUFHLElBQUksQ0FBQyxXQUFXLEVBQUUsQ0FBQyxPQUFPLENBQUMsS0FBSyxFQUFFLEVBQUUsQ0FBQyxDQUFDO1lBQzdDLElBQUcsSUFBSSxDQUFDLE1BQU0sSUFBSSxDQUFDLEVBQUM7Z0JBQUMsT0FBTzthQUFDOztnQkFFekIsR0FBRyxHQUFHLEVBQUUsQ0FBQyxPQUFPLENBQUMsU0FBUyxDQUFDLFlBQVksQ0FBQyxHQUFHLENBQUMsT0FBTyxDQUFDLFFBQVEsRUFBRSxJQUFJLENBQUM7WUFDdkUsRUFBRSxDQUFDLE9BQU8sQ0FBQyxTQUFTLENBQUMsT0FBTyxDQUFDLE9BQU8sQ0FBQyxHQUFHLENBQUMsQ0FBQyxTQUFTLEVBQUUsQ0FBQyxJQUFJOzs7O1lBQ3hELENBQUMsR0FBRyxFQUFFLEVBQUU7O29CQUNGLFFBQVEsR0FBRyxFQUFFO2dCQUNqQixJQUFJLEdBQUcsSUFBSSxHQUFHLENBQUMsTUFBTSxHQUFHLENBQUMsRUFBRTtvQkFDekIsUUFBUSxHQUFHLEdBQUcsQ0FBQztpQkFDaEI7O3NCQUNLLE1BQU0sR0FBRyxLQUFLLEdBQUcsR0FBRzs7c0JBQ3BCLElBQUksR0FBRyxNQUFNLEdBQUUsQ0FBQztnQkFDdEIsT0FBTyxNQUFNLENBQUM7b0JBQ1osSUFBSSxFQUFFLFFBQVE7b0JBQ2QsSUFBSSxFQUFFLFVBQVUsQ0FBQyxHQUFHLENBQUMsSUFBSSxFQUFFLE1BQU0sQ0FBQztvQkFDbEMsRUFBRSxFQUFFLFVBQVUsQ0FBQyxHQUFHLENBQUMsSUFBSSxFQUFFLElBQUksQ0FBQztpQkFDL0IsQ0FBQyxDQUFBO2dCQUNGLE9BQU8sTUFBTSxDQUFDLElBQUksQ0FBQyxDQUFBO1lBQ3JCLENBQUMsRUFBQyxDQUFBO1FBQ04sQ0FBQyxFQUVGLENBQUE7SUFDSCxDQUFDOzs7WUE1TUYsU0FBUyxTQUFDO2dCQUNULFFBQVEsRUFBRSxpQkFBaUI7Z0JBQzNCLDRKQUEyQztnQkFFM0MsU0FBUyxFQUFFLENBQUM7d0JBQ1YsT0FBTyxFQUFFLGlCQUFpQjt3QkFDMUIsV0FBVyxFQUFFLFVBQVU7Ozt3QkFBQyxHQUFHLEVBQUUsQ0FBQyxtQkFBbUIsRUFBQzt3QkFDbEQsS0FBSyxFQUFFLElBQUk7cUJBQ1osQ0FBQzs7YUFDSDs7OztZQTNCUSxpQkFBaUI7WUFIakIsVUFBVTs7O3lCQWdDaEIsU0FBUyxTQUFDLFlBQVksRUFBRSxFQUFFLE1BQU0sRUFBRSxLQUFLLEVBQUU7c0JBR3pDLEtBQUs7c0JBQ0wsS0FBSzt1QkFDTCxLQUFLOzJCQUNMLEtBQUs7eUJBQ0wsS0FBSzs0QkFDTCxNQUFNOzs7Ozs7O0lBUlAseUNBQStEOztJQUMvRCxxQ0FBWTs7SUFFWixzQ0FBc0I7O0lBQ3RCLHNDQUFzQjs7SUFDdEIsdUNBQWlDOztJQUNqQywyQ0FBZ0M7O0lBQ2hDLHlDQUE0Qjs7SUFDNUIsNENBQXFEOztJQUVyRCx3Q0FBeUM7O0lBQ3pDLCtDQUF1Qzs7SUFpSHZDLHlDQUdDOztJQUVELHNDQVNDOzs7OztJQTlIVyxnREFBNEM7Ozs7O0lBQUUseUNBQThCIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgSHR0cENsaWVudCB9IGZyb20gJ0Bhbmd1bGFyL2NvbW1vbi9odHRwJztcclxuaW1wb3J0IHsgbWFwIH0gZnJvbSAncnhqcy9vcGVyYXRvcnMnO1xyXG5pbXBvcnQgeyBJUmVxdWVzdCB9IGZyb20gJy4vLi4vLi4vbW9kZWxzL3N0YXJ0dXAvY29uZmlndXJhdGlvbi5tb2RlbCc7XHJcbmltcG9ydCB7IENvZGVFZGl0b3JTZXJ2aWNlIH0gZnJvbSAnLi9jb2RlLWVkaXRvci5zZXJ2aWNlJztcclxuaW1wb3J0IHsgQ29udHJvbFZhbHVlQWNjZXNzb3IsIE5HX1ZBTFVFX0FDQ0VTU09SIH0gZnJvbSAnQGFuZ3VsYXIvZm9ybXMnO1xyXG5pbXBvcnQgeyBDb21wb25lbnQsIElucHV0LCBPbkluaXQsIE91dHB1dCwgVmlld0NoaWxkLCBFdmVudEVtaXR0ZXIsIGZvcndhcmRSZWYgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0ICogYXMgQ29kZU1pcnJvciBmcm9tICdjb2RlbWlycm9yL2xpYi9jb2RlbWlycm9yJztcclxuXHJcblxyXG5pbnRlcmZhY2UgQ29kZU1pcnJvck9wdGlvbiB7XHJcbiAgbGluZU51bWJlcnM6IGJvb2xlYW47XHJcbiAgbGluZVdyYXBwaW5nOiBib29sZWFuO1xyXG4gIHRoZW1lOiBzdHJpbmc7XHJcbiAgbW9kZTogb2JqZWN0O1xyXG4gIGV4dHJhS2V5czogb2JqZWN0O1xyXG4gIGF1dG9DbG9zZUJyYWNrZXRzOiBib29sZWFuO1xyXG4gIG1hdGNoQnJhY2tldHM6IGJvb2xlYW47XHJcbiAgbGludDogYm9vbGVhbjtcclxuICBkcmFnRHJvcDogYm9vbGVhbjtcclxufVxyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6ICdhcHAtY29kZS1lZGl0b3InLFxyXG4gIHRlbXBsYXRlVXJsOiAnLi9jb2RlLWVkaXRvci5jb21wb25lbnQuaHRtbCcsXHJcbiAgc3R5bGVVcmxzOiBbJy4vY29kZS1lZGl0b3IuY29tcG9uZW50LnNjc3MnXSxcclxuICBwcm92aWRlcnM6IFt7XHJcbiAgICBwcm92aWRlOiBOR19WQUxVRV9BQ0NFU1NPUixcclxuICAgIHVzZUV4aXN0aW5nOiBmb3J3YXJkUmVmKCgpID0+IENvZGVFZGl0b3JDb21wb25lbnQpLFxyXG4gICAgbXVsdGk6IHRydWVcclxuICB9XVxyXG59KVxyXG5leHBvcnQgY2xhc3MgQ29kZUVkaXRvckNvbXBvbmVudCBpbXBsZW1lbnRzIE9uSW5pdCwgQ29udHJvbFZhbHVlQWNjZXNzb3Ige1xyXG4gIEBWaWV3Q2hpbGQoJ2NvZGVlZGl0b3InLCB7IHN0YXRpYzogZmFsc2UgfSkgcHJpdmF0ZSBjb2RlRWRpdG9yO1xyXG4gIGVkaXRvcjogYW55O1xyXG5cclxuICBASW5wdXQoKSBvcHRpb25zOiBhbnk7XHJcbiAgQElucHV0KCkgY29udGVudCA9ICcnO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBkaXNhYmxlZCA9IGZhbHNlO1xyXG4gIEBJbnB1dCgpIG1vZGVsUmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgQElucHV0KCkgaXNSZWFkb25seSA9IGZhbHNlO1xyXG4gIEBPdXRwdXQoKSBjb250ZW50Q2hhbmdlID0gbmV3IEV2ZW50RW1pdHRlcjxzdHJpbmc+KCk7XHJcblxyXG4gIHB1YmxpYyBvblRvdWNoZWQ6ICgpID0+IHZvaWQgPSAoKSA9PiB7IH07XHJcbiAgcHVibGljIG9uQ2hhbmdlUmVnaXN0ZXIgPSAodmFsKSA9PiB7IH07XHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSBjb2RlRWRpdG9yU2VydmljZTogQ29kZUVkaXRvclNlcnZpY2UsIHByaXZhdGUgaHR0cENsaWVudDogSHR0cENsaWVudCkgeyB9XHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gICAgdGhpcy5vcHRpb25zID0ge1xyXG4gICAgICBsaW5lTnVtYmVyczogdHJ1ZSxcclxuICAgICAgbGluZVdyYXBwaW5nOiB0cnVlLFxyXG4gICAgICByZWFkT25seTogdGhpcy5pc1JlYWRvbmx5LFxyXG4gICAgICB0aGVtZTogJ2Jhc2UxNi1saWdodCcsXHJcbiAgICAgIG1vZGU6IHsgbmFtZTogJ3RleHQveC12YicgfSxcclxuICAgICAgaGludE9wdGlvbnM6IHsgaGludDogdGhpcy5zeW5vbnltcy5iaW5kKHRoaXMpIH0sXHJcbiAgICAgIGV4dHJhS2V5czoge1xyXG4gICAgICAgIGdldENhbGw6IHRoaXMuY29kZUVkaXRvclNlcnZpY2UsXHJcbiAgICAgICAgbW9kZWxSZXF1ZXN0OiB0aGlzLm1vZGVsUmVxdWVzdCxcclxuICAgICAgICAnVGFiJzogIGZ1bmN0aW9uIChvcHRpb24pIHtcclxuICAgICAgICAgIG9wdGlvbi5kaXNwbGF5LmlucHV0LmJsdXIoKTtcclxuICAgICAgICB9LFxyXG4gICAgICAgICdTaGlmdC1UYWInOiAgZnVuY3Rpb24gKG9wdGlvbikge1xyXG4gICAgICAgICAgb3B0aW9uLmRpc3BsYXkuaW5wdXQuYmx1cigpO1xyXG4gICAgICAgIH0sXHJcbiAgICAgICAgJ0N0cmwtU3BhY2UnOiAnYXV0b2NvbXBsZXRlJyxcclxuICAgICAgICAnQ21kLUUnOiBmdW5jdGlvbiAob3B0aW9uKSB7XHJcbiAgICAgICAgICAvLyBvcHRpb24uZGlzcGxheS5pbnB1dC5ibHVyKCk7XHJcbiAgICAgICAgfSxcclxuICAgICAgICAnQ3RybC1FJzogZnVuY3Rpb24gKG9wdGlvbikge1xyXG4gICAgICAgICAgLy8gb3B0aW9uLmRpc3BsYXkuaW5wdXQuYmx1cigpO1xyXG4gICAgICAgIH1cclxuICAgICAgfSxcclxuICAgICAgYXV0b0Nsb3NlQnJhY2tldHM6IHRydWUsXHJcbiAgICAgIG1hdGNoQnJhY2tldHM6IHRydWUsXHJcbiAgICAgIGxpbnQ6IHRydWUsXHJcblxyXG4gICAgICBkcmFnRHJvcDogdHJ1ZSxcclxuXHJcbiAgICB9O1xyXG4gIH1cclxuXHJcbiAgbmdBZnRlclZpZXdJbml0KCkge1xyXG4gICAgc2V0VGltZW91dCgoKSA9PiB7XHJcbiAgICAgIENvZGVNaXJyb3IuZGVmaW5lRXh0ZW5zaW9uKFwiYXV0b0Zvcm1hdFJhbmdlXCIsIGZ1bmN0aW9uIChmcm9tLCB0bykge1xyXG4gICAgICAgIHZhciBjbSA9IHRoaXM7XHJcbiAgICAgICAgdmFyIG91dGVyID0gY20uZ2V0TW9kZSgpLCB0ZXh0ID0gY20uZ2V0UmFuZ2UoZnJvbSwgdG8pLnNwbGl0KFwiXFxuXCIpO1xyXG4gICAgICAgIHZhciBzdGF0ZSA9IENvZGVNaXJyb3IuY29weVN0YXRlKG91dGVyLCBjbS5nZXRUb2tlbkF0KGZyb20pLnN0YXRlKTtcclxuICAgICAgICB2YXIgdGFiU2l6ZSA9IGNtLmdldE9wdGlvbihcInRhYlNpemVcIik7XHJcblxyXG4gICAgICAgIHZhciBvdXQgPSBcIlwiLCBsaW5lcyA9IDAsIGF0U29sID0gZnJvbS5jaCA9PSAwO1xyXG4gICAgICAgIGZ1bmN0aW9uIG5ld2xpbmUoKSB7XHJcbiAgICAgICAgICBvdXQgKz0gXCJcXG5cIjtcclxuICAgICAgICAgIGF0U29sID0gdHJ1ZTtcclxuICAgICAgICAgICsrbGluZXM7XHJcbiAgICAgICAgfVxyXG5cclxuICAgICAgICBmb3IgKHZhciBpID0gMDsgaSA8IHRleHQubGVuZ3RoOyArK2kpIHtcclxuICAgICAgICAgIHZhciBzdHJlYW0gPSBuZXcgQ29kZU1pcnJvci5TdHJpbmdTdHJlYW0odGV4dFtpXSwgdGFiU2l6ZSk7XHJcbiAgICAgICAgICB3aGlsZSAoIXN0cmVhbS5lb2woKSkge1xyXG4gICAgICAgICAgICB2YXIgaW5uZXIgPSBDb2RlTWlycm9yLmlubmVyTW9kZShvdXRlciwgc3RhdGUpO1xyXG4gICAgICAgICAgICB2YXIgc3R5bGUgPSBvdXRlci50b2tlbihzdHJlYW0sIHN0YXRlKSwgY3VyID0gc3RyZWFtLmN1cnJlbnQoKTtcclxuICAgICAgICAgICAgc3RyZWFtLnN0YXJ0ID0gc3RyZWFtLnBvcztcclxuICAgICAgICAgICAgaWYgKCFhdFNvbCB8fCAvXFxTLy50ZXN0KGN1cikpIHtcclxuICAgICAgICAgICAgICBvdXQgKz0gY3VyO1xyXG4gICAgICAgICAgICAgIGF0U29sID0gZmFsc2U7XHJcbiAgICAgICAgICAgIH1cclxuICAgICAgICAgICAgaWYgKCFhdFNvbCAmJiBpbm5lci5tb2RlLm5ld2xpbmVBZnRlclRva2VuICYmXHJcbiAgICAgICAgICAgICAgaW5uZXIubW9kZS5uZXdsaW5lQWZ0ZXJUb2tlbihzdHlsZSwgY3VyLCBzdHJlYW0uc3RyaW5nLnNsaWNlKHN0cmVhbS5wb3MpIHx8IHRleHRbaSArIDFdIHx8IFwiXCIsIGlubmVyLnN0YXRlKSlcclxuICAgICAgICAgICAgICBuZXdsaW5lKCk7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICBpZiAoIXN0cmVhbS5wb3MgJiYgb3V0ZXIuYmxhbmtMaW5lKSBvdXRlci5ibGFua0xpbmUoc3RhdGUpO1xyXG4gICAgICAgICAgaWYgKCFhdFNvbCkgbmV3bGluZSgpO1xyXG4gICAgICAgIH1cclxuXHJcbiAgICAgICAgY20ub3BlcmF0aW9uKGZ1bmN0aW9uICgpIHtcclxuICAgICAgICAgIGNtLnJlcGxhY2VSYW5nZShvdXQsIGZyb20sIHRvKTtcclxuICAgICAgICAgIGZvciAodmFyIGN1ciA9IGZyb20ubGluZSArIDEsIGVuZCA9IGZyb20ubGluZSArIGxpbmVzOyBjdXIgPD0gZW5kOyArK2N1cilcclxuICAgICAgICAgICAgY20uaW5kZW50TGluZShjdXIsIFwic21hcnRcIik7XHJcbiAgICAgICAgfSk7XHJcbiAgICAgIH0pO1xyXG5cclxuICAgICAgLy8gQXBwbGllcyBhdXRvbWF0aWMgbW9kZS1hd2FyZSBpbmRlbnRhdGlvbiB0byB0aGUgc3BlY2lmaWVkIHJhbmdlXHJcbiAgICAgIENvZGVNaXJyb3IuZGVmaW5lRXh0ZW5zaW9uKFwiYXV0b0luZGVudFJhbmdlXCIsIGZ1bmN0aW9uIChmcm9tLCB0bykge1xyXG4gICAgICAgIHZhciBjbUluc3RhbmNlID0gdGhpcztcclxuICAgICAgICB0aGlzLm9wZXJhdGlvbihmdW5jdGlvbiAoKSB7XHJcbiAgICAgICAgICBmb3IgKHZhciBpID0gZnJvbS5saW5lOyBpIDw9IHRvLmxpbmU7IGkrKykge1xyXG4gICAgICAgICAgICBjbUluc3RhbmNlLmluZGVudExpbmUoaSwgXCJzbWFydFwiKTtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9KTtcclxuICAgICAgfSk7XHJcbiAgICAgIHRoaXMuZWRpdG9yID0gdGhpcy5jb2RlRWRpdG9yLmNvZGVNaXJyb3I7XHJcblxyXG4gICAgICBjb25zdCBkb2MgPSB0aGlzLmVkaXRvci5nZXREb2MoKTtcclxuICAgICAgdGhpcy5lZGl0b3Iub24oJ2NoYW5nZScsIChlZGl0b3I6IENvZGVNaXJyb3IuRWRpdG9yLCBldmVudDogRXZlbnQpID0+IHtcclxuICAgICAgICB0aGlzLmNvbnRlbnQgPSBlZGl0b3IuZ2V0RG9jKCkuZ2V0VmFsdWUoKTtcclxuICAgICAgICB0aGlzLmNvbnRlbnRDaGFuZ2UuZW1pdCh0aGlzLmNvbnRlbnQpO1xyXG4gICAgICAgIHRoaXMub25DaGFuZ2VSZWdpc3Rlcih0aGlzLmNvbnRlbnQpO1xyXG4gICAgICB9KTtcclxuICAgICAgdGhpcy5lZGl0b3Iub24oJ2RyYWdzdGFydCcsIChlZGl0b3I6IENvZGVNaXJyb3IuRWRpdG9yLCBldmVudDogRXZlbnQpID0+IHtcclxuICAgICAgICBlZGl0b3IuZ2V0RG9jKCkuZ2V0VmFsdWUoKTtcclxuICAgICAgfSk7XHJcbiAgICAgIHRoaXMuZWRpdG9yLm9uKCdkcmFnb3ZlcicsIChlZGl0b3I6IENvZGVNaXJyb3IuRWRpdG9yLCBldmVudDogRXZlbnQpID0+IHtcclxuICAgICAgfSk7XHJcbiAgICAgIHRoaXMuZWRpdG9yLm9uKCdkcmFnZW50ZXInLCAoZWRpdG9yOiBDb2RlTWlycm9yLkVkaXRvciwgZXZlbnQ6IEV2ZW50KSA9PiB7XHJcbiAgICAgIH0pO1xyXG4gICAgICB0aGlzLmVkaXRvci5vbignZHJhZ2xlYXZlJywgKGVkaXRvcjogQ29kZU1pcnJvci5FZGl0b3IsIGV2ZW50OiBFdmVudCkgPT4ge1xyXG4gICAgICAgIGVkaXRvci5nZXREb2MoKS5nZXRWYWx1ZSgpO1xyXG4gICAgICB9KTtcclxuICAgICAgdGhpcy5lZGl0b3Iub24oJ2Ryb3AnLCAoZWRpdG9yOiBDb2RlTWlycm9yLkVkaXRvciwgZXZlbnQ6IEV2ZW50KSA9PiB7XHJcbiAgICAgICAgZWRpdG9yLmdldERvYygpLmdldFZhbHVlKCk7XHJcbiAgICAgIH0pO1xyXG4gICAgfSk7XHJcbiAgfVxyXG5cclxuICBzZXRFZGl0b3JDb250ZW50KGV2ZW50KSB7XHJcbiAgICB0aGlzLmNvbnRlbnRDaGFuZ2UuZW1pdChldmVudCk7XHJcbiAgfVxyXG4gIGZvcm1hdENvZGUgPSAoKSA9PiB7XHJcbiAgICB2YXIgdG90YWxMaW5lcyA9IHRoaXMuZWRpdG9yLmxpbmVDb3VudCgpO1xyXG4gICAgdGhpcy5lZGl0b3IuYXV0b0Zvcm1hdFJhbmdlKHsgbGluZTogMCwgY2g6IDAgfSwgeyBsaW5lOiB0b3RhbExpbmVzIH0pO1xyXG4gIH1cclxuXHJcbiAgc25pcHBldCA9IGZ1bmN0aW9uIChvcHRpb24pIHtcclxuICAgIENvZGVNaXJyb3Iuc2hvd0hpbnQob3B0aW9uLCBmdW5jdGlvbiAoKTogYW55IHtcclxuICAgICAgY29uc3QgY3Vyc29yID0gdGhpcy5lZGl0b3IuZ2V0Q3Vyc29yKClcclxuICAgICAgY29uc3QgdG9rZW4gPSB0aGlzLmVkaXRvci5nZXRUb2tlbkF0KGN1cnNvcilcclxuICAgICAgY29uc3Qgc3RhcnQ6IG51bWJlciA9IHRva2VuLnN0YXJ0XHJcbiAgICAgIGNvbnN0IGVuZDogbnVtYmVyID0gY3Vyc29yLmNoXHJcbiAgICAgIGNvbnN0IGxpbmU6IG51bWJlciA9IGN1cnNvci5saW5lXHJcbiAgICAgIGNvbnN0IGN1cnJlbnRXb3JkOiBzdHJpbmcgPSB0b2tlbi5zdHJpbmdcclxuICAgIH0sIHsgY29tcGxldGVTaW5nbGU6IGZhbHNlIH0pXHJcbiAgfVxyXG5cclxuXHJcblxyXG4gIHdyaXRlVmFsdWUodmFsOiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMuY29udGVudCA9IHZhbDtcclxuICB9XHJcblxyXG4gIHJlZ2lzdGVyT25DaGFuZ2UoZm46IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5vbkNoYW5nZVJlZ2lzdGVyID0gZm47XHJcbiAgfVxyXG5cclxuICByZWdpc3Rlck9uVG91Y2hlZChmbjogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLm9uVG91Y2hlZCA9IGZuO1xyXG4gIH1cclxuXHJcbiAgc2V0RGlzYWJsZWRTdGF0ZShib29sdjogYm9vbGVhbik6IHZvaWQge1xyXG4gICAgdGhpcy5kaXNhYmxlZCA9IGJvb2x2O1xyXG4gIH1cclxuXHJcbiAgc3lub255bXMoY20sIG9wdGlvbikge1xyXG4gICAgLy8gdmFyIHZtID0gdGhpcztcclxuICAgIHJldHVybiBuZXcgUHJvbWlzZShcclxuICAgICAgZnVuY3Rpb24gKGFjY2VwdCkge1xyXG5cclxuICAgICAgICBjb25zdCBjdXJzb3IgPSBjbS5nZXRDdXJzb3IoKVxyXG4gICAgICAgIGNvbnN0IHRva2VuID0gY20uZ2V0VG9rZW5BdChjdXJzb3IpXHJcbiAgICAgICAgY29uc3Qgc3RhcnQ6IG51bWJlciA9IHRva2VuLnN0YXJ0XHJcbiAgICAgICAgY29uc3QgZW5kOiBudW1iZXIgPSBjdXJzb3IuY2hcclxuICAgICAgICBjb25zdCBsaW5lOiBudW1iZXIgPSBjdXJzb3IubGluZVxyXG5cclxuICAgICAgICBsZXQgd29yZDogc3RyaW5nID0gdG9rZW4uc3RyaW5nO1xyXG4gICAgICAgIHdvcmQgPSB3b3JkLnJlcGxhY2UoJy4nLCAnJylcclxuICAgICAgICB3b3JkID0gd29yZC50b0xvd2VyQ2FzZSgpLnJlcGxhY2UoJ29iaicsICcnKTtcclxuICAgICAgICBpZih3b3JkLmxlbmd0aCA9PSAwKXtyZXR1cm47fVxyXG5cclxuICAgICAgICBsZXQgdXJsID0gY20ub3B0aW9ucy5leHRyYUtleXMubW9kZWxSZXF1ZXN0LnVybC5yZXBsYWNlKCd7d29yZH0nLCB3b3JkKTtcclxuICAgICAgICBjbS5vcHRpb25zLmV4dHJhS2V5cy5nZXRDYWxsLmdldERhdGEodXJsKS50b1Byb21pc2UoKS50aGVuKFxyXG4gICAgICAgICAgKHJlcykgPT4ge1xyXG4gICAgICAgICAgICBsZXQgYXV0b0xpc3QgPSBbXTtcclxuICAgICAgICAgICAgaWYgKHJlcyAmJiByZXMubGVuZ3RoID4gMCkge1xyXG4gICAgICAgICAgICAgIGF1dG9MaXN0ID0gcmVzO1xyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICAgIGNvbnN0IGlTdGFydCA9IHN0YXJ0ICsgZW5kO1xyXG4gICAgICAgICAgICBjb25zdCBpRW5kID0gaVN0YXJ0ICsxO1xyXG4gICAgICAgICAgICByZXR1cm4gYWNjZXB0KHtcclxuICAgICAgICAgICAgICBsaXN0OiBhdXRvTGlzdCxcclxuICAgICAgICAgICAgICBmcm9tOiBDb2RlTWlycm9yLlBvcyhsaW5lLCBpU3RhcnQpLFxyXG4gICAgICAgICAgICAgIHRvOiBDb2RlTWlycm9yLlBvcyhsaW5lLCBpRW5kKVxyXG4gICAgICAgICAgICB9KVxyXG4gICAgICAgICAgICByZXR1cm4gYWNjZXB0KG51bGwpXHJcbiAgICAgICAgICB9KVxyXG4gICAgICB9XHJcblxyXG4gICAgKVxyXG4gIH1cclxufVxyXG4iXX0=