import { LocalStorageService } from 'angular-2-local-storage';
import { IRequest } from './../../../../../dxc-claims-lib/lib/models/startup/configuration.model.d';
import { ConfigurationsetupService, EMethod, ConfirmationDialogService } from 'dxc-claims-lib';
import { MessageService } from './../../../message.service';
import { ScriptEditor, ScriptType } from './../script-editor.component';
import { FormGroup, FormBuilder } from '@angular/forms';
import { fromJS, List } from 'immutable';
import { CategoryItem, ScriptEditorHelper, ScriptEditorModelDetail, ScriptModelDetail } from './../script-editor-helper';
import { ActivatedRoute, Router } from '@angular/router';
import { Component, OnInit, ViewChild } from '@angular/core';
import { take } from 'rxjs/operators';
import { DomSanitizer } from '@angular/platform-browser';
declare var $: any;
interface Template {
  templateId: number;
  templateName: string;
  templateDescription: string;
  template: string;
  scriptType: string;
  scriptTitle: string;
  formName: string;
}

@Component({
  selector: 'app-editor',
  templateUrl: './editor.component.html',
  styleUrls: ['./editor.component.scss']
})
export class EditorComponent implements OnInit {
  @ViewChild('editor', { static: false }) editorRef;
  toolbarList: Array<any>;
  sectionList = List<any>();
  sectionHelpList = List<any>();
  searchValue = '';
  userName = '';
  // allowSearch = false;
  public modelRequest: IRequest = {
    url: '',
    methodtype: EMethod.GET
  }
  scriptEditor: ScriptEditor = {
    scriptId: -1, type: -1, name: '',
    scriptText: '', author: '', modifiedBy: '', createdOn: '', modifiedOn: ''
  };
  scriptEditorHelp: List<any> = List<any>();
  models = [];
  scriptType: number;
  isCloseVisible = true;
  scriptModel: string;
  currentModel: ScriptType = <ScriptType>{};
  resources: { [key: string]: { description: string, type: string } } = {};
  scriptId: number;
  scriptTemplates = List<Template>();
  scriptTypeTemplates = List<Template>();
  template: Template;
  templateSection: any;
  helpTemplates: List<ScriptEditorModelDetail>;
  helpModelTemplates: List<ScriptModelDetail>;
  isTemplateExpanded = false;
  isUpdateAllowed = false;
  isHelpExpanded = false;
  modelsV = [{ label: 'ee', value: 2 }];
  editorForm: FormGroup;
  categoryItems: Array<CategoryItem> = [];
  currentHelpSection: CategoryItem = {} as CategoryItem;
  dataFormat = '';
  constructor(private fb: FormBuilder, private route: ActivatedRoute,
    private config: ConfigurationsetupService,
    private router: Router,
    private confirmationDialogService: ConfirmationDialogService,
    private _localStorageService: LocalStorageService,
    private sanitizer: DomSanitizer,
    private messageService: MessageService, private helper: ScriptEditorHelper) {
    this.userName = this._localStorageService.get('userName');
    this.editorForm = this.helper.createFormBuilder();

    this.scriptId = this.route.snapshot.params.scriptid;
    this.helper.getPageResource(289).subscribe((response) => {
      this.resources = response._embedded.pageResources;
      this.toolbarList = [{ rel: 'SAVE', title: this.resources.tltsave.description, hidden: !this.isUpdateAllowed },
      { rel: 'back', title: this.resources.tltback.description }];
    });
    this.route.queryParams.subscribe(params => {
      this.scriptModel = params.model;
      this.scriptType = parseInt(params.type);
      this.loadScript();
    });
  }

  ngOnInit() {
    this.dataFormat = this.config.configservice.Settings.userlocal["dateFormat"]
    this.modelRequest.url = this.helper.createDiscoverAutoSearch();
    this.sectionList = this.helper.getSectionList().filter((x) => x.id != -1);
    this.sectionHelpList = this.helper.getSectionListHelp().filter((x) => x.id != -1);
    
    this.toolbarList = [{ rel: 'SAVE', title: 'Save', hidden: !this.isUpdateAllowed },
    { rel: 'back', title: 'Back' }];
    this.isUpdateAllowed = this.helper.isUpdateAllowed();
    this.helper.getScriptTemplates().subscribe((response) => {
      this.scriptTemplates = response._embedded.list;
    });
    this.helper.model$.pipe(take(1)).subscribe((model) => { this.models = model });

    this.currentModel = this.helper.getSectionList().filter((x) => { return x.id === this.scriptType }).first();

    // // this.helper.getScriptCategory().subscribe((response: any) => {
    // //   this.categoryItems = response;
    // // })

  }
  scriptTemplateSelection = (template) => {
    this.template = template;
  }
  helpTemplateSelection = (template) => {
    this.helpTemplates = template;
  }

  formatCode = () => {
    this.editorRef.formatCode();
    this.editorForm.markAsPristine();
  }

  expandTemplate = (templateSection: ScriptType) => {
    let isDirty = this.editorForm.dirty;
    this.editorRef.formatCode();
    this.scriptTypeTemplates = fromJS(this.scriptTemplates.filter((x) => parseInt(x.scriptType) == templateSection.id));
    if (this.scriptTypeTemplates && this.scriptTypeTemplates.count() > 0) {
      this.isTemplateExpanded = true;
    } else {
      this.messageService.Error('No template exist.');
      this.isTemplateExpanded = false;
    }
    if (!isDirty) {
      this.editorForm.markAsPristine();
      this.editorForm.markAsUntouched();
    }
  }

  expandHelpSection = (helpSection: CategoryItem) => {
    this.isHelpExpanded = true;
    this.helpTemplates = List<ScriptEditorModelDetail>();
    this.helpModelTemplates = List<ScriptModelDetail>();
    this.currentHelpSection = helpSection;
    if (helpSection.type == 7) {
      this.helper.getModelProperty(this.scriptModel).subscribe((response: any) => {
        this.helpModelTemplates = fromJS(response._embedded.property);
      })
    } else {
      this.helper.getScriptHelp(helpSection).subscribe((response: any) => {
        this.helpTemplates = fromJS(response._embedded.helps);
      })
    }
  }


  closeTemplateDialog = () => {
    this.isTemplateExpanded = false;
  }

  closeHelpTemplateDialog = () => {
    this.isHelpExpanded = false;
  }

  copyText = (event) => {
    copyStrFunction(event);
  }

  modelChange = (event: string | number) => {
    if (event === 0) {
      this.helpModelTemplates = List<ScriptModelDetail>();
      return;
    }
    this.helper.getModelProperty(event.toString()).subscribe((response: any) => {
      this.helpModelTemplates = fromJS(response._embedded.property);
    })
  }

  submit = (action) => {
    switch (action.rel) {
      case 'save':
      case 'SAVE':
        this.saveScript(action);
        break;
      case 'back':
      case 'BACK':
        this.backToScript();
        break;
      default:
        break;
    }

  }

  private loadScript = () => {
    this.helper.getScript(this.scriptId, this.scriptType, this.scriptModel).subscribe((response) => {
      this.scriptEditor = response;
      if (this.scriptEditor.author === '' || this.scriptEditor.author === null) {
        this.scriptEditor.author = this.userName;
      }
      this.editorForm.patchValue(this.scriptEditor);
      setTimeout(() => {
        this.formatCode()
      }, 1000);
    });

    this.helper.getScriptHelpList().subscribe((response: any) => {
      if (response._embedded.helps) {
        response._embedded.helps.forEach(element => {
          switch (element.name) {
            case 'lookup':
              element.label = this.resources.lookup ? this.resources.lookup.description : element.label;
              break;
            case 'db':
              element.label = this.resources.db ? this.resources.db.description : element.label;
              break;
            case 'general':
              element.label = this.resources.general ? this.resources.general.description : element.label;
              break;
            case 'globalstroage':
              element.label = this.resources.globalstroage ? this.resources.globalstroage.description : element.label;
              break;
            case 'debug':
              element.label = this.resources.debug ? this.resources.debug.description : element.label;
              break;
            case 'property':
              element.label = this.resources.property ? this.resources.property.description : element.label;
              break;
            case 'supplemental':
              element.label = this.resources.supplemental ? this.resources.supplemental.description : element.label;
              break;
            default:
              break;
          }
        });
      }
      this.categoryItems = response._embedded.helps;
    });
  }

  private backToScript = () => {
    if (this.editorForm.dirty) {
      const options = {
        title: this.config.configservice.Resource.confirmation,
        message: this.config.configservice.Resource.cancelChanges,
        cancelText: this.config.configservice.Resource.cancelButtonText,
        confirmText: this.config.configservice.Resource.confirmTitle
      };

      this.confirmationDialogService.confirm(options);
      this.confirmationDialogService.confirmed().subscribe(confirmed => {
        if (confirmed) {
          const url = '../../../scripteditor';
          this.router.navigate([url], {
            relativeTo: this.route,
            skipLocationChange: true
          });
        }
      });
    } else {
      const url = '../../../scripteditor';
      this.router.navigate([url], {
        relativeTo: this.route,
        skipLocationChange: true
      });
    }
  }

  private saveScript = (action) => {
    let isformValid = true;
    if (this.editorForm.dirty) {
      if (this.editorForm.invalid) {
        Object.keys(this.editorForm.controls).forEach((key) => {
          if (this.editorForm.controls[key].status !== 'VALID' &&
            this.editorForm.controls[key].errors != null) {
            if (this.editorForm.controls[key].errors.required) {
              isformValid = false;
            }
          }
        });

        if (!isformValid) {
          this.messageService.Error(this.config.configservice.Resource.mandatoryFieldValidationUX);
          return false;
        }
      }

      if (!isformValid) {
        return false;
      }

      const setting = this.editorForm.getRawValue();
      this.helper.saveScript(setting, action).subscribe((response) => {
        let isErrorFound = false;
        if (response.errors) {
          response.errors.forEach(error => {
            if (error.type == 2) {
              isErrorFound = true;
            }
          });
          if (!isErrorFound) {
            this.editorForm.patchValue(response);
            this.editorForm.markAsPristine();
            this.editorForm.markAsUntouched();
            this.messageService.Success(this.resources.saveSuccessMsg.description);
          }
        }
      });

    }
  }
}

function copyStrFunction(copyStr) {
  var $temp = $("<textarea>");
  $("body").append($temp);
  $temp.val(copyStr).select();
  document.execCommand("copy");
  $temp.remove();
}
