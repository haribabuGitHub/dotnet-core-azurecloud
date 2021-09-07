import { GeneralsystemparameterService } from './../helper.service';
import { List } from 'immutable';
import { Component, OnInit, Input, OnChanges, SimpleChanges, OnDestroy } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { DxcActivationCode } from '@dxc-technology/halstack-angular';
import { takeUntil } from 'rxjs/operators';
import { Subject } from 'rxjs';


@Component({
  selector: 'app-token-access-section',
  templateUrl: './token-access-section.component.html',
  styleUrls: ['./token-access-section.component.scss']
})
export class TokenAccessSectionComponent implements OnInit, OnDestroy {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;
  isInfiniteText = false;
  isVisible = false;
  label = '';
  activateValue = false;
  moduleName = '';
  tokenAPICount = '';
  startTokenCount = '';
  endTokenCount = '';
  licenceOptions: List<any>;
  cpylicenceOptions: List<any>;
  tokenMode = '';
  modevalue = 0;
  imageposition: string = 'after';
  iconsrc = 'assets/insights-black-18dp.svg'
  getUseToken: Subject<boolean> = new Subject();

  constructor(private helper: GeneralsystemparameterService) { }
  ngOnInit() {
    this.startTokenCount = this.parentFormGroup.get('tokenApiHitCount').value.split(':')[0];
    this.endTokenCount = this.parentFormGroup.get('tokenApiHitCount').value.split(':')[1];
    this.tokenMode = this.parentFormGroup.get('useToken').value;
    this.isInfiniteText = (this.parentFormGroup.get('tokenApiHitCount').value !== '' && this.parentFormGroup.get('tokenApiHitCount').value.split(':')[1] === '-1') ? true : false;
    this.helper.licenceOptions.forEach(hlo => {
      hlo.label = hlo.label.split(' ')[0];
      hlo.iconSrc = '';
    });
    this.licenceOptions = this.helper.licenceOptions;
    this.licenceOptions.forEach(lo => {
      lo.iconSrc = this.iconsrc;
      if (this.isInfiniteText) {
        lo.label = lo.label + ' ' + this.resources.lstItmInfinite.description;
      }
      else {
        lo.label = lo.label + ' [' + this.startTokenCount + ' ' + this.resources.lblOf.description + ' ' + this.endTokenCount + ']';
      }
    })

    this.parentFormGroup.get('useToken').valueChanges.pipe(takeUntil(this.getUseToken)).subscribe((val) => {
      if (val == -2) {
        this.isVisible = true;
        this.activateValue = true;
        this.moduleName = 'useToken';
        this.label = this.resources.lblUseToken.description;
      } else {
        this.isVisible = false;
        this.activateValue = false;
        this.moduleName = '';
      }
    });
  }
  ngOnDestroy(): void{
    this.getUseToken.next();
    this.getUseToken.complete();
  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
    }

  }
  closeClick = (val: { [key: string]: string }) => {
    const moduleActiveCodeName = this.moduleName + DxcActivationCode;
    if (val.isValidCode) {
      this.parentFormGroup.get(this.moduleName).setValue(-2);
      this.parentFormGroup.get(moduleActiveCodeName).setValue(val.activationCode);
      this.parentFormGroup.get('tokenApiHit').setValue(parseFloat(val.activationValue));
      if (val.activationValue !== '' && val.activationValue === '-1') {
        this.isInfiniteText = true;
        this.licenceOptions.forEach(loi => {
          loi.label = loi.label.split(' ')[0] + ' ' + this.resources.lstItmInfinite.description;
        });


      } else {
        this.startTokenCount = val.activationValue;
        this.endTokenCount = val.activationValue;
        this.isInfiniteText = false;
        this.licenceOptions.forEach(loc => {
          loc.label = loc.label.split(' ')[0] + ' [' + this.startTokenCount + ' ' + this.resources.lblOf.description + ' ' + this.endTokenCount + ']';
        });

      }
    } else {
      this.parentFormGroup.get(this.moduleName).setValue(this.tokenMode);
      this.parentFormGroup.get(moduleActiveCodeName).setValue('');
      this.parentFormGroup.get('tokenApiHit').setValue(0);
    }
    this.moduleName = '';
    this.label = '';
    this.activateValue = false;
    this.isVisible = false;
  }

}
