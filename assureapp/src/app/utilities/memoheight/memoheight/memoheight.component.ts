import { FormGroup, FormBuilder, Validators } from '@angular/forms';
import { MemoHeightService } from './../memoheight.service';
import { Component, OnInit, Input, Output, EventEmitter, ElementRef, ViewChild, SimpleChanges } from '@angular/core';



interface IMemoHeight {
  value: boolean;
  memoHeight: string;
  moduleName: string;
  memoheightval: any;

}

@Component({
  selector: 'app-memoheight',
  templateUrl: './memoheight.component.html',
  styleUrls: ['./memoheight.component.scss'],
  providers: [MemoHeightService]
})
export class MemoheightComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  @Input() label: string;
  @Input() name: string;
  @Input() isCloseVisible: true;
  @Input() value: false;
  @Input() memoheightval: any;
  memoheightCss: any;
  @Output() onClose: EventEmitter<IMemoHeight>;
  public memoHeightForm: FormGroup;

  isInvlaidCode = false;
  suffixIcon = '../assets/images/visibility-black-18dp.svg';
  memoHeight: IMemoHeight = { value: true, memoHeight: '', moduleName: '', memoheightval: 1 };
  loadSpinner = false;

  @ViewChild('memoheightdialog', { read: ElementRef, static: false }) field: ElementRef;


  constructor(private helper: MemoHeightService, private fb: FormBuilder) {
    this.onClose = new EventEmitter<IMemoHeight>();
  }

  ngOnInit() {
    this.memoHeightForm = this.fb.group({
      memoHeightvalue: [1]

    });
    this.memoHeight.moduleName = this.name;
    this.memoHeight.value = this.value;
    this.memoHeight.memoheightval = this.memoheightval;
    //let height =  this.parentFormGroup.get('memoHeight').value;


    this.memoHeightForm.get('memoHeightvalue').setValue(this.memoHeight.memoheightval);

    this.memoheightCss = this.memoHeightForm.get('memoHeightvalue').value + 'px';




  }

  onChange = (name, value) => {

    this.memoheightCss = this.memoHeightForm.get('memoHeightvalue').value + 'px';

    if (value !== '') {
      value = parseInt(value);
    }


    if (value == '' || value < 1) {
      this.memoHeightForm.get(name).setValue(1);
    }
    else if (value > 800) {
      this.memoHeightForm.get(name).setValue(800);

    }
    else {

      this.memoHeightForm.get(name).setValue(value);
    }




  }

  closememoDialog = () => {
    this.suffixIcon = '../assets/images/visibility-black-18dp.svg';
    this.memoHeight.memoHeight = '';
    this.memoHeight.value = false;
    this.memoHeight.memoheightval = this.memoHeightForm.get('memoHeightvalue').value;
    this.onClose.emit(this.memoHeight);
  }



}
