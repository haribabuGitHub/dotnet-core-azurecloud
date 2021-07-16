import { Component, Input, OnInit, Output, EventEmitter } from '@angular/core';

@Component({
  selector: 'dxc-claims-list-search',
  templateUrl: './list-search.component.html',
  styleUrls: ['./list-search.component.scss']
})
export class ListSearchComponent implements OnInit {
  @Input() value = '';
  @Output() valueChange = new EventEmitter<string>();

  @Output() onSearchChange = new EventEmitter<string>();

  constructor() { }

  ngOnInit() {
  }

  onChange = (event) => {
    this.onSearchChange.emit(this.value);
    this.valueChange.emit(this.value);
  }

}
