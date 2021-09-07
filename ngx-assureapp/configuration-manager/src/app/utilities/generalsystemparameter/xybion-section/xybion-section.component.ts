import { IRequest, EMethod, Mode, GridMode, ELookupType } from '@dxc-technology/halstack-angular';
import { GeneralsystemparameterService } from './../helper.service';
import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input, SimpleChanges, OnChanges, ViewChild, OnDestroy } from '@angular/core';
import { HttpParams } from '@angular/common/http';
import { DxcActivationCode } from '@dxc-technology/halstack-angular';

import { DxcLabelComponent } from '@dxc-technology/halstack-angular';
import { takeUntil } from 'rxjs/operators';
import { Subject } from 'rxjs';

const gridRequest: IRequest = {
  url: '/RiskmasterAPI/codes/list',
  methodtype: EMethod.POST,
  params: new HttpParams()
    .set('gridId', 'codelookuptext1')
    .set('start', '0')
    .set('view', 'user'),
};

const resourceRequest: IRequest = {
  url: '/RiskmasterAPI/resources/pages/9122',
  methodtype: EMethod.GET
};

@Component({
  selector: 'app-xybion-section',
  templateUrl: './xybion-section.component.html',
  styleUrls: ['./xybion-section.component.scss']
})
export class XybionSectionComponent implements OnInit, OnChanges, OnDestroy {
  @ViewChild('lbl_xybionMBREnable', {static: true}) xybionMBREnable: DxcLabelComponent;
  @ViewChild('lbl_useXybionDocumentSystem', {static: true}) useXybionDocumentSystem: DxcLabelComponent;
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;

  lookupMode = Mode;
  GridModeValues = GridMode;
  lookupType = ELookupType;
  canvasDocumentModelRequest = gridRequest;
  resourceRequest = resourceRequest;
  xybionBankOptions: any
  isVisible = false;
  label = '';
  activateValue = false;
  moduleName = '';
  noteText = '';
  getXybionMBREnable: Subject<boolean> = new Subject();

  constructor(private helper: GeneralsystemparameterService) { }

  ngOnInit() {

    if (this.parentFormGroup.get('xybionMBREnable').value) {

      // this.parentFormGroup.get('enableSingleuser').enable();
      this.parentFormGroup.get('xybionMBRBankAccXyb').enable();
      this.parentFormGroup.get('xybionMBRUserName').enable();
      this.parentFormGroup.get('xybionMBRPassword').enable();
      this.parentFormGroup.get('xybionMBRURL').enable();
      this.parentFormGroup.get('xybionMBRDownloadStatus').enable();
      this.parentFormGroup.get('xybionMBRUploadStatus').enable();
      this.parentFormGroup.get('xybionTPIName').enable();
      //this.parentFormGroup.get('xybionDocumentBaseUrl').enable();

      //this.parentFormGroup.get('xybionDocumentUserName').enable();
      // this.parentFormGroup.get('xybionDocumentPassword').enable();
      // this.parentFormGroup.get('xybionDocumentQuery').enable();
      // this.parentFormGroup.get('xybionDocumentRootFolder').enable();
      // this.parentFormGroup.get('xybionThirdPartIdentifier').enable();

    }
    else {
      this.parentFormGroup.get('xybionMBRBankAccXyb').disable();
      this.parentFormGroup.get('xybionMBRUserName').disable();
      this.parentFormGroup.get('xybionMBRPassword').disable();
      this.parentFormGroup.get('xybionMBRURL').disable();
      this.parentFormGroup.get('xybionMBRDownloadStatus').disable();
      this.parentFormGroup.get('xybionMBRUploadStatus').disable();
      this.parentFormGroup.get('xybionTPIName').disable();
      // this.parentFormGroup.get('xybionDocumentBaseUrl').disable();

      // this.parentFormGroup.get('xybionDocumentUserName').disable();
      // this.parentFormGroup.get('xybionDocumentPassword').disable();
      // this.parentFormGroup.get('xybionDocumentQuery').disable();
      // this.parentFormGroup.get('xybionDocumentRootFolder').disable();
      // this.parentFormGroup.get('xybionThirdPartIdentifier').disable();




    }


    if (this.parentFormGroup.get('useXybionDocumentSystem').value) {


      this.parentFormGroup.get('xybionDocumentBaseUrl').enable();
      this.parentFormGroup.get('xybioncommonUser').enable();
      this.parentFormGroup.get('xybionSSORedirect').enable();
      //this.parentFormGroup.get('xybionDocumentUserName').enable();
     // this.parentFormGroup.get('xybionDocumentPassword').enable();
      this.parentFormGroup.get('xybionDocumentQuery').enable();
      this.parentFormGroup.get('xybionDocumentRootFolder').enable();
      this.parentFormGroup.get('xybionThirdPartIdentifier').enable();



    }

    else {

      this.parentFormGroup.get('xybionDocumentBaseUrl').disable();
      this.parentFormGroup.get('xybioncommonUser').disable();
      this.parentFormGroup.get('xybionSSORedirect').disable();
      this.parentFormGroup.get('xybionDocumentBaseUrl').setValue('');
      this.parentFormGroup.get('xybioncommonUser').setValue(false);
      this.parentFormGroup.get('xybionSSORedirect').setValue(false);
      //this.parentFormGroup.get('xybionDocumentUserName').disable();
      //this.parentFormGroup.get('xybionDocumentPassword').disable();
      this.parentFormGroup.get('xybionDocumentQuery').disable();
      this.parentFormGroup.get('xybionDocumentRootFolder').disable();
      this.parentFormGroup.get('xybionThirdPartIdentifier').disable();
      this.parentFormGroup.get('xybionDocumentQuery').setValue('');
      this.parentFormGroup.get('xybionDocumentRootFolder').setValue('');
      this.parentFormGroup.get('xybionThirdPartIdentifier').setValue('');

    }

    if (this.parentFormGroup.get('xybioncommonUser').value) {

    this.parentFormGroup.get('xybionDocumentUserName').enable();
    this.parentFormGroup.get('xybionDocumentPassword').enable();
    }
    else {

      this.parentFormGroup.get('xybionDocumentUserName').disable();
      this.parentFormGroup.get('xybionDocumentPassword').disable();
      if(this.parentFormGroup.get('useXybionDocumentSystem').value)
      {
      this.parentFormGroup.get('xybionDocumentUserName').setValue('');
      this.parentFormGroup.get('xybionDocumentPassword').setValue('');
      }
    }
    this.parentFormGroup.get('xybionMBREnable').valueChanges.pipe(takeUntil(this.getXybionMBREnable)).subscribe((val) => {
      if (val) {
        this.xybionMBREnable.infoShow();
        this.noteText = this.resources.msgxybionactivation.description;
        this.isVisible = true;
        this.activateValue = true;
        this.moduleName = 'xybionMBREnable';
        this.label = this.resources.lblXybionMBREnable.description;
        this.parentFormGroup.get('xybionMBRBankAccXyb').enable();
        this.parentFormGroup.get('xybionMBRUserName').enable();
        this.parentFormGroup.get('xybionMBRPassword').enable();
        this.parentFormGroup.get('xybionMBRURL').enable();
        this.parentFormGroup.get('xybionMBRDownloadStatus').enable();
        this.parentFormGroup.get('xybionMBRUploadStatus').enable();
        this.parentFormGroup.get('xybionTPIName').enable();
        // this.parentFormGroup.get('xybionDocumentBaseUrl').enable();

        // this.parentFormGroup.get('xybionDocumentUserName').enable();
        //this.parentFormGroup.get('xybionDocumentPassword').enable();
        //this.parentFormGroup.get('xybionDocumentQuery').enable();
        // this.parentFormGroup.get('xybionDocumentRootFolder').enable();
        // this.parentFormGroup.get('xybionThirdPartIdentifier').enable();



      } else {
        this.xybionMBREnable.infoHide();
        this.isVisible = false;
        this.activateValue = false;
        this.moduleName = '';

        this.parentFormGroup.get('xybionMBRBankAccXyb').disable();
        this.parentFormGroup.get('xybionMBRUserName').disable();
        this.parentFormGroup.get('xybionMBRPassword').disable();
        this.parentFormGroup.get('xybionMBRURL').disable();
        this.parentFormGroup.get('xybionMBRDownloadStatus').disable();
        this.parentFormGroup.get('xybionMBRUploadStatus').disable();
        this.parentFormGroup.get('xybionTPIName').disable();
        //this.parentFormGroup.get('xybionDocumentBaseUrl').disable();

        //this.parentFormGroup.get('xybionDocumentUserName').disable();
        // this.parentFormGroup.get('xybionDocumentPassword').disable();
        // this.parentFormGroup.get('xybionDocumentQuery').disable();
        // this.parentFormGroup.get('xybionDocumentRootFolder').disable();
        // this.parentFormGroup.get('xybionThirdPartIdentifier').disable();

      }
    });

    this.parentFormGroup.get('useXybionDocumentSystem').valueChanges.subscribe((val) => {
      if (val) {
        this.useXybionDocumentSystem.infoShow();
        this.noteText = this.resources.msgxybiondocumentactivation.description;
        this.isVisible = true;
        this.activateValue = true;
        this.moduleName = 'useXybionDocumentSystem';
        this.label = this.resources.lblUseXybionDocInf.description;
        this.parentFormGroup.get('xybionDocumentBaseUrl').enable();

        this.parentFormGroup.get('xybioncommonUser').enable();
        this.parentFormGroup.get('xybionSSORedirect').enable();
        //this.parentFormGroup.get('xybionDocumentUserName').enable();
        //this.parentFormGroup.get('xybionDocumentPassword').enable();
        this.parentFormGroup.get('xybionDocumentQuery').enable();
        this.parentFormGroup.get('xybionDocumentRootFolder').enable();
        this.parentFormGroup.get('xybionThirdPartIdentifier').enable();

      } else {
        this.useXybionDocumentSystem.infoHide();
        this.isVisible = false;
        this.activateValue = false;
        this.moduleName = '';
        this.parentFormGroup.get('xybionDocumentBaseUrl').disable();
        this.parentFormGroup.get('xybioncommonUser').disable();
        this.parentFormGroup.get('xybionSSORedirect').disable();
        //this.parentFormGroup.get('xybionDocumentUserName').disable();
        //this.parentFormGroup.get('xybionDocumentPassword').disable();
        this.parentFormGroup.get('xybionDocumentQuery').disable();
        this.parentFormGroup.get('xybionDocumentRootFolder').disable();
        this.parentFormGroup.get('xybionThirdPartIdentifier').disable();
      }
    });
    this.parentFormGroup.get('xybioncommonUser').valueChanges.subscribe((val) => {
      if (val) {
        this.parentFormGroup.get('xybionDocumentUserName').enable();
        this.parentFormGroup.get('xybionDocumentPassword').enable();
       }
       else {

        this.parentFormGroup.get('xybionDocumentUserName').disable();
        this.parentFormGroup.get('xybionDocumentPassword').disable();

      }
    });
  }
ngOnDestroy(): void{
  this.getXybionMBREnable.next();
  this.getXybionMBREnable.complete();
}

  closeClick = (val: { [key: string]: string }) => {
    const moduleActiveCodeName = this.moduleName + DxcActivationCode;
    if (val.isValidCode) {
      this.parentFormGroup.get(this.moduleName).setValue(true);
      this.parentFormGroup.get(moduleActiveCodeName).setValue(val.activationCode);
    } else {
      this.parentFormGroup.get(this.moduleName).setValue(false);
      this.parentFormGroup.get(moduleActiveCodeName).setValue('');
    }
    this.moduleName = '';
    this.label = '';
    this.activateValue = false;
    this.isVisible = false;
  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
      this.xybionBankOptions = this.helper.bankAccountOption;
    }
  }
}
