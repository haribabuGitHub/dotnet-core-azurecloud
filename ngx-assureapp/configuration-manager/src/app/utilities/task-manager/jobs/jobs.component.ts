import { Component, Input, OnInit, OnChanges, SimpleChanges, Output, EventEmitter } from '@angular/core';
import { Button, ELookupType, EMethod, EventType, IRequest, MessageService, GridHelper, RowSelectionType,DxcConfirmationDialogService } from '@dxc-technology/halstack-angular';
import { List } from 'immutable';
import { take } from 'rxjs/operators';
import { TaskManagerHelperService } from '../helper.service';

const TaskDeleteRequest: IRequest = {
  url: '',
  methodtype: EMethod.DELETE
};
@Component({
  selector: 'app-jobs',
  templateUrl: './jobs.component.html',
  styleUrls: ['./jobs.component.scss']
})
export class JobsComponent implements OnInit, OnChanges {
  @Input() sectionName: string = '';
  @Input() sectionId: string = '';
  resources: any;
  @Input() isFormLoaded: boolean = false;
  @Input() isPermissionEnabled: boolean;
  @Output() onViewStatusClick = new EventEmitter<any>();
  @Output() onSectionClick = new EventEmitter<any>();
  taskDeleteRequest: IRequest = TaskDeleteRequest;
  lookupTypeValues = ELookupType;
  rowSelectionType = RowSelectionType;
  jobType: string;
  jobId:string;
  selectedRow: any;
  gridInfo: any;
  showGrid: boolean = false;
  isEnabled:boolean=false;
  gridwidth='';
  gridToolbarList: List<Button>;
  constructor(private helper: TaskManagerHelperService, private messageService: MessageService, private gridHelper: GridHelper,private confirmationDialogService: DxcConfirmationDialogService) {
    this.taskDeleteRequest.url = this.helper.getUtilityPath('jobs/{jobId}');
  }

  ngOnChanges(changes: SimpleChanges): void {
    if (changes.sectionName && (changes.sectionName.currentValue !== changes.sectionName.previousValue) && changes.sectionName.currentValue && changes.sectionName.currentValue != "") {
      this.jobType = changes.sectionName.currentValue;
      this.jobId = this.sectionId;
      this.loadGridInfo();
    }
    if(this.isPermissionEnabled==true){
       this.isEnabled = true;
    }
  }

  ngOnInit(): void {
    this.setGridToolbar();
  }

  abortJob = () => {
    this.resources = this.helper.resources;
    let rows = this.gridHelper.gridSelectedRows;
    if( rows !=null && rows.size>0)
    {
      let validRowsId = [];
      rows.forEach((row) => { validRowsId.push(row['dataIntegratorJob'] != null ? row['dataIntegratorJob'] : '') });
      if(validRowsId.filter((item) => item == 'True').length >0)
      {
        this.messageService.Error(this.resources.dataIntegratorAbort?.description);
      }
      else{
        const options = {
          title: this.resources.hdrconfirm?.description,
          message: this.resources.confirmtxt?.description,
          cancelText: this.resources.btncancel?.description,
          confirmText: this.resources.btnok?.description,
          dialogwidth: '60vw'
        };
        this.confirmationDialogService.confirm(options);
        this.confirmationDialogService.confirmed().pipe(take(1)).subscribe((response) => {
          if (response) {
            let rows = this.gridHelper.gridSelectedRows;
            let selectedRowsId = [];
            rows.forEach((row) => { selectedRowsId.push(row['jobId'] != null ? row['jobId'] : '') });
            let allIds = selectedRowsId.filter((item) => item != '').join(',');
            this.helper.abortRunnigJob(allIds).pipe(take(1)).subscribe((response) => {
              this.loadGridInfo();
              this.messageService.Success(this.resources.abortSuccess?.description);
            })
          }
        })
      }
    }
    else
    {
      this.messageService.Error(this.resources.abortmessage?.description);
    }
  }

  deleteJob = () => {
    this.resources = this.helper.resources;
    let rows = this.gridHelper.gridSelectedRows;
    if(rows !=null && rows.size>0)
    {
      const options = {
        title: this.resources.hdrconfirm?.description,
        message: this.resources.confirmtxt?.description,
        cancelText: this.resources.btncancel?.description,
        confirmText: this.resources.btnok?.description,
        dialogwidth: '60vw'
      };
      this.confirmationDialogService.confirm(options);
      this.confirmationDialogService.confirmed().pipe(take(1)).subscribe((response) => {
        if (response) {
          
          let selectedRowsId = [];
          rows.forEach((row) => { selectedRowsId.push(row['scheduleId'] != null ? row['scheduleId'] : '') });
          let allIds = selectedRowsId.filter((item) => item != '').join(',');
          if (selectedRowsId.length > 0) {
            this.helper.deleteJob(allIds).pipe(take(1)).subscribe((response) => {
              if (response) {
                this.loadGridInfo();
                this.messageService.Success(this.resources.deleteSuccess?.description);
              }
            })
          }
        }
      })
    }
    else
    {
      this.messageService.Error(this.resources.deletemessage?.description);
    }
  }

  gridResponse = (ev) => {
    switch (ev.eventtype) {
      case EventType.CLICK:
        if (ev.cell && ev.cell?.colId == "status") {
          this.onViewStatusClick.emit(ev);
        }
        if (ev.cell && ev.cell?.colId == "name") {
          this.openJobEditMode(ev);
        }
        if (ev.cell && ev.cell?.colId == "jobFiles") {
          this.downloadJobFiles(ev);
        }
        break;
    }
  }

  private downloadJobFiles(ev) {
    var jobId =ev.data?.jobId;

      this.helper.downloadJobFiles(jobId).pipe(take(1)).subscribe((response: any) => {
          var fileBase64 = response.reportbase64;
          const source = `data:application/octet-stream;base64,${fileBase64}`;
          const link = document.createElement("a");
          link.href = source;
          link.download = `${response.fileName}`
          link.click();
          link.remove();
        });
  }

  showStatusClick = (ev) => {
    this.onViewStatusClick.emit(ev);
  }

  private setGridToolbar() {
    this.gridToolbarList = List<Button>([
    {   
      rel: 'delete',
      title: 'this.config.configservice.Resources?.gridRowDelete?.description',
      iconName: 'delete',
      label: 'this.config.configservice.Resources?.gridRowDelete?.description',
      request: this.taskDeleteRequest,
      order: 3,
      accessKey: "d"
    },
    {   
      rel: 'reload',
      title: 'this.config.configservice.Resources?.tltrefresh?.description',
      iconName: 'restore',
      label: 'this.config.configservice.Resources?.tltrefresh?.description',
      order: 4,
      accessKey: "r"
    }]);
  }

  private loadGridInfo() {
    this.gridInfo = this.helper.getGridRequest(this.sectionName,this.sectionId);
    this.showGrid = false;

    setTimeout(() => {
      this.showGrid = true;
      this.gridInfo.type = this.lookupTypeValues.MULTI;
      this.gridInfo.selectiontype = this.lookupTypeValues.MULTI;
      if(this.sectionName =="running")
      {
        this.gridInfo.selectiontype = this.lookupTypeValues.SINGLE;
      }
      
    }, 100);
  }

  private openJobEditMode(ev) {
    if (ev) {
      ev.tabIndex = 2;
      this.onSectionClick.emit(ev);
    }
  }
}
