import { Component, OnInit, Input } from '@angular/core';
import { GeneralsystemparameterService } from './../helper.service';
import { FormGroup } from '@angular/forms';
import { IRequest, EMethod } from 'dxc-claims-lib';

const resourceRequest: IRequest = {
  url: '/RiskmasterAPI/resources/pages/9122',
  methodtype: EMethod.GET
};

@Component({
  selector: 'app-premonition-section',
  templateUrl: './premonition-section.component.html',
  styleUrls: ['./premonition-section.component.scss']
})
export class PremonitionSectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;

  resourceRequest = resourceRequest;

  constructor(private helper: GeneralsystemparameterService) { }

  ngOnInit() {

    if (this.parentFormGroup.get('usePremonition').value) {
        this.parentFormGroup.get('premonitionAppURL').enable();
        this.parentFormGroup.get('premonitionTPInd').enable();
        this.parentFormGroup.get('useCountyOfOriginforPrem').enable();
        this.parentFormGroup.get('openPremonitionInNewWindow').enable();
       
         }
         else {
       this.parentFormGroup.get('premonitionAppURL').disable();
       this.parentFormGroup.get('premonitionAppURL').setValue('');
       this.parentFormGroup.get('premonitionTPInd').disable();
       this.parentFormGroup.get('premonitionTPInd').setValue('');
       this.parentFormGroup.get('useCountyOfOriginforPrem').disable();
       this.parentFormGroup.get('useCountyOfOriginforPrem').setValue(false);
       this.parentFormGroup.get('openPremonitionInNewWindow').disable();
       this.parentFormGroup.get('openPremonitionInNewWindow').setValue(false);

     }
     
     this.parentFormGroup.get('usePremonition').valueChanges.subscribe((val) => {
      if (val) {
        this.parentFormGroup.get('premonitionAppURL').enable();
        this.parentFormGroup.get('premonitionTPInd').enable();
        this.parentFormGroup.get('useCountyOfOriginforPrem').enable();
        this.parentFormGroup.get('openPremonitionInNewWindow').enable();

       } 
       else {

        this.parentFormGroup.get('premonitionAppURL').disable();
        this.parentFormGroup.get('premonitionTPInd').disable();
        this.parentFormGroup.get('useCountyOfOriginforPrem').disable();
        this.parentFormGroup.get('openPremonitionInNewWindow').disable();

      }
    });
  }
  
 }
