/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/crud-table/crud-table.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import * as tslib_1 from "tslib";
import { ConfirmationDialogService } from './../confirmation-dialog/confirmation-dialog.service';
import { ConfigurationsetupService } from './../../services/startup/configurationsetup.service';
import { FormControl, FormBuilder, Validators } from '@angular/forms';
import { MessageService } from './../../services/toaster/message.service';
import { Component, Input, Output, EventEmitter, ViewChild, ElementRef } from '@angular/core';
import { MatPaginator, MatTableDataSource, MatDialog, MatSort } from '@angular/material';
import { animate, state, style, transition, trigger } from '@angular/animations';
import { CrudTableService } from '../../services/crud-table/crud-table.service';
var AssureCrudTableComponent = /** @class */ (function () {
    function AssureCrudTableComponent(fb, dialog, helper, messageService, confirmationDialogService, config) {
        var _this = this;
        this.fb = fb;
        this.dialog = dialog;
        this.helper = helper;
        this.messageService = messageService;
        this.confirmationDialogService = confirmationDialogService;
        this.config = config;
        this.allowpagination = false;
        this.allowserverSideRequest = false;
        this.isAddRequired = false;
        this.isEditRequired = false;
        this.isDeleteRequired = false;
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
        this.reload = (/**
         * @return {?}
         */
        function () {
            _this.bindOptions();
        });
        this.setDataSourceAttributes = (/**
         * @return {?}
         */
        function () {
            _this.dataSource.sort = _this.sort;
        });
        this.addRow = (/**
         * @return {?}
         */
        function () {
            if (_this.isAddRequired) {
                /** @type {?} */
                var isNewrecordFound = false;
                for (var i = 0; i < _this.dataSource.data.length; i++) {
                    if (_this.dataSource.data[i][_this.uniqueIdentifier] <= 0) {
                        isNewrecordFound = true;
                        break;
                    }
                }
                if (isNewrecordFound) {
                    return;
                }
                /** @type {?} */
                var cols = tslib_1.__spread([_this.uniqueIdentifier], _this.displayedColumns, _this.editableFields);
                /** @type {?} */
                var newRow_1 = {};
                newRow_1[_this.uniqueIdentifier] = 0;
                _this.crudOpertaionForm = _this.fb.group({});
                cols.forEach((/**
                 * @param {?} col
                 * @return {?}
                 */
                function (col) {
                    if (col && col.toLowerCase() !== 'actions') {
                        if (col && col.toLowerCase() === _this.uniqueIdentifier.toLowerCase()) {
                            newRow_1[col] = 0;
                            _this.crudOpertaionForm.addControl(col, new FormControl(0, (_this.requiredField && _this.requiredField.indexOf(col) >= 0) ? Validators.required : null));
                        }
                        else {
                            newRow_1[col] = '';
                            _this.crudOpertaionForm.addControl(col, new FormControl('', (_this.requiredField && _this.requiredField.indexOf(col) >= 0) ? Validators.required : null));
                        }
                    }
                }));
                /** @type {?} */
                var data = _this.dataSource.data;
                data.unshift(newRow_1);
                _this.expandedElement = newRow_1;
                _this.dataSource.data = tslib_1.__spread(data);
            }
        });
        this.deleteRow = (/**
         * @param {?} row
         * @return {?}
         */
        function (row) {
            /** @type {?} */
            var options = {
                title: _this.config.configservice.Resource.deleteTitle,
                message: _this.config.configservice.Resource.confirmDeleteMsg,
                cancelText: _this.config.configservice.Resource.cancelButtonText,
                confirmText: _this.config.configservice.Resource.confirmTitle
            };
            _this.confirmationDialogService.confirm(options);
            _this.confirmationDialogService.confirmed().subscribe((/**
             * @param {?} confirmed
             * @return {?}
             */
            function (confirmed) {
                if (confirmed) {
                    /** @type {?} */
                    var index = _this.dataSource.data.indexOf(row);
                    _this.dataSource.data.splice(index, 1);
                    /** @type {?} */
                    var data = _this.dataSource.data;
                    _this.dataSource.data = tslib_1.__spread(data);
                    _this.helper.deleteData(_this.deleteRequest, _this.uniqueIdentifier, row).subscribe((/**
                     * @param {?} response
                     * @return {?}
                     */
                    function (response) {
                        _this.messageService.Success(_this.resource.deleteSuccess);
                    }));
                }
            }));
        });
        this.rowsave = (/**
         * @param {?} row
         * @return {?}
         */
        function (row) {
            if (_this.crudOpertaionForm.invalid) {
                return false;
            }
            /** @type {?} */
            var Id = row[_this.uniqueIdentifier];
            _this.helper.saveData(_this.createRequest, _this.crudOpertaionForm.getRawValue()).subscribe((/**
             * @param {?} response
             * @return {?}
             */
            function (response) {
                // const data = this.dataSource.data.forEach((rowloop) => {
                //   if (rowloop[this.uniqueIdentifier] === Id) {
                //     rowloop = response;
                //   }
                // });
                /** @type {?} */
                var j = 0;
                for (var i = 0; i < _this.dataSource.data.length; i++) {
                    if (_this.dataSource.data[i][_this.uniqueIdentifier] === Id) {
                        _this.dataSource.data[i] = response;
                        j = i;
                    }
                }
                /** @type {?} */
                var data = _this.dataSource.data;
                data[j] = response;
                _this.dataSource.data = tslib_1.__spread(data);
                _this.messageService.Success(_this.resource.saveSuccess);
            }));
        });
        this.closeExpandRow = (/**
         * @param {?} row
         * @return {?}
         */
        function (row) {
            _this.expandedElement = null;
            _this.crudOpertaionForm = _this.fb.group({});
            if (!_this.isEditRequired) {
                /** @type {?} */
                var dataDef = tslib_1.__spread(_this.dataSource.data);
                /** @type {?} */
                var rowId = row[_this.uniqueIdentifier];
                /** @type {?} */
                var index = -1;
                for (var i = 0; i < dataDef.length; i++) {
                    if (dataDef[i][_this.uniqueIdentifier] === rowId) {
                        index = i;
                        break;
                    }
                }
                dataDef.splice(index, 1);
                _this.dataSource.data = tslib_1.__spread(dataDef);
            }
        });
        this.expandRow = (/**
         * @param {?} row
         * @return {?}
         */
        function (row) {
            _this.expandedElement = _this.expandedElement === row ? null : row;
            if (_this.expandedElement === null) {
                _this.crudOpertaionForm = _this.fb.group({});
            }
            else {
                _this.crudOpertaionForm = _this.fb.group({});
                _this.crudOpertaionForm.addControl(_this.uniqueIdentifier, new FormControl(row[_this.uniqueIdentifier]));
                _this.editableFields.forEach((/**
                 * @param {?} ctrl
                 * @return {?}
                 */
                function (ctrl) {
                    _this.crudOpertaionForm.addControl(ctrl, new FormControl(_this.expandedElement[ctrl], (_this.requiredField && _this.requiredField.indexOf(ctrl) >= 0) ? Validators.required : null));
                }));
            }
        });
        this.bindOptions = (/**
         * @return {?}
         */
        function () {
            _this.displayedColumns = _this.columns;
            _this.editableFields = _this.editableColumns;
            _this.crudOpertaionForm = _this.fb.group({});
            if (_this.allowserverSideRequest) {
                _this.getData();
            }
            else {
                _this.dataSource.data = _this.data;
                _this.paginationOptions = _this.pageSizeOptions; // page size options
                _this.dataSource.paginator = _this.paginator; // pagination
                _this.loaded = true;
            }
            if (_this.displayedColumns.length === 0) {
                //// future Implementation
            }
            if (_this.editableFields.length === 0) {
                //// future Implementation
            }
        });
        this.getData = (/**
         * @return {?}
         */
        function () {
            _this.helper.getData(_this.sourceRequest).subscribe((/**
             * @param {?} response
             * @return {?}
             */
            function (response) {
                _this.dataSource.data = response;
            }));
        });
    }
    /**
     * @return {?}
     */
    AssureCrudTableComponent.prototype.ngOnInit = /**
     * @return {?}
     */
    function () {
        this.isSearchable = this.searchable; // search
        this.maxCharsInColumn = this.maxChar; // maximum charatcters in a column
        this.dataSource.data = [];
        this.dataSource.paginator = this.paginator;
        this.dataSource.sort = this.sort;
        this.bindOptions();
        this.globalResource = this.config.configservice.Resource;
    };
    // Search
    // Search
    /**
     * @param {?} filterValue
     * @return {?}
     */
    AssureCrudTableComponent.prototype.applyFilter = 
    // Search
    /**
     * @param {?} filterValue
     * @return {?}
     */
    function (filterValue) {
        this.dataSource.filter = filterValue.trim().toLowerCase();
    };
    /**
     * @param {?} rowData
     * @param {?} i
     * @return {?}
     */
    AssureCrudTableComponent.prototype.openEdit = /**
     * @param {?} rowData
     * @param {?} i
     * @return {?}
     */
    function (rowData, i) {
        this.k = i;
        this.highlight(rowData);
    };
    /**
     * @param {?} rowData
     * @return {?}
     */
    AssureCrudTableComponent.prototype.closeEdit = /**
     * @param {?} rowData
     * @return {?}
     */
    function (rowData) {
        this.k = -1;
        this.selectedRowIndex = -1;
    };
    /**
     * @param {?} date
     * @return {?}
     */
    AssureCrudTableComponent.prototype.formatDate = /**
     * @param {?} date
     * @return {?}
     */
    function (date) {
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
    };
    /**
     * @param {?} rowData
     * @return {?}
     */
    AssureCrudTableComponent.prototype.doneEdit = /**
     * @param {?} rowData
     * @return {?}
     */
    function (rowData) {
        for (var prop in rowData) {
            if (rowData[prop] instanceof Date) {
                rowData[prop] = this.formatDate(rowData[prop]);
            }
        }
        rowData["operation"] = 'updated';
        this.action.emit(rowData);
    };
    /**
     * @param {?} rowData
     * @return {?}
     */
    AssureCrudTableComponent.prototype.openDialog = /**
     * @param {?} rowData
     * @return {?}
     */
    function (rowData) {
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
    };
    /**
     * @param {?} elementToBeDeleted
     * @return {?}
     */
    AssureCrudTableComponent.prototype.removeFromArray = /**
     * @param {?} elementToBeDeleted
     * @return {?}
     */
    function (elementToBeDeleted) {
        /** @type {?} */
        var index = this.data.indexOf(elementToBeDeleted);
        if (index !== -1) {
            this.data.splice(index, 1); // remove element
            this.dataSource.data = this.data; // update table
        }
    };
    // Highlight row on edit click
    // Highlight row on edit click
    /**
     * @param {?} row
     * @return {?}
     */
    AssureCrudTableComponent.prototype.highlight = 
    // Highlight row on edit click
    /**
     * @param {?} row
     * @return {?}
     */
    function (row) {
        this.selectedRowIndex = row.id;
    };
    // UI toast notifications
    // UI toast notifications
    /**
     * @param {?} status
     * @param {?} message
     * @return {?}
     */
    AssureCrudTableComponent.prototype.UI_notifications = 
    // UI toast notifications
    /**
     * @param {?} status
     * @param {?} message
     * @return {?}
     */
    function (status, message) {
        this.closeEdit('UI_notifications');
    };
    AssureCrudTableComponent.decorators = [
        { type: Component, args: [{
                    selector: 'dxc-claims-crud-table',
                    template: "<mat-form-field *ngIf=\"isSearchable\" class=\"col-md-12\">\r\n  <input matInput #search (keyup)=\"applyFilter($event.target.value)\" placeholder=\"Search here....\">\r\n</mat-form-field>\r\n\r\n<!--  Add row -->\r\n\r\n<!-- Table -->\r\n<table mat-table [dataSource]=\"dataSource\" matSort class=\"mat-elevation-z8\" multiTemplateDataRows>\r\n  <ng-container matColumnDef=\"{{column}}\" *ngFor=\"let column of columns;  let i = index; let last = last;\">\r\n    <th mat-header-cell *matHeaderCellDef mat-sort-header> {{resource[column]}}\r\n      <div id=\"addRowDv\" class=\"row-create\" *ngIf=\"isAddRequired && last\">\r\n        <dxc-claims-button iconname=\"add\" [title]=\"globalResource.add\" (onclick)=\"addRow()\">\r\n        </dxc-claims-button>\r\n        <dxc-claims-button iconname=\"restore\" [title]=\"globalResource.tltrefresh\" (onclick)=\"reload()\">\r\n        </dxc-claims-button>\r\n      </div>\r\n    </th>\r\n    <td mat-cell *matCellDef=\"let element; let j = index\" class=\"cell-position\">\r\n      <p *ngIf=\"(column && column.toLowerCase() !=='actions')\">{{element[column]}}</p>\r\n      <div class=\"example-button-row expand-row-class\">\r\n        <div class=\"example-flex-container display-flex-d\" *ngIf=\"last\">\r\n          <div class=\"example-button-container button-margin\" *ngIf=\"isEditRequired\">\r\n            <dxc-claims-button iconname=\"create\" (onclick)=\"expandRow(element)\"></dxc-claims-button>\r\n          </div>\r\n          <div class=\"example-button-container\" *ngIf=\"isDeleteRequired && element[uniqueIdentifier]>0\">\r\n            <dxc-claims-button iconname=\"delete\" [title]=\"globalResource.deleteTitle\"\r\n              (onclick)=\"deleteRow(element)\"></dxc-claims-button>\r\n          </div>\r\n        </div>\r\n      </div>\r\n\r\n    </td>\r\n\r\n  </ng-container>\r\n\r\n  <ng-container matColumnDef=\"expandedDetail\" *ngIf=\"editableColumns.length !== 0\">\r\n    <td mat-cell *matCellDef=\"let element\" [attr.colspan]=\"displayedColumns.length\">\r\n      <div class=\"example-element-detail\" *ngIf=\"element == expandedElement\"\r\n        [@detailExpand]=\"element == expandedElement ? 'expanded' : 'collapsed'\">\r\n        <form [formGroup]=\"crudOpertaionForm\" (ngSubmit)=\"rowsave(element)\" class=\"form-width\">\r\n          <div class=\"group-button\">\r\n            <div>\r\n              <dxc-claims-button iconname=\"save\" [title]=\"globalResource.save\" (onclick)=\"rowsave(element)\">\r\n              </dxc-claims-button>\r\n            </div>\r\n            <a href=\"javascript:void(0);\" [matTooltip]=\"globalResource.close\" class=\"tpa-closeicon-border icon-dxc icon-dxc-border icon-primary close-icon\"\r\n              (click)=\"closeExpandRow(element)\">\r\n              <span class=\"closeIcon ng-star-inserted\"><svg height=\"24\" viewBox=\"0 0 24 24\" width=\"24\"\r\n                  xmlns=\"http://www.w3.org/2000/svg\">\r\n                  <path\r\n                    d=\"M19 6.41L17.59 5 12 10.59 6.41 5 5 6.41 10.59 12 5 17.59 6.41 19 12 13.41 17.59 19 19 17.59 13.41 12z\">\r\n                  </path>\r\n                  <path d=\"M0 0h24v24H0z\" fill=\"none\"></path>\r\n                </svg></span>\r\n            </a>\r\n          </div>\r\n          <div class=\"row col-md-12\">\r\n            <ng-container *ngFor=\"let editField of editableFields\">\r\n              <div class=\"col-md-4\">\r\n                <dxc-claims-label [text]=\"resource[editField]\"></dxc-claims-label>\r\n                <dxc-claims-textinput formControlName=\"{{editField}}\" aria-disabled=\"true\" size=\"fillParent\"\r\n                  [className]=\"crudOpertaionForm.get(editField).errors?.required ? 'classinavlid' : 'classvalid'\">\r\n                </dxc-claims-textinput>\r\n                <show-errors [control]=\"crudOpertaionForm.controls[editField]\"></show-errors>\r\n              </div>\r\n            </ng-container>\r\n          </div>\r\n\r\n\r\n        </form>\r\n      </div>\r\n    </td>\r\n  </ng-container>\r\n\r\n  <!--  Columns -->\r\n  <!-- <ng-container *ngFor=\"let column of columns; let i = index\" matColumnDef=\"{{column}}\">\r\n\r\n    <td mat-cell *matCellDef=\"let data; let j = index\" (click)=\"openEdit(data, j)\">\r\n\r\n      <p *ngIf=\"j!==k\">{{data[column]}}</p>\r\n\r\n      <mat-icon *ngIf=\"(column && column.toLowerCase()==='actions' && j!==k )\" matTooltip=\"Delete row\"\r\n        class=\"material-icons\" color=\"primary\" (click)=\"openDialog(data)\">delete</mat-icon>\r\n      <mat-icon id='edit{{j}}' *ngIf=\"(column && column.toLowerCase()==='actions' && j!==k )\" matTooltip=\"Edit row\"\r\n        class=\"material-icons\" color=\"primary\" (click)=\"openEdit(data, j)\">editors</mat-icon>\r\n\r\n      <mat-icon *ngIf=\"(column && column.toLowerCase()==='actions' && j===k )\" matTooltip=\"Update row\"\r\n        class=\"material-icons\" color=\"primary\" (click)=\"doneEdit(data)\">done</mat-icon>\r\n      <mat-icon *ngIf=\"(column && column.toLowerCase()==='actions' && j===k )\" matTooltip=\"Cancel\"\r\n        class=\"material-icons\" color=\"primary\" (click)=\"closeEdit(data)\">clear</mat-icon>\r\n    </td>\r\n\r\n  </ng-container> -->\r\n\r\n\r\n  <tr mat-header-row *matHeaderRowDef=\"displayedColumns\"></tr>\r\n  <tr mat-row *matRowDef=\"let element; columns: displayedColumns;\" class=\"container example-element-row\"\r\n    [class.example-expanded-row]=\"expandedElement === element\">\r\n  </tr>\r\n  <tr mat-row *matRowDef=\"let row; columns: ['expandedDetail']\" class=\"example-detail-row\"></tr>\r\n\r\n  <!-- <tr mat-header-row *matHeaderRowDef=\"displayedColumns\"></tr>\r\n  <tr mat-row *matRowDef=\"let row; columns: displayedColumns;\" [ngClass]=\"{'highlight': selectedRowIndex == row.id}\">\r\n\r\n  </tr> -->\r\n\r\n</table>\r\n<mat-paginator [pageSizeOptions]=\"paginationOptions\" showFirstLastButtons *ngIf=\"allowpagination && loaded\">\r\n</mat-paginator>\r\n<!-- <mat-paginator [pageSizeOptions]=\"[5, 10, 25, 100]\"></mat-paginator> -->\r\n",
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
    AssureCrudTableComponent.ctorParameters = function () { return [
        { type: FormBuilder },
        { type: MatDialog },
        { type: CrudTableService },
        { type: MessageService },
        { type: ConfirmationDialogService },
        { type: ConfigurationsetupService }
    ]; };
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
        isEditRequired: [{ type: Input }],
        isDeleteRequired: [{ type: Input }],
        uniqueIdentifier: [{ type: Input }],
        resource: [{ type: Input }],
        action: [{ type: Output }],
        paginator: [{ type: ViewChild, args: [MatPaginator, { read: ElementRef, static: false },] }],
        sort: [{ type: ViewChild, args: [MatSort, { read: ElementRef, static: false },] }]
    };
    return AssureCrudTableComponent;
}());
export { AssureCrudTableComponent };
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
    AssureCrudTableComponent.prototype.isEditRequired;
    /** @type {?} */
    AssureCrudTableComponent.prototype.isDeleteRequired;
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
    AssureCrudTableComponent.prototype.globalResource;
    /** @type {?} */
    AssureCrudTableComponent.prototype.reload;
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
    /**
     * @type {?}
     * @private
     */
    AssureCrudTableComponent.prototype.confirmationDialogService;
    /**
     * @type {?}
     * @private
     */
    AssureCrudTableComponent.prototype.config;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiY3J1ZC10YWJsZS5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL2NydWQtdGFibGUvY3J1ZC10YWJsZS5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7O0FBQUEsT0FBTyxFQUFFLHlCQUF5QixFQUFFLE1BQU0sc0RBQXNELENBQUM7QUFDakcsT0FBTyxFQUFFLHlCQUF5QixFQUFFLE1BQU0scURBQXFELENBQUM7QUFDaEcsT0FBTyxFQUFhLFdBQVcsRUFBRSxXQUFXLEVBQUUsVUFBVSxFQUFFLE1BQU0sZ0JBQWdCLENBQUM7QUFDakYsT0FBTyxFQUFFLGNBQWMsRUFBRSxNQUFNLDBDQUEwQyxDQUFDO0FBRTFFLE9BQU8sRUFBRSxTQUFTLEVBQVUsS0FBSyxFQUFFLE1BQU0sRUFBRSxZQUFZLEVBQUUsU0FBUyxFQUFFLFVBQVUsRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUN0RyxPQUFPLEVBQUUsWUFBWSxFQUFFLGtCQUFrQixFQUFFLFNBQVMsRUFBbUIsT0FBTyxFQUFFLE1BQU0sbUJBQW1CLENBQUM7QUFDMUcsT0FBTyxFQUFFLE9BQU8sRUFBRSxLQUFLLEVBQUUsS0FBSyxFQUFFLFVBQVUsRUFBRSxPQUFPLEVBQUUsTUFBTSxxQkFBcUIsQ0FBQztBQUNqRixPQUFPLEVBQUUsZ0JBQWdCLEVBQUUsTUFBTSw4Q0FBOEMsQ0FBQztBQUVoRjtJQTJERSxrQ0FBb0IsRUFBZSxFQUFTLE1BQWlCLEVBQ25ELE1BQXdCLEVBQVUsY0FBOEIsRUFDaEUseUJBQW9ELEVBQ3BELE1BQWlDO1FBSDNDLGlCQUlDO1FBSm1CLE9BQUUsR0FBRixFQUFFLENBQWE7UUFBUyxXQUFNLEdBQU4sTUFBTSxDQUFXO1FBQ25ELFdBQU0sR0FBTixNQUFNLENBQWtCO1FBQVUsbUJBQWMsR0FBZCxjQUFjLENBQWdCO1FBQ2hFLDhCQUF5QixHQUF6Qix5QkFBeUIsQ0FBMkI7UUFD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MEM7O0lBbUIxQywwQ0FFQzs7SUFPRCwyREFFQzs7SUFrRkQsMENBc0NDOztJQUNELDZDQW1CQzs7SUFFRCwyQ0F3QkM7O0lBTUQsa0RBZ0JDOztJQUVELDZDQWFDOztJQUVELCtDQXFCQzs7SUFFRCwyQ0FJQzs7Ozs7SUFwUVcsc0NBQXVCOztJQUFFLDBDQUF3Qjs7Ozs7SUFDM0QsMENBQWdDOzs7OztJQUFFLGtEQUFzQzs7Ozs7SUFDeEUsNkRBQTREOzs7OztJQUM1RCwwQ0FBeUMiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBDb25maXJtYXRpb25EaWFsb2dTZXJ2aWNlIH0gZnJvbSAnLi8uLi9jb25maXJtYXRpb24tZGlhbG9nL2NvbmZpcm1hdGlvbi1kaWFsb2cuc2VydmljZSc7XHJcbmltcG9ydCB7IENvbmZpZ3VyYXRpb25zZXR1cFNlcnZpY2UgfSBmcm9tICcuLy4uLy4uL3NlcnZpY2VzL3N0YXJ0dXAvY29uZmlndXJhdGlvbnNldHVwLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBGb3JtR3JvdXAsIEZvcm1Db250cm9sLCBGb3JtQnVpbGRlciwgVmFsaWRhdG9ycyB9IGZyb20gJ0Bhbmd1bGFyL2Zvcm1zJztcclxuaW1wb3J0IHsgTWVzc2FnZVNlcnZpY2UgfSBmcm9tICcuLy4uLy4uL3NlcnZpY2VzL3RvYXN0ZXIvbWVzc2FnZS5zZXJ2aWNlJztcclxuaW1wb3J0IHsgSVJlcXVlc3QgfSBmcm9tICcuLy4uLy4uL21vZGVscy9zdGFydHVwL2NvbmZpZ3VyYXRpb24ubW9kZWwnO1xyXG5pbXBvcnQgeyBDb21wb25lbnQsIE9uSW5pdCwgSW5wdXQsIE91dHB1dCwgRXZlbnRFbWl0dGVyLCBWaWV3Q2hpbGQsIEVsZW1lbnRSZWYgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgTWF0UGFnaW5hdG9yLCBNYXRUYWJsZURhdGFTb3VyY2UsIE1hdERpYWxvZywgTUFUX0RJQUxPR19EQVRBLCBNYXRTb3J0IH0gZnJvbSAnQGFuZ3VsYXIvbWF0ZXJpYWwnO1xyXG5pbXBvcnQgeyBhbmltYXRlLCBzdGF0ZSwgc3R5bGUsIHRyYW5zaXRpb24sIHRyaWdnZXIgfSBmcm9tICdAYW5ndWxhci9hbmltYXRpb25zJztcclxuaW1wb3J0IHsgQ3J1ZFRhYmxlU2VydmljZSB9IGZyb20gJy4uLy4uL3NlcnZpY2VzL2NydWQtdGFibGUvY3J1ZC10YWJsZS5zZXJ2aWNlJztcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiAnZHhjLWNsYWltcy1jcnVkLXRhYmxlJyxcclxuICB0ZW1wbGF0ZVVybDogJy4vY3J1ZC10YWJsZS5jb21wb25lbnQuaHRtbCcsXHJcbiAgc3R5bGVVcmxzOiBbJy4vY3J1ZC10YWJsZS5jb21wb25lbnQuc2NzcyddLFxyXG4gIHByb3ZpZGVyczogW0NydWRUYWJsZVNlcnZpY2VdLFxyXG4gIGFuaW1hdGlvbnM6IFtcclxuICAgIHRyaWdnZXIoJ2RldGFpbEV4cGFuZCcsIFtcclxuICAgICAgc3RhdGUoJ2NvbGxhcHNlZCcsIHN0eWxlKHsgaGVpZ2h0OiAnMHB4JywgbWluSGVpZ2h0OiAnMCcgfSkpLFxyXG4gICAgICBzdGF0ZSgnZXhwYW5kZWQnLCBzdHlsZSh7IGhlaWdodDogJyonIH0pKSxcclxuICAgICAgdHJhbnNpdGlvbignZXhwYW5kZWQgPD0+IGNvbGxhcHNlZCcsIGFuaW1hdGUoJzIyNW1zIGN1YmljLWJlemllcigwLjQsIDAuMCwgMC4yLCAxKScpKSxcclxuICAgIF0pLFxyXG4gIF0sXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBBc3N1cmVDcnVkVGFibGVDb21wb25lbnQgaW1wbGVtZW50cyBPbkluaXQge1xyXG4gIEBJbnB1dCgpIGRhdGE6IGFueTtcclxuICBASW5wdXQoKSBjb2x1bW5zOiBhbnlcclxuICBASW5wdXQoKSBlZGl0YWJsZUNvbHVtbnM6IGFueTtcclxuICBASW5wdXQoKSBkYXRlQ29sdW1uczogYW55O1xyXG4gIEBJbnB1dCgpIHJlcXVpcmVkRmllbGQ6IHN0cmluZ1tdO1xyXG4gIEBJbnB1dCgpIGFsbG93cGFnaW5hdGlvbiA9IGZhbHNlO1xyXG4gIEBJbnB1dCgpIHBhZ2VTaXplT3B0aW9uczogW3N0cmluZ107XHJcbiAgQElucHV0KCkgbm90aWZpY2F0aW9uOiBhbnk7XHJcbiAgQElucHV0KCkgc2VhcmNoYWJsZTogYm9vbGVhbjtcclxuICBASW5wdXQoKSBtYXhDaGFyOiBudW1iZXI7XHJcbiAgQElucHV0KCkgc291cmNlUmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgQElucHV0KCkgZGVsZXRlUmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgQElucHV0KCkgZWRpdFJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIEBJbnB1dCgpIGNyZWF0ZVJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIEBJbnB1dCgpIGFsbG93c2VydmVyU2lkZVJlcXVlc3QgPSBmYWxzZTtcclxuICBASW5wdXQoKSBpc0FkZFJlcXVpcmVkID0gZmFsc2U7XHJcbiAgQElucHV0KCkgaXNFZGl0UmVxdWlyZWQgPSBmYWxzZTtcclxuICBASW5wdXQoKSBpc0RlbGV0ZVJlcXVpcmVkID0gZmFsc2U7XHJcbiAgQElucHV0KCkgdW5pcXVlSWRlbnRpZmllciA9ICcnO1xyXG4gIEBJbnB1dCgpIHJlc291cmNlOiB7IFtrZXk6IHN0cmluZ106IHN0cmluZyB9O1xyXG4gIC8vQ2hpbGQgdG8gUGFyZW50XHJcbiAgQE91dHB1dCgpIGFjdGlvbiA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG5cclxuICBAVmlld0NoaWxkKE1hdFBhZ2luYXRvciwgeyByZWFkOiBFbGVtZW50UmVmLCBzdGF0aWM6IGZhbHNlIH0pIHBhZ2luYXRvcjogTWF0UGFnaW5hdG9yO1xyXG4gIEBWaWV3Q2hpbGQoTWF0U29ydCwgeyByZWFkOiBFbGVtZW50UmVmLCBzdGF0aWM6IGZhbHNlIH0pIHNvcnQ6IE1hdFNvcnQ7XHJcblxyXG5cclxuXHJcbiAgcHVibGljIGNydWRPcGVydGFpb25Gb3JtOiBGb3JtR3JvdXA7XHJcbiAgZGlzcGxheWVkQ29sdW1uczogc3RyaW5nW10gPSBudWxsXHJcbiAgZWRpdGFibGVGaWVsZHMgPSBbXTtcclxuICBkYXRlRmllbGRzID0gW107XHJcbiAgcGFnaW5hdGlvbk9wdGlvbnMgPSBbXTtcclxuICBrOiBudW1iZXI7XHJcbiAgcm93RGF0YTogYW55O1xyXG4gIGlzU2VhcmNoYWJsZTogYm9vbGVhbjtcclxuICBzZWxlY3RlZFJvd0luZGV4OiBudW1iZXIgPSAtMTtcclxuICBtYXhDaGFyc0luQ29sdW1uOiBudW1iZXI7XHJcbiAgbWVzc2FnZTogc3RyaW5nO1xyXG4gIGlzRW5hYmxlZDogYm9vbGVhbjtcclxuICBleHBhbmRlZEVsZW1lbnQgPSBudWxsO1xyXG4gIGxvYWRlZCA9IGZhbHNlO1xyXG4gIGRhdGFTb3VyY2UgPSBuZXcgTWF0VGFibGVEYXRhU291cmNlKG51bGwpO1xyXG4gIGdsb2JhbFJlc291cmNlOiB7IFtrZXk6IHN0cmluZ106IHN0cmluZyB9O1xyXG5cclxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIGZiOiBGb3JtQnVpbGRlciwgcHVibGljIGRpYWxvZzogTWF0RGlhbG9nLFxyXG4gICAgcHJpdmF0ZSBoZWxwZXI6IENydWRUYWJsZVNlcnZpY2UsIHByaXZhdGUgbWVzc2FnZVNlcnZpY2U6IE1lc3NhZ2VTZXJ2aWNlLFxyXG4gICAgcHJpdmF0ZSBjb25maXJtYXRpb25EaWFsb2dTZXJ2aWNlOiBDb25maXJtYXRpb25EaWFsb2dTZXJ2aWNlLFxyXG4gICAgcHJpdmF0ZSBjb25maWc6IENvbmZpZ3VyYXRpb25zZXR1cFNlcnZpY2UpIHtcclxuICB9XHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gICAgdGhpcy5pc1NlYXJjaGFibGUgPSB0aGlzLnNlYXJjaGFibGU7IC8vIHNlYXJjaFxyXG4gICAgdGhpcy5tYXhDaGFyc0luQ29sdW1uID0gdGhpcy5tYXhDaGFyOyAvLyBtYXhpbXVtIGNoYXJhdGN0ZXJzIGluIGEgY29sdW1uXHJcbiAgICB0aGlzLmRhdGFTb3VyY2UuZGF0YSA9IFtdO1xyXG4gICAgdGhpcy5kYXRhU291cmNlLnBhZ2luYXRvciA9IHRoaXMucGFnaW5hdG9yO1xyXG4gICAgdGhpcy5kYXRhU291cmNlLnNvcnQgPSB0aGlzLnNvcnQ7XHJcbiAgICB0aGlzLmJpbmRPcHRpb25zKCk7XHJcbiAgICB0aGlzLmdsb2JhbFJlc291cmNlID0gdGhpcy5jb25maWcuY29uZmlnc2VydmljZS5SZXNvdXJjZTtcclxuICB9XHJcblxyXG5cclxuICByZWxvYWQgPSAoKSA9PiB7XHJcbiAgICB0aGlzLmJpbmRPcHRpb25zKCk7XHJcbiAgfVxyXG5cclxuICAvLyBTZWFyY2hcclxuICBhcHBseUZpbHRlcihmaWx0ZXJWYWx1ZTogc3RyaW5nKSB7XHJcbiAgICB0aGlzLmRhdGFTb3VyY2UuZmlsdGVyID0gZmlsdGVyVmFsdWUudHJpbSgpLnRvTG93ZXJDYXNlKCk7XHJcbiAgfVxyXG5cclxuICBzZXREYXRhU291cmNlQXR0cmlidXRlcyA9ICgpID0+IHtcclxuICAgIHRoaXMuZGF0YVNvdXJjZS5zb3J0ID0gdGhpcy5zb3J0O1xyXG4gIH1cclxuXHJcbiAgb3BlbkVkaXQocm93RGF0YTogYW55LCBpOiBudW1iZXIpIHtcclxuICAgIHRoaXMuayA9IGk7XHJcbiAgICB0aGlzLmhpZ2hsaWdodChyb3dEYXRhKTtcclxuICB9XHJcblxyXG4gIGNsb3NlRWRpdChyb3dEYXRhOiBhbnkpIHtcclxuICAgIHRoaXMuayA9IC0xO1xyXG4gICAgdGhpcy5zZWxlY3RlZFJvd0luZGV4ID0gLTE7XHJcbiAgfVxyXG5cclxuICBmb3JtYXREYXRlKGRhdGUpIHtcclxuICAgIHZhciBtb250aE5hbWVzID0gW1xyXG4gICAgICBcIkphbnVhcnlcIiwgXCJGZWJydWFyeVwiLCBcIk1hcmNoXCIsXHJcbiAgICAgIFwiQXByaWxcIiwgXCJNYXlcIiwgXCJKdW5lXCIsIFwiSnVseVwiLFxyXG4gICAgICBcIkF1Z3VzdFwiLCBcIlNlcHRlbWJlclwiLCBcIk9jdG9iZXJcIixcclxuICAgICAgXCJOb3ZlbWJlclwiLCBcIkRlY2VtYmVyXCJcclxuICAgIF07XHJcblxyXG4gICAgdmFyIGRheSA9IGRhdGUuZ2V0RGF0ZSgpO1xyXG4gICAgdmFyIG1vbnRoSW5kZXggPSBkYXRlLmdldE1vbnRoKCk7XHJcbiAgICB2YXIgeWVhciA9IGRhdGUuZ2V0RnVsbFllYXIoKTtcclxuXHJcbiAgICByZXR1cm4geWVhciArICctJyArIFttb250aEluZGV4ICsgMV0gKyAnLScgKyBkYXk7XHJcbiAgfVxyXG5cclxuICBkb25lRWRpdChyb3dEYXRhOiBhbnkpIHtcclxuICAgIGZvciAobGV0IHByb3AgaW4gcm93RGF0YSkge1xyXG4gICAgICBpZiAocm93RGF0YVtwcm9wXSBpbnN0YW5jZW9mIERhdGUpIHtcclxuICAgICAgICByb3dEYXRhW3Byb3BdID0gdGhpcy5mb3JtYXREYXRlKHJvd0RhdGFbcHJvcF0pXHJcbiAgICAgIH1cclxuICAgIH1cclxuICAgIHJvd0RhdGFbXCJvcGVyYXRpb25cIl0gPSAndXBkYXRlZCc7XHJcblxyXG4gICAgdGhpcy5hY3Rpb24uZW1pdChyb3dEYXRhKTtcclxuICB9XHJcblxyXG4gIG9wZW5EaWFsb2cocm93RGF0YTogYW55KTogdm9pZCB7XHJcbiAgICAvLyBjb25zdCBkaWFsb2dSZWYgPSB0aGlzLmRpYWxvZy5vcGVuKERpYWxvZ0NvbXBvbmVudCwge1xyXG4gICAgLy8gICB3aWR0aDogcm93RGF0YSA9PT0gJ2FkZCcgPyAnMzAwcHgnIDogJzI1MHB4JyxcclxuICAgIC8vICAgZGF0YTogcm93RGF0YSA9PT0gJ2FkZCcgPyB7ICdjb2x1bW5zJzogdGhpcy5jb2x1bW5zLCAnZGF0ZUZpZWxkcyc6IHRoaXMuZGF0ZUNvbHVtbnMgfSA6IHJvd0RhdGFcclxuICAgIC8vIH0pO1xyXG5cclxuICAgIC8vIGRpYWxvZ1JlZi5hZnRlckNsb3NlZCgpLnN1YnNjcmliZShyZXN1bHQgPT4ge1xyXG5cclxuICAgIC8vICAgaWYgKHJlc3VsdC5kYXRhICYmIHJlc3VsdC5kYXRhLm9wZXJhdGlvbiA9PT0gJ2RlbGV0ZWQnKSB7IC8vZG9uZURlbGV0ZVxyXG5cclxuICAgIC8vICAgICB0aGlzLmFjdGlvbi5lbWl0KHJlc3VsdC5kYXRhKTtcclxuICAgIC8vICAgICB0aGlzLnJlbW92ZUZyb21BcnJheShyZXN1bHQuZGF0YSlcclxuXHJcbiAgICAvLyAgICAgaWYgKHRoaXMubm90aWZpY2F0aW9uICYmIHRoaXMubm90aWZpY2F0aW9uLmxlbmd0aCA+IDApXHJcbiAgICAvLyAgICAgICB0aGlzLlVJX25vdGlmaWNhdGlvbnModGhpcy5ub3RpZmljYXRpb25bMF0sIHRoaXMubm90aWZpY2F0aW9uWzFdKTtcclxuICAgIC8vICAgICBlbHNlXHJcbiAgICAvLyAgICAgICB0aGlzLlVJX25vdGlmaWNhdGlvbnMoJycsICdEZWxldGUgYWN0aW9uIGNvbXBsZXRlZCEnKTsvLyBkZWZhdWx0IGRlbGV0ZSBub3RpZmljYXRpb25cclxuICAgIC8vICAgfVxyXG5cclxuICAgIC8vICAgaWYgKHJlc3VsdC5kYXRhICYmIHJlc3VsdC5kYXRhLm9wZXJhdGlvbiA9PT0gJ2FkZGVkJykgeyAvL2RvbmVBZGRcclxuXHJcbiAgICAvLyAgICAgdGhpcy5hY3Rpb24uZW1pdChyZXN1bHQuZGF0YSk7XHJcblxyXG4gICAgLy8gICAgIGlmICh0aGlzLm5vdGlmaWNhdGlvbiAmJiB0aGlzLm5vdGlmaWNhdGlvbi5sZW5ndGggPiAwKVxyXG4gICAgLy8gICAgICAgdGhpcy5VSV9ub3RpZmljYXRpb25zKHRoaXMubm90aWZpY2F0aW9uWzBdLCB0aGlzLm5vdGlmaWNhdGlvblsxXSk7XHJcbiAgICAvLyAgICAgZWxzZVxyXG4gICAgLy8gICAgICAgdGhpcy5VSV9ub3RpZmljYXRpb25zKCcnLCAnQWRkIGFjdGlvbiBjb21wbGV0ZWQhJyk7Ly8gZGVmYXVsdCBhZGQgbm90aWZpY2F0aW9uXHJcbiAgICAvLyAgIH1cclxuICAgIC8vIH0pO1xyXG4gIH1cclxuXHJcbiAgcmVtb3ZlRnJvbUFycmF5KGVsZW1lbnRUb0JlRGVsZXRlZDogc3RyaW5nKSB7XHJcbiAgICBjb25zdCBpbmRleDogbnVtYmVyID0gdGhpcy5kYXRhLmluZGV4T2YoZWxlbWVudFRvQmVEZWxldGVkKTtcclxuICAgIGlmIChpbmRleCAhPT0gLTEpIHtcclxuICAgICAgdGhpcy5kYXRhLnNwbGljZShpbmRleCwgMSk7IC8vIHJlbW92ZSBlbGVtZW50XHJcbiAgICAgIHRoaXMuZGF0YVNvdXJjZS5kYXRhID0gdGhpcy5kYXRhOyAvLyB1cGRhdGUgdGFibGVcclxuICAgIH1cclxuICB9XHJcblxyXG4gIC8vIEhpZ2hsaWdodCByb3cgb24gZWRpdCBjbGlja1xyXG4gIGhpZ2hsaWdodChyb3cpIHtcclxuICAgIHRoaXMuc2VsZWN0ZWRSb3dJbmRleCA9IHJvdy5pZDtcclxuICB9XHJcblxyXG4gIGFkZFJvdyA9ICgpID0+IHtcclxuICAgIGlmICh0aGlzLmlzQWRkUmVxdWlyZWQpIHtcclxuICAgICAgbGV0IGlzTmV3cmVjb3JkRm91bmQgPSBmYWxzZTtcclxuICAgICAgZm9yIChsZXQgaSA9IDA7IGkgPCB0aGlzLmRhdGFTb3VyY2UuZGF0YS5sZW5ndGg7IGkrKykge1xyXG4gICAgICAgIGlmICh0aGlzLmRhdGFTb3VyY2UuZGF0YVtpXVt0aGlzLnVuaXF1ZUlkZW50aWZpZXJdIDw9IDApIHtcclxuICAgICAgICAgIGlzTmV3cmVjb3JkRm91bmQgPSB0cnVlO1xyXG4gICAgICAgICAgYnJlYWs7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcblxyXG4gICAgICBpZiAoaXNOZXdyZWNvcmRGb3VuZCkge1xyXG4gICAgICAgIHJldHVybjtcclxuICAgICAgfVxyXG5cclxuICAgICAgY29uc3QgY29scyA9IFt0aGlzLnVuaXF1ZUlkZW50aWZpZXIsIC4uLnRoaXMuZGlzcGxheWVkQ29sdW1ucywgLi4udGhpcy5lZGl0YWJsZUZpZWxkc107XHJcbiAgICAgIGxldCBuZXdSb3cgPSB7fTtcclxuICAgICAgbmV3Um93W3RoaXMudW5pcXVlSWRlbnRpZmllcl0gPSAwO1xyXG4gICAgICB0aGlzLmNydWRPcGVydGFpb25Gb3JtID0gdGhpcy5mYi5ncm91cCh7fSk7XHJcbiAgICAgIGNvbHMuZm9yRWFjaCgoY29sKSA9PiB7XHJcbiAgICAgICAgaWYgKGNvbCAmJiBjb2wudG9Mb3dlckNhc2UoKSAhPT0gJ2FjdGlvbnMnKSB7XHJcbiAgICAgICAgICBpZiAoY29sICYmIGNvbC50b0xvd2VyQ2FzZSgpID09PSB0aGlzLnVuaXF1ZUlkZW50aWZpZXIudG9Mb3dlckNhc2UoKSkge1xyXG4gICAgICAgICAgICBuZXdSb3dbY29sXSA9IDA7XHJcbiAgICAgICAgICAgIHRoaXMuY3J1ZE9wZXJ0YWlvbkZvcm0uYWRkQ29udHJvbChjb2wsIG5ldyBGb3JtQ29udHJvbCgwLFxyXG4gICAgICAgICAgICAgICh0aGlzLnJlcXVpcmVkRmllbGQgJiYgdGhpcy5yZXF1aXJlZEZpZWxkLmluZGV4T2YoY29sKSA+PSAwKSA/IFZhbGlkYXRvcnMucmVxdWlyZWQgOiBudWxsKSk7XHJcbiAgICAgICAgICB9IGVsc2Uge1xyXG4gICAgICAgICAgICBuZXdSb3dbY29sXSA9ICcnO1xyXG4gICAgICAgICAgICB0aGlzLmNydWRPcGVydGFpb25Gb3JtLmFkZENvbnRyb2woY29sLCBuZXcgRm9ybUNvbnRyb2woJycsXHJcbiAgICAgICAgICAgICAgKHRoaXMucmVxdWlyZWRGaWVsZCAmJiB0aGlzLnJlcXVpcmVkRmllbGQuaW5kZXhPZihjb2wpID49IDApID8gVmFsaWRhdG9ycy5yZXF1aXJlZCA6IG51bGwpKTtcclxuICAgICAgICAgIH1cclxuXHJcbiAgICAgICAgfVxyXG4gICAgICB9KTtcclxuICAgICAgY29uc3QgZGF0YSA9IHRoaXMuZGF0YVNvdXJjZS5kYXRhO1xyXG4gICAgICBkYXRhLnVuc2hpZnQobmV3Um93KTtcclxuXHJcbiAgICAgIHRoaXMuZXhwYW5kZWRFbGVtZW50ID0gbmV3Um93O1xyXG4gICAgICB0aGlzLmRhdGFTb3VyY2UuZGF0YSA9IFsuLi5kYXRhXTtcclxuICAgIH1cclxuICB9XHJcbiAgZGVsZXRlUm93ID0gKHJvdykgPT4ge1xyXG4gICAgY29uc3Qgb3B0aW9ucyA9IHtcclxuICAgICAgdGl0bGU6IHRoaXMuY29uZmlnLmNvbmZpZ3NlcnZpY2UuUmVzb3VyY2UuZGVsZXRlVGl0bGUsXHJcbiAgICAgIG1lc3NhZ2U6IHRoaXMuY29uZmlnLmNvbmZpZ3NlcnZpY2UuUmVzb3VyY2UuY29uZmlybURlbGV0ZU1zZyxcclxuICAgICAgY2FuY2VsVGV4dDogdGhpcy5jb25maWcuY29uZmlnc2VydmljZS5SZXNvdXJjZS5jYW5jZWxCdXR0b25UZXh0LFxyXG4gICAgICBjb25maXJtVGV4dDogdGhpcy5jb25maWcuY29uZmlnc2VydmljZS5SZXNvdXJjZS5jb25maXJtVGl0bGVcclxuICAgIH07XHJcbiAgICB0aGlzLmNvbmZpcm1hdGlvbkRpYWxvZ1NlcnZpY2UuY29uZmlybShvcHRpb25zKTtcclxuICAgIHRoaXMuY29uZmlybWF0aW9uRGlhbG9nU2VydmljZS5jb25maXJtZWQoKS5zdWJzY3JpYmUoY29uZmlybWVkID0+IHtcclxuICAgICAgaWYgKGNvbmZpcm1lZCkge1xyXG4gICAgICAgIGNvbnN0IGluZGV4ID0gdGhpcy5kYXRhU291cmNlLmRhdGEuaW5kZXhPZihyb3cpO1xyXG4gICAgICAgIHRoaXMuZGF0YVNvdXJjZS5kYXRhLnNwbGljZShpbmRleCwgMSk7XHJcbiAgICAgICAgY29uc3QgZGF0YSA9IHRoaXMuZGF0YVNvdXJjZS5kYXRhO1xyXG4gICAgICAgIHRoaXMuZGF0YVNvdXJjZS5kYXRhID0gWy4uLmRhdGFdO1xyXG4gICAgICAgIHRoaXMuaGVscGVyLmRlbGV0ZURhdGEodGhpcy5kZWxldGVSZXF1ZXN0LCB0aGlzLnVuaXF1ZUlkZW50aWZpZXIsIHJvdykuc3Vic2NyaWJlKChyZXNwb25zZSkgPT4ge1xyXG4gICAgICAgICAgdGhpcy5tZXNzYWdlU2VydmljZS5TdWNjZXNzKHRoaXMucmVzb3VyY2UuZGVsZXRlU3VjY2Vzcyk7XHJcbiAgICAgICAgfSk7XHJcbiAgICAgIH1cclxuICAgIH0pO1xyXG4gIH1cclxuXHJcbiAgcm93c2F2ZSA9IChyb3cpID0+IHtcclxuICAgIGlmICh0aGlzLmNydWRPcGVydGFpb25Gb3JtLmludmFsaWQpIHtcclxuICAgICAgcmV0dXJuIGZhbHNlO1xyXG4gICAgfVxyXG4gICAgY29uc3QgSWQgPSByb3dbdGhpcy51bmlxdWVJZGVudGlmaWVyXTtcclxuICAgIHRoaXMuaGVscGVyLnNhdmVEYXRhKHRoaXMuY3JlYXRlUmVxdWVzdCwgdGhpcy5jcnVkT3BlcnRhaW9uRm9ybS5nZXRSYXdWYWx1ZSgpKS5zdWJzY3JpYmUoKHJlc3BvbnNlKSA9PiB7XHJcbiAgICAgIC8vIGNvbnN0IGRhdGEgPSB0aGlzLmRhdGFTb3VyY2UuZGF0YS5mb3JFYWNoKChyb3dsb29wKSA9PiB7XHJcbiAgICAgIC8vICAgaWYgKHJvd2xvb3BbdGhpcy51bmlxdWVJZGVudGlmaWVyXSA9PT0gSWQpIHtcclxuICAgICAgLy8gICAgIHJvd2xvb3AgPSByZXNwb25zZTtcclxuICAgICAgLy8gICB9XHJcbiAgICAgIC8vIH0pO1xyXG4gICAgICBsZXQgaiA9IDA7XHJcbiAgICAgIGZvciAobGV0IGkgPSAwOyBpIDwgdGhpcy5kYXRhU291cmNlLmRhdGEubGVuZ3RoOyBpKyspIHtcclxuICAgICAgICBpZiAodGhpcy5kYXRhU291cmNlLmRhdGFbaV1bdGhpcy51bmlxdWVJZGVudGlmaWVyXSA9PT0gSWQpIHtcclxuICAgICAgICAgIHRoaXMuZGF0YVNvdXJjZS5kYXRhW2ldID0gcmVzcG9uc2U7XHJcbiAgICAgICAgICBqID0gaTtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuXHJcbiAgICAgIGNvbnN0IGRhdGEgPSB0aGlzLmRhdGFTb3VyY2UuZGF0YTtcclxuICAgICAgZGF0YVtqXSA9IHJlc3BvbnNlO1xyXG4gICAgICB0aGlzLmRhdGFTb3VyY2UuZGF0YSA9IFsuLi5kYXRhXTtcclxuICAgICAgdGhpcy5tZXNzYWdlU2VydmljZS5TdWNjZXNzKHRoaXMucmVzb3VyY2Uuc2F2ZVN1Y2Nlc3MpO1xyXG4gICAgfSk7XHJcbiAgfVxyXG4gIC8vIFVJIHRvYXN0IG5vdGlmaWNhdGlvbnNcclxuICBVSV9ub3RpZmljYXRpb25zKHN0YXR1czogc3RyaW5nLCBtZXNzYWdlOiBzdHJpbmcpIHtcclxuICAgIHRoaXMuY2xvc2VFZGl0KCdVSV9ub3RpZmljYXRpb25zJyk7XHJcbiAgfVxyXG5cclxuICBjbG9zZUV4cGFuZFJvdyA9IChyb3cpID0+IHtcclxuICAgIHRoaXMuZXhwYW5kZWRFbGVtZW50ID0gbnVsbDtcclxuICAgIHRoaXMuY3J1ZE9wZXJ0YWlvbkZvcm0gPSB0aGlzLmZiLmdyb3VwKHt9KTtcclxuICAgIGlmICghdGhpcy5pc0VkaXRSZXF1aXJlZCkge1xyXG4gICAgICBsZXQgZGF0YURlZiA9IFsuLi50aGlzLmRhdGFTb3VyY2UuZGF0YV07XHJcbiAgICAgIGNvbnN0IHJvd0lkID0gcm93W3RoaXMudW5pcXVlSWRlbnRpZmllcl07XHJcbiAgICAgIGxldCBpbmRleCA9IC0xO1xyXG4gICAgICBmb3IgKGxldCBpID0gMDsgaSA8IGRhdGFEZWYubGVuZ3RoOyBpKyspIHtcclxuICAgICAgICBpZiAoZGF0YURlZltpXVt0aGlzLnVuaXF1ZUlkZW50aWZpZXJdID09PSByb3dJZCkge1xyXG4gICAgICAgICAgaW5kZXggPSBpO1xyXG4gICAgICAgICAgYnJlYWs7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICAgIGRhdGFEZWYuc3BsaWNlKGluZGV4LCAxKTtcclxuICAgICAgdGhpcy5kYXRhU291cmNlLmRhdGEgPSBbLi4uZGF0YURlZl07XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBleHBhbmRSb3cgPSAocm93KSA9PiB7XHJcbiAgICB0aGlzLmV4cGFuZGVkRWxlbWVudCA9IHRoaXMuZXhwYW5kZWRFbGVtZW50ID09PSByb3cgPyBudWxsIDogcm93O1xyXG4gICAgaWYgKHRoaXMuZXhwYW5kZWRFbGVtZW50ID09PSBudWxsKSB7XHJcbiAgICAgIHRoaXMuY3J1ZE9wZXJ0YWlvbkZvcm0gPSB0aGlzLmZiLmdyb3VwKHt9KTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMuY3J1ZE9wZXJ0YWlvbkZvcm0gPSB0aGlzLmZiLmdyb3VwKHt9KTtcclxuICAgICAgdGhpcy5jcnVkT3BlcnRhaW9uRm9ybS5hZGRDb250cm9sKHRoaXMudW5pcXVlSWRlbnRpZmllciwgbmV3IEZvcm1Db250cm9sKHJvd1t0aGlzLnVuaXF1ZUlkZW50aWZpZXJdKSk7XHJcblxyXG4gICAgICB0aGlzLmVkaXRhYmxlRmllbGRzLmZvckVhY2goKGN0cmwpID0+IHtcclxuICAgICAgICB0aGlzLmNydWRPcGVydGFpb25Gb3JtLmFkZENvbnRyb2woY3RybCwgbmV3IEZvcm1Db250cm9sKHRoaXMuZXhwYW5kZWRFbGVtZW50W2N0cmxdLFxyXG4gICAgICAgICAgKHRoaXMucmVxdWlyZWRGaWVsZCAmJiB0aGlzLnJlcXVpcmVkRmllbGQuaW5kZXhPZihjdHJsKSA+PSAwKSA/IFZhbGlkYXRvcnMucmVxdWlyZWQgOiBudWxsKSk7XHJcbiAgICAgIH0pO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgYmluZE9wdGlvbnMgPSAoKSA9PiB7XHJcbiAgICB0aGlzLmRpc3BsYXllZENvbHVtbnMgPSB0aGlzLmNvbHVtbnM7XHJcbiAgICB0aGlzLmVkaXRhYmxlRmllbGRzID0gdGhpcy5lZGl0YWJsZUNvbHVtbnM7XHJcblxyXG4gICAgdGhpcy5jcnVkT3BlcnRhaW9uRm9ybSA9IHRoaXMuZmIuZ3JvdXAoe30pO1xyXG5cclxuXHJcbiAgICBpZiAodGhpcy5hbGxvd3NlcnZlclNpZGVSZXF1ZXN0KSB7XHJcbiAgICAgIHRoaXMuZ2V0RGF0YSgpO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy5kYXRhU291cmNlLmRhdGEgPSB0aGlzLmRhdGE7XHJcbiAgICAgIHRoaXMucGFnaW5hdGlvbk9wdGlvbnMgPSB0aGlzLnBhZ2VTaXplT3B0aW9uczsgLy8gcGFnZSBzaXplIG9wdGlvbnNcclxuICAgICAgdGhpcy5kYXRhU291cmNlLnBhZ2luYXRvciA9IHRoaXMucGFnaW5hdG9yOyAvLyBwYWdpbmF0aW9uXHJcbiAgICAgIHRoaXMubG9hZGVkID0gdHJ1ZTtcclxuICAgIH1cclxuICAgIGlmICh0aGlzLmRpc3BsYXllZENvbHVtbnMubGVuZ3RoID09PSAwKSB7XHJcbiAgICAgIC8vLy8gZnV0dXJlIEltcGxlbWVudGF0aW9uXHJcbiAgICB9XHJcbiAgICBpZiAodGhpcy5lZGl0YWJsZUZpZWxkcy5sZW5ndGggPT09IDApIHtcclxuICAgICAgLy8vLyBmdXR1cmUgSW1wbGVtZW50YXRpb25cclxuICAgIH1cclxuICB9XHJcblxyXG4gIGdldERhdGEgPSAoKSA9PiB7XHJcbiAgICB0aGlzLmhlbHBlci5nZXREYXRhKHRoaXMuc291cmNlUmVxdWVzdCkuc3Vic2NyaWJlKChyZXNwb25zZSkgPT4ge1xyXG4gICAgICB0aGlzLmRhdGFTb3VyY2UuZGF0YSA9IHJlc3BvbnNlO1xyXG4gICAgfSk7XHJcbiAgfVxyXG5cclxufVxyXG4iXX0=