import { Component, OnInit, Input, OnChanges, SimpleChanges } from '@angular/core';
import { FormGroup } from '@angular/forms';
import {LobparametersetupService} from './../helper.service';

@Component({
  selector: 'app-includein-claimid-section',
  templateUrl: './includein-claimid-section.component.html',
  styleUrls: ['./includein-claimid-section.component.scss']
})
export class IncludeinClaimidSectionComponent implements OnInit {

  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;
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
    }

    this.parentFormGroup.get('includeOrg').valueChanges.subscribe((val) => {
      if (val !== undefined && val) {
        this.parentFormGroup.get('orgLevel').enable();
      }
      else
      {
        this.parentFormGroup.get('orgLevel').disable();
      }
    });
  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
      this.claimOrEventYearList = this.helper.claimOrEventYearList;
      this.orgLevelList = this.helper.orgLevelList;
    }
  }

}
