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
  OshareportsService
} from './helper.service'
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

const OshareportsGetReq: IRequest = {
  url: '',
  methodtype: EMethod.GET
};


const OshareportsDeleteRequest: IRequest = {
  url: '',
  methodtype: EMethod.DELETE
};

@Component({
  selector: 'app-oshareports',
  templateUrl: './oshareportqueue.component.html',
  styleUrls: ['./oshareportqueue.component.scss']
})
export class OshaReportComponent implements OnInit, OnDestroy {
  @ViewChild('crudgridcomponent', { static: false }) crudGridComponent: DxcCrudTableComponent;
  oshareportqueueForm: FormGroup;
  oshareportsGetReq: IRequest = OshareportsGetReq;
  message: { [key: string]: string };
  oshareportsDeleteRequest: IRequest = OshareportsDeleteRequest;
  resources: any;
  elem:any;
  resourceSubscription: Subscription;
  dataSubscription: Subscription;
  allowUpdate: boolean = false;
  columns: Array<string>;
  gridToolbarList: List<Button>;
  formatColumns: {} = {};
  styleColumns :{}=null;
  oshareportPageId = 1006;

  constructor(private helper: OshareportsService, private messageService: MessageService, private config: ConfigurationsetupService, private fb: FormBuilder) {
    this.oshareportsGetReq.url = this.helper.getUtilityPath('oshareportsqueue')
    this.oshareportsDeleteRequest.url = this.helper.getUtilityPath('oshareportsqueue/{jobId}');
    this.formatColumns = {
      'jobName': {
        'type': 'button'
      },
      'jobStatus': {
        "type": "safe",
        "format": "html"
      }
    };
    this.styleColumns = {
      'jobStatus': {
        "style":"min-width:300px; display:inline-block"
      },
      'jobName': {
        "class": "crud-link-btn"
      }
    };

    this.dataSubscription = this.helper.GetOshaReportsqueuePermission().pipe(take(1)).subscribe((response: any) => {
      if (response._options && response._options.links) {
        response._options.links.forEach(element => {
          if (element && element.rel && element.rel.toLowerCase() === 'delete' && element.method == 'DELETE') {            
            this.setGridToolbar();
          }
        });
      }
    });
  }

  ngOnInit(): void {
    this.columns = ['jobName', 'jobDesc','startDate','jobStatus','user','outputType','outputPath'];
    this.oshareportqueueForm = this.fb.group({
      oshaReportsSetups: new FormControl('')
    });

    this.resourceSubscription = this.helper.getResource(this.oshareportPageId).pipe(take(1)).subscribe((data: any) => {
      this.resources = data._embedded.pageResources;
      this.message = {
        deleteSuccess: this.resources.alrtdelete.description,
        appheader: this.resources.lblHeader.description,
        accordheader: this.resources.lblaccordhead.description,
        jobName: this.resources.lblcoljob.description,
        jobDesc: this.resources.lblcoljobdesc.description,
        outputPath: this.resources.lblcolpath.description,
        jobStatus: this.resources.lblcolstatus.description,
        startDate: this.resources.lblcolstrtdate.description,
        outputType: this.resources.lblcoltype.description,
        user: this.resources.lblcoluser.description,
        tlpdelete: this.resources.lbltlpdelete.description,
        tlprefresh: this.resources.lbltlprefresh.description,
        tlpselectall: this.resources.lbltlpselect.description,
      }
    });
  }

  ngOnDestroy(): void {
    this.resourceSubscription.unsubscribe();
    this.dataSubscription.unsubscribe();
  }

  gridEventHandler(gridArg) {
    var jobId =gridArg.jobId;
    var filetype=gridArg.outputType;
    var outputFileName = gridArg.outputPathURL.split("&file=");
    outputFileName = outputFileName[outputFileName.length - 1];
      this.helper.DwnloadReportsqueue(jobId,outputFileName).pipe(take(1)).subscribe((response: any) => {
          var fileBase64 = response.reportbase64;
          const source = `data:application/octet-stream;base64,${fileBase64}`;
          const link = document.createElement("a");
          link.href = source;
          link.download = `${response.reportName}.${filetype}`
          link.click();
          link.remove();
        });
  }

  jobName: ITextInputProperties = {
    theme: 'light',
    valueProperty: 'jobName',
    margin: '',
    size: '',
    maxLength: 9,
    disabled: false,
    readonly: false,
    multiline: false,
    label: 'jobName',
    style: '',
    visible: true,
    required: true,
    name: 'jobName',
    fieldType: EFieldsType.textInput,
    assistiveText: 'jobName',
    columnSize: DefaultColumnSize
  };

  jobDesc: ITextInputProperties = {
    theme: 'light',
    valueProperty: 'jobDesc',
    margin: '',
    size: '',
    maxLength: 9,
    disabled: false,
    readonly: false,
    multiline: false,
    label: 'jobDesc',
    style: '',
    visible: true,
    required: true,
    name: 'jobDesc',
    fieldType: EFieldsType.textInput,
    assistiveText: 'jobDesc',
    columnSize: DefaultColumnSize
  };

  startDate: ITextInputProperties = {
    theme: 'light',
    valueProperty: 'startDate',
    margin: '',
    size: '',
    maxLength: 9,
    disabled: false,
    readonly: false,
    multiline: false,
    label: 'startDate',
    style: '',
    visible: true,
    required: true,
    name: 'startDate',
    fieldType: EFieldsType.textInput,
    assistiveText: 'startDate',
    columnSize: DefaultColumnSize
  };
  jobStatus: ITextInputProperties = {
    theme: 'light',
    valueProperty: 'jobStatus',
    margin: '',
    size: '',
    maxLength: 9,
    disabled: false,
    readonly: false,
    multiline: false,
    label: 'jobStatus',
    style: '',
    visible: true,
    required: true,
    name: 'jobStatus',
    fieldType: EFieldsType.textInput,
    assistiveText: 'jobStatus',
    columnSize: DefaultColumnSize
  };
  user: ITextInputProperties = {
    theme: 'light',
    valueProperty: 'user',
    margin: '',
    size: '',
    maxLength: 9,
    disabled: false,
    readonly: false,
    multiline: false,
    label: 'user',
    style: '',
    visible: true,
    required: true,
    name: 'user',
    fieldType: EFieldsType.textInput,
    assistiveText: 'user',
    columnSize: DefaultColumnSize,
  };
  outputType: ITextInputProperties = {
    theme: 'light',
    valueProperty: 'outputType',
    margin: '',
    size: '',
    maxLength: 9,
    disabled: false,
    readonly: false,
    multiline: false,
    label: 'outputType',
    style: '',
    visible: true,
    required: true,
    name: 'outputType',
    fieldType: EFieldsType.textInput,
    assistiveText: 'outputType',
    columnSize: DefaultColumnSize
  };
  outputPath: ITextInputProperties = {
    theme: 'light',
    valueProperty: 'outputPath',
    margin: '',
    size: '',
    maxLength: 9,
    disabled: false,
    readonly: false,
    multiline: false,
    label: 'outputPath',
    style: '',
    visible: true,
    required: true,
    name: 'outputPath',
    fieldType: EFieldsType.textInput,
    assistiveText: 'outputPath',
    columnSize: DefaultColumnSize
  };
  upsertFields: List<IFieldsBaseProperties> = List([
    this.jobName, 
    this.jobDesc,
    this.startDate,
    this.jobStatus,
    this.user,
    this.outputType,
    this.outputPath
  ]);
  
  private setGridToolbar() {
    this.gridToolbarList = List<Button>([
    {   
      rel: 'delete',
      title: this.config.configservice.Resources?.gridRowDelete?.description,
      iconName: 'delete',
      label: this.config.configservice.Resources?.gridRowDelete?.description,
      request: this.oshareportsDeleteRequest,
      order: 2,
      accessKey: "d"
    },
    {   
      rel: 'reload',
      title: this.config.configservice.Resources?.tltrefresh?.description,
      iconName: 'restore',
      label: this.config.configservice.Resources?.tltrefresh?.description,
      order: 3,
      accessKey: "r"
    }]);
  }
}

