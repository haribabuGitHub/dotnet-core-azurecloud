import { HttpClient } from '@angular/common/http';
import { DxcCodeEditorService } from './dxc-code-editor.service';
import { NG_VALUE_ACCESSOR } from '@angular/forms';
import { Component, Input, Output, ViewChild, EventEmitter, forwardRef } from '@angular/core';
import * as CodeMirror from 'codemirror/lib/codemirror';
export class DxcCodeEditorComponent {
    constructor(codeEditorService, httpClient) {
        this.codeEditorService = codeEditorService;
        this.httpClient = httpClient;
        this.content = '';
        this.disabled = false;
        this.isReadonly = false;
        this.contentChange = new EventEmitter();
        this.onTouched = () => { };
        this.onChangeRegister = (val) => { };
        this.formatCode = () => {
            var totalLines = this.editor.lineCount();
            this.editor.autoFormatRange({ line: 0, ch: 0 }, { line: totalLines });
        };
        this.snippet = function (option) {
            CodeMirror.showHint(option, function () {
                const cursor = this.editor.getCursor();
                const token = this.editor.getTokenAt(cursor);
                const start = token.start;
                const end = cursor.ch;
                const line = cursor.line;
                const currentWord = token.string;
            }, { completeSingle: false });
        };
    }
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
                'Tab': function (option) {
                    option.display.input.blur();
                },
                'Shift-Tab': function (option) {
                    option.display.input.blur();
                },
                'Ctrl-Space': 'autocomplete',
                'Cmd-E': function (option) {
                    // option.display.input.blur();
                },
                'Ctrl-E': function (option) {
                    // option.display.input.blur();
                }
            },
            autoCloseBrackets: true,
            matchBrackets: true,
            lint: true,
            dragDrop: true,
        };
    }
    ngAfterViewInit() {
        setTimeout(() => {
            CodeMirror.defineExtension("autoFormatRange", function (from, to) {
                var cm = this;
                var outer = cm.getMode(), text = cm.getRange(from, to).split("\n");
                var state = CodeMirror.copyState(outer, cm.getTokenAt(from).state);
                var tabSize = cm.getOption("tabSize");
                var out = "", lines = 0, atSol = from.ch == 0;
                function newline() {
                    out += "\n";
                    atSol = true;
                    ++lines;
                }
                for (var i = 0; i < text.length; ++i) {
                    var stream = new CodeMirror.StringStream(text[i], tabSize);
                    while (!stream.eol()) {
                        var inner = CodeMirror.innerMode(outer, state);
                        var style = outer.token(stream, state), cur = stream.current();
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
                cm.operation(function () {
                    cm.replaceRange(out, from, to);
                    for (var cur = from.line + 1, end = from.line + lines; cur <= end; ++cur)
                        cm.indentLine(cur, "smart");
                });
            });
            // Applies automatic mode-aware indentation to the specified range
            CodeMirror.defineExtension("autoIndentRange", function (from, to) {
                var cmInstance = this;
                this.operation(function () {
                    for (var i = from.line; i <= to.line; i++) {
                        cmInstance.indentLine(i, "smart");
                    }
                });
            });
            this.editor = this.codeEditor.codeMirror;
            const doc = this.editor.getDoc();
            this.editor.on('change', (editor, event) => {
                this.content = editor.getDoc().getValue();
                this.contentChange.emit(this.content);
                this.onChangeRegister(this.content);
            });
            this.editor.on('dragstart', (editor, event) => {
                editor.getDoc().getValue();
            });
            this.editor.on('dragover', (editor, event) => {
            });
            this.editor.on('dragenter', (editor, event) => {
            });
            this.editor.on('dragleave', (editor, event) => {
                editor.getDoc().getValue();
            });
            this.editor.on('drop', (editor, event) => {
                editor.getDoc().getValue();
            });
        });
    }
    setEditorContent(event) {
        this.contentChange.emit(event);
    }
    writeValue(val) {
        this.content = val;
    }
    registerOnChange(fn) {
        this.onChangeRegister = fn;
    }
    registerOnTouched(fn) {
        this.onTouched = fn;
    }
    setDisabledState(boolv) {
        this.disabled = boolv;
    }
    synonyms(cm, option) {
        // var vm = this;
        return new Promise(function (accept) {
            const cursor = cm.getCursor();
            const token = cm.getTokenAt(cursor);
            const start = token.start;
            const end = cursor.ch;
            const line = cursor.line;
            let word = token.string;
            word = word.replace('.', '');
            word = word.toLowerCase().replace('obj', '');
            if (word.length == 0) {
                return;
            }
            let url = cm.options.extraKeys.modelRequest.url.replace('{word}', word);
            cm.options.extraKeys.getCall.getData(url).toPromise().then((res) => {
                let autoList = [];
                if (res && res.length > 0) {
                    autoList = res;
                }
                const iStart = start + end;
                const iEnd = iStart + 1;
                return accept({
                    list: autoList,
                    from: CodeMirror.Pos(line, iStart),
                    to: CodeMirror.Pos(line, iEnd)
                });
                return accept(null);
            });
        });
    }
}
DxcCodeEditorComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-code-editor',
                template: "<ngx-codemirror #codeeditor [(ngModel)]=\"content\" [options]=\"options\" (ngModelChange)=\"setEditorContent($event)\">\r\n</ngx-codemirror>\r\n",
                providers: [{
                        provide: NG_VALUE_ACCESSOR,
                        useExisting: forwardRef(() => DxcCodeEditorComponent),
                        multi: true
                    }],
                styles: [".CodeMirror{color:#000;direction:ltr;font-family:monospace;height:300px}.CodeMirror-lines{padding:4px 0}.CodeMirror pre.CodeMirror-line,.CodeMirror pre.CodeMirror-line-like{padding:0 4px}.CodeMirror-gutter-filler,.CodeMirror-scrollbar-filler{background-color:#fff}.CodeMirror-gutters{background-color:#f7f7f7;border-right:1px solid #ddd;white-space:nowrap}.CodeMirror-linenumber{color:#999;min-width:20px;padding:0 3px 0 5px;text-align:right;white-space:nowrap}.CodeMirror-guttermarker{color:#000}.CodeMirror-guttermarker-subtle{color:#999}.CodeMirror-cursor{border-left:1px solid #000;border-right:none;width:0}.CodeMirror div.CodeMirror-secondarycursor{border-left:1px solid silver}.cm-fat-cursor .CodeMirror-cursor{background:#7e7;border:0!important;width:auto}.cm-fat-cursor div.CodeMirror-cursors{z-index:1}.cm-fat-cursor-mark{background-color:rgba(20,255,20,.5)}.cm-animate-fat-cursor,.cm-fat-cursor-mark{-webkit-animation:blink 1.06s steps(1) infinite;animation:blink 1.06s steps(1) infinite}.cm-animate-fat-cursor{background-color:#7e7;border:0;width:auto}@-webkit-keyframes blink{50%{background-color:transparent}}@keyframes blink{50%{background-color:transparent}}.cm-tab{display:inline-block;text-decoration:inherit}.CodeMirror-rulers{bottom:0;left:0;overflow:hidden;position:absolute;right:0;top:-50px}.CodeMirror-ruler{border-left:1px solid #ccc;bottom:0;position:absolute;top:0}.cm-s-default .cm-header{color:#00f}.cm-s-default .cm-quote{color:#090}.cm-negative{color:#d44}.cm-positive{color:#292}.cm-header,.cm-strong{font-weight:700}.cm-em{font-style:italic}.cm-link{text-decoration:underline}.cm-strikethrough{text-decoration:line-through}.cm-s-default .cm-keyword{color:#708}.cm-s-default .cm-atom{color:#219}.cm-s-default .cm-number{color:#164}.cm-s-default .cm-def{color:#00f}.cm-s-default .cm-variable-2{color:#05a}.cm-s-default .cm-type,.cm-s-default .cm-variable-3{color:#085}.cm-s-default .cm-comment{color:#a50}.cm-s-default .cm-string{color:#a11}.cm-s-default .cm-string-2{color:#f50}.cm-s-default .cm-meta,.cm-s-default .cm-qualifier{color:#555}.cm-s-default .cm-builtin{color:#30a}.cm-s-default .cm-bracket{color:#997}.cm-s-default .cm-tag{color:#170}.cm-s-default .cm-attribute{color:#00c}.cm-s-default .cm-hr{color:#999}.cm-s-default .cm-link{color:#00c}.cm-invalidchar,.cm-s-default .cm-error{color:red}.CodeMirror-composing{border-bottom:2px solid}div.CodeMirror span.CodeMirror-matchingbracket{color:#0b0}div.CodeMirror span.CodeMirror-nonmatchingbracket{color:#a22}.CodeMirror-matchingtag{background:rgba(255,150,0,.3)}.CodeMirror-activeline-background{background:#e8f2ff}.CodeMirror{background:#fff;overflow:hidden;position:relative}.CodeMirror-scroll{height:100%;margin-bottom:-50px;margin-right:-50px;outline:none;overflow:scroll!important;padding-bottom:50px;position:relative}.CodeMirror-sizer{border-right:50px solid transparent;position:relative}.CodeMirror-gutter-filler,.CodeMirror-hscrollbar,.CodeMirror-scrollbar-filler,.CodeMirror-vscrollbar{display:none;outline:none;position:absolute;z-index:6}.CodeMirror-vscrollbar{overflow-x:hidden;overflow-y:scroll;right:0;top:0}.CodeMirror-hscrollbar{bottom:0;left:0;overflow-x:scroll;overflow-y:hidden}.CodeMirror-scrollbar-filler{bottom:0;right:0}.CodeMirror-gutter-filler{bottom:0;left:0}.CodeMirror-gutters{left:0;min-height:100%;position:absolute;top:0;z-index:3}.CodeMirror-gutter{display:inline-block;height:100%;margin-bottom:-50px;vertical-align:top;white-space:normal}.CodeMirror-gutter-wrapper{background:none!important;border:none!important;position:absolute;z-index:4}.CodeMirror-gutter-background{bottom:0;position:absolute;top:0;z-index:4}.CodeMirror-gutter-elt{cursor:default;position:absolute;z-index:4}.CodeMirror-gutter-wrapper ::selection{background-color:transparent}.CodeMirror-gutter-wrapper ::-moz-selection{background-color:transparent}.CodeMirror-lines{cursor:text;min-height:1px}.CodeMirror pre.CodeMirror-line,.CodeMirror pre.CodeMirror-line-like{-webkit-tap-highlight-color:transparent;background:transparent;border-radius:0;border-width:0;color:inherit;font-family:inherit;font-size:inherit;font-variant-ligatures:contextual;line-height:inherit;margin:0;overflow:visible;position:relative;white-space:pre;word-wrap:normal;z-index:2}.CodeMirror-wrap pre.CodeMirror-line,.CodeMirror-wrap pre.CodeMirror-line-like{white-space:pre-wrap;word-break:normal;word-wrap:break-word}.CodeMirror-linebackground{bottom:0;left:0;position:absolute;right:0;top:0;z-index:0}.CodeMirror-linewidget{padding:.1px;position:relative;z-index:2}.CodeMirror-rtl pre{direction:rtl}.CodeMirror-code{outline:none}.CodeMirror-gutter,.CodeMirror-gutters,.CodeMirror-linenumber,.CodeMirror-scroll,.CodeMirror-sizer{box-sizing:content-box}.CodeMirror-measure{height:0;overflow:hidden;position:absolute;visibility:hidden;width:100%}.CodeMirror-cursor{pointer-events:none;position:absolute}.CodeMirror-measure pre{position:static}div.CodeMirror-cursors{position:relative;visibility:hidden;z-index:3}.CodeMirror-focused div.CodeMirror-cursors,div.CodeMirror-dragcursors{visibility:visible}.CodeMirror-selected{background:#d9d9d9}.CodeMirror-focused .CodeMirror-selected{background:#d7d4f0}.CodeMirror-crosshair{cursor:crosshair}.CodeMirror-line::selection,.CodeMirror-line>span::selection,.CodeMirror-line>span>span::selection{background:#d7d4f0}.CodeMirror-line::-moz-selection,.CodeMirror-line>span::-moz-selection,.CodeMirror-line>span>span::-moz-selection{background:#d7d4f0}.cm-searching{background-color:#ffa;background-color:rgba(255,255,0,.4)}.cm-force-border{padding-right:.1px}@media print{.CodeMirror div.CodeMirror-cursors{visibility:hidden}}.cm-tab-wrap-hack:after{content:\"\"}span.CodeMirror-selectedtext{background:none}.cm-s-material.CodeMirror{background-color:#263238;color:#eff}.cm-s-material .CodeMirror-gutters{background:#263238;border:none;color:#546e7a}.cm-s-material .CodeMirror-guttermarker,.cm-s-material .CodeMirror-guttermarker-subtle,.cm-s-material .CodeMirror-linenumber{color:#546e7a}.cm-s-material .CodeMirror-cursor{border-left:1px solid #fc0}.cm-s-material.CodeMirror-focused div.CodeMirror-selected,.cm-s-material div.CodeMirror-selected{background:rgba(128,203,196,.2)}.cm-s-material .CodeMirror-line::selection,.cm-s-material .CodeMirror-line>span::selection,.cm-s-material .CodeMirror-line>span>span::selection{background:rgba(128,203,196,.2)}.cm-s-material .CodeMirror-line::-moz-selection,.cm-s-material .CodeMirror-line>span::-moz-selection,.cm-s-material .CodeMirror-line>span>span::-moz-selection{background:rgba(128,203,196,.2)}.cm-s-material .CodeMirror-activeline-background{background:rgba(0,0,0,.5)}.cm-s-material .cm-keyword{color:#c792ea}.cm-s-material .cm-operator{color:#89ddff}.cm-s-material .cm-variable-2{color:#eff}.cm-s-material .cm-type,.cm-s-material .cm-variable-3{color:#f07178}.cm-s-material .cm-builtin{color:#ffcb6b}.cm-s-material .cm-atom{color:#f78c6c}.cm-s-material .cm-number{color:#ff5370}.cm-s-material .cm-def{color:#82aaff}.cm-s-material .cm-string{color:#c3e88d}.cm-s-material .cm-string-2{color:#f07178}.cm-s-material .cm-comment{color:#546e7a}.cm-s-material .cm-variable{color:#f07178}.cm-s-material .cm-tag{color:#ff5370}.cm-s-material .cm-meta{color:#ffcb6b}.cm-s-material .cm-attribute,.cm-s-material .cm-property{color:#c792ea}.cm-s-material .cm-qualifier,.cm-s-material .cm-type,.cm-s-material .cm-variable-3{color:#decb6b}.cm-s-material .cm-error{background-color:#ff5370;color:#fff}.cm-s-material .CodeMirror-matchingbracket{color:#fff!important;text-decoration:underline}.CodeMirror-hints{background:#fff;border:1px solid silver;border-radius:3px;box-shadow:2px 3px 5px rgba(0,0,0,.2);font-family:monospace;font-size:90%;list-style:none;margin:0;max-height:20em;overflow:hidden;overflow-y:auto;padding:2px;position:absolute;z-index:10}.CodeMirror-hint{border-radius:2px;color:#000;cursor:pointer;margin:0;padding:0 4px;white-space:pre}li.CodeMirror-hint-active{background:#08f;color:#fff}"]
            },] }
];
DxcCodeEditorComponent.ctorParameters = () => [
    { type: DxcCodeEditorService },
    { type: HttpClient }
];
DxcCodeEditorComponent.propDecorators = {
    codeEditor: [{ type: ViewChild, args: ['codeeditor', { static: false },] }],
    options: [{ type: Input }],
    content: [{ type: Input }],
    disabled: [{ type: Input }],
    modelRequest: [{ type: Input }],
    isReadonly: [{ type: Input }],
    contentChange: [{ type: Output }]
};
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWNvZGUtZWRpdG9yLmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJDOi9Qcm9qZWN0L0Fzc3VyZUNsYWltc0Rldi9Bc3N1cmVDbGFpbXNEZXYvbmd4LWFzc3VyZWFwcC9oYWxzdGFjay1hbmd1bGFyLW1hc3Rlci9wcm9qZWN0cy9keGMtbmd4LWNkay9zcmMvIiwic291cmNlcyI6WyJsaWIvZHhjLWNvZGUtZWRpdG9yL2R4Yy1jb2RlLWVkaXRvci5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUEsT0FBTyxFQUFFLFVBQVUsRUFBRSxNQUFNLHNCQUFzQixDQUFDO0FBRWxELE9BQU8sRUFBRSxvQkFBb0IsRUFBRSxNQUFNLDJCQUEyQixDQUFDO0FBQ2pFLE9BQU8sRUFBd0IsaUJBQWlCLEVBQUUsTUFBTSxnQkFBZ0IsQ0FBQztBQUN6RSxPQUFPLEVBQUUsU0FBUyxFQUFFLEtBQUssRUFBVSxNQUFNLEVBQUUsU0FBUyxFQUFFLFlBQVksRUFBRSxVQUFVLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFDdEcsT0FBTyxLQUFLLFVBQVUsTUFBTSwyQkFBMkIsQ0FBQztBQXdCeEQsTUFBTSxPQUFPLHNCQUFzQjtJQWFqQyxZQUFvQixpQkFBdUMsRUFBVSxVQUFzQjtRQUF2RSxzQkFBaUIsR0FBakIsaUJBQWlCLENBQXNCO1FBQVUsZUFBVSxHQUFWLFVBQVUsQ0FBWTtRQVJsRixZQUFPLEdBQUcsRUFBRSxDQUFDO1FBQ04sYUFBUSxHQUFHLEtBQUssQ0FBQztRQUV4QixlQUFVLEdBQUcsS0FBSyxDQUFDO1FBQ2xCLGtCQUFhLEdBQUcsSUFBSSxZQUFZLEVBQVUsQ0FBQztRQUU5QyxjQUFTLEdBQWUsR0FBRyxFQUFFLEdBQUcsQ0FBQyxDQUFDO1FBQ2xDLHFCQUFnQixHQUFHLENBQUMsR0FBRyxFQUFFLEVBQUUsR0FBRyxDQUFDLENBQUM7UUFpSHZDLGVBQVUsR0FBRyxHQUFHLEVBQUU7WUFDaEIsSUFBSSxVQUFVLEdBQUcsSUFBSSxDQUFDLE1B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QkFDckQsS0FBSyxFQUFFLElBQUk7cUJBQ1osQ0FBQzs7YUFDSDs7O1lBMUJRLG9CQUFvQjtZQUZwQixVQUFVOzs7eUJBOEJoQixTQUFTLFNBQUMsWUFBWSxFQUFFLEVBQUUsTUFBTSxFQUFFLEtBQUssRUFBRTtzQkFHekMsS0FBSztzQkFDTCxLQUFLO3VCQUNMLEtBQUs7MkJBQ0wsS0FBSzt5QkFDTCxLQUFLOzRCQUNMLE1BQU0iLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBIdHRwQ2xpZW50IH0gZnJvbSAnQGFuZ3VsYXIvY29tbW9uL2h0dHAnO1xyXG5pbXBvcnQgeyBJUmVxdWVzdCB9IGZyb20gJy4vLi4vbW9kZWxzL3N0YXJ0dXAvY29uZmlndXJhdGlvbi5tb2RlbCc7XHJcbmltcG9ydCB7IER4Y0NvZGVFZGl0b3JTZXJ2aWNlIH0gZnJvbSAnLi9keGMtY29kZS1lZGl0b3Iuc2VydmljZSc7XHJcbmltcG9ydCB7IENvbnRyb2xWYWx1ZUFjY2Vzc29yLCBOR19WQUxVRV9BQ0NFU1NPUiB9IGZyb20gJ0Bhbmd1bGFyL2Zvcm1zJztcclxuaW1wb3J0IHsgQ29tcG9uZW50LCBJbnB1dCwgT25Jbml0LCBPdXRwdXQsIFZpZXdDaGlsZCwgRXZlbnRFbWl0dGVyLCBmb3J3YXJkUmVmIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCAqIGFzIENvZGVNaXJyb3IgZnJvbSAnY29kZW1pcnJvci9saWIvY29kZW1pcnJvcic7XHJcblxyXG5pbnRlcmZhY2UgRHhjQ29kZU1pcnJvck9wdGlvbiB7XHJcbiAgbGluZU51bWJlcnM6IGJvb2xlYW47XHJcbiAgbGluZVdyYXBwaW5nOiBib29sZWFuO1xyXG4gIHRoZW1lOiBzdHJpbmc7XHJcbiAgbW9kZTogb2JqZWN0O1xyXG4gIGV4dHJhS2V5czogb2JqZWN0O1xyXG4gIGF1dG9DbG9zZUJyYWNrZXRzOiBib29sZWFuO1xyXG4gIG1hdGNoQnJhY2tldHM6IGJvb2xlYW47XHJcbiAgbGludDogYm9vbGVhbjtcclxuICBkcmFnRHJvcDogYm9vbGVhbjtcclxufVxyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6ICdkeGMtY29kZS1lZGl0b3InLFxyXG4gIHRlbXBsYXRlVXJsOiAnLi9keGMtY29kZS1lZGl0b3IuY29tcG9uZW50Lmh0bWwnLFxyXG4gIHN0eWxlVXJsczogWycuL2R4Yy1jb2RlLWVkaXRvci5jb21wb25lbnQuc2NzcyddLFxyXG4gIHByb3ZpZGVyczogW3tcclxuICAgIHByb3ZpZGU6IE5HX1ZBTFVFX0FDQ0VTU09SLFxyXG4gICAgdXNlRXhpc3Rpbmc6IGZvcndhcmRSZWYoKCkgPT4gRHhjQ29kZUVkaXRvckNvbXBvbmVudCksXHJcbiAgICBtdWx0aTogdHJ1ZVxyXG4gIH1dXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEeGNDb2RlRWRpdG9yQ29tcG9uZW50IGltcGxlbWVudHMgT25Jbml0LCBDb250cm9sVmFsdWVBY2Nlc3NvciB7XHJcbiAgQFZpZXdDaGlsZCgnY29kZWVkaXRvcicsIHsgc3RhdGljOiBmYWxzZSB9KSBwcml2YXRlIGNvZGVFZGl0b3I7XHJcbiAgZWRpdG9yOiBhbnk7XHJcblxyXG4gIEBJbnB1dCgpIG9wdGlvbnM6IGFueTtcclxuICBASW5wdXQoKSBjb250ZW50ID0gJyc7XHJcbiAgQElucHV0KCkgcHVibGljIGRpc2FibGVkID0gZmFsc2U7XHJcbiAgQElucHV0KCkgbW9kZWxSZXF1ZXN0OiBJUmVxdWVzdDtcclxuICBASW5wdXQoKSBpc1JlYWRvbmx5ID0gZmFsc2U7XHJcbiAgQE91dHB1dCgpIGNvbnRlbnRDaGFuZ2UgPSBuZXcgRXZlbnRFbWl0dGVyPHN0cmluZz4oKTtcclxuXHJcbiAgcHVibGljIG9uVG91Y2hlZDogKCkgPT4gdm9pZCA9ICgpID0+IHsgfTtcclxuICBwdWJsaWMgb25DaGFuZ2VSZWdpc3RlciA9ICh2YWwpID0+IHsgfTtcclxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIGNvZGVFZGl0b3JTZXJ2aWNlOiBEeGNDb2RlRWRpdG9yU2VydmljZSwgcHJpdmF0ZSBodHRwQ2xpZW50OiBIdHRwQ2xpZW50KSB7IH1cclxuXHJcbiAgbmdPbkluaXQoKSB7XHJcbiAgICB0aGlzLm9wdGlvbnMgPSB7XHJcbiAgICAgIGxpbmVOdW1iZXJzOiB0cnVlLFxyXG4gICAgICBsaW5lV3JhcHBpbmc6IHRydWUsXHJcbiAgICAgIHJlYWRPbmx5OiB0aGlzLmlzUmVhZG9ubHksXHJcbiAgICAgIHRoZW1lOiAnYmFzZTE2LWxpZ2h0JyxcclxuICAgICAgbW9kZTogeyBuYW1lOiAndGV4dC94LXZiJyB9LFxyXG4gICAgICBoaW50T3B0aW9uczogeyBoaW50OiB0aGlzLnN5bm9ueW1zLmJpbmQodGhpcykgfSxcclxuICAgICAgZXh0cmFLZXlzOiB7XHJcbiAgICAgICAgZ2V0Q2FsbDogdGhpcy5jb2RlRWRpdG9yU2VydmljZSxcclxuICAgICAgICBtb2RlbFJlcXVlc3Q6IHRoaXMubW9kZWxSZXF1ZXN0LFxyXG4gICAgICAgICdUYWInOiAgZnVuY3Rpb24gKG9wdGlvbikge1xyXG4gICAgICAgICAgb3B0aW9uLmRpc3BsYXkuaW5wdXQuYmx1cigpO1xyXG4gICAgICAgIH0sXHJcbiAgICAgICAgJ1NoaWZ0LVRhYic6ICBmdW5jdGlvbiAob3B0aW9uKSB7XHJcbiAgICAgICAgICBvcHRpb24uZGlzcGxheS5pbnB1dC5ibHVyKCk7XHJcbiAgICAgICAgfSxcclxuICAgICAgICAnQ3RybC1TcGFjZSc6ICdhdXRvY29tcGxldGUnLFxyXG4gICAgICAgICdDbWQtRSc6IGZ1bmN0aW9uIChvcHRpb24pIHtcclxuICAgICAgICAgIC8vIG9wdGlvbi5kaXNwbGF5LmlucHV0LmJsdXIoKTtcclxuICAgICAgICB9LFxyXG4gICAgICAgICdDdHJsLUUnOiBmdW5jdGlvbiAob3B0aW9uKSB7XHJcbiAgICAgICAgICAvLyBvcHRpb24uZGlzcGxheS5pbnB1dC5ibHVyKCk7XHJcbiAgICAgICAgfVxyXG4gICAgICB9LFxyXG4gICAgICBhdXRvQ2xvc2VCcmFja2V0czogdHJ1ZSxcclxuICAgICAgbWF0Y2hCcmFja2V0czogdHJ1ZSxcclxuICAgICAgbGludDogdHJ1ZSxcclxuXHJcbiAgICAgIGRyYWdEcm9wOiB0cnVlLFxyXG5cclxuICAgIH07XHJcbiAgfVxyXG5cclxuICBuZ0FmdGVyVmlld0luaXQoKSB7XHJcbiAgICBzZXRUaW1lb3V0KCgpID0+IHtcclxuICAgICAgQ29kZU1pcnJvci5kZWZpbmVFeHRlbnNpb24oXCJhdXRvRm9ybWF0UmFuZ2VcIiwgZnVuY3Rpb24gKGZyb20sIHRvKSB7XHJcbiAgICAgICAgdmFyIGNtID0gdGhpcztcclxuICAgICAgICB2YXIgb3V0ZXIgPSBjbS5nZXRNb2RlKCksIHRleHQgPSBjbS5nZXRSYW5nZShmcm9tLCB0bykuc3BsaXQoXCJcXG5cIik7XHJcbiAgICAgICAgdmFyIHN0YXRlID0gQ29kZU1pcnJvci5jb3B5U3RhdGUob3V0ZXIsIGNtLmdldFRva2VuQXQoZnJvbSkuc3RhdGUpO1xyXG4gICAgICAgIHZhciB0YWJTaXplID0gY20uZ2V0T3B0aW9uKFwidGFiU2l6ZVwiKTtcclxuXHJcbiAgICAgICAgdmFyIG91dCA9IFwiXCIsIGxpbmVzID0gMCwgYXRTb2wgPSBmcm9tLmNoID09IDA7XHJcbiAgICAgICAgZnVuY3Rpb24gbmV3bGluZSgpIHtcclxuICAgICAgICAgIG91dCArPSBcIlxcblwiO1xyXG4gICAgICAgICAgYXRTb2wgPSB0cnVlO1xyXG4gICAgICAgICAgKytsaW5lcztcclxuICAgICAgICB9XHJcblxyXG4gICAgICAgIGZvciAodmFyIGkgPSAwOyBpIDwgdGV4dC5sZW5ndGg7ICsraSkge1xyXG4gICAgICAgICAgdmFyIHN0cmVhbSA9IG5ldyBDb2RlTWlycm9yLlN0cmluZ1N0cmVhbSh0ZXh0W2ldLCB0YWJTaXplKTtcclxuICAgICAgICAgIHdoaWxlICghc3RyZWFtLmVvbCgpKSB7XHJcbiAgICAgICAgICAgIHZhciBpbm5lciA9IENvZGVNaXJyb3IuaW5uZXJNb2RlKG91dGVyLCBzdGF0ZSk7XHJcbiAgICAgICAgICAgIHZhciBzdHlsZSA9IG91dGVyLnRva2VuKHN0cmVhbSwgc3RhdGUpLCBjdXIgPSBzdHJlYW0uY3VycmVudCgpO1xyXG4gICAgICAgICAgICBzdHJlYW0uc3RhcnQgPSBzdHJlYW0ucG9zO1xyXG4gICAgICAgICAgICBpZiAoIWF0U29sIHx8IC9cXFMvLnRlc3QoY3VyKSkge1xyXG4gICAgICAgICAgICAgIG91dCArPSBjdXI7XHJcbiAgICAgICAgICAgICAgYXRTb2wgPSBmYWxzZTtcclxuICAgICAgICAgICAgfVxyXG4gICAgICAgICAgICBpZiAoIWF0U29sICYmIGlubmVyLm1vZGUubmV3bGluZUFmdGVyVG9rZW4gJiZcclxuICAgICAgICAgICAgICBpbm5lci5tb2RlLm5ld2xpbmVBZnRlclRva2VuKHN0eWxlLCBjdXIsIHN0cmVhbS5zdHJpbmcuc2xpY2Uoc3RyZWFtLnBvcykgfHwgdGV4dFtpICsgMV0gfHwgXCJcIiwgaW5uZXIuc3RhdGUpKVxyXG4gICAgICAgICAgICAgIG5ld2xpbmUoKTtcclxuICAgICAgICAgIH1cclxuICAgICAgICAgIGlmICghc3RyZWFtLnBvcyAmJiBvdXRlci5ibGFua0xpbmUpIG91dGVyLmJsYW5rTGluZShzdGF0ZSk7XHJcbiAgICAgICAgICBpZiAoIWF0U29sKSBuZXdsaW5lKCk7XHJcbiAgICAgICAgfVxyXG5cclxuICAgICAgICBjbS5vcGVyYXRpb24oZnVuY3Rpb24gKCkge1xyXG4gICAgICAgICAgY20ucmVwbGFjZVJhbmdlKG91dCwgZnJvbSwgdG8pO1xyXG4gICAgICAgICAgZm9yICh2YXIgY3VyID0gZnJvbS5saW5lICsgMSwgZW5kID0gZnJvbS5saW5lICsgbGluZXM7IGN1ciA8PSBlbmQ7ICsrY3VyKVxyXG4gICAgICAgICAgICBjbS5pbmRlbnRMaW5lKGN1ciwgXCJzbWFydFwiKTtcclxuICAgICAgICB9KTtcclxuICAgICAgfSk7XHJcblxyXG4gICAgICAvLyBBcHBsaWVzIGF1dG9tYXRpYyBtb2RlLWF3YXJlIGluZGVudGF0aW9uIHRvIHRoZSBzcGVjaWZpZWQgcmFuZ2VcclxuICAgICAgQ29kZU1pcnJvci5kZWZpbmVFeHRlbnNpb24oXCJhdXRvSW5kZW50UmFuZ2VcIiwgZnVuY3Rpb24gKGZyb20sIHRvKSB7XHJcbiAgICAgICAgdmFyIGNtSW5zdGFuY2UgPSB0aGlzO1xyXG4gICAgICAgIHRoaXMub3BlcmF0aW9uKGZ1bmN0aW9uICgpIHtcclxuICAgICAgICAgIGZvciAodmFyIGkgPSBmcm9tLmxpbmU7IGkgPD0gdG8ubGluZTsgaSsrKSB7XHJcbiAgICAgICAgICAgIGNtSW5zdGFuY2UuaW5kZW50TGluZShpLCBcInNtYXJ0XCIpO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH0pO1xyXG4gICAgICB9KTtcclxuICAgICAgdGhpcy5lZGl0b3IgPSB0aGlzLmNvZGVFZGl0b3IuY29kZU1pcnJvcjtcclxuXHJcbiAgICAgIGNvbnN0IGRvYyA9IHRoaXMuZWRpdG9yLmdldERvYygpO1xyXG4gICAgICB0aGlzLmVkaXRvci5vbignY2hhbmdlJywgKGVkaXRvcjogQ29kZU1pcnJvci5FZGl0b3IsIGV2ZW50OiBFdmVudCkgPT4ge1xyXG4gICAgICAgIHRoaXMuY29udGVudCA9IGVkaXRvci5nZXREb2MoKS5nZXRWYWx1ZSgpO1xyXG4gICAgICAgIHRoaXMuY29udGVudENoYW5nZS5lbWl0KHRoaXMuY29udGVudCk7XHJcbiAgICAgICAgdGhpcy5vbkNoYW5nZVJlZ2lzdGVyKHRoaXMuY29udGVudCk7XHJcbiAgICAgIH0pO1xyXG4gICAgICB0aGlzLmVkaXRvci5vbignZHJhZ3N0YXJ0JywgKGVkaXRvcjogQ29kZU1pcnJvci5FZGl0b3IsIGV2ZW50OiBFdmVudCkgPT4ge1xyXG4gICAgICAgIGVkaXRvci5nZXREb2MoKS5nZXRWYWx1ZSgpO1xyXG4gICAgICB9KTtcclxuICAgICAgdGhpcy5lZGl0b3Iub24oJ2RyYWdvdmVyJywgKGVkaXRvcjogQ29kZU1pcnJvci5FZGl0b3IsIGV2ZW50OiBFdmVudCkgPT4ge1xyXG4gICAgICB9KTtcclxuICAgICAgdGhpcy5lZGl0b3Iub24oJ2RyYWdlbnRlcicsIChlZGl0b3I6IENvZGVNaXJyb3IuRWRpdG9yLCBldmVudDogRXZlbnQpID0+IHtcclxuICAgICAgfSk7XHJcbiAgICAgIHRoaXMuZWRpdG9yLm9uKCdkcmFnbGVhdmUnLCAoZWRpdG9yOiBDb2RlTWlycm9yLkVkaXRvciwgZXZlbnQ6IEV2ZW50KSA9PiB7XHJcbiAgICAgICAgZWRpdG9yLmdldERvYygpLmdldFZhbHVlKCk7XHJcbiAgICAgIH0pO1xyXG4gICAgICB0aGlzLmVkaXRvci5vbignZHJvcCcsIChlZGl0b3I6IENvZGVNaXJyb3IuRWRpdG9yLCBldmVudDogRXZlbnQpID0+IHtcclxuICAgICAgICBlZGl0b3IuZ2V0RG9jKCkuZ2V0VmFsdWUoKTtcclxuICAgICAgfSk7XHJcbiAgICB9KTtcclxuICB9XHJcblxyXG4gIHNldEVkaXRvckNvbnRlbnQoZXZlbnQpIHtcclxuICAgIHRoaXMuY29udGVudENoYW5nZS5lbWl0KGV2ZW50KTtcclxuICB9XHJcbiAgZm9ybWF0Q29kZSA9ICgpID0+IHtcclxuICAgIHZhciB0b3RhbExpbmVzID0gdGhpcy5lZGl0b3IubGluZUNvdW50KCk7XHJcbiAgICB0aGlzLmVkaXRvci5hdXRvRm9ybWF0UmFuZ2UoeyBsaW5lOiAwLCBjaDogMCB9LCB7IGxpbmU6IHRvdGFsTGluZXMgfSk7XHJcbiAgfVxyXG5cclxuICBzbmlwcGV0ID0gZnVuY3Rpb24gKG9wdGlvbikge1xyXG4gICAgQ29kZU1pcnJvci5zaG93SGludChvcHRpb24sIGZ1bmN0aW9uICgpOiBhbnkge1xyXG4gICAgICBjb25zdCBjdXJzb3IgPSB0aGlzLmVkaXRvci5nZXRDdXJzb3IoKVxyXG4gICAgICBjb25zdCB0b2tlbiA9IHRoaXMuZWRpdG9yLmdldFRva2VuQXQoY3Vyc29yKVxyXG4gICAgICBjb25zdCBzdGFydDogbnVtYmVyID0gdG9rZW4uc3RhcnRcclxuICAgICAgY29uc3QgZW5kOiBudW1iZXIgPSBjdXJzb3IuY2hcclxuICAgICAgY29uc3QgbGluZTogbnVtYmVyID0gY3Vyc29yLmxpbmVcclxuICAgICAgY29uc3QgY3VycmVudFdvcmQ6IHN0cmluZyA9IHRva2VuLnN0cmluZ1xyXG4gICAgfSwgeyBjb21wbGV0ZVNpbmdsZTogZmFsc2UgfSlcclxuICB9XHJcblxyXG5cclxuXHJcbiAgd3JpdGVWYWx1ZSh2YWw6IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5jb250ZW50ID0gdmFsO1xyXG4gIH1cclxuXHJcbiAgcmVnaXN0ZXJPbkNoYW5nZShmbjogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLm9uQ2hhbmdlUmVnaXN0ZXIgPSBmbjtcclxuICB9XHJcblxyXG4gIHJlZ2lzdGVyT25Ub3VjaGVkKGZuOiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMub25Ub3VjaGVkID0gZm47XHJcbiAgfVxyXG5cclxuICBzZXREaXNhYmxlZFN0YXRlKGJvb2x2OiBib29sZWFuKTogdm9pZCB7XHJcbiAgICB0aGlzLmRpc2FibGVkID0gYm9vbHY7XHJcbiAgfVxyXG5cclxuICBzeW5vbnltcyhjbSwgb3B0aW9uKSB7XHJcbiAgICAvLyB2YXIgdm0gPSB0aGlzO1xyXG4gICAgcmV0dXJuIG5ldyBQcm9taXNlKFxyXG4gICAgICBmdW5jdGlvbiAoYWNjZXB0KSB7XHJcblxyXG4gICAgICAgIGNvbnN0IGN1cnNvciA9IGNtLmdldEN1cnNvcigpXHJcbiAgICAgICAgY29uc3QgdG9rZW4gPSBjbS5nZXRUb2tlbkF0KGN1cnNvcilcclxuICAgICAgICBjb25zdCBzdGFydDogbnVtYmVyID0gdG9rZW4uc3RhcnRcclxuICAgICAgICBjb25zdCBlbmQ6IG51bWJlciA9IGN1cnNvci5jaFxyXG4gICAgICAgIGNvbnN0IGxpbmU6IG51bWJlciA9IGN1cnNvci5saW5lXHJcblxyXG4gICAgICAgIGxldCB3b3JkOiBzdHJpbmcgPSB0b2tlbi5zdHJpbmc7XHJcbiAgICAgICAgd29yZCA9IHdvcmQucmVwbGFjZSgnLicsICcnKVxyXG4gICAgICAgIHdvcmQgPSB3b3JkLnRvTG93ZXJDYXNlKCkucmVwbGFjZSgnb2JqJywgJycpO1xyXG4gICAgICAgIGlmKHdvcmQubGVuZ3RoID09IDApe3JldHVybjt9XHJcblxyXG4gICAgICAgIGxldCB1cmwgPSBjbS5vcHRpb25zLmV4dHJhS2V5cy5tb2RlbFJlcXVlc3QudXJsLnJlcGxhY2UoJ3t3b3JkfScsIHdvcmQpO1xyXG4gICAgICAgIGNtLm9wdGlvbnMuZXh0cmFLZXlzLmdldENhbGwuZ2V0RGF0YSh1cmwpLnRvUHJvbWlzZSgpLnRoZW4oXHJcbiAgICAgICAgICAocmVzKSA9PiB7XHJcbiAgICAgICAgICAgIGxldCBhdXRvTGlzdCA9IFtdO1xyXG4gICAgICAgICAgICBpZiAocmVzICYmIHJlcy5sZW5ndGggPiAwKSB7XHJcbiAgICAgICAgICAgICAgYXV0b0xpc3QgPSByZXM7XHJcbiAgICAgICAgICAgIH1cclxuICAgICAgICAgICAgY29uc3QgaVN0YXJ0ID0gc3RhcnQgKyBlbmQ7XHJcbiAgICAgICAgICAgIGNvbnN0IGlFbmQgPSBpU3RhcnQgKzE7XHJcbiAgICAgICAgICAgIHJldHVybiBhY2NlcHQoe1xyXG4gICAgICAgICAgICAgIGxpc3Q6IGF1dG9MaXN0LFxyXG4gICAgICAgICAgICAgIGZyb206IENvZGVNaXJyb3IuUG9zKGxpbmUsIGlTdGFydCksXHJcbiAgICAgICAgICAgICAgdG86IENvZGVNaXJyb3IuUG9zKGxpbmUsIGlFbmQpXHJcbiAgICAgICAgICAgIH0pXHJcbiAgICAgICAgICAgIHJldHVybiBhY2NlcHQobnVsbClcclxuICAgICAgICAgIH0pXHJcbiAgICAgIH1cclxuXHJcbiAgICApXHJcbiAgfVxyXG59XHJcbiJdfQ==