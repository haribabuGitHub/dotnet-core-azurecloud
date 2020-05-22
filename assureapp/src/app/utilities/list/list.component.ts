import { Component, OnInit, Input, Output, EventEmitter, OnChanges, SimpleChanges } from '@angular/core';

@Component({
  selector: 'app-list',
  templateUrl: './list.component.html',
  styleUrls: ['./list.component.scss']
})
export class ListComponent implements OnInit, OnChanges {
  @Input() list: any;
  @Output() selectEvent: EventEmitter<any> = new EventEmitter<any>();
  constructor() { }

  ngOnInit() {
    debugger;
  }

  ngOnChanges(changes: SimpleChanges) {
    debugger;
  }
  selected = (item) => {
    this.selectEvent.emit(item);
  }

}
