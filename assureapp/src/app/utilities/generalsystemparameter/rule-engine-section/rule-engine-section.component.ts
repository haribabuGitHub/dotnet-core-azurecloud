import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input } from '@angular/core';

@Component({
  selector: 'app-rule-engine-section',
  templateUrl: './rule-engine-section.component.html',
  styleUrls: ['./rule-engine-section.component.scss']
})
export class RuleEngineSectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: { [key: string]: string };
  constructor() { }

  ngOnInit() {
  }

}
