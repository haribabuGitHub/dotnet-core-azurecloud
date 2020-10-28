import { Component, OnInit, Input, OnChanges, SimpleChanges } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { Subscription } from 'rxjs';
import {LobparametersetupService} from './../helper.service';

@Component({
  selector: 'app-automailmerge-printing-section',
  templateUrl: './automailmerge-printing-section.component.html',
  styleUrls: ['./automailmerge-printing-section.component.scss']
})
export class AutomailmergePrintingSectionComponent implements OnInit {
  printerList: any;
  paperBinList: any;
  paperbinListSubscription:Subscription;

  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;
  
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

    this.parentFormGroup.get('directToPrinter').valueChanges.subscribe((val) => {
      if (val !== undefined && val) {
        this.parentFormGroup.get('printerName').enable();
        this.parentFormGroup.get('paperBinForLetters').enable();
      }
      else
      {
        this.parentFormGroup.get('printerName').disable();
        this.parentFormGroup.get('paperBinForLetters').disable();
      }
    });
  }

  getPaperBin(val)
  {
    var printerName = this.printerList.filter(({ value }) => value == val)
    this.paperbinListSubscription = this.helper.getPaperbinList(printerName[0].label).subscribe((response) => {
        this.paperBinList = response;
      });
  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
      this.printerList = this.helper.printerList;
      this.paperBinList = this.helper.paperBinList;
    }
  }

  ngOnDestroy() {
    this.paperbinListSubscription.unsubscribe();
  }

}
