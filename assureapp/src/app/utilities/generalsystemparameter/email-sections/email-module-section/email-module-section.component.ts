import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input } from '@angular/core';

@Component({
  selector: 'app-email-module-section',
  templateUrl: './email-module-section.component.html',
  styleUrls: ['./email-module-section.component.scss']
})
export class EmailModuleSectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: { [key: string]: string };
  constructor() { }

  ngOnInit() {
  }

}
