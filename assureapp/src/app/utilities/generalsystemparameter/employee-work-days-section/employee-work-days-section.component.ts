import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input } from '@angular/core';

@Component({
  selector: 'app-employee-work-days-section',
  templateUrl: './employee-work-days-section.component.html',
  styleUrls: ['./employee-work-days-section.component.scss']
})
export class EmployeeWorkDaysSectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: { [key: string]: string };
  constructor() { }

  ngOnInit() {
  }

}
