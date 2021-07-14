import { Component, OnInit, Input, OnChanges, SimpleChanges } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { List } from 'immutable';
import { PaymentParameterService } from './../helper.service';

@Component({
  selector: 'app-supapproval-notification-section',
  templateUrl: './supapproval-notification-section.component.html',
  styleUrls: ['./supapproval-notification-section.component.scss']
})
export class SupapprovalNotificationSectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;

  constructor() { }

  ngOnInit() {
  }

  onChange = () => { };
}
