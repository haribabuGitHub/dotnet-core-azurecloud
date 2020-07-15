/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/crud-table/crud-table.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { FormControl, FormBuilder, Validators } from '@angular/forms';
import { MessageService } from './../../services/toaster/message.service';
import { Component, Input, Output, EventEmitter, ViewChild, ElementRef } from '@angular/core';
import { MatPaginator, MatTableDataSource, MatDialog, MatSort } from '@angular/material';
import { animate, state, style, transition, trigger } from '@angular/animations';
import { CrudTableService } from '../../services/crud-table/crud-table.service';
export class AssureCrudTableComponent {
    /**
     * @param {?} fb
     * @param {?} dialog
     * @param {?} helper
     * @param {?} messageService
     */
    constructor(fb, dialog, helper, messageService) {
        this.fb = fb;
        this.dialog = dialog;
        this.helper = helper;
        this.messageService = messageService;
        this.allowpagination = false;
        this.allowserverSideRequest = false;
        this.isAddRequired = false;
        this.uniqueIdentifier = '';
        //Child to Parent
        this.action = new EventEmitter();
        this.displayedColumns = null;
        this.editableFields = [];
        this.dateFields = [];
        this.paginationOptions = [];
        this.selectedRowIndex = -1;
        this.expandedElement = null;
        this.loaded = false;
        this.dataSource = new MatTableDataSource(null);
        this.setDataSourceAttributes = (/**
         * @return {?}
         */
        () => {
            this.dataSource.sort = this.sort;
        });
        this.addRow = (/**
         * @return {?}
         */
        () => {
            if (this.isAddRequired) {
                /** @type {?} */
                const cols = [this.uniqueIdentifier, ...this.displayedColumns, ...this.editableFields];
                /** @type {?} */
                let newRow = {};
                newRow[this.uniqueIdentifier] = 0;
                this.crudOpertaionForm = this.fb.group({});
                cols.forEach((/**
                 * @param {?} col
                 * @return {?}
                 */
                (col) => {
                    if (col && col.toLowerCase() !== 'actions') {
                        if (col && col.toLowerCase() === this.uniqueIdentifier.toLowerCase()) {
                            newRow[col] = 0;
                            this.crudOpertaionForm.addControl(col, new FormControl(0, (this.requiredField && this.requiredField.indexOf(col) >= 0) ? Validators.required : null));
                        }
                        else {
                            newRow[col] = '';
                            this.crudOpertaionForm.addControl(col, new FormControl('', (this.requiredField && this.requiredField.indexOf(col) >= 0) ? Validators.required : null));
                        }
                    }
                }));
                /** @type {?} */
                const data = this.dataSource.data;
                data.unshift(newRow);
                this.expandedElement = newRow;
                this.dataSource.data = [...data];
            }
        });
        this.deleteRow = (/**
         * @param {?} row
         * @return {?}
         */
        (row) => {
            /** @type {?} */
            const index = this.dataSource.data.indexOf(row);
            this.dataSource.data.splice(index, 1);
            /** @type {?} */
            const data = this.dataSource.data;
            this.dataSource.data = [...data];
            this.helper.deleteData(this.deleteRequest, this.uniqueIdentifier, row).subscribe((/**
             * @param {?} response
             * @return {?}
             */
            (response) => {
                this.messageService.Success(this.resource.deleteSuccess);
            }));
        });
        this.rowsave = (/**
         * @param {?} row
         * @return {?}
         */
        (row) => {
            if (this.crudOpertaionForm.invalid) {
                return false;
            }
            /** @type {?} */
            const Id = row[this.uniqueIdentifier];
            this.helper.saveData(this.createRequest, this.crudOpertaionForm.getRawValue()).subscribe((/**
             * @param {?} response
             * @return {?}
             */
            (response) => {
                // const data = this.dataSource.data.forEach((rowloop) => {
                //   if (rowloop[this.uniqueIdentifier] === Id) {
                //     rowloop = response;
                //   }
                // });
                /** @type {?} */
                let j = 0;
                for (let i = 0; i < this.dataSource.data.length; i++) {
                    if (this.dataSource.data[i][this.uniqueIdentifier] === Id) {
                        this.dataSource.data[i] = response;
                        j = i;
                    }
                }
                /** @type {?} */
                const data = this.dataSource.data;
                data[j] = response;
                this.dataSource.data = [...data];
                this.messageService.Success(this.resource.saveSuccess);
            }));
        });
        this.closeExpandRow = (/**
         * @param {?} row
         * @return {?}
         */
        (row) => {
            this.expandedElement = null;
            this.crudOpertaionForm = this.fb.group({});
        });
        this.expandRow = (/**
         * @param {?} row
         * @return {?}
         */
        (row) => {
            this.expandedElement = this.expandedElement === row ? null : row;
            if (this.expandedElement === null) {
                this.crudOpertaionForm = this.fb.group({});
            }
            else {
                this.crudOpertaionForm = this.fb.group({});
                this.crudOpertaionForm.addControl(this.uniqueIdentifier, new FormControl(row[this.uniqueIdentifier]));
                this.editableFields.forEach((/**
                 * @param {?} ctrl
                 * @return {?}
                 */
                (ctrl) => {
                    this.crudOpertaionForm.addControl(ctrl, new FormControl(this.expandedElement[ctrl], (this.requiredField && this.requiredField.indexOf(ctrl) >= 0) ? Validators.required : null));
                }));
            }
        });
        this.bindOptions = (/**
         * @return {?}
         */
        () => {
            this.displayedColumns = this.columns;
            this.editableFields = this.editableColumns;
            this.crudOpertaionForm = this.fb.group({});
            if (this.allowserverSideRequest) {
                this.getData();
            }
            else {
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
        });
        this.getData = (/**
         * @return {?}
         */
        () => {
            this.helper.getData(this.sourceRequest).subscribe((/**
             * @param {?} response
             * @return {?}
             */
            (response) => {
                this.dataSource.data = response;
            }));
        });
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        this.isSearchable = this.searchable; // search
        this.maxCharsInColumn = this.maxChar; // maximum charatcters in a column
        this.dataSource.data = [];
        this.dataSource.paginator = this.paginator;
        this.dataSource.sort = this.sort;
        this.bindOptions();
    }
    // Search
    /**
     * @param {?} filterValue
     * @return {?}
     */
    applyFilter(filterValue) {
        this.dataSource.filter = filterValue.trim().toLowerCase();
    }
    /**
     * @param {?} rowData
     * @param {?} i
     * @return {?}
     */
    openEdit(rowData, i) {
        this.k = i;
        this.highlight(rowData);
    }
    /**
     * @param {?} rowData
     * @return {?}
     */
    closeEdit(rowData) {
        this.k = -1;
        this.selectedRowIndex = -1;
    }
    /**
     * @param {?} date
     * @return {?}
     */
    formatDate(date) {
        /** @type {?} */
        var monthNames = [
            "January", "February", "March",
            "April", "May", "June", "July",
            "August", "September", "October",
            "November", "December"
        ];
        /** @type {?} */
        var day = date.getDate();
        /** @type {?} */
        var monthIndex = date.getMonth();
        /** @type {?} */
        var year = date.getFullYear();
        return year + '-' + [monthIndex + 1] + '-' + day;
    }
    /**
     * @param {?} rowData
     * @return {?}
     */
    doneEdit(rowData) {
        for (let prop in rowData) {
            if (rowData[prop] instanceof Date) {
                rowData[prop] = this.formatDate(rowData[prop]);
            }
        }
        rowData["operation"] = 'updated';
        this.action.emit(rowData);
    }
    /**
     * @param {?} rowData
     * @return {?}
     */
    openDialog(rowData) {
        debugger;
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
    /**
     * @param {?} elementToBeDeleted
     * @return {?}
     */
    removeFromArray(elementToBeDeleted) {
        /** @type {?} */
        const index = this.data.indexOf(elementToBeDeleted);
        if (index !== -1) {
            this.data.splice(index, 1); // remove element
            this.dataSource.data = this.data; // update table
        }
    }
    // Highlight row on edit click
    /**
     * @param {?} row
     * @return {?}
     */
    highlight(row) {
        this.selectedRowIndex = row.id;
    }
    // UI toast notifications
    /**
     * @param {?} status
     * @param {?} message
     * @return {?}
     */
    UI_notifications(status, message) {
        this.closeEdit('UI_notifications');
    }
}
AssureCrudTableComponent.decorators = [
    { type: Component, args: [{
                selector: 'assureclaims-common-crud-table',
                template: "<mat-form-field *ngIf=\"isSearchable\" class=\"col-md-12\">\r\n  <input matInput #search (keyup)=\"applyFilter($event.target.value)\" placeholder=\"Search here....\">\r\n</mat-form-field>\r\n\r\n<!--  Add row -->\r\n\r\n<!-- Table -->\r\n<table mat-table [dataSource]=\"dataSource\" matSort class=\"mat-elevation-z8\" multiTemplateDataRows>\r\n  <ng-container matColumnDef=\"{{column}}\" *ngFor=\"let column of columns;  let i = index; let last = last;\">\r\n    <th mat-header-cell *matHeaderCellDef mat-sort-header> {{resource[column]}}\r\n      <div id=\"addRowDv\" class=\"row-create\" *ngIf=\"isAddRequired && last\">\r\n        <assureclaims-common-button iconname=\"add\" (onclick)=\"addRow()\"></assureclaims-common-button>\r\n      </div>\r\n    </th>\r\n    <td mat-cell *matCellDef=\"let element; let j = index\" class=\"cell-position\">\r\n      <p *ngIf=\"(column && column.toLowerCase() !=='actions')\">{{element[column]}}</p>\r\n      <div class=\"example-button-row expand-row-class\">\r\n        <div class=\"example-flex-container display-flex-d\" *ngIf=\"last\">\r\n          <div class=\"example-button-container button-margin\">\r\n            <assureclaims-common-button iconname=\"create\" (onclick)=\"expandRow(element)\"></assureclaims-common-button>\r\n          </div>\r\n          <div class=\"example-button-container\">\r\n            <assureclaims-common-button iconname=\"delete\" (onclick)=\"deleteRow(element)\"></assureclaims-common-button>\r\n          </div>\r\n        </div>\r\n      </div>\r\n\r\n    </td>\r\n\r\n  </ng-container>\r\n\r\n  <ng-container matColumnDef=\"expandedDetail\" *ngIf=\"editableColumns.length !== 0\">\r\n    <td mat-cell *matCellDef=\"let element\" [attr.colspan]=\"displayedColumns.length\">\r\n      <div class=\"example-element-detail\" *ngIf=\"element == expandedElement\"\r\n        [@detailExpand]=\"element == expandedElement ? 'expanded' : 'collapsed'\">\r\n        <form [formGroup]=\"crudOpertaionForm\" (ngSubmit)=\"rowsave(element)\" class=\"form-width\">\r\n          <div class=\"group-button\">\r\n            <div>\r\n              <assureclaims-common-button iconname=\"save\" (onclick)=\"rowsave(element)\"></assureclaims-common-button>\r\n            </div>\r\n            <a href=\"javascript:void(0);\" class=\"close-icon\" (click)=\"closeExpandRow(element)\">\r\n              <span class=\"closeIcon ng-star-inserted\"><svg height=\"24\" viewBox=\"0 0 24 24\" width=\"24\"\r\n                  xmlns=\"http://www.w3.org/2000/svg\">\r\n                  <path\r\n                    d=\"M19 6.41L17.59 5 12 10.59 6.41 5 5 6.41 10.59 12 5 17.59 6.41 19 12 13.41 17.59 19 19 17.59 13.41 12z\">\r\n                  </path>\r\n                  <path d=\"M0 0h24v24H0z\" fill=\"none\"></path>\r\n                </svg></span>\r\n            </a>\r\n          </div>\r\n          <div class=\"row col-md-12\">\r\n            <ng-container *ngFor=\"let editField of editableFields\">\r\n              <div class=\"col-md-4\">\r\n                <assureclaims-common-textinput formControlName=\"{{editField}}\" aria-disabled=\"true\" disabled=\"true\"\r\n                  size=\"fillParent\"\r\n                  [className]=\"crudOpertaionForm.get(editField).errors?.required ? 'classinavlid' : 'classvalid'\">\r\n                </assureclaims-common-textinput>\r\n                <show-errors [control]=\"crudOpertaionForm.controls[editField]\"></show-errors>\r\n              </div>\r\n            </ng-container>\r\n          </div>\r\n\r\n\r\n        </form>\r\n      </div>\r\n    </td>\r\n  </ng-container>\r\n\r\n  <!--  Columns -->\r\n  <!-- <ng-container *ngFor=\"let column of columns; let i = index\" matColumnDef=\"{{column}}\">\r\n\r\n    <td mat-cell *matCellDef=\"let data; let j = index\" (click)=\"openEdit(data, j)\">\r\n\r\n      <p *ngIf=\"j!==k\">{{data[column]}}</p>\r\n\r\n      <mat-icon *ngIf=\"(column && column.toLowerCase()==='actions' && j!==k )\" matTooltip=\"Delete row\"\r\n        class=\"material-icons\" color=\"primary\" (click)=\"openDialog(data)\">delete</mat-icon>\r\n      <mat-icon id='edit{{j}}' *ngIf=\"(column && column.toLowerCase()==='actions' && j!==k )\" matTooltip=\"Edit row\"\r\n        class=\"material-icons\" color=\"primary\" (click)=\"openEdit(data, j)\">editors</mat-icon>\r\n\r\n      <mat-icon *ngIf=\"(column && column.toLowerCase()==='actions' && j===k )\" matTooltip=\"Update row\"\r\n        class=\"material-icons\" color=\"primary\" (click)=\"doneEdit(data)\">done</mat-icon>\r\n      <mat-icon *ngIf=\"(column && column.toLowerCase()==='actions' && j===k )\" matTooltip=\"Cancel\"\r\n        class=\"material-icons\" color=\"primary\" (click)=\"closeEdit(data)\">clear</mat-icon>\r\n    </td>\r\n\r\n  </ng-container> -->\r\n\r\n\r\n  <tr mat-header-row *matHeaderRowDef=\"displayedColumns\"></tr>\r\n  <tr mat-row *matRowDef=\"let element; columns: displayedColumns;\" class=\"container example-element-row\"\r\n    [class.example-expanded-row]=\"expandedElement === element\">\r\n  </tr>\r\n  <tr mat-row *matRowDef=\"let row; columns: ['expandedDetail']\" class=\"example-detail-row\"></tr>\r\n\r\n  <!-- <tr mat-header-row *matHeaderRowDef=\"displayedColumns\"></tr>\r\n  <tr mat-row *matRowDef=\"let row; columns: displayedColumns;\" [ngClass]=\"{'highlight': selectedRowIndex == row.id}\">\r\n\r\n  </tr> -->\r\n\r\n</table>\r\n<mat-paginator [pageSizeOptions]=\"paginationOptions\" showFirstLastButtons *ngIf=\"allowpagination && loaded\"></mat-paginator>\r\n<!-- <mat-paginator [pageSizeOptions]=\"[5, 10, 25, 100]\"></mat-paginator> -->\r\n",
                providers: [CrudTableService],
                animations: [
                    trigger('detailExpand', [
                        state('collapsed', style({ height: '0px', minHeight: '0' })),
                        state('expanded', style({ height: '*' })),
                        transition('expanded <=> collapsed', animate('225ms cubic-bezier(0.4, 0.0, 0.2, 1)')),
                    ]),
                ],
                styles: ["table{height:50%;width:100%}.material-icons{cursor:pointer}.highlight{background:#f5f5f5}tr.example-detail-row{height:0}tr.example-element-row:not(.example-expanded-row):hover{background:#f5f5f5}tr.example-element-row:not(.example-expanded-row):active{background:#efefef}.example-element-row td{border-bottom-width:0}.example-element-detail{overflow:hidden;display:-webkit-box;display:flex}.example-element-diagram{min-width:80px;border:2px solid #000;padding:8px;font-weight:lighter;margin:8px 0;height:104px}.example-element-symbol{font-weight:700;font-size:40px;line-height:normal}.example-element-description{padding:16px}.example-element-description-attribution{opacity:.5}button{margin:2px}.container{position:relative;width:300px}td{position:relative!important}.container>img{border:1px solid red}.container>td>div{display:block;visibility:hidden;top:0;position:absolute;text-align:center;background:#ffffff26}.container:hover>td>div{visibility:visible}.row-create{float:right;right:2%;position:absolute}.expand-row-class{display:-webkit-box;display:flex;position:absolute;right:4%;float:right}.display-flex-d{display:-webkit-box;display:flex}.button-margin{margin-right:20%}.cell-position{position:relative}.form-width{width:100%}.group-button{display:-webkit-inline-box;display:inline-flex;float:right;padding-right:2%}.close-icon{position:absolute;right:0;top:0}"]
            }] }
];
/** @nocollapse */
AssureCrudTableComponent.ctorParameters = () => [
    { type: FormBuilder },
    { type: MatDialog },
    { type: CrudTableService },
    { type: MessageService }
];
AssureCrudTableComponent.propDecorators = {
    data: [{ type: Input }],
    columns: [{ type: Input }],
    editableColumns: [{ type: Input }],
    dateColumns: [{ type: Input }],
    requiredField: [{ type: Input }],
    allowpagination: [{ type: Input }],
    pageSizeOptions: [{ type: Input }],
    notification: [{ type: Input }],
    searchable: [{ type: Input }],
    maxChar: [{ type: Input }],
    sourceRequest: [{ type: Input }],
    deleteRequest: [{ type: Input }],
    editRequest: [{ type: Input }],
    createRequest: [{ type: Input }],
    allowserverSideRequest: [{ type: Input }],
    isAddRequired: [{ type: Input }],
    uniqueIdentifier: [{ type: Input }],
    resource: [{ type: Input }],
    action: [{ type: Output }],
    paginator: [{ type: ViewChild, args: [MatPaginator, { read: ElementRef, static: false },] }],
    sort: [{ type: ViewChild, args: [MatSort, { read: ElementRef, static: false },] }]
};
if (false) {
    /** @type {?} */
    AssureCrudTableComponent.prototype.data;
    /** @type {?} */
    AssureCrudTableComponent.prototype.columns;
    /** @type {?} */
    AssureCrudTableComponent.prototype.editableColumns;
    /** @type {?} */
    AssureCrudTableComponent.prototype.dateColumns;
    /** @type {?} */
    AssureCrudTableComponent.prototype.requiredField;
    /** @type {?} */
    AssureCrudTableComponent.prototype.allowpagination;
    /** @type {?} */
    AssureCrudTableComponent.prototype.pageSizeOptions;
    /** @type {?} */
    AssureCrudTableComponent.prototype.notification;
    /** @type {?} */
    AssureCrudTableComponent.prototype.searchable;
    /** @type {?} */
    AssureCrudTableComponent.prototype.maxChar;
    /** @type {?} */
    AssureCrudTableComponent.prototype.sourceRequest;
    /** @type {?} */
    AssureCrudTableComponent.prototype.deleteRequest;
    /** @type {?} */
    AssureCrudTableComponent.prototype.editRequest;
    /** @type {?} */
    AssureCrudTableComponent.prototype.createRequest;
    /** @type {?} */
    AssureCrudTableComponent.prototype.allowserverSideRequest;
    /** @type {?} */
    AssureCrudTableComponent.prototype.isAddRequired;
    /** @type {?} */
    AssureCrudTableComponent.prototype.uniqueIdentifier;
    /** @type {?} */
    AssureCrudTableComponent.prototype.resource;
    /** @type {?} */
    AssureCrudTableComponent.prototype.action;
    /** @type {?} */
    AssureCrudTableComponent.prototype.paginator;
    /** @type {?} */
    AssureCrudTableComponent.prototype.sort;
    /** @type {?} */
    AssureCrudTableComponent.prototype.crudOpertaionForm;
    /** @type {?} */
    AssureCrudTableComponent.prototype.displayedColumns;
    /** @type {?} */
    AssureCrudTableComponent.prototype.editableFields;
    /** @type {?} */
    AssureCrudTableComponent.prototype.dateFields;
    /** @type {?} */
    AssureCrudTableComponent.prototype.paginationOptions;
    /** @type {?} */
    AssureCrudTableComponent.prototype.k;
    /** @type {?} */
    AssureCrudTableComponent.prototype.rowData;
    /** @type {?} */
    AssureCrudTableComponent.prototype.isSearchable;
    /** @type {?} */
    AssureCrudTableComponent.prototype.selectedRowIndex;
    /** @type {?} */
    AssureCrudTableComponent.prototype.maxCharsInColumn;
    /** @type {?} */
    AssureCrudTableComponent.prototype.message;
    /** @type {?} */
    AssureCrudTableComponent.prototype.isEnabled;
    /** @type {?} */
    AssureCrudTableComponent.prototype.expandedElement;
    /** @type {?} */
    AssureCrudTableComponent.prototype.loaded;
    /** @type {?} */
    AssureCrudTableComponent.prototype.dataSource;
    /** @type {?} */
    AssureCrudTableComponent.prototype.setDataSourceAttributes;
    /** @type {?} */
    AssureCrudTableComponent.prototype.addRow;
    /** @type {?} */
    AssureCrudTableComponent.prototype.deleteRow;
    /** @type {?} */
    AssureCrudTableComponent.prototype.rowsave;
    /** @type {?} */
    AssureCrudTableComponent.prototype.closeExpandRow;
    /** @type {?} */
    AssureCrudTableComponent.prototype.expandRow;
    /** @type {?} */
    AssureCrudTableComponent.prototype.bindOptions;
    /** @type {?} */
    AssureCrudTableComponent.prototype.getData;
    /**
     * @type {?}
     * @private
     */
    AssureCrudTableComponent.prototype.fb;
    /** @type {?} */
    AssureCrudTableComponent.prototype.dialog;
    /**
     * @type {?}
     * @private
     */
    AssureCrudTableComponent.prototype.helper;
    /**
     * @type {?}
     * @private
     */
    AssureCrudTableComponent.prototype.messageService;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiY3J1ZC10YWJsZS5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9hc3N1cmVjbGFpbXMtY29tbW9uLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvY3J1ZC10YWJsZS9jcnVkLXRhYmxlLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBYSxXQUFXLEVBQUUsV0FBVyxFQUFFLFVBQVUsRUFBRSxNQUFNLGdCQUFnQixDQUFDO0FBQ2pGLE9BQU8sRUFBRSxjQUFjLEVBQUUsTUFBTSwwQ0FBMEMsQ0FBQztBQUUxRSxPQUFPLEVBQUUsU0FBUyxFQUFVLEtBQUssRUFBRSxNQUFNLEVBQUUsWUFBWSxFQUFFLFNBQVMsRUFBRSxVQUFVLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFDdEcsT0FBTyxFQUFFLFlBQVksRUFBRSxrQkFBa0IsRUFBRSxTQUFTLEVBQW1CLE9BQU8sRUFBRSxNQUFNLG1CQUFtQixDQUFDO0FBQzFHLE9BQU8sRUFBRSxPQUFPLEVBQUUsS0FBSyxFQUFFLEtBQUssRUFBRSxVQUFVLEVBQUUsT0FBTyxFQUFFLE1BQU0scUJBQXFCLENBQUM7QUFDakYsT0FBTyxFQUFFLGdCQUFnQixFQUFFLE1BQU0sOENBQThDLENBQUM7QUFlaEYsTUFBTSxPQUFPLHdCQUF3Qjs7Ozs7OztJQTBDbkMsWUFBb0IsRUFBZSxFQUFTLE1BQWlCLEVBQVUsTUFBd0IsRUFBVSxjQUE4QjtRQUFuSCxPQUFFLEdBQUYsRUFBRSxDQUFhO1FBQVMsV0FBTSxHQUFOLE1BQU0sQ0FBVztRQUFVLFdBQU0sR0FBTixNQUFNLENBQWtCO1FBQVUsbUJBQWMsR0FBZCxjQUFjLENBQWdCO1FBcEM5SCxvQkFBZSxHQUFHLEtBQUssQ0FBQztRQVN4QiwyQkFBc0IsR0FBRyxLQUFLLENBQUM7UUFDL0Isa0JBQWEsR0FBRyxLQUFLLENBQUM7UUFDdEIscUJBQWdCLEdBQUcsRUFBRSxDQUFDOztRQUdyQixXQUFNLEdBQUcsSUFBSSxZQUFZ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QUF1Qjs7SUFDdkIscUNBQVU7O0lBQ1YsMkNBQWE7O0lBQ2IsZ0RBQXNCOztJQUN0QixvREFBOEI7O0lBQzlCLG9EQUF5Qjs7SUFDekIsMkNBQWdCOztJQUNoQiw2Q0FBbUI7O0lBQ25CLG1EQUF1Qjs7SUFDdkIsMENBQWU7O0lBQ2YsOENBQTBDOztJQWtCMUMsMkRBRUM7O0lBbUZELDBDQTJCQzs7SUFDRCw2Q0FRQzs7SUFFRCwyQ0F3QkM7O0lBTUQsa0RBR0M7O0lBRUQsNkNBYUM7O0lBRUQsK0NBcUJDOztJQUVELDJDQUlDOzs7OztJQXpOVyxzQ0FBdUI7O0lBQUUsMENBQXdCOzs7OztJQUFFLDBDQUFnQzs7Ozs7SUFBRSxrREFBc0MiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBGb3JtR3JvdXAsIEZvcm1Db250cm9sLCBGb3JtQnVpbGRlciwgVmFsaWRhdG9ycyB9IGZyb20gJ0Bhbmd1bGFyL2Zvcm1zJztcclxuaW1wb3J0IHsgTWVzc2FnZVNlcnZpY2UgfSBmcm9tICcuLy4uLy4uL3NlcnZpY2VzL3RvYXN0ZXIvbWVzc2FnZS5zZXJ2aWNlJztcclxuaW1wb3J0IHsgSVJlcXVlc3QgfSBmcm9tICcuLy4uLy4uL21vZGVscy9zdGFydHVwL2NvbmZpZ3VyYXRpb24ubW9kZWwnO1xyXG5pbXBvcnQgeyBDb21wb25lbnQsIE9uSW5pdCwgSW5wdXQsIE91dHB1dCwgRXZlbnRFbWl0dGVyLCBWaWV3Q2hpbGQsIEVsZW1lbnRSZWYgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgTWF0UGFnaW5hdG9yLCBNYXRUYWJsZURhdGFTb3VyY2UsIE1hdERpYWxvZywgTUFUX0RJQUxPR19EQVRBLCBNYXRTb3J0IH0gZnJvbSAnQGFuZ3VsYXIvbWF0ZXJpYWwnO1xyXG5pbXBvcnQgeyBhbmltYXRlLCBzdGF0ZSwgc3R5bGUsIHRyYW5zaXRpb24sIHRyaWdnZXIgfSBmcm9tICdAYW5ndWxhci9hbmltYXRpb25zJztcclxuaW1wb3J0IHsgQ3J1ZFRhYmxlU2VydmljZSB9IGZyb20gJy4uLy4uL3NlcnZpY2VzL2NydWQtdGFibGUvY3J1ZC10YWJsZS5zZXJ2aWNlJztcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiAnYXNzdXJlY2xhaW1zLWNvbW1vbi1jcnVkLXRhYmxlJyxcclxuICB0ZW1wbGF0ZVVybDogJy4vY3J1ZC10YWJsZS5jb21wb25lbnQuaHRtbCcsXHJcbiAgc3R5bGVVcmxzOiBbJy4vY3J1ZC10YWJsZS5jb21wb25lbnQuc2NzcyddLFxyXG4gIHByb3ZpZGVyczogW0NydWRUYWJsZVNlcnZpY2VdLFxyXG4gIGFuaW1hdGlvbnM6IFtcclxuICAgIHRyaWdnZXIoJ2RldGFpbEV4cGFuZCcsIFtcclxuICAgICAgc3RhdGUoJ2NvbGxhcHNlZCcsIHN0eWxlKHsgaGVpZ2h0OiAnMHB4JywgbWluSGVpZ2h0OiAnMCcgfSkpLFxyXG4gICAgICBzdGF0ZSgnZXhwYW5kZWQnLCBzdHlsZSh7IGhlaWdodDogJyonIH0pKSxcclxuICAgICAgdHJhbnNpdGlvbignZXhwYW5kZWQgPD0+IGNvbGxhcHNlZCcsIGFuaW1hdGUoJzIyNW1zIGN1YmljLWJlemllcigwLjQsIDAuMCwgMC4yLCAxKScpKSxcclxuICAgIF0pLFxyXG4gIF0sXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBBc3N1cmVDcnVkVGFibGVDb21wb25lbnQgaW1wbGVtZW50cyBPbkluaXQge1xyXG4gIEBJbnB1dCgpIGRhdGE6IGFueTtcclxuICBASW5wdXQoKSBjb2x1bW5zOiBhbnlcclxuICBASW5wdXQoKSBlZGl0YWJsZUNvbHVtbnM6IGFueTtcclxuICBASW5wdXQoKSBkYXRlQ29sdW1uczogYW55O1xyXG4gIEBJbnB1dCgpIHJlcXVpcmVkRmllbGQ6IHN0cmluZ1tdO1xyXG4gIEBJbnB1dCgpIGFsbG93cGFnaW5hdGlvbiA9IGZhbHNlO1xyXG4gIEBJbnB1dCgpIHBhZ2VTaXplT3B0aW9uczogW3N0cmluZ107XHJcbiAgQElucHV0KCkgbm90aWZpY2F0aW9uOiBhbnk7XHJcbiAgQElucHV0KCkgc2VhcmNoYWJsZTogYm9vbGVhbjtcclxuICBASW5wdXQoKSBtYXhDaGFyOiBudW1iZXI7XHJcbiAgQElucHV0KCkgc291cmNlUmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgQElucHV0KCkgZGVsZXRlUmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgQElucHV0KCkgZWRpdFJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIEBJbnB1dCgpIGNyZWF0ZVJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIEBJbnB1dCgpIGFsbG93c2VydmVyU2lkZVJlcXVlc3QgPSBmYWxzZTtcclxuICBASW5wdXQoKSBpc0FkZFJlcXVpcmVkID0gZmFsc2U7XHJcbiAgQElucHV0KCkgdW5pcXVlSWRlbnRpZmllciA9ICcnO1xyXG4gIEBJbnB1dCgpIHJlc291cmNlOiB7IFtrZXk6IHN0cmluZ106IHN0cmluZyB9O1xyXG4gIC8vQ2hpbGQgdG8gUGFyZW50XHJcbiAgQE91dHB1dCgpIGFjdGlvbiA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG5cclxuICBAVmlld0NoaWxkKE1hdFBhZ2luYXRvciwgeyByZWFkOiBFbGVtZW50UmVmLCBzdGF0aWM6IGZhbHNlIH0pIHBhZ2luYXRvcjogTWF0UGFnaW5hdG9yO1xyXG4gIEBWaWV3Q2hpbGQoTWF0U29ydCwgeyByZWFkOiBFbGVtZW50UmVmLCBzdGF0aWM6IGZhbHNlIH0pIHNvcnQ6IE1hdFNvcnQ7XHJcblxyXG5cclxuXHJcbiAgcHVibGljIGNydWRPcGVydGFpb25Gb3JtOiBGb3JtR3JvdXA7XHJcbiAgZGlzcGxheWVkQ29sdW1uczogc3RyaW5nW10gPSBudWxsXHJcbiAgZWRpdGFibGVGaWVsZHMgPSBbXTtcclxuICBkYXRlRmllbGRzID0gW107XHJcbiAgcGFnaW5hdGlvbk9wdGlvbnMgPSBbXTtcclxuICBrOiBudW1iZXI7XHJcbiAgcm93RGF0YTogYW55O1xyXG4gIGlzU2VhcmNoYWJsZTogYm9vbGVhbjtcclxuICBzZWxlY3RlZFJvd0luZGV4OiBudW1iZXIgPSAtMTtcclxuICBtYXhDaGFyc0luQ29sdW1uOiBudW1iZXI7XHJcbiAgbWVzc2FnZTogc3RyaW5nO1xyXG4gIGlzRW5hYmxlZDogYm9vbGVhbjtcclxuICBleHBhbmRlZEVsZW1lbnQgPSBudWxsO1xyXG4gIGxvYWRlZCA9IGZhbHNlO1xyXG4gIGRhdGFTb3VyY2UgPSBuZXcgTWF0VGFibGVEYXRhU291cmNlKG51bGwpO1xyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgZmI6IEZvcm1CdWlsZGVyLCBwdWJsaWMgZGlhbG9nOiBNYXREaWFsb2csIHByaXZhdGUgaGVscGVyOiBDcnVkVGFibGVTZXJ2aWNlLCBwcml2YXRlIG1lc3NhZ2VTZXJ2aWNlOiBNZXNzYWdlU2VydmljZSkge1xyXG4gIH1cclxuXHJcbiAgbmdPbkluaXQoKSB7XHJcbiAgICB0aGlzLmlzU2VhcmNoYWJsZSA9IHRoaXMuc2VhcmNoYWJsZTsgLy8gc2VhcmNoXHJcbiAgICB0aGlzLm1heENoYXJzSW5Db2x1bW4gPSB0aGlzLm1heENoYXI7IC8vIG1heGltdW0gY2hhcmF0Y3RlcnMgaW4gYSBjb2x1bW5cclxuICAgIHRoaXMuZGF0YVNvdXJjZS5kYXRhID0gW107XHJcbiAgICB0aGlzLmRhdGFTb3VyY2UucGFnaW5hdG9yID0gdGhpcy5wYWdpbmF0b3I7XHJcbiAgICB0aGlzLmRhdGFTb3VyY2Uuc29ydCA9IHRoaXMuc29ydDtcclxuICAgIHRoaXMuYmluZE9wdGlvbnMoKTtcclxuICB9XHJcblxyXG4gIC8vIFNlYXJjaFxyXG4gIGFwcGx5RmlsdGVyKGZpbHRlclZhbHVlOiBzdHJpbmcpIHtcclxuICAgIHRoaXMuZGF0YVNvdXJjZS5maWx0ZXIgPSBmaWx0ZXJWYWx1ZS50cmltKCkudG9Mb3dlckNhc2UoKTtcclxuICB9XHJcblxyXG4gIHNldERhdGFTb3VyY2VBdHRyaWJ1dGVzID0gKCkgPT4ge1xyXG4gICAgdGhpcy5kYXRhU291cmNlLnNvcnQgPSB0aGlzLnNvcnQ7XHJcbiAgfVxyXG5cclxuICBvcGVuRWRpdChyb3dEYXRhOiBhbnksIGk6IG51bWJlcikge1xyXG4gICAgdGhpcy5rID0gaTtcclxuICAgIHRoaXMuaGlnaGxpZ2h0KHJvd0RhdGEpO1xyXG4gIH1cclxuXHJcbiAgY2xvc2VFZGl0KHJvd0RhdGE6IGFueSkge1xyXG4gICAgdGhpcy5rID0gLTE7XHJcbiAgICB0aGlzLnNlbGVjdGVkUm93SW5kZXggPSAtMTtcclxuICB9XHJcblxyXG4gIGZvcm1hdERhdGUoZGF0ZSkge1xyXG4gICAgdmFyIG1vbnRoTmFtZXMgPSBbXHJcbiAgICAgIFwiSmFudWFyeVwiLCBcIkZlYnJ1YXJ5XCIsIFwiTWFyY2hcIixcclxuICAgICAgXCJBcHJpbFwiLCBcIk1heVwiLCBcIkp1bmVcIiwgXCJKdWx5XCIsXHJcbiAgICAgIFwiQXVndXN0XCIsIFwiU2VwdGVtYmVyXCIsIFwiT2N0b2JlclwiLFxyXG4gICAgICBcIk5vdmVtYmVyXCIsIFwiRGVjZW1iZXJcIlxyXG4gICAgXTtcclxuXHJcbiAgICB2YXIgZGF5ID0gZGF0ZS5nZXREYXRlKCk7XHJcbiAgICB2YXIgbW9udGhJbmRleCA9IGRhdGUuZ2V0TW9udGgoKTtcclxuICAgIHZhciB5ZWFyID0gZGF0ZS5nZXRGdWxsWWVhcigpO1xyXG5cclxuICAgIHJldHVybiB5ZWFyICsgJy0nICsgW21vbnRoSW5kZXggKyAxXSArICctJyArIGRheTtcclxuICB9XHJcblxyXG4gIGRvbmVFZGl0KHJvd0RhdGE6IGFueSkge1xyXG4gICAgZm9yIChsZXQgcHJvcCBpbiByb3dEYXRhKSB7XHJcbiAgICAgIGlmIChyb3dEYXRhW3Byb3BdIGluc3RhbmNlb2YgRGF0ZSkge1xyXG4gICAgICAgIHJvd0RhdGFbcHJvcF0gPSB0aGlzLmZvcm1hdERhdGUocm93RGF0YVtwcm9wXSlcclxuICAgICAgfVxyXG4gICAgfVxyXG4gICAgcm93RGF0YVtcIm9wZXJhdGlvblwiXSA9ICd1cGRhdGVkJztcclxuXHJcbiAgICB0aGlzLmFjdGlvbi5lbWl0KHJvd0RhdGEpO1xyXG4gIH1cclxuXHJcbiAgb3BlbkRpYWxvZyhyb3dEYXRhOiBhbnkpOiB2b2lkIHtcclxuICAgIGRlYnVnZ2VyO1xyXG4gICAgLy8gY29uc3QgZGlhbG9nUmVmID0gdGhpcy5kaWFsb2cub3BlbihEaWFsb2dDb21wb25lbnQsIHtcclxuICAgIC8vICAgd2lkdGg6IHJvd0RhdGEgPT09ICdhZGQnID8gJzMwMHB4JyA6ICcyNTBweCcsXHJcbiAgICAvLyAgIGRhdGE6IHJvd0RhdGEgPT09ICdhZGQnID8geyAnY29sdW1ucyc6IHRoaXMuY29sdW1ucywgJ2RhdGVGaWVsZHMnOiB0aGlzLmRhdGVDb2x1bW5zIH0gOiByb3dEYXRhXHJcbiAgICAvLyB9KTtcclxuXHJcbiAgICAvLyBkaWFsb2dSZWYuYWZ0ZXJDbG9zZWQoKS5zdWJzY3JpYmUocmVzdWx0ID0+IHtcclxuXHJcbiAgICAvLyAgIGlmIChyZXN1bHQuZGF0YSAmJiByZXN1bHQuZGF0YS5vcGVyYXRpb24gPT09ICdkZWxldGVkJykgeyAvL2RvbmVEZWxldGVcclxuXHJcbiAgICAvLyAgICAgdGhpcy5hY3Rpb24uZW1pdChyZXN1bHQuZGF0YSk7XHJcbiAgICAvLyAgICAgdGhpcy5yZW1vdmVGcm9tQXJyYXkocmVzdWx0LmRhdGEpXHJcblxyXG4gICAgLy8gICAgIGlmICh0aGlzLm5vdGlmaWNhdGlvbiAmJiB0aGlzLm5vdGlmaWNhdGlvbi5sZW5ndGggPiAwKVxyXG4gICAgLy8gICAgICAgdGhpcy5VSV9ub3RpZmljYXRpb25zKHRoaXMubm90aWZpY2F0aW9uWzBdLCB0aGlzLm5vdGlmaWNhdGlvblsxXSk7XHJcbiAgICAvLyAgICAgZWxzZVxyXG4gICAgLy8gICAgICAgdGhpcy5VSV9ub3RpZmljYXRpb25zKCcnLCAnRGVsZXRlIGFjdGlvbiBjb21wbGV0ZWQhJyk7Ly8gZGVmYXVsdCBkZWxldGUgbm90aWZpY2F0aW9uXHJcbiAgICAvLyAgIH1cclxuXHJcbiAgICAvLyAgIGlmIChyZXN1bHQuZGF0YSAmJiByZXN1bHQuZGF0YS5vcGVyYXRpb24gPT09ICdhZGRlZCcpIHsgLy9kb25lQWRkXHJcblxyXG4gICAgLy8gICAgIHRoaXMuYWN0aW9uLmVtaXQocmVzdWx0LmRhdGEpO1xyXG5cclxuICAgIC8vICAgICBpZiAodGhpcy5ub3RpZmljYXRpb24gJiYgdGhpcy5ub3RpZmljYXRpb24ubGVuZ3RoID4gMClcclxuICAgIC8vICAgICAgIHRoaXMuVUlfbm90aWZpY2F0aW9ucyh0aGlzLm5vdGlmaWNhdGlvblswXSwgdGhpcy5ub3RpZmljYXRpb25bMV0pO1xyXG4gICAgLy8gICAgIGVsc2VcclxuICAgIC8vICAgICAgIHRoaXMuVUlfbm90aWZpY2F0aW9ucygnJywgJ0FkZCBhY3Rpb24gY29tcGxldGVkIScpOy8vIGRlZmF1bHQgYWRkIG5vdGlmaWNhdGlvblxyXG4gICAgLy8gICB9XHJcbiAgICAvLyB9KTtcclxuICB9XHJcblxyXG4gIHJlbW92ZUZyb21BcnJheShlbGVtZW50VG9CZURlbGV0ZWQ6IHN0cmluZykge1xyXG4gICAgY29uc3QgaW5kZXg6IG51bWJlciA9IHRoaXMuZGF0YS5pbmRleE9mKGVsZW1lbnRUb0JlRGVsZXRlZCk7XHJcbiAgICBpZiAoaW5kZXggIT09IC0xKSB7XHJcbiAgICAgIHRoaXMuZGF0YS5zcGxpY2UoaW5kZXgsIDEpOyAvLyByZW1vdmUgZWxlbWVudFxyXG4gICAgICB0aGlzLmRhdGFTb3VyY2UuZGF0YSA9IHRoaXMuZGF0YTsgLy8gdXBkYXRlIHRhYmxlXHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICAvLyBIaWdobGlnaHQgcm93IG9uIGVkaXQgY2xpY2tcclxuICBoaWdobGlnaHQocm93KSB7XHJcbiAgICB0aGlzLnNlbGVjdGVkUm93SW5kZXggPSByb3cuaWQ7XHJcbiAgfVxyXG5cclxuICBhZGRSb3cgPSAoKSA9PiB7XHJcbiAgICBpZiAodGhpcy5pc0FkZFJlcXVpcmVkKSB7XHJcblxyXG4gICAgICBjb25zdCBjb2xzID0gW3RoaXMudW5pcXVlSWRlbnRpZmllciwgLi4udGhpcy5kaXNwbGF5ZWRDb2x1bW5zLCAuLi50aGlzLmVkaXRhYmxlRmllbGRzXTtcclxuICAgICAgbGV0IG5ld1JvdyA9IHt9O1xyXG4gICAgICBuZXdSb3dbdGhpcy51bmlxdWVJZGVudGlmaWVyXSA9IDA7XHJcbiAgICAgIHRoaXMuY3J1ZE9wZXJ0YWlvbkZvcm0gPSB0aGlzLmZiLmdyb3VwKHt9KTtcclxuICAgICAgY29scy5mb3JFYWNoKChjb2wpID0+IHtcclxuICAgICAgICBpZiAoY29sICYmIGNvbC50b0xvd2VyQ2FzZSgpICE9PSAnYWN0aW9ucycpIHtcclxuICAgICAgICAgIGlmIChjb2wgJiYgY29sLnRvTG93ZXJDYXNlKCkgPT09IHRoaXMudW5pcXVlSWRlbnRpZmllci50b0xvd2VyQ2FzZSgpKSB7XHJcbiAgICAgICAgICAgIG5ld1Jvd1tjb2xdID0gMDtcclxuICAgICAgICAgICAgdGhpcy5jcnVkT3BlcnRhaW9uRm9ybS5hZGRDb250cm9sKGNvbCwgbmV3IEZvcm1Db250cm9sKDAsXHJcbiAgICAgICAgICAgICAgKHRoaXMucmVxdWlyZWRGaWVsZCAmJiB0aGlzLnJlcXVpcmVkRmllbGQuaW5kZXhPZihjb2wpID49IDApID8gVmFsaWRhdG9ycy5yZXF1aXJlZCA6IG51bGwpKTtcclxuICAgICAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgICAgIG5ld1Jvd1tjb2xdID0gJyc7XHJcbiAgICAgICAgICAgIHRoaXMuY3J1ZE9wZXJ0YWlvbkZvcm0uYWRkQ29udHJvbChjb2wsIG5ldyBGb3JtQ29udHJvbCgnJyxcclxuICAgICAgICAgICAgICAodGhpcy5yZXF1aXJlZEZpZWxkICYmIHRoaXMucmVxdWlyZWRGaWVsZC5pbmRleE9mKGNvbCkgPj0gMCkgPyBWYWxpZGF0b3JzLnJlcXVpcmVkIDogbnVsbCkpO1xyXG4gICAgICAgICAgfVxyXG5cclxuICAgICAgICB9XHJcbiAgICAgIH0pO1xyXG4gICAgICBjb25zdCBkYXRhID0gdGhpcy5kYXRhU291cmNlLmRhdGE7XHJcbiAgICAgIGRhdGEudW5zaGlmdChuZXdSb3cpO1xyXG5cclxuICAgICAgdGhpcy5leHBhbmRlZEVsZW1lbnQgPSBuZXdSb3c7XHJcbiAgICAgIHRoaXMuZGF0YVNvdXJjZS5kYXRhID0gWy4uLmRhdGFdO1xyXG4gICAgfVxyXG4gIH1cclxuICBkZWxldGVSb3cgPSAocm93KSA9PiB7XHJcbiAgICBjb25zdCBpbmRleCA9IHRoaXMuZGF0YVNvdXJjZS5kYXRhLmluZGV4T2Yocm93KTtcclxuICAgIHRoaXMuZGF0YVNvdXJjZS5kYXRhLnNwbGljZShpbmRleCwgMSk7XHJcbiAgICBjb25zdCBkYXRhID0gdGhpcy5kYXRhU291cmNlLmRhdGE7XHJcbiAgICB0aGlzLmRhdGFTb3VyY2UuZGF0YSA9IFsuLi5kYXRhXTtcclxuICAgIHRoaXMuaGVscGVyLmRlbGV0ZURhdGEodGhpcy5kZWxldGVSZXF1ZXN0LCB0aGlzLnVuaXF1ZUlkZW50aWZpZXIsIHJvdykuc3Vic2NyaWJlKChyZXNwb25zZSkgPT4ge1xyXG4gICAgICB0aGlzLm1lc3NhZ2VTZXJ2aWNlLlN1Y2Nlc3ModGhpcy5yZXNvdXJjZS5kZWxldGVTdWNjZXNzKTtcclxuICAgIH0pO1xyXG4gIH1cclxuXHJcbiAgcm93c2F2ZSA9IChyb3cpID0+IHtcclxuICAgIGlmICh0aGlzLmNydWRPcGVydGFpb25Gb3JtLmludmFsaWQpIHtcclxuICAgICAgcmV0dXJuIGZhbHNlO1xyXG4gICAgfVxyXG4gICAgY29uc3QgSWQgPSByb3dbdGhpcy51bmlxdWVJZGVudGlmaWVyXTtcclxuICAgIHRoaXMuaGVscGVyLnNhdmVEYXRhKHRoaXMuY3JlYXRlUmVxdWVzdCwgdGhpcy5jcnVkT3BlcnRhaW9uRm9ybS5nZXRSYXdWYWx1ZSgpKS5zdWJzY3JpYmUoKHJlc3BvbnNlKSA9PiB7XHJcbiAgICAgIC8vIGNvbnN0IGRhdGEgPSB0aGlzLmRhdGFTb3VyY2UuZGF0YS5mb3JFYWNoKChyb3dsb29wKSA9PiB7XHJcbiAgICAgIC8vICAgaWYgKHJvd2xvb3BbdGhpcy51bmlxdWVJZGVudGlmaWVyXSA9PT0gSWQpIHtcclxuICAgICAgLy8gICAgIHJvd2xvb3AgPSByZXNwb25zZTtcclxuICAgICAgLy8gICB9XHJcbiAgICAgIC8vIH0pO1xyXG4gICAgICBsZXQgaiA9IDA7XHJcbiAgICAgIGZvciAobGV0IGkgPSAwOyBpIDwgdGhpcy5kYXRhU291cmNlLmRhdGEubGVuZ3RoOyBpKyspIHtcclxuICAgICAgICBpZiAodGhpcy5kYXRhU291cmNlLmRhdGFbaV1bdGhpcy51bmlxdWVJZGVudGlmaWVyXSA9PT0gSWQpIHtcclxuICAgICAgICAgIHRoaXMuZGF0YVNvdXJjZS5kYXRhW2ldID0gcmVzcG9uc2U7XHJcbiAgICAgICAgICBqID0gaTtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuXHJcbiAgICAgIGNvbnN0IGRhdGEgPSB0aGlzLmRhdGFTb3VyY2UuZGF0YTtcclxuICAgICAgZGF0YVtqXSA9IHJlc3BvbnNlO1xyXG4gICAgICB0aGlzLmRhdGFTb3VyY2UuZGF0YSA9IFsuLi5kYXRhXTtcclxuICAgICAgdGhpcy5tZXNzYWdlU2VydmljZS5TdWNjZXNzKHRoaXMucmVzb3VyY2Uuc2F2ZVN1Y2Nlc3MpO1xyXG4gICAgfSk7XHJcbiAgfVxyXG4gIC8vIFVJIHRvYXN0IG5vdGlmaWNhdGlvbnNcclxuICBVSV9ub3RpZmljYXRpb25zKHN0YXR1czogc3RyaW5nLCBtZXNzYWdlOiBzdHJpbmcpIHtcclxuICAgIHRoaXMuY2xvc2VFZGl0KCdVSV9ub3RpZmljYXRpb25zJyk7XHJcbiAgfVxyXG5cclxuICBjbG9zZUV4cGFuZFJvdyA9IChyb3cpID0+IHtcclxuICAgIHRoaXMuZXhwYW5kZWRFbGVtZW50ID0gbnVsbDtcclxuICAgIHRoaXMuY3J1ZE9wZXJ0YWlvbkZvcm0gPSB0aGlzLmZiLmdyb3VwKHt9KTtcclxuICB9XHJcblxyXG4gIGV4cGFuZFJvdyA9IChyb3cpID0+IHtcclxuICAgIHRoaXMuZXhwYW5kZWRFbGVtZW50ID0gdGhpcy5leHBhbmRlZEVsZW1lbnQgPT09IHJvdyA/IG51bGwgOiByb3c7XHJcbiAgICBpZiAodGhpcy5leHBhbmRlZEVsZW1lbnQgPT09IG51bGwpIHtcclxuICAgICAgdGhpcy5jcnVkT3BlcnRhaW9uRm9ybSA9IHRoaXMuZmIuZ3JvdXAoe30pO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy5jcnVkT3BlcnRhaW9uRm9ybSA9IHRoaXMuZmIuZ3JvdXAoe30pO1xyXG4gICAgICB0aGlzLmNydWRPcGVydGFpb25Gb3JtLmFkZENvbnRyb2wodGhpcy51bmlxdWVJZGVudGlmaWVyLCBuZXcgRm9ybUNvbnRyb2wocm93W3RoaXMudW5pcXVlSWRlbnRpZmllcl0pKTtcclxuXHJcbiAgICAgIHRoaXMuZWRpdGFibGVGaWVsZHMuZm9yRWFjaCgoY3RybCkgPT4ge1xyXG4gICAgICAgIHRoaXMuY3J1ZE9wZXJ0YWlvbkZvcm0uYWRkQ29udHJvbChjdHJsLCBuZXcgRm9ybUNvbnRyb2wodGhpcy5leHBhbmRlZEVsZW1lbnRbY3RybF0sXHJcbiAgICAgICAgICAodGhpcy5yZXF1aXJlZEZpZWxkICYmIHRoaXMucmVxdWlyZWRGaWVsZC5pbmRleE9mKGN0cmwpID49IDApID8gVmFsaWRhdG9ycy5yZXF1aXJlZCA6IG51bGwpKTtcclxuICAgICAgfSk7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBiaW5kT3B0aW9ucyA9ICgpID0+IHtcclxuICAgIHRoaXMuZGlzcGxheWVkQ29sdW1ucyA9IHRoaXMuY29sdW1ucztcclxuICAgIHRoaXMuZWRpdGFibGVGaWVsZHMgPSB0aGlzLmVkaXRhYmxlQ29sdW1ucztcclxuXHJcbiAgICB0aGlzLmNydWRPcGVydGFpb25Gb3JtID0gdGhpcy5mYi5ncm91cCh7fSk7XHJcblxyXG5cclxuICAgIGlmICh0aGlzLmFsbG93c2VydmVyU2lkZVJlcXVlc3QpIHtcclxuICAgICAgdGhpcy5nZXREYXRhKCk7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLmRhdGFTb3VyY2UuZGF0YSA9IHRoaXMuZGF0YTtcclxuICAgICAgdGhpcy5wYWdpbmF0aW9uT3B0aW9ucyA9IHRoaXMucGFnZVNpemVPcHRpb25zOyAvLyBwYWdlIHNpemUgb3B0aW9uc1xyXG4gICAgICB0aGlzLmRhdGFTb3VyY2UucGFnaW5hdG9yID0gdGhpcy5wYWdpbmF0b3I7IC8vIHBhZ2luYXRpb25cclxuICAgICAgdGhpcy5sb2FkZWQgPSB0cnVlO1xyXG4gICAgfVxyXG4gICAgaWYgKHRoaXMuZGlzcGxheWVkQ29sdW1ucy5sZW5ndGggPT09IDApIHtcclxuICAgICAgLy8vLyBmdXR1cmUgSW1wbGVtZW50YXRpb25cclxuICAgIH1cclxuICAgIGlmICh0aGlzLmVkaXRhYmxlRmllbGRzLmxlbmd0aCA9PT0gMCkge1xyXG4gICAgICAvLy8vIGZ1dHVyZSBJbXBsZW1lbnRhdGlvblxyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgZ2V0RGF0YSA9ICgpID0+IHtcclxuICAgIHRoaXMuaGVscGVyLmdldERhdGEodGhpcy5zb3VyY2VSZXF1ZXN0KS5zdWJzY3JpYmUoKHJlc3BvbnNlKSA9PiB7XHJcbiAgICAgIHRoaXMuZGF0YVNvdXJjZS5kYXRhID0gcmVzcG9uc2U7XHJcbiAgICB9KTtcclxuICB9XHJcblxyXG59XHJcbiJdfQ==