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
                    selector: 'assureclaims-common-crud-table',
                    template: "<mat-form-field *ngIf=\"isSearchable\" class=\"col-md-12\">\r\n  <input matInput #search (keyup)=\"applyFilter($event.target.value)\" placeholder=\"Search here....\">\r\n</mat-form-field>\r\n\r\n<!--  Add row -->\r\n\r\n<!-- Table -->\r\n<table mat-table [dataSource]=\"dataSource\" matSort class=\"mat-elevation-z8\" multiTemplateDataRows>\r\n  <ng-container matColumnDef=\"{{column}}\" *ngFor=\"let column of columns;  let i = index; let last = last;\">\r\n    <th mat-header-cell *matHeaderCellDef mat-sort-header> {{resource[column]}}\r\n      <div id=\"addRowDv\" class=\"row-create\" *ngIf=\"isAddRequired && last\">\r\n        <assureclaims-common-button iconname=\"add\" [title]=\"globalResource.add\" (onclick)=\"addRow()\">\r\n        </assureclaims-common-button>\r\n        <assureclaims-common-button iconname=\"restore\" [title]=\"globalResource.tltrefresh\" (onclick)=\"reload()\">\r\n        </assureclaims-common-button>\r\n      </div>\r\n    </th>\r\n    <td mat-cell *matCellDef=\"let element; let j = index\" class=\"cell-position\">\r\n      <p *ngIf=\"(column && column.toLowerCase() !=='actions')\">{{element[column]}}</p>\r\n      <div class=\"example-button-row expand-row-class\">\r\n        <div class=\"example-flex-container display-flex-d\" *ngIf=\"last\">\r\n          <div class=\"example-button-container button-margin\" *ngIf=\"isEditRequired\">\r\n            <assureclaims-common-button iconname=\"create\" (onclick)=\"expandRow(element)\"></assureclaims-common-button>\r\n          </div>\r\n          <div class=\"example-button-container\" *ngIf=\"isDeleteRequired && element[uniqueIdentifier]>0\">\r\n            <assureclaims-common-button iconname=\"delete\" [title]=\"globalResource.deleteTitle\"\r\n              (onclick)=\"deleteRow(element)\"></assureclaims-common-button>\r\n          </div>\r\n        </div>\r\n      </div>\r\n\r\n    </td>\r\n\r\n  </ng-container>\r\n\r\n  <ng-container matColumnDef=\"expandedDetail\" *ngIf=\"editableColumns.length !== 0\">\r\n    <td mat-cell *matCellDef=\"let element\" [attr.colspan]=\"displayedColumns.length\">\r\n      <div class=\"example-element-detail\" *ngIf=\"element == expandedElement\"\r\n        [@detailExpand]=\"element == expandedElement ? 'expanded' : 'collapsed'\">\r\n        <form [formGroup]=\"crudOpertaionForm\" (ngSubmit)=\"rowsave(element)\" class=\"form-width\">\r\n          <div class=\"group-button\">\r\n            <div>\r\n              <assureclaims-common-button iconname=\"save\" [title]=\"globalResource.save\" (onclick)=\"rowsave(element)\">\r\n              </assureclaims-common-button>\r\n            </div>\r\n            <a href=\"javascript:void(0);\" [matTooltip]=\"globalResource.close\" class=\"close-icon\"\r\n              (click)=\"closeExpandRow(element)\">\r\n              <span class=\"closeIcon ng-star-inserted\"><svg height=\"24\" viewBox=\"0 0 24 24\" width=\"24\"\r\n                  xmlns=\"http://www.w3.org/2000/svg\">\r\n                  <path\r\n                    d=\"M19 6.41L17.59 5 12 10.59 6.41 5 5 6.41 10.59 12 5 17.59 6.41 19 12 13.41 17.59 19 19 17.59 13.41 12z\">\r\n                  </path>\r\n                  <path d=\"M0 0h24v24H0z\" fill=\"none\"></path>\r\n                </svg></span>\r\n            </a>\r\n          </div>\r\n          <div class=\"row col-md-12\">\r\n            <ng-container *ngFor=\"let editField of editableFields\">\r\n              <div class=\"col-md-4\">\r\n                <assureclaims-common-label [text]=\"resource[editField]\"></assureclaims-common-label>\r\n                <assureclaims-common-textinput formControlName=\"{{editField}}\" aria-disabled=\"true\" size=\"fillParent\"\r\n                  [className]=\"crudOpertaionForm.get(editField).errors?.required ? 'classinavlid' : 'classvalid'\">\r\n                </assureclaims-common-textinput>\r\n                <show-errors [control]=\"crudOpertaionForm.controls[editField]\"></show-errors>\r\n              </div>\r\n            </ng-container>\r\n          </div>\r\n\r\n\r\n        </form>\r\n      </div>\r\n    </td>\r\n  </ng-container>\r\n\r\n  <!--  Columns -->\r\n  <!-- <ng-container *ngFor=\"let column of columns; let i = index\" matColumnDef=\"{{column}}\">\r\n\r\n    <td mat-cell *matCellDef=\"let data; let j = index\" (click)=\"openEdit(data, j)\">\r\n\r\n      <p *ngIf=\"j!==k\">{{data[column]}}</p>\r\n\r\n      <mat-icon *ngIf=\"(column && column.toLowerCase()==='actions' && j!==k )\" matTooltip=\"Delete row\"\r\n        class=\"material-icons\" color=\"primary\" (click)=\"openDialog(data)\">delete</mat-icon>\r\n      <mat-icon id='edit{{j}}' *ngIf=\"(column && column.toLowerCase()==='actions' && j!==k )\" matTooltip=\"Edit row\"\r\n        class=\"material-icons\" color=\"primary\" (click)=\"openEdit(data, j)\">editors</mat-icon>\r\n\r\n      <mat-icon *ngIf=\"(column && column.toLowerCase()==='actions' && j===k )\" matTooltip=\"Update row\"\r\n        class=\"material-icons\" color=\"primary\" (click)=\"doneEdit(data)\">done</mat-icon>\r\n      <mat-icon *ngIf=\"(column && column.toLowerCase()==='actions' && j===k )\" matTooltip=\"Cancel\"\r\n        class=\"material-icons\" color=\"primary\" (click)=\"closeEdit(data)\">clear</mat-icon>\r\n    </td>\r\n\r\n  </ng-container> -->\r\n\r\n\r\n  <tr mat-header-row *matHeaderRowDef=\"displayedColumns\"></tr>\r\n  <tr mat-row *matRowDef=\"let element; columns: displayedColumns;\" class=\"container example-element-row\"\r\n    [class.example-expanded-row]=\"expandedElement === element\">\r\n  </tr>\r\n  <tr mat-row *matRowDef=\"let row; columns: ['expandedDetail']\" class=\"example-detail-row\"></tr>\r\n\r\n  <!-- <tr mat-header-row *matHeaderRowDef=\"displayedColumns\"></tr>\r\n  <tr mat-row *matRowDef=\"let row; columns: displayedColumns;\" [ngClass]=\"{'highlight': selectedRowIndex == row.id}\">\r\n\r\n  </tr> -->\r\n\r\n</table>\r\n<mat-paginator [pageSizeOptions]=\"paginationOptions\" showFirstLastButtons *ngIf=\"allowpagination && loaded\">\r\n</mat-paginator>\r\n<!-- <mat-paginator [pageSizeOptions]=\"[5, 10, 25, 100]\"></mat-paginator> -->\r\n",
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiY3J1ZC10YWJsZS5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9hc3N1cmVjbGFpbXMtY29tbW9uLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvY3J1ZC10YWJsZS9jcnVkLXRhYmxlLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7Ozs7QUFBQSxPQUFPLEVBQUUseUJBQXlCLEVBQUUsTUFBTSxzREFBc0QsQ0FBQztBQUNqRyxPQUFPLEVBQUUseUJBQXlCLEVBQUUsTUFBTSxxREFBcUQsQ0FBQztBQUNoRyxPQUFPLEVBQWEsV0FBVyxFQUFFLFdBQVcsRUFBRSxVQUFVLEVBQUUsTUFBTSxnQkFBZ0IsQ0FBQztBQUNqRixPQUFPLEVBQUUsY0FBYyxFQUFFLE1BQU0sMENBQTBDLENBQUM7QUFFMUUsT0FBTyxFQUFFLFNBQVMsRUFBVSxLQUFLLEVBQUUsTUFBTSxFQUFFLFlBQVksRUFBRSxTQUFTLEVBQUUsVUFBVSxFQUFFLE1BQU0sZUFBZSxDQUFDO0FBQ3RHLE9BQU8sRUFBRSxZQUFZLEVBQUUsa0JBQWtCLEVBQUUsU0FBUyxFQUFtQixPQUFPLEVBQUUsTUFBTSxtQkFBbUIsQ0FBQztBQUMxRyxPQUFPLEVBQUUsT0FBTyxFQUFFLEtBQUssRUFBRSxLQUFLLEVBQUUsVUFBVSxFQUFFLE9BQU8sRUFBRSxNQUFNLHFCQUFxQixDQUFDO0FBQ2pGLE9BQU8sRUFBRSxnQkFBZ0IsRUFBRSxNQUFNLDhDQUE4QyxDQUFDO0FBRWhGO0lBMkRFLGtDQUFvQixFQUFlLEVBQVMsTUFBaUIsRUFDbkQsTUFBd0IsRUFBVSxjQUE4QixFQUNoRSx5QkFBb0QsRUFDcEQsTUFBaUM7UUFIM0MsaUJBSUM7UUFKbUIsT0FBRSxHQUFGLEVBQUUsQ0FBYTtRQUFTLFdBQU0sR0FBTixNQUFNLENBQVc7UUFDbkQsV0FBTSxHQUFOLE1BQU0sQ0FBa0I7UUFBVSxtQkFBYyxHQUFkLGNBQWMsQ0FBZ0I7UUFDaEUsOEJBQXlCLEdBQXpCLHlCQUF5QixDQUEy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LGtEQUEwQzs7SUFtQjFDLDBDQUVDOztJQU9ELDJEQUVDOztJQWtGRCwwQ0FzQ0M7O0lBQ0QsNkNBbUJDOztJQUVELDJDQXdCQzs7SUFNRCxrREFnQkM7O0lBRUQsNkNBYUM7O0lBRUQsK0NBcUJDOztJQUVELDJDQUlDOzs7OztJQXBRVyxzQ0FBdUI7O0lBQUUsMENBQXdCOzs7OztJQUMzRCwwQ0FBZ0M7Ozs7O0lBQUUsa0RBQXNDOzs7OztJQUN4RSw2REFBNEQ7Ozs7O0lBQzVELDBDQUF5QyIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IENvbmZpcm1hdGlvbkRpYWxvZ1NlcnZpY2UgfSBmcm9tICcuLy4uL2NvbmZpcm1hdGlvbi1kaWFsb2cvY29uZmlybWF0aW9uLWRpYWxvZy5zZXJ2aWNlJztcclxuaW1wb3J0IHsgQ29uZmlndXJhdGlvbnNldHVwU2VydmljZSB9IGZyb20gJy4vLi4vLi4vc2VydmljZXMvc3RhcnR1cC9jb25maWd1cmF0aW9uc2V0dXAuc2VydmljZSc7XHJcbmltcG9ydCB7IEZvcm1Hcm91cCwgRm9ybUNvbnRyb2wsIEZvcm1CdWlsZGVyLCBWYWxpZGF0b3JzIH0gZnJvbSAnQGFuZ3VsYXIvZm9ybXMnO1xyXG5pbXBvcnQgeyBNZXNzYWdlU2VydmljZSB9IGZyb20gJy4vLi4vLi4vc2VydmljZXMvdG9hc3Rlci9tZXNzYWdlLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBJUmVxdWVzdCB9IGZyb20gJy4vLi4vLi4vbW9kZWxzL3N0YXJ0dXAvY29uZmlndXJhdGlvbi5tb2RlbCc7XHJcbmltcG9ydCB7IENvbXBvbmVudCwgT25Jbml0LCBJbnB1dCwgT3V0cHV0LCBFdmVudEVtaXR0ZXIsIFZpZXdDaGlsZCwgRWxlbWVudFJlZiB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBNYXRQYWdpbmF0b3IsIE1hdFRhYmxlRGF0YVNvdXJjZSwgTWF0RGlhbG9nLCBNQVRfRElBTE9HX0RBVEEsIE1hdFNvcnQgfSBmcm9tICdAYW5ndWxhci9tYXRlcmlhbCc7XHJcbmltcG9ydCB7IGFuaW1hdGUsIHN0YXRlLCBzdHlsZSwgdHJhbnNpdGlvbiwgdHJpZ2dlciB9IGZyb20gJ0Bhbmd1bGFyL2FuaW1hdGlvbnMnO1xyXG5pbXBvcnQgeyBDcnVkVGFibGVTZXJ2aWNlIH0gZnJvbSAnLi4vLi4vc2VydmljZXMvY3J1ZC10YWJsZS9jcnVkLXRhYmxlLnNlcnZpY2UnO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6ICdhc3N1cmVjbGFpbXMtY29tbW9uLWNydWQtdGFibGUnLFxyXG4gIHRlbXBsYXRlVXJsOiAnLi9jcnVkLXRhYmxlLmNvbXBvbmVudC5odG1sJyxcclxuICBzdHlsZVVybHM6IFsnLi9jcnVkLXRhYmxlLmNvbXBvbmVudC5zY3NzJ10sXHJcbiAgcHJvdmlkZXJzOiBbQ3J1ZFRhYmxlU2VydmljZV0sXHJcbiAgYW5pbWF0aW9uczogW1xyXG4gICAgdHJpZ2dlcignZGV0YWlsRXhwYW5kJywgW1xyXG4gICAgICBzdGF0ZSgnY29sbGFwc2VkJywgc3R5bGUoeyBoZWlnaHQ6ICcwcHgnLCBtaW5IZWlnaHQ6ICcwJyB9KSksXHJcbiAgICAgIHN0YXRlKCdleHBhbmRlZCcsIHN0eWxlKHsgaGVpZ2h0OiAnKicgfSkpLFxyXG4gICAgICB0cmFuc2l0aW9uKCdleHBhbmRlZCA8PT4gY29sbGFwc2VkJywgYW5pbWF0ZSgnMjI1bXMgY3ViaWMtYmV6aWVyKDAuNCwgMC4wLCAwLjIsIDEpJykpLFxyXG4gICAgXSksXHJcbiAgXSxcclxufSlcclxuZXhwb3J0IGNsYXNzIEFzc3VyZUNydWRUYWJsZUNvbXBvbmVudCBpbXBsZW1lbnRzIE9uSW5pdCB7XHJcbiAgQElucHV0KCkgZGF0YTogYW55O1xyXG4gIEBJbnB1dCgpIGNvbHVtbnM6IGFueVxyXG4gIEBJbnB1dCgpIGVkaXRhYmxlQ29sdW1uczogYW55O1xyXG4gIEBJbnB1dCgpIGRhdGVDb2x1bW5zOiBhbnk7XHJcbiAgQElucHV0KCkgcmVxdWlyZWRGaWVsZDogc3RyaW5nW107XHJcbiAgQElucHV0KCkgYWxsb3dwYWdpbmF0aW9uID0gZmFsc2U7XHJcbiAgQElucHV0KCkgcGFnZVNpemVPcHRpb25zOiBbc3RyaW5nXTtcclxuICBASW5wdXQoKSBub3RpZmljYXRpb246IGFueTtcclxuICBASW5wdXQoKSBzZWFyY2hhYmxlOiBib29sZWFuO1xyXG4gIEBJbnB1dCgpIG1heENoYXI6IG51bWJlcjtcclxuICBASW5wdXQoKSBzb3VyY2VSZXF1ZXN0OiBJUmVxdWVzdDtcclxuICBASW5wdXQoKSBkZWxldGVSZXF1ZXN0OiBJUmVxdWVzdDtcclxuICBASW5wdXQoKSBlZGl0UmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgQElucHV0KCkgY3JlYXRlUmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgQElucHV0KCkgYWxsb3dzZXJ2ZXJTaWRlUmVxdWVzdCA9IGZhbHNlO1xyXG4gIEBJbnB1dCgpIGlzQWRkUmVxdWlyZWQgPSBmYWxzZTtcclxuICBASW5wdXQoKSBpc0VkaXRSZXF1aXJlZCA9IGZhbHNlO1xyXG4gIEBJbnB1dCgpIGlzRGVsZXRlUmVxdWlyZWQgPSBmYWxzZTtcclxuICBASW5wdXQoKSB1bmlxdWVJZGVudGlmaWVyID0gJyc7XHJcbiAgQElucHV0KCkgcmVzb3VyY2U6IHsgW2tleTogc3RyaW5nXTogc3RyaW5nIH07XHJcbiAgLy9DaGlsZCB0byBQYXJlbnRcclxuICBAT3V0cHV0KCkgYWN0aW9uID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcblxyXG4gIEBWaWV3Q2hpbGQoTWF0UGFnaW5hdG9yLCB7IHJlYWQ6IEVsZW1lbnRSZWYsIHN0YXRpYzogZmFsc2UgfSkgcGFnaW5hdG9yOiBNYXRQYWdpbmF0b3I7XHJcbiAgQFZpZXdDaGlsZChNYXRTb3J0LCB7IHJlYWQ6IEVsZW1lbnRSZWYsIHN0YXRpYzogZmFsc2UgfSkgc29ydDogTWF0U29ydDtcclxuXHJcblxyXG5cclxuICBwdWJsaWMgY3J1ZE9wZXJ0YWlvbkZvcm06IEZvcm1Hcm91cDtcclxuICBkaXNwbGF5ZWRDb2x1bW5zOiBzdHJpbmdbXSA9IG51bGxcclxuICBlZGl0YWJsZUZpZWxkcyA9IFtdO1xyXG4gIGRhdGVGaWVsZHMgPSBbXTtcclxuICBwYWdpbmF0aW9uT3B0aW9ucyA9IFtdO1xyXG4gIGs6IG51bWJlcjtcclxuICByb3dEYXRhOiBhbnk7XHJcbiAgaXNTZWFyY2hhYmxlOiBib29sZWFuO1xyXG4gIHNlbGVjdGVkUm93SW5kZXg6IG51bWJlciA9IC0xO1xyXG4gIG1heENoYXJzSW5Db2x1bW46IG51bWJlcjtcclxuICBtZXNzYWdlOiBzdHJpbmc7XHJcbiAgaXNFbmFibGVkOiBib29sZWFuO1xyXG4gIGV4cGFuZGVkRWxlbWVudCA9IG51bGw7XHJcbiAgbG9hZGVkID0gZmFsc2U7XHJcbiAgZGF0YVNvdXJjZSA9IG5ldyBNYXRUYWJsZURhdGFTb3VyY2UobnVsbCk7XHJcbiAgZ2xvYmFsUmVzb3VyY2U6IHsgW2tleTogc3RyaW5nXTogc3RyaW5nIH07XHJcblxyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgZmI6IEZvcm1CdWlsZGVyLCBwdWJsaWMgZGlhbG9nOiBNYXREaWFsb2csXHJcbiAgICBwcml2YXRlIGhlbHBlcjogQ3J1ZFRhYmxlU2VydmljZSwgcHJpdmF0ZSBtZXNzYWdlU2VydmljZTogTWVzc2FnZVNlcnZpY2UsXHJcbiAgICBwcml2YXRlIGNvbmZpcm1hdGlvbkRpYWxvZ1NlcnZpY2U6IENvbmZpcm1hdGlvbkRpYWxvZ1NlcnZpY2UsXHJcbiAgICBwcml2YXRlIGNvbmZpZzogQ29uZmlndXJhdGlvbnNldHVwU2VydmljZSkge1xyXG4gIH1cclxuXHJcbiAgbmdPbkluaXQoKSB7XHJcbiAgICB0aGlzLmlzU2VhcmNoYWJsZSA9IHRoaXMuc2VhcmNoYWJsZTsgLy8gc2VhcmNoXHJcbiAgICB0aGlzLm1heENoYXJzSW5Db2x1bW4gPSB0aGlzLm1heENoYXI7IC8vIG1heGltdW0gY2hhcmF0Y3RlcnMgaW4gYSBjb2x1bW5cclxuICAgIHRoaXMuZGF0YVNvdXJjZS5kYXRhID0gW107XHJcbiAgICB0aGlzLmRhdGFTb3VyY2UucGFnaW5hdG9yID0gdGhpcy5wYWdpbmF0b3I7XHJcbiAgICB0aGlzLmRhdGFTb3VyY2Uuc29ydCA9IHRoaXMuc29ydDtcclxuICAgIHRoaXMuYmluZE9wdGlvbnMoKTtcclxuICAgIHRoaXMuZ2xvYmFsUmVzb3VyY2UgPSB0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlLlJlc291cmNlO1xyXG4gIH1cclxuXHJcblxyXG4gIHJlbG9hZCA9ICgpID0+IHtcclxuICAgIHRoaXMuYmluZE9wdGlvbnMoKTtcclxuICB9XHJcblxyXG4gIC8vIFNlYXJjaFxyXG4gIGFwcGx5RmlsdGVyKGZpbHRlclZhbHVlOiBzdHJpbmcpIHtcclxuICAgIHRoaXMuZGF0YVNvdXJjZS5maWx0ZXIgPSBmaWx0ZXJWYWx1ZS50cmltKCkudG9Mb3dlckNhc2UoKTtcclxuICB9XHJcblxyXG4gIHNldERhdGFTb3VyY2VBdHRyaWJ1dGVzID0gKCkgPT4ge1xyXG4gICAgdGhpcy5kYXRhU291cmNlLnNvcnQgPSB0aGlzLnNvcnQ7XHJcbiAgfVxyXG5cclxuICBvcGVuRWRpdChyb3dEYXRhOiBhbnksIGk6IG51bWJlcikge1xyXG4gICAgdGhpcy5rID0gaTtcclxuICAgIHRoaXMuaGlnaGxpZ2h0KHJvd0RhdGEpO1xyXG4gIH1cclxuXHJcbiAgY2xvc2VFZGl0KHJvd0RhdGE6IGFueSkge1xyXG4gICAgdGhpcy5rID0gLTE7XHJcbiAgICB0aGlzLnNlbGVjdGVkUm93SW5kZXggPSAtMTtcclxuICB9XHJcblxyXG4gIGZvcm1hdERhdGUoZGF0ZSkge1xyXG4gICAgdmFyIG1vbnRoTmFtZXMgPSBbXHJcbiAgICAgIFwiSmFudWFyeVwiLCBcIkZlYnJ1YXJ5XCIsIFwiTWFyY2hcIixcclxuICAgICAgXCJBcHJpbFwiLCBcIk1heVwiLCBcIkp1bmVcIiwgXCJKdWx5XCIsXHJcbiAgICAgIFwiQXVndXN0XCIsIFwiU2VwdGVtYmVyXCIsIFwiT2N0b2JlclwiLFxyXG4gICAgICBcIk5vdmVtYmVyXCIsIFwiRGVjZW1iZXJcIlxyXG4gICAgXTtcclxuXHJcbiAgICB2YXIgZGF5ID0gZGF0ZS5nZXREYXRlKCk7XHJcbiAgICB2YXIgbW9udGhJbmRleCA9IGRhdGUuZ2V0TW9udGgoKTtcclxuICAgIHZhciB5ZWFyID0gZGF0ZS5nZXRGdWxsWWVhcigpO1xyXG5cclxuICAgIHJldHVybiB5ZWFyICsgJy0nICsgW21vbnRoSW5kZXggKyAxXSArICctJyArIGRheTtcclxuICB9XHJcblxyXG4gIGRvbmVFZGl0KHJvd0RhdGE6IGFueSkge1xyXG4gICAgZm9yIChsZXQgcHJvcCBpbiByb3dEYXRhKSB7XHJcbiAgICAgIGlmIChyb3dEYXRhW3Byb3BdIGluc3RhbmNlb2YgRGF0ZSkge1xyXG4gICAgICAgIHJvd0RhdGFbcHJvcF0gPSB0aGlzLmZvcm1hdERhdGUocm93RGF0YVtwcm9wXSlcclxuICAgICAgfVxyXG4gICAgfVxyXG4gICAgcm93RGF0YVtcIm9wZXJhdGlvblwiXSA9ICd1cGRhdGVkJztcclxuXHJcbiAgICB0aGlzLmFjdGlvbi5lbWl0KHJvd0RhdGEpO1xyXG4gIH1cclxuXHJcbiAgb3BlbkRpYWxvZyhyb3dEYXRhOiBhbnkpOiB2b2lkIHtcclxuICAgIC8vIGNvbnN0IGRpYWxvZ1JlZiA9IHRoaXMuZGlhbG9nLm9wZW4oRGlhbG9nQ29tcG9uZW50LCB7XHJcbiAgICAvLyAgIHdpZHRoOiByb3dEYXRhID09PSAnYWRkJyA/ICczMDBweCcgOiAnMjUwcHgnLFxyXG4gICAgLy8gICBkYXRhOiByb3dEYXRhID09PSAnYWRkJyA/IHsgJ2NvbHVtbnMnOiB0aGlzLmNvbHVtbnMsICdkYXRlRmllbGRzJzogdGhpcy5kYXRlQ29sdW1ucyB9IDogcm93RGF0YVxyXG4gICAgLy8gfSk7XHJcblxyXG4gICAgLy8gZGlhbG9nUmVmLmFmdGVyQ2xvc2VkKCkuc3Vic2NyaWJlKHJlc3VsdCA9PiB7XHJcblxyXG4gICAgLy8gICBpZiAocmVzdWx0LmRhdGEgJiYgcmVzdWx0LmRhdGEub3BlcmF0aW9uID09PSAnZGVsZXRlZCcpIHsgLy9kb25lRGVsZXRlXHJcblxyXG4gICAgLy8gICAgIHRoaXMuYWN0aW9uLmVtaXQocmVzdWx0LmRhdGEpO1xyXG4gICAgLy8gICAgIHRoaXMucmVtb3ZlRnJvbUFycmF5KHJlc3VsdC5kYXRhKVxyXG5cclxuICAgIC8vICAgICBpZiAodGhpcy5ub3RpZmljYXRpb24gJiYgdGhpcy5ub3RpZmljYXRpb24ubGVuZ3RoID4gMClcclxuICAgIC8vICAgICAgIHRoaXMuVUlfbm90aWZpY2F0aW9ucyh0aGlzLm5vdGlmaWNhdGlvblswXSwgdGhpcy5ub3RpZmljYXRpb25bMV0pO1xyXG4gICAgLy8gICAgIGVsc2VcclxuICAgIC8vICAgICAgIHRoaXMuVUlfbm90aWZpY2F0aW9ucygnJywgJ0RlbGV0ZSBhY3Rpb24gY29tcGxldGVkIScpOy8vIGRlZmF1bHQgZGVsZXRlIG5vdGlmaWNhdGlvblxyXG4gICAgLy8gICB9XHJcblxyXG4gICAgLy8gICBpZiAocmVzdWx0LmRhdGEgJiYgcmVzdWx0LmRhdGEub3BlcmF0aW9uID09PSAnYWRkZWQnKSB7IC8vZG9uZUFkZFxyXG5cclxuICAgIC8vICAgICB0aGlzLmFjdGlvbi5lbWl0KHJlc3VsdC5kYXRhKTtcclxuXHJcbiAgICAvLyAgICAgaWYgKHRoaXMubm90aWZpY2F0aW9uICYmIHRoaXMubm90aWZpY2F0aW9uLmxlbmd0aCA+IDApXHJcbiAgICAvLyAgICAgICB0aGlzLlVJX25vdGlmaWNhdGlvbnModGhpcy5ub3RpZmljYXRpb25bMF0sIHRoaXMubm90aWZpY2F0aW9uWzFdKTtcclxuICAgIC8vICAgICBlbHNlXHJcbiAgICAvLyAgICAgICB0aGlzLlVJX25vdGlmaWNhdGlvbnMoJycsICdBZGQgYWN0aW9uIGNvbXBsZXRlZCEnKTsvLyBkZWZhdWx0IGFkZCBub3RpZmljYXRpb25cclxuICAgIC8vICAgfVxyXG4gICAgLy8gfSk7XHJcbiAgfVxyXG5cclxuICByZW1vdmVGcm9tQXJyYXkoZWxlbWVudFRvQmVEZWxldGVkOiBzdHJpbmcpIHtcclxuICAgIGNvbnN0IGluZGV4OiBudW1iZXIgPSB0aGlzLmRhdGEuaW5kZXhPZihlbGVtZW50VG9CZURlbGV0ZWQpO1xyXG4gICAgaWYgKGluZGV4ICE9PSAtMSkge1xyXG4gICAgICB0aGlzLmRhdGEuc3BsaWNlKGluZGV4LCAxKTsgLy8gcmVtb3ZlIGVsZW1lbnRcclxuICAgICAgdGhpcy5kYXRhU291cmNlLmRhdGEgPSB0aGlzLmRhdGE7IC8vIHVwZGF0ZSB0YWJsZVxyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgLy8gSGlnaGxpZ2h0IHJvdyBvbiBlZGl0IGNsaWNrXHJcbiAgaGlnaGxpZ2h0KHJvdykge1xyXG4gICAgdGhpcy5zZWxlY3RlZFJvd0luZGV4ID0gcm93LmlkO1xyXG4gIH1cclxuXHJcbiAgYWRkUm93ID0gKCkgPT4ge1xyXG4gICAgaWYgKHRoaXMuaXNBZGRSZXF1aXJlZCkge1xyXG4gICAgICBsZXQgaXNOZXdyZWNvcmRGb3VuZCA9IGZhbHNlO1xyXG4gICAgICBmb3IgKGxldCBpID0gMDsgaSA8IHRoaXMuZGF0YVNvdXJjZS5kYXRhLmxlbmd0aDsgaSsrKSB7XHJcbiAgICAgICAgaWYgKHRoaXMuZGF0YVNvdXJjZS5kYXRhW2ldW3RoaXMudW5pcXVlSWRlbnRpZmllcl0gPD0gMCkge1xyXG4gICAgICAgICAgaXNOZXdyZWNvcmRGb3VuZCA9IHRydWU7XHJcbiAgICAgICAgICBicmVhaztcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuXHJcbiAgICAgIGlmIChpc05ld3JlY29yZEZvdW5kKSB7XHJcbiAgICAgICAgcmV0dXJuO1xyXG4gICAgICB9XHJcblxyXG4gICAgICBjb25zdCBjb2xzID0gW3RoaXMudW5pcXVlSWRlbnRpZmllciwgLi4udGhpcy5kaXNwbGF5ZWRDb2x1bW5zLCAuLi50aGlzLmVkaXRhYmxlRmllbGRzXTtcclxuICAgICAgbGV0IG5ld1JvdyA9IHt9O1xyXG4gICAgICBuZXdSb3dbdGhpcy51bmlxdWVJZGVudGlmaWVyXSA9IDA7XHJcbiAgICAgIHRoaXMuY3J1ZE9wZXJ0YWlvbkZvcm0gPSB0aGlzLmZiLmdyb3VwKHt9KTtcclxuICAgICAgY29scy5mb3JFYWNoKChjb2wpID0+IHtcclxuICAgICAgICBpZiAoY29sICYmIGNvbC50b0xvd2VyQ2FzZSgpICE9PSAnYWN0aW9ucycpIHtcclxuICAgICAgICAgIGlmIChjb2wgJiYgY29sLnRvTG93ZXJDYXNlKCkgPT09IHRoaXMudW5pcXVlSWRlbnRpZmllci50b0xvd2VyQ2FzZSgpKSB7XHJcbiAgICAgICAgICAgIG5ld1Jvd1tjb2xdID0gMDtcclxuICAgICAgICAgICAgdGhpcy5jcnVkT3BlcnRhaW9uRm9ybS5hZGRDb250cm9sKGNvbCwgbmV3IEZvcm1Db250cm9sKDAsXHJcbiAgICAgICAgICAgICAgKHRoaXMucmVxdWlyZWRGaWVsZCAmJiB0aGlzLnJlcXVpcmVkRmllbGQuaW5kZXhPZihjb2wpID49IDApID8gVmFsaWRhdG9ycy5yZXF1aXJlZCA6IG51bGwpKTtcclxuICAgICAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgICAgIG5ld1Jvd1tjb2xdID0gJyc7XHJcbiAgICAgICAgICAgIHRoaXMuY3J1ZE9wZXJ0YWlvbkZvcm0uYWRkQ29udHJvbChjb2wsIG5ldyBGb3JtQ29udHJvbCgnJyxcclxuICAgICAgICAgICAgICAodGhpcy5yZXF1aXJlZEZpZWxkICYmIHRoaXMucmVxdWlyZWRGaWVsZC5pbmRleE9mKGNvbCkgPj0gMCkgPyBWYWxpZGF0b3JzLnJlcXVpcmVkIDogbnVsbCkpO1xyXG4gICAgICAgICAgfVxyXG5cclxuICAgICAgICB9XHJcbiAgICAgIH0pO1xyXG4gICAgICBjb25zdCBkYXRhID0gdGhpcy5kYXRhU291cmNlLmRhdGE7XHJcbiAgICAgIGRhdGEudW5zaGlmdChuZXdSb3cpO1xyXG5cclxuICAgICAgdGhpcy5leHBhbmRlZEVsZW1lbnQgPSBuZXdSb3c7XHJcbiAgICAgIHRoaXMuZGF0YVNvdXJjZS5kYXRhID0gWy4uLmRhdGFdO1xyXG4gICAgfVxyXG4gIH1cclxuICBkZWxldGVSb3cgPSAocm93KSA9PiB7XHJcbiAgICBjb25zdCBvcHRpb25zID0ge1xyXG4gICAgICB0aXRsZTogdGhpcy5jb25maWcuY29uZmlnc2VydmljZS5SZXNvdXJjZS5kZWxldGVUaXRsZSxcclxuICAgICAgbWVzc2FnZTogdGhpcy5jb25maWcuY29uZmlnc2VydmljZS5SZXNvdXJjZS5jb25maXJtRGVsZXRlTXNnLFxyXG4gICAgICBjYW5jZWxUZXh0OiB0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlLlJlc291cmNlLmNhbmNlbEJ1dHRvblRleHQsXHJcbiAgICAgIGNvbmZpcm1UZXh0OiB0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlLlJlc291cmNlLmNvbmZpcm1UaXRsZVxyXG4gICAgfTtcclxuICAgIHRoaXMuY29uZmlybWF0aW9uRGlhbG9nU2VydmljZS5jb25maXJtKG9wdGlvbnMpO1xyXG4gICAgdGhpcy5jb25maXJtYXRpb25EaWFsb2dTZXJ2aWNlLmNvbmZpcm1lZCgpLnN1YnNjcmliZShjb25maXJtZWQgPT4ge1xyXG4gICAgICBpZiAoY29uZmlybWVkKSB7XHJcbiAgICAgICAgY29uc3QgaW5kZXggPSB0aGlzLmRhdGFTb3VyY2UuZGF0YS5pbmRleE9mKHJvdyk7XHJcbiAgICAgICAgdGhpcy5kYXRhU291cmNlLmRhdGEuc3BsaWNlKGluZGV4LCAxKTtcclxuICAgICAgICBjb25zdCBkYXRhID0gdGhpcy5kYXRhU291cmNlLmRhdGE7XHJcbiAgICAgICAgdGhpcy5kYXRhU291cmNlLmRhdGEgPSBbLi4uZGF0YV07XHJcbiAgICAgICAgdGhpcy5oZWxwZXIuZGVsZXRlRGF0YSh0aGlzLmRlbGV0ZVJlcXVlc3QsIHRoaXMudW5pcXVlSWRlbnRpZmllciwgcm93KS5zdWJzY3JpYmUoKHJlc3BvbnNlKSA9PiB7XHJcbiAgICAgICAgICB0aGlzLm1lc3NhZ2VTZXJ2aWNlLlN1Y2Nlc3ModGhpcy5yZXNvdXJjZS5kZWxldGVTdWNjZXNzKTtcclxuICAgICAgICB9KTtcclxuICAgICAgfVxyXG4gICAgfSk7XHJcbiAgfVxyXG5cclxuICByb3dzYXZlID0gKHJvdykgPT4ge1xyXG4gICAgaWYgKHRoaXMuY3J1ZE9wZXJ0YWlvbkZvcm0uaW52YWxpZCkge1xyXG4gICAgICByZXR1cm4gZmFsc2U7XHJcbiAgICB9XHJcbiAgICBjb25zdCBJZCA9IHJvd1t0aGlzLnVuaXF1ZUlkZW50aWZpZXJdO1xyXG4gICAgdGhpcy5oZWxwZXIuc2F2ZURhdGEodGhpcy5jcmVhdGVSZXF1ZXN0LCB0aGlzLmNydWRPcGVydGFpb25Gb3JtLmdldFJhd1ZhbHVlKCkpLnN1YnNjcmliZSgocmVzcG9uc2UpID0+IHtcclxuICAgICAgLy8gY29uc3QgZGF0YSA9IHRoaXMuZGF0YVNvdXJjZS5kYXRhLmZvckVhY2goKHJvd2xvb3ApID0+IHtcclxuICAgICAgLy8gICBpZiAocm93bG9vcFt0aGlzLnVuaXF1ZUlkZW50aWZpZXJdID09PSBJZCkge1xyXG4gICAgICAvLyAgICAgcm93bG9vcCA9IHJlc3BvbnNlO1xyXG4gICAgICAvLyAgIH1cclxuICAgICAgLy8gfSk7XHJcbiAgICAgIGxldCBqID0gMDtcclxuICAgICAgZm9yIChsZXQgaSA9IDA7IGkgPCB0aGlzLmRhdGFTb3VyY2UuZGF0YS5sZW5ndGg7IGkrKykge1xyXG4gICAgICAgIGlmICh0aGlzLmRhdGFTb3VyY2UuZGF0YVtpXVt0aGlzLnVuaXF1ZUlkZW50aWZpZXJdID09PSBJZCkge1xyXG4gICAgICAgICAgdGhpcy5kYXRhU291cmNlLmRhdGFbaV0gPSByZXNwb25zZTtcclxuICAgICAgICAgIGogPSBpO1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG5cclxuICAgICAgY29uc3QgZGF0YSA9IHRoaXMuZGF0YVNvdXJjZS5kYXRhO1xyXG4gICAgICBkYXRhW2pdID0gcmVzcG9uc2U7XHJcbiAgICAgIHRoaXMuZGF0YVNvdXJjZS5kYXRhID0gWy4uLmRhdGFdO1xyXG4gICAgICB0aGlzLm1lc3NhZ2VTZXJ2aWNlLlN1Y2Nlc3ModGhpcy5yZXNvdXJjZS5zYXZlU3VjY2Vzcyk7XHJcbiAgICB9KTtcclxuICB9XHJcbiAgLy8gVUkgdG9hc3Qgbm90aWZpY2F0aW9uc1xyXG4gIFVJX25vdGlmaWNhdGlvbnMoc3RhdHVzOiBzdHJpbmcsIG1lc3NhZ2U6IHN0cmluZykge1xyXG4gICAgdGhpcy5jbG9zZUVkaXQoJ1VJX25vdGlmaWNhdGlvbnMnKTtcclxuICB9XHJcblxyXG4gIGNsb3NlRXhwYW5kUm93ID0gKHJvdykgPT4ge1xyXG4gICAgdGhpcy5leHBhbmRlZEVsZW1lbnQgPSBudWxsO1xyXG4gICAgdGhpcy5jcnVkT3BlcnRhaW9uRm9ybSA9IHRoaXMuZmIuZ3JvdXAoe30pO1xyXG4gICAgaWYgKCF0aGlzLmlzRWRpdFJlcXVpcmVkKSB7XHJcbiAgICAgIGxldCBkYXRhRGVmID0gWy4uLnRoaXMuZGF0YVNvdXJjZS5kYXRhXTtcclxuICAgICAgY29uc3Qgcm93SWQgPSByb3dbdGhpcy51bmlxdWVJZGVudGlmaWVyXTtcclxuICAgICAgbGV0IGluZGV4ID0gLTE7XHJcbiAgICAgIGZvciAobGV0IGkgPSAwOyBpIDwgZGF0YURlZi5sZW5ndGg7IGkrKykge1xyXG4gICAgICAgIGlmIChkYXRhRGVmW2ldW3RoaXMudW5pcXVlSWRlbnRpZmllcl0gPT09IHJvd0lkKSB7XHJcbiAgICAgICAgICBpbmRleCA9IGk7XHJcbiAgICAgICAgICBicmVhaztcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgICAgZGF0YURlZi5zcGxpY2UoaW5kZXgsIDEpO1xyXG4gICAgICB0aGlzLmRhdGFTb3VyY2UuZGF0YSA9IFsuLi5kYXRhRGVmXTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIGV4cGFuZFJvdyA9IChyb3cpID0+IHtcclxuICAgIHRoaXMuZXhwYW5kZWRFbGVtZW50ID0gdGhpcy5leHBhbmRlZEVsZW1lbnQgPT09IHJvdyA/IG51bGwgOiByb3c7XHJcbiAgICBpZiAodGhpcy5leHBhbmRlZEVsZW1lbnQgPT09IG51bGwpIHtcclxuICAgICAgdGhpcy5jcnVkT3BlcnRhaW9uRm9ybSA9IHRoaXMuZmIuZ3JvdXAoe30pO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy5jcnVkT3BlcnRhaW9uRm9ybSA9IHRoaXMuZmIuZ3JvdXAoe30pO1xyXG4gICAgICB0aGlzLmNydWRPcGVydGFpb25Gb3JtLmFkZENvbnRyb2wodGhpcy51bmlxdWVJZGVudGlmaWVyLCBuZXcgRm9ybUNvbnRyb2wocm93W3RoaXMudW5pcXVlSWRlbnRpZmllcl0pKTtcclxuXHJcbiAgICAgIHRoaXMuZWRpdGFibGVGaWVsZHMuZm9yRWFjaCgoY3RybCkgPT4ge1xyXG4gICAgICAgIHRoaXMuY3J1ZE9wZXJ0YWlvbkZvcm0uYWRkQ29udHJvbChjdHJsLCBuZXcgRm9ybUNvbnRyb2wodGhpcy5leHBhbmRlZEVsZW1lbnRbY3RybF0sXHJcbiAgICAgICAgICAodGhpcy5yZXF1aXJlZEZpZWxkICYmIHRoaXMucmVxdWlyZWRGaWVsZC5pbmRleE9mKGN0cmwpID49IDApID8gVmFsaWRhdG9ycy5yZXF1aXJlZCA6IG51bGwpKTtcclxuICAgICAgfSk7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBiaW5kT3B0aW9ucyA9ICgpID0+IHtcclxuICAgIHRoaXMuZGlzcGxheWVkQ29sdW1ucyA9IHRoaXMuY29sdW1ucztcclxuICAgIHRoaXMuZWRpdGFibGVGaWVsZHMgPSB0aGlzLmVkaXRhYmxlQ29sdW1ucztcclxuXHJcbiAgICB0aGlzLmNydWRPcGVydGFpb25Gb3JtID0gdGhpcy5mYi5ncm91cCh7fSk7XHJcblxyXG5cclxuICAgIGlmICh0aGlzLmFsbG93c2VydmVyU2lkZVJlcXVlc3QpIHtcclxuICAgICAgdGhpcy5nZXREYXRhKCk7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLmRhdGFTb3VyY2UuZGF0YSA9IHRoaXMuZGF0YTtcclxuICAgICAgdGhpcy5wYWdpbmF0aW9uT3B0aW9ucyA9IHRoaXMucGFnZVNpemVPcHRpb25zOyAvLyBwYWdlIHNpemUgb3B0aW9uc1xyXG4gICAgICB0aGlzLmRhdGFTb3VyY2UucGFnaW5hdG9yID0gdGhpcy5wYWdpbmF0b3I7IC8vIHBhZ2luYXRpb25cclxuICAgICAgdGhpcy5sb2FkZWQgPSB0cnVlO1xyXG4gICAgfVxyXG4gICAgaWYgKHRoaXMuZGlzcGxheWVkQ29sdW1ucy5sZW5ndGggPT09IDApIHtcclxuICAgICAgLy8vLyBmdXR1cmUgSW1wbGVtZW50YXRpb25cclxuICAgIH1cclxuICAgIGlmICh0aGlzLmVkaXRhYmxlRmllbGRzLmxlbmd0aCA9PT0gMCkge1xyXG4gICAgICAvLy8vIGZ1dHVyZSBJbXBsZW1lbnRhdGlvblxyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgZ2V0RGF0YSA9ICgpID0+IHtcclxuICAgIHRoaXMuaGVscGVyLmdldERhdGEodGhpcy5zb3VyY2VSZXF1ZXN0KS5zdWJzY3JpYmUoKHJlc3BvbnNlKSA9PiB7XHJcbiAgICAgIHRoaXMuZGF0YVNvdXJjZS5kYXRhID0gcmVzcG9uc2U7XHJcbiAgICB9KTtcclxuICB9XHJcblxyXG59XHJcbiJdfQ==