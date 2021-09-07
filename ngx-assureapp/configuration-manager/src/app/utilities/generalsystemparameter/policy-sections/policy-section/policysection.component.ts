import { GeneralsystemparameterService } from './../../helper.service';
import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input, SimpleChanges, OnChanges, OnDestroy } from '@angular/core';
import { takeUntil } from 'rxjs/operators';
import { Subject } from 'rxjs';

@Component({
  selector: 'app-policysection',
  templateUrl: './policysection.component.html',
  styleUrls: ['./policysection.component.scss']
})
export class PolicysectionComponent implements OnInit, OnChanges, OnDestroy {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;

  showJurisPolicyTracking: any;
  getMultipleInsurer: Subject<boolean> = new Subject();
  constructor(private helper: GeneralsystemparameterService) { }

  ngOnInit() {
  if( this.parentFormGroup.get('multipleInsurer').value)
 {
  this.parentFormGroup.get('multipleReInsurer').enable();
 }
  else
 {

  this.parentFormGroup.get('multipleReInsurer').setValue(false);
  this.parentFormGroup.get('multipleReInsurer').disable();
  }

    this.parentFormGroup.get('multipleInsurer').valueChanges.pipe(takeUntil(this.getMultipleInsurer)).subscribe((val) => {
      if (val !== undefined && val) {
        this.parentFormGroup.get('multipleReInsurer').enable();
      } else {
        this.parentFormGroup.get('multipleReInsurer').setValue(false);
        this.parentFormGroup.get('multipleReInsurer').disable();
      }
    });

  }
  
  onChange = (name, value) => {
	  
  	   if(value !== '')
  {
	  value = parseInt(value);

  }
  
  
    if(value==='' || value < 1)
     {
      this.parentFormGroup.get(name).setValue(1);
     }
     
     else if (value > 2147483647)
     {

      this.parentFormGroup.get(name).setValue(2147483647);
     }
     else{

      this.parentFormGroup.get(name).setValue(value);
     }
	  
  }
  ngOnDestroy(): void{
    this.getMultipleInsurer.next();
    this.getMultipleInsurer.complete();
  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
      this.showJurisPolicyTracking = this.helper.jurisInPolicyTrackingOption;
    }

    else
    {
      this.showJurisPolicyTracking = this.helper.jurisInPolicyTrackingOption;
    }
  }

}
