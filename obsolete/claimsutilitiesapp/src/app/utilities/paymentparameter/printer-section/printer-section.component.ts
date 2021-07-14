import { Component, OnInit, Input, OnChanges, SimpleChanges, ViewChild } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { List } from 'immutable';
import { Subscription} from 'rxjs'

import { PaymentParameterService } from './../helper.service';
import { LabelComponent } from 'dxc-claims-lib/lib/components/label/label.component';

@Component({
  selector: 'app-printer-section',
  templateUrl: './printer-section.component.html',
  styleUrls: ['./printer-section.component.scss']
})
export class PrinterSectionComponent implements OnInit, OnChanges {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;
  @ViewChild('lbl_directToPrinter', {static: true}) lbl_directToPrinter: LabelComponent;
  @ViewChild('lbl_localPrinter', {static: true}) lbl_localPrinter: LabelComponent;

  printerList: List<any>;
  printerPaperBinList: List<any>;
  directToPrinterSubscription:Subscription;
  localPrinterSubscription:Subscription;
  paperbinListSubscription:Subscription = new Subscription();

  constructor(private helper: PaymentParameterService ) { }

  ngOnInit() {
    this.directToPrinterSubscription = this.parentFormGroup.get('directToPrinter').valueChanges.subscribe((val) => {
      if (val) {
        this.parentFormGroup.get('localPrinter').setValue(false);
        this.parentFormGroup.get('printerId').enable();
        this.parentFormGroup.get('paperBinForChecks').enable();
        this.parentFormGroup.get('paperBinForEobs').enable();
        this.lbl_directToPrinter.infoShow();
      } else {
        this.parentFormGroup.get('printerId').disable();
        this.parentFormGroup.get('paperBinForChecks').disable();
        this.parentFormGroup.get('paperBinForEobs').disable();
        this.lbl_directToPrinter.infoHide();
      }
    });

    this.localPrinterSubscription = this.parentFormGroup.get('localPrinter').valueChanges.subscribe((val) => {
      if (val) {
        this.parentFormGroup.get('directToPrinter').setValue(false);
        this.parentFormGroup.get('printerId').disable();
        this.parentFormGroup.get('paperBinForChecks').disable();
        this.parentFormGroup.get('paperBinForEobs').disable();
        this.lbl_localPrinter.infoShow();
      } 
    });
  }

  getPaperBin(val)
  {
    let printerName = this.printerList.filter(({ value }) => value == val);
    if((printerName as any).length > 0)
      this.parentFormGroup.get('printerName').setValue(printerName[0].label);

    this.paperbinListSubscription = this.helper.getPaperbinList(printerName[0].label).subscribe((response) => {
        this.printerPaperBinList = response;
        if(response.length > 0){
          this.parentFormGroup.get('paperBinForChecks').setValue(response[0].value);
          this.parentFormGroup.get('paperBinForEobs').setValue(response[0].value);
        }
      });
  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
      this.printerList = this.helper.printerOptions;
      this.printerPaperBinList = this.helper.printerPaperBinOptions;
      if((this.helper.printerPaperBinOptions as any).length == 1){
        this.parentFormGroup.get('paperBinForChecks').setValue(this.helper.printerPaperBinOptions[0].value);
        this.parentFormGroup.get('paperBinForEobs').setValue(this.helper.printerPaperBinOptions[0].value);
      }
    }
  }

  ngOnDestroy() {
    this.directToPrinterSubscription.unsubscribe();
    this.localPrinterSubscription.unsubscribe();
    this.paperbinListSubscription.unsubscribe();
  }

}
