import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input } from '@angular/core';

@Component({
  selector: 'app-xybion-section',
  templateUrl: './xybion-section.component.html',
  styleUrls: ['./xybion-section.component.scss']
})
export class XybionSectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  constructor() { }

  ngOnInit() {
  }

}
