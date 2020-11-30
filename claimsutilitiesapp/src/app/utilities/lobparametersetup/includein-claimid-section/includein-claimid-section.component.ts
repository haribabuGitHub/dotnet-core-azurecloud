import { Component, OnInit, Input, OnChanges, SimpleChanges, ViewChild } from '@angular/core';
import { FormGroup } from '@angular/forms';
import {LobparametersetupService} from './../helper.service';
import { LabelComponent } from 'dxc-claims-lib/lib/components/label/label.component';
import { Subscription } from 'rxjs';

@Component({
  selector: 'app-includein-claimid-section',
  templateUrl: './includein-claimid-section.component.html',
  styleUrls: ['./includein-claimid-section.component.scss']
})
export class IncludeinClaimidSectionComponent implements OnInit {

  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;
  includeOrgLevelSubscription: Subscription;

  @ViewChild('lbl_includeOrg', {static: true}) lbl_includeOrg: LabelComponent;

  constructor(private helper: LobparametersetupService) { }
  claimOrEventYearList : any;
  orgLevelList: any;

  ngOnInit() {
    if(this.parentFormGroup.get('includeOrg').value){
      this.parentFormGroup.get('orgLevel').enable();
    }
    else
    {
      this.parentFormGroup.get('orgLevel').disable();
      this.parentFormGroup.get('orgLevel').setValue(-1);
    }

    this.includeOrgLevelSubscription = this.parentFormGroup.get('includeOrg').valueChanges.subscribe((val) => {
      if (val !== undefined && val) {
        this.parentFormGroup.get('orgLevel').enable();
         this.lbl_includeOrg.infoShow();
      }
      else
      {
        this.parentFormGroup.get('orgLevel').disable();
        this.parentFormGroup.get('orgLevel').setValue(-1);
        this.lbl_includeOrg.infoHide();
      }
    });
  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
      this.claimOrEventYearList = this.helper.claimOrEventYearList;
      this.orgLevelList = this.helper.orgLevelList;
    }
  }

  ngOnDestroy(){
    this.includeOrgLevelSubscription.unsubscribe();
  }

}
