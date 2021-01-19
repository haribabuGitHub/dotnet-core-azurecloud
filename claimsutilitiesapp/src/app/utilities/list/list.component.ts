import { Component, OnInit, Input, Output, EventEmitter, OnChanges, SimpleChanges } from '@angular/core';

@Component({
  selector: 'app-list',
  templateUrl: './list.component.html',
  styleUrls: ['./list.component.scss']
})
export class ListComponent implements OnInit, OnChanges {
  @Input() list: any;
  @Output() selectEvent: EventEmitter<any> = new EventEmitter<any>();
  @Input() currentselection: any;
  @Output() currentselectionChange = new EventEmitter<any>();
  constructor() { }

  ngOnInit() {
  }

  ngOnChanges(changes: SimpleChanges) {
  }
  selected = (item) => {
    this.currentselection = item;
    this.currentselectionChange.emit(item);
    this.selectEvent.emit(item);
  }

}
