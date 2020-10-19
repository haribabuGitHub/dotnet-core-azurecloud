import { Component, OnInit, Input, OnChanges, SimpleChanges } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { List } from 'immutable';
import { PaymentParameterService } from './../helper.service';

@Component({
  selector: 'app-orphan-reserve-section',
  templateUrl: './orphan-reserve-section.component.html',
  styleUrls: ['./orphan-reserve-section.component.scss']
})
export class OrphanReserveSectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;

  constructor() { }

  ngOnInit() {
  }

  onChange = () => { };
}
