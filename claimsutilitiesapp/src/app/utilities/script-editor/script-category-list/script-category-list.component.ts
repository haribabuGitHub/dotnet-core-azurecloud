import { ScriptEditorHelper, CategoryItem } from './../script-editor-helper';
import { Component, OnInit, Input, Output, EventEmitter } from '@angular/core';

@Component({
  selector: 'app-script-category-list',
  templateUrl: './script-category-list.component.html',
  styleUrls: ['./script-category-list.component.scss']
})
export class ScriptCategoryListComponent {
  expanded: boolean;
  @Input() item: CategoryItem;
  @Output() itemClick = new EventEmitter();

  constructor(public helperService: ScriptEditorHelper) {

  }

  onItemSelected(item: CategoryItem) {
    this.itemClick.emit(item);
  }
}
