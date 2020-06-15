import { FormGroup } from '@angular/forms';
import { List } from 'immutable';
import { GeneralsystemparameterService } from './../helper.service';
import { Component, OnInit, Input, SimpleChanges, OnChanges } from '@angular/core';

@Component({
  selector: 'app-task-manager-section',
  templateUrl: './task-manager-section.component.html',
  styleUrls: ['./task-manager-section.component.scss']
})
export class TaskManagerSectionComponent implements OnInit, OnChanges {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: { [key: string]: string };
  @Input() onLoad: boolean;

  taskManagerEmailOptions: any;
  constructor(private helper: GeneralsystemparameterService) { }

  ngOnInit() {
    this.parentFormGroup.get('taskManagerEmail').valueChanges.subscribe((val) => {
      if (val !== undefined && parseInt(val) >= 0) {
        this.parentFormGroup.get('taskMgrJobFiles').enable();
        // this.parentFormGroup.get('multipleReInsurer').enable();
      } else {
        this.parentFormGroup.get('taskMgrJobFiles').setValue(false);
        this.parentFormGroup.get('taskMgrJobFiles').disable();
      }
    });
  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
      this.taskManagerEmailOptions = this.helper.taskEmailNotificationOption;
    }
  }

}
