import { Component, ElementRef, ViewChild, OnInit, Input, Output, EventEmitter } from '@angular/core';
import { IRequest, EMethod } from '../../../models/startup/configuration.model';
import { HttpParams } from '@angular/common/http';
import { ELookupType, Mode, GridMode } from '../../../models/lookup/lookup';
import { ICodes } from '../../../models/lookup/lookup.model';
import { BaselookupComponent } from '../baselookup/baselookup.component';
import { BaseComponent } from '../../basecomponent';



@Component({
  selector: 'assureclaims-common-code-lookup',
  templateUrl: './codelookup.component.html',
  styleUrls: ['./codelookup.component.scss']
})
export class CodeLookupComponent extends BaseComponent {
  resultValue: ICodes | Array<ICodes>;
  @ViewChild('appFoo', { static: false }) appFoo: BaselookupComponent<ICodes | Array<ICodes>>;

  @Input('id') id: string;
  @Input('lookuptype') lookupType: ELookupType = ELookupType.SINGLE;
  @Input('mode') mode: Mode = Mode.SELECT;
  @Input('gridmode') gridMode: GridMode = GridMode.MODAl;
  @Input('label') label: string;
  @Input('key') key: string;
  @Input('isrequired') required: boolean;
  @Input('sourcerequest') codeRequest: IRequest;
  @Input('resourcerequest') resourceRequest: IRequest;
  @Output()
  resultChange: EventEmitter<ICodes | Array<ICodes>> = new EventEmitter<ICodes | Array<ICodes>>();

  @Input()
  get result() {
    return this.resultValue;
  }

  set result(val) {
    this.resultValue = val;
    this.resultChange.emit(this.resultValue);
  }


  constructor() {
    super();
    console.log('this.type', this.lookupType);
    // setTimeout(() => {
    //   this.result = {
    //     id: 22,
    //     shortCode: 'new',
    //     desc: 'New Code'
    //   };
    // }, 20000);
  }

  ngOnChange() {

  }

  displayFn = (code: ICodes) => {
    if (code.shortCode || code.desc) {
      return code.shortCode + ' ' + code.desc;
    } else {
      return '';
    }
  }

}
