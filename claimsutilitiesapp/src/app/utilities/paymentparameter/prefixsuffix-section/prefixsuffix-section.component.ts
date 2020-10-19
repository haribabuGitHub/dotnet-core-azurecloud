import { Component, OnInit, Input } from '@angular/core';
import { FormGroup } from '@angular/forms';

@Component({
  selector: 'app-prefixsuffix-section',
  templateUrl: './prefixsuffix-section.component.html',
  styleUrls: ['./prefixsuffix-section.component.scss']
})
export class PrefixsuffixSectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;

  constructor() {  }

  ngOnInit() { }

  onChange = () => { };
}
