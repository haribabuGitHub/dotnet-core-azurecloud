import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input } from '@angular/core';

@Component({
  selector: 'app-recordlimitsection',
  templateUrl: './recordlimitsection.component.html',
  styleUrls: ['./recordlimitsection.component.scss']
})
export class RecordlimitsectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: { [key: string]: string };
  constructor() { }

  ngOnInit() {
  }

}
