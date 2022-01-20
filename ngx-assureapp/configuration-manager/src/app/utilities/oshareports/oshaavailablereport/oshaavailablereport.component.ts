import {
  MessageService,
  IRequest,
  EMethod,
  IFieldsBaseProperties,
  EFieldsType,
  DxcCrudTableComponent,
  DefaultColumnSize,
  ConfigurationsetupService,
  Button,
  ITextInputProperties
} from '@dxc-technology/halstack-angular'; 

import {
  FormGroup,
  FormBuilder,
  FormControl
} from '@angular/forms';
import {
  Component,
  OnDestroy,
  OnInit,
  ViewChild
} from '@angular/core';
import {
  List
} from 'immutable';
import {
  Subscription
} from 'rxjs';
import { take } from 'rxjs/operators';
import { OshareportsService } from '../helper.service';

const OshaavailablereportsGetReq: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

@Component({
  selector: 'app-oshareports',
  templateUrl: './oshaavailablereport.component.html',
  styleUrls: ['../oshareportqueue.component.scss']
})
export class OshaAvailableReportComponent implements OnInit, OnDestroy {
  @ViewChild('crudgridcomponent', { static: false }) crudGridComponent: DxcCrudTableComponent;
  oshaavailablereportForm: FormGroup;
  oshaavailablereportsGetReq: IRequest = OshaavailablereportsGetReq;
  message: { [key: string]: string };
  resources: any;
  elem:any;
  resourceSubscription: Subscription;
  columns: Array<string>;
  gridToolbarList: List<Button>;
  formatColumns: {} = {};
  styleColumns :{}=null;
  oshaavailablereportPageId = 1008;

  constructor(private helper: OshareportsService, private messageService: MessageService, private config: ConfigurationsetupService, private fb: FormBuilder) {
    this.oshaavailablereportsGetReq.url = this.helper.getUtilityPath('oshaavailablereports')
    this.formatColumns = {
      'reportName': {
        'type': 'button'
      }
    };
    this.styleColumns = {
      
      'reportName': {
        "class": "crud-link-btn"
      }
    };

  }

  ngOnInit(): void {
    this.columns = ['reportName', 'reportDesc'];
    this.oshaavailablereportForm = this.fb.group({
      availableReportList: new FormControl('')
    });

    this.resourceSubscription = this.helper.getResource(this.oshaavailablereportPageId).pipe(take(1)).subscribe((data: any) => {
      this.resources = data._embedded.pageResources;
      this.message = {
        reportName: this.resources.lblcolreport?.description,
        reportDesc: this.resources.lblcolreportdesc?.description
      }
    });
  }

  ngOnDestroy(): void {
    this.resourceSubscription.unsubscribe();
  }

  gridEventHandler(gridArg) {
    var reportId =gridArg.reportId;
    this.helper.DownloadAvailableReport(reportId).pipe(take(1)).subscribe((response: any) => {
          var fileBase64 = response.reportXml;
          const source = `data:application/octet-stream;base64,${fileBase64}`;
          const link = document.createElement("a");
          link.href = source;
          link.download = `${'OshaReport'}.${'xml'}`
          link.click();
          link.remove(); 
        });
  }
  
}

