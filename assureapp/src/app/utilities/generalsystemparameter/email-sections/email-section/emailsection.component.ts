import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input } from '@angular/core';
import { phoneNumberValidator } from '../../helper.service';

@Component({
  selector: 'app-emailsection',
  templateUrl: './emailsection.component.html',
  styleUrls: ['./emailsection.component.scss']
})
export class EmailsectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: { [key: string]: string };
  constructor() { }

  ngOnInit() {
    this.parentFormGroup.get('fileSizeLimitForOutlook').setValidators(phoneNumberValidator);
  }

  get fileSizeCtrl() {
    return this.parentFormGroup.get('fileSizeLimitForOutlook');
  }

}
