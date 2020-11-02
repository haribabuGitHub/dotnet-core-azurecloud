import { Component, OnInit, Input, OnChanges, SimpleChanges } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { List } from 'immutable';
import { Subscription} from 'rxjs'

import { PaymentParameterService } from './../helper.service';

@Component({
  selector: 'app-printer-section',
  templateUrl: './printer-section.component.html',
  styleUrls: ['./printer-section.component.scss']
})
export class PrinterSectionComponent implements OnInit, OnChanges {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;

  printerList: List<any>;
  printerPaperBinList: List<any>;
  directToPrinterSubscription:Subscription;
  localPrinterSubscription:Subscription;

  constructor(private helper: PaymentParameterService ) { }

  ngOnInit() {
    this.directToPrinterSubscription = this.parentFormGroup.get('directToPrinter').valueChanges.subscribe((val) => {
      if (val) {
        this.parentFormGroup.get('localPrinter').setValue(false);
        this.parentFormGroup.get('printerId').enable();
        this.parentFormGroup.get('paperBinForChecks').enable();
        this.parentFormGroup.get('paperBinForEobs').enable();
      } else {
        this.parentFormGroup.get('printerId').disable();
        this.parentFormGroup.get('paperBinForChecks').disable();
        this.parentFormGroup.get('paperBinForEobs').disable();
      }
    });

    this.localPrinterSubscription = this.parentFormGroup.get('localPrinter').valueChanges.subscribe((val) => {
      if (val) {
        this.parentFormGroup.get('directToPrinter').setValue(false);
        this.parentFormGroup.get('printerId').disable();
        this.parentFormGroup.get('paperBinForChecks').disable();
        this.parentFormGroup.get('paperBinForEobs').disable();
      } 
    });
  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
      this.printerList = this.helper.printerOptions;
      this.printerPaperBinList = this.helper.printerPaperBinOptions;
    }
  }

  ngOnDestroy() {
    this.directToPrinterSubscription.unsubscribe();
    this.localPrinterSubscription.unsubscribe();
  }

}
