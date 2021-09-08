import { GeneralsystemparameterService } from './../helper.service';
import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input, SimpleChanges, OnChanges,ViewChild, OnDestroy } from '@angular/core';
import { DxcLabelComponent } from '@dxc-technology/halstack-angular';
import { takeUntil } from 'rxjs/operators';
import { Subject } from 'rxjs';

@Component({
  selector: 'app-diary-section',
  templateUrl: './diary-section.component.html',
  styleUrls: ['./diary-section.component.scss']
})
export class DiarySectionComponent implements OnInit, OnChanges, OnDestroy {
  @ViewChild('lbl_currentDateForDiaries', {static: true}) currentDateForDiaries: DxcLabelComponent;
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  getCurrentDate: Subject<boolean> = new Subject();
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

    this.parentFormGroup.get('currentDateForDiaries').valueChanges.pipe(takeUntil(this.getCurrentDate)).subscribe((val) => {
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
ngOnDestroy(): void{
  this.getCurrentDate.next();
  this.getCurrentDate.complete();
}
  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
      this.orghLevel = this.helper.orghLevelOptions;
    }
  }

}
