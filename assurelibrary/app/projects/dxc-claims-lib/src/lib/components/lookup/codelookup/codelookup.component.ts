import { EAction } from './../../../models/startup/configuration.model';
import { Component, ElementRef, ViewChild, OnInit, Input, Output, EventEmitter, forwardRef, OnDestroy } from '@angular/core';
import { IRequest, EMethod } from '../../../models/startup/configuration.model';
import { HttpParams } from '@angular/common/http';
import { ELookupType, Mode, GridMode } from '../../../models/lookup/lookup';
import { ICodes } from '../../../models/lookup/lookup.model';
import { BaselookupComponent } from '../baselookup/baselookup.component';
import { BaseComponent } from '../../basecomponent';
import { ControlValueAccessor, NG_VALUE_ACCESSOR } from '@angular/forms';



@Component({
  selector: 'dxc-claims-code-lookup',
  templateUrl: './codelookup.component.html',
  styleUrls: ['./codelookup.component.scss'],
  providers: [{
    provide: NG_VALUE_ACCESSOR,
    useExisting: forwardRef(() => CodeLookupComponent),
    multi: true
  }]
})
export class CodeLookupComponent extends BaseComponent implements
  ControlValueAccessor, OnInit, OnDestroy {
  resultValue: ICodes | Array<ICodes>;
  @ViewChild('appFoo', { static: false }) appFoo: BaselookupComponent<ICodes | Array<ICodes>>;

  @Input('id') id: string;
  @Input('lookuptype') lookupType: ELookupType = ELookupType.SINGLE;
  @Input('mode') mode: Mode = Mode.SELECT;
  @Input('gridmode') gridMode: GridMode = GridMode.MODAl;
  @Input('label') label: string;
  @Input('removeiconarialabel') removeiconarialabel: string;
  @Input('key') key: string;
  @Input('isrequired') required: boolean;
  @Input('sourcerequest') codeRequest: IRequest;
  @Input('gridstaterequest') gridStateRequest: IRequest;
  @Input('resourcerequest') resourceRequest: IRequest;
  @Input('disabled') disabled: false;

  @Output()
  resultChange: EventEmitter<ICodes | Array<ICodes>> = new EventEmitter<ICodes | Array<ICodes>>();

  @Input()
  get result() {
    return this.resultValue;
  }


  set result(val) {
    this.resultValue = val;
    this.resultChange.emit(this.resultValue);
    // this.registerOnChangeFn(this.resultValue);
  }

  isPanelOpen: boolean = false;


  registerOnChangeFn = (val) => { this.result = val; };
  registerOnTouchFn = () => { };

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

  ngOnInit() {
  }

  displayFn = (code: ICodes) => {
    if (code && (code.shortCode || code.desc)) {
      return code.shortCode + ' ' + code.desc;
    } else {
      return '';
    }
  }

  writeValue(val: any): void {
    this.resultValue = val;
  }
  ngOnDestroy() {
    this.codeRequest = null;
  }
  registerOnChange(fn: any): void {
    this.registerOnChangeFn = fn;
  }

  registerOnTouched(fn: any): void {
    this.registerOnTouchFn = fn;
  }

  setDisabledState(boolV): void {
    this.disabled = boolV;
  }

  lookupEvent = (action: EAction) => {
    switch (action) {
      case EAction.ADD:
        this.registerOnChangeFn(this.result);
        break;
      case EAction.REMOVE:
        this.registerOnChangeFn(this.result);
        break;
      case EAction.NOSELECTEDROW:
        this.isPanelOpen = !this.isPanelOpen;
        setTimeout(() => { this.isPanelOpen = false; })
        break;
      default:
        break;
    }
  }

}
