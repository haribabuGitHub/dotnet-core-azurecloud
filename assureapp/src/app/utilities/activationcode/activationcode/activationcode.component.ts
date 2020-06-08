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

  suffixIcon = '../assets/images/visibility-black-18dp.svg';
  activationCode: IActivateCode = { value: true, activationCode: '', moduleName: '' };
  loadSpinner = false;

  @ViewChild('activationdialog', { read: ElementRef, static: false }) field: ElementRef;


  constructor(private helper: ActivationcodeService) {
    this.onClose = new EventEmitter<IActivateCode>();
  }

  ngOnInit() {
    this.activationCode.moduleName = this.name;
    this.activationCode.value = this.value;
  }

  closeActivationDialog = () => {
    this.suffixIcon = '../assets/images/visibility-black-18dp.svg';
    this.activationCode.activationCode = '';
    this.activationCode.value =  false;
    this.onClose.emit(this.activationCode);
  }

  activationCodeBlurEvent = (value) => {
    let el = this.field.nativeElement.querySelector('.suffixElement');
    if (value && value !== '') {
      this.loadSpinner = true;
      this.activationCode.activationCode = value;
      this.helper.activateModuleLicence(this.activationCode).subscribe((response) => {
        this.loadSpinner = false;
        //// this.generalsettingForm.get(this.activationCodeDetails.controlName).setValue(false);
        this.activationCode.value = response;
        if (response !== undefined && response) {
          this.onClose.emit(this.activationCode);
        } else {
          el.style.color = 'red';
          this.suffixIcon = '../assets/images/error_outline-black-18dp.svg';
        }
      });
    } else {
      this.closeActivationDialog();
    }
  }

}
