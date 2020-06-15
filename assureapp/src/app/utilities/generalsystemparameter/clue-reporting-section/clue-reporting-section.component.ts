import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input } from '@angular/core';

@Component({
  selector: 'app-clue-reporting-section',
  templateUrl: './clue-reporting-section.component.html',
  styleUrls: ['./clue-reporting-section.component.scss']
})
export class ClueReportingSectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: { [key: string]: string };
  constructor() { }

  ngOnInit() {
  }

}
