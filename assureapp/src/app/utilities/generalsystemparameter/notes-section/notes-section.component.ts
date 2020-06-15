import { List } from 'immutable';
import { GeneralsystemparameterService } from './../helper.service';
import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input, SimpleChanges, OnChanges } from '@angular/core';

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

  constructor(private helper: GeneralsystemparameterService) { }

  ngOnInit() {
    this.parentFormGroup.get('allowEditingOfEnhNotesPdfReport').valueChanges.subscribe((val) => {
      if (val !== undefined && val) {
        this.parentFormGroup.get('enhNotesPDFReportEditingPassword').enable();
      } else {
        this.parentFormGroup.get('enhNotesPDFReportEditingPassword').setValue(false);
        this.parentFormGroup.get('enhNotesPDFReportEditingPassword').disable();
      }
    });
  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
      this.noteSortOptions = this.helper.notesOptions;

    }
  }

}
