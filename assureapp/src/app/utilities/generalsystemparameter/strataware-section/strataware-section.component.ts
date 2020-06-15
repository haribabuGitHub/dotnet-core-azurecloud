import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input } from '@angular/core';

@Component({
  selector: 'app-strataware-section',
  templateUrl: './strataware-section.component.html',
  styleUrls: ['./strataware-section.component.scss']
})
export class StratawareSectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: { [key: string]: string };
  constructor() { }

  ngOnInit() {
  }

}
