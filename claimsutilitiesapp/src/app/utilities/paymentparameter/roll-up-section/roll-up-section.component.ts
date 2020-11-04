import { Component, OnInit, Input, ViewChild } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { Subscription} from 'rxjs'

import { LabelComponent } from 'dxc-claims-lib/lib/components/label/label.component';

@Component({
  selector: 'app-roll-up-section',
  templateUrl: './roll-up-section.component.html',
  styleUrls: ['./roll-up-section.component.scss']
})
export class RollUpSectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;
  @ViewChild('lbl_rollUpChecks', {static: true}) lbl_rollUpChecks: LabelComponent;

  rollUpChecksSubscription:Subscription;

  constructor() { }

  ngOnInit() {
    this.rollUpChecksSubscription = this.parentFormGroup.get('rollUpChecks').valueChanges.subscribe((val) => {
      if (val) {
        this.parentFormGroup.get('showcheckmemoofrolledupchecks').enable();
        this.parentFormGroup.get('useStopPayRollupChecks').enable();
        this.lbl_rollUpChecks.infoShow();
      } else {
        this.parentFormGroup.get('showcheckmemoofrolledupchecks').disable();
        this.parentFormGroup.get('showcheckmemoofrolledupchecks').setValue(false);

        this.parentFormGroup.get('useStopPayRollupChecks').disable();
        this.parentFormGroup.get('useStopPayRollupChecks').setValue(false);
        this.lbl_rollUpChecks.infoHide();
      }
    });
  }

  onChange = () => { };

  ngOnDestroy() {
    this.rollUpChecksSubscription.unsubscribe();
  }

}
