import { List } from 'immutable';
import { GeneralsystemparameterService } from './../helper.service';
import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input, SimpleChanges, OnChanges } from '@angular/core';
import * as ActiveCode from '../../activationcode/activationcode/activation.interface';

@Component({
  selector: 'app-notes-section',
  templateUrl: './notes-section.component.html',
  styleUrls: ['./notes-section.component.scss']
})
export class NotesSectionComponent implements OnInit, OnChanges {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: { [key: string]: string };
  @Input() onLoad: boolean;

  noteSortOptions: List<any>;
  isVisible = false;
  label = '';
  activateValue = false;
  moduleName = '';

  constructor(private helper: GeneralsystemparameterService) { }

  ngOnInit() {
	 if(this.parentFormGroup.get('allowEditingOfEnhNotesPdfReport').value){
		 this.parentFormGroup.get('enhNotesPDFReportEditingPassword').enable(); 
		 
	 }
     else{
		 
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
        this.label = this.resources.lblUseRuleEngine;
      } else {
        this.isVisible = false;
        this.activateValue = false;
        this.moduleName = '';
      }
    });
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
