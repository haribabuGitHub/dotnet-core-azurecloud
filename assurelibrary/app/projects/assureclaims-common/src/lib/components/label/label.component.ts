import { Component, OnInit, Input } from '@angular/core';

@Component({
  selector: 'assureclaims-common-label',
  templateUrl: './label.component.html',
  styleUrls: ['./label.component.scss']
})
export class LabelComponent implements OnInit {
  @Input() text = '';
  constructor() { }

  ngOnInit() {
  }

}
