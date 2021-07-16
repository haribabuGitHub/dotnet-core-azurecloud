import { Component, OnInit, Input, OnChanges, SimpleChanges } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { List } from 'immutable';
import { PaymentParameterService } from '../helper.service';

@Component({
  selector: 'app-options-reserve-section',
  templateUrl: './options-reserve-section.component.html',
  styleUrls: ['./options-reserve-section.component.scss']
})
export class OptionsReserveSectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;

  constructor() { }

  ngOnInit() {
  }

  onChange = () => { };
  
}
