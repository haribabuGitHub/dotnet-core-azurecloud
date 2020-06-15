import { List } from 'immutable';
import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input } from '@angular/core';

@Component({
  selector: 'app-activity-log-section',
  templateUrl: './activity-log-section.component.html',
  styleUrls: ['./activity-log-section.component.scss']
})
export class ActivityLogSectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: { [key: string]: string };
  constructor() { }

  ngOnInit() {
  }

}
