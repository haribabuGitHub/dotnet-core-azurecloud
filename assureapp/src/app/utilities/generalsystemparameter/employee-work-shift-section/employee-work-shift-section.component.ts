import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input } from '@angular/core';

@Component({
  selector: 'app-employee-work-shift-section',
  templateUrl: './employee-work-shift-section.component.html',
  styleUrls: ['./employee-work-shift-section.component.scss']
})
export class EmployeeWorkShiftSectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: { [key: string]: string };
  constructor() { }

  ngOnInit() {
  }

}
