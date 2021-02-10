import { HttpClient } from '@angular/common/http';
import { map } from 'rxjs/operators';
import { IRequest } from './../../models/startup/configuration.model';
import { CodeEditorService } from './code-editor.service';
import { ControlValueAccessor, NG_VALUE_ACCESSOR } from '@angular/forms';
import { Component, Input, OnInit, Output, ViewChild, EventEmitter, forwardRef } from '@angular/core';
import * as CodeMirror from 'codemirror/lib/codemirror';


interface CodeMirrorOption {
  lineNumbers: boolean;
  lineWrapping: boolean;
  theme: string;
  mode: object;
  extraKeys: object;
  autoCloseBrackets: boolean;
  matchBrackets: boolean;
  lint: boolean;
  dragDrop: boolean;
}

@Component({
  selector: 'app-code-editor',
  templateUrl: './code-editor.component.html',
  styleUrls: ['./code-editor.component.scss'],
  providers: [{
    provide: NG_VALUE_ACCESSOR,
    useExisting: forwardRef(() => CodeEditorComponent),
    multi: true
  }]
})
export class CodeEditorComponent implements OnInit, ControlValueAccessor {
  @ViewChild('codeeditor', { static: false }) private codeEditor;
  editor: any;

  @Input() options: any;
  @Input() content = '';
  @Input() public disabled = false;
  @Input() modelRequest: IRequest;
  @Output() contentChange = new EventEmitter<string>();

  public onTouched: () => void = () => { };
  public onChangeRegister = (val) => { };
  constructor(private codeEditorService: CodeEditorService, private httpClient: HttpClient) { }

  ngOnInit() {
    this.options = {
      lineNumbers: true,
      lineWrapping: true,
      theme: 'material',
      mode: { name: 'text/x-vb' },
      hintOptions: { hint: this.synonyms.bind(this) },
      extraKeys: {
        getCall: this.codeEditorService,
        modelRequest: this.modelRequest,
        'Ctrl-Space': 'autocomplete',
        'Cmd-E': function (option) {
          // snippet(option)
        },
        'Ctrl-E': function (option) {
          // snippet(option)
        }
      },
      autoCloseBrackets: true,
      matchBrackets: true,
      lint: true,
      // configureMouse: function (cm, repeat, event) {
      //   return { moveOnDrag: false }
      // }
      dragDrop: true,
      //     change: function(instance: any, event: Event){
      // debugger
      //     }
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
          if (!stream.pos && outer.blankLine) outer.blankLine(state);
          if (!atSol) newline();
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

      // debugger;
      // console.log(CodeMirror.Editor.autoFormatRange);

      // debugger;
      const doc = this.editor.getDoc();
      // console.log(doc.autoFormatRange);
      this.editor.on('change', (editor: CodeMirror.Editor, event: Event) => {
        this.content = editor.getDoc().getValue();
        this.contentChange.emit(this.content);
        this.onChangeRegister(this.content);
      });
      this.editor.on('dragstart', (editor: CodeMirror.Editor, event: Event) => {
        editor.getDoc().getValue();
      });
      this.editor.on('dragover', (editor: CodeMirror.Editor, event: Event) => {
        // editor.getDoc().getValue();
      });
      this.editor.on('dragenter', (editor: CodeMirror.Editor, event: Event) => {
        // editor.getDoc().getValue();
      });
      this.editor.on('dragleave', (editor: CodeMirror.Editor, event: Event) => {
        editor.getDoc().getValue();
      });
      this.editor.on('drop', (editor: CodeMirror.Editor, event: Event) => {
        editor.getDoc().getValue();
      });
    });
  }

  setEditorContent(event) {
    this.contentChange.emit(event);
  }
  formatCode = () => {
    var totalLines = this.editor.lineCount();
    this.editor.autoFormatRange({ line: 0, ch: 0 }, { line: totalLines });
  }

  snippet = function (option) {
    CodeMirror.showHint(option, function (): any {
      const cursor = this.editor.getCursor()
      const token = this.editor.getTokenAt(cursor)
      const start: number = token.start
      const end: number = cursor.ch
      const line: number = cursor.line
      const currentWord: string = token.string

      // const list: any[] = snippets.filter(function (item): boolean {
      //   return item.text.indexOf(currentWord) >= 0
      // })

      // return {
      //   list: list.length ? list : snippets,
      //   from: CodeMirror.Pos(line, start),
      //   to: CodeMirror.Pos(line, end)
      // }
    }, { completeSingle: false })
  }



  writeValue(val: any): void {
    this.content = val;
  }

  registerOnChange(fn: any): void {
    this.onChangeRegister = fn;
  }

  registerOnTouched(fn: any): void {
    this.onTouched = fn;
  }

  setDisabledState(boolv: boolean): void {
    this.disabled = boolv;
  }

  synonyms(cm, option) {
    // var vm = this;
    return new Promise(
      function (accept) {

        // var cursor = cm.getCursor()
        // line = cm.getLine(cursor.line)
        // var start = cursor.ch, end = cursor.ch
        const cursor = cm.getCursor()
        const token = cm.getTokenAt(cursor)
        const start: number = token.start
        const end: number = cursor.ch
        const line: number = cursor.line

        // while (start && /\w/.test(line.charAt(start - 1))) --start
        // while (end < line.length && /\w/.test(line.charAt(end))) ++end
        // var word = line.slice(start, end).toLowerCase()
        const word: string = token.string

        // for (var i = 0; i < comp.length; i++) if (comp[i].indexOf(word) != -1)
        let url = cm.options.extraKeys.modelRequest.url.replace('{word}', word.replace('.', ''));
        cm.options.extraKeys.getCall.getData(url).toPromise().then(
          (res) => {
            debugger;
            let autoList = [];
            if (res && res.length > 0) {
              autoList = res;
            }
            return accept({
              list: autoList,
              from: CodeMirror.Pos(line, start),
              to: CodeMirror.Pos(line, end)
            })
            return accept(null)
          })

        //   setTimeout(function() {

        // }, 1000)
      }

    )
  }

  // getCall = () =>{

  //   return this.codeEditorService.getData(this.modelRequest)
  //     .pipe(
  //       map((response: any) => response._embedded['models'].filter(option => {
  //         return {
  //           list:  snippets,
  //           from: CodeMirror.Pos(line, start),
  //           to: CodeMirror.Pos(line, end)
  //         }
  //       }))
  //     );
  // }

}


// function snippet(option) {
//   CodeMirror.showHint(option, function (): any {
//     // setTimeout(() => {
//     const cursor = option.getCursor()
//     const token = option.getTokenAt(cursor)
//     const start: number = token.start
//     const end: number = cursor.ch
//     const line: number = cursor.line
//     const currentWord: string = token.string

//     const list: any[] = snippets.filter(function (item): boolean {
//       return item.text.indexOf(currentWord) >= 0
//     });
//     return {
//       list: snippets,
//       from: CodeMirror.Pos(line, start),
//       to: CodeMirror.Pos(line, end)
//     }

//     // })

//   });

//   // return new Promise(function (accept) {
//   //   setTimeout(function () {
//   //     var cursor = option.getCursor(), line = option.getLine(cursor.line)
//   //     var start = cursor.ch, end = cursor.ch
//   //     while (start && /\w/.test(line.charAt(start - 1))) --start
//   //     while (end < line.length && /\w/.test(line.charAt(end))) ++end
//   //     var word = line.slice(start, end).toLowerCase()
//   //     for (var i = 0; i < comp.length; i++) if (comp[i].indexOf(word) != -1)
//   //       return accept({
//   //         list: comp[i],
//   //         from: CodeMirror.Pos(cursor.line, start),
//   //         to: CodeMirror.Pos(cursor.line, end)
//   //       })
//   //     return accept(null)
//   //   }, 100)
//   // })
// }


