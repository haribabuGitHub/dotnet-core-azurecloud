/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/crud-table/crud-table.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import * as tslib_1 from "tslib";
import { FormControl, FormBuilder, Validators } from '@angular/forms';
import { MessageService } from './../../services/toaster/message.service';
import { Component, Input, Output, EventEmitter, ViewChild, ElementRef } from '@angular/core';
import { MatPaginator, MatTableDataSource, MatDialog, MatSort } from '@angular/material';
import { animate, state, style, transition, trigger } from '@angular/animations';
import { CrudTableService } from '../../services/crud-table/crud-table.service';
var AssureCrudTableComponent = /** @class */ (function () {
    function AssureCrudTableComponent(fb, dialog, helper, messageService) {
        var _this = this;
        this.fb = fb;
        this.dialog = dialog;
        this.helper = helper;
        this.messageService = messageService;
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
                    template: "<mat-form-field *ngIf=\"isSearchable\" class=\"col-md-12\">\r\n  <input matInput #search (keyup)=\"applyFilter($event.target.value)\" placeholder=\"Search here....\">\r\n</mat-form-field>\r\n\r\n<!--  Add row -->\r\n\r\n<!-- Table -->\r\n<table mat-table [dataSource]=\"dataSource\" matSort class=\"mat-elevation-z8\" multiTemplateDataRows>\r\n  <ng-container matColumnDef=\"{{column}}\" *ngFor=\"let column of columns;  let i = index; let last = last;\">\r\n    <th mat-header-cell *matHeaderCellDef mat-sort-header> {{resource[column]}}\r\n      <div id=\"addRowDv\" class=\"row-create\" *ngIf=\"isAddRequired && last\">\r\n        <assureclaims-common-button iconname=\"add\" (onclick)=\"addRow()\"></assureclaims-common-button>\r\n      </div>\r\n    </th>\r\n    <td mat-cell *matCellDef=\"let element; let j = index\" class=\"cell-position\">\r\n      <p *ngIf=\"(column && column.toLowerCase() !=='actions')\">{{element[column]}}</p>\r\n      <div class=\"example-button-row expand-row-class\">\r\n        <div class=\"example-flex-container display-flex-d\" *ngIf=\"last\">\r\n          <div class=\"example-button-container button-margin\" *ngIf=\"isEditRequired\">\r\n            <assureclaims-common-button iconname=\"create\" (onclick)=\"expandRow(element)\"></assureclaims-common-button>\r\n          </div>\r\n          <div class=\"example-button-container\"  *ngIf=\"isDeleteRequired\">\r\n            <assureclaims-common-button iconname=\"delete\" (onclick)=\"deleteRow(element)\"></assureclaims-common-button>\r\n          </div>\r\n        </div>\r\n      </div>\r\n\r\n    </td>\r\n\r\n  </ng-container>\r\n\r\n  <ng-container matColumnDef=\"expandedDetail\" *ngIf=\"editableColumns.length !== 0\">\r\n    <td mat-cell *matCellDef=\"let element\" [attr.colspan]=\"displayedColumns.length\">\r\n      <div class=\"example-element-detail\" *ngIf=\"element == expandedElement\"\r\n        [@detailExpand]=\"element == expandedElement ? 'expanded' : 'collapsed'\">\r\n        <form [formGroup]=\"crudOpertaionForm\" (ngSubmit)=\"rowsave(element)\" class=\"form-width\">\r\n          <div class=\"group-button\">\r\n            <div>\r\n              <assureclaims-common-button iconname=\"save\" (onclick)=\"rowsave(element)\"></assureclaims-common-button>\r\n            </div>\r\n            <a href=\"javascript:void(0);\" class=\"close-icon\" (click)=\"closeExpandRow(element)\">\r\n              <span class=\"closeIcon ng-star-inserted\"><svg height=\"24\" viewBox=\"0 0 24 24\" width=\"24\"\r\n                  xmlns=\"http://www.w3.org/2000/svg\">\r\n                  <path\r\n                    d=\"M19 6.41L17.59 5 12 10.59 6.41 5 5 6.41 10.59 12 5 17.59 6.41 19 12 13.41 17.59 19 19 17.59 13.41 12z\">\r\n                  </path>\r\n                  <path d=\"M0 0h24v24H0z\" fill=\"none\"></path>\r\n                </svg></span>\r\n            </a>\r\n          </div>\r\n          <div class=\"row col-md-12\">\r\n            <ng-container *ngFor=\"let editField of editableFields\">\r\n              <div class=\"col-md-4\">\r\n                <assureclaims-common-label [text]=\"resource[editField]\"></assureclaims-common-label>\r\n                <assureclaims-common-textinput formControlName=\"{{editField}}\" aria-disabled=\"true\"\r\n                  size=\"fillParent\"\r\n                  [className]=\"crudOpertaionForm.get(editField).errors?.required ? 'classinavlid' : 'classvalid'\">\r\n                </assureclaims-common-textinput>\r\n                <show-errors [control]=\"crudOpertaionForm.controls[editField]\"></show-errors>\r\n              </div>\r\n            </ng-container>\r\n          </div>\r\n\r\n\r\n        </form>\r\n      </div>\r\n    </td>\r\n  </ng-container>\r\n\r\n  <!--  Columns -->\r\n  <!-- <ng-container *ngFor=\"let column of columns; let i = index\" matColumnDef=\"{{column}}\">\r\n\r\n    <td mat-cell *matCellDef=\"let data; let j = index\" (click)=\"openEdit(data, j)\">\r\n\r\n      <p *ngIf=\"j!==k\">{{data[column]}}</p>\r\n\r\n      <mat-icon *ngIf=\"(column && column.toLowerCase()==='actions' && j!==k )\" matTooltip=\"Delete row\"\r\n        class=\"material-icons\" color=\"primary\" (click)=\"openDialog(data)\">delete</mat-icon>\r\n      <mat-icon id='edit{{j}}' *ngIf=\"(column && column.toLowerCase()==='actions' && j!==k )\" matTooltip=\"Edit row\"\r\n        class=\"material-icons\" color=\"primary\" (click)=\"openEdit(data, j)\">editors</mat-icon>\r\n\r\n      <mat-icon *ngIf=\"(column && column.toLowerCase()==='actions' && j===k )\" matTooltip=\"Update row\"\r\n        class=\"material-icons\" color=\"primary\" (click)=\"doneEdit(data)\">done</mat-icon>\r\n      <mat-icon *ngIf=\"(column && column.toLowerCase()==='actions' && j===k )\" matTooltip=\"Cancel\"\r\n        class=\"material-icons\" color=\"primary\" (click)=\"closeEdit(data)\">clear</mat-icon>\r\n    </td>\r\n\r\n  </ng-container> -->\r\n\r\n\r\n  <tr mat-header-row *matHeaderRowDef=\"displayedColumns\"></tr>\r\n  <tr mat-row *matRowDef=\"let element; columns: displayedColumns;\" class=\"container example-element-row\"\r\n    [class.example-expanded-row]=\"expandedElement === element\">\r\n  </tr>\r\n  <tr mat-row *matRowDef=\"let row; columns: ['expandedDetail']\" class=\"example-detail-row\"></tr>\r\n\r\n  <!-- <tr mat-header-row *matHeaderRowDef=\"displayedColumns\"></tr>\r\n  <tr mat-row *matRowDef=\"let row; columns: displayedColumns;\" [ngClass]=\"{'highlight': selectedRowIndex == row.id}\">\r\n\r\n  </tr> -->\r\n\r\n</table>\r\n<mat-paginator [pageSizeOptions]=\"paginationOptions\" showFirstLastButtons *ngIf=\"allowpagination && loaded\"></mat-paginator>\r\n<!-- <mat-paginator [pageSizeOptions]=\"[5, 10, 25, 100]\"></mat-paginator> -->\r\n",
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
        { type: MessageService }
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiY3J1ZC10YWJsZS5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9hc3N1cmVjbGFpbXMtY29tbW9uLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvY3J1ZC10YWJsZS9jcnVkLXRhYmxlLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7Ozs7QUFBQSxPQUFPLEVBQWEsV0FBVyxFQUFFLFdBQVcsRUFBRSxVQUFVLEVBQUUsTUFBTSxnQkFBZ0IsQ0FBQztBQUNqRixPQUFPLEVBQUUsY0FBYyxFQUFFLE1BQU0sMENBQTBDLENBQUM7QUFFMUUsT0FBTyxFQUFFLFNBQVMsRUFBVSxLQUFLLEVBQUUsTUFBTSxFQUFFLFlBQVksRUFBRSxTQUFTLEVBQUUsVUFBVSxFQUFFLE1BQU0sZUFBZSxDQUFDO0FBQ3RHLE9BQU8sRUFBRSxZQUFZLEVBQUUsa0JBQWtCLEVBQUUsU0FBUyxFQUFtQixPQUFPLEVBQUUsTUFBTSxtQkFBbUIsQ0FBQztBQUMxRyxPQUFPLEVBQUUsT0FBTyxFQUFFLEtBQUssRUFBRSxLQUFLLEVBQUUsVUFBVSxFQUFFLE9BQU8sRUFBRSxNQUFNLHFCQUFxQixDQUFDO0FBQ2pGLE9BQU8sRUFBRSxnQkFBZ0IsRUFBRSxNQUFNLDhDQUE4QyxDQUFDO0FBRWhGO0lBeURFLGtDQUFvQixFQUFlLEVBQVMsTUFBaUIsRUFBVSxNQUF3QixFQUFVLGNBQThCO1FBQXZJLGlCQUNDO1FBRG1CLE9BQUUsR0FBRixFQUFFLENBQWE7UUFBUyxXQUFNLEdBQU4sTUFBTSxDQUFXO1FBQVUsV0FBTSxHQUFOLE1BQU0sQ0FBa0I7UUFBVSxtQkFBYyxHQUFkLGNBQWMsQ0FBZ0I7UUF0QzlILG9CQUFlLEdBQUcsS0FBSyxDQUFDO1FBU3hCLDJCQUFzQixHQUFHLEtBQUssQ0FBQztRQUMvQixrQkFBYSxHQUFHLEtBQUssQ0FBQztRQUN0QixtQkFBYyxHQUFHLEtBQUssQ0FBQztRQUN2QixxQkFBZ0IsR0FBRyxLQUFLLENBQUM7UUFDekIscUJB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QywwQ0FBMkM7O0lBRTNDLDZDQUFzRjs7SUFDdEYsd0NBQXVFOztJQUl2RSxxREFBb0M7O0lBQ3BDLG9EQUFpQzs7SUFDakMsa0RBQW9COztJQUNwQiw4Q0FBZ0I7O0lBQ2hCLHFEQUF1Qjs7SUFDdkIscUNBQVU7O0lBQ1YsMkNBQWE7O0lBQ2IsZ0RBQXNCOztJQUN0QixvREFBOEI7O0lBQzlCLG9EQUF5Qjs7SUFDekIsMkNBQWdCOztJQUNoQiw2Q0FBbUI7O0lBQ25CLG1EQUF1Qjs7SUFDdkIsMENBQWU7O0lBQ2YsOENBQTBDOztJQWtCMUMsMkRBRUM7O0lBbUZELDBDQTJCQzs7SUFDRCw2Q0FRQzs7SUFFRCwyQ0F3QkM7O0lBTUQsa0RBR0M7O0lBRUQsNkNBYUM7O0lBRUQsK0NBcUJDOztJQUVELDJDQUlDOzs7OztJQXpOVyxzQ0FBdUI7O0lBQUUsMENBQXdCOzs7OztJQUFFLDBDQUFnQzs7Ozs7SUFBRSxrREFBc0MiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBGb3JtR3JvdXAsIEZvcm1Db250cm9sLCBGb3JtQnVpbGRlciwgVmFsaWRhdG9ycyB9IGZyb20gJ0Bhbmd1bGFyL2Zvcm1zJztcclxuaW1wb3J0IHsgTWVzc2FnZVNlcnZpY2UgfSBmcm9tICcuLy4uLy4uL3NlcnZpY2VzL3RvYXN0ZXIvbWVzc2FnZS5zZXJ2aWNlJztcclxuaW1wb3J0IHsgSVJlcXVlc3QgfSBmcm9tICcuLy4uLy4uL21vZGVscy9zdGFydHVwL2NvbmZpZ3VyYXRpb24ubW9kZWwnO1xyXG5pbXBvcnQgeyBDb21wb25lbnQsIE9uSW5pdCwgSW5wdXQsIE91dHB1dCwgRXZlbnRFbWl0dGVyLCBWaWV3Q2hpbGQsIEVsZW1lbnRSZWYgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgTWF0UGFnaW5hdG9yLCBNYXRUYWJsZURhdGFTb3VyY2UsIE1hdERpYWxvZywgTUFUX0RJQUxPR19EQVRBLCBNYXRTb3J0IH0gZnJvbSAnQGFuZ3VsYXIvbWF0ZXJpYWwnO1xyXG5pbXBvcnQgeyBhbmltYXRlLCBzdGF0ZSwgc3R5bGUsIHRyYW5zaXRpb24sIHRyaWdnZXIgfSBmcm9tICdAYW5ndWxhci9hbmltYXRpb25zJztcclxuaW1wb3J0IHsgQ3J1ZFRhYmxlU2VydmljZSB9IGZyb20gJy4uLy4uL3NlcnZpY2VzL2NydWQtdGFibGUvY3J1ZC10YWJsZS5zZXJ2aWNlJztcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiAnYXNzdXJlY2xhaW1zLWNvbW1vbi1jcnVkLXRhYmxlJyxcclxuICB0ZW1wbGF0ZVVybDogJy4vY3J1ZC10YWJsZS5jb21wb25lbnQuaHRtbCcsXHJcbiAgc3R5bGVVcmxzOiBbJy4vY3J1ZC10YWJsZS5jb21wb25lbnQuc2NzcyddLFxyXG4gIHByb3ZpZGVyczogW0NydWRUYWJsZVNlcnZpY2VdLFxyXG4gIGFuaW1hdGlvbnM6IFtcclxuICAgIHRyaWdnZXIoJ2RldGFpbEV4cGFuZCcsIFtcclxuICAgICAgc3RhdGUoJ2NvbGxhcHNlZCcsIHN0eWxlKHsgaGVpZ2h0OiAnMHB4JywgbWluSGVpZ2h0OiAnMCcgfSkpLFxyXG4gICAgICBzdGF0ZSgnZXhwYW5kZWQnLCBzdHlsZSh7IGhlaWdodDogJyonIH0pKSxcclxuICAgICAgdHJhbnNpdGlvbignZXhwYW5kZWQgPD0+IGNvbGxhcHNlZCcsIGFuaW1hdGUoJzIyNW1zIGN1YmljLWJlemllcigwLjQsIDAuMCwgMC4yLCAxKScpKSxcclxuICAgIF0pLFxyXG4gIF0sXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBBc3N1cmVDcnVkVGFibGVDb21wb25lbnQgaW1wbGVtZW50cyBPbkluaXQge1xyXG4gIEBJbnB1dCgpIGRhdGE6IGFueTtcclxuICBASW5wdXQoKSBjb2x1bW5zOiBhbnlcclxuICBASW5wdXQoKSBlZGl0YWJsZUNvbHVtbnM6IGFueTtcclxuICBASW5wdXQoKSBkYXRlQ29sdW1uczogYW55O1xyXG4gIEBJbnB1dCgpIHJlcXVpcmVkRmllbGQ6IHN0cmluZ1tdO1xyXG4gIEBJbnB1dCgpIGFsbG93cGFnaW5hdGlvbiA9IGZhbHNlO1xyXG4gIEBJbnB1dCgpIHBhZ2VTaXplT3B0aW9uczogW3N0cmluZ107XHJcbiAgQElucHV0KCkgbm90aWZpY2F0aW9uOiBhbnk7XHJcbiAgQElucHV0KCkgc2VhcmNoYWJsZTogYm9vbGVhbjtcclxuICBASW5wdXQoKSBtYXhDaGFyOiBudW1iZXI7XHJcbiAgQElucHV0KCkgc291cmNlUmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgQElucHV0KCkgZGVsZXRlUmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgQElucHV0KCkgZWRpdFJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIEBJbnB1dCgpIGNyZWF0ZVJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIEBJbnB1dCgpIGFsbG93c2VydmVyU2lkZVJlcXVlc3QgPSBmYWxzZTtcclxuICBASW5wdXQoKSBpc0FkZFJlcXVpcmVkID0gZmFsc2U7XHJcbiAgQElucHV0KCkgaXNFZGl0UmVxdWlyZWQgPSBmYWxzZTtcclxuICBASW5wdXQoKSBpc0RlbGV0ZVJlcXVpcmVkID0gZmFsc2U7XHJcbiAgQElucHV0KCkgdW5pcXVlSWRlbnRpZmllciA9ICcnO1xyXG4gIEBJbnB1dCgpIHJlc291cmNlOiB7IFtrZXk6IHN0cmluZ106IHN0cmluZyB9O1xyXG4gIC8vQ2hpbGQgdG8gUGFyZW50XHJcbiAgQE91dHB1dCgpIGFjdGlvbiA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG5cclxuICBAVmlld0NoaWxkKE1hdFBhZ2luYXRvciwgeyByZWFkOiBFbGVtZW50UmVmLCBzdGF0aWM6IGZhbHNlIH0pIHBhZ2luYXRvcjogTWF0UGFnaW5hdG9yO1xyXG4gIEBWaWV3Q2hpbGQoTWF0U29ydCwgeyByZWFkOiBFbGVtZW50UmVmLCBzdGF0aWM6IGZhbHNlIH0pIHNvcnQ6IE1hdFNvcnQ7XHJcblxyXG5cclxuXHJcbiAgcHVibGljIGNydWRPcGVydGFpb25Gb3JtOiBGb3JtR3JvdXA7XHJcbiAgZGlzcGxheWVkQ29sdW1uczogc3RyaW5nW10gPSBudWxsXHJcbiAgZWRpdGFibGVGaWVsZHMgPSBbXTtcclxuICBkYXRlRmllbGRzID0gW107XHJcbiAgcGFnaW5hdGlvbk9wdGlvbnMgPSBbXTtcclxuICBrOiBudW1iZXI7XHJcbiAgcm93RGF0YTogYW55O1xyXG4gIGlzU2VhcmNoYWJsZTogYm9vbGVhbjtcclxuICBzZWxlY3RlZFJvd0luZGV4OiBudW1iZXIgPSAtMTtcclxuICBtYXhDaGFyc0luQ29sdW1uOiBudW1iZXI7XHJcbiAgbWVzc2FnZTogc3RyaW5nO1xyXG4gIGlzRW5hYmxlZDogYm9vbGVhbjtcclxuICBleHBhbmRlZEVsZW1lbnQgPSBudWxsO1xyXG4gIGxvYWRlZCA9IGZhbHNlO1xyXG4gIGRhdGFTb3VyY2UgPSBuZXcgTWF0VGFibGVEYXRhU291cmNlKG51bGwpO1xyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgZmI6IEZvcm1CdWlsZGVyLCBwdWJsaWMgZGlhbG9nOiBNYXREaWFsb2csIHByaXZhdGUgaGVscGVyOiBDcnVkVGFibGVTZXJ2aWNlLCBwcml2YXRlIG1lc3NhZ2VTZXJ2aWNlOiBNZXNzYWdlU2VydmljZSkge1xyXG4gIH1cclxuXHJcbiAgbmdPbkluaXQoKSB7XHJcbiAgICB0aGlzLmlzU2VhcmNoYWJsZSA9IHRoaXMuc2VhcmNoYWJsZTsgLy8gc2VhcmNoXHJcbiAgICB0aGlzLm1heENoYXJzSW5Db2x1bW4gPSB0aGlzLm1heENoYXI7IC8vIG1heGltdW0gY2hhcmF0Y3RlcnMgaW4gYSBjb2x1bW5cclxuICAgIHRoaXMuZGF0YVNvdXJjZS5kYXRhID0gW107XHJcbiAgICB0aGlzLmRhdGFTb3VyY2UucGFnaW5hdG9yID0gdGhpcy5wYWdpbmF0b3I7XHJcbiAgICB0aGlzLmRhdGFTb3VyY2Uuc29ydCA9IHRoaXMuc29ydDtcclxuICAgIHRoaXMuYmluZE9wdGlvbnMoKTtcclxuICB9XHJcblxyXG4gIC8vIFNlYXJjaFxyXG4gIGFwcGx5RmlsdGVyKGZpbHRlclZhbHVlOiBzdHJpbmcpIHtcclxuICAgIHRoaXMuZGF0YVNvdXJjZS5maWx0ZXIgPSBmaWx0ZXJWYWx1ZS50cmltKCkudG9Mb3dlckNhc2UoKTtcclxuICB9XHJcblxyXG4gIHNldERhdGFTb3VyY2VBdHRyaWJ1dGVzID0gKCkgPT4ge1xyXG4gICAgdGhpcy5kYXRhU291cmNlLnNvcnQgPSB0aGlzLnNvcnQ7XHJcbiAgfVxyXG5cclxuICBvcGVuRWRpdChyb3dEYXRhOiBhbnksIGk6IG51bWJlcikge1xyXG4gICAgdGhpcy5rID0gaTtcclxuICAgIHRoaXMuaGlnaGxpZ2h0KHJvd0RhdGEpO1xyXG4gIH1cclxuXHJcbiAgY2xvc2VFZGl0KHJvd0RhdGE6IGFueSkge1xyXG4gICAgdGhpcy5rID0gLTE7XHJcbiAgICB0aGlzLnNlbGVjdGVkUm93SW5kZXggPSAtMTtcclxuICB9XHJcblxyXG4gIGZvcm1hdERhdGUoZGF0ZSkge1xyXG4gICAgdmFyIG1vbnRoTmFtZXMgPSBbXHJcbiAgICAgIFwiSmFudWFyeVwiLCBcIkZlYnJ1YXJ5XCIsIFwiTWFyY2hcIixcclxuICAgICAgXCJBcHJpbFwiLCBcIk1heVwiLCBcIkp1bmVcIiwgXCJKdWx5XCIsXHJcbiAgICAgIFwiQXVndXN0XCIsIFwiU2VwdGVtYmVyXCIsIFwiT2N0b2JlclwiLFxyXG4gICAgICBcIk5vdmVtYmVyXCIsIFwiRGVjZW1iZXJcIlxyXG4gICAgXTtcclxuXHJcbiAgICB2YXIgZGF5ID0gZGF0ZS5nZXREYXRlKCk7XHJcbiAgICB2YXIgbW9udGhJbmRleCA9IGRhdGUuZ2V0TW9udGgoKTtcclxuICAgIHZhciB5ZWFyID0gZGF0ZS5nZXRGdWxsWWVhcigpO1xyXG5cclxuICAgIHJldHVybiB5ZWFyICsgJy0nICsgW21vbnRoSW5kZXggKyAxXSArICctJyArIGRheTtcclxuICB9XHJcblxyXG4gIGRvbmVFZGl0KHJvd0RhdGE6IGFueSkge1xyXG4gICAgZm9yIChsZXQgcHJvcCBpbiByb3dEYXRhKSB7XHJcbiAgICAgIGlmIChyb3dEYXRhW3Byb3BdIGluc3RhbmNlb2YgRGF0ZSkge1xyXG4gICAgICAgIHJvd0RhdGFbcHJvcF0gPSB0aGlzLmZvcm1hdERhdGUocm93RGF0YVtwcm9wXSlcclxuICAgICAgfVxyXG4gICAgfVxyXG4gICAgcm93RGF0YVtcIm9wZXJhdGlvblwiXSA9ICd1cGRhdGVkJztcclxuXHJcbiAgICB0aGlzLmFjdGlvbi5lbWl0KHJvd0RhdGEpO1xyXG4gIH1cclxuXHJcbiAgb3BlbkRpYWxvZyhyb3dEYXRhOiBhbnkpOiB2b2lkIHtcclxuICAgIGRlYnVnZ2VyO1xyXG4gICAgLy8gY29uc3QgZGlhbG9nUmVmID0gdGhpcy5kaWFsb2cub3BlbihEaWFsb2dDb21wb25lbnQsIHtcclxuICAgIC8vICAgd2lkdGg6IHJvd0RhdGEgPT09ICdhZGQnID8gJzMwMHB4JyA6ICcyNTBweCcsXHJcbiAgICAvLyAgIGRhdGE6IHJvd0RhdGEgPT09ICdhZGQnID8geyAnY29sdW1ucyc6IHRoaXMuY29sdW1ucywgJ2RhdGVGaWVsZHMnOiB0aGlzLmRhdGVDb2x1bW5zIH0gOiByb3dEYXRhXHJcbiAgICAvLyB9KTtcclxuXHJcbiAgICAvLyBkaWFsb2dSZWYuYWZ0ZXJDbG9zZWQoKS5zdWJzY3JpYmUocmVzdWx0ID0+IHtcclxuXHJcbiAgICAvLyAgIGlmIChyZXN1bHQuZGF0YSAmJiByZXN1bHQuZGF0YS5vcGVyYXRpb24gPT09ICdkZWxldGVkJykgeyAvL2RvbmVEZWxldGVcclxuXHJcbiAgICAvLyAgICAgdGhpcy5hY3Rpb24uZW1pdChyZXN1bHQuZGF0YSk7XHJcbiAgICAvLyAgICAgdGhpcy5yZW1vdmVGcm9tQXJyYXkocmVzdWx0LmRhdGEpXHJcblxyXG4gICAgLy8gICAgIGlmICh0aGlzLm5vdGlmaWNhdGlvbiAmJiB0aGlzLm5vdGlmaWNhdGlvbi5sZW5ndGggPiAwKVxyXG4gICAgLy8gICAgICAgdGhpcy5VSV9ub3RpZmljYXRpb25zKHRoaXMubm90aWZpY2F0aW9uWzBdLCB0aGlzLm5vdGlmaWNhdGlvblsxXSk7XHJcbiAgICAvLyAgICAgZWxzZVxyXG4gICAgLy8gICAgICAgdGhpcy5VSV9ub3RpZmljYXRpb25zKCcnLCAnRGVsZXRlIGFjdGlvbiBjb21wbGV0ZWQhJyk7Ly8gZGVmYXVsdCBkZWxldGUgbm90aWZpY2F0aW9uXHJcbiAgICAvLyAgIH1cclxuXHJcbiAgICAvLyAgIGlmIChyZXN1bHQuZGF0YSAmJiByZXN1bHQuZGF0YS5vcGVyYXRpb24gPT09ICdhZGRlZCcpIHsgLy9kb25lQWRkXHJcblxyXG4gICAgLy8gICAgIHRoaXMuYWN0aW9uLmVtaXQocmVzdWx0LmRhdGEpO1xyXG5cclxuICAgIC8vICAgICBpZiAodGhpcy5ub3RpZmljYXRpb24gJiYgdGhpcy5ub3RpZmljYXRpb24ubGVuZ3RoID4gMClcclxuICAgIC8vICAgICAgIHRoaXMuVUlfbm90aWZpY2F0aW9ucyh0aGlzLm5vdGlmaWNhdGlvblswXSwgdGhpcy5ub3RpZmljYXRpb25bMV0pO1xyXG4gICAgLy8gICAgIGVsc2VcclxuICAgIC8vICAgICAgIHRoaXMuVUlfbm90aWZpY2F0aW9ucygnJywgJ0FkZCBhY3Rpb24gY29tcGxldGVkIScpOy8vIGRlZmF1bHQgYWRkIG5vdGlmaWNhdGlvblxyXG4gICAgLy8gICB9XHJcbiAgICAvLyB9KTtcclxuICB9XHJcblxyXG4gIHJlbW92ZUZyb21BcnJheShlbGVtZW50VG9CZURlbGV0ZWQ6IHN0cmluZykge1xyXG4gICAgY29uc3QgaW5kZXg6IG51bWJlciA9IHRoaXMuZGF0YS5pbmRleE9mKGVsZW1lbnRUb0JlRGVsZXRlZCk7XHJcbiAgICBpZiAoaW5kZXggIT09IC0xKSB7XHJcbiAgICAgIHRoaXMuZGF0YS5zcGxpY2UoaW5kZXgsIDEpOyAvLyByZW1vdmUgZWxlbWVudFxyXG4gICAgICB0aGlzLmRhdGFTb3VyY2UuZGF0YSA9IHRoaXMuZGF0YTsgLy8gdXBkYXRlIHRhYmxlXHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICAvLyBIaWdobGlnaHQgcm93IG9uIGVkaXQgY2xpY2tcclxuICBoaWdobGlnaHQocm93KSB7XHJcbiAgICB0aGlzLnNlbGVjdGVkUm93SW5kZXggPSByb3cuaWQ7XHJcbiAgfVxyXG5cclxuICBhZGRSb3cgPSAoKSA9PiB7XHJcbiAgICBpZiAodGhpcy5pc0FkZFJlcXVpcmVkKSB7XHJcblxyXG4gICAgICBjb25zdCBjb2xzID0gW3RoaXMudW5pcXVlSWRlbnRpZmllciwgLi4udGhpcy5kaXNwbGF5ZWRDb2x1bW5zLCAuLi50aGlzLmVkaXRhYmxlRmllbGRzXTtcclxuICAgICAgbGV0IG5ld1JvdyA9IHt9O1xyXG4gICAgICBuZXdSb3dbdGhpcy51bmlxdWVJZGVudGlmaWVyXSA9IDA7XHJcbiAgICAgIHRoaXMuY3J1ZE9wZXJ0YWlvbkZvcm0gPSB0aGlzLmZiLmdyb3VwKHt9KTtcclxuICAgICAgY29scy5mb3JFYWNoKChjb2wpID0+IHtcclxuICAgICAgICBpZiAoY29sICYmIGNvbC50b0xvd2VyQ2FzZSgpICE9PSAnYWN0aW9ucycpIHtcclxuICAgICAgICAgIGlmIChjb2wgJiYgY29sLnRvTG93ZXJDYXNlKCkgPT09IHRoaXMudW5pcXVlSWRlbnRpZmllci50b0xvd2VyQ2FzZSgpKSB7XHJcbiAgICAgICAgICAgIG5ld1Jvd1tjb2xdID0gMDtcclxuICAgICAgICAgICAgdGhpcy5jcnVkT3BlcnRhaW9uRm9ybS5hZGRDb250cm9sKGNvbCwgbmV3IEZvcm1Db250cm9sKDAsXHJcbiAgICAgICAgICAgICAgKHRoaXMucmVxdWlyZWRGaWVsZCAmJiB0aGlzLnJlcXVpcmVkRmllbGQuaW5kZXhPZihjb2wpID49IDApID8gVmFsaWRhdG9ycy5yZXF1aXJlZCA6IG51bGwpKTtcclxuICAgICAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgICAgIG5ld1Jvd1tjb2xdID0gJyc7XHJcbiAgICAgICAgICAgIHRoaXMuY3J1ZE9wZXJ0YWlvbkZvcm0uYWRkQ29udHJvbChjb2wsIG5ldyBGb3JtQ29udHJvbCgnJyxcclxuICAgICAgICAgICAgICAodGhpcy5yZXF1aXJlZEZpZWxkICYmIHRoaXMucmVxdWlyZWRGaWVsZC5pbmRleE9mKGNvbCkgPj0gMCkgPyBWYWxpZGF0b3JzLnJlcXVpcmVkIDogbnVsbCkpO1xyXG4gICAgICAgICAgfVxyXG5cclxuICAgICAgICB9XHJcbiAgICAgIH0pO1xyXG4gICAgICBjb25zdCBkYXRhID0gdGhpcy5kYXRhU291cmNlLmRhdGE7XHJcbiAgICAgIGRhdGEudW5zaGlmdChuZXdSb3cpO1xyXG5cclxuICAgICAgdGhpcy5leHBhbmRlZEVsZW1lbnQgPSBuZXdSb3c7XHJcbiAgICAgIHRoaXMuZGF0YVNvdXJjZS5kYXRhID0gWy4uLmRhdGFdO1xyXG4gICAgfVxyXG4gIH1cclxuICBkZWxldGVSb3cgPSAocm93KSA9PiB7XHJcbiAgICBjb25zdCBpbmRleCA9IHRoaXMuZGF0YVNvdXJjZS5kYXRhLmluZGV4T2Yocm93KTtcclxuICAgIHRoaXMuZGF0YVNvdXJjZS5kYXRhLnNwbGljZShpbmRleCwgMSk7XHJcbiAgICBjb25zdCBkYXRhID0gdGhpcy5kYXRhU291cmNlLmRhdGE7XHJcbiAgICB0aGlzLmRhdGFTb3VyY2UuZGF0YSA9IFsuLi5kYXRhXTtcclxuICAgIHRoaXMuaGVscGVyLmRlbGV0ZURhdGEodGhpcy5kZWxldGVSZXF1ZXN0LCB0aGlzLnVuaXF1ZUlkZW50aWZpZXIsIHJvdykuc3Vic2NyaWJlKChyZXNwb25zZSkgPT4ge1xyXG4gICAgICB0aGlzLm1lc3NhZ2VTZXJ2aWNlLlN1Y2Nlc3ModGhpcy5yZXNvdXJjZS5kZWxldGVTdWNjZXNzKTtcclxuICAgIH0pO1xyXG4gIH1cclxuXHJcbiAgcm93c2F2ZSA9IChyb3cpID0+IHtcclxuICAgIGlmICh0aGlzLmNydWRPcGVydGFpb25Gb3JtLmludmFsaWQpIHtcclxuICAgICAgcmV0dXJuIGZhbHNlO1xyXG4gICAgfVxyXG4gICAgY29uc3QgSWQgPSByb3dbdGhpcy51bmlxdWVJZGVudGlmaWVyXTtcclxuICAgIHRoaXMuaGVscGVyLnNhdmVEYXRhKHRoaXMuY3JlYXRlUmVxdWVzdCwgdGhpcy5jcnVkT3BlcnRhaW9uRm9ybS5nZXRSYXdWYWx1ZSgpKS5zdWJzY3JpYmUoKHJlc3BvbnNlKSA9PiB7XHJcbiAgICAgIC8vIGNvbnN0IGRhdGEgPSB0aGlzLmRhdGFTb3VyY2UuZGF0YS5mb3JFYWNoKChyb3dsb29wKSA9PiB7XHJcbiAgICAgIC8vICAgaWYgKHJvd2xvb3BbdGhpcy51bmlxdWVJZGVudGlmaWVyXSA9PT0gSWQpIHtcclxuICAgICAgLy8gICAgIHJvd2xvb3AgPSByZXNwb25zZTtcclxuICAgICAgLy8gICB9XHJcbiAgICAgIC8vIH0pO1xyXG4gICAgICBsZXQgaiA9IDA7XHJcbiAgICAgIGZvciAobGV0IGkgPSAwOyBpIDwgdGhpcy5kYXRhU291cmNlLmRhdGEubGVuZ3RoOyBpKyspIHtcclxuICAgICAgICBpZiAodGhpcy5kYXRhU291cmNlLmRhdGFbaV1bdGhpcy51bmlxdWVJZGVudGlmaWVyXSA9PT0gSWQpIHtcclxuICAgICAgICAgIHRoaXMuZGF0YVNvdXJjZS5kYXRhW2ldID0gcmVzcG9uc2U7XHJcbiAgICAgICAgICBqID0gaTtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuXHJcbiAgICAgIGNvbnN0IGRhdGEgPSB0aGlzLmRhdGFTb3VyY2UuZGF0YTtcclxuICAgICAgZGF0YVtqXSA9IHJlc3BvbnNlO1xyXG4gICAgICB0aGlzLmRhdGFTb3VyY2UuZGF0YSA9IFsuLi5kYXRhXTtcclxuICAgICAgdGhpcy5tZXNzYWdlU2VydmljZS5TdWNjZXNzKHRoaXMucmVzb3VyY2Uuc2F2ZVN1Y2Nlc3MpO1xyXG4gICAgfSk7XHJcbiAgfVxyXG4gIC8vIFVJIHRvYXN0IG5vdGlmaWNhdGlvbnNcclxuICBVSV9ub3RpZmljYXRpb25zKHN0YXR1czogc3RyaW5nLCBtZXNzYWdlOiBzdHJpbmcpIHtcclxuICAgIHRoaXMuY2xvc2VFZGl0KCdVSV9ub3RpZmljYXRpb25zJyk7XHJcbiAgfVxyXG5cclxuICBjbG9zZUV4cGFuZFJvdyA9IChyb3cpID0+IHtcclxuICAgIHRoaXMuZXhwYW5kZWRFbGVtZW50ID0gbnVsbDtcclxuICAgIHRoaXMuY3J1ZE9wZXJ0YWlvbkZvcm0gPSB0aGlzLmZiLmdyb3VwKHt9KTtcclxuICB9XHJcblxyXG4gIGV4cGFuZFJvdyA9IChyb3cpID0+IHtcclxuICAgIHRoaXMuZXhwYW5kZWRFbGVtZW50ID0gdGhpcy5leHBhbmRlZEVsZW1lbnQgPT09IHJvdyA/IG51bGwgOiByb3c7XHJcbiAgICBpZiAodGhpcy5leHBhbmRlZEVsZW1lbnQgPT09IG51bGwpIHtcclxuICAgICAgdGhpcy5jcnVkT3BlcnRhaW9uRm9ybSA9IHRoaXMuZmIuZ3JvdXAoe30pO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy5jcnVkT3BlcnRhaW9uRm9ybSA9IHRoaXMuZmIuZ3JvdXAoe30pO1xyXG4gICAgICB0aGlzLmNydWRPcGVydGFpb25Gb3JtLmFkZENvbnRyb2wodGhpcy51bmlxdWVJZGVudGlmaWVyLCBuZXcgRm9ybUNvbnRyb2wocm93W3RoaXMudW5pcXVlSWRlbnRpZmllcl0pKTtcclxuXHJcbiAgICAgIHRoaXMuZWRpdGFibGVGaWVsZHMuZm9yRWFjaCgoY3RybCkgPT4ge1xyXG4gICAgICAgIHRoaXMuY3J1ZE9wZXJ0YWlvbkZvcm0uYWRkQ29udHJvbChjdHJsLCBuZXcgRm9ybUNvbnRyb2wodGhpcy5leHBhbmRlZEVsZW1lbnRbY3RybF0sXHJcbiAgICAgICAgICAodGhpcy5yZXF1aXJlZEZpZWxkICYmIHRoaXMucmVxdWlyZWRGaWVsZC5pbmRleE9mKGN0cmwpID49IDApID8gVmFsaWRhdG9ycy5yZXF1aXJlZCA6IG51bGwpKTtcclxuICAgICAgfSk7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBiaW5kT3B0aW9ucyA9ICgpID0+IHtcclxuICAgIHRoaXMuZGlzcGxheWVkQ29sdW1ucyA9IHRoaXMuY29sdW1ucztcclxuICAgIHRoaXMuZWRpdGFibGVGaWVsZHMgPSB0aGlzLmVkaXRhYmxlQ29sdW1ucztcclxuXHJcbiAgICB0aGlzLmNydWRPcGVydGFpb25Gb3JtID0gdGhpcy5mYi5ncm91cCh7fSk7XHJcblxyXG5cclxuICAgIGlmICh0aGlzLmFsbG93c2VydmVyU2lkZVJlcXVlc3QpIHtcclxuICAgICAgdGhpcy5nZXREYXRhKCk7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLmRhdGFTb3VyY2UuZGF0YSA9IHRoaXMuZGF0YTtcclxuICAgICAgdGhpcy5wYWdpbmF0aW9uT3B0aW9ucyA9IHRoaXMucGFnZVNpemVPcHRpb25zOyAvLyBwYWdlIHNpemUgb3B0aW9uc1xyXG4gICAgICB0aGlzLmRhdGFTb3VyY2UucGFnaW5hdG9yID0gdGhpcy5wYWdpbmF0b3I7IC8vIHBhZ2luYXRpb25cclxuICAgICAgdGhpcy5sb2FkZWQgPSB0cnVlO1xyXG4gICAgfVxyXG4gICAgaWYgKHRoaXMuZGlzcGxheWVkQ29sdW1ucy5sZW5ndGggPT09IDApIHtcclxuICAgICAgLy8vLyBmdXR1cmUgSW1wbGVtZW50YXRpb25cclxuICAgIH1cclxuICAgIGlmICh0aGlzLmVkaXRhYmxlRmllbGRzLmxlbmd0aCA9PT0gMCkge1xyXG4gICAgICAvLy8vIGZ1dHVyZSBJbXBsZW1lbnRhdGlvblxyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgZ2V0RGF0YSA9ICgpID0+IHtcclxuICAgIHRoaXMuaGVscGVyLmdldERhdGEodGhpcy5zb3VyY2VSZXF1ZXN0KS5zdWJzY3JpYmUoKHJlc3BvbnNlKSA9PiB7XHJcbiAgICAgIHRoaXMuZGF0YVNvdXJjZS5kYXRhID0gcmVzcG9uc2U7XHJcbiAgICB9KTtcclxuICB9XHJcblxyXG59XHJcbiJdfQ==