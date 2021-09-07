import { IRequest, EMethod, Mode, GridMode, ELookupType, baseCodesPath } from '@dxc-technology/halstack-angular';
import { List } from 'immutable';
import { GeneralsystemparameterService } from './../helper.service';
import { FormGroup } from '@angular/forms';
import { HttpParams } from '@angular/common/http';
import { Component, OnInit, Input, SimpleChanges, OnChanges, ViewChild, OnDestroy } from '@angular/core';
import { DxcActivationCode } from '@dxc-technology/halstack-angular';

import { DxcLabelComponent } from '@dxc-technology/halstack-angular';
import { takeUntil } from 'rxjs/operators';
import { Subject } from 'rxjs';
const NoteTypeRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET

};

const resourceRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

const gridStateRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET
};


@Component({
  selector: 'app-notes-section',
  templateUrl: './notes-section.component.html',
  styleUrls: ['./notes-section.component.scss']
})
export class NotesSectionComponent implements OnInit, OnChanges, OnDestroy {
  @ViewChild('lbl_allowEditingOfEnhNotesPdfReport', {static: true}) allowEditingOfEnhNotesPdfReport: DxcLabelComponent;
  @ViewChild('lbl_useProgressNotesUsingOutlook', {static: true}) useProgressNotesUsingOutlook: DxcLabelComponent;
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;
  lookupMode = Mode;
  GridModeValues = GridMode;
  lookupType = ELookupType;
  noteTypeRequest = NoteTypeRequest;
  resourceRequest = resourceRequest;
  gridStateRequest = gridStateRequest;
  noteSortOptions: List<any>;
  enhancedNotesThresholdOption: List<any>;
  isVisible = false;
  label = '';
  activateValue = false;
  moduleName = '';
  getAllowEditing: Subject<boolean> = new Subject();

  constructor(private helper: GeneralsystemparameterService) {
    let url = '';

    url = this.helper.getCodesPath(baseCodesPath.replace('{codetable}', 'NOTE_TYPE_CODE'));
    this.noteTypeRequest.url = url;

    url = '';
    url = this.helper.getResourcePath(this.helper.ResourceRequestURL.replace('{pageid}', '9112'));
    this.resourceRequest.url = url;

    url = '';
    url = this.helper.getResourcePath(this.helper.BaseGridStateURL.replace('{gridid}', 'codelookuptextnew'));
    this.gridStateRequest.url = url;

  }

  ngOnInit() {


    if (this.parentFormGroup.get('useProgressNotesUsingOutlook').value) {
      this.parentFormGroup.get('noteTypeForMail').enable();

    }
    else {

      this.parentFormGroup.get('noteTypeForMail').disable();
    }



    if (this.parentFormGroup.get('allowEditingOfEnhNotesPdfReport').value) {
      this.parentFormGroup.get('enhNotesPDFReportEditingPassword').enable();

    }
    else {

      this.parentFormGroup.get('enhNotesPDFReportEditingPassword').setValue(false);
      this.parentFormGroup.get('enhNotesPDFReportEditingPassword').disable();
    }


    this.parentFormGroup.get('allowEditingOfEnhNotesPdfReport').valueChanges.pipe(takeUntil(this.getAllowEditing)).subscribe((val) => {
      if (val !== undefined && val) {
        this.allowEditingOfEnhNotesPdfReport.infoShow();
        this.parentFormGroup.get('enhNotesPDFReportEditingPassword').enable();
      } else {
        this.allowEditingOfEnhNotesPdfReport.infoHide();
        this.parentFormGroup.get('enhNotesPDFReportEditingPassword').setValue(false);
        this.parentFormGroup.get('enhNotesPDFReportEditingPassword').disable();
      }
    });

    this.parentFormGroup.get('useProgressNotesUsingOutlook').valueChanges.subscribe((val) => {
      if (val) {
        this.useProgressNotesUsingOutlook.infoShow();
        this.isVisible = true;
        this.activateValue = true;
        this.moduleName = 'useProgressNotesUsingOutlook';
        this.label = this.resources.lblEnhancdNoteUsingOutlk.description;
        this.parentFormGroup.get('noteTypeForMail').enable();
      } else {
        this.useProgressNotesUsingOutlook.infoHide();
        this.isVisible = false;
        this.activateValue = false;
        this.moduleName = '';
        this.parentFormGroup.get('noteTypeForMail').disable();
      }
    });

    this.enhancedNotesThresholdOption = this.helper.EnhancedNotesThresholdOption;
  }

  onChange = (name, value) => {


    if (name === 'enhNoteTime') {
	if (value !== '') {
     value =  parseFloat(value).toFixed(2);
    }
    if (value === '' || value > 1000 || value <= 0) {
    this.parentFormGroup.get(name).setValue(0);
    }
    else
	{
    this.parentFormGroup.get(name).setValue(Math.round(value * 100) / 100);
    }

	this.helper.CalculateEnhNotesTime(this.parentFormGroup);

    }

    if (name == 'enhancedNotesThreshold') {
		if (value !== '') {
        value =  parseInt(value);
    }

      if (value === '' || value <= 0) {
        this.parentFormGroup.get(name).setValue(0);
	  }

      else if (value > 2147483647) {

        this.parentFormGroup.get(name).setValue(2147483647);
      }
      else {

        this.parentFormGroup.get(name).setValue(value);
      }
    }


  }
ngOnDestroy(): void{
  this.getAllowEditing.next();
  this.getAllowEditing.complete();
}
  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
      this.noteSortOptions = this.helper.notesOptions;
      this.enhancedNotesThresholdOption = this.helper.EnhancedNotesThresholdOption;

    }
    else
    {
      this.enhancedNotesThresholdOption = this.helper.EnhancedNotesThresholdOption;
    }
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

}
