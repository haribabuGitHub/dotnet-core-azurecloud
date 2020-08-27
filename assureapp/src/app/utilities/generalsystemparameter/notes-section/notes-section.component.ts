import { IRequest, EMethod, Mode, GridMode, ELookupType, baseCodesPath } from 'assureclaims-common';
import { List } from 'immutable';
import { GeneralsystemparameterService } from './../helper.service';
import { FormGroup } from '@angular/forms';
import { HttpParams } from '@angular/common/http';
import { Component, OnInit, Input, SimpleChanges, OnChanges } from '@angular/core';
import * as ActiveCode from '../../activationcode/activationcode/activation.interface';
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
export class NotesSectionComponent implements OnInit, OnChanges {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: { [key: string]: string };
  @Input() onLoad: boolean;
  lookupMode = Mode;
  GridModeValues = GridMode;
  lookupType = ELookupType;
  noteTypeRequest = NoteTypeRequest;
  resourceRequest = resourceRequest;
  gridStateRequest = gridStateRequest;
  noteSortOptions: List<any>;
  isVisible = false;
  label = '';
  activateValue = false;
  moduleName = '';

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


    this.parentFormGroup.get('allowEditingOfEnhNotesPdfReport').valueChanges.subscribe((val) => {
      if (val !== undefined && val) {
        this.parentFormGroup.get('enhNotesPDFReportEditingPassword').enable();
      } else {
        this.parentFormGroup.get('enhNotesPDFReportEditingPassword').setValue(false);
        this.parentFormGroup.get('enhNotesPDFReportEditingPassword').disable();
      }
    });

    this.parentFormGroup.get('useProgressNotesUsingOutlook').valueChanges.subscribe((val) => {
      if (val) {
        this.isVisible = true;
        this.activateValue = true;
        this.moduleName = 'useProgressNotesUsingOutlook';
        this.label = this.resources.lblEnhancdNoteUsingOutlk;
        this.parentFormGroup.get('noteTypeForMail').enable();
      } else {
        this.isVisible = false;
        this.activateValue = false;
        this.moduleName = '';
        this.parentFormGroup.get('noteTypeForMail').disable();
      }
    });
  }

  onChange = (name, value) => {

    if (value !== '') {
      value = parseInt(value);
    }
    if (name === 'enhNoteTime') {
      if (value == '') {
        this.parentFormGroup.get(name).setValue(0.00);

      }
      else if (value > 1000 || value < 0) {
        this.parentFormGroup.get(name).setValue(0.00);
        this.parentFormGroup.get('txtDaysnHours').setValue(0.00);

      }
      else {

        this.parentFormGroup.get(name).setValue(Math.round(value * 100) / 100);
        //this.parentFormGroup.get('txtDaysnHours').setValue(value + 'hours');
      }

      //this.CalculateEnhNotesTime();
      this.helper.CalculateEnhNotesTime(this.parentFormGroup);

    }

    if (name == 'enhancedNotesThreshold') {

      if (value === '' || value < 1) {
        this.parentFormGroup.get(name).setValue(1);
      }

      else if (value > 2147483647) {

        this.parentFormGroup.get(name).setValue(2147483647);
      }
      else {

        this.parentFormGroup.get(name).setValue(value);
      }
    }


  }

  CalculateEnhNotesTime() {
    let daysduration = '';
    if (this.parentFormGroup.get('enhNoteTime').value != null && this.parentFormGroup.get('txtDaysnHours').value != null) {

      if (this.parentFormGroup.get('enhNoteTime').value >= 24) {
        let noOfDays = Math.floor(this.parentFormGroup.get('enhNoteTime').value / 24);
        let noOfHours = Math.floor(this.parentFormGroup.get('enhNoteTime').value % 24);

        let daysduration = noOfDays + " day" + (noOfDays > 1 ? "s" : " ") + (noOfHours > 0 ? (" " + noOfHours + " hour" + (noOfHours > 1 ? "s" : " ")) : " ");
        this.parentFormGroup.get('txtDaysnHours').setValue(daysduration);

      }
      else {
        let daysduration = this.parentFormGroup.get('enhNoteTime').value + " hour" + (this.parentFormGroup.get('enhNoteTime').value > 1 ? "s" : " ");
        this.parentFormGroup.get('txtDaysnHours').setValue(daysduration);
      }


    }




  }


  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
      this.noteSortOptions = this.helper.notesOptions;

    }
  }

  closeClick = (val: { [key: string]: string }) => {
    const moduleActiveCodeName = this.moduleName + ActiveCode.ActivationCode;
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
