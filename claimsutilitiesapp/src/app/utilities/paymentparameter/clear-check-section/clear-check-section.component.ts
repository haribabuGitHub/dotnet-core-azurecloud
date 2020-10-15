import { Component, OnInit, Input } from '@angular/core';
import { FormGroup } from '@angular/forms';

@Component({
  selector: 'app-clear-check-section',
  templateUrl: './clear-check-section.component.html',
  styleUrls: ['./clear-check-section.component.scss']
})
export class ClearCheckSectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;
  
  constructor() { }

  ngOnInit() {
  }

}
