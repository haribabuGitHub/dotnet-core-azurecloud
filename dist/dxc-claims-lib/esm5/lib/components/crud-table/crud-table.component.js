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
import { Component, Input, Output, EventEmitter, ViewChild, ElementRef, forwardRef } from '@angular/core';
import { MatPaginator, MatTableDataSource, MatDialog, MatSort } from '@angular/material';
import { animate, state, style, transition, trigger } from '@angular/animations';
import { CrudTableService } from '../../services/crud-table/crud-table.service';
import { List } from 'immutable';
import { ServiceRequest, baseGridStatePath, baseResourcePath, baseUsersPath } from './../../service-resource.constant';
import { HttpParams } from '@angular/common/http';
import { ELookupType, Mode, GridMode } from './../../models/lookup/lookup';
import { CrudGridHelper } from './../../helpers/crud-grid/crud-grid-helper';
import { Helper } from './../../helpers/date/helper';
import { LocalStorageService } from 'angular-2-local-storage';
/** @type {?} */
var ResourceRequest = {
    url: '',
    methodtype: EMethod.GET
};
/** @type {?} */
var GridStateRequest = {
    url: '',
    methodtype: EMethod.GET
};
/** @type {?} */
var UserGridRequest = {
    url: '',
    methodtype: EMethod.GET,
};
var AssureCrudTableComponent = /** @class */ (function () {
    function AssureCrudTableComponent(fb, dialog, helper, messageService, confirmationDialogService, config, crudHelper, elRef, dateHelper, _localStorageService) {
        var _this = this;
        this.fb = fb;
        this.dialog = dialog;
        this.helper = helper;
        this.messageService = messageService;
        this.confirmationDialogService = confirmationDialogService;
        this.config = config;
        this.crudHelper = crudHelper;
        this.elRef = elRef;
        this.dateHelper = dateHelper;
        this._localStorageService = _localStorageService;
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
        this.userGridStateRequest = GridStateRequest;
        this.resourceRequest = ResourceRequest;
        this.lookupResourceRequest = ResourceRequest;
        this.lookupMode = Mode;
        this.GridModeValues = GridMode;
        this.lookupType = ELookupType;
        this.distributionValue = { id: 0, desc: '', shortCode: '', table: '' };
        this.isEditForm = false;
        this.fieldOptions = List();
        this.userGridRequest = UserGridRequest;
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
                if (Object.keys(_this.claimsForm.controls).length) {
                    return;
                }
                /** @type {?} */
                var crudFormModel_1 = {};
                crudFormModel_1[_this.uniqueIdentifier] = "";
                _this.claimsForm = _this.fb.group({});
                _this.editableFields.forEach((/**
                 * @param {?} col
                 * @return {?}
                 */
                function (col) {
                    if (col && col.name.toLowerCase() !== 'action' && col.visible != false) {
                        if (col && col.name.toLowerCase() === _this.uniqueIdentifier.toLowerCase()) {
                            crudFormModel_1[col.valueProperty] = 0;
                            _this.claimsForm.addControl(col.name, new FormControl(0, (col.required && col.required == true) ? Validators.required : null));
                        }
                        else {
                            crudFormModel_1[col.name] = '';
                            if (col.fieldType == _this.fieldsType.dropdown) {
                                crudFormModel_1[((/** @type {?} */ (col))).viewValue] = '';
                                _this.claimsForm.addControl(col.name, new FormControl(((/** @type {?} */ (col))).options.length < 1 ? '' : ((/** @type {?} */ (col))).options[0].value, (col.required && col.required == true) ? Validators.required : null));
                                if (((/** @type {?} */ (col))).isApplyChangeEvent) {
                                    /** @type {?} */
                                    var control_1 = (/** @type {?} */ (col));
                                    /** @type {?} */
                                    var formControlUpdater_1 = _this.formControlUpdater;
                                    _this.claimsForm.get(col.name).valueChanges.subscribe((/**
                                     * @param {?} data
                                     * @return {?}
                                     */
                                    function (data) {
                                        _this.onChangeRegister(_this.dataSource.data);
                                        formControlUpdater_1.emit({ action: EAction.CHANGE, columns: _this.editableFields, data: data, control: control_1, form: _this.claimsForm });
                                    }));
                                }
                            }
                            else if (col.fieldType == _this.fieldsType.checkbox) {
                                _this.claimsForm.addControl(col.name, new FormControl(((/** @type {?} */ (col))).checked, (col.required && col.required == true) ? Validators.required : null));
                            }
                            else if (col.fieldType == _this.fieldsType.codeLookup || col.fieldType == _this.fieldsType.userLookup) {
                                crudFormModel_1[col.name] = {};
                                _this.claimsForm.addControl(col.name, new FormControl(crudFormModel_1[col.name], (col.required && col.required == true) ? Validators.required : null));
                                if (((/** @type {?} */ (col))).isApplyChangeEvent) {
                                    /** @type {?} */
                                    var control_2 = (/** @type {?} */ (col));
                                    /** @type {?} */
                                    var formControlUpdater_2 = _this.formControlUpdater;
                                    _this.claimsForm.get(col.name).valueChanges.subscribe((/**
                                     * @param {?} data
                                     * @return {?}
                                     */
                                    function (data) {
                                        _this.onChangeRegister(_this.dataSource.data);
                                        formControlUpdater_2.emit({ action: EAction.CHANGE, columns: _this.editableFields, data: data, control: control_2, form: _this.claimsForm });
                                    }));
                                }
                            }
                            else {
                                _this.claimsForm.addControl(col.name, new FormControl('', (col.required && col.required == true) ? Validators.required : null));
                            }
                        }
                    }
                }));
                _this.registerFormValueChange(_this.claimsForm);
                /** @type {?} */
                var data = _this.dataSource.data;
                data.unshift(crudFormModel_1);
                _this.expandedElement = crudFormModel_1;
                _this.dataSource.data = tslib_1.__spread(data);
                _this.tableHeight = _this.crudHelper.calculateFormHeight(true, _this.tableHeight);
            }
            _this.setFocus();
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
                                _this.searchInput.nativeElement.focus();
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
                _this.formControlUpdater.emit({ action: EAction.DELETE, columns: _this.editableFields, data: row });
                _this.searchInput.nativeElement.focus();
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
            if (_this.claimsForm.invalid) {
                Object.values(_this.claimsForm.controls).forEach((/**
                 * @param {?} control
                 * @return {?}
                 */
                function (control) {
                    if (control.errors && control.errors.required)
                        control.markAsTouched();
                }));
                return false;
            }
            // Befor Save Event Emitter
            /** @type {?} */
            var objDataToEmit = {
                action: EAction.BEFORESAVE,
                columns: _this.editableFields,
                data: _this.claimsForm.getRawValue(),
                error: { isError: false, msg: "" },
                form: _this.claimsForm,
                control: _this.editableFields.get(0)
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
                        var row_1 = _this.claimsForm.getRawValue();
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
                        else if (col.fieldType == EFieldsType.codeLookup) {
                            _this.expandedElement[col.name] = row_1[col.name];
                            _this.expandedElement[col.label] = row_1[col.name].shortCode + " " + row_1[col.name].desc;
                        }
                        else if (col.fieldType == EFieldsType.userLookup) {
                            _this.expandedElement[col.name] = row_1[col.name];
                            _this.expandedElement[col.label] = row_1[col.name].name;
                            _this.expandedElement[col.valueProperty] = row_1[col.name].id;
                        }
                        else if (col.fieldType == EFieldsType.dxcDate) {
                            _this.expandedElement[col.name] = _this.dateHelper.convertDateToControlFormat(row_1[col.name], ((/** @type {?} */ (col))).format);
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
                            _this.claimsForm.markAsPristine();
                            _this.claimsForm.markAsUntouched();
                            if (selectedRowIndex_1 > -1)
                                _this.dataSource.data = data_1;
                            else
                                _this.getData();
                            selectedRowIndex_1 = -1;
                            // After save Event Emitter
                            _this.formControlUpdater.emit({ action: EAction.ADD, columns: _this.editableFields, data: _this.expandedElement });
                            _this.searchInput.nativeElement.focus();
                        }
                        else {
                            _this.messageService.Error(response);
                        }
                    }));
                }
                else {
                    _this.onChangeRegister(data_1);
                    _this.dataSource.data = data_1;
                    // After save Event Emitter
                    _this.formControlUpdater.emit({ action: EAction.ADD, columns: _this.editableFields, data: _this.expandedElement });
                    _this.searchInput.nativeElement.focus();
                    // For save and continue future implementation
                    //this.addRow();
                }
                // for Save
                _this.expandedElement = null;
                _this.claimsForm = _this.fb.group({});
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
            _this.claimsForm = _this.fb.group({});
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
            if (Object.keys(_this.claimsForm.controls).length) {
                /** @type {?} */
                var dataDef = tslib_1.__spread(_this.dataSource.data);
                dataDef.splice(0, 1);
                _this.dataSource.data = tslib_1.__spread(dataDef);
            }
            _this.isEditForm = true;
            _this.selectedRowIndex = _this.dataSource.filteredData.indexOf(row);
            _this.expandedElement = _this.expandedElement === row ? null : row;
            _this.claimsForm = _this.fb.group({});
            if (!(_this.expandedElement === null)) {
                _this.claimsForm.addControl(_this.uniqueIdentifier, new FormControl(row[_this.uniqueIdentifier]));
                _this.editableFields.forEach((/**
                 * @param {?} col
                 * @return {?}
                 */
                function (col) {
                    if (col && col.name.toLowerCase() !== 'action' && col.visible != false) {
                        if (col && col.name.toLowerCase() === _this.uniqueIdentifier.toLowerCase()) {
                            _this.expandedElement[col.valueProperty] = 0;
                            _this.claimsForm.addControl(col.name, new FormControl(_this.expandedElement[col.name], (col.required && col.required == true) ? Validators.required : null));
                        }
                        else {
                            if (col.fieldType == _this.fieldsType.codeLookup && !(_this.expandedElement[col.name] instanceof Object)) {
                                _this.expandedElement[col.name] = { id: parseInt(_this.expandedElement[col.name]), shortCode: "", desc: _this.expandedElement[col.label], codeTable: "", relatedShortCode: "" };
                            }
                            else
                                _this.expandedElement[col.name] = _this.expandedElement[col.name];
                            if (col.fieldType == _this.fieldsType.dropdown) {
                                _this.expandedElement[((/** @type {?} */ (col))).viewValue] = _this.expandedElement[((/** @type {?} */ (col))).viewValue];
                            }
                            if (col.fieldType == _this.fieldsType.dxcDate) {
                                /** @type {?} */
                                var date = _this.dateHelper.convertDateToUserFormat(new Date(_this.expandedElement[col.name]));
                                _this.claimsForm.addControl(col.name, new FormControl(date, (col.required && col.required == true) ? Validators.required : null));
                            }
                            else {
                                _this.claimsForm.addControl(col.name, new FormControl(_this.expandedElement[col.name], (col.required && col.required == true) ? Validators.required : null));
                            }
                        }
                    }
                }));
                _this.tableHeight = _this.crudHelper.calculateFormHeight(true, _this.tableHeight);
            }
            _this.registerFormValueChange(_this.claimsForm);
            // Edit Event dispatcher
            /** @type {?} */
            var objDataToEmit = {
                action: EAction.EDIT,
                columns: _this.editableFields,
                data: _this.expandedElement,
                error: { isError: false, msg: "" },
                form: _this.claimsForm,
                control: _this.editableFields.get(0)
            };
            _this.formControlUpdater.emit(objDataToEmit);
            _this.setFocus();
        });
        this.bindOptions = (/**
         * @return {?}
         */
        function () {
            _this.displayedColumns = _this.columns;
            //this.editableFields = this.editableColumns;
            _this.editableFields = _this.fieldOptions.map((/**
             * @param {?} obj
             * @return {?}
             */
            function (obj) { return (tslib_1.__assign({}, obj)); }));
            _this.editableColumns = _this.fieldOptions.map((/**
             * @param {?} obj
             * @return {?}
             */
            function (obj) { return (tslib_1.__assign({}, obj)); }));
            _this.claimsForm = _this.fb.group({});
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
                _this.dataSource.data = response._embedded[_this.dataNodeName];
                _this.tableHeight = _this.crudHelper.calculateTableHeight(_this.dataSource.data);
            }));
        });
        this.onBlur = (/**
         * @param {?} data
         * @return {?}
         */
        function (data) { });
        this.isToShowRow = (/**
         * @param {?} index
         * @param {?} row
         * @return {?}
         */
        function (index, row) {
            if (!(row[_this.uniqueColumn])) {
                return false;
            }
            return true;
        });
        this.setFocus = (/**
         * @return {?}
         */
        function () {
            setTimeout((/**
             * @return {?}
             */
            function () {
                _this.elRef.nativeElement.querySelector('#saveBtn').focus();
            }), 0);
        });
        this.userName = this._localStorageService.get('userName');
        /** @type {?} */
        var url = '';
        /** @type {?} */
        var server = '';
        server = this.config.getServer(ServiceRequest.RESOURCESERVER, this.config.configservice);
        url = server + '/' + baseGridStatePath.replace('{gridid}', 'codelookuptextnew');
        this.gridStateRequest.url = url;
        url = '';
        url = server + '/' + baseGridStatePath.replace('{gridid}', 'userlookuptextnew');
        this.userGridStateRequest.url = url;
        url = '';
        server = this.config.getServer(ServiceRequest.RESOURCESERVER, this.config.configservice);
        url = server + '/' + baseResourcePath.replace('{pageid}', '9112');
        this.resourceRequest.url = url;
        url = '';
        url = server + '/' + baseResourcePath.replace('{pageid}', '559');
        this.lookupResourceRequest.url = url;
        url = '';
        server = this.config.getServer(ServiceRequest.RESOURCESERVER, this.config.configservice);
        url = server + '/' + baseUsersPath;
        this.userGridRequest.url = url;
        this.userGridRequest.params = new HttpParams()
            .set('start', '0');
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
        this.uniqueColumn = this.uniqueIdentifier;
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
        this.claimsForm = this.fb.group({});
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
        this.fieldOptions = this.editableFields.map((/**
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
        formGroup.valueChanges.subscribe((/**
         * @return {?}
         */
        function () {
            /** @type {?} */
            var objDataToEmit = {
                action: EAction.FORMDIRTY,
                columns: _this.editableFields,
                data: _this.claimsForm.getRawValue(),
                error: { isError: false, msg: "" },
                form: _this.claimsForm,
                control: _this.editableFields.get(0)
            };
            _this.formControlUpdater.emit(objDataToEmit);
            _this.onChangeRegister(_this.dataSource.data);
        }));
    };
    AssureCrudTableComponent.decorators = [
        { type: Component, args: [{
                    selector: 'dxc-claims-crud-table',
                    template: "<mat-form-field *ngIf=\"isSearchable\" class=\"col-md-12\">\r\n  <input matInput #search (keyup)=\"applyFilter($event.target.value)\" placeholder=\"Search here....\">\r\n</mat-form-field>\r\n\r\n<!--  Add row -->\r\n\r\n<!-- Table -->\r\n<div class=\"crud-scroll\" [style.max-height]=\"tableHeight\">\r\n<table mat-table [dataSource]=\"dataSource\"  class=\"mat-elevation-z8\" multiTemplateDataRows>\r\n  <ng-container matColumnDef=\"{{column}}\" *ngFor=\"let column of columns;  let i = index; let last = last;\">\r\n    <th tabindex=\"0\" mat-header-cell *matHeaderCellDef > \r\n      <p *ngIf=\"(column && column.toLowerCase() !=='action')\">{{resource[column]}}</p>\r\n      <div id=\"addRowDv\" class=\"example-flex-container display-flex-d float-right\" *ngIf=\"isAddRequired && last\">\r\n        <div class=\"example-button-container button-margin\">\r\n          <dxc-claims-button iconname=\"add\" [title]=\"globalResource.add\" (onclick)=\"addRow()\">\r\n          </dxc-claims-button>\r\n        </div>\r\n        <div class=\"example-button-container\">\r\n          <dxc-claims-button iconname=\"restore\" [title]=\"globalResource.tltrefresh\" (onclick)=\"reload()\">\r\n          </dxc-claims-button>\r\n        </div>\r\n      </div>\r\n    </th>\r\n    <td  mat-cell *matCellDef=\"let element; let j = index\" class=\"cell-position cell-focus\">\r\n      <p tabindex=\"0\" *ngIf=\"(column && column.toLowerCase() !=='action' && element[column] && element[column].toLowerCase() != 'false' && element[column].toLowerCase() != 'true')\">\r\n        {{element[column]}} {{j}}\r\n      </p>\r\n      <button aria-label=\"true\" class=\"cellIcon\" *ngIf=\"column && column.toLowerCase() !=='action' && element[column].toLowerCase() == 'true'\">\r\n        <mat-icon class=\"green-icon\">check</mat-icon>\r\n      </button>\r\n      <button tabindex=\"0\" aria-label=\"false\" class=\"cellIcon\" *ngIf=\"column && column.toLowerCase() !=='action' && element[column].toLowerCase() == 'false'\">\r\n        <mat-icon class=\"red-icon\">close</mat-icon>\r\n      </button>\r\n      <div class=\"example-button-row float-right cell-position\">\r\n        <div class=\"example-flex-container display-flex-d\" *ngIf=\"last\">\r\n          <div class=\"example-button-container button-margin\" *ngIf=\"isEditRequired && element[uniqueIdentifier] != '' && !isEditForm\">\r\n            <dxc-claims-button iconname=\"create\" [title]=\"globalResource.lookupTooltipEdit\" (onclick)=\"expandRow(j, element)\"></dxc-claims-button>\r\n          </div>\r\n          <div class=\"example-button-container\" *ngIf=\"isDeleteRequired && element[uniqueIdentifier] != '' && !isEditForm\">\r\n            <dxc-claims-button iconname=\"delete\" [title]=\"globalResource.deleteTitle\"\r\n              (onclick)=\"deleteRow(element)\"></dxc-claims-button>\r\n          </div>\r\n        </div>\r\n      </div>\r\n\r\n    </td>\r\n\r\n  </ng-container>\r\n\r\n  <ng-container matColumnDef=\"expandedDetail\" *ngIf=\"editableColumns.count() !== 0\">\r\n    <td mat-cell *matCellDef=\"let element\" [attr.colspan]=\"displayedColumns.length\">\r\n      <div class=\"example-element-detail\" *ngIf=\"element == expandedElement\"\r\n        [@detailExpand]=\"element == expandedElement ? 'expanded' : 'collapsed'\">\r\n        <form [formGroup]=\"claimsForm\" (ngSubmit)=\"rowsave(element)\" class=\"form-width form-height crud-scroll\">\r\n          <div class=\"group-button\">\r\n            <div>\r\n              <dxc-claims-button name=\"saveBtn\" iconname=\"{{saveIconName}}\" [title]=\"saveIconName == 'save' ? globalResource.save : globalResource.okayButtonText\" (onclick)=\"rowsave(element)\" class=\"save-icon-align\">\r\n              </dxc-claims-button>\r\n            </div>\r\n            <a role=\"button\" href=\"javascript:void(0);\"  [matTooltip]=\"globalResource.closes\" class=\"tpa-closeicon-border icon-dxc icon-dxc-border icon-primary float-left ml-4\" (click)=\"closeExpandRow(element)\">\r\n              <span class=\"closeIcon ng-star-inserted\">\r\n                <svg height=\"24\" viewBox=\"0 0 24 24\" width=\"24\" xmlns=\"http://www.w3.org/2000/svg\">\r\n                  <path d=\"M19 6.41L17.59 5 12 10.59 6.41 5 5 6.41 10.59 12 5 17.59 6.41 19 12 13.41 17.59 19 19 17.59 13.41 12z\"></path>\r\n                  <path d=\"M0 0h24v24H0z\" fill=\"none\"></path>\r\n                </svg>\r\n              </span>\r\n            </a>\r\n          </div>\r\n          <div class=\"row col-md-12\">\r\n            <ng-container *ngFor=\"let editField of editableFields\">\r\n              <ng-container [ngSwitch]=\"editField.fieldType\" *ngIf=\"editField.visible == true\">\r\n                <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.textInput\">\r\n                  <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\" [id]=\"editField.name\"></dxc-claims-label>\r\n                  <div>\r\n                    <dxc-claims-textinput id=\"{{editField.name}}\" arialabelledby=\"cl_{{editField.name}}\" formControlName=\"{{editField.name}}\"  [attr.aria-disabled]=\"editField.disabled\" multiline=\"{{editField.multiline}}\" size=\"fillParent\" [className]=\"claimsForm.get(editField.name).errors?.required ? 'classinavlid' : 'classvalid'\">\r\n                    </dxc-claims-textinput>\r\n                    <show-errors [control]=\"claimsForm.controls[editField.name]\"></show-errors>\r\n                  </div>\r\n                </div>\r\n                <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.dropdown\">\r\n                  <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\" [id]=\"editField.name\"></dxc-claims-label>\r\n                  <div>\r\n                    <dxc-claims-dropdown arialabelledby=\"cl_{{editField.name}}\" sizes=\"fitContent\" margin=\"small\" [attr.aria-disabled]=\"editField.disabled\" [options]=\"editField.options\" formControlName=\"{{editField.name}}\" [className]=\"claimsForm.get(editField.name).errors?.required ? 'classinavlid' : 'classvalid'\">\r\n                    </dxc-claims-dropdown>\r\n                    <show-errors [control]=\"claimsForm.controls[editField.name]\"></show-errors>\r\n                  </div>\r\n                </div>\r\n                <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.dxcDate\">\r\n                  <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\" [id]=\"editField.name\"></dxc-claims-label>\r\n                  <div>\r\n                    <dxc-claims-datepicker arialabelledby=\"cl_{{editField.name}}\" [label]=\"resource[editField.label]\" [format]=\"editField.format\" id=\"{{editField.name}}\" [required]=\"editField.required\" disableRipple=\"true\" view=\"multi-year\" \r\n                      [iconSrc]=\"editField.iconSrc\" formControlName=\"{{editField.name}}\"></dxc-claims-datepicker>\r\n                    <show-errors [control]=\"claimsForm.controls[editField.name]\"></show-errors>\r\n                  </div>\r\n                </div>\r\n                <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.checkbox\">\r\n                  <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\" [id]=\"editField.name\"></dxc-claims-label>\r\n                  <div>\r\n                    <dxc-claims-checkbox id=\"{{editField.name}}\" arialabelledby=\"cl_{{editField.name}}\" [disabled]=\"editField.disabled\" [checked]=\"editField.checked\" labelPosition=\"after\" formControlName=\"{{editField.name}}\"></dxc-claims-checkbox>\r\n                    <show-errors [control]=\"claimsForm.controls[editField.name]\"></show-errors>\r\n                  </div>\r\n                </div>\r\n                <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.codeLookup\">\r\n                  <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\" [id]=\"editField.name\"></dxc-claims-label>\r\n                  <div>\r\n                    <dxc-claims-code-lookup [mode]=\"lookupMode.GRID\" [removeiconarialabel]=\"resource[editField.label]\" \r\n                      [label]=\"resource[editField.label]\" [gridmode]=\"GridModeValues.MODAl\" [lookuptype]=\"lookupType.SINGLE\" \r\n                      [sourcerequest]=\"editField.codeRequest\" [resourcerequest]=\"resourceRequest\" [gridstaterequest]=\"gridStateRequest\" \r\n                      formControlName=\"{{editField.name}}\"></dxc-claims-code-lookup>\r\n                    <show-errors [control]=\"claimsForm.controls[editField.name]\"></show-errors>\r\n                  </div>\r\n                </div>\r\n                <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.userLookup\">\r\n                  <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\" id=\"lbl_{{editField.name}}\"></dxc-claims-label>\r\n                  <div>\r\n                    <dxc-claims-user-lookup [label]=\"resource[editField.label]\" [userlookupoptions]=\"editField.userLookupOptions\"\r\n                      id=\"{{editField.name}}\" [mode]=\"lookupMode.GRID\" [removeiconarialabel]=\"resource[editField.label]\" \r\n                      [gridmode]=\"GridModeValues.MODAl\" [lookuptype]=\"lookupType.SINGLE\" [usergridrequest]=\"userGridRequest\" \r\n                      [lookupresourcerequest]=\"lookupResourceRequest\" [usergridstaterequest]=\"userGridStateRequest\" \r\n                      [resourcerequest]=\"resourceRequest\" formControlName=\"{{editField.name}}\">\r\n                    </dxc-claims-user-lookup>\r\n                    <show-errors [control]=\"claimsForm.controls[editField.name]\"></show-errors>\r\n                  </div>\r\n                </div>\r\n                <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.textArea\">\r\n                  <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\" [id]=\"editField.name\"></dxc-claims-label>\r\n                  <div>\r\n                    <dxc-claims-textarea  id=\"{{editField.id}}\" formControlName=\"{{editField.name}}\"  \r\n                    [attr.aria-disabled]=\"editField.disabled\" autosizeMaxRows=\"{{editField.autosizeMaxRows}}\" maxLength={{editField.maxLength}}\r\n                    autosizeMinRows=\"{{editField.autosizeMinRows}}\" textareaAutosize=\"{{editField.textareaAutosize}}\">\r\n                    </dxc-claims-textarea>\r\n                    <show-errors [control]=\"claimsForm.controls[editField.name]\"></show-errors>\r\n                  </div>\r\n                </div>\r\n              </ng-container>\r\n              <!-- <div class=\"col-md-4\">\r\n\t\t\t          <span *ngIf=\"this.requiredField.includes(editField)\" class=\"mandatory-Field\">*</span>\r\n                <dxc-claims-label [text]=\"resource[editField]\"></dxc-claims-label>\r\n                <dxc-claims-textinput formControlName=\"{{editField}}\" aria-disabled=\"true\" size=\"fillParent\"\r\n                  [className]=\"claimsForm.get(editField).errors?.required ? 'classinavlid' : 'classvalid'\">\r\n                </dxc-claims-textinput>\r\n                <show-errors [control]=\"claimsForm.controls[editField]\"></show-errors>\r\n              </div> -->\r\n            </ng-container>\r\n          </div>\r\n\r\n\r\n        </form>\r\n      </div>\r\n    </td>\r\n  </ng-container>\r\n\r\n  <!--  Columns -->\r\n  <!-- <ng-container *ngFor=\"let column of columns; let i = index\" matColumnDef=\"{{column}}\">\r\n\r\n    <td mat-cell *matCellDef=\"let data; let j = index\" (click)=\"openEdit(data, j)\">\r\n\r\n      <p *ngIf=\"j!==k\">{{data[column]}}</p>\r\n\r\n      <mat-icon *ngIf=\"(column && column.toLowerCase()==='actions' && j!==k )\" matTooltip=\"Delete row\"\r\n        class=\"material-icons\" color=\"primary\" (click)=\"openDialog(data)\">delete</mat-icon>\r\n      <mat-icon id='edit{{j}}' *ngIf=\"(column && column.toLowerCase()==='actions' && j!==k )\" matTooltip=\"Edit row\"\r\n        class=\"material-icons\" color=\"primary\" (click)=\"openEdit(data, j)\">editors</mat-icon>\r\n\r\n      <mat-icon *ngIf=\"(column && column.toLowerCase()==='actions' && j===k )\" matTooltip=\"Update row\"\r\n        class=\"material-icons\" color=\"primary\" (click)=\"doneEdit(data)\">done</mat-icon>\r\n      <mat-icon *ngIf=\"(column && column.toLowerCase()==='actions' && j===k )\" matTooltip=\"Cancel\"\r\n        class=\"material-icons\" color=\"primary\" (click)=\"closeEdit(data)\">clear</mat-icon>\r\n    </td>\r\n\r\n  </ng-container> -->\r\n\r\n\r\n  <tr mat-header-row *matHeaderRowDef=\"displayedColumns;sticky:true\"></tr>\r\n  <tr mat-row *matRowDef=\"let element; columns: displayedColumns; when:isToShowRow\" class=\"container example-element-row\"\r\n    [class.example-expanded-row]=\"expandedElement === element\">\r\n  </tr>\r\n  <tr mat-row *matRowDef=\"let row; columns: ['expandedDetail']\" class=\"example-detail-row\"></tr>\r\n\r\n  <!-- <tr mat-header-row *matHeaderRowDef=\"displayedColumns\"></tr>\r\n  <tr mat-row *matRowDef=\"let row; columns: displayedColumns;\" [ngClass]=\"{'highlight': selectedRowIndex == row.id}\">\r\n\r\n  </tr> -->\r\n\r\n</table>\r\n</div>\r\n<mat-paginator [pageSizeOptions]=\"paginationOptions\" showFirstLastButtons *ngIf=\"allowpagination && loaded\">\r\n</mat-paginator>\r\n<!-- <mat-paginator [pageSizeOptions]=\"[5, 10, 25, 100]\"></mat-paginator> -->\r\n",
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
                    styles: ["table{height:50%;width:100%}.material-icons{cursor:pointer}.highlight{background:#f5f5f5}tr.example-detail-row{height:0}tr.example-element-row:not(.example-expanded-row):hover{background:#f5f5f5}tr.example-element-row:not(.example-expanded-row):active{background:#efefef}.example-element-row td{border-bottom-width:0}.example-element-detail{overflow:hidden;display:-webkit-box;display:flex}.example-element-diagram{min-width:80px;border:2px solid #000;padding:8px;font-weight:lighter;margin:8px 0;height:104px}.example-element-symbol{font-weight:700;font-size:40px;line-height:normal}.example-element-description{padding:16px}.example-element-description-attribution{opacity:.5}button{margin:2px}.container{position:relative;width:300px}td{position:relative!important}.container>img{border:1px solid red}.container>td>div{display:block;visibility:hidden;top:0;position:absolute;text-align:center;background:#ffffff26}.cell-focus:focus>div,.container:focus-within>td>div,.container:hover>td>div{visibility:visible}.table-icons{margin-top:-8%}.row-create{float:right;right:1%;position:absolute}.expand-row-class{display:-webkit-box;display:flex;position:absolute;right:4%;float:right}.display-flex-d{display:-webkit-box;display:flex}.button-margin{margin-right:20%}.cell-position{position:relative!important}.form-width{width:100%}.form-height{max-height:290px}.group-button{display:-webkit-inline-box;display:inline-flex;float:right;width:10%}.close-icon{position:absolute;right:0;top:0}.mandatory-Field{color:red;float:left}.save-icon-align{margin-right:-1px}.crud-scroll{overflow:auto;box-shadow:0 5px 5px -3px rgba(0,0,0,.2),0 8px 10px 1px rgba(0,0,0,.14),0 3px 14px 2px rgba(0,0,0,.12)}::-webkit-scrollbar{width:5px;height:5px}.crud-scroll .mat-cell:focus,.crud-scroll .mat-header-cell:focus,.crud-scroll .mat-row:focus{outline:solid 2px;outline-color:#499fea!important}td.mat-cell:last-of-type,td.mat-footer-cell:last-of-type,th.mat-header-cell:last-of-type{padding-right:2%}.cellIcon{border:none;background:0 0}.green-icon{color:green}.red-icon{color:red}"]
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
        { type: CrudGridHelper },
        { type: ElementRef },
        { type: Helper },
        { type: LocalStorageService }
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
        dataNodeName: [{ type: Input }],
        action: [{ type: Output }],
        customColumnRenderer: [{ type: Output }],
        formControlUpdater: [{ type: Output }],
        stateChange: [{ type: Output }],
        state: [{ type: Input }],
        paginator: [{ type: ViewChild, args: [MatPaginator, { static: false },] }],
        sort: [{ type: ViewChild, args: [MatSort, { static: false },] }],
        searchInput: [{ type: ViewChild, args: ['search', { static: true },] }]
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
    AssureCrudTableComponent.prototype.dataNodeName;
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
    AssureCrudTableComponent.prototype.searchInput;
    /** @type {?} */
    AssureCrudTableComponent.prototype.claimsForm;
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
    AssureCrudTableComponent.prototype.userGridStateRequest;
    /** @type {?} */
    AssureCrudTableComponent.prototype.resourceRequest;
    /** @type {?} */
    AssureCrudTableComponent.prototype.lookupResourceRequest;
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
    AssureCrudTableComponent.prototype.uniqueColumn;
    /** @type {?} */
    AssureCrudTableComponent.prototype.userGridRequest;
    /** @type {?} */
    AssureCrudTableComponent.prototype.userName;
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
    /** @type {?} */
    AssureCrudTableComponent.prototype.isToShowRow;
    /** @type {?} */
    AssureCrudTableComponent.prototype.setFocus;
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
    /**
     * @type {?}
     * @private
     */
    AssureCrudTableComponent.prototype.elRef;
    /**
     * @type {?}
     * @private
     */
    AssureCrudTableComponent.prototype.dateHelper;
    /**
     * @type {?}
     * @private
     */
    AssureCrudTableComponent.prototype._localStorageService;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiY3J1ZC10YWJsZS5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL2NydWQtdGFibGUvY3J1ZC10YWJsZS5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7O0FBQUEsT0FBTyxFQUFFLHlCQUF5QixFQUFFLE1BQU0sc0RBQXNELENBQUM7QUFDakcsT0FBTyxFQUFFLHlCQUF5QixFQUFFLE1BQU0scURBQXFELENBQUM7QUFDaEcsT0FBTyxFQUFhLFdBQVcsRUFBRSxXQUFXLEVBQUUsVUFBVSxFQUF3QixpQkFBaUIsRUFBRSxNQUFNLGdCQUFnQixDQUFDO0FBQzFILE9BQU8sRUFBRSxjQUFjLEVBQUUsTUFBTSwwQ0FBMEMsQ0FBQztBQUMxRSxPQUFPLEVBQVksV0FBVyxFQUErRCxPQUFPLEVBQUUsT0FBTyxFQUFzRSxNQUFNLDRDQUE0QyxDQUFDO0FBQ3RPLE9BQU8sRUFBRSxTQUFTLEVBQVUsS0FBSyxFQUFFLE1BQU0sRUFBRSxZQUFZLEVBQUUsU0FBUyxFQUFFLFVBQVUsRUFBRSxVQUFVLEVBQWlCLE1BQU0sZUFBZSxDQUFDO0FBQ2pJLE9BQU8sRUFBRSxZQUFZLEVBQUUsa0JBQWtCLEVBQUUsU0FBUyxFQUFtQixPQUFPLEVBQUUsTUFBTSxtQkFBbUIsQ0FBQztBQUMxRyxPQUFPLEVBQUUsT0FBTyxFQUFFLEtBQUssRUFBRSxLQUFLLEVBQUUsVUFBVSxFQUFFLE9BQU8sRUFBRSxNQUFNLHFCQUFxQixDQUFDO0FBQ2pGLE9BQU8sRUFBRSxnQkFBZ0IsRUFBRSxNQUFNLDhDQUE4QyxDQUFDO0FBQ2hGLE9BQU8sRUFBRSxJQUFJLEVBQUUsTUFBTSxXQUFXLENBQUM7QUFDakMsT0FBTyxFQUFpQixjQUFjLEVBQUUsaUJBQWlCLEVBQUUsZ0JBQWdCLEVBQUUsYUFBYSxFQUFFLE1BQU0sbUNBQW1DLENBQUM7QUFDdEksT0FBTyxFQUFFLFVBQVUsRUFBRSxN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Q3hFLDZEQUE0RDs7Ozs7SUFDNUQsMENBQXlDOzs7OztJQUFFLDhDQUFrQzs7Ozs7SUFDN0UseUNBQXdCOzs7OztJQUFFLDhDQUEyQjs7Ozs7SUFBRSx3REFBaUQiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBDb25maXJtYXRpb25EaWFsb2dTZXJ2aWNlIH0gZnJvbSAnLi8uLi9jb25maXJtYXRpb24tZGlhbG9nL2NvbmZpcm1hdGlvbi1kaWFsb2cuc2VydmljZSc7XHJcbmltcG9ydCB7IENvbmZpZ3VyYXRpb25zZXR1cFNlcnZpY2UgfSBmcm9tICcuLy4uLy4uL3NlcnZpY2VzL3N0YXJ0dXAvY29uZmlndXJhdGlvbnNldHVwLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBGb3JtR3JvdXAsIEZvcm1Db250cm9sLCBGb3JtQnVpbGRlciwgVmFsaWRhdG9ycywgQ29udHJvbFZhbHVlQWNjZXNzb3IsIE5HX1ZBTFVFX0FDQ0VTU09SIH0gZnJvbSAnQGFuZ3VsYXIvZm9ybXMnO1xyXG5pbXBvcnQgeyBNZXNzYWdlU2VydmljZSB9IGZyb20gJy4vLi4vLi4vc2VydmljZXMvdG9hc3Rlci9tZXNzYWdlLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBJUmVxdWVzdCwgRUZpZWxkc1R5cGUsIElEYXRlUHJvcGVydGllcywgSUZpZWxkc0Jhc2VQcm9wZXJ0aWVzLCBJRHJvcGRvd25Qcm9wZXJ0aWVzLCBFTWV0aG9kLCBFQWN0aW9uLCBJQ2hlY2tib3hQcm9wZXJ0aWVzLCBJRm9ybVVwZGF0ZUV2ZW50Rm9ybWF0LCBJQ29kZUxvb2t1cFByb3BlcnRpZXMgfSBmcm9tICcuLy4uLy4uL21vZGVscy9zdGFydHVwL2NvbmZpZ3VyYXRpb24ubW9kZWwnO1xyXG5pbXBvcnQgeyBDb21wb25lbnQsIE9uSW5pdCwgSW5wdXQsIE91dHB1dCwgRXZlbnRFbWl0dGVyLCBWaWV3Q2hpbGQsIEVsZW1lbnRSZWYsIGZvcndhcmRSZWYsIEFmdGVyVmlld0luaXQgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgTWF0UGFnaW5hdG9yLCBNYXRUYWJsZURhdGFTb3VyY2UsIE1hdERpYWxvZywgTUFUX0RJQUxPR19EQVRBLCBNYXRTb3J0IH0gZnJvbSAnQGFuZ3VsYXIvbWF0ZXJpYWwnO1xyXG5pbXBvcnQgeyBhbmltYXRlLCBzdGF0ZSwgc3R5bGUsIHRyYW5zaXRpb24sIHRyaWdnZXIgfSBmcm9tICdAYW5ndWxhci9hbmltYXRpb25zJztcclxuaW1wb3J0IHsgQ3J1ZFRhYmxlU2VydmljZSB9IGZyb20gJy4uLy4uL3NlcnZpY2VzL2NydWQtdGFibGUvY3J1ZC10YWJsZS5zZXJ2aWNlJztcclxuaW1wb3J0IHsgTGlzdCB9IGZyb20gJ2ltbXV0YWJsZSc7XHJcbmltcG9ydCB7IGJhc2VDb2Rlc1BhdGgsIFNlcnZpY2VSZXF1ZXN0LCBiYXNlR3JpZFN0YXRlUGF0aCwgYmFzZVJlc291cmNlUGF0aCwgYmFzZVVzZXJzUGF0aCB9IGZyb20gJy4vLi4vLi4vc2VydmljZS1yZXNvdXJjZS5jb25zdGFudCc7XHJcbmltcG9ydCB7IEh0dHBQYXJhbXMgfSBmcm9tICdAYW5ndWxhci9jb21tb24vaHR0cCc7XHJcbmltcG9ydCB7IEVMb29rdXBUeXBlLCBNb2RlLCBHcmlkTW9kZSwgQ29kZSwgRVVzZXJMb29rdXBPcHRpb25zIH0gZnJvbSAnLi8uLi8uLi9tb2RlbHMvbG9va3VwL2xvb2t1cCc7XHJcbmltcG9ydCB7IENydWRHcmlkSGVscGVyIH0gZnJvbSAnLi8uLi8uLi9oZWxwZXJzL2NydWQtZ3JpZC9jcnVkLWdyaWQtaGVscGVyJztcclxuaW1wb3J0IHsgSGVscGVyIH0gZnJvbSAnLi8uLi8uLi9oZWxwZXJzL2RhdGUvaGVscGVyJztcclxuaW1wb3J0IHsgTG9jYWxTdG9yYWdlU2VydmljZSB9IGZyb20gJ2FuZ3VsYXItMi1sb2NhbC1zdG9yYWdlJztcclxuXHJcbmNvbnN0IFJlc291cmNlUmVxdWVzdDogSVJlcXVlc3QgPSB7XHJcbiAgdXJsOiAnJyxcclxuICBtZXRob2R0eXBlOiBFTWV0aG9kLkdFVFxyXG59O1xyXG5cclxuY29uc3QgR3JpZFN0YXRlUmVxdWVzdDogSVJlcXVlc3QgPSB7XHJcbiAgdXJsOiAnJyxcclxuICBtZXRob2R0eXBlOiBFTWV0aG9kLkdFVFxyXG59O1xyXG5cclxuY29uc3QgVXNlckdyaWRSZXF1ZXN0OiBJUmVxdWVzdCA9IHtcclxuICB1cmw6ICcnLFxyXG4gIG1ldGhvZHR5cGU6IEVNZXRob2QuR0VULFxyXG59O1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6ICdkeGMtY2xhaW1zLWNydWQtdGFibGUnLFxyXG4gIHRlbXBsYXRlVXJsOiAnLi9jcnVkLXRhYmxlLmNvbXBvbmVudC5odG1sJyxcclxuICBzdHlsZVVybHM6IFsnLi9jcnVkLXRhYmxlLmNvbXBvbmVudC5zY3NzJ10sXHJcbiAgcHJvdmlkZXJzOiBbQ3J1ZFRhYmxlU2VydmljZSwge1xyXG4gICAgcHJvdmlkZTogTkdfVkFMVUVfQUNDRVNTT1IsXHJcbiAgICB1c2VFeGlzdGluZzogZm9yd2FyZFJlZigoKSA9PiBBc3N1cmVDcnVkVGFibGVDb21wb25lbnQpLFxyXG4gICAgbXVsdGk6IHRydWVcclxuICB9XSxcclxuICBhbmltYXRpb25zOiBbXHJcbiAgICB0cmlnZ2VyKCdkZXRhaWxFeHBhbmQnLCBbXHJcbiAgICAgIHN0YXRlKCdjb2xsYXBzZWQnLCBzdHlsZSh7IGhlaWdodDogJzBweCcsIG1pbkhlaWdodDogJzAnIH0pKSxcclxuICAgICAgc3RhdGUoJ2V4cGFuZGVkJywgc3R5bGUoeyBoZWlnaHQ6ICcqJyB9KSksXHJcbiAgICAgIHRyYW5zaXRpb24oJ2V4cGFuZGVkIDw9PiBjb2xsYXBzZWQnLCBhbmltYXRlKCcyMjVtcyBjdWJpYy1iZXppZXIoMC40LCAwLjAsIDAuMiwgMSknKSksXHJcbiAgICBdKSxcclxuICBdLFxyXG59KVxyXG5leHBvcnQgY2xhc3MgQXNzdXJlQ3J1ZFRhYmxlQ29tcG9uZW50IGltcGxlbWVudHMgT25Jbml0LCBDb250cm9sVmFsdWVBY2Nlc3NvciwgQWZ0ZXJWaWV3SW5pdCB7XHJcbiAgQElucHV0KCkgZGF0YTogYW55O1xyXG4gIEBJbnB1dCgpIGNvbHVtbnM6IGFueVxyXG4gIEBJbnB1dCgpIGVkaXRhYmxlQ29sdW1uczogTGlzdDxJRmllbGRzQmFzZVByb3BlcnRpZXM+O1xyXG4gIEBJbnB1dCgpIGRhdGVDb2x1bW5zOiBhbnk7XHJcbiAgQElucHV0KCkgcmVxdWlyZWRGaWVsZDogc3RyaW5nW107XHJcbiAgQElucHV0KCkgYWxsb3dwYWdpbmF0aW9uID0gZmFsc2U7XHJcbiAgQElucHV0KCkgcGFnZVNpemVPcHRpb25zOiBbc3RyaW5nXTtcclxuICBASW5wdXQoKSBub3RpZmljYXRpb246IGFueTtcclxuICBASW5wdXQoKSBzZWFyY2hhYmxlOiBib29sZWFuO1xyXG4gIEBJbnB1dCgpIG1heENoYXI6IG51bWJlcjtcclxuICBASW5wdXQoKSBzb3VyY2VSZXF1ZXN0OiBJUmVxdWVzdDtcclxuICBASW5wdXQoKSBkZWxldGVSZXF1ZXN0OiBJUmVxdWVzdDtcclxuICBASW5wdXQoKSBlZGl0UmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgQElucHV0KCkgY3JlYXRlUmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgQElucHV0KCkgYWxsb3dzZXJ2ZXJTaWRlUmVxdWVzdCA9IGZhbHNlO1xyXG4gIEBJbnB1dCgpIGlzQWRkUmVxdWlyZWQgPSBmYWxzZTtcclxuICBASW5wdXQoKSBpc0VkaXRSZXF1aXJlZCA9IGZhbHNlO1xyXG4gIEBJbnB1dCgpIGlzRGVsZXRlUmVxdWlyZWQgPSBmYWxzZTtcclxuICBASW5wdXQoKSB1bmlxdWVJZGVudGlmaWVyID0gJyc7XHJcbiAgQElucHV0KCkgcmVzb3VyY2U6IHsgW2tleTogc3RyaW5nXTogc3RyaW5nIH07XHJcbiAgQElucHV0KCkgZGF0YU5vZGVOYW1lOiBzdHJpbmc7XHJcblxyXG4gIC8vQ2hpbGQgdG8gUGFyZW50XHJcbiAgQE91dHB1dCgpIGFjdGlvbiA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG4gIEBPdXRwdXQoKSBjdXN0b21Db2x1bW5SZW5kZXJlciA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG4gIEBPdXRwdXQoKSBmb3JtQ29udHJvbFVwZGF0ZXIgPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuICBAT3V0cHV0KCkgc3RhdGVDaGFuZ2UgPSBuZXcgRXZlbnRFbWl0dGVyPENvZGU+KCk7XHJcbiAgXHJcblxyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IHN0YXRlKCkge1xyXG4gICAgcmV0dXJuIHRoaXMuZGlzdHJpYnV0aW9uVmFsdWU7XHJcbiAgfVxyXG4gIHNldCBzdGF0ZSh2YWx1ZSkge1xyXG4gICAgdGhpcy5kaXN0cmlidXRpb25WYWx1ZSA9IHZhbHVlO1xyXG4gICAgdGhpcy5zdGF0ZUNoYW5nZS5lbWl0KHZhbHVlKTtcclxuICB9XHJcblxyXG4gIEBWaWV3Q2hpbGQoTWF0UGFnaW5hdG9yLCB7IHN0YXRpYzogZmFsc2UgfSkgcGFnaW5hdG9yOiBNYXRQYWdpbmF0b3I7XHJcbiAgQFZpZXdDaGlsZChNYXRTb3J0LCB7IHN0YXRpYzogZmFsc2UgfSkgc29ydDogTWF0U29ydDtcclxuICBAVmlld0NoaWxkKCdzZWFyY2gnLCB7IHN0YXRpYzogdHJ1ZSB9KSBzZWFyY2hJbnB1dDogYW55O1xyXG4gIFxyXG4gIHB1YmxpYyBjbGFpbXNGb3JtOiBGb3JtR3JvdXA7XHJcbiAgZGlzcGxheWVkQ29sdW1uczogc3RyaW5nW10gPSBudWxsO1xyXG4gIGVkaXRhYmxlRmllbGRzOiBMaXN0PElGaWVsZHNCYXNlUHJvcGVydGllcz4gPSBMaXN0KCk7XHJcbiAgZGF0ZUZpZWxkcyA9IFtdO1xyXG4gIHBhZ2luYXRpb25PcHRpb25zID0gW107XHJcbiAgazogbnVtYmVyO1xyXG4gIHJvd0RhdGE6IGFueTtcclxuICBpc1NlYXJjaGFibGU6IGJvb2xlYW47XHJcbiAgc2VsZWN0ZWRSb3dJbmRleDogbnVtYmVyID0gLTE7XHJcbiAgbWF4Q2hhcnNJbkNvbHVtbjogbnVtYmVyO1xyXG4gIG1lc3NhZ2U6IHN0cmluZztcclxuICBpc0VuYWJsZWQ6IGJvb2xlYW47XHJcbiAgZXhwYW5kZWRFbGVtZW50ID0gbnVsbDtcclxuICBsb2FkZWQgPSBmYWxzZTtcclxuICBkYXRhU291cmNlID0gbmV3IE1hdFRhYmxlRGF0YVNvdXJjZShudWxsKTtcclxuICBmaWVsZHNUeXBlID0gRUZpZWxkc1R5cGU7XHJcbiAgZ2xvYmFsUmVzb3VyY2U6IHsgW2tleTogc3RyaW5nXTogc3RyaW5nIH07XHJcbiAgaXNVblNhdmVkRGF0YSA9IGZhbHNlO1xyXG4gIGdyaWRTdGF0ZVJlcXVlc3Q6IElSZXF1ZXN0ID0gR3JpZFN0YXRlUmVxdWVzdDtcclxuICB1c2VyR3JpZFN0YXRlUmVxdWVzdDogSVJlcXVlc3QgPSBHcmlkU3RhdGVSZXF1ZXN0O1xyXG4gIHJlc291cmNlUmVxdWVzdDogSVJlcXVlc3QgPSBSZXNvdXJjZVJlcXVlc3Q7XHJcbiAgbG9va3VwUmVzb3VyY2VSZXF1ZXN0OiBJUmVxdWVzdCA9IFJlc291cmNlUmVxdWVzdDtcclxuICBsb29rdXBNb2RlID0gTW9kZTtcclxuICBHcmlkTW9kZVZhbHVlcyA9IEdyaWRNb2RlO1xyXG4gIGxvb2t1cFR5cGUgPSBFTG9va3VwVHlwZTtcclxuICBkaXN0cmlidXRpb25WYWx1ZTogQ29kZSA9IHsgaWQ6IDAsIGRlc2M6ICcnLCBzaG9ydENvZGU6ICcnLCB0YWJsZTogJycgfTtcclxuICBpc0VkaXRGb3JtID0gZmFsc2U7XHJcbiAgb2JqRGF0YVRvRW1pdDogSUZvcm1VcGRhdGVFdmVudEZvcm1hdDtcclxuICBmaWVsZE9wdGlvbnM6IExpc3Q8SUZpZWxkc0Jhc2VQcm9wZXJ0aWVzPiA9IExpc3QoKTtcclxuICB0YWJsZUhlaWdodDpzdHJpbmc7XHJcbiAgc2F2ZUljb25OYW1lOnN0cmluZztcclxuICB1bmlxdWVDb2x1bW46c3RyaW5nO1xyXG4gIHVzZXJHcmlkUmVxdWVzdCA9IFVzZXJHcmlkUmVxdWVzdDtcclxuICB1c2VyTmFtZTpzdHJpbmc7XHJcblxyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgZmI6IEZvcm1CdWlsZGVyLCBwdWJsaWMgZGlhbG9nOiBNYXREaWFsb2csXHJcbiAgICBwcml2YXRlIGhlbHBlcjogQ3J1ZFRhYmxlU2VydmljZSwgcHJpdmF0ZSBtZXNzYWdlU2VydmljZTogTWVzc2FnZVNlcnZpY2UsXHJcbiAgICBwcml2YXRlIGNvbmZpcm1hdGlvbkRpYWxvZ1NlcnZpY2U6IENvbmZpcm1hdGlvbkRpYWxvZ1NlcnZpY2UsXHJcbiAgICBwcml2YXRlIGNvbmZpZzogQ29uZmlndXJhdGlvbnNldHVwU2VydmljZSwgcHJpdmF0ZSBjcnVkSGVscGVyOiBDcnVkR3JpZEhlbHBlciwgXHJcbiAgICBwcml2YXRlIGVsUmVmOkVsZW1lbnRSZWYsIHByaXZhdGUgZGF0ZUhlbHBlciA6IEhlbHBlciwgcHJpdmF0ZSBfbG9jYWxTdG9yYWdlU2VydmljZTogTG9jYWxTdG9yYWdlU2VydmljZSkge1xyXG4gICAgdGhpcy51c2VyTmFtZSA9IHRoaXMuX2xvY2FsU3RvcmFnZVNlcnZpY2UuZ2V0KCd1c2VyTmFtZScpO1xyXG5cclxuICAgIGxldCB1cmwgPSAnJztcclxuICAgIGxldCBzZXJ2ZXIgPSAnJztcclxuICAgIHNlcnZlciA9IHRoaXMuY29uZmlnLmdldFNlcnZlcihTZXJ2aWNlUmVxdWVzdC5SRVNPVVJDRVNFUlZFUiwgdGhpcy5jb25maWcuY29uZmlnc2VydmljZSk7XHJcbiAgICB1cmwgPSBzZXJ2ZXIgKyAnLycgKyBiYXNlR3JpZFN0YXRlUGF0aC5yZXBsYWNlKCd7Z3JpZGlkfScsICdjb2RlbG9va3VwdGV4dG5ldycpO1xyXG4gICAgdGhpcy5ncmlkU3RhdGVSZXF1ZXN0LnVybCA9IHVybDtcclxuXHJcbiAgICB1cmw9JydcclxuICAgIHVybCA9IHNlcnZlciArICcvJyArIGJhc2VHcmlkU3RhdGVQYXRoLnJlcGxhY2UoJ3tncmlkaWR9JywgJ3VzZXJsb29rdXB0ZXh0bmV3Jyk7XHJcbiAgICB0aGlzLnVzZXJHcmlkU3RhdGVSZXF1ZXN0LnVybCA9IHVybDtcclxuXHJcbiAgICB1cmwgPSAnJztcclxuICAgIHNlcnZlciA9IHRoaXMuY29uZmlnLmdldFNlcnZlcihTZXJ2aWNlUmVxdWVzdC5SRVNPVVJDRVNFUlZFUiwgdGhpcy5jb25maWcuY29uZmlnc2VydmljZSk7XHJcbiAgICB1cmwgPSBzZXJ2ZXIgKyAnLycgKyBiYXNlUmVzb3VyY2VQYXRoLnJlcGxhY2UoJ3twYWdlaWR9JywgJzkxMTInKTtcclxuICAgIHRoaXMucmVzb3VyY2VSZXF1ZXN0LnVybCA9IHVybDtcclxuXHJcbiAgICB1cmwgPSAnJztcclxuICAgIHVybCA9IHNlcnZlciArICcvJyArIGJhc2VSZXNvdXJjZVBhdGgucmVwbGFjZSgne3BhZ2VpZH0nLCAnNTU5Jyk7XHJcbiAgICB0aGlzLmxvb2t1cFJlc291cmNlUmVxdWVzdC51cmwgPSB1cmw7XHJcblxyXG4gICAgdXJsID0gJyc7XHJcbiAgICBzZXJ2ZXIgPSB0aGlzLmNvbmZpZy5nZXRTZXJ2ZXIoU2VydmljZVJlcXVlc3QuUkVTT1VSQ0VTRVJWRVIsIHRoaXMuY29uZmlnLmNvbmZpZ3NlcnZpY2UpO1xyXG4gICAgdXJsID0gc2VydmVyICsgJy8nICsgYmFzZVVzZXJzUGF0aDtcclxuICAgIHRoaXMudXNlckdyaWRSZXF1ZXN0LnVybCA9IHVybDtcclxuICAgIHRoaXMudXNlckdyaWRSZXF1ZXN0LnBhcmFtcyA9IG5ldyBIdHRwUGFyYW1zKClcclxuICAgICAgLnNldCgnc3RhcnQnLCAnMCcpXHJcbiAgfVxyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICAgIHRoaXMuaXNTZWFyY2hhYmxlID0gdGhpcy5zZWFyY2hhYmxlOyAvLyBzZWFyY2hcclxuICAgIHRoaXMubWF4Q2hhcnNJbkNvbHVtbiA9IHRoaXMubWF4Q2hhcjsgLy8gbWF4aW11bSBjaGFyYXRjdGVycyBpbiBhIGNvbHVtblxyXG4gICAgdGhpcy5kYXRhU291cmNlLmRhdGEgPSBbXTtcclxuICAgIHRoaXMuZ2xvYmFsUmVzb3VyY2UgPSB0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlLlJlc291cmNlO1xyXG4gICAgdGhpcy5zYXZlSWNvbk5hbWUgPSB0aGlzLmNyZWF0ZVJlcXVlc3QgPyAnc2F2ZScgOiAnZG9uZSc7XHJcbiAgICB0aGlzLnVuaXF1ZUNvbHVtbiA9IHRoaXMudW5pcXVlSWRlbnRpZmllcjtcclxuICB9XHJcblxyXG4gIG5nQWZ0ZXJWaWV3SW5pdCgpIHtcclxuICAgIHRoaXMuZGF0YVNvdXJjZS5wYWdpbmF0b3IgPSB0aGlzLnBhZ2luYXRvcjtcclxuICAgIHRoaXMuZGF0YVNvdXJjZS5zb3J0ID0gdGhpcy5zb3J0O1xyXG4gIH1cclxuXHJcbiAgcmVsb2FkID0gKCkgPT4ge1xyXG4gICAgdGhpcy5iaW5kT3B0aW9ucygpO1xyXG4gIH1cclxuXHJcbiAgLy8gU2VhcmNoXHJcbiAgYXBwbHlGaWx0ZXIoZmlsdGVyVmFsdWU6IHN0cmluZykge1xyXG4gICAgdGhpcy5kYXRhU291cmNlLmZpbHRlciA9IGZpbHRlclZhbHVlLnRyaW0oKS50b0xvd2VyQ2FzZSgpO1xyXG4gIH1cclxuXHJcbiAgc2V0RGF0YVNvdXJjZUF0dHJpYnV0ZXMgPSAoKSA9PiB7XHJcbiAgICB0aGlzLmRhdGFTb3VyY2Uuc29ydCA9IHRoaXMuc29ydDtcclxuICB9XHJcblxyXG4gIG9wZW5FZGl0KHJvd0RhdGE6IGFueSwgaTogbnVtYmVyKSB7XHJcbiAgICB0aGlzLmsgPSBpO1xyXG4gICAgdGhpcy5oaWdobGlnaHQocm93RGF0YSk7XHJcbiAgfVxyXG5cclxuICBjbG9zZUVkaXQocm93RGF0YTogYW55KSB7XHJcbiAgICB0aGlzLmsgPSAtMTtcclxuICAgIHRoaXMuc2VsZWN0ZWRSb3dJbmRleCA9IC0xO1xyXG4gIH1cclxuXHJcbiAgZm9ybWF0RGF0ZShkYXRlKSB7XHJcbiAgICB2YXIgbW9udGhOYW1lcyA9IFtcIkphbnVhcnlcIiwgXCJGZWJydWFyeVwiLCBcIk1hcmNoXCIsIFwiQXByaWxcIiwgXCJNYXlcIiwgXCJKdW5lXCIsIFwiSnVseVwiLCBcIkF1Z3VzdFwiLCBcIlNlcHRlbWJlclwiLCBcIk9jdG9iZXJcIiwgXCJOb3ZlbWJlclwiLCBcIkRlY2VtYmVyXCJdO1xyXG4gICAgdmFyIGRheSA9IGRhdGUuZ2V0RGF0ZSgpO1xyXG4gICAgdmFyIG1vbnRoSW5kZXggPSBkYXRlLmdldE1vbnRoKCk7XHJcbiAgICB2YXIgeWVhciA9IGRhdGUuZ2V0RnVsbFllYXIoKTtcclxuICAgIHJldHVybiB5ZWFyICsgJy0nICsgW21vbnRoSW5kZXggKyAxXSArICctJyArIGRheTtcclxuICB9XHJcblxyXG4gIGRvbmVFZGl0KHJvd0RhdGE6IGFueSkge1xyXG4gICAgZm9yIChsZXQgcHJvcCBpbiByb3dEYXRhKSB7XHJcbiAgICAgIGlmIChyb3dEYXRhW3Byb3BdIGluc3RhbmNlb2YgRGF0ZSkge1xyXG4gICAgICAgIHJvd0RhdGFbcHJvcF0gPSB0aGlzLmZvcm1hdERhdGUocm93RGF0YVtwcm9wXSlcclxuICAgICAgfVxyXG4gICAgfVxyXG4gICAgcm93RGF0YVtcIm9wZXJhdGlvblwiXSA9ICd1cGRhdGVkJztcclxuICAgIHRoaXMuYWN0aW9uLmVtaXQocm93RGF0YSk7XHJcbiAgfVxyXG5cclxuICBvcGVuRGlhbG9nKHJvd0RhdGE6IGFueSk6IHZvaWQge1xyXG5cclxuICAgIC8vIGNvbnN0IGRpYWxvZ1JlZiA9IHRoaXMuZGlhbG9nLm9wZW4oRGlhbG9nQ29tcG9uZW50LCB7XHJcbiAgICAvLyAgIHdpZHRoOiByb3dEYXRhID09PSAnYWRkJyA/ICczMDBweCcgOiAnMjUwcHgnLFxyXG4gICAgLy8gICBkYXRhOiByb3dEYXRhID09PSAnYWRkJyA/IHsgJ2NvbHVtbnMnOiB0aGlzLmNvbHVtbnMsICdkYXRlRmllbGRzJzogdGhpcy5kYXRlQ29sdW1ucyB9IDogcm93RGF0YVxyXG4gICAgLy8gfSk7XHJcblxyXG4gICAgLy8gZGlhbG9nUmVmLmFmdGVyQ2xvc2VkKCkuc3Vic2NyaWJlKHJlc3VsdCA9PiB7XHJcblxyXG4gICAgLy8gICBpZiAocmVzdWx0LmRhdGEgJiYgcmVzdWx0LmRhdGEub3BlcmF0aW9uID09PSAnZGVsZXRlZCcpIHsgLy9kb25lRGVsZXRlXHJcblxyXG4gICAgLy8gICAgIHRoaXMuYWN0aW9uLmVtaXQocmVzdWx0LmRhdGEpO1xyXG4gICAgLy8gICAgIHRoaXMucmVtb3ZlRnJvbUFycmF5KHJlc3VsdC5kYXRhKVxyXG5cclxuICAgIC8vICAgICBpZiAodGhpcy5ub3RpZmljYXRpb24gJiYgdGhpcy5ub3RpZmljYXRpb24ubGVuZ3RoID4gMClcclxuICAgIC8vICAgICAgIHRoaXMuVUlfbm90aWZpY2F0aW9ucyh0aGlzLm5vdGlmaWNhdGlvblswXSwgdGhpcy5ub3RpZmljYXRpb25bMV0pO1xyXG4gICAgLy8gICAgIGVsc2VcclxuICAgIC8vICAgICAgIHRoaXMuVUlfbm90aWZpY2F0aW9ucygnJywgJ0RlbGV0ZSBhY3Rpb24gY29tcGxldGVkIScpOy8vIGRlZmF1bHQgZGVsZXRlIG5vdGlmaWNhdGlvblxyXG4gICAgLy8gICB9XHJcblxyXG4gICAgLy8gICBpZiAocmVzdWx0LmRhdGEgJiYgcmVzdWx0LmRhdGEub3BlcmF0aW9uID09PSAnYWRkZWQnKSB7IC8vZG9uZUFkZFxyXG5cclxuICAgIC8vICAgICB0aGlzLmFjdGlvbi5lbWl0KHJlc3VsdC5kYXRhKTtcclxuXHJcbiAgICAvLyAgICAgaWYgKHRoaXMubm90aWZpY2F0aW9uICYmIHRoaXMubm90aWZpY2F0aW9uLmxlbmd0aCA+IDApXHJcbiAgICAvLyAgICAgICB0aGlzLlVJX25vdGlmaWNhdGlvbnModGhpcy5ub3RpZmljYXRpb25bMF0sIHRoaXMubm90aWZpY2F0aW9uWzFdKTtcclxuICAgIC8vICAgICBlbHNlXHJcbiAgICAvLyAgICAgICB0aGlzLlVJX25vdGlmaWNhdGlvbnMoJycsICdBZGQgYWN0aW9uIGNvbXBsZXRlZCEnKTsvLyBkZWZhdWx0IGFkZCBub3RpZmljYXRpb25cclxuICAgIC8vICAgfVxyXG4gICAgLy8gfSk7XHJcbiAgfVxyXG5cclxuICByZW1vdmVGcm9tQXJyYXkoZWxlbWVudFRvQmVEZWxldGVkOiBzdHJpbmcpIHtcclxuICAgIGNvbnN0IGluZGV4OiBudW1iZXIgPSB0aGlzLmRhdGEuaW5kZXhPZihlbGVtZW50VG9CZURlbGV0ZWQpO1xyXG4gICAgaWYgKGluZGV4ICE9PSAtMSkge1xyXG4gICAgICB0aGlzLmRhdGEuc3BsaWNlKGluZGV4LCAxKTtcclxuICAgICAgdGhpcy5kYXRhU291cmNlLmRhdGEgPSB0aGlzLmRhdGE7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICAvLyBIaWdobGlnaHQgcm93IG9uIGVkaXQgY2xpY2tcclxuICBoaWdobGlnaHQocm93KSB7XHJcbiAgICB0aGlzLnNlbGVjdGVkUm93SW5kZXggPSByb3cuaWQ7XHJcbiAgfVxyXG5cclxuICB3cml0ZVZhbHVlKHZhbDogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLmRpc3BsYXllZENvbHVtbnMgPSB0aGlzLmNvbHVtbnM7XHJcbiAgICB0aGlzLmVkaXRhYmxlRmllbGRzID0gdGhpcy5lZGl0YWJsZUNvbHVtbnM7XHJcbiAgICB0aGlzLmNsYWltc0Zvcm0gPSB0aGlzLmZiLmdyb3VwKHt9KTtcclxuICAgIGlmICh0aGlzLnNvdXJjZVJlcXVlc3QpIHtcclxuICAgICAgdGhpcy5nZXREYXRhKCk7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLmRhdGEgPSB2YWw7XHJcbiAgICAgIHRoaXMuZGF0YVNvdXJjZS5kYXRhID0gWy4uLnRoaXMuZGF0YV07XHJcbiAgICAgIHRoaXMucGFnaW5hdGlvbk9wdGlvbnMgPSB0aGlzLnBhZ2VTaXplT3B0aW9uczsgLy8gcGFnZSBzaXplIG9wdGlvbnNcclxuICAgICAgdGhpcy5sb2FkZWQgPSB0cnVlO1xyXG4gICAgICB0aGlzLnRhYmxlSGVpZ2h0ID0gdGhpcy5jcnVkSGVscGVyLmNhbGN1bGF0ZVRhYmxlSGVpZ2h0KHRoaXMuZGF0YVNvdXJjZS5kYXRhKTtcclxuICAgIH1cclxuICAgIHRoaXMuZmllbGRPcHRpb25zID0gdGhpcy5lZGl0YWJsZUZpZWxkcy5tYXAob2JqID0+ICh7Li4ub2JqfSkpO1xyXG4gIH1cclxuXHJcbiAgcmVnaXN0ZXJPbkNoYW5nZShmbjogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLm9uQ2hhbmdlUmVnaXN0ZXIgPSBmbjtcclxuICB9XHJcblxyXG4gIHJlZ2lzdGVyT25Ub3VjaGVkKGZuOiBhbnkpOiB2b2lkIHsgfVxyXG5cclxuICBvbkNoYW5nZVJlZ2lzdGVyID0gKHZhbCkgPT4geyB9XHJcblxyXG4gIGFkZFJvdyA9ICgpID0+IHtcclxuICAgIGlmICh0aGlzLmlzQWRkUmVxdWlyZWQpIHtcclxuICAgICAgXHJcbiAgICAgIHRoaXMuaXNFZGl0Rm9ybSA9IGZhbHNlO1xyXG4gICAgICBpZiAoT2JqZWN0LmtleXModGhpcy5jbGFpbXNGb3JtLmNvbnRyb2xzKS5sZW5ndGgpIHtcclxuICAgICAgICByZXR1cm47XHJcbiAgICAgIH1cclxuXHJcbiAgICAgIGxldCBjcnVkRm9ybU1vZGVsID0ge307XHJcbiAgICAgIGNydWRGb3JtTW9kZWxbdGhpcy51bmlxdWVJZGVudGlmaWVyXSA9IFwiXCI7XHJcbiAgICAgIHRoaXMuY2xhaW1zRm9ybSA9IHRoaXMuZmIuZ3JvdXAoe30pO1xyXG4gICAgICB0aGlzLmVkaXRhYmxlRmllbGRzLmZvckVhY2goKGNvbCkgPT4ge1xyXG4gICAgICAgIGlmIChjb2wgJiYgY29sLm5hbWUudG9Mb3dlckNhc2UoKSAhPT0gJ2FjdGlvbicgJiYgY29sLnZpc2libGUgIT0gZmFsc2UpIHtcclxuICAgICAgICAgIGlmIChjb2wgJiYgY29sLm5hbWUudG9Mb3dlckNhc2UoKSA9PT0gdGhpcy51bmlxdWVJZGVudGlmaWVyLnRvTG93ZXJDYXNlKCkpIHtcclxuICAgICAgICAgICAgY3J1ZEZvcm1Nb2RlbFtjb2wudmFsdWVQcm9wZXJ0eV0gPSAwO1xyXG4gICAgICAgICAgICB0aGlzLmNsYWltc0Zvcm0uYWRkQ29udHJvbChjb2wubmFtZSwgbmV3IEZvcm1Db250cm9sKDAsXHJcbiAgICAgICAgICAgICAgKGNvbC5yZXF1aXJlZCAmJiBjb2wucmVxdWlyZWQgPT0gdHJ1ZSkgPyBWYWxpZGF0b3JzLnJlcXVpcmVkIDogbnVsbCkpO1xyXG4gICAgICAgICAgfSBlbHNlIHtcclxuICAgICAgICAgICAgY3J1ZEZvcm1Nb2RlbFtjb2wubmFtZV0gPSAnJztcclxuICAgICAgICAgICAgaWYgKGNvbC5maWVsZFR5cGUgPT0gdGhpcy5maWVsZHNUeXBlLmRyb3Bkb3duKSB7XHJcbiAgICAgICAgICAgICAgY3J1ZEZvcm1Nb2RlbFsoY29sIGFzIElEcm9wZG93blByb3BlcnRpZXMpLnZpZXdWYWx1ZV0gPSAnJztcclxuICAgICAgICAgICAgICB0aGlzLmNsYWltc0Zvcm0uYWRkQ29udHJvbChjb2wubmFtZSwgbmV3IEZvcm1Db250cm9sKChjb2wgYXMgSURyb3Bkb3duUHJvcGVydGllcykub3B0aW9ucy5sZW5ndGggPCAxID8gJycgOiAgKGNvbCBhcyBJRHJvcGRvd25Qcm9wZXJ0aWVzKS5vcHRpb25zWzBdLnZhbHVlLFxyXG4gICAgICAgICAgICAgIChjb2wucmVxdWlyZWQgJiYgY29sLnJlcXVpcmVkID09IHRydWUpID8gVmFsaWRhdG9ycy5yZXF1aXJlZCA6IG51bGwpKTtcclxuICAgICAgICAgICAgICBcclxuICAgICAgICAgICAgICBpZigoY29sIGFzIElEcm9wZG93blByb3BlcnRpZXMpLmlzQXBwbHlDaGFuZ2VFdmVudCl7XHJcbiAgICAgICAgICAgICAgICBjb25zdCBjb250cm9sID0gY29sIGFzIElEcm9wZG93blByb3BlcnRpZXM7XHJcbiAgICAgICAgICAgICAgICBjb25zdCBmb3JtQ29udHJvbFVwZGF0ZXIgPSB0aGlzLmZvcm1Db250cm9sVXBkYXRlcjtcclxuICAgICAgICAgICAgICAgIHRoaXMuY2xhaW1zRm9ybS5nZXQoY29sLm5hbWUpLnZhbHVlQ2hhbmdlcy5zdWJzY3JpYmUoKGRhdGEpID0+IHtcclxuICAgICAgICAgICAgICAgICAgdGhpcy5vbkNoYW5nZVJlZ2lzdGVyKHRoaXMuZGF0YVNvdXJjZS5kYXRhKTtcclxuICAgICAgICAgICAgICAgICAgZm9ybUNvbnRyb2xVcGRhdGVyLmVtaXQoe2FjdGlvbiA6IEVBY3Rpb24uQ0hBTkdFLCBjb2x1bW5zIDogdGhpcy5lZGl0YWJsZUZpZWxkcywgZGF0YSA6IGRhdGEsIGNvbnRyb2w6IGNvbnRyb2wsIGZvcm0gOiB0aGlzLmNsYWltc0Zvcm0gfSk7XHJcbiAgICAgICAgICAgICAgICB9KTtcclxuICAgICAgICAgICAgICB9XHJcblxyXG4gICAgICAgICAgICB9ZWxzZSBpZihjb2wuZmllbGRUeXBlID09IHRoaXMuZmllbGRzVHlwZS5jaGVja2JveCl7XHJcbiAgICAgICAgICAgICAgdGhpcy5jbGFpbXNGb3JtLmFkZENvbnRyb2woY29sLm5hbWUsIG5ldyBGb3JtQ29udHJvbCgoY29sIGFzIElDaGVja2JveFByb3BlcnRpZXMpLmNoZWNrZWQsXHJcbiAgICAgICAgICAgICAgKGNvbC5yZXF1aXJlZCAmJiBjb2wucmVxdWlyZWQgPT0gdHJ1ZSkgPyBWYWxpZGF0b3JzLnJlcXVpcmVkIDogbnVsbCkpO1xyXG4gICAgICAgICAgICB9ZWxzZSBpZihjb2wuZmllbGRUeXBlID09IHRoaXMuZmllbGRzVHlwZS5jb2RlTG9va3VwIHx8IGNvbC5maWVsZFR5cGUgPT0gdGhpcy5maWVsZHNUeXBlLnVzZXJMb29rdXApe1xyXG4gICAgICAgICAgICAgIGNydWRGb3JtTW9kZWxbY29sLm5hbWVdID0ge307XHJcbiAgICAgICAgICAgICAgdGhpcy5jbGFpbXNGb3JtLmFkZENvbnRyb2woY29sLm5hbWUsIG5ldyBGb3JtQ29udHJvbChjcnVkRm9ybU1vZGVsW2NvbC5uYW1lXSxcclxuICAgICAgICAgICAgICAoY29sLnJlcXVpcmVkICYmIGNvbC5yZXF1aXJlZCA9PSB0cnVlKSA/IFZhbGlkYXRvcnMucmVxdWlyZWQgOiBudWxsKSk7XHJcblxyXG4gICAgICAgICAgICAgIGlmKChjb2wgYXMgSUNvZGVMb29rdXBQcm9wZXJ0aWVzKS5pc0FwcGx5Q2hhbmdlRXZlbnQpe1xyXG4gICAgICAgICAgICAgICAgY29uc3QgY29udHJvbCA9IGNvbCBhcyBJQ29kZUxvb2t1cFByb3BlcnRpZXM7XHJcbiAgICAgICAgICAgICAgICBjb25zdCBmb3JtQ29udHJvbFVwZGF0ZXIgPSB0aGlzLmZvcm1Db250cm9sVXBkYXRlcjtcclxuICAgICAgICAgICAgICAgIHRoaXMuY2xhaW1zRm9ybS5nZXQoY29sLm5hbWUpLnZhbHVlQ2hhbmdlcy5zdWJzY3JpYmUoKGRhdGEpID0+IHtcclxuICAgICAgICAgICAgICAgICAgdGhpcy5vbkNoYW5nZVJlZ2lzdGVyKHRoaXMuZGF0YVNvdXJjZS5kYXRhKTtcclxuICAgICAgICAgICAgICAgICAgZm9ybUNvbnRyb2xVcGRhdGVyLmVtaXQoe2FjdGlvbiA6IEVBY3Rpb24uQ0hBTkdFLCBjb2x1bW5zIDogdGhpcy5lZGl0YWJsZUZpZWxkcywgZGF0YSA6IGRhdGEsIGNvbnRyb2w6IGNvbnRyb2wsIGZvcm0gOiB0aGlzLmNsYWltc0Zvcm0gfSk7XHJcbiAgICAgICAgICAgICAgICB9KTtcclxuICAgICAgICAgICAgICB9XHJcblxyXG4gICAgICAgICAgICB9ZWxzZXtcclxuICAgICAgICAgICAgICB0aGlzLmNsYWltc0Zvcm0uYWRkQ29udHJvbChjb2wubmFtZSwgbmV3IEZvcm1Db250cm9sKCcnLFxyXG4gICAgICAgICAgICAgIChjb2wucmVxdWlyZWQgJiYgY29sLnJlcXVpcmVkID09IHRydWUpID8gVmFsaWRhdG9ycy5yZXF1aXJlZCA6IG51bGwpKTtcclxuICAgICAgICAgICAgfVxyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuICAgICAgfSk7XHJcbiAgICAgIHRoaXMucmVnaXN0ZXJGb3JtVmFsdWVDaGFuZ2UodGhpcy5jbGFpbXNGb3JtKTtcclxuICAgICAgY29uc3QgZGF0YSA9IHRoaXMuZGF0YVNvdXJjZS5kYXRhO1xyXG4gICAgICBkYXRhLnVuc2hpZnQoY3J1ZEZvcm1Nb2RlbCk7XHJcblxyXG4gICAgICB0aGlzLmV4cGFuZGVkRWxlbWVudCA9IGNydWRGb3JtTW9kZWw7XHJcbiAgICAgIHRoaXMuZGF0YVNvdXJjZS5kYXRhID0gWy4uLmRhdGFdO1xyXG4gICAgICB0aGlzLnRhYmxlSGVpZ2h0ID0gdGhpcy5jcnVkSGVscGVyLmNhbGN1bGF0ZUZvcm1IZWlnaHQodHJ1ZSwgdGhpcy50YWJsZUhlaWdodCk7XHJcbiAgICB9XHJcbiAgICB0aGlzLnNldEZvY3VzKCk7XHJcbiAgfVxyXG4gIFxyXG4gIGRlbGV0ZVJvdyA9IChyb3cpID0+IHtcclxuICAgIGlmKHRoaXMuZGVsZXRlUmVxdWVzdCl7XHJcbiAgICAgIGNvbnN0IG9wdGlvbnMgPSB7XHJcbiAgICAgICAgdGl0bGU6IHRoaXMuY29uZmlnLmNvbmZpZ3NlcnZpY2UuUmVzb3VyY2UuZGVsZXRlVGl0bGUsXHJcbiAgICAgICAgbWVzc2FnZTogdGhpcy5jb25maWcuY29uZmlnc2VydmljZS5SZXNvdXJjZS5jb25maXJtRGVsZXRlTXNnLFxyXG4gICAgICAgIGNhbmNlbFRleHQ6IHRoaXMuY29uZmlnLmNvbmZpZ3NlcnZpY2UuUmVzb3VyY2UuY2FuY2VsQnV0dG9uVGV4dCxcclxuICAgICAgICBjb25maXJtVGV4dDogdGhpcy5jb25maWcuY29uZmlnc2VydmljZS5SZXNvdXJjZS5jb25maXJtVGl0bGVcclxuICAgICAgfTtcclxuICAgICAgdGhpcy5jb25maXJtYXRpb25EaWFsb2dTZXJ2aWNlLmNvbmZpcm0ob3B0aW9ucyk7XHJcbiAgICAgIHRoaXMuY29uZmlybWF0aW9uRGlhbG9nU2VydmljZS5jb25maXJtZWQoKS5zdWJzY3JpYmUoY29uZmlybWVkID0+IHtcclxuICAgICAgICBpZiAoY29uZmlybWVkKSB7XHJcbiAgICAgICAgICB0aGlzLmhlbHBlci5kZWxldGVEYXRhKHRoaXMuZGVsZXRlUmVxdWVzdCwgdGhpcy51bmlxdWVJZGVudGlmaWVyLCByb3cpLnN1YnNjcmliZSgocmVzcG9uc2UpID0+IHtcclxuICAgICAgICAgICAgaWYocmVzcG9uc2UgPT0gdHJ1ZSl7XHJcbiAgICAgICAgICAgICAgdGhpcy5yZW1vdmVSb3dGcm9tRGF0YVNvdXJjZShyb3cpO1xyXG4gICAgICAgICAgICAgIHRoaXMuZGF0YSA9IFsuLi50aGlzLmRhdGFTb3VyY2UuZGF0YV07XHJcbiAgICAgICAgICAgICAgdGhpcy50YWJsZUhlaWdodCA9IHRoaXMuY3J1ZEhlbHBlci5jYWxjdWxhdGVUYWJsZUhlaWdodCh0aGlzLmRhdGFTb3VyY2UuZGF0YSk7XHJcbiAgICAgICAgICAgICAgdGhpcy5tZXNzYWdlU2VydmljZS5TdWNjZXNzKHRoaXMucmVzb3VyY2UuZGVsZXRlU3VjY2Vzcyk7XHJcbiAgICAgICAgICAgICAgdGhpcy5zZWFyY2hJbnB1dC5uYXRpdmVFbGVtZW50LmZvY3VzKCk7XHJcbiAgICAgICAgICAgIH1lbHNle1xyXG4gICAgICAgICAgICAgIHRoaXMubWVzc2FnZVNlcnZpY2UuRXJyb3IocmVzcG9uc2UpO1xyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICB9KTtcclxuICAgICAgICB9XHJcbiAgICAgIH0pO1xyXG4gICAgfWVsc2V7XHJcbiAgICAgIHRoaXMucmVtb3ZlUm93RnJvbURhdGFTb3VyY2Uocm93KTtcclxuICAgICAgdGhpcy50YWJsZUhlaWdodCA9IHRoaXMuY3J1ZEhlbHBlci5jYWxjdWxhdGVUYWJsZUhlaWdodCh0aGlzLmRhdGFTb3VyY2UuZGF0YSk7XHJcbiAgICAgIHRoaXMub25DaGFuZ2VSZWdpc3Rlcih0aGlzLmRhdGFTb3VyY2UuZGF0YSk7XHJcbiAgICAgIC8vIEFmdGVyIERlbGV0ZSBFdmVudCBFbWl0dGVyXHJcbiAgICAgIHRoaXMuZm9ybUNvbnRyb2xVcGRhdGVyLmVtaXQoe2FjdGlvbiA6IEVBY3Rpb24uREVMRVRFLCBjb2x1bW5zIDogdGhpcy5lZGl0YWJsZUZpZWxkcywgZGF0YSA6IHJvd30pO1xyXG4gICAgICB0aGlzLnNlYXJjaElucHV0Lm5hdGl2ZUVsZW1lbnQuZm9jdXMoKTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIHByaXZhdGUgcmVtb3ZlUm93RnJvbURhdGFTb3VyY2UgPSAocm93KSA9PiB7XHJcbiAgICBjb25zdCBpbmRleCA9IHRoaXMuZGF0YVNvdXJjZS5kYXRhLmluZGV4T2Yocm93KTtcclxuICAgIHRoaXMuZGF0YVNvdXJjZS5kYXRhLnNwbGljZShpbmRleCwgMSk7XHJcbiAgICBjb25zdCBkYXRhID0gdGhpcy5kYXRhU291cmNlLmRhdGE7XHJcbiAgICB0aGlzLmRhdGFTb3VyY2UuZGF0YSA9IFsuLi5kYXRhXTtcclxuICB9XHJcblxyXG4gIG9uQ2hhbmdlKGU6RXZlbnQsIHZhbHVlOmFueSl7ICB9XHJcblxyXG4gIHJvd3NhdmUgPSAocm93KSA9PiB7XHJcbiAgICBpZiAodGhpcy5jbGFpbXNGb3JtLmludmFsaWQpIHtcclxuICAgICAgT2JqZWN0LnZhbHVlcyh0aGlzLmNsYWltc0Zvcm0uY29udHJvbHMpLmZvckVhY2goY29udHJvbCA9PiB7XHJcbiAgICAgICAgaWYoY29udHJvbC5lcnJvcnMgJiYgY29udHJvbC5lcnJvcnMucmVxdWlyZWQpXHJcbiAgICAgICAgICBjb250cm9sLm1hcmtBc1RvdWNoZWQoKTtcclxuICAgICAgfSk7XHJcbiAgICAgIHJldHVybiBmYWxzZTtcclxuICAgIH1cclxuICAgIC8vIEJlZm9yIFNhdmUgRXZlbnQgRW1pdHRlclxyXG4gICAgbGV0IG9iakRhdGFUb0VtaXQgOiBJRm9ybVVwZGF0ZUV2ZW50Rm9ybWF0ICA9IHtcclxuICAgICAgYWN0aW9uIDogRUFjdGlvbi5CRUZPUkVTQVZFLCBcclxuICAgICAgY29sdW1ucyA6IHRoaXMuZWRpdGFibGVGaWVsZHMsIFxyXG4gICAgICBkYXRhIDogdGhpcy5jbGFpbXNGb3JtLmdldFJhd1ZhbHVlKCksIFxyXG4gICAgICBlcnJvcjogeyBpc0Vycm9yOiBmYWxzZSwgbXNnOlwiXCJ9LFxyXG4gICAgICBmb3JtIDp0aGlzLmNsYWltc0Zvcm0sXHJcbiAgICAgIGNvbnRyb2w6IHRoaXMuZWRpdGFibGVGaWVsZHMuZ2V0KDApXHJcbiAgICB9OyBcclxuXHJcbiAgICB0aGlzLmZvcm1Db250cm9sVXBkYXRlci5lbWl0KG9iakRhdGFUb0VtaXQpO1xyXG4gICAgaWYoIW9iakRhdGFUb0VtaXQuZXJyb3IuaXNFcnJvcil7XHJcbiAgICAgIGlmKCF0aGlzLmlzRWRpdEZvcm0pe1xyXG4gICAgICAgIGNvbnN0IG1pblVuaXF1ZUlkZW50aWZpZXIgPSBNYXRoLm1pbi5hcHBseShudWxsLCB0aGlzLmRhdGFTb3VyY2UuZGF0YS5tYXAoKGRhdGEpPT4gZGF0YVt0aGlzLnVuaXF1ZUlkZW50aWZpZXJdKSk7XHJcbiAgICAgICAgaWYobWluVW5pcXVlSWRlbnRpZmllciA8IDApe1xyXG4gICAgICAgICAgdGhpcy5leHBhbmRlZEVsZW1lbnRbdGhpcy51bmlxdWVJZGVudGlmaWVyXSA9IG1pblVuaXF1ZUlkZW50aWZpZXIgLSAxO1xyXG4gICAgICAgIH1lbHNle1xyXG4gICAgICAgICAgdGhpcy5leHBhbmRlZEVsZW1lbnRbdGhpcy51bmlxdWVJZGVudGlmaWVyXSA9IC0xO1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG5cclxuICAgICAgdGhpcy5lZGl0YWJsZUZpZWxkcy5mb3JFYWNoKChjb2wpID0+IHtcclxuICAgICAgICBpZiAoY29sICYmIGNvbC5uYW1lLnRvTG93ZXJDYXNlKCkgIT09ICdhY3Rpb24nICYmIGNvbC5uYW1lLnRvTG93ZXJDYXNlKCkgIT0gdGhpcy51bmlxdWVJZGVudGlmaWVyLnRvTG93ZXJDYXNlKCkgJiYgY29sLnZpc2libGUgIT0gZmFsc2UpIHtcclxuICAgICAgICAgIGxldCByb3cgPSB0aGlzLmNsYWltc0Zvcm0uZ2V0UmF3VmFsdWUoKTtcclxuICAgICAgICAgIGlmIChjb2wuZmllbGRUeXBlID09IEVGaWVsZHNUeXBlLmRyb3Bkb3duKSB7XHJcbiAgICAgICAgICAgIGxldCBkcm9wZG93bkZpZWxkUHJvcCA9IChjb2wgYXMgSURyb3Bkb3duUHJvcGVydGllcyk7XHJcbiAgICAgICAgICAgIGxldCBmaWx0ZXJlZFJlY29yZCA9IChkcm9wZG93bkZpZWxkUHJvcC5vcHRpb25zIGFzIEFycmF5PHsgbGFiZWw6ICcnLCB2YWx1ZTogJycsIGljb25TcmM6ICcnIH0+KS5maWx0ZXIob3B0aW9uID0+IHsgcmV0dXJuIG9wdGlvbi52YWx1ZSA9PSByb3dbZHJvcGRvd25GaWVsZFByb3AubmFtZV0gfSk7XHJcbiAgICAgICAgICAgIHRoaXMuZXhwYW5kZWRFbGVtZW50W2Ryb3Bkb3duRmllbGRQcm9wLnZpZXdWYWx1ZV0gPSBmaWx0ZXJlZFJlY29yZC5sZW5ndGggPiAwID8gZmlsdGVyZWRSZWNvcmRbMF0ubGFiZWwgOiAnJztcclxuICAgICAgICAgICAgdGhpcy5leHBhbmRlZEVsZW1lbnRbZHJvcGRvd25GaWVsZFByb3AudmFsdWVQcm9wZXJ0eV0gPSByb3dbZHJvcGRvd25GaWVsZFByb3AudmFsdWVQcm9wZXJ0eV07XHJcbiAgICAgICAgICB9ZWxzZSBpZihjb2wuZmllbGRUeXBlID09IEVGaWVsZHNUeXBlLmNvZGVMb29rdXApe1xyXG4gICAgICAgICAgICB0aGlzLmV4cGFuZGVkRWxlbWVudFtjb2wubmFtZV0gPSByb3dbY29sLm5hbWVdO1xyXG4gICAgICAgICAgICB0aGlzLmV4cGFuZGVkRWxlbWVudFtjb2wubGFiZWxdID0gcm93W2NvbC5uYW1lXS5zaG9ydENvZGUgKyBcIiBcIiArIHJvd1tjb2wubmFtZV0uZGVzYztcclxuICAgICAgICAgIH1lbHNlIGlmKGNvbC5maWVsZFR5cGUgPT0gRUZpZWxkc1R5cGUudXNlckxvb2t1cCl7XHJcbiAgICAgICAgICAgIHRoaXMuZXhwYW5kZWRFbGVtZW50W2NvbC5uYW1lXSA9IHJvd1tjb2wubmFtZV07XHJcbiAgICAgICAgICAgIHRoaXMuZXhwYW5kZWRFbGVtZW50W2NvbC5sYWJlbF0gPSByb3dbY29sLm5hbWVdLm5hbWU7XHJcbiAgICAgICAgICAgIHRoaXMuZXhwYW5kZWRFbGVtZW50W2NvbC52YWx1ZVByb3BlcnR5XSA9IHJvd1tjb2wubmFtZV0uaWQ7XHJcbiAgICAgICAgICB9ZWxzZSBpZihjb2wuZmllbGRUeXBlID09IEVGaWVsZHNUeXBlLmR4Y0RhdGUpe1xyXG4gICAgICAgICAgICB0aGlzLmV4cGFuZGVkRWxlbWVudFtjb2wubmFtZV0gPSB0aGlzLmRhdGVIZWxwZXIuY29udmVydERhdGVUb0NvbnRyb2xGb3JtYXQocm93W2NvbC5uYW1lXSwgKGNvbCBhcyBJRGF0ZVByb3BlcnRpZXMpLmZvcm1hdCk7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICBlbHNlIHtcclxuICAgICAgICAgICAgdGhpcy5leHBhbmRlZEVsZW1lbnRbY29sLm5hbWVdID0gcm93W2NvbC5uYW1lXTtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcbiAgICAgIH0pO1xyXG4gICAgICBcclxuICAgICAgdGhpcy5jdXN0b21Db2x1bW5SZW5kZXJlci5lbWl0KHRoaXMuZXhwYW5kZWRFbGVtZW50KTtcclxuICAgICAgbGV0IHNlcnZlclJlcXVlc3Q6IElSZXF1ZXN0ID0gdW5kZWZpbmVkO1xyXG4gICAgICBjb25zdCBkYXRhID0gdGhpcy5kYXRhU291cmNlLmRhdGE7XHJcbiAgICAgIGlmICh0aGlzLnNlbGVjdGVkUm93SW5kZXggPiAtMSkge1xyXG4gICAgICAgIHNlcnZlclJlcXVlc3QgPSB0aGlzLmVkaXRSZXF1ZXN0O1xyXG4gICAgICAgIGRhdGFbdGhpcy5zZWxlY3RlZFJvd0luZGV4XSA9IHRoaXMuZXhwYW5kZWRFbGVtZW50O1xyXG4gICAgICB9XHJcbiAgICAgIGVsc2Uge1xyXG4gICAgICAgIHNlcnZlclJlcXVlc3QgPSB0aGlzLmNyZWF0ZVJlcXVlc3Q7XHJcbiAgICAgIH1cclxuXHJcbiAgICAgIGlmIChzZXJ2ZXJSZXF1ZXN0ICE9IG51bGwgJiYgdGhpcy5leHBhbmRlZEVsZW1lbnQpIHtcclxuICAgICAgICBsZXQgc2VsZWN0ZWRSb3dJbmRleCA9IHRoaXMuc2VsZWN0ZWRSb3dJbmRleDsgXHJcbiAgICAgICAgdGhpcy5oZWxwZXIuc2F2ZURhdGEoc2VydmVyUmVxdWVzdCwgdGhpcy5leHBhbmRlZEVsZW1lbnQpLnN1YnNjcmliZSgocmVzcG9uc2UpID0+IHtcclxuICAgICAgICAgIGlmIChyZXNwb25zZSA9PSB0cnVlKSB7XHJcbiAgICAgICAgICAgIHRoaXMuY2xhaW1zRm9ybS5tYXJrQXNQcmlzdGluZSgpO1xyXG4gICAgICAgICAgICB0aGlzLmNsYWltc0Zvcm0ubWFya0FzVW50b3VjaGVkKCk7XHJcblxyXG4gICAgICAgICAgICBpZiAoc2VsZWN0ZWRSb3dJbmRleCA+IC0xKVxyXG4gICAgICAgICAgICAgIHRoaXMuZGF0YVNvdXJjZS5kYXRhID0gZGF0YTtcclxuICAgICAgICAgICAgZWxzZSB0aGlzLmdldERhdGEoKTtcclxuXHJcbiAgICAgICAgICAgIHNlbGVjdGVkUm93SW5kZXggPSAtMTtcclxuICAgICAgICAgICAgLy8gQWZ0ZXIgc2F2ZSBFdmVudCBFbWl0dGVyXHJcbiAgICAgICAgICAgIHRoaXMuZm9ybUNvbnRyb2xVcGRhdGVyLmVtaXQoe2FjdGlvbiA6IEVBY3Rpb24uQURELCBjb2x1bW5zIDogdGhpcy5lZGl0YWJsZUZpZWxkcywgZGF0YSA6IHRoaXMuZXhwYW5kZWRFbGVtZW50fSk7XHJcbiAgICAgICAgICAgIHRoaXMuc2VhcmNoSW5wdXQubmF0aXZlRWxlbWVudC5mb2N1cygpO1xyXG4gICAgICAgICAgfWVsc2V7XHJcbiAgICAgICAgICAgIHRoaXMubWVzc2FnZVNlcnZpY2UuRXJyb3IocmVzcG9uc2UpO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH0pO1xyXG4gICAgICB9XHJcbiAgICAgIGVsc2Uge1xyXG4gICAgICAgIHRoaXMub25DaGFuZ2VSZWdpc3RlcihkYXRhKTtcclxuICAgICAgICB0aGlzLmRhdGFTb3VyY2UuZGF0YSA9IGRhdGE7XHJcbiAgICAgICAgLy8gQWZ0ZXIgc2F2ZSBFdmVudCBFbWl0dGVyXHJcbiAgICAgICAgdGhpcy5mb3JtQ29udHJvbFVwZGF0ZXIuZW1pdCh7YWN0aW9uIDogRUFjdGlvbi5BREQsIGNvbHVtbnMgOiB0aGlzLmVkaXRhYmxlRmllbGRzLCBkYXRhIDogdGhpcy5leHBhbmRlZEVsZW1lbnR9KTtcclxuICAgICAgICB0aGlzLnNlYXJjaElucHV0Lm5hdGl2ZUVsZW1lbnQuZm9jdXMoKTtcclxuICAgICAgICAvLyBGb3Igc2F2ZSBhbmQgY29udGludWUgZnV0dXJlIGltcGxlbWVudGF0aW9uXHJcbiAgICAgICAgLy90aGlzLmFkZFJvdygpO1xyXG4gICAgICB9XHJcbiAgICAgIC8vIGZvciBTYXZlXHJcbiAgICAgIHRoaXMuZXhwYW5kZWRFbGVtZW50ID0gbnVsbDtcclxuICAgICAgdGhpcy5jbGFpbXNGb3JtID0gdGhpcy5mYi5ncm91cCh7fSk7XHJcbiAgICB9ZWxzZXtcclxuICAgICAgdGhpcy5tZXNzYWdlU2VydmljZS5FcnJvcihvYmpEYXRhVG9FbWl0LmVycm9yLm1zZyk7XHJcbiAgICAgIHJldHVybiBmYWxzZTtcclxuICAgIH1cclxuICAgIHRoaXMuaXNFZGl0Rm9ybSA9IGZhbHNlO1xyXG4gIH1cclxuXHJcbiAgLy8gVUkgdG9hc3Qgbm90aWZpY2F0aW9uc1xyXG4gIFVJX25vdGlmaWNhdGlvbnMoc3RhdHVzOiBzdHJpbmcsIG1lc3NhZ2U6IHN0cmluZykge1xyXG4gICAgdGhpcy5jbG9zZUVkaXQoJ1VJX25vdGlmaWNhdGlvbnMnKTtcclxuICB9XHJcblxyXG4gIGNsb3NlRXhwYW5kUm93ID0gKHJvdykgPT4ge1xyXG4gICAgdGhpcy5leHBhbmRlZEVsZW1lbnQgPSBudWxsO1xyXG4gICAgdGhpcy5jbGFpbXNGb3JtID0gdGhpcy5mYi5ncm91cCh7fSk7XHJcbiAgICBpZiAoIXRoaXMuaXNFZGl0Rm9ybSkge1xyXG4gICAgICBsZXQgZGF0YURlZiA9IFsuLi50aGlzLmRhdGFTb3VyY2UuZGF0YV07XHJcbiAgICAgIGNvbnN0IHJvd0lkID0gcm93W3RoaXMudW5pcXVlSWRlbnRpZmllcl07XHJcbiAgICAgIGxldCBpbmRleCA9IC0xO1xyXG4gICAgICBmb3IgKGxldCBpID0gMDsgaSA8IGRhdGFEZWYubGVuZ3RoOyBpKyspIHtcclxuICAgICAgICBpZiAoZGF0YURlZltpXVt0aGlzLnVuaXF1ZUlkZW50aWZpZXJdID09PSByb3dJZCkge1xyXG4gICAgICAgICAgaW5kZXggPSBpO1xyXG4gICAgICAgICAgYnJlYWs7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICAgIGRhdGFEZWYuc3BsaWNlKGluZGV4LCAxKTtcclxuICAgICAgdGhpcy5kYXRhU291cmNlLmRhdGEgPSBbLi4uZGF0YURlZl07XHJcbiAgICB9ZWxzZXtcclxuICAgICAgdGhpcy5pc0VkaXRGb3JtID0gZmFsc2U7XHJcbiAgICB9XHJcbiAgICB0aGlzLnRhYmxlSGVpZ2h0ID0gdGhpcy5jcnVkSGVscGVyLmNhbGN1bGF0ZUZvcm1IZWlnaHQoZmFsc2UsIHRoaXMudGFibGVIZWlnaHQpO1xyXG4gIH1cclxuXHJcbiAgZXhwYW5kUm93ID0gKGluZGV4LCByb3cpID0+IHtcclxuICAgIGlmIChPYmplY3Qua2V5cyh0aGlzLmNsYWltc0Zvcm0uY29udHJvbHMpLmxlbmd0aCkge1xyXG4gICAgICBsZXQgZGF0YURlZiA9IFsuLi50aGlzLmRhdGFTb3VyY2UuZGF0YV07XHJcbiAgICAgIGRhdGFEZWYuc3BsaWNlKDAsIDEpO1xyXG4gICAgICB0aGlzLmRhdGFTb3VyY2UuZGF0YSA9IFsuLi5kYXRhRGVmXTtcclxuICAgIH1cclxuICAgIHRoaXMuaXNFZGl0Rm9ybSA9IHRydWU7XHJcbiAgICB0aGlzLnNlbGVjdGVkUm93SW5kZXggPSB0aGlzLmRhdGFTb3VyY2UuZmlsdGVyZWREYXRhLmluZGV4T2Yocm93KTtcclxuICAgIHRoaXMuZXhwYW5kZWRFbGVtZW50ID0gdGhpcy5leHBhbmRlZEVsZW1lbnQgPT09IHJvdyA/IG51bGwgOiByb3c7XHJcbiAgICB0aGlzLmNsYWltc0Zvcm0gPSB0aGlzLmZiLmdyb3VwKHt9KTtcclxuICAgIGlmICghKHRoaXMuZXhwYW5kZWRFbGVtZW50ID09PSBudWxsKSkge1xyXG4gICAgICB0aGlzLmNsYWltc0Zvcm0uYWRkQ29udHJvbCh0aGlzLnVuaXF1ZUlkZW50aWZpZXIsIG5ldyBGb3JtQ29udHJvbChyb3dbdGhpcy51bmlxdWVJZGVudGlmaWVyXSkpO1xyXG5cclxuICAgICAgdGhpcy5lZGl0YWJsZUZpZWxkcy5mb3JFYWNoKChjb2wpID0+IHtcclxuICAgICAgICBpZiAoY29sICYmIGNvbC5uYW1lLnRvTG93ZXJDYXNlKCkgIT09ICdhY3Rpb24nICAmJiBjb2wudmlzaWJsZSAhPSBmYWxzZSkge1xyXG4gICAgICAgICAgaWYgKGNvbCAmJiBjb2wubmFtZS50b0xvd2VyQ2FzZSgpID09PSB0aGlzLnVuaXF1ZUlkZW50aWZpZXIudG9Mb3dlckNhc2UoKSkge1xyXG4gICAgICAgICAgICB0aGlzLmV4cGFuZGVkRWxlbWVudFtjb2wudmFsdWVQcm9wZXJ0eV0gPSAwO1xyXG4gICAgICAgICAgICB0aGlzLmNsYWltc0Zvcm0uYWRkQ29udHJvbChjb2wubmFtZSwgbmV3IEZvcm1Db250cm9sKHRoaXMuZXhwYW5kZWRFbGVtZW50W2NvbC5uYW1lXSxcclxuICAgICAgICAgICAgICAoY29sLnJlcXVpcmVkICYmIGNvbC5yZXF1aXJlZCA9PSB0cnVlKSA/IFZhbGlkYXRvcnMucmVxdWlyZWQgOiBudWxsKSk7XHJcbiAgICAgICAgICB9IGVsc2Uge1xyXG4gICAgICAgICAgICBpZihjb2wuZmllbGRUeXBlID09IHRoaXMuZmllbGRzVHlwZS5jb2RlTG9va3VwICYmICEodGhpcy5leHBhbmRlZEVsZW1lbnRbY29sLm5hbWVdIGluc3RhbmNlb2YgT2JqZWN0KSl7XHJcbiAgICAgICAgICAgICAgdGhpcy5leHBhbmRlZEVsZW1lbnRbY29sLm5hbWVdID0geyBpZDogcGFyc2VJbnQodGhpcy5leHBhbmRlZEVsZW1lbnRbY29sLm5hbWVdKSwgc2hvcnRDb2RlOiBcIlwiLCBkZXNjOiB0aGlzLmV4cGFuZGVkRWxlbWVudFtjb2wubGFiZWxdLCBjb2RlVGFibGU6IFwiXCIsIHJlbGF0ZWRTaG9ydENvZGU6IFwiXCIgfSA7XHJcbiAgICAgICAgICAgIH1lbHNlXHJcbiAgICAgICAgICAgICAgdGhpcy5leHBhbmRlZEVsZW1lbnRbY29sLm5hbWVdID0gdGhpcy5leHBhbmRlZEVsZW1lbnRbY29sLm5hbWVdO1xyXG5cclxuICAgICAgICAgICAgaWYgKGNvbC5maWVsZFR5cGUgPT0gdGhpcy5maWVsZHNUeXBlLmRyb3Bkb3duKSB7XHJcbiAgICAgICAgICAgICAgdGhpcy5leHBhbmRlZEVsZW1lbnRbKGNvbCBhcyBJRHJvcGRvd25Qcm9wZXJ0aWVzKS52aWV3VmFsdWVdID0gdGhpcy5leHBhbmRlZEVsZW1lbnRbKGNvbCBhcyBJRHJvcGRvd25Qcm9wZXJ0aWVzKS52aWV3VmFsdWVdO1xyXG4gICAgICAgICAgICB9XHJcblxyXG4gICAgICAgICAgICBpZihjb2wuZmllbGRUeXBlID09IHRoaXMuZmllbGRzVHlwZS5keGNEYXRlKXtcclxuICAgICAgICAgICAgICBsZXQgZGF0ZSA9IHRoaXMuZGF0ZUhlbHBlci5jb252ZXJ0RGF0ZVRvVXNlckZvcm1hdChuZXcgRGF0ZSh0aGlzLmV4cGFuZGVkRWxlbWVudFtjb2wubmFtZV0pKTtcclxuICAgICAgICAgICAgICB0aGlzLmNsYWltc0Zvcm0uYWRkQ29udHJvbChjb2wubmFtZSwgbmV3IEZvcm1Db250cm9sKGRhdGUsKGNvbC5yZXF1aXJlZCAmJiBjb2wucmVxdWlyZWQgPT0gdHJ1ZSkgPyBWYWxpZGF0b3JzLnJlcXVpcmVkIDogbnVsbCkpO1xyXG4gICAgICAgICAgICB9ZWxzZXtcclxuICAgICAgICAgICAgICB0aGlzLmNsYWltc0Zvcm0uYWRkQ29udHJvbChjb2wubmFtZSwgbmV3IEZvcm1Db250cm9sKHRoaXMuZXhwYW5kZWRFbGVtZW50W2NvbC5uYW1lXSxcclxuICAgICAgICAgICAgICAgIChjb2wucmVxdWlyZWQgJiYgY29sLnJlcXVpcmVkID09IHRydWUpID8gVmFsaWRhdG9ycy5yZXF1aXJlZCA6IG51bGwpKTtcclxuICAgICAgICAgICAgfVxyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuICAgICAgfSk7XHJcbiAgICAgIHRoaXMudGFibGVIZWlnaHQgPSB0aGlzLmNydWRIZWxwZXIuY2FsY3VsYXRlRm9ybUhlaWdodCh0cnVlLCB0aGlzLnRhYmxlSGVpZ2h0KTtcclxuICAgIH1cclxuICAgIHRoaXMucmVnaXN0ZXJGb3JtVmFsdWVDaGFuZ2UodGhpcy5jbGFpbXNGb3JtKTtcclxuICAgIC8vIEVkaXQgRXZlbnQgZGlzcGF0Y2hlclxyXG4gICAgbGV0IG9iakRhdGFUb0VtaXQgOiBJRm9ybVVwZGF0ZUV2ZW50Rm9ybWF0ICA9IHtcclxuICAgICAgYWN0aW9uIDogRUFjdGlvbi5FRElULCBcclxuICAgICAgY29sdW1ucyA6IHRoaXMuZWRpdGFibGVGaWVsZHMsIFxyXG4gICAgICBkYXRhIDogdGhpcy5leHBhbmRlZEVsZW1lbnQsIFxyXG4gICAgICBlcnJvcjogeyBpc0Vycm9yOiBmYWxzZSwgbXNnOlwiXCJ9LFxyXG4gICAgICBmb3JtIDp0aGlzLmNsYWltc0Zvcm0sXHJcbiAgICAgIGNvbnRyb2w6IHRoaXMuZWRpdGFibGVGaWVsZHMuZ2V0KDApXHJcbiAgICB9OyBcclxuICAgIHRoaXMuZm9ybUNvbnRyb2xVcGRhdGVyLmVtaXQob2JqRGF0YVRvRW1pdCk7XHJcbiAgICB0aGlzLnNldEZvY3VzKCk7XHJcbiAgfVxyXG5cclxuICBiaW5kT3B0aW9ucyA9ICgpID0+IHtcclxuICAgIHRoaXMuZGlzcGxheWVkQ29sdW1ucyA9IHRoaXMuY29sdW1ucztcclxuICAgIC8vdGhpcy5lZGl0YWJsZUZpZWxkcyA9IHRoaXMuZWRpdGFibGVDb2x1bW5zO1xyXG4gICAgXHJcbiAgICB0aGlzLmVkaXRhYmxlRmllbGRzID0gdGhpcy5maWVsZE9wdGlvbnMubWFwKG9iaiA9PiAoey4uLm9ian0pKTtcclxuICAgIHRoaXMuZWRpdGFibGVDb2x1bW5zID0gdGhpcy5maWVsZE9wdGlvbnMubWFwKG9iaiA9PiAoey4uLm9ian0pKTtcclxuICAgIHRoaXMuY2xhaW1zRm9ybSA9IHRoaXMuZmIuZ3JvdXAoe30pO1xyXG5cclxuICAgIGlmICh0aGlzLnNvdXJjZVJlcXVlc3QpIHtcclxuICAgICAgdGhpcy5nZXREYXRhKCk7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLmRhdGFTb3VyY2UuZGF0YSA9IFsuLi50aGlzLmRhdGFdO1xyXG4gICAgICB0aGlzLnBhZ2luYXRpb25PcHRpb25zID0gdGhpcy5wYWdlU2l6ZU9wdGlvbnM7IC8vIHBhZ2Ugc2l6ZSBvcHRpb25zXHJcbiAgICAgIHRoaXMuZGF0YVNvdXJjZS5wYWdpbmF0b3IgPSB0aGlzLnBhZ2luYXRvcjsgLy8gcGFnaW5hdGlvblxyXG4gICAgICB0aGlzLmxvYWRlZCA9IHRydWU7XHJcbiAgICAgIHRoaXMudGFibGVIZWlnaHQgPSB0aGlzLmNydWRIZWxwZXIuY2FsY3VsYXRlVGFibGVIZWlnaHQodGhpcy5kYXRhU291cmNlLmRhdGEpO1xyXG4gICAgICB0aGlzLm9uQ2hhbmdlUmVnaXN0ZXIodGhpcy5kYXRhU291cmNlLmRhdGEpO1xyXG4gICAgfVxyXG5cclxuICAgIGlmICh0aGlzLmRpc3BsYXllZENvbHVtbnMubGVuZ3RoID09PSAwKSB7XHJcbiAgICAgIC8vLy8gZnV0dXJlIEltcGxlbWVudGF0aW9uXHJcbiAgICB9XHJcbiAgICBpZiAodGhpcy5lZGl0YWJsZUZpZWxkcy5jb3VudCgpID09PSAwKSB7XHJcbiAgICAgIC8vLy8gZnV0dXJlIEltcGxlbWVudGF0aW9uXHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBnZXREYXRhID0gKCkgPT4ge1xyXG4gICAgdGhpcy5oZWxwZXIuZ2V0RGF0YSh0aGlzLnNvdXJjZVJlcXVlc3QpLnN1YnNjcmliZSgocmVzcG9uc2UpID0+IHtcclxuICAgICAgdGhpcy5kYXRhU291cmNlLmRhdGEgPSByZXNwb25zZS5fZW1iZWRkZWRbdGhpcy5kYXRhTm9kZU5hbWVdO1xyXG4gICAgICB0aGlzLnRhYmxlSGVpZ2h0ID0gdGhpcy5jcnVkSGVscGVyLmNhbGN1bGF0ZVRhYmxlSGVpZ2h0KHRoaXMuZGF0YVNvdXJjZS5kYXRhKTtcclxuICAgIH0pO1xyXG4gIH1cclxuXHJcbiAgb25CbHVyID0gKGRhdGEpID0+IHsgfVxyXG5cclxuICByZWdpc3RlckZvcm1WYWx1ZUNoYW5nZShmb3JtR3JvdXA6IEZvcm1Hcm91cCl7XHJcbiAgICAgIGZvcm1Hcm91cC52YWx1ZUNoYW5nZXMuc3Vic2NyaWJlKCgpID0+IHtcclxuICAgICAgICBsZXQgb2JqRGF0YVRvRW1pdCA6IElGb3JtVXBkYXRlRXZlbnRGb3JtYXQgID0ge1xyXG4gICAgICAgICAgYWN0aW9uIDogRUFjdGlvbi5GT1JNRElSVFksIFxyXG4gICAgICAgICAgY29sdW1ucyA6IHRoaXMuZWRpdGFibGVGaWVsZHMsIFxyXG4gICAgICAgICAgZGF0YSA6IHRoaXMuY2xhaW1zRm9ybS5nZXRSYXdWYWx1ZSgpLCBcclxuICAgICAgICAgIGVycm9yOiB7IGlzRXJyb3I6IGZhbHNlLCBtc2c6XCJcIn0sXHJcbiAgICAgICAgICBmb3JtIDp0aGlzLmNsYWltc0Zvcm0sXHJcbiAgICAgICAgICBjb250cm9sOiB0aGlzLmVkaXRhYmxlRmllbGRzLmdldCgwKVxyXG4gICAgICAgIH07IFxyXG4gICAgICAgIHRoaXMuZm9ybUNvbnRyb2xVcGRhdGVyLmVtaXQob2JqRGF0YVRvRW1pdCk7XHJcbiAgICAgICAgdGhpcy5vbkNoYW5nZVJlZ2lzdGVyKHRoaXMuZGF0YVNvdXJjZS5kYXRhKTtcclxuICAgICAgfSk7XHJcbiAgfVxyXG5cclxuICBpc1RvU2hvd1JvdyA9IChpbmRleDogbnVtYmVyLCByb3c6IGFueSkgPT4ge1xyXG4gICAgaWYoIShyb3dbdGhpcy51bmlxdWVDb2x1bW5dKSl7XHJcbiAgICAgIHJldHVybiBmYWxzZTtcclxuICAgIH1cclxuICAgIHJldHVybiB0cnVlO1xyXG4gIH1cclxuXHJcbiAgc2V0Rm9jdXMgPSAoKSA9PiB7XHJcbiAgICBzZXRUaW1lb3V0KCgpID0+IHtcclxuICAgICAgdGhpcy5lbFJlZi5uYXRpdmVFbGVtZW50LnF1ZXJ5U2VsZWN0b3IoJyNzYXZlQnRuJykuZm9jdXMoKTtcclxuICAgIH0sIDApO1xyXG4gIH1cclxuXHJcbn1cclxuIl19