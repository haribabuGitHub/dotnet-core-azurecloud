import { List } from 'immutable';
import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input } from '@angular/core';

@Component({
  selector: 'app-odg-section',
  templateUrl: './odg-section.component.html',
  styleUrls: ['./odg-section.component.scss']
})
export class OdgSectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: { [key: string]: string };
  constructor() { }

  ngOnInit() {
  }

}
