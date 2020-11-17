import { Component, OnInit, Input, OnChanges, SimpleChanges,ViewChild } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { Subscription } from 'rxjs';
import {LobparametersetupService} from './../helper.service';
import { LabelComponent } from 'dxc-claims-lib/lib/components/label/label.component';

@Component({
  selector: 'app-automailmerge-printing-section',
  templateUrl: './automailmerge-printing-section.component.html',
  styleUrls: ['./automailmerge-printing-section.component.scss']
})
export class AutomailmergePrintingSectionComponent implements OnInit {
  printerList: any;
  paperBinList: any;
  paperbinListSubscription:Subscription;
  directToPrinterSubscription:Subscription;

  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;
  @ViewChild('lbl_directToPrinter', {static: true}) lbl_directToPrinter: LabelComponent;
  
  constructor(private helper: LobparametersetupService) { }

  ngOnInit() {
    if(this.parentFormGroup.get('directToPrinter').value){
      this.parentFormGroup.get('printerName').enable();
      this.parentFormGroup.get('paperBinForLetters').enable();
    }
    else
    {
      this.parentFormGroup.get('printerName').disable();
      this.parentFormGroup.get('paperBinForLetters').disable();
    }

    this.directToPrinterSubscription = this.parentFormGroup.get('directToPrinter').valueChanges.subscribe((val) => {
      if (val !== undefined && val) {
        this.parentFormGroup.get('printerName').enable();
        this.parentFormGroup.get('paperBinForLetters').enable();
      this.lbl_directToPrinter.infoShow();
      }
      else
      {
        this.parentFormGroup.get('printerName').disable();
        this.parentFormGroup.get('paperBinForLetters').disable();
      this.lbl_directToPrinter.infoHide();
      }
    });
  }

  getPaperBin(val)
  {
    var printerName = this.printerList.filter(({ value }) => value == val)
    if((printerName as any).length > 0)
    this.parentFormGroup.get('printerName').setValue(printerName[0].label);
    this.paperbinListSubscription = this.helper.getPaperbinList(printerName[0].label).subscribe((response) => {
        this.paperBinList = response;
        if(response.length > 0){
          this.parentFormGroup.get('paperBinForLetters').setValue(response[0].value);
        }
      });
  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
      this.printerList = this.helper.printerList;
      this.paperBinList = this.helper.paperBinList;
    }
  }

  ngOnDestroy() {
    if(this.paperbinListSubscription)
    this.paperbinListSubscription.unsubscribe();
    this.directToPrinterSubscription.unsubscribe();
  }

}
