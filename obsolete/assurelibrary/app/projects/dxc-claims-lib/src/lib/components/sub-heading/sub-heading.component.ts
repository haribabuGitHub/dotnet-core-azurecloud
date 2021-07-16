import { Component, OnInit, Input, Output, EventEmitter, ViewChild, ElementRef } from '@angular/core';

@Component({
  selector: 'dxc-claims-sub-heading',
  templateUrl: './sub-heading.component.html',
  styleUrls: ['./sub-heading.component.scss']
})
export class SubHeadingComponent implements OnInit {

  @Input() heading: string;
  @Input() relation: string;
  @Input() relationicon: string;
  @Input() subheading: string;

  constructor() { }

  ngOnInit() {
  }

}
