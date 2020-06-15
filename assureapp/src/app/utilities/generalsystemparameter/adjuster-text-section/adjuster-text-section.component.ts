import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input } from '@angular/core';

@Component({
  selector: 'app-adjuster-text-section',
  templateUrl: './adjuster-text-section.component.html',
  styleUrls: ['./adjuster-text-section.component.scss']
})
export class AdjusterTextSectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: { [key: string]: string };
  constructor() { }

  ngOnInit() {
  }

}
