import { IRequest, EMethod, Mode, GridMode, ELookupType, baseCodesPath } from '@dxc-technology/halstack-angular';
import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input, ViewChild, OnDestroy } from '@angular/core';
import { HttpParams } from '@angular/common/http';
import { GeneralsystemparameterService } from '../helper.service';
import { List } from 'immutable';
import { DxcLabelComponent } from '@dxc-technology/halstack-angular';
import { pipe, Subject, Subscription } from 'rxjs';
import { takeUntil } from 'rxjs/operators';


const resourceRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

@Component({
  selector: 'app-digital360-section',
  templateUrl: './digital360-section.component.html',
  styleUrls: ['./digital360-section.component.scss']
})
export class Digital360SectionComponent implements OnInit, OnDestroy {
  @ViewChild('lbl_useDigital360', {static: true}) useDigital360: DxcLabelComponent;
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  allowMultipleSelection = true;
  lookupMode = Mode;
  GridModeValues = GridMode;
  lookupType = ELookupType;
  resourceRequest = resourceRequest;
  orghResource: IRequest;
  getGlobal: Subject<boolean> = new Subject();

  constructor(private helper: GeneralsystemparameterService) {

  }

  ngOnInit() {

    if (this.parentFormGroup.get('useDigital360').value) {

      this.parentFormGroup.get('digital360Url').enable();
      //this.parentFormGroup.get('digital360OrganizationId').enable();
      this.parentFormGroup.get('digital360Token').enable();
      this.parentFormGroup.get('open360GlobalNetInSepWindow').enable();
    }
    else {

      this.parentFormGroup.get('digital360Url').disable();
      this.parentFormGroup.get('digital360Token').disable();
       this.parentFormGroup.get('open360GlobalNetInSepWindow').disable();
       this.parentFormGroup.get('open360GlobalNetInSepWindow').setValue(false);
    }

   this.parentFormGroup.get('useDigital360').valueChanges.pipe(takeUntil(this.getGlobal)).subscribe((val) => {
      if (val) {
        this.useDigital360.infoShow();
        this.parentFormGroup.get('digital360Url').enable();
        this.parentFormGroup.get('digital360Token').enable();
        this.parentFormGroup.get('open360GlobalNetInSepWindow').enable();
      } else {
        this.useDigital360.infoHide();
        this.parentFormGroup.get('digital360Url').disable();
        this.parentFormGroup.get('digital360Token').disable();
        this.parentFormGroup.get('open360GlobalNetInSepWindow').disable();
      }
    });
  }
  ngOnDestroy(): void {
    this.getGlobal.next();
    this.getGlobal.complete();
    
    
  }

}
