import { GeneralsystemparameterService } from './../helper.service';
import { IRequest, EMethod } from 'assureclaims-common';
import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input } from '@angular/core';
import { tpacodemappingURL, tpacodemappingdeleteURL } from 'src/app/core/services/service-resource.constant';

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
export class ViewPostSectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: { [key: string]: string };

  tpaReq: IRequest = TPAReq;
  tpaCreateReq: IRequest = TPACreateReq;
  tpadeleteRequest: IRequest = TPADeleteRequest;

  message = {
    deleteSuccess: 'Deleted Successfully',
    saveSuccess: 'Saved Successfully',
    tpaSystemName: 'TPA System Name',
    tpaName: 'TPA Name',
    Actions: 'Actions'
  }

  private dataLoaded: boolean;
  private tableData: any;
  private yourMessage = [];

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


    if(this.parentFormGroup.get('rmxVPEnable').value)
    {
      this.parentFormGroup.get('vpapiurl').enable();
      this.parentFormGroup.get('vpAuthToken').enable();

    }
    else{
      this.parentFormGroup.get('vpapiurl').disable();
      this.parentFormGroup.get('vpAuthToken').disable();

    }

    if(this.parentFormGroup.get('useCDTIntegration').value)
    {
      this.parentFormGroup.get('cdtIntegrationURL').enable();
      
    }
    else{
      this.parentFormGroup.get('cdtIntegrationURL').disable();
      

    }

    this.parentFormGroup.get('useCDTIntegration').valueChanges.subscribe((val) => {
      if (val) {
        this.parentFormGroup.get('cdtIntegrationURL').enable();
      }
      else{
        this.parentFormGroup.get('cdtIntegrationURL').disable();

      }

    });

    this.parentFormGroup.get('rmxVPEnable').valueChanges.subscribe((val) => {
      if (val) {
        this.parentFormGroup.get('vpapiurl').enable();
        this.parentFormGroup.get('vpAuthToken').enable();
      }
      else{
        this.parentFormGroup.get('vpapiurl').disable();
        this.parentFormGroup.get('vpAuthToken').disable();

      }

    });


  }


  private action(row: any) {
    if (row.operation === 'updated') {
      ///this.update(row); // This is your update call to API
      this.yourMessage.push('success', 'updated successfully') // Show update success notification
      this.yourMessage = []; // make sure you empty it
    }

    if (row.operation === 'deleted') {
      ///this.delete(row.id); // This is your delete call to API
      this.yourMessage.push('success', 'deleted successfully') // Show delete success notification
      this.yourMessage = []; // make sure you empty it
    }
  }

}
