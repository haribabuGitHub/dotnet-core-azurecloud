import { GeneralsystemparameterService } from './../helper.service';
import { List } from 'immutable';
import { Component, OnInit, Input, SimpleChanges, OnChanges, OnDestroy } from '@angular/core';
import { DxcActivationCode } from '@dxc-technology/halstack-angular';
import { FormGroup } from '@angular/forms';
import { takeUntil } from 'rxjs/operators';
import { Subject, Subscription } from 'rxjs';


@Component({
  selector: 'app-time-and-expense-module',
  templateUrl: './time-and-expense-module.component.html',
  styleUrls: ['./time-and-expense-module.component.scss']
})
export class TimeAndExpenseModuleComponent implements OnInit, OnChanges, OnDestroy {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;

  bankOptions: any;
  rateOrgLevel: any;
  isVisible = false;
  label = '';
  activateValue = false;
  moduleName = '';
  getUseTnE: Subject<boolean> = new Subject();
  resourceSubscription: Subscription;

  constructor(private helper: GeneralsystemparameterService) { }

  ngOnInit() {
    this.resourceSubscription = this.parentFormGroup.get('useTnE').valueChanges.pipe(takeUntil(this.getUseTnE)).subscribe((val) => {
      if (val) {
        this.isVisible = true;
        this.activateValue = true;
        this.moduleName = 'useTnE';
        this.label = this.resources.lblTnEModule.description;
      } else {
        this.isVisible = false;
        this.activateValue = false;
        this.moduleName = '';
      
      }
    });
  }

ngOnDestroy(): void{
  this.getUseTnE.next();
  this.getUseTnE.complete();
  if(this.resourceSubscription)this.resourceSubscription.unsubscribe();
}

  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
      this.bankOptions = this.helper.bankAccountOption;
      this.rateOrgLevel = this.helper.orghLevelOptions;
    }
  }

  onChange = () => {}


  closeClick = (val: { [key: string]: string }) => {
    const moduleActiveCodeName = this.moduleName + DxcActivationCode;
    if (val.isValidCode) {
      this.parentFormGroup.get(this.moduleName).setValue(true);
      this.parentFormGroup.get(moduleActiveCodeName).setValue(val.activationCode);
    } else {
      this.parentFormGroup.get(this.moduleName).setValue(false);
      this.parentFormGroup.get(moduleActiveCodeName).setValue('');
    }
    this.moduleName = '';
    this.label = '';
    this.activateValue = false;
    this.isVisible = false;
       
  }

}
