import { CategoryItem } from './script-editor-helper';
import { FormGroup, FormBuilder } from '@angular/forms';
import { ScriptEditor } from './script-editor.component';
import { List, } from 'immutable';
import { Observable, BehaviorSubject, AsyncSubject } from 'rxjs';
import {
  ResourceRequestService, EMethod, scriptEditorRoute, scriptServiceRoute, scriptModelsRoute, scriptEditorTemplateRoute,
  IRequest,
  baseResourcePath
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

const toolbarList: List<any> = List<any>([{ rel: 'back', title: 'Back', hidden: true }]);

@Injectable()
export class ScriptEditorHelper {
  editorForm: FormGroup;
  private allowUpdate = false;
  scriptListResources: { [key: string]: { description: string, type: string } } = {};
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

  createToolBarOptions = (options, toolBarOptions: List<any>, resources: { [key: string]: { description: string, type: string } }): List<any> => {
    this.allowUpdate = false;
    toolBarOptions = List([{ rel: 'back', title: 'Back', hidden: true }]);
    if (options && options.links) {
      options.links.forEach(element => {
        if (element && element.rel && element.rel.toLowerCase() === 'save'
          && element.method == 'POST') {
          this.allowUpdate = true;
          element.rel = 'CREATE';
          if(resources && resources.add){
            element.title = resources.add.description;
          }

          toolBarOptions = toolBarOptions.push(element);
        }
      });
    }
    return toolBarOptions;
  }

  isUpdateAllowed = () => {
    return this.allowUpdate;
  }

  setResource = (resources: { [key: string]: { description: string, type: string } }) => {
    this.scriptListResources = resources;
  }

  getSectionList = (): List<ScriptType> => {
    return List([
      { id: -1, name: 'create', label: this.scriptListResources.createscript.description, iconName: 'add' },
      { id: 1, name: 'validation', label: this.scriptListResources.validation.description, iconName: 'integration_instructions' },
      { id: 2, name: 'calculation', label: this.scriptListResources.calculation.description, iconName: 'calculate' },
      { id: 3, name: 'initialization', label: this.scriptListResources.initialization.description, iconName: 'settings_input_svideo' },
      { id: 4, name: 'beforesave', label: this.scriptListResources.beforesave.description, iconName: 'turned_in' },
      { id: 5, name: 'aftersave', label: this.scriptListResources.aftersave.description, iconName: 'turned_in_not' },
      { id: 6, name: 'beforedelete', label: this.scriptListResources.beforedelete.description, iconName: 'delete_outline' }
    ]);
  }

  getSectionListHelp = (): List<ScriptType> => {
    return List([
      { id: -1, name: 'create', label: this.scriptListResources.createscript.description, iconName: 'add' },
      { id: 1, name: 'validation', label: this.scriptListResources.validation.description, iconName: 'integration_instructions' },
      { id: 3, name: 'initialization', label: this.scriptListResources.initialization.description, iconName: 'settings_input_svideo' },
      { id: 4, name: 'beforesave', label: this.scriptListResources.beforesave.description, iconName: 'turned_in' },
      { id: 5, name: 'aftersave', label: this.scriptListResources.aftersave.description, iconName: 'turned_in_not' },
      { id: 6, name: 'beforedelete', label: this.scriptListResources.beforedelete.description, iconName: 'delete_outline' }
    ]);
  }

  getPageResource = (pageId: number):
    Observable<{
      _embedded: {
        pageResources:
        { [key: string]: { description: string, type: string } }
      }
    }> => {
    const _request: IRequest = {
      url: baseResourcePath.replace('{pageid}', pageId.toString()),
      methodtype: EMethod.GET
    }
    return this.resource.multiLingualResource(_request)
  }

  getScriptModels = (): Observable<any> => {
    const request: IRequest = {
      url: scriptModelsRoute.base,
      methodtype: EMethod.GET
    };
    return this.resource.utilityResource(request);
  }

  deleteScript = (script: ScriptEditor): Observable<any> => {
    const request: IRequest = {
      url: scriptEditorRoute.base + '/' + script.scriptId,
      methodtype: EMethod.DELETE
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
      url: scriptModelsRoute.base + '/' + categoryItem.type + '/helps',
      methodtype: EMethod.GET
    };
    return this.resource.utilityResource(request);
  }

  getModelProperty = (tableName: string): Observable<any> => {
    const request: IRequest = {
      url: scriptModelsRoute.base + '/' + tableName + '/discover/',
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

  createDiscoverAutoSearch(): string {
    const href = scriptModelsRoute.base + '/{word}/discover/search';
    return this.resource.createUtiltyPath(href);
  }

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
