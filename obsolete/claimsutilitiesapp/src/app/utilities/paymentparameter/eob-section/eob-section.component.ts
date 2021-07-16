import { Component, OnInit, Input, OnChanges, SimpleChanges, ViewChild } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { List } from 'immutable';
import { PaymentParameterService } from './../helper.service';
import { LabelComponent } from 'dxc-claims-lib/lib/components/label/label.component';
import { Subscription } from 'rxjs';

@Component({
  selector: 'app-eob-section',
  templateUrl: './eob-section.component.html',
  styleUrls: ['./eob-section.component.scss']
})
export class EobSectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;
  eobSubscription: Subscription;

  @ViewChild('lbl_printEOBStub', {static: true}) lbl_printEOBStub: LabelComponent;

  constructor() { }

  ngOnInit() {
    this.eobSubscription = this.parentFormGroup.get('printEOBStub').valueChanges.subscribe((val) => {
      if (val) {
        this.parentFormGroup.get('rollUpChecks').disable();
        this.parentFormGroup.get('rollUpChecks').setValue(false);
        this.parentFormGroup.get('showcheckmemoofrolledupchecks').disable();
        this.parentFormGroup.get('showcheckmemoofrolledupchecks').setValue(false);

        this.parentFormGroup.get('useStopPayRollupChecks').disable();
        this.parentFormGroup.get('useStopPayRollupChecks').setValue(false);
        this.lbl_printEOBStub.infoShow();
      } else {
        this.parentFormGroup.get('rollUpChecks').enable();
        this.lbl_printEOBStub.infoHide();
      }
    });
  }

  onChange = () => { };

  ngOnDestroy() {
    this.eobSubscription.unsubscribe();
  }
  
}
