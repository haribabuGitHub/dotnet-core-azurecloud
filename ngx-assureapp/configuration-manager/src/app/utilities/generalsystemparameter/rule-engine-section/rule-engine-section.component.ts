import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input, OnDestroy } from '@angular/core';
import { DxcActivationCode } from '@dxc-technology/halstack-angular';
import { takeUntil } from 'rxjs/operators';
import { Subject } from 'rxjs';
@Component({
  selector: 'app-rule-engine-section',
  templateUrl: './rule-engine-section.component.html',
  styleUrls: ['./rule-engine-section.component.scss']
})
export class RuleEngineSectionComponent implements OnInit, OnDestroy {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;

  isVisible = false;
  label = '';
  activateValue = false;
  moduleName = '';
  getRuleEngine: Subject<boolean> = new Subject();

  constructor() { }
  ngOnInit() {
    this.parentFormGroup.get('useRuleEngine').valueChanges.pipe(takeUntil(this.getRuleEngine)).subscribe((val) => {
      if (val) {
        this.isVisible = true;
        this.activateValue = true;
        this.moduleName = 'useRuleEngine';
        this.label = this.resources.lblUseRuleEngine.description;
      } else {
        this.isVisible = false;
        this.activateValue = false;
        this.moduleName = '';
      }
    });
  }
ngOnDestroy(): void{
  this.getRuleEngine.next();
  this.getRuleEngine.complete();
}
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
