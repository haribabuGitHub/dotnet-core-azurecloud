import { FormGroup } from '@angular/forms';
import { List } from 'immutable';
import { GeneralsystemparameterService } from './../helper.service';
import { Component, OnInit, Input } from '@angular/core';

@Component({
  selector: 'app-task-manager-section',
  templateUrl: './task-manager-section.component.html',
  styleUrls: ['./task-manager-section.component.scss']
})
export class TaskManagerSectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  taskManagerEmailOptions: any;
  constructor(private helper: GeneralsystemparameterService) { }

  ngOnInit() {
    this.taskManagerEmailOptions = this.helper.getTaskEmailNotificationOption();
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

}
