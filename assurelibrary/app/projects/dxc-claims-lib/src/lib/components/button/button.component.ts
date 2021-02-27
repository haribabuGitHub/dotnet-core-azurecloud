import { Component, OnInit, Input, Output, EventEmitter } from '@angular/core';

@Component({
  selector: 'dxc-claims-button',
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
  @Input() isBtnText = false;
  constructor() { }

  ngOnInit() {
  }

  onClick = () => {
    this.onclick.emit();
  }

}
