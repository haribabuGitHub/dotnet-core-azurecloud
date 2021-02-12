import { CategoryItem } from './script-editor-helper';
import { FormGroup, FormBuilder } from '@angular/forms';
import { ScriptEditor } from './script-editor.component';
import { List } from 'immutable';
import { Observable, BehaviorSubject, AsyncSubject } from 'rxjs';
import {
  ResourceRequestService, EMethod, scriptEditorRoute, scriptServiceRoute, scriptModelsRoute, scriptEditorTemplateRoute,
  IRequest
} from 'dxc-claims-lib';
import { Injectable } from '@angular/core';
import { METHODS } from 'http';
import { HttpParams } from '@angular/common/http';
export interface ScriptType {
  id: number;
  label: string;
  name: string;
  iconName?: string;
}

export interface CategoryItem {
  name: Category;
  label: string;
  iconName: string;
  type: number
}

export interface ScriptEditorModelDetail extends CategoryItem {
  description: string,
  syntax: string
}

export interface ScriptModelDetail {
  name: string,
  type: string
}

export enum Category {
  general = 'general',
  data = 'data',
  lookup = 'data',
  supplemental = 'supplemental',
  global = 'global',
  debug = 'debug',
  property = 'property'
}

@Injectable()
export class ScriptEditorHelper {
  editorForm: FormGroup;
  private modelList: BehaviorSubject<[]>;
  constructor(private resource: ResourceRequestService, private fb: FormBuilder) {
    this.modelList = new BehaviorSubject<[]>([]);
  }

  createFormBuilder = (): FormGroup => {
    return this.editorForm = this.fb.group({
      scriptText: '',
      author: '',
      createdOn: '',
      modifiedBy: '',
      modifiedOn: '',
      errors: [],
      name: '',
      scriptId: -1,
      type: -1
    });
  }

  createToolBarOptions = (options, toolBarOptions: List<any>): List<any> => {
    if (options && options.links) {
      options.links.forEach(element => {
        if (element && element.rel && element.rel.toLowerCase() === 'save'
          && element.method == 'POST') {
            toolBarOptions = toolBarOptions.push(element);
        }
      });
    }
    return toolBarOptions;
  }
  getSectionList = (): List<ScriptType> => {
    return List([
      { id: -1, name: 'create', label: 'Create Script', iconName: 'add' },
      { id: 1, name: 'validation', label: 'Validation', iconName: 'integration_instructions' },
      { id: 2, name: 'calculation', label: 'Calculation', iconName: 'calculate' },
      { id: 3, name: 'initialization', label: 'Initialization', iconName: 'settings_input_svideo' },
      { id: 4, name: 'beforesave', label: 'Before Save', iconName: 'turned_in' },
      { id: 5, name: 'aftersave', label: 'After Save', iconName: 'turned_in_not' },
      { id: 6, name: 'beforedelete', label: 'Before Delete', iconName: 'delete_outline' }
    ]);
  }

  getScriptModels = (): Observable<any> => {
    const request: IRequest = {
      url: scriptModelsRoute.base,
      methodtype: EMethod.GET
    };
    return this.resource.utilityResource(request);
  }

  setModel$(list: []) {
    this.modelList.next(list);
  }

  get model$(): Observable<[]> {
    return this.modelList.asObservable();
  }

  getScriptList = (): Observable<any> => {
    const request: IRequest = {
      url: scriptEditorRoute.base,
      methodtype: EMethod.GET
    };
    return this.resource.utilityResource(request);
  }

  getScriptTemplates = (): Observable<any> => {
    const request: IRequest = {
      url: scriptEditorTemplateRoute.base,
      methodtype: EMethod.GET
    };
    return this.resource.utilityResource(request);
  }

  getScript = (scriptId, scriptType: number, scriptModel: string): Observable<ScriptEditor> => {
    const request: IRequest = {
      url: scriptEditorRoute.base + '/' + scriptId,
      params: new HttpParams().set('type', scriptType.toString())
        .set('model', scriptModel),
      methodtype: EMethod.GET
    };
    return this.resource.utilityResource(request);
  }

  getScriptHelp = (categoryItem: CategoryItem): Observable<ScriptEditor> => {
    const request: IRequest = {
      url: scriptModelsRoute.base + '/helps/' + categoryItem.type,
      methodtype: EMethod.GET
    };
    return this.resource.utilityResource(request);
  }

  getModelProperty = (tableName: string): Observable<any> => {
    const request: IRequest = {
      url: scriptModelsRoute.base + '/discover/' + tableName,
      methodtype: EMethod.GET
    };
    return this.resource.utilityResource(request);
  }

  getScriptHelpList = (): Observable<ScriptEditor> => {
    const request: IRequest = {
      url: scriptModelsRoute.base + '/helps',
      methodtype: EMethod.GET
    };
    return this.resource.utilityResource(request);
  }

  // getScriptCategory = (): Observable<any> => {
  //   const request: IRequest = {
  //     url: scriptServiceRoute.base,
  //     methodtype: EMethod.GET
  //   };
  //   return this.resource.utilityResource(request);
  // }

  saveScript = (scriptEditor: ScriptEditor, action) => {
    let request: IRequest = {
      url: scriptEditorRoute.base,
      methodtype: EMethod.POST,
      body: scriptEditor
    };
    if (action && action.href && action.href !== '') {
      request.url = action.href;
      request.methodtype = EMethod[action.method as string];
    }

    return this.resource.utilityResource(request);
  }
}
