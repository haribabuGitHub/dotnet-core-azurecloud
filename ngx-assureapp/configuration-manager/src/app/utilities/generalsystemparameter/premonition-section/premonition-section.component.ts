import { Component, OnInit, Input, OnDestroy } from '@angular/core';
import { GeneralsystemparameterService } from './../helper.service';
import { FormGroup } from '@angular/forms';
import { IRequest, EMethod } from '@dxc-technology/halstack-angular';
import { takeUntil } from 'rxjs/operators';
import { Subject } from 'rxjs';

const resourceRequest: IRequest = {
  url: '/RiskmasterAPI/resources/pages/9122',
  methodtype: EMethod.GET
};

@Component({
  selector: 'app-premonition-section',
  templateUrl: './premonition-section.component.html',
  styleUrls: ['./premonition-section.component.scss']
})
export class PremonitionSectionComponent implements OnInit, OnDestroy {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;
  getUsePremonition: Subject<boolean> = new Subject();

  resourceRequest = resourceRequest;

  constructor(private helper: GeneralsystemparameterService) { }

  ngOnInit() {

    if (this.parentFormGroup.get('usePremonition').value) {
        this.parentFormGroup.get('premonitionAppURL').enable();
        this.parentFormGroup.get('premonitionTPInd').enable();
        this.parentFormGroup.get('useCountyOfOriginforPrem').enable();
       
         }
         else {
       this.parentFormGroup.get('premonitionAppURL').disable();
       this.parentFormGroup.get('premonitionAppURL').setValue('');
       this.parentFormGroup.get('premonitionTPInd').disable();
       this.parentFormGroup.get('premonitionTPInd').setValue('');
       this.parentFormGroup.get('useCountyOfOriginforPrem').disable();
       this.parentFormGroup.get('useCountyOfOriginforPrem').setValue(false);
     }
     
     this.parentFormGroup.get('usePremonition').valueChanges.pipe(takeUntil(this.getUsePremonition)).subscribe((val) => {
      if (val) {
        this.parentFormGroup.get('premonitionAppURL').enable();
        this.parentFormGroup.get('premonitionTPInd').enable();
        this.parentFormGroup.get('useCountyOfOriginforPrem').enable();
       } 
       else {

        this.parentFormGroup.get('premonitionAppURL').disable();
        this.parentFormGroup.get('premonitionTPInd').disable();
        this.parentFormGroup.get('useCountyOfOriginforPrem').disable();
      }
    });
  }
  ngOnDestroy(): void{
    this.getUsePremonition.next();
    this.getUsePremonition.complete();
  }
 }
