import { Component, OnInit, Input } from '@angular/core';
import { FormGroup } from '@angular/forms';

@Component({
  selector: 'app-readyto-print-section',
  templateUrl: './readyto-print-section.component.html',
  styleUrls: ['./readyto-print-section.component.scss']
})
export class ReadytoPrintSectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;
  
  constructor() { }

  ngOnInit() {
  }

  onChange = () => { };
}
