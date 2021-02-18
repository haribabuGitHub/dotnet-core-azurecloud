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
            theme: 'base16-light',
            mode: { name: 'text/x-vb' },
            hintOptions: { hint: this.synonyms.bind(this) },
            extraKeys: {
                getCall: this.codeEditorService,
                modelRequest: this.modelRequest,
                'Ctrl-Space': 'autocomplete',
                'Cmd-E': (/**
                 * @param {?} option
                 * @return {?}
                 */
                function (option) {
                }),
                'Ctrl-E': (/**
                 * @param {?} option
                 * @return {?}
                 */
                function (option) {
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiY29kZS1lZGl0b3IuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLWNsYWltcy1saWIvIiwic291cmNlcyI6WyJsaWIvY29tcG9uZW50cy9jb2RlLWVkaXRvci9jb2RlLWVkaXRvci5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUsVUFBVSxFQUFFLE1BQU0sc0JBQXNCLENBQUM7QUFHbEQsT0FBTyxFQUFFLGlCQUFpQixFQUFFLE1BQU0sdUJBQXVCLENBQUM7QUFDMUQsT0FBTyxFQUF3QixpQkFBaUIsRUFBRSxNQUFNLGdCQUFnQixDQUFDO0FBQ3pFLE9BQU8sRUFBRSxTQUFTLEVBQUUsS0FBSyxFQUFVLE1BQU0sRUFBRSxTQUFTLEVBQUUsWUFBWSxFQUFFLFVBQVUsRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUN0RyxPQUFPLEtBQUssVUFBVSxNQUFNLDJCQUEyQixDQUFDOzs7O0FBR3hELCtCQVVDOzs7SUFUQyx1Q0FBcUI7O0lBQ3JCLHdDQUFzQjs7SUFDdEIsaUNBQWM7O0lBQ2QsZ0NBQWE7O0lBQ2IscUNBQWtCOztJQUNsQiw2Q0FBMkI7O0lBQzNCLHlDQUF1Qjs7SUFDdkIsZ0NBQWM7O0lBQ2Qsb0NBQWtCOztBQWFwQixNQUFNLE9BQU8sbUJBQW1COzs7OztJQVk5QixZQUFvQixpQkFBb0MsRUFBVSxVQUFzQjtRQUFwRSxzQkFBaUIsR0FBakIsaUJBQWlCLENBQW1CO1FBQVUsZUFBVSxHQUFWLFVBQVUsQ0FBWTtRQVAvRSxZQUFPLEdBQUcsRUFBRSxDQUFDO1FBQ04sYUFBUSxHQUFHLEtBQUssQ0FBQztRQUV2QixrQkFBYSxHQUFHLElBQUksWUFBWSxFQUFVLENBQUM7UUFFOUMsY0FBUzs7O1FBQWUsR0FBRyxFQUFFLEdBQUcsQ0FBQyxFQUFDO1FBQ2xDLHFCQUFnQjs7OztRQUFHLENBQUMsR0FBRyxFQUFFLEVBQUUsR0FBRyxDQUFDLEVBQUM7UUF3R3ZDLGVBQVU7OztRQUFHLEdBQUcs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RCxzQ0FTQzs7Ozs7SUFySFcsZ0RBQTRDOzs7OztJQUFFLHlDQUE4QiIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IEh0dHBDbGllbnQgfSBmcm9tICdAYW5ndWxhci9jb21tb24vaHR0cCc7XHJcbmltcG9ydCB7IG1hcCB9IGZyb20gJ3J4anMvb3BlcmF0b3JzJztcclxuaW1wb3J0IHsgSVJlcXVlc3QgfSBmcm9tICcuLy4uLy4uL21vZGVscy9zdGFydHVwL2NvbmZpZ3VyYXRpb24ubW9kZWwnO1xyXG5pbXBvcnQgeyBDb2RlRWRpdG9yU2VydmljZSB9IGZyb20gJy4vY29kZS1lZGl0b3Iuc2VydmljZSc7XHJcbmltcG9ydCB7IENvbnRyb2xWYWx1ZUFjY2Vzc29yLCBOR19WQUxVRV9BQ0NFU1NPUiB9IGZyb20gJ0Bhbmd1bGFyL2Zvcm1zJztcclxuaW1wb3J0IHsgQ29tcG9uZW50LCBJbnB1dCwgT25Jbml0LCBPdXRwdXQsIFZpZXdDaGlsZCwgRXZlbnRFbWl0dGVyLCBmb3J3YXJkUmVmIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCAqIGFzIENvZGVNaXJyb3IgZnJvbSAnY29kZW1pcnJvci9saWIvY29kZW1pcnJvcic7XHJcblxyXG5cclxuaW50ZXJmYWNlIENvZGVNaXJyb3JPcHRpb24ge1xyXG4gIGxpbmVOdW1iZXJzOiBib29sZWFuO1xyXG4gIGxpbmVXcmFwcGluZzogYm9vbGVhbjtcclxuICB0aGVtZTogc3RyaW5nO1xyXG4gIG1vZGU6IG9iamVjdDtcclxuICBleHRyYUtleXM6IG9iamVjdDtcclxuICBhdXRvQ2xvc2VCcmFja2V0czogYm9vbGVhbjtcclxuICBtYXRjaEJyYWNrZXRzOiBib29sZWFuO1xyXG4gIGxpbnQ6IGJvb2xlYW47XHJcbiAgZHJhZ0Ryb3A6IGJvb2xlYW47XHJcbn1cclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiAnYXBwLWNvZGUtZWRpdG9yJyxcclxuICB0ZW1wbGF0ZVVybDogJy4vY29kZS1lZGl0b3IuY29tcG9uZW50Lmh0bWwnLFxyXG4gIHN0eWxlVXJsczogWycuL2NvZGUtZWRpdG9yLmNvbXBvbmVudC5zY3NzJ10sXHJcbiAgcHJvdmlkZXJzOiBbe1xyXG4gICAgcHJvdmlkZTogTkdfVkFMVUVfQUNDRVNTT1IsXHJcbiAgICB1c2VFeGlzdGluZzogZm9yd2FyZFJlZigoKSA9PiBDb2RlRWRpdG9yQ29tcG9uZW50KSxcclxuICAgIG11bHRpOiB0cnVlXHJcbiAgfV1cclxufSlcclxuZXhwb3J0IGNsYXNzIENvZGVFZGl0b3JDb21wb25lbnQgaW1wbGVtZW50cyBPbkluaXQsIENvbnRyb2xWYWx1ZUFjY2Vzc29yIHtcclxuICBAVmlld0NoaWxkKCdjb2RlZWRpdG9yJywgeyBzdGF0aWM6IGZhbHNlIH0pIHByaXZhdGUgY29kZUVkaXRvcjtcclxuICBlZGl0b3I6IGFueTtcclxuXHJcbiAgQElucHV0KCkgb3B0aW9uczogYW55O1xyXG4gIEBJbnB1dCgpIGNvbnRlbnQgPSAnJztcclxuICBASW5wdXQoKSBwdWJsaWMgZGlzYWJsZWQgPSBmYWxzZTtcclxuICBASW5wdXQoKSBtb2RlbFJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIEBPdXRwdXQoKSBjb250ZW50Q2hhbmdlID0gbmV3IEV2ZW50RW1pdHRlcjxzdHJpbmc+KCk7XHJcblxyXG4gIHB1YmxpYyBvblRvdWNoZWQ6ICgpID0+IHZvaWQgPSAoKSA9PiB7IH07XHJcbiAgcHVibGljIG9uQ2hhbmdlUmVnaXN0ZXIgPSAodmFsKSA9PiB7IH07XHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSBjb2RlRWRpdG9yU2VydmljZTogQ29kZUVkaXRvclNlcnZpY2UsIHByaXZhdGUgaHR0cENsaWVudDogSHR0cENsaWVudCkgeyB9XHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gICAgdGhpcy5vcHRpb25zID0ge1xyXG4gICAgICBsaW5lTnVtYmVyczogdHJ1ZSxcclxuICAgICAgbGluZVdyYXBwaW5nOiB0cnVlLFxyXG4gICAgICB0aGVtZTogJ2Jhc2UxNi1saWdodCcsXHJcbiAgICAgIG1vZGU6IHsgbmFtZTogJ3RleHQveC12YicgfSxcclxuICAgICAgaGludE9wdGlvbnM6IHsgaGludDogdGhpcy5zeW5vbnltcy5iaW5kKHRoaXMpIH0sXHJcbiAgICAgIGV4dHJhS2V5czoge1xyXG4gICAgICAgIGdldENhbGw6IHRoaXMuY29kZUVkaXRvclNlcnZpY2UsXHJcbiAgICAgICAgbW9kZWxSZXF1ZXN0OiB0aGlzLm1vZGVsUmVxdWVzdCxcclxuICAgICAgICAnQ3RybC1TcGFjZSc6ICdhdXRvY29tcGxldGUnLFxyXG4gICAgICAgICdDbWQtRSc6IGZ1bmN0aW9uIChvcHRpb24pIHtcclxuICAgICAgICB9LFxyXG4gICAgICAgICdDdHJsLUUnOiBmdW5jdGlvbiAob3B0aW9uKSB7XHJcbiAgICAgICAgfVxyXG4gICAgICB9LFxyXG4gICAgICBhdXRvQ2xvc2VCcmFja2V0czogdHJ1ZSxcclxuICAgICAgbWF0Y2hCcmFja2V0czogdHJ1ZSxcclxuICAgICAgbGludDogdHJ1ZSxcclxuXHJcbiAgICAgIGRyYWdEcm9wOiB0cnVlLFxyXG5cclxuICAgIH07XHJcbiAgfVxyXG5cclxuICBuZ0FmdGVyVmlld0luaXQoKSB7XHJcbiAgICBzZXRUaW1lb3V0KCgpID0+IHtcclxuICAgICAgQ29kZU1pcnJvci5kZWZpbmVFeHRlbnNpb24oXCJhdXRvRm9ybWF0UmFuZ2VcIiwgZnVuY3Rpb24gKGZyb20sIHRvKSB7XHJcbiAgICAgICAgdmFyIGNtID0gdGhpcztcclxuICAgICAgICB2YXIgb3V0ZXIgPSBjbS5nZXRNb2RlKCksIHRleHQgPSBjbS5nZXRSYW5nZShmcm9tLCB0bykuc3BsaXQoXCJcXG5cIik7XHJcbiAgICAgICAgdmFyIHN0YXRlID0gQ29kZU1pcnJvci5jb3B5U3RhdGUob3V0ZXIsIGNtLmdldFRva2VuQXQoZnJvbSkuc3RhdGUpO1xyXG4gICAgICAgIHZhciB0YWJTaXplID0gY20uZ2V0T3B0aW9uKFwidGFiU2l6ZVwiKTtcclxuXHJcbiAgICAgICAgdmFyIG91dCA9IFwiXCIsIGxpbmVzID0gMCwgYXRTb2wgPSBmcm9tLmNoID09IDA7XHJcbiAgICAgICAgZnVuY3Rpb24gbmV3bGluZSgpIHtcclxuICAgICAgICAgIG91dCArPSBcIlxcblwiO1xyXG4gICAgICAgICAgYXRTb2wgPSB0cnVlO1xyXG4gICAgICAgICAgKytsaW5lcztcclxuICAgICAgICB9XHJcblxyXG4gICAgICAgIGZvciAodmFyIGkgPSAwOyBpIDwgdGV4dC5sZW5ndGg7ICsraSkge1xyXG4gICAgICAgICAgdmFyIHN0cmVhbSA9IG5ldyBDb2RlTWlycm9yLlN0cmluZ1N0cmVhbSh0ZXh0W2ldLCB0YWJTaXplKTtcclxuICAgICAgICAgIHdoaWxlICghc3RyZWFtLmVvbCgpKSB7XHJcbiAgICAgICAgICAgIHZhciBpbm5lciA9IENvZGVNaXJyb3IuaW5uZXJNb2RlKG91dGVyLCBzdGF0ZSk7XHJcbiAgICAgICAgICAgIHZhciBzdHlsZSA9IG91dGVyLnRva2VuKHN0cmVhbSwgc3RhdGUpLCBjdXIgPSBzdHJlYW0uY3VycmVudCgpO1xyXG4gICAgICAgICAgICBzdHJlYW0uc3RhcnQgPSBzdHJlYW0ucG9zO1xyXG4gICAgICAgICAgICBpZiAoIWF0U29sIHx8IC9cXFMvLnRlc3QoY3VyKSkge1xyXG4gICAgICAgICAgICAgIG91dCArPSBjdXI7XHJcbiAgICAgICAgICAgICAgYXRTb2wgPSBmYWxzZTtcclxuICAgICAgICAgICAgfVxyXG4gICAgICAgICAgICBpZiAoIWF0U29sICYmIGlubmVyLm1vZGUubmV3bGluZUFmdGVyVG9rZW4gJiZcclxuICAgICAgICAgICAgICBpbm5lci5tb2RlLm5ld2xpbmVBZnRlclRva2VuKHN0eWxlLCBjdXIsIHN0cmVhbS5zdHJpbmcuc2xpY2Uoc3RyZWFtLnBvcykgfHwgdGV4dFtpICsgMV0gfHwgXCJcIiwgaW5uZXIuc3RhdGUpKVxyXG4gICAgICAgICAgICAgIG5ld2xpbmUoKTtcclxuICAgICAgICAgIH1cclxuICAgICAgICAgIGlmICghc3RyZWFtLnBvcyAmJiBvdXRlci5ibGFua0xpbmUpIG91dGVyLmJsYW5rTGluZShzdGF0ZSk7XHJcbiAgICAgICAgICBpZiAoIWF0U29sKSBuZXdsaW5lKCk7XHJcbiAgICAgICAgfVxyXG5cclxuICAgICAgICBjbS5vcGVyYXRpb24oZnVuY3Rpb24gKCkge1xyXG4gICAgICAgICAgY20ucmVwbGFjZVJhbmdlKG91dCwgZnJvbSwgdG8pO1xyXG4gICAgICAgICAgZm9yICh2YXIgY3VyID0gZnJvbS5saW5lICsgMSwgZW5kID0gZnJvbS5saW5lICsgbGluZXM7IGN1ciA8PSBlbmQ7ICsrY3VyKVxyXG4gICAgICAgICAgICBjbS5pbmRlbnRMaW5lKGN1ciwgXCJzbWFydFwiKTtcclxuICAgICAgICB9KTtcclxuICAgICAgfSk7XHJcblxyXG4gICAgICAvLyBBcHBsaWVzIGF1dG9tYXRpYyBtb2RlLWF3YXJlIGluZGVudGF0aW9uIHRvIHRoZSBzcGVjaWZpZWQgcmFuZ2VcclxuICAgICAgQ29kZU1pcnJvci5kZWZpbmVFeHRlbnNpb24oXCJhdXRvSW5kZW50UmFuZ2VcIiwgZnVuY3Rpb24gKGZyb20sIHRvKSB7XHJcbiAgICAgICAgdmFyIGNtSW5zdGFuY2UgPSB0aGlzO1xyXG4gICAgICAgIHRoaXMub3BlcmF0aW9uKGZ1bmN0aW9uICgpIHtcclxuICAgICAgICAgIGZvciAodmFyIGkgPSBmcm9tLmxpbmU7IGkgPD0gdG8ubGluZTsgaSsrKSB7XHJcbiAgICAgICAgICAgIGNtSW5zdGFuY2UuaW5kZW50TGluZShpLCBcInNtYXJ0XCIpO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH0pO1xyXG4gICAgICB9KTtcclxuICAgICAgdGhpcy5lZGl0b3IgPSB0aGlzLmNvZGVFZGl0b3IuY29kZU1pcnJvcjtcclxuXHJcbiAgICAgIGNvbnN0IGRvYyA9IHRoaXMuZWRpdG9yLmdldERvYygpO1xyXG4gICAgICB0aGlzLmVkaXRvci5vbignY2hhbmdlJywgKGVkaXRvcjogQ29kZU1pcnJvci5FZGl0b3IsIGV2ZW50OiBFdmVudCkgPT4ge1xyXG4gICAgICAgIHRoaXMuY29udGVudCA9IGVkaXRvci5nZXREb2MoKS5nZXRWYWx1ZSgpO1xyXG4gICAgICAgIHRoaXMuY29udGVudENoYW5nZS5lbWl0KHRoaXMuY29udGVudCk7XHJcbiAgICAgICAgdGhpcy5vbkNoYW5nZVJlZ2lzdGVyKHRoaXMuY29udGVudCk7XHJcbiAgICAgIH0pO1xyXG4gICAgICB0aGlzLmVkaXRvci5vbignZHJhZ3N0YXJ0JywgKGVkaXRvcjogQ29kZU1pcnJvci5FZGl0b3IsIGV2ZW50OiBFdmVudCkgPT4ge1xyXG4gICAgICAgIGVkaXRvci5nZXREb2MoKS5nZXRWYWx1ZSgpO1xyXG4gICAgICB9KTtcclxuICAgICAgdGhpcy5lZGl0b3Iub24oJ2RyYWdvdmVyJywgKGVkaXRvcjogQ29kZU1pcnJvci5FZGl0b3IsIGV2ZW50OiBFdmVudCkgPT4ge1xyXG4gICAgICB9KTtcclxuICAgICAgdGhpcy5lZGl0b3Iub24oJ2RyYWdlbnRlcicsIChlZGl0b3I6IENvZGVNaXJyb3IuRWRpdG9yLCBldmVudDogRXZlbnQpID0+IHtcclxuICAgICAgfSk7XHJcbiAgICAgIHRoaXMuZWRpdG9yLm9uKCdkcmFnbGVhdmUnLCAoZWRpdG9yOiBDb2RlTWlycm9yLkVkaXRvciwgZXZlbnQ6IEV2ZW50KSA9PiB7XHJcbiAgICAgICAgZWRpdG9yLmdldERvYygpLmdldFZhbHVlKCk7XHJcbiAgICAgIH0pO1xyXG4gICAgICB0aGlzLmVkaXRvci5vbignZHJvcCcsIChlZGl0b3I6IENvZGVNaXJyb3IuRWRpdG9yLCBldmVudDogRXZlbnQpID0+IHtcclxuICAgICAgICBlZGl0b3IuZ2V0RG9jKCkuZ2V0VmFsdWUoKTtcclxuICAgICAgfSk7XHJcbiAgICB9KTtcclxuICB9XHJcblxyXG4gIHNldEVkaXRvckNvbnRlbnQoZXZlbnQpIHtcclxuICAgIHRoaXMuY29udGVudENoYW5nZS5lbWl0KGV2ZW50KTtcclxuICB9XHJcbiAgZm9ybWF0Q29kZSA9ICgpID0+IHtcclxuICAgIHZhciB0b3RhbExpbmVzID0gdGhpcy5lZGl0b3IubGluZUNvdW50KCk7XHJcbiAgICB0aGlzLmVkaXRvci5hdXRvRm9ybWF0UmFuZ2UoeyBsaW5lOiAwLCBjaDogMCB9LCB7IGxpbmU6IHRvdGFsTGluZXMgfSk7XHJcbiAgfVxyXG5cclxuICBzbmlwcGV0ID0gZnVuY3Rpb24gKG9wdGlvbikge1xyXG4gICAgQ29kZU1pcnJvci5zaG93SGludChvcHRpb24sIGZ1bmN0aW9uICgpOiBhbnkge1xyXG4gICAgICBjb25zdCBjdXJzb3IgPSB0aGlzLmVkaXRvci5nZXRDdXJzb3IoKVxyXG4gICAgICBjb25zdCB0b2tlbiA9IHRoaXMuZWRpdG9yLmdldFRva2VuQXQoY3Vyc29yKVxyXG4gICAgICBjb25zdCBzdGFydDogbnVtYmVyID0gdG9rZW4uc3RhcnRcclxuICAgICAgY29uc3QgZW5kOiBudW1iZXIgPSBjdXJzb3IuY2hcclxuICAgICAgY29uc3QgbGluZTogbnVtYmVyID0gY3Vyc29yLmxpbmVcclxuICAgICAgY29uc3QgY3VycmVudFdvcmQ6IHN0cmluZyA9IHRva2VuLnN0cmluZ1xyXG4gICAgfSwgeyBjb21wbGV0ZVNpbmdsZTogZmFsc2UgfSlcclxuICB9XHJcblxyXG5cclxuXHJcbiAgd3JpdGVWYWx1ZSh2YWw6IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5jb250ZW50ID0gdmFsO1xyXG4gIH1cclxuXHJcbiAgcmVnaXN0ZXJPbkNoYW5nZShmbjogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLm9uQ2hhbmdlUmVnaXN0ZXIgPSBmbjtcclxuICB9XHJcblxyXG4gIHJlZ2lzdGVyT25Ub3VjaGVkKGZuOiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMub25Ub3VjaGVkID0gZm47XHJcbiAgfVxyXG5cclxuICBzZXREaXNhYmxlZFN0YXRlKGJvb2x2OiBib29sZWFuKTogdm9pZCB7XHJcbiAgICB0aGlzLmRpc2FibGVkID0gYm9vbHY7XHJcbiAgfVxyXG5cclxuICBzeW5vbnltcyhjbSwgb3B0aW9uKSB7XHJcbiAgICAvLyB2YXIgdm0gPSB0aGlzO1xyXG4gICAgcmV0dXJuIG5ldyBQcm9taXNlKFxyXG4gICAgICBmdW5jdGlvbiAoYWNjZXB0KSB7XHJcblxyXG4gICAgICAgIGNvbnN0IGN1cnNvciA9IGNtLmdldEN1cnNvcigpXHJcbiAgICAgICAgY29uc3QgdG9rZW4gPSBjbS5nZXRUb2tlbkF0KGN1cnNvcilcclxuICAgICAgICBjb25zdCBzdGFydDogbnVtYmVyID0gdG9rZW4uc3RhcnRcclxuICAgICAgICBjb25zdCBlbmQ6IG51bWJlciA9IGN1cnNvci5jaFxyXG4gICAgICAgIGNvbnN0IGxpbmU6IG51bWJlciA9IGN1cnNvci5saW5lXHJcblxyXG4gICAgICAgIGxldCB3b3JkOiBzdHJpbmcgPSB0b2tlbi5zdHJpbmc7XHJcbiAgICAgICAgd29yZCA9IHdvcmQucmVwbGFjZSgnLicsICcnKVxyXG4gICAgICAgIHdvcmQgPSB3b3JkLnRvTG93ZXJDYXNlKCkucmVwbGFjZSgnb2JqJywgJycpO1xyXG4gICAgICAgIGlmKHdvcmQubGVuZ3RoID09IDApe3JldHVybjt9XHJcblxyXG4gICAgICAgIGxldCB1cmwgPSBjbS5vcHRpb25zLmV4dHJhS2V5cy5tb2RlbFJlcXVlc3QudXJsLnJlcGxhY2UoJ3t3b3JkfScsIHdvcmQpO1xyXG4gICAgICAgIGNtLm9wdGlvbnMuZXh0cmFLZXlzLmdldENhbGwuZ2V0RGF0YSh1cmwpLnRvUHJvbWlzZSgpLnRoZW4oXHJcbiAgICAgICAgICAocmVzKSA9PiB7XHJcbiAgICAgICAgICAgIGxldCBhdXRvTGlzdCA9IFtdO1xyXG4gICAgICAgICAgICBpZiAocmVzICYmIHJlcy5sZW5ndGggPiAwKSB7XHJcbiAgICAgICAgICAgICAgYXV0b0xpc3QgPSByZXM7XHJcbiAgICAgICAgICAgIH1cclxuICAgICAgICAgICAgY29uc3QgaVN0YXJ0ID0gc3RhcnQgKyBlbmQ7XHJcbiAgICAgICAgICAgIGNvbnN0IGlFbmQgPSBpU3RhcnQgKzE7XHJcbiAgICAgICAgICAgIHJldHVybiBhY2NlcHQoe1xyXG4gICAgICAgICAgICAgIGxpc3Q6IGF1dG9MaXN0LFxyXG4gICAgICAgICAgICAgIGZyb206IENvZGVNaXJyb3IuUG9zKGxpbmUsIGlTdGFydCksXHJcbiAgICAgICAgICAgICAgdG86IENvZGVNaXJyb3IuUG9zKGxpbmUsIGlFbmQpXHJcbiAgICAgICAgICAgIH0pXHJcbiAgICAgICAgICAgIHJldHVybiBhY2NlcHQobnVsbClcclxuICAgICAgICAgIH0pXHJcbiAgICAgIH1cclxuXHJcbiAgICApXHJcbiAgfVxyXG59XHJcbiJdfQ==