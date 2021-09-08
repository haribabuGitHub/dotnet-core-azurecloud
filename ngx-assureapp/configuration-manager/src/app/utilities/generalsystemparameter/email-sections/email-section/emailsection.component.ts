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
  @Input() resources: any;
  constructor() { }

  ngOnInit() {
    this.parentFormGroup.get('fileSizeLimitForOutlook').setValidators(phoneNumberValidator);
    if(this.parentFormGroup.get('useCloudEmailSetting').value)
	{
		this.parentFormGroup.get('smtpSvr').disable();
	}
	else
	{
		this.parentFormGroup.get('smtpSvr').enable();
	}
	
  }

  get fileSizeCtrl() {
    return this.parentFormGroup.get('fileSizeLimitForOutlook');
  }

  onChange = (name, value) => {
    if (value !== '') {
      value = parseInt(value);
    }
    if (name === 'fileSizeLimitForOutlook') {
      if (value == '' || value < 1) {
        this.parentFormGroup.get('fileSizeLimitForOutlook').setValue(1);
      }
      else if (value > 35) {
        this.parentFormGroup.get('fileSizeLimitForOutlook').setValue(35);
      }
      else {
        this.parentFormGroup.get('fileSizeLimitForOutlook').setValue(value);
      }
    }
  }
}
