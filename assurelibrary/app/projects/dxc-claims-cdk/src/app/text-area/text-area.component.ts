import { Component, OnInit } from '@angular/core';

@Component({
  selector: 'app-text-area1',
  templateUrl: './text-area.component.html',
  styleUrls: ['./text-area.component.scss']
})
export class TextAreaComponent1 implements OnInit {
  value = 'tetstsss';
  constructor() { }

  ngOnInit() {
  }

}
