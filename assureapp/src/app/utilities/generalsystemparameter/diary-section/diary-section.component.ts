import { GeneralsystemparameterService } from './../helper.service';
import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input } from '@angular/core';

@Component({
  selector: 'app-diary-section',
  templateUrl: './diary-section.component.html',
  styleUrls: ['./diary-section.component.scss']
})
export class DiarySectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  orghLevel: any;

  constructor(private helper: GeneralsystemparameterService) { }

  ngOnInit() {
    this.orghLevel = this.helper.getOrghLevelOptions();
    this.parentFormGroup.get('currentDateForDiaries').valueChanges.subscribe((val) => {
      if (val !== undefined && val) {
        this.parentFormGroup.get('notifyAssignerOfCompletion').enable();
      } else {
        this.parentFormGroup.get('notifyAssignerOfCompletion').setValue(false);
        this.parentFormGroup.get('notifyAssignerOfCompletion').disable();
      }
    });
  }

}
