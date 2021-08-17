import {
  List
} from 'immutable';
import {
  IRequest,
  EMethod,
  ResourceRequestService,
  baseResourcePath,
  MessageService
} from '@dxc-technology/halstack-angular';
import {
  Observable
} from 'rxjs';
import {
  FormBuilder,
  FormGroup
} from '@angular/forms';
import {
  Injectable
} from '@angular/core';

const ClaimTypeChangeOptionResourcePageId = "605";

@Injectable()
export class ClaimTypeChangeOptionDataService {
  constructor(private _reqResource: ResourceRequestService, private fb: FormBuilder, private messageService: MessageService, ) {}


  getResource(): Observable < any > {
    const _request: IRequest = {
      url: baseResourcePath.replace('{pageid}', ClaimTypeChangeOptionResourcePageId.toString()),
      methodtype: EMethod.GET
    };
    return this._reqResource.multiLingualResource(_request);
  }

  ClaimTypeChangeOption(): Observable < any > {
    const _request: IRequest = {
      url: 'claimtypechangeoptions',
      methodtype: EMethod.GET
    };
    return this._reqResource.utilityResource(_request);
  }

  getUtilityPath(href: string): string {
    return this._reqResource.createUtiltyPath(href);
  }

  getCodesPath(href: string): string {
    return this._reqResource.createCodePath(href);
  }

}