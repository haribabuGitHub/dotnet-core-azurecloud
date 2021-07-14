import { Component, OnInit, Input } from '@angular/core';
import { FormGroup } from '@angular/forms';

@Component({
  selector: 'app-lss-section',
  templateUrl: './lss-section.component.html',
  styleUrls: ['./lss-section.component.scss']
})
export class LssSectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;
  
  constructor() { }

  ngOnInit() {
  }

  onChange = () => { };
}
