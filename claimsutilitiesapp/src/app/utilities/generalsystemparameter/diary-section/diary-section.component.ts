import { GeneralsystemparameterService } from './../helper.service';
import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input, SimpleChanges, OnChanges,ViewChild } from '@angular/core';
import { LabelComponent } from 'dxc-claims-lib/lib/components/label/label.component';

@Component({
  selector: 'app-diary-section',
  templateUrl: './diary-section.component.html',
  styleUrls: ['./diary-section.component.scss']
})
export class DiarySectionComponent implements OnInit, OnChanges {
  @ViewChild('lbl_currentDateForDiaries', {static: true}) currentDateForDiaries: LabelComponent;
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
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
        this.currentDateForDiaries.infoShow();
        this.parentFormGroup.get('notifyAssignerOfCompletion').enable();

      } else {
        this.currentDateForDiaries.infoHide();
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
