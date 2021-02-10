import { Component, OnInit, Input, Output, EventEmitter, OnChanges, SimpleChanges } from '@angular/core';

@Component({
  selector: 'dxc-claims-list',
  templateUrl: './list.component.html',
  styleUrls: ['./list.component.scss']
})
export class ListComponent implements OnInit {
  @Input() list: any;
  @Input('sortorder') sortOrder = 'asc';
  @Input('sortfield') sortField = 'title';
  @Input('hrefcontent') hrefContent = '';
  @Input() modeState = {};
  @Output() currentselectionChange = new EventEmitter<any>();
  @Output() selectEvent: EventEmitter<any> = new EventEmitter<any>();
  @Input() currentselection: any;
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
