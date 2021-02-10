import { Router, ActivatedRoute } from '@angular/router';
import { delay } from 'rxjs/operators';
import { ResizeService, scriptEditorRoute, ConfirmationDialogService, ConfigurationsetupService } from 'dxc-claims-lib';
import { FormGroup, FormBuilder } from '@angular/forms';
import { ScriptEditorHelper } from './script-editor-helper';
import { Component, OnInit } from '@angular/core';
import { fromJS, List } from 'immutable';
import { AsyncSubject } from 'rxjs';
import { ViewportScroller } from '@angular/common';
export interface ScriptEditor {
  scriptId: number;
  type: number;
  name: string;
  scriptText: string;
  author: string;
  createdOn: string;
  modifiedBy: string;
  modifiedOn: string;
}

declare var $: any;
export interface Model {
  label: string;
  value: string;
}
export interface ScriptType {
  id: number;
  label: string;
  name: string;
  iconname?: string;
}
@Component({
  selector: 'app-script-editor',
  templateUrl: './script-editor.component.html',
  styleUrls: ['./script-editor.component.scss']
})
export class ScriptEditorComponent implements OnInit {
  currentSelectionSection: any;
  models: List<any> = List<[]>();
  scripts: List<ScriptEditor> = List<ScriptEditor>();
  scriptEditor: ScriptEditor = {
    scriptId: -1, type: -1, name: '',
    scriptText: '', author: '', modifiedBy: '', createdOn: '', modifiedOn: ''
  };
  scriptEditorForm: FormGroup;
  searchTerm = '';
  currentScriptType: ScriptType;
  private modelList: AsyncSubject<[]>;
  size;
  scriptTypeTab = false;
  modelsTab = false;
  scriptsTab = true;
  validationCount = 0;
  calcCount = 0;
  initializationCount = 0;
  preSaveCount = 0;
  postSaveCount = 0;
  preDeleteCount = 0;
  searchConfig = { separateWordSearch: false, exclude: ['mat-icon'] };
  toolbarList: Array<any> = [{ rel: 'UNDO', title: 'Back', hidden: true },
  { rel: 'CREATE', title: 'Create', hidden: false }];
  hideSection = false;
  sectionList = List<any>();

  constructor(private fb: FormBuilder, private router: Router,
    private route: ActivatedRoute,
    private viewportScroller: ViewportScroller,
    private config: ConfigurationsetupService,
    private confirmationDialogService: ConfirmationDialogService,
    private helper: ScriptEditorHelper, private resizeSvc: ResizeService) {
    this.scriptEditorForm = this.fb.group({});
    this.modelList = new AsyncSubject<[]>();
    this.resizeSvc.onResize$
      .pipe(delay(0))
      .subscribe(x => {
        this.size = x;
        if (x >= 2) {
          this.hideSection = false;
        } else {
          this.hideSection = true;
        }
      });
  }

  ngOnInit() {
    this.sectionList = this.helper.getSectionList().filter((x) => x.id != -1);

    this.helper.getScriptModels().subscribe((response: any) => {
      this.models = response._embedded.models;
      this.helper.setModel$(<[]>response._embedded.models);
    });

    this.helper.getScriptList().subscribe((response) => {
      this.scripts = response;
      this.validationCount = this.scriptCount(1, response);
      this.calcCount = this.scriptCount(2, response);
      this.initializationCount = this.scriptCount(3, response);
      this.preSaveCount = this.scriptCount(4, response);
      this.postSaveCount = this.scriptCount(5, response);
      this.preDeleteCount = this.scriptCount(6, response);
    });
  }

  selectedSection = (item: ScriptType) => {
    // this.viewportScroller.scrollToAnchor('beforedelete');
    // window.scrollTo(0, 0)
// debugger;
//     var aTag = $("a[name='"+ item.name +"']");
//     $('html,body').animate({scrollBottom: aTag.offset().top},'slow');

    let index = this.toolbarList.findIndex((value) => value.rel.toLowerCase() == 'undo');
    this.toolbarList[index].visible = true;
    this.scriptEditor.type = -1;
    this.scriptTypeTab = false;
    this.scriptsTab = true;
    this.modelsTab = false;

  }

  modelTypeSelection = (item) => {
    let script = this.scripts.filter((x: any) => x.type === this.currentScriptType.id
    && x.name === item.value);
    let scriptJS = fromJS(script);
    if (scriptJS && scriptJS.count() > 0) {
      const options = {
        title: 'Confirmation',
        message: `There is an already script exist for ` + item.label + ` And ` +
          this.currentScriptType.label +
          `. Do you want to open existing script.`,
        cancelText: this.config.configservice.Resource.cancelButtonText,
        confirmText: this.config.configservice.Resource.okayButtonText,
        dialogwidth: '60vw'
      };
      this.confirmationDialogService.confirm(options);
      this.confirmationDialogService.confirmed().subscribe((response) => {
        if (response) {
          this.navigateToUpdate(script[0]);
        }
      })
    } else {
      this.navigateToCreate(item);
    }

  }

  scriptTypeSelection = (item: ScriptType) => {
    this.currentScriptType = item;
    let index = this.toolbarList.findIndex((x) => x.rel.toLowerCase() == 'undo');
    this.toolbarList[index].hidden = false;
    this.scriptEditor.type = item.id;
    this.scriptTypeTab = false;
    this.modelsTab = true;
    this.scriptsTab = false;
  }

  submit = (action) => {
    switch (action.rel) {
      case 'undo':
      case 'UNDO':
        this.backToScript();
        break;
      case 'create':
      case 'CREATE':
        this.scriptEditor.type = -1;
        this.scriptTypeTab = true;
        this.scriptsTab = false;
        this.modelsTab = false;
        break;
      default:
        break;
    }
  };

  searchClick = (value) => {
    this.searchTerm = value;
  }


  scriptSelection = (script: ScriptEditor) => {
    this.navigateToUpdate(script);
  }

  changedisplay = () => {
    this.hideSection = !this.hideSection;
  }

  private navigateToCreate = (item) => {
    this.router.navigate(['../script/-1'], {
      relativeTo: this.route, queryParams:
      {
        model: item.value, type:
          this.scriptEditor.type,
      }
    });
  }

  private navigateToUpdate = (script: ScriptEditor) => {
    const url = '../script/' + script.scriptId;
    this.router.navigate([url], {
      relativeTo: this.route, queryParams:
      {
        model: script.name, type:
          script.type,
      }
    });
  }


  private backToScript = () => {
    let index = this.toolbarList.findIndex((x) => x.rel.toLowerCase() == 'undo');
    this.toolbarList[index].hidden = true;
    this.currentScriptType = <ScriptType>({});
    this.scriptEditor.type = -1;
    this.scriptTypeTab = true;
    this.modelsTab = false;
    this.scriptsTab = false;
  }

  private scriptCount = (type, list) => {
    if (list && list.length > 0) {
      return list.filter((x) => x.type === type).length;
    } else {
      return 0;
    }
  }
}
