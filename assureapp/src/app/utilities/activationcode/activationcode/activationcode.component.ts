import { FormGroup, FormBuilder, Validators } from '@angular/forms';
import { ActivationcodeService } from './../activationcode.service';
import { Component, OnInit, Input, Output, EventEmitter, ElementRef, ViewChild } from '@angular/core';

interface IActivateCode {
  value: boolean;
  activationCode: string;
  moduleName: string;
}

@Component({
  selector: 'app-activationcode',
  templateUrl: './activationcode.component.html',
  styleUrls: ['./activationcode.component.scss'],
  providers: [ActivationcodeService]
})
export class ActivationcodeComponent implements OnInit {
  @Input() label: string;
  @Input() name: string;
  @Input() isCloseVisible: true;
  @Input() value: false;
  @Output() onClose: EventEmitter<IActivateCode>;
  public licenceActivationForm: FormGroup;

  activationCodeVal = 'tese';
  isInvlaidCode = false;
  suffixIcon = '../assets/images/visibility-black-18dp.svg';
  activationCode: IActivateCode = { value: true, activationCode: '', moduleName: '' };
  loadSpinner = false;

  @ViewChild('activationdialog', { read: ElementRef, static: false }) field: ElementRef;


  constructor(private helper: ActivationcodeService, private fb: FormBuilder) {
    this.onClose = new EventEmitter<IActivateCode>();
  }

  ngOnInit() {
    this.licenceActivationForm = this.fb.group({
      activationCodeVal: [false, Validators.required]
    });
    this.activationCode.moduleName = this.name;
    this.activationCode.value = this.value;
  }

  closeActivationDialog = () => {
    this.suffixIcon = '../assets/images/visibility-black-18dp.svg';
    this.activationCode.activationCode = '';
    this.activationCode.value = false;
    this.onClose.emit(this.activationCode);
  }

  activationCodeBlurEvent = (value) => {
    let el = this.field.nativeElement.querySelector('.suffixElement');

    if (this.licenceActivationForm.invalid || !this.licenceActivationForm.controls.activationCodeVal.valid) {
      return false;
    }

    if (this.activationCodeVal !== undefined && this.activationCodeVal !== '') {
      this.loadSpinner = true;
      this.activationCode.activationCode = this.activationCodeVal;
      this.helper.activateModuleLicence(this.activationCode).subscribe((response) => {
        this.loadSpinner = false;
        this.activationCode.value = response.isValidCode;
        if (response !== undefined && response.isValidCode) {
          this.onClose.emit(this.activationCode);
          this.isInvlaidCode = false;
        } else {
          this.isInvlaidCode = true;
        }
      });
    } else {
      this.closeActivationDialog();
    }
  }

}
