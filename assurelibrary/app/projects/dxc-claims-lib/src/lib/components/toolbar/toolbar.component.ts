import { ConfigurationsetupService } from './../../services/startup/configurationsetup.service';
import { List } from 'immutable';
import { Component, OnInit, Input, Output, EventEmitter, SimpleChanges } from '@angular/core';
import { Button } from '../../models/startup/configuration.model';


@Component({
  selector: 'dxc-claims-toolbar',
  templateUrl: './toolbar.component.html',
  styleUrls: ['./toolbar.component.scss']
})
export class ToolbarComponent implements OnInit {
  @Input() toolBarList: List<Button>;
  @Input() allowSearch = true;
  @Output() onclick: EventEmitter<Button>;
  @Output() searchClick: EventEmitter<string>;

  buttonMapping: { [key: string]: string };
  resources: { [key: string]: string };
  constructor(public configService: ConfigurationsetupService) {
    this.onclick = new EventEmitter<Button>();
    this.searchClick = new EventEmitter<string>();
  }

  ngOnInit() {
    // this.buttonMapping = this.configService.configservice.ButtonIcon;
    // this.resources = this.configService.configservice.Resource;
  }

  // ngOnChanges(changes: SimpleChanges){
  //   if (changes.toolBarList && (!changes.toolBarList.isFirstChange &&
  //     (changes.toolBarList.currentValue !==)
  // }

  onClick = (event: Button) => {
    this.onclick.emit(event);
  }

  public onInput(event: any) {
    this.searchClick.emit(event.target.value);
  }
}
