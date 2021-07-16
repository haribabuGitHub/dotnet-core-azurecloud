import { Component, OnInit, Input, OnChanges, SimpleChanges } from '@angular/core';
import { FormGroup } from '@angular/forms';
import {LobparametersetupService} from './../helper.service';

@Component({
  selector: 'app-payment-options-section',
  templateUrl: './payment-options-section.component.html',
  styleUrls: ['./payment-options-section.component.scss']
})
export class PaymentOptionsSectionComponent implements OnInit {

  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  constructor(private helper: LobparametersetupService) { }

  ngOnInit() {
  }

}
