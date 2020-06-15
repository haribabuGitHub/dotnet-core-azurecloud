import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input } from '@angular/core';

@Component({
  selector: 'app-brs-section',
  templateUrl: './brs-section.component.html',
  styleUrls: ['./brs-section.component.scss']
})
export class BrsSectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: { [key: string]: string };
  constructor() { }

  ngOnInit() {
  }

}
