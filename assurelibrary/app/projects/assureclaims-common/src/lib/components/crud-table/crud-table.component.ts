import { ConfirmationDialogService } from './../confirmation-dialog/confirmation-dialog.service';
import { ConfigurationsetupService } from './../../services/startup/configurationsetup.service';
import { FormGroup, FormControl, FormBuilder, Validators } from '@angular/forms';
import { MessageService } from './../../services/toaster/message.service';
import { IRequest } from './../../models/startup/configuration.model';
import { Component, OnInit, Input, Output, EventEmitter, ViewChild, ElementRef } from '@angular/core';
import { MatPaginator, MatTableDataSource, MatDialog, MAT_DIALOG_DATA, MatSort } from '@angular/material';
import { animate, state, style, transition, trigger } from '@angular/animations';
import { CrudTableService } from '../../services/crud-table/crud-table.service';

@Component({
  selector: 'assureclaims-common-crud-table',
  templateUrl: './crud-table.component.html',
  styleUrls: ['./crud-table.component.scss'],
  providers: [CrudTableService],
  animations: [
    trigger('detailExpand', [
      state('collapsed', style({ height: '0px', minHeight: '0' })),
      state('expanded', style({ height: '*' })),
      transition('expanded <=> collapsed', animate('225ms cubic-bezier(0.4, 0.0, 0.2, 1)')),
    ]),
  ],
})
export class AssureCrudTableComponent implements OnInit {
  @Input() data: any;
  @Input() columns: any
  @Input() editableColumns: any;
  @Input() dateColumns: any;
  @Input() requiredField: string[];
  @Input() allowpagination = false;
  @Input() pageSizeOptions: [string];
  @Input() notification: any;
  @Input() searchable: boolean;
  @Input() maxChar: number;
  @Input() sourceRequest: IRequest;
  @Input() deleteRequest: IRequest;
  @Input() editRequest: IRequest;
  @Input() createRequest: IRequest;
  @Input() allowserverSideRequest = false;
  @Input() isAddRequired = false;
  @Input() isEditRequired = false;
  @Input() isDeleteRequired = false;
  @Input() uniqueIdentifier = '';
  @Input() resource: { [key: string]: string };
  //Child to Parent
  @Output() action = new EventEmitter<any>();

  @ViewChild(MatPaginator, { read: ElementRef, static: false }) paginator: MatPaginator;
  @ViewChild(MatSort, { read: ElementRef, static: false }) sort: MatSort;



  public crudOpertaionForm: FormGroup;
  displayedColumns: string[] = null
  editableFields = [];
  dateFields = [];
  paginationOptions = [];
  k: number;
  rowData: any;
  isSearchable: boolean;
  selectedRowIndex: number = -1;
  maxCharsInColumn: number;
  message: string;
  isEnabled: boolean;
  expandedElement = null;
  loaded = false;
  dataSource = new MatTableDataSource(null);
  globalResource: { [key: string]: string };

  constructor(private fb: FormBuilder, public dialog: MatDialog,
    private helper: CrudTableService, private messageService: MessageService,
    private confirmationDialogService: ConfirmationDialogService,
    private config: ConfigurationsetupService) {
  }

  ngOnInit() {
    this.isSearchable = this.searchable; // search
    this.maxCharsInColumn = this.maxChar; // maximum charatcters in a column
    this.dataSource.data = [];
    this.dataSource.paginator = this.paginator;
    this.dataSource.sort = this.sort;
    this.bindOptions();
    this.globalResource = this.config.configservice.Resource;
  }


  reload = () => {
    this.bindOptions();
  }

  // Search
  applyFilter(filterValue: string) {
    this.dataSource.filter = filterValue.trim().toLowerCase();
  }

  setDataSourceAttributes = () => {
    this.dataSource.sort = this.sort;
  }

  openEdit(rowData: any, i: number) {
    this.k = i;
    this.highlight(rowData);
  }

  closeEdit(rowData: any) {
    this.k = -1;
    this.selectedRowIndex = -1;
  }

  formatDate(date) {
    var monthNames = [
      "January", "February", "March",
      "April", "May", "June", "July",
      "August", "September", "October",
      "November", "December"
    ];

    var day = date.getDate();
    var monthIndex = date.getMonth();
    var year = date.getFullYear();

    return year + '-' + [monthIndex + 1] + '-' + day;
  }

  doneEdit(rowData: any) {
    for (let prop in rowData) {
      if (rowData[prop] instanceof Date) {
        rowData[prop] = this.formatDate(rowData[prop])
      }
    }
    rowData["operation"] = 'updated';

    this.action.emit(rowData);
  }

  openDialog(rowData: any): void {
    // const dialogRef = this.dialog.open(DialogComponent, {
    //   width: rowData === 'add' ? '300px' : '250px',
    //   data: rowData === 'add' ? { 'columns': this.columns, 'dateFields': this.dateColumns } : rowData
    // });

    // dialogRef.afterClosed().subscribe(result => {

    //   if (result.data && result.data.operation === 'deleted') { //doneDelete

    //     this.action.emit(result.data);
    //     this.removeFromArray(result.data)

    //     if (this.notification && this.notification.length > 0)
    //       this.UI_notifications(this.notification[0], this.notification[1]);
    //     else
    //       this.UI_notifications('', 'Delete action completed!');// default delete notification
    //   }

    //   if (result.data && result.data.operation === 'added') { //doneAdd

    //     this.action.emit(result.data);

    //     if (this.notification && this.notification.length > 0)
    //       this.UI_notifications(this.notification[0], this.notification[1]);
    //     else
    //       this.UI_notifications('', 'Add action completed!');// default add notification
    //   }
    // });
  }

  removeFromArray(elementToBeDeleted: string) {
    const index: number = this.data.indexOf(elementToBeDeleted);
    if (index !== -1) {
      this.data.splice(index, 1); // remove element
      this.dataSource.data = this.data; // update table
    }
  }

  // Highlight row on edit click
  highlight(row) {
    this.selectedRowIndex = row.id;
  }

  addRow = () => {
    if (this.isAddRequired) {
      let isNewrecordFound = false;
      for (let i = 0; i < this.dataSource.data.length; i++) {
        if (this.dataSource.data[i][this.uniqueIdentifier] <= 0) {
          isNewrecordFound = true;
          break;
        }
      }

      if (isNewrecordFound) {
        return;
      }

      const cols = [this.uniqueIdentifier, ...this.displayedColumns, ...this.editableFields];
      let newRow = {};
      newRow[this.uniqueIdentifier] = 0;
      this.crudOpertaionForm = this.fb.group({});
      cols.forEach((col) => {
        if (col && col.toLowerCase() !== 'actions') {
          if (col && col.toLowerCase() === this.uniqueIdentifier.toLowerCase()) {
            newRow[col] = 0;
            this.crudOpertaionForm.addControl(col, new FormControl(0,
              (this.requiredField && this.requiredField.indexOf(col) >= 0) ? Validators.required : null));
          } else {
            newRow[col] = '';
            this.crudOpertaionForm.addControl(col, new FormControl('',
              (this.requiredField && this.requiredField.indexOf(col) >= 0) ? Validators.required : null));
          }

        }
      });
      const data = this.dataSource.data;
      data.unshift(newRow);

      this.expandedElement = newRow;
      this.dataSource.data = [...data];
    }
  }
  deleteRow = (row) => {
    const options = {
      title: this.config.configservice.Resource.deleteTitle,
      message: this.config.configservice.Resource.confirmDeleteMsg,
      cancelText: this.config.configservice.Resource.cancelButtonText,
      confirmText: this.config.configservice.Resource.confirmTitle
    };
    this.confirmationDialogService.confirm(options);
    this.confirmationDialogService.confirmed().subscribe(confirmed => {
      if (confirmed) {
        const index = this.dataSource.data.indexOf(row);
        this.dataSource.data.splice(index, 1);
        const data = this.dataSource.data;
        this.dataSource.data = [...data];
        this.helper.deleteData(this.deleteRequest, this.uniqueIdentifier, row).subscribe((response) => {
          this.messageService.Success(this.resource.deleteSuccess);
        });
      }
    });
  }

  rowsave = (row) => {
    if (this.crudOpertaionForm.invalid) {
      return false;
    }
    const Id = row[this.uniqueIdentifier];
    this.helper.saveData(this.createRequest, this.crudOpertaionForm.getRawValue()).subscribe((response) => {
      // const data = this.dataSource.data.forEach((rowloop) => {
      //   if (rowloop[this.uniqueIdentifier] === Id) {
      //     rowloop = response;
      //   }
      // });
      let j = 0;
      for (let i = 0; i < this.dataSource.data.length; i++) {
        if (this.dataSource.data[i][this.uniqueIdentifier] === Id) {
          this.dataSource.data[i] = response;
          j = i;
        }
      }

      const data = this.dataSource.data;
      data[j] = response;
      this.dataSource.data = [...data];
      this.messageService.Success(this.resource.saveSuccess);
    });
  }
  // UI toast notifications
  UI_notifications(status: string, message: string) {
    this.closeEdit('UI_notifications');
  }

  closeExpandRow = (row) => {
    this.expandedElement = null;
    this.crudOpertaionForm = this.fb.group({});
    if (!this.isEditRequired) {
      let dataDef = [...this.dataSource.data];
      const rowId = row[this.uniqueIdentifier];
      let index = -1;
      for (let i = 0; i < dataDef.length; i++) {
        if (dataDef[i][this.uniqueIdentifier] === rowId) {
          index = i;
          break;
        }
      }
      dataDef.splice(index, 1);
      this.dataSource.data = [...dataDef];
    }
  }

  expandRow = (row) => {
    this.expandedElement = this.expandedElement === row ? null : row;
    if (this.expandedElement === null) {
      this.crudOpertaionForm = this.fb.group({});
    } else {
      this.crudOpertaionForm = this.fb.group({});
      this.crudOpertaionForm.addControl(this.uniqueIdentifier, new FormControl(row[this.uniqueIdentifier]));

      this.editableFields.forEach((ctrl) => {
        this.crudOpertaionForm.addControl(ctrl, new FormControl(this.expandedElement[ctrl],
          (this.requiredField && this.requiredField.indexOf(ctrl) >= 0) ? Validators.required : null));
      });
    }
  }

  bindOptions = () => {
    this.displayedColumns = this.columns;
    this.editableFields = this.editableColumns;

    this.crudOpertaionForm = this.fb.group({});


    if (this.allowserverSideRequest) {
      this.getData();
    } else {
      this.dataSource.data = this.data;
      this.paginationOptions = this.pageSizeOptions; // page size options
      this.dataSource.paginator = this.paginator; // pagination
      this.loaded = true;
    }
    if (this.displayedColumns.length === 0) {
      //// future Implementation
    }
    if (this.editableFields.length === 0) {
      //// future Implementation
    }
  }

  getData = () => {
    this.helper.getData(this.sourceRequest).subscribe((response) => {
      this.dataSource.data = response;
    });
  }

}
