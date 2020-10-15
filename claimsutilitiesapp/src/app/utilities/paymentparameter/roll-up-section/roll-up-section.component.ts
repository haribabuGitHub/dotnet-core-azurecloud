import { Component, OnInit, Input, OnChanges, SimpleChanges } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { List } from 'immutable';
import { PaymentParameterService } from './../helper.service';

@Component({
  selector: 'app-roll-up-section',
  templateUrl: './roll-up-section.component.html',
  styleUrls: ['./roll-up-section.component.scss']
})
export class RollUpSectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;

  constructor() { }

  ngOnInit() {
    this.parentFormGroup.get('rollUpChecks').valueChanges.subscribe((val) => {
      if (val) {
        this.parentFormGroup.get('showcheckmemoofrolledupchecks').enable();
        this.parentFormGroup.get('useStopPayRollupChecks').enable();
      } else {
        this.parentFormGroup.get('showcheckmemoofrolledupchecks').disable();
        this.parentFormGroup.get('showcheckmemoofrolledupchecks').setValue(false);

        this.parentFormGroup.get('useStopPayRollupChecks').disable();
        this.parentFormGroup.get('useStopPayRollupChecks').setValue(false);
      }
    });
  }

  onChange = () => { };

}
