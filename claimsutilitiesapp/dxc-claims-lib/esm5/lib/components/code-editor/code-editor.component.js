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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiY29kZS1lZGl0b3IuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLWNsYWltcy1saWIvIiwic291cmNlcyI6WyJsaWIvY29tcG9uZW50cy9jb2RlLWVkaXRvci9jb2RlLWVkaXRvci5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUsVUFBVSxFQUFFLE1BQU0sc0JBQXNCLENBQUM7QUFHbEQsT0FBTyxFQUFFLGlCQUFpQixFQUFFLE1BQU0sdUJBQXVCLENBQUM7QUFDMUQsT0FBTyxFQUF3QixpQkFBaUIsRUFBRSxNQUFNLGdCQUFnQixDQUFDO0FBQ3pFLE9BQU8sRUFBRSxTQUFTLEVBQUUsS0FBSyxFQUFVLE1BQU0sRUFBRSxTQUFTLEVBQUUsWUFBWSxFQUFFLFVBQVUsRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUN0RyxPQUFPLEtBQUssVUFBVSxNQUFNLDJCQUEyQixDQUFDOzs7O0FBR3hELCtCQVVDOzs7SUFUQyx1Q0FBcUI7O0lBQ3JCLHdDQUFzQjs7SUFDdEIsaUNBQWM7O0lBQ2QsZ0NBQWE7O0lBQ2IscUNBQWtCOztJQUNsQiw2Q0FBMkI7O0lBQzNCLHlDQUF1Qjs7SUFDdkIsZ0NBQWM7O0lBQ2Qsb0NBQWtCOztBQUdwQjtJQXNCRSw2QkFBb0IsaUJBQW9DLEVBQVUsVUFBc0I7UUFBeEYsaUJBQTZGO1FBQXpFLHNCQUFpQixHQUFqQixpQkFBaUIsQ0FBbUI7UUFBVSxlQUFVLEdBQVYsVUFBVSxDQUFZO1FBUC9FLFlBQU8sR0FBRyxFQUFFLENBQUM7UUFDTixhQUFRLEdBQUcsS0FBSyxDQUFDO1FBRXZCLGtCQUFhLEdBQUcsSUFBSSxZQUFZLEVBQVUsQ0FBQztRQUU5QyxjQUFTOzs7UUFBZSxjQUFRLENBQUMsRUFBQztRQUNsQyxxQkFBZ0I7Ozs7UUFBRyxVQUFDLEdBQUcsSUFBTyxDQUFDLEVBQUM7UUFnSHZDLGVBQVU7OztRQUFHOztnQkFDUCxVQUFVLEdBQUcsS0FBSSxDQUFDLE1BQU0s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RUFBRTswQkFHekMsS0FBSzswQkFDTCxLQUFLOzJCQUNMLEtBQUs7K0JBQ0wsS0FBSztnQ0FDTCxNQUFNOztJQXlMVCwwQkFBQztDQUFBLEFBM01ELElBMk1DO1NBak1ZLG1CQUFtQjs7Ozs7O0lBQzlCLHlDQUErRDs7SUFDL0QscUNBQVk7O0lBRVosc0NBQXNCOztJQUN0QixzQ0FBc0I7O0lBQ3RCLHVDQUFpQzs7SUFDakMsMkNBQWdDOztJQUNoQyw0Q0FBcUQ7O0lBRXJELHdDQUF5Qzs7SUFDekMsK0NBQXVDOztJQWdIdkMseUNBR0M7O0lBRUQsc0NBU0M7Ozs7O0lBN0hXLGdEQUE0Qzs7Ozs7SUFBRSx5Q0FBOEIiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBIdHRwQ2xpZW50IH0gZnJvbSAnQGFuZ3VsYXIvY29tbW9uL2h0dHAnO1xyXG5pbXBvcnQgeyBtYXAgfSBmcm9tICdyeGpzL29wZXJhdG9ycyc7XHJcbmltcG9ydCB7IElSZXF1ZXN0IH0gZnJvbSAnLi8uLi8uLi9tb2RlbHMvc3RhcnR1cC9jb25maWd1cmF0aW9uLm1vZGVsJztcclxuaW1wb3J0IHsgQ29kZUVkaXRvclNlcnZpY2UgfSBmcm9tICcuL2NvZGUtZWRpdG9yLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBDb250cm9sVmFsdWVBY2Nlc3NvciwgTkdfVkFMVUVfQUNDRVNTT1IgfSBmcm9tICdAYW5ndWxhci9mb3Jtcyc7XHJcbmltcG9ydCB7IENvbXBvbmVudCwgSW5wdXQsIE9uSW5pdCwgT3V0cHV0LCBWaWV3Q2hpbGQsIEV2ZW50RW1pdHRlciwgZm9yd2FyZFJlZiB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgKiBhcyBDb2RlTWlycm9yIGZyb20gJ2NvZGVtaXJyb3IvbGliL2NvZGVtaXJyb3InO1xyXG5cclxuXHJcbmludGVyZmFjZSBDb2RlTWlycm9yT3B0aW9uIHtcclxuICBsaW5lTnVtYmVyczogYm9vbGVhbjtcclxuICBsaW5lV3JhcHBpbmc6IGJvb2xlYW47XHJcbiAgdGhlbWU6IHN0cmluZztcclxuICBtb2RlOiBvYmplY3Q7XHJcbiAgZXh0cmFLZXlzOiBvYmplY3Q7XHJcbiAgYXV0b0Nsb3NlQnJhY2tldHM6IGJvb2xlYW47XHJcbiAgbWF0Y2hCcmFja2V0czogYm9vbGVhbjtcclxuICBsaW50OiBib29sZWFuO1xyXG4gIGRyYWdEcm9wOiBib29sZWFuO1xyXG59XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogJ2FwcC1jb2RlLWVkaXRvcicsXHJcbiAgdGVtcGxhdGVVcmw6ICcuL2NvZGUtZWRpdG9yLmNvbXBvbmVudC5odG1sJyxcclxuICBzdHlsZVVybHM6IFsnLi9jb2RlLWVkaXRvci5jb21wb25lbnQuc2NzcyddLFxyXG4gIHByb3ZpZGVyczogW3tcclxuICAgIHByb3ZpZGU6IE5HX1ZBTFVFX0FDQ0VTU09SLFxyXG4gICAgdXNlRXhpc3Rpbmc6IGZvcndhcmRSZWYoKCkgPT4gQ29kZUVkaXRvckNvbXBvbmVudCksXHJcbiAgICBtdWx0aTogdHJ1ZVxyXG4gIH1dXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBDb2RlRWRpdG9yQ29tcG9uZW50IGltcGxlbWVudHMgT25Jbml0LCBDb250cm9sVmFsdWVBY2Nlc3NvciB7XHJcbiAgQFZpZXdDaGlsZCgnY29kZWVkaXRvcicsIHsgc3RhdGljOiBmYWxzZSB9KSBwcml2YXRlIGNvZGVFZGl0b3I7XHJcbiAgZWRpdG9yOiBhbnk7XHJcblxyXG4gIEBJbnB1dCgpIG9wdGlvbnM6IGFueTtcclxuICBASW5wdXQoKSBjb250ZW50ID0gJyc7XHJcbiAgQElucHV0KCkgcHVibGljIGRpc2FibGVkID0gZmFsc2U7XHJcbiAgQElucHV0KCkgbW9kZWxSZXF1ZXN0OiBJUmVxdWVzdDtcclxuICBAT3V0cHV0KCkgY29udGVudENoYW5nZSA9IG5ldyBFdmVudEVtaXR0ZXI8c3RyaW5nPigpO1xyXG5cclxuICBwdWJsaWMgb25Ub3VjaGVkOiAoKSA9PiB2b2lkID0gKCkgPT4geyB9O1xyXG4gIHB1YmxpYyBvbkNoYW5nZVJlZ2lzdGVyID0gKHZhbCkgPT4geyB9O1xyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgY29kZUVkaXRvclNlcnZpY2U6IENvZGVFZGl0b3JTZXJ2aWNlLCBwcml2YXRlIGh0dHBDbGllbnQ6IEh0dHBDbGllbnQpIHsgfVxyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICAgIHRoaXMub3B0aW9ucyA9IHtcclxuICAgICAgbGluZU51bWJlcnM6IHRydWUsXHJcbiAgICAgIGxpbmVXcmFwcGluZzogdHJ1ZSxcclxuICAgICAgdGhlbWU6ICdiYXNlMTYtbGlnaHQnLFxyXG4gICAgICBtb2RlOiB7IG5hbWU6ICd0ZXh0L3gtdmInIH0sXHJcbiAgICAgIGhpbnRPcHRpb25zOiB7IGhpbnQ6IHRoaXMuc3lub255bXMuYmluZCh0aGlzKSB9LFxyXG4gICAgICBleHRyYUtleXM6IHtcclxuICAgICAgICBnZXRDYWxsOiB0aGlzLmNvZGVFZGl0b3JTZXJ2aWNlLFxyXG4gICAgICAgIG1vZGVsUmVxdWVzdDogdGhpcy5tb2RlbFJlcXVlc3QsXHJcbiAgICAgICAgJ1RhYic6ICBmdW5jdGlvbiAob3B0aW9uKSB7XHJcbiAgICAgICAgICBvcHRpb24uZGlzcGxheS5pbnB1dC5ibHVyKCk7XHJcbiAgICAgICAgfSxcclxuICAgICAgICAnU2hpZnQtVGFiJzogIGZ1bmN0aW9uIChvcHRpb24pIHtcclxuICAgICAgICAgIG9wdGlvbi5kaXNwbGF5LmlucHV0LmJsdXIoKTtcclxuICAgICAgICB9LFxyXG4gICAgICAgICdDdHJsLVNwYWNlJzogJ2F1dG9jb21wbGV0ZScsXHJcbiAgICAgICAgJ0NtZC1FJzogZnVuY3Rpb24gKG9wdGlvbikge1xyXG4gICAgICAgICAgLy8gb3B0aW9uLmRpc3BsYXkuaW5wdXQuYmx1cigpO1xyXG4gICAgICAgIH0sXHJcbiAgICAgICAgJ0N0cmwtRSc6IGZ1bmN0aW9uIChvcHRpb24pIHtcclxuICAgICAgICAgIC8vIG9wdGlvbi5kaXNwbGF5LmlucHV0LmJsdXIoKTtcclxuICAgICAgICB9XHJcbiAgICAgIH0sXHJcbiAgICAgIGF1dG9DbG9zZUJyYWNrZXRzOiB0cnVlLFxyXG4gICAgICBtYXRjaEJyYWNrZXRzOiB0cnVlLFxyXG4gICAgICBsaW50OiB0cnVlLFxyXG5cclxuICAgICAgZHJhZ0Ryb3A6IHRydWUsXHJcblxyXG4gICAgfTtcclxuICB9XHJcblxyXG4gIG5nQWZ0ZXJWaWV3SW5pdCgpIHtcclxuICAgIHNldFRpbWVvdXQoKCkgPT4ge1xyXG4gICAgICBDb2RlTWlycm9yLmRlZmluZUV4dGVuc2lvbihcImF1dG9Gb3JtYXRSYW5nZVwiLCBmdW5jdGlvbiAoZnJvbSwgdG8pIHtcclxuICAgICAgICB2YXIgY20gPSB0aGlzO1xyXG4gICAgICAgIHZhciBvdXRlciA9IGNtLmdldE1vZGUoKSwgdGV4dCA9IGNtLmdldFJhbmdlKGZyb20sIHRvKS5zcGxpdChcIlxcblwiKTtcclxuICAgICAgICB2YXIgc3RhdGUgPSBDb2RlTWlycm9yLmNvcHlTdGF0ZShvdXRlciwgY20uZ2V0VG9rZW5BdChmcm9tKS5zdGF0ZSk7XHJcbiAgICAgICAgdmFyIHRhYlNpemUgPSBjbS5nZXRPcHRpb24oXCJ0YWJTaXplXCIpO1xyXG5cclxuICAgICAgICB2YXIgb3V0ID0gXCJcIiwgbGluZXMgPSAwLCBhdFNvbCA9IGZyb20uY2ggPT0gMDtcclxuICAgICAgICBmdW5jdGlvbiBuZXdsaW5lKCkge1xyXG4gICAgICAgICAgb3V0ICs9IFwiXFxuXCI7XHJcbiAgICAgICAgICBhdFNvbCA9IHRydWU7XHJcbiAgICAgICAgICArK2xpbmVzO1xyXG4gICAgICAgIH1cclxuXHJcbiAgICAgICAgZm9yICh2YXIgaSA9IDA7IGkgPCB0ZXh0Lmxlbmd0aDsgKytpKSB7XHJcbiAgICAgICAgICB2YXIgc3RyZWFtID0gbmV3IENvZGVNaXJyb3IuU3RyaW5nU3RyZWFtKHRleHRbaV0sIHRhYlNpemUpO1xyXG4gICAgICAgICAgd2hpbGUgKCFzdHJlYW0uZW9sKCkpIHtcclxuICAgICAgICAgICAgdmFyIGlubmVyID0gQ29kZU1pcnJvci5pbm5lck1vZGUob3V0ZXIsIHN0YXRlKTtcclxuICAgICAgICAgICAgdmFyIHN0eWxlID0gb3V0ZXIudG9rZW4oc3RyZWFtLCBzdGF0ZSksIGN1ciA9IHN0cmVhbS5jdXJyZW50KCk7XHJcbiAgICAgICAgICAgIHN0cmVhbS5zdGFydCA9IHN0cmVhbS5wb3M7XHJcbiAgICAgICAgICAgIGlmICghYXRTb2wgfHwgL1xcUy8udGVzdChjdXIpKSB7XHJcbiAgICAgICAgICAgICAgb3V0ICs9IGN1cjtcclxuICAgICAgICAgICAgICBhdFNvbCA9IGZhbHNlO1xyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICAgIGlmICghYXRTb2wgJiYgaW5uZXIubW9kZS5uZXdsaW5lQWZ0ZXJUb2tlbiAmJlxyXG4gICAgICAgICAgICAgIGlubmVyLm1vZGUubmV3bGluZUFmdGVyVG9rZW4oc3R5bGUsIGN1ciwgc3RyZWFtLnN0cmluZy5zbGljZShzdHJlYW0ucG9zKSB8fCB0ZXh0W2kgKyAxXSB8fCBcIlwiLCBpbm5lci5zdGF0ZSkpXHJcbiAgICAgICAgICAgICAgbmV3bGluZSgpO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgICAgaWYgKCFzdHJlYW0ucG9zICYmIG91dGVyLmJsYW5rTGluZSkgb3V0ZXIuYmxhbmtMaW5lKHN0YXRlKTtcclxuICAgICAgICAgIGlmICghYXRTb2wpIG5ld2xpbmUoKTtcclxuICAgICAgICB9XHJcblxyXG4gICAgICAgIGNtLm9wZXJhdGlvbihmdW5jdGlvbiAoKSB7XHJcbiAgICAgICAgICBjbS5yZXBsYWNlUmFuZ2Uob3V0LCBmcm9tLCB0byk7XHJcbiAgICAgICAgICBmb3IgKHZhciBjdXIgPSBmcm9tLmxpbmUgKyAxLCBlbmQgPSBmcm9tLmxpbmUgKyBsaW5lczsgY3VyIDw9IGVuZDsgKytjdXIpXHJcbiAgICAgICAgICAgIGNtLmluZGVudExpbmUoY3VyLCBcInNtYXJ0XCIpO1xyXG4gICAgICAgIH0pO1xyXG4gICAgICB9KTtcclxuXHJcbiAgICAgIC8vIEFwcGxpZXMgYXV0b21hdGljIG1vZGUtYXdhcmUgaW5kZW50YXRpb24gdG8gdGhlIHNwZWNpZmllZCByYW5nZVxyXG4gICAgICBDb2RlTWlycm9yLmRlZmluZUV4dGVuc2lvbihcImF1dG9JbmRlbnRSYW5nZVwiLCBmdW5jdGlvbiAoZnJvbSwgdG8pIHtcclxuICAgICAgICB2YXIgY21JbnN0YW5jZSA9IHRoaXM7XHJcbiAgICAgICAgdGhpcy5vcGVyYXRpb24oZnVuY3Rpb24gKCkge1xyXG4gICAgICAgICAgZm9yICh2YXIgaSA9IGZyb20ubGluZTsgaSA8PSB0by5saW5lOyBpKyspIHtcclxuICAgICAgICAgICAgY21JbnN0YW5jZS5pbmRlbnRMaW5lKGksIFwic21hcnRcIik7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfSk7XHJcbiAgICAgIH0pO1xyXG4gICAgICB0aGlzLmVkaXRvciA9IHRoaXMuY29kZUVkaXRvci5jb2RlTWlycm9yO1xyXG5cclxuICAgICAgY29uc3QgZG9jID0gdGhpcy5lZGl0b3IuZ2V0RG9jKCk7XHJcbiAgICAgIHRoaXMuZWRpdG9yLm9uKCdjaGFuZ2UnLCAoZWRpdG9yOiBDb2RlTWlycm9yLkVkaXRvciwgZXZlbnQ6IEV2ZW50KSA9PiB7XHJcbiAgICAgICAgdGhpcy5jb250ZW50ID0gZWRpdG9yLmdldERvYygpLmdldFZhbHVlKCk7XHJcbiAgICAgICAgdGhpcy5jb250ZW50Q2hhbmdlLmVtaXQodGhpcy5jb250ZW50KTtcclxuICAgICAgICB0aGlzLm9uQ2hhbmdlUmVnaXN0ZXIodGhpcy5jb250ZW50KTtcclxuICAgICAgfSk7XHJcbiAgICAgIHRoaXMuZWRpdG9yLm9uKCdkcmFnc3RhcnQnLCAoZWRpdG9yOiBDb2RlTWlycm9yLkVkaXRvciwgZXZlbnQ6IEV2ZW50KSA9PiB7XHJcbiAgICAgICAgZWRpdG9yLmdldERvYygpLmdldFZhbHVlKCk7XHJcbiAgICAgIH0pO1xyXG4gICAgICB0aGlzLmVkaXRvci5vbignZHJhZ292ZXInLCAoZWRpdG9yOiBDb2RlTWlycm9yLkVkaXRvciwgZXZlbnQ6IEV2ZW50KSA9PiB7XHJcbiAgICAgIH0pO1xyXG4gICAgICB0aGlzLmVkaXRvci5vbignZHJhZ2VudGVyJywgKGVkaXRvcjogQ29kZU1pcnJvci5FZGl0b3IsIGV2ZW50OiBFdmVudCkgPT4ge1xyXG4gICAgICB9KTtcclxuICAgICAgdGhpcy5lZGl0b3Iub24oJ2RyYWdsZWF2ZScsIChlZGl0b3I6IENvZGVNaXJyb3IuRWRpdG9yLCBldmVudDogRXZlbnQpID0+IHtcclxuICAgICAgICBlZGl0b3IuZ2V0RG9jKCkuZ2V0VmFsdWUoKTtcclxuICAgICAgfSk7XHJcbiAgICAgIHRoaXMuZWRpdG9yLm9uKCdkcm9wJywgKGVkaXRvcjogQ29kZU1pcnJvci5FZGl0b3IsIGV2ZW50OiBFdmVudCkgPT4ge1xyXG4gICAgICAgIGVkaXRvci5nZXREb2MoKS5nZXRWYWx1ZSgpO1xyXG4gICAgICB9KTtcclxuICAgIH0pO1xyXG4gIH1cclxuXHJcbiAgc2V0RWRpdG9yQ29udGVudChldmVudCkge1xyXG4gICAgdGhpcy5jb250ZW50Q2hhbmdlLmVtaXQoZXZlbnQpO1xyXG4gIH1cclxuICBmb3JtYXRDb2RlID0gKCkgPT4ge1xyXG4gICAgdmFyIHRvdGFsTGluZXMgPSB0aGlzLmVkaXRvci5saW5lQ291bnQoKTtcclxuICAgIHRoaXMuZWRpdG9yLmF1dG9Gb3JtYXRSYW5nZSh7IGxpbmU6IDAsIGNoOiAwIH0sIHsgbGluZTogdG90YWxMaW5lcyB9KTtcclxuICB9XHJcblxyXG4gIHNuaXBwZXQgPSBmdW5jdGlvbiAob3B0aW9uKSB7XHJcbiAgICBDb2RlTWlycm9yLnNob3dIaW50KG9wdGlvbiwgZnVuY3Rpb24gKCk6IGFueSB7XHJcbiAgICAgIGNvbnN0IGN1cnNvciA9IHRoaXMuZWRpdG9yLmdldEN1cnNvcigpXHJcbiAgICAgIGNvbnN0IHRva2VuID0gdGhpcy5lZGl0b3IuZ2V0VG9rZW5BdChjdXJzb3IpXHJcbiAgICAgIGNvbnN0IHN0YXJ0OiBudW1iZXIgPSB0b2tlbi5zdGFydFxyXG4gICAgICBjb25zdCBlbmQ6IG51bWJlciA9IGN1cnNvci5jaFxyXG4gICAgICBjb25zdCBsaW5lOiBudW1iZXIgPSBjdXJzb3IubGluZVxyXG4gICAgICBjb25zdCBjdXJyZW50V29yZDogc3RyaW5nID0gdG9rZW4uc3RyaW5nXHJcbiAgICB9LCB7IGNvbXBsZXRlU2luZ2xlOiBmYWxzZSB9KVxyXG4gIH1cclxuXHJcblxyXG5cclxuICB3cml0ZVZhbHVlKHZhbDogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLmNvbnRlbnQgPSB2YWw7XHJcbiAgfVxyXG5cclxuICByZWdpc3Rlck9uQ2hhbmdlKGZuOiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMub25DaGFuZ2VSZWdpc3RlciA9IGZuO1xyXG4gIH1cclxuXHJcbiAgcmVnaXN0ZXJPblRvdWNoZWQoZm46IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5vblRvdWNoZWQgPSBmbjtcclxuICB9XHJcblxyXG4gIHNldERpc2FibGVkU3RhdGUoYm9vbHY6IGJvb2xlYW4pOiB2b2lkIHtcclxuICAgIHRoaXMuZGlzYWJsZWQgPSBib29sdjtcclxuICB9XHJcblxyXG4gIHN5bm9ueW1zKGNtLCBvcHRpb24pIHtcclxuICAgIC8vIHZhciB2bSA9IHRoaXM7XHJcbiAgICByZXR1cm4gbmV3IFByb21pc2UoXHJcbiAgICAgIGZ1bmN0aW9uIChhY2NlcHQpIHtcclxuXHJcbiAgICAgICAgY29uc3QgY3Vyc29yID0gY20uZ2V0Q3Vyc29yKClcclxuICAgICAgICBjb25zdCB0b2tlbiA9IGNtLmdldFRva2VuQXQoY3Vyc29yKVxyXG4gICAgICAgIGNvbnN0IHN0YXJ0OiBudW1iZXIgPSB0b2tlbi5zdGFydFxyXG4gICAgICAgIGNvbnN0IGVuZDogbnVtYmVyID0gY3Vyc29yLmNoXHJcbiAgICAgICAgY29uc3QgbGluZTogbnVtYmVyID0gY3Vyc29yLmxpbmVcclxuXHJcbiAgICAgICAgbGV0IHdvcmQ6IHN0cmluZyA9IHRva2VuLnN0cmluZztcclxuICAgICAgICB3b3JkID0gd29yZC5yZXBsYWNlKCcuJywgJycpXHJcbiAgICAgICAgd29yZCA9IHdvcmQudG9Mb3dlckNhc2UoKS5yZXBsYWNlKCdvYmonLCAnJyk7XHJcbiAgICAgICAgaWYod29yZC5sZW5ndGggPT0gMCl7cmV0dXJuO31cclxuXHJcbiAgICAgICAgbGV0IHVybCA9IGNtLm9wdGlvbnMuZXh0cmFLZXlzLm1vZGVsUmVxdWVzdC51cmwucmVwbGFjZSgne3dvcmR9Jywgd29yZCk7XHJcbiAgICAgICAgY20ub3B0aW9ucy5leHRyYUtleXMuZ2V0Q2FsbC5nZXREYXRhKHVybCkudG9Qcm9taXNlKCkudGhlbihcclxuICAgICAgICAgIChyZXMpID0+IHtcclxuICAgICAgICAgICAgbGV0IGF1dG9MaXN0ID0gW107XHJcbiAgICAgICAgICAgIGlmIChyZXMgJiYgcmVzLmxlbmd0aCA+IDApIHtcclxuICAgICAgICAgICAgICBhdXRvTGlzdCA9IHJlcztcclxuICAgICAgICAgICAgfVxyXG4gICAgICAgICAgICBjb25zdCBpU3RhcnQgPSBzdGFydCArIGVuZDtcclxuICAgICAgICAgICAgY29uc3QgaUVuZCA9IGlTdGFydCArMTtcclxuICAgICAgICAgICAgcmV0dXJuIGFjY2VwdCh7XHJcbiAgICAgICAgICAgICAgbGlzdDogYXV0b0xpc3QsXHJcbiAgICAgICAgICAgICAgZnJvbTogQ29kZU1pcnJvci5Qb3MobGluZSwgaVN0YXJ0KSxcclxuICAgICAgICAgICAgICB0bzogQ29kZU1pcnJvci5Qb3MobGluZSwgaUVuZClcclxuICAgICAgICAgICAgfSlcclxuICAgICAgICAgICAgcmV0dXJuIGFjY2VwdChudWxsKVxyXG4gICAgICAgICAgfSlcclxuICAgICAgfVxyXG5cclxuICAgIClcclxuICB9XHJcbn1cclxuIl19