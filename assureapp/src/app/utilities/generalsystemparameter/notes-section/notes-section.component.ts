import { List } from 'immutable';
import { GeneralsystemparameterService } from './../helper.service';
import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input } from '@angular/core';

@Component({
  selector: 'app-notes-section',
  templateUrl: './notes-section.component.html',
  styleUrls: ['./notes-section.component.scss']
})
export class NotesSectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  noteSortOptions: List<any>;

  constructor(private helper: GeneralsystemparameterService) { }

  ngOnInit() {
    this.noteSortOptions = this.helper.getNotesOptions();
    this.parentFormGroup.get('allowEditingOfEnhNotesPdfReport').valueChanges.subscribe((val) => {
      if (val !== undefined && val) {
        this.parentFormGroup.get('enhNotesPDFReportEditingPassword').enable();
      } else {
        this.parentFormGroup.get('enhNotesPDFReportEditingPassword').setValue(false);
        this.parentFormGroup.get('enhNotesPDFReportEditingPassword').disable();
      }
    });
  }

}
