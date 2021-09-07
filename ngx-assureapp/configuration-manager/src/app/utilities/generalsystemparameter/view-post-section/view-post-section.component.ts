import { GeneralsystemparameterService } from './../helper.service';
import {tpacodemappingURL, tpacodemappingdeleteURL, IRequest, EMethod } from '@dxc-technology/halstack-angular';
import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input, ViewChild, OnDestroy } from '@angular/core';
import { DxcLabelComponent } from '@dxc-technology/halstack-angular';
import { takeUntil } from 'rxjs/operators';
import { Subject } from 'rxjs';

const TPAReq: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

const TPACreateReq: IRequest = {
  url: '',
  methodtype: EMethod.PUT
};

const TPADeleteRequest: IRequest = {
  url: '',
  methodtype: EMethod.DELETE
};

interface tableData {
  id: number,
  TPASystemName: string
}

const CUSTOMER_DATA: tableData[] = [
  { id: 1, TPASystemName: 'Ratnesh' },
  { id: 2, TPASystemName: 'Zing' },
  { id: 3, TPASystemName: 'Greg' },
  { id: 4, TPASystemName: 'Sana' },
  { id: 5, TPASystemName: 'Neha' },
  { id: 6, TPASystemName: 'Kiran' },
  { id: 7, TPASystemName: 'John' },
  { id: 8, TPASystemName: 'Engliue' },
  { id: 9, TPASystemName: 'Marina' },
  { id: 10, TPASystemName: 'Vivek' },
];


@Component({
  selector: 'app-view-post-section',
  templateUrl: './view-post-section.component.html',
  styleUrls: ['./view-post-section.component.scss']
})
export class ViewPostSectionComponent implements OnInit, OnDestroy {
  @ViewChild('lbl_rmxVPEnable', {static: true}) rmxVPEnable: DxcLabelComponent;
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;

  tpaReq: IRequest = TPAReq;
  tpaCreateReq: IRequest = TPACreateReq;
  tpadeleteRequest: IRequest = TPADeleteRequest;


  private dataLoaded: boolean;
  private tableData: any;
  private yourMessage = [];
  getRmxVpEnable: Subject<boolean> = new Subject();

  constructor(private helper: GeneralsystemparameterService) {

    let url = '';

    const tpaURL = this.tpaReq.url;
    this.tpaReq.url = this.helper.getUtilityPath(tpacodemappingURL);
    const tpaCreateReq = this.tpaCreateReq.url;
    this.tpaCreateReq.url = this.helper.getUtilityPath(tpacodemappingURL);
    const tpadeleteRequest = this.tpadeleteRequest.url;
    this.tpadeleteRequest.url = this.helper.getUtilityPath(tpacodemappingdeleteURL);
  }

  ngOnInit() {
    this.tableData = CUSTOMER_DATA;
    this.dataLoaded = true;


    if (this.parentFormGroup.get('rmxVPEnable').value) {
      this.parentFormGroup.get('vpapiurl').enable();
      this.parentFormGroup.get('vpAuthToken').enable();

    }
    else {
      this.parentFormGroup.get('vpapiurl').disable();
      this.parentFormGroup.get('vpAuthToken').disable();

    }



    this.parentFormGroup.get('rmxVPEnable').valueChanges.pipe(takeUntil(this.getRmxVpEnable)).subscribe((val) => {
      if (val) {
        this.rmxVPEnable.infoShow();
        this.parentFormGroup.get('vpapiurl').enable();
        this.parentFormGroup.get('vpAuthToken').enable();
      } else {
        this.rmxVPEnable.infoHide();
        this.parentFormGroup.get('vpapiurl').disable();
        this.parentFormGroup.get('vpAuthToken').disable();

      }

    });


  }
  ngOnDestroy(): void{
    this.getRmxVpEnable.next();
    this.getRmxVpEnable.complete();
  }



}

