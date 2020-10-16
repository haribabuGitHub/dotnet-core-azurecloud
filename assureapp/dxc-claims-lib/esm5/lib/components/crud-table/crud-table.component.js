/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/crud-table/crud-table.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import * as tslib_1 from "tslib";
import { ConfirmationDialogService } from './../confirmation-dialog/confirmation-dialog.service';
import { ConfigurationsetupService } from './../../services/startup/configurationsetup.service';
import { FormControl, FormBuilder, Validators, NG_VALUE_ACCESSOR } from '@angular/forms';
import { MessageService } from './../../services/toaster/message.service';
import { EFieldsType, EMethod, EAction } from './../../models/startup/configuration.model';
import { Component, Input, Output, EventEmitter, ViewChild, forwardRef } from '@angular/core';
import { MatPaginator, MatTableDataSource, MatDialog, MatSort } from '@angular/material';
import { animate, state, style, transition, trigger } from '@angular/animations';
import { CrudTableService } from '../../services/crud-table/crud-table.service';
import { List } from 'immutable';
import { ServiceRequest, baseGridStatePath, baseResourcePath } from './../../service-resource.constant';
import { HttpParams } from '@angular/common/http';
import { ELookupType, Mode, GridMode } from './../../models/lookup/lookup';
import { CrudGridHelper } from './../../helpers/crud-grid/crud-grid-helper';
/** @type {?} */
var ResourceRequest = {
    url: '',
    methodtype: EMethod.GET
};
/** @type {?} */
var GridStateRequest = {
    url: '',
    methodtype: EMethod.GET,
    params: new HttpParams().set('gridId', 'codelookuptext1').set('start', '0')
};
var AssureCrudTableComponent = /** @class */ (function () {
    function AssureCrudTableComponent(fb, dialog, helper, messageService, confirmationDialogService, config, crudHelper) {
        var _this = this;
        this.fb = fb;
        this.dialog = dialog;
        this.helper = helper;
        this.messageService = messageService;
        this.confirmationDialogService = confirmationDialogService;
        this.config = config;
        this.crudHelper = crudHelper;
        this.allowpagination = false;
        this.allowserverSideRequest = false;
        this.isAddRequired = false;
        this.isEditRequired = false;
        this.isDeleteRequired = false;
        this.uniqueIdentifier = '';
        //Child to Parent
        this.action = new EventEmitter();
        this.customColumnRenderer = new EventEmitter();
        this.formControlUpdater = new EventEmitter();
        this.stateChange = new EventEmitter();
        this.displayedColumns = null;
        this.editableFields = List();
        this.dateFields = [];
        this.paginationOptions = [];
        this.selectedRowIndex = -1;
        this.expandedElement = null;
        this.loaded = false;
        this.dataSource = new MatTableDataSource(null);
        this.fieldsType = EFieldsType;
        this.isUnSavedData = false;
        this.gridStateRequest = GridStateRequest;
        this.resourceRequest = ResourceRequest;
        this.lookupMode = Mode;
        this.GridModeValues = GridMode;
        this.lookupType = ELookupType;
        this.distributionValue = { id: 0, desc: '', shortCode: '', table: '' };
        this.isEditForm = false;
        this.fieldOptions = List();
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
        this.onChangeRegister = (/**
         * @param {?} val
         * @return {?}
         */
        function (val) { });
        this.addRow = (/**
         * @return {?}
         */
        function () {
            if (_this.isAddRequired) {
                _this.isEditForm = false;
                if (Object.keys(_this.crudOpertaionForm.controls).length) {
                    return;
                }
                /** @type {?} */
                var crudFormModel_1 = {};
                crudFormModel_1[_this.uniqueIdentifier] = "";
                _this.crudOpertaionForm = _this.fb.group({});
                _this.editableFields.forEach((/**
                 * @param {?} col
                 * @return {?}
                 */
                function (col) {
                    if (col && col.name.toLowerCase() !== 'action' && col.visible != false) {
                        if (col && col.name.toLowerCase() === _this.uniqueIdentifier.toLowerCase()) {
                            crudFormModel_1[col.valueProperty] = 0;
                            _this.crudOpertaionForm.addControl(col.name, new FormControl(0, (col.required && col.required == true) ? Validators.required : null));
                        }
                        else {
                            crudFormModel_1[col.name] = '';
                            if (col.fieldType == _this.fieldsType.dropdown) {
                                crudFormModel_1[((/** @type {?} */ (col))).viewValue] = '';
                                _this.crudOpertaionForm.addControl(col.name, new FormControl(((/** @type {?} */ (col))).options.length < 1 ? '' : ((/** @type {?} */ (col))).options[0].value, (col.required && col.required == true) ? Validators.required : null));
                                if (((/** @type {?} */ (col))).isApplyChangeEvent) {
                                    /** @type {?} */
                                    var control_1 = (/** @type {?} */ (col));
                                    /** @type {?} */
                                    var formControlUpdater_1 = _this.formControlUpdater;
                                    _this.crudOpertaionForm.get(col.name).valueChanges.subscribe((/**
                                     * @param {?} data
                                     * @return {?}
                                     */
                                    function (data) {
                                        _this.onChangeRegister(_this.dataSource.data);
                                        formControlUpdater_1.emit({ action: EAction.CHANGE, columns: _this.editableColumns, data: data, control: control_1, form: _this.crudOpertaionForm });
                                    }));
                                }
                            }
                            else if (col.fieldType == _this.fieldsType.checkbox) {
                                _this.crudOpertaionForm.addControl(col.name, new FormControl(((/** @type {?} */ (col))).checked, (col.required && col.required == true) ? Validators.required : null));
                            }
                            else {
                                _this.crudOpertaionForm.addControl(col.name, new FormControl('', (col.required && col.required == true) ? Validators.required : null));
                            }
                        }
                    }
                }));
                _this.registerFormValueChange(_this.crudOpertaionForm);
                /** @type {?} */
                var data = _this.dataSource.data;
                data.unshift(crudFormModel_1);
                _this.expandedElement = crudFormModel_1;
                _this.dataSource.data = tslib_1.__spread(data);
                _this.tableHeight = _this.crudHelper.calculateFormHeight(true, _this.tableHeight);
            }
        });
        this.deleteRow = (/**
         * @param {?} row
         * @return {?}
         */
        function (row) {
            if (_this.deleteRequest) {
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
                        _this.helper.deleteData(_this.deleteRequest, _this.uniqueIdentifier, row).subscribe((/**
                         * @param {?} response
                         * @return {?}
                         */
                        function (response) {
                            if (response == true) {
                                _this.removeRowFromDataSource(row);
                                _this.data = tslib_1.__spread(_this.dataSource.data);
                                _this.tableHeight = _this.crudHelper.calculateTableHeight(_this.dataSource.data);
                                _this.messageService.Success(_this.resource.deleteSuccess);
                            }
                            else {
                                _this.messageService.Error(response);
                            }
                        }));
                    }
                }));
            }
            else {
                _this.removeRowFromDataSource(row);
                _this.tableHeight = _this.crudHelper.calculateTableHeight(_this.dataSource.data);
                _this.onChangeRegister(_this.dataSource.data);
                // After Delete Event Emitter
                _this.formControlUpdater.emit({ action: EAction.DELETE, columns: _this.editableColumns, data: row });
            }
        });
        this.removeRowFromDataSource = (/**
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
        });
        this.rowsave = (/**
         * @param {?} row
         * @return {?}
         */
        function (row) {
            if (_this.crudOpertaionForm.invalid) {
                return false;
            }
            // Befor Save Event Emitter
            /** @type {?} */
            var objDataToEmit = {
                action: EAction.BEFORESAVE,
                columns: _this.editableColumns,
                data: _this.crudOpertaionForm.getRawValue(),
                error: { isError: false, msg: "" },
                form: _this.crudOpertaionForm,
                control: _this.editableColumns.get(0)
            };
            _this.formControlUpdater.emit(objDataToEmit);
            if (!objDataToEmit.error.isError) {
                if (!_this.isEditForm) {
                    /** @type {?} */
                    var minUniqueIdentifier = Math.min.apply(null, _this.dataSource.data.map((/**
                     * @param {?} data
                     * @return {?}
                     */
                    function (data) { return data[_this.uniqueIdentifier]; })));
                    if (minUniqueIdentifier < 0) {
                        _this.expandedElement[_this.uniqueIdentifier] = minUniqueIdentifier - 1;
                    }
                    else {
                        _this.expandedElement[_this.uniqueIdentifier] = -1;
                    }
                }
                _this.editableFields.forEach((/**
                 * @param {?} col
                 * @return {?}
                 */
                function (col) {
                    if (col && col.name.toLowerCase() !== 'action' && col.name.toLowerCase() != _this.uniqueIdentifier.toLowerCase() && col.visible != false) {
                        /** @type {?} */
                        var row_1 = _this.crudOpertaionForm.getRawValue();
                        if (col.fieldType == EFieldsType.dropdown) {
                            /** @type {?} */
                            var dropdownFieldProp_1 = ((/** @type {?} */ (col)));
                            /** @type {?} */
                            var filteredRecord = ((/** @type {?} */ (dropdownFieldProp_1.options))).filter((/**
                             * @param {?} option
                             * @return {?}
                             */
                            function (option) { return option.value == row_1[dropdownFieldProp_1.name]; }));
                            _this.expandedElement[dropdownFieldProp_1.viewValue] = filteredRecord.length > 0 ? filteredRecord[0].label : '';
                            _this.expandedElement[dropdownFieldProp_1.valueProperty] = row_1[dropdownFieldProp_1.valueProperty];
                        }
                        else {
                            _this.expandedElement[col.name] = row_1[col.name];
                        }
                    }
                }));
                _this.customColumnRenderer.emit(_this.expandedElement);
                /** @type {?} */
                var serverRequest = undefined;
                /** @type {?} */
                var data_1 = _this.dataSource.data;
                if (_this.selectedRowIndex > -1) {
                    serverRequest = _this.editRequest;
                    data_1[_this.selectedRowIndex] = _this.expandedElement;
                }
                else {
                    serverRequest = _this.createRequest;
                }
                if (serverRequest != null && _this.expandedElement) {
                    /** @type {?} */
                    var selectedRowIndex_1 = _this.selectedRowIndex;
                    _this.helper.saveData(serverRequest, _this.expandedElement).subscribe((/**
                     * @param {?} response
                     * @return {?}
                     */
                    function (response) {
                        if (response == true) {
                            if (selectedRowIndex_1 > -1)
                                _this.dataSource.data = data_1;
                            else
                                _this.getData();
                            selectedRowIndex_1 = -1;
                            // After save Event Emitter
                            _this.formControlUpdater.emit({ action: EAction.ADD, columns: _this.editableColumns, data: _this.expandedElement });
                            _this.messageService.Success(_this.resource.saveSuccess);
                        }
                        else {
                            _this.messageService.Error(response);
                        }
                    }));
                }
                else {
                    _this.dataSource.data = data_1;
                    // After save Event Emitter
                    _this.formControlUpdater.emit({ action: EAction.ADD, columns: _this.editableColumns, data: _this.expandedElement });
                    // For save and continue future implementation
                    //this.addRow();
                }
                // for Save
                _this.expandedElement = null;
                _this.onChangeRegister(data_1);
                _this.crudOpertaionForm = _this.fb.group({});
            }
            else {
                _this.messageService.Error(objDataToEmit.error.msg);
                return false;
            }
            _this.isEditForm = false;
        });
        this.closeExpandRow = (/**
         * @param {?} row
         * @return {?}
         */
        function (row) {
            _this.expandedElement = null;
            _this.crudOpertaionForm = _this.fb.group({});
            if (!_this.isEditForm) {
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
            else {
                _this.isEditForm = false;
            }
            _this.tableHeight = _this.crudHelper.calculateFormHeight(false, _this.tableHeight);
        });
        this.expandRow = (/**
         * @param {?} index
         * @param {?} row
         * @return {?}
         */
        function (index, row) {
            if (Object.keys(_this.crudOpertaionForm.controls).length) {
                /** @type {?} */
                var dataDef = tslib_1.__spread(_this.dataSource.data);
                dataDef.splice(0, 1);
                _this.dataSource.data = tslib_1.__spread(dataDef);
            }
            _this.isEditForm = true;
            _this.selectedRowIndex = _this.dataSource.filteredData.indexOf(row);
            _this.expandedElement = _this.expandedElement === row ? null : row;
            _this.crudOpertaionForm = _this.fb.group({});
            if (!(_this.expandedElement === null)) {
                _this.crudOpertaionForm.addControl(_this.uniqueIdentifier, new FormControl(row[_this.uniqueIdentifier]));
                _this.editableFields.forEach((/**
                 * @param {?} col
                 * @return {?}
                 */
                function (col) {
                    if (col && col.name.toLowerCase() !== 'action' && col.visible != false) {
                        if (col && col.name.toLowerCase() === _this.uniqueIdentifier.toLowerCase()) {
                            _this.expandedElement[col.valueProperty] = 0;
                            _this.crudOpertaionForm.addControl(col.name, new FormControl(_this.expandedElement[col.name], (col.required && col.required == true) ? Validators.required : null));
                        }
                        else {
                            _this.expandedElement[col.name] = _this.expandedElement[col.name];
                            if (col.fieldType == _this.fieldsType.dropdown) {
                                _this.expandedElement[((/** @type {?} */ (col))).viewValue] = _this.expandedElement[((/** @type {?} */ (col))).viewValue];
                            }
                            _this.crudOpertaionForm.addControl(col.name, new FormControl(_this.expandedElement[col.name], (col.required && col.required == true) ? Validators.required : null));
                        }
                    }
                }));
                _this.tableHeight = _this.crudHelper.calculateFormHeight(true, _this.tableHeight);
            }
            _this.registerFormValueChange(_this.crudOpertaionForm);
            // Edit Event dispatcher
            /** @type {?} */
            var objDataToEmit = {
                action: EAction.EDIT,
                columns: _this.editableColumns,
                data: _this.expandedElement,
                error: { isError: false, msg: "" },
                form: _this.crudOpertaionForm,
                control: _this.editableColumns.get(0)
            };
            _this.formControlUpdater.emit(objDataToEmit);
        });
        this.bindOptions = (/**
         * @return {?}
         */
        function () {
            _this.displayedColumns = _this.columns;
            //this.editableFields = this.editableColumns;
            _this.editableFields = _this.fieldOptions;
            _this.crudOpertaionForm = _this.fb.group({});
            if (_this.sourceRequest) {
                _this.getData();
            }
            else {
                _this.dataSource.data = tslib_1.__spread(_this.data);
                _this.paginationOptions = _this.pageSizeOptions; // page size options
                _this.dataSource.paginator = _this.paginator; // pagination
                _this.loaded = true;
                _this.tableHeight = _this.crudHelper.calculateTableHeight(_this.dataSource.data);
                _this.onChangeRegister(_this.dataSource.data);
            }
            if (_this.displayedColumns.length === 0) {
                //// future Implementation
            }
            if (_this.editableFields.count() === 0) {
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
                _this.tableHeight = _this.crudHelper.calculateTableHeight(_this.dataSource.data);
            }));
        });
        this.onBlur = (/**
         * @param {?} data
         * @return {?}
         */
        function (data) { });
        /** @type {?} */
        var url = '';
        /** @type {?} */
        var server = '';
        server = this.config.getServer(ServiceRequest.RESOURCESERVER, this.config.configservice);
        url = server + '/' + baseGridStatePath.replace('{gridid}', 'codelookuptextnew');
        this.gridStateRequest.url = url;
        url = '';
        server = this.config.getServer(ServiceRequest.RESOURCESERVER, this.config.configservice);
        url = server + '/' + baseResourcePath.replace('{pageid}', '9112');
        this.resourceRequest.url = url;
    }
    Object.defineProperty(AssureCrudTableComponent.prototype, "state", {
        get: /**
         * @return {?}
         */
        function () {
            return this.distributionValue;
        },
        set: /**
         * @param {?} value
         * @return {?}
         */
        function (value) {
            this.distributionValue = value;
            this.stateChange.emit(value);
        },
        enumerable: true,
        configurable: true
    });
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
        this.globalResource = this.config.configservice.Resource;
        this.saveIconName = this.createRequest ? 'save' : 'done';
    };
    /**
     * @return {?}
     */
    AssureCrudTableComponent.prototype.ngAfterViewInit = /**
     * @return {?}
     */
    function () {
        this.dataSource.paginator = this.paginator;
        this.dataSource.sort = this.sort;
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
        var monthNames = ["January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"];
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
            this.data.splice(index, 1);
            this.dataSource.data = this.data;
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
    /**
     * @param {?} val
     * @return {?}
     */
    AssureCrudTableComponent.prototype.writeValue = /**
     * @param {?} val
     * @return {?}
     */
    function (val) {
        this.displayedColumns = this.columns;
        this.editableFields = this.editableColumns;
        this.crudOpertaionForm = this.fb.group({});
        if (this.sourceRequest) {
            this.getData();
        }
        else {
            this.data = val;
            this.dataSource.data = tslib_1.__spread(this.data);
            this.paginationOptions = this.pageSizeOptions; // page size options
            this.loaded = true;
            this.tableHeight = this.crudHelper.calculateTableHeight(this.dataSource.data);
        }
        this.fieldOptions = this.editableColumns.map((/**
         * @param {?} obj
         * @return {?}
         */
        function (obj) { return (tslib_1.__assign({}, obj)); }));
    };
    /**
     * @param {?} fn
     * @return {?}
     */
    AssureCrudTableComponent.prototype.registerOnChange = /**
     * @param {?} fn
     * @return {?}
     */
    function (fn) {
        this.onChangeRegister = fn;
    };
    /**
     * @param {?} fn
     * @return {?}
     */
    AssureCrudTableComponent.prototype.registerOnTouched = /**
     * @param {?} fn
     * @return {?}
     */
    function (fn) { };
    /**
     * @param {?} e
     * @param {?} value
     * @return {?}
     */
    AssureCrudTableComponent.prototype.onChange = /**
     * @param {?} e
     * @param {?} value
     * @return {?}
     */
    function (e, value) { };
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
    /**
     * @param {?} formGroup
     * @return {?}
     */
    AssureCrudTableComponent.prototype.registerFormValueChange = /**
     * @param {?} formGroup
     * @return {?}
     */
    function (formGroup) {
        var _this = this;
        if (!this.createRequest) {
            formGroup.valueChanges.subscribe((/**
             * @return {?}
             */
            function () {
                /** @type {?} */
                var objDataToEmit = {
                    action: EAction.FORMDIRTY,
                    columns: _this.editableColumns,
                    data: _this.crudOpertaionForm.getRawValue(),
                    error: { isError: false, msg: "" },
                    form: _this.crudOpertaionForm,
                    control: _this.editableColumns.get(0)
                };
                _this.formControlUpdater.emit(objDataToEmit);
            }));
        }
    };
    AssureCrudTableComponent.decorators = [
        { type: Component, args: [{
                    selector: 'dxc-claims-crud-table',
                    template: "<mat-form-field *ngIf=\"isSearchable\" class=\"col-md-12\">\r\n  <input matInput #search (keyup)=\"applyFilter($event.target.value)\" placeholder=\"Search here....\">\r\n</mat-form-field>\r\n\r\n<!--  Add row -->\r\n\r\n<!-- Table -->\r\n<div class=\"crud-scroll\" [style.max-height]=\"tableHeight\">\r\n<table mat-table [dataSource]=\"dataSource\"  class=\"mat-elevation-z8\" multiTemplateDataRows>\r\n  <ng-container matColumnDef=\"{{column}}\" *ngFor=\"let column of columns;  let i = index; let last = last;\">\r\n    <th tabindex=\"0\" mat-header-cell *matHeaderCellDef > \r\n      <p *ngIf=\"(column && column.toLowerCase() !=='action')\">{{resource[column]}}</p>\r\n      <div id=\"addRowDv\" class=\"example-flex-container display-flex-d float-right\" *ngIf=\"isAddRequired && last\">\r\n        <div class=\"example-button-container button-margin\">\r\n          <dxc-claims-button iconname=\"add\" [title]=\"globalResource.add\" (onclick)=\"addRow()\">\r\n          </dxc-claims-button>\r\n        </div>\r\n        <div class=\"example-button-container\">\r\n          <dxc-claims-button iconname=\"restore\" [title]=\"globalResource.tltrefresh\" (onclick)=\"reload()\">\r\n          </dxc-claims-button>\r\n        </div>\r\n      </div>\r\n    </th>\r\n    <td tabindex=\"0\" mat-cell *matCellDef=\"let element; let j = index\" class=\"cell-position cell-focus\">\r\n      <p *ngIf=\"(column && column.toLowerCase() !=='action')\">{{element[column]}} {{j}}</p>\r\n      <div class=\"example-button-row float-right cell-position\">\r\n        <div class=\"example-flex-container display-flex-d\" *ngIf=\"last\">\r\n          <div class=\"example-button-container button-margin\" *ngIf=\"isEditRequired && element[uniqueIdentifier] != '' && !isEditForm\">\r\n            <dxc-claims-button iconname=\"create\" (onclick)=\"expandRow(j, element)\"></dxc-claims-button>\r\n          </div>\r\n          <div class=\"example-button-container\" *ngIf=\"isDeleteRequired && element[uniqueIdentifier] != '' && !isEditForm\">\r\n            <dxc-claims-button iconname=\"delete\" [title]=\"globalResource.deleteTitle\"\r\n              (onclick)=\"deleteRow(element)\"></dxc-claims-button>\r\n          </div>\r\n        </div>\r\n      </div>\r\n\r\n    </td>\r\n\r\n  </ng-container>\r\n\r\n  <ng-container matColumnDef=\"expandedDetail\" *ngIf=\"editableColumns.count() !== 0\">\r\n    <td mat-cell *matCellDef=\"let element\" [attr.colspan]=\"displayedColumns.length\">\r\n      <div class=\"example-element-detail\" *ngIf=\"element == expandedElement\"\r\n        [@detailExpand]=\"element == expandedElement ? 'expanded' : 'collapsed'\">\r\n        <form [formGroup]=\"crudOpertaionForm\" (ngSubmit)=\"rowsave(element)\" class=\"form-width form-height crud-scroll\">\r\n          <div class=\"group-button\">\r\n            <div>\r\n              <dxc-claims-button iconname=\"{{this.saveIconName}}\" [title]=\"this.saveIconName ? globalResource.save : globalResource.okayButtonText\" (onclick)=\"rowsave(element)\" class=\"save-icon-align\">\r\n              </dxc-claims-button>\r\n            </div>\r\n            <a href=\"javascript:void(0);\" [matTooltip]=\"globalResource.close\" class=\"tpa-closeicon-border icon-dxc icon-dxc-border icon-primary float-left ml-4\"\r\n              (click)=\"closeExpandRow(element)\" >\r\n              <span class=\"closeIcon ng-star-inserted\"><svg height=\"24\" viewBox=\"0 0 24 24\" width=\"24\"\r\n                  xmlns=\"http://www.w3.org/2000/svg\">\r\n                  <path\r\n                    d=\"M19 6.41L17.59 5 12 10.59 6.41 5 5 6.41 10.59 12 5 17.59 6.41 19 12 13.41 17.59 19 19 17.59 13.41 12z\">\r\n                  </path>\r\n                  <path d=\"M0 0h24v24H0z\" fill=\"none\"></path>\r\n                </svg></span>\r\n            </a>\r\n          </div>\r\n          <div class=\"row col-md-12\">\r\n            <ng-container *ngFor=\"let editField of editableFields\">\r\n              <ng-container [ngSwitch]=\"editField.fieldType\" *ngIf=\"editField.visible == true\">\r\n                <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.textInput\">\r\n                  <dxc-claims-label [text]=\"resource[editField.label]\"></dxc-claims-label>\r\n                  <div>\r\n                    <dxc-claims-textinput formControlName=\"{{editField.name}}\" [attr.aria-disabled]=\"editField.disabled\" multiline=\"{{editField.multiline}}\" size=\"fillParent\" [className]=\"crudOpertaionForm.get(editField.name).errors?.required ? 'classinavlid' : 'classvalid'\">\r\n                    </dxc-claims-textinput>\r\n                    <show-errors [control]=\"crudOpertaionForm.controls[editField.name]\"></show-errors>\r\n                  </div>\r\n                </div>\r\n                <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.dropdown\">\r\n                  <dxc-claims-label [text]=\"resource[editField.label]\"></dxc-claims-label>\r\n                  <div>\r\n                    <dxc-claims-dropdown sizes=\"fitContent\" margin=\"small\" [attr.aria-disabled]=\"editField.disabled\" [options]=\"editField.options\" [formControlName]=\"editField.name\" [className]=\"crudOpertaionForm.get(editField.name).errors?.required ? 'classinavlid' : 'classvalid'\">\r\n                    </dxc-claims-dropdown>\r\n                    <show-errors [control]=\"crudOpertaionForm.controls[editField.name]\"></show-errors>\r\n                  </div>\r\n                </div>\r\n                <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.dxcDate\">\r\n                  <dxc-claims-label [text]=\"resource[editField.label]\"></dxc-claims-label>\r\n                  <div>\r\n                    <dxc-date formControlName=\"{{editField.name}}\" iconSrc=\"editField.iconSrc\" value=\"\" format=\"{{editField.format}}\" [attr.aria-disabled]=\"editField.disabled\" size=\"fillParent\" [className]=\"crudOpertaionForm.get(editField.name).errors?.required ? 'classinavlid' : 'classvalid'\">\r\n                    </dxc-date>\r\n                    <show-errors [control]=\"crudOpertaionForm.controls[editField.name]\"></show-errors>\r\n                  </div>\r\n                </div>\r\n                <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.checkbox\">\r\n                  <dxc-claims-label [text]=\"resource[editField.label]\"></dxc-claims-label>\r\n                  <div>\r\n                    <dxc-claims-checkbox [disabled]=\"editField.disabled\" [checked]=\"editField.checked\" labelPosition=\"after\" formControlName=\"{{editField.name}}\"></dxc-claims-checkbox>\r\n                    <show-errors [control]=\"crudOpertaionForm.controls[editField.name]\"></show-errors>\r\n                  </div>\r\n                </div>\r\n                <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.codeLookup\">\r\n                  <dxc-claims-label [text]=\"resource[editField.label]\"></dxc-claims-label>\r\n                  <div>\r\n                    <dxc-claims-code-lookup [mode]=\"lookupMode.GRID\" [removeiconarialabel]=\"resource[editField.label]\" \r\n                      [label]=\"resource[editField.label]\" [gridmode]=\"GridModeValues.MODAl\" [lookuptype]=\"lookupType.SINGLE\" \r\n                      [sourcerequest]=\"editField.codeRequest\" [resourcerequest]=\"resourceRequest\" [gridstaterequest]=\"gridStateRequest\" \r\n                      formControlName=\"{{editField.name}}\"></dxc-claims-code-lookup>\r\n                    <show-errors [control]=\"crudOpertaionForm.controls[editField.name]\"></show-errors>\r\n                  </div>\r\n                </div>\r\n              </ng-container>\r\n              <!-- <div class=\"col-md-4\">\r\n\t\t\t          <span *ngIf=\"this.requiredField.includes(editField)\" class=\"mandatory-Field\">*</span>\r\n                <dxc-claims-label [text]=\"resource[editField]\"></dxc-claims-label>\r\n                <dxc-claims-textinput formControlName=\"{{editField}}\" aria-disabled=\"true\" size=\"fillParent\"\r\n                  [className]=\"crudOpertaionForm.get(editField).errors?.required ? 'classinavlid' : 'classvalid'\">\r\n                </dxc-claims-textinput>\r\n                <show-errors [control]=\"crudOpertaionForm.controls[editField]\"></show-errors>\r\n              </div> -->\r\n            </ng-container>\r\n          </div>\r\n\r\n\r\n        </form>\r\n      </div>\r\n    </td>\r\n  </ng-container>\r\n\r\n  <!--  Columns -->\r\n  <!-- <ng-container *ngFor=\"let column of columns; let i = index\" matColumnDef=\"{{column}}\">\r\n\r\n    <td mat-cell *matCellDef=\"let data; let j = index\" (click)=\"openEdit(data, j)\">\r\n\r\n      <p *ngIf=\"j!==k\">{{data[column]}}</p>\r\n\r\n      <mat-icon *ngIf=\"(column && column.toLowerCase()==='actions' && j!==k )\" matTooltip=\"Delete row\"\r\n        class=\"material-icons\" color=\"primary\" (click)=\"openDialog(data)\">delete</mat-icon>\r\n      <mat-icon id='edit{{j}}' *ngIf=\"(column && column.toLowerCase()==='actions' && j!==k )\" matTooltip=\"Edit row\"\r\n        class=\"material-icons\" color=\"primary\" (click)=\"openEdit(data, j)\">editors</mat-icon>\r\n\r\n      <mat-icon *ngIf=\"(column && column.toLowerCase()==='actions' && j===k )\" matTooltip=\"Update row\"\r\n        class=\"material-icons\" color=\"primary\" (click)=\"doneEdit(data)\">done</mat-icon>\r\n      <mat-icon *ngIf=\"(column && column.toLowerCase()==='actions' && j===k )\" matTooltip=\"Cancel\"\r\n        class=\"material-icons\" color=\"primary\" (click)=\"closeEdit(data)\">clear</mat-icon>\r\n    </td>\r\n\r\n  </ng-container> -->\r\n\r\n\r\n  <tr mat-header-row *matHeaderRowDef=\"displayedColumns;sticky:true\"></tr>\r\n  <tr mat-row *matRowDef=\"let element; columns: displayedColumns;\" class=\"container example-element-row\"\r\n    [class.example-expanded-row]=\"expandedElement === element\">\r\n  </tr>\r\n  <tr mat-row *matRowDef=\"let row; columns: ['expandedDetail']\" class=\"example-detail-row\"></tr>\r\n\r\n  <!-- <tr mat-header-row *matHeaderRowDef=\"displayedColumns\"></tr>\r\n  <tr mat-row *matRowDef=\"let row; columns: displayedColumns;\" [ngClass]=\"{'highlight': selectedRowIndex == row.id}\">\r\n\r\n  </tr> -->\r\n\r\n</table>\r\n</div>\r\n<mat-paginator [pageSizeOptions]=\"paginationOptions\" showFirstLastButtons *ngIf=\"allowpagination && loaded\">\r\n</mat-paginator>\r\n<!-- <mat-paginator [pageSizeOptions]=\"[5, 10, 25, 100]\"></mat-paginator> -->\r\n",
                    providers: [CrudTableService, {
                            provide: NG_VALUE_ACCESSOR,
                            useExisting: forwardRef((/**
                             * @return {?}
                             */
                            function () { return AssureCrudTableComponent; })),
                            multi: true
                        }],
                    animations: [
                        trigger('detailExpand', [
                            state('collapsed', style({ height: '0px', minHeight: '0' })),
                            state('expanded', style({ height: '*' })),
                            transition('expanded <=> collapsed', animate('225ms cubic-bezier(0.4, 0.0, 0.2, 1)')),
                        ]),
                    ],
                    styles: ["table{height:50%;width:100%}.material-icons{cursor:pointer}.highlight{background:#f5f5f5}tr.example-detail-row{height:0}tr.example-element-row:not(.example-expanded-row):hover{background:#f5f5f5}tr.example-element-row:not(.example-expanded-row):active{background:#efefef}.example-element-row td{border-bottom-width:0}.example-element-detail{overflow:hidden;display:-webkit-box;display:flex}.example-element-diagram{min-width:80px;border:2px solid #000;padding:8px;font-weight:lighter;margin:8px 0;height:104px}.example-element-symbol{font-weight:700;font-size:40px;line-height:normal}.example-element-description{padding:16px}.example-element-description-attribution{opacity:.5}button{margin:2px}.container{position:relative;width:300px}td{position:relative!important}.container>img{border:1px solid red}.container>td>div{display:block;visibility:hidden;top:0;position:absolute;text-align:center;background:#ffffff26}.cell-focus:focus>div,.container:focus-within>td>div,.container:hover>td>div{visibility:visible}.table-icons{margin-top:-8%}.row-create{float:right;right:1%;position:absolute}.expand-row-class{display:-webkit-box;display:flex;position:absolute;right:4%;float:right}.display-flex-d{display:-webkit-box;display:flex}.button-margin{margin-right:20%}.cell-position{position:relative!important}.form-width{width:100%}.form-height{max-height:290px}.group-button{display:-webkit-inline-box;display:inline-flex;float:right;width:10%}.close-icon{position:absolute;right:0;top:0}.mandatory-Field{color:red;float:left}.save-icon-align{margin-right:-1px}.crud-scroll{overflow:auto;box-shadow:0 5px 5px -3px rgba(0,0,0,.2),0 8px 10px 1px rgba(0,0,0,.14),0 3px 14px 2px rgba(0,0,0,.12)}::-webkit-scrollbar{width:5px;height:5px}.crud-scroll .mat-cell:focus,.crud-scroll .mat-header-cell:focus,.crud-scroll .mat-row:focus{outline:solid 2px;outline-color:#499fea!important}td.mat-cell:last-of-type,td.mat-footer-cell:last-of-type,th.mat-header-cell:last-of-type{padding-right:2%}"]
                }] }
    ];
    /** @nocollapse */
    AssureCrudTableComponent.ctorParameters = function () { return [
        { type: FormBuilder },
        { type: MatDialog },
        { type: CrudTableService },
        { type: MessageService },
        { type: ConfirmationDialogService },
        { type: ConfigurationsetupService },
        { type: CrudGridHelper }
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
        customColumnRenderer: [{ type: Output }],
        formControlUpdater: [{ type: Output }],
        stateChange: [{ type: Output }],
        state: [{ type: Input }],
        paginator: [{ type: ViewChild, args: [MatPaginator, { static: false },] }],
        sort: [{ type: ViewChild, args: [MatSort, { static: false },] }]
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
    AssureCrudTableComponent.prototype.customColumnRenderer;
    /** @type {?} */
    AssureCrudTableComponent.prototype.formControlUpdater;
    /** @type {?} */
    AssureCrudTableComponent.prototype.stateChange;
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
    AssureCrudTableComponent.prototype.fieldsType;
    /** @type {?} */
    AssureCrudTableComponent.prototype.globalResource;
    /** @type {?} */
    AssureCrudTableComponent.prototype.isUnSavedData;
    /** @type {?} */
    AssureCrudTableComponent.prototype.gridStateRequest;
    /** @type {?} */
    AssureCrudTableComponent.prototype.resourceRequest;
    /** @type {?} */
    AssureCrudTableComponent.prototype.lookupMode;
    /** @type {?} */
    AssureCrudTableComponent.prototype.GridModeValues;
    /** @type {?} */
    AssureCrudTableComponent.prototype.lookupType;
    /** @type {?} */
    AssureCrudTableComponent.prototype.distributionValue;
    /** @type {?} */
    AssureCrudTableComponent.prototype.isEditForm;
    /** @type {?} */
    AssureCrudTableComponent.prototype.objDataToEmit;
    /** @type {?} */
    AssureCrudTableComponent.prototype.fieldOptions;
    /** @type {?} */
    AssureCrudTableComponent.prototype.tableHeight;
    /** @type {?} */
    AssureCrudTableComponent.prototype.saveIconName;
    /** @type {?} */
    AssureCrudTableComponent.prototype.reload;
    /** @type {?} */
    AssureCrudTableComponent.prototype.setDataSourceAttributes;
    /** @type {?} */
    AssureCrudTableComponent.prototype.onChangeRegister;
    /** @type {?} */
    AssureCrudTableComponent.prototype.addRow;
    /** @type {?} */
    AssureCrudTableComponent.prototype.deleteRow;
    /**
     * @type {?}
     * @private
     */
    AssureCrudTableComponent.prototype.removeRowFromDataSource;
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
    /** @type {?} */
    AssureCrudTableComponent.prototype.onBlur;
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
    /**
     * @type {?}
     * @private
     */
    AssureCrudTableComponent.prototype.crudHelper;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiY3J1ZC10YWJsZS5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL2NydWQtdGFibGUvY3J1ZC10YWJsZS5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7O0FBQUEsT0FBTyxFQUFFLHlCQUF5QixFQUFFLE1BQU0sc0RBQXNELENBQUM7QUFDakcsT0FBTyxFQUFFLHlCQUF5QixFQUFFLE1BQU0scURBQXFELENBQUM7QUFDaEcsT0FBTyxFQUFhLFdBQVcsRUFBRSxXQUFXLEVBQUUsVUFBVSxFQUF3QixpQkFBaUIsRUFBRSxNQUFNLGdCQUFnQixDQUFDO0FBQzFILE9BQU8sRUFBRSxjQUFjLEVBQUUsTUFBTSwwQ0FBMEMsQ0FBQztBQUMxRSxPQUFPLEVBQVksV0FBVyxFQUE4QyxPQUFPLEVBQUUsT0FBTyxFQUFzRSxNQUFNLDRDQUE0QyxDQUFDO0FBQ3JOLE9BQU8sRUFBRSxTQUFTLEVBQVUsS0FBSyxFQUFFLE1BQU0sRUFBRSxZQUFZLEVBQUUsU0FBUyxFQUFjLFVBQVUsRUFBaUIsTUFBTSxlQUFlLENBQUM7QUFDakksT0FBTyxFQUFFLFlBQVksRUFBRSxrQkFBa0IsRUFBRSxTQUFTLEVBQW1CLE9BQU8sRUFBRSxNQUFNLG1CQUFtQixDQUFDO0FBQzFHLE9BQU8sRUFBRSxPQUFPLEVBQUUsS0FBSyxFQUFFLEtBQUssRUFBRSxVQUFVLEVBQUUsT0FBTyxFQUFFLE1BQU0scUJBQXFCLENBQUM7QUFDakYsT0FBTyxFQUFFLGdCQUFnQixFQUFFLE1BQU0sOENBQThDLENBQUM7QUFDaEYsT0FBTyxFQUFFLElBQUksRUFBRSxNQUFNLFdBQVcsQ0FBQztBQUNqQyxPQUFPLEVBQWlCLGNBQWMsRUFBRSxpQkFBaUIsRUFBRSxnQkFBZ0IsRUFBRSxNQUFNLG1DQUFtQyxDQUFDO0FBQ3ZILE9BQU8sRUFBRSxVQUFVLEVBQUUsTUFBTSxzQkFBc0IsQ0FBQztBQUNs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SUFFckQscURBQW9DOztJQUNwQyxvREFBa0M7O0lBQ2xDLGtEQUFxRDs7SUFDckQsOENBQWdCOztJQUNoQixxREFBdUI7O0lBQ3ZCLHFDQUFVOztJQUNWLDJDQUFhOztJQUNiLGdEQUFzQjs7SUFDdEIsb0RBQThCOztJQUM5QixvREFBeUI7O0lBQ3pCLDJDQUFnQjs7SUFDaEIsNkNBQW1COztJQUNuQixtREFBdUI7O0lBQ3ZCLDBDQUFlOztJQUNmLDhDQUEwQzs7SUFDMUMsOENBQXlCOztJQUN6QixrREFBMEM7O0lBQzFDLGlEQUFzQjs7SUFDdEIsb0RBQThDOztJQUM5QyxtREFBNEM7O0lBQzVDLDhDQUFrQjs7SUFDbEIsa0RBQTBCOztJQUMxQiw4Q0FBeUI7O0lBQ3pCLHFEQUF3RTs7SUFDeEUsOENBQW1COztJQUNuQixpREFBc0M7O0lBQ3RDLGdEQUFtRDs7SUFDbkQsK0NBQW1COztJQUNuQixnREFBb0I7O0lBZ0NwQiwwQ0FFQzs7SUFPRCwyREFFQzs7SUFpR0Qsb0RBQStCOztJQUUvQiwwQ0FvREM7O0lBRUQsNkNBOEJDOzs7OztJQUVELDJEQUtDOztJQUlELDJDQW9GQzs7SUFPRCxrREFtQkM7O0lBRUQsNkNBMENDOztJQUVELCtDQXVCQzs7SUFFRCwyQ0FLQzs7SUFFRCwwQ0FBc0I7Ozs7O0lBdmFWLHNDQUF1Qjs7SUFBRSwwQ0FBd0I7Ozs7O0lBQzNELDBDQUFnQzs7Ozs7SUFBRSxrREFBc0M7Ozs7O0lBQ3hFLDZEQUE0RDs7Ozs7SUFDNUQsMENBQXlDOzs7OztJQUFFLDhDQUFrQyIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IENvbmZpcm1hdGlvbkRpYWxvZ1NlcnZpY2UgfSBmcm9tICcuLy4uL2NvbmZpcm1hdGlvbi1kaWFsb2cvY29uZmlybWF0aW9uLWRpYWxvZy5zZXJ2aWNlJztcclxuaW1wb3J0IHsgQ29uZmlndXJhdGlvbnNldHVwU2VydmljZSB9IGZyb20gJy4vLi4vLi4vc2VydmljZXMvc3RhcnR1cC9jb25maWd1cmF0aW9uc2V0dXAuc2VydmljZSc7XHJcbmltcG9ydCB7IEZvcm1Hcm91cCwgRm9ybUNvbnRyb2wsIEZvcm1CdWlsZGVyLCBWYWxpZGF0b3JzLCBDb250cm9sVmFsdWVBY2Nlc3NvciwgTkdfVkFMVUVfQUNDRVNTT1IgfSBmcm9tICdAYW5ndWxhci9mb3Jtcyc7XHJcbmltcG9ydCB7IE1lc3NhZ2VTZXJ2aWNlIH0gZnJvbSAnLi8uLi8uLi9zZXJ2aWNlcy90b2FzdGVyL21lc3NhZ2Uuc2VydmljZSc7XHJcbmltcG9ydCB7IElSZXF1ZXN0LCBFRmllbGRzVHlwZSwgSUZpZWxkc0Jhc2VQcm9wZXJ0aWVzLCBJRHJvcGRvd25Qcm9wZXJ0aWVzLCBFTWV0aG9kLCBFQWN0aW9uLCBJQ2hlY2tib3hQcm9wZXJ0aWVzLCBJRm9ybVVwZGF0ZUV2ZW50Rm9ybWF0LCBJQ29kZUxvb2t1cFByb3BlcnRpZXMgfSBmcm9tICcuLy4uLy4uL21vZGVscy9zdGFydHVwL2NvbmZpZ3VyYXRpb24ubW9kZWwnO1xyXG5pbXBvcnQgeyBDb21wb25lbnQsIE9uSW5pdCwgSW5wdXQsIE91dHB1dCwgRXZlbnRFbWl0dGVyLCBWaWV3Q2hpbGQsIEVsZW1lbnRSZWYsIGZvcndhcmRSZWYsIEFmdGVyVmlld0luaXQgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgTWF0UGFnaW5hdG9yLCBNYXRUYWJsZURhdGFTb3VyY2UsIE1hdERpYWxvZywgTUFUX0RJQUxPR19EQVRBLCBNYXRTb3J0IH0gZnJvbSAnQGFuZ3VsYXIvbWF0ZXJpYWwnO1xyXG5pbXBvcnQgeyBhbmltYXRlLCBzdGF0ZSwgc3R5bGUsIHRyYW5zaXRpb24sIHRyaWdnZXIgfSBmcm9tICdAYW5ndWxhci9hbmltYXRpb25zJztcclxuaW1wb3J0IHsgQ3J1ZFRhYmxlU2VydmljZSB9IGZyb20gJy4uLy4uL3NlcnZpY2VzL2NydWQtdGFibGUvY3J1ZC10YWJsZS5zZXJ2aWNlJztcclxuaW1wb3J0IHsgTGlzdCB9IGZyb20gJ2ltbXV0YWJsZSc7XHJcbmltcG9ydCB7IGJhc2VDb2Rlc1BhdGgsIFNlcnZpY2VSZXF1ZXN0LCBiYXNlR3JpZFN0YXRlUGF0aCwgYmFzZVJlc291cmNlUGF0aCB9IGZyb20gJy4vLi4vLi4vc2VydmljZS1yZXNvdXJjZS5jb25zdGFudCc7XHJcbmltcG9ydCB7IEh0dHBQYXJhbXMgfSBmcm9tICdAYW5ndWxhci9jb21tb24vaHR0cCc7XHJcbmltcG9ydCB7IEVMb29rdXBUeXBlLCBNb2RlLCBHcmlkTW9kZSwgQ29kZSB9IGZyb20gJy4vLi4vLi4vbW9kZWxzL2xvb2t1cC9sb29rdXAnO1xyXG5pbXBvcnQgeyBDcnVkR3JpZEhlbHBlciB9IGZyb20gJy4vLi4vLi4vaGVscGVycy9jcnVkLWdyaWQvY3J1ZC1ncmlkLWhlbHBlcic7XHJcblxyXG5jb25zdCBSZXNvdXJjZVJlcXVlc3Q6IElSZXF1ZXN0ID0ge1xyXG4gIHVybDogJycsXHJcbiAgbWV0aG9kdHlwZTogRU1ldGhvZC5HRVRcclxufTtcclxuXHJcbmNvbnN0IEdyaWRTdGF0ZVJlcXVlc3Q6IElSZXF1ZXN0ID0ge1xyXG4gIHVybDogJycsXHJcbiAgbWV0aG9kdHlwZTogRU1ldGhvZC5HRVQsXHJcbiAgcGFyYW1zOiBuZXcgSHR0cFBhcmFtcygpLnNldCgnZ3JpZElkJywgJ2NvZGVsb29rdXB0ZXh0MScpLnNldCgnc3RhcnQnLCAnMCcpXHJcbn07XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogJ2R4Yy1jbGFpbXMtY3J1ZC10YWJsZScsXHJcbiAgdGVtcGxhdGVVcmw6ICcuL2NydWQtdGFibGUuY29tcG9uZW50Lmh0bWwnLFxyXG4gIHN0eWxlVXJsczogWycuL2NydWQtdGFibGUuY29tcG9uZW50LnNjc3MnXSxcclxuICBwcm92aWRlcnM6IFtDcnVkVGFibGVTZXJ2aWNlLCB7XHJcbiAgICBwcm92aWRlOiBOR19WQUxVRV9BQ0NFU1NPUixcclxuICAgIHVzZUV4aXN0aW5nOiBmb3J3YXJkUmVmKCgpID0+IEFzc3VyZUNydWRUYWJsZUNvbXBvbmVudCksXHJcbiAgICBtdWx0aTogdHJ1ZVxyXG4gIH1dLFxyXG4gIGFuaW1hdGlvbnM6IFtcclxuICAgIHRyaWdnZXIoJ2RldGFpbEV4cGFuZCcsIFtcclxuICAgICAgc3RhdGUoJ2NvbGxhcHNlZCcsIHN0eWxlKHsgaGVpZ2h0OiAnMHB4JywgbWluSGVpZ2h0OiAnMCcgfSkpLFxyXG4gICAgICBzdGF0ZSgnZXhwYW5kZWQnLCBzdHlsZSh7IGhlaWdodDogJyonIH0pKSxcclxuICAgICAgdHJhbnNpdGlvbignZXhwYW5kZWQgPD0+IGNvbGxhcHNlZCcsIGFuaW1hdGUoJzIyNW1zIGN1YmljLWJlemllcigwLjQsIDAuMCwgMC4yLCAxKScpKSxcclxuICAgIF0pLFxyXG4gIF0sXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBBc3N1cmVDcnVkVGFibGVDb21wb25lbnQgaW1wbGVtZW50cyBPbkluaXQsIENvbnRyb2xWYWx1ZUFjY2Vzc29yLCBBZnRlclZpZXdJbml0IHtcclxuICBASW5wdXQoKSBkYXRhOiBhbnk7XHJcbiAgQElucHV0KCkgY29sdW1uczogYW55XHJcbiAgQElucHV0KCkgZWRpdGFibGVDb2x1bW5zOiBMaXN0PElGaWVsZHNCYXNlUHJvcGVydGllcz47XHJcbiAgQElucHV0KCkgZGF0ZUNvbHVtbnM6IGFueTtcclxuICBASW5wdXQoKSByZXF1aXJlZEZpZWxkOiBzdHJpbmdbXTtcclxuICBASW5wdXQoKSBhbGxvd3BhZ2luYXRpb24gPSBmYWxzZTtcclxuICBASW5wdXQoKSBwYWdlU2l6ZU9wdGlvbnM6IFtzdHJpbmddO1xyXG4gIEBJbnB1dCgpIG5vdGlmaWNhdGlvbjogYW55O1xyXG4gIEBJbnB1dCgpIHNlYXJjaGFibGU6IGJvb2xlYW47XHJcbiAgQElucHV0KCkgbWF4Q2hhcjogbnVtYmVyO1xyXG4gIEBJbnB1dCgpIHNvdXJjZVJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIEBJbnB1dCgpIGRlbGV0ZVJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIEBJbnB1dCgpIGVkaXRSZXF1ZXN0OiBJUmVxdWVzdDtcclxuICBASW5wdXQoKSBjcmVhdGVSZXF1ZXN0OiBJUmVxdWVzdDtcclxuICBASW5wdXQoKSBhbGxvd3NlcnZlclNpZGVSZXF1ZXN0ID0gZmFsc2U7XHJcbiAgQElucHV0KCkgaXNBZGRSZXF1aXJlZCA9IGZhbHNlO1xyXG4gIEBJbnB1dCgpIGlzRWRpdFJlcXVpcmVkID0gZmFsc2U7XHJcbiAgQElucHV0KCkgaXNEZWxldGVSZXF1aXJlZCA9IGZhbHNlO1xyXG4gIEBJbnB1dCgpIHVuaXF1ZUlkZW50aWZpZXIgPSAnJztcclxuICBASW5wdXQoKSByZXNvdXJjZTogeyBba2V5OiBzdHJpbmddOiBzdHJpbmcgfTtcclxuXHJcbiAgLy9DaGlsZCB0byBQYXJlbnRcclxuICBAT3V0cHV0KCkgYWN0aW9uID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcbiAgQE91dHB1dCgpIGN1c3RvbUNvbHVtblJlbmRlcmVyID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcbiAgQE91dHB1dCgpIGZvcm1Db250cm9sVXBkYXRlciA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG4gIEBPdXRwdXQoKSBzdGF0ZUNoYW5nZSA9IG5ldyBFdmVudEVtaXR0ZXI8Q29kZT4oKTtcclxuICBASW5wdXQoKVxyXG4gIGdldCBzdGF0ZSgpIHtcclxuICAgIHJldHVybiB0aGlzLmRpc3RyaWJ1dGlvblZhbHVlO1xyXG4gIH1cclxuICBzZXQgc3RhdGUodmFsdWUpIHtcclxuICAgIHRoaXMuZGlzdHJpYnV0aW9uVmFsdWUgPSB2YWx1ZTtcclxuICAgIHRoaXMuc3RhdGVDaGFuZ2UuZW1pdCh2YWx1ZSk7XHJcbiAgfVxyXG5cclxuICBAVmlld0NoaWxkKE1hdFBhZ2luYXRvciwgeyBzdGF0aWM6IGZhbHNlIH0pIHBhZ2luYXRvcjogTWF0UGFnaW5hdG9yO1xyXG4gIEBWaWV3Q2hpbGQoTWF0U29ydCwgeyBzdGF0aWM6IGZhbHNlIH0pIHNvcnQ6IE1hdFNvcnQ7XHJcbiAgXHJcbiAgcHVibGljIGNydWRPcGVydGFpb25Gb3JtOiBGb3JtR3JvdXA7XHJcbiAgZGlzcGxheWVkQ29sdW1uczogc3RyaW5nW10gPSBudWxsO1xyXG4gIGVkaXRhYmxlRmllbGRzOiBMaXN0PElGaWVsZHNCYXNlUHJvcGVydGllcz4gPSBMaXN0KCk7XHJcbiAgZGF0ZUZpZWxkcyA9IFtdO1xyXG4gIHBhZ2luYXRpb25PcHRpb25zID0gW107XHJcbiAgazogbnVtYmVyO1xyXG4gIHJvd0RhdGE6IGFueTtcclxuICBpc1NlYXJjaGFibGU6IGJvb2xlYW47XHJcbiAgc2VsZWN0ZWRSb3dJbmRleDogbnVtYmVyID0gLTE7XHJcbiAgbWF4Q2hhcnNJbkNvbHVtbjogbnVtYmVyO1xyXG4gIG1lc3NhZ2U6IHN0cmluZztcclxuICBpc0VuYWJsZWQ6IGJvb2xlYW47XHJcbiAgZXhwYW5kZWRFbGVtZW50ID0gbnVsbDtcclxuICBsb2FkZWQgPSBmYWxzZTtcclxuICBkYXRhU291cmNlID0gbmV3IE1hdFRhYmxlRGF0YVNvdXJjZShudWxsKTtcclxuICBmaWVsZHNUeXBlID0gRUZpZWxkc1R5cGU7XHJcbiAgZ2xvYmFsUmVzb3VyY2U6IHsgW2tleTogc3RyaW5nXTogc3RyaW5nIH07XHJcbiAgaXNVblNhdmVkRGF0YSA9IGZhbHNlO1xyXG4gIGdyaWRTdGF0ZVJlcXVlc3Q6IElSZXF1ZXN0ID0gR3JpZFN0YXRlUmVxdWVzdDtcclxuICByZXNvdXJjZVJlcXVlc3Q6IElSZXF1ZXN0ID0gUmVzb3VyY2VSZXF1ZXN0O1xyXG4gIGxvb2t1cE1vZGUgPSBNb2RlO1xyXG4gIEdyaWRNb2RlVmFsdWVzID0gR3JpZE1vZGU7XHJcbiAgbG9va3VwVHlwZSA9IEVMb29rdXBUeXBlO1xyXG4gIGRpc3RyaWJ1dGlvblZhbHVlOiBDb2RlID0geyBpZDogMCwgZGVzYzogJycsIHNob3J0Q29kZTogJycsIHRhYmxlOiAnJyB9O1xyXG4gIGlzRWRpdEZvcm0gPSBmYWxzZTtcclxuICBvYmpEYXRhVG9FbWl0OiBJRm9ybVVwZGF0ZUV2ZW50Rm9ybWF0O1xyXG4gIGZpZWxkT3B0aW9uczogTGlzdDxJRmllbGRzQmFzZVByb3BlcnRpZXM+ID0gTGlzdCgpO1xyXG4gIHRhYmxlSGVpZ2h0OnN0cmluZztcclxuICBzYXZlSWNvbk5hbWU6c3RyaW5nO1xyXG5cclxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIGZiOiBGb3JtQnVpbGRlciwgcHVibGljIGRpYWxvZzogTWF0RGlhbG9nLFxyXG4gICAgcHJpdmF0ZSBoZWxwZXI6IENydWRUYWJsZVNlcnZpY2UsIHByaXZhdGUgbWVzc2FnZVNlcnZpY2U6IE1lc3NhZ2VTZXJ2aWNlLFxyXG4gICAgcHJpdmF0ZSBjb25maXJtYXRpb25EaWFsb2dTZXJ2aWNlOiBDb25maXJtYXRpb25EaWFsb2dTZXJ2aWNlLFxyXG4gICAgcHJpdmF0ZSBjb25maWc6IENvbmZpZ3VyYXRpb25zZXR1cFNlcnZpY2UsIHByaXZhdGUgY3J1ZEhlbHBlcjogQ3J1ZEdyaWRIZWxwZXIpIHtcclxuXHJcbiAgICBsZXQgdXJsID0gJyc7XHJcbiAgICBsZXQgc2VydmVyID0gJyc7XHJcbiAgICBzZXJ2ZXIgPSB0aGlzLmNvbmZpZy5nZXRTZXJ2ZXIoU2VydmljZVJlcXVlc3QuUkVTT1VSQ0VTRVJWRVIsIHRoaXMuY29uZmlnLmNvbmZpZ3NlcnZpY2UpO1xyXG4gICAgdXJsID0gc2VydmVyICsgJy8nICsgYmFzZUdyaWRTdGF0ZVBhdGgucmVwbGFjZSgne2dyaWRpZH0nLCAnY29kZWxvb2t1cHRleHRuZXcnKTtcclxuICAgIHRoaXMuZ3JpZFN0YXRlUmVxdWVzdC51cmwgPSB1cmw7XHJcblxyXG4gICAgdXJsID0gJyc7XHJcbiAgICBzZXJ2ZXIgPSB0aGlzLmNvbmZpZy5nZXRTZXJ2ZXIoU2VydmljZVJlcXVlc3QuUkVTT1VSQ0VTRVJWRVIsIHRoaXMuY29uZmlnLmNvbmZpZ3NlcnZpY2UpO1xyXG4gICAgdXJsID0gc2VydmVyICsgJy8nICsgYmFzZVJlc291cmNlUGF0aC5yZXBsYWNlKCd7cGFnZWlkfScsICc5MTEyJyk7XHJcbiAgICB0aGlzLnJlc291cmNlUmVxdWVzdC51cmwgPSB1cmw7XHJcbiAgfVxyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICAgIHRoaXMuaXNTZWFyY2hhYmxlID0gdGhpcy5zZWFyY2hhYmxlOyAvLyBzZWFyY2hcclxuICAgIHRoaXMubWF4Q2hhcnNJbkNvbHVtbiA9IHRoaXMubWF4Q2hhcjsgLy8gbWF4aW11bSBjaGFyYXRjdGVycyBpbiBhIGNvbHVtblxyXG4gICAgdGhpcy5kYXRhU291cmNlLmRhdGEgPSBbXTtcclxuICAgIHRoaXMuZ2xvYmFsUmVzb3VyY2UgPSB0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlLlJlc291cmNlO1xyXG4gICAgdGhpcy5zYXZlSWNvbk5hbWUgPSB0aGlzLmNyZWF0ZVJlcXVlc3QgPyAnc2F2ZScgOiAnZG9uZSc7XHJcbiAgfVxyXG5cclxuICBuZ0FmdGVyVmlld0luaXQoKSB7XHJcbiAgICB0aGlzLmRhdGFTb3VyY2UucGFnaW5hdG9yID0gdGhpcy5wYWdpbmF0b3I7XHJcbiAgICB0aGlzLmRhdGFTb3VyY2Uuc29ydCA9IHRoaXMuc29ydDtcclxuICB9XHJcbiAgXHJcbiAgcmVsb2FkID0gKCkgPT4ge1xyXG4gICAgdGhpcy5iaW5kT3B0aW9ucygpO1xyXG4gIH1cclxuXHJcbiAgLy8gU2VhcmNoXHJcbiAgYXBwbHlGaWx0ZXIoZmlsdGVyVmFsdWU6IHN0cmluZykge1xyXG4gICAgdGhpcy5kYXRhU291cmNlLmZpbHRlciA9IGZpbHRlclZhbHVlLnRyaW0oKS50b0xvd2VyQ2FzZSgpO1xyXG4gIH1cclxuXHJcbiAgc2V0RGF0YVNvdXJjZUF0dHJpYnV0ZXMgPSAoKSA9PiB7XHJcbiAgICB0aGlzLmRhdGFTb3VyY2Uuc29ydCA9IHRoaXMuc29ydDtcclxuICB9XHJcblxyXG4gIG9wZW5FZGl0KHJvd0RhdGE6IGFueSwgaTogbnVtYmVyKSB7XHJcbiAgICB0aGlzLmsgPSBpO1xyXG4gICAgdGhpcy5oaWdobGlnaHQocm93RGF0YSk7XHJcbiAgfVxyXG5cclxuICBjbG9zZUVkaXQocm93RGF0YTogYW55KSB7XHJcbiAgICB0aGlzLmsgPSAtMTtcclxuICAgIHRoaXMuc2VsZWN0ZWRSb3dJbmRleCA9IC0xO1xyXG4gIH1cclxuXHJcbiAgZm9ybWF0RGF0ZShkYXRlKSB7XHJcbiAgICB2YXIgbW9udGhOYW1lcyA9IFtcIkphbnVhcnlcIiwgXCJGZWJydWFyeVwiLCBcIk1hcmNoXCIsIFwiQXByaWxcIiwgXCJNYXlcIiwgXCJKdW5lXCIsIFwiSnVseVwiLCBcIkF1Z3VzdFwiLCBcIlNlcHRlbWJlclwiLCBcIk9jdG9iZXJcIiwgXCJOb3ZlbWJlclwiLCBcIkRlY2VtYmVyXCJdO1xyXG4gICAgdmFyIGRheSA9IGRhdGUuZ2V0RGF0ZSgpO1xyXG4gICAgdmFyIG1vbnRoSW5kZXggPSBkYXRlLmdldE1vbnRoKCk7XHJcbiAgICB2YXIgeWVhciA9IGRhdGUuZ2V0RnVsbFllYXIoKTtcclxuICAgIHJldHVybiB5ZWFyICsgJy0nICsgW21vbnRoSW5kZXggKyAxXSArICctJyArIGRheTtcclxuICB9XHJcblxyXG4gIGRvbmVFZGl0KHJvd0RhdGE6IGFueSkge1xyXG4gICAgZm9yIChsZXQgcHJvcCBpbiByb3dEYXRhKSB7XHJcbiAgICAgIGlmIChyb3dEYXRhW3Byb3BdIGluc3RhbmNlb2YgRGF0ZSkge1xyXG4gICAgICAgIHJvd0RhdGFbcHJvcF0gPSB0aGlzLmZvcm1hdERhdGUocm93RGF0YVtwcm9wXSlcclxuICAgICAgfVxyXG4gICAgfVxyXG4gICAgcm93RGF0YVtcIm9wZXJhdGlvblwiXSA9ICd1cGRhdGVkJztcclxuICAgIHRoaXMuYWN0aW9uLmVtaXQocm93RGF0YSk7XHJcbiAgfVxyXG5cclxuICBvcGVuRGlhbG9nKHJvd0RhdGE6IGFueSk6IHZvaWQge1xyXG5cclxuICAgIC8vIGNvbnN0IGRpYWxvZ1JlZiA9IHRoaXMuZGlhbG9nLm9wZW4oRGlhbG9nQ29tcG9uZW50LCB7XHJcbiAgICAvLyAgIHdpZHRoOiByb3dEYXRhID09PSAnYWRkJyA/ICczMDBweCcgOiAnMjUwcHgnLFxyXG4gICAgLy8gICBkYXRhOiByb3dEYXRhID09PSAnYWRkJyA/IHsgJ2NvbHVtbnMnOiB0aGlzLmNvbHVtbnMsICdkYXRlRmllbGRzJzogdGhpcy5kYXRlQ29sdW1ucyB9IDogcm93RGF0YVxyXG4gICAgLy8gfSk7XHJcblxyXG4gICAgLy8gZGlhbG9nUmVmLmFmdGVyQ2xvc2VkKCkuc3Vic2NyaWJlKHJlc3VsdCA9PiB7XHJcblxyXG4gICAgLy8gICBpZiAocmVzdWx0LmRhdGEgJiYgcmVzdWx0LmRhdGEub3BlcmF0aW9uID09PSAnZGVsZXRlZCcpIHsgLy9kb25lRGVsZXRlXHJcblxyXG4gICAgLy8gICAgIHRoaXMuYWN0aW9uLmVtaXQocmVzdWx0LmRhdGEpO1xyXG4gICAgLy8gICAgIHRoaXMucmVtb3ZlRnJvbUFycmF5KHJlc3VsdC5kYXRhKVxyXG5cclxuICAgIC8vICAgICBpZiAodGhpcy5ub3RpZmljYXRpb24gJiYgdGhpcy5ub3RpZmljYXRpb24ubGVuZ3RoID4gMClcclxuICAgIC8vICAgICAgIHRoaXMuVUlfbm90aWZpY2F0aW9ucyh0aGlzLm5vdGlmaWNhdGlvblswXSwgdGhpcy5ub3RpZmljYXRpb25bMV0pO1xyXG4gICAgLy8gICAgIGVsc2VcclxuICAgIC8vICAgICAgIHRoaXMuVUlfbm90aWZpY2F0aW9ucygnJywgJ0RlbGV0ZSBhY3Rpb24gY29tcGxldGVkIScpOy8vIGRlZmF1bHQgZGVsZXRlIG5vdGlmaWNhdGlvblxyXG4gICAgLy8gICB9XHJcblxyXG4gICAgLy8gICBpZiAocmVzdWx0LmRhdGEgJiYgcmVzdWx0LmRhdGEub3BlcmF0aW9uID09PSAnYWRkZWQnKSB7IC8vZG9uZUFkZFxyXG5cclxuICAgIC8vICAgICB0aGlzLmFjdGlvbi5lbWl0KHJlc3VsdC5kYXRhKTtcclxuXHJcbiAgICAvLyAgICAgaWYgKHRoaXMubm90aWZpY2F0aW9uICYmIHRoaXMubm90aWZpY2F0aW9uLmxlbmd0aCA+IDApXHJcbiAgICAvLyAgICAgICB0aGlzLlVJX25vdGlmaWNhdGlvbnModGhpcy5ub3RpZmljYXRpb25bMF0sIHRoaXMubm90aWZpY2F0aW9uWzFdKTtcclxuICAgIC8vICAgICBlbHNlXHJcbiAgICAvLyAgICAgICB0aGlzLlVJX25vdGlmaWNhdGlvbnMoJycsICdBZGQgYWN0aW9uIGNvbXBsZXRlZCEnKTsvLyBkZWZhdWx0IGFkZCBub3RpZmljYXRpb25cclxuICAgIC8vICAgfVxyXG4gICAgLy8gfSk7XHJcbiAgfVxyXG5cclxuICByZW1vdmVGcm9tQXJyYXkoZWxlbWVudFRvQmVEZWxldGVkOiBzdHJpbmcpIHtcclxuICAgIGNvbnN0IGluZGV4OiBudW1iZXIgPSB0aGlzLmRhdGEuaW5kZXhPZihlbGVtZW50VG9CZURlbGV0ZWQpO1xyXG4gICAgaWYgKGluZGV4ICE9PSAtMSkge1xyXG4gICAgICB0aGlzLmRhdGEuc3BsaWNlKGluZGV4LCAxKTtcclxuICAgICAgdGhpcy5kYXRhU291cmNlLmRhdGEgPSB0aGlzLmRhdGE7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICAvLyBIaWdobGlnaHQgcm93IG9uIGVkaXQgY2xpY2tcclxuICBoaWdobGlnaHQocm93KSB7XHJcbiAgICB0aGlzLnNlbGVjdGVkUm93SW5kZXggPSByb3cuaWQ7XHJcbiAgfVxyXG5cclxuICB3cml0ZVZhbHVlKHZhbDogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLmRpc3BsYXllZENvbHVtbnMgPSB0aGlzLmNvbHVtbnM7XHJcbiAgICB0aGlzLmVkaXRhYmxlRmllbGRzID0gdGhpcy5lZGl0YWJsZUNvbHVtbnM7XHJcbiAgICB0aGlzLmNydWRPcGVydGFpb25Gb3JtID0gdGhpcy5mYi5ncm91cCh7fSk7XHJcbiAgICBpZiAodGhpcy5zb3VyY2VSZXF1ZXN0KSB7XHJcbiAgICAgIHRoaXMuZ2V0RGF0YSgpO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy5kYXRhID0gdmFsO1xyXG4gICAgICB0aGlzLmRhdGFTb3VyY2UuZGF0YSA9IFsuLi50aGlzLmRhdGFdO1xyXG4gICAgICB0aGlzLnBhZ2luYXRpb25PcHRpb25zID0gdGhpcy5wYWdlU2l6ZU9wdGlvbnM7IC8vIHBhZ2Ugc2l6ZSBvcHRpb25zXHJcbiAgICAgIHRoaXMubG9hZGVkID0gdHJ1ZTtcclxuICAgICAgdGhpcy50YWJsZUhlaWdodCA9IHRoaXMuY3J1ZEhlbHBlci5jYWxjdWxhdGVUYWJsZUhlaWdodCh0aGlzLmRhdGFTb3VyY2UuZGF0YSk7XHJcbiAgICB9XHJcbiAgICB0aGlzLmZpZWxkT3B0aW9ucyA9IHRoaXMuZWRpdGFibGVDb2x1bW5zLm1hcChvYmogPT4gKHsuLi5vYmp9KSk7XHJcbiAgfVxyXG5cclxuICByZWdpc3Rlck9uQ2hhbmdlKGZuOiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMub25DaGFuZ2VSZWdpc3RlciA9IGZuO1xyXG4gIH1cclxuXHJcbiAgcmVnaXN0ZXJPblRvdWNoZWQoZm46IGFueSk6IHZvaWQgeyB9XHJcblxyXG4gIG9uQ2hhbmdlUmVnaXN0ZXIgPSAodmFsKSA9PiB7IH1cclxuXHJcbiAgYWRkUm93ID0gKCkgPT4ge1xyXG4gICAgaWYgKHRoaXMuaXNBZGRSZXF1aXJlZCkge1xyXG4gICAgICBcclxuICAgICAgdGhpcy5pc0VkaXRGb3JtID0gZmFsc2U7XHJcbiAgICAgIGlmIChPYmplY3Qua2V5cyh0aGlzLmNydWRPcGVydGFpb25Gb3JtLmNvbnRyb2xzKS5sZW5ndGgpIHtcclxuICAgICAgICByZXR1cm47XHJcbiAgICAgIH1cclxuXHJcbiAgICAgIGxldCBjcnVkRm9ybU1vZGVsID0ge307XHJcbiAgICAgIGNydWRGb3JtTW9kZWxbdGhpcy51bmlxdWVJZGVudGlmaWVyXSA9IFwiXCI7XHJcbiAgICAgIHRoaXMuY3J1ZE9wZXJ0YWlvbkZvcm0gPSB0aGlzLmZiLmdyb3VwKHt9KTtcclxuICAgICAgdGhpcy5lZGl0YWJsZUZpZWxkcy5mb3JFYWNoKChjb2wpID0+IHtcclxuICAgICAgICBpZiAoY29sICYmIGNvbC5uYW1lLnRvTG93ZXJDYXNlKCkgIT09ICdhY3Rpb24nICYmIGNvbC52aXNpYmxlICE9IGZhbHNlKSB7XHJcbiAgICAgICAgICBpZiAoY29sICYmIGNvbC5uYW1lLnRvTG93ZXJDYXNlKCkgPT09IHRoaXMudW5pcXVlSWRlbnRpZmllci50b0xvd2VyQ2FzZSgpKSB7XHJcbiAgICAgICAgICAgIGNydWRGb3JtTW9kZWxbY29sLnZhbHVlUHJvcGVydHldID0gMDtcclxuICAgICAgICAgICAgdGhpcy5jcnVkT3BlcnRhaW9uRm9ybS5hZGRDb250cm9sKGNvbC5uYW1lLCBuZXcgRm9ybUNvbnRyb2woMCxcclxuICAgICAgICAgICAgICAoY29sLnJlcXVpcmVkICYmIGNvbC5yZXF1aXJlZCA9PSB0cnVlKSA/IFZhbGlkYXRvcnMucmVxdWlyZWQgOiBudWxsKSk7XHJcbiAgICAgICAgICB9IGVsc2Uge1xyXG4gICAgICAgICAgICBjcnVkRm9ybU1vZGVsW2NvbC5uYW1lXSA9ICcnO1xyXG4gICAgICAgICAgICBpZiAoY29sLmZpZWxkVHlwZSA9PSB0aGlzLmZpZWxkc1R5cGUuZHJvcGRvd24pIHtcclxuXHJcbiAgICAgICAgICAgICAgY3J1ZEZvcm1Nb2RlbFsoY29sIGFzIElEcm9wZG93blByb3BlcnRpZXMpLnZpZXdWYWx1ZV0gPSAnJztcclxuICAgICAgICAgICAgICB0aGlzLmNydWRPcGVydGFpb25Gb3JtLmFkZENvbnRyb2woY29sLm5hbWUsIG5ldyBGb3JtQ29udHJvbCgoY29sIGFzIElEcm9wZG93blByb3BlcnRpZXMpLm9wdGlvbnMubGVuZ3RoIDwgMSA/ICcnIDogIChjb2wgYXMgSURyb3Bkb3duUHJvcGVydGllcykub3B0aW9uc1swXS52YWx1ZSxcclxuICAgICAgICAgICAgICAoY29sLnJlcXVpcmVkICYmIGNvbC5yZXF1aXJlZCA9PSB0cnVlKSA/IFZhbGlkYXRvcnMucmVxdWlyZWQgOiBudWxsKSk7XHJcbiAgICAgICAgICAgICAgXHJcbiAgICAgICAgICAgICAgaWYoKGNvbCBhcyBJRHJvcGRvd25Qcm9wZXJ0aWVzKS5pc0FwcGx5Q2hhbmdlRXZlbnQpe1xyXG4gICAgICAgICAgICAgICAgY29uc3QgY29udHJvbCA9IGNvbCBhcyBJRHJvcGRvd25Qcm9wZXJ0aWVzO1xyXG4gICAgICAgICAgICAgICAgY29uc3QgZm9ybUNvbnRyb2xVcGRhdGVyID0gdGhpcy5mb3JtQ29udHJvbFVwZGF0ZXI7XHJcbiAgICAgICAgICAgICAgICB0aGlzLmNydWRPcGVydGFpb25Gb3JtLmdldChjb2wubmFtZSkudmFsdWVDaGFuZ2VzLnN1YnNjcmliZSgoZGF0YSkgPT4ge1xyXG4gICAgICAgICAgICAgICAgICB0aGlzLm9uQ2hhbmdlUmVnaXN0ZXIodGhpcy5kYXRhU291cmNlLmRhdGEpO1xyXG4gICAgICAgICAgICAgICAgICBmb3JtQ29udHJvbFVwZGF0ZXIuZW1pdCh7YWN0aW9uIDogRUFjdGlvbi5DSEFOR0UsIGNvbHVtbnMgOiB0aGlzLmVkaXRhYmxlQ29sdW1ucywgZGF0YSA6IGRhdGEsIGNvbnRyb2w6IGNvbnRyb2wsIGZvcm0gOiB0aGlzLmNydWRPcGVydGFpb25Gb3JtIH0pO1xyXG4gICAgICAgICAgICAgICAgfSk7XHJcbiAgICAgICAgICAgICAgfVxyXG5cclxuICAgICAgICAgICAgfWVsc2UgaWYoY29sLmZpZWxkVHlwZSA9PSB0aGlzLmZpZWxkc1R5cGUuY2hlY2tib3gpe1xyXG4gICAgICAgICAgICAgIHRoaXMuY3J1ZE9wZXJ0YWlvbkZvcm0uYWRkQ29udHJvbChjb2wubmFtZSwgbmV3IEZvcm1Db250cm9sKChjb2wgYXMgSUNoZWNrYm94UHJvcGVydGllcykuY2hlY2tlZCxcclxuICAgICAgICAgICAgICAoY29sLnJlcXVpcmVkICYmIGNvbC5yZXF1aXJlZCA9PSB0cnVlKSA/IFZhbGlkYXRvcnMucmVxdWlyZWQgOiBudWxsKSk7XHJcbiAgICAgICAgICAgIH1lbHNle1xyXG4gICAgICAgICAgICAgIHRoaXMuY3J1ZE9wZXJ0YWlvbkZvcm0uYWRkQ29udHJvbChjb2wubmFtZSwgbmV3IEZvcm1Db250cm9sKCcnLFxyXG4gICAgICAgICAgICAgIChjb2wucmVxdWlyZWQgJiYgY29sLnJlcXVpcmVkID09IHRydWUpID8gVmFsaWRhdG9ycy5yZXF1aXJlZCA6IG51bGwpKTtcclxuICAgICAgICAgICAgfVxyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuICAgICAgfSk7XHJcbiAgICAgIHRoaXMucmVnaXN0ZXJGb3JtVmFsdWVDaGFuZ2UodGhpcy5jcnVkT3BlcnRhaW9uRm9ybSk7XHJcbiAgICAgIGNvbnN0IGRhdGEgPSB0aGlzLmRhdGFTb3VyY2UuZGF0YTtcclxuICAgICAgZGF0YS51bnNoaWZ0KGNydWRGb3JtTW9kZWwpO1xyXG5cclxuICAgICAgdGhpcy5leHBhbmRlZEVsZW1lbnQgPSBjcnVkRm9ybU1vZGVsO1xyXG4gICAgICB0aGlzLmRhdGFTb3VyY2UuZGF0YSA9IFsuLi5kYXRhXTtcclxuICAgICAgdGhpcy50YWJsZUhlaWdodCA9IHRoaXMuY3J1ZEhlbHBlci5jYWxjdWxhdGVGb3JtSGVpZ2h0KHRydWUsIHRoaXMudGFibGVIZWlnaHQpO1xyXG4gICAgfVxyXG4gIH1cclxuICBcclxuICBkZWxldGVSb3cgPSAocm93KSA9PiB7XHJcbiAgICBpZih0aGlzLmRlbGV0ZVJlcXVlc3Qpe1xyXG4gICAgICBjb25zdCBvcHRpb25zID0ge1xyXG4gICAgICAgIHRpdGxlOiB0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlLlJlc291cmNlLmRlbGV0ZVRpdGxlLFxyXG4gICAgICAgIG1lc3NhZ2U6IHRoaXMuY29uZmlnLmNvbmZpZ3NlcnZpY2UuUmVzb3VyY2UuY29uZmlybURlbGV0ZU1zZyxcclxuICAgICAgICBjYW5jZWxUZXh0OiB0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlLlJlc291cmNlLmNhbmNlbEJ1dHRvblRleHQsXHJcbiAgICAgICAgY29uZmlybVRleHQ6IHRoaXMuY29uZmlnLmNvbmZpZ3NlcnZpY2UuUmVzb3VyY2UuY29uZmlybVRpdGxlXHJcbiAgICAgIH07XHJcbiAgICAgIHRoaXMuY29uZmlybWF0aW9uRGlhbG9nU2VydmljZS5jb25maXJtKG9wdGlvbnMpO1xyXG4gICAgICB0aGlzLmNvbmZpcm1hdGlvbkRpYWxvZ1NlcnZpY2UuY29uZmlybWVkKCkuc3Vic2NyaWJlKGNvbmZpcm1lZCA9PiB7XHJcbiAgICAgICAgaWYgKGNvbmZpcm1lZCkge1xyXG4gICAgICAgICAgdGhpcy5oZWxwZXIuZGVsZXRlRGF0YSh0aGlzLmRlbGV0ZVJlcXVlc3QsIHRoaXMudW5pcXVlSWRlbnRpZmllciwgcm93KS5zdWJzY3JpYmUoKHJlc3BvbnNlKSA9PiB7XHJcbiAgICAgICAgICAgIGlmKHJlc3BvbnNlID09IHRydWUpe1xyXG4gICAgICAgICAgICAgIHRoaXMucmVtb3ZlUm93RnJvbURhdGFTb3VyY2Uocm93KTtcclxuICAgICAgICAgICAgICB0aGlzLmRhdGEgPSBbLi4udGhpcy5kYXRhU291cmNlLmRhdGFdO1xyXG4gICAgICAgICAgICAgIHRoaXMudGFibGVIZWlnaHQgPSB0aGlzLmNydWRIZWxwZXIuY2FsY3VsYXRlVGFibGVIZWlnaHQodGhpcy5kYXRhU291cmNlLmRhdGEpO1xyXG4gICAgICAgICAgICAgIHRoaXMubWVzc2FnZVNlcnZpY2UuU3VjY2Vzcyh0aGlzLnJlc291cmNlLmRlbGV0ZVN1Y2Nlc3MpO1xyXG4gICAgICAgICAgICB9ZWxzZXtcclxuICAgICAgICAgICAgICB0aGlzLm1lc3NhZ2VTZXJ2aWNlLkVycm9yKHJlc3BvbnNlKTtcclxuICAgICAgICAgICAgfVxyXG4gICAgICAgICAgfSk7XHJcbiAgICAgICAgfVxyXG4gICAgICB9KTtcclxuICAgIH1lbHNle1xyXG4gICAgICB0aGlzLnJlbW92ZVJvd0Zyb21EYXRhU291cmNlKHJvdyk7XHJcbiAgICAgIHRoaXMudGFibGVIZWlnaHQgPSB0aGlzLmNydWRIZWxwZXIuY2FsY3VsYXRlVGFibGVIZWlnaHQodGhpcy5kYXRhU291cmNlLmRhdGEpO1xyXG4gICAgICB0aGlzLm9uQ2hhbmdlUmVnaXN0ZXIodGhpcy5kYXRhU291cmNlLmRhdGEpO1xyXG4gICAgICAvLyBBZnRlciBEZWxldGUgRXZlbnQgRW1pdHRlclxyXG4gICAgICB0aGlzLmZvcm1Db250cm9sVXBkYXRlci5lbWl0KHthY3Rpb24gOiBFQWN0aW9uLkRFTEVURSwgY29sdW1ucyA6IHRoaXMuZWRpdGFibGVDb2x1bW5zLCBkYXRhIDogcm93fSk7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIHJlbW92ZVJvd0Zyb21EYXRhU291cmNlID0gKHJvdykgPT4ge1xyXG4gICAgY29uc3QgaW5kZXggPSB0aGlzLmRhdGFTb3VyY2UuZGF0YS5pbmRleE9mKHJvdyk7XHJcbiAgICB0aGlzLmRhdGFTb3VyY2UuZGF0YS5zcGxpY2UoaW5kZXgsIDEpO1xyXG4gICAgY29uc3QgZGF0YSA9IHRoaXMuZGF0YVNvdXJjZS5kYXRhO1xyXG4gICAgdGhpcy5kYXRhU291cmNlLmRhdGEgPSBbLi4uZGF0YV07XHJcbiAgfVxyXG5cclxuICBvbkNoYW5nZShlOkV2ZW50LCB2YWx1ZTphbnkpeyAgfVxyXG5cclxuICByb3dzYXZlID0gKHJvdykgPT4ge1xyXG4gICAgaWYgKHRoaXMuY3J1ZE9wZXJ0YWlvbkZvcm0uaW52YWxpZCkge1xyXG4gICAgICByZXR1cm4gZmFsc2U7XHJcbiAgICB9XHJcbiAgICAvLyBCZWZvciBTYXZlIEV2ZW50IEVtaXR0ZXJcclxuICAgIGxldCBvYmpEYXRhVG9FbWl0IDogSUZvcm1VcGRhdGVFdmVudEZvcm1hdCAgPSB7XHJcbiAgICAgIGFjdGlvbiA6IEVBY3Rpb24uQkVGT1JFU0FWRSwgXHJcbiAgICAgIGNvbHVtbnMgOiB0aGlzLmVkaXRhYmxlQ29sdW1ucywgXHJcbiAgICAgIGRhdGEgOiB0aGlzLmNydWRPcGVydGFpb25Gb3JtLmdldFJhd1ZhbHVlKCksIFxyXG4gICAgICBlcnJvcjogeyBpc0Vycm9yOiBmYWxzZSwgbXNnOlwiXCJ9LFxyXG4gICAgICBmb3JtIDp0aGlzLmNydWRPcGVydGFpb25Gb3JtLFxyXG4gICAgICBjb250cm9sOiB0aGlzLmVkaXRhYmxlQ29sdW1ucy5nZXQoMClcclxuICAgIH07IFxyXG5cclxuICAgIHRoaXMuZm9ybUNvbnRyb2xVcGRhdGVyLmVtaXQob2JqRGF0YVRvRW1pdCk7XHJcbiAgICBpZighb2JqRGF0YVRvRW1pdC5lcnJvci5pc0Vycm9yKXtcclxuICAgICAgaWYoIXRoaXMuaXNFZGl0Rm9ybSl7XHJcbiAgICAgICAgY29uc3QgbWluVW5pcXVlSWRlbnRpZmllciA9IE1hdGgubWluLmFwcGx5KG51bGwsIHRoaXMuZGF0YVNvdXJjZS5kYXRhLm1hcCgoZGF0YSk9PiBkYXRhW3RoaXMudW5pcXVlSWRlbnRpZmllcl0pKTtcclxuICAgICAgICBpZihtaW5VbmlxdWVJZGVudGlmaWVyIDwgMCl7XHJcbiAgICAgICAgICB0aGlzLmV4cGFuZGVkRWxlbWVudFt0aGlzLnVuaXF1ZUlkZW50aWZpZXJdID0gbWluVW5pcXVlSWRlbnRpZmllciAtIDE7XHJcbiAgICAgICAgfWVsc2V7XHJcbiAgICAgICAgICB0aGlzLmV4cGFuZGVkRWxlbWVudFt0aGlzLnVuaXF1ZUlkZW50aWZpZXJdID0gLTE7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcblxyXG4gICAgICB0aGlzLmVkaXRhYmxlRmllbGRzLmZvckVhY2goKGNvbCkgPT4ge1xyXG4gICAgICAgIGlmIChjb2wgJiYgY29sLm5hbWUudG9Mb3dlckNhc2UoKSAhPT0gJ2FjdGlvbicgJiYgY29sLm5hbWUudG9Mb3dlckNhc2UoKSAhPSB0aGlzLnVuaXF1ZUlkZW50aWZpZXIudG9Mb3dlckNhc2UoKSAmJiBjb2wudmlzaWJsZSAhPSBmYWxzZSkge1xyXG4gICAgICAgICAgbGV0IHJvdyA9IHRoaXMuY3J1ZE9wZXJ0YWlvbkZvcm0uZ2V0UmF3VmFsdWUoKTtcclxuICAgICAgICAgIGlmIChjb2wuZmllbGRUeXBlID09IEVGaWVsZHNUeXBlLmRyb3Bkb3duKSB7XHJcbiAgICAgICAgICAgIGxldCBkcm9wZG93bkZpZWxkUHJvcCA9IChjb2wgYXMgSURyb3Bkb3duUHJvcGVydGllcyk7XHJcbiAgICAgICAgICAgIGxldCBmaWx0ZXJlZFJlY29yZCA9IChkcm9wZG93bkZpZWxkUHJvcC5vcHRpb25zIGFzIEFycmF5PHsgbGFiZWw6ICcnLCB2YWx1ZTogJycsIGljb25TcmM6ICcnIH0+KS5maWx0ZXIob3B0aW9uID0+IHsgcmV0dXJuIG9wdGlvbi52YWx1ZSA9PSByb3dbZHJvcGRvd25GaWVsZFByb3AubmFtZV0gfSk7XHJcbiAgICAgICAgICAgIHRoaXMuZXhwYW5kZWRFbGVtZW50W2Ryb3Bkb3duRmllbGRQcm9wLnZpZXdWYWx1ZV0gPSBmaWx0ZXJlZFJlY29yZC5sZW5ndGggPiAwID8gZmlsdGVyZWRSZWNvcmRbMF0ubGFiZWwgOiAnJztcclxuICAgICAgICAgICAgdGhpcy5leHBhbmRlZEVsZW1lbnRbZHJvcGRvd25GaWVsZFByb3AudmFsdWVQcm9wZXJ0eV0gPSByb3dbZHJvcGRvd25GaWVsZFByb3AudmFsdWVQcm9wZXJ0eV07XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICBlbHNlIHtcclxuICAgICAgICAgICAgdGhpcy5leHBhbmRlZEVsZW1lbnRbY29sLm5hbWVdID0gcm93W2NvbC5uYW1lXTtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcbiAgICAgIH0pO1xyXG4gICAgICBcclxuICAgICAgdGhpcy5jdXN0b21Db2x1bW5SZW5kZXJlci5lbWl0KHRoaXMuZXhwYW5kZWRFbGVtZW50KTtcclxuICAgICAgbGV0IHNlcnZlclJlcXVlc3Q6IElSZXF1ZXN0ID0gdW5kZWZpbmVkO1xyXG4gICAgICBjb25zdCBkYXRhID0gdGhpcy5kYXRhU291cmNlLmRhdGE7XHJcbiAgICAgIGlmICh0aGlzLnNlbGVjdGVkUm93SW5kZXggPiAtMSkge1xyXG4gICAgICAgIHNlcnZlclJlcXVlc3QgPSB0aGlzLmVkaXRSZXF1ZXN0O1xyXG4gICAgICAgIGRhdGFbdGhpcy5zZWxlY3RlZFJvd0luZGV4XSA9IHRoaXMuZXhwYW5kZWRFbGVtZW50O1xyXG4gICAgICB9XHJcbiAgICAgIGVsc2Uge1xyXG4gICAgICAgIHNlcnZlclJlcXVlc3QgPSB0aGlzLmNyZWF0ZVJlcXVlc3Q7XHJcbiAgICAgIH1cclxuXHJcbiAgICAgIGlmIChzZXJ2ZXJSZXF1ZXN0ICE9IG51bGwgJiYgdGhpcy5leHBhbmRlZEVsZW1lbnQpIHtcclxuICAgICAgICBsZXQgc2VsZWN0ZWRSb3dJbmRleCA9IHRoaXMuc2VsZWN0ZWRSb3dJbmRleDsgXHJcbiAgICAgICAgdGhpcy5oZWxwZXIuc2F2ZURhdGEoc2VydmVyUmVxdWVzdCwgdGhpcy5leHBhbmRlZEVsZW1lbnQpLnN1YnNjcmliZSgocmVzcG9uc2UpID0+IHtcclxuICAgICAgICAgIGlmIChyZXNwb25zZSA9PSB0cnVlKSB7XHJcbiAgICAgICAgICAgIGlmIChzZWxlY3RlZFJvd0luZGV4ID4gLTEpXHJcbiAgICAgICAgICAgICAgdGhpcy5kYXRhU291cmNlLmRhdGEgPSBkYXRhO1xyXG4gICAgICAgICAgICBlbHNlIHRoaXMuZ2V0RGF0YSgpO1xyXG5cclxuICAgICAgICAgICAgc2VsZWN0ZWRSb3dJbmRleCA9IC0xO1xyXG4gICAgICAgICAgICAvLyBBZnRlciBzYXZlIEV2ZW50IEVtaXR0ZXJcclxuICAgICAgICAgICAgdGhpcy5mb3JtQ29udHJvbFVwZGF0ZXIuZW1pdCh7YWN0aW9uIDogRUFjdGlvbi5BREQsIGNvbHVtbnMgOiB0aGlzLmVkaXRhYmxlQ29sdW1ucywgZGF0YSA6IHRoaXMuZXhwYW5kZWRFbGVtZW50fSk7XHJcbiAgICAgICAgICAgIHRoaXMubWVzc2FnZVNlcnZpY2UuU3VjY2Vzcyh0aGlzLnJlc291cmNlLnNhdmVTdWNjZXNzKTtcclxuICAgICAgICAgIH1lbHNle1xyXG4gICAgICAgICAgICB0aGlzLm1lc3NhZ2VTZXJ2aWNlLkVycm9yKHJlc3BvbnNlKTtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9KTtcclxuICAgICAgfVxyXG4gICAgICBlbHNlIHtcclxuICAgICAgICB0aGlzLmRhdGFTb3VyY2UuZGF0YSA9IGRhdGE7XHJcbiAgICAgICAgLy8gQWZ0ZXIgc2F2ZSBFdmVudCBFbWl0dGVyXHJcbiAgICAgICAgdGhpcy5mb3JtQ29udHJvbFVwZGF0ZXIuZW1pdCh7YWN0aW9uIDogRUFjdGlvbi5BREQsIGNvbHVtbnMgOiB0aGlzLmVkaXRhYmxlQ29sdW1ucywgZGF0YSA6IHRoaXMuZXhwYW5kZWRFbGVtZW50fSk7XHJcbiAgICAgICAgLy8gRm9yIHNhdmUgYW5kIGNvbnRpbnVlIGZ1dHVyZSBpbXBsZW1lbnRhdGlvblxyXG4gICAgICAgIC8vdGhpcy5hZGRSb3coKTtcclxuICAgICAgfVxyXG4gICAgICAvLyBmb3IgU2F2ZVxyXG4gICAgICB0aGlzLmV4cGFuZGVkRWxlbWVudCA9IG51bGw7XHJcbiAgICAgIHRoaXMub25DaGFuZ2VSZWdpc3RlcihkYXRhKTtcclxuICAgICAgdGhpcy5jcnVkT3BlcnRhaW9uRm9ybSA9IHRoaXMuZmIuZ3JvdXAoe30pO1xyXG4gICAgfWVsc2V7XHJcbiAgICAgIHRoaXMubWVzc2FnZVNlcnZpY2UuRXJyb3Iob2JqRGF0YVRvRW1pdC5lcnJvci5tc2cpO1xyXG4gICAgICByZXR1cm4gZmFsc2U7XHJcbiAgICB9XHJcbiAgICB0aGlzLmlzRWRpdEZvcm0gPSBmYWxzZTtcclxuICB9XHJcblxyXG4gIC8vIFVJIHRvYXN0IG5vdGlmaWNhdGlvbnNcclxuICBVSV9ub3RpZmljYXRpb25zKHN0YXR1czogc3RyaW5nLCBtZXNzYWdlOiBzdHJpbmcpIHtcclxuICAgIHRoaXMuY2xvc2VFZGl0KCdVSV9ub3RpZmljYXRpb25zJyk7XHJcbiAgfVxyXG5cclxuICBjbG9zZUV4cGFuZFJvdyA9IChyb3cpID0+IHtcclxuICAgIHRoaXMuZXhwYW5kZWRFbGVtZW50ID0gbnVsbDtcclxuICAgIHRoaXMuY3J1ZE9wZXJ0YWlvbkZvcm0gPSB0aGlzLmZiLmdyb3VwKHt9KTtcclxuICAgIGlmICghdGhpcy5pc0VkaXRGb3JtKSB7XHJcbiAgICAgIGxldCBkYXRhRGVmID0gWy4uLnRoaXMuZGF0YVNvdXJjZS5kYXRhXTtcclxuICAgICAgY29uc3Qgcm93SWQgPSByb3dbdGhpcy51bmlxdWVJZGVudGlmaWVyXTtcclxuICAgICAgbGV0IGluZGV4ID0gLTE7XHJcbiAgICAgIGZvciAobGV0IGkgPSAwOyBpIDwgZGF0YURlZi5sZW5ndGg7IGkrKykge1xyXG4gICAgICAgIGlmIChkYXRhRGVmW2ldW3RoaXMudW5pcXVlSWRlbnRpZmllcl0gPT09IHJvd0lkKSB7XHJcbiAgICAgICAgICBpbmRleCA9IGk7XHJcbiAgICAgICAgICBicmVhaztcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgICAgZGF0YURlZi5zcGxpY2UoaW5kZXgsIDEpO1xyXG4gICAgICB0aGlzLmRhdGFTb3VyY2UuZGF0YSA9IFsuLi5kYXRhRGVmXTtcclxuICAgIH1lbHNle1xyXG4gICAgICB0aGlzLmlzRWRpdEZvcm0gPSBmYWxzZTtcclxuICAgIH1cclxuICAgIHRoaXMudGFibGVIZWlnaHQgPSB0aGlzLmNydWRIZWxwZXIuY2FsY3VsYXRlRm9ybUhlaWdodChmYWxzZSwgdGhpcy50YWJsZUhlaWdodCk7XHJcbiAgfVxyXG5cclxuICBleHBhbmRSb3cgPSAoaW5kZXgsIHJvdykgPT4ge1xyXG4gICAgaWYgKE9iamVjdC5rZXlzKHRoaXMuY3J1ZE9wZXJ0YWlvbkZvcm0uY29udHJvbHMpLmxlbmd0aCkge1xyXG4gICAgICBsZXQgZGF0YURlZiA9IFsuLi50aGlzLmRhdGFTb3VyY2UuZGF0YV07XHJcbiAgICAgIGRhdGFEZWYuc3BsaWNlKDAsIDEpO1xyXG4gICAgICB0aGlzLmRhdGFTb3VyY2UuZGF0YSA9IFsuLi5kYXRhRGVmXTtcclxuICAgIH1cclxuICAgIHRoaXMuaXNFZGl0Rm9ybSA9IHRydWU7XHJcbiAgICB0aGlzLnNlbGVjdGVkUm93SW5kZXggPSB0aGlzLmRhdGFTb3VyY2UuZmlsdGVyZWREYXRhLmluZGV4T2Yocm93KTtcclxuICAgIHRoaXMuZXhwYW5kZWRFbGVtZW50ID0gdGhpcy5leHBhbmRlZEVsZW1lbnQgPT09IHJvdyA/IG51bGwgOiByb3c7XHJcbiAgICB0aGlzLmNydWRPcGVydGFpb25Gb3JtID0gdGhpcy5mYi5ncm91cCh7fSk7XHJcbiAgICBpZiAoISh0aGlzLmV4cGFuZGVkRWxlbWVudCA9PT0gbnVsbCkpIHtcclxuICAgICAgdGhpcy5jcnVkT3BlcnRhaW9uRm9ybS5hZGRDb250cm9sKHRoaXMudW5pcXVlSWRlbnRpZmllciwgbmV3IEZvcm1Db250cm9sKHJvd1t0aGlzLnVuaXF1ZUlkZW50aWZpZXJdKSk7XHJcblxyXG4gICAgICB0aGlzLmVkaXRhYmxlRmllbGRzLmZvckVhY2goKGNvbCkgPT4ge1xyXG4gICAgICAgIGlmIChjb2wgJiYgY29sLm5hbWUudG9Mb3dlckNhc2UoKSAhPT0gJ2FjdGlvbicgICYmIGNvbC52aXNpYmxlICE9IGZhbHNlKSB7XHJcbiAgICAgICAgICBpZiAoY29sICYmIGNvbC5uYW1lLnRvTG93ZXJDYXNlKCkgPT09IHRoaXMudW5pcXVlSWRlbnRpZmllci50b0xvd2VyQ2FzZSgpKSB7XHJcbiAgICAgICAgICAgIHRoaXMuZXhwYW5kZWRFbGVtZW50W2NvbC52YWx1ZVByb3BlcnR5XSA9IDA7XHJcbiAgICAgICAgICAgIHRoaXMuY3J1ZE9wZXJ0YWlvbkZvcm0uYWRkQ29udHJvbChjb2wubmFtZSwgbmV3IEZvcm1Db250cm9sKHRoaXMuZXhwYW5kZWRFbGVtZW50W2NvbC5uYW1lXSxcclxuICAgICAgICAgICAgICAoY29sLnJlcXVpcmVkICYmIGNvbC5yZXF1aXJlZCA9PSB0cnVlKSA/IFZhbGlkYXRvcnMucmVxdWlyZWQgOiBudWxsKSk7XHJcbiAgICAgICAgICB9IGVsc2Uge1xyXG4gICAgICAgICAgICB0aGlzLmV4cGFuZGVkRWxlbWVudFtjb2wubmFtZV0gPSB0aGlzLmV4cGFuZGVkRWxlbWVudFtjb2wubmFtZV07XHJcbiAgICAgICAgICAgIGlmIChjb2wuZmllbGRUeXBlID09IHRoaXMuZmllbGRzVHlwZS5kcm9wZG93bikge1xyXG4gICAgICAgICAgICAgIHRoaXMuZXhwYW5kZWRFbGVtZW50Wyhjb2wgYXMgSURyb3Bkb3duUHJvcGVydGllcykudmlld1ZhbHVlXSA9IHRoaXMuZXhwYW5kZWRFbGVtZW50Wyhjb2wgYXMgSURyb3Bkb3duUHJvcGVydGllcykudmlld1ZhbHVlXTtcclxuICAgICAgICAgICAgfVxyXG4gICAgICAgICAgICB0aGlzLmNydWRPcGVydGFpb25Gb3JtLmFkZENvbnRyb2woY29sLm5hbWUsIG5ldyBGb3JtQ29udHJvbCh0aGlzLmV4cGFuZGVkRWxlbWVudFtjb2wubmFtZV0sXHJcbiAgICAgICAgICAgICAgKGNvbC5yZXF1aXJlZCAmJiBjb2wucmVxdWlyZWQgPT0gdHJ1ZSkgPyBWYWxpZGF0b3JzLnJlcXVpcmVkIDogbnVsbCkpO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuICAgICAgfSk7XHJcbiAgICAgIHRoaXMudGFibGVIZWlnaHQgPSB0aGlzLmNydWRIZWxwZXIuY2FsY3VsYXRlRm9ybUhlaWdodCh0cnVlLCB0aGlzLnRhYmxlSGVpZ2h0KTtcclxuICAgIH1cclxuICAgIHRoaXMucmVnaXN0ZXJGb3JtVmFsdWVDaGFuZ2UodGhpcy5jcnVkT3BlcnRhaW9uRm9ybSk7XHJcbiAgICAvLyBFZGl0IEV2ZW50IGRpc3BhdGNoZXJcclxuICAgIGxldCBvYmpEYXRhVG9FbWl0IDogSUZvcm1VcGRhdGVFdmVudEZvcm1hdCAgPSB7XHJcbiAgICAgIGFjdGlvbiA6IEVBY3Rpb24uRURJVCwgXHJcbiAgICAgIGNvbHVtbnMgOiB0aGlzLmVkaXRhYmxlQ29sdW1ucywgXHJcbiAgICAgIGRhdGEgOiB0aGlzLmV4cGFuZGVkRWxlbWVudCwgXHJcbiAgICAgIGVycm9yOiB7IGlzRXJyb3I6IGZhbHNlLCBtc2c6XCJcIn0sXHJcbiAgICAgIGZvcm0gOnRoaXMuY3J1ZE9wZXJ0YWlvbkZvcm0sXHJcbiAgICAgIGNvbnRyb2w6IHRoaXMuZWRpdGFibGVDb2x1bW5zLmdldCgwKVxyXG4gICAgfTsgXHJcbiAgICB0aGlzLmZvcm1Db250cm9sVXBkYXRlci5lbWl0KG9iakRhdGFUb0VtaXQpO1xyXG4gIH1cclxuXHJcbiAgYmluZE9wdGlvbnMgPSAoKSA9PiB7XHJcbiAgICB0aGlzLmRpc3BsYXllZENvbHVtbnMgPSB0aGlzLmNvbHVtbnM7XHJcbiAgICAvL3RoaXMuZWRpdGFibGVGaWVsZHMgPSB0aGlzLmVkaXRhYmxlQ29sdW1ucztcclxuICAgIHRoaXMuZWRpdGFibGVGaWVsZHMgPSB0aGlzLmZpZWxkT3B0aW9ucztcclxuICAgIHRoaXMuY3J1ZE9wZXJ0YWlvbkZvcm0gPSB0aGlzLmZiLmdyb3VwKHt9KTtcclxuXHJcbiAgICBpZiAodGhpcy5zb3VyY2VSZXF1ZXN0KSB7XHJcbiAgICAgIHRoaXMuZ2V0RGF0YSgpO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy5kYXRhU291cmNlLmRhdGEgPSBbLi4udGhpcy5kYXRhXTtcclxuICAgICAgdGhpcy5wYWdpbmF0aW9uT3B0aW9ucyA9IHRoaXMucGFnZVNpemVPcHRpb25zOyAvLyBwYWdlIHNpemUgb3B0aW9uc1xyXG4gICAgICB0aGlzLmRhdGFTb3VyY2UucGFnaW5hdG9yID0gdGhpcy5wYWdpbmF0b3I7IC8vIHBhZ2luYXRpb25cclxuICAgICAgdGhpcy5sb2FkZWQgPSB0cnVlO1xyXG4gICAgICB0aGlzLnRhYmxlSGVpZ2h0ID0gdGhpcy5jcnVkSGVscGVyLmNhbGN1bGF0ZVRhYmxlSGVpZ2h0KHRoaXMuZGF0YVNvdXJjZS5kYXRhKTtcclxuICAgICAgdGhpcy5vbkNoYW5nZVJlZ2lzdGVyKHRoaXMuZGF0YVNvdXJjZS5kYXRhKTtcclxuICAgIH1cclxuXHJcbiAgICBpZiAodGhpcy5kaXNwbGF5ZWRDb2x1bW5zLmxlbmd0aCA9PT0gMCkge1xyXG4gICAgICAvLy8vIGZ1dHVyZSBJbXBsZW1lbnRhdGlvblxyXG4gICAgfVxyXG4gICAgaWYgKHRoaXMuZWRpdGFibGVGaWVsZHMuY291bnQoKSA9PT0gMCkge1xyXG4gICAgICAvLy8vIGZ1dHVyZSBJbXBsZW1lbnRhdGlvblxyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgZ2V0RGF0YSA9ICgpID0+IHtcclxuICAgIHRoaXMuaGVscGVyLmdldERhdGEodGhpcy5zb3VyY2VSZXF1ZXN0KS5zdWJzY3JpYmUoKHJlc3BvbnNlKSA9PiB7XHJcbiAgICAgIHRoaXMuZGF0YVNvdXJjZS5kYXRhID0gcmVzcG9uc2U7XHJcbiAgICAgIHRoaXMudGFibGVIZWlnaHQgPSB0aGlzLmNydWRIZWxwZXIuY2FsY3VsYXRlVGFibGVIZWlnaHQodGhpcy5kYXRhU291cmNlLmRhdGEpO1xyXG4gICAgfSk7XHJcbiAgfVxyXG5cclxuICBvbkJsdXIgPSAoZGF0YSkgPT4geyB9XHJcblxyXG4gIHJlZ2lzdGVyRm9ybVZhbHVlQ2hhbmdlKGZvcm1Hcm91cDogRm9ybUdyb3VwKXtcclxuICAgIGlmKCF0aGlzLmNyZWF0ZVJlcXVlc3Qpe1xyXG4gICAgICBmb3JtR3JvdXAudmFsdWVDaGFuZ2VzLnN1YnNjcmliZSgoKSA9PiB7XHJcbiAgICAgICAgbGV0IG9iakRhdGFUb0VtaXQgOiBJRm9ybVVwZGF0ZUV2ZW50Rm9ybWF0ICA9IHtcclxuICAgICAgICAgIGFjdGlvbiA6IEVBY3Rpb24uRk9STURJUlRZLCBcclxuICAgICAgICAgIGNvbHVtbnMgOiB0aGlzLmVkaXRhYmxlQ29sdW1ucywgXHJcbiAgICAgICAgICBkYXRhIDogdGhpcy5jcnVkT3BlcnRhaW9uRm9ybS5nZXRSYXdWYWx1ZSgpLCBcclxuICAgICAgICAgIGVycm9yOiB7IGlzRXJyb3I6IGZhbHNlLCBtc2c6XCJcIn0sXHJcbiAgICAgICAgICBmb3JtIDp0aGlzLmNydWRPcGVydGFpb25Gb3JtLFxyXG4gICAgICAgICAgY29udHJvbDogdGhpcy5lZGl0YWJsZUNvbHVtbnMuZ2V0KDApXHJcbiAgICAgICAgfTsgXHJcbiAgICAgICAgdGhpcy5mb3JtQ29udHJvbFVwZGF0ZXIuZW1pdChvYmpEYXRhVG9FbWl0KTtcclxuICAgICAgfSk7XHJcbiAgICB9XHJcbiAgfVxyXG59XHJcbiJdfQ==