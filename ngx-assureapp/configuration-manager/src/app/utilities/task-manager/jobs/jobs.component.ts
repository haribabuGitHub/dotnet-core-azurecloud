import { Component, Input, OnInit, OnChanges, SimpleChanges, Output, EventEmitter } from '@angular/core';
import { Button, ELookupType, EMethod, EventType, IRequest, MessageService, GridHelper, RowSelectionType } from '@dxc-technology/halstack-angular';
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
  @Input() resources: any;
  @Input() isFormLoaded: boolean = false;
  @Output() onViewStatusClick = new EventEmitter<any>();
  @Output() onSectionClick = new EventEmitter<any>();
  taskDeleteRequest: IRequest = TaskDeleteRequest;
  lookupTypeValues = ELookupType;
  rowSelectionType = RowSelectionType;
  jobType: string;
  selectedRow: any;
  gridInfo: any;
  showGrid: boolean = false;
  gridwidth='';
  gridToolbarList: List<Button>;
  constructor(private helper: TaskManagerHelperService, private messageService: MessageService, private gridHelper: GridHelper) {
    this.taskDeleteRequest.url = this.helper.getUtilityPath('jobs/{jobId}');
  }

  ngOnChanges(changes: SimpleChanges): void {
    if (changes.sectionName && (changes.sectionName.currentValue !== changes.sectionName.previousValue) && changes.sectionName.currentValue && changes.sectionName.currentValue != "") {
      this.jobType = changes.sectionName.currentValue;
      this.loadGridInfo();
    }
  }

  ngOnInit(): void {
    this.setGridToolbar();
  }

  abortJob = () => {
    let rows = this.gridHelper.gridSelectedRows;
    let selectedRowsId = [];
    rows.forEach((row) => { selectedRowsId.push(row['jobId'] != null ? row['jobId'] : '') });
    let allIds = selectedRowsId.filter((item) => item != '').join(',');
    this.helper.abortRunnigJob(allIds).pipe(take(1)).subscribe((response) => {
      this.loadGridInfo();
      this.messageService.Success(this.resources.abortSuccess?.description);
    })
  }

  deleteJob = () => {
    let rows = this.gridHelper.gridSelectedRows;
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

  gridResponse = (ev) => {
    switch (ev.eventtype) {
      case EventType.CLICK:
        if (ev.cell && ev.cell?.colId == "status") {
          this.onViewStatusClick.emit(ev);
        }
        if (ev.cell && ev.cell?.colId == "taskName") {
          this.openJobEditMode(ev);
        }
        break;
    }
  }

  showStatusClick = (ev) => {
    this.onViewStatusClick.emit(ev);
  }

  private setGridToolbar() {
    //let globalResources = this.config.configservice.Resources;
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
    this.gridInfo = this.helper.getGridRequest(this.sectionName);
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
