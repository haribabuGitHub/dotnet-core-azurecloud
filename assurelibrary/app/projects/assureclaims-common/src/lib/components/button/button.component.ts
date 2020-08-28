import { Component, OnInit, Input, Output, EventEmitter } from '@angular/core';

@Component({
  selector: 'assureclaims-common-button',
  templateUrl: './button.component.html',
  styleUrls: ['./button.component.scss']
})
export class ButtonComponent implements OnInit {
  @Input() iconname = '';
  @Input() name = '';
  @Input() title = '';
  @Input() position = 'below';
  @Input() disabled = false;
  @Input() border = true;
  @Output() onclick = new EventEmitter();
  constructor() { }

  ngOnInit() {
  }

  onClick = () => {
    this.onclick.emit();
  }

}
