import { Component, OnInit, Input } from '@angular/core';
import { FormGroup } from '@angular/forms';

@Component({
  selector: 'app-trans-type-section',
  templateUrl: './trans-type-section.component.html',
  styleUrls: ['./trans-type-section.component.scss']
})
export class TransTypeSectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;

  constructor() { }

  ngOnInit() {
  }

  onChange = () => { };
}
