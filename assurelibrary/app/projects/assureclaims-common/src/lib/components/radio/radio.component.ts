import { Component, OnInit, Input, Output, EventEmitter } from '@angular/core';

@Component({
  selector: 'assureclaims-common-radio',
  templateUrl: './radio.component.html',
  styleUrls: ['./radio.component.scss']
})
export class RadioComponent implements OnInit {
  @Input() checked: boolean;
  @Input() theme: string;
  @Input() disableRipple: boolean;
  @Input() disabled: boolean | string;
  @Input() label: string;
  @Input() name: string;
  @Input() required: boolean | string;
  @Input() labelPosition: string;
  @Output() checkedChange: EventEmitter<any>;
  @Input() margin: string;
  @Input() size: string;

  constructor() { }

  ngOnInit() {
    this.checkedChange = new EventEmitter();
  }

  onCheckedChange = (value) => {
    this.checkedChange.emit(value);
  }

}
