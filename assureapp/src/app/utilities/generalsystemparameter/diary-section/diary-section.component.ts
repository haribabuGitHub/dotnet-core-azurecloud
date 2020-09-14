import { GeneralsystemparameterService } from './../helper.service';
import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input, SimpleChanges, OnChanges } from '@angular/core';

@Component({
  selector: 'app-diary-section',
  templateUrl: './diary-section.component.html',
  styleUrls: ['./diary-section.component.scss']
})
export class DiarySectionComponent implements OnInit, OnChanges {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: { [key: string]: string };
  @Input() onLoad: boolean;
  orghLevel: any;

  constructor(private helper: GeneralsystemparameterService) { }

  ngOnInit() {

    if (this.parentFormGroup.get('currentDateForDiaries').value) {
      this.parentFormGroup.get('notifyAssignerOfCompletion').enable();

    }

    else {
      this.parentFormGroup.get('notifyAssignerOfCompletion').setValue(false);
      this.parentFormGroup.get('notifyAssignerOfCompletion').disable();

    }

    this.parentFormGroup.get('currentDateForDiaries').valueChanges.subscribe((val) => {
      if (val !== undefined && val) {
        this.parentFormGroup.get('notifyAssignerOfCompletion').enable();
      } else {
        this.parentFormGroup.get('notifyAssignerOfCompletion').setValue(false);
        this.parentFormGroup.get('notifyAssignerOfCompletion').disable();
      }
    });
  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
      this.orghLevel = this.helper.orghLevelOptions;
    }
  }

}
