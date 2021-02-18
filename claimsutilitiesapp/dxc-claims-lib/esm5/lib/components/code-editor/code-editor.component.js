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
var CodeEditorComponent = /** @class */ (function () {
    function CodeEditorComponent(codeEditorService, httpClient) {
        var _this = this;
        this.codeEditorService = codeEditorService;
        this.httpClient = httpClient;
        this.content = '';
        this.disabled = false;
        this.contentChange = new EventEmitter();
        this.onTouched = (/**
         * @return {?}
         */
        function () { });
        this.onChangeRegister = (/**
         * @param {?} val
         * @return {?}
         */
        function (val) { });
        this.formatCode = (/**
         * @return {?}
         */
        function () {
            /** @type {?} */
            var totalLines = _this.editor.lineCount();
            _this.editor.autoFormatRange({ line: 0, ch: 0 }, { line: totalLines });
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
                var cursor = this.editor.getCursor();
                /** @type {?} */
                var token = this.editor.getTokenAt(cursor);
                /** @type {?} */
                var start = token.start;
                /** @type {?} */
                var end = cursor.ch;
                /** @type {?} */
                var line = cursor.line;
                /** @type {?} */
                var currentWord = token.string;
            }), { completeSingle: false });
        });
    }
    /**
     * @return {?}
     */
    CodeEditorComponent.prototype.ngOnInit = /**
     * @return {?}
     */
    function () {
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
    };
    /**
     * @return {?}
     */
    CodeEditorComponent.prototype.ngAfterViewInit = /**
     * @return {?}
     */
    function () {
        var _this = this;
        setTimeout((/**
         * @return {?}
         */
        function () {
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
            _this.editor = _this.codeEditor.codeMirror;
            /** @type {?} */
            var doc = _this.editor.getDoc();
            _this.editor.on('change', (/**
             * @param {?} editor
             * @param {?} event
             * @return {?}
             */
            function (editor, event) {
                _this.content = editor.getDoc().getValue();
                _this.contentChange.emit(_this.content);
                _this.onChangeRegister(_this.content);
            }));
            _this.editor.on('dragstart', (/**
             * @param {?} editor
             * @param {?} event
             * @return {?}
             */
            function (editor, event) {
                editor.getDoc().getValue();
            }));
            _this.editor.on('dragover', (/**
             * @param {?} editor
             * @param {?} event
             * @return {?}
             */
            function (editor, event) {
            }));
            _this.editor.on('dragenter', (/**
             * @param {?} editor
             * @param {?} event
             * @return {?}
             */
            function (editor, event) {
            }));
            _this.editor.on('dragleave', (/**
             * @param {?} editor
             * @param {?} event
             * @return {?}
             */
            function (editor, event) {
                editor.getDoc().getValue();
            }));
            _this.editor.on('drop', (/**
             * @param {?} editor
             * @param {?} event
             * @return {?}
             */
            function (editor, event) {
                editor.getDoc().getValue();
            }));
        }));
    };
    /**
     * @param {?} event
     * @return {?}
     */
    CodeEditorComponent.prototype.setEditorContent = /**
     * @param {?} event
     * @return {?}
     */
    function (event) {
        this.contentChange.emit(event);
    };
    /**
     * @param {?} val
     * @return {?}
     */
    CodeEditorComponent.prototype.writeValue = /**
     * @param {?} val
     * @return {?}
     */
    function (val) {
        this.content = val;
    };
    /**
     * @param {?} fn
     * @return {?}
     */
    CodeEditorComponent.prototype.registerOnChange = /**
     * @param {?} fn
     * @return {?}
     */
    function (fn) {
        this.onChangeRegister = fn;
    };
    /**
     * @param {?} fn
     * @return {?}
     */
    CodeEditorComponent.prototype.registerOnTouched = /**
     * @param {?} fn
     * @return {?}
     */
    function (fn) {
        this.onTouched = fn;
    };
    /**
     * @param {?} boolv
     * @return {?}
     */
    CodeEditorComponent.prototype.setDisabledState = /**
     * @param {?} boolv
     * @return {?}
     */
    function (boolv) {
        this.disabled = boolv;
    };
    /**
     * @param {?} cm
     * @param {?} option
     * @return {?}
     */
    CodeEditorComponent.prototype.synonyms = /**
     * @param {?} cm
     * @param {?} option
     * @return {?}
     */
    function (cm, option) {
        // var vm = this;
        return new Promise((/**
         * @param {?} accept
         * @return {?}
         */
        function (accept) {
            /** @type {?} */
            var cursor = cm.getCursor();
            /** @type {?} */
            var token = cm.getTokenAt(cursor);
            /** @type {?} */
            var start = token.start;
            /** @type {?} */
            var end = cursor.ch;
            /** @type {?} */
            var line = cursor.line;
            /** @type {?} */
            var word = token.string;
            word = word.replace('.', '');
            word = word.toLowerCase().replace('obj', '');
            if (word.length == 0) {
                return;
            }
            /** @type {?} */
            var url = cm.options.extraKeys.modelRequest.url.replace('{word}', word);
            cm.options.extraKeys.getCall.getData(url).toPromise().then((/**
             * @param {?} res
             * @return {?}
             */
            function (res) {
                /** @type {?} */
                var autoList = [];
                if (res && res.length > 0) {
                    autoList = res;
                }
                /** @type {?} */
                var iStart = start + end;
                /** @type {?} */
                var iEnd = iStart + 1;
                return accept({
                    list: autoList,
                    from: CodeMirror.Pos(line, iStart),
                    to: CodeMirror.Pos(line, iEnd)
                });
                return accept(null);
            }));
        }));
    };
    CodeEditorComponent.decorators = [
        { type: Component, args: [{
                    selector: 'app-code-editor',
                    template: "<ngx-codemirror #codeeditor [(ngModel)]=\"content\" [options]=\"options\" (ngModelChange)=\"setEditorContent($event)\">\r\n</ngx-codemirror>\r\n",
                    providers: [{
                            provide: NG_VALUE_ACCESSOR,
                            useExisting: forwardRef((/**
                             * @return {?}
                             */
                            function () { return CodeEditorComponent; })),
                            multi: true
                        }],
                    styles: [""]
                }] }
    ];
    /** @nocollapse */
    CodeEditorComponent.ctorParameters = function () { return [
        { type: CodeEditorService },
        { type: HttpClient }
    ]; };
    CodeEditorComponent.propDecorators = {
        codeEditor: [{ type: ViewChild, args: ['codeeditor', { static: false },] }],
        options: [{ type: Input }],
        content: [{ type: Input }],
        disabled: [{ type: Input }],
        modelRequest: [{ type: Input }],
        contentChange: [{ type: Output }]
    };
    return CodeEditorComponent;
}());
export { CodeEditorComponent };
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiY29kZS1lZGl0b3IuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLWNsYWltcy1saWIvIiwic291cmNlcyI6WyJsaWIvY29tcG9uZW50cy9jb2RlLWVkaXRvci9jb2RlLWVkaXRvci5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUsVUFBVSxFQUFFLE1BQU0sc0JBQXNCLENBQUM7QUFHbEQsT0FBTyxFQUFFLGlCQUFpQixFQUFFLE1BQU0sdUJBQXVCLENBQUM7QUFDMUQsT0FBTyxFQUF3QixpQkFBaUIsRUFBRSxNQUFNLGdCQUFnQixDQUFDO0FBQ3pFLE9BQU8sRUFBRSxTQUFTLEVBQUUsS0FBSyxFQUFVLE1BQU0sRUFBRSxTQUFTLEVBQUUsWUFBWSxFQUFFLFVBQVUsRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUN0RyxPQUFPLEtBQUssVUFBVSxNQUFNLDJCQUEyQixDQUFDOzs7O0FBR3hELCtCQVVDOzs7SUFUQyx1Q0FBcUI7O0lBQ3JCLHdDQUFzQjs7SUFDdEIsaUNBQWM7O0lBQ2QsZ0NBQWE7O0lBQ2IscUNBQWtCOztJQUNsQiw2Q0FBMkI7O0lBQzNCLHlDQUF1Qjs7SUFDdkIsZ0NBQWM7O0lBQ2Qsb0NBQWtCOztBQUdwQjtJQXNCRSw2QkFBb0IsaUJBQW9DLEVBQVUsVUFBc0I7UUFBeEYsaUJBQTZGO1FBQXpFLHNCQUFpQixHQUFqQixpQkFBaUIsQ0FBbUI7UUFBVSxlQUFVLEdBQVYsVUFBVSxDQUFZO1FBUC9FLFlBQU8sR0FBRyxFQUFFLENBQUM7UUFDTixhQUFRLEdBQUcsS0FBSyxDQUFDO1FBRXZCLGtCQUFhLEdBQUcsSUFBSSxZQUFZLEVBQVUsQ0FBQztRQUU5QyxjQUFTOzs7UUFBZSxjQUFRLENBQUMsRUFBQztRQUNsQyxxQkFBZ0I7Ozs7UUFBRyxVQUFDLEdBQUcsSUFBTyxDQUFDLEVBQUM7UUF3R3ZDLGVBQVU7OztRQUFHOztnQkFDUCxVQUFVLEdBQUcsS0FBSSxDQUFDLE1BQU0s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Q0FBdUM7O0lBd0d2Qyx5Q0FHQzs7SUFFRCxzQ0FTQzs7Ozs7SUFySFcsZ0RBQTRDOzs7OztJQUFFLHlDQUE4QiIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IEh0dHBDbGllbnQgfSBmcm9tICdAYW5ndWxhci9jb21tb24vaHR0cCc7XHJcbmltcG9ydCB7IG1hcCB9IGZyb20gJ3J4anMvb3BlcmF0b3JzJztcclxuaW1wb3J0IHsgSVJlcXVlc3QgfSBmcm9tICcuLy4uLy4uL21vZGVscy9zdGFydHVwL2NvbmZpZ3VyYXRpb24ubW9kZWwnO1xyXG5pbXBvcnQgeyBDb2RlRWRpdG9yU2VydmljZSB9IGZyb20gJy4vY29kZS1lZGl0b3Iuc2VydmljZSc7XHJcbmltcG9ydCB7IENvbnRyb2xWYWx1ZUFjY2Vzc29yLCBOR19WQUxVRV9BQ0NFU1NPUiB9IGZyb20gJ0Bhbmd1bGFyL2Zvcm1zJztcclxuaW1wb3J0IHsgQ29tcG9uZW50LCBJbnB1dCwgT25Jbml0LCBPdXRwdXQsIFZpZXdDaGlsZCwgRXZlbnRFbWl0dGVyLCBmb3J3YXJkUmVmIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCAqIGFzIENvZGVNaXJyb3IgZnJvbSAnY29kZW1pcnJvci9saWIvY29kZW1pcnJvcic7XHJcblxyXG5cclxuaW50ZXJmYWNlIENvZGVNaXJyb3JPcHRpb24ge1xyXG4gIGxpbmVOdW1iZXJzOiBib29sZWFuO1xyXG4gIGxpbmVXcmFwcGluZzogYm9vbGVhbjtcclxuICB0aGVtZTogc3RyaW5nO1xyXG4gIG1vZGU6IG9iamVjdDtcclxuICBleHRyYUtleXM6IG9iamVjdDtcclxuICBhdXRvQ2xvc2VCcmFja2V0czogYm9vbGVhbjtcclxuICBtYXRjaEJyYWNrZXRzOiBib29sZWFuO1xyXG4gIGxpbnQ6IGJvb2xlYW47XHJcbiAgZHJhZ0Ryb3A6IGJvb2xlYW47XHJcbn1cclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiAnYXBwLWNvZGUtZWRpdG9yJyxcclxuICB0ZW1wbGF0ZVVybDogJy4vY29kZS1lZGl0b3IuY29tcG9uZW50Lmh0bWwnLFxyXG4gIHN0eWxlVXJsczogWycuL2NvZGUtZWRpdG9yLmNvbXBvbmVudC5zY3NzJ10sXHJcbiAgcHJvdmlkZXJzOiBbe1xyXG4gICAgcHJvdmlkZTogTkdfVkFMVUVfQUNDRVNTT1IsXHJcbiAgICB1c2VFeGlzdGluZzogZm9yd2FyZFJlZigoKSA9PiBDb2RlRWRpdG9yQ29tcG9uZW50KSxcclxuICAgIG11bHRpOiB0cnVlXHJcbiAgfV1cclxufSlcclxuZXhwb3J0IGNsYXNzIENvZGVFZGl0b3JDb21wb25lbnQgaW1wbGVtZW50cyBPbkluaXQsIENvbnRyb2xWYWx1ZUFjY2Vzc29yIHtcclxuICBAVmlld0NoaWxkKCdjb2RlZWRpdG9yJywgeyBzdGF0aWM6IGZhbHNlIH0pIHByaXZhdGUgY29kZUVkaXRvcjtcclxuICBlZGl0b3I6IGFueTtcclxuXHJcbiAgQElucHV0KCkgb3B0aW9uczogYW55O1xyXG4gIEBJbnB1dCgpIGNvbnRlbnQgPSAnJztcclxuICBASW5wdXQoKSBwdWJsaWMgZGlzYWJsZWQgPSBmYWxzZTtcclxuICBASW5wdXQoKSBtb2RlbFJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIEBPdXRwdXQoKSBjb250ZW50Q2hhbmdlID0gbmV3IEV2ZW50RW1pdHRlcjxzdHJpbmc+KCk7XHJcblxyXG4gIHB1YmxpYyBvblRvdWNoZWQ6ICgpID0+IHZvaWQgPSAoKSA9PiB7IH07XHJcbiAgcHVibGljIG9uQ2hhbmdlUmVnaXN0ZXIgPSAodmFsKSA9PiB7IH07XHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSBjb2RlRWRpdG9yU2VydmljZTogQ29kZUVkaXRvclNlcnZpY2UsIHByaXZhdGUgaHR0cENsaWVudDogSHR0cENsaWVudCkgeyB9XHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gICAgdGhpcy5vcHRpb25zID0ge1xyXG4gICAgICBsaW5lTnVtYmVyczogdHJ1ZSxcclxuICAgICAgbGluZVdyYXBwaW5nOiB0cnVlLFxyXG4gICAgICB0aGVtZTogJ2Jhc2UxNi1saWdodCcsXHJcbiAgICAgIG1vZGU6IHsgbmFtZTogJ3RleHQveC12YicgfSxcclxuICAgICAgaGludE9wdGlvbnM6IHsgaGludDogdGhpcy5zeW5vbnltcy5iaW5kKHRoaXMpIH0sXHJcbiAgICAgIGV4dHJhS2V5czoge1xyXG4gICAgICAgIGdldENhbGw6IHRoaXMuY29kZUVkaXRvclNlcnZpY2UsXHJcbiAgICAgICAgbW9kZWxSZXF1ZXN0OiB0aGlzLm1vZGVsUmVxdWVzdCxcclxuICAgICAgICAnQ3RybC1TcGFjZSc6ICdhdXRvY29tcGxldGUnLFxyXG4gICAgICAgICdDbWQtRSc6IGZ1bmN0aW9uIChvcHRpb24pIHtcclxuICAgICAgICB9LFxyXG4gICAgICAgICdDdHJsLUUnOiBmdW5jdGlvbiAob3B0aW9uKSB7XHJcbiAgICAgICAgfVxyXG4gICAgICB9LFxyXG4gICAgICBhdXRvQ2xvc2VCcmFja2V0czogdHJ1ZSxcclxuICAgICAgbWF0Y2hCcmFja2V0czogdHJ1ZSxcclxuICAgICAgbGludDogdHJ1ZSxcclxuXHJcbiAgICAgIGRyYWdEcm9wOiB0cnVlLFxyXG5cclxuICAgIH07XHJcbiAgfVxyXG5cclxuICBuZ0FmdGVyVmlld0luaXQoKSB7XHJcbiAgICBzZXRUaW1lb3V0KCgpID0+IHtcclxuICAgICAgQ29kZU1pcnJvci5kZWZpbmVFeHRlbnNpb24oXCJhdXRvRm9ybWF0UmFuZ2VcIiwgZnVuY3Rpb24gKGZyb20sIHRvKSB7XHJcbiAgICAgICAgdmFyIGNtID0gdGhpcztcclxuICAgICAgICB2YXIgb3V0ZXIgPSBjbS5nZXRNb2RlKCksIHRleHQgPSBjbS5nZXRSYW5nZShmcm9tLCB0bykuc3BsaXQoXCJcXG5cIik7XHJcbiAgICAgICAgdmFyIHN0YXRlID0gQ29kZU1pcnJvci5jb3B5U3RhdGUob3V0ZXIsIGNtLmdldFRva2VuQXQoZnJvbSkuc3RhdGUpO1xyXG4gICAgICAgIHZhciB0YWJTaXplID0gY20uZ2V0T3B0aW9uKFwidGFiU2l6ZVwiKTtcclxuXHJcbiAgICAgICAgdmFyIG91dCA9IFwiXCIsIGxpbmVzID0gMCwgYXRTb2wgPSBmcm9tLmNoID09IDA7XHJcbiAgICAgICAgZnVuY3Rpb24gbmV3bGluZSgpIHtcclxuICAgICAgICAgIG91dCArPSBcIlxcblwiO1xyXG4gICAgICAgICAgYXRTb2wgPSB0cnVlO1xyXG4gICAgICAgICAgKytsaW5lcztcclxuICAgICAgICB9XHJcblxyXG4gICAgICAgIGZvciAodmFyIGkgPSAwOyBpIDwgdGV4dC5sZW5ndGg7ICsraSkge1xyXG4gICAgICAgICAgdmFyIHN0cmVhbSA9IG5ldyBDb2RlTWlycm9yLlN0cmluZ1N0cmVhbSh0ZXh0W2ldLCB0YWJTaXplKTtcclxuICAgICAgICAgIHdoaWxlICghc3RyZWFtLmVvbCgpKSB7XHJcbiAgICAgICAgICAgIHZhciBpbm5lciA9IENvZGVNaXJyb3IuaW5uZXJNb2RlKG91dGVyLCBzdGF0ZSk7XHJcbiAgICAgICAgICAgIHZhciBzdHlsZSA9IG91dGVyLnRva2VuKHN0cmVhbSwgc3RhdGUpLCBjdXIgPSBzdHJlYW0uY3VycmVudCgpO1xyXG4gICAgICAgICAgICBzdHJlYW0uc3RhcnQgPSBzdHJlYW0ucG9zO1xyXG4gICAgICAgICAgICBpZiAoIWF0U29sIHx8IC9cXFMvLnRlc3QoY3VyKSkge1xyXG4gICAgICAgICAgICAgIG91dCArPSBjdXI7XHJcbiAgICAgICAgICAgICAgYXRTb2wgPSBmYWxzZTtcclxuICAgICAgICAgICAgfVxyXG4gICAgICAgICAgICBpZiAoIWF0U29sICYmIGlubmVyLm1vZGUubmV3bGluZUFmdGVyVG9rZW4gJiZcclxuICAgICAgICAgICAgICBpbm5lci5tb2RlLm5ld2xpbmVBZnRlclRva2VuKHN0eWxlLCBjdXIsIHN0cmVhbS5zdHJpbmcuc2xpY2Uoc3RyZWFtLnBvcykgfHwgdGV4dFtpICsgMV0gfHwgXCJcIiwgaW5uZXIuc3RhdGUpKVxyXG4gICAgICAgICAgICAgIG5ld2xpbmUoKTtcclxuICAgICAgICAgIH1cclxuICAgICAgICAgIGlmICghc3RyZWFtLnBvcyAmJiBvdXRlci5ibGFua0xpbmUpIG91dGVyLmJsYW5rTGluZShzdGF0ZSk7XHJcbiAgICAgICAgICBpZiAoIWF0U29sKSBuZXdsaW5lKCk7XHJcbiAgICAgICAgfVxyXG5cclxuICAgICAgICBjbS5vcGVyYXRpb24oZnVuY3Rpb24gKCkge1xyXG4gICAgICAgICAgY20ucmVwbGFjZVJhbmdlKG91dCwgZnJvbSwgdG8pO1xyXG4gICAgICAgICAgZm9yICh2YXIgY3VyID0gZnJvbS5saW5lICsgMSwgZW5kID0gZnJvbS5saW5lICsgbGluZXM7IGN1ciA8PSBlbmQ7ICsrY3VyKVxyXG4gICAgICAgICAgICBjbS5pbmRlbnRMaW5lKGN1ciwgXCJzbWFydFwiKTtcclxuICAgICAgICB9KTtcclxuICAgICAgfSk7XHJcblxyXG4gICAgICAvLyBBcHBsaWVzIGF1dG9tYXRpYyBtb2RlLWF3YXJlIGluZGVudGF0aW9uIHRvIHRoZSBzcGVjaWZpZWQgcmFuZ2VcclxuICAgICAgQ29kZU1pcnJvci5kZWZpbmVFeHRlbnNpb24oXCJhdXRvSW5kZW50UmFuZ2VcIiwgZnVuY3Rpb24gKGZyb20sIHRvKSB7XHJcbiAgICAgICAgdmFyIGNtSW5zdGFuY2UgPSB0aGlzO1xyXG4gICAgICAgIHRoaXMub3BlcmF0aW9uKGZ1bmN0aW9uICgpIHtcclxuICAgICAgICAgIGZvciAodmFyIGkgPSBmcm9tLmxpbmU7IGkgPD0gdG8ubGluZTsgaSsrKSB7XHJcbiAgICAgICAgICAgIGNtSW5zdGFuY2UuaW5kZW50TGluZShpLCBcInNtYXJ0XCIpO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH0pO1xyXG4gICAgICB9KTtcclxuICAgICAgdGhpcy5lZGl0b3IgPSB0aGlzLmNvZGVFZGl0b3IuY29kZU1pcnJvcjtcclxuXHJcbiAgICAgIGNvbnN0IGRvYyA9IHRoaXMuZWRpdG9yLmdldERvYygpO1xyXG4gICAgICB0aGlzLmVkaXRvci5vbignY2hhbmdlJywgKGVkaXRvcjogQ29kZU1pcnJvci5FZGl0b3IsIGV2ZW50OiBFdmVudCkgPT4ge1xyXG4gICAgICAgIHRoaXMuY29udGVudCA9IGVkaXRvci5nZXREb2MoKS5nZXRWYWx1ZSgpO1xyXG4gICAgICAgIHRoaXMuY29udGVudENoYW5nZS5lbWl0KHRoaXMuY29udGVudCk7XHJcbiAgICAgICAgdGhpcy5vbkNoYW5nZVJlZ2lzdGVyKHRoaXMuY29udGVudCk7XHJcbiAgICAgIH0pO1xyXG4gICAgICB0aGlzLmVkaXRvci5vbignZHJhZ3N0YXJ0JywgKGVkaXRvcjogQ29kZU1pcnJvci5FZGl0b3IsIGV2ZW50OiBFdmVudCkgPT4ge1xyXG4gICAgICAgIGVkaXRvci5nZXREb2MoKS5nZXRWYWx1ZSgpO1xyXG4gICAgICB9KTtcclxuICAgICAgdGhpcy5lZGl0b3Iub24oJ2RyYWdvdmVyJywgKGVkaXRvcjogQ29kZU1pcnJvci5FZGl0b3IsIGV2ZW50OiBFdmVudCkgPT4ge1xyXG4gICAgICB9KTtcclxuICAgICAgdGhpcy5lZGl0b3Iub24oJ2RyYWdlbnRlcicsIChlZGl0b3I6IENvZGVNaXJyb3IuRWRpdG9yLCBldmVudDogRXZlbnQpID0+IHtcclxuICAgICAgfSk7XHJcbiAgICAgIHRoaXMuZWRpdG9yLm9uKCdkcmFnbGVhdmUnLCAoZWRpdG9yOiBDb2RlTWlycm9yLkVkaXRvciwgZXZlbnQ6IEV2ZW50KSA9PiB7XHJcbiAgICAgICAgZWRpdG9yLmdldERvYygpLmdldFZhbHVlKCk7XHJcbiAgICAgIH0pO1xyXG4gICAgICB0aGlzLmVkaXRvci5vbignZHJvcCcsIChlZGl0b3I6IENvZGVNaXJyb3IuRWRpdG9yLCBldmVudDogRXZlbnQpID0+IHtcclxuICAgICAgICBlZGl0b3IuZ2V0RG9jKCkuZ2V0VmFsdWUoKTtcclxuICAgICAgfSk7XHJcbiAgICB9KTtcclxuICB9XHJcblxyXG4gIHNldEVkaXRvckNvbnRlbnQoZXZlbnQpIHtcclxuICAgIHRoaXMuY29udGVudENoYW5nZS5lbWl0KGV2ZW50KTtcclxuICB9XHJcbiAgZm9ybWF0Q29kZSA9ICgpID0+IHtcclxuICAgIHZhciB0b3RhbExpbmVzID0gdGhpcy5lZGl0b3IubGluZUNvdW50KCk7XHJcbiAgICB0aGlzLmVkaXRvci5hdXRvRm9ybWF0UmFuZ2UoeyBsaW5lOiAwLCBjaDogMCB9LCB7IGxpbmU6IHRvdGFsTGluZXMgfSk7XHJcbiAgfVxyXG5cclxuICBzbmlwcGV0ID0gZnVuY3Rpb24gKG9wdGlvbikge1xyXG4gICAgQ29kZU1pcnJvci5zaG93SGludChvcHRpb24sIGZ1bmN0aW9uICgpOiBhbnkge1xyXG4gICAgICBjb25zdCBjdXJzb3IgPSB0aGlzLmVkaXRvci5nZXRDdXJzb3IoKVxyXG4gICAgICBjb25zdCB0b2tlbiA9IHRoaXMuZWRpdG9yLmdldFRva2VuQXQoY3Vyc29yKVxyXG4gICAgICBjb25zdCBzdGFydDogbnVtYmVyID0gdG9rZW4uc3RhcnRcclxuICAgICAgY29uc3QgZW5kOiBudW1iZXIgPSBjdXJzb3IuY2hcclxuICAgICAgY29uc3QgbGluZTogbnVtYmVyID0gY3Vyc29yLmxpbmVcclxuICAgICAgY29uc3QgY3VycmVudFdvcmQ6IHN0cmluZyA9IHRva2VuLnN0cmluZ1xyXG4gICAgfSwgeyBjb21wbGV0ZVNpbmdsZTogZmFsc2UgfSlcclxuICB9XHJcblxyXG5cclxuXHJcbiAgd3JpdGVWYWx1ZSh2YWw6IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5jb250ZW50ID0gdmFsO1xyXG4gIH1cclxuXHJcbiAgcmVnaXN0ZXJPbkNoYW5nZShmbjogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLm9uQ2hhbmdlUmVnaXN0ZXIgPSBmbjtcclxuICB9XHJcblxyXG4gIHJlZ2lzdGVyT25Ub3VjaGVkKGZuOiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMub25Ub3VjaGVkID0gZm47XHJcbiAgfVxyXG5cclxuICBzZXREaXNhYmxlZFN0YXRlKGJvb2x2OiBib29sZWFuKTogdm9pZCB7XHJcbiAgICB0aGlzLmRpc2FibGVkID0gYm9vbHY7XHJcbiAgfVxyXG5cclxuICBzeW5vbnltcyhjbSwgb3B0aW9uKSB7XHJcbiAgICAvLyB2YXIgdm0gPSB0aGlzO1xyXG4gICAgcmV0dXJuIG5ldyBQcm9taXNlKFxyXG4gICAgICBmdW5jdGlvbiAoYWNjZXB0KSB7XHJcblxyXG4gICAgICAgIGNvbnN0IGN1cnNvciA9IGNtLmdldEN1cnNvcigpXHJcbiAgICAgICAgY29uc3QgdG9rZW4gPSBjbS5nZXRUb2tlbkF0KGN1cnNvcilcclxuICAgICAgICBjb25zdCBzdGFydDogbnVtYmVyID0gdG9rZW4uc3RhcnRcclxuICAgICAgICBjb25zdCBlbmQ6IG51bWJlciA9IGN1cnNvci5jaFxyXG4gICAgICAgIGNvbnN0IGxpbmU6IG51bWJlciA9IGN1cnNvci5saW5lXHJcblxyXG4gICAgICAgIGxldCB3b3JkOiBzdHJpbmcgPSB0b2tlbi5zdHJpbmc7XHJcbiAgICAgICAgd29yZCA9IHdvcmQucmVwbGFjZSgnLicsICcnKVxyXG4gICAgICAgIHdvcmQgPSB3b3JkLnRvTG93ZXJDYXNlKCkucmVwbGFjZSgnb2JqJywgJycpO1xyXG4gICAgICAgIGlmKHdvcmQubGVuZ3RoID09IDApe3JldHVybjt9XHJcblxyXG4gICAgICAgIGxldCB1cmwgPSBjbS5vcHRpb25zLmV4dHJhS2V5cy5tb2RlbFJlcXVlc3QudXJsLnJlcGxhY2UoJ3t3b3JkfScsIHdvcmQpO1xyXG4gICAgICAgIGNtLm9wdGlvbnMuZXh0cmFLZXlzLmdldENhbGwuZ2V0RGF0YSh1cmwpLnRvUHJvbWlzZSgpLnRoZW4oXHJcbiAgICAgICAgICAocmVzKSA9PiB7XHJcbiAgICAgICAgICAgIGxldCBhdXRvTGlzdCA9IFtdO1xyXG4gICAgICAgICAgICBpZiAocmVzICYmIHJlcy5sZW5ndGggPiAwKSB7XHJcbiAgICAgICAgICAgICAgYXV0b0xpc3QgPSByZXM7XHJcbiAgICAgICAgICAgIH1cclxuICAgICAgICAgICAgY29uc3QgaVN0YXJ0ID0gc3RhcnQgKyBlbmQ7XHJcbiAgICAgICAgICAgIGNvbnN0IGlFbmQgPSBpU3RhcnQgKzE7XHJcbiAgICAgICAgICAgIHJldHVybiBhY2NlcHQoe1xyXG4gICAgICAgICAgICAgIGxpc3Q6IGF1dG9MaXN0LFxyXG4gICAgICAgICAgICAgIGZyb206IENvZGVNaXJyb3IuUG9zKGxpbmUsIGlTdGFydCksXHJcbiAgICAgICAgICAgICAgdG86IENvZGVNaXJyb3IuUG9zKGxpbmUsIGlFbmQpXHJcbiAgICAgICAgICAgIH0pXHJcbiAgICAgICAgICAgIHJldHVybiBhY2NlcHQobnVsbClcclxuICAgICAgICAgIH0pXHJcbiAgICAgIH1cclxuXHJcbiAgICApXHJcbiAgfVxyXG59XHJcbiJdfQ==