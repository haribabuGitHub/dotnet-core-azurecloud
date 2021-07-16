import { LabelComponent } from './../../../../dxc-claims-lib/src/lib/components/label/label.component';
import { Component, OnInit, ViewChild } from '@angular/core';

@Component({
  selector: 'app-info-text',
  templateUrl: './info-text.component.html',
  styleUrls: ['./info-text.component.scss']
})
export class InfoTextComponent implements OnInit {
  @ViewChild('label1', {static: true}) child1: LabelComponent;
  @ViewChild('label2',  {static: true}) child2: LabelComponent;

  constructor() { }

  ngOnInit() {

  }

  toggle = (show) => {
    switch (show) {
      case 'show':
        this.child1.infoShow();
        break;
      default:
        this.child1.infoHide();
        break;
    }
  }
  toggle1 = (show) => {
    switch (show) {
      case 'show':
        this.child2.infoShow();
        break;
      default:
        this.child2.infoHide();
        break;
    }
  }
}
