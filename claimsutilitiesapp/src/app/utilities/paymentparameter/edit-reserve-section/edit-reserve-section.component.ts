import { Component, OnInit, Input, OnChanges, SimpleChanges } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { List } from 'immutable';
import { PaymentParameterService } from './../helper.service';

@Component({
  selector: 'app-edit-reserve-section',
  templateUrl: './edit-reserve-section.component.html',
  styleUrls: ['./edit-reserve-section.component.scss']
})
export class EditReserveSectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;

  constructor() { }

  ngOnInit() {
  }

  onChange = () => { };
  
}
