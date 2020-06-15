import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input } from '@angular/core';

@Component({
  selector: 'app-employeegeneral-section',
  templateUrl: './employeegeneral-section.component.html',
  styleUrls: ['./employeegeneral-section.component.scss']
})
export class EmployeegeneralSectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: { [key: string]: string };
  constructor() { }

  ngOnInit() {
  }

}
