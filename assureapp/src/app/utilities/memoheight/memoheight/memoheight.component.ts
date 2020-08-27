import { FormGroup, FormBuilder, Validators } from '@angular/forms';
import { MemoHeightService } from './../memoheight.service';
import { Component, OnInit, Input, Output, EventEmitter } from '@angular/core';



interface IMemoHeight {
  
  memoheightval: any;

}

@Component({
  selector: 'app-memoheight',
  templateUrl: './memoheight.component.html',
  styleUrls: ['./memoheight.component.scss'],
  providers: [MemoHeightService]
})
export class MemoheightComponent implements OnInit {
  resources: any;
  @Input() isCloseVisible: true;
  
  @Input() memoheightval: any;
  memoheightCss: any;
  @Output() onClose: EventEmitter<IMemoHeight>;
  public memoHeightForm: FormGroup;

  
  memoHeight: IMemoHeight = {memoheightval: 1 };
  loadSpinner = false;

 
  constructor(private helper: MemoHeightService, private fb: FormBuilder) {
    this.onClose = new EventEmitter<IMemoHeight>();
  }

  ngOnInit() {
    this.memoHeightForm = this.fb.group({
      memoHeightvalue: [1]

    });
	
	 this.helper.getResource().subscribe((response) => {
     debugger;
      this.resources = response._embedded.pageResources;
    });
	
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
    this.memoHeight.memoheightval = this.memoHeightForm.get('memoHeightvalue').value;
    this.onClose.emit(this.memoHeight);
  }



}
